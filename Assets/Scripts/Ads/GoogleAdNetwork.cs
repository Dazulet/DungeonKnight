using System;
using System.Collections.Generic;
using GoogleMobileAds.Api;
using GoogleMobileAds.Ump.Api;
using UnityEngine;

namespace DungeonKnight
{
    public class GoogleAdNetwork : IAdNetwork
    {
        readonly AdsSettings settings;

        RewardedAd rewarded;
        InterstitialAd interstitial;
        BannerView banner;
        Action rewardedClosed;
        Action interstitialClosed;
        Action ready;
        bool started;
        bool bannerVisible;

        public GoogleAdNetwork(AdsSettings settings)
        {
            this.settings = settings;
            MainThreadQueue.Ensure();
        }

        public bool RewardedReady => rewarded != null && rewarded.CanShowAd();
        public bool InterstitialReady => interstitial != null && interstitial.CanShowAd();
        public bool PrivacyOptionsRequired =>
            ConsentInformation.PrivacyOptionsRequirementStatus == PrivacyOptionsRequirementStatus.Required;

        public void Initialize(Action onReady)
        {
            ready = onReady;
            var request = new ConsentRequestParameters();
            if (Debug.isDebugBuild && settings.debugEeaConsentInDevelopmentBuilds)
            {
                request.ConsentDebugSettings = new ConsentDebugSettings
                {
                    DebugGeography = DebugGeography.EEA,
                    TestDeviceHashedIds = new List<string>(settings.umpTestDeviceHashedIds),
                };
            }
            ConsentInformation.Update(request, updateError => OnMainThread(() =>
            {
                if (updateError != null)
                {
                    Debug.LogWarning($"Ads: consent info update failed: {updateError.Message}");
                    StartIfAllowed();
                    return;
                }
                ConsentForm.LoadAndShowConsentFormIfRequired(formError => OnMainThread(() =>
                {
                    if (formError != null) Debug.LogWarning($"Ads: consent form error: {formError.Message}");
                    StartIfAllowed();
                }));
            }));
        }

        void StartIfAllowed()
        {
            Ads.NotifyStatusChanged();
            if (started || !ConsentInformation.CanRequestAds())
            {
                if (!started) Debug.Log("Ads: no consent to request ads on this launch.");
                return;
            }
            started = true;
            if (settings.adTestDeviceIds.Count > 0)
                MobileAds.SetRequestConfiguration(new RequestConfiguration { TestDeviceIds = new List<string>(settings.adTestDeviceIds) });
            MobileAds.Initialize(status => OnMainThread(() =>
            {
                Debug.Log("Ads: Google Mobile Ads initialized with Google's test ad units.");
                LoadRewarded();
                LoadInterstitial();
                ready?.Invoke();
            }));
        }

        void LoadRewarded()
        {
            if (rewarded != null)
            {
                rewarded.Destroy();
                rewarded = null;
            }
            RewardedAd.Load(AdUnits.Rewarded, new AdRequest(), (ad, error) => OnMainThread(() =>
            {
                if (error != null || ad == null)
                {
                    Debug.LogWarning($"Ads: rewarded ad not loaded: {error}");
                    return;
                }
                rewarded = ad;
                ad.OnAdFullScreenContentClosed += () => OnMainThread(FinishRewarded);
                ad.OnAdFullScreenContentFailed += failure => OnMainThread(() =>
                {
                    Debug.LogWarning($"Ads: rewarded ad failed to show: {failure}");
                    FinishRewarded();
                });
                Ads.NotifyStatusChanged();
            }));
        }

        public void ShowRewarded(Action onEarned, Action onClosed)
        {
            if (!RewardedReady)
            {
                onClosed?.Invoke();
                return;
            }
            rewardedClosed = onClosed;
            rewarded.Show(reward => OnMainThread(onEarned));
        }

        void FinishRewarded()
        {
            Action closed = rewardedClosed;
            rewardedClosed = null;
            closed?.Invoke();
            LoadRewarded();
        }

        void LoadInterstitial()
        {
            if (interstitial != null)
            {
                interstitial.Destroy();
                interstitial = null;
            }
            InterstitialAd.Load(AdUnits.Interstitial, new AdRequest(), (ad, error) => OnMainThread(() =>
            {
                if (error != null || ad == null)
                {
                    Debug.LogWarning($"Ads: interstitial not loaded: {error}");
                    return;
                }
                interstitial = ad;
                ad.OnAdFullScreenContentClosed += () => OnMainThread(FinishInterstitial);
                ad.OnAdFullScreenContentFailed += failure => OnMainThread(() =>
                {
                    Debug.LogWarning($"Ads: interstitial failed to show: {failure}");
                    FinishInterstitial();
                });
            }));
        }

        public void ShowInterstitial(Action onClosed)
        {
            if (!InterstitialReady)
            {
                onClosed?.Invoke();
                return;
            }
            interstitialClosed = onClosed;
            interstitial.Show();
        }

        void FinishInterstitial()
        {
            Action closed = interstitialClosed;
            interstitialClosed = null;
            closed?.Invoke();
            LoadInterstitial();
        }

        public void ShowBanner()
        {
            bannerVisible = true;
            if (!started) return;
            if (banner == null)
            {
                banner = new BannerView(AdUnits.Banner, AdSize.Banner, AdPosition.Bottom);
                banner.OnBannerAdLoadFailed += error => Debug.LogWarning($"Ads: banner not loaded: {error}");
                banner.LoadAd(new AdRequest());
            }
            banner.Show();
        }

        public void HideBanner()
        {
            bannerVisible = false;
            banner?.Hide();
        }

        public void DestroyBanner()
        {
            bannerVisible = false;
            if (banner == null) return;
            banner.Destroy();
            banner = null;
        }

        public void ShowPrivacyOptions(Action onClosed)
        {
            ConsentForm.ShowPrivacyOptionsForm(error => OnMainThread(() =>
            {
                if (error != null) Debug.LogWarning($"Ads: privacy options error: {error.Message}");
                StartIfAllowed();
                if (bannerVisible) ShowBanner();
                onClosed?.Invoke();
            }));
        }

        static void OnMainThread(Action action)
        {
            MainThreadQueue.Post(action);
        }
    }
}

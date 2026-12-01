using System;
using UnityEngine;

namespace DungeonKnight
{
    public static class Ads
    {
        public const float InterstitialGapSeconds = 180f;

        static IAdNetwork network;
        static float lastFullScreenAt;
        static bool bannerWanted;

        public static Func<float> Clock = () => Time.realtimeSinceStartup;
        public static event Action StatusChanged;

        public static IAdNetwork Network => network;
        public static bool ShowingFullScreen { get; private set; }
        public static bool BannerWanted => bannerWanted;
        public static float SecondsSinceFullScreenAd => Clock() - lastFullScreenAt;

        public static void UseNetwork(IAdNetwork newNetwork)
        {
            network?.DestroyBanner();
            network = newNetwork;
            ShowingFullScreen = false;
            lastFullScreenAt = Clock();
            network?.Initialize(OnNetworkReady);
        }

        static void OnNetworkReady()
        {
            if (bannerWanted) network?.ShowBanner();
            StatusChanged?.Invoke();
        }

        public static bool RewardedReady => network != null && !ShowingFullScreen && network.RewardedReady;

        public static bool ShowRewarded(Action giveReward, Action finished = null)
        {
            if (!RewardedReady || giveReward == null) return false;
            BeginFullScreen();
            network.ShowRewarded(giveReward, () =>
            {
                EndFullScreen();
                finished?.Invoke();
            });
            return true;
        }

        public static bool InterstitialDue => network != null && !ShowingFullScreen
            && SecondsSinceFullScreenAd >= InterstitialGapSeconds && network.InterstitialReady;

        public static bool ShowInterstitialThen(Action next)
        {
            if (!InterstitialDue)
            {
                next?.Invoke();
                return false;
            }
            BeginFullScreen();
            network.ShowInterstitial(() =>
            {
                EndFullScreen();
                next?.Invoke();
            });
            return true;
        }

        public static void ShowMenuBanner()
        {
            bannerWanted = true;
            network?.ShowBanner();
        }

        public static void HideBanner()
        {
            bannerWanted = false;
            network?.HideBanner();
        }

        public static void DestroyBanner()
        {
            bannerWanted = false;
            network?.DestroyBanner();
        }

        public static bool PrivacyOptionsRequired => network != null && network.PrivacyOptionsRequired;

        public static void ShowPrivacyOptions() => network?.ShowPrivacyOptions(() => StatusChanged?.Invoke());

        static void BeginFullScreen()
        {
            ShowingFullScreen = true;
            lastFullScreenAt = Clock();
        }

        static void EndFullScreen()
        {
            ShowingFullScreen = false;
            lastFullScreenAt = Clock();
            StatusChanged?.Invoke();
        }

        internal static void NotifyStatusChanged() => StatusChanged?.Invoke();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            network = null;
            bannerWanted = false;
            ShowingFullScreen = false;
            lastFullScreenAt = 0f;
            Clock = () => Time.realtimeSinceStartup;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Bootstrap()
        {
            if (Application.isBatchMode || network != null) return;
            UseNetwork(new GoogleAdNetwork(AdsSettings.Load()));
        }
    }
}

using System;

namespace DungeonKnight
{
    public interface IAdNetwork
    {
        bool RewardedReady { get; }
        bool InterstitialReady { get; }
        bool PrivacyOptionsRequired { get; }
        void Initialize(Action ready);
        void ShowRewarded(Action onEarned, Action onClosed);
        void ShowInterstitial(Action onClosed);
        void ShowBanner();
        void HideBanner();
        void DestroyBanner();
        void ShowPrivacyOptions(Action onClosed);
    }
}

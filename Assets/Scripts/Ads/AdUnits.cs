namespace DungeonKnight
{
    public static class AdUnits
    {
        public const string GoogleTestPublisher = "ca-app-pub-3940256099942544";
        public const string AndroidTestAppId = "ca-app-pub-3940256099942544~3347511713";
        public const string IosTestAppId = "ca-app-pub-3940256099942544~1458002511";

#if UNITY_IOS
        public const string Banner = "ca-app-pub-3940256099942544/2934735716";
        public const string Interstitial = "ca-app-pub-3940256099942544/4411468910";
        public const string Rewarded = "ca-app-pub-3940256099942544/1712485313";
#else
        public const string Banner = "ca-app-pub-3940256099942544/6300978111";
        public const string Interstitial = "ca-app-pub-3940256099942544/1033173712";
        public const string Rewarded = "ca-app-pub-3940256099942544/5224354917";
#endif

        public static readonly string[] All = { Banner, Interstitial, Rewarded };

        public static bool IsGoogleTestId(string id) =>
            !string.IsNullOrEmpty(id) && id.StartsWith(GoogleTestPublisher + "/");
    }
}

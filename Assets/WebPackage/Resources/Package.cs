using System;
using System.Collections.Generic;
using UnityEngine;

namespace WebPackage.Resources
{
    public static class Package
    {
        public struct Request
        {
            public const string UserAgentIOS = "Mozilla/5.0 (iPhone; CPU iPhone OS 15_6_1 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/15.6.1 Mobile/15E148 Safari/604.1";
            public const string UserAgentAndroid = "Mozilla/5.0 (Linux; Android 10; K) AppleWebKit/605.1.15 (KHTML, like Gecko) Chrome/133.0.0.0 Mobile Safari/537.36";
        }

        public struct Prefs
        {
            public const string PrefsName        = "GamePrefs";
            public const string UrlKey           = "result";
            public const string HtmlKey          = "html";
            public const string CampaignKey      = "campaign";
            public const string FirstLaunchKey   = "first_launch";
            public const string ErrorReceivedKey = "error_received";
            public const string TargetKey        = "target";
            public const string ViewSceneKey     = "View";
        }
        
        public struct TestRequest
        {
            public const string Uid      = "0922AEDB-EBF3-5ED5-8B4F-F2DC710FB7CD";
            public const string Device   = "MacBookPro18,3";
            public const string Language = "english";
            public const string System   = "Mac OS X 14.4.1";
        }

        public struct Resources
        {
            public const string Preferences = "App Preferences";
            public const string Loader = "LoaderCanvas";
        }
        
        public enum TargetVariant
        {
            None,
            App,
            View
        }

        public static Dictionary<string, object> AppsFlyerConversion = null;
        public static string AppsFlyerErrorReceived = null;

        public static string Campaign
        {
            get => PlayerPrefs.GetString(Prefs.CampaignKey, string.Empty);
            set => PlayerPrefs.SetString(Prefs.CampaignKey, value);
        }
        
        public static bool IsFirstLaunch
        {
            get => PlayerPrefs.GetInt(Prefs.FirstLaunchKey, 1) == 1;
            set => PlayerPrefs.SetInt(Prefs.FirstLaunchKey, value ? 1 : 0);
        }

        public static bool IsErrorReceived
        {
            get => PlayerPrefs.GetInt(Prefs.ErrorReceivedKey, 0) == 1;
            set => PlayerPrefs.SetInt(Prefs.ErrorReceivedKey, value ? 1 : 0);
        }

        public static TargetVariant CurrentVariant
        {
            get => Enum.Parse<TargetVariant>(PlayerPrefs.GetString(Prefs.TargetKey, TargetVariant.None.ToString()));
            set => PlayerPrefs.SetString(Prefs.TargetKey, value.ToString());
        }

        public static string Link
        {
            get => PlayerPrefs.GetString(Prefs.UrlKey, string.Empty);
            set => PlayerPrefs.SetString(Prefs.UrlKey, value);
        }
        
        public static string Html
        {
            get => PlayerPrefs.GetString(Prefs.HtmlKey, string.Empty);
            set => PlayerPrefs.SetString(Prefs.HtmlKey, value);
        }
    }
}
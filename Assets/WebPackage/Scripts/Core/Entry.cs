using System;
using System.Globalization;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using WebPackage.Resources;
using WebPackage.Resources.Data;
using WebPackage.Scripts.Core;

namespace WebPackage.Core
{
    public abstract class Entry
    {
        public static async Task Initialize()
        {
            InitBeforeSplashScreen.CurrentVariant = await Validate();

            if (PreferencesContainer.DataInstance.Logs)
                Debug.Log($"Current variant: {InitBeforeSplashScreen.CurrentVariant}");
        }

        private static async Task<Package.TargetVariant> Validate()
        {
#if PLATFORM_ANDROID && !UNITY_EDITOR
            if (InitBeforeSplashScreen.IsFirstLaunch)
            {
                PlayerPrefs.DeleteKey(Package.Prefs.HtmlKey);
                PlayerPrefs.DeleteKey(Package.Prefs.UrlKey);
            }

            if (PreferencesContainer.DataInstance.Logs)
                Debug.Log($"Start link: Init - {InitBeforeSplashScreen.Link}  Prefs - {PlayerPrefs.GetString(Package.Prefs.UrlKey)}");
            
            if (PreferencesContainer.DataInstance.Logs)
                Debug.Log($"Start html: Init - {InitBeforeSplashScreen.Html}  Prefs - {PlayerPrefs.GetString(Package.Prefs.HtmlKey)}");
#endif

            var targetDate = DateTime.ParseExact(PreferencesContainer.DataInstance.LaunchDate, "G", CultureInfo.InvariantCulture);
            
            var currentDate = DateTime.Now;

            ResponseBody result;
            
            if (currentDate < targetDate)
                return Package.TargetVariant.App;
            
            if (InitBeforeSplashScreen.IsErrorReceived)
            {
                result = await Request.SendRepeat(PreferencesContainer.DataInstance.Host);
                
                if (!result.success) return Package.TargetVariant.App;

                InitBeforeSplashScreen.IsErrorReceived = false;
                InitBeforeSplashScreen.Link = result.url;
                return Package.TargetVariant.View;
            }
            
            if (!InitBeforeSplashScreen.IsFirstLaunch) return InitBeforeSplashScreen.CurrentVariant;
            
            InitBeforeSplashScreen.IsFirstLaunch = false;
            
            result = await Request.SendDefault(PreferencesContainer.DataInstance.Host);
            if (!result.success) return Package.TargetVariant.App;
            
            var ping = await Request.SendPing(result.url);
            
            InitBeforeSplashScreen.Link = ping.url;
            if (!string.IsNullOrWhiteSpace(ping.html))
                InitBeforeSplashScreen.Html = ping.html;
            
            return Package.TargetVariant.View;
        }
    }
}
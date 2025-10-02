using System;
using System.Collections.Generic;
using UnityEngine.Device;
using Application = UnityEngine.Application;

namespace WebPackage.Resources.Data
{
    public static class RequestBodyExtensions
    {
        public static Dictionary<string, object> ToDictionary(this RequestBody body)
        {
            var dict = new Dictionary<string, object>
            {
                { "uid", body.uid },
                { "app", body.app },
                { "device", body.device },
                { "language", body.language },
                { "system", body.system },
                { "first_launch", body.first_launch },
                { "error", body.error },
                { "sdk", body.sdk.ToDictionary() },
                { "device_info", body.device_info.ToDictionary() }
            };
            return dict;
        }

        public static Dictionary<string, object> ToDictionary(this Sdk sdk)
        {
            var dict = new Dictionary<string, object>
            {
                { "appsFlyerSDK", sdk.appsFlyerSdk ?? new Dictionary<string, object>() },
                { "firebaseSDK", sdk.firebaseSdk ?? new Dictionary<string, object>() },
                { "facebookSDK", sdk.facebookSdk ?? new Dictionary<string, object>() }
            };
            return dict;
        }

        public static Dictionary<string, object> ToDictionary(this DeviceInfo deviceInfo)
        {
            var dict = new Dictionary<string, object>
            {
                { "charging", deviceInfo.charging },
                { "charging_percent", deviceInfo.charging_percent },
                { "timezone", deviceInfo.timezone },
                { "screen_width", deviceInfo.screen_width },
                { "screen_height", deviceInfo.screen_height },
                { "orientation", deviceInfo.orientation },
                { "screen_dpi", deviceInfo.screen_dpi },
                { "version", deviceInfo.version },
                { "build", deviceInfo.build }
            };
            return dict;
        }
    }
    
    [Serializable]
    public struct RequestBody
    {
        public static RequestBody Default()
        {
            var body = new RequestBody
            {
                app = PreferencesContainer.DataInstance.Identifier,
                uid = InitBeforeSplashScreen.UniqueIdentifier,
                device = InitBeforeSplashScreen.DeviceModel,
                language = InitBeforeSplashScreen.SystemLanguage,
                system = InitBeforeSplashScreen.OperatingSystem,
                first_launch = true,
                sdk = new Sdk(),
                device_info = new DeviceInfo
                {
                    charging = ViewBridge.IsUSBConnected(),
                    charging_percent = (int)(InitBeforeSplashScreen.BatteryLevel * 100),
                    timezone = $"UTC+{TimeZoneInfo.Local.BaseUtcOffset}",
                    screen_width = Screen.width < Screen.height ? Screen.width : Screen.height,
                    screen_height = Screen.height > Screen.width ? Screen.height : Screen.width,
                    orientation = InitBeforeSplashScreen.Orientation,
                    screen_dpi = InitBeforeSplashScreen.DPI,
                    version = InitBeforeSplashScreen.AppVersion,
                    build = InitBeforeSplashScreen.Build
                }
            };
            
            return body;
        }
        
        public static RequestBody TestRequest()
        {
            return new RequestBody
            {
                app = PreferencesContainer.DataInstance.Identifier,
                uid = Package.TestRequest.Uid,
                device = Package.TestRequest.Device,
                system = Package.TestRequest.System,
                language = Package.TestRequest.Language,
                first_launch = true,
                sdk = new Sdk(),
                device_info = new DeviceInfo
                {
                    charging = false,
                    charging_percent = 50
                }
            };
        }
        
        public static RequestBody TestRequest(string app)
        {
            return new RequestBody
            {
                app = app,
                uid = Package.TestRequest.Uid,
                device = Package.TestRequest.Device,
                system = Package.TestRequest.System,
                language = Package.TestRequest.Language,
                first_launch = true,
                sdk = new Sdk(),
                device_info = new DeviceInfo
                {
                    charging = false,
                    charging_percent = 50
                }
            };
        }
        
        public static RequestBody ErrorRequest(string error)
        {
            var body = Default();
            body.error = error;
            body.first_launch = false;
            
            return body;
        }

        public static RequestBody RepeatRequest()
        {
            var body = Default();
            body.first_launch = false;
            
            return body;
        }

        public string uid;
        public string app;
        public string device;
        public string language;
        public string system;
        public bool first_launch;
        public string error;
        public Sdk sdk;
        public DeviceInfo device_info;
    }

    [Serializable]
    public struct Sdk
    {
        public Dictionary<string, object> appsFlyerSdk { get; set; }
        public Dictionary<string, object> firebaseSdk { get; set; }
        public Dictionary<string, object> facebookSdk { get; set; }
    }

    [Serializable]
    public struct DeviceInfo
    {
        public bool charging { get; set; }
        public int charging_percent { get; set; }
        public string timezone { get; set; }
        public int screen_width { get; set; }
        public int screen_height { get; set; }
        public string orientation { get; set; }
        public float screen_dpi { get; set; }
        public string version { get; set; }
        public string build { get; set; }
    }
}
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using WebPackage.Core;
using WebPackage.Resources;
using SystemInfo = UnityEngine.Device.SystemInfo;

public class InitBeforeSplashScreen
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
    public static async void DoBeforeSplashScreen()
    {
        InitializeResources();

        await Task.Run(Entry.Initialize);

        while (!SplashScreen.isFinished)
        {
            await Task.Yield();
        }

        SavePlayerPrefs();

        switch (CurrentVariant)
        {
            case Package.TargetVariant.App:
                if (_loaderObj != null) UnityEngine.Object.Destroy(_loaderObj);
                Screen.orientation = PreferencesContainer.DataInstance.Orientation;
                break;

            case Package.TargetVariant.View:
                Screen.orientation = ScreenOrientation.AutoRotation;
                SceneManager.LoadScene(Package.Prefs.ViewSceneKey);
                break;

            default:
                if (_loaderObj != null) UnityEngine.Object.Destroy(_loaderObj);
                throw new ArgumentOutOfRangeException();
        }
    }

    private static GameObject _loaderObj = null;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    public static void DoAfterSceneLoad()
    {
        if (Application.internetReachability == NetworkReachability.NotReachable || !PreferencesContainer.DataInstance.LoaderOnStart) return;

        if (PreferencesContainer.DataInstance.Logs) Debug.Log("Set loader");

        try
        {
            var loaderPrefab = Resources.Load<GameObject>(Package.Resources.Loader);

            _loaderObj = UnityEngine.Object.Instantiate(loaderPrefab);
        }
        catch (Exception exception)
        {
            if (PreferencesContainer.DataInstance.Logs) Debug.LogError($"Loader error: {exception}");
        }
    }

    public static PreferencesContainer Instance { get; private set; }

    private static void InitializeResources()
    {
        var data = Resources.Load<PreferencesContainer>(Package.Resources.Preferences);
        Instance = data;

        DeviceModel = UnityEngine.SystemInfo.deviceModel;
        UniqueIdentifier = SystemInfo.deviceUniqueIdentifier;
        OperatingSystem = UnityEngine.SystemInfo.operatingSystem;
        BatteryLevel = SystemInfo.batteryLevel;
        SystemLanguage = Application.systemLanguage.ToString().ToLower();
        BatteryStatus = SystemInfo.batteryStatus;
        Orientation = Screen.orientation.ToString();
        DPI = Screen.dpi;
        AppVersion = Application.version;
        Build = Application.buildGUID;

        Campaign = PlayerPrefs.GetString(Package.Prefs.CampaignKey, string.Empty);
        IsFirstLaunch = GetFirstLaunch();
        IsErrorReceived = PlayerPrefs.GetInt(Package.Prefs.ErrorReceivedKey, 0) == 1;
        CurrentVariant = Enum.Parse<Package.TargetVariant>
            (PlayerPrefs.GetString(Package.Prefs.TargetKey, Package.TargetVariant.None.ToString()));
        Link = PlayerPrefs.GetString(Package.Prefs.UrlKey, string.Empty);
        Html = PlayerPrefs.GetString(Package.Prefs.HtmlKey, string.Empty);
    }

    public static void SavePlayerPrefs()
    {
        PlayerPrefs.SetString(Package.Prefs.CampaignKey, Campaign);
        PlayerPrefs.SetInt(Package.Prefs.FirstLaunchKey, IsFirstLaunch ? 1 : 0);
        PlayerPrefs.SetInt(Package.Prefs.ErrorReceivedKey, IsErrorReceived ? 1 : 0);
        PlayerPrefs.SetString(Package.Prefs.TargetKey, CurrentVariant.ToString());
        PlayerPrefs.SetString(Package.Prefs.UrlKey, Link);
        PlayerPrefs.SetString(Package.Prefs.HtmlKey, Html);
    }

    private static bool GetFirstLaunch()
    {
        bool isFirstLaunch = false;

#if PLATFORM_ANDROID && !UNITY_EDITOR
        AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
        AndroidJavaObject sharedPrefs = currentActivity.Call<AndroidJavaObject>("getSharedPreferences", Package.Prefs.PrefsName, 0);

        isFirstLaunch = sharedPrefs.Call<bool>("getBoolean", Package.Prefs.FirstLaunchKey, true);

        if (isFirstLaunch)
        {
            AndroidJavaObject editor = sharedPrefs.Call<AndroidJavaObject>("edit");
            editor.Call<AndroidJavaObject>("putBoolean", Package.Prefs.FirstLaunchKey, false);
            editor.Call("apply");
        }

        if (PreferencesContainer.DataInstance.Logs) Debug.Log("Android isFirstLaunch: " + isFirstLaunch);
#else

        isFirstLaunch = !PlayerPrefs.HasKey(Package.Prefs.FirstLaunchKey);

        if (PreferencesContainer.DataInstance.Logs) Debug.Log("isFirstLaunch: " + isFirstLaunch);
#endif

        return isFirstLaunch;
    }

    private static BatteryStatus _batteryStatus;
    private static string _systemLanguage;
    private static float _batteryLevel;
    private static string _operatingSystem;
    private static string _deviceModel;
    private static string _uniqueIdentifier;
    private static string _orientation;
    private static float _dpi;
    private static string _version;
    private static string _build;

    public static BatteryStatus BatteryStatus { get => _batteryStatus; set => _batteryStatus = value; }
    public static string UniqueIdentifier { get => _uniqueIdentifier; set => _uniqueIdentifier = value; }
    public static string DeviceModel { get => _deviceModel; set => _deviceModel = value; }
    public static string OperatingSystem { get => _operatingSystem; set => _operatingSystem = value; }
    public static float BatteryLevel { get => Application.platform == RuntimePlatform.OSXEditor ? _batteryLevel * 0.9f : _batteryLevel; set => _batteryLevel = value; }
    public static string SystemLanguage { get => _systemLanguage; set => _systemLanguage = value; }
    public static string Orientation { get => _orientation; set => _orientation = value; }
    public static float DPI { get => _dpi; set => _dpi = value; }
    public static string AppVersion { get => _version; set => _version = value; }
    public static string Build { get => _build; set => _build = value; }

    private static string _campaign = string.Empty;
    private static int _isFirstLaunch = 1;
    private static int _isErrorLaunch = 0;
    private static Package.TargetVariant _currentVariant = Package.TargetVariant.None;
    private static string _link = string.Empty;
    private static string _html;

    public static string Campaign { get => _campaign; set => _campaign = value; }

    public static bool IsFirstLaunch { get => _isFirstLaunch == 1; set => _isFirstLaunch = value ? 1 : 0; }

    public static bool IsErrorReceived { get => _isErrorLaunch == 1; set => _isErrorLaunch = value ? 1 : 0; }

    public static Package.TargetVariant CurrentVariant { get => _currentVariant; set => _currentVariant = value; }

    public static string Link { get => _link; set => _link = value; }

    public static string Html { get => _html; set => _html = value; }

    static void OnAssetLoaded(AsyncOperation operation)
    {
        Debug.Log($"OnAssetLoaded");
        if (operation is ResourceRequest request)
        {
            Debug.Log($"operation is ResourceRequest");
            PreferencesContainer loadedData = request.asset as PreferencesContainer;
            if (loadedData != null)
            {
                Debug.Log("Asset loaded successfully: " + loadedData.name);
                Instance = loadedData;
                // Do something with the loaded asset
            }
            else
            {
                Debug.LogError("Failed to load asset or asset is not a PreferencesContainer.");
            }
        }
    }
}

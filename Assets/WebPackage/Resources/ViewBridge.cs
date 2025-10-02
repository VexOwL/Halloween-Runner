using UnityEngine;

/// <summary>
/// Класс выступающий мостом между C# и Kotlin. Позволяет открывать WebView, при этом запуская новое Activity
/// (это значит что сцену для View создавать не нужно, достаточно вызвать метод SwitchActivity).
/// </summary>
public static class ViewBridge
{
    private const string ToolsEntryPointPath = "com.example.custom.Plugin";
    
    private static AndroidJavaObject _toolsInstance;
    
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        #if UNITY_ANDROID && !UNITY_EDITOR
        _toolsInstance = PluginInitializer.GetNativeClass(ToolsEntryPointPath);
        _toolsInstance.CallStatic("RecieveUnityActivity", PluginInitializer.Activity);
        #endif  
    }

    public static bool IsUSBConnected()
    {
        if (_toolsInstance == null)
            //return SystemInfo.batteryStatus == BatteryStatus.Charging;
            return InitBeforeSplashScreen.BatteryStatus == BatteryStatus.Charging;
        
        return _toolsInstance.Call<bool>("IsUSBConnected");
    }
    

    public static void Toast(string msg)
    {
        _toolsInstance?.Call("Toast", msg);
    }
    
    private static class PluginInitializer
    {
        private static AndroidJavaClass UnityPlayer => new("com.unity3d.player.UnityPlayer");
        private static AndroidJavaObject _activity => UnityPlayer.GetStatic<AndroidJavaObject>("currentActivity");

        public static AndroidJavaObject Activity => _activity;

        public static AndroidJavaObject GetNativeClass(string path)
        {
            return new AndroidJavaObject(path);
        }

        public static AndroidJavaObject GetNativeClass(string path, params object[] args)
        {
            return new AndroidJavaObject(path, args);
        }
    }
}


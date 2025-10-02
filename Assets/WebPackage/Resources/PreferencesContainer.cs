using System;
using System.Globalization;
using UnityEngine;
using WebPackage.Resources;
using WebPackage.Scripts.Core;

[CreateAssetMenu(menuName = "Data/App Preferences", fileName = "New Preferences"), ]
public class PreferencesContainer : ScriptableObject, IPreferencesContainer
{
    //private static PreferencesContainer Instance => Resources.Load<PreferencesContainer>(Package.Resources.Preferences);

    //public static IPreferencesContainer DataInstance => Instance;
    public static IPreferencesContainer DataInstance => InitBeforeSplashScreen.Instance;
    
    [field: SerializeField] public string Identifier { get; set; }
    [field: SerializeField] public string Host { get; set; }
    [field: SerializeField] public ScreenOrientation Orientation { get; set; }
    [field: SerializeField] public string AppsFlyerDevKey { get; set; }
    [field: SerializeField] public string OneSignalKey { get; set; }
    [field: SerializeField] public string LaunchDate { get; set; }
    [field: SerializeField] public bool Logs { get; set; }
    [field: SerializeField] public bool LoaderOnStart { get; set; }
    [field: SerializeField] public bool MMP { get; set; }
    
    [HideInInspector, Min(2)] public int _daysCount = 2;
    public static bool IsComplete => !string.IsNullOrEmpty(DataInstance.Identifier) && !string.IsNullOrEmpty(DataInstance.Host);

    private void OnValidate()
    {
        if (!string.IsNullOrEmpty(Host) && !Host.Contains("https://"))
        {
            Host = "https://" + Host;
            
            Debug.LogWarning("Host should start with 'https://'. Scheme added automatically. \n" + Host);
        }
    }

#if UNITY_EDITOR
    public void SetLaunchDate(int daysCount)
    {
        LaunchDate = DateTime.Now.AddDays(daysCount).ToString(CultureInfo.InvariantCulture);
        Debug.Log($"<color=#88BF2E><b>Timer set to {LaunchDate}</b></color>");
    }

    public void ResetLaunchDate()
    {
        LaunchDate = DateTime.MinValue.ToString(CultureInfo.InvariantCulture);
        Debug.Log($"<color=#88BF2E><b>Timer set to {LaunchDate}</b></color>");
    }
#endif

    public async void CheckHost()
    {
        var result = await Request.SendTest(Host);

        if (string.IsNullOrWhiteSpace(Identifier))
        {
            Debug.Log($"<color=#FF0000><b>Необходимо указать корректный identifier приложения. {result.error}</b></color>");
            return;
        }

        Debug.Log(result.statusCode switch
        {
            200 => $"<color=#88BF2E><b>Хост работает</b> Success: {result.success}; {result.error}</color>",
            404 => $"<color=#FF0000><b>Хост отвалился, пиши Кате. Ошибка: {result.error}</b></color>",
            403 => $"<color=#FF0000><b>Вероятно приложение на модерации, если это так, любой запрос будет отклонен. Ошибка: {result.error}</b></color>",
            _ => "Unhandled error (Вероятно ошибка в теле запроса, обратитесь к тестировщику или бэкендеру для того чтобы узнать приходило ли оповещение в aso_admin_problems)"
        });
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
    private void SetOrientation()
    {
        Screen.orientation = Orientation;
    }
}

public interface IPreferencesContainer
{
    public string Identifier { get; set; }
    public string Host { get; set; }
    public ScreenOrientation Orientation { get; set; }
    public string LaunchDate { get; set; }
    public string AppsFlyerDevKey { get; set; }
    public string OneSignalKey { get; set; }
    public bool Logs { get; set; }
    public bool LoaderOnStart { get; set; }
    public bool MMP { get; set; }
}
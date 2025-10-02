using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;
using UnityEngine;

public class BuildValidator : IPreprocessBuildWithReport
{
    private bool _isViewSceneExist;
    
    public int callbackOrder => 0;

    public void OnPreprocessBuild(BuildReport report)
    {
        Application.targetFrameRate = 120;
        
        foreach (var scene in EditorBuildSettings.scenes)
        {
            if (scene.path.Contains("WebPackage/Scenes/View"))
                _isViewSceneExist = true;
        }
        
        if (!_isViewSceneExist)
            throw new BuildFailedException($"Сцена View не добавлена. Билд отменен.");
        
        if (!PreferencesContainer.IsComplete)
            throw new BuildFailedException($"Не заполнены, либо не обновлены поля в {typeof(PreferencesContainer)}. Билд отменен.");

        if (!PreferencesContainer.DataInstance.Host.StartsWith("https://"))
            throw new BuildFailedException($"Отсутствует https:// протокол для поля Host в {typeof(PreferencesContainer)}. Билд отменен.");
    }
    
    [PostProcessBuild]
    public static void OnPostProcessBuild(BuildTarget buildTarget, string path)
    {
        if (buildTarget != BuildTarget.iOS) return;
        
        string plistPath = path + "/Info.plist";
        var plist = new PlistDocument();
        plist.ReadFromFile(plistPath);

        var rootDict = plist.root;
        var schemes = rootDict.CreateArray("LSApplicationQueriesSchemes");
        schemes.AddString("instagram");
        schemes.AddString("vk");
        schemes.AddString("vkontakte");
        schemes.AddString("tg");
        schemes.AddString("youtube");

        plist.WriteToFile(plistPath);
    }
}

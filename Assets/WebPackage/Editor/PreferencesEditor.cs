using System;
using UnityEditor;
using UnityEngine;

namespace WebPackage.Scripts.Editor
{
    [CustomEditor(typeof(PreferencesContainer))]
    public class PreferencesEditor : UnityEditor.Editor
    {
        private static PreferencesContainer _preferencesContainer;
        private string _appName;
        private Platform _appPlatform;

        private string _username;
        private string _password;
        private string _accessToken;
        
        private int _selectedToolbarIndex;
        private bool _inProcess;

        private string[] _toolbarOptions = { "Preferences", "SDK" };

        private bool _appsFlyer => AssetDatabase.IsValidFolder("Assets/AppsFlyer");
        private bool _firebase => AssetDatabase.IsValidFolder("Assets/Firebase") && 
                                  AssetDatabase.IsValidFolder("Assets/Editor Default Resources") &&
                                  AssetDatabase.IsValidFolder("Assets/Plugins/iOS/Firebase") &&
                                  AssetDatabase.IsValidFolder("Assets/Plugins/tvOS/Firebase");
        
        public void OnEnable()
        {
            _preferencesContainer = target as PreferencesContainer;

            EnableSymbol("AppsFlyer", _appsFlyer);
            EnableSymbol("Firebase", _firebase);
        }

        private void OnDisable()
        {
            EnableSymbol("AppsFlyer", _appsFlyer);
            EnableSymbol("Firebase", _firebase);
        }

        public override void OnInspectorGUI()
        {
            EditorGUI.BeginChangeCheck();
            
            if (!_appsFlyer && !_firebase)
                _toolbarOptions = new []{ "Preferences" };
            
            _selectedToolbarIndex = GUILayout.Toolbar(_selectedToolbarIndex, _toolbarOptions);
            
            switch (_selectedToolbarIndex)
            {
                case 0:
                    DrawPreferencesFields();
                    break;
                case 1:
                    DrawSDK();
                    break;
            }

            if (!EditorGUI.EndChangeCheck()) return;
            
            EditorUtility.SetDirty(_preferencesContainer);
            EditorApplication.delayCall += AssetDatabase.SaveAssets;
        }

        private void DrawSDK()
        {
            if (_appsFlyer)
                if (GUILayout.Button("Delete appsFlyer"))
                {
                    AssetDatabase.DeleteAsset("Assets/AppsFlyer");
                    AssetDatabase.SaveAssets();
                    AssetDatabase.Refresh();
                    EnableSymbol("AppsFlyer", _appsFlyer);
                    if (EditorApplication.isCompiling)
                        return;
                }
            
            if (_firebase)
                if (GUILayout.Button("Delete firebase"))
                {
                    AssetDatabase.DeleteAsset("Assets/Firebase");
                    AssetDatabase.DeleteAsset("Assets/Editor Default Resources");
                    AssetDatabase.DeleteAsset("Assets/Plugins/iOS/Firebase");
                    AssetDatabase.DeleteAsset("Assets/Plugins/tvOS/Firebase");
                    AssetDatabase.SaveAssets();
                    AssetDatabase.Refresh();
                    EnableSymbol("Firebase", _firebase);
                    if (EditorApplication.isCompiling)
                        return;
                }
        }

        private void DrawPreferencesFields()
        {
            GUILayout.Label("Required fields", new GUIStyle()
            {
                normal = new GUIStyleState() { textColor = Color.white },
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            });

            _preferencesContainer.Identifier = EditorGUILayout.TextField("Identifier", _preferencesContainer.Identifier);
            _preferencesContainer.Host = EditorGUILayout.TextField("Host", _preferencesContainer.Host);
            _preferencesContainer.Orientation =
                (ScreenOrientation)EditorGUILayout.EnumPopup("Screen orientation", _preferencesContainer.Orientation);

            GUILayout.Space(10);

            DrawTimerButtons();

            GUILayout.Space(10);

            EditorGUILayout.Separator();
            GUILayout.Label("Optional fields", new GUIStyle
            {
                normal = new GUIStyleState() { textColor = Color.white },
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            });
            _preferencesContainer.AppsFlyerDevKey = EditorGUILayout.TextField("AppsFlyer key", _preferencesContainer.AppsFlyerDevKey);
            _preferencesContainer.OneSignalKey = EditorGUILayout.TextField("OneSignal key", _preferencesContainer.OneSignalKey);

            GUILayout.Space(10);

            //_preferencesContainer.MMP = EditorGUILayout.Toggle("MMP", _preferencesContainer.MMP);
            _preferencesContainer.Logs = EditorGUILayout.Toggle("Logs", _preferencesContainer.Logs);
            _preferencesContainer.LoaderOnStart = EditorGUILayout.Toggle("Loader on start", _preferencesContainer.LoaderOnStart);
        }
        
        private void DrawTimerButtons()
        {
            _preferencesContainer._daysCount = EditorGUILayout.IntSlider("Days count", _preferencesContainer._daysCount, 2, 10);
            
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Setup timer"))
            {
                _preferencesContainer.SetLaunchDate(_preferencesContainer._daysCount);
                AssetDatabase.SaveAssets();
            }
            
            GUILayout.Space(10);
            
            if (GUILayout.Button("Reset timer"))
            {
                _preferencesContainer.ResetLaunchDate();
                AssetDatabase.SaveAssets();
            }
            GUILayout.EndHorizontal();
        }

        private void DrawAdminFields()
        {
            if (string.IsNullOrWhiteSpace(_accessToken))
            {
                DrawAuthorizationFields();
                return;
            }
            
            GUILayout.BeginVertical();
            GUILayout.BeginHorizontal();
            GUILayout.Label("App Name", new GUIStyle()
            {
                normal = new GUIStyleState { textColor = new Color(0.5f, 0.86f, 0.5f) },
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleLeft
            });
            GUILayout.Label("App platform", new GUIStyle()
            {
                normal = new GUIStyleState { textColor = new Color(0.5f, 0.86f, 0.5f) },
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleLeft
            });
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            _appName = GUILayout.TextField(_appName, GUILayout.MaxWidth(150f));
            GUILayout.Space(10);
            _appPlatform = (Platform)EditorGUILayout.EnumPopup(_appPlatform);
            GUILayout.EndHorizontal();
            GUILayout.EndVertical();

            if (string.IsNullOrWhiteSpace(_appName) || string.IsNullOrWhiteSpace(_appPlatform.ToString())) return;
            if (!GUILayout.Button("Create app in PL ASO Admin")) return;
            
            EditorApplication.delayCall += () => {
                if (_inProcess) return;
        
                if (string.IsNullOrWhiteSpace(_preferencesContainer.Identifier) || string.IsNullOrWhiteSpace(_preferencesContainer.Host))
                    Debug.LogError("Required fields are missing, check app identifier or host");
                else
                    CreateAppInAdminPanel(_preferencesContainer.Identifier);
            };
        }

        private void DrawToolsFields()
        {
            if (GUILayout.Button("Check host"))
                _preferencesContainer.CheckHost();
        }

        private void DrawAuthorizationFields()
        {
            GUILayout.BeginVertical();
            GUILayout.BeginHorizontal();
            GUILayout.Label("Username", new GUIStyle()
            {
                normal = new GUIStyleState { textColor = new Color(0.5f, 0.86f, 0.5f) },
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            });
            GUILayout.Label("Password", new GUIStyle()
            {
                normal = new GUIStyleState { textColor = new Color(0.5f, 0.86f, 0.5f) },
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            });
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            _username = GUILayout.TextField(_username, GUILayout.MaxWidth(200f));
            GUILayout.Space(10);
            _password = GUILayout.TextField(_password, GUILayout.MaxWidth(200f));
            GUILayout.EndHorizontal();
            GUILayout.EndVertical();

            if (_inProcess)
            {
                GUILayout.Label("Authorization in progress");
                return;
            }
            if (GUILayout.Button("Authorize"))
                GetAccessToken();
        }
    

        private async void GetAccessToken()
        {
            _inProcess = true;
            string token = await AdminPL.GetAccessTokenAsync(_username, _password);
            
            EditorApplication.delayCall += () => {
                _accessToken = token;
                _inProcess = false;
                Repaint();
            };
        }

        private async void CreateAppInAdminPanel(string identifier)
        {
            _inProcess = true;
            var addAppOperation = await AdminPL.AddAppToAdminPanel(_appName, identifier, _preferencesContainer.Host, _appPlatform, _accessToken);
    
            EditorApplication.delayCall += () => {
                _inProcess = false;
                Debug.Log(addAppOperation.Message);
                Repaint();
            };
        }
        
        private static void EnableSymbol(string symbol, bool enabled)
        {
            string defines = PlayerSettings.GetScriptingDefineSymbolsForGroup(BuildPipeline.GetBuildTargetGroup(EditorUserBuildSettings.activeBuildTarget));
            
            switch (enabled)
            {
                case true when !defines.Contains(symbol):
                    PlayerSettings.SetScriptingDefineSymbolsForGroup(
                        BuildPipeline.GetBuildTargetGroup(EditorUserBuildSettings.activeBuildTarget),
                        defines + $";{symbol}");
                    break;
                
                case false when defines.Contains(symbol):
                    PlayerSettings.SetScriptingDefineSymbolsForGroup(BuildPipeline.GetBuildTargetGroup(EditorUserBuildSettings.activeBuildTarget), defines.Replace($";{symbol}", ""));
                    break;
            }
        }
    }
}
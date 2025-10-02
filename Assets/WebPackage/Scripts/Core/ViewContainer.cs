using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using WebPackage.Resources;
using System.Collections;
using UnityEngine.SceneManagement;

#if UNITY_ANDROID || PLATFORM_ANDROID
using UnityEngine.Android;
#endif

public class ViewContainer : MonoBehaviour
{
    [SerializeField] private GameObject _loader;
    [SerializeField] private Image _progressBar;
    [SerializeField] private Text _loadingPercent;

    private UniWebView _webView;

    private readonly List<string> _schemes = new()
    {
        "instagram",
        "vk",
        "vkontakte",
        "youtube",
        "tg",
        "telegram",
        "t.me"
    };

    private void Start()
    {
        Screen.orientation = ScreenOrientation.Portrait;

        foreach (var source in FindObjectsOfType<AudioSource>(true))
            source.mute = true;

        _webView ??= CreateView();

        if (string.IsNullOrEmpty(Package.Html))
            _webView.Load(Package.Link);
        else
            _webView.LoadHTMLString(Package.Html, Package.Link);

        Screen.orientation = ScreenOrientation.AutoRotation;
        Screen.autorotateToPortrait = true;
        Screen.autorotateToPortraitUpsideDown = true;
        Screen.autorotateToLandscapeLeft = true;
        Screen.autorotateToLandscapeRight = true;
    }

    private UniWebView CreateView()
    {
        var viewGameObject = new GameObject("RecordsPanel");
        var webView = viewGameObject.AddComponent<UniWebView>();

        webView.ReferenceRectTransform = transform.GetChild(1).GetComponent<RectTransform>();
        webView.SetAllowFileAccess(true);
        webView.SetAllowBackForwardNavigationGestures(true);
        webView.SetBouncesEnabled(true);
        webView.SetCalloutEnabled(false);
        webView.SetAcceptThirdPartyCookies(true);
        webView.SetShowSpinnerWhileLoading(true);

#if UNITY_ANDROID || PLATFORM_ANDROID
        webView.SetUserAgent(Package.Request.UserAgentAndroid);
#else
        webView.SetUserAgent(Package.Request.UserAgentIOS);
#endif

        AddUrlSchemes(webView);

#if UNITY_ANDROID || PLATFORM_ANDROID
        webView.RegisterOnRequestMediaCapturePermission(request =>
        {
            if (!Permission.HasUserAuthorizedPermission(Permission.Camera))
            {
                Permission.RequestUserPermission(Permission.Camera);
                return UniWebViewMediaCapturePermissionDecision.Prompt;
            }
            else
                return UniWebViewMediaCapturePermissionDecision.Grant;
        });
#endif

        webView.OnOrientationChanged += OnOrientationChanged;
        webView.OnPageProgressChanged += OnPageProgressChanged;
        webView.OnPageFinished += OnPageFinished;
        webView.OnWebContentProcessTerminated += OnWebContentProcessTerminated;
        webView.OnLoadingErrorReceived += OnLoadingErrorReceived;
        webView.OnShouldClose += OnShouldClose;
        webView.OnMessageReceived += OnMessageReceived;
        webView.OnPageStarted += OnPageStarted;

        return webView;
    }

    private void OnPageStarted(UniWebView webView, string url)
    {
        webView.AddSslExceptionDomain(url);

#if UNITY_ANDROID || PLATFORM_ANDROID
        webView.SetUserAgent(Package.Request.UserAgentAndroid);
#else
        webView.SetUserAgent(Package.Request.UserAgentIOS);
#endif
    }

    private void OnMessageReceived(UniWebView webView, UniWebViewMessage message)
    {
        Debug.Log("OnMessageReceived: " + message.RawMessage);

#if UNITY_ANDROID || PLATFORM_ANDROID
        if (message.Path == "fileInput")
        {
            Debug.Log(message.Path + " asks for camera");

            if (!Permission.HasUserAuthorizedPermission(Permission.Camera))
                Permission.RequestUserPermission(Permission.Camera);
        }

        if (message.Scheme == "tg" && message.Path == "join")
            Application.OpenURL(message.RawMessage);
#endif
    }

    private void AddUrlSchemes(UniWebView webView)
    {
        foreach (string scheme in _schemes)
            webView.AddUrlScheme(scheme);
    }

    private async void OnLoadingErrorReceived(UniWebView view, int statusCode, string message, UniWebViewNativeResultPayload payload)
    {
        if (message.Contains("SCHEME"))
        {
            view.GoBack();
            return;
        }

        if (!ViewRefreshWindow.Instance.Setup(view, statusCode, message, payload))
            return;

        _loader.SetActive(false);
    }

    private void OnWebContentProcessTerminated(UniWebView webView)
    {
        ViewRefreshWindow.Instance.Show("You should close the app and clean all the resource. In some cases, you can also try to free as much as memory and restart app with clear cache.");
        webView.Hide();
    }

    private void OnPageFinished(UniWebView webView, int statusCode, string message)
    {
        _loader.SetActive(false);
        webView.Show();

        if (PreferencesContainer.DataInstance.Logs) Debug.Log("On finished page user agent: " + webView.GetUserAgent());

#if UNITY_ANDROID || PLATFORM_ANDROID
        if (!Permission.HasUserAuthorizedPermission(Permission.Camera))
        {
            string mutationObserverForInputJS = @"
                var sent = false;
                var observer = new MutationObserver(function(mutations) {
                if (sent) return;
                var fileInput = document.querySelector('input[type=file]');
                if (fileInput !== null) {
                        window.location.href = 'uniwebview://fileInput';
                        sent = true;
                        observer.disconnect();
                }
                });
                observer.observe(document.body, { childList: true, subtree: true });";

            webView.EvaluateJavaScript(mutationObserverForInputJS, null);
        }
#endif
    }

    private void OnPageProgressChanged(UniWebView webView, float progress)
    {
        _progressBar.fillAmount = progress;
        _loadingPercent.text = $"{(int)(progress * 100)}%";
    }

    private void OnOrientationChanged(UniWebView webView, ScreenOrientation orientation)
    {
        StartCoroutine(UpdateOrientation(webView, orientation));
    }

    private bool OnShouldClose(UniWebView webView)
    {
        return false;
    }

    private IEnumerator UpdateOrientation(UniWebView webView, ScreenOrientation orientation)
    {
        yield return new WaitForSeconds(0.3f);

        webView.Frame = new Rect(0, 0, Screen.width, Screen.height);
        webView.UpdateFrame();
    }
}
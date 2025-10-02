using UnityEngine;
using UnityEngine.UI;
using WebPackage.Resources;
using WebPackage.Scripts.Core;

public class ViewRefreshWindow : MonoBehaviour
{
    public static ViewRefreshWindow Instance { get; private set; }
    
    [SerializeField] private Button _refreshButton;

    [Header("Error message")]
    [SerializeField] private Text _messageTitle;
    [SerializeField] private Text _messageError;
    [SerializeField] private Text _messageDetails;

    private string _errorMessage;
    private UniWebView _webView;
    
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else 
            Destroy(gameObject);
        
        _refreshButton.onClick.AddListener(SendError);
        
        gameObject.SetActive(false);
    }

    public bool Setup(UniWebView webView, int errorCode, string errorMessage, UniWebViewNativeResultPayload payload)
    {
        // !errorMessage.Contains("SSL") && !errorMessage.Contains("CLEARTEXT") && !errorMessage.Contains("certificate") 
        
        if (!errorMessage.Contains("CLEARTEXT") && errorCode / 100 != 4 && errorCode / 100 != 5) return false;
        
        _errorMessage = errorMessage + $" {webView.Url}";

        if (errorCode != -1202)
            ValidateContent(errorCode);
        
        gameObject.SetActive(true);
        _webView = webView;
        webView.Hide();

        return true;
    }

    public void Show(string message)
    {
        _refreshButton.gameObject.SetActive(false);
        gameObject.SetActive(true);
    }

    private void ValidateContent(int errorCode)
    {
        _messageTitle.text = "Something went wrong";
        _messageError.text = errorCode.ToString();
        _messageDetails.text = !Package.IsErrorReceived ? "Click the button below to send us the error details." : "Our team is currently working on a solution, try again soon.";

        _refreshButton.gameObject.SetActive(!Package.IsErrorReceived);
    }
    
    private async void SendError()
    {
        _refreshButton.gameObject.SetActive(false);
        var adminResult = await Request.SendDefault(PreferencesContainer.DataInstance.Host);
        var pingResult = await Request.SendPing(adminResult.url);
        
        Package.IsErrorReceived = !pingResult.success;
        
        if (pingResult.success)
            _webView.Load(pingResult.url);
        else
        {
            await Request.SendError(PreferencesContainer.DataInstance.Host, _errorMessage);
            ValidateContent(-1);
        }
    }
}

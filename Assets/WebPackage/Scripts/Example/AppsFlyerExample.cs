namespace WebPackage.Scripts.Example
{
    // public class AppsFlyerObjectScript : MonoBehaviour , IAppsFlyerConversionData
    // {
    //
    //      // These fields are set from the editor so do not modify!
    //      //******************************//
    //      public string devKey;
    //      public string appID;
    //      public string UWPAppID;
    //      public string macOSAppID;
    //      public bool isDebug;
    //      public bool getConversionData;
    //      //******************************//
    //     
    //      void Start()
    //      {
    //          AppsFlyer.setHost("appsflyersdk.com", "");
    //          // These fields are set from the editor so do not modify!
    //          //******************************//
    //          AppsFlyer.setIsDebug(isDebug);
    //          #if UNITY_WSA_10_0 && !UNITY_EDITOR
    //              AppsFlyer.initSDK(devKey, UWPAppID, getConversionData ? this : null);
    //          #elif UNITY_STANDALONE_OSX && !UNITY_EDITOR
    //              AppsFlyer.initSDK(devKey, macOSAppID, getConversionData ? this : null);
    //          #else
    //          AppsFlyer.initSDK(devKey, appID, getConversionData ? this : null);
    //          #endif
    //          //******************************/
    //      
    //          AppsFlyer.startSDK();
    //      }
    //     
    //      // Mark AppsFlyer CallBacks
    //      public void onConversionDataSuccess(string conversionData)
    //      {
    //          AppsFlyer.AFLog("didReceiveConversionData", conversionData);
    //          var conversionDataDictionary = AppsFlyer.CallbackStringToDictionary(conversionData);
    //          conversionDataDictionary.Add("appsFlyer_id", AppsFlyer.getAppsFlyerId());
    //          Package.Campaign = conversionDataDictionary.TryGetValue(Package.Prefs.CampaignKey, out object campaignValue)
    //              ? campaignValue.ToString()
    //              : string.Empty;
    //          Package.AppsFlyerConversion = conversionDataDictionary;
    //      }
    //     
    //      public void onConversionDataFail(string error)
    //      {
    //          AppsFlyer.AFLog("didReceiveConversionDataWithError", error);
    //      }
    //     
    //      public void onAppOpenAttribution(string attributionData)
    //      {
    //          AppsFlyer.AFLog("onAppOpenAttribution", attributionData);
    //      }
    //     
    //      public void onAppOpenAttributionFailure(string error)
    //      {
    //          AppsFlyer.AFLog("onAppOpenAttributionFailure", error);
    //      } 
    // }
}
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Security.Authentication;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using UnityEngine;
using WebPackage.Resources; // если не используется - не удалять!
using WebPackage.Resources.Data;

namespace WebPackage.Scripts.Core
{
    public static class Request
    {
        public static async Task<ResponseBody> SendTest(string url)
        {
            var dict = RequestBody.TestRequest().ToDictionary();
            string json = Google.MiniJSON.Json.Serialize(dict);
            return await Send(url, json);
        }

        public static async Task<ResponseBody> SendTest(string url, string app)
        {
            string json = Google.MiniJSON.Json.Serialize(RequestBody.TestRequest(app).ToDictionary());
            return await Send(url, json);
        }

        public static async Task<ResponseBody> SendError(string url, string error)
        {
            string json = Google.MiniJSON.Json.Serialize(RequestBody.ErrorRequest(error).ToDictionary());
            return await Send(url, json);
        }


        //[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
        public static async Task<ResponseBody> SendDefault(string url)
        {
            if (PreferencesContainer.DataInstance.Logs) Debug.Log($"Request - Send default url: {url}");
            var requestBody = RequestBody.Default();

            var temp = requestBody.sdk;

#if AppsFlyer && !UNITY_EDITOR
            if (PreferencesContainer.DataInstance.Logs) Debug.Log($"Request - AppsFlyer");

            while (Package.AppsFlyerConversion == null)
            {
                if (Package.AppsFlyerErrorReceived != null)
                {
                    Package.AppsFlyerConversion = new Dictionary<string, object> { { "error", Package.AppsFlyerErrorReceived } };
                }

                await Task.Yield();
            }
            
            AppsFlyerSDK.AppsFlyer.setCustomerUserId(SystemInfo.deviceUniqueIdentifier);
            var appsFlyerData = Package.AppsFlyerConversion;
            
            temp.appsFlyerSdk = appsFlyerData;
            requestBody.sdk = temp;
#endif

#if Firebase && !UNITY_EDITOR
            if (PreferencesContainer.DataInstance.Logs) Debug.Log($"Request - Firebase");

            Firebase.Analytics.FirebaseAnalytics.SetUserId(InitBeforeSplashScreen.UniqueIdentifier);
            
            var firebaseData = new Dictionary<string, object>
            {
                { "firebase_id", await Firebase.Analytics.FirebaseAnalytics.GetAnalyticsInstanceIdAsync() },
            };
            
            temp.firebaseSdk = firebaseData;
            requestBody.sdk = temp;
#endif

            // #region Facebook (Remove if unused)
            //
            // var facebookData = new Dictionary<string, object>
            // {
            //     { "facebook_id", Facebook.FB.AppId },
            // };
            //
            // temp.facebookSdk = facebookData;
            // requestBody.sdk = temp;
            //
            // #endregion

            var dict = requestBody.ToDictionary();

            string json = Google.MiniJSON.Json.Serialize(dict);

            if (PreferencesContainer.DataInstance.Logs) Debug.Log($"Request sent - json:\n{json}");

            return await Send(url, json);
        }

        public static async Task<ResponseBody> SendRepeat(string url)
        {
            var dict = RequestBody.RepeatRequest().ToDictionary();

            string json = Google.MiniJSON.Json.Serialize(dict);
            return await Send(url, json);
        }

        //[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
        public static async Task<PingBody> SendPing(string url)
        {
            if (PreferencesContainer.DataInstance.Logs) Debug.Log($"Request - SendPing url: {url}");

            string currentUrl = url;
            string htmlContent = string.Empty;
            bool loadWithHtmlContent = false;
            HttpResponseMessage result = null;

            using var client = new HttpClient(new HttpClientHandler
            {
                SslProtocols = SslProtocols.Tls12,
                AllowAutoRedirect = false
            });

            while (true)
            {
                try
                {
                    result = await client.GetAsync(currentUrl);
                    if (PreferencesContainer.DataInstance.Logs) Debug.Log($"Request - get async client result {currentUrl}");

                    if (result.IsSuccessStatusCode || (int)result.StatusCode is < 400 and >= 300)
                    {
                        htmlContent = await result.Content.ReadAsStringAsync();

                        if (TryGetRedirect(result, out string redirect))
                        {
                            currentUrl = redirect;
                            continue; // Отправляем новый запрос на новую URL
                        }

                        if (TryExtractRedirectUrlInHtml(htmlContent, out string newUrl))
                        {
                            loadWithHtmlContent = true;
                            currentUrl = newUrl;
                            continue; // Отправляем новый запрос на новую URL
                        }

                        return new PingBody
                        {
                            url = currentUrl,
                            html = loadWithHtmlContent ? htmlContent : string.Empty,
                            message = htmlContent,
                            statusCode = result != null ? (int)result.StatusCode : 0,
                            success = true
                        };
                    }
                    return new PingBody
                    {
                        url = currentUrl,
                        html = loadWithHtmlContent ? htmlContent : string.Empty,
                        message = htmlContent,
                        statusCode = result != null ? (int)result.StatusCode : 0,
                        success = false
                    };
                }
                catch (Exception ex)
                {
                    return new PingBody
                    {
                        url = currentUrl,
                        html = loadWithHtmlContent ? htmlContent : string.Empty,
                        message = ex.Message,
                        statusCode = result != null ? (int)result.StatusCode : 0,
                        success = false
                    };
                }
            }
        }

        private static async Task<ResponseBody> Send(string url, string json)
        {
            var client = new HttpClient();

#if UNITY_ANDROID || PLATFORM_ANDROID
            client.DefaultRequestHeaders.Add("User-Agent", Package.Request.UserAgentAndroid);
#else
            client.DefaultRequestHeaders.Add("User-Agent", Package.Request.UserAgentIOS);
#endif

            var response = await client.PostAsync(url, new StringContent(json, Encoding.UTF8, "application/json"));
            string responseBody = await response.Content.ReadAsStringAsync();

            var result =
                ResponseBody.ConvertFromDictionary(Google.MiniJSON.Json.Deserialize(responseBody) as Dictionary<string, object>);

            result.statusCode = (int)response.StatusCode;

            return result;
        }

        private static bool TryExtractRedirectUrlInHtml(string html, out string redirectUrl)
        {
            redirectUrl = string.Empty;

            var jsMatch = Regex.Match(html, @"let url = '(.*?)';");
            if (!jsMatch.Success) return false;

            redirectUrl = jsMatch.Groups[1].Value;
            return true;
        }

        private static bool TryGetRedirect(HttpResponseMessage response, out string redirectUrl)
        {
            redirectUrl = string.Empty;

            if ((int)response.StatusCode is < 300 or >= 400)
                return false;

            string newUrl = response.Headers.Location.AbsoluteUri;

            if (string.IsNullOrEmpty(newUrl))
                return false;

            redirectUrl = newUrl;
            return true;
        }
    }
}

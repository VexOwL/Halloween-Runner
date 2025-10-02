using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using AFMiniJSON;

namespace WebPackage.Scripts.Editor
{
    public static class AdminPL
    {
        public static async Task<OperationResult> AddAppToAdminPanel(string appName, string identifier, string host, Platform platform, string accessToken)
        {
            var operationResult = await IsAppInAdminPanel(identifier, accessToken);
            
            if (operationResult.Success) 
                return new OperationResult(false, operationResult.Message);
            
            var form = new WWWForm();
            form.AddField("app", appName);
            form.AddField("package", identifier);
            form.AddField("host", host);
            form.AddField("platform", platform.ToString());
            form.AddField("status", "in_develop");
        
            using var request = UnityWebRequest.Post("https://backend.plasoadmin.pro/api/create-app/", form);
            request.SetRequestHeader("Authorization", "Bearer " + accessToken);
            request.SendWebRequest();

            while (!request.isDone)
                await Task.Yield();

            return request.result == UnityWebRequest.Result.Success ? 
                new OperationResult(true, "<color=#27BC15>App created successfully.</color>") : 
                new OperationResult(false, request.error);
        }
        
        private static async Task<OperationResult> IsAppInAdminPanel(string identifier, string accessToken)
        {
            var request = UnityWebRequest.Get($"https://backend.plasoadmin.pro/api/apps/?search={identifier}");
            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader("Authorization", "Bearer " + accessToken);

            request.SendWebRequest();
            
            while (!request.isDone)
                await Task.Yield();
            
            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(request.error);
                return new OperationResult(false, "Network Error, check your internet connection or access token.");
            }
            
            var data = Json.Deserialize(request.downloadHandler.text) as Dictionary<string, object>;

            if (data == null) return new OperationResult(false, "Invalid JSON");
            if (!data.TryGetValue("count", out object count)) return new OperationResult(false, "Failed <b>count</b> from server does not exist");
            
            int total = int.Parse(count.ToString());
            
            return total != 0 ?
                new OperationResult(true, "Application already exists") : 
                new OperationResult(false, "Application does not exist");
        }
        
        public static async Task<string> GetAccessTokenAsync(string username, string password)
        {
            var form = new WWWForm();
            form.AddField("username", username);
            form.AddField("password", password);

            using var request = UnityWebRequest.Post("https://backend.plasoadmin.pro/api/token/", form);
            request.SendWebRequest();

            while (!request.isDone)
                await Task.Yield();
            
            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(request.error);
                return string.Empty;
            }

            var data = Json.Deserialize(request.downloadHandler.text) as Dictionary<string, object>;
            return data["access"].ToString();
        }
    }

    public class OperationResult
    {
        public OperationResult(bool success, string message)
        {
            Success = success;
            Message = message;
        }
        
        public string Message { get; private set; }
        public bool Success { get; private set; }
    }

    public enum Platform
    {
        ios,
        android
    }
}
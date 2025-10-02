using System;
using System.Collections.Generic;

namespace WebPackage.Resources.Data
{
    [Serializable]
    public struct ResponseBody
    {
        public static ResponseBody ConvertFromDictionary(Dictionary<string, object> dictionary)
        {
            return new ResponseBody
            {
                success = dictionary.TryGetValue("success", out object successValue) && bool.Parse(successValue.ToString()),
                error = dictionary.TryGetValue("error", out object errorValue) ? errorValue.ToString() : string.Empty,
                url = dictionary.TryGetValue("url", out object urlValue) ? urlValue.ToString() : string.Empty
            };
        }
        
        public bool success;
        public int statusCode;
        public string error;
        public string url;
    }
}
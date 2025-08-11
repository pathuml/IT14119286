using System;
using System.Net;
using Newtonsoft.Json.Linq;

namespace checkFTU;

public class Class1
{
    public string URL = "http://crmservices.mobitel.lk/CRMServices/ivr/prePaidCallerType";

    public string HttpPOST(string Mobile, long CallidStr)
    {
        string text = "";
        string data = "{\"mobile\":\"" + Mobile + "\"}";
        using WebClient webClient = new WebClient();
        try
        {
            webClient.Headers[HttpRequestHeader.ContentType] = "application/json";
            text = webClient.UploadString(URL, data);
            JObject val = JObject.Parse(text);
            return ((JToken)val).Value<bool>((object)"cbcUsageFlag") ? "1" : "0";
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            return "3";
        }
    }
}

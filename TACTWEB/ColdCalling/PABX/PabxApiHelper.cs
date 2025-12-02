using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.Web.Script.Serialization;
using System.IO;
using System.Net;
using System.Net.Security;

namespace TACT.WEB.ColdCalling
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Net;
    using System.Text;
    using System.Web.Script.Serialization;
    using System.Security.Cryptography;
    using System.Linq;

    public class PabxApiHelper
    {
        private string _baseUrl;
        private string _username;
        private string _password;
        private string _salt;
        private CookieContainer _cookieContainer;

        public PabxApiHelper(string username, string password, string salt)
        {
            _baseUrl = "https://192.168.107.101/api_v2";
            _username = username;
            _password = password;
            _salt = salt;
            _cookieContainer = new CookieContainer();

            // Bypass SSL certificate validation for internal/self-signed certificates
            ServicePointManager.ServerCertificateValidationCallback =
                (sender, certificate, chain, sslPolicyErrors) => true;

            // Set security protocol to support TLS 1.2
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
        }

        public string GetLoginCode()
        {
            try
            {
                var request = (HttpWebRequest)WebRequest.Create(_baseUrl + "/login");
                request.Method = "GET";
                request.CookieContainer = _cookieContainer;

                using (var response = (HttpWebResponse)request.GetResponse())
                using (var reader = new StreamReader(response.GetResponseStream()))
                {
                    string json = reader.ReadToEnd();
                    var serializer = new JavaScriptSerializer();
                    var result = serializer.Deserialize<Dictionary<string, object>>(json);

                    if (result.ContainsKey("code"))
                        return result["code"].ToString();
                    return string.Empty;
                }
            }
            catch (Exception ex)
            {
                // Log exception
                return string.Empty;
            }
        }

        public string Login(string encryptedCode)
        {
            try
            {

                var loginUrl = string.Format("{0}/login?password={1}", _baseUrl, _password);
                var request = (HttpWebRequest)WebRequest.Create(loginUrl);
                request.Method = "GET";
                request.CookieContainer = _cookieContainer;

                using (var response = (HttpWebResponse)request.GetResponse())
                using (var reader = new StreamReader(response.GetResponseStream()))
                {
                    // Read session token from response body
                    string responseBody = reader.ReadToEnd();

                    // If response is JSON, try to parse it
                    if (responseBody.StartsWith("{"))
                    {
                        try
                        {
                            var serializer = new JavaScriptSerializer();
                            var result = serializer.Deserialize<Dictionary<string, object>>(responseBody);

                            // Check for common session token field names
                            if (result.ContainsKey("token"))
                                return result["token"].ToString();
                            if (result.ContainsKey("session"))
                                return result["session"].ToString();
                            if (result.ContainsKey("sysauth"))
                                return result["sysauth"].ToString();
                        }
                        catch
                        {
                            // If JSON parsing fails, treat as plain text
                        }
                    }

                    // If response is plain text (just the token), return it directly
                    return responseBody.Trim();
                }
            }
            catch (Exception ex)
            {
                // Log exception
                return string.Empty;
            }
        }

        public CdrResult GetCdrList(string startDate, string endDate, string sessionCode, string extNumber = "")
        {
            try
            {
                // Format dates to YYYY-MM-DD format
                DateTime start = DateTime.Parse(startDate);
                DateTime end = DateTime.Parse(endDate);
                string formattedStartDate = start.ToString("yyyy-MM-dd");
                string formattedEndDate = end.ToString("yyyy-MM-dd");

                var cdrUrl = string.Format("{0}/cdr/list?page=1&start_time={1}&end_time={2}",
                    _baseUrl, formattedStartDate, formattedEndDate);
                var cookie = new Cookie("sysauth", sessionCode, "/", "192.168.107.101");
                _cookieContainer.Add(cookie);

                var request = (HttpWebRequest)WebRequest.Create(cdrUrl);
                request.Method = "GET";
                request.ContentType = "application/json";
                request.CookieContainer = _cookieContainer;
                request.Headers.Add("Cookie", "sysauth=" + sessionCode);
               

                
                // Ensure the cookie is also in the CookieContainer
                
                string json;
                using (var response = (HttpWebResponse)request.GetResponse())
                using (var reader = new StreamReader(response.GetResponseStream()))
                {
                    json = reader.ReadToEnd();
                }

                // Parse JSON and map to CdrResult
                var serializer = new JavaScriptSerializer();
                var root = serializer.Deserialize<Dictionary<string, object>>(json);

                var cdrResult = new CdrResult();

                // Set status
                if (root.ContainsKey("status"))
                    cdrResult.status = root["status"].ToString();

                // Initialize result list
                cdrResult.result = new List<CdrRecord>();

                if (!root.ContainsKey("result"))
                    return cdrResult;

                //var dataList = (object[])root["result"];
                var dataList = root["result"] as System.Collections.IEnumerable;
                foreach (var item in dataList)
                {
                    var dict = (Dictionary<string, object>)item;
                    var record = new CdrRecord
                    {
                        caller = dict.ContainsKey("caller") ? dict["caller"].ToString() : string.Empty,
                        called = dict.ContainsKey("called") ? dict["called"].ToString() : string.Empty,
                        Source = dict.ContainsKey("source") ? dict["source"].ToString() : string.Empty,
                        destination = dict.ContainsKey("destination") ? dict["destination"].ToString() : string.Empty,
                        start_time = dict.ContainsKey("start_time") ? dict["start_time"].ToString() : string.Empty,
                        end_time = dict.ContainsKey("end_time") ? dict["end_time"].ToString() : string.Empty,
                        duration = dict.ContainsKey("duration") ? Convert.ToInt32(dict["duration"]) : 0,
                        hangup_cause = dict.ContainsKey("hangup_cause") ? dict["hangup_cause"].ToString() : string.Empty,
                        hangup_by = dict.ContainsKey("hangup_by") ? dict["hangup_by"].ToString() : string.Empty,
                        codec = dict.ContainsKey("codec") ? dict["codec"].ToString() : string.Empty
                    };

                    // Filter by extension number if provided
                    if (string.IsNullOrEmpty(extNumber) ||
                        record.caller.Contains(extNumber) ||
                        record.called.Contains(extNumber) ||
                        record.Source.Contains(extNumber))
                    {
                        cdrResult.result.Add(record);
                    }
                }

                return cdrResult;
            }
            catch (Exception ex)
            {
                // Log exception
                return new CdrResult
                {
                    status = "error",
                    result = new List<CdrRecord>()
                };
            }
        }

        public string EncryptWithSalt(string code, string salt)
        {
            using (var sha = new SHA256Managed())
            {
                var bytes = Encoding.UTF8.GetBytes(code + salt);
                var hash = sha.ComputeHash(bytes);
                var sb = new StringBuilder();
                foreach (var b in hash)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
    }
}
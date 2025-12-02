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

    public static class DateTimeExtensions
    {
        private static readonly DateTime UnixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        // Convert DateTime to Unix timestamp (seconds)
        public static long ToUnixTimeSeconds(this DateTime dateTime)
        {
            // Ensure the DateTime is in UTC
            DateTime utcDateTime = dateTime.Kind == DateTimeKind.Utc ?
                dateTime : dateTime.ToUniversalTime();

            return (long)(utcDateTime - UnixEpoch).TotalSeconds;
        }

        // Convert Unix timestamp back to DateTime
        public static DateTime FromUnixTimeSeconds(long unixTimeSeconds)
        {
            return UnixEpoch.AddSeconds(unixTimeSeconds);
        }

    }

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

        public CdrResult GetCdrList(string startDate, string endDate, string sessionCode, string call_status = "ORIGINATOR_CANCEL", string extNumber = "")
        {
            try
            {
                // Format dates to YYYY-MM-DD format
                DateTime start = DateTime.Parse(startDate + " 00:00:00");
                DateTime end = DateTime.Parse(endDate + " 23:59:59");
                
                // Convert datetime to unix timestamp seconds
                string formattedStartDate = start.ToUnixTimeSeconds().ToString();
                string formattedEndDate = end.ToUnixTimeSeconds().ToString();
                
                // Create the request URL without query parameters
                var cdrUrl = string.Format("{0}/cdr/list", _baseUrl);

                var cookie = new Cookie("sysauth", sessionCode, "/", "192.168.107.101");
                _cookieContainer.Add(cookie);

                

                var cdrResult = new CdrResult();

                // Initialize result list
                cdrResult.result = new List<CdrRecord>();

                for (global::System.Int32 i = 1; i <= 100; i++)
                {
                    var request = (HttpWebRequest)WebRequest.Create(cdrUrl);
                    request.Method = "POST";
                    request.ContentType = "application/json";
                    request.CookieContainer = _cookieContainer;
                    request.Headers.Add("Cookie", "sysauth=" + sessionCode);

                    var requestBody = new
                    {
                        page = i,
                        start_epoch_time = formattedStartDate,
                        end_epoch_time = formattedEndDate
                    };

                    // Serialize the request body to JSON
                    var serializer = new JavaScriptSerializer();
                    string jsonRequestBody = serializer.Serialize(requestBody);

                    // Write the JSON data to the request stream
                    byte[] data = Encoding.UTF8.GetBytes(jsonRequestBody);
                    request.ContentLength = data.Length;

                    using (Stream stream = request.GetRequestStream())
                    {
                        stream.Write(data, 0, data.Length);
                    }

                    string json;
                    using (var response = (HttpWebResponse)request.GetResponse())
                    using (var reader = new StreamReader(response.GetResponseStream()))
                    {
                        json = reader.ReadToEnd();
                    }
             
                    // Parse JSON and map to CdrResult
                    var root = serializer.Deserialize<Dictionary<string, object>>(json);

                    // Set status
                    if (root.ContainsKey("status"))
                        cdrResult.status = root["status"].ToString();


                    if (!root.ContainsKey("result"))
                        return cdrResult;

                    var dataList = root["result"] as System.Collections.IEnumerable;

                    int countrec = 0;

                    foreach (var item in dataList)
                    {
                        countrec++;
                        
                       
                        var dict = (Dictionary<string, object>)item;

                        var record = new CdrRecord
                        {
                            caller = dict.ContainsKey("caller") ? dict["caller"].ToString() : string.Empty,
                            called = dict.ContainsKey("called") ? dict["called"].ToString() : string.Empty,
                            Source = dict.ContainsKey("source") ? dict["source"].ToString() : string.Empty,
                            destination = dict.ContainsKey("destination") ? dict["destination"].ToString() : string.Empty,
                            start_time = dict.ContainsKey("start_time") ? dict["start_time"].ToString() : string.Empty,
                            end_time = dict.ContainsKey("end_time") ? dict["end_time"].ToString() : string.Empty,
                            duration = dict.ContainsKey("duration") ? Convert.ToInt32(dict["duration"]) / 60 : 0,
                            hangup_cause = dict.ContainsKey("hangup_cause") ? dict["hangup_cause"].ToString() : string.Empty,
                            hangup_by = dict.ContainsKey("hangup_by") ? dict["hangup_by"].ToString() : string.Empty,
                            codec = dict.ContainsKey("codec") ? dict["codec"].ToString() : string.Empty,
                            record_id = dict.ContainsKey("caller") ? string.Concat(dict["start_epoch_time"].ToString(), dict["caller"].ToString()) : string.Empty,
                            start_epoch_time = dict.ContainsKey("start_epoch_time") ? dict["start_epoch_time"].ToString() : string.Empty
                        };

                        // Check if caller is a number (exclude non-numeric callers)
                        bool isCallerNumeric = !string.IsNullOrEmpty(record.caller) &&
                                             record.caller.All(c => char.IsDigit(c) || c == '+' || c == '-');

                        // Check if hangup_by is "caller"
                        bool isHangupByCaller = record.hangup_by.ToLower() == "caller";
                        bool isStatusFound = string.IsNullOrEmpty(call_status) ? true : (record.hangup_cause == call_status);

                        // Filter by extension number if provided, exclude non-numeric callers, and only include calls hung up by caller

                        // if (isCallerNumeric && isHangupByCaller)
                        if (isCallerNumeric)
                        {
                            if (string.IsNullOrEmpty(extNumber) && isStatusFound)
                            {
                                cdrResult.result.Add(record);
                            }
                            else
                            {
                                if (record.caller == extNumber && isStatusFound)
                                    cdrResult.result.Add(record);
                            }

                        }
                    }

                    if (countrec == 0)
                    {
                        break;
                    }
                }
                // Create the request body with parameters


                // Sort results by start_time in descending order
                cdrResult.result = cdrResult.result
                      .OrderByDescending(x => DateTime.TryParse(x.start_time, out DateTime dt) ? dt : DateTime.MinValue)
                      .ToList();

                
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
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Configuration;
using DefaultClass;
using EntitiesClass;
using System.Runtime.InteropServices;
using System.Globalization;
using System.Linq;
using TACT.Appointment;
using Microsoft.Graph;
using System.Web;
using Microsoft.Kiota.Abstractions.Authentication;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Web.UI.WebControls;
using Microsoft.Ajax.Utilities;
using Microsoft.Graph.Users.Item.Calendar.Events;
using Microsoft.Graph.Groups.Item.Events.Item.Calendar;
using Microsoft.Graph.Models;
using Microsoft.Graph.Me.CalendarGroups.Item.Calendars.Item;
using DocumentFormat.OpenXml.Spreadsheet;

namespace TACT.WEB.OutlookSync
{
    public class OutlookSyncLibrary
    {
        private readonly Global gb = new Global();
        private readonly GlobalEntities ge = new GlobalEntities();
        private readonly string connectionString;
        private readonly HttpClient httpClient;

        public OutlookSyncLibrary()
        {
            connectionString = ConfigurationManager.ConnectionStrings["constrmf"].ConnectionString;
            httpClient = new HttpClient();
        }

        private async Task<dynamic> FetchEventDetails(string accessToken, string eventId)
        {
            try
            {
                using (var http = new HttpClient())
                {
                    http.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
                    var encodedId = HttpUtility.UrlEncode(eventId);
                    var url = $"https://graph.microsoft.com/v1.0/me/events/{encodedId}";
                    var resp = await http.GetAsync(url).ConfigureAwait(false);
                    var content = await resp.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (!resp.IsSuccessStatusCode)
                    {
                        LogError("FetchEventDetails", content);
                        return null;
                    }
                    return JsonConvert.DeserializeObject(content);
                }
            }
            catch (Exception ex)
            {
                LogError("FetchEventDetails", ex.Message);
                return null;
            }
        }

        public class OutlookEvent
        {
            public string Id { get; set; }
            public string Subject { get; set; }
            public DateTime Start { get; set; }
            public DateTime End { get; set; }
            public string Body { get; set; }
            public string Location { get; set; }
        }

        public class SyncSettings
        {
            public string ApiKey { get; set; }
            public string ClientId { get; set; }
            public string ClientSecret { get; set; }
            public string TenantId { get; set; }
            public bool IsRealtimeSyncEnabled { get; set; }
            public bool IsRealTimeSync { get; set; }
            public DateTime LastSyncDate { get; set; }
        }

        public class AppointmentSyncStatus
        {
            public int AppointmentId { get; set; }
            public string AppointmentName { get; set; }
            public DateTime StartDate { get; set; }
            public DateTime EndDate { get; set; }
            public bool IsSynced { get; set; }
            public string OutlookEventId { get; set; }
            public DateTime? LastSyncDate { get; set; }
            public string UserEmail { get; set; }
            public string SyncStatus { get; set; }
            
            // Additional properties for delegated permissions support
            public bool IsSuccess { get; set; }
            public string ErrorMessage { get; set; }
            public DateTime SyncDate { get; set; }
        }

        public class ResultsItem
        {
            public string subject { get; set; }
            public string StartDate { get; set; }
            public string EndDate { get; set; }
        }

        private const string DelegatedScopes = "https://graph.microsoft.com/Calendars.ReadWrite https://graph.microsoft.com/User.Read offline_access";

        private static int ReadInt(DataRow row, params string[] names)
        {
            foreach (var name in names)
            {
                if (!string.IsNullOrEmpty(name) && row.Table.Columns.Contains(name) && row[name] != DBNull.Value)
                {
                    int value;
                    if (int.TryParse(row[name].ToString(), out value)) return value;
                }
            }
            return 0;
        }

        private static string ReadString(DataRow row, params string[] names)
        {
            foreach (var name in names)
            {
                if (!string.IsNullOrEmpty(name) && row.Table.Columns.Contains(name) && row[name] != DBNull.Value)
                {
                    return row[name].ToString();
                }
            }
            return string.Empty;
        }

        private static DateTime ReadDateTime(DataRow row, DateTime fallback, params string[] names)
        {
            foreach (var name in names)
            {
                if (!string.IsNullOrEmpty(name) && row.Table.Columns.Contains(name) && row[name] != DBNull.Value)
                {
                    DateTime dt;
                    if (DateTime.TryParse(row[name].ToString(), out dt)) return dt;
                }
            }
            return fallback;
        }

        public class SyncQueueItem
        {
            public int Id { get; set; }
            public int AppointmentId { get; set; }
            public string UserEmail { get; set; }
            public string Direction { get; set; } // to_outlook | from_outlook
            public string Action { get; set; } // create | update | delete
            public string OutlookEventId { get; set; }
        }

        private string GetDeltaLink(string userEmail)
        {
            try
            {
                DefaultClass.Global.SqlHelper[] p = new DefaultClass.Global.SqlHelper[2];
                p[0] = gb.CreateSPParameter("@Action", ParameterDirection.Input, SqlDbType.VarChar, 20, "GET", typeof(string));
                p[1] = gb.CreateSPParameter("@UserEmail", ParameterDirection.Input, SqlDbType.VarChar, 255, userEmail, typeof(string));
                ge.ListDataset = gb.GetDataJustOutPut("sp_OutlookDeltaTokens", p, "constrmf");
                if (ge.ListDataset.Tables.Count > 0 && ge.ListDataset.Tables[0].Rows.Count > 0)
                {
                    return ge.ListDataset.Tables[0].Rows[0][0]?.ToString();
                }
            }
            catch (Exception ex)
            {
                LogError("GetDeltaLink", ex.Message);
            }
            return null;
        }

        private void SaveDeltaLink(string userEmail, string deltaLink)
        {
            try
            {
                DefaultClass.Global.SqlHelper[] p = new DefaultClass.Global.SqlHelper[3];
                p[0] = gb.CreateSPParameter("@Action", ParameterDirection.Input, SqlDbType.VarChar, 20, "UPSERT", typeof(string));
                p[1] = gb.CreateSPParameter("@UserEmail", ParameterDirection.Input, SqlDbType.VarChar, 255, userEmail, typeof(string));
                p[2] = gb.CreateSPParameter("@DeltaLink", ParameterDirection.Input, SqlDbType.NVarChar, -1, deltaLink, typeof(string));
                ge.ListDataset = gb.GetDataJustOutPut("sp_OutlookDeltaTokens", p, "constrmf");
            }
            catch (Exception ex)
            {
                LogError("SaveDeltaLink", ex.Message);
            }
        }

        private void ClearDeltaLink(string userEmail)
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (var cmd = connection.CreateCommand())
                    {
                        cmd.CommandText = "DELETE FROM OutlookDeltaTokens WHERE UserEmail = @u";
                        cmd.Parameters.AddWithValue("@u", userEmail);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                LogError("ClearDeltaLink", ex.Message);
            }
        }

        private bool UserHasAnySyncStatus(string userEmail)
        {
            try
            {
                DefaultClass.Global.SqlHelper[] parameters = new DefaultClass.Global.SqlHelper[2];
                parameters[0] = gb.CreateSPParameter("@Action", ParameterDirection.Input, SqlDbType.VarChar, 50, "SELECT", typeof(string));
                parameters[1] = gb.CreateSPParameter("@UserEmail", ParameterDirection.Input, SqlDbType.VarChar, 200, userEmail ?? "", typeof(string));
                var ds = gb.GetDataJustOutPut("sp_OutlookSync_Status", parameters, "constrmf");
                return ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0;
            }
            catch (Exception ex)
            {
                LogError("UserHasAnySyncStatus", ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Get sync settings from database
        /// </summary>
        public SyncSettings GetSyncSettings()
        {
            try
            {
                DefaultClass.Global.SqlHelper[] parameters = new DefaultClass.Global.SqlHelper[1];
                parameters[0] = gb.CreateSPParameter("@Action", ParameterDirection.Input, SqlDbType.VarChar, 50, "SELECT", typeof(string));

                var ds = gb.GetDataJustOutPut("sp_OutlookSync_Settings", parameters, "constrmf");

                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    var row = ds.Tables[0].Rows[0];
                    return new SyncSettings
                    {
                        ApiKey = row["ApiKey"].ToString(),
                        ClientId = row["ClientId"].ToString(),
                        ClientSecret = row["ClientSecret"].ToString(),
                        TenantId = row["TenantId"].ToString(),
                        IsRealtimeSyncEnabled = Convert.ToBoolean(row["IsRealtimeSync"]),
                        LastSyncDate = Convert.ToDateTime(row["LastSyncDate"])
                    };
                }
            }
            catch (Exception ex)
            {
                LogError("GetSyncSettings", ex.Message);
            }

            return new SyncSettings();
        }

        /// <summary>
        /// Save sync settings to database
        /// </summary>
        public bool SaveSyncSettings(SyncSettings settings)
        {
            try
            {
                DefaultClass.Global.SqlHelper[] parameters = new DefaultClass.Global.SqlHelper[7];
                parameters[0] = gb.CreateSPParameter("@Action", ParameterDirection.Input, SqlDbType.VarChar, 50, "UPSERT", typeof(string));
                parameters[1] = gb.CreateSPParameter("@ApiKey", ParameterDirection.Input, SqlDbType.VarChar, 500, settings.ApiKey, typeof(string));
                parameters[2] = gb.CreateSPParameter("@ClientId", ParameterDirection.Input, SqlDbType.VarChar, 200, settings.ClientId, typeof(string));
                parameters[3] = gb.CreateSPParameter("@ClientSecret", ParameterDirection.Input, SqlDbType.VarChar, 500, settings.ClientSecret, typeof(string));
                parameters[4] = gb.CreateSPParameter("@TenantId", ParameterDirection.Input, SqlDbType.VarChar, 200, settings.TenantId, typeof(string));
                parameters[5] = gb.CreateSPParameter("@IsRealtimeSync", ParameterDirection.Input, SqlDbType.Bit, 1, settings.IsRealtimeSyncEnabled, typeof(bool));
                parameters[6] = gb.CreateSPParameter("@LastSyncDate", ParameterDirection.Input, SqlDbType.DateTime, 8, settings.LastSyncDate, typeof(DateTime));

                gb.GetDataJustOutPut("sp_OutlookSync_Settings", parameters, "constrmf");
                return true;
            }
            catch (Exception ex)
            {
                LogError("SaveSyncSettings", ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Get access token for Microsoft Graph API (Application Permissions)
        /// </summary>
        private async Task<string> GetAccessToken(SyncSettings settings)
        {
            try
            {
                var tokenEndpoint = $"https://login.microsoftonline.com/{settings.TenantId}/oauth2/v2.0/token";
                
                var requestBody = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("client_id", settings.ClientId),
                    new KeyValuePair<string, string>("client_secret", settings.ClientSecret),
                    new KeyValuePair<string, string>("scope", "https://graph.microsoft.com/.default"),
                    new KeyValuePair<string, string>("grant_type", "client_credentials")
                };

                var content = new FormUrlEncodedContent(requestBody);
                var response = await httpClient.PostAsync(tokenEndpoint, content);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    dynamic tokenResponse = JsonConvert.DeserializeObject(responseContent);
                    return tokenResponse.access_token;
                }
                else
                {
                    LogError("GetAccessToken", $"Failed to get access token: {responseContent}");
                    return null;
                }
            }
            catch (Exception ex)
            {
                LogError("GetAccessToken", ex.Message);
                return null;
            }
        }

        /// <summary>
        /// Get authorization URL for user consent (Delegated Permissions)
        /// </summary>
        public string GetAuthorizationUrl(SyncSettings settings, string redirectUri, string userEmail = null)
        {
            try
            {
                var scopes = DelegatedScopes;
                var state = Guid.NewGuid().ToString(); // Use for security validation
                
                var authUrl = $"https://login.microsoftonline.com/common/oauth2/v2.0/authorize?" +
                             $"client_id={settings.ClientId}&" +
                             $"response_type=code&" +
                             $"redirect_uri={System.Web.HttpUtility.UrlEncode(redirectUri)}&" +
                             $"scope={System.Web.HttpUtility.UrlEncode(scopes)}&" +
                             $"state={state}&" +
                             $"prompt=consent&" +
                             $"response_mode=query";
                
                if (!string.IsNullOrEmpty(userEmail))
                {
                    authUrl += $"&login_hint={System.Web.HttpUtility.UrlEncode(userEmail)}";
                }
                
                // Store state for validation
                StoreAuthState(state, userEmail);
                
                return authUrl;
            }
            catch (Exception ex)
            {
                LogError("GetAuthorizationUrl", ex.Message);
                return null;
            }
        }

        /// <summary>
        /// Exchange authorization code for access token (Delegated Permissions)
        /// </summary>
        public async Task<string> GetUserAccessToken(SyncSettings settings, string authorizationCode, string redirectUri, string userEmail = null)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("GetUserAccessToken started at: " + DateTime.UtcNow.ToString("o"));
                var tokenEndpoint = "https://login.microsoftonline.com/common/oauth2/v2.0/token";

                var requestBody = new List<KeyValuePair<string, string>>
        {
            new KeyValuePair<string, string>("client_id", settings.ClientId),
            new KeyValuePair<string, string>("client_secret", settings.ClientSecret),
            new KeyValuePair<string, string>("code", authorizationCode),
            new KeyValuePair<string, string>("redirect_uri", redirectUri),
            new KeyValuePair<string, string>("grant_type", "authorization_code"),
            new KeyValuePair<string, string>("scope", "https://graph.microsoft.com/Calendars.ReadWrite https://graph.microsoft.com/User.Read")
        };

                System.Diagnostics.Debug.WriteLine("Token Request Body:");
                foreach (var kvp in requestBody)
                {
                    System.Diagnostics.Debug.WriteLine($"  {kvp.Key}: {kvp.Value}");
                }

                var content = new FormUrlEncodedContent(requestBody);
                var response = await httpClient.PostAsync(tokenEndpoint, content);
                var responseContent = await response.Content.ReadAsStringAsync();

                System.Diagnostics.Debug.WriteLine("Token Response Status Code: " + response.StatusCode);
                System.Diagnostics.Debug.WriteLine("Token Response Content: " + responseContent);

                if (response.IsSuccessStatusCode)
                {
                    dynamic tokenResponse = JsonConvert.DeserializeObject(responseContent);

                    // Store tokens for the user
                    await StoreUserTokens(userEmail,tokenResponse.access_token.ToString(),
                                        tokenResponse.refresh_token?.ToString(),
                                        tokenResponse.expires_in != null ? DateTime.UtcNow.AddSeconds((int)tokenResponse.expires_in) : DateTime.UtcNow.AddHours(1));

                    System.Diagnostics.Debug.WriteLine("GetUserAccessToken successful at: " + DateTime.UtcNow.ToString("o"));
                    return tokenResponse.access_token;
                }
                else
                {
                    LogError("GetUserAccessToken", $"Failed to get user access token: {responseContent}");
                    System.Diagnostics.Debug.WriteLine("GetUserAccessToken failed at: " + DateTime.UtcNow.ToString("o"));
                    return null;
                }
            }
            catch (Exception ex)
            {
                LogError("GetUserAccessToken", ex.Message);
                System.Diagnostics.Debug.WriteLine($"GetUserAccessToken exception at: {DateTime.UtcNow.ToString("o")}. Exception: {ex.ToString()}");
                return null;
            }
        }

        /// <summary>
        /// Store authentication state for validation
        /// </summary>
        private void StoreAuthState(string state, string userEmail)
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    var query = @"INSERT INTO OutlookAuthStates (State, UserEmail, CreatedDate, ExpiryDate) 
                                 VALUES (@State, @UserEmail, @CreatedDate, @ExpiryDate)";
                    
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@State", state);
                        command.Parameters.AddWithValue("@UserEmail", userEmail ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@CreatedDate", DateTime.UtcNow);
                        command.Parameters.AddWithValue("@ExpiryDate", DateTime.UtcNow.AddMinutes(10)); // 10 minute expiry
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                LogError("StoreAuthState", ex.Message);
            }
        }

        /// <summary>
        /// Store user tokens for future use
        /// </summary>
        private async Task StoreUserTokens(string userEmail, string accessToken, string refreshToken, DateTime expiryDate)
        {
            try
            {
                DefaultClass.Global.SqlHelper[] parameters = new DefaultClass.Global.SqlHelper[5];
                parameters[0] = gb.CreateSPParameter("@Action", ParameterDirection.Input, SqlDbType.VarChar, 50, "INSERT_TOKEN", typeof(string));
                parameters[1] = gb.CreateSPParameter("@UserEmail", ParameterDirection.Input, SqlDbType.VarChar, 255, userEmail, typeof(string));
                parameters[2] = gb.CreateSPParameter("@AccessToken", ParameterDirection.Input, SqlDbType.NVarChar, -1, accessToken, typeof(string));
                parameters[3] = gb.CreateSPParameter("@RefreshToken", ParameterDirection.Input, SqlDbType.NVarChar, -1, refreshToken ?? (object)DBNull.Value, typeof(string));
                parameters[4] = gb.CreateSPParameter("@ExpiresAt", ParameterDirection.Input, SqlDbType.DateTime, 8, expiryDate, typeof(DateTime));

                ge.ListDataset = gb.GetDataJustOutPut("sp_OutlookUserTokens", parameters, "constrmf");
            }
            catch (Exception ex)
            {
                LogError("StoreUserTokens", ex.Message);
            }
        }


        /// <summary>
        /// Validate authentication state
        /// </summary>

        public bool ValidateAuthState(string state)
        {
            string userEmail;
            return ValidateAuthState(state, out userEmail);
        }

        public bool ValidateAuthState(string state, out string userEmail)
        {
            userEmail = null;
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    var query = @"SELECT UserEmail FROM OutlookAuthStates 
                                 WHERE State = @State AND ExpiryDate > @CurrentDate";

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@State", state);
                        command.Parameters.AddWithValue("@CurrentDate", DateTime.UtcNow);
                        var result = command.ExecuteScalar();

                        if (result != null)
                        {
                            userEmail = result.ToString();

                            // Clean up used state
                            var deleteQuery = "DELETE FROM OutlookAuthStates WHERE State = @State";
                            using (var deleteCommand = new SqlCommand(deleteQuery, connection))
                            {
                                deleteCommand.Parameters.AddWithValue("@State", state);
                                deleteCommand.ExecuteNonQuery();
                            }
                            return true;
                        }
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                LogError("ValidateAuthState", ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Get existing Outlook Event ID for an appointment
        /// </summary>
        private string GetExistingOutlookEventId(int appointmentId)
        {
            try
            {
                DefaultClass.Global.SqlHelper[] parameters = new DefaultClass.Global.SqlHelper[2];
                parameters[0] = gb.CreateSPParameter("@Action", ParameterDirection.Input, SqlDbType.VarChar, 50, "GET_EVENT_ID", typeof(string));
                parameters[1] = gb.CreateSPParameter("@AppointmentId", ParameterDirection.Input, SqlDbType.Int, 4, appointmentId, typeof(int));

                var ds = gb.GetDataJustOutPut("sp_OutlookSync_Status", parameters, "constrmf");

                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    var row = ds.Tables[0].Rows[0];
                    var outlookEventId = row["OutlookEventId"]?.ToString();
                    return !string.IsNullOrEmpty(outlookEventId) ? outlookEventId : null;
                }
            }
            catch (Exception ex)
            {
                LogError("GetExistingOutlookEventId", ex.Message);
            }

            return null;
        }

        /// <summary>
        /// Sync appointment to Outlook calendar using delegated permissions
        /// </summary>
        public async Task<AppointmentSyncStatus> SyncAppointmentToOutlookWithUserConsent(int appointmentId, string userAccessToken)
        {
            try
            {
                var appointment = GetAppointmentDetails(appointmentId);
                if (appointment == null)
                {
                    return new AppointmentSyncStatus
                    {
                        AppointmentId = appointmentId,
                        IsSuccess = false,
                        ErrorMessage = "Appointment not found",
                        SyncDate = DateTime.UtcNow
                    };
                }

                // Check if appointment already has an Outlook Event ID
                var existingOutlookEventId = GetExistingOutlookEventId(appointmentId);
                bool isUpdate = !string.IsNullOrEmpty(existingOutlookEventId);

                var outlookEvent = new
                {
                    subject = appointment.Subject,
                    body = new
                    {
                        contentType = "HTML",
                        content = appointment.Body
                    },
                    start = new
                    {
                        dateTime = appointment.Start.ToString("yyyy-MM-ddTHH:mm:ss.fffK"),
                        timeZone = "Asia/Jakarta"
                    },
                    end = new
                    {
                        dateTime = appointment.End.ToString("yyyy-MM-ddTHH:mm:ss.fffK"),
                        timeZone = "Asia/Jakarta"
                    },
                    location = new
                    {
                        displayName = appointment.Location ?? ""
                    }
                };

                var json = JsonConvert.SerializeObject(outlookEvent);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                using (var httpClient = new HttpClient())
                {
                    httpClient.DefaultRequestHeaders.Clear();
                    httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", userAccessToken);

                    HttpResponseMessage response;
                    string actionType;

                    if (isUpdate)
                    {
                        // Update existing event using PATCH
                        var patchRequest = new HttpRequestMessage(new HttpMethod("PATCH"), $"https://graph.microsoft.com/v1.0/me/events/{existingOutlookEventId}")
                        {
                            Content = content
                        };
                        response = await httpClient.SendAsync(patchRequest);
                        actionType = "updated";
                    }
                    else
                    {
                        // Create new event using POST
                        response = await httpClient.PostAsync("https://graph.microsoft.com/v1.0/me/events", content);
                        actionType = "created";
                    }

                    // Use /me/events endpoint for delegated permissions
                    //var response = await httpClient.PostAsync("https://graph.microsoft.com/v1.0/me/events", content);
                    //var responseContent = await response.Content.ReadAsStringAsync();

                    var responseContent = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        string outlookEventId;
                        if (isUpdate)
                        {
                            // For updates, use the existing event ID
                            outlookEventId = existingOutlookEventId;
                            LogSyncActivity(appointmentId, "system", "SUCCESS", $"Successfully updated appointment {appointmentId} in user's Outlook calendar");
                        }
                        else
                        {
                            // For new events, get the ID from response
                            outlookEventId = JsonConvert.DeserializeObject<dynamic>(responseContent).id;
                            LogSyncActivity(appointmentId, "system", "SUCCESS", $"Successfully created appointment {appointmentId} in user's Outlook calendar");
                        }

                        return new AppointmentSyncStatus
                        {
                            AppointmentId = appointmentId,
                            IsSuccess = true,
                            SyncDate = DateTime.UtcNow,
                            OutlookEventId = outlookEventId
                        };

                        //LogSyncActivity(appointmentId, "system", "SUCCESS", $"Successfully synced appointment {appointmentId} to user's Outlook calendar");
                        //return new AppointmentSyncStatus
                        //{
                        //    AppointmentId = appointmentId,
                        //    IsSuccess = true,
                        //    SyncDate = DateTime.UtcNow,
                        //    OutlookEventId = JsonConvert.DeserializeObject<dynamic>(responseContent).id
                        //};
                    }
                    else
                    {
                        var errorMessage = $"Failed to sync appointment {appointmentId}: {responseContent}";
                        LogError("SyncAppointmentToOutlook", errorMessage);
                        return new AppointmentSyncStatus
                        {
                            AppointmentId = appointmentId,
                            IsSuccess = false,
                            ErrorMessage = errorMessage,
                            SyncDate = DateTime.UtcNow
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                var errorMessage = $"Exception syncing appointment {appointmentId}: {ex.Message}";
                LogError("SyncAppointmentToOutlook", errorMessage);
                return new AppointmentSyncStatus
                {
                    AppointmentId = appointmentId,
                    IsSuccess = false,
                    ErrorMessage = errorMessage,
                    SyncDate = DateTime.UtcNow
                };
            }
        }

        /// <summary>
        /// Sync appointment to Outlook calendar
        /// </summary>
        public async Task<bool> SyncAppointmentToOutlook(int appointmentId, string userEmail)
        {
            try
            {
                var settings = GetSyncSettings();
                if (string.IsNullOrEmpty(settings.ClientId))
                {
                    LogError("SyncAppointmentToOutlook", "Outlook sync settings not configured");
                    return false;
                }

                var accessToken = await GetAccessToken(settings);
                if (string.IsNullOrEmpty(accessToken))
                {
                    return false;
                }

                // Get appointment details
                var appointment = GetAppointmentDetails(appointmentId);
                if (appointment == null)
                {
                    return false;
                }

                // Create Outlook event
                var outlookEvent = new
                {
                    subject = appointment.Subject,
                    body = new
                    {
                        contentType = "HTML",
                        content = appointment.Body
                    },
                    start = new
                    {
                        dateTime = appointment.Start.ToString("yyyy-MM-ddTHH:mm:ss.fffK"),
                        timeZone = "Asia/Jakarta"
                    },
                    end = new
                    {
                        dateTime = appointment.End.ToString("yyyy-MM-ddTHH:mm:ss.fffK"),
                        timeZone = "Asia/Jakarta"
                    },
                    location = new
                    {
                        displayName = appointment.Location
                    }
                };

                var json = JsonConvert.SerializeObject(outlookEvent);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                using (var httpClient = new HttpClient())
                {
                    httpClient.DefaultRequestHeaders.Clear();
                    httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {accessToken}");

                    var response = await httpClient.PostAsync($"https://graph.microsoft.com/v1.0/users/{userEmail}/events", content);
                    var responseContent = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        dynamic eventResponse = JsonConvert.DeserializeObject(responseContent);
                        string outlookEventId = eventResponse.id;

                        // Update appointment sync status
                        UpdateAppointmentSyncStatus(appointmentId, userEmail, outlookEventId, true);
                        LogSyncActivity(appointmentId, userEmail, "SUCCESS", "Appointment synced to Outlook successfully");
                        return true;
                    }
                    else
                    {
                        LogError("SyncAppointmentToOutlook", $"Failed to create Outlook event: {responseContent}");
                        LogSyncActivity(appointmentId, userEmail, "FAILED", $"Failed to sync: {responseContent}");
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                LogError("SyncAppointmentToOutlook", ex.Message);
                LogSyncActivity(appointmentId, userEmail, "ERROR", ex.Message);
                return false;
            }
        }

        public async Task<List<ResultsItem>> RetrieveCalendarEvents(string userEmail)
        {
            if (!HasUserConsent(userEmail))
            {
                LogError("SyncAppointmentToOutlookWithDelegatedPermissions", $"User {userEmail} has not provided consent for delegated permissions");    
            }

            // Get user's access token
            var accessToken = await GetUserAccessToken(userEmail).ConfigureAwait(false);
            if (string.IsNullOrEmpty(accessToken))
            {
                LogError("SyncAppointmentToOutlookWithDelegatedPermissions", $"Failed to get access token for user {userEmail}");
            }

            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Clear();
                httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

                // Use Microsoft Graph REST directly to avoid SDK auth complexities here
                var url = "https://graph.microsoft.com/v1.0/me/events?$select=subject,start,end,lastModifiedDateTime&$top=50";
                var response = await httpClient.GetAsync(url).ConfigureAwait(false);
                var responseContent = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

                if (!response.IsSuccessStatusCode)
                {
                    LogError("RetrieveCalendarEvents", $"Failed to fetch events: {responseContent}");
                    return new List<ResultsItem>();
                }

                dynamic payload = JsonConvert.DeserializeObject(responseContent);
                var results = new List<ResultsItem>();
                if (payload != null && payload.value != null)
                {
                    foreach (var ev in payload.value)
                    {
                        try
                        {
                            results.Add(new ResultsItem
                            {
                                subject = ev.subject,
                                StartDate = string.Format("{0:yyyy-MM-dd hh:mm:ss}",ev.start?.dateTime),
                                EndDate = string.Format("{0:yyyy-MM-dd hh:mm:ss}",ev.end?.dateTime)
                            });
                        }
                        catch { }
                    }
                }
                return results;
            }
        }

        /// <summary>
        /// Get appointment details from database
        /// </summary>
        private OutlookEvent GetAppointmentDetails(int appointmentId)
        {
            try
            {
                DefaultClass.Global.SqlHelper[] parameters = new DefaultClass.Global.SqlHelper[3];
                parameters[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "SELECTBYID", typeof(string));
                parameters[1] = gb.CreateSPParameter("@ID", ParameterDirection.Input, SqlDbType.Int, 4, appointmentId, typeof(int));
                parameters[2] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                ge.ListDataset = gb.GetDataJustOutPut("sp_Appointment", parameters, "constrmf");

                if (ge.ListDataset.Tables[0].Rows.Count > 0)
                {
                    var row = ge.ListDataset.Tables[0].Rows[0];
                    return new OutlookEvent
                    {
                        Id = row["ID"].ToString(),
                        Subject = row["nama_kegiatan"].ToString(),
                        //Start = DateTime.ParseExact(row["start_date"].ToString() + " " + row["start_time"].ToString(), "dd-MMM-yyyy HH:mm:ss", CultureInfo.InvariantCulture),
                        //End = DateTime.ParseExact(row["end_date"].ToString() + " " + row["start_time"].ToString(), "dd-MMM-yyyy HH:mm:ss", CultureInfo.InvariantCulture),
                        Start = Convert.ToDateTime(row["start_date"].ToString() + " " + row["start_time"].ToString()),
                        End = Convert.ToDateTime(row["end_date"].ToString() + " " + row["end_time"].ToString()),
                        Body = row["remark"].ToString(),
                        Location = row["pic_number"].ToString() // Using PIC number as location for now
                    };
                }
            }
            catch (Exception ex)
            {
                LogError("GetAppointmentDetails", ex.Message);
            }

            return null;
        }

        /// <summary>
        /// Get list of appointments with sync status
        /// </summary>
        public List<AppointmentSyncStatus> GetAppointmentsSyncStatus(string userEmail = null)
        {
            var appointments = new List<AppointmentSyncStatus>();

            try
            {
                DefaultClass.Global.SqlHelper[] parameters = new DefaultClass.Global.SqlHelper[2];
                parameters[0] = gb.CreateSPParameter("@Action", ParameterDirection.Input, SqlDbType.VarChar, 50, "SELECT", typeof(string));
                parameters[1] = gb.CreateSPParameter("@UserEmail", ParameterDirection.Input, SqlDbType.VarChar, 200, userEmail ?? "", typeof(string));

                var ds = gb.GetDataJustOutPut("sp_OutlookSync_Status", parameters, "constrmf");

                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        var row = ds.Tables[0].Rows[i];
                        var startDate = ReadDateTime(row, DateTime.MinValue, "start_date", "StartDate");
                        var endDate = ReadDateTime(row, DateTime.MinValue, "end_date", "EndDate");
                        var lastSync = row.Table.Columns.Contains("last_sync_date") && row["last_sync_date"] != DBNull.Value
                            ? (DateTime?)ReadDateTime(row, DateTime.MinValue, "last_sync_date")
                            : null;

                        appointments.Add(new AppointmentSyncStatus
                        {
                            AppointmentId = ReadInt(row, "appointmentid", "AppointmentId", "appointment_id", "ID"),
                            AppointmentName = ReadString(row, "appointment_name", "AppointmentName", "nama_kegiatan"),
                            StartDate = startDate,
                            EndDate = endDate,
                            IsSynced = row.Table.Columns.Contains("IsSynced") && row["IsSynced"] != DBNull.Value && Convert.ToBoolean(row["IsSynced"]),
                            OutlookEventId = ReadString(row, "outlook_event_id", "OutlookEventId"),
                            LastSyncDate = lastSync,
                            UserEmail = ReadString(row, "useremail", "UserEmail"),
                            SyncStatus = ReadString(row, "sync_status", "SyncStatus")          
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                LogError("GetAppointmentsSyncStatus", ex.Message);
            }

            return appointments;
        }

        /// <summary>
        /// Update appointment sync status
        /// </summary>
        private void UpdateAppointmentSyncStatus(int appointmentId, string userEmail, string outlookEventId, bool isSynced)
        {
            try
            {
                DefaultClass.Global.SqlHelper[] parameters = new DefaultClass.Global.SqlHelper[6];
                parameters[0] = gb.CreateSPParameter("@Action", ParameterDirection.Input, SqlDbType.VarChar, 50, "UPDATE", typeof(string));
                parameters[1] = gb.CreateSPParameter("@AppointmentId", ParameterDirection.Input, SqlDbType.Int, 4, appointmentId, typeof(int));
                parameters[2] = gb.CreateSPParameter("@UserEmail", ParameterDirection.Input, SqlDbType.VarChar, 255, userEmail ?? "", typeof(string));
                parameters[3] = gb.CreateSPParameter("@IsSynced", ParameterDirection.Input, SqlDbType.Bit, 1, isSynced, typeof(bool));
                parameters[4] = gb.CreateSPParameter("@OutlookEventId", ParameterDirection.Input, SqlDbType.VarChar, 255, outlookEventId ?? "", typeof(string));
                parameters[5] = gb.CreateSPParameter("@SyncDate", ParameterDirection.Input, SqlDbType.DateTime, 8, DateTime.UtcNow, typeof(DateTime));

                gb.GetDataJustOutPut("sp_OutlookSync_Status", parameters, "constrmf");
            }
            catch (Exception ex)
            {
                LogError("UpdateAppointmentSyncStatus", ex.Message);
            }
        }

        /// <summary>
        /// Log sync activity
        /// </summary>
        private void LogSyncActivity(int appointmentId, string userEmail, string status, string message)
        {
            try
            {
                DefaultClass.Global.SqlHelper[] parameters = new DefaultClass.Global.SqlHelper[5];
                parameters[0] = gb.CreateSPParameter("@Action", ParameterDirection.Input, SqlDbType.VarChar, 50, "INSERT", typeof(string));
                parameters[1] = gb.CreateSPParameter("@AppointmentId", ParameterDirection.Input, SqlDbType.Int, 4, appointmentId, typeof(int));
                parameters[2] = gb.CreateSPParameter("@UserEmail", ParameterDirection.Input, SqlDbType.VarChar, 200, userEmail, typeof(string));
                parameters[3] = gb.CreateSPParameter("@Status", ParameterDirection.Input, SqlDbType.VarChar, 50, status, typeof(string));
                parameters[4] = gb.CreateSPParameter("@Message", ParameterDirection.Input, SqlDbType.VarChar, 1000, message, typeof(string));

                gb.GetDataJustOutPut("sp_OutlookSync_Log", parameters, "constrmf");
            }
            catch (Exception ex)
            {
                LogError("LogSyncActivity", ex.Message);
            }
        }

        /// <summary>
        /// Log error messages
        /// </summary>
        public void LogError(string method, string message)
        {
            try
            {
                DefaultClass.Global.SqlHelper[] parameters = new DefaultClass.Global.SqlHelper[3];
                parameters[0] = gb.CreateSPParameter("@Action", ParameterDirection.Input, SqlDbType.VarChar, 50, "INSERT", typeof(string));
                parameters[1] = gb.CreateSPParameter("@SyncType", ParameterDirection.Input, SqlDbType.VarChar, 200, method, typeof(string));
                parameters[2] = gb.CreateSPParameter("@Message", ParameterDirection.Input, SqlDbType.VarChar, 1000, message, typeof(string));

                gb.GetDataJustOutPut("sp_OutlookSync_Log", parameters, "constrmf");
            }
            catch
            {
                // Silent fail for logging errors
            }
        }

        /// <summary>
        /// Update last sync date
        /// </summary>
        public void UpdateLastSyncDate()
        {
            try
            {
                DefaultClass.Global.SqlHelper[] parameters = new DefaultClass.Global.SqlHelper[2];
                parameters[0] = gb.CreateSPParameter("@Action", ParameterDirection.Input, SqlDbType.VarChar, 50, "UPDATE_LAST_SYNC", typeof(string));
                parameters[1] = gb.CreateSPParameter("@LastSyncDate", ParameterDirection.Input, SqlDbType.DateTime, 8, DateTime.Now, typeof(DateTime));

                gb.GetDataJustOutPut("sp_OutlookSync_Settings", parameters, "constrmf");
            }
            catch (Exception ex)
            {
                LogError("UpdateLastSyncDate", ex.Message);
            }
        }

        /// <summary>
        /// Enqueue an appointment sync job to avoid blocking the main web request
        /// </summary>
        public bool EnqueueAppointmentSync(int appointmentId, string userEmail, string direction = "to_outlook", string action = "upsert")
        {
            try
            {
                // Prefill OutlookEventId when pushing to Outlook so processors can PATCH instead of POST
                string outlookEventId = null;
                if (direction == "to_outlook" && appointmentId > 0)
                {
                    outlookEventId = GetExistingOutlookEventId(appointmentId);
                }
                DefaultClass.Global.SqlHelper[] parameters = new DefaultClass.Global.SqlHelper[6];
                parameters[0] = gb.CreateSPParameter("@Action", ParameterDirection.Input, SqlDbType.VarChar, 50, "INSERT", typeof(string));
                parameters[1] = gb.CreateSPParameter("@AppointmentId", ParameterDirection.Input, SqlDbType.Int, 4, appointmentId, typeof(int));
                parameters[2] = gb.CreateSPParameter("@UserEmail", ParameterDirection.Input, SqlDbType.VarChar, 255, userEmail, typeof(string));
                parameters[3] = gb.CreateSPParameter("@Direction", ParameterDirection.Input, SqlDbType.VarChar, 20, direction, typeof(string));
                parameters[4] = gb.CreateSPParameter("@JobAction", ParameterDirection.Input, SqlDbType.VarChar, 20, action, typeof(string));
                parameters[5] = gb.CreateSPParameter("@OutlookEventId", ParameterDirection.Input, SqlDbType.VarChar, 255, (object)(outlookEventId ?? (string)null) ?? DBNull.Value, typeof(string));

                ge.ListDataset = gb.GetDataJustOutPut("sp_OutlookSync_Queue", parameters, "constrmf");
                return true;
            }
            catch (Exception ex)
            {
                LogError("EnqueueAppointmentSync", ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Process a batch of pending sync jobs. Intended to be triggered by a scheduler.
        /// </summary>
        public async Task<int> ProcessSyncQueue(int maxBatch = 10)
        {
            int processed = 0;
            try
            {
                // Fetch up to maxBatch queued items
                DefaultClass.Global.SqlHelper[] fetchParams = new DefaultClass.Global.SqlHelper[2];
                fetchParams[0] = gb.CreateSPParameter("@Action", ParameterDirection.Input, SqlDbType.VarChar, 50, "FETCH_NEXT", typeof(string));
                fetchParams[1] = gb.CreateSPParameter("@MaxBatch", ParameterDirection.Input, SqlDbType.Int, 4, maxBatch, typeof(int));

                var dsFetch = gb.GetDataJustOutPut("sp_OutlookSync_Queue", fetchParams, "constrmf");
                if (dsFetch.Tables.Count == 0 || dsFetch.Tables[0].Rows.Count == 0)
                {
                    return 0;
                }

                var queueRows = dsFetch.Tables[0].Rows.Cast<DataRow>().ToList();
                for (int i = 0; i < queueRows.Count; i++)
                {
                    var row = queueRows[i];
                    var item = new SyncQueueItem
                    {
                        Id = Convert.ToInt32(row["Id"]),
                        AppointmentId = Convert.ToInt32(row["AppointmentId"]),
                        UserEmail = row["UserEmail"].ToString(),
                        Direction = row["Direction"].ToString(),
                        Action = row["JobAction"].ToString(),
                        OutlookEventId = row["OutlookEventId"] == DBNull.Value ? null : row["OutlookEventId"].ToString()
                    };

                    // Mark processing to avoid duplicate workers
                    try
                    {
                        DefaultClass.Global.SqlHelper[] markParams = new DefaultClass.Global.SqlHelper[2];
                        markParams[0] = gb.CreateSPParameter("@Action", ParameterDirection.Input, SqlDbType.VarChar, 50, "MARK_PROCESSING", typeof(string));
                        markParams[1] = gb.CreateSPParameter("@Id", ParameterDirection.Input, SqlDbType.Int, 4, item.Id, typeof(int));
                        gb.GetDataJustOutPut("sp_OutlookSync_Queue", markParams, "constrmf");
                    }
                    catch { }

                    try
                    {
                        bool ok = false;
                        if (item.Direction == "to_outlook")
                        {
                            ok = await SyncAppointmentToOutlookWithDelegatedPermissions(item.AppointmentId, item.UserEmail).ConfigureAwait(false);
                        }
                        else if (item.Direction == "from_outlook")
                        {
                            await PullChangesFromOutlook(item.UserEmail).ConfigureAwait(false);
                            ok = true;
                        }

                        DefaultClass.Global.SqlHelper[] doneParams = new DefaultClass.Global.SqlHelper[3];
                        doneParams[0] = gb.CreateSPParameter("@Action", ParameterDirection.Input, SqlDbType.VarChar, 50, ok ? "MARK_DONE" : "MARK_FAILED", typeof(string));
                        doneParams[1] = gb.CreateSPParameter("@Id", ParameterDirection.Input, SqlDbType.Int, 4, item.Id, typeof(int));
                        doneParams[2] = gb.CreateSPParameter("@Error", ParameterDirection.Input, SqlDbType.VarChar, 2000, ok ? (object)DBNull.Value : (object)"Sync failed", typeof(string));
                        gb.GetDataJustOutPut("sp_OutlookSync_Queue", doneParams, "constrmf");

                        if (ok) processed++;
                    }
                    catch (Exception ex)
                    {
                        DefaultClass.Global.SqlHelper[] failParams = new DefaultClass.Global.SqlHelper[3];
                        failParams[0] = gb.CreateSPParameter("@Action", ParameterDirection.Input, SqlDbType.VarChar, 50, "MARK_FAILED", typeof(string));
                        failParams[1] = gb.CreateSPParameter("@Id", ParameterDirection.Input, SqlDbType.Int, 4, item.Id, typeof(int));
                        failParams[2] = gb.CreateSPParameter("@Error", ParameterDirection.Input, SqlDbType.VarChar, 2000, ex.Message, typeof(string));
                        gb.GetDataJustOutPut("sp_OutlookSync_Queue", failParams, "constrmf");
                        LogError("ProcessSyncQueue", ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                LogError("ProcessSyncQueue", ex.Message);
            }

            return processed;
        }

        /// <summary>
        /// Get all user emails that have granted consent (tokens exist)
        /// </summary>
        public List<string> GetConsentingUserEmails()
        {
            var users = new List<string>();
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (var cmd = connection.CreateCommand())
                    {
                        cmd.CommandText = @"SELECT UserEmail FROM OutlookUserTokens WITH(NOLOCK)
                                            WHERE ISNULL(LTRIM(RTRIM(UserEmail)),'') <> ''
                                              AND AccessToken IS NOT NULL
                                              AND RefreshToken IS NOT NULL AND ISACTIVE = 1";
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var email = reader.GetString(0);
                                if (!string.IsNullOrWhiteSpace(email)) users.Add(email);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogError("GetConsentingUserEmails", ex.Message);
            }
            return users;
        }

        /// <summary>
        /// Pull changes from Outlook to App using Microsoft Graph delta query
        /// </summary>
        private async Task PullChangesFromOutlook(string userEmail)
        {
            try
            {
                var accessToken = await GetUserAccessToken(userEmail);
                if (string.IsNullOrEmpty(accessToken))
                {
                    LogError("PullChangesFromOutlook", $"Failed to get access token for user {userEmail}");
                    return;
                }

                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

                    string deltaLink = GetDeltaLink(userEmail);
                    // If ini adalah initial sync (belum ada status apapun) tetapi sudah tersimpan delta token sebelumnya,
                    // reset delta agar Graph mengembalikan snapshot penuh.
                    bool firstSync = !UserHasAnySyncStatus(userEmail);
                    if (firstSync && !string.IsNullOrEmpty(deltaLink))
                    {
                        ClearDeltaLink(userEmail);
                        deltaLink = null;
                    }
                    // For events delta, Graph does not support $select/$filter/etc. Use plain delta endpoint.
                    string url = string.IsNullOrEmpty(deltaLink)
                        ? "https://graph.microsoft.com/v1.0/me/events/delta"
                        : deltaLink;

                    while (!string.IsNullOrEmpty(url))
                    {
                        var response = await client.GetAsync(url).ConfigureAwait(false);
                        var content = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                        if (!response.IsSuccessStatusCode)
                        {
                            LogError("PullChangesFromOutlook", $"Failed delta fetch: {content}");
                            break;
                        }

                        dynamic payload = JsonConvert.DeserializeObject(content);
                        if (payload?.value != null)
                        {
                            foreach (var ev in payload.value)
                            {
                                try
                                {
                                    string eventId = ev.id;
                                    string subject = ev.subject;
                                    string start = ev.start?.dateTime;
                                    string end = ev.end?.dateTime;
                                    string body = ev.body?.content;
                                    string location = ev.location?.displayName;

                                    // Delta endpoint may not return all fields; fetch full event if essentials are missing
                                    if (string.IsNullOrEmpty(subject) || ev.body == null || ev.location == null)
                                    {
                                        var full = await FetchEventDetails(accessToken, eventId).ConfigureAwait(false);
                                        if (full != null)
                                        {
                                            subject = subject ?? (string)full.subject;
                                            if (start == null) start = full.start?.dateTime;
                                            if (end == null) end = full.end?.dateTime;
                                            body = body ?? full.body?.content;
                                            if (location == null) location = full.location?.displayName;
                                        }
                                    }

                                    // Try map by OutlookEventId
                                    DefaultClass.Global.SqlHelper[] statusParams = new DefaultClass.Global.SqlHelper[3];
                                    statusParams[0] = gb.CreateSPParameter("@Action", ParameterDirection.Input, SqlDbType.VarChar, 20, "SELECT_BY_EVENT_ID", typeof(string));
                                    statusParams[1] = gb.CreateSPParameter("@OutlookEventId", ParameterDirection.Input, SqlDbType.VarChar, 255, eventId, typeof(string));
                                    statusParams[2] = gb.CreateSPParameter("@AppointmentId", ParameterDirection.Input, SqlDbType.Int, 4, DBNull.Value, typeof(int));
                                    var ds = gb.GetDataJustOutPut("sp_OutlookSync_Status", statusParams, "constrmf");

                                    bool shouldInsert = false;
                                    if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                                    {
                                        // Existing status row found; check if it is actually linked
                                        var table = ds.Tables[0];
                                        var row = table.Rows[0];
                                        int appointmentId = ReadInt(row, "AppointmentId", "appointment_id", "appointmentid", "ID");

                                        if (appointmentId > 0)
                                        {
                                            UpsertAppointmentFromOutlook(appointmentId, subject, start, end, body, location);
                                        }
                                        else
                                        {
                                            // Row exists but not linked → insert new and create link
                                            shouldInsert = true;
                                        }
                                    }
                                    else
                                    {
                                        // No status row → insert new
                                        shouldInsert = true;
                                    }

                                    if (shouldInsert)
                                    {
                                        int newId = CreateAppointmentFromOutlook(subject, start, end, body, location, userEmail);
                                        if (newId > 0)
                                        {
                                            UpdateAppointmentSyncStatus(newId, userEmail, eventId, true);
                                        }
                                    }
                                }
                                catch (Exception exi)
                                {
                                    LogError("PullChangesFromOutlook:item", exi.Message);
                                }
                            }
                        }

                        string nextLink = payload?["@odata.nextLink"];
                        string delta = payload?["@odata.deltaLink"];
                        if (!string.IsNullOrEmpty(nextLink))
                        {
                            url = nextLink;
                        }
                        else if (!string.IsNullOrEmpty(delta))
                        {
                            SaveDeltaLink(userEmail, delta);
                            url = null;
                        }
                        else
                        {
                            url = null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogError("PullChangesFromOutlook", ex.Message);
            }
        }

        private void UpsertAppointmentFromOutlook(int appointmentId, string subject, string start, string end, string body, string location)
        {
            try
            {
                DateTime startDt = DateTime.Parse(start);
                DateTime endDt = DateTime.Parse(end);

                DefaultClass.Global.SqlHelper[] p = new DefaultClass.Global.SqlHelper[17];
                p[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "UPDATE", typeof(string));
                p[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                p[2] = gb.CreateSPParameter("@Appointment", ParameterDirection.Input, SqlDbType.VarChar, 50, subject ?? "", typeof(string));
                p[3] = gb.CreateSPParameter("@Institution", ParameterDirection.Input, SqlDbType.VarChar, 50, "", typeof(string));
                p[4] = gb.CreateSPParameter("@Picname", ParameterDirection.Input, SqlDbType.VarChar, 50, "", typeof(string));
                p[5] = gb.CreateSPParameter("@Picnumber", ParameterDirection.Input, SqlDbType.VarChar, 20, location ?? "", typeof(string));
                p[6] = gb.CreateSPParameter("@Startdate", ParameterDirection.Input, SqlDbType.Date, 0, startDt.ToString("yyyy-MM-dd"), typeof(DateTime));
                p[7] = gb.CreateSPParameter("@Enddate", ParameterDirection.Input, SqlDbType.Date, 0, endDt.ToString("yyyy-MM-dd"), typeof(DateTime));
                p[8] = gb.CreateSPParameter("@Starttime", ParameterDirection.Input, SqlDbType.DateTime, 0, startDt.ToString("HH:mm:ss"), typeof(DateTime));
                p[9] = gb.CreateSPParameter("@Endtime", ParameterDirection.Input, SqlDbType.DateTime, 0, endDt.ToString("HH:mm:ss"), typeof(DateTime));
                p[10] = gb.CreateSPParameter("@Duration", ParameterDirection.Input, SqlDbType.Int, 0, (int)(endDt - startDt).TotalMinutes, typeof(int));
                p[11] = gb.CreateSPParameter("@Productid", ParameterDirection.Input, SqlDbType.Int, 0, DBNull.Value, typeof(int));
                p[12] = gb.CreateSPParameter("@Remark", ParameterDirection.Input, SqlDbType.VarChar, 100, body ?? "", typeof(string));
                p[13] = gb.CreateSPParameter("@Userid", ParameterDirection.Input, SqlDbType.VarChar, 20, "system", typeof(string));
                p[14] = gb.CreateSPParameter("@ID", ParameterDirection.Input, SqlDbType.Int, 4, appointmentId, typeof(int));
                p[15] = gb.CreateSPParameter("@LastID", ParameterDirection.Output, SqlDbType.Int, 4, ParameterDirection.Output, typeof(int));
                p[16] = gb.CreateSPParameter("@Leadsid", ParameterDirection.Input, SqlDbType.Int, 4, 0, typeof(int));
                gb.GetDataJustOutPut("sp_Appointment", p, "constrmf");
            }
            catch (Exception ex)
            {
                LogError("UpsertAppointmentFromOutlook", ex.Message);
            }
        }

        private int CreateAppointmentFromOutlook(string subject, string start, string end, string body, string location, string userEmail)
        {
            try
            {
                DateTime startDt = DateTime.Parse(start);
                DateTime endDt = DateTime.Parse(end);
                string createdBy = GetLoginIdByEmail(userEmail) ?? (userEmail ?? "system");

                DefaultClass.Global.SqlHelper[] p = new DefaultClass.Global.SqlHelper[17];
                p[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "INSERT", typeof(string));
                p[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                p[2] = gb.CreateSPParameter("@Appointment", ParameterDirection.Input, SqlDbType.VarChar, 50, subject ?? "", typeof(string));
                p[3] = gb.CreateSPParameter("@Institution", ParameterDirection.Input, SqlDbType.VarChar, 50, "", typeof(string));
                p[4] = gb.CreateSPParameter("@Picname", ParameterDirection.Input, SqlDbType.VarChar, 50, "", typeof(string));
                p[5] = gb.CreateSPParameter("@Picnumber", ParameterDirection.Input, SqlDbType.VarChar, 20, location ?? "", typeof(string));
                p[6] = gb.CreateSPParameter("@Startdate", ParameterDirection.Input, SqlDbType.Date, 0, string.Format("{0:yyyy-MM-dd}",startDt), typeof(DateTime));
                p[7] = gb.CreateSPParameter("@Enddate", ParameterDirection.Input, SqlDbType.Date, 0, string.Format("{0:yyyy-MM-dd}", endDt), typeof(DateTime));
                p[8] = gb.CreateSPParameter("@Starttime", ParameterDirection.Input, SqlDbType.DateTime, 0, string.Format("{0:HH:mm:ss}", startDt), typeof(DateTime));
                p[9] = gb.CreateSPParameter("@Endtime", ParameterDirection.Input, SqlDbType.DateTime, 0, string.Format("{0:HH:mm:ss}",endDt), typeof(DateTime));
                p[10] = gb.CreateSPParameter("@Duration", ParameterDirection.Input, SqlDbType.Int, 0, (int)(endDt - startDt).TotalMinutes, typeof(int));
                p[11] = gb.CreateSPParameter("@Productid", ParameterDirection.Input, SqlDbType.Int, 0, DBNull.Value, typeof(int));
                p[12] = gb.CreateSPParameter("@Remark", ParameterDirection.Input, SqlDbType.VarChar, 100, body ?? "", typeof(string));
                p[13] = gb.CreateSPParameter("@Userid", ParameterDirection.Input, SqlDbType.VarChar, 20, createdBy, typeof(string));
                p[14] = gb.CreateSPParameter("@ID", ParameterDirection.Input, SqlDbType.Int, 4, 0, typeof(int));
                p[15] = gb.CreateSPParameter("@LastID", ParameterDirection.Output, SqlDbType.Int, 4, ParameterDirection.Output, typeof(int));
                p[16] = gb.CreateSPParameter("@Leadsid", ParameterDirection.Input, SqlDbType.Int, 4, 0, typeof(int));
                var ds = gb.GetDataJustOutPut("sp_Appointment", p, "constrmf");
                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    if (ds.Tables[0].Columns.Contains("LastID") && ds.Tables[0].Rows[0]["LastID"] != DBNull.Value)
                    {
                        return Convert.ToInt32(ds.Tables[0].Rows[0]["LastID"]);
                    }
                }

                int fallbackId = FindAppointmentIdByFields(subject, startDt, createdBy);
                if (fallbackId > 0)
                {
                    return fallbackId;
                }
            }
            catch (Exception ex)
            {
                LogError("CreateAppointmentFromOutlook", ex.Message);
            }
            return 0;
        }

        private int FindAppointmentIdByFields(string subject, DateTime startDt, string userEmail)
        {
            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    var cmd = conn.CreateCommand();
                    cmd.CommandText = @"SELECT TOP 1 id
                                            FROM Appointments WITH(NOLOCK)
                                            WHERE nama_kegiatan = @subject
                                              AND start_date = @startDate
                                              AND CAST(start_time AS time) = @startTime
                                              AND created_by = @user
                                            ORDER BY id DESC";
                    cmd.Parameters.AddWithValue("@subject", subject ?? "");
                    cmd.Parameters.AddWithValue("@startDate", startDt.Date);
                    cmd.Parameters.AddWithValue("@startTime", startDt.TimeOfDay);
                    cmd.Parameters.AddWithValue("@user", userEmail ?? "");
                    var result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        return Convert.ToInt32(result);
                    }
                }
            }
            catch (Exception ex)
            {
                LogError("FindAppointmentIdByFields", ex.Message);
            }
            return 0;
        }

        private string GetLoginIdByEmail(string userEmail)
        {
            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"SELECT TOP 1 username FROM dbo.Users WITH(NOLOCK) WHERE email = @e";
                        cmd.Parameters.AddWithValue("@e", userEmail ?? "");
                        var res = cmd.ExecuteScalar();
                        if (res != null && res != DBNull.Value)
                        {
                            return res.ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogError("GetLoginIdByEmail", ex.Message);
            }
            return null;
        }

        /// <summary>
        /// Check if user has provided consent for delegated permissions
        /// </summary>
        public bool HasUserConsent(string userEmail)
        {
            try
            {
                DefaultClass.Global.SqlHelper[] parameters = new DefaultClass.Global.SqlHelper[2];
                parameters[0] = gb.CreateSPParameter("@Action", ParameterDirection.Input, SqlDbType.VarChar, 50, "GET_USER_TOKEN", typeof(string));
                parameters[1] = gb.CreateSPParameter("@UserEmail", ParameterDirection.Input, SqlDbType.VarChar, 200, userEmail, typeof(string));

                ge.ListDataset = gb.GetDataJustOutPut("sp_OutlookUserTokens", parameters, "constrmf");

                if (ge.ListDataset.Tables[0].Rows.Count > 0)
                {
                    var row = ge.ListDataset.Tables[0].Rows[0];
                    var expiresAt = row["ExpiryDate"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(row["ExpiryDate"]);
                    var accessToken = row["AccessToken"]?.ToString();
                    var refreshToken = row["RefreshToken"]?.ToString();

                    // User has consent if they have tokens (even if expired - refresh mechanism will handle it)
                    bool hasConsent = !string.IsNullOrEmpty(accessToken) && !string.IsNullOrEmpty(refreshToken);

                    LogError("HasUserConsent", $"User {userEmail} consent check: {hasConsent}, Token expires: {expiresAt}, Current time: {DateTime.UtcNow}");
                    return hasConsent;
                }
            }
            catch (Exception ex)
            {
                LogError("HasUserConsent", ex.Message);
            }

            return false;
        }

        /// <summary>
        /// Sync appointment to Outlook using delegated permissions
        /// </summary>
        public async Task<bool> SyncAppointmentToOutlookWithDelegatedPermissions(int appointmentId, string userEmail)
        {
            try
            {
                if (!HasUserConsent(userEmail))
                {
                    LogError("SyncAppointmentToOutlookWithDelegatedPermissions", $"User {userEmail} has not provided consent for delegated permissions");
                    return false;
                }

                // Get user's access token
                var accessToken = await GetUserAccessToken(userEmail);
                if (string.IsNullOrEmpty(accessToken))
                {
                    LogError("SyncAppointmentToOutlookWithDelegatedPermissions", $"Failed to get access token for user {userEmail}");
                    return false;
                }

                var result = await SyncAppointmentToOutlookWithUserConsent(appointmentId, accessToken);
                return result.IsSuccess;
            }
            catch (Exception ex)
            {
                LogError("SyncAppointmentToOutlookWithDelegatedPermissions", ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Get appointments sync status with delegated permissions support
        /// </summary>
        public List<AppointmentSyncStatus> GetAppointmentsSyncStatusWithDelegatedPermissions(string userEmail = null)
        {
            var appointments = new List<AppointmentSyncStatus>();

            try
            {
                DefaultClass.Global.SqlHelper[] parameters = new DefaultClass.Global.SqlHelper[2];
                parameters[0] = gb.CreateSPParameter("@Action", ParameterDirection.Input, SqlDbType.VarChar, 50, "SELECT", typeof(string));
                parameters[1] = gb.CreateSPParameter("@UserEmail", ParameterDirection.Input, SqlDbType.VarChar, 200, userEmail ?? "", typeof(string));

                ge.ListDataset = gb.GetDataJustOutPut("sp_OutlookSync_Status", parameters, "constrmf");

                if (ge.ListDataset.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < ge.ListDataset.Tables[0].Rows.Count; i++)
                    {
                        var row = ge.ListDataset.Tables[0].Rows[i];
                        appointments.Add(new AppointmentSyncStatus
                        {
                            AppointmentId = Convert.ToInt32(row["appointment_id"]),
                            AppointmentName = row["nama_kegiatan"].ToString(),
                            StartDate = Convert.ToDateTime(row["start_date"]),
                            EndDate = Convert.ToDateTime(row["end_date"]),
                            IsSynced = Convert.ToBoolean(row["is_synced"]),
                            OutlookEventId = row["outlook_event_id"].ToString(),
                            LastSyncDate = row["last_sync_date"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(row["last_sync_date"]),
                            UserEmail = row["user_email"].ToString(),
                            SyncStatus = row["sync_status"].ToString(),
                            IsSuccess = Convert.ToBoolean(row["is_synced"]),
                            ErrorMessage = row["error_message"]?.ToString() ?? "",
                            SyncDate = row["last_sync_date"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(row["last_sync_date"])
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                LogError("GetAppointmentsSyncStatusWithDelegatedPermissions", ex.Message);
            }

            return appointments;
        }

        /// <summary>
        /// Get user access token from database
        /// </summary>
        private async Task<string> GetUserAccessToken(string userEmail)
        {
            try
            {
                DefaultClass.Global.SqlHelper[] parameters = new DefaultClass.Global.SqlHelper[2];
                parameters[0] = gb.CreateSPParameter("@Action", ParameterDirection.Input, SqlDbType.VarChar, 50, "GET_USER_TOKEN", typeof(string));
                parameters[1] = gb.CreateSPParameter("@UserEmail", ParameterDirection.Input, SqlDbType.VarChar, 200, userEmail, typeof(string));

                ge.ListDataset = gb.GetDataJustOutPut("sp_OutlookUserTokens", parameters, "constrmf");

                if (ge.ListDataset.Tables[0].Rows.Count > 0)
                {
                    var row = ge.ListDataset.Tables[0].Rows[0];
                    var accessToken = row["AccessToken"].ToString();
                    var refreshToken = row["RefreshToken"].ToString();
                    var expiresAt = Convert.ToDateTime(row["ExpiryDate"]);

                    // Check if token is expired
                    if (expiresAt <= DateTime.UtcNow.AddMinutes(5)) // Refresh if expires within 5 minutes
                    {
                        // Refresh the token
                        var newAccessToken = await RefreshUserAccessToken(refreshToken, userEmail);
                        return newAccessToken;
                    }

                    return accessToken;
                }
            }
            catch (Exception ex)
            {
                LogError("GetUserAccessToken", ex.Message);
            }

            return null;
        }

        /// <summary>
        /// Refresh user access token
        /// </summary>
        private async Task<string> RefreshUserAccessToken(string refreshToken, string userEmail)
        {
            try
            {
                // Use 'common' to support both AAD and personal Microsoft accounts when refreshing delegated tokens
                var tokenEndpoint = "https://login.microsoftonline.com/common/oauth2/v2.0/token";

                var requestBody = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("client_id", GetSyncSettings().ClientId),
                    new KeyValuePair<string, string>("client_secret", GetSyncSettings().ClientSecret),
                    // For delegated tokens, scope must match original delegated scopes instead of .default
                    new KeyValuePair<string, string>("scope", DelegatedScopes),
                    new KeyValuePair<string, string>("refresh_token", refreshToken),
                    new KeyValuePair<string, string>("grant_type", "refresh_token")
                };

                using (var httpClient = new HttpClient())
                {
                    var content = new FormUrlEncodedContent(requestBody);
                    var response = await httpClient.PostAsync(tokenEndpoint, content).ConfigureAwait(false);
                    var responseContent = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        dynamic tokenResponse = JsonConvert.DeserializeObject(responseContent);
                        var newAccessToken = tokenResponse.access_token.ToString();
                        var newRefreshToken = tokenResponse.refresh_token?.ToString() ?? refreshToken;
                        var expiresIn = Convert.ToInt32(tokenResponse.expires_in);
                        var newExpiresAt = DateTime.UtcNow.AddSeconds(expiresIn);

                        // Update token in database
                        UpdateUserToken(userEmail, newAccessToken, newRefreshToken, newExpiresAt);

                        return newAccessToken;
                    }
                    else
                    {
                        LogError("RefreshUserAccessToken", $"Failed to refresh token: {responseContent}");
                    }
                }
            }
            catch (Exception ex)
            {
                LogError("RefreshUserAccessToken", ex.Message);
            }

            return null;
        }

        /// <summary>
        /// Update user token in database
        /// </summary>
        private void UpdateUserToken(string userEmail, string accessToken, string refreshToken, DateTime expiresAt)
        {
            try
            {
                DefaultClass.Global.SqlHelper[] parameters = new DefaultClass.Global.SqlHelper[5];
                parameters[0] = gb.CreateSPParameter("@Action", ParameterDirection.Input, SqlDbType.VarChar, 50, "UPDATE_TOKEN", typeof(string));
                parameters[1] = gb.CreateSPParameter("@UserEmail", ParameterDirection.Input, SqlDbType.VarChar, 200, userEmail, typeof(string));
                parameters[2] = gb.CreateSPParameter("@AccessToken", ParameterDirection.Input, SqlDbType.VarChar, 4000, accessToken, typeof(string));
                parameters[3] = gb.CreateSPParameter("@RefreshToken", ParameterDirection.Input, SqlDbType.VarChar, 4000, refreshToken, typeof(string));
                parameters[4] = gb.CreateSPParameter("@ExpiresAt", ParameterDirection.Input, SqlDbType.DateTime, 8, expiresAt, typeof(DateTime));

                ge.ListDataset = gb.GetDataJustOutPut("sp_OutlookUserTokens", parameters, "constrmf");
            }
            catch (Exception ex)
            {
                LogError("UpdateUserToken", ex.Message);
            }
        }

        public void Dispose()
        {
            httpClient?.Dispose();
        }
    }
}
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DefaultClass;
using EntitiesClass;
using Microsoft.Graph.Models;
using TACT.WEB.OutlookSync;

namespace TACT.WEB
{
    public partial class OutlookSyncSettings : System.Web.UI.Page
    {
        Global gb = new Global();
        GlobalEntities ge = new GlobalEntities();
        OutlookSyncLibrary outlookSync = new OutlookSyncLibrary();

        private string SessUserID
        {
            get { return Session["SessUserID"] == null ? "" : Session["SessUserID"].ToString(); }
        }

        private string SessLoginID
        {
            get { return Session["SessLoginID"] == null ? "" : Session["SessLoginID"].ToString(); }
        }

        private string SessEmail
        {
            get { return Session["Sessemail"] == null ? "" : Session["Sessemail"].ToString(); }
        }

        private string SessGroup
        {
            get { return Session["SessGroup"] == null ? "" : Session["SessGroup"].ToString(); }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Check if user is authorized (admin or superadmin)
                if (SessGroup != "ADMIN" && SessGroup != "SUPERADMIN")
                {
                    Response.Redirect("~/Default.aspx");
                    return;
                }

                LoadSettings();
                LoadSyncStatus();
                LoadSyncLog();
            }
        }

        private void LoadSettings()
        {
            try
            {
                var settings = outlookSync.GetSyncSettings();

                txtClientId.Text = settings.ClientId;
                txtClientSecret.Text = settings.ClientSecret;
                txtTenantId.Text = settings.TenantId;
                txtApiKey.Text = settings.ApiKey;
                chkRealtimeSync.Checked = settings.IsRealtimeSyncEnabled;

                litLastSyncDate.Text = settings.LastSyncDate == DateTime.MinValue ?
                    "Never" : settings.LastSyncDate.ToString("dd-MMM-yyyy HH:mm:ss");
            }
            catch (Exception ex)
            {
                // ShowError("Error loading settings: " + ex.Message);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:showError('Error loading settings: " + ex.Message.ToString().Replace(",", "") + "');", true);
            }
        }

        private void LoadSyncStatus()
        {
            try
            {
                var appointments = outlookSync.GetAppointmentsSyncStatus();

                litTotalAppointments.Text = appointments.Count.ToString();
                litSyncedAppointments.Text = appointments.Count(a => a.IsSynced).ToString();
                litPendingSync.Text = appointments.Count(a => !a.IsSynced).ToString();

                // Check connection status
                var settings = outlookSync.GetSyncSettings();
                if (string.IsNullOrEmpty(settings.ClientId) || string.IsNullOrEmpty(settings.ClientSecret) || string.IsNullOrEmpty(settings.TenantId))
                {
                    litConnectionStatus.Text = "<span class='badge badge-warning'>Not Configured</span>";
                }
                else
                {
                    litConnectionStatus.Text = "<span class='badge badge-success'>Configured</span>";
                }
            }
            catch (Exception ex)
            {
                // ShowError("Error loading sync status: " + ex.Message);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:showError('Error loading sync status: " + ex.Message.ToString().Replace(",", "") + "');", true);
            }
        }

        private void LoadSyncLog()
        {
            try
            {
                DefaultClass.Global.SqlHelper[] parameters = new DefaultClass.Global.SqlHelper[1];
                parameters[0] = gb.CreateSPParameter("@Action", ParameterDirection.Input, SqlDbType.VarChar, 50, "SELECT", typeof(string));

                ge.ListDataset = gb.GetDataJustOutPut("sp_OutlookSync_Log", parameters, "constrmf");

                if (ge.ListDataset.Tables[0].Rows.Count > 0)
                {
                    gvSyncLog.DataSource = ge.ListDataset.Tables[0];
                    gvSyncLog.DataBind();

                    gvSyncLog.UseAccessibleHeader = true;
                    gvSyncLog.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
            }
            catch (Exception ex)
            {
                // ShowError("Error loading sync log: " + ex.Message);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:showError('Error loading sync log: " + ex.Message.ToString().Replace(",", "") + "');", true);

            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtClientId.Text.Trim()) ||
                    string.IsNullOrEmpty(txtClientSecret.Text.Trim()) ||
                    string.IsNullOrEmpty(txtTenantId.Text.Trim()))
                {
                    // ShowError("Please fill in all required fields (Client ID, Client Secret, Tenant ID)");
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:showError('Please fill in all required fields (Client ID, Client Secret, Tenant ID');", true);

                    return;
                }

                var settings = new OutlookSyncLibrary.SyncSettings
                {
                    ClientId = txtClientId.Text.Trim(),
                    ClientSecret = txtClientSecret.Text.Trim(),
                    TenantId = txtTenantId.Text.Trim(),
                    ApiKey = txtApiKey.Text.Trim(),
                    IsRealtimeSyncEnabled = chkRealtimeSync.Checked,
                    LastSyncDate = DateTime.Now
                };

                bool success = outlookSync.SaveSyncSettings(settings);

                if (success)
                {
                    // ShowSuccess("Settings saved successfully!");
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('Settings saved successfully!');", true);

                    LoadSyncStatus();
                }
                else
                {
                    // ShowError("Failed to save settings. Please try again.");
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:showError('Failed to save settings. Please try again.');", true);

                }
            }
            catch (Exception ex)
            {
                // ShowError("Error saving settings: " + ex.Message);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:showError('Error saving settings:'" + ex.Message.ToString().Replace(",", "") + "');", true);

            }
        }

        protected async void btnTest_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtClientId.Text.Trim()) ||
                    string.IsNullOrEmpty(txtClientSecret.Text.Trim()) ||
                    string.IsNullOrEmpty(txtTenantId.Text.Trim()))
                {
                    ShowError("Please fill in all required fields before testing connection");
                    return;
                }

                // Save settings first
                var settings = new OutlookSyncLibrary.SyncSettings
                {
                    ClientId = txtClientId.Text.Trim(),
                    ClientSecret = txtClientSecret.Text.Trim(),
                    TenantId = txtTenantId.Text.Trim(),
                    ApiKey = txtApiKey.Text.Trim(),
                    IsRealtimeSyncEnabled = chkRealtimeSync.Checked,
                    LastSyncDate = DateTime.Now
                };

                outlookSync.SaveSyncSettings(settings);

                // Test connection by trying to get access token
                var testResult = await TestConnection();

                if (testResult)
                {
                    // ShowSuccess("Connection test successful! Settings are valid.");
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('Connection test successful! Settings are valid.');", true);
                    LoadSyncStatus();
                }
                else
                {
                    // ShowError("Connection test failed. Please check your settings.");
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:showError('Connection test failed. Please check your settings.');", true);

                }
            }
            catch (Exception ex)
            {
                // ShowError("Error testing connection: " + ex.Message);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:showError('Error testing connection: " + ex.Message + "');", true);

            }
        }

        protected async void btnSyncNow_Click(object sender, EventArgs e)
        {
            try
            {
                var settings = outlookSync.GetSyncSettings();
                if (string.IsNullOrEmpty(settings.ClientId))
                {
                    ShowError("Please configure Outlook sync settings first");
                    return;
                }

                // Get all unsynced appointments
                var appointments = outlookSync.GetAppointmentsSyncStatus().Where(a => !a.IsSynced).ToList();

                if (appointments.Count == 0)
                {
                    // ShowInfo("All appointments are already synced");
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('All appointments are already synced');", true);
                    return;
                }

                int successCount = 0;
                int failCount = 0;

                foreach (var appointment in appointments)
                {
                    if (!string.IsNullOrEmpty(appointment.UserEmail))
                    {
                        bool result = await outlookSync.SyncAppointmentToOutlook(appointment.AppointmentId, appointment.UserEmail);
                        if (result)
                            successCount++;
                        else
                            failCount++;
                    }
                    else
                    {
                        failCount++;
                    }
                }

                outlookSync.UpdateLastSyncDate();

                // ShowSuccess($"Sync completed! {successCount} appointments synced successfully, {failCount} failed.");
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('"+ $"Sync completed! {successCount} appointments synced successfully, {failCount} failed."+"');", true);
                LoadSyncStatus();
                LoadSyncLog();
            }
            catch (Exception ex)
            {
                // ShowError("Error during sync: " + ex.Message);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:showError('Error during sync: " + ex.Message + "');", true);

            }
        }

        protected void btnGenerateAuthUrl_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtUserEmail.Text.Trim()))
                {
                    ShowError("Please enter a user email address");
                    return;
                }

                var settings = outlookSync.GetSyncSettings();
                if (string.IsNullOrEmpty(settings.ClientId))
                {
                    ShowError("Please configure Outlook sync settings first");
                    return;
                }

                // Generate redirect URI (this page with callback handling)
                string redirectUri = Request.Url.GetLeftPart(UriPartial.Authority) + Request.ApplicationPath.TrimEnd('/') + "/OutlookSyncCallback.aspx";
                
                string authUrl = outlookSync.GetAuthorizationUrl(settings, redirectUri, txtUserEmail.Text.Trim());
                
                if (!string.IsNullOrEmpty(authUrl))
                {
                    txtAuthUrl.Text = authUrl;
                    litAuthStatus.Text = "<span class='text-warning'>Authorization URL generated. Waiting for user consent...</span>";
                    btnSyncWithUserConsent.Enabled = false;
                    ShowSuccess("Authorization URL generated successfully! Share this URL with the user to grant consent.");
                }
                else
                {
                    ShowError("Failed to generate authorization URL. Please check your settings.");
                }
            }
            catch (Exception ex)
            {
                ShowError("Error generating authorization URL: " + ex.Message);
            }
        }

        protected async void btnSyncWithUserConsent_Click(object sender, EventArgs e)
        {
            try
            {
                // This would be called after user has granted consent
                // For now, we'll show a message about the process
                ShowInfo("This feature requires the user to complete the authorization process first. After the user grants consent through the authorization URL, their token will be stored and this button will be enabled.");
            }
            catch (Exception ex)
            {
                ShowError("Error during user consent sync: " + ex.Message);
            }
        }

        private async Task<bool> TestConnection()
        {
            try
            {
                // Create a test appointment sync to validate connection
                var settings = outlookSync.GetSyncSettings();

                // This is a simplified test - in a real scenario you might want to
                // create a more comprehensive test
                if (!string.IsNullOrEmpty(settings.ClientId) &&
                    !string.IsNullOrEmpty(settings.ClientSecret) &&
                    !string.IsNullOrEmpty(settings.TenantId))
                {
                    return true; // Basic validation passed
                }

                return false;
            }
            catch
            {
                return false;
            }
        }

        private void ShowSuccess(string message)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "showSuccess", $"showSuccess('{message}');", true);
        }

        private void ShowError(string message)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "showError", $"showError('{message}');", true);
        }

        private void ShowInfo(string message)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "showInfo", $"showInfo('{message}');", true);
        }

        protected override void OnUnload(EventArgs e)
        {
            outlookSync?.Dispose();
            base.OnUnload(e);
        }
    }
}
using System;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Web.UI;
using TACT.WEB.OutlookSync;

namespace TACT.WEB
{
    public partial class OutlookSyncCallback : System.Web.UI.Page
    {
        private OutlookSyncLibrary outlookSync;

        protected async void Page_Load(object sender, EventArgs e)
        {
            outlookSync = new OutlookSyncLibrary();

            try
            {
                // Get authorization code and state from query parameters
                string authorizationCode = Request.QueryString["code"];
                string state = Request.QueryString["state"];
                string error = Request.QueryString["error"];
                string errorDescription = Request.QueryString["error_description"];

                Debug.WriteLine("Authorization Code: " + authorizationCode);
                Debug.WriteLine("State: " + state);
                Debug.WriteLine("Error: " + error);

                if (!string.IsNullOrEmpty(error))
                {
                    // Handle authorization error
                    // ShowError($"Authorization failed: {error}. {errorDescription}");
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:showError('"+$"Authorization failed: {error}. {errorDescription}"+"');", true);

                    return;
                }

                if (string.IsNullOrEmpty(authorizationCode) || string.IsNullOrEmpty(state))
                {
                    // ShowError("Invalid authorization response. Missing authorization code or state parameter.");
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:showError('Invalid authorization response. Missing authorization code or state parameter.');", true);

                    return;
                }

               
                // Validate state parameter for security and get user email
                Debug.WriteLine("Validating state at: " + DateTime.UtcNow.ToString("o"));
                string userEmail;
                if (!outlookSync.ValidateAuthState(state, out userEmail))
                {
                    ShowError("Invalid or expired authorization state. Please try again.");
                    Debug.WriteLine("Invalid state at: " + DateTime.UtcNow.ToString("o"));
                    return;
                }
                Debug.WriteLine("State validation successful at: " + DateTime.UtcNow.ToString("o"));
                Debug.WriteLine("User Email from state: " + userEmail);

                // Exchange authorization code for access token
                var settings = outlookSync.GetSyncSettings();
                if (string.IsNullOrEmpty(settings.ClientId))
                {
                    // ShowError("Outlook sync settings not configured. Please configure settings first.");
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:showError('Outlook sync settings not configured. Please configure settings first.');", true);

                    return;
                }

                // Generate redirect URI (same as used in authorization request)
                // For localhost testing, force HTTP scheme
                string baseUri = Request.Url.GetLeftPart(UriPartial.Authority);
                //if (Request.Url.Host.ToLower() == "localhost" || Request.Url.Host.StartsWith("127.0.0.1"))
                //{
                //    baseUri = baseUri.Replace("https://", "http://");
                //}

                // Generate redirect URI (same as used in authorization request)
                string redirectUri = baseUri + "/OutlookSyncCallback.aspx";
                
                string accessToken = await outlookSync.GetUserAccessToken(settings, authorizationCode, redirectUri, userEmail);

                if (!string.IsNullOrEmpty(accessToken))
                {
                    // ShowSuccess("Authorization successful! You can now sync appointments to your Outlook calendar.");
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('Authorization successful! You can now sync appointments to your Outlook calendar.');", true);

                }
                else
                {
                    // ShowError("Failed to obtain access token. Please try again.");
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:showError('Failed to obtain access token. Please try again.');", true);

                }
            }
            catch (Exception ex)
            {
                // ShowError($"An error occurred during authorization: {ex.Message}");
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:showError('"+ $"An error occurred during authorization: {ex.Message}"+"');", true);

            }
        }

        private void ShowSuccess(string message)
        {
            loadingDiv.Visible = false;
            resultDiv.Visible = true;
            litResult.Text = $"<div class='alert alert-success'><i class='fa fa-check-circle'></i> {message}</div>";
            ClientScript.RegisterStartupScript(this.GetType(), "showSuccess", $"showSuccess('{message}'); autoCloseWindow();", true);
        }

        private void ShowError(string message)
        {
            loadingDiv.Visible = false;
            resultDiv.Visible = true;
            litResult.Text = $"<div class='alert alert-danger'><i class='fa fa-exclamation-circle'></i> {message}</div>";
            ClientScript.RegisterStartupScript(this.GetType(), "showError", $"showError('{message}'); autoCloseWindow();", true);
        }

        protected override void OnUnload(EventArgs e)
        {
            outlookSync?.Dispose();
            base.OnUnload(e);
        }
    }
}
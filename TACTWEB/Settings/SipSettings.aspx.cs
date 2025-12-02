using System;
using System.IO;
using System.Web.UI;

namespace TACT.WEB.Settings
{
    public partial class SipSettings : Page
    {
        private string SessLoginID { get { return Session["SessLoginID"] == null ? "" : Session["SessLoginID"].ToString(); } }
        private string SessName { get { return Session["SessName"] == null ? "" : Session["SessName"].ToString(); } }
        private string SessExt { get { return Session["SessExt"] == null ? "" : Session["SessExt"].ToString(); } }

        private string SettingsPath
        {
            get
            {
                var dir = Server.MapPath("~/App_Data/sip");
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                return Path.Combine(dir, "global.json");
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtExt.Text = SessExt;
                txtDisplay.Text = SessName;
                LoadSettings();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                var data = new
                {
                    server = txtServer.Text.Trim(),
                    wss = txtWss.Text.Trim(),
                    password = txtPassword.Text
                };
                var json = Newtonsoft.Json.JsonConvert.SerializeObject(data);
                File.WriteAllText(SettingsPath, json);
                // litMsg.Text = "<div class='text-success ml-2'>Saved</div>";

                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('Saved');", true);
            }
            catch (Exception ex)
            {
                // litMsg.Text = "<div class='text-danger ml-2'>" + ex.Message.Replace("'", "") + "</div>";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:WarningAlert('"+ex.Message.Replace("'","")+"');", true);
            }
        }

        private void LoadSettings()
        {
            try
            {
                if (File.Exists(SettingsPath))
                {
                    var json = File.ReadAllText(SettingsPath);
                    dynamic obj = Newtonsoft.Json.JsonConvert.DeserializeObject(json);
                    txtServer.Text = obj.server;
                    txtWss.Text = obj.wss;
                    txtPassword.Attributes["value"] = (string)obj.password;
                }
            }
            catch { }
        }
    }
}



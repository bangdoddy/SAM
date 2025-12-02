using DefaultClass;
using EntitiesClass;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
//using System.DirectoryServices;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace TACT.WEB 
{
    public partial class Login : System.Web.UI.Page
    {

        Global gb = new Global();
        GlobalEntities ge = new GlobalEntities();

        //public string LDAPDomain
        //{
        //    get { return (string)ViewState["LDAPDomain"]; }
        //    set { ViewState["LDAPDomain"] = value; }
        //}


        public string fileName
        {
            get { return (string)ViewState["fileName"]; }
            set { ViewState["fileName"] = value; }
        }

        public string fileNameX
        {
            get { return (string)ViewState["fileNameX"]; }
            set { ViewState["fileNameX"] = value; }
        }

        public DataTable TblError
        {
            get { return (DataTable)ViewState["TblError"]; }
            set { ViewState["TblError"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {

                if (!this.IsPostBack)
                {

                  
                    //LDAPDomain = ConfigurationManager.AppSettings["DomainLDAP"].ToString();


                    /*-------------------------------------------------------------------For Error Log generate file-----------------------*/

                    TblError = gb.ErroLogTemplate();

                    fileName = "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml";

                    if (!File.Exists(Server.MapPath("~/ErrorLog/" + fileName)))
                    {
                        TblError.WriteXml(Server.MapPath("~/ErrorLog/" + fileName));
                    }


                    fileNameX = "UserLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml";

                    if (!File.Exists(Server.MapPath("~/UserLog/" + fileNameX)))
                    {
                        TblError.WriteXml(Server.MapPath("~/UserLog/" + fileNameX));
                    }

                    /*-------------------------------------------------------------------For Error Log generate file-----------------------*/


                }
            }
            catch (System.Exception X)
            {
                gb.SaveErroLog(X.Message.ToString(), Path.GetFileName(Request.Path), txtUserName.Text, Server.MapPath("~/ErrorLog/" + fileName));
            }
        }

        // async Task SendOtpEmail(string otp)
        private void SendOtpEmail(string otp, string recipent, string fullname)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            string greeting = "";

            greeting = "Dear "+fullname+",\r\n\r\nThank you for using CCS System. " +
                        "\r\n\r\nYour One-Time Password (OTP) is: "+otp+"\r\n\r\nThis code will expire in 60 second. Please do not share this code with anyone.\r\n\r\nIf you did not request this code, please disregard this email and contact our support team immediately at [support email/phone].\r\n\r\nBest regards,\r\nCCS Team";
            try
            {
                //var email = new MimeMessage();
                //email.From.Add(new MailboxAddress("Sender", "doddy.ridwan@mitra.takaful.com"));
                //email.To.Add(new MailboxAddress("Recipient", recipent));
                //email.Subject = "Bang Tais 64553";
                //email.Body = new TextPart("plain") { Text = greeting };

                //// ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls11;

                //using (var client = new SmtpClient())
                //{
                //    client.CheckCertificateRevocation = false;
                //    client.ServerCertificateValidationCallback = (s, c, h, e) => true;
                //    client.Connect("mitra.takaful.com", 465, SecureSocketOptions.Auto);
                //    // client.Connect("smtpatk.takaful.com", 25, SecureSocketOptions.Auto);
                //    client.Authenticate("doddy.ridwan@mitra.takaful.com", "KazRidwan@Tk1");
                //    // await Task.Run(() => client.Send(email));
                //    client.Send(email);
                //    client.Disconnect(true);    
                // }
                DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[4];
                Params[0] = gb.CreateSPParameter("@profile_name", ParameterDirection.Input, SqlDbType.VarChar, 30, "EXTERNAL", typeof(String));
                Params[1] = gb.CreateSPParameter("@recipients", ParameterDirection.Input, SqlDbType.VarChar, 100, recipent, typeof(string));
                Params[2] = gb.CreateSPParameter("@subject", ParameterDirection.Input, SqlDbType.VarChar, 50, "TAKAFUL CCS TEAM", typeof(string));
                Params[3] = gb.CreateSPParameter("@body", ParameterDirection.Input, SqlDbType.VarChar, 500, greeting, typeof(string));

                ge.ListDataset = gb.GetDataJustOutPut("msdb.dbo.sp_send_dbmail", Params, "conaskes");

            }
            catch (Exception ex)
            {
                // Response.Write("Error: " + ex.Message);
                ScriptManager.RegisterStartupScript(page, page.GetType(), "Javascript", "javascript:WarningAlert('" + ex.Message.ToString().Replace(",","") + "');", true);
                return;
            }

            
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            bool remember = false;
            string password;
          

            try
            {
                string numbers = "1234567890";
                Random rnd = new Random();

                string otp = string.Empty;
                string characters = numbers;
                int length = 6;

                for (int i = 0; i < length; i++)
                {
                    string character = string.Empty;
                    do
                    {
                        int index = new Random().Next(0, characters.Length);
                        character = characters.ToCharArray()[index].ToString();
                    } while (otp.IndexOf(character) != -1);
                    otp += character;
                }

               
                // await Task.Factory.StartNew(() => SendOtpEmail(otp));
               
     
                DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[2];
                Params[0] = gb.CreateSPParameter("@UserName", ParameterDirection.Input, SqlDbType.VarChar, 30, txtUserName.Text, typeof(String));
                Params[1] = gb.CreateSPParameter("@Otp", ParameterDirection.Input, SqlDbType.VarChar, 6, otp, typeof(String));

                ge.ListDataset = gb.GetDataJustOutPut("sp_Login_page", Params, "constrmf");

                // ge.ListDataset.Tables[0].DefaultView.Sort = "KodeCabang desc";

                DataTable dt = new DataTable();

                dt = ge.ListDataset.Tables[0].DefaultView.ToTable();

                if (dt.Rows.Count > 0)
                {
                    //if (dt.Rows[0]["IsSuperAdmin"].ToString() == "True")
                    //{
                    password = gb.Decrypt(dt.Rows[0]["Password"].ToString().Trim());

                    if (txtPassword.Text == password)
                    {             
                        // Task.Factory.StartNew(() => SendOtpEmail(otp));
                        Session.Contents.Add("SessUserID", dt.Rows[0]["Userid"].ToString());
                        Session.Contents.Add("SessLoginID", txtUserName.Text.ToUpper());
                        Session.Contents.Add("Sesspassword", txtPassword.Text);
                        Session.Contents.Add("Sessemail", dt.Rows[0]["email"].ToString().Trim());
                        Session.Contents.Add("SessIsAdmin", dt.Rows[0]["isadmin"].ToString());
                        Session.Contents.Add("SessIsLeader", dt.Rows[0]["isleader"].ToString());
                        Session.Contents.Add("SessName", dt.Rows[0]["name"].ToString().ToUpper());
                        Session.Contents.Add("SessExt", dt.Rows[0]["ext"].ToString().Trim());
                        Session.Contents.Add("SessGroup", dt.Rows[0]["groupname"].ToString().Trim());
                        Session.Contents.Add("SessIsLogin", "yes");
                        Session.Contents.Add("SessOtp", ge.ListDataset.Tables[0].Rows[0]["otp"].ToString().Trim());
                        Session.Contents.Add("SessProfilpic", ge.ListDataset.Tables[0].Rows[0]["pic"].ToString().Trim());
                        Session.Contents.Add("SessExtpass", ge.ListDataset.Tables[0].Rows[0]["ext_pass"].ToString().Trim());

                        FormsAuthentication.RedirectFromLoginPage(dt.Rows[0]["UserName"].ToString().Trim(), createPersistentCookie: remember);
                        // await Task.Factory.StartNew(() => SendOtpEmail(otp, dt.Rows[0]["email"].ToString().Trim()));
                        // SendOtpEmail(otp, dt.Rows[0]["email"].ToString().Trim(), dt.Rows[0]["name"].ToString().Trim());
                        // FormsAuthentication.SetAuthCookie(dt.Rows[0]["UserName"].ToString().Trim(), true);
                        // Response.Redirect("OTP.aspx");
                    }          
                    else
                    {

                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('Invalid Password');", true);
                        //ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "showNotification('bg-red', 'Invalid Password', 'top', 'right', 'animated fadeInRight', 'animated fadeOutRight')", true);
                    }
                 
                } 
                else
                {

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('Invalid user name');", true);

                }

            }
            catch (System.Exception X)
            {
                lblerrmsg.Visible = true;
                lblerrmsg.Text = "No connection to server! Contact your administrator";
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:WarningAlert('" + X.Message.ToString().Replace("'", "").Replace(",","") + "');", true);
                gb.SaveErroLog(X.Message.ToString(), Path.GetFileName(Request.Path), txtUserName.Text, Server.MapPath("~/ErrorLog/" + fileName));
            }

        }
    }
}
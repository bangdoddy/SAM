using System;
using System.Collections.Generic;
using System.Linq;
//using System.Net.Mail;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DefaultClass;
using EntitiesClass;
using System.Data;
using System.Web.Security;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System.Diagnostics;
using System.Web.Services;
using System.Web.Http;
using Microsoft.Ajax.Utilities;
using Org.BouncyCastle.Security.Certificates;
using System.Runtime.InteropServices.ComTypes;

namespace TACT.WEB
{
    public partial class OTP : System.Web.UI.Page
    {
        public string SessLoginID
        {
            set { ViewState["SessLoginID"] = value; }
            get { return Session["SessLoginID"] == null ? "" : Session["SessLoginID"].ToString(); }

        }

        public string SessOtp
        {
            // set { ViewState["SessOtp"] = value; }
            set { ViewState["SessOtp"] = value; }
            get { return Session["SessOtp"] == null ? "" : Session["SessOtp"].ToString(); }

        }

        public string SessIsLogin
        {
            set { ViewState["SessIsLogin"] = value; }
            get { return Session["SessIsLogin"] == null ? "no" : Session["SessIsLogin"].ToString(); }

        }
        public string SessName
        {
            set { ViewState["SessName"] = value; }
            get { return Session["SessName"] == null ? "" : Session["SessName"].ToString(); }

        }
        public string SessGroup
        {
            set { ViewState["SessGroup"] = value; }
            get { return Session["SessGroup"] == null ? "" : Session["SessGroup"].ToString(); }

        }

        public string Sessemail
        {
            set { ViewState["Sessemail"] = value; }
            get { return Session["Sessemail"] == null ? "" : Session["Sessemail"].ToString(); }

        }


        Global gb = new Global();
        GlobalEntities ge = new GlobalEntities();

        const long unixEpochTicks = 621355968000000000L;

        const long ticksToSeconds = 10000000L;

        private const int step = 30;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (SessOtp == "")
                {
                    Response.Redirect("login.aspx");
                    return;
                }
            }
        }

        [WebMethod]
        public static string ResetOTP()
        {
            OTP myotp = new OTP();

            myotp.SessOtp = "";
            myotp.Session["SessOtp"] = null;
            return "RESET OK";
        }

        public void SendOtpEmail(string otp, string recipent, string fullname)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            string greeting = "";

            greeting = "Dear " + fullname + ",\r\n\r\nThank you for using CCS System. " +
                        "\r\n\r\nYour One-Time Password (OTP) is: " + otp + "\r\n\r\nThis code will expire in 60 second. Please do not share this code with anyone.\r\n\r\nIf you did not request this code, please disregard this email and contact our support team immediately at [support email/phone].\r\n\r\nBest regards,\r\nCCS Team";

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
                //}

                DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[4];
                Params[0] = gb.CreateSPParameter("@profile_name", ParameterDirection.Input, SqlDbType.VarChar, 30, "EXTERNAL", typeof(String));
                Params[1] = gb.CreateSPParameter("@recipients", ParameterDirection.Input, SqlDbType.VarChar, 100, Sessemail, typeof(string));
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


        protected void btnLogin_Click(object sender, EventArgs e)
        {


            string myotp = txtOTP.Text;

            if (myotp == SessOtp)
            {
                Session["SessIsLogin"] = "yes";

                //  FormsAuthentication.RedirectFromLoginPage(SessLoginID, createPersistentCookie: false);
                FormsAuthentication.RedirectFromLoginPage(SessLoginID, createPersistentCookie: false);
            }
            else
            {
                errmsg.Visible = true;
                txtOTP.Text = "";

                //FormsAuthentication.SetAuthCookie(SessLoginID, true);
                //Response.Redirect("OTP.aspx");
            }
        }

        protected void btnResend_Click(object sender, EventArgs e)
        {
            string numbers = "1234567890";
           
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

            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[2];
            Params[0] = gb.CreateSPParameter("@UserName", ParameterDirection.Input, SqlDbType.VarChar, 30, SessLoginID, typeof(String));
            Params[1] = gb.CreateSPParameter("@Otp", ParameterDirection.Input, SqlDbType.VarChar, 6, otp, typeof(String));

            ge.ListDataset = gb.GetDataJustOutPut("sp_Login_page", Params, "constrmf");

            Session["SessOtp"] = otp;
            SessOtp = otp;

            SendOtpEmail(otp, Sessemail, SessName);
        }
    }
    
}
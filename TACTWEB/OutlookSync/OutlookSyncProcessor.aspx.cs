using System;
using System.Threading.Tasks;
using System.Web.UI;
using System.Data;
using System.Web;
using DefaultClass;
using EntitiesClass;

namespace TACT.WEB.OutlookSync
{
    public partial class OutlookSyncProcessor : Page
    {
        Global gb = new Global();
        GlobalEntities ge = new GlobalEntities();

        public void SendOtpEmail(string msgbody)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
           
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

                DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[5];
                Params[0] = gb.CreateSPParameter("@profile_name", ParameterDirection.Input, SqlDbType.VarChar, 30, "EXTERNAL", typeof(String));
                Params[1] = gb.CreateSPParameter("@recipients", ParameterDirection.Input, SqlDbType.VarChar, 100, "dodyridwan@gmail.com", typeof(string));
                Params[2] = gb.CreateSPParameter("@subject", ParameterDirection.Input, SqlDbType.VarChar, 50, "ERROR OUTLOOK SYNCRONIZE", typeof(string));
                Params[3] = gb.CreateSPParameter("@body", ParameterDirection.Input, SqlDbType.VarChar, 500, msgbody, typeof(string));
                Params[4] = gb.CreateSPParameter("@from_address", ParameterDirection.Input, SqlDbType.VarChar, 100, "CCS TEAM <noreply@takaful.com>", typeof(string));

                ge.ListDataset = gb.GetDataJustOutPut("msdb.dbo.sp_send_dbmail", Params, "constrmf");
            }
            catch (Exception ex)
            {
                // Response.Write("Error: " + ex.Message);
                ScriptManager.RegisterStartupScript(page, page.GetType(), "Javascript", "javascript:WarningAlert('" + ex.Message.ToString().Replace(",", "") + "');", true);
                return;
            }


        }

        protected void Page_Load(object sender, EventArgs e)
        {
            RegisterAsyncTask(new PageAsyncTask(ProcessAsync));

        }

        private async Task ProcessAsync()
        {
            Response.ContentType = "application/json";
            Response.TrySkipIisCustomErrors = true;
            try
            {
                int max = 10;
                int parsed;
                if (int.TryParse(Request.QueryString["max"], out parsed))
                {
                    max = parsed;
                }

                var lib = new OutlookSyncLibrary();

                // Enqueue logic:
                // 1) If user+direction=from_outlook provided, enqueue for that user
                // 2) Else if direction=from_outlook with no user, enqueue for all consenting users
                // 3) Else (no params), auto-enqueue for all consenting users to support a simple scheduler call
                var userEmail = Request.QueryString["user"];
                var direction = Request.QueryString["direction"];

                bool enqueueAll = false;
                if (!string.IsNullOrWhiteSpace(userEmail) && string.Equals(direction, "from_outlook", StringComparison.OrdinalIgnoreCase))
                {
                    lib.EnqueueAppointmentSync(0, userEmail, "from_outlook", "upsert");
                }
                else if (string.Equals(direction, "from_outlook", StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(userEmail))
                {
                    enqueueAll = true;
                }
                else if (string.IsNullOrWhiteSpace(userEmail) && string.IsNullOrWhiteSpace(direction))
                {
                    enqueueAll = true;
                }

                if (enqueueAll)
                {
                    var users = lib.GetConsentingUserEmails();
                    foreach (var u in users)
                    {
                        lib.EnqueueAppointmentSync(0, u, "from_outlook", "upsert");
                    }
                }

                var processed = await lib.ProcessSyncQueue(max).ConfigureAwait(false);
                lib.Dispose();

                Response.Write("{\"processed\":" + processed + "}");
            }
            catch (Exception ex)
            {
                Response.StatusCode = 500;
                Response.Write("{\"error\":\"" + ex.Message.Replace("\"", "'") + "\"}");

                string greeting = "";

                greeting = "Dear Fellow Infra Departement" + ",\r\n\r\nThis is Error handler caused by outlook syncronize with CCS application. " +
                            "\r\n\r\n-->" + ex.Message.Replace("\"", "'") + "\"}" + "\r\n\r\n<--, please follow up this error immediately.\r\n\r\nBest regards,\r\nCCS Team";

                SendOtpEmail(greeting);
            }
        }
    }
}


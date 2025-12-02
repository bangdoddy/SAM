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
using System.IO;

namespace TACT.WEB
{
	public partial class User_profile : System.Web.UI.Page
	{
        Global gb = new Global();
        GlobalEntities ge = new GlobalEntities();

        public string SessLoginID
        {
            set { ViewState["SessLoginID"] = value; }
            get { return Session["SessLoginID"] == null ? "" : Session["SessLoginID"].ToString(); }

        }

        public string Sessemail
        {
            // set { ViewState["SessOtp"] = value; }
            set { ViewState["Sessemail"] = value; }
            get { return Session["Sessemail"] == null ? "" : Session["Sessemail"].ToString(); }

        }

        public string SessIsLogin
        {
            set { ViewState["SessIsLogin"] = value; }
            get { return Session["SessIsLogin"] == null ? "no" : Session["SessIsLogin"].ToString(); }

        }
        public string SessName
        {
            set { ViewState["SessName"] = value; }
            get { return Session["SessName"].ToString(); }

        }

        public string SessProfilpic
        {
            set { ViewState["SessProfilpic"] = value; }
            get { return Session["SessProfilpic"] == null ? "" : Session["SessProfilpic"].ToString(); }

        }

        public string Sesspassword
        {
            set { ViewState["Sesspassword"] = value; }
            get { return Session["Sesspassword"].ToString(); }

        }

        protected void Page_Load(object sender, EventArgs e)
		{
            if (!IsPostBack)
            {
                txtusername.Text = SessLoginID;
                txtname.Text = SessName;
                txtemail.Text = Sessemail;

                imgProfile.ImageUrl = SessProfilpic;
            }
		}

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                HttpPostedFile PostedFile = profilepic.PostedFile;

                string outputdir = Server.MapPath("Files/Users/" + SessLoginID + "\\");
                string savefileurl = "";
                
                string newpassword = Sesspassword;

                if (txtpassword.Text != "") {
                    newpassword = txtpassword.Text;
                } 

                if (PostedFile.ContentLength > 0)
                {
                    string FileName;

                    if (!Directory.Exists(outputdir))
                    {
                        Directory.CreateDirectory(outputdir);
                    }

                    FileName = System.IO.Path.GetFileName(PostedFile.FileName);
                    PostedFile.SaveAs(outputdir + FileName);

                    savefileurl = "Files/Users/" + SessLoginID + "/" + FileName;

                    // imgProfile.ImageUrl = "Files/Users/" + FileName;

                }
                else
                {
                    savefileurl = imgProfile.ImageUrl;
                }

                DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[7];
                Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "EDITPROFILE", typeof(string));
                Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                Params[2] = gb.CreateSPParameter("@Fullname", ParameterDirection.Input, SqlDbType.VarChar, 30, txtname.Text.ToUpper(), typeof(string));
                Params[3] = gb.CreateSPParameter("@Email", ParameterDirection.Input, SqlDbType.VarChar, 100, txtemail.Text, typeof(string));
                Params[4] = gb.CreateSPParameter("@Pic", ParameterDirection.Input, SqlDbType.VarChar, 100, savefileurl, typeof(string));
                Params[5] = gb.CreateSPParameter("@Username", ParameterDirection.Input, SqlDbType.VarChar, 20, txtusername.Text, typeof(string));
                Params[6] = gb.CreateSPParameter("@newpassword", ParameterDirection.Input, SqlDbType.VarChar, 50, gb.Encrypt(newpassword), typeof(string));

                ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Process_Users", Params, "constrmf");

                if (ge.ListDataset.Tables[0].Rows[0][0].ToString().Contains("Success"))
                {
                    
                    Session["SessLoginID"] = txtusername.Text.ToUpper();
                    Session["Sesspassword"] = newpassword;
                    Session["Sessemail"] = txtemail.Text.Trim();  
                    Session["SessName"] = txtname.Text.ToUpper();
                    Session["SessProfilpic"] = savefileurl;

                    // Response.Redirect("home.aspx");
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:parent.location.reload();", true);
                }
            }
            catch (Exception X)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:WarningAlert('" + X.Message.ToString().Replace("'", "") + "');", true);
                gb.SaveErroLog(X.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
            }
        }

        protected void btnupload_Click(object sender, EventArgs e)
        {
            try { 
                HttpPostedFile PostedFile = profilepic.PostedFile;
                if (PostedFile.ContentLength > 0)
                {
                    string FileName = System.IO.Path.GetFileName(PostedFile.FileName);
                    PostedFile.SaveAs(Server.MapPath("Files/Users\\") + FileName);

                    lblmsg.Text = "File uploded";
                    lblmsg.Style.Add("color", "green");
                    // imgProfile.ImageUrl = "Files/Users/" + FileName;

                }
            }
            catch (Exception X)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:WarningAlert('" + X.Message.ToString() + "');", true);
                gb.SaveErroLog(X.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
            }

        }
    }
}
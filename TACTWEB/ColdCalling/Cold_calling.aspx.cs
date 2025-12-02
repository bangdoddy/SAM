using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
// using ClosedXML.Excel;
// using DocumentFormat.OpenXml.Wordprocessing;
using System.IO;
using System.Linq;
using System.Data;
using DefaultClass;
using EntitiesClass;
// using System.DirectoryServices.ActiveDirectory;
// using DocumentFormat.OpenXml.Spreadsheet;
using System.Web.Services.Description;
using System.Data.SqlClient;
using Org.BouncyCastle.Math;
using Microsoft.Ajax.Utilities;
using System.Xml.Linq;
using System.Web.Configuration;
using System.Security.Policy;
using System.Text;
using ClosedXML.Excel;
using System.Web.Services;
using System.Configuration;

namespace TACT.WEB.ColdCalling
{
    public partial class Cold_calling : System.Web.UI.Page
    {
        Global gb = new Global();
        GlobalEntities ge = new GlobalEntities();

        private string SessLoginID
        {
            get { return Session["SessLoginID"] == null ? "" : Session["SessLoginID"].ToString(); }
            set { ViewState["SessLoginID"] = value; }
        }

        private string SessName
        {
            get { return Session["SessName"] == null ? "" : Session["SessName"].ToString(); }
            set { ViewState["SessName"] = value; }
        }

        public string SessUserID
        {
            get { return Session["SessUserID"] == null ? "0" : Session["SessUserID"].ToString(); }
            set { ViewState["SessUserID"] = value; }
        }

        public string SessGroup
        {
            get { return Session["SessGroup"] == null ? "" : Session["SessGroup"].ToString(); }
            set { ViewState["SessGroup"] = value; }
        }

        public string SessIsLeader
        {
            get { return Session["SessIsLeader"] == null ? "" : Session["SessIsLeader"].ToString(); }
            set { ViewState["SessIsLeader"] = value; }
        }

        public string SessExt
        {
            get { return Session["SessExt"] == null ? "" : Session["SessExt"].ToString(); }
            set { ViewState["SessExt"] = value; }
        }

        public string SessExtpass
        {
            get { return Session["SessExtpass"] == null ? "" : Session["SessExtpass"].ToString(); }
            set { ViewState["SessExtpass"] = value; }
        }

        public void BindGridEntity()
        {

            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[6];
            Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "SELECT", typeof(String));
            Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 5000, ParameterDirection.Output, typeof(String));
            Params[2] = gb.CreateSPParameter("@Userid", ParameterDirection.Input, SqlDbType.VarChar, 20, ddlmember.SelectedValue, typeof(String));
            Params[3] = gb.CreateSPParameter("@Groupname", ParameterDirection.Input, SqlDbType.VarChar, 30, SessGroup, typeof(string));
            Params[4] = gb.CreateSPParameter("@Startdate", ParameterDirection.Input, SqlDbType.Date, 20, txtperiod1.Text, typeof(DateTime));
            Params[5] = gb.CreateSPParameter("@Enddate", ParameterDirection.Input, SqlDbType.Date, 20, txtperiod2.Text, typeof(DateTime));

            ge.ListDataset = gb.GetDataJustOutPut("sp_Cold_calling", Params, "constrmf");

            GRDT.DataSource = ge.ListDataset.Tables[0];
            GRDT.DataBind();


            GRDT.UseAccessibleHeader = true;
            GRDT.HeaderRow.TableSection = TableRowSection.TableHeader;

        }

        public void ShowColdcallingActivities(int leads_id, int activity_id)
        {
            StringBuilder sb_coldcalling = new StringBuilder();


            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[4];
            Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "HISTORY", typeof(String));
            Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 5000, ParameterDirection.Output, typeof(String));
            Params[2] = gb.CreateSPParameter("@LeadsID", ParameterDirection.Input, SqlDbType.Int, 4, leads_id, typeof(int));
            Params[3] = gb.CreateSPParameter("@ID", ParameterDirection.Input, SqlDbType.Int, 4, activity_id, typeof(int));

            ge.ListDataset = gb.GetDataJustOutPut("sp_Cold_calling", Params, "constrmf");

            string konten_coldcalling = "";

            konten_coldcalling += "<ul class=\"timeline\" id=\"coldcalling-box\">\r\n";

            if (ge.ListDataset.Tables[0].Rows.Count > 0)
            {

                for (int i = 0; i < ge.ListDataset.Tables[0].Rows.Count; i++)
                {
                    konten_coldcalling += "<li class=\"timeline-item mb-3\">" + ge.ListDataset.Tables[0].Rows[i]["update_info"] + "</li>";
                }
            }

            sb_coldcalling.Append(konten_coldcalling + "</ul>");
            litcoldcalling.Text = sb_coldcalling.ToString();
        }

        private int MapStatusIntoID(string description)
        {
            DefaultClass.Global.SqlHelper[] var1 = new DefaultClass.Global.SqlHelper[2];

            var1[0] = gb.CreateSPParameter("@Description", ParameterDirection.Input, SqlDbType.VarChar, 30, description, typeof(String));
            var1[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "MAPPING", typeof(String));
           
            ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Get_status", var1, "constrmf");

            if (ge.ListDataset.Tables[0].Rows.Count > 0)
            {
                return int.Parse(ge.ListDataset.Tables[0].Rows[0][0].ToString());
            }
            else
            {
                return 0;
            }
        }

        private int MapSubstatusIntoID(string description)
        {
            DefaultClass.Global.SqlHelper[] var1 = new DefaultClass.Global.SqlHelper[2];

            var1[0] = gb.CreateSPParameter("@Description", ParameterDirection.Input, SqlDbType.VarChar, 30, description, typeof(String));
            var1[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "MAPPING", typeof(String));
           
            ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Get_Substatus", var1, "constrmf");

            if (ge.ListDataset.Tables[0].Rows.Count > 0)
            {
                return int.Parse(ge.ListDataset.Tables[0].Rows[0][0].ToString());
            }
            else
            {
                return 0;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Request.IsAuthenticated || SessLoginID == "")
            {
                string jScript = "window.top.location.href = '/login.aspx?ReturnUrl=%2f';";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "forceParentLoad", jScript, true);
                return;
            }

            if (!IsPostBack)
            {
                if (Request.QueryString["src"] == "leads")
                {
                    lnkAdd_Click(new object(), new EventArgs());

                    ddlleads.SelectedValue = Request.QueryString["leadsid"];
                    ddlleads.Enabled = false;
                }

                hdnreffno.Value = SessExt;
                txtperiod1.Text = DateTime.Now.ToString("01-MMM-yyyy");
                txtperiod2.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                
               
                // Load status dropdownlist
                DefaultClass.Global.SqlHelper[] var = new DefaultClass.Global.SqlHelper[0];

                ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Get_Status", var, "constrmf");
                ge.ListDataset.Tables[0].DefaultView.Sort = "Value asc";
               
                ddlstatus.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
                ddlstatus.DataTextField = "text";
                ddlstatus.DataValueField = "value";
                ddlstatus.DataBind();
                ddlstatus.Items.Insert(0, new ListItem("Choose Status", ""));

                // Load Substatus dropdownlist
                ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Get_SubStatus", var, "constrmf");
                ge.ListDataset.Tables[0].DefaultView.Sort = "Value asc";
               
                ddlsubstatus.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
                ddlsubstatus.DataTextField = "text";
                ddlsubstatus.DataValueField = "value";
                ddlsubstatus.DataBind();
                ddlsubstatus.Items.Insert(0, new ListItem("Choose Sub Status", ""));

                int assignedto = 0;

                if (SessGroup == "SUPERADMIN")
                {
                    // Load all extension dropdownlist
                    DefaultClass.Global.SqlHelper[] var4 = new DefaultClass.Global.SqlHelper[1];
                    var4[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 10, "SELECT", typeof(string));

                    ge.ListDataset = gb.GetDataJustOutPut("sp_Get_Extention", var4, "constrmf");

                    ge.ListDataset.Tables[0].DefaultView.Sort = "Value asc";
                    gb.FillDDL(ge.ListDataset.Tables[0].DefaultView.ToTable(), ddlext, "All Extensions", "");

                    //
                    ddlmember.Items.Insert(0, new ListItem("All", ""));
                }
                else
                {
                    assignedto = int.Parse(SessUserID);

                    if (SessIsLeader == "False")
                    {
                        ddlmember.Enabled = false;

                        // Load current to dropdownlist
                        ddlmember.Items.Insert(0, new ListItem(SessName, SessLoginID));
                        ddlext.Items.Insert(0, new ListItem(SessExt, SessExt));
                    }
                    else
                    {
                        // Load members dropdownlist
                        DefaultClass.Global.SqlHelper[] var3 = new DefaultClass.Global.SqlHelper[1];
                        var3[0] = gb.CreateSPParameter("@LeaderID", ParameterDirection.Input, SqlDbType.Int, 0, int.Parse(SessUserID), typeof(int));

                        ge.ListDataset = gb.GetDataJustOutPut("sp_Get_Org_Members_by_Leader", var3, "constrmf");
                        ge.ListDataset.Tables[0].DefaultView.Sort = "fullname asc";

                        ddlmember.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
                        ddlmember.DataTextField = "fullname";
                        ddlmember.DataValueField = "username";
                        ddlmember.DataBind();
                        ddlmember.Items.Insert(0, new ListItem(SessName, SessLoginID));
                        ddlmember.SelectedValue = SessLoginID;

                        // Load extension dropdownlist
                        DefaultClass.Global.SqlHelper[] var4 = new DefaultClass.Global.SqlHelper[1];
                        var4[0] = gb.CreateSPParameter("@LeaderID", ParameterDirection.Input, SqlDbType.Int, 8, int.Parse(SessUserID), typeof(int));

                        ge.ListDataset = gb.GetDataJustOutPut("sp_Get_Extension_by_Leader", var4, "constrmf");

                        ddlext.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
                        ddlext.DataTextField = "ext";
                        ddlext.DataValueField = "ext";
                        ddlext.DataBind();
                        ddlext.Items.Insert(0, new ListItem(SessExt, SessExt));
                    }
                }

                // Load Leads dropdownlist
                DefaultClass.Global.SqlHelper[] var5 = new DefaultClass.Global.SqlHelper[1];
                var5[0] = gb.CreateSPParameter("@Assignedto", ParameterDirection.Input, SqlDbType.Int, 4,assignedto, typeof(int));

                ge.ListDataset = gb.GetDataJustOutPut("sp_Get_Leads", var5, "constrmf");
                ge.ListDataset.Tables[0].DefaultView.Sort = "Value asc";
                gb.FillDDL(ge.ListDataset.Tables[0].DefaultView.ToTable(), ddlleads, "Choose Leads", "0");

                txtstart.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                txtend.Text = DateTime.Now.ToString("dd-MMM-yyyy");

                txtstarttime.Text = DateTime.Now.ToString("HH:mm:ss");
                txtendtime.Text = DateTime.Now.ToString("HH:mm:ss");

                BindGridEntity(); 

                // Initialize WebRTC SIP config (load per-user if exists)
                try
                {
                    string globalFile = Server.MapPath("~/App_Data/sip/global.json");
                    if (System.IO.File.Exists(globalFile))
                    {
                        var json = System.IO.File.ReadAllText(globalFile);
                        dynamic obj = Newtonsoft.Json.JsonConvert.DeserializeObject(json);
                        hdnSipWssUri.Value = (string)obj.wss;
                        hdnSipDomain.Value = (string)obj.server;
                        hdnSipPass.Value = SessExtpass; // (string)obj.password;
                    }
                    else
                    {
                        hdnSipWssUri.Value = ConfigurationManager.AppSettings["Sip.WssUri"] ?? "";
                        hdnSipDomain.Value = ConfigurationManager.AppSettings["Sip.Domain"] ?? "";
                        hdnSipPass.Value = ConfigurationManager.AppSettings["Sip.PasswordDefault"] ?? string.Empty;
                    }
                    hdnSipUser.Value = SessExt;
                }
                catch { }
            }
		}

        [WebMethod(EnableSession = true)]
        public static object GetLatestCdr(string destination)
        {
            try
            {
                var pabx = new PabxApiHelper("apiuser", "6OGnMLOqTB7f8zdLisdOx1", "api123");
                string sessionCode = pabx.Login("");
                if (string.IsNullOrEmpty(sessionCode))
                {
                    return null;
                }

                string sd = DateTime.Now.ToString("dd-MMM-yyyy");
                string ed = DateTime.Now.ToString("dd-MMM-yyyy");

                // take current user's extension from session
                string ext = string.Empty;
                try { ext = (System.Web.HttpContext.Current.Session["SessExt"] ?? "").ToString(); } catch { ext = string.Empty; }

                var cdrList = pabx.GetCdrList(sd, ed, sessionCode, "", ext);
                if (cdrList == null || cdrList.result == null || cdrList.result.Count == 0)
                    return null;

                // Find latest for this destination and our extension (GetCdrList already filtered by ext)
                var match = cdrList.result
                    .Where(x => x.called == destination || x.destination == destination)
                    .OrderByDescending(x =>
                    {
                        DateTime dt;
                        return DateTime.TryParse(x.start_time, out dt) ? dt : DateTime.MinValue;
                    })
                    .FirstOrDefault();

                if (match == null) return null;

                DateTime st, et;
                DateTime.TryParse(match.start_time, out st);
                DateTime.TryParse(match.end_time, out et);
                int minutes = (int)Math.Round((et - st).TotalMinutes);


                return new
                {
                    start_date = st == DateTime.MinValue ? string.Empty : st.ToString("dd-MMM-yyyy"),
                    end_date = et == DateTime.MinValue ? string.Empty : et.ToString("dd-MMM-yyyy"),
                    start_time = st == DateTime.MinValue ? string.Empty : st.ToString("HH:mm:ss"),
                    end_time = et == DateTime.MinValue ? string.Empty : et.ToString("HH:mm:ss"),
                    hangup_cause = match.hangup_cause.ToString(),
                    duration_minutes = Math.Max(0, minutes),
                    record_id = match.record_id
                };
            }
            catch
            {
                return null;
            }
        }

       
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            //string origin_url = Request.Url.AbsoluteUri.ToString();

            //origin_url.Substring(0, origin_url.IndexOf("?"));

            //ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript: WarningAlert('" + origin_url + "');", true);
            // Response.Redirect(Request.Url.AbsoluteUri);
        }

        protected void lnkAdd_Click(object sender, EventArgs e)
        {
           
            pnlResult.Visible = true;
            pnlHeader.Visible = false;
            pnlfront.Visible = false;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
               
                DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[16];
                string currstate;

                if (isedit.Value == "no")
                {
                    currstate = "INSERT";
                } else
                {
                    currstate = "UPDATE";
                }

               
                Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, currstate, typeof(string));
                Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                Params[2] = gb.CreateSPParameter("@Number", ParameterDirection.Input, SqlDbType.VarChar, 20, txtNumber.Text, typeof(string));
                Params[3] = gb.CreateSPParameter("@Custname", ParameterDirection.Input, SqlDbType.VarChar, 50, txtName.Text.ToUpper(), typeof(string));
                Params[4] = gb.CreateSPParameter("@Startdate", ParameterDirection.Input, SqlDbType.Date, 0, txtstart.Text, typeof(DateTime));
                Params[5] = gb.CreateSPParameter("@Enddate", ParameterDirection.Input, SqlDbType.Date, 30, txtend.Text, typeof(DateTime));
                Params[6] = gb.CreateSPParameter("@Starttime", ParameterDirection.Input, SqlDbType.DateTime, 0, txtstarttime.Text, typeof(DateTime));
                Params[7] = gb.CreateSPParameter("@Endtime", ParameterDirection.Input, SqlDbType.DateTime, 0, txtendtime.Text, typeof(DateTime));
                Params[8] = gb.CreateSPParameter("@Duration", ParameterDirection.Input, SqlDbType.Int, 0, int.Parse(txtDuration.Text), typeof(int));
                Params[9] = gb.CreateSPParameter("@Status", ParameterDirection.Input, SqlDbType.Int, 0, int.Parse(ddlstatus.SelectedValue), typeof(int));
                Params[10] = gb.CreateSPParameter("@SubStatus", ParameterDirection.Input, SqlDbType.Int, 0, int.Parse(ddlsubstatus.SelectedValue), typeof(int));
                Params[11] = gb.CreateSPParameter("@Remark", ParameterDirection.Input, SqlDbType.VarChar, 100, txtRemark.Text, typeof(string));
                Params[12] = gb.CreateSPParameter("@Userid", ParameterDirection.Input, SqlDbType.VarChar, 20, SessLoginID, typeof(string));
                Params[13] = gb.CreateSPParameter("@Reffno", ParameterDirection.Input, SqlDbType.VarChar, 10, hdnreffno.Value, typeof(string));
                Params[14] = gb.CreateSPParameter("@Leadsid", ParameterDirection.Input, SqlDbType.Int, 4, int.Parse(ddlleads.SelectedValue), typeof(int));
                Params[15] = gb.CreateSPParameter("@Pbxid", ParameterDirection.Input, SqlDbType.VarChar, 50, hdnrecordid.Value, typeof(string));

                // Params[9] = gb.CreateSPParameter("@createddate", ParameterDirection.Input, SqlDbType.Date, 1, string.Format("{0:yyyy-MM-dd}", DateTime.Now.ToString()), typeof(string));


                ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Cold_calling", Params, "constrmf");

                if (ge.ListDataset.Tables[0].Rows[0][0].ToString().Contains("Success"))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('Saving successfull');", true);
                }
            }
            catch (Exception X)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:WarningAlert('" + X.Message.ToString().Replace("'", "") + "');", true);
                gb.SaveErroLog(X.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
            }  
        }

        protected void GRDT_RowCommand(object sender, GridViewCommandEventArgs e)
        {
                switch (e.CommandName)
                {
                    case "SET":
                        int coldcalling_id = int.Parse(((HiddenField)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdncoldcallingid")).Value);
                        
                        isedit.Value = "yes";
                        hdnreffno.Value = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblreffno")).Text;
                        hdnrecordid.Value = ((HiddenField)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdnpbxid")).Value;
                        txtNumber.Text = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblnumber")).Text;
                        txtName.Text = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblcustname")).Text;
                        txtstart.Text = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lbldate1")).Text;
                        txtend.Text = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lbldate2")).Text;
                        txtstarttime.Text = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lbltime1")).Text;
                        txtendtime.Text = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lbltime2")).Text;
                        ddlstatus.SelectedValue = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblstatusid")).Text; ;
                        ddlsubstatus.SelectedValue = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblsubstatusid")).Text;
                        ddlleads.SelectedValue = string.IsNullOrEmpty(((HiddenField)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdnleadsid")).Value) ? "0" : ((HiddenField)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdnleadsid")).Value;
                        txtDuration.Text = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblduration")).Text;
                        txtRemark.Text = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblremark")).Text;

                        ShowColdcallingActivities(int.Parse(ddlleads.SelectedValue), coldcalling_id);

                        pnlfront.Visible = false;
                        pnlHeader.Visible = false;
                        pnlResult.Visible = true;
                        pnltimeline.Visible = true;

                        break;
                    case "SETDEL":
                        string reffno = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblreffno")).Text;

                        DefaultClass.Global.SqlHelper[] var = new DefaultClass.Global.SqlHelper[3];

                        var[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 10, "DELETE", typeof(string));
                        var[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                        var[2] = gb.CreateSPParameter("@Reffno", ParameterDirection.Input, SqlDbType.VarChar, 10, reffno, typeof(string));

                        ge.ListDataset = gb.GetDataJustOutPut("sp_Cold_calling", var, "constrmf");


                        if (ge.ListDataset.Tables[0].Rows[0][0].ToString().Contains("Success"))
                        {
                            Response.Redirect(Request.Url.AbsoluteUri);
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('" + ge.ListDataset.Tables[0].Rows[0][0].ToString() + "');", true);
                            gb.SaveErroLog(ge.ListDataset.Tables[0].Rows[0][0].ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
                        }

                    break;
                }
        }

       
        protected void txtendtime2_TextChanged(object sender, EventArgs e)
        {
            //DateTime starttime = DateTime.Parse(txtstarttime.Text);
            //DateTime endtime = DateTime.Parse(txtendtime2.Text);
            //TimeSpan span = endtime.Subtract(starttime);

            //txtDuration2.Text = Math.Round(span.TotalMinutes).ToString();

        }

        protected void GRDT_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            //if (e.Row.RowType == DataControlRowType.DataRow)
            //{
            //    string astatus = ((Label)e.Row.FindControl("lblapproval")).Text;

               
            //    if (astatus != "pending" && astatus != "rejected")
            //    {
            //        ((LinkButton)e.Row.FindControl("btnEdit")).Visible = false;
            //        ((LinkButton)e.Row.FindControl("btnDelete")).Visible = false;

                  
            //        e.Row.Cells[11].Text = astatus;
            //        e.Row.Cells[11].CssClass = "text-info";
            //    }

            //}
        }

        protected void ddlmember_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindGridEntity();
        }

        protected void btnshow_Click(object sender, EventArgs e)
        {
            BindGridEntity();
            LoadApiData();
        }

        private void LoadApiData()
        {
            try
            {
                // Create API helper with appropriate credentials 6OGnMLOqTB7f8zdLisdOx1
                // prefer this code is put on webconfig
                var pabx = new PabxApiHelper("apiuser", "6OGnMLOqTB7f8zdLisdOx1", "api123");


                string sessionCode = pabx.Login("");
                if (string.IsNullOrEmpty(sessionCode))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:WarningAlert('Failed to login to API');", true);
                    return;
                }

                // Step 3: Get CDR list
                var cdrList = pabx.GetCdrList(
                    txtApiStartDate.Text,
                    txtApiEndDate.Text,
                    sessionCode,
                    ddlApistatus.SelectedValue,
                    ddlext.SelectedValue
                    // txtApiExtNumber.Text
                );

                // Bind data to grid

                if (cdrList.result.Count > 0)
                {
                    gvApiResult.DataSource = cdrList.result;
                    gvApiResult.DataBind();

                    gvApiResult.UseAccessibleHeader = true;
                    gvApiResult.HeaderRow.TableSection = TableRowSection.TableHeader;
                } else
                {
                    gvApiResult.DataSource = null;
                    gvApiResult.DataBind();
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:WarningAlert('" + ex.Message.ToString().Replace("'", "") + "');", true);
                gb.SaveErroLog(ex.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
            }
        }

        protected void btnApiSearch_Click(object sender, EventArgs e)
        {
            LoadApiData();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:jv_openModal_root();", true);   
        }

        protected void btnGrab_Click(object sender, EventArgs e)
        {
            try
            {
                // Initialize date filters if not already set
                if (string.IsNullOrEmpty(txtApiStartDate.Text))
                    txtApiStartDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");

                if (string.IsNullOrEmpty(txtApiEndDate.Text))
                    txtApiEndDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");

                // Initialize API date filters with current date range
                txtApiStartDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                txtApiEndDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:jv_openModal_root();", true);
                LoadApiData();
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:WarningAlert('" + ex.Message.ToString().Replace("'", "") + "');", true);
                gb.SaveErroLog(ex.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
            }
        }

        protected void gvApiResult_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "SelectRow")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = gvApiResult.Rows[index];
                // Populate form fields with selected data
                txtNumber.Text = row.Cells[3].Text; // Source
                txtName.Text = "Customer from " + row.Cells[3].Text; // Destination (with prefix)

                // Parse and format dates
                if (DateTime.TryParse(row.Cells[4].Text, out DateTime startTime))
                {
                    txtstart.Text = startTime.ToString("dd-MMM-yyyy");
                    txtstarttime.Text = startTime.ToString("HH:mm:ss");
                }

                if (DateTime.TryParse(row.Cells[5].Text, out DateTime endTime))
                {
                    txtend.Text = endTime.ToString("dd-MMM-yyyy");
                    txtendtime.Text = endTime.ToString("HH:mm:ss");
                }

                // Set duration
                txtDuration.Text = row.Cells[6].Text; // Duration
               
                // Set record id
                hdnrecordid.Value = row.Cells[8].Text; // Duration

                // Set Status
                ddlstatus.SelectedValue = MapStatusIntoID(row.Cells[7].Text).ToString();
                
                // Hide the modal

                ScriptManager.RegisterStartupScript(this, this.GetType(), "HideModal", "document.getElementById('apiResultModal').style.display = 'none'", true);
                gvApiResult.UseAccessibleHeader = true;
                gvApiResult.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
        }

        protected void gvApiResult_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                DefaultClass.Global.SqlHelper[] param = new DefaultClass.Global.SqlHelper[1];
                param[0] = gb.CreateSPParameter("@Pbxid", ParameterDirection.Input, SqlDbType.VarChar, 50, e.Row.Cells[8].Text, typeof(string));

                ge.ListDataset = gb.GetDataJustOutPut("sp_Get_PBX_record", param, "constrmf");

                if (ge.ListDataset.Tables[0].Rows.Count > 0)
                {
                    e.Row.Cells[0].Controls[0].Visible = false;    
                }
            }
        }

        protected void lnkImport_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:jv_openModal_import();", true);

            GRDT.UseAccessibleHeader = true;
            GRDT.HeaderRow.TableSection = TableRowSection.TableHeader;
        }

        protected void btnUpload_Click(object sender, EventArgs e)
        {
            string nama = file1.PostedFile.FileName;

            if (nama == "")
            {
                Response.Write("<div class='alert alert-danger p-3'>File cannot empty</div>");
            }
            else
            {
                string targetFolder = HttpContext.Current.Server.MapPath("/Files");
                string targetPath = Path.Combine(targetFolder, nama);


                file1.PostedFile.SaveAs(targetPath);

                XLWorkbook wb = new XLWorkbook(targetPath);

                var worksheet = wb.Worksheet("Sheet1");

                int rows = worksheet.Rows().Count();

                gb.BeginTran("constrmf");

                try
                {
                    for (int i = 2; i < rows; i++)
                    {
                        if (string.IsNullOrEmpty(worksheet.Cell(i, 1).Value.ToString()))
                        {
                            gb.CommitTran();
                            BindGridEntity();

                            pnlResult.Visible = false;
                            pnlHeader.Visible = true;

                            return;
                        }

                        DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[14];

                        Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "INSERT", typeof(string));
                        Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                        Params[2] = gb.CreateSPParameter("@Number", ParameterDirection.Input, SqlDbType.VarChar, 20, worksheet.Cell(i, 1).Value.ToString(), typeof(string));
                        Params[3] = gb.CreateSPParameter("@Custname", ParameterDirection.Input, SqlDbType.VarChar, 50, worksheet.Cell(i, 2).Value.ToString().ToUpper(), typeof(string));
                        Params[4] = gb.CreateSPParameter("@Startdate", ParameterDirection.Input, SqlDbType.Date, 20, worksheet.Cell(i, 5).Value, typeof(DateTime));
                        Params[5] = gb.CreateSPParameter("@Enddate", ParameterDirection.Input, SqlDbType.Date, 20, worksheet.Cell(i, 6).Value, typeof(DateTime));
                        Params[6] = gb.CreateSPParameter("@Starttime", ParameterDirection.Input, SqlDbType.DateTime, 20, worksheet.Cell(i, 7).Value, typeof(DateTime));
                        Params[7] = gb.CreateSPParameter("@Endtime", ParameterDirection.Input, SqlDbType.DateTime, 20, worksheet.Cell(i, 8).Value, typeof(DateTime));
                        Params[8] = gb.CreateSPParameter("@Duration", ParameterDirection.Input, SqlDbType.Int, 4, int.Parse(worksheet.Cell(i, 9).Value.ToString()), typeof(int));
                        Params[9] = gb.CreateSPParameter("@Status", ParameterDirection.Input, SqlDbType.Int, 0, MapStatusIntoID(worksheet.Cell(i, 3).Value.ToString()), typeof(int));
                        Params[10] = gb.CreateSPParameter("@SubStatus", ParameterDirection.Input, SqlDbType.Int, 0, MapSubstatusIntoID(worksheet.Cell(i, 4).Value.ToString()), typeof(int));
                        Params[11] = gb.CreateSPParameter("@Remark", ParameterDirection.Input, SqlDbType.VarChar, 100, worksheet.Cell(i, 10).Value, typeof(string));
                        Params[12] = gb.CreateSPParameter("@Userid", ParameterDirection.Input, SqlDbType.VarChar, 20, SessLoginID, typeof(string));
                        Params[13] = gb.CreateSPParameter("@Leadsid", ParameterDirection.Input, SqlDbType.Int, 4, 0, typeof(int));
                        // Params[15] = gb.CreateSPParameter("@Pbxid", ParameterDirection.Input, SqlDbType.VarChar, 50, hdnrecordid.Value, typeof(string));

                        ge.ListDataset = gb.GetDataJustOutPut("sp_Cold_calling", Params, "constrmf");

                        if (!ge.ListDataset.Tables[0].Rows[0][0].ToString().Contains("Success"))
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:WarningAlert('Error: " + ge.ListDataset.Tables[0].Rows[0][0].ToString() + "');", true);
                            gb.RollBackTran();
                            break;
                            // gb.SaveErroLog(ge.ListDataset.Tables[0].Rows[0][0].ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
                        }
                    }

                    gb.CommitTran();
                    BindGridEntity();

                    pnlResult.Visible = false;
                    pnlHeader.Visible = true;

                    // ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('Data uploaded');", true);

                }
                catch (Exception X)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:WarningAlert('" + X.Message.ToString().Replace("'", "") + "');", true);

                    // gb.SaveErroLog(X.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
                }

            }
        }
    }
}
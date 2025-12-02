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
using CrystalDecisions.ReportAppServer.DataDefModel;
using System.Text;
using TACT.WEB.OutlookSync;
using System.Threading.Tasks;
using ClosedXML.Excel;

namespace TACT.Appointment
{
	public partial class Appointment : System.Web.UI.Page
	{
        Global gb = new Global();
        GlobalEntities ge = new GlobalEntities();
        OutlookSyncLibrary outlookSync = new OutlookSyncLibrary();

        private string SessLoginID
        {
            get { return Session["SessLoginID"] == null ? "" : Session["SessLoginID"].ToString(); }
            set { ViewState["SessLoginID"] = value; }
        }

        public string SessGroup
        {
            get { return Session["SessGroup"] == null ? "" : Session["SessGroup"].ToString(); }
            set { ViewState["SessGroup"] = value; }
        }

        public string SessUserID
        {
            get { return Session["SessUserID"] == null ? "0" : Session["SessUserID"].ToString(); }
            set { ViewState["SessUserID"] = value; }
        }

        public string SessIsLeader
        {
            get { return Session["SessIsLeader"] == null ? "" : Session["SessIsLeader"].ToString(); }
            set { ViewState["SessIsLeader"] = value; }
        }

        private string SessName
        {
            get { return Session["SessName"] == null ? "" : Session["SessName"].ToString(); }
            set { ViewState["SessName"] = value; }
        }

        public string Sessemail
        {
            set { ViewState["Sessemail"] = value; }
            get { return Session["Sessemail"] == null ? "" : Session["Sessemail"].ToString(); }

        }

        public void BindGridEntity()
        {

            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[6];
            Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "SELECT", typeof(String));
            Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 5000, ParameterDirection.Output , typeof(String));
            Params[2] = gb.CreateSPParameter("@Groupname", ParameterDirection.Input, SqlDbType.VarChar, 30, SessGroup, typeof(string));
            Params[3] = gb.CreateSPParameter("@UserID", ParameterDirection.Input, SqlDbType.VarChar, 20, ddlmember.SelectedValue, typeof(String));
            Params[4] = gb.CreateSPParameter("@Startdate", ParameterDirection.Input, SqlDbType.Date, 20, txtperiod1.Text, typeof(DateTime));
            Params[5] = gb.CreateSPParameter("@Enddate", ParameterDirection.Input, SqlDbType.Date, 20, txtperiod2.Text, typeof(DateTime));

            ge.ListDataset = gb.GetDataJustOutPut("sp_Appointment", Params, "constrmf");

            GRDT.DataSource = ge.ListDataset.Tables[0];
            GRDT.DataBind();


            GRDT.UseAccessibleHeader = true;
            GRDT.HeaderRow.TableSection = TableRowSection.TableHeader;



        }

        public void ShowAppointmentActivities(int leads_id, int activity_id)
        {
            StringBuilder sb_appointment = new StringBuilder();


            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[4];
            Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "HISTORY", typeof(String));
            Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 5000, ParameterDirection.Output, typeof(String));
            Params[2] = gb.CreateSPParameter("@LeadsID", ParameterDirection.Input, SqlDbType.Int, 4, leads_id, typeof(int));
            Params[3] = gb.CreateSPParameter("@ID", ParameterDirection.Input, SqlDbType.Int, 4, activity_id, typeof(int));

            ge.ListDataset = gb.GetDataJustOutPut("sp_Appointment", Params, "constrmf");

            string konten_appointment = "";

            konten_appointment += "<ul class=\"timeline\" id=\"appointment-box\">\r\n";

            if (ge.ListDataset.Tables[0].Rows.Count > 0)
            {

                for (int i = 0; i < ge.ListDataset.Tables[0].Rows.Count; i++)
                {
                    konten_appointment += "<li class=\"timeline-item mb-3\">" + ge.ListDataset.Tables[0].Rows[i]["update_info"] + "</li>";
                }

            }

            sb_appointment.Append(konten_appointment + "</ul>");

            litappointment.Text = sb_appointment.ToString();
        }

        private int MapProductIntoID(string description)
        {
            DefaultClass.Global.SqlHelper[] var1 = new DefaultClass.Global.SqlHelper[2];

            var1[0] = gb.CreateSPParameter("@Productname", ParameterDirection.Input, SqlDbType.VarChar, 30, description, typeof(String));
            var1[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "MAPPING", typeof(String));

            ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Get_Product", var1, "constrmf");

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

                txtperiod1.Text = DateTime.Now.ToString("01-MMM-yyyy");
                txtperiod2.Text = DateTime.Now.ToString("dd-MMM-yyyy");

                // Load status dropdownlist
                DefaultClass.Global.SqlHelper[] var = new DefaultClass.Global.SqlHelper[0];

                ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Get_Status", var, "constrmf");
                ge.ListDataset.Tables[0].DefaultView.Sort = "Value asc";
                gb.FillDDL(ge.ListDataset.Tables[0].DefaultView.ToTable(), ddlstatus, "Choose Status", "0");

                // Load product dropdownlist
                DefaultClass.Global.SqlHelper[] var1 = new DefaultClass.Global.SqlHelper[1];

                var1[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "SELECTBYID", typeof(String));

                ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Get_Product", var1, "constrmf");
                ge.ListDataset.Tables[0].DefaultView.Sort = "Value asc";
                // gb.FillDDL(ge.ListDataset.Tables[0].DefaultView.ToTable(), ddlproduct, "Choose Product", "0");
                ddlProduct.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
                ddlProduct.DataTextField = "text";
                ddlProduct.DataValueField = "value";
                ddlProduct.DataBind();
                ddlProduct.Items.Insert(0, new ListItem("Choose product", "0"));


                int assignedto = 0;

                if (SessGroup == "SUPERADMIN")
                {
                    ddlmember.Items.Insert(0, new ListItem("All", ""));
                }
                else
                {
                    assignedto = int.Parse(SessUserID);

                    if (SessIsLeader == "False")
                    {
                        ddlmember.Enabled = false;

                        ddlmember.Items.Insert(0, new ListItem(SessName, SessLoginID));
                    }
                    else
                    {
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
                    }
                }

                // Load Leads dropdownlist
                DefaultClass.Global.SqlHelper[] var2 = new DefaultClass.Global.SqlHelper[1];
                var2[0] = gb.CreateSPParameter("@Assignedto", ParameterDirection.Input, SqlDbType.Int, 4, assignedto, typeof(int));

                ge.ListDataset = gb.GetDataJustOutPut("sp_Get_Leads", var2, "constrmf");
                ge.ListDataset.Tables[0].DefaultView.Sort = "Value asc";
                gb.FillDDL(ge.ListDataset.Tables[0].DefaultView.ToTable(), ddlleads, "Choose leads", "0");

                txtstarttime.Text = DateTime.Now.ToString("HH:mm:ss");

                txtstart.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                txtend.Text = DateTime.Now.ToString("dd-MMM-yyyy");

                BindGridEntity();
            }
		}

       
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            // Response.Redirect(Request.Url.AbsoluteUri);
            // ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:window.location.href = window.location.href;", true);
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
                DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[17];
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
                Params[2] = gb.CreateSPParameter("@Appointment", ParameterDirection.Input, SqlDbType.VarChar, 50, txtAppointment.Text.ToUpper(), typeof(string));
                Params[3] = gb.CreateSPParameter("@Institution", ParameterDirection.Input, SqlDbType.VarChar, 50, txtName.Text.ToUpper(), typeof(string));
                Params[4] = gb.CreateSPParameter("@Picname", ParameterDirection.Input, SqlDbType.VarChar, 50, txtpic.Text.ToUpper(), typeof(string));
                Params[5] = gb.CreateSPParameter("@Picnumber", ParameterDirection.Input, SqlDbType.VarChar, 20, txtpicnumber.Text, typeof(string));
                Params[6] = gb.CreateSPParameter("@Startdate", ParameterDirection.Input, SqlDbType.Date, 0, txtstart.Text, typeof(DateTime));
                Params[7] = gb.CreateSPParameter("@Enddate", ParameterDirection.Input, SqlDbType.Date, 30, txtend.Text, typeof(DateTime));
                Params[8] = gb.CreateSPParameter("@Starttime", ParameterDirection.Input, SqlDbType.DateTime, 0, txtstarttime.Text, typeof(DateTime));
                Params[9] = gb.CreateSPParameter("@Endtime", ParameterDirection.Input, SqlDbType.DateTime, 0, txtendtime.Text, typeof(DateTime));
                Params[10] = gb.CreateSPParameter("@Duration", ParameterDirection.Input, SqlDbType.Int, 0, int.Parse(txtDuration.Text), typeof(int));
                Params[11] = gb.CreateSPParameter("@Productid", ParameterDirection.Input, SqlDbType.Int, 0, int.Parse(ddlProduct.SelectedValue), typeof(int)); 
                Params[12] = gb.CreateSPParameter("@Remark", ParameterDirection.Input, SqlDbType.VarChar, 100, txtRemark.Text, typeof(string));
                Params[13] = gb.CreateSPParameter("@Userid", ParameterDirection.Input, SqlDbType.VarChar, 20, SessLoginID, typeof(string));
                Params[14] = gb.CreateSPParameter("@ID", ParameterDirection.Input, SqlDbType.Int, 4, int.Parse(hdnid.Value), typeof(int));
                Params[15] = gb.CreateSPParameter("@LastID", ParameterDirection.Output, SqlDbType.Int, 4, ParameterDirection.Output, typeof(int));
                Params[16] = gb.CreateSPParameter("@Leadsid", ParameterDirection.Input, SqlDbType.Int, 4, int.Parse(ddlleads.SelectedValue), typeof(int));
                
                ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Appointment", Params, "constrmf");

                if (ge.ListDataset.Tables[0].Rows[0][0].ToString().Contains("Success"))
                {
                    // Get the appointment ID
                    int appointmentId = 0;
                    if (currstate == "INSERT")
                    {
                        // For INSERT, get the LastID from the dataset if available
                        if (ge.ListDataset.Tables[0].Columns.Contains("LastID") && ge.ListDataset.Tables[0].Rows[0]["LastID"] != DBNull.Value)
                        {
                            appointmentId = Convert.ToInt32(ge.ListDataset.Tables[0].Rows[0]["LastID"]);
                        }
                    }
                    else
                    {
                        appointmentId = int.Parse(hdnid.Value); // Existing ID for update
                    }

                    // Enqueue Outlook sync to avoid blocking the main request/transaction
                    if (appointmentId > 0)
                    {
                        outlookSync.EnqueueAppointmentSync(appointmentId, Sessemail, "to_outlook", "upsert");
                    }

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('Saving successfull');", true);
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:WarningAlert('" + ex.Message.ToString().Replace("'", "") + "');", true);
                gb.SaveErroLog(ex.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
            }  
        }

        protected void GRDT_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            switch (e.CommandName)
            {
                case "SET":
                    
                    isedit.Value = "yes";
                    hdnreffno.Value = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblreffno")).Text;
                    hdnid.Value = ((HiddenField)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdnappointmentid")).Value;

                    txtpic.Text = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblpicname")).Text;
                    txtpicnumber.Text = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblpicnumber")).Text;
                    txtAppointment.Text = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblAppointmentName")).Text;
                    txtName.Text = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblInstitutionName")).Text;
                    txtstart.Text = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblStartDate")).Text;
                    txtend.Text = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblEndDate")).Text;
                    txtstarttime.Text = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblStartTime")).Text;
                    txtendtime.Text = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblEndTime")).Text;
                    // ddlstatus.SelectedValue = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblstatusid")).Text; ;
                    txtDuration.Text = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblduration")).Text; ;
                    txtRemark.Text = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblremark")).Text;
                    ddlProduct.SelectedValue = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblproduct")).Text;
                    ddlleads.SelectedValue = string.IsNullOrEmpty(((HiddenField)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdnleadsid")).Value) ? "0" : ((HiddenField)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdnleadsid")).Value;

                    ShowAppointmentActivities(int.Parse(ddlleads.SelectedValue), int.Parse(hdnid.Value));

                    pnlfront.Visible = false;
                    pnlHeader.Visible = false;
                    pnlResult.Visible = true;
                    pnltimeline.Visible = true;

                    break;
                case "SETDEL":
                    string appointmentid = ((HiddenField)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdnappointmentid")).Value;

                    DefaultClass.Global.SqlHelper[] var = new DefaultClass.Global.SqlHelper[3];

                    var[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 10, "DELETE", typeof(string));
                    var[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                    var[2] = gb.CreateSPParameter("@ID", ParameterDirection.Input, SqlDbType.Int, 4, appointmentid, typeof(int));

                    ge.ListDataset = gb.GetDataJustOutPut("sp_Appointment", var, "constrmf");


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

        protected void txtendtime_TextChanged(object sender, EventArgs e)
        {
            DateTime starttime = DateTime.Parse(txtstarttime.Text);
            DateTime endtime = DateTime.Parse(txtendtime.Text);
            TimeSpan span = endtime.Subtract(starttime);

            txtDuration.Text =  Math.Round(span.TotalMinutes).ToString();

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

            //        e.Row.Cells[13].Text = astatus;
            //        e.Row.Cells[13].CssClass = "text-info";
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
        }

        private async Task SyncToOutlookIfEnabled(int appointmentId)
        {
            try
            {
                // Get sync settings to check if real-time sync is enabled
                var settings = outlookSync.GetSyncSettings();
                if (settings != null && settings.IsRealtimeSyncEnabled)
                {
                    // Regardless of consent status, enqueue. Processor will handle token refresh/consent checks
                    outlookSync.EnqueueAppointmentSync(appointmentId, Sessemail, "to_outlook", "upsert");
                }
            }
            catch (Exception ex)
            {
                // Log error but don't interrupt the main flow
                outlookSync.LogError("Real-time sync failed for appointment " + appointmentId + " (User: " + Sessemail + ")", ex.Message);
            }
        }

        protected override void OnUnload(EventArgs e)
        {
            outlookSync?.Dispose();
            base.OnUnload(e);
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
                try
                {
                    string targetFolder = HttpContext.Current.Server.MapPath("/Files");
                    string targetPath = Path.Combine(targetFolder, nama);


                    file1.PostedFile.SaveAs(targetPath);

                    XLWorkbook wb = new XLWorkbook(targetPath);

                    var worksheet = wb.Worksheet("Sheet1");

                    int rows = worksheet.Rows().Count();

                    gb.BeginTran("constrmf");

               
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

                        DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[16];

                        Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "INSERT", typeof(string));
                        Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                        Params[2] = gb.CreateSPParameter("@Appointment", ParameterDirection.Input, SqlDbType.VarChar, 100, worksheet.Cell(i, 1).Value.ToString().ToUpper(), typeof(string));
                        Params[3] = gb.CreateSPParameter("@Institution", ParameterDirection.Input, SqlDbType.VarChar, 100, worksheet.Cell(i, 2).Value.ToString().ToUpper(), typeof(string));
                        Params[4] = gb.CreateSPParameter("@Picname", ParameterDirection.Input, SqlDbType.VarChar, 50, worksheet.Cell(i, 3).Value.ToString().ToUpper(), typeof(string));
                        Params[5] = gb.CreateSPParameter("@Picnumber", ParameterDirection.Input, SqlDbType.VarChar, 20, worksheet.Cell(i, 4).Value, typeof(string));
                        Params[6] = gb.CreateSPParameter("@Startdate", ParameterDirection.Input, SqlDbType.Date, 20, worksheet.Cell(i, 5).Value, typeof(DateTime));
                        Params[7] = gb.CreateSPParameter("@Enddate", ParameterDirection.Input, SqlDbType.Date, 20, worksheet.Cell(i, 6).Value, typeof(DateTime));
                        Params[8] = gb.CreateSPParameter("@Starttime", ParameterDirection.Input, SqlDbType.DateTime, 20, worksheet.Cell(i, 7).Value, typeof(DateTime));
                        Params[9] = gb.CreateSPParameter("@Endtime", ParameterDirection.Input, SqlDbType.DateTime, 20, worksheet.Cell(i, 8).Value, typeof(DateTime));
                        Params[10] = gb.CreateSPParameter("@Duration", ParameterDirection.Input, SqlDbType.Int, 4, int.Parse(worksheet.Cell(i, 9).Value.ToString()), typeof(int));
                        Params[11] = gb.CreateSPParameter("@Productid", ParameterDirection.Input, SqlDbType.Int, 4, MapProductIntoID(worksheet.Cell(i, 10).Value.ToString()), typeof(int));
                        Params[12] = gb.CreateSPParameter("@Remark", ParameterDirection.Input, SqlDbType.VarChar, 100, worksheet.Cell(i, 11).Value, typeof(string));
                        Params[13] = gb.CreateSPParameter("@Userid", ParameterDirection.Input, SqlDbType.VarChar, 20, SessLoginID, typeof(string));
                       // Params[14] = gb.CreateSPParameter("@ID", ParameterDirection.Input, SqlDbType.Int, 4, int.Parse(hdnid.Value), typeof(int));
                        Params[14] = gb.CreateSPParameter("@LastID", ParameterDirection.Output, SqlDbType.Int, 4, ParameterDirection.Output, typeof(int));
                       Params[15] = gb.CreateSPParameter("@Leadsid", ParameterDirection.Input, SqlDbType.Int, 4, 0, typeof(int));

                        ge.ListDataset = gb.GetDataJustOutPut("sp_Appointment", Params, "constrmf");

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
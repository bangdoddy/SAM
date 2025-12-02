using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ClosedXML.Excel;
// using DocumentFormat.OpenXml.Wordprocessing;
using System.IO;
using System.Linq;
using System.Data;
using DefaultClass;
using EntitiesClass;
using Org.BouncyCastle.Asn1.Cmp;
using System.Xml.Linq;
using System.Text;
using System.Web.Security;
using Microsoft.Ajax.Utilities;

namespace TACT.WEB.Leads
{
    public partial class Index : System.Web.UI.Page
    {
        Global gb = new Global();
        GlobalEntities ge = new GlobalEntities();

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
            get { return Session["SessUserID"] == null ? "" : Session["SessUserID"].ToString(); }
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

        public void BindGridEntity()
        {

            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[6];
            Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "SELECT", typeof(String));
            Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 5000, ParameterDirection.Output, typeof(String));
            Params[2] = gb.CreateSPParameter("@Groupname", ParameterDirection.Input, SqlDbType.VarChar, 30, SessGroup, typeof(string));
            Params[3] = gb.CreateSPParameter("@Startdate", ParameterDirection.Input, SqlDbType.Date, 20, txtperiod1.Text, typeof(DateTime));
            Params[4] = gb.CreateSPParameter("@Enddate", ParameterDirection.Input, SqlDbType.Date, 20, txtperiod2.Text, typeof(DateTime));
            Params[5] = gb.CreateSPParameter("@UserID", ParameterDirection.Input, SqlDbType.VarChar, 20, SessLoginID, typeof(string));

            ge.ListDataset = gb.GetDataJustOutPut("sp_Leads", Params, "constrmf");

            GRDT.DataSource = ge.ListDataset.Tables[0];
            GRDT.DataBind();


            GRDT.UseAccessibleHeader = true;
            GRDT.HeaderRow.TableSection = TableRowSection.TableHeader;

        }

        public void BindGridEntityX()
        {

            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[7];
            Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "SELECTBYFILTER", typeof(String));
            Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 5000, ParameterDirection.Output, typeof(String));
            Params[2] = gb.CreateSPParameter("@Groupname", ParameterDirection.Input, SqlDbType.VarChar, 30, SessGroup, typeof(string));
            Params[3] = gb.CreateSPParameter("@Startdate", ParameterDirection.Input, SqlDbType.Date, 20, txtperiod1.Text, typeof(DateTime));
            Params[4] = gb.CreateSPParameter("@Enddate", ParameterDirection.Input, SqlDbType.Date, 20, txtperiod2.Text, typeof(DateTime));
            Params[5] = gb.CreateSPParameter("@UserID", ParameterDirection.Input, SqlDbType.VarChar, 20, SessLoginID, typeof(string));
            Params[6] = gb.CreateSPParameter("@Stage", ParameterDirection.Input, SqlDbType.Int, 4, int.Parse(ddlstagefilter.SelectedValue), typeof(int));

            ge.ListDataset = gb.GetDataJustOutPut("sp_Leads", Params, "constrmf");

            GRDT.DataSource = ge.ListDataset.Tables[0];
            GRDT.DataBind();


            GRDT.UseAccessibleHeader = true;
            GRDT.HeaderRow.TableSection = TableRowSection.TableHeader;

        }


        public void ShowColdcallingActivities(int leads_id)
        {
            StringBuilder sb_coldcalling = new StringBuilder();


            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[4];
            Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "SELECTDETAIL", typeof(String));
            Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 5000, ParameterDirection.Output, typeof(String));
            Params[2] = gb.CreateSPParameter("@LeadID", ParameterDirection.Input, SqlDbType.Int, 4, leads_id, typeof(int));
            Params[3] = gb.CreateSPParameter("@Activity", ParameterDirection.Input, SqlDbType.VarChar, 20, "COLD CALLING", typeof(string));

            ge.ListDataset = gb.GetDataJustOutPut("sp_Leads", Params, "constrmf");

            string konten_coldcalling = "";

            konten_coldcalling += "<ul class=\"timeline\" id=\"coldcalling-box\">\r\n";

            if (ge.ListDataset.Tables[0].Rows.Count > 0)
            {

                for (int i = 0; i < ge.ListDataset.Tables[0].Rows.Count; i++)
                {
                    konten_coldcalling += "<li class=\"timeline-item mb-5\">" + ge.ListDataset.Tables[0].Rows[i]["update_info"] + "</li>";
                }
            }

            sb_coldcalling.Append(konten_coldcalling + "</ul>");
            litcoldcalling.Text = sb_coldcalling.ToString();
        }

        public void ShowProposalActivities(int leads_id)
        {
            StringBuilder sb_proposal = new StringBuilder();


            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[4];
            Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "SELECTDETAIL", typeof(String));
            Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 5000, ParameterDirection.Output, typeof(String));
            Params[2] = gb.CreateSPParameter("@LeadID", ParameterDirection.Input, SqlDbType.Int, 4, leads_id, typeof(int));
            Params[3] = gb.CreateSPParameter("@Activity", ParameterDirection.Input, SqlDbType.VarChar, 20, "PROPOSAL", typeof(string));

            ge.ListDataset = gb.GetDataJustOutPut("sp_Leads", Params, "constrmf");

            string konten_proposal = "";

            konten_proposal += "<ul class=\"timeline\" id=\"proposal-box\">\r\n";

            if (ge.ListDataset.Tables[0].Rows.Count > 0)
            {

                for (int i = 0; i < ge.ListDataset.Tables[0].Rows.Count; i++)
                {
                    konten_proposal += "<li class=\"timeline-item mb-5\">" + ge.ListDataset.Tables[0].Rows[i]["update_info"] + "</li>";
                }

            }

            sb_proposal.Append(konten_proposal + "</ul>");

            litproposal.Text = sb_proposal.ToString();
        }

        public void ShowPresentationActivities(int leads_id)
        {
            StringBuilder sb_presentation = new StringBuilder();


            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[4];
            Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "SELECTDETAIL", typeof(String));
            Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 5000, ParameterDirection.Output, typeof(String));
            Params[2] = gb.CreateSPParameter("@LeadID", ParameterDirection.Input, SqlDbType.Int, 4, leads_id, typeof(int));
            Params[3] = gb.CreateSPParameter("@Activity", ParameterDirection.Input, SqlDbType.VarChar, 20, "PRESENTATION", typeof(string));

            ge.ListDataset = gb.GetDataJustOutPut("sp_Leads", Params, "constrmf");

            string konten_presentation = "";

            konten_presentation += "<ul class=\"timeline\" id=\"presentation-box\">\r\n";

            if (ge.ListDataset.Tables[0].Rows.Count > 0)
            {

                for (int i = 0; i < ge.ListDataset.Tables[0].Rows.Count; i++)
                {
                    konten_presentation += "<li class=\"timeline-item mb-5\">" + ge.ListDataset.Tables[0].Rows[i]["update_info"] + "</li>";
                }

            }

            sb_presentation.Append(konten_presentation + "</ul>");

            litpresentation.Text = sb_presentation.ToString();
        }

        public void ShowAppointmentActivities(int leads_id)
        {
            StringBuilder sb_appointment = new StringBuilder();


            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[4];
            Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "SELECTDETAIL", typeof(String));
            Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 5000, ParameterDirection.Output, typeof(String));
            Params[2] = gb.CreateSPParameter("@LeadID", ParameterDirection.Input, SqlDbType.Int, 4, leads_id, typeof(int));
            Params[3] = gb.CreateSPParameter("@Activity", ParameterDirection.Input, SqlDbType.VarChar, 20, "APPOINTMENT", typeof(string));

            ge.ListDataset = gb.GetDataJustOutPut("sp_Leads", Params, "constrmf");

            string konten_appointment = "";

            konten_appointment += "<ul class=\"timeline\" id=\"appointment-box\">\r\n";

            if (ge.ListDataset.Tables[0].Rows.Count > 0)
            {

                for (int i = 0; i < ge.ListDataset.Tables[0].Rows.Count; i++)
                {
                    konten_appointment += "<li class=\"timeline-item mb-5\">" + ge.ListDataset.Tables[0].Rows[i]["update_info"] + "</li>";
                }

            }

            sb_appointment.Append(konten_appointment + "</ul>");

            litappointment.Text = sb_appointment.ToString();
        }

        public void ShowLeadsHistory(int leads_id)
        {
            StringBuilder sb_history = new StringBuilder();


            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[3];
            Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "HISTORY", typeof(String));
            Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 5000, ParameterDirection.Output, typeof(String));
            Params[2] = gb.CreateSPParameter("@LeadID", ParameterDirection.Input, SqlDbType.Int, 4, leads_id, typeof(int));

            ge.ListDataset = gb.GetDataJustOutPut("sp_Leads", Params, "constrmf");

            string konten_history = "";

            konten_history += "<ul class=\"timeline\" id=\"history-box\">\r\n";

            if (ge.ListDataset.Tables[0].Rows.Count > 0)
            {

                for (int i = 0; i < ge.ListDataset.Tables[0].Rows.Count; i++)
                {
                    konten_history += "<li class=\"timeline-item mb-5\">" + ge.ListDataset.Tables[0].Rows[i]["update_info"] + "</li>";
                }
            }

            sb_history.Append(konten_history + "</ul>");

            lithistory.Text = sb_history.ToString();
        }

        private void ShowDetailAfterAddLeads()
        {
            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[2];
            Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "SELECTNEWEST", typeof(String));
            Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 5000, ParameterDirection.Output, typeof(String));

            ge.ListDataset = gb.GetDataJustOutPut("sp_Leads", Params, "constrmf");

            if (ge.ListDataset.Tables[0].Rows.Count > 0)
            {
                hdnid.Value = ge.ListDataset.Tables[0].Rows[0]["id"].ToString();
                dashboard_1.InnerText = ge.ListDataset.Tables[0].Rows[0]["lead_name"].ToString();
                dashboard_2.InnerText = ge.ListDataset.Tables[0].Rows[0]["assignedto"].ToString();
                dashboard_3.InnerText = ge.ListDataset.Tables[0].Rows[0]["lead_date"].ToString();
                dashboard_4.InnerText = ge.ListDataset.Tables[0].Rows[0]["stage_name"].ToString();

                ShowColdcallingActivities(int.Parse(hdnid.Value));
                ShowProposalActivities(int.Parse(hdnid.Value));
                ShowPresentationActivities(int.Parse(hdnid.Value));
                ShowAppointmentActivities(int.Parse(hdnid.Value));
                ShowLeadsHistory(int.Parse(hdnid.Value));
            }


            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:jv_openModal_root();", true);
        }

        private int MapStatusIntoID(string stagename)
        {
            DefaultClass.Global.SqlHelper[] var1 = new DefaultClass.Global.SqlHelper[2];

            var1[0] = gb.CreateSPParameter("@Stagename", ParameterDirection.Input, SqlDbType.VarChar, 30, stagename, typeof(String));
            var1[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "MAPPING", typeof(String));
           
            ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Get_stages", var1, "constrmf");

            if (ge.ListDataset.Tables[0].Rows.Count > 0)
            {
                return int.Parse(ge.ListDataset.Tables[0].Rows[0][0].ToString());
            }
            else
            {
                return 0;
            }
        }

        private int MapUserIntoID(string fullname)
        {
            DefaultClass.Global.SqlHelper[] var1 = new DefaultClass.Global.SqlHelper[3];

            var1[0] = gb.CreateSPParameter("@fullname", ParameterDirection.Input, SqlDbType.VarChar, 30, fullname, typeof(String));
            var1[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "MAPPING", typeof(String));
            var1[2] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));

            ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Process_Users", var1, "constrmf");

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

            // if (SessUserID == "" || Session["SessUserID"] == null)
            if (!Request.IsAuthenticated)
            {

                string jScript = "window.top.location.href = '/login.aspx?ReturnUrl=%2f';";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "forceParentLoad", jScript, true);
                return;

            }

            if (Request.QueryString["add"] == "success")
            {
                ShowDetailAfterAddLeads();
            }

            if (!IsPostBack)
            {

                txtperiod1.Text = DateTime.Now.ToString("01-MMM-yyyy");
                txtperiod2.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                txtleadsdate.Text = DateTime.Now.ToString("dd-MMM-yyyy");

                // Load stages to dropdownlist
                DefaultClass.Global.SqlHelper[] var = new DefaultClass.Global.SqlHelper[0];

                ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Get_Stages", var, "constrmf");
                ge.ListDataset.Tables[0].DefaultView.Sort = "Value asc";
                gb.FillDDL(ge.ListDataset.Tables[0].DefaultView.ToTable(), ddlstage, "== Choose Stage ==", "0");
                gb.FillDDL(ge.ListDataset.Tables[0].DefaultView.ToTable(), ddlstagefilter, "== Choose Stage ==", "0");
                ddlstage.SelectedValue = "1";

                // Load leads to dropdownlist
                DefaultClass.Global.SqlHelper[] var1 = new DefaultClass.Global.SqlHelper[1];

                var1[0] = gb.CreateSPParameter("@wherecond", ParameterDirection.Input, SqlDbType.VarChar, 50, " AND usr.aktif = 1 AND usr.usergroup <> 1", typeof(String));

                ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_List_users", var1, "constrmf");
                ge.ListDataset.Tables[0].DefaultView.Sort = "name asc";

                ddlassigned.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
                ddlassigned.DataTextField = "name";
                ddlassigned.DataValueField = "userid";
                ddlassigned.DataBind();
                ddlassigned.Items.Insert(0, new ListItem("== Choose Agent ==", "0"));

                // int assignedto = 0;

                if (SessGroup == "SUPERADMIN")
                {

                    //
                    ddlmember.Items.Insert(0, new ListItem("All", ""));
                }
                else
                {
                    // assignedto = int.Parse(SessUserID);

                    if (SessIsLeader == "False")
                    {
                        ddlmember.Enabled = false;

                        // Load current to dropdownlist
                        ddlmember.Items.Insert(0, new ListItem(SessName, SessLoginID));
                    }
                    else
                    {
                        // Load members dropdownlist
                        DefaultClass.Global.SqlHelper[] var2 = new DefaultClass.Global.SqlHelper[1];
                        var2[0] = gb.CreateSPParameter("@LeaderID", ParameterDirection.Input, SqlDbType.Int, 0, int.Parse(SessUserID), typeof(int));

                        ge.ListDataset = gb.GetDataJustOutPut("sp_Get_Org_Members_by_Leader", var2, "constrmf");
                        ge.ListDataset.Tables[0].DefaultView.Sort = "fullname asc";

                        ddlmember.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
                        ddlmember.DataTextField = "fullname";
                        ddlmember.DataValueField = "username";
                        ddlmember.DataBind();
                        ddlmember.Items.Insert(0, new ListItem(SessName, SessLoginID));
                        ddlmember.SelectedValue = SessLoginID;
                    }
                    ddlassigned.SelectedValue = SessUserID;
                }


                BindGridEntity();
            }

        }

        protected void lnkAdd_Click(object sender, EventArgs e)
        {
            pnlResult.Visible = true;
            pnlfront.Visible = false;
            pnlHeader.Visible = false;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                //if (IsValid)
                //{
                //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:return ShowLoader();", true);
                //}

                string currstate;

                if (isedit.Value == "no")
                {
                    currstate = "INSERTHEADER";
                }
                else
                {
                    currstate = "UPDATE";
                }


                //DataTable dtdetail = new DataTable("Datadetail");

                //dtdetail.Columns.Add(new DataColumn("presentation_id", typeof(Int32)));
                //dtdetail.Columns.Add(new DataColumn("attname", typeof(string)));
                //dtdetail.Columns.Add(new DataColumn("attposition", typeof(string)));
                //dtdetail.Columns.Add(new DataColumn("attcontact", typeof(string)));

                //// int presentation_id = int.Parse(ge.ListDataset.Tables[0].Rows[0][1].ToString());

                //foreach (GridViewRow item in GRAttendees.Rows)
                //{
                //    string attname = ((TextBox)item.FindControl("txtattname")).Text;
                //    string attposition = ((TextBox)item.FindControl("txtattposition")).Text;
                //    string attcontact = ((TextBox)item.FindControl("txtattcontact")).Text;

                //    if (attname != "")
                //    {
                //        DataRow drdetail = dtdetail.NewRow();

                //        drdetail["presentation_id"] = 0;
                //        drdetail["attname"] = ((TextBox)item.FindControl("txtattname")).Text.ToUpper();
                //        drdetail["attposition"] = ((TextBox)item.FindControl("txtattposition")).Text.ToUpper();
                //        drdetail["attcontact"] = ((TextBox)item.FindControl("txtattcontact")).Text;

                //        dtdetail.Rows.Add(drdetail);
                //    }
                //}

                DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[9];

                Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, currstate, typeof(string));
                Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                Params[2] = gb.CreateSPParameter("@Leadsname", ParameterDirection.Input, SqlDbType.VarChar, 50, txtleadsname.Text.ToUpper(), typeof(string));
                Params[3] = gb.CreateSPParameter("@Leadsdate", ParameterDirection.Input, SqlDbType.Date, 20, txtleadsdate.Text, typeof(DateTime));
                Params[4] = gb.CreateSPParameter("@Assignto", ParameterDirection.Input, SqlDbType.Int, 0, int.Parse(ddlassigned.SelectedValue), typeof(int));
                Params[5] = gb.CreateSPParameter("@Stage", ParameterDirection.Input, SqlDbType.Int, 30, int.Parse(ddlstage.SelectedValue), typeof(int));
                Params[6] = gb.CreateSPParameter("@Remark", ParameterDirection.Input, SqlDbType.VarChar, 100, txtremark.Text, typeof(string));
                Params[7] = gb.CreateSPParameter("@Userid", ParameterDirection.Input, SqlDbType.VarChar, 20, SessLoginID, typeof(string));
                Params[8] = gb.CreateSPParameter("@LeadID", ParameterDirection.Input, SqlDbType.Int, 4, int.Parse(hdnid.Value), typeof(int));

                ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Leads", Params, "constrmf");

                if (ge.ListDataset.Tables[0].Rows[0][0].ToString().Contains("Success"))
                {

                    // Response.Redirect(Request.Url.AbsoluteUri);

                    if (currstate == "INSERTHEADER")
                    {
                        // ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:AddSuccess('Saving successfull');", true);
                        ShowDetailAfterAddLeads();
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:EditSuccess('Update successfull');", true);
                    }

                }
            }
            catch (Exception X)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:WarningAlert('" + X.Message.ToString().Replace("'", "") + "');", true);
                gb.SaveErroLog(X.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {

        }

        protected void btnshow_Click(object sender, EventArgs e)
        {
            if (ddlstagefilter.SelectedValue == "0")
            {
                BindGridEntity();
            }
            else
            {
                BindGridEntityX();
            }

        }

        protected void ddlmember_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void GRDT_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            switch (e.CommandName)
            {
                case "SET":

                    hdnid.Value = ((HiddenField)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdnleadsid")).Value;
                    dashboard_1.InnerText = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblleadsname")).Text;
                    dashboard_2.InnerText = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblassigned")).Text;
                    dashboard_3.InnerText = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lbldate")).Text;
                    dashboard_4.InnerText = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblstaging")).Text;

                    ShowColdcallingActivities(int.Parse(hdnid.Value));
                    ShowProposalActivities(int.Parse(hdnid.Value));
                    ShowPresentationActivities(int.Parse(hdnid.Value));
                    ShowAppointmentActivities(int.Parse(hdnid.Value));
                    ShowLeadsHistory(int.Parse(hdnid.Value));

                    GRDT.UseAccessibleHeader = true;
                    GRDT.HeaderRow.TableSection = TableRowSection.TableHeader;

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:jv_openModal_root();", true);
                    break;
                case "SETEDIT":
                    isedit.Value = "yes";
                    hdnid.Value = ((HiddenField)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdnleadsid")).Value;

                    txtleadsname.Text = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblleadsname")).Text;
                    txtleadsdate.Text = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lbldate")).Text;
                    ddlassigned.SelectedValue = ((HiddenField)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdnassignedto")).Value;
                    ddlstage.SelectedValue = ((HiddenField)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdnstage")).Value;
                    txtremark.Text = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblremark")).Text;

                    pnlResult.Visible = true;
                    pnlHeader.Visible = false;
                    pnlfront.Visible = false;
                    break;
                case "SETDEL":
                    string leadsid = ((HiddenField)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdnleadsid")).Value;

                    DefaultClass.Global.SqlHelper[] var = new DefaultClass.Global.SqlHelper[3];

                    var[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 10, "DELETE", typeof(string));
                    var[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                    var[2] = gb.CreateSPParameter("@LeadID", ParameterDirection.Input, SqlDbType.Int, 4, int.Parse(leadsid), typeof(int));

                    ge.ListDataset = gb.GetDataJustOutPut("sp_Leads", var, "constrmf");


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

        protected void GRDT_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string astatus = ((Label)e.Row.FindControl("lblstaging")).Text;

                ((Label)e.Row.FindControl("lblstaging")).CssClass = "badge badge-info p-2";

                //switch (astatus)
                //{

                //    case "PENDING":
                //        ((Label)e.Row.FindControl("lblstatus")).CssClass = "badge badge-info p-2";
                //        break;
                //    case "REQUESTED":
                //        ((Label)e.Row.FindControl("lblstatus")).CssClass = "badge badge-warning text-white p-2";
                //        ((LinkButton)e.Row.FindControl("btnDiscard")).Visible = true;
                //        ((CheckBox)e.Row.FindControl("chk")).Enabled = false;
                //        break;
                //    case "APPROVED":
                //        ((Label)e.Row.FindControl("lblstatus")).CssClass = "badge badge-success text-white p-2";
                //        ((CheckBox)e.Row.FindControl("chk")).Enabled = false;
                //        break;
                //    case "REJECTED":
                //        ((Label)e.Row.FindControl("lblstatus")).CssClass = "badge badge-danger text-white p-2";
                //        break;
                //}

            }
        }

        protected void lnkaddcoldcalling_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/coldcalling/cold_calling.aspx?src=leads&leadsid=" + hdnid.Value);
        }

        protected void lnkaddproposal_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/proposal/proposal.aspx?src=leads&leadsid=" + hdnid.Value);
        }

        protected void lnkaddpresentation_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/presentation/presentation.aspx?src=leads&leadsid=" + hdnid.Value);
        }

        protected void lnkaddappointment_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/appointment/appointment.aspx?src=leads&leadsid=" + hdnid.Value);
        }

        protected void ddlstagefilter_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void lnkImport_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:jv_openModal_import();", true);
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

                        DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[8];

                        Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "INSERTHEADER", typeof(string));
                        Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                        Params[2] = gb.CreateSPParameter("@Leadsname", ParameterDirection.Input, SqlDbType.VarChar, 100, worksheet.Cell(i, 1).Value.ToString().ToUpper(), typeof(string));
                        Params[3] = gb.CreateSPParameter("@Leadsdate", ParameterDirection.Input, SqlDbType.Date, 20, worksheet.Cell(i, 2).Value, typeof(DateTime));
                        Params[4] = gb.CreateSPParameter("@Assignto", ParameterDirection.Input, SqlDbType.Int, 0, MapUserIntoID(worksheet.Cell(i, 3).Value.ToString()), typeof(int));
                        Params[5] = gb.CreateSPParameter("@Stage", ParameterDirection.Input, SqlDbType.Int, 4, MapStatusIntoID(worksheet.Cell(i, 4).Value.ToString()), typeof(int));
                        Params[6] = gb.CreateSPParameter("@Remark", ParameterDirection.Input, SqlDbType.VarChar, 100, worksheet.Cell(i, 5).Value.ToString(), typeof(string));
                        Params[7] = gb.CreateSPParameter("@Userid", ParameterDirection.Input, SqlDbType.VarChar, 20, SessLoginID, typeof(string));

                        ge.ListDataset = gb.GetDataJustOutPut("sp_Leads", Params, "constrmf");

                        if (!ge.ListDataset.Tables[0].Rows[0][0].ToString().Contains("Success"))
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:WarningAlert('Error: " + ge.ListDataset.Tables[0].Rows[0][0].ToString() + "');", true);
                            gb.RollBackTran();
                            break;
                            // gb.SaveErroLog(ge.ListDataset.Tables[0].Rows[0][0].ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
                        }
                    }

                    BindGridEntity();

                    pnlResult.Visible = false;
                    pnlHeader.Visible = true;

                    // ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('"+rows+" uploaded');", true);
                    gb.CommitTran();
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
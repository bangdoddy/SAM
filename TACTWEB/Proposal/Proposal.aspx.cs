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
using Org.BouncyCastle.Asn1.Cmp;
using System.Text;
using Microsoft.Ajax.Utilities;
using System.Globalization;
using ClosedXML.Excel;

namespace TACT.WEB.Proposal
{
	public partial class Proposal : System.Web.UI.Page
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

        public string CultureName
        {
            get { return (string)ViewState["CultureName"]; }
            set { ViewState["CultureName"] = value; }

        }

        private string pathfile = "../Files/Proposal/";
        public void BindGridEntity()
        {

            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[6];
            Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "SELECT", typeof(String));
            Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 5000, ParameterDirection.Output, typeof(String));
            Params[2] = gb.CreateSPParameter("@UserID", ParameterDirection.Input, SqlDbType.VarChar, 20, ddlmember.SelectedValue, typeof(String));
            Params[3] = gb.CreateSPParameter("@Groupname", ParameterDirection.Input, SqlDbType.VarChar, 30, SessGroup, typeof(string));
            Params[4] = gb.CreateSPParameter("@Startdate", ParameterDirection.Input, SqlDbType.Date, 20, txtperiod1.Text, typeof(DateTime));
            Params[5] = gb.CreateSPParameter("@Enddate", ParameterDirection.Input, SqlDbType.Date, 20, txtperiod2.Text, typeof(DateTime));

            ge.ListDataset = gb.GetDataJustOutPut("sp_Proposal", Params, "constrmf");

            GRDT.DataSource = ge.ListDataset.Tables[0];
            GRDT.DataBind();


            GRDT.UseAccessibleHeader = true;
            GRDT.HeaderRow.TableSection = TableRowSection.TableHeader;
        }

        public void BindGridEntityX()
        {

            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[3];
            Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "SELECTATTACHMENTS", typeof(String));
            Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 5000, ParameterDirection.Output, typeof(String));
            Params[2] = gb.CreateSPParameter("@Reffno", ParameterDirection.Input, SqlDbType.VarChar, 10, hdnreffno.Value, typeof(String));

            ge.ListDataset = gb.GetDataJustOutPut("sp_Proposal", Params, "constrmf");

            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < ge.ListDataset.Tables[0].Rows.Count;i++) {
                sb.Append("<tr><td><a href='" + pathfile + ge.ListDataset.Tables[0].Rows[i][2].ToString() + "' target='_blank'>"+ (i + 1).ToString() + ". " + ge.ListDataset.Tables[0].Rows[i][2].ToString() +"</a></td></tr>");
            }

            litFile.Text = sb.ToString();
        }

        public void ShowProposalActivities(int leads_id, int activity_id)
        {
            StringBuilder sb_proposal = new StringBuilder();


            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[4];
            Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "HISTORY", typeof(String));
            Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 5000, ParameterDirection.Output, typeof(String));
            Params[2] = gb.CreateSPParameter("@LeadsID", ParameterDirection.Input, SqlDbType.Int, 4, leads_id, typeof(int));
            Params[3] = gb.CreateSPParameter("@ID", ParameterDirection.Input, SqlDbType.Int, 4, activity_id, typeof(int));

            ge.ListDataset = gb.GetDataJustOutPut("sp_Proposal", Params, "constrmf");

            string konten_proposal = "";

            konten_proposal += "<ul class=\"timeline\" id=\"proposal-box\">\r\n";

            if (ge.ListDataset.Tables[0].Rows.Count > 0)
            {

                for (int i = 0; i < ge.ListDataset.Tables[0].Rows.Count; i++)
                {
                    konten_proposal += "<li class=\"timeline-item mb-3\">" + ge.ListDataset.Tables[0].Rows[i]["update_info"] + "</li>";
                }

            }

            sb_proposal.Append(konten_proposal + "</ul>");

            litproposal.Text = sb_proposal.ToString();
        }

        private int MapChannelIntoID(string description)
        {
            DefaultClass.Global.SqlHelper[] var1 = new DefaultClass.Global.SqlHelper[2];

            var1[0] = gb.CreateSPParameter("@ChannelName", ParameterDirection.Input, SqlDbType.VarChar, 30, description, typeof(String));
            var1[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "MAPPING", typeof(String));

            ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Get_Channel", var1, "constrmf");

            if (ge.ListDataset.Tables[0].Rows.Count > 0)
            {
                return int.Parse(ge.ListDataset.Tables[0].Rows[0][0].ToString());
            }
            else
            {
                return 0;
            }
        }

        private int MapCategoryIntoID(string description)
        {
            DefaultClass.Global.SqlHelper[] var1 = new DefaultClass.Global.SqlHelper[2];

            var1[0] = gb.CreateSPParameter("@Categoryname", ParameterDirection.Input, SqlDbType.VarChar, 30, description, typeof(String));
            var1[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "MAPPING", typeof(String));

            ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Get_Category", var1, "constrmf");

            if (ge.ListDataset.Tables[0].Rows.Count > 0)
            {
                return int.Parse(ge.ListDataset.Tables[0].Rows[0][0].ToString());
            }
            else
            {
                return 0;
            }
        }

        private int MapRegionIntoID(string description)
        {
            DefaultClass.Global.SqlHelper[] var1 = new DefaultClass.Global.SqlHelper[2];

            var1[0] = gb.CreateSPParameter("@ProvinceName", ParameterDirection.Input, SqlDbType.VarChar, 30, description, typeof(String));
            var1[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "MAPPING", typeof(String));

            ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Get_Region", var1, "constrmf");

            if (ge.ListDataset.Tables[0].Rows.Count > 0)
            {
                return int.Parse(ge.ListDataset.Tables[0].Rows[0][0].ToString());
            }
            else
            {
                return 0;
            }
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
            if (!Request.IsAuthenticated)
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

                CultureName = CultureInfo.CurrentCulture.TextInfo.CultureName;
                CultureName = "en-EN";

                txtperiod1.Text = DateTime.Now.ToString("01-MMM-yyyy");
                txtperiod2.Text = DateTime.Now.ToString("dd-MMM-yyyy");

                // Load product dropdownlist
                DefaultClass.Global.SqlHelper[] var = new DefaultClass.Global.SqlHelper[1];

                var[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "SELECTBYID", typeof(String));

                ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Get_Product", var, "constrmf");
                ge.ListDataset.Tables[0].DefaultView.Sort = "Value asc";
                // gb.FillDDL(ge.ListDataset.Tables[0].DefaultView.ToTable(), ddlproduct, "Choose Product", "0");
                ddlproduct.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
                ddlproduct.DataTextField = "text";
                ddlproduct.DataValueField = "value";
                ddlproduct.DataBind();
                ddlproduct.Items.Insert(0, new ListItem("Choose product", ""));

                // Load Category dropdownlist
                DefaultClass.Global.SqlHelper[] var1 = new DefaultClass.Global.SqlHelper[0];

                ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Get_Category", var1, "constrmf");
                ge.ListDataset.Tables[0].DefaultView.Sort = "Value asc";
                ddlcategory.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
                ddlcategory.DataTextField = "text";
                ddlcategory.DataValueField = "value";
                ddlcategory.DataBind();
                ddlcategory.Items.Insert(0, new ListItem("Choose category", ""));

                // Load Regions dropdownlist
                DefaultClass.Global.SqlHelper[] var2 = new DefaultClass.Global.SqlHelper[0];

                ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Get_Region", var2, "constrmf");
                ge.ListDataset.Tables[0].DefaultView.Sort = "Value asc";
                ddlregion.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
                ddlregion.DataTextField = "text";
                ddlregion.DataValueField = "value";
                ddlregion.DataBind();
                ddlregion.Items.Insert(0, new ListItem("Choose region", ""));

                // Load Channel dropdownlist

                DefaultClass.Global.SqlHelper[] var3 = new DefaultClass.Global.SqlHelper[0];

                ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Get_Channel", var3, "constrmf");
                ge.ListDataset.Tables[0].DefaultView.Sort = "Value asc";
                ddldistribution.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
                ddldistribution.DataTextField = "text";
                ddldistribution.DataValueField = "value";
                ddldistribution.DataBind();
                ddldistribution.Items.Insert(0, new ListItem("Choose channel", ""));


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
                        DefaultClass.Global.SqlHelper[] var4 = new DefaultClass.Global.SqlHelper[1];
                        var4[0] = gb.CreateSPParameter("@LeaderID", ParameterDirection.Input, SqlDbType.Int, 0, int.Parse(SessUserID), typeof(int));

                        ge.ListDataset = gb.GetDataJustOutPut("sp_Get_Org_Members_by_Leader", var4, "constrmf");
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
                DefaultClass.Global.SqlHelper[] var5 = new DefaultClass.Global.SqlHelper[1];
                var5[0] = gb.CreateSPParameter("@Assignedto", ParameterDirection.Input, SqlDbType.Int, 4, assignedto, typeof(int));

                ge.ListDataset = gb.GetDataJustOutPut("sp_Get_Leads", var5, "constrmf");
                ge.ListDataset.Tables[0].DefaultView.Sort = "Value asc";
                gb.FillDDL(ge.ListDataset.Tables[0].DefaultView.ToTable(), ddlleads, "Choose leads", "0");

                //if (SessIsLeader == "True" && ddlmember.SelectedValue != SessLoginID)
                //{
                //    btnSave.Enabled = false;
                //}

                BindGridEntity();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
           
            try
            {
                //if (IsValid)
                //{
                //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript: return showLoader();", true);
                //}

                string currstate;

                if (isedit.Value == "no")
                {
                    currstate = "INSERT";

                    DefaultClass.Global.SqlHelper[] chkparam = new DefaultClass.Global.SqlHelper[4];

                    chkparam[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "CHECKBEFORESAVE", typeof(string));
                    chkparam[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                    chkparam[2] = gb.CreateSPParameter("@Lembaga", ParameterDirection.Input, SqlDbType.VarChar, 30, txtlembaga.Text, typeof(string));
                    chkparam[3] = gb.CreateSPParameter("@Distribution", ParameterDirection.Input, SqlDbType.Int, 2, int.Parse(ddldistribution.SelectedValue), typeof(int));

                    ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Proposal", chkparam, "constrmf");

                    if (ge.ListDataset.Tables[0].Rows.Count > 0)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:WarningAlert('" + txtlembaga.Text.ToUpper() + " via " + ddldistribution.SelectedItem + " has been inserted before. Please check again');", true);
                        return;
                    }
                }
                else
                {
                    currstate = "UPDATE";
                }


                DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[22];

                DataTable dtdetail = new DataTable("Datadetail");

                dtdetail.Columns.Add(new DataColumn("coldcalling_id", typeof(Int32)));
                dtdetail.Columns.Add(new DataColumn("proposal_id", typeof(Int32)));
                dtdetail.Columns.Add(new DataColumn("presentation_id", typeof(Int32)));
                dtdetail.Columns.Add(new DataColumn("appointment_id", typeof(Int32)));
                dtdetail.Columns.Add(new DataColumn("filepath", typeof(string)));

                // int proposal_id = int.Parse(ge.ListDataset.Tables[0].Rows[0][1].ToString());

                string[] files = hdnfiles.Value.Split(',');

                if (hdnfiles.Value != "")
                {
                    foreach (string file in files)
                    {

                        DataRow drdetail = dtdetail.NewRow();

                        drdetail["coldcalling_id"] = 0;
                        drdetail["proposal_id"] = 0; // proposal_id;
                        drdetail["presentation_id"] = 0;
                        drdetail["appointment_id"] = 0;
                        drdetail["filepath"] = file;

                        dtdetail.Rows.Add(drdetail);
                    }
                }

                Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, currstate, typeof(string));
                Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                Params[2] = gb.CreateSPParameter("@ID", ParameterDirection.Input, SqlDbType.Int, 0, int.Parse(hdnid.Value), typeof(int));
                Params[3] = gb.CreateSPParameter("@Proposaldate", ParameterDirection.Input, SqlDbType.Date, 20, DateTime.ParseExact(txtproposaldate.Text, "dd-MM-yyyy", CultureInfo.InvariantCulture), typeof(DateTime));
                Params[4] = gb.CreateSPParameter("@Lembaga", ParameterDirection.Input, SqlDbType.VarChar, 50, txtlembaga.Text.ToUpper(), typeof(string));
                Params[5] = gb.CreateSPParameter("@Distribution", ParameterDirection.Input, SqlDbType.VarChar, 50, int.Parse(ddldistribution.SelectedValue), typeof(string));
                Params[6] = gb.CreateSPParameter("@Contribution", ParameterDirection.Input, SqlDbType.Decimal, 0, decimal.Parse(txtcontribution.Text, CultureInfo.InvariantCulture), typeof(decimal));
                Params[7] = gb.CreateSPParameter("@Commission", ParameterDirection.Input, SqlDbType.Decimal, 0, decimal.Parse(txtcommission.Text, CultureInfo.InvariantCulture), typeof(decimal));
                Params[8] = gb.CreateSPParameter("@Budget", ParameterDirection.Input, SqlDbType.Decimal, 0, decimal.Parse(txtbudget.Text, CultureInfo.InvariantCulture), typeof(decimal));
                Params[9] = gb.CreateSPParameter("@Effectivedate", ParameterDirection.Input, SqlDbType.Date, 20, DateTime.ParseExact(txteffdate.Text, "dd-MM-yyyy", CultureInfo.InvariantCulture), typeof(DateTime));
                Params[10] = gb.CreateSPParameter("@Provider", ParameterDirection.Input, SqlDbType.VarChar, 50, txtprovider.Text.ToUpper(), typeof(string));
                Params[11] = gb.CreateSPParameter("@Duration", ParameterDirection.Input, SqlDbType.Int, 0, int.Parse(txtDuration.Text), typeof(int));
                Params[12] = gb.CreateSPParameter("@Region", ParameterDirection.Input, SqlDbType.Int, 0, int.Parse(ddlregion.SelectedValue), typeof(int));
                Params[13] = gb.CreateSPParameter("@Productid", ParameterDirection.Input, SqlDbType.Int, 0, int.Parse(ddlproduct.SelectedValue), typeof(int));
                Params[14] = gb.CreateSPParameter("@Category", ParameterDirection.Input, SqlDbType.VarChar, 20, int.Parse(ddlcategory.SelectedValue), typeof(int));
                Params[15] = gb.CreateSPParameter("@Status", ParameterDirection.Input, SqlDbType.VarChar, 20, ddlstatus.SelectedValue, typeof(string));
                Params[16] = gb.CreateSPParameter("@Remark", ParameterDirection.Input, SqlDbType.VarChar, 100, txtRemark.Text, typeof(string));
                Params[17] = gb.CreateSPParameter("@Userid", ParameterDirection.Input, SqlDbType.VarChar, 20, SessLoginID, typeof(string));
                Params[18] = gb.CreateSPParameter("@Reffno", ParameterDirection.Input, SqlDbType.VarChar, 10, hdnreffno.Value, typeof(string));
                Params[19] = gb.CreateSPParameter("@LastID", ParameterDirection.Output, SqlDbType.Int, 4, ParameterDirection.Output, typeof(int));
                Params[20] = gb.CreateSPParameter("@Attachments", ParameterDirection.Input, SqlDbType.Structured, 0, dtdetail, typeof(string));
                Params[21] = gb.CreateSPParameter("@Leadsid", ParameterDirection.Input, SqlDbType.Int, 4, int.Parse(ddlleads.SelectedValue), typeof(int));
                // Params[9] = gb.CreateSPParameter("@createddate", ParameterDirection.Input, SqlDbType.Date, 1, string.Format("{0:yyyy-MM-dd}", DateTime.Now.ToString()), typeof(string));


                ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Proposal", Params, "constrmf");

                if (ge.ListDataset.Tables[0].Rows[0][0].ToString().Contains("Success"))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('Saving successfull');", true);
                    // Response.Redirect(Request.Url.AbsoluteUri);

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
            // Response.Redirect(Request.Url.AbsoluteUri);
        }

        protected void GRDT_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            switch (e.CommandName)
            {
                case "SET":
                    
                    isedit.Value = "yes";
     
                    hdnreffno.Value = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblreffno")).Text;
                    hdnid.Value = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblproposalid")).Text;    
                    txtlembaga.Text = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblcustName")).Text;
                    txteffdate.Text = ((HiddenField)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdneffdate")).Value;
                    txtprovider.Text = ((HiddenField)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdnprovider")).Value;
                    txtproposaldate.Text = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lbldate")).Text;

                    txtcontribution.Text = ((HiddenField)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdncontribution")).Value;
                    txtbudget.Text = ((HiddenField)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdnbudget")).Value;
                    txtcommission.Text = ((HiddenField)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdncommission")).Value;

                    if (String.IsNullOrEmpty(txtcontribution.Text))
                    {
                        txtcontribution.Text = "0";
                    }
                    if (String.IsNullOrEmpty(txtbudget.Text))
                    {
                        txtbudget.Text = "0";
                    }
                    if (String.IsNullOrEmpty(txtcommission.Text))
                    {
                        txtcommission.Text = "0";
                    }

                    ddldistribution.SelectedValue = ((HiddenField)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdndistribution")).Value;
                    ddlstatus.SelectedValue = ((HiddenField)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdnstatus")).Value;
                    ddlproduct.SelectedValue = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblproduct")).Text;
                    ddlcategory.SelectedValue = ((HiddenField)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdncategory")).Value;
                    ddlregion.SelectedValue = ((HiddenField)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdnregion")).Value;
                    
                    ddlleads.SelectedValue = string.IsNullOrEmpty( ((HiddenField)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdnleadsid")).Value) ? "0" : ((HiddenField)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdnleadsid")).Value;
                    
                    txtDuration.Text = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblduration")).Text; ;
                    txtRemark.Text = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblremark")).Text;

                    BindGridEntityX();

                    ShowProposalActivities(int.Parse(ddlleads.SelectedValue), int.Parse(hdnid.Value));
                   
                    pnlfront.Visible = false;
                    pnlHeader.Visible = false;
                    pnlResult.Visible = true;
                    pnltimeline.Visible = true;

                    break;
                case "SETDEL":
                    string proposalid = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblproposalid")).Text;

                    DefaultClass.Global.SqlHelper[] var = new DefaultClass.Global.SqlHelper[3];

                    var[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 10, "DELETE", typeof(string));
                    var[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                    var[2] = gb.CreateSPParameter("@ID", ParameterDirection.Input, SqlDbType.Int, 10, int.Parse(proposalid), typeof(int));

                    ge.ListDataset = gb.GetDataJustOutPut("sp_Proposal", var, "constrmf");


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

        protected void lnkAdd_Click(object sender, EventArgs e)
        {
            pnlResult.Visible = true;
            pnlHeader.Visible = false;
            pnlfront.Visible = false;

            txtcontribution.Text = "0";
            txtbudget.Text = "0";
            txtcommission.Text = "0";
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

            //        e.Row.Cells[9].Text = astatus;
            //        e.Row.Cells[9].CssClass = "text-info";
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

                        DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[19];

                        Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "INSERT", typeof(string));
                        Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));    
                        Params[2] = gb.CreateSPParameter("@Proposaldate", ParameterDirection.Input, SqlDbType.Date, 20, worksheet.Cell(i, 2).Value, typeof(DateTime));
                        Params[3] = gb.CreateSPParameter("@Lembaga", ParameterDirection.Input, SqlDbType.VarChar, 50, worksheet.Cell(i, 1).Value.ToString().ToUpper(), typeof(string));
                        Params[4] = gb.CreateSPParameter("@Distribution", ParameterDirection.Input, SqlDbType.VarChar, 4, MapChannelIntoID(worksheet.Cell(i, 5).Value.ToString()), typeof(string));
                        Params[5] = gb.CreateSPParameter("@Contribution", ParameterDirection.Input, SqlDbType.Decimal, 0, decimal.Parse(worksheet.Cell(i, 6).Value.ToString()), typeof(decimal));
                        Params[6] = gb.CreateSPParameter("@Commission", ParameterDirection.Input, SqlDbType.Decimal, 0, decimal.Parse(worksheet.Cell(i, 8).Value.ToString()), typeof(decimal));
                        Params[7] = gb.CreateSPParameter("@Budget", ParameterDirection.Input, SqlDbType.Decimal, 0, decimal.Parse(worksheet.Cell(i, 7).Value.ToString()), typeof(decimal));
                        Params[8] = gb.CreateSPParameter("@Effectivedate", ParameterDirection.Input, SqlDbType.Date, 20, worksheet.Cell(i, 9).Value, typeof(DateTime));
                        Params[9] = gb.CreateSPParameter("@Provider", ParameterDirection.Input, SqlDbType.VarChar, 50, worksheet.Cell(i, 10).Value.ToString().ToUpper(), typeof(string));
                        Params[10] = gb.CreateSPParameter("@Duration", ParameterDirection.Input, SqlDbType.Int, 0, int.Parse(worksheet.Cell(i, 3).Value.ToString()), typeof(int));
                        Params[11] = gb.CreateSPParameter("@Region", ParameterDirection.Input, SqlDbType.Int, 0, MapRegionIntoID(worksheet.Cell(i, 13).Value.ToString()), typeof(int));
                        Params[12] = gb.CreateSPParameter("@Productid", ParameterDirection.Input, SqlDbType.Int, 4, MapProductIntoID(worksheet.Cell(i, 4).Value.ToString()), typeof(int));
                        Params[13] = gb.CreateSPParameter("@Category", ParameterDirection.Input, SqlDbType.Int, 4, MapCategoryIntoID(worksheet.Cell(i, 12).Value.ToString()), typeof(int));
                        Params[14] = gb.CreateSPParameter("@Status", ParameterDirection.Input, SqlDbType.VarChar, 20, worksheet.Cell(i, 14).Value.ToString(), typeof(string));
                        Params[15] = gb.CreateSPParameter("@Remark", ParameterDirection.Input, SqlDbType.VarChar, 100, worksheet.Cell(i, 11).Value.ToString(), typeof(string));
                        Params[16] = gb.CreateSPParameter("@Userid", ParameterDirection.Input, SqlDbType.VarChar, 20, SessLoginID, typeof(string));    
                        Params[17] = gb.CreateSPParameter("@LastID", ParameterDirection.Output, SqlDbType.Int, 4, ParameterDirection.Output, typeof(int));                 
                        Params[18] = gb.CreateSPParameter("@Leadsid", ParameterDirection.Input, SqlDbType.Int, 4, 0, typeof(int));

                        ge.ListDataset = gb.GetDataJustOutPut("sp_Proposal", Params, "constrmf");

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
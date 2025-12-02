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
using System.Runtime.InteropServices.ComTypes;
using System.EnterpriseServices;
using System.Web.Security;

namespace TACT.WEB.Reconcile
{
	public partial class Approval : System.Web.UI.Page
	{
        Global gb = new Global();
        GlobalEntities ge = new GlobalEntities();

        private string SessUserID
        {
            get { return Session["SessUserID"].ToString(); }
            set { ViewState["SessUserID"] = value; }
        }

        private string SessLoginID
        {
            get { return Session["SessLoginID"] == null ? "" : Session["SessLoginID"].ToString(); }
            set { ViewState["SessLoginID"] = value; }
        }

        public string SessGroup
        {
            get { return Session["SessGroup"].ToString(); }
            set { ViewState["SessGroup"] = value; }
        }

        public string SessName
        {
            get { return Session["SessName"].ToString(); }
            set { ViewState["SessName"] = value; }
        }

        public void BindGridEntity()
        {
            string activityname = ddltype.SelectedValue;
            string status = ddlstatus.SelectedValue;
            string startdate = DateTime.Parse(txtstartdate.Text).ToString("yyyy-MM-dd");
            string enddate = DateTime.Parse(txtenddate.Text).ToString("yyyy-MM-dd");
            string memberid = ddlmembers.SelectedItem.Text.Trim();
            string memberval = ddlmembers.SelectedValue;
            string wherecondition = "";

            wherecondition += activityname + status;

            if (memberval != "0")
            {
                wherecondition += " and info.created_by = '" + memberid + "'";
            }

            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[6];
            Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "SELECTFORAPPROVAL", typeof(String));
            Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 5000, ParameterDirection.Output, typeof(String));
            Params[2] = gb.CreateSPParameter("@Where", ParameterDirection.Input, SqlDbType.VarChar, 500, wherecondition, typeof(String));
            Params[3] = gb.CreateSPParameter("@Startdate", ParameterDirection.Input, SqlDbType.Date, 20, startdate, typeof(DateTime));
            Params[4] = gb.CreateSPParameter("@Enddate", ParameterDirection.Input, SqlDbType.Date, 20, enddate, typeof(DateTime));
            Params[5] = gb.CreateSPParameter("@UserID", ParameterDirection.Input, SqlDbType.VarChar, 20, SessLoginID, typeof(string));

            ge.ListDataset = gb.GetDataJustOutPut("sp_Reconcile", Params, "constrmf");

            GRDT.DataSource = ge.ListDataset.Tables[0];
            GRDT.DataBind();


            GRDT.UseAccessibleHeader = true;
            GRDT.HeaderRow.TableSection = TableRowSection.TableHeader;
        }

        public void BindGridEntityX(string reffno)
        {
            try
            {
               
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "WarningAlert('" + startdate + "');", true);
                //return;
                DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[3];
                Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "SELECTFORAPPROVALBYREFF", typeof(String));
                Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 5000, ParameterDirection.Output, typeof(String));
                Params[2] = gb.CreateSPParameter("@Reffno", ParameterDirection.Input, SqlDbType.VarChar, 10, reffno, typeof(String));

                ge.ListDataset = gb.GetDataJustOutPut("sp_Reconcile", Params, "constrmf");

                GRDT.DataSource = ge.ListDataset.Tables[0];
                GRDT.DataBind();

                GRDT.UseAccessibleHeader = true;
                GRDT.HeaderRow.TableSection = TableRowSection.TableHeader;
               
            }
            catch (Exception X)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:WarningAlert('" + X.Message.ToString() + "');", true);
                gb.SaveErroLog(X.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
            }

        }

        public void GetDetailColdcalling(int activityid)
        {
            Global gb = new Global();
            GlobalEntities ge = new GlobalEntities();
            // Dictionary<string, object> hasil = new Dictionary<string, object>();

            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[3];
            Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 20, "SELECTBYID", typeof(String));
            Params[1] = gb.CreateSPParameter("@ID", ParameterDirection.Input, SqlDbType.Int, 0, activityid, typeof(int));
            Params[2] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 1000, ParameterDirection.Output, typeof(string));

            ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Cold_calling", Params, "constrmf");

            lblNumber.Text = ge.ListDataset.Tables[0].Rows[0]["dest_number"].ToString();
            lblName.Text = ge.ListDataset.Tables[0].Rows[0]["cust_name"].ToString();
            lblstart.Text = ge.ListDataset.Tables[0].Rows[0]["start_date"].ToString();
            lblend.Text = ge.ListDataset.Tables[0].Rows[0]["end_date"].ToString();
            lblstarttime.Text = ge.ListDataset.Tables[0].Rows[0]["start_time"].ToString();
            lblendtime.Text = ge.ListDataset.Tables[0].Rows[0]["end_time"].ToString();
            lblDuration.Text = ge.ListDataset.Tables[0].Rows[0]["duration"].ToString();
            lblstatuscoldcalling.Text = ge.ListDataset.Tables[0].Rows[0]["sub_status_name"].ToString();
            lblremarkcoldcalling.Text = ge.ListDataset.Tables[0].Rows[0]["remark"].ToString();
        }

        public void GetDetailProposal(int activityid)
        {
            Global gb = new Global();
            GlobalEntities ge = new GlobalEntities();
            // Dictionary<string, object> hasil = new Dictionary<string, object>();

            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[3];
            Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 20, "SELECTBYID", typeof(String));
            Params[1] = gb.CreateSPParameter("@ID", ParameterDirection.Input, SqlDbType.Int, 0, activityid, typeof(int));
            Params[2] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 1000, ParameterDirection.Output, typeof(string));

            ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Proposal", Params, "constrmf");

           
            lblproposaldate.Text = ge.ListDataset.Tables[0].Rows[0]["created_date"].ToString();
            lbllembaga.Text = ge.ListDataset.Tables[0].Rows[0]["nama_lembaga"].ToString();
            lblproduct.Text = ge.ListDataset.Tables[0].Rows[0]["product_name"].ToString();
            lbldistribution.Text = ge.ListDataset.Tables[0].Rows[0]["channel_name"].ToString();
            lblcontribution.Text = ge.ListDataset.Tables[0].Rows[0]["contrib"].ToString();
            lblbudget.Text = ge.ListDataset.Tables[0].Rows[0]["budget"].ToString();
            lblcommission.Text = ge.ListDataset.Tables[0].Rows[0]["komisi"].ToString();
            lbleffdate.Text = ge.ListDataset.Tables[0].Rows[0]["eff_date"].ToString();
            lblprovider.Text = ge.ListDataset.Tables[0].Rows[0]["provider"].ToString();
            lblregion.Text = ge.ListDataset.Tables[0].Rows[0]["province_name"].ToString();
            lblcategory.Text = ge.ListDataset.Tables[0].Rows[0]["category_name"].ToString();
            lblstatus.Text = ge.ListDataset.Tables[0].Rows[0]["status"].ToString();
            lblDurationproposal.Text = ge.ListDataset.Tables[0].Rows[0]["duration"].ToString();
            lblRemarkproposal.Text = ge.ListDataset.Tables[0].Rows[0]["remark"].ToString();
        }

        public void GetDetailPresentation(int activityid)
        {
            Global gb = new Global();
            GlobalEntities ge = new GlobalEntities();
            // Dictionary<string, object> hasil = new Dictionary<string, object>();

            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[3];
            Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 20, "SELECTBYID", typeof(String));
            Params[1] = gb.CreateSPParameter("@ID", ParameterDirection.Input, SqlDbType.Int, 0, activityid, typeof(int));
            Params[2] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 1000, ParameterDirection.Output, typeof(string));

            ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Presentation", Params, "constrmf");

            //lblEMPID3.Text = SessLoginID;
            //lblEMPNAME3.Text = SessName;

            lblpresentationname.Text = ge.ListDataset.Tables[0].Rows[0]["presentation_name"].ToString();
            lbllembagapresentation.Text = ge.ListDataset.Tables[0].Rows[0]["nama_lembaga"].ToString();
            lblproductpresentation.Text = ge.ListDataset.Tables[0].Rows[0]["product_name"].ToString();
            lbllokasi.Text = ge.ListDataset.Tables[0].Rows[0]["location"].ToString();
            lblstart1.Text = ge.ListDataset.Tables[0].Rows[0]["start_date"].ToString();
            lblend1.Text = ge.ListDataset.Tables[0].Rows[0]["end_date"].ToString();
            lblstarttime1.Text = ge.ListDataset.Tables[0].Rows[0]["start_time"].ToString();
            lblendtime1.Text = ge.ListDataset.Tables[0].Rows[0]["end_time"].ToString();
            lbldurationpresentation.Text = ge.ListDataset.Tables[0].Rows[0]["duration"].ToString();
            lblremarkpresentation.Text = ge.ListDataset.Tables[0].Rows[0]["remark"].ToString();
        }

        public void GetDetailAppointment(int activityid)
        {
            Global gb = new Global();
            GlobalEntities ge = new GlobalEntities();
            // Dictionary<string, object> hasil = new Dictionary<string, object>();

            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[3];
            Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 20, "SELECTBYID", typeof(String));
            Params[1] = gb.CreateSPParameter("@ID", ParameterDirection.Input, SqlDbType.Int, 0, activityid, typeof(int));
            Params[2] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 1000, ParameterDirection.Output, typeof(string));

            ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Appointment", Params, "constrmf");

            lbltitleappointment.Text = ge.ListDataset.Tables[0].Rows[0]["nama_kegiatan"].ToString();
            lblinstitutionappointment.Text = ge.ListDataset.Tables[0].Rows[0]["nama_lembaga"].ToString();
            lblpicnameappointment.Text = ge.ListDataset.Tables[0].Rows[0]["pic"].ToString();
            lblpicnumberappointment.Text = ge.ListDataset.Tables[0].Rows[0]["pic_number"].ToString();
            lblproductappointment.Text = ge.ListDataset.Tables[0].Rows[0]["product_name"].ToString();
            lblstartappointment.Text = ge.ListDataset.Tables[0].Rows[0]["start_date"].ToString();
            lblstarttimeappointment.Text = ge.ListDataset.Tables[0].Rows[0]["start_time"].ToString();
            lblendappointment.Text = ge.ListDataset.Tables[0].Rows[0]["end_date"].ToString();
            lblendtimeappointment.Text = ge.ListDataset.Tables[0].Rows[0]["end_time"].ToString();
            lbldurationappointment.Text = ge.ListDataset.Tables[0].Rows[0]["duration"].ToString();
            lblremarkappointment.Text = ge.ListDataset.Tables[0].Rows[0]["remark"].ToString();    
        }

        protected void Page_Load(object sender, EventArgs e)
		{
            if (SessLoginID == "")
            {
                FormsAuthentication.SignOut();
                Response.Redirect("~/login.aspx");
                
            }

            if (!IsPostBack)
            {
                
                txtstartdate.Text = DateTime.Now.ToString("01-MMM-yyyy");
                txtenddate.Text = DateTime.Now.ToString("dd-MMM-yyyy");

                DefaultClass.Global.SqlHelper[] var = new DefaultClass.Global.SqlHelper[1];

                var[0] = gb.CreateSPParameter("@LeaderID", ParameterDirection.Input, SqlDbType.Int, 2, int.Parse(SessUserID), typeof(int));

                ge.ListDataset = gb.GetDataJustOutPut("sp_Get_Org_Members_by_Leader", var, "constrmf");
                ge.ListDataset.Tables[0].DefaultView.Sort = "fullname asc";
                // gb.FillDDL(ge.ListDataset.Tables[0].DefaultView.ToTable(), ddlproduct, "Choose Product", "0");
                ddlmembers.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
                ddlmembers.DataTextField = "fullname";
                ddlmembers.DataValueField = "username";
                ddlmembers.DataBind();
                ddlmembers.Items.Insert(0,  new ListItem("Choose members", "0"));

                BindGridEntity();
            }

        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
             string activityname = ddltype.SelectedValue;
            string status = ddlstatus.SelectedValue;
            string startdate = DateTime.Parse(txtstartdate.Text).ToString("yyyy-MM-dd");
            string enddate = DateTime.Parse(txtenddate.Text).ToString("yyyy-MM-dd");
            string memberid = ddlmembers.SelectedItem.Text.Trim();
            string memberval = ddlmembers.SelectedValue;
            string wherecondition = "";

            wherecondition += activityname + status;

            if (memberval != "0")
            {
                wherecondition += " and info.created_by = '" + memberid + "'";
            }

            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[6];
            Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "SELECTFORAPPROVALBYFILTER", typeof(String));
            Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 5000, ParameterDirection.Output, typeof(String));
            Params[2] = gb.CreateSPParameter("@Where", ParameterDirection.Input, SqlDbType.VarChar, 500, wherecondition, typeof(String));
            Params[3] = gb.CreateSPParameter("@Startdate", ParameterDirection.Input, SqlDbType.Date, 20, startdate, typeof(DateTime));
            Params[4] = gb.CreateSPParameter("@Enddate", ParameterDirection.Input, SqlDbType.Date, 20, enddate, typeof(DateTime));
            Params[5] = gb.CreateSPParameter("@UserID", ParameterDirection.Input, SqlDbType.VarChar, 20, SessLoginID, typeof(string));

            ge.ListDataset = gb.GetDataJustOutPut("sp_Reconcile", Params, "constrmf");

            GRDT.DataSource = ge.ListDataset.Tables[0];
            GRDT.DataBind();


            GRDT.UseAccessibleHeader = true;
            GRDT.HeaderRow.TableSection = TableRowSection.TableHeader;
        }

        protected void GRDT_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string astatus = ((Label)e.Row.FindControl("lblapprovalstatus")).Text;

                switch (astatus)
                {

                    case "PENDING":
                        ((Label)e.Row.FindControl("lblapprovalstatus")).CssClass = "badge badge-info p-2";
                        break;
                    case "REQUESTED":
                        ((Label)e.Row.FindControl("lblapprovalstatus")).CssClass = "badge badge-warning text-white p-2";
                        // ((LinkButton)e.Row.FindControl("btnDiscard")).Visible = true;
                        // ((CheckBox)e.Row.FindControl("chk")).Enabled = false;
                        break;
                    case "APPROVED":
                        ((Label)e.Row.FindControl("lblapprovalstatus")).CssClass = "badge badge-success text-white p-2";
                        // ((CheckBox)e.Row.FindControl("chk")).Enabled = false;
                        break;
                    case "REJECTED":
                        ((Label)e.Row.FindControl("lblapprovalstatus")).CssClass = "badge badge-danger text-white p-2";
                        // ((CheckBox)e.Row.FindControl("chk")).Enabled = false;
                        break;
                }

            }
        }

        protected void GRDT_RowCommand(object sender, GridViewCommandEventArgs e)
        {

            switch (e.CommandName)
            {
                case "SET":

                    string reffno = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblreffno")).Text;
                    string astatus = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblapprovalstatus")).Text;

                    reconreffno.Value = reffno;
                    lblusername.Text = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblsubmitby")).Text;
                    lblsubmitteddate.Text = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lbldatesubmit")).Text;

                    DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[3];
                    Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "SELECTFORAPPROVALBYREFF", typeof(String));
                    Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 5000, ParameterDirection.Output, typeof(String));
                    Params[2] = gb.CreateSPParameter("@Reffno", ParameterDirection.Input, SqlDbType.VarChar, 10, reffno, typeof(String));

                    ge.ListDataset = gb.GetDataJustOutPut("sp_Reconcile", Params, "constrmf");

                    GRDetail.DataSource = ge.ListDataset.Tables[0];
                    GRDetail.DataBind();

                    GRDetail.UseAccessibleHeader = true;
                    GRDetail.HeaderRow.TableSection = TableRowSection.TableHeader;

                    if (astatus == "APPROVED" || astatus == "REJECTED")
                    {
                        btnapprove.Visible = false;
                        btnreject.Visible = false;
                    }

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:jv_openModal_list();", true);

                    break;    

            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
               
                DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[3];
                Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "APPROVE", typeof(string));   
                Params[1] = gb.CreateSPParameter("@Reffno", ParameterDirection.Input, SqlDbType.VarChar, 10, reconreffno.Value, typeof(string));
                Params[2] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 5000, ParameterDirection.Output, typeof(String));

                ge.ListDataset = gb.GetDataJustOutPut("sp_Reconcile", Params, "constrmf");

                if (ge.ListDataset.Tables[0].Rows[0][0].ToString().Contains("Success"))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('Approval successfull');", true);
                }
            }
            catch (Exception X)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:WarningAlert('" + X.Message.ToString().Replace("'", "") + "');", true);
                gb.SaveErroLog(X.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
            }
        }

        protected void btnReject_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:jv_openModal_reject();", true);
        }

        protected void btnokreject_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtreason.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:WarningAlert('Reason cannot be empty');", true);
                    return;
                }

                
                DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[4];
                Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "REJECT", typeof(string));
                Params[1] = gb.CreateSPParameter("@Reason", ParameterDirection.Input, SqlDbType.VarChar, 100, txtreason.Text, typeof(string));
                Params[2] = gb.CreateSPParameter("@Reffno", ParameterDirection.Input, SqlDbType.VarChar, 10, reconreffno.Value, typeof(string));
                Params[3] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 5000, ParameterDirection.Output, typeof(String));

                ge.ListDataset = gb.GetDataJustOutPut("sp_Reconcile", Params, "constrmf");

                if (ge.ListDataset.Tables[0].Rows[0][0].ToString().Contains("Success"))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('Reject successfull');", true);
                }
            }
            catch (Exception X)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:WarningAlert('" + X.Message.ToString().Replace("'", "") + "');", true);
                gb.SaveErroLog(X.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
            }
        }

        protected void GRDetail_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int activityid = int.Parse(((HiddenField)GRDetail.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdnid")).Value);

            switch (e.CommandName)
            {

                case "COLD CALLING":
                    //txtName.Text = ((Label)GRUser.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblempname")).Text;


                    //txtMail.Text = ((Label)GRUser.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblEmail")).Text;

                    //txtPass1.Attributes.Add("value", gb.Decrypt(((HiddenField)GRUser.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdnPassword")).Value.Trim()));
                    //txtpassc.Attributes.Add("value", gb.Decrypt(((HiddenField)GRUser.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdnPassword")).Value.Trim()));

                    //txtPass1.Attributes.Add("value", ((HiddenField)GRUser.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdnPassword")).Value.Trim());
                    //txtpassc.Attributes.Add("value", ((HiddenField)GRUser.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdnPassword")).Value.Trim());

                    //ddlextension.SelectedValue = String.IsNullOrEmpty(((HiddenField)GRUser.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdnextention")).Value) ? "0" : ((HiddenField)GRUser.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdnextention")).Value;
                    //chkIsActive.Checked = ((CheckBox)GRUser.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("chkIsActive")).Checked;

                    //pnlFront.Visible = false;
                    //pnlUserEdit.Visible = true;
                    GetDetailColdcalling(activityid);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:jv_openModal_coldcalling();", true);

                    break;
                case "PROPOSAL":
                    GetDetailProposal(activityid);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:jv_openModal_proposal();", true);
                    break;
                case "PRESENTATION":
                    GetDetailPresentation(activityid);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:jv_openModal_presentation();", true);
                    break;
                case "APPOINTMENT":
                    GetDetailAppointment(activityid);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:jv_openModal_appointment();", true);
                    break;

            }
        }

        protected void GRDetail_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            
        }

      
    }
}
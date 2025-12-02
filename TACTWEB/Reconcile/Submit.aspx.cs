using DefaultClass;
using EntitiesClass;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text.RegularExpressions;
using System.Globalization;
using System.Web.Script.Serialization;
using System.Web.Services;
using System.Collections;
//using CrystalDecisions.CrystalReports.Engine;
//using CrystalDecisions.Shared;
using System.Net;
using System.Text;
using System.Drawing;
//using System.Activities.Expressions;
//using System.Runtime.Serialization.Configuration;
using System.Threading;
using System.Runtime.InteropServices.ComTypes;
using System.Web.Http.Results;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using System.EnterpriseServices;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Web.Script.Services;
using Newtonsoft.Json;

namespace TACT.WEB.Reconcile
{

	public partial class Index : System.Web.UI.Page
	{
        public string SessUserID
        {
            get { return Session["SessUserID"].ToString(); }
            set { ViewState["SessUserID"] = value; }
        }

        public string SessLoginID
        {
            get { return Session["SessLoginID"] == null ? "" : Session["SessLoginID"].ToString(); }
            set { ViewState["SessLoginID"] = value; }
        }

        public string CultureName
        {
            get { return (string)ViewState["CultureName"]; }
            set { ViewState["CultureName"] = value; }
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

        Global gb = new Global();
        GlobalEntities ge = new GlobalEntities();

        public string report_to = "";

        public void BindGridEntity()
        {

            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[3];
            Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "SELECTALL", typeof(String));
            Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 5000, ParameterDirection.Output, typeof(String));
            Params[2] = gb.CreateSPParameter("@UserID", ParameterDirection.Input, SqlDbType.VarChar, 20, SessLoginID, typeof(String));

            ge.ListDataset = gb.GetDataJustOutPut("sp_Reconcile", Params, "constrmf");

            GRDT.DataSource = ge.ListDataset.Tables[0];
            GRDT.DataBind();


            GRDT.UseAccessibleHeader = true;
            GRDT.HeaderRow.TableSection = TableRowSection.TableHeader;
        }

        public void BindGridEntityX()
        {
            try
            {
                string activityname = ddltype.SelectedValue;
                string status = ddlstatus.SelectedValue;
                string startdate = DateTime.Parse(txtstartdate.Text).ToString("yyyy-MM-dd");
                string enddate = DateTime.Parse(txtenddate.Text).ToString("yyyy-MM-dd");
                string wherecondition = activityname + status;

                //ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "WarningAlert('" + startdate + "');", true);
                //return;
                DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[6];
                Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "SELECTBYFILTER", typeof(String));
                Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 5000, ParameterDirection.Output, typeof(String));
                Params[2] = gb.CreateSPParameter("@Where", ParameterDirection.Input, SqlDbType.VarChar, 500, wherecondition, typeof(String));
                Params[3] = gb.CreateSPParameter("@Startdate", ParameterDirection.Input, SqlDbType.Date, 20, startdate, typeof(DateTime));
                Params[4] = gb.CreateSPParameter("@Enddate", ParameterDirection.Input, SqlDbType.Date, 20, enddate, typeof(DateTime));
                Params[5] = gb.CreateSPParameter("@UserID", ParameterDirection.Input, SqlDbType.VarChar, 20, SessLoginID, typeof(String));

                ge.ListDataset = gb.GetDataJustOutPut("sp_Reconcile", Params, "constrmf");

            //if (ge.ListDataset.Tables[0].Rows.Count > 0)
            //{
                GRDT.DataSource = ge.ListDataset.Tables[0];
                GRDT.DataBind();

                GRDT.UseAccessibleHeader = true;
                GRDT.HeaderRow.TableSection = TableRowSection.TableHeader;
                //} else
                //{
                //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "WarningAlert('" + ge.ListDataset.Tables[0].Rows.Count.ToString() + "');", true);

                //}
            }
            catch (Exception X)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:WarningAlert('" + X.Message.ToString() + "');", true);
                gb.SaveErroLog(X.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
            }

        }

        private void GetMyLeader()
        {
            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[1];
            // Params[0] = gb.CreateSPParameter("@menuID", ParameterDirection.Input, SqlDbType.Int, 0, ddlMenuMaster.SelectedValue == "" ? "0" : ddlMenuMaster.SelectedValue, typeof(String));
            Params[0] = gb.CreateSPParameter("@Userid", ParameterDirection.Input, SqlDbType.Int, 2, int.Parse(SessUserID), typeof(int));

            ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Get_My_Organization", Params, "constrmf");

            if (ge.ListDataset.Tables[0].Rows.Count > 0)
            {
                report_to = ge.ListDataset.Tables[0].Rows[0][2].ToString();
            } else
            {
                report_to = SessLoginID;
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

            lblEMPID.Text = SessLoginID;
            lblEMPNAME.Text = SessName;
            lblNumber.Text = ge.ListDataset.Tables[0].Rows[0]["dest_number"].ToString();
            lblName.Text = ge.ListDataset.Tables[0].Rows[0]["cust_name"].ToString();
            lblstart.Text = ge.ListDataset.Tables[0].Rows[0]["start_date"].ToString();
            lblend.Text = ge.ListDataset.Tables[0].Rows[0]["end_date"].ToString();
            lblstarttime.Text = ge.ListDataset.Tables[0].Rows[0]["start_time"].ToString();
            lblendtime.Text = ge.ListDataset.Tables[0].Rows[0]["end_time"].ToString();
            lblDuration.Text = ge.ListDataset.Tables[0].Rows[0]["duration"].ToString();
            lblremarkcoldcalling.Text = ge.ListDataset.Tables[0].Rows[0]["remark"].ToString();
            lblstatuscoldcalling.Text = ge.ListDataset.Tables[0].Rows[0]["sub_status_name"].ToString();
            lblreason.Text = ge.ListDataset.Tables[0].Rows[0]["reject_reason"].ToString();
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

            lblEMPID2.Text = SessLoginID;
            lblEMPNAME2.Text = SessName;
            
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

            lblEMPID3.Text = SessLoginID;
            lblEMPNAME3.Text = SessName;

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
            lblreasonappointment.Text = ge.ListDataset.Tables[0].Rows[0]["reject_reason"].ToString();
        }
        protected void Page_Load(object sender, EventArgs e)
		{
            if (SessLoginID == "")
            {
                Response.Redirect("~/login.aspx?ReturnUrl=%2f");
                return;
            }

            if (!IsPostBack)
            {
                // ddltype.Items.Add(new ListItem("Choose Activities", "-"));
               
                txtstartdate.Text = DateTime.Now.ToString("01-MMM-yyyy");
                txtenddate.Text = DateTime.Now.ToString("dd-MMM-yyyy");

                BindGridEntity();
            }

            GetMyLeader();
        }

        protected void GRDT_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int activityid = int.Parse(((HiddenField)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdnid")).Value);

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
                case "DEL COLD CALLING":        
                    
                    DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[4];

                    Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "CANCELREQUEST", typeof(string));
                    Params[1] = gb.CreateSPParameter("@Approvalstatus", ParameterDirection.Input, SqlDbType.VarChar, 20, "pending", typeof(string));
                    Params[2] = gb.CreateSPParameter("@Id", ParameterDirection.Input, SqlDbType.Int, 2, activityid, typeof(int));
                    Params[3] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));

                    ge.ListDataset = gb.GetDataJustOutPut("sp_Cold_calling", Params, "constrmf");

                    if (ge.ListDataset.Tables[0].Rows[0][0].ToString().Contains("Success"))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('Saving successfull');", true);
                    }
                   
                    break;

            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {

            try
            {
                int activityid = 0;
                string activityname = "";
                string reffno = "";
                string astatus = "";
                string sstate = "SUBMIT";

                CheckBox ischecked;

                if (report_to == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:WarningAlert('You dont have a superior. Please contact your Admin')", true);
                    BindGridEntity();
                    return;
                }

                //DataTable dtdetail = new DataTable("Datadetail");

                //dtdetail.Columns.Add(new DataColumn("coldcalling_id", typeof(Int32)));
                //dtdetail.Columns.Add(new DataColumn("proposal_id", typeof(Int32)));
                //dtdetail.Columns.Add(new DataColumn("presentation_id", typeof(Int32)));
                //dtdetail.Columns.Add(new DataColumn("appointment_id", typeof(Int32)));
                //dtdetail.Columns.Add(new DataColumn("status", typeof(string)));
                //dtdetail.Columns.Add(new DataColumn("approved_by", typeof(string)));

                int i = 0;
                int rnd = new Random().Next(0, 999);
                string nourut = "";

                nourut = "D" + rnd.ToString("D5");

                foreach (GridViewRow item in GRDT.Rows)
                {
                    //  
                    activityid = int.Parse(((HiddenField)GRDT.Rows[i].FindControl("hdnid")).Value);
                    reffno = ((Label)GRDT.Rows[i].FindControl("lblreffno")).Text;
                    activityname = ((Label)GRDT.Rows[i].FindControl("lblactivities")).Text;
                    ischecked = ((CheckBox)GRDT.Rows[i].FindControl("chk"));
                    astatus = ((Label)GRDT.Rows[i].FindControl("lblstatus")).Text;

                    if (ischecked.Checked)
                    {

                        if (astatus == "rejected")
                        {
                            sstate = "RESUBMIT";
                        }

                        
                        DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[7];
                        Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, sstate, typeof(string));
                        // Params[1] = gb.CreateSPParameter("@Approvalstatus", ParameterDirection.Input, SqlDbType.VarChar, 20, "requested", typeof(string));
                        Params[1] = gb.CreateSPParameter("@Activitytype", ParameterDirection.Input, SqlDbType.VarChar, 20, activityname, typeof(string));
                        Params[2] = gb.CreateSPParameter("@ActivityId", ParameterDirection.Input, SqlDbType.Int, 0, activityid, typeof(int));
                        Params[3] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                        Params[4] = gb.CreateSPParameter("@Userid", ParameterDirection.Input, SqlDbType.VarChar, 20, SessLoginID, typeof(string));
                        Params[5] = gb.CreateSPParameter("@Reportto", ParameterDirection.Input, SqlDbType.VarChar, 20, report_to, typeof(string));
                        // Params[7] = gb.CreateSPParameter("@Reffnorecon", ParameterDirection.Input, SqlDbType.VarChar, 10, nourut, typeof(string));
                        Params[6] = gb.CreateSPParameter("@Reffno", ParameterDirection.Input, SqlDbType.VarChar, 10, nourut, typeof(string));

                        ge.ListDataset = gb.GetDataJustOutPut("sp_Reconcile", Params, "constrmf");

                        if (!ge.ListDataset.Tables[0].Rows[0][0].ToString().Contains("Success"))
                        {
                            gb.RollBackTran();
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:WarningAlert('" + ge.ListDataset.Tables[0].Rows[0][0].ToString() + "');", true);
                            return;
                        }
                    }

                    i++;
                }
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('Saving successfull');", true);
                // ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:WarningAlert('" + spname + "');", true);
            }
            catch (Exception X)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:WarningAlert('" + X.Message.ToString() + "');", true);
                gb.SaveErroLog(X.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
            }
        }

        protected void GRDT_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string astatus = ((Label)e.Row.FindControl("lblstatus")).Text;

                switch (astatus)
                {

                    case "PENDING":
                        ((Label)e.Row.FindControl("lblstatus")).CssClass = "badge badge-info p-2";
                        break;
                    case "REQUESTED":
                        ((Label)e.Row.FindControl("lblstatus")).CssClass = "badge badge-warning text-white p-2";
                        ((LinkButton)e.Row.FindControl("btnDiscard")).Visible = true;
                        ((CheckBox)e.Row.FindControl("chk")).Enabled = false;
                        break;
                    case "APPROVED":
                        ((Label)e.Row.FindControl("lblstatus")).CssClass = "badge badge-success text-white p-2";
                        ((CheckBox)e.Row.FindControl("chk")).Enabled = false;
                        break;
                    case "REJECTED":
                        ((Label)e.Row.FindControl("lblstatus")).CssClass = "badge badge-danger text-white p-2";
                        break;
                }

            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            
            BindGridEntityX();

           //  ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "WarningAlert('xxx');", true);
        }
    }
}
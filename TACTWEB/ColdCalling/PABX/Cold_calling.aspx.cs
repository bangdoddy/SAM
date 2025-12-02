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

namespace TACT.WEB.ColdCalling
{
    public partial class Cold_calling : System.Web.UI.Page
    {
        Global gb = new Global();
        GlobalEntities ge = new GlobalEntities();

        private string SessLoginID
        {
            get { return Session["SessLoginID"].ToString(); }
            set { ViewState["SessLoginID"] = value; }
        }

        private string SessName
        {
            get { return Session["SessName"].ToString(); }
            set { ViewState["SessName"] = value; }
        }

        public string SessUserID
        {
            get { return Session["SessUserID"] == null ? "" : Session["SessUserID"].ToString(); }
            set { ViewState["SessUserID"] = value; }
        }

        public string SessGroup
        {
            get { return Session["SessGroup"].ToString(); }
            set { ViewState["SessGroup"] = value; }
        }

        public string SessIsLeader
        {
            get { return Session["SessIsLeader"] == null ? "" : Session["SessIsLeader"].ToString(); }
            set { ViewState["SessIsLeader"] = value; }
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

        protected void Page_Load(object sender, EventArgs e)
        {
            if (SessLoginID == "")
            {
                Response.Redirect("~/login.aspx?ReturnUrl=%2f");
            }

            if (!IsPostBack)
            {

                txtperiod1.Text = DateTime.Now.ToString("01-MMM-yyyy");
                txtperiod2.Text = DateTime.Now.ToString("dd-MMM-yyyy");

                DefaultClass.Global.SqlHelper[] var = new DefaultClass.Global.SqlHelper[0];

                ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Get_Status", var, "constrmf");
                ge.ListDataset.Tables[0].DefaultView.Sort = "Value asc";
                gb.FillDDL(ge.ListDataset.Tables[0].DefaultView.ToTable(), ddlstatus, "Choose Status", "0");

                DefaultClass.Global.SqlHelper[] var2 = new DefaultClass.Global.SqlHelper[0];

                ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Get_SubStatus", var2, "constrmf");
                ge.ListDataset.Tables[0].DefaultView.Sort = "Value asc";
                gb.FillDDL(ge.ListDataset.Tables[0].DefaultView.ToTable(), ddlsubstatus, "Choose Sub Status", "0");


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


                txtstart.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                txtend.Text = DateTime.Now.ToString("dd-MMM-yyyy");

                txtstarttime.Text = DateTime.Now.ToString("HH:mm:ss");


                BindGridEntity();
            }
        }

        //protected void btnAdd_Click(object sender, EventArgs e)
        //{
        //    pnlResult.Visible = true;
        //    pnlHeader.Visible = false;
        //    pnlfront.Visible = false;
        //}

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect(Request.Url.AbsoluteUri);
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
                //if (IsValid)
                //{
                //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript: return ShowLoader();", true);
                //}

                DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[14];
                string currstate;

                if (isedit.Value == "no")
                {
                    currstate = "INSERT";
                }
                else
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

                // Params[9] = gb.CreateSPParameter("@createddate", ParameterDirection.Input, SqlDbType.Date, 1, string.Format("{0:yyyy-MM-dd}", DateTime.Now.ToString()), typeof(string));


                ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Cold_calling", Params, "constrmf");

                if (ge.ListDataset.Tables[0].Rows[0][0].ToString().Contains("Success"))
                {
                    // isupdate = false;
                    // Response.Redirect(Request.Url.AbsoluteUri);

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
                    //txtGN.Text = ((Label)GRGroup.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblGroupName")).Text;
                    //hdnID.Value = ((Label)GRGroup.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblgroupid")).Text;
                    //// chkIsActive.Checked = ((CheckBox)GRGroup.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("chklist")).Checked;


                    isedit.Value = "yes";
                    hdnreffno.Value = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblreffno")).Text;
                    txtNumber.Text = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblnumber")).Text;
                    txtName.Text = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblcustname")).Text;
                    txtstart.Text = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lbldate1")).Text;
                    txtend.Text = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lbldate2")).Text;
                    txtstarttime.Text = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lbltime1")).Text;
                    txtendtime.Text = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lbltime2")).Text;
                    ddlstatus.SelectedValue = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblstatusid")).Text; ;
                    ddlsubstatus.SelectedValue = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblsubstatusid")).Text; ;
                    txtDuration.Text = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblduration")).Text; ;
                    txtRemark.Text = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblremark")).Text;

                    if (SessIsLeader == "True" && ddlmember.SelectedValue != SessLoginID)
                    {
                        btnSave.Enabled = false;
                    }

                    pnlfront.Visible = false;
                    pnlHeader.Visible = false;
                    pnlResult.Visible = true;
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

        protected void txtendtime_TextChanged(object sender, EventArgs e)
        {
            DateTime starttime = DateTime.Parse(txtstarttime.Text);
            DateTime endtime = DateTime.Parse(txtendtime.Text);
            TimeSpan span = endtime.Subtract(starttime);

            txtDuration.Text = Math.Round(span.TotalMinutes).ToString();

        }

        protected void GRDT_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string astatus = ((Label)e.Row.FindControl("lblapproval")).Text;


                if (astatus != "pending" && astatus != "rejected")
                {
                    ((LinkButton)e.Row.FindControl("btnEdit")).Visible = false;
                    ((LinkButton)e.Row.FindControl("btnDelete")).Visible = false;


                    e.Row.Cells[11].Text = astatus;
                    e.Row.Cells[11].CssClass = "text-info";
                }


                //if (SessIsLeader == "True" && ddlmember.SelectedValue != SessLoginID)
                //{
                //    ((LinkButton)e.Row.FindControl("btnView")).Visible = true;
                //}

            }
        }

        protected void ddlmember_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindGridEntity();
        }

        protected void btnGrab_Click(object sender, EventArgs e)
        {
            try
            {
                // Initialize date filters if not already set
                if (string.IsNullOrEmpty(txtApiStartDate.Text))
                    txtApiStartDate.Text = DateTime.Now.AddDays(-7).ToString("dd-MMM-yyyy");

                if (string.IsNullOrEmpty(txtApiEndDate.Text))
                    txtApiEndDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");

                // Initialize API date filters with current date range
                txtApiStartDate.Text = DateTime.Now.AddDays(-7).ToString("dd-MMM-yyyy");
                txtApiEndDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowModal", "$('#apiResultModal').modal('show');", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:WarningAlert('" + ex.Message.ToString().Replace("'", "") + "');", true);
                gb.SaveErroLog(ex.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
            }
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
                    txtApiExtNumber.Text
                );

                // Bind data to grid
                gvApiResult.DataSource = cdrList.result;
                gvApiResult.DataBind();
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowModal", "$('#apiResultModal').modal('show');", true);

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
            ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowModal", "$('#apiResultModal').modal('show');", true);
        }
        protected void gvApiResult_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "SelectRow")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = gvApiResult.Rows[index];
                // Populate form fields with selected data
                txtNumber.Text = row.Cells[2].Text; // Source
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

                // Hide the modal
                ScriptManager.RegisterStartupScript(this, this.GetType(), "HideModal", "$('#apiResultModal').modal('hide');", true);
            }
        }


        protected void btnshow_Click(object sender, EventArgs e)
        {
            BindGridEntity();
        }
    }
}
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
using System.Text;
using System.Xml.Linq;
using System.Diagnostics;
using CrystalDecisions.ReportAppServer.DataDefModel;
using static System.Net.Mime.MediaTypeNames;
using ClosedXML.Excel;

namespace TACT.WEB.Presentation
{
    public partial class Presentation : System.Web.UI.Page
    {
        Global gb = new Global();
        GlobalEntities ge = new GlobalEntities();

        private int tot_attendee = 0;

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

        private int SessAttendee
        {
            get { return Session["SessAttendee"] == null ? 0 : int.Parse(Session["SessAttendee"].ToString()); }
            set { ViewState["SessAttendee"] = value; }
        }


        public void BindGridEntity()
        {

            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[6];
            Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "SELECT", typeof(String));
            Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 5000, ParameterDirection.Output, typeof(String));
            Params[2] = gb.CreateSPParameter("@UserID", ParameterDirection.Input, SqlDbType.VarChar, 20, ddlmember.SelectedValue, typeof(String));
            Params[3] = gb.CreateSPParameter("@Groupname", ParameterDirection.Input, SqlDbType.VarChar, 30, SessGroup, typeof(string));
            Params[4] = gb.CreateSPParameter("@Startdate", ParameterDirection.Input, SqlDbType.Date, 20, txtperiod1.Text, typeof(DateTime));
            Params[5] = gb.CreateSPParameter("@Enddate", ParameterDirection.Input, SqlDbType.Date, 20, txtperiod2.Text, typeof(DateTime));

            ge.ListDataset = gb.GetDataJustOutPut("sp_Presentation", Params, "constrmf");

            GRDT.DataSource = ge.ListDataset.Tables[0];
            GRDT.DataBind();

            ViewState["CurrentTable"] = ge.ListDataset.Tables[0];

            GRDT.UseAccessibleHeader = true;
            GRDT.HeaderRow.TableSection = TableRowSection.TableHeader;

        }

        public void BindGridEntityX()
        {

            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[3];
            Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "SELECTDETAIL", typeof(String));
            Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 5000, ParameterDirection.Output, typeof(String));
            Params[2] = gb.CreateSPParameter("@Reffno", ParameterDirection.Input, SqlDbType.VarChar, 10, hdnreffno.Value, typeof(String));

            ge.ListDataset = gb.GetDataJustOutPut("sp_Presentation", Params, "constrmf");

            tot_attendee = ge.ListDataset.Tables[0].Rows.Count;
            Session.Contents.Add("SessAttendee", tot_attendee);

            if (ge.ListDataset.Tables[0].Rows.Count > 0)
            {
                GRAttendees.DataSource = ge.ListDataset.Tables[0];
                GRAttendees.DataBind();

                ViewState["CurrentTables"] = ge.ListDataset.Tables[0];
            } else {
                DataTable dt = new DataTable();

                dt.Rows.Add(dt.NewRow());

                dt.Columns.Add("attname");
                dt.Columns.Add("attposition");
                dt.Columns.Add("attcontact");

                GRAttendees.DataSource = dt;
                GRAttendees.DataBind();
                ViewState["CurrentTables"] = dt;

                GRAttendees.Rows[0].Cells.Clear();
                GRAttendees.Rows[0].Cells.Add(new TableCell());
                GRAttendees.Rows[0].Cells[0].ColumnSpan = dt.Columns.Count + 1;
                GRAttendees.Rows[0].Cells[0].Text = "No Data Found";
                GRAttendees.Rows[0].Cells[0].HorizontalAlign = HorizontalAlign.Center;

                //DataTable dt = new DataTable();

                //dt.Columns.Add("attname");
                //dt.Columns.Add("attposition");
                //dt.Columns.Add("attcontact");

                //for (int i = 0; i < 1; i++)
                //{
                //    DataRow dr = dt.NewRow();

                //    dr["attname"] = string.Empty;
                //    dr["attposition"] = string.Empty;
                //    dr["attcontact"] = string.Empty;

                //    dt.Rows.Add(dr);
                //}

                //GRAttendees.DataSource = dt;
                //GRAttendees.DataBind();
                //ViewState["CurrentTable"] = dt;
                //GRAttendees.Rows[0].Visible = false;
            }

            GRAttendees.UseAccessibleHeader = true;
            GRAttendees.HeaderRow.TableSection = TableRowSection.TableHeader;
        }

        public void ShowPresentationActivities(int leads_id, int activity_id)
        {
            StringBuilder sb_presentation = new StringBuilder();


            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[4];
            Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "HISTORY", typeof(String));
            Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 5000, ParameterDirection.Output, typeof(String));
            Params[2] = gb.CreateSPParameter("@LeadsID", ParameterDirection.Input, SqlDbType.Int, 4, leads_id, typeof(int));
            Params[3] = gb.CreateSPParameter("@ID", ParameterDirection.Input, SqlDbType.Int, 4, activity_id, typeof(int));

            ge.ListDataset = gb.GetDataJustOutPut("sp_Presentation", Params, "constrmf");

            string konten_presentation = "";

            konten_presentation += "<ul class=\"timeline\" id=\"presentation-box\">\r\n";

            if (ge.ListDataset.Tables[0].Rows.Count > 0)
            {

                for (int i = 0; i < ge.ListDataset.Tables[0].Rows.Count; i++)
                {
                    konten_presentation += "<li class=\"timeline-item mb-3\">" + ge.ListDataset.Tables[0].Rows[i]["update_info"] + "</li>";
                }

            }

            sb_presentation.Append(konten_presentation + "</ul>");

            litpresentation.Text = sb_presentation.ToString();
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
                    
                    lnkAdd_Click(this, EventArgs.Empty);

                    ddlleads.SelectedValue = Request.QueryString["leadsid"];
                    ddlleads.Enabled = false;
   
                }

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
                DefaultClass.Global.SqlHelper[] var1 = new DefaultClass.Global.SqlHelper[1];
                var1[0] = gb.CreateSPParameter("@Assignedto", ParameterDirection.Input, SqlDbType.Int, 4, assignedto, typeof(int));

                ge.ListDataset = gb.GetDataJustOutPut("sp_Get_Leads", var1, "constrmf");
                ge.ListDataset.Tables[0].DefaultView.Sort = "Value asc";
                gb.FillDDL(ge.ListDataset.Tables[0].DefaultView.ToTable(), ddlleads, "Choose leads", "0");

                BindGridEntity();

                txtstart.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                txtend.Text = DateTime.Now.ToString("dd-MMM-yyyy");

                txtstarttime.Text = DateTime.Now.ToString("HH:mm:ss");
            }
        }

        protected void lnkAdd_Click(object sender, EventArgs e)
        {
            pnlResult.Visible = true;
            pnlHeader.Visible = false;
            pnlfront.Visible = false;

            DataTable dt = new DataTable();

            dt.Columns.Add("attname");
            dt.Columns.Add("attposition");
            dt.Columns.Add("attcontact");

            for (int i = 0; i < 1; i++)
            {
                DataRow dr = dt.NewRow();

                dr["attname"] = string.Empty;
                dr["attposition"] = string.Empty;
                dr["attcontact"] = string.Empty;

                dt.Rows.Add(dr);
            }

            ViewState["CurrentTables"] = dt;

            GRAttendees.DataSource = dt;
            GRAttendees.DataBind();

            GRAttendees.Rows[0].Visible = false;
           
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
                    currstate = "INSERT";
                }
                else
                {
                    currstate = "UPDATE";
                }

                
                DataTable dtdetail = new DataTable("Datadetail");

                dtdetail.Columns.Add(new DataColumn("presentation_id", typeof(Int32)));
                dtdetail.Columns.Add(new DataColumn("attname", typeof(string)));
                dtdetail.Columns.Add(new DataColumn("attposition", typeof(string)));
                dtdetail.Columns.Add(new DataColumn("attcontact", typeof(string)));

               // int presentation_id = int.Parse(ge.ListDataset.Tables[0].Rows[0][1].ToString());

                foreach (GridViewRow item in GRAttendees.Rows)
                {
                    string attname = ((TextBox)item.FindControl("txtattname")).Text;
                    string attposition = ((TextBox)item.FindControl("txtattposition")).Text;
                    string attcontact = ((TextBox)item.FindControl("txtattcontact")).Text;

                    if (attname != "")
                    {
                        DataRow drdetail = dtdetail.NewRow();

                        drdetail["presentation_id"] = 0;
                        drdetail["attname"] = attname.ToUpper();
                        drdetail["attposition"] = attposition.ToUpper();
                        drdetail["attcontact"] = attcontact;

                        dtdetail.Rows.Add(drdetail);
                    }
                }

                DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[18];

                Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, currstate, typeof(string));
                Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                Params[2] = gb.CreateSPParameter("@Presentationname", ParameterDirection.Input, SqlDbType.VarChar, 50, txtpresentation.Text.ToUpper(), typeof(string));
                Params[3] = gb.CreateSPParameter("@Lembaga", ParameterDirection.Input, SqlDbType.VarChar, 50, txtlembaga.Text.ToUpper(), typeof(string));
                Params[4] = gb.CreateSPParameter("@Location", ParameterDirection.Input, SqlDbType.VarChar, 50, txtlokasi.Text.ToUpper(), typeof(string));    
                Params[5] = gb.CreateSPParameter("@Startdate", ParameterDirection.Input, SqlDbType.Date, 20, txtstart.Text, typeof(DateTime));
                Params[6] = gb.CreateSPParameter("@Enddate", ParameterDirection.Input, SqlDbType.Date, 20, txtend.Text, typeof(DateTime));
                Params[7] = gb.CreateSPParameter("@Starttime", ParameterDirection.Input, SqlDbType.DateTime, 30, txtstarttime.Text, typeof(DateTime));
                Params[8] = gb.CreateSPParameter("@Endtime", ParameterDirection.Input, SqlDbType.DateTime, 0, txtendtime.Text, typeof(DateTime));
                Params[9] = gb.CreateSPParameter("@Duration", ParameterDirection.Input, SqlDbType.Int, 0, int.Parse(txtDuration.Text), typeof(int));
                Params[10] = gb.CreateSPParameter("@Productid", ParameterDirection.Input, SqlDbType.Int, 0, int.Parse(ddlproduct.SelectedValue), typeof(int));
                Params[11] = gb.CreateSPParameter("@Remark", ParameterDirection.Input, SqlDbType.VarChar, 100, txtRemark.Text, typeof(string));
                Params[12] = gb.CreateSPParameter("@Userid", ParameterDirection.Input, SqlDbType.VarChar, 20, SessLoginID, typeof(string));
                Params[13] = gb.CreateSPParameter("@ID", ParameterDirection.Input, SqlDbType.Int, 8, int.Parse(hdnid.Value), typeof(int));
                Params[14] = gb.CreateSPParameter("@Reffno", ParameterDirection.Input, SqlDbType.VarChar, 10, hdnreffno.Value, typeof(string));
                Params[15] = gb.CreateSPParameter("@LastID", ParameterDirection.Output, SqlDbType.Int, 4, ParameterDirection.Output, typeof(int));
                Params[16] = gb.CreateSPParameter("@Attendees", ParameterDirection.Input, SqlDbType.Structured, 0, dtdetail, typeof(string));
                Params[17] = gb.CreateSPParameter("@Leadsid", ParameterDirection.Input, SqlDbType.Int, 4, int.Parse(ddlleads.SelectedValue), typeof(int));
                // Params[9] = gb.CreateSPParameter("@createddate", ParameterDirection.Input, SqlDbType.Date, 1, string.Format("{0:yyyy-MM-dd}", DateTime.Now.ToString()), typeof(string));


                ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Presentation", Params, "constrmf");

                if (ge.ListDataset.Tables[0].Rows[0][0].ToString().Contains("Success"))
                {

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

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect(Request.Url.AbsoluteUri);
        }

        protected void GRDT_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            switch (e.CommandName)
            {  
                case "SET":

                    int presentation_id = int.Parse(((HiddenField)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdnpresentationid")).Value);

                    isedit.Value = "yes";

                    hdnid.Value = ((HiddenField)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdnpresentationid")).Value;
                    hdnreffno.Value = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblreffno")).Text;
                    txtlembaga.Text = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblcustName")).Text;
                    txtlokasi.Text = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lbllocation")).Text;
                    txtpresentation.Text = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblpresentationName")).Text;
                    txtstart.Text = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lbldate1")).Text;
                    txtend.Text = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lbldate2")).Text;
                    txtstarttime.Text = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lbltime1")).Text;
                    txtendtime.Text = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lbltime2")).Text;
                    ////ddlstatus.SelectedValue = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblstatusid")).Text; ;
                    ddlproduct.SelectedValue = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblproduct")).Text;
                    ddlleads.SelectedValue = string.IsNullOrEmpty(((HiddenField)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdnleadsid")).Value) ? "0" : ((HiddenField)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdnleadsid")).Value;
                    txtDuration.Text = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblduration")).Text;
                    txtRemark.Text = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblremark")).Text;

                    BindGridEntityX();
                    
                    //DataTable dt = (DataTable)ViewState["CurrentTable"];
                    //DataRow dr = dt.NewRow();

                    //dr["attname"] = string.Empty;
                    //dr["attposition"] = string.Empty;
                    //dr["attcontact"] = string.Empty;

                    //dt.Rows.Add(dr);

                    //ViewState["CurrentTable"] = dt;

                    ShowPresentationActivities(int.Parse(ddlleads.SelectedValue), presentation_id);

                    
                    pnlfront.Visible = false;
                    pnlHeader.Visible = false;
                    pnlResult.Visible = true;
                    pnltimeline.Visible = true;

                    break;
                case "SETDEL":
                    string presentationid = ((HiddenField)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdnpresentationid")).Value;

                    DefaultClass.Global.SqlHelper[] var = new DefaultClass.Global.SqlHelper[3];

                    var[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 10, "DELETE", typeof(string));
                    var[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                    var[2] = gb.CreateSPParameter("@ID", ParameterDirection.Input, SqlDbType.VarChar, 10, presentationid, typeof(string));

                    ge.ListDataset = gb.GetDataJustOutPut("sp_Presentation", var, "constrmf");


                    if (ge.ListDataset.Tables[0].Rows[0][0].ToString().Contains("Success"))
                    {
                        Response.Redirect(Request.Url.AbsoluteUri);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('" + ge.ListDataset.Tables[0].Rows[0][0].ToString().Replace(",","") + "');", true);
                        gb.SaveErroLog(ge.ListDataset.Tables[0].Rows[0][0].ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
                    }

                    break;
            }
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

            //        e.Row.Cells[12].Text = astatus;
            //        e.Row.Cells[12].CssClass = "text-info";
            //    }

            //}
        }

        private void SetPreviousData()
        {
            int rowIndex = 0;
            if (ViewState["CurrentTable"] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable"];
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        TextBox box1 = (TextBox)GRAttendees.Rows[i].Cells[0].FindControl("txtattname");
                        TextBox box2 = (TextBox)GRAttendees.Rows[i].Cells[1].FindControl("txtattposition");
                        TextBox box3 = (TextBox)GRAttendees.Rows[i].Cells[2].FindControl("txtattcontact");

                        if (i < dt.Rows.Count - 1)
                        {
                           box1.Text = dt.Rows[i]["attname"].ToString();
                           box2.Text = dt.Rows[i]["attposition"].ToString();
                           box3.Text = dt.Rows[i]["attcontact"].ToString();
                        }
                        rowIndex++;
                    }
                }
            }
        }

        protected void lnkAddrow_Click(object sender, EventArgs e)
        {
            DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
            DataRow drCurrentRow = null;

            TextBox box1 = (TextBox)GRAttendees.FooterRow.FindControl("txtNameFooter");
            TextBox box2 = (TextBox)GRAttendees.FooterRow.FindControl("txtPositionFooter");
            TextBox box3 = (TextBox)GRAttendees.FooterRow.FindControl("txtContactFooter");

            drCurrentRow = dtCurrentTable.NewRow();
            drCurrentRow["attname"] = box1.Text;
            drCurrentRow["attposition"] = box2.Text;
            drCurrentRow["attcontact"] = box3.Text;
            dtCurrentTable.Rows.Add(drCurrentRow);

            ViewState["CurrentTable"] = dtCurrentTable;
            GRAttendees.DataSource = dtCurrentTable;
            GRAttendees.DataBind();

            //DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
            //DataRow drCurrentRow = null;


            //if (dtCurrentTable.Rows.Count > 0)
            //{


            //    if (!string.IsNullOrEmpty(hdnreffno.Value))
            //    {
            //        TextBox box1 = (TextBox)GRAttendees.Rows[0].Cells[0].FindControl("txtattname");
            //        TextBox box2 = (TextBox)GRAttendees.Rows[0].Cells[1].FindControl("txtattposition");
            //        TextBox box3 = (TextBox)GRAttendees.Rows[0].Cells[2].FindControl("txtattcontact");

            //        drCurrentRow = dtCurrentTable.NewRow();
            //        drCurrentRow["attname"] = string.Empty;
            //        drCurrentRow["attposition"] = string.Empty;
            //        drCurrentRow["attcontact"] = string.Empty;
            //        dtCurrentTable.Rows.Add(drCurrentRow);

            //        ViewState["CurrentTable"] = dtCurrentTable;
            //        GRAttendees.DataSource = dtCurrentTable;
            //        GRAttendees.DataBind();

            //    }
            //    else
            //    {
            //        drCurrentRow = dtCurrentTable.NewRow();

            //        dtCurrentTable.Rows.Add(drCurrentRow);

            //        TextBox box1 = (TextBox)GRAttendees.Rows[0].Cells[0].FindControl("txtattname");
            //        TextBox box2 = (TextBox)GRAttendees.Rows[0].Cells[1].FindControl("txtattposition");
            //        TextBox box3 = (TextBox)GRAttendees.Rows[0].Cells[2].FindControl("txtattcontact");

            //        drCurrentRow["attname"] = box1.Text;
            //        drCurrentRow["attposition"] = box2.Text;
            //        drCurrentRow["attcontact"] = box3.Text;
            //    }

            //    ViewState["CurrentTable"] = dtCurrentTable;
            //    GRAttendees.DataSource = dtCurrentTable;
            //    GRAttendees.DataBind();
            // }

        }

        protected void ddlmember_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindGridEntity();
        }

        protected void btnshow_Click(object sender, EventArgs e)
        {
            BindGridEntity();
        }

        protected void GRAttendees_RowCreated(object sender, GridViewRowEventArgs e)
        {
            
        }

        protected void GRAttendees_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            switch (e.CommandName)
            {      
                case "AddNew":
                    DataTable dtCurrentTable = (DataTable)ViewState["CurrentTables"];
                    DataRow drCurrentRow = null;

                    TextBox box1 = (TextBox)GRAttendees.FooterRow.FindControl("txtNameFooter");
                    TextBox box2 = (TextBox)GRAttendees.FooterRow.FindControl("txtPositionFooter");
                    TextBox box3 = (TextBox)GRAttendees.FooterRow.FindControl("txtContactFooter");

                    drCurrentRow = dtCurrentTable.NewRow();
                    drCurrentRow["attname"] = box1.Text;
                    drCurrentRow["attposition"] = box2.Text;
                    drCurrentRow["attcontact"] = box3.Text;
                    dtCurrentTable.Rows.Add(drCurrentRow);

                    ViewState["CurrentTable"] = dtCurrentTable;
                    GRAttendees.DataSource = dtCurrentTable;
                    GRAttendees.DataBind();

                    if (string.IsNullOrEmpty(hdnreffno.Value) || SessAttendee == 0)
                    {
                        GRAttendees.Rows[0].Visible = false;
                    }
                    
                    break;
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

                        DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[15];

                        Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "INSERT", typeof(string));
                        Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                        Params[2] = gb.CreateSPParameter("@Presentationname", ParameterDirection.Input, SqlDbType.VarChar, 50, worksheet.Cell(i, 1).Value.ToString().ToUpper(), typeof(string));
                        Params[3] = gb.CreateSPParameter("@Lembaga", ParameterDirection.Input, SqlDbType.VarChar, 50, worksheet.Cell(i, 2).Value.ToString().ToUpper(), typeof(string));
                        Params[4] = gb.CreateSPParameter("@Location", ParameterDirection.Input, SqlDbType.VarChar, 50, worksheet.Cell(i, 3).Value.ToString().ToUpper(), typeof(string));
                        Params[5] = gb.CreateSPParameter("@Startdate", ParameterDirection.Input, SqlDbType.Date, 20, worksheet.Cell(i, 4).Value, typeof(DateTime));
                        Params[6] = gb.CreateSPParameter("@Enddate", ParameterDirection.Input, SqlDbType.Date, 20, worksheet.Cell(i, 5).Value, typeof(DateTime));
                        Params[7] = gb.CreateSPParameter("@Starttime", ParameterDirection.Input, SqlDbType.DateTime, 20, worksheet.Cell(i, 6).Value, typeof(DateTime));
                        Params[8] = gb.CreateSPParameter("@Endtime", ParameterDirection.Input, SqlDbType.DateTime, 20, worksheet.Cell(i, 7).Value, typeof(DateTime));
                        Params[9] = gb.CreateSPParameter("@Duration", ParameterDirection.Input, SqlDbType.Int, 0, int.Parse(worksheet.Cell(i, 8).Value.ToString()), typeof(int));
                        Params[10] = gb.CreateSPParameter("@Productid", ParameterDirection.Input, SqlDbType.Int, 0, MapProductIntoID(worksheet.Cell(i, 9).Value.ToString()), typeof(int));
                        Params[11] = gb.CreateSPParameter("@Remark", ParameterDirection.Input, SqlDbType.VarChar, 100, worksheet.Cell(i, 10).Value, typeof(string));
                        Params[12] = gb.CreateSPParameter("@Userid", ParameterDirection.Input, SqlDbType.VarChar, 20, SessLoginID, typeof(string));
                        Params[13] = gb.CreateSPParameter("@LastID", ParameterDirection.Output, SqlDbType.Int, 4, ParameterDirection.Output, typeof(int));
                        Params[14] = gb.CreateSPParameter("@Leadsid", ParameterDirection.Input, SqlDbType.Int, 4, 0, typeof(int));

                        ge.ListDataset = gb.GetDataJustOutPut("sp_Presentation", Params, "constrmf");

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
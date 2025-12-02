using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DefaultClass;
using EntitiesClass;
using System.Xml.Linq;
using Org.BouncyCastle.Tls.Crypto;
using CrystalDecisions.ReportAppServer.DataDefModel;
using System.Numerics;

namespace TACT.WEB
{
    public partial class Organisation : System.Web.UI.Page
    {

        private string SessLoginID
        {
            get { return Session["SessLoginID"] == null ? "" : Session["SessLoginID"].ToString(); }
            set { ViewState["SessLoginID"] = value; }
        }

        private string SessUserID
        {
            get { return Session["SessUserID"].ToString(); }
            set { ViewState["SessUserID"] = value; }
        }

        Global gb = new Global();
        GlobalEntities ge = new GlobalEntities();

        public void BindGridEntity()
        {

            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[2];
            Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "SELECT", typeof(String));
            Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));

            ge.ListDataset = gb.GetDataJustOutPut("sp_Map_Organization", Params, "constrmf");


            GRMember.DataSource = ge.ListDataset.Tables[0];
            GRMember.DataBind();

            GRMember.UseAccessibleHeader = true;
            GRMember.HeaderRow.TableSection = TableRowSection.TableHeader;

        }

        private string GetMembers(int organization_id)
        {
            string members = "";
            string separator;
            
            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[1];
            Params[0] = gb.CreateSPParameter("@OrganizationID", ParameterDirection.Input, SqlDbType.Int, 4, organization_id, typeof(int));
            
            ge.ListDataset = gb.GetDataJustOutPut("sp_Get_Org_Members_by_ID", Params, "constrmf");

            //if (ge.ListDataset.Tables.Count > 0)
            //{
                for (int i = 0; i < ge.ListDataset.Tables[0].Rows.Count; i++)
                {
                    if (i == ge.ListDataset.Tables[0].Rows.Count -1)
                    {
                        separator = "";
                    } else
                    {
                        separator = ", ";
                    }

                    members += ge.ListDataset.Tables[0].Rows[i][2].ToString() + separator;
                }

                return members;
            //} else
            //{
            //    return "No Members";
            //}
        }

        private List<string> GetSelectedValuesFromDatabase(int organization_id)
        {
            // Your logic to get selected values
            string members = "";
            string separator;

            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[1];
            Params[0] = gb.CreateSPParameter("@OrganizationID", ParameterDirection.Input, SqlDbType.Int, 4, organization_id, typeof(int));

            ge.ListDataset = gb.GetDataJustOutPut("sp_Get_Org_Members_by_ID", Params, "constrmf");

            for (int i = 0; i < ge.ListDataset.Tables[0].Rows.Count; i++)
            {
                if (i == ge.ListDataset.Tables[0].Rows.Count - 1)
                {
                    separator = "";
                }
                else
                {
                    separator = ",";
                }

                members += ge.ListDataset.Tables[0].Rows[i][1].ToString() + separator;
            }
            return new List<string> { members };
        }

        private int GetMyOrganization(int userid)
        {
            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[1];
            // Params[0] = gb.CreateSPParameter("@menuID", ParameterDirection.Input, SqlDbType.Int, 0, ddlMenuMaster.SelectedValue == "" ? "0" : ddlMenuMaster.SelectedValue, typeof(String));
            Params[0] = gb.CreateSPParameter("@Userid", ParameterDirection.Input, SqlDbType.Int, 2, userid, typeof(int));

            ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Get_My_Organization", Params, "constrmf");

            if (ge.ListDataset.Tables[0].Rows.Count > 0)
            {
                return 1;
            }
            else
            {
                return 0;
            }

        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (SessLoginID == "")
                {
                    Response.Redirect("login.aspx");
                }         

                if (!IsPostBack)
                {
                    DefaultClass.Global.SqlHelper[] var = new DefaultClass.Global.SqlHelper[0];


                    ge.ListDataset = gb.GetDataJustOutPut("sp_List_users", var, "constrmf");
                    ge.ListDataset.Tables[0].DefaultView.Sort = "name asc";
                    ddlmember.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
                    ddlmember.DataTextField = "name";
                    ddlmember.DataValueField = "userid";
                    ddlmember.DataBind();

                    DefaultClass.Global.SqlHelper[] var2 = new DefaultClass.Global.SqlHelper[0];


                    ge.ListDataset = gb.GetDataJustOutPut("sp_Get_Org_Leader", var2, "constrmf");
                    ge.ListDataset.Tables[0].DefaultView.Sort = "name asc";
                    ddlleader.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
                    ddlleader.DataTextField = "name";
                    ddlleader.DataValueField = "id";
                    ddlleader.DataBind();                  

                }

                 BindGridEntity();
            }
            catch (System.Exception X)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:WarningAlert('" + X.Message.ToString().ToString().Replace("'", "") + "');", true);

                gb.SaveErroLog(X.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));

            }
        }

        protected void btnSimpan_Click(object sender, EventArgs e)
        {

            try
            {
                //string[] newmembers = hdnmember.Value.Split(',');

                //foreach (string member in newmembers)
                //{
                //    int checkmember = GetMyOrganization(int.Parse(member));

                //    if (checkmember == 1)
                //    {
                //        ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:WarningAlert('One or two inserted members already have an organization. Please remove them from the list and try again');", true);
                //        return;
                //    }
                //}

                if (txtname.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('Organization Name cannot be empty');", true);
                    return;
                }

                if (ddlleader.SelectedValue == "0")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('Leader cannot be empty');", true);
                    return;
                }

                string currstate;

                if (isedit.Value == "no")
                {
                    currstate = "INSERTHEADER";
                }
                else
                {
                    currstate = "UPDATE";
                }

                DataTable dtdetail = new DataTable("Datadetail");

                dtdetail.Columns.Add(new DataColumn("OrganizationID", typeof(Int32)));
                dtdetail.Columns.Add(new DataColumn("MemberID", typeof(Int32)));
               
                string[] members = hdnmember.Value.Split(',');
                
                int i = 0;

                foreach (string memberid in members)
                {
                    if (memberid != "") {
                        DataRow drdetail = dtdetail.NewRow();

                        drdetail["OrganizationID"] = int.Parse(hdnorganizationid.Value);
                        drdetail["memberID"] = int.Parse(memberid.ToString());

                        dtdetail.Rows.Add(drdetail);
                        i++;
                    }
                }

                DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[7];
                Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, currstate, typeof(string));
                Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                Params[2] = gb.CreateSPParameter("@OrganizationName", ParameterDirection.Input, SqlDbType.VarChar, 50, txtname.Text.ToUpper(), typeof(string));
                Params[3] = gb.CreateSPParameter("@Leaderid", ParameterDirection.Input, SqlDbType.Int, 4, ddlleader.SelectedValue, typeof(int));
                Params[4] = gb.CreateSPParameter("@LastID", ParameterDirection.Output, SqlDbType.Int, 4, ParameterDirection.Output, typeof(int));
                Params[5] = gb.CreateSPParameter("@Organization_dtl", ParameterDirection.Input, SqlDbType.Structured, 0, dtdetail, typeof(string));
                Params[6] = gb.CreateSPParameter("@OrganizationID", ParameterDirection.Input, SqlDbType.Int, 0, int.Parse(hdnorganizationid.Value), typeof(int));

                ge.ListDataset = gb.GetDataJustOutPut("sp_Map_Organization", Params, "constrmf");

                if (ge.ListDataset.Tables[0].Rows[0][0].ToString().Contains("Success"))
                {

                       Response.Redirect(Request.Url.AbsoluteUri);
                    
                }
            }
            catch (Exception X)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:WarningAlert('" + X.Message.ToString().Replace("'", "") + "');", true);
                gb.SaveErroLog(X.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
            }

        }

        protected void GRMember_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                int organization_id = Int32.Parse(((Label)e.Row.FindControl("lblorganizationid")).Text);

                ((Label)e.Row.FindControl("lblmember")).Text = GetMembers(organization_id);
               

            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            pnlEdit.Visible = true;
            pnlFront.Visible = false;
            pnlHeader.Visible = false;
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect(Request.Url.AbsoluteUri);
        }

        protected void GRMember_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            switch (e.CommandName)
            {
                case "GRUPEDT":
                    isedit.Value = "yes";
                    hdnorganizationid.Value = ((Label)GRMember.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblorganizationid")).Text;
                    ddlleader.SelectedValue = ((HiddenField)GRMember.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdnleaderid")).Value;
                    txtname.Text = ((Label)GRMember.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblName")).Text;

                    // ddlleader.Items.Insert(0, new ListItem("Type leader name", "0"));
                    List<string> selectedValues = GetSelectedValuesFromDatabase(int.Parse(hdnorganizationid.Value));

                    // Store in ViewState or use a HiddenField
                    ViewState["SelectedValues"] = string.Join(",", selectedValues);

                    // Or use HiddenField control
                    hdnmember.Value = string.Join(",", selectedValues); string.Join(",", selectedValues);

                    //DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[1];
                    //Params[0] = gb.CreateSPParameter("@OrganizationID", ParameterDirection.Input, SqlDbType.Int, 4, 1013, typeof(int));

                    //ge.ListDataset = gb.GetDataJustOutPut("sp_Get_Org_Members_by_ID", Params, "constrmf");

                    //ddlmember.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
                    //ddlmember.DataTextField = "fullname";
                    //ddlmember.DataValueField = "memberid";
                    //ddlmember.DataBind();

                    //DefaultClass.Global.SqlHelper[] var1 = new DefaultClass.Global.SqlHelper[0];

                    //ge.ListDataset = gb.GetDataJustOutPut("sp_Get_Org_Members", var1, "constrmf");
                    //ddlmember.DataTextField = "name";
                    //ddlmember.DataValueField = "id";
                    //ddlmember.DataBind();

                    ddlleader.Enabled = false;
                    pnlEdit.Visible = true;
                    pnlFront.Visible = false;
                    pnlHeader.Visible = false;

                    break;
                case "SETDEL":
                    string leaderid = ((HiddenField)GRMember.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdnleaderid")).Value;
                    hdnorganizationid.Value = ((Label)GRMember.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblorganizationid")).Text;

                    DefaultClass.Global.SqlHelper[] var = new DefaultClass.Global.SqlHelper[4];

                    var[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 10, "DELETE", typeof(string));
                    var[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                    var[2] = gb.CreateSPParameter("@Organizationid", ParameterDirection.Input, SqlDbType.Int, 4, int.Parse(hdnorganizationid.Value), typeof(int));
                    var[3] = gb.CreateSPParameter("@Leaderid", ParameterDirection.Input, SqlDbType.Int, 4, int.Parse(leaderid), typeof(int));

                    ge.ListDataset = gb.GetDataJustOutPut("sp_Map_Organization", var, "constrmf");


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

        protected void ddlmember_SelectedIndexChanged(object sender, EventArgs e)
        {


        }
    }
}
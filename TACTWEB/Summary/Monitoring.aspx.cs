using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DefaultClass;
using EntitiesClass;

namespace TACT.WEB.Summary
{
	public partial class Monitoring : System.Web.UI.Page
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

        public void BindGridEntity()
        {

            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[6];
            Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "SELECT", typeof(String));
            Params[1] = gb.CreateSPParameter("@Policyno", ParameterDirection.Input, SqlDbType.VarChar, 14, txtpolicyno.Text, typeof(String));
            Params[2] = gb.CreateSPParameter("@Customername", ParameterDirection.Input, SqlDbType.VarChar, 50, txtcustomername.Text, typeof(String));
            Params[3] = gb.CreateSPParameter("@Productcode", ParameterDirection.Input, SqlDbType.VarChar, 10, ddlproduct.SelectedValue, typeof(string));
            Params[4] = gb.CreateSPParameter("@Startdate", ParameterDirection.Input, SqlDbType.Date, 20, txtstartdate.Text, typeof(DateTime));
            Params[5] = gb.CreateSPParameter("@Enddate", ParameterDirection.Input, SqlDbType.Date, 20, txtenddate.Text, typeof(DateTime));

            ge.ListDataset = gb.GetDataJustOutPut("sp_Data_Monitoring", Params, "constrmf");

            GRDT.DataSource = ge.ListDataset.Tables[0];
            GRDT.DataBind();

            decimal totalpremi = 0;

            for(int i=0; i < ge.ListDataset.Tables[0].Rows.Count;i++)
            {
                totalpremi += decimal.Parse(ge.ListDataset.Tables[0].Rows[i]["premium"].ToString());
            }
           
            dashboard_premi.InnerText = totalpremi.ToString("N0");

            GRDT.UseAccessibleHeader = true;
            GRDT.HeaderRow.TableSection = TableRowSection.TableHeader;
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
                txtstartdate.Text = DateTime.Now.ToString("01-MMM-yyyy");
                txtenddate.Text = DateTime.Now.ToString("dd-MMM-yyyy");

                DefaultClass.Global.SqlHelper[] var = new DefaultClass.Global.SqlHelper[1];

                var[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "SELECTBYCODE", typeof(String));

                ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Get_Product", var, "constrmf");
                ge.ListDataset.Tables[0].DefaultView.Sort = "Value asc";
                // gb.FillDDL(ge.ListDataset.Tables[0].DefaultView.ToTable(), ddlproduct, "Choose Product", "0");
                ddlproduct.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
                ddlproduct.DataTextField = "text";
                ddlproduct.DataValueField = "value";
                ddlproduct.DataBind();
                ddlproduct.Items.Insert(0, new ListItem("Choose product", "0"));

                BindGridEntity();
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindGridEntity();
        }

        protected void GRDT_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            switch (e.CommandName)
            {
                case "SET":
                    string policyno = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblpolicyno")).Text;
                    string startdate = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lbldate1")).Text;

                    try
                    { 
                        
                        DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[3];
                        Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "SELECTBYPOLICY", typeof(String));
                        Params[1] = gb.CreateSPParameter("@Policyno", ParameterDirection.Input, SqlDbType.VarChar, 14, policyno, typeof(String));
                        Params[2] = gb.CreateSPParameter("@Startdate", ParameterDirection.Input, SqlDbType.Date, 0, DateTime.ParseExact(startdate, "dd-MM-yyyy", CultureInfo.InvariantCulture), typeof(DateTime));

                        ge.ListDataset = gb.GetDataJustOutPut("sp_Data_Monitoring", Params, "constrmf");

                        lblpolicynoinfo.Text = ge.ListDataset.Tables[0].Rows[0]["policy_no"].ToString();
                        lblquocloseby.Text = ge.ListDataset.Tables[0].Rows[0]["QUOTVER_CLOSEBY"].ToString();
                        lblpolicyenrolledby.Text = ge.ListDataset.Tables[0].Rows[0]["POLICY_ENROLLPLANBY"].ToString();
                        lblpolicyprinted.Text = ge.ListDataset.Tables[0].Rows[0]["POLICY_PRINTEDDATE"].ToString();
                        lblinvoicesettleby.Text = ge.ListDataset.Tables[0].Rows[0]["INVOICE_SETTLEBY"].ToString();
                        lblinvoicesettledate.Text = ge.ListDataset.Tables[0].Rows[0]["INVOICE_SETTLEDATE"].ToString();

                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:jv_openModal();", true);
                    }
                    catch (Exception X)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:WarningAlert('" + X.Message.ToString().Replace("'", "") + "');", true);
                        gb.SaveErroLog(X.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
                    }

                    GRDT.UseAccessibleHeader = true;
                    GRDT.HeaderRow.TableSection = TableRowSection.TableHeader;

                    break;

            }
        }
    }
}
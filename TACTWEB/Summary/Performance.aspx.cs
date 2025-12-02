using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DefaultClass;
using EntitiesClass;
using Microsoft.Ajax.Utilities;

namespace TACT.WEB.Summary
{
	public partial class Performance : System.Web.UI.Page
	{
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

        private string json_coldcalling = "";
        private string json_proposal = "";
        private string json_agent = "";
        private string json_agent1 = "";

        public string data_coldcalling
        {
            get { return json_coldcalling; }
        }

        public string data_proposal
        {
            get { return json_proposal; }
        }        
        
        public string data_agent
        {
            get { return json_agent; }
        }

        public string data_agent1
        {
            get { return json_agent1; }
        }



        private List<string> arr_Coldcalling = new List<string>();
        private List<string> arr_Proposal = new List<string>();
        private List<string> arr_Agent = new List<string>();
        private List<string> arr_Agent1 = new List<string>();

        Global gb = new Global();
        GlobalEntities ge = new GlobalEntities();

        private void ShowTopColdcalling(string startdate, string enddate)
        {
            string where = ddltype.SelectedValue;

            //if (ddlagent.SelectedValue != "")
            //{
            //    where += " AND x.created_by = '" + ddlagent.SelectedValue + "'";
            //}

            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[4];
            Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "PERFORMANCECOLDCALLING", typeof(String));
            Params[1] = gb.CreateSPParameter("@Startdate", ParameterDirection.Input, SqlDbType.Date, 20, startdate, typeof(string));
            Params[2] = gb.CreateSPParameter("@Enddate", ParameterDirection.Input, SqlDbType.Date, 20, enddate, typeof(string));
            Params[3] = gb.CreateSPParameter("@Filter", ParameterDirection.Input, SqlDbType.VarChar, 100, where, typeof(string));

            ge.ListDataset = gb.GetDataJustOutPut("sp_Summary_Report", Params, "constrmf");

            if (ge.ListDataset.Tables[0].Rows.Count > 0)
            {
                GRSUM1.DataSource = ge.ListDataset.Tables[0];
                GRSUM1.DataBind();


                for (int i = 0; i < ge.ListDataset.Tables[0].Rows.Count; i++)
                {
                    arr_Agent.Add(ge.ListDataset.Tables[0].Rows[i][0].ToString());
                    arr_Coldcalling.Add(int.Parse(ge.ListDataset.Tables[0].Rows[i][1].ToString()).ToString("#"));
                }

                json_agent = Newtonsoft.Json.JsonConvert.SerializeObject(arr_Agent);
                json_coldcalling = Newtonsoft.Json.JsonConvert.SerializeObject(arr_Coldcalling);
                // vx.Text = json_per_channel.ToString();
            }
            else
            {
                json_agent = "[]";
                json_coldcalling = "[]";

                GRSUM1.DataSource = ge.ListDataset.Tables[0];
                GRSUM1.DataBind();
            }


            GRSUM1.UseAccessibleHeader = true;
            GRSUM1.HeaderRow.TableSection = TableRowSection.TableHeader;
        }

        private void ShowTopProposal(string startdate, string enddate)
        {
            string where = ddltype.SelectedValue;

            //if (ddlagent.SelectedValue != "")
            //{
            //    where += " AND x.created_by = '" + ddlagent.SelectedValue + "'";
            //}

            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[4];
            Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "PERFORMANCEPROPOSAL", typeof(String));
            Params[1] = gb.CreateSPParameter("@Startdate", ParameterDirection.Input, SqlDbType.Date, 20, startdate, typeof(DateTime));
            Params[2] = gb.CreateSPParameter("@Enddate", ParameterDirection.Input, SqlDbType.Date, 20, enddate, typeof(DateTime));
            Params[3] = gb.CreateSPParameter("@Filter", ParameterDirection.Input, SqlDbType.VarChar, 100, where, typeof(string));

            ge.ListDataset = gb.GetDataJustOutPut("sp_Summary_Report", Params, "constrmf");

            if (ge.ListDataset.Tables[0].Rows.Count > 0)
            {
                GRSUM2.DataSource = ge.ListDataset.Tables[0];
                GRSUM2.DataBind();


                for (int i = 0; i < ge.ListDataset.Tables[0].Rows.Count; i++)
                {
                    arr_Agent1.Add(ge.ListDataset.Tables[0].Rows[i][0].ToString());
                    arr_Proposal.Add(int.Parse(ge.ListDataset.Tables[0].Rows[i][1].ToString()).ToString("#"));
                }

               
                json_agent1 = Newtonsoft.Json.JsonConvert.SerializeObject(arr_Agent1);
                json_proposal = Newtonsoft.Json.JsonConvert.SerializeObject(arr_Proposal);
            }
            else
            {
                json_agent1 = "[]";
                json_proposal = "[]";

                GRSUM2.DataSource = ge.ListDataset.Tables[0];
                GRSUM2.DataBind();
            }


            GRSUM2.UseAccessibleHeader = true;
            GRSUM2.HeaderRow.TableSection = TableRowSection.TableHeader;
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
                txtperiod1.Text = DateTime.Now.ToString("01-MMM-yyyy");
                txtperiod2.Text = DateTime.Now.ToString("dd-MMM-yyyy");

                //DefaultClass.Global.SqlHelper[] var = new DefaultClass.Global.SqlHelper[1];
                //var[0] = gb.CreateSPParameter("@WhereCond", ParameterDirection.Input, SqlDbType.VarChar, 100, " AND usr.usergroup <> 1", typeof(string));

                //ge.ListDataset = gb.GetDataJustOutPut("sp_List_Users", var, "constrmf");
                //ge.ListDataset.Tables[0].DefaultView.Sort = "name asc";

                //ddlagent.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
                //ddlagent.DataTextField = "name";
                //ddlagent.DataValueField = "username";
                //ddlagent.DataBind();
                //ddlagent.Items.Insert(0, new ListItem("All Agent", ""));
            }

            string startdate = txtperiod1.Text;
            string enddate = txtperiod2.Text;

            ShowTopColdcalling(startdate, enddate);
            ShowTopProposal(startdate, enddate);

        }

        protected void GRSUM1_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void GRSUM2_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void GRSUM3_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void GRSUM4_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }
    }
}
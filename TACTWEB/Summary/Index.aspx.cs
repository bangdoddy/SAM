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
using TACT.WEB.Appointment;

namespace TACT.WEB.Summary
{
    public class Channel
    {
        public string label { get; set; }
        public string value { get; set; }
    }

	public partial class Index : System.Web.UI.Page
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

        private string json_channel = "";
        private string json_per_channel = "";

        private string json_category = "";
        private string json_per_category = "";

        private string json_status = "";
        private string json_per_status = "";

        private string json_activity = "";

        public string data_channel
        {
            get { return json_channel; }
        }

        public string data_per_channel
        {
            get { return json_per_channel; }
        }

        public string data_status
        {
            get { return json_status; }
        }

        public string data_per_status
        {
            get { return json_per_status; }
        }

        public string data_category
        {
            get { return json_category; }
        }
        public string data_per_category
        {
            get { return json_per_category; }
        }


        private List<string> arr_Channel = new List<string>();
        private List<string> arr_val_Channel = new List<string>();

        private List<string> arr_Category = new List<string>();
        private List<string> arr_Val_Category = new List<string>();

        private List<string> arr_Status = new List<string>();
        private List<string> arr_Val_Status = new List<string>();

        Global gb = new Global();
        GlobalEntities ge = new GlobalEntities();

        private void ShowReportPerChannel(string startdate, string enddate)
        {

            string where = "";

            if (ddlagent.SelectedValue != "")
            {
                where += " AND x.created_by = '" + ddlagent.SelectedValue + "'";
            }

            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[4];
            Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "RPTPERCHANNEL", typeof(String));
            Params[1] = gb.CreateSPParameter("@Startdate", ParameterDirection.Input, SqlDbType.Date, 20, startdate, typeof(string));
            Params[2] = gb.CreateSPParameter("@Enddate", ParameterDirection.Input, SqlDbType.Date, 20, enddate, typeof(string));
            Params[3] = gb.CreateSPParameter("@Filter", ParameterDirection.Input, SqlDbType.VarChar, 100, where, typeof(string));

            ge.ListDataset = gb.GetDataJustOutPut("sp_Summary_Report", Params, "constrmf");

            if (ge.ListDataset.Tables[0].Rows.Count > 0)
            {
                GRSUM1.DataSource = ge.ListDataset.Tables[0];
                GRSUM1.DataBind();


                // Calculate Sum and display in Footer Row
                decimal total0 = ge.ListDataset.Tables[0].AsEnumerable().Sum(row => row.Field<decimal>("kontribusi"));
                GRSUM1.FooterRow.Cells[0].Text = "Total";
                GRSUM1.FooterRow.HorizontalAlign = HorizontalAlign.Center;
                GRSUM1.FooterRow.Style.Add("font-weight", "600");
                GRSUM1.FooterRow.Cells[1].Text = total0.ToString("N2");


                for (int i = 0; i < ge.ListDataset.Tables[0].Rows.Count; i++)
                {
                    arr_Channel.Add(ge.ListDataset.Tables[0].Rows[i][0].ToString());
                    arr_val_Channel.Add(decimal.Parse(ge.ListDataset.Tables[0].Rows[i][1].ToString()).ToString("#"));
                }

                json_channel = Newtonsoft.Json.JsonConvert.SerializeObject(arr_Channel);
                json_per_channel = Newtonsoft.Json.JsonConvert.SerializeObject(arr_val_Channel);
                // vx.Text = json_per_channel.ToString();
            }
            else
            {
                GRSUM1.DataSource = ge.ListDataset.Tables[0];
                GRSUM1.DataBind();
            }


            GRSUM1.UseAccessibleHeader = true;
            GRSUM1.HeaderRow.TableSection = TableRowSection.TableHeader;
        }

        private void ShowReportPerStatus(string startdate, string enddate)
        {
            string where = "";

            if (ddlagent.SelectedValue != "")
            {
                where += " AND x.created_by = '" + ddlagent.SelectedValue + "'";
            }

            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[4];
            Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "RPTPERSTATUS", typeof(String));
            Params[1] = gb.CreateSPParameter("@Startdate", ParameterDirection.Input, SqlDbType.Date, 20, startdate, typeof(string));
            Params[2] = gb.CreateSPParameter("@Enddate", ParameterDirection.Input, SqlDbType.Date, 20, enddate, typeof(string));
            Params[3] = gb.CreateSPParameter("@Filter", ParameterDirection.Input, SqlDbType.VarChar, 100, where, typeof(string));

            ge.ListDataset = gb.GetDataJustOutPut("sp_Summary_Report", Params, "constrmf");

            if (ge.ListDataset.Tables[0].Rows.Count > 0)
            {
                GRSUM2.DataSource = ge.ListDataset.Tables[0];
                GRSUM2.DataBind();


                // Calculate Sum and display in Footer Row
                int total1 = ge.ListDataset.Tables[0].AsEnumerable().Sum(row => row.Field<int>("jml_proposal"));
                GRSUM2.FooterRow.Cells[0].Text = "Total";
                GRSUM2.FooterRow.HorizontalAlign = HorizontalAlign.Center;
                GRSUM2.FooterRow.Style.Add("font-weight", "600");

                GRSUM2.FooterRow.Cells[1].Text = total1.ToString("N0");

                decimal total2 = ge.ListDataset.Tables[0].AsEnumerable().Sum(row => row.Field<decimal>("tot_kontribusi"));

                GRSUM2.FooterRow.Cells[3].Text = total2.ToString("N2");


                for (int i = 0; i < ge.ListDataset.Tables[0].Rows.Count; i++)
                {
                    arr_Status.Add(ge.ListDataset.Tables[0].Rows[i][0].ToString());
                    arr_Val_Status.Add(decimal.Parse(ge.ListDataset.Tables[0].Rows[i][4].ToString()).ToString("#"));
                }

                json_status = Newtonsoft.Json.JsonConvert.SerializeObject(arr_Status);
                json_per_status = Newtonsoft.Json.JsonConvert.SerializeObject(arr_Val_Status);

            }
            else
            {
                GRSUM2.DataSource = ge.ListDataset.Tables[0];
                GRSUM2.DataBind();
            }

            GRSUM2.UseAccessibleHeader = true;
            GRSUM2.HeaderRow.TableSection = TableRowSection.TableHeader;
        }

        private void ShowReportPerCategory(string startdate, string enddate)
        {
            string where = "";

            if (ddlagent.SelectedValue != "")
            {
                where += " AND x.created_by = '" + ddlagent.SelectedValue + "'";
            }

            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[4];
            Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "RPTPERCATEGORY", typeof(String));
            Params[1] = gb.CreateSPParameter("@Startdate", ParameterDirection.Input, SqlDbType.Date, 20, startdate, typeof(string));
            Params[2] = gb.CreateSPParameter("@Enddate", ParameterDirection.Input, SqlDbType.Date, 20, enddate, typeof(string));
            Params[3] = gb.CreateSPParameter("@Filter", ParameterDirection.Input, SqlDbType.VarChar, 100, where, typeof(string));

            ge.ListDataset = gb.GetDataJustOutPut("sp_Summary_Report", Params, "constrmf");

            if (ge.ListDataset.Tables[0].Rows.Count > 0)
            {
                GRSUM3.DataSource = ge.ListDataset.Tables[0];
                GRSUM3.DataBind();


                // Calculate Sum and display in Footer Row
                int total1 = ge.ListDataset.Tables[0].AsEnumerable().Sum(row => row.Field<int>("jml_proposal"));
                GRSUM3.FooterRow.Cells[0].Text = "Total";
                GRSUM3.FooterRow.HorizontalAlign = HorizontalAlign.Center;
                GRSUM3.FooterRow.Style.Add("font-weight", "600");

                GRSUM3.FooterRow.Cells[1].Text = total1.ToString("N0");

                decimal total2 = ge.ListDataset.Tables[0].AsEnumerable().Sum(row => row.Field<decimal>("tot_kontribusi"));

                GRSUM3.FooterRow.Cells[2].Text = total2.ToString("N2");

                for (int i = 0; i < ge.ListDataset.Tables[0].Rows.Count; i++)
                {
                    arr_Category.Add(ge.ListDataset.Tables[0].Rows[i][0].ToString());
                    arr_Val_Category.Add(decimal.Parse(ge.ListDataset.Tables[0].Rows[i][2].ToString()).ToString("#"));
                }

                json_category = Newtonsoft.Json.JsonConvert.SerializeObject(arr_Category);
                json_per_category = Newtonsoft.Json.JsonConvert.SerializeObject(arr_Val_Category);

            } else
            {
                GRSUM3.DataSource = ge.ListDataset.Tables[0];
                GRSUM3.DataBind();
            }

            GRSUM3.UseAccessibleHeader = true;
            GRSUM3.HeaderRow.TableSection = TableRowSection.TableHeader;
        }

        private void ShowReportPerCase(string startdate, string enddate)
        {
            string where = "";

            if (ddlagent.SelectedValue != "")
            {
                where += " AND x.created_by = '" + ddlagent.SelectedValue + "'";
            }

            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[4];
            Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "RPTPERPREMI", typeof(String));
            Params[1] = gb.CreateSPParameter("@Startdate", ParameterDirection.Input, SqlDbType.Date, 20, startdate, typeof(string));
            Params[2] = gb.CreateSPParameter("@Enddate", ParameterDirection.Input, SqlDbType.Date, 20, enddate, typeof(string));
            Params[3] = gb.CreateSPParameter("@Filter", ParameterDirection.Input, SqlDbType.VarChar, 100, where, typeof(string));

            ge.ListDataset = gb.GetDataJustOutPut("sp_Summary_Report", Params, "constrmf");

            if (ge.ListDataset.Tables[0].Rows.Count > 0)
            {
                GRSUM4.DataSource = ge.ListDataset.Tables[0];
                GRSUM4.DataBind();


                // Calculate Sum and display in Footer Row
                int total3 = ge.ListDataset.Tables[0].AsEnumerable().Sum(row => row.Field<int>("tot_proposal"));
                GRSUM4.FooterRow.Cells[0].Text = "Total";
                GRSUM4.FooterRow.HorizontalAlign = HorizontalAlign.Center;
                GRSUM4.FooterRow.Style.Add("font-weight", "600");

                GRSUM4.FooterRow.Cells[1].Text = total3.ToString("N0");

                decimal total4 = ge.ListDataset.Tables[0].AsEnumerable().Sum(row => row.Field<decimal>("premi"));

                GRSUM4.FooterRow.Cells[2].Text = total4.ToString("N2");

            } else
            {
                GRSUM4.DataSource = ge.ListDataset.Tables[0];
                GRSUM4.DataBind();
            }

            GRSUM4.UseAccessibleHeader = true;
            GRSUM4.HeaderRow.TableSection = TableRowSection.TableHeader;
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

                DefaultClass.Global.SqlHelper[] var = new DefaultClass.Global.SqlHelper[1];
                var[0] = gb.CreateSPParameter("@WhereCond", ParameterDirection.Input, SqlDbType.VarChar, 100, " AND usr.usergroup <> 1", typeof(string));

                ge.ListDataset = gb.GetDataJustOutPut("sp_List_Users", var, "constrmf");
                ge.ListDataset.Tables[0].DefaultView.Sort = "name asc";

                ddlagent.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
                ddlagent.DataTextField = "name";
                ddlagent.DataValueField = "username";
                ddlagent.DataBind();
                ddlagent.Items.Insert(0, new ListItem("All Agent", ""));
            }

            string startdate = txtperiod1.Text;
            string enddate = txtperiod2.Text;

            ShowReportPerChannel(startdate, enddate);
            ShowReportPerStatus(startdate, enddate);
            ShowReportPerCategory(startdate,enddate);
            ShowReportPerCase(startdate, enddate);
        }

        protected void GRSUM2_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                e.Row.Cells.RemoveAt(1);
                e.Row.Cells[0].ColumnSpan = 1;
            }
        }

        protected void GRSUM1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            
        }

        protected void GRSUM3_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }
    }
}
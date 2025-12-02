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
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Services;

namespace TACT.WEB
{
    public partial class Site : System.Web.UI.MasterPage
    {
        Global gb = new Global();
        GlobalEntities ge = new GlobalEntities();
        StringBuilder sb = new StringBuilder();

        public string SessUserID
        {
            get { return Session["SessUserID"] == null ? "0" : Session["SessUserID"].ToString(); }
            set { ViewState["SessUserID"] = value; }
        }

        public string SessLoginID
        {
            get { return Session["SessLoginID"] == null ? "" : Session["SessLoginID"].ToString(); }
            set { ViewState["SessLoginID"] = value; }
        }

        public string Sessemail
        {
            set { ViewState["Sessemail"] = value; }
            get { return Session["Sessemail"] == null ? "" : Session["Sessemail"].ToString(); }

        }

        public string SessIsLogin
        {
            set { ViewState["SessIsLogin"] = value; }
            get { return Session["SessIsLogin"] == null ? "" : Session["SessIsLogin"].ToString(); }

        }
        public string SessName
        {
            set { ViewState["SessName"] = value; }
            get { return Session["SessName"] == null ? "" : Session["SessName"].ToString(); }

        }
        public string SessGroup
        {
            set { ViewState["SessGroup"] = value; }
            get { return Session["SessGroup"] == null ? "" : Session["SessGroup"].ToString(); }

        }

        public string SessProfilpic
        {
            set { ViewState["SessProfilpic"] = value; }
            get { return Session["SessProfilpic"] == null ? "" : Session["SessProfilpic"].ToString(); }

        }

        private string get_day_name(int urut)
        {
            SortedList nama_hari = new SortedList();

            nama_hari.Add("0", "Minggu");
            nama_hari.Add("1", "Senin");
            nama_hari.Add("2", "Selasa");
            nama_hari.Add("3", "Rabu");
            nama_hari.Add("4", "Kamis");
            nama_hari.Add("5", "Jumat");
            nama_hari.Add("6", "Sabtu");
            nama_hari.Add("7", "Minggu");

            return nama_hari[urut.ToString()].ToString();
        }

        private void GetMyOrganization()
        {
            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[1];
            // Params[0] = gb.CreateSPParameter("@menuID", ParameterDirection.Input, SqlDbType.Int, 0, ddlMenuMaster.SelectedValue == "" ? "0" : ddlMenuMaster.SelectedValue, typeof(String));
            Params[0] = gb.CreateSPParameter("@Userid", ParameterDirection.Input, SqlDbType.Int, 2, int.Parse(SessUserID), typeof(int));
            
            ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Get_My_Organization", Params, "constrmf");

            if (ge.ListDataset.Tables[0].Rows.Count > 0)
            {
                organizationwarning.InnerHtml = "Your superior is " + ge.ListDataset.Tables[0].Rows[0][3];
                organizationwarning.Attributes.Add("Style", "color: blue");         
            }
            else
            {
                organizationwarning.InnerHtml = "You don't have a superior";
                organizationwarning.Style.Add("color", "red");
            }

        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (SessIsLogin == "no" || SessLoginID == "")
            {
                Response.Redirect("login.aspx?ReturnUrl=%2f");
                return;
            }

            if (!IsPostBack)
            {
               
                int no_hari = (int)DateTime.Today.DayOfWeek;

                hari.InnerHtml = get_day_name(no_hari);

               
                PopulateTreeview();

                GetMyOrganization();
            }
           
        }


        protected void link1_Click(object sender, EventArgs e)
        {
            System.Threading.Thread.Sleep(8000);

        }

        private void PopulateTreeview()
        {
            DataSet ds = new DataSet();


            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[2];
            // Params[0] = gb.CreateSPParameter("@menuID", ParameterDirection.Input, SqlDbType.Int, 0, ddlMenuMaster.SelectedValue == "" ? "0" : ddlMenuMaster.SelectedValue, typeof(String));
            Params[0] = gb.CreateSPParameter("@UserName", ParameterDirection.Input, SqlDbType.VarChar, 30, SessLoginID, typeof(String));
            Params[1] = gb.CreateSPParameter("@Groupname", ParameterDirection.Input, SqlDbType.VarChar, 30, SessGroup, typeof(String));

            ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Access_menu", Params, "constrmf");

            ds = ge.ListDataset;

            ds.Relations.Add("children", ds.Tables[0].Columns["menuid"], ds.Tables[0].Columns["parentid"], false);

            //try
            //{
                var parentID = 0; // ds.Tables[0].Columns["parentId"].ToString();
                
                DataRow[] Rows = ds.Tables[0].Select("parentId = " + parentID + ""); // Get all parents nodes

                for (int i = 0; i < Rows.Length; i++)
                {

                  
                    if (Rows.Length == 0)
                    {
                        sb.Append("</li>");
                        return;
                    }

                    TreeNode root = new TreeNode(Rows[i]["MenuName"].ToString(), Rows[i]["menuid"].ToString());

                    string urlnya = Rows[i]["URL"].ToString().Replace("~/", "") != "" ? Rows[i]["URL"].ToString().Replace("~/", "") : "";
                    string submenuid = "x"+Rows[i]["menuid"].ToString();

                    if (urlnya == "")
                    {
                        sb.Append("<li> <a href = \"#"+submenuid+"\" data-toggle=\"collapse\" aria-expanded=\"true\" class=\"dropdown-toggle\"><i class=\"p-2 "+ Rows[i]["icon"].ToString()+"\"></i>" + Rows[i]["MenuName"].ToString() + "</a>");

                    }
                    else
                    {
                        sb.Append("<li><a href = \"" + urlnya + "\" onclick = \"return go(this);\" ><label>" + Rows[i]["MenuName"].ToString() + "</label></a>");

                    }


                    CreateNode(root, ds.Tables[0], submenuid);

                    // sb.Append("</li>");

                }



                litMenu.Text = sb.ToString();
            //}
            //catch (Exception ex)
            //{
            //    throw new Exception("Unable to populate treeview" + ex.Message);
            //}

        }
        public void CreateNode(TreeNode node, DataTable Dt, string submenuid)
        {
            DataRow[] Rows = Dt.Select("parentId =" + node.Value);

            if (Rows.Length == 0)
            {
                sb.Append("</li>");
                return;
            }

            sb.Append("<ul class=\"collapse list-unstyled\" id=\""+submenuid+"\">");

            for (int i = 0; i < Rows.Length; i++)
            {
                TreeNode Childnode = new TreeNode(Rows[i]["MenuName"].ToString(), Rows[i]["menuid"].ToString());
                node.ChildNodes.Add(Childnode);


                string urlnya = Rows[i]["URL"].ToString().Replace("~/", "") != "" ? Rows[i]["URL"].ToString().Replace("~/", "") : "";

                if (urlnya == "")
                {
                    sb.Append("<li><a class=\"nav-link\" href = \"#\">" + Rows[i]["MenuName"].ToString() + "</a></li>");
                }
                else
                {
                    sb.Append("<li><a class=\"nav-link\" href = \"" + urlnya + "\" onclick = \"return go(this);\"><label>" + Rows[i]["MenuName"].ToString() + "</label></a>");

                }

                CreateNode(Childnode, Dt, submenuid);


            }

            sb.Append("</ul>");

        }

    }
}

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

namespace TACT.WEB
{
	public partial class Groups : System.Web.UI.Page
	{
        private string SessLoginID
        {
            get { return Session["SessLoginID"].ToString(); }
            set { ViewState["SessLoginID"] = value; }
        }

        Global gb = new Global();
        GlobalEntities ge = new GlobalEntities();
        protected void Page_Load(object sender, EventArgs e)
		{
            //try
            //{
                if (!IsPostBack)
                {
                    tvTables.Attributes.Add("onclick", "OnTreeClick(event)");

                    PopulateTreeview("", 0);

                    BindGridEntity();
                }
            //}
            //catch (System.Exception X)
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('" + X.Message.ToString() + "');", true);

            //    gb.SaveErroLog(X.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));

            //}
        }

        public void BindGridEntity()
        {

            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[2];
            Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "SELECTALL", typeof(String));
            Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 5000, ParameterDirection.Output, typeof(String));

            ge.ListDataset = gb.GetDataJustOutPut("sp_Groups", Params, "constrmf");

            GRGroup.DataSource = ge.ListDataset.Tables[0];
            GRGroup.DataBind();


            GRGroup.UseAccessibleHeader = true;
            GRGroup.HeaderRow.TableSection = TableRowSection.TableHeader;

        }

        private void PopulateTreeview(string wherecond, int Groupid)
        {
            try
            {

                DataSet ds = new DataSet();
                tvTables.Nodes.Clear();

                DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[3];

                Params[0] = gb.CreateSPParameter("@GroupId", ParameterDirection.Input, SqlDbType.Int, 8, Groupid, typeof(Int32));
                Params[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "SELECT", typeof(String));
                Params[2] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(String));

                ge.ListDataset = gb.GetDataJustOutPut("SP_Map_user_access", Params, "constrmf");

                ds = ge.ListDataset;


                // ds.Relations.Add("children", ds.Tables[0].Columns["MenuID"], ds.Tables[0].Columns["ROWNUMBER"], false);
                ds.Relations.Add("children", ds.Tables[0].Columns["parentID"], ds.Tables[0].Columns["MenuID"], false);

                DataRow[] Rows = ds.Tables[0].Select("ParentId = 0"); // Get all parents nodes
                for (int i = 0; i < Rows.Length; i++)
                {
                    TreeNode root = new TreeNode("<span class='p-1'>" + Rows[i]["MenuName"].ToString() + "</span>", Rows[i]["MenuID"].ToString());
                    if (Rows[i]["ischeckbox"].ToString() == "1")
                    {
                        root.Checked = true;
                    }
                    else
                    {
                        root.Checked = false;
                    }

                    root.ShowCheckBox = true;
                    root.SelectAction = TreeNodeSelectAction.None;



                    CreateNode(root, ds.Tables[0]);
                    tvTables.Nodes.Add(root);

                }
                tvTables.ExpandAll();
            }
            catch (Exception X)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('" + X.Message.ToString() + "');", true);
                gb.SaveErroLog(X.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
            }

        }
        public void CreateNode(TreeNode node, DataTable Dt)
        {
            DataRow[] Rows = Dt.Select("ParentId =" + node.Value);
            if (Rows.Length == 0) { return; }
            for (int i = 0; i < Rows.Length; i++)
            {
                TreeNode Childnode = new TreeNode("<span class='p-1'>" + Rows[i]["MenuName"].ToString() + "</span>", Rows[i]["MenuID"].ToString());
                if (Rows[i]["ischeckbox"].ToString() == "1")
                {
                    Childnode.Checked = true;
                }
                else
                {
                    Childnode.Checked = false;
                }

                Childnode.ShowCheckBox = true;
                Childnode.SelectAction = TreeNodeSelectAction.None;

                node.ChildNodes.Add(Childnode);
                CreateNode(Childnode, Dt);
            }
        }

        protected void LnkAdd_Click(object sender, EventArgs e)
        {
            PopulateTreeview("", 0);

            pnlEdit.Visible = true;
            pnlFront.Visible = false;
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect(Request.Url.AbsoluteUri);
        }

        protected void btnSimpan_Click(object sender, EventArgs e)
        {
            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[3];
            Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "INSERT", typeof(string));
            Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
            Params[2] = gb.CreateSPParameter("@Groupname", ParameterDirection.Input, SqlDbType.VarChar, 30, txtgroupname.Text.ToUpper(), typeof(string));
            
            ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Groups", Params, "constrmf");

            if (ge.ListDataset.Tables[0].Rows[0][0].ToString().Contains("Success"))
            {
                Response.Redirect(Request.Url.AbsoluteUri);
            }
            else
            {

                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:WarningAlert('" + ge.ListDataset.Tables[0].Rows[0][0].ToString() + "');", true);
                gb.SaveErroLog(ge.ListDataset.Tables[0].Rows[0][0].ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
            }
        }

        protected void GRGroup_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            switch (e.CommandName)
            {
                case "GROUPSET":
                    txtGN.Text = ((Label)GRGroup.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblGroupName")).Text;
                    hdnID.Value = ((Label)GRGroup.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblgroupid")).Text;
                    // chkIsActive.Checked = ((CheckBox)GRGroup.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("chklist")).Checked;

                    // PopulateTreeview("where gmp.IdGroup = " + ((Label)GRGroup.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblIdGroup")).Text + "");
                    PopulateTreeview("where 1=1", int.Parse(hdnID.Value));


                    pnlFront.Visible = false;
                    pnlGroup.Visible = true;
                    tvTables.Enabled = true;
                    tvTables.Visible = true;
                    break;
                case "SETDEL":
                    string Groupid = ((Label)GRGroup.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblgroupid")).Text;

                    DefaultClass.Global.SqlHelper[] var = new DefaultClass.Global.SqlHelper[3];

                    var[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 10, "DELETE", typeof(string));
                    var[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                    var[2] = gb.CreateSPParameter("@Groupid", ParameterDirection.Input, SqlDbType.Int, 4, int.Parse(Groupid), typeof(int));

                    ge.ListDataset = gb.GetDataJustOutPut("sp_Groups", var, "constrmf");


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

        protected void btnSimpan2_Click(object sender, EventArgs e)
        {
            try
            {

                DataTable dtdetail = new DataTable("Groupdetail");

                dtdetail.Columns.Add(new DataColumn("MenuID", typeof(Int32)));
                dtdetail.Columns.Add(new DataColumn("GroupID", typeof(Int32)));

                int i = 0;

                if (tvTables.CheckedNodes.Count > 0)
                {
                    foreach (TreeNode node in tvTables.CheckedNodes)
                    {

                        DataRow drdetail = dtdetail.NewRow();


                        drdetail["MenuID"] = node.Value;
                        drdetail["GroupID"] = hdnID.Value;

                        dtdetail.Rows.Add(drdetail);
                        i++;
                    }
                }

                DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[4];

                Params[0] = gb.CreateSPParameter("@GroupID", ParameterDirection.Input, SqlDbType.Int, 8, hdnID.Value, typeof(Int32));
                Params[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "INSERT", typeof(string));
                Params[2] = gb.CreateSPParameter("@User_security", ParameterDirection.Input, SqlDbType.Structured, 0, dtdetail, typeof(string));
                Params[3] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));

                ge.ListDataset = gb.GetDataJustOutPut("sp_Map_User_Access", Params, "constrmf");

                if (ge.ListDataset.Tables[0].Rows[0][0].ToString().Contains("Success"))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('Saving successfull');", true);
                }
                else
                {

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:WarningAlert('" + ge.ListDataset.Tables[0].Rows[0][0].ToString() + "');", true);
                    gb.SaveErroLog(ge.ListDataset.Tables[0].Rows[0][0].ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
                }

            }
            catch (Exception X)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('" + X.Message.ToString() + "');", true);
                gb.SaveErroLog(X.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
            }
        }
    }
}
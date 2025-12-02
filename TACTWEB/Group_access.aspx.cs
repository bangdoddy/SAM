using DefaultClass;
using EntitiesClass;
using Org.BouncyCastle.Tls.Crypto;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace TACT
{
    public partial class Group_access : System.Web.UI.Page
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

                    PopulateTreeview("",0);

                    BindGridEntity();
                }


                GRGroup.UseAccessibleHeader = true;

                GRGroup.HeaderRow.TableSection = TableRowSection.TableHeader;
            //}
            //catch (System.Exception X)
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('" + X.Message.ToString() + "');", true);
            //    gb.SaveErroLog(X.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));

            //}
        }

        public void BindGridEntity()
        {
            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[0];

            ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_get_User_group", Params, "constrmf");

            GRGroup.DataSource = ge.ListDataset.Tables[0];
            GRGroup.DataBind();

        }

        #region "Treeview Menu Andi 05-12-2013"
        private void PopulateTreeview(string wherecond, int Groupid)
        {
            //try
            //{
                
                DataSet ds = new DataSet();
                tvTables.Nodes.Clear();

                DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[3];

                Params[0] = gb.CreateSPParameter("@GroupId", ParameterDirection.Input, SqlDbType.Int, 8, Groupid, typeof(Int32));
                Params[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "SELECT", typeof(String));
                Params[2] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(String));
  
                ge.ListDataset = gb.GetDataJustOutPut("SP_Map_user_access", Params, "constrmf");

                ds = ge.ListDataset;


               ds.Relations.Add("children", ds.Tables[0].Columns["MenuID"], ds.Tables[0].Columns["ROWNUMBER"],false);


                DataRow[] Rows = ds.Tables[0].Select("ParentId = 0"); // Get all parents nodes
                for (int i = 0; i < Rows.Length; i++)
                {
                    TreeNode root = new TreeNode("<span class='p-1'>"+Rows[i]["MenuName"].ToString()+"</span>", Rows[i]["MenuID"].ToString());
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
            //}

            //catch (Exception X)
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('" + X.Message.ToString() + "');", true);
            //}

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
        #endregion

        protected void GRGroup_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            switch (e.CommandName)
            {
                case "SET":

                    txtGN.Text = ((Label)GRGroup.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblGroupName")).Text;
                    hdnID.Value = ((Label)GRGroup.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblIdGroup")).Text;
                    // chkIsActive.Checked = ((CheckBox)GRGroup.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("chklist")).Checked;

                    // PopulateTreeview("where gmp.IdGroup = " + ((Label)GRGroup.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblIdGroup")).Text + "");
                    PopulateTreeview("where 1=1", int.Parse(hdnID.Value));


                    pnlFront.Visible = false;
                    pnlGroup.Visible = true;
                    tvTables.Enabled = true;
                    tvTables.Visible = true;

                    break;

                case "DEL":

                    //oGE.MenuID = ((Label)GRGroup.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblIdGroup")).Text;
                    //oGE.SPName = "DBEIS_spDeleteGroupMenu";
                    //oGE = CM.CompSpMenuID(oGE);

                    //BindGridEntity();
                    //txtgroup.Text = "";
                    //hdnID.Value = "";
                    //txtSearch.Text = "";
                    //btnSave.Text = "Add Group";
                    //PopulateTreeview("");
                    //tvTables.Enabled = false;
                    break;

                    //case "GM":
                    //    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "newWindow", "window.open('GroupMember.aspx?ID=" + ((Label)GRGroup.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblIdGroup")).Text + "&nama=" + ((Label)GRGroup.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblGroupName")).Text + "','_blank','status=1,toolbar=0,menubar=0,location=0,scrollbars=1,resizable=1,width=700,height=500');", true);
                    //    break;
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect(Request.Url.AbsoluteUri);
        }

        protected void btnSimpan_Click(object sender, EventArgs e)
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

        protected void LnkAdd_Click(object sender, EventArgs e)
        {
            pnlFront.Visible = false;
            pnlGroup.Visible = true;
            chkIsActive.Checked = true;
        }

        protected string btnreload()
        {
            return Page.ClientScript.GetPostBackEventReference(btnCancel, string.Empty, true);
        }
    }
}
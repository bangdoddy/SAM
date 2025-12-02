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
using Microsoft.Ajax.Utilities;

namespace TACT
{
    public partial class Users : System.Web.UI.Page
    {
        private string SessLoginID
        {
            get { return Session["SessLoginID"].ToString(); }
            set { ViewState["SessLoginID"] = value; }
        }

        private Boolean SessIsSuperAdmin
        {
            get { return Boolean.Parse(Session["SessIsSuperAdmin"].ToString()); }
            set { ViewState["SessIsSuperAdmin"] = value; }
        }
        private string SessKdpersh
        {
            get { return Session["SessKdpersh"].ToString(); }
            set { ViewState["SessKdpersh"] = value; }
        }
        private string SessBranchID
        {
            get { return Session["SessBranchID"].ToString(); }
            set { ViewState["SessBranchID"] = value; }
        }

        Global gb = new Global();
        GlobalEntities ge = new GlobalEntities();

        public void BindGridEntity()
        {


            string sign = txtSearch.Text.Trim().Contains("%") ? " like " : " = ";

            var WhereCond = string.Format(" {0} ", txtSearch.Text.Trim() != "" ? ddlSearch.SelectedValue + sign + "'" + txtSearch.Text + "'" : "");

            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[1];
            Params[0] = gb.CreateSPParameter("@wherecond", ParameterDirection.Input, SqlDbType.VarChar, 0, WhereCond, typeof(String));

            ge.ListDataset = gb.GetDataJustOutPut("sp_List_Users", Params, "constrmf");

            GRUser.DataSource = ge.ListDataset.Tables[0];
            GRUser.DataBind();


            GRUser.UseAccessibleHeader = true;
            GRUser.HeaderRow.TableSection = TableRowSection.TableHeader;

        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {

                    DefaultClass.Global.SqlHelper[] var = new DefaultClass.Global.SqlHelper[0];

                    ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Get_User_Group", var, "constrmf");
                    ge.ListDataset.Tables[0].DefaultView.Sort = "Value asc";
                    gb.FillDDL(ge.ListDataset.Tables[0].DefaultView.ToTable(), ddlrole, "Choose Role", "0");

                    DefaultClass.Global.SqlHelper[] var1 = new DefaultClass.Global.SqlHelper[1];
                    var1[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "SELECT", typeof(string));

                    ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Get_Extention", var1, "constrmf");
                    ge.ListDataset.Tables[0].DefaultView.Sort = "Value asc";
                    gb.FillDDL(ge.ListDataset.Tables[0].DefaultView.ToTable(), ddlextension, "Choose Extention", "000");

                    BindGridEntity();
                }
            }
            catch (System.Exception X)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:WarningAlert('" + X.Message.ToString().Replace("'", "") + "');", true);

                gb.SaveErroLog(X.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));

            }
        }


        protected void LnkAdd_Click(object sender, EventArgs e)
        {
            pnlFront.Visible = false;
            pnlUserEdit.Visible = true;

            BindGridEntityGroup();
        }

        protected void GRUser_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            switch (e.CommandName)
            {

                case "GRUPEDT":
                    isedit.Value = "yes";

                    txtUsername.Text = ((Label)GRUser.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblempid")).Text;
                    txtName.Text = ((Label)GRUser.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblempname")).Text;
                    ddlrole.SelectedValue = ((Label)GRUser.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblrole")).Text; ;
                    hdnUserid.Value = ((Label)GRUser.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lbluserid")).Text;
                    
                    BindGridEntityGroup();

                    //ListItem lstItem = ddlrole.Items.FindByValue(((Label)GRUser.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblrole")).Text);
                    //if (lstItem != null)
                    //{
                    //    ddlrole.SelectedValue = lstItem.Value;
                    //}

                    txtMail.Text = ((Label)GRUser.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblEmail")).Text;

                    txtPass1.Attributes.Add("value", gb.Decrypt(((HiddenField)GRUser.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdnPassword")).Value.Trim()));
                    txtpassc.Attributes.Add("value", gb.Decrypt(((HiddenField)GRUser.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdnPassword")).Value.Trim()));

                    ddlextension.SelectedValue = String.IsNullOrEmpty(((Label)GRUser.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblextention")).Text) ? "0" : ((Label)GRUser.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblextention")).Text;
                    chkIsActive.Checked = ((CheckBox)GRUser.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("chkIsActive")).Checked;
                    chkIsAdmin.Checked = ((CheckBox)GRUser.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("chkIsAdmin")).Checked;
                    pnlFront.Visible = false;
                    pnlUserEdit.Visible = true;

                    break;
                case "GRUPSET":

                    //lblEMPID.Text = ((Label)GRUser.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblempid")).Text;
                    //lblEMPNAME.Text = ((Label)GRUser.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblempname")).Text;
                    //hdnUserid.Value = ((Label)GRUser.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lbluserid")).Text;

                    BindGridEntityGroup();

                    GRUser.UseAccessibleHeader = true;
                    GRUser.HeaderRow.TableSection = TableRowSection.TableHeader;

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:jv_openModal_root();", true);
                    break;
                case "SETDEL":
                    string Userid = ((Label)GRUser.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblempid")).Text;

                    DefaultClass.Global.SqlHelper[] var = new DefaultClass.Global.SqlHelper[3];

                    var[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 10, "DELETE", typeof(string));
                    var[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                    var[2] = gb.CreateSPParameter("@Username", ParameterDirection.Input, SqlDbType.VarChar, 30, Userid, typeof(string));

                    ge.ListDataset = gb.GetDataJustOutPut("sp_Process_Users", var, "constrmf");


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

        protected void lnkCari_Click(object sender, EventArgs e)
        {

            BindGridEntity();

        }

        public void BindGridEntityGroup()
        {
            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[3];
            Params[0] = gb.CreateSPParameter("@Username", ParameterDirection.Input, SqlDbType.VarChar, 50, txtUsername.Text, typeof(String));
            Params[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "SELECT", typeof(String));
            Params[2] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(String));

            ge.ListDataset = gb.GetDataJustOutPut("sp_Map_User_Group", Params, "constrmf");

            // if (ge.ListDataset.Tables[0].Rows[0][0].ToString().Contains("Success"))
            if (ge.ListDataset.Tables[0].Rows.Count > 0)
            {
                //DGGroup.DataSource = ge.ListDataset.Tables[0];
                //DGGroup.DataBind();

                //DGGroup.UseAccessibleHeader = true;
                //DGGroup.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {

                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:WarningAlert('" + ge.ListDataset.Tables[0].Rows[0][0].ToString() + "');", true);
                gb.SaveErroLog(ge.ListDataset.Tables[0].Rows[0][0].ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
            }
        }

        protected void GRUser_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            //if (e.Row.RowType == DataControlRowType.DataRow)
            //{

            //    if (((HiddenField)e.Row.FindControl("hdnIslocal")).Value == "0")
            //    {
            //        ((LinkButton)e.Row.FindControl("lnkEditUser")).Visible = false;
            //    }
            //    if (((HiddenField)e.Row.FindControl("hdnIsSuperAdmin")).Value == "1")
            //    {
            //        ((LinkButton)e.Row.FindControl("lnkGR")).Visible = false;
            //    }

            //}
        }

        protected void btnSimpan_Click(object sender, EventArgs e)
        {
            try
            {
                if (gb.Encrypt(txtPass1.Text.Trim()) != gb.Encrypt(txtpassc.Text.Trim()))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:WarningAlert('Password Tidak Sama');", true);
                    return;
                }

                // check avalaible extention
                if (ddlextension.SelectedValue != "000")
                {
                    DefaultClass.Global.SqlHelper[] var1 = new DefaultClass.Global.SqlHelper[2];
                    var1[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "AVAILEXTENTION", typeof(string));
                    var1[1] = gb.CreateSPParameter("@Ext", ParameterDirection.Input, SqlDbType.VarChar, 5, ddlextension.SelectedValue.Trim(), typeof(string));

                    ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Get_Extention", var1, "constrmf");

                    if (ge.ListDataset.Tables[0].Rows.Count > 0)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:WarningAlert('Extention has been used. Choose another extention');", true);
                        return;
                    }
                }

                string currstate;

                if (isedit.Value == "no")
                {
                    currstate = "INSERT";
                }
                else
                {
                    currstate = "UPDATE";
                }

                DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[10];
                Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, currstate, typeof(string));
                Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                Params[2] = gb.CreateSPParameter("@Username", ParameterDirection.Input, SqlDbType.VarChar, 50, txtUsername.Text.ToUpper(), typeof(string));
                Params[3] = gb.CreateSPParameter("@Newpassword", ParameterDirection.Input, SqlDbType.VarChar, 50, gb.Encrypt(txtPass1.Text), typeof(string));
                Params[4] = gb.CreateSPParameter("@Fullname", ParameterDirection.Input, SqlDbType.VarChar, 30, txtName.Text.ToUpper(), typeof(string));
                Params[5] = gb.CreateSPParameter("@Email", ParameterDirection.Input, SqlDbType.VarChar, 100, txtMail.Text, typeof(string));
                Params[6] = gb.CreateSPParameter("@isadmin", ParameterDirection.Input, SqlDbType.Bit, 0, false, typeof(Boolean));
                Params[7] = gb.CreateSPParameter("@isaktif", ParameterDirection.Input, SqlDbType.Bit, 0, chkIsActive.Checked, typeof(Boolean));
                Params[8] = gb.CreateSPParameter("@Extention", ParameterDirection.Input, SqlDbType.VarChar, 5, ddlextension.SelectedValue, typeof(string));
                Params[9] = gb.CreateSPParameter("@LastID", ParameterDirection.Output, SqlDbType.Int, 4, ParameterDirection.Output, typeof(int));
                // Params[9] = gb.CreateSPParameter("@createddate", ParameterDirection.Input, SqlDbType.Date, 1, string.Format("{0:yyyy-MM-dd}", DateTime.Now.ToString()), typeof(string));

                ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Process_Users", Params, "constrmf");

                if (ge.ListDataset.Tables[0].Rows[0][0].ToString().Contains("Success"))
                {
                    if (currstate == "INSERT")
                    {
                       hdnUserid.Value = ge.ListDataset.Tables[0].Rows[0][1].ToString();

                        // ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:WarningAlert('" + ge.ListDataset.Tables[0].Rows[0][1].ToString() + "');", true);
                        // return;
                    } 

                    lnkSaveGR_Click(new object(), new EventArgs());

                    Response.Redirect(Request.Url.AbsoluteUri);
                }   
            }
            catch (Exception X)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:WarningAlert('" + X.Message.ToString().Replace(",","") + "');", true);
                gb.SaveErroLog(X.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect(Request.Url.AbsoluteUri);
        }

        protected string btnreload()
        {
            return Page.ClientScript.GetPostBackEventReference(btnCancel, string.Empty, true);
        }

        protected void lnkSaveGR_Click(object sender, EventArgs e)
        {
            try
            {
                String state = "";

                if (isedit.Value == "no")
                {
                    state = "INSERT";
                } else
                {
                    state = "UPDATE";
                }
                    //    DataTable dtdetail = new DataTable("usergroupmenu");

                    //    dtdetail.Columns.Clear();
                    //    dtdetail.Columns.Add(new DataColumn("userid", typeof(Int32)));
                    //    dtdetail.Columns.Add(new DataColumn("username", typeof(string)));
                    //    dtdetail.Columns.Add(new DataColumn("usergroup", typeof(Int32)));


                    //    for (int i = 0; i < DGGroup.Rows.Count; i++)
                    //    {
                    //        if (((CheckBox)DGGroup.Rows[i].FindControl("chklist")).Checked)
                    //        {

                    //            DataRow drdetail = dtdetail.NewRow();

                    //            drdetail["usergroup"] = Int32.Parse(((Label)DGGroup.Rows[i].FindControl("lblIdGroup")).Text);
                    //            drdetail["userid"] = Int32.Parse(hdnUserid.Value);
                    //            drdetail["username"] = txtUsername.Text;

                    //            dtdetail.Rows.Add(drdetail);

                    //        }
                    //    }

                DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[5];
                Params[0] = gb.CreateSPParameter("@userID", ParameterDirection.Input, SqlDbType.Int, 4, int.Parse(hdnUserid.Value), typeof(int));
                Params[1] = gb.CreateSPParameter("@username", ParameterDirection.Input, SqlDbType.VarChar, 30, txtUsername.Text, typeof(string));
                Params[2] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, state, typeof(string));
                Params[3] = gb.CreateSPParameter("@Groupid", ParameterDirection.Input, SqlDbType.Int, 4, int.Parse(ddlrole.SelectedValue), typeof(int));
                Params[4] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));

                ge.ListDataset = gb.GetDataJustOutPut("sp_Map_User_Group", Params, "constrmf");

                //if (ge.ListDataset.Tables[0].Rows[0][0].ToString().Contains("Success"))
                //{
                //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('Saving successfull');", true);
                //}
            }
            catch (System.Exception X)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:WarningAlert('" + X.Message.ToString().Replace("'", "") + "');", true);
                gb.SaveErroLog(X.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
                gb.RollBackTran();
            }
        }

        protected void lnkRefreshModal_Click(object sender, EventArgs e)
        {

            BindGridEntity();
            BindGridEntityGroup();
            
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:jv_openModal_root();", true);

        }

        protected string btnremodal()
        {
            return Page.ClientScript.GetPostBackEventReference(lnkRefreshModal, string.Empty, true);
        }
    }
}
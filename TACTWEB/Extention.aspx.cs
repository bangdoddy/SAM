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

namespace TACT
{
    public partial class Extention : System.Web.UI.Page
    {
        private string SessLoginID
        {
            get { return Session["SessLoginID"] == null ? "" : Session["SessLoginID"].ToString(); }
            set { ViewState["SessLoginID"] = value; }
        }

        Global gb = new Global();
        GlobalEntities ge = new GlobalEntities();
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    BindGridEntity();
                }
            }
            catch (System.Exception X)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('" + X.Message.ToString() + "');", true);

                gb.SaveErroLog(X.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));

            }
        }

        public void BindGridEntity()
        {

            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[2];
            Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "SELECT", typeof(String));
            Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 5000, ParameterDirection.Output, typeof(String));

            ge.ListDataset = gb.GetDataJustOutPut("sp_Extention", Params, "constrmf");

            GRExt.DataSource = ge.ListDataset.Tables[0];
            GRExt.DataBind();


            GRExt.UseAccessibleHeader = true;
            GRExt.HeaderRow.TableSection = TableRowSection.TableHeader;

        }

        protected void LnkAdd_Click(object sender, EventArgs e)
        {
            pnlEdit.Visible = true;
            pnlFront.Visible = false;
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect(Request.Url.AbsoluteUri);
        }

        protected void btnSimpan_Click(object sender, EventArgs e)
        {
            try
            {
                string state = "";

                if (isedit.Value == "no")
                {
                    state = "INSERT";
                }
                else
                {
                    state = "UPDATE";
                }

                DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[5];
                Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, state, typeof(string));
                Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                Params[2] = gb.CreateSPParameter("@Extentionnumber", ParameterDirection.Input, SqlDbType.VarChar, 4, txtextention.Text.ToUpper(), typeof(string));
                Params[3] = gb.CreateSPParameter("@Ipaddress", ParameterDirection.Input, SqlDbType.VarChar, 30, txtip.Text, typeof(string));
                Params[4] = gb.CreateSPParameter("@password", ParameterDirection.Input, SqlDbType.VarChar, 10, txtpassword.Text, typeof(string));

                ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Extention", Params, "constrmf");

                if (ge.ListDataset.Tables[0].Rows[0][0].ToString().Contains("Success"))
                {
                    Response.Redirect(Request.Url.AbsoluteUri);
                }
            }
            catch (Exception X)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:WarningAlert('" + X.Message.ToString().Replace(",","") + "');", true);
                gb.SaveErroLog(X.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
            }
        }

        
        protected void GRExt_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            switch (e.CommandName)
            {
                case "SET":
                    isedit.Value = "yes";

                    txtextention.Text = ((Label)GRExt.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblextentionid")).Text;
                    txtip.Text = ((Label)GRExt.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblip")).Text;
                    txtpassword.Text = ((HiddenField)GRExt.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdnpassword")).Value;
                    txtextention.Enabled = false;

                    pnlFront.Visible = false;
                    pnlEdit.Visible = true;
                    break;
                case "SETDEL":
                    string ext = ((Label)GRExt.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblextentionid")).Text;

                    DefaultClass.Global.SqlHelper[] var = new DefaultClass.Global.SqlHelper[3];

                    var[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 10, "DELETE", typeof(string));
                    var[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                    var[2] = gb.CreateSPParameter("@Extentionnumber", ParameterDirection.Input, SqlDbType.VarChar, 3, ext, typeof(string));

                    ge.ListDataset = gb.GetDataJustOutPut("sp_Extention", var, "constrmf");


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
    }
}
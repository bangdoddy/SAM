using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DefaultClass;
using EntitiesClass;

namespace TACT.WEB
{
	public partial class Leads_status : System.Web.UI.Page
	{
        Global gb = new Global();
        GlobalEntities ge = new GlobalEntities();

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

        public void BindGridEntity()
        {

            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[2];
            Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "SELECT", typeof(String));
            Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 5000, ParameterDirection.Output, typeof(String));
           

            ge.ListDataset = gb.GetDataJustOutPut("sp_Leads_stage", Params, "constrmf");

            GRDT.DataSource = ge.ListDataset.Tables[0];
            GRDT.DataBind();

            GRDT.UseAccessibleHeader = true;
            GRDT.HeaderRow.TableSection = TableRowSection.TableHeader;

        }

        protected void Page_Load(object sender, EventArgs e)
		{
            if (!IsPostBack)
            {
                BindGridEntity();
            }
		}

        protected void GRDT_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            switch (e.CommandName)
            {
                case "SET":

                    isedit.Value = "yes";

                    hdnid.Value = ((HiddenField)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdnstageid")).Value;        
                    txtstagename.Text = ((Label)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblstagename")).Text;
   
                    BindGridEntity();

                 
                    pnlFront.Visible = false;
                    pnlEdit.Visible = true;
                    
                    break;
                case "SETDEL":
                    string stageid = ((HiddenField)GRDT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdnstageid")).Value;

                    DefaultClass.Global.SqlHelper[] var = new DefaultClass.Global.SqlHelper[3];

                    var[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 10, "DELETE", typeof(string));
                    var[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                    var[2] = gb.CreateSPParameter("@StageID", ParameterDirection.Input, SqlDbType.VarChar, 10, stageid, typeof(string));

                    ge.ListDataset = gb.GetDataJustOutPut("sp_Leads_stage", var, "constrmf");


                    if (ge.ListDataset.Tables[0].Rows[0][0].ToString().Contains("Success"))
                    {
                        Response.Redirect(Request.Url.AbsoluteUri);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('" + ge.ListDataset.Tables[0].Rows[0][0].ToString().Replace(",", "") + "');", true);
                        gb.SaveErroLog(ge.ListDataset.Tables[0].Rows[0][0].ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
                    }

                    break;
            }
        }

        protected void LnkAdd_Click(object sender, EventArgs e)
        {
            pnlEdit.Visible = true;
            pnlFront.Visible = false;
        }

        protected void btnSimpan_Click(object sender, EventArgs e)
        {
            try
            {
               
                string currstate;

                if (isedit.Value == "no")
                {
                    currstate = "INSERT";
                }
                else
                {
                    currstate = "UPDATE";
                }

                DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[4];

                Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, currstate, typeof(string));
                Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                Params[2] = gb.CreateSPParameter("@Stagename", ParameterDirection.Input, SqlDbType.VarChar, 30, txtstagename.Text.ToUpper(), typeof(string));         
                Params[3] = gb.CreateSPParameter("@StageID", ParameterDirection.Input, SqlDbType.Int, 4, int.Parse(hdnid.Value), typeof(int));
                

                ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Leads_Stage", Params, "constrmf");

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

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect(Request.Url.AbsoluteUri);
        }
    }
}
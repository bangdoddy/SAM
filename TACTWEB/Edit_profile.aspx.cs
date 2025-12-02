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
using System.Drawing;
using DefaultClass;
using EntitiesClass;
using System.Security.Cryptography;
using System.IO;
using System;
using System.Data;

public partial class MasterTemplate_Edit_profile : System.Web.UI.Page
{
    public string SessLoginID
    {
        get { return Session["SessLoginID"].ToString(); }
        set { ViewState["SessLoginID"] = value; }
    }
    public string SessBranchID
    {
        get { return Session["SessBranchID"].ToString(); }
        set { ViewState["SessBranchID"] = value; }
    }
    Global gb = new Global();
    GlobalEntities ge = new GlobalEntities();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            // COMBO MASTER MO
            DefaultClass.Global.SqlHelper[] var = new DefaultClass.Global.SqlHelper[0];

            ge.ListDataset = gb.GetDataJustOutPut("AR_MASTER_BAGIAN", var, "constrmf");

            ddlBagian.DataSource = ge.ListDataset.Tables[0].DefaultView.ToTable();
            ddlBagian.DataTextField = "KetBagian";
            ddlBagian.DataValueField = "KodeBagian";
            ddlBagian.DataBind();

            ddlBagian.Items.Insert(0, new ListItem("- Pilih Bagian -", "0"));

            //
            var WhereCond = " AND username='" + SessLoginID + "'";

            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[1];
            Params[0] = gb.CreateSPParameter("@wherecond", ParameterDirection.Input, SqlDbType.VarChar, 0, WhereCond, typeof(String));

            ge.ListDataset = gb.GetDataJustOutPut("MF_GetUser", Params, "constrmf");

            txtUsername.Text = SessLoginID;
            txtPassword.Value = ge.ListDataset.Tables[0].Rows[0]["password"].ToString();
            txtNama.Text = ge.ListDataset.Tables[0].Rows[0]["name"].ToString();

            if (ge.ListDataset.Tables[0].Rows[0]["tglLahir"] == null || ge.ListDataset.Tables[0].Rows[0]["tglLahir"].ToString() == "" )
            {
                txtTalhir.Text = string.Format("{0:dd-MM-yyyy}", DateTime.Now);
            } else
            {
                txtTalhir.Text = string.Format("{0:dd-MM-yyyy}", ge.ListDataset.Tables[0].Rows[0]["tglLahir"]);
            }
            
            ddlBagian.SelectedValue = ge.ListDataset.Tables[0].Rows[0]["bagian"].ToString().Trim();
            txtEmail.Text = ge.ListDataset.Tables[0].Rows[0]["email"].ToString();
        }
       
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {

            if (txtNama.Text == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('Nama tidak boleh kosong.');", true);
                return;
            }
            else if (txtTalhir.Text == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('Tanggal lahir tidak boleh kosong.');", true);
                return;
            }

            DefaultClass.Global.SqlHelper[] var = new DefaultClass.Global.SqlHelper[4];
                var[0] = gb.CreateSPParameter("@SessLoginID", ParameterDirection.Input, SqlDbType.VarChar, 30, SessLoginID, typeof(string));
                var[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "SELECT", typeof(string));
                var[2] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                var[3] = gb.CreateSPParameter("@password", ParameterDirection.Input, SqlDbType.VarChar, 100, txtPassword.Value, typeof(string));

                ge.ListDataset = gb.GetDataJustOutPut("MF_User", var, "constrmf");

                if (ge.ListDataset.Tables[0].Rows.Count > 0)
                {
                    DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[7];
                    Params[0] = gb.CreateSPParameter("@SessLoginID", ParameterDirection.Input, SqlDbType.VarChar, 30, SessLoginID, typeof(string));
                    Params[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 50, "UPDATEPROFILE", typeof(string));
                    Params[2] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                    Params[3] = gb.CreateSPParameter("@Nama", ParameterDirection.Input, SqlDbType.VarChar, 100, txtNama.Text, typeof(string));
                    Params[4] = gb.CreateSPParameter("@Talhir", ParameterDirection.Input, SqlDbType.DateTime, 10, string.Format("{0:yyyy-MM-dd}", txtTalhir.Text), typeof(string));
                    Params[5] = gb.CreateSPParameter("@Email", ParameterDirection.Input, SqlDbType.VarChar, 100, txtEmail.Text, typeof(string));
                    Params[6] = gb.CreateSPParameter("@Bagian", ParameterDirection.Input, SqlDbType.VarChar, 1, ddlBagian.SelectedValue, typeof(string));

                ge.ListDataset = gb.GetDataJustOutPut("MF_User", Params, "constrmf");


                    if (ge.ListDataset.Tables[0].Rows[0][0].ToString().Contains("Success"))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('Change Profile Success');", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('" + ge.ListDataset.Tables[0].Rows[0][0].ToString() + "');", true);
                        gb.SaveErroLog(ge.ListDataset.Tables[0].Rows[0][0].ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('Update Fail.');", true);
                }
        }
        catch (Exception X)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('" + X.Message.ToString() + "');", true);
            gb.SaveErroLog(X.Message.ToString(), Path.GetFileName(Request.Path), SessLoginID, Server.MapPath("~/ErrorLog/" + "ErrorLog" + DateTime.Now.ToString("MM") + DateTime.Now.ToString("yyyy") + ".xml"));
        }
    }
    public string Encrypt(string str)
    {
        string EncrptKey = "2013;[pnuLIT)X";
        byte[] byKey = { };
        byte[] IV = { 18, 52, 86, 120, 144, 171, 205, 239 };
        byKey = System.Text.Encoding.UTF8.GetBytes(EncrptKey.Substring(0, 8));
        DESCryptoServiceProvider des = new DESCryptoServiceProvider();
        byte[] inputByteArray = Encoding.UTF8.GetBytes(str);
        MemoryStream ms = new MemoryStream();
        CryptoStream cs = new CryptoStream(ms, des.CreateEncryptor(byKey, IV), CryptoStreamMode.Write);
        cs.Write(inputByteArray, 0, inputByteArray.Length);
        cs.FlushFinalBlock();
        return Convert.ToBase64String(ms.ToArray());
    }
    public string Decrypt(string str)
    {
        str = str.Replace(" ", "+");
        string DecryptKey = "2013;[pnuLIT)Y";
        byte[] byKey = { };
        byte[] IV = { 18, 52, 86, 120, 144, 171, 205, 239 };
        byte[] inputByteArray = new byte[str.Length];

        byKey = System.Text.Encoding.UTF8.GetBytes(DecryptKey.Substring(0, 8));
        DESCryptoServiceProvider des = new DESCryptoServiceProvider();
        inputByteArray = Convert.FromBase64String(str.Replace(" ", "+"));
        MemoryStream ms = new MemoryStream();
        CryptoStream cs = new CryptoStream(ms, des.CreateDecryptor(byKey, IV), CryptoStreamMode.Write);
        cs.Write(inputByteArray, 0, inputByteArray.Length);
        cs.FlushFinalBlock();
        System.Text.Encoding encoding = System.Text.Encoding.UTF8;
        return encoding.GetString(ms.ToArray());
    }
}
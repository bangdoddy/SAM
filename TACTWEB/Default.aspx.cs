using DefaultClass;
using EntitiesClass;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using TACT.WEB;

public partial class _Default : System.Web.UI.Page
{
    Global gb = new Global();
    GlobalEntities ge = new GlobalEntities();
    StringBuilder sb = new StringBuilder();
   

    public string Sessemail
    {
        get { return Session["Sessemail"].ToString(); }
        set { ViewState["Sessemail"] = value; }
    }

    public string SessName
    {
        get { return Session["SessName"].ToString(); }
        set { ViewState["SessName"] = value; }
    }
    public string SessNamaProfil
    {
        get { return Session["SessNamaProfil"].ToString(); }
        set { ViewState["SessNamaProfil"] = value; }
    }

    public string SessIsLogin
    {
        get { return Session["SessIsLogin"].ToString(); }
        set { ViewState["SessIsLogin"] = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
       

    }
}
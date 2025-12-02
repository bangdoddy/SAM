using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using DefaultClass;
using EntitiesClass;

namespace TACT.WEB.Summary
{
	public partial class AE_Summary : System.Web.UI.Page
	{
        Global gb = new Global();
        GlobalEntities ge = new GlobalEntities();

        private string SessLoginID
        {
            get { return Session["SessLoginID"].ToString(); }
            set { ViewState["SessLoginID"] = value; }
        }

        private string SessName
        {
            get { return Session["SessName"].ToString(); }
            set { ViewState["SessName"] = value; }
        }

        public string SessUserID
        {
            get { return Session["SessUserID"].ToString(); }
            set { ViewState["SessUserID"] = value; }
        }

        public string SessGroup
        {
            get { return Session["SessGroup"].ToString(); }
            set { ViewState["SessGroup"] = value; }
        }

        public string SessIsLeader
        {
            get { return Session["SessIsLeader"] == null ? "" : Session["SessIsLeader"].ToString(); }
            set { ViewState["SessIsLeader"] = value; }
        }
        protected void Page_Load(object sender, EventArgs e)
		{

		}
	}
}
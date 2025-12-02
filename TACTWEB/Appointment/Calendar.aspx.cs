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
using DefaultClass;
using EntitiesClass;
using TACT.WEB.OutlookSync;
using TACT.Appointment;

namespace TACT.WEB.Appointment
{
    public class events
    {
        public string title { get; set; }
        public string start { get; set; }
        public string end { get; set; }
        public string allDay { get; set; }
        public string color { get; set; }
        public string className { get; set; }
        public bool isSynced { get; set; }
        public int appointmentId { get; set; }
    }

    public class calendarevent
    {
        public string title { get; set; }
        public string start { get; set; }
        public string end { get; set; }
    }

    public partial class Calendar : System.Web.UI.Page
	{
        Global gb = new Global();
        GlobalEntities ge = new GlobalEntities();
        OutlookSyncLibrary outlookSync = new OutlookSyncLibrary();


        private string jsonevent = "";
        private string calendarevents = "";

        public string DataEvents
        {
            get { return jsonevent; }
        }

        public string OutlookEvents
        {
            get { return calendarevents; }
        }

        private string SessUserID
        {
            get { return Session["SessUserID"] == null ? "" : Session["SessUserID"].ToString(); }
            set { ViewState["SessUserID"] = value; }
        }

        private string SessLoginID
        {
            get { return Session["SessLoginID"] == null ? "" : Session["SessLoginID"].ToString(); }
            set { ViewState["SessLoginID"] = value; }
        }

        public string Sessemail
        {
            set { ViewState["Sessemail"] = value; }
            get { return Session["Sessemail"] == null ? "" : Session["Sessemail"].ToString(); }

        }

        private void LoadCalendarEvents()
        {
            try
            {
                // Get appointments from todolist
                DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[2];

                Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 20, "SELECT", typeof(string));
                Params[1] = gb.CreateSPParameter("@UserID", ParameterDirection.Input, SqlDbType.VarChar, 20, SessLoginID, typeof(string));

                ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Todolist", Params, "constrmf");

                var myevents = new List<events>();
                var getevents = new List<calendarevent>();

                // Get sync status for all appointments
                var syncStatuses = outlookSync.GetAppointmentsSyncStatus(Sessemail);

                //var myoutlook = outlookSync.RetrieveCalendarEvents(Sessemail);

                //foreach (var item in myoutlook.Result)
                //{
                //    getevents.Add(
                //        new calendarevent
                //        {
                //            title = item.subject,
                //            start = item.StartDate,
                //            end = item.EndDate
                //        }
                //        );
                //}

                if (ge.ListDataset.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < ge.ListDataset.Tables[0].Rows.Count; i++)
                    {
                        var row = ge.ListDataset.Tables[0].Rows[i];
                        int appointmentId = 0;
                        int.TryParse(row["ID"]?.ToString() ?? "0", out appointmentId);

                        // Check if this appointment is synced
                        var syncStatus = syncStatuses.FirstOrDefault(s => s.AppointmentId == appointmentId);
                        bool isSynced = syncStatus?.IsSynced ?? false;

                        // Set color based on sync status
                        string eventColor = isSynced ? "#28a745" : "#ffc107"; // Green for synced, Yellow for unsynced
                        string eventClass = isSynced ? "synced-event" : "unsynced-event";

                        myevents.Add(
                            new events
                            {
                                title = row["nama_kegiatan"].ToString().ToUpper() + (isSynced ? " ✓" : " ⚠"),
                                start = row["start_date"].ToString(),
                                end = row["end_date"].ToString(),
                                color = eventColor,
                                className = eventClass,
                                isSynced = isSynced,
                                appointmentId = appointmentId
                            }
                        );
                    }
                }

                
                // jsonevent = Newtonsoft.Json.JsonConvert.SerializeObject(myevents);
                // ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:SweetAlert('"+mycalendarevents.ToString()+"');", true);
                jsonevent = Newtonsoft.Json.JsonConvert.SerializeObject(myevents);
            }
            catch (Exception ex)
            {
                // Log error and show basic events without sync status
                LoadBasicEvents();
            }
        }

        private void LoadBasicEvents()
        {
            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[2];

            Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 20, "SELECT", typeof(string));
            Params[1] = gb.CreateSPParameter("@UserID", ParameterDirection.Input, SqlDbType.VarChar, 20, SessLoginID, typeof(string));

            ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Todolist", Params, "constrmf");

            var myevents = new List<events>();

            if (ge.ListDataset.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ge.ListDataset.Tables[0].Rows.Count; i++)
                {
                    myevents.Add(
                        new events
                        {
                            title = ge.ListDataset.Tables[0].Rows[i]["nama_kegiatan"].ToString().ToUpper(),
                            start = string.Format("{0:yyyy-MM-dd}", ge.ListDataset.Tables[0].Rows[i]["start_date"]),
                            end = string.Format("{0:yyyy-MM-dd}", ge.ListDataset.Tables[0].Rows[i]["end_date"]),
                            color = "#007bff",
                            className = "default-event",
                            isSynced = false,
                            appointmentId = 0
                        }
                    );
                }
            }

            jsonevent = Newtonsoft.Json.JsonConvert.SerializeObject(myevents);
           // calendarevents = Newtonsoft.Json.JsonConvert.SerializeObject(outlookSync.RetrieveCalendarEvents(Sessemail));
        }

        protected override void OnUnload(EventArgs e)
        {
            outlookSync?.Dispose();
            base.OnUnload(e);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Request.IsAuthenticated || SessLoginID == "")
            {
                string jScript = "window.top.location.href = '/login.aspx?ReturnUrl=%2f';";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "forceParentLoad", jScript, true);
                return;
            }

            LoadCalendarEvents();

        }
	}
}
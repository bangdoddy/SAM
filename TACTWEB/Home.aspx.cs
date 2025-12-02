using DefaultClass;
using EntitiesClass;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using ClosedXML.Excel;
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
//using System.Activities.Expressions;
//using System.Runtime.Serialization.Configuration;
using System.Threading;
using System.Runtime.InteropServices.ComTypes;
using Microsoft.Ajax.Utilities;
using System.Linq;

namespace TACT.WEB
{
	public partial class Home : System.Web.UI.Page
	{
        public string SessLoginID
        {
            get { return Session["SessLoginID"] == null ? "" : Session["SessLoginID"].ToString(); }
            set { ViewState["SessLoginID"] = value; }
        }

        public string SessUserID
        {
            get { return Session["SessUserID"] == null ? "0" : Session["SessUserID"].ToString(); }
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

        private List<string> arrBulan = new List<string>();
        private List<string> arrTanggal = new List<string>();
        private List<string> arrActivity = new List<string>();
        private List<string> arrPie = new List<string>();
        private List<string> arrLine = new List<string>();

        private string nama_bulan = "";
        private string json_pie = "";
        private string json_activity = "";
        private string json_tanggal = "";
        private int tot_cold = 0;
        private int tot_proposal = 0;
        private int tot_presentasi = 0;
        private int tot_appointment = 0;

        public string Bulan
        {
            get { return nama_bulan; }
        }

        public string PieData
        {
            get { return json_pie; }
        }

        public string DateSeries
        {
            get { return json_tanggal; }
        }

        public string TotalActivity
        {
            get { return json_activity; }
        }

        Global gb = new Global();
        GlobalEntities ge = new GlobalEntities();

        private string Card_coldcalling(string startdate, string enddate)
        {

            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[6];
            Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "DASHBOARDCOLDCALLING", typeof(String));
            Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
            Params[2] = gb.CreateSPParameter("@UserID", ParameterDirection.Input, SqlDbType.VarChar, 20, SessLoginID, typeof(string));
            Params[3] = gb.CreateSPParameter("@Startdate", ParameterDirection.Input, SqlDbType.Date, 20, startdate, typeof(DateTime));
            Params[4] = gb.CreateSPParameter("@Enddate", ParameterDirection.Input, SqlDbType.Date, 20, enddate, typeof(DateTime));
            Params[5] = gb.CreateSPParameter("@Groupname", ParameterDirection.Input, SqlDbType.VarChar, 30, SessGroup, typeof(string));

            ge.ListDataset = gb.GetDataJustOutPut("sp_Dashboard", Params, "constrmf");

            for (int i = 0; i < ge.ListDataset.Tables[0].Rows.Count; i++)
            {
                tot_cold += int.Parse(ge.ListDataset.Tables[0].Rows[i][0].ToString());
            }

            return string.Format("{0:N0}", tot_cold);
        }

        private string Card_proposal(string startdate, string enddate)
        {

            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[6];
            Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "DASHBOARDPROPOSAL", typeof(String));
            Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
            Params[2] = gb.CreateSPParameter("@UserID", ParameterDirection.Input, SqlDbType.VarChar, 20, SessLoginID, typeof(string));
            Params[3] = gb.CreateSPParameter("@Startdate", ParameterDirection.Input, SqlDbType.Date, 20, startdate, typeof(string));
            Params[4] = gb.CreateSPParameter("@Enddate", ParameterDirection.Input, SqlDbType.Date, 20, enddate, typeof(string));
            Params[5] = gb.CreateSPParameter("@Groupname", ParameterDirection.Input, SqlDbType.VarChar, 30, SessGroup, typeof(string));

            ge.ListDataset = gb.GetDataJustOutPut("sp_Dashboard", Params, "constrmf");

            for (int i = 0; i < ge.ListDataset.Tables[0].Rows.Count; i++)
            {
                tot_proposal += int.Parse(ge.ListDataset.Tables[0].Rows[i][0].ToString());
            }

            return string.Format("{0:N0}", tot_proposal);
        }

        private string Card_presentasi(string startdate, string enddate)
        {

            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[6];
            Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "DASHBOARDPRESENTATION", typeof(String));
            Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
            Params[2] = gb.CreateSPParameter("@UserID", ParameterDirection.Input, SqlDbType.VarChar, 20, SessLoginID, typeof(string));
            Params[3] = gb.CreateSPParameter("@Startdate", ParameterDirection.Input, SqlDbType.Date, 20, startdate, typeof(string));
            Params[4] = gb.CreateSPParameter("@Enddate", ParameterDirection.Input, SqlDbType.Date, 20, enddate, typeof(string));
            Params[5] = gb.CreateSPParameter("@Groupname", ParameterDirection.Input, SqlDbType.VarChar, 30, SessGroup, typeof(string));

            ge.ListDataset = gb.GetDataJustOutPut("sp_Dashboard", Params, "constrmf");

            for (int i = 0; i < ge.ListDataset.Tables[0].Rows.Count; i++)
            {
                tot_presentasi += int.Parse(ge.ListDataset.Tables[0].Rows[i][0].ToString());
            }

            return string.Format("{0:N0}", tot_presentasi);
        }

        private string Card_appointment(string startdate, string enddate)
        {

            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[6];
            Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "DASHBOARDAPPOINTMENT", typeof(String));
            Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
            Params[2] = gb.CreateSPParameter("@UserID", ParameterDirection.Input, SqlDbType.VarChar, 20, SessLoginID, typeof(string));
            Params[3] = gb.CreateSPParameter("@Startdate", ParameterDirection.Input, SqlDbType.Date, 20, startdate, typeof(string));
            Params[4] = gb.CreateSPParameter("@Enddate", ParameterDirection.Input, SqlDbType.Date, 20, enddate, typeof(string));
            Params[5] = gb.CreateSPParameter("@Groupname", ParameterDirection.Input, SqlDbType.VarChar, 30, SessGroup, typeof(string));

            ge.ListDataset = gb.GetDataJustOutPut("sp_Dashboard", Params, "constrmf");

            for (int i = 0; i < ge.ListDataset.Tables[0].Rows.Count; i++)
            {
                tot_appointment += int.Parse(ge.ListDataset.Tables[0].Rows[i][0].ToString());
            }

            return string.Format("{0:N0}", tot_appointment);
        }

        private void GetActivityByDate(string startdate, string enddate)
        {
            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[6];
            Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "SELECTBYDATE", typeof(String));
            Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
            Params[2] = gb.CreateSPParameter("@UserID", ParameterDirection.Input, SqlDbType.VarChar, 20, SessLoginID, typeof(string));
            Params[3] = gb.CreateSPParameter("@Startdate", ParameterDirection.Input, SqlDbType.Date, 20, startdate, typeof(string));
            Params[4] = gb.CreateSPParameter("@Enddate", ParameterDirection.Input, SqlDbType.Date, 20, enddate, typeof(string));
            Params[5] = gb.CreateSPParameter("@Groupname", ParameterDirection.Input, SqlDbType.VarChar, 30, SessGroup, typeof(string));

            ge.ListDataset = gb.GetDataJustOutPut("sp_Dashboard", Params, "constrmf");

            for (int i = 0; i < ge.ListDataset.Tables[0].Rows.Count; i++) {
                arrTanggal.Add(string.Format("{0:dd-MM-yy}", ge.ListDataset.Tables[0].Rows[i][0]));
                arrActivity.Add(ge.ListDataset.Tables[0].Rows[i][1].ToString());
            }

            json_tanggal = Newtonsoft.Json.JsonConvert.SerializeObject(arrTanggal);
            json_activity = Newtonsoft.Json.JsonConvert.SerializeObject(arrActivity);
        }

        private void ShowRecentActivities(string startdate, string enddate)
        {
            StringBuilder sb_recent = new StringBuilder();

            string konten_recent = "";

            konten_recent += "<ul class=\"timeline\" id=\"proposal-box\">\r\n";

            if (SessIsLeader == "True") { 
                DefaultClass.Global.SqlHelper[] var = new DefaultClass.Global.SqlHelper[1];
             
                var[0] = gb.CreateSPParameter("@LeaderID", ParameterDirection.Input, SqlDbType.Int, 4, int.Parse(SessUserID), typeof(int));

                ge.ListDataset = gb.GetDataJustOutPut("sp_Get_Org_Members_by_Leader", var, "constrmf");

                for (int i = 0; i < ge.ListDataset.Tables[0].Rows.Count; i++)
                {
                    GlobalEntities ge2 = new GlobalEntities();

                    DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[6];
                    Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "RECENT", typeof(String));
                    Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                    Params[2] = gb.CreateSPParameter("@UserID", ParameterDirection.Input, SqlDbType.VarChar, 20, ge.ListDataset.Tables[0].Rows[i]["username"].ToString(), typeof(string));
                    Params[3] = gb.CreateSPParameter("@Startdate", ParameterDirection.Input, SqlDbType.Date, 20, startdate, typeof(string));
                    Params[4] = gb.CreateSPParameter("@Enddate", ParameterDirection.Input, SqlDbType.Date, 20, enddate, typeof(string));
                    Params[5] = gb.CreateSPParameter("@Groupname", ParameterDirection.Input, SqlDbType.VarChar, 30, SessGroup, typeof(string));

                    ge2.ListDataset = gb.GetDataJustOutPut("sp_Dashboard", Params, "constrmf");

                    if (ge2.ListDataset.Tables[0].Rows.Count > 0)
                    {

                        for (int j = 0; j < ge2.ListDataset.Tables[0].Rows.Count; j++)
                        {
                            konten_recent += "<li class=\"timeline-item mb-3\"><strong>" + ge2.ListDataset.Tables[0].Rows[j]["activity"] + ": </strong>" + ge2.ListDataset.Tables[0].Rows[j]["update_info"] + " By " + ge2.ListDataset.Tables[0].Rows[j]["created_by"] + "</li>";
                        }

                    }
                }     
            } else {
                DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[6];
                Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "RECENT", typeof(String));
                Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
                Params[2] = gb.CreateSPParameter("@UserID", ParameterDirection.Input, SqlDbType.VarChar, 20, SessLoginID, typeof(string));
                Params[3] = gb.CreateSPParameter("@Startdate", ParameterDirection.Input, SqlDbType.Date, 20, startdate, typeof(string));
                Params[4] = gb.CreateSPParameter("@Enddate", ParameterDirection.Input, SqlDbType.Date, 20, enddate, typeof(string));
                Params[5] = gb.CreateSPParameter("@Groupname", ParameterDirection.Input, SqlDbType.VarChar, 30, SessGroup, typeof(string));

                ge.ListDataset = gb.GetDataJustOutPut("sp_Dashboard", Params, "constrmf");

                if (ge.ListDataset.Tables[0].Rows.Count > 0)
                {

                    for (int j = 0; j < ge.ListDataset.Tables[0].Rows.Count; j++)
                    {
                        konten_recent += "<li class=\"timeline-item mb-3\"><strong>" + ge.ListDataset.Tables[0].Rows[j]["activity"] + ": </strong>" + ge.ListDataset.Tables[0].Rows[j]["update_info"] + " By " + ge.ListDataset.Tables[0].Rows[j]["created_by"] + "</li>";
                    }

                }
            }

            sb_recent.Append(konten_recent + "</ul>");

            litrecent.Text = sb_recent.ToString();
        }

        private void ShowActivitiesDataTable(string startdate, string enddate)
        {
            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[6];
            Params[0] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 30, "SELECTBYUSER", typeof(String));
            Params[1] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 8000, ParameterDirection.Output, typeof(string));
            Params[2] = gb.CreateSPParameter("@UserID", ParameterDirection.Input, SqlDbType.VarChar, 20, SessLoginID, typeof(string));
            Params[3] = gb.CreateSPParameter("@Startdate", ParameterDirection.Input, SqlDbType.Date, 20, startdate, typeof(string));
            Params[4] = gb.CreateSPParameter("@Enddate", ParameterDirection.Input, SqlDbType.Date, 20, enddate, typeof(string));
            Params[5] = gb.CreateSPParameter("@Groupname", ParameterDirection.Input, SqlDbType.VarChar, 30, SessGroup, typeof(string));

            ge.ListDataset = gb.GetDataJustOutPut("sp_Dashboard", Params, "constrmf");

            GRDT.DataSource = ge.ListDataset.Tables[0];
            GRDT.DataBind();

            GRDT.UseAccessibleHeader = true;
            GRDT.HeaderRow.TableSection = TableRowSection.TableHeader;
        }

        private void ShowTodoList()
        {
            DefaultClass.Global.SqlHelper[] Params = new DefaultClass.Global.SqlHelper[3];
            Params[0] = gb.CreateSPParameter("@Startdate", ParameterDirection.Input, SqlDbType.Date, 0, txtperiod1.Text, typeof(DateTime));
            Params[1] = gb.CreateSPParameter("@STATE", ParameterDirection.Input, SqlDbType.VarChar, 20, "TODO", typeof(string));
            Params[2] = gb.CreateSPParameter("@UserID", ParameterDirection.Input, SqlDbType.VarChar, 20, SessLoginID, typeof(string));

            ge.ListDataset = gb.GetDataJustOutPut("dbo.sp_Todolist", Params, "constrmf");

            StringBuilder sb = new StringBuilder();

            string konten = "";

            konten += "<ul id=\"todo-box\">\r\n ";

            if (ge.ListDataset.Tables[0].Rows.Count > 0)
            {
                notifikasi.Style.Add("visibility", "visible");

                for (int i = 0; i < ge.ListDataset.Tables[0].Rows.Count; i++)
                {
                    konten += "<li class='alert-danger'><i class='fa fa-bell fa-xl'></i><strong>&emsp;" + ge.ListDataset.Tables[0].Rows[i]["start_date"].ToString() + ": </strong> " + ge.ListDataset.Tables[0].Rows[i]["nama_kegiatan"].ToString() + "</li>";
                }

                sb.Append(konten + "</ul>");

                litnotif.Text = sb.ToString();
            }
            else
            {
                notifikasi.Style.Add("visibility", "hidden");
            }
        }

        protected void Page_Load(object sender, EventArgs e)
		{
            if (!Request.IsAuthenticated || SessLoginID == "")
            {
                string jScript = "window.top.location.href = '/login.aspx?ReturnUrl=%2f';";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "forceParentLoad", jScript, true);
                return;
            }


            if (!IsPostBack)
            {
                txtperiod1.Text = DateTime.Now.ToString("01-MMM-yyyy");
                txtperiod2.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            }

            dashboard_coldcalling.InnerText = Card_coldcalling(txtperiod1.Text, txtperiod2.Text);
            dashboard_proposal.InnerText = Card_proposal(txtperiod1.Text, txtperiod2.Text);
            dashboard_presentasi.InnerText = Card_presentasi(txtperiod1.Text, txtperiod2.Text);
            dashboard_appointment.InnerText = Card_appointment(txtperiod1.Text, txtperiod2.Text);

            arrPie.Add(dashboard_coldcalling.InnerText.Replace(",",""));
            arrPie.Add(dashboard_proposal.InnerText.Replace(",",""));
            arrPie.Add(dashboard_presentasi.InnerText.Replace(",", ""));
            arrPie.Add(dashboard_appointment.InnerText.Replace(",", ""));

            json_pie = Newtonsoft.Json.JsonConvert.SerializeObject(arrPie);


            GetActivityByDate(txtperiod1.Text, txtperiod2.Text);
            ShowRecentActivities(txtperiod1.Text, txtperiod2.Text);
            ShowActivitiesDataTable(txtperiod1.Text, txtperiod2.Text);
            ShowTodoList();
            
        }

        //protected void btnexport_Click(object sender, EventArgs e)
        //{
        //    string targetFolder = HttpContext.Current.Server.MapPath("/Files");
        //    string targetPath = System.IO.Path.Combine(targetFolder, "Exported_chart.xlsx");

        //    // Create a spreadsheet document by supplying the filepath.
        //    // By default, AutoSave = true, Editable = true, and Type = xlsx.
        //    using (SpreadsheetDocument spreadsheetDocument = SpreadsheetDocument.Create(targetPath, SpreadsheetDocumentType.Workbook))
        //    {
        //        WorkbookPart workbookPart = spreadsheetDocument.AddWorkbookPart();
        //        workbookPart.Workbook = new Workbook();

        //        WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
        //        worksheetPart.Worksheet = new Worksheet(new SheetData());

        //        Sheets sheets = spreadsheetDocument.WorkbookPart.Workbook.AppendChild<Sheets>(new Sheets());
        //        Sheet sheet = new Sheet() { Id = spreadsheetDocument.WorkbookPart.GetIdOfPart(worksheetPart), SheetId = 1, Name = "sheet1" };
        //        sheets.Append(sheet);

        //        // ... (Add data to the worksheet here, e.g., in the range A1:B5) ...

        //        //DrawingsPart drawingsPart = worksheetPart.AddNewPart<DrawingsPart>();
        //        //drawingsPart.WorksheetDrawing = new WorksheetDrawing();
        //        DrawingsPart drawingsPart;
        //        if (worksheetPart.DrawingsPart == null)
        //        {
        //            drawingsPart = worksheetPart.AddNewPart<DrawingsPart>();
        //        }
        //        else
        //        {
        //            drawingsPart = worksheetPart.DrawingsPart;
        //        }

        //        var base64String = hdnimage.Value.Replace("data:image/png;base64,", String.Empty);

        //        byte[] imageBytes = Convert.FromBase64String(base64String);

        //        ImagePart imagePart = drawingsPart.AddImagePart(ImagePartType.Png); // Or Jpeg, etc.
        //        using (MemoryStream imageStream = new MemoryStream(imageBytes))
        //        {
        //            // System.Drawing.Image image = System.Drawing.Image.FromStream(imageStream);
        //            imagePart.FeedData(imageStream);

        //            //string filePath = System.IO.Path.Combine(targetFolder, "pie.png");
        //            //System.IO.File.WriteAllBytes(filePath, imageBytes);
        //        }

        //        if (worksheetPart.DrawingsPart == null)
        //        {
        //            drawingsPart = worksheetPart.AddNewPart<DrawingsPart>();
        //            worksheetPart.Worksheet.Append(new DocumentFormat.OpenXml.Spreadsheet.Drawing() { Id = drawingsPart.GetIdOfPart(drawingsPart) });
        //        }
        //        else
        //        {
        //            drawingsPart = worksheetPart.DrawingsPart;
        //        }

        //        // Create a new Drawing object if it's not already initialized
        //        //if (drawingsPart.WorksheetDrawing == null)
        //        //{
        //        //    drawingsPart.WorksheetDrawing = new WorksheetDrawing();
        //        //}

        //        WorksheetDrawing worksheetDrawing;
        //        if (drawingsPart.WorksheetDrawing == null)
        //        {
        //            worksheetDrawing = new WorksheetDrawing();
        //            drawingsPart.WorksheetDrawing = worksheetDrawing;
        //        }
        //        else
        //        {
        //            worksheetDrawing = drawingsPart.WorksheetDrawing;
        //        }

        //        // Create a TwoCellAnchor for positioning
        //        TwoCellAnchor twoCellAnchor = new TwoCellAnchor(
        //            new FromAnchor(
        //                new ColumnId("0"), // Start column (A)
        //                new ColumnOffset("0"),
        //                new RowId("0"),    // Start row (1)
        //                new RowOffset("0")),
        //            new DocumentFormat.OpenXml.Drawing.Spreadsheet.ToMarker(
        //                new ColumnId("1"), // End column (B)
        //                new ColumnOffset("0"),
        //                new RowId("1")    // End row (2)
        //            //    new RowOffset("0")),
        //            //new DocumentFormat.OpenXml.Drawing.Picture(
        //            //    new DocumentFormat.OpenXml.Drawing.NonVisualPictureProperties(
        //            //        new DocumentFormat.OpenXml.Drawing.NonVisualDrawingProperties() { Id = 1, Name = "MyImage" },
        //            //        new DocumentFormat.OpenXml.Drawing.NonVisualPictureDrawingProperties()),
        //            //    new DocumentFormat.OpenXml.Drawing.BlipFill(
        //            //        new Blip() { Embed = drawingsPart.GetIdOfPart(imagePart) },
        //            //        new Stretch(new FillRectangle())),
        //            //    new DocumentFormat.OpenXml.Drawing.ShapeProperties(
        //            //        new Transform2D(
        //            //            new Offset() { X = 0, Y = 0 },
        //            //            new Extents() { Cx = 990000L, Cy = 792000L })) // Adjust size as needed
        //            ));

        //        DocumentFormat.OpenXml.Drawing.ChartDrawing.Picture picture = new DocumentFormat.OpenXml.Drawing.ChartDrawing.Picture(
        //                new DocumentFormat.OpenXml.Drawing.NonVisualPictureProperties(
        //                    new DocumentFormat.OpenXml.Drawing.NonVisualDrawingProperties() { Id = 1, Name = "MyImage" },
        //                    new DocumentFormat.OpenXml.Drawing.NonVisualPictureDrawingProperties()),
        //                new DocumentFormat.OpenXml.Drawing.BlipFill(
        //                    new Blip() { Embed = drawingsPart.GetIdOfPart(imagePart) },
        //                    new Stretch(new FillRectangle())),
        //                new DocumentFormat.OpenXml.Drawing.ShapeProperties(
        //                    new Transform2D(
        //                        new Offset() { X = 0, Y = 0 },
        //                        new Extents() { Cx = 990000L, Cy = 792000L })) // Adjust size as needed
        //            );

        //        twoCellAnchor.Append(picture);
        //        worksheetDrawing.Append(twoCellAnchor);
        //        // drawingsPart.WorksheetDrawing.Append(twoCellAnchor);
        //        // Export the chart to an image file
        //        // chart.ToImage("ChartImage.png", ImageFormat.Png);
        //        // spreadsheetDocument.Save();
        //        worksheetPart.Worksheet.Save();
        //        workbookPart.Workbook.Save();
        //    }

        //}

   }
}
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="TACT.WEB.Home" %>

<%@ Register Assembly="System.Web.DataVisualization,Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" Namespace="System.Web.UI.DataVisualization.Charting" TagPrefix="asp" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Strict//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-strict.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
<meta http-equiv="Content-Type" content="text/html; charset=iso-8859-1" />
<title>Welcome Windows</title>
<style type="text/css">

body {
	color:#000000;
	margin:0;
}

#container {
	margin-left:auto;
	margin-right:auto;
	text-align:center;
	}

a img {
	border:none;
}

 .chart-box {
     position:relative; 
     padding-top: 70%
 }

canvas{

  /*width:500px !important;*/
  height:300px !important;

}

.loader-container {
    position: fixed;
    top: 0;
    left: 0;
    width: 100%;
    height: 100%;
    background-color: rgba(255, 255, 255, 0.8);
    display: flex;
    justify-content: center;
    align-items: center;
    z-index: 9999;
    transition: opacity 0.3s;
}

.loader {
    border: 16px solid #f3f3f3;
    border-radius: 50%;
    border-top: 16px solid #3498db;
    width: 80px;
    height: 80px;
    animation: spin 2s linear infinite;
    position: absolute;
    top: 25%;
}

#todo-box{
    list-style: none;
    margin: 0;
    padding: 7px;
}

#todo-box li{
    /*background-color: indianred;
    color: whitesmoke;*/
    position: relative;
    font-weight: 500;
    padding: 10px;
    border-radius: 10px;
    padding-right: 25px;
    text-align: justify;
    margin-top: 10px;
    width: 55%;
}

#todo-box li i{
    position: absolute;
    right: 10px;
    top: 10px;
    border-radius: 5px;
    justify-content: center;
    align-items: center;
    width: 25px;
    height: 25px;
}

i{
    padding: 5px;
}

    .timeline {
        border-left: 1px solid hsl(0, 0%, 90%);
        position: relative;
        list-style: none;
    }

        .timeline .timeline-item {
            position: relative;
            opacity: 0.78;
        }

            .timeline .timeline-item:after {
                position: absolute;
                display: block;
                top: 0;
            }

            .timeline .timeline-item:after {
                background-color: hsl(0, 0%, 90%);
                left: -38px;
                border-radius: 50%;
                height: 11px;
                width: 11px;
                content: "";
            }

</style>

 
 <!-- Material Icons -->
 <link href="https://fonts.googleapis.com/icon?family=Material+Icons+Round" rel="stylesheet" />
  <link href="assets/bootstrap.min.css" rel="stylesheet" type="text/css" />
  <link rel="stylesheet" href="assets/style.css" />
 <link href="assets/icons.css" rel="stylesheet" type="text/css" />
 <link rel="stylesheet" href="assets/simple-line-icons.css" />

  <link href="/plugins/bootstrap-datepicker/css/bootstrap-datepicker.min.css" rel="stylesheet" />
  <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.7.2/css/fontawesome.min.css" integrity="sha512-v8QQ0YQ3H4K6Ic3PJkym91KoeNT5S3PnDKvqnwqFD1oiqIl653crGZplPdU5KKtHjO0QKcQ2aUlQZYjHczkmGw==" crossorigin="anonymous" referrerpolicy="no-referrer" />

    <!-- Sweet Alert css -->
  <link href="../plugins/sweet-alert/sweetalert2.min.css" rel="stylesheet" type="text/css" />

 <script src="Javascript/jquery-1.12.0.min.js"></script>
 
   <!-- Font Awesome Icons -->
  <script src="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.7.2/js/all.min.js" integrity="sha512-b+nQTCdtTBIRIbraqNEwsjB6UvL3UEMkXnhzd8awtCYh0Kcsjl9uEgwVFVbhoj3uu1DO1ZMacNvLoyJJiNfcvg==" crossorigin="anonymous" referrerpolicy="no-referrer"></script>

 <!-- Bootstrap Core Js -->
 <script src="plugins/bootstrap/js/bootstrap.js"></script>  
 <script src="Javascript/modernizr.min.js"></script>
 <script src="../plugins/moment/moment.js"></script>
 <script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/Chart.js/2.7.3/Chart.min.js"></script>

 <script>
     function SweetAlert(errMsg) {

         setTimeout(function () {

             swal(
                 {
                     title: errMsg,
                     confirmButtonClass: 'btn btn-confirm mt-2'
                 }
             ).then(function () {
             }).catch(swal.noop)
         }, 100);

     }

     function WarningAlert(errMsg) {

         setTimeout(function () {
             swal(
                 {
                     title: errMsg,
                     type: 'warning',
                     showConfirmButton: false,
                     timer: 4000
                 }
             ).catch(swal.noop)
         }, 100);

     }


     function ShowWait() {
         var UpdateProgress = $('#<%=UpdateProgress1.ClientID %>');

         UpdateProgress.css('display', 'block');
     }

     function InIEvent() {
         $("div").remove(".tooltip");
         $.getScript("Javascript/jquery.core.js");


         $('.tanggal').datepicker({
             autoclose: true,
             format: 'dd-M-yyyy',
             todayHighlight: true

         });

     }
    
     $(document).ready(InIEvent);
     
 </script>
</head>
<body>
   
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server" EnableCdn="true"></asp:ScriptManager>
        
        <script type="text/javascript">
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(InIEvent);
        </script>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <asp:Panel ID="pnlheader" runat="server">
                    <div class="row justify-content-lg-center" style="width: 100%">
                        <div class="form-group d-flex justify-content-end mb-2 p-2">
                            <div class="col justify-content-start text-left">
                                <span>
                                    <h5 class="header-title text-muted">ACTIVITIES SUMMARY</h5>
                                </span>
                            </div>
         
                            <label class="p-1">From</label>
                            <div class="input-group date col-md-2">
                                <asp:TextBox ID="txtperiod1" runat="server" CssClass="form-control form-control-sm tanggal" data-provide="datepicker" AutoPostBack="true">                  
                                </asp:TextBox><span class="input-group-addon"><i class="fas fa-calendar bg-info text-white p-2"></i></span>
                            </div>
                            <label class="p-1">To</label>
                            <div class="input-group date col-md-2">
                                <asp:TextBox ID="txtperiod2" runat="server" CssClass="form-control form-control-sm tanggal" data-provide="datepicker" AutoPostBack="true">
                                </asp:TextBox><span class="input-group-addon"><i class="fas fa-calendar bg-info text-white p-2"></i></span>
                            </div>
                        </div>
                    </div>
                </asp:Panel>

                <div class="row justify-content-lg-center w-100">
                    <div id="notifikasi" class="col-12 mb-2 rounded alert bg-white" runat="server">
                        <button type="button" class="close" data-dismiss="alert" aria-label="Close">
                            <span aria-hidden="true">&times;</span>
                        </button>
                         <asp:Literal ID="litnotif" runat="server"></asp:Literal>
                    </div>
                    <div class="col-md-3 col-xl-3 mb-2">
                        <div class="card bg-c-green order-card rounded">
                            <div class="card-block card-img-top">
                                <h5 class="m-b-20"><i class="mdi mdi-phone p-2 text-white"></i></h5>
                                <h5 class="text-white"><small><span id="dashboard_coldcalling" runat="server"></span><span> Calls made</span></small></h5>
                                <%--<p class="m-b-0">Bulan lalu<span id="dashboard_kas2" runat="server" class="float-right">75<span> Calls</span></span></p>--%>
                            </div>
                        </div>
                    </div>

                    <div class="col-md-3 col-xl-3 mb-2">
                        <div class="card bg-c-blue order-card rounded">
                            <div class="card-block card-img-top">
                                <h5 class="m-b-20"><i class="mdi mdi-file p-2 text-white"></i></h5>
                                <h5 class="text-white"><small><span id="dashboard_proposal" runat="server">50</span><span> Proposals</span></small></h5>
                                <%--<p class="m-b-0">Bulan lalu<span id="dashboard_pencairan2" runat="server" class="ml-3 float-right">100 <span>Created</span></span></p>--%>
                            </div>
                        </div>
                    </div>

                    <div class="col-md-3 col-xl-3 mb-2">
                        <div class="card bg-info order-card rounded">
                            <div class="card-block card-img-top">
                                <h5 class="m-b-20"><i class="mdi mdi-presentation p-2 text-white"></i></h5>
                                <h5 class="text-white"><small><span id="dashboard_presentasi" runat="server">150</span><span> Presentations</span></small></h5>  
                            </div>
                        </div>
                    </div>

                    <div class="col-md-3 col-xl-3 mb-2">
                        <div class="card bg-c-pink order-card rounded">
                            <div class="card-block card-img-top">
                                <h5 class="m-b-20"><i class="mdi mdi-clock-fast p-2 text-white"></i></h5>
                                <h5 class="text-white"><small><span id="dashboard_appointment" runat="server">10</span><span> Appointments</span></small></h5> 
                            </div>
                        </div>
                    </div>
                </div>

                <div class="row justify-content-lg-center w-100 p-3">
                    <div class="col-6 mb-2">
                        <div class="card bg-white order-card mr-2">
                            <div class="card-block chart-box">
                                <canvas id="myChart"></canvas>
                            </div>
                        </div>
                    </div>

                    <div class="col-6 mb-2">
                        <div class="card bg-white order-card">
                            <div class="card-block chart-box">
                                <canvas id="myChartx"></canvas>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="row justify-content-lg-center text-center w-100 p-3">
                    <div>
                        <%--<asp:Button ID="btnexport" CssClass="btn btn-success" runat="server" OnClick="btnexport_Click" Text="Export to Excel" />--%>
                        <asp:HiddenField ID="hdnimage" runat="server" />
                     </div>
                </div>


                <div class="row justify-content-lg-center w-100 p-3 mt-1">
                    <div class="p-3 bg-white rounded">
                        <div class="card-header bg-info"><h5 class="text-white">Recent activities</h5></div>
                        <div class="p-3">
                             <asp:Literal ID="litrecent" runat="server"></asp:Literal>
                        </div>
                    </div>
                </div>

                 <div class="row justify-content-lg-center w-100 p-3 mt-1">
                    <div class="p-3 bg-white rounded">
                        <div class="card-header bg-info"><h5 class="text-white">AGENTS ACTIVITIES SUMMARY</h5></div>
                        <asp:GridView ID="GRDT" runat="server" CssClass="table table-striped js-basic-example dataTable" ShowHeaderWhenEmpty="True" AutoGenerateColumns="False">
                             <Columns>
                                 <asp:TemplateField HeaderText="AGENT NAME">
                                     <HeaderStyle CssClass="text-center bg-light"></HeaderStyle>
                                     <ItemStyle></ItemStyle>
                                     <ItemTemplate>
                                         <asp:Label ID="lblactivities" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "name")%>'></asp:Label>
                                     </ItemTemplate>
                                 </asp:TemplateField>
                                 <asp:TemplateField HeaderText="COLD CALLING">
                                     <HeaderStyle CssClass="text-center bg-light"></HeaderStyle>
                                     <ItemStyle  HorizontalAlign="Center"></ItemStyle>
                                     <ItemTemplate>
                                         <asp:Label ID="lblcoldcalling" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "coldcalling")%>'></asp:Label>
                                     </ItemTemplate>
                                 </asp:TemplateField>
                                 <asp:TemplateField HeaderText="PROPOSAL">
                                     <HeaderStyle CssClass="text-center bg-light"></HeaderStyle>
                                     <ItemStyle  HorizontalAlign="Center"></ItemStyle>
                                     <ItemTemplate>
                                         <asp:Label ID="lblproposal" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "proposal")%>'></asp:Label>
                                     </ItemTemplate>
                                 </asp:TemplateField>
                                 <asp:TemplateField HeaderText="PRESENTATION">
                                     <HeaderStyle CssClass="text-center bg-light"></HeaderStyle>
                                     <ItemStyle  HorizontalAlign="Center"></ItemStyle>
                                     <ItemTemplate>
                                         <asp:Label ID="lblpresentation" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "presentation")%>'></asp:Label>
                                     </ItemTemplate>
                                 </asp:TemplateField>
                                 <asp:TemplateField HeaderText="APPOINTMENT">
                                     <HeaderStyle CssClass="text-center bg-light"></HeaderStyle>
                                     <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                     <ItemTemplate>
                                         <asp:Label ID="lblappointment" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "appointment")%>'></asp:Label>
                                     </ItemTemplate>
                                 </asp:TemplateField>
                             </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="txtperiod1" /> 
                <asp:PostBackTrigger ControlID="txtperiod2" />
               <%-- <asp:PostBackTrigger ControlID="btnexport" />--%>
            </Triggers>
        </asp:UpdatePanel>
        <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1">
            <ProgressTemplate>

                <div>
                    <div style="position: absolute; left: 40%; top: 20%; padding: 20px; z-index : 1; background-color: Gray; opacity: 0.7;">
                        <h3>Please wait...</h3>
                    </div>
                </div>

            </ProgressTemplate>
        </asp:UpdateProgress>
   </form>
    
<%--</div>--%>


</body>

</html>


<script src="../plugins/bootstrap-datepicker/js/bootstrap-datepicker.min.js"></script>
<!-- Sweet Alert Js  -->
<script src="../plugins/sweet-alert/sweetalert2.min.js"></script>

<script type="text/javascript">

const xValues = ['ColdCalling','Proposal','Presentation', 'Appointment'];
const yValues = <%=PieData %>;
const barColors = [
    "#00bfff",
    "#0080ff",
    "#0040ff",
    "#73b4ff ",
];

var myChart = new Chart("myChart", {
    type: "pie",
    data: {
        labels: xValues,
        datasets: [{
            backgroundColor: barColors,
            // borderColor: "rgba(0,0,255,0.1)",
            data: yValues,
            //   label: 'In Ratusan',
        }]
    },
    options: {
        responsive: true,
        maintainAspectRatio: false,
        title: {
            display: true,
            text: 'Activities By Type'
        }, 
        legend: {
            display: true,
            position: 'left',
        },
        Response: true
    }
});

</script>

<script type="text/javascript">
         
    // const aValues = [<%=Bulan %>];

    const aValues = <%=DateSeries %>;
    const bValues = <%=TotalActivity %>

    new Chart("myChartx", {
        type: "line",
        data: {
            labels: aValues,
            datasets: [{
                fill: false,
                lineTension: 0,
                backgroundColor: 'dodgeblue',
                borderColor: "cadetblue",
                data: bValues,
            //  label: 'In Milyar',
            }]
        },
        options: {
            legend: { display: false },
            responsive: true,
            maintainAspectRatio: false,
            title: {
                display: true,
                text: 'Activities Trend'
            },
            scales: {
                x: {
                    beginAtZero: true,
                    type: 'time',
                    time: {
                        unit: 'day'
                    },
                   min: 0
                },
                yAxes: [{
                    ticks: {
                        beginAtZero: true,
                        max: 500
                    }
                }]
            },
        }
    });
</script>

<script type="text/javascript">
   <%-- $('#<%=btnexport.ClientID %>').click(function () {
        var myChart = new Chart(document.getElementById('myChart'));

        var image = myChart.toBase64Image();
        console.log(image);

        $('#hdnimage').val(image);
    });--%>
</script>

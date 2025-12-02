<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Calendar.aspx.cs" Inherits="TACT.WEB.Appointment.Calendar" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Proposal List</title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0, user-scalable=no" />
    <meta content="A fully featured admin theme which can be used to build CRM, CMS, etc." name="description" />
    <meta content="Coderthemes" name="author" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />

     <!-- Plugins css-->
   <link href="../plugins/select2/css/select2.css" rel="stylesheet" />

    <!-- App css -->
    <link href="../assets/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <link href="../assets/icons.css" rel="stylesheet" type="text/css" />
    <link href="../assets/style.css" rel="stylesheet" type="text/css" />

    <script src="../javascript/modernizr.min.js"></script>

    <link href="../assets/jquery-ui.css" rel="stylesheet" />

    <link href="../plugins/bootstrap-datepicker/css/bootstrap-datepicker.min.css" rel="stylesheet" />

    <%--<link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/bootstrap-datetimepicker/4.7.14/css/bootstrap-datetimepicker.css" integrity="sha512-cOGz9gyEibwgs1MVDCcfmQv6mPyUkfvrV9TsRbTuOA12SQnLzBROihf6/jK57u0YxzlxosBFunSt4V75K6azMw==" crossorigin="anonymous" referrerpolicy="no-referrer" />--%>
    <link href="../plugins/bootstrap-datetimepicker/bootstrap-datetimepicker.css" rel="stylesheet" />

    <link href="https://fullcalendar.io/docs/dist/demo-to-codepen.css" rel="stylesheet" />

    <link href="../plugins/dropzone/dropzone.css" rel="stylesheet" />
    <!-- Sweet Alert css -->
    <link href="../plugins/sweet-alert/sweetalert2.min.css" rel="stylesheet" type="text/css" />


    <!-- jQuery  -->
    <script src="../Javascript/jquery-1.12.0.min.js"></script>
    <script src="../Javascript/popper.min.js"></script>
    <script src="../Javascript/bootstrap.min.js"></script>
    <script src="../Javascript/waves.js"></script>
    <script src="../Javascript/jquery.slimscroll.js"></script>

    <script src="../Javascript/jquery-ui.js"></script>

        <!-- Toastr css -->
    <link href="../plugins/jquery-toastr/jquery.toast.min.css" rel="stylesheet" />
  
        <!-- Modal -->
    <link href="../plugins/custombox/css/custombox.min.css" rel="stylesheet" />
    
    <!-- Tooltipster css -->
    <link rel="stylesheet" href="../plugins/tooltipster/tooltipster.bundle.min.css" />
        <!-- DataTables -->
    <link href="../plugins/datatables/dataTables.bootstrap4.min.css" rel="stylesheet" type="text/css" />
    <link href="../plugins/datatables/buttons.bootstrap4.min.css" rel="stylesheet" type="text/css" />
    <!-- Responsive datatable examples -->
    <link href="../plugins/datatables/responsive.bootstrap4.min.css" rel="stylesheet" type="text/css" />
    
    <style>
        div.swal2-shown:not(.swal2-no-backdrop):not(.swal2-toast-shown) {
            overflow-y: visible !important;
            height: 800px
        }

        label {
            font-weight: 600;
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

        table.dataTable td {
            font-size: 0.88em;
        }

        .form-group {
            position: relative;
        }


        li.parsley-required {
            color: red;
            position: absolute;
            top: 100%;
            left: 0; 
        }

        html, body {
            margin: 0;
            padding: 0;
            font-family: Arial, Helvetica Neue, Helvetica, sans-serif;
            font-size: 14px;
        }

        #calendar {
            max-width: 1100px;
            margin: 40px auto;
        }


        .fc .fc-button-group > .fc-button {
            background-color: #17a2b8;
            border-color: cadetblue;
        }

        .fc .fc-daygrid-event-harness {
            width:fit-content;
        }

        .fc .fc-daygrid-body-balanced .fc-daygrid-day-events {
            white-space: nowrap;
            overflow: hidden;
        }

        @keyframes spin {
            0% {
                transform: rotate(0deg);
            }

            100% {
                transform: rotate(360deg);
            }
        }

        /* Hide loader when page is loaded */
        .loader-hidden {
            opacity: 0;
            pointer-events: none;
        }

        /* Additional styling for your page content */
        .main-content {
            padding: 20px;
        }

        @media screen and (max-width: 600px) {
            .col-5 {
                max-width: 100%;
            }

            .col-6 {
                max-width: 100%;
            }
        }
    </style>

        <script type="text/javascript">
            function jv_openModal_root() {
                setTimeout(function () { $('#lnkopenGroup').click(); $("div").remove(".tooltip"); window.top.cekResize(); }, 200);
            }
            history.pushState(null, null, location.href);
            window.onpopstate = function () {
                history.go(1);
            };
         

            function SweetAlert(errMsg) {

                setTimeout(function () {

                    swal(
                        {
                            type: 'success',
                            title: errMsg,
                            confirmButtonClass: 'btn btn-confirm mt-2'
                        }
                    ).then(function () {
                        window.location.reload(true);
                    })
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

            function sweetAlertConfirm(btnDelete, errMsg) {
                if (btnDelete.dataset.confirmed) {
                    // The action was already confirmed by the user, proceed with server event
                    btnDelete.dataset.confirmed = false;
                    return true;
                } else {
                    // Ask the user to confirm/cancel the action
                    event.preventDefault();
                    swal({
                        title: errMsg,
                        confirmButtonClass: 'btn btn-confirm mt-2',
                        cancelButtonClass: 'btn btn-danger mt-2',
                        type: 'warning',
                        showCancelButton: true,
                        confirmButtonText: "Yes",
                        cancelButtonText: "No",
                    })
                        .then(function () {
                            // Set data-confirmed attribute to indicate that the action was confirmed
                            btnDelete.dataset.confirmed = true;
                            btnDelete.click();
                        }).catch(function (reason) {
                            // The action was canceled by the user
                            return false
                        });
                }
            }
         
            function sweetAlertsave(btnSimpan, errMsg) {
                if (btnSimpan.dataset.confirmed) {
                    // The action was already confirmed by the user, proceed with server event
                    btnSimpan.dataset.confirmed = false;
                    return true;
                } else {
                    // Ask the user to confirm/cancel the action
                    event.preventDefault();
                    swal({
                        title: errMsg,
                        confirmButtonClass: 'btn btn-confirm mt-2',
                        cancelButtonClass: 'btn btn-danger mt-2',
                        type: 'warning',
                        showCancelButton: true,
                        confirmButtonText: "Yes",
                        cancelButtonText: "No",
                    })
                        .then(function () {
                            // Set data-confirmed attribute to indicate that the action was confirmed
                            btnSimpan.dataset.confirmed = true;
                            btnSimpan.click();
                            // btnSimpan.disabled = true;
                            return true;

                        }).catch(function (reason) {
                            // The action was canceled by the user
                            return false
                        });
                }
            } 

            function EventAlert(errMsg) {

                setTimeout(function () {
                    swal(
                        {
                            title: errMsg,
                            type: 'info',
                            showConfirmButton: false,
                            timer: 4000
                        }
                    ).catch(swal.noop)
                }, 100);

            }

            document.onreadystatechange = function () {
                if (document.readyState !== "complete") {
                    document.querySelector(".loader-container").classList.remove("loader-hidden");
                } else {
                    // Hide loader when page is fully loaded
                    setTimeout(function () {
                        document.querySelector(".loader-container").classList.add("loader-hidden");
                    }, 500); // Small delay to ensure everything is rendered
                }
            };

            // Show loader when any postback occurs
            function showLoader() {
                document.querySelector(".loader-container").classList.remove("loader-hidden");
                return true;
            }
            
            $(document).ready(InIEvent);
            function InIEvent() {
                $("div").remove(".tooltip");
                $.getScript("../javascript/jquery.core.js");

                $('#LnkAdd').tooltipster({
                    animation: 'grow'
                });

                $('.uang').each(function () {
                    if ($(this).text().trim() === '') {
                        $(this).text('0');
                    }
                });

                $('.startdate').datepicker({
                    autoclose: true,
                    format: 'yyyy-mm-dd',
                    todayHighlight: true,
                    startDate: "-2d",
                    endDate: "today"
                });

                $('.enddate').datepicker({
                    autoclose: true,
                    format: 'yyyy-mm-dd',
                    todayHighlight: true,
                    startDate: "-1d",
                    endDate: "today"
                });

                $('.tanggal').datepicker({
                    autoclose: true,
                    format: 'dd-M-yyyy',
                    todayHighlight: true,
                });

                
                let hasil = '';
                let i = 0;

               
             
                function BindDataTable() {
                    var table = $('#GRData').dataTable({
                        "order": [],
                        "paging": false,
                        "pageLength": 10,
                        "columnDefs": [{
                            "targets": 'no-sort',
                            "orderable": false,
                        }],
                        ordering: [[0, 'asc']],
                        "scrollX": true,
                        retrieve: true,
                        responsive: true
                    });

                    var tableX = $('#GRDT').dataTable({
                        "order": [],
                        "pageLength": 10,
                        "columnDefs": [{
                            "targets": 'no-sort',
                            "orderable": false,
                        }],
                        responsive: true,
                        ordering: [[0, 'asc']],
                        "scrollX": true,
                        retrieve: true,
                        dom: 'Bfrtip',  // Display buttons at the top of the table
                        buttons: [
                            {
                                extend: "excel",
                                titleAttr: 'Export to Excel',
                                text: 'Excel',
                            },
                            {
                                extend: "csv",
                                titleAttr: 'Export to CSV',
                                text: 'CSV',
                            }
                        ]
                    });
                }

                $(function () {
                    BindDataTable();

                    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(BindDataTable);
                });

                $.fn.dataTable.Buttons.defaults.dom.button.className = 'btn btn-secondary mr-2';

                $(".dataTables_scrollHeadInner").css({ "width": "100%" });

                $(".table ").css({ "width": "100%" });

                $('form').parsley();

            }

        </script>

    </head>
<body>
    <!-- Page Loader -->
    <div class="loader-container">
        <div class="loader"></div>
    </div>

    <form id="form1" runat="server" enctype="multipart/form-data">
        <asp:ScriptManager ID="ScriptManager1" runat="server" EnableCdn="true"></asp:ScriptManager> 
        <script type="text/javascript">
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(InIEvent);
        </script>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
             <asp:LinkButton ID="LinkButton1" runat="server"></asp:LinkButton>   <!-- delete  -->
            <%--<asp:LinkButton ID="LinkButton1" runat="server" OnClick="LinkButton1_Click"></asp:LinkButton>--%>   <!-- delete  -->
             <div class="container-fluid">

                 <div id='calendar'></div>
                 <div>
                     <asp:Label ID="vx" runat="server"></asp:Label>
                 </div>
                 <asp:Panel ID="Pnlfooter" Visible="false" runat="server">
                     <div class="row">
                         <div class="col-md-12">
                             <div class="card-box">
                                 <div class="card-box table-responsive">
                                     <%--<asp:Button ID="btnSimpan" class="btn btn-success waves-light text-white" OnClientClick="return confirm('Apakah anda yakin ingin menyimpan data ini ?');" runat="server" Text="Save" OnClick="btnSimpan_Click" />--%>
                                 </div>
                             </div>
                         </div>
                     </div>

                 </asp:Panel>
                 
            </div> 
            
        <!-- end wrapper -->
        </ContentTemplate>
            <Triggers>
               
               <%-- <asp:PostBackTrigger ControlID="btnshow" />--%>
               
            </Triggers>
        </asp:UpdatePanel>
    </form>
</body>
<script>
    function formatToDDMMYYYY(date) {
        const day = String(date.getDate()).padStart(2, '0'); // Get day and pad with leading zero if needed
        const month = String(date.getMonth() + 1).padStart(2, '0'); // Get month (0-indexed) and pad
        const year = date.getFullYear(); // Get full year

        return `${day}-${month}-${year}`;
    }

    document.addEventListener('DOMContentLoaded', function () {
        
        var calendarEl = document.getElementById('calendar');

        var calendar = new FullCalendar.Calendar(calendarEl, {
            timeZone: 'UTC',
            themeSystem: 'bootstrap5',
            headerToolbar: {
                left: 'prev,next today',
                center: 'title',
                right: 'dayGridMonth,timeGridWeek,timeGridDay,listMonth'
            },
            aspectRatio: 2,
            //contentHeight: 'auto',
            weekNumbers: true,
            dayMaxEvents: true, // allow "more" link when too many events
            events: <%= DataEvents %>,
            eventDisplay: 'list-item',
            eventClick: function (info) {
                const startDate = new Date(info.event.start);
                const endDate = new Date(info.event.end ? info.event.end : info.event.start);
                const formattedStartDate = formatToDDMMYYYY(startDate);
                const formattedEndDate = formatToDDMMYYYY(endDate);

                // alert('Event: ' + info.event.title + '\r\n' + 'Start: ' + formattedStartDate + '\r\n' + 'End: ' + formattedEndDate);
                console.log(info.event.start);
                EventAlert(info.event.title + '\r\n' + 'Start: ' + formattedStartDate + '\r\n' + 'End: ' + formattedEndDate);

                info.el.style.borderColor = 'grey';
            }
           
        });
       
        console.log('<%= DataEvents %>');
        calendar.render();

    });
</script>
<!-- App js -->
<script src="../Javascript/jquery.app.js"></script>
<!-- Toastr js -->
<script src="../plugins/jquery-toastr/jquery.toast.min.js" type="text/javascript"></script>
<!-- Sweet Alert Js  -->
<script src="../plugins/sweet-alert/sweetalert2.min.js"></script>

<!-- Parsley js -->
<script type="text/javascript" src="../plugins/parsleyjs/parsley.min.js"></script>
<script src="../plugins/select2/js/select2.js" type="text/javascript"></script>

<!-- Tooltipster js -->
<script src="../plugins/tooltipster/tooltipster.bundle.min.js"></script>

<!-- Required datatable js -->
<script src="../plugins/datatables/jquery.dataTables.min.js"></script>
<script src="../plugins/datatables/dataTables.bootstrap4.min.js"></script>

<!-- Responsive examples -->
<script src="../plugins/datatables/dataTables.responsive.min.js"></script>
<script src="../plugins/datatables/responsive.bootstrap4.min.js"></script>

<script src="../plugins/moment/moment.js"></script>
<script src="../plugins/bootstrap-datepicker/js/bootstrap-datepicker.min.js"></script>
<%--<script src="https://cdnjs.cloudflare.com/ajax/libs/bootstrap-datetimepicker/4.7.14/js/bootstrap-datetimepicker.min.js" integrity="sha512-PDFb+YK2iaqtG4XelS5upP1/tFSmLUVJ/BVL8ToREQjsuXC5tyqEfAQV7Ca7s8b7RLHptOmTJak9jxlA2H9xQA==" crossorigin="anonymous" referrerpolicy="no-referrer"></script>--%>
<script src="../plugins/bootstrap-datetimepicker/bootstrap-datetimepicker.min.js"></script>

<script src="https://cdn.jsdelivr.net/npm/fullcalendar@6.1.17/index.global.min.js"></script>

<script src="../plugins/dropzone/dropzone.js"></script>


<!-- Buttons examples -->
<script src="../plugins/datatables/dataTables.buttons.min.js"></script>
<script src="../plugins/datatables/buttons.bootstrap4.min.js"></script>
<script src="../plugins/datatables/jszip.min.js"></script>
<script src="../plugins/datatables/pdfmake.min.js"></script>
<script src="../plugins/datatables/vfs_fonts.js"></script>
<script src="../plugins/datatables/buttons.html5.min.js"></script>
<script src="../plugins/datatables/buttons.print.min.js"></script>
<!-- Key Tables -->
<script src="../plugins/datatables/dataTables.keyTable.min.js"></script>
<script src="../javascript/jquery.core.js"></script>

</html>

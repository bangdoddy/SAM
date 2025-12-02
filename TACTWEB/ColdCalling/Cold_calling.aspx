<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Cold_calling.aspx.cs" Inherits="TACT.WEB.ColdCalling.Cold_calling" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Cold Calling Activities</title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0, user-scalable=no" />
    <meta content="A fully featured admin theme which can be used to build CRM, CMS, etc." name="description" />
    <meta content="Coderthemes" name="author" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />

    <!-- Plugins css-->
    <link href="../plugins/bootstrap-select/css/bootstrap-select.min.css" rel="stylesheet" />

    <!-- App css -->
    <link href="../assets/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <link href="../assets/icons.css" rel="stylesheet" type="text/css" />
    <link href="../assets/style.css" rel="stylesheet" type="text/css" />

    <script src="../javascript/modernizr.min.js"></script>

    <link href="../assets/jquery-ui.css" rel="stylesheet" />

    <link href="../plugins/bootstrap-datepicker/css/bootstrap-datepicker.min.css" rel="stylesheet" />
    <%--<link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/bootstrap-datetimepicker/4.7.14/css/bootstrap-datetimepicker.css" integrity="sha512-cOGz9gyEibwgs1MVDCcfmQv6mPyUkfvrV9TsRbTuOA12SQnLzBROihf6/jK57u0YxzlxosBFunSt4V75K6azMw==" crossorigin="anonymous" referrerpolicy="no-referrer" />--%>
    <link href="../plugins/bootstrap-datetimepicker/bootstrap-datetimepicker.css" rel="stylesheet" />

    <!-- Sweet Alert css -->
    <link href="../plugins/sweet-alert/sweetalert2.min.css" rel="stylesheet" type="text/css" />

    <link href="../plugins/select2/css/select2.css" rel="stylesheet" />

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
            opacity: 0.78;
        }

        table.dataTable th {
            height: 30px;
        }

        .form-group {
            position: relative;
        }

        li.parsley-required {
            color: red;
            position: absolute;
            top: 100%;
            left: 3%;
        }

        .select2-selection__rendered {
            line-height: 31px !important;
        }

        .select2-container .select2-selection--single {
            height: 35px !important;
        }

        .select2-selection__arrow {
            height: 34px !important;
        }

        @keyframes spin {
            0% {
                transform: rotate(0deg);
            }

            100% {
                transform: rotate(360deg);
            }
        }

        /* Softphone modal styles */
        .softphone-anim {
            width: 140px;
            height: 140px;
            border-radius: 50%;
            background: rgba(52,152,219,0.1);
            position: relative;
            margin: 0 auto;
        }

            .softphone-anim::before,
            .softphone-anim::after {
                content: "";
                position: absolute;
                top: 50%;
                left: 50%;
                width: 40px;
                height: 40px;
                margin: -20px 0 0 -20px;
                border-radius: 50%;
                background: #3498db;
                opacity: 0.85;
                animation: pulse 1.6s ease-out infinite;
            }

            .softphone-anim::after {
                animation-delay: 0.8s;
                background: #2ecc71;
            }

        @keyframes pulse {
            0% { transform: scale(1); opacity: 0.9; }
            70% { transform: scale(2.6); opacity: 0; }
            100% { transform: scale(2.6); opacity: 0; }
        }

        .call-timer {
            font-size: 1.6rem;
            font-weight: 600;
            letter-spacing: 0.04em;
        }
        .status-dot {
            display: inline-block;
            width: 10px;
            height: 10px;
            border-radius: 50%;
            margin-right: 6px;
        }
        .dot-ok { background-color: #28a745; }
        .dot-warn { background-color: #ffc107; }
        .dot-error { background-color: #dc3545; }
        /* Dialpad sizing */
        .dialpad .btn {
            width: 72px;
            height: 56px;
            font-size: 20px;
            margin: 0 6px;
        }
        #spDisplay {
            font-size: 20px;
            height: 44px;
        }
        @media (max-width: 576px) {
            .dialpad .btn { width: 84px; height: 64px; font-size: 24px; }
            #spDisplay { font-size: 22px; height: 48px; }
        }

        /* Hide loader when page is loaded */
        .loader-hidden {
            opacity: 0;
            pointer-events: none;
        }

        div.swal2-shown:not(.swal2-no-backdrop):not(.swal2-toast-shown) {
            overflow-y: visible !important;
            height: 800px
        }

        label {
            font-weight: 600;
        }

        li.parsley-required {
            color: red;
        }

        .modal-body {
            max-height: calc(100vh - 200px);
            overflow: auto;
        }

        @media screen and (min-width: 576px) {
            .modal-dialog {
                max-width: 1024px;
                margin: 1.75rem auto;
            }
        }

        @media screen and (min-width: 576px) {
            #modalImport > div.modal-dialog {
                max-width: 800px;
                max-height: 400px;
                margin: 1.75rem auto;
            }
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
        function preventHtml5Validation(button) {
            // Temporarily remove required attributes
            var requiredFields = document.querySelectorAll('input[required]');
            requiredFields.forEach(function (field) {
                field.setAttribute('data-was-required', 'true');
                field.removeAttribute('required');
            });

            // Handle select/dropdown elements with required attribute
            var requiredSelects = document.querySelectorAll('select[required]');
            requiredSelects.forEach(function (select) {
                select.setAttribute('data-was-required', 'true');
                select.removeAttribute('required');
            });

            // Re-add required attributes after a short delay
            setTimeout(function () {
                requiredFields.forEach(function (field) {
                    if (field.getAttribute('data-was-required') === 'true') {
                        field.setAttribute('required', 'required');
                        field.removeAttribute('data-was-required');
                    }
                });

                // Restore required attributes for selects
                requiredSelects.forEach(function (select) {
                    if (select.getAttribute('data-was-required') === 'true') {
                        select.setAttribute('required', 'required');
                        select.removeAttribute('data-was-required');
                    }
                });
            }, 100);

            return true;
        }

        function jv_openModal_root() {
            setTimeout(function () { $('#lnkopenmodal').click(); $("div").remove(".tooltip"); window.top.cekResize(); }, 200);
        }

        function jv_openModal_import() {
            setTimeout(function () { $('#lnkopenImport').click(); $("div").remove(".tooltip"); window.top.cekResize(); }, 200);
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
                    // window.location.reload(true);
                    redirectFromLead();
                })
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

        function redirectFromLead() {
            var url_string = window.location.href;
            var url = new URL(url_string);
            var src = url.searchParams.get("src");

            if (src == 'leads') {
                window.location.href = '/Leads/Index.aspx';
            } else {
                window.location.href = '<%=Request.Url.AbsolutePath %>';
            }
        }

        function isnumerickey(e) {

            if (window.event)
                var txt = window.event.keyCode; // IE
            else
                var txt = e.which;

            if (txt > 31 && (txt < 48 || txt > 57)) {

                if (txt == 43) {
                    return true;
                }
                if (txt == 44) {
                    return true;
                }
                if (txt == 46) {
                    return true;
                }
                else {
                    //alert("Input is Number only")
                    return false;
                }

            }
            return true;
        }

        function Mindiff(start, end) {
            //start = document.getElementById("start").value; //to update time value in each input bar
            //end = document.getElementById("end").value; //to update time value in each input bar

            start = start.split(":");
            end = end.split(":");
            var startDate = new Date(0, 0, 0, start[0], start[1], 0);
            var endDate = new Date(0, 0, 0, end[0], end[1], 0);
            var diff = endDate.getTime() - startDate.getTime();
            var hours = Math.floor(diff / 1000 / 60 / 60);
            diff -= hours * 1000 * 60 * 60;
            var minutes = Math.floor(diff / 1000 / 60);
            console.log(minutes);

            return (hours * 60) + parseInt(minutes < 9 ? "0" : "0") + minutes;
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


            $('#<%=txtendtime.ClientID %>').on('blur', function () {
                var time1 = $('#<%=txtstarttime.ClientID %>').val();
                var time2 = $('#<%=txtendtime.ClientID %>').val();

                $('#<%=txtDuration.ClientID %>').val(Mindiff(time1, time2));
            });

            $('#<%=txtend.ClientID %>').on('change', function () {
                var startdate = new Date($('#<%=txtend.ClientID %>').val());
                var enddate = new Date($(this).val());

                if (enddate < startdate) {
                    alert('End date cannot smaller than Start date');
                    return;
                }
            });

            $('.tanggal').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy',
                todayHighlight: true,
            });

            $('.startdate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy',
                todayHighlight: true,
                // startDate: "today",
                // endDate: "today"
            });

            $('.enddate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy',
                todayHighlight: true,
                // startDate: "today",
                // endDate: "+1d"
            });

            $('.starttime').datetimepicker({
                format: 'HH:mm:ss',
            });

            $('.endtime').datetimepicker({
                format: 'HH:mm:ss',
            });

            $('.tanggal').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy',
                todayHighlight: true
            });

            $('#ddlleads').select2({

            });

            $('#apiResultModal').on('click', '#paramsOkay', function (e) {
                console.log($('#recipient-name').text());
                console.log(e);
            });

           
            $('.selectpicker').selectpicker();

            function BindDataTable() {
                var table = $('#gvApiResult').dataTable({
                    "order": [],
                    "pageLength": 5,
                    "lengthMenu": [[100, "All", 50, 10, 5], [100, "All", 50, 10, 5]],
                    "columnDefs": [{
                        "targets": 'no-sort',
                        "orderable": false,
                    }],
                    ordering: [[0, 'asc']],
                    "scrollX": true,
                    retrieve: true
                });

                var tableX = $('#GRDT').dataTable({
                    "order": [],
                    "pageLength": 10,
                    "columnDefs": [{
                        "targets": 'no-sort',
                        "orderable": false,
                    }],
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
                <asp:LinkButton ID="LinkButton1" runat="server"></asp:LinkButton>
                <!-- delete  -->
                <%--<asp:LinkButton ID="LinkButton1" runat="server" OnClick="LinkButton1_Click"></asp:LinkButton>--%>
                <!-- delete  -->
                <div class="container-fluid">
                    <%--<div class="row">
                    <div class="col-sm-12">
                        <div class="page-title-box">
                            <div class="btn-group pull-right">
                                <ol class="breadcrumb hide-phone p-0 m-0">
                                    <li class="breadcrumb-item"><a href="#">Smart</a></li>
                                    <li class="breadcrumb-item"><a href="#">Kredit Mikro</a></li>
                                    <li class="breadcrumb-item"><a href="#">Master</a></li>
                                    <li class="breadcrumb-item"><a href="Trn_DTOT.aspx">Cold Calling Menu</a></li>
                                </ol>
                            </div>
                            <h4 class="page-title">Cold Calling Activities</h4>
                           
                        </div>
                    </div>
                </div>--%>

                    <!-- Panel Header -->
                    <asp:Panel ID="pnlHeader" runat="server">
                        <div class="col-12">
                            <div class="form-group d-flex" id="headersec">
                                <div class="col justify-content-start" style="padding-left: 0">
                                    <span>
                                        <h5 class="header-title text-muted">COLD CALLING ACTIVITIES</h5>
                                    </span>
                                </div>

                                <div class="col justify-content-end text-right">
                                    <asp:LinkButton ID="lnkAdd" runat="server" CssClass="btn btn-info" OnClick="lnkAdd_Click"><i class="fa fa-plus"></i> Add New</asp:LinkButton>
                                    <asp:LinkButton ID="lnkImport" runat="server" CssClass="btn btn-info" OnClick="lnkImport_Click"><i class="fa fa-download"></i> Import</asp:LinkButton>
                                </div>
                            </div>
                        </div>

                    </asp:Panel>

                    <asp:Panel ID="pnlResult" runat="server" Visible="false" CssClass="rounded bg-white shadow">
                        <div class="row clearfix m-b-30">
                            <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
                                <div class="row">
                                    <div>
                                        <div class="card-box ribbon-box">
                                            <div class="ribbon ribbon-custom">ADD / EDIT ACTIVITIES</div>
                                            <p class="text-muted font-14 m-b-30"></p>
                                            <div class="form-group col-md-12 p-3 mt-2">
                                                <asp:Panel ID="pnlInput" runat="server" CssClass="rounded">
                                                    <div class="col-6 float-sm-start">
                                                        <div class="card-body p-2">
                                                            <asp:HiddenField ID="isedit" runat="server" Value="no" />
                                                            <asp:HiddenField ID="hdnSipWssUri" runat="server" />
                                                            <asp:HiddenField ID="hdnSipDomain" runat="server" />
                                                            <asp:HiddenField ID="hdnSipUser" runat="server" />
                                                            <asp:HiddenField ID="hdnSipPass" runat="server" />
                                                            <div class="form-group">
                                                                <label class="col-form-label p-1">Leads</label>
                                                                <asp:DropDownList ID="ddlleads" CssClass="form-control form-control-sm" runat="server" required="required"></asp:DropDownList>
                                                            </div>
                                                            <div>
                                                                <div class="row">
                                                                    <div class="form-group col-sm-12 col-md-9 col-xl-9">
                                                                        <label class="col-form-label p-1">Destination Number</label>
                                                                        <asp:TextBox ID="txtNumber" CssClass="form-control" runat="server" onkeypress="return isnumerickey(event);" required="required"></asp:TextBox>
                                                                        <asp:HiddenField ID="hdnreffno" runat="server" />
                                                                        <asp:HiddenField ID="hdnrecordid" runat="server" />
                                                                    </div>
                                                                    <div class="form-group col-sm-12 col-md-3 col-xl-3">
                                                                        <label class="d-block" style="margin-bottom: 0.12em">&nbsp;</label>
                                                                        <div>
                                                                            <asp:Button ID="btnGrab" runat="server" CssClass="btn btn-info btn-sm btn-block mb-1" Text="Get from PBX" UseSubmitBehavior="false" OnClick="btnGrab_Click" />
                                                                            <button type="button" id="btnCall" class="btn btn-success btn-sm btn-block mb-1"><i class="fa fa-phone"></i>&emsp;New Call</button>
                                                                            <!-- <button type="button" id="btnHangup" class="btn btn-danger btn-sm btn-block" disabled>Hangup</button> -->
                                                                        </div>
                                                                        <small class="text-muted d-block mt-1">
                                                                            <span id="sipIndicator" class="status-dot dot-error"></span>
                                                                            <span class="mr-1">SIP Status:</span> <span id="callStatus">Idle</span>
                                                                        </small>
                                                                        <small class="text-muted d-block">Reg: <span id="sipRegState">Unknown</span></small>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                            <div class="form-group">
                                                                <label class="col-form-label p-1">Customer Name</label>
                                                                <asp:TextBox ID="txtName" CssClass="form-control" runat="server" required="required" MaxLength="60"></asp:TextBox>
                                                            </div>
                                                            <div class="row form-group">
                                                                <div class="col">
                                                                    <label class="col-form-label p-1">Start Date</label>
                                                                    <asp:TextBox ID="txtstart" CssClass="form-control startdate" runat="server" required="required" AutoCompleteType="Disabled" onkeypress="return isnumerickey(event);"></asp:TextBox>
                                                                </div>
                                                                <div class="col">
                                                                    <label class="col-form-label p-1">Start Time</label>
                                                                    <asp:TextBox ID="txtstarttime" CssClass="form-control starttime" runat="server" required="required" AutoCompleteType="Disabled" MaxLength="8" onkeypress="return isnumerickey(event);"></asp:TextBox>
                                                                </div>
                                                            </div>

                                                            <div class="row form-group">
                                                                 <%--this original end date to avoid conflict with Webrtc--%>
                                                                
                                                                    <div class="col">
                                                                        <label class="col-form-label p-1">End Date</label>
                                                                        <asp:TextBox ID="txtend" CssClass="form-control enddate" runat="server" AutoCompleteType="Disabled" onkeypress="return isnumerickey(event);"></asp:TextBox>
                                                                        <%--<asp:TextBox ID="txtend2" CssClass="form-control enddate" runat="server" required="required" AutoCompleteType="Disabled" onkeypress="return isnumerickey(event);"></asp:TextBox>--%>
                                                                    </div>
                                                               
                  
                                                                    <div class="col">
                                                                         <%--this original end time to avoid conflict with Webrtc--%>
                                                                        <label class="col-form-label p-1">End Time</label>
                                                                        <asp:TextBox ID="txtendtime" CssClass="form-control endtime" runat="server" AutoCompleteType="Disabled" onkeypress="return isnumerickey(event);"></asp:TextBox>
                                                                        <%--<asp:TextBox ID="txtendtime2" CssClass="form-control endtime" runat="server" required="required" AutoCompleteType="Disabled" MaxLength="8" onkeypress="return isnumerickey(event);"></asp:TextBox>--%>
                                                                    </div>
                                                            </div>                                
                                                        </div>
                                                    </div>

                                                    <div class="col-5 float-start">
                                                        <div class="card-body p-2">

                                                            <div class="form-group">
                                                                <label for="txtDuration" class="col-form-label p-1">Duration</label>
                                                                <div class="input-group">
                                                                    <asp:TextBox ID="txtDuration" CssClass="form-control" runat="server"></asp:TextBox>
                                                                    <div class="input-group-append">
                                                                        <span class="input-group-text" id="basic-addon2">Minutes</span>
                                                                    </div>
                                                                </div>
                                                            </div>

                                                            <div class="form-group">
                                                                <label class="col-form-label p-1">Status</label>
                                                                <div class="d-flex">
                                                                    <asp:DropDownList ID="ddlstatus" CssClass="form-control" runat="server" required="required"></asp:DropDownList>         
                                                                </div>
                                                            </div>
                                                            <div class="form-group">
                                                                <label class="col-form-label p-1">Sub-Status</label>
                                                                <div class="d-flex">
                                                                    <asp:DropDownList ID="ddlsubstatus" CssClass="form-control" runat="server" required="required"></asp:DropDownList>
                                                                </div>
                                                            </div>
                                                            <div class="form-group">
                                                                <label class="col-form-label p-1">Remarks</label>
                                                                <asp:TextBox ID="txtRemark" CssClass="form-control" runat="server" TextMode="MultiLine" Rows="3" MaxLength="500"></asp:TextBox>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </asp:Panel>
                                            </div>
                                        </div>
                                    </div>

                                    <div>
                                        <div class="text-right p-3">
                                            <asp:Button ID="btnSave" class="btn btn-success waves-light text-white" runat="server" Text="Save" OnClick="btnSave_Click" OnClientClick="return sweetAlertsave(this,'Are you sure want to save ?');" />
                                            <asp:Button ID="btnUpdate" class="btn btn-success waves-light text-white" runat="server" Text="Update" Visible="false" />
                                            <asp:Button ID="btnDelete" class="btn btn-success waves-light text-white" runat="server" Text="Delete" Visible="false" />
                                            <asp:Button ID="btnCancel" class="btn btn-success waves-light text-white" runat="server" Text="Cancel" OnClientClick="redirectFromLead();" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <asp:Panel ID="pnltimeline" runat="server" CssClass="mt-2 ml-2 p-2 bg-white rounded" Visible="false">
                            <div class="accordion" id="accordion">
                                <div class="card accordion-item">
                                    <div class="accordion-header" id="headingOne">
                                        <a class="accordion-button bg-info text-white fw-bold" data-toggle="collapse" data-parent="#accordion" href="#collapseOne">Timeline
                                        </a>
                                    </div>
                                    <div id="collapseOne" class="collapse show p-3">
                                        <div class="accordion-body">
                                            <asp:Literal ID="litcoldcalling" runat="server"></asp:Literal>
                                        </div>
                                    </div>
                                </div>
                            </div>                 
                        </asp:Panel>
                    </asp:Panel>

                    <asp:Panel ID="pnlfront" runat="server" CssClass="ml-2 bg-white rounded shadow">
                        <div class="container-fluid row">
                            &emsp;
                            <div class="form-group col-sm-12 col-md-3 col-xl-3">
                                <label class="col-form-label">Show Data from </label>
                                <asp:DropDownList ID="ddlmember" runat="server" CssClass="form-control form-control-sm" AutoPostBack="true" OnSelectedIndexChanged="ddlmember_SelectedIndexChanged"></asp:DropDownList>
                            </div>
                            <div class="form-group col-sm-12 col-md-2 col-xl-2">
                                <label class="col-form-label">From Date </label>
                                <asp:TextBox ID="txtperiod1" runat="server" CssClass="form-control form-control-sm tanggal" AutoCompleteType="Disabled"></asp:TextBox>
                            </div>
                            <div class="form-group col-sm-12 col-md-2 col-xl-2">
                                <label class="col-form-label">To Date </label>
                                <asp:TextBox ID="txtperiod2" runat="server" CssClass="form-control form-control-sm tanggal" AutoCompleteType="Disabled"></asp:TextBox>
                            </div>
                            <div class="form-group col-sm-12 col-md-2 col-xl-2">
                                <label class="col-form-label d-block">&nbsp;&nbsp;&nbsp;</label>
                                <asp:Button ID="btnshow" runat="server" CssClass="btn btn-sm btn-info" Text="Show" OnClick="btnshow_Click" />
                            </div>
                            <div class="card-box">
                                <div class="form-row p-3">
                                    <div class="form-group" style="width: 100%;">
                                        <asp:GridView ID="GRDT" runat="server" CssClass="table table-bordered dataTable dt-responsive nowrap" ShowHeaderWhenEmpty="True" AutoGenerateColumns="False" OnRowCommand="GRDT_RowCommand" OnRowDataBound="GRDT_RowDataBound">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Reff No.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblreffno" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "reffno")%>'></asp:Label>
                                                        <asp:Label ID="lblstatusid" runat="server" Visible="false" Text='<%#DataBinder.Eval(Container.DataItem, "status")%>'></asp:Label>
                                                        <asp:Label ID="lblsubstatusid" Visible="false" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "sub_status")%>'></asp:Label>
                                                        <asp:HiddenField ID="hdnleadsid" runat="server" Value='<%#DataBinder.Eval(Container.DataItem, "leads_id")%>'></asp:HiddenField>
                                                        <asp:HiddenField ID="hdncoldcallingid" runat="server" Value='<%#DataBinder.Eval(Container.DataItem, "id")%>' />
                                                        <asp:HiddenField ID="hdnpbxid" runat="server" Value='<%#DataBinder.Eval(Container.DataItem, "pbx_record_id")%>' />
                                                    </ItemTemplate>
                                                    <HeaderStyle CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Customer Name">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblcustName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "cust_name")%>'></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Destination Number">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblnumber" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "dest_number")%>'></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Call Date">
                                                    <HeaderStyle CssClass="text-center font-weight-bold bg-light" Width="15%" />
                                                    <ItemStyle HorizontalAlign="Center" />
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbldate1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "start_date")%>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="End Date" Visible="false" >
                                                    <HeaderStyle CssClass="text-center font-weight-bold bg-light" Width="15%" />
                                                    <ItemStyle HorizontalAlign="Center" />
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbldate2" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "end_date")%>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Start Time" Visible="false">
                                                    <HeaderStyle CssClass="text-center font-weight-bold bg-light" />
                                                    <ItemStyle HorizontalAlign="Center" />
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbltime1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "start_time")%>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="End Time" Visible="false">
                                                    <HeaderStyle CssClass="text-center font-weight-bold bg-light" />
                                                    <ItemStyle HorizontalAlign="Center" />
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbltime2" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "end_time")%>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Duration (minute)">
                                                    <HeaderStyle CssClass="text-center font-weight-bold bg-light" />
                                                    <ItemStyle HorizontalAlign="Center" />
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblduration" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "duration")%>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Status">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblstatus" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "status_name")%>'></asp:Label>       
                                                    </ItemTemplate>
                                                    <HeaderStyle CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Remarks">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblremark" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "remark")%>'></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Created By">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbluser" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "created_by")%>'></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Action">
                                                    <HeaderStyle CssClass="text-center font-weight-bold bg-light" Width="10%"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                    <ItemTemplate>
                                                        <%-- <asp:LinkButton ID="btnView" runat="server" Visible="false" data-toggle="tooltip" data-placement="left" title="View Detail" CommandName="SET" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>"> <i class="fa fa-eye"></i></asp:LinkButton>--%>
                                                        <asp:LinkButton ID="btnEdit" runat="server" data-toggle="tooltip" data-placement="left" title="Edit" CommandName="SET" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>"> <i class="fa fa-edit fa-lg"></i></asp:LinkButton>
                                                        <asp:LinkButton ID="btnDelete" runat="server" UseSubmitBehavior="False" data-toggle="tooltip" data-placement="left" title="Delete" CommandName="SETDEL" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>" OnClientClick="return sweetAlertConfirm(this, 'Are you sure ?');"><i class="fa fa-remove"></i></asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>

                                    </div>
                                </div>

                            </div>

                        </div>

                    </asp:Panel>
                    <!-- Panel Edit -->

                    <asp:LinkButton ID="lnkopenmodal" runat="server" data-toggle="modal" data-target="#apiResultModal"></asp:LinkButton>
                    <div class="modal fade bs-example-modal-lg" id="apiResultModal" tabindex="-1" role="dialog" aria-labelledby="apiResultModalLabel" aria-hidden="true">
                        <div class="modal-dialog modal-xl" role="dialog">
                            <div class="modal-content"> 
                                <div class="modal-header">
                                    <h5 class="modal-title" id="apiResultModalLabel">PBX Call Records</h5>
                                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                        <span aria-hidden="true">&times;</span>
                                    </button>
                                </div>
                                <div class="modal-body">
                                    <div class="row mb-3">
                                        <div class="col-md-3">
                                            <label for="txtApiStartDate">Start Date</label>
                                            <asp:TextBox ID="txtApiStartDate" runat="server" CssClass="form-control startdate" AutoCompleteType="Disabled"></asp:TextBox>
                                        </div>
                                        <div class="col-md-3">
                                            <label for="txtApiEndDate">End Date</label>
                                            <asp:TextBox ID="txtApiEndDate" runat="server" CssClass="form-control enddate" AutoCompleteType="Disabled"></asp:TextBox>
                                        </div>
                                        <div class="col-md-3">
                                            <label for="txtApiExtNumber">Extension Number</label>
                                            <%--<asp:TextBox ID="txtApiExtNumber" runat="server" CssClass="form-control" placeholder="Filter by extension"></asp:TextBox>--%>
                                            <asp:DropDownList ID="ddlext" runat="server" CssClass="form-control form-control-sm">

                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-md-3">
                                            <label for="txtApiExtNumber">Status</label>             
                                            <asp:DropDownList ID="ddlApistatus" runat="server" CssClass="form-control form-control-sm">
                                                <asp:ListItem Value="NORMAL_CLEARING" Text="NORMAL CLEARING"></asp:ListItem>
                                                <asp:ListItem Value="ORIGINATOR_CANCEL" Text="ORIGINATOR CANCEL"></asp:ListItem>
                                                <asp:ListItem Value="USER_NOT_REGISTERED" Text="USER NOT REGISTERED"></asp:ListItem>
                                                    <asp:ListItem Value="NO_ANSWER" Text="NO ANSWER"></asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="row mb-3">
                                        <div class="col-md-12 text-right">
                                            <asp:Button ID="btnApiSearch" runat="server" OnClientClick="return preventHtml5Validation(this);" CssClass="btn btn-primary" Text="Search" OnClick="btnApiSearch_Click" />
                                        </div>
                                    </div>
                                    <div class="table-responsive">
                                        <asp:GridView ID="gvApiResult" runat="server" CssClass="table table-bordered table-striped nowrap dataTable" AutoGenerateColumns="False" OnRowCommand="gvApiResult_RowCommand" class="close" data-toggle="modal" data-dismiss="modal" data-target="#apiResultModal" OnRowDataBound="gvApiResult_RowDataBound">
                                            <Columns>
                                                <asp:ButtonField ButtonType="Button" CommandName="SelectRow" Text="Select" ControlStyle-CssClass="btn btn-sm btn-info" />
                                                <asp:BoundField DataField="caller" HeaderText="Caller" />
                                                <asp:BoundField DataField="source" HeaderText="Source" />
                                                <asp:BoundField DataField="called" HeaderText="Destination" />
                                                <asp:BoundField DataField="start_time" HeaderText="Start Time" />
                                                <asp:BoundField DataField="end_time" HeaderText="End Time" />
                                                <asp:BoundField DataField="duration" HeaderText="Duration ( minute )" />
                                                <asp:BoundField DataField="hangup_cause" HeaderText="Status" />
                                                <asp:BoundField DataField="record_id" HeaderText="Record ID" />
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                                <div class="modal-footer">
                                    <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>
                                </div>
                            </div>
                        </div>
                    </div>

                    <asp:LinkButton ID="lnkopenImport" runat="server" data-toggle="modal" data-target="#modalImport"></asp:LinkButton>
                    <div id="modalImport" class="modal fade bs-example-modal-lg" tabindex="-1" role="dialog" aria-labelledby="myLargeModalLabel" data-backdrop="static" data-keyboard="false" aria-hidden="true" aria-modal="true" style="display: none;">
                        <div class="modal-dialog">
                            <div class="modal-content">
                                <div class="modal-header">
                                    <button type="button" class="close" data-toggle="modal" data-dismiss="modal" id="Button5" runat="server" data-target="#modalList">×</button>
                                    <h4 class="modal-title" id="myLargeModalLabel5">Upload Data</h4>
                                </div>
                                <div class="modal-body">
                                    <!-- Form row -->
                                    <div class="row">
                                        <div class="col-lg-12">
                                            <div class="row">
                                                <div class="col-md-8">
                                                    <asp:Panel ID="pnlUpload" runat="server" CssClass="rounded">
                                                        <div class="card-body form-group p-2">
                                                            <div class="card-header">Upload Excel File</div>
                                                            <input type="file" id="file1" runat="server" class="form-control" accept=".xls, .xlsx" />
                                                            <div class="text-right p-2">
                                                                <asp:Button ID="btnUpload" runat="server" Text="Upload" CssClass="btn btn-info" OnClick="btnUpload_Click" />
                                                                <asp:Button ID="btnTemplate" runat="server" Text="Download Template" CssClass="btn btn-info ml-1" Visible="false" />
                                                                <asp:HyperLink ID="hyperlink1"
                                                                    NavigateUrl="~/Files/Coldcalling_template.xlsx"
                                                                    Text="Download Template"
                                                                    runat="server" CssClass="btn btn-info" />
                                                            </div>
                                                        </div>
                                                    </asp:Panel>
                                                </div>
                                            </div>
                                            <!-- end row -->
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <!-- /.modal-content -->
                        </div>
                    </div>
                    
                    <!-- Softphone Modal -->
                    <div class="modal fade" id="softphoneModal" tabindex="-1" role="dialog" aria-labelledby="softphoneLabel" aria-hidden="true">
                        <div class="modal-dialog modal-sm" role="document">
                            <div class="modal-content">
                                <div class="modal-header">
                                    <h5 class="modal-title" id="softphoneLabel">Softphone</h5>
                                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                        <span aria-hidden="true">&times;</span>
                                    </button>
                                </div>
                                <div class="modal-body">
                                    <div class="text-center">
                                        <div class="softphone-anim mb-3"></div>
                                        <div class="h6 mb-1">Status: <span id="spStatus">Idle</span></div>
                                        <div class="call-timer" id="spTimer">00:00</div>
                                        <div class="form-group d-flex justify-content-center mt-3">
                                            <input type="text" id="spDisplay" class="form-control text-center" style="max-width:220px" placeholder="Enter number" />
                                            <input type="hidden" id="hdndestnumber" runat="server" value="000000" />
                                        </div>
                                        <div class="mt-3">
                                            <div class="mb-2 dialpad">
                                                <div class="d-flex justify-content-center">
                                                    <div class="btn-group">
                                                        <button type="button" class="btn btn-light" data-digit="1">1</button>
                                                        <button type="button" class="btn btn-light" data-digit="2">2</button>
                                                        <button type="button" class="btn btn-light" data-digit="3">3</button>
                                                    </div>
                                                </div>
                                                <div class="d-flex justify-content-center mt-1">
                                                    <div class="btn-group">
                                                        <button type="button" class="btn btn-light" data-digit="4">4</button>
                                                        <button type="button" class="btn btn-light" data-digit="5">5</button>
                                                        <button type="button" class="btn btn-light" data-digit="6">6</button>
                                                    </div>
                                                </div>
                                                <div class="d-flex justify-content-center mt-1">
                                                    <div class="btn-group">
                                                        <button type="button" class="btn btn-light" data-digit="7">7</button>
                                                        <button type="button" class="btn btn-light" data-digit="8">8</button>
                                                        <button type="button" class="btn btn-light" data-digit="9">9</button>
                                                    </div>
                                                </div>
                                                <div class="d-flex justify-content-center mt-1">
                                                    <div class="btn-group">
                                                        <button type="button" class="btn btn-light" data-digit="*">*</button>
                                                        <button type="button" class="btn btn-light" data-digit="0">0</button>
                                                        <button type="button" class="btn btn-light" data-digit="#">#</button>
                                                    </div>
                                                </div>
                                                <div class="d-flex justify-content-center mt-1">
                                                    <div class="btn-group">
                                                        <button type="button" class="btn btn-secondary" id="spBackspace">&larr;</button>
                                                        <button type="button" class="btn btn-secondary" id="spClear">Clear</button>
                                                    </div>
                                                </div>
                                            </div>
                                            <button type="button" id="spCall" class="btn btn-success mr-1">Call</button>
                                            <button type="button" id="spHangup" class="btn btn-danger" disabled>Hangup</button>
                                            <button type="button" id="spEnd" class="btn btn-danger ml-1">End & Close</button>
                                            <button type="button" id="spProcess" class="btn btn-info ml-1 d-none">Proceed to Cold Calling</button>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <!-- Panel Filter -->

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
                <asp:PostBackTrigger ControlID="lnkAdd" />
                <asp:PostBackTrigger ControlID="btnSave" />
                <asp:PostBackTrigger ControlID="btnshow" />
                <asp:PostBackTrigger ControlID="txtendtime" />
                <asp:PostBackTrigger ControlID="ddlstatus" />
                <asp:PostBackTrigger ControlID="ddlmember" />
                <asp:PostBackTrigger ControlID="GRDT" />
                <asp:PostBackTrigger ControlID="btnGrab" />
                <asp:PostBackTrigger ControlID="btnApiSearch" />
                <asp:PostBackTrigger ControlID="btnUpload" />
                <asp:PostBackTrigger ControlID="gvApiResult" />
                
            </Triggers>
        </asp:UpdatePanel>
    </form>
</body>
<!-- App js -->
<script src="../Javascript/jquery.app.js"></script>
<!-- Toastr js -->
<script src="../plugins/jquery-toastr/jquery.toast.min.js" type="text/javascript"></script>
<!-- Sweet Alert Js  -->
<script src="../plugins/sweet-alert/sweetalert2.min.js"></script>

<!-- Parsley js -->
<script type="text/javascript" src="../plugins/parsleyjs/parsley.min.js"></script>
<script src="../plugins/bootstrap-select/js/bootstrap-select.js" type="text/javascript"></script>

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

<script src="../plugins/select2/js/select2.js" type="text/javascript"></script>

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

<!-- JsSIP and WebRTC call controller -->
<script src="../plugins/jssip/jssip-3.9.0.min.js?t=<%=DateTime.Now.Ticks.ToString() %>"></script>
<script>
    window.CCConfig = {
        pageUrl: '<%= ResolveUrl("~/ColdCalling/Cold_calling.aspx") %>',
        ids: {
            txtstart: '<%= txtstart.ClientID %>',
            txtend: '<%= txtend.ClientID %>',
            txtstarttime: '<%= txtstarttime.ClientID %>',
            txtendtime: '<%= txtendtime.ClientID %>',
            txtDuration: '<%= txtDuration.ClientID %>',
            hdnrecordid: '<%= hdnrecordid.ClientID %>',
            txtNumber: '<%= txtNumber.ClientID %>',
            hdnSipWssUri: '<%= hdnSipWssUri.ClientID %>',
            hdnSipDomain: '<%= hdnSipDomain.ClientID %>',
            hdnSipUser: '<%= hdnSipUser.ClientID %>',
            hdnSipPass: '<%= hdnSipPass.ClientID %>',
            ddlStatus: '<%= ddlstatus.ClientID %>',
            hdndestnumber: '<%= hdndestnumber.ClientID %>'
        }
    };
</script>
<script src="../WebRTC/js/utils.js?t=<%=DateTime.Now.Ticks.ToString() %>"></script>
<script src="../WebRTC/js/dsapi.1.23.0.js?t=<%=DateTime.Now.Ticks.ToString() %>"></script>
<script src="../Javascript/webrtc-call.js?t=<%=DateTime.Now.Ticks.ToString() %>"></script>

</html>

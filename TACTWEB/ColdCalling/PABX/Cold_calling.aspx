﻿<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Cold_calling.aspx.cs" Inherits="TACT.WEB.ColdCalling.Cold_calling" %>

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

            // Re-add required attributes after a short delay
            setTimeout(function () {
                requiredFields.forEach(function (field) {
                    if (field.getAttribute('data-was-required') === 'true') {
                        field.setAttribute('required', 'required');
                        field.removeAttribute('data-was-required');
                    }
                });
            }, 100);

            return true;
        }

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

              <%--  $('#<%=txtKtp.ClientID%>').on('change, keyup', function () {
                    var currentInput = $(this).val();
                    var fixedInput = currentInput.replace(/\D/g, '');
                    $(this).val(fixedInput);
                });--%>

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
                startDate: "-2d",
                endDate: "today"
            });

            $('.enddate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy',
                todayHighlight: true,
                startDate: "today",
                endDate: "+1d"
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

            $('.selectpicker').selectpicker();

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
                                </div>
                            </div>
                        </div>

                    </asp:Panel>

                    <asp:Panel ID="pnlResult" runat="server" Visible="false" CssClass="rounded bg-white shadow">
                        <div class="row clearfix">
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
                                                            <div>
                                                                <div class="row">                                  
                                                                    <div class="form-group col-sm-12 col-md-9 col-xl-9">
                                                                        <label class="col-form-label p-1">Destination Number</label>
                                                                        <asp:TextBox ID="txtNumber" CssClass="form-control" runat="server" onkeypress="return isnumerickey(event);" required="required"></asp:TextBox>
                                                                        <asp:HiddenField ID="hdnreffno" runat="server" />
                                                                    </div>
                                                                    <div class="form-group col-sm-12 col-md-2 col-xl-2">
                                                                        <label class="d-block" style="margin-bottom: 0.12em">&nbsp;</label>
                                                                        <asp:Button ID="btnGrab" runat="server" CssClass="btn btn-info" Text="Get from PBX" OnClientClick="return preventHtml5Validation(this);" />
                                                                    </div>
                                                                </div>
                                                            </div>
                                                            <div class="form-group">
                                                                <label class="col-form-label p-1">Customer Name</label>
                                                                <asp:TextBox ID="txtName" CssClass="form-control" runat="server" required="required"></asp:TextBox>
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
                                                                <div class="col">
                                                                    <label class="col-form-label p-1">End Date</label>
                                                                    <asp:TextBox ID="txtend" CssClass="form-control enddate" runat="server" required="required" AutoCompleteType="Disabled" onkeypress="return isnumerickey(event);"></asp:TextBox>
                                                                </div>
                                                                <div class="col">
                                                                    <label class="col-form-label p-1">End Time</label>
                                                                    <asp:TextBox ID="txtendtime" CssClass="form-control endtime" runat="server" required="required" AutoCompleteType="Disabled" MaxLength="8" OnTextChanged="txtendtime_TextChanged" onkeypress="return isnumerickey(event);"></asp:TextBox>
                                                                </div>
                                                            </div>

                                                            <div class="form-group">
                                                                <label for="txtDuration" class="col-form-label p-1">Duration</label>
                                                                <div class="input-group">
                                                                    <asp:TextBox ID="txtDuration" CssClass="form-control" runat="server" AutoCompleteType="Disabled" MaxLength="3" required="required" onkeypress="return isnumerickey(event);"></asp:TextBox>
                                                                    <div class="input-group-append">
                                                                        <span class="input-group-text" id="basic-addon2">Minutes</span>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="col-5 float-start">
                                                        <div class="card-body p-2">
                                                            <div class="form-group">
                                                                <label class="col-6 col-form-label p-1">Status</label>
                                                                <div class="d-flex">
                                                                    <asp:DropDownList ID="ddlstatus" CssClass="form-control" runat="server"></asp:DropDownList>
                                                                </div>
                                                            </div>
                                                            <div class="form-group">
                                                                <label class="col-6 col-form-label p-1">Sub-Status</label>
                                                                <div class="d-flex">
                                                                    <asp:DropDownList ID="ddlsubstatus" CssClass="form-control" runat="server"></asp:DropDownList>
                                                                </div>
                                                            </div>
                                                            <div class="form-group">
                                                                <label class="col-9 col-form-label p-1">Remarks</label>
                                                                <asp:TextBox ID="txtRemark" CssClass="form-control" runat="server" TextMode="MultiLine" Rows="3" MaxLength="500"></asp:TextBox>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </asp:Panel>
                                            </div>
                                        </div>
                                    </div>

                                    <div>
                                        <div class="text-right p-2">
                                            <asp:Button ID="btnSave" class="btn btn-success waves-light text-white" runat="server" Text="Save" OnClick="btnSave_Click" OnClientClick="return sweetAlertsave(this,'Are you sure want to save ?');" />
                                            <asp:Button ID="btnUpdate" class="btn btn-success waves-light text-white" runat="server" Text="Update" Visible="false" />
                                            <asp:Button ID="btnDelete" class="btn btn-success waves-light text-white" runat="server" Text="Delete" Visible="false" />
                                            <asp:Button ID="btnCancel" class="btn btn-success waves-light text-white" runat="server" Text="Cancel" OnClick="btnCancel_Click" OnClientClick="window.location.reload(true);" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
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
                                        <asp:GridView ID="GRDT" runat="server" CssClass="table table-bordered table-bordered js-basic-example dataTable" ShowHeaderWhenEmpty="True" AutoGenerateColumns="False" OnRowCommand="GRDT_RowCommand" OnRowDataBound="GRDT_RowDataBound">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Reff No.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblreffno" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "reffno")%>'></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle Height="30px" CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Customer Name">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblcustName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "cust_name")%>'></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle Height="30px" CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Destination Number">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblnumber" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "dest_number")%>'></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle Height="30px" CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Start Date">
                                                    <HeaderStyle CssClass="text-center font-weight-bold bg-light" Width="15%" />
                                                    <ItemStyle HorizontalAlign="Center" />
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbldate1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "start_date")%>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="End Date">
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
                                                    <HeaderStyle CssClass="text-center font-weight-bold bg-light" Width="10%" />
                                                    <ItemStyle HorizontalAlign="Center" />
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblduration" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "duration")%>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Status">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblstatus" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "status_name")%>'></asp:Label>
                                                        <asp:Label ID="lblstatusid" runat="server" Visible="false" Text='<%#DataBinder.Eval(Container.DataItem, "status")%>'></asp:Label>
                                                        <asp:Label ID="lblsubstatusid" Visible="false" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "sub_status")%>'></asp:Label>

                                                    </ItemTemplate>
                                                    <HeaderStyle Height="30px" CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Remarks" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblremark" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "remark")%>'></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle Height="30px" CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Approval" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblapproval" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "approval_status")%>'></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle Height="30px" CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Action">
                                                    <HeaderStyle CssClass="text-center font-weight-bold bg-light" Width="10%"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                    <ItemTemplate>
                                                        <%-- <asp:LinkButton ID="btnView" runat="server" Visible="false" data-toggle="tooltip" data-placement="left" title="View Detail" CommandName="SET" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>"> <i class="fa fa-eye"></i></asp:LinkButton>--%>
                                                        <asp:LinkButton ID="btnEdit" runat="server" data-toggle="tooltip" data-placement="left" title="Edit" CommandName="SET" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>"> <i class="fa fa-edit"></i></asp:LinkButton>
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

                    <div class="modal fade" id="apiResultModal" tabindex="-1" role="dialog" aria-labelledby="apiResultModalLabel" aria-hidden="true">
                        <div class="modal-dialog modal-lg" role="document">
                            <div class="modal-content">
                                <div class="modal-header">
                                    <h5 class="modal-title" id="apiResultModalLabel">PBX Call Records</h5>
                                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                        <span aria-hidden="true">&times;</span>
                                    </button>
                                </div>
                                <div class="modal-body">
                                    <div class="row mb-3">
                                        <div class="col-md-4">
                                            <label for="txtApiStartDate">Start Date</label>
                                            <asp:TextBox ID="txtApiStartDate" runat="server" CssClass="form-control startdate" AutoCompleteType="Disabled"></asp:TextBox>
                                        </div>
                                        <div class="col-md-4">
                                            <label for="txtApiEndDate">End Date</label>
                                            <asp:TextBox ID="txtApiEndDate" runat="server" CssClass="form-control enddate" AutoCompleteType="Disabled"></asp:TextBox>
                                        </div>
                                        <div class="col-md-4">
                                            <label for="txtApiExtNumber">Extension Number</label>
                                            <asp:TextBox ID="txtApiExtNumber" runat="server" CssClass="form-control" placeholder="Filter by extension"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row mb-3">
                                        <div class="col-md-12 text-right">
                                            <asp:Button ID="btnApiSearch" runat="server" OnClientClick="return preventHtml5Validation(this);"  CssClass="btn btn-primary" Text="Search" OnClick="btnApiSearch_Click" />
                                        </div>
                                    </div>
                                    <div class="table-responsive">
                                        <asp:GridView ID="gvApiResult" runat="server" CssClass="table table-bordered table-striped" AutoGenerateColumns="False" OnRowCommand="gvApiResult_RowCommand">
                                            <Columns>
                                                <asp:ButtonField ButtonType="Button" CommandName="SelectRow" Text="Select" ControlStyle-CssClass="btn btn-sm btn-info" />
                                                <asp:BoundField DataField="caller" HeaderText="Caller" />
                                                <asp:BoundField DataField="source" HeaderText="Source" />
                                                <asp:BoundField DataField="called" HeaderText="Destination" />
                                                <asp:BoundField DataField="start_time" HeaderText="Start Time" />
                                                <asp:BoundField DataField="end_time" HeaderText="End Time" />
                                                <asp:BoundField DataField="duration" HeaderText="Duration" />
                                                <asp:BoundField DataField="hangup_cause" HeaderText="Status" />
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

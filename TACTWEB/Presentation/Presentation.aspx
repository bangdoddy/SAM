<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Presentation.aspx.cs" Inherits="TACT.WEB.Presentation.Presentation" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Presentation List</title>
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
  
    <link href="../plugins/select2/css/select2.css" rel="stylesheet" />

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
        div.swal2-shown:not(.swal2-no-backdrop):not(.swal2-toast-shown) {
            overflow-y: visible !important;
            height: 800px
        }

        label {
            font-weight: 600;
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

        .select2-selection__rendered {
            line-height: 31px !important;
        }

        .select2-container .select2-selection--single {
            height: 35px !important;
        }

        .select2-selection__arrow {
            height: 34px !important;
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

        @media screen and (min-width: 576px) {
            #modalImport > div.modal-dialog {
                max-width: 800px;
                max-height: 400px;
                margin: 1.75rem auto;
            }
        }
    </style>

        <script type="text/javascript">
            function jv_openModal_root() {
                setTimeout(function () { $('#lnkopenGroup').click(); $("div").remove(".tooltip"); window.top.cekResize(); }, 200);
            }

            function jv_openModal_import() {
                setTimeout(function () { $('#lnkopenImport').click(); $("div").remove(".tooltip"); window.top.cekResize(); }, 200);
            }

            history.pushState(null, null, location.href);
            window.onpopstate = function () {
                history.go(1);
            };
         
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
                    startDate: "-2d",
                    endDate: "today"
                });

                $('.enddate').datepicker({
                    autoclose: true,
                    format: 'dd-M-yyyy',
                    todayHighlight: true,
                    startDate: "-1d",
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
                
                $('#ddlleads').select2({

                });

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
        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="true">
        <ContentTemplate>
             <asp:LinkButton ID="LinkButton1" runat="server"></asp:LinkButton>   <!-- delete  -->
            <%--<asp:LinkButton ID="LinkButton1" runat="server" OnClick="LinkButton1_Click"></asp:LinkButton>--%>   <!-- delete  -->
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
                                 <div class="col justify-content-start text-left">
                                    <span><h5 class="header-title text-muted">PRESENTATION ACTIVITIES</h5></span>
                                 </div>

                                 <div class="col justify-content-end text-right">
                                    <asp:LinkButton ID="lnkAdd" runat="server" CssClass="btn btn-info" OnClick="lnkAdd_Click"><i class="fa fa-plus"></i> Add New</asp:LinkButton>
                                    <asp:LinkButton ID="lnkImport" runat="server" CssClass="btn btn-info" OnClick="lnkImport_Click"><i class="fa fa-download"></i> Import</asp:LinkButton>
                             </div>
                         </div>
                        
                    
                 </asp:Panel>

                 <asp:Panel ID="pnlResult" runat="server" Visible="false" CssClass="rounded bg-white shadow">
                      <div class="row clearfix">
                           <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
                               <div class="row overflow-auto" style="max-height: 910px">
                                   <div>
                                     <div class="card-box ribbon-box">
                                         <div class="ribbon ribbon-custom">ADD / EDIT ACTIVITIES</div>
                                          <p class="text-muted font-14 m-b-30"></p>
                                         <div class="form-group col-md-12 p-3 mt-2">                
                                             <asp:Panel ID="pnlInput" runat="server" CssClass="rounded">
                                                 <div class="col-6 float-start">
                                                    <div class="card-body p-2">
                                                     <asp:HiddenField ID="isedit" runat="server" Value="no" />
                                                        <div class="form-group">
                                                            <label class="col-form-label p-1">Leads</label>
                                                            <asp:DropDownList ID="ddlleads" CssClass="form-control" runat="server" required="required"></asp:DropDownList>
                                                        </div>
                                                        <div class="form-group">
                                                            <label class="col-6 col-form-label p-1">Presentation Name</label>
                                                            <div class="d-flex">
                                                                <asp:TextBox ID="txtpresentation" CssClass="form-control" runat="server" MaxLength="100" required="required"></asp:TextBox>    
                                                                <asp:HiddenField ID="hdnreffno" runat="server" />
                                                                <asp:HiddenField ID="hdnid" runat="server" Value="0" />
                                                        </div>
                                                        </div>
                                                        <div class="form-group">
                                                            <label class="col-6 col-form-label p-1">Institution Name</label>
                                                            <div class="d-flex">
                                                                <asp:TextBox ID="txtlembaga" CssClass="form-control" runat="server" MaxLength="60" required="required"></asp:TextBox>
                                                            </div>
                                                        </div>
                                                        <div class="form-group">
                                                            <label class="col-9 col-form-label p-1">Location</label>
                                                            <asp:TextBox ID="txtlokasi" CssClass="form-control" runat="server" MaxLength="50" required="required"></asp:TextBox>
                                                        </div>
                                                        <div class="form-group">
                                                            <label class="col-9 col-form-label p-1">Product</label>
                                                            <asp:DropDownList ID="ddlproduct" CssClass="form-control" runat="server" required="required"></asp:DropDownList>
                                                        </div>
                                                    </div>
                                                 </div>

                                                 <div class="col-5 float-start">
                                                      <div class="card-body p-2">
                                                          <div class="row form-group">
                                                              <div class="col">
                                                                  <label class="col-9 col-form-label p-1">Start Date</label>
                                                                  <asp:TextBox ID="txtstart" CssClass="form-control startdate" runat="server" required="required" AutoCompleteType="Disabled" onkeypress="return isnumerickey(event);"></asp:TextBox>
                                                              </div>
                                                              <div class="col">
                                                                  <label class="col-9 col-form-label p-1">Start Time</label>
                                                                  <asp:TextBox ID="txtstarttime" CssClass="form-control starttime" runat="server" MaxLength="8" required="required" AutoCompleteType="Disabled" onkeypress="return isnumerickey(event);"></asp:TextBox>
                                                              </div>
                                                          </div>

                                                          <div class="row form-group">
                                                              <div class="col">
                                                                  <label class="col-form-label p-1">End Date</label>
                                                                  <asp:TextBox ID="txtend" CssClass="form-control enddate" runat="server" required="required" AutoCompleteType="Disabled" onkeypress="return isnumerickey(event);"></asp:TextBox>
                                                              </div>
                                                              <div class="col">
                                                                  <label class="col-form-label p-1">End Time</label>
                                                                  <asp:TextBox ID="txtendtime" CssClass="form-control endtime" runat="server" MaxLength="8" required="required" AutoCompleteType="Disabled" onkeypress="return isnumerickey(event);"></asp:TextBox>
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
                                     <div class="row mt-3">
                                         <div class="card-box ribbon-box">
                                             <div class="ribbon ribbon-custom m-b-30">&nbsp;ATTENDEES &emsp;&emsp;</div>
                                             <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="true">
                                                 <ContentTemplate>
                                                     <div class="form-group" style="width: 100%;">
                                                         <asp:Panel ID="pnlattendees" runat="server" CssClass="rounded p-3">
                                                             <hr />
                                                             <asp:GridView ID="GRAttendees" runat="server" Width="100%" BorderWidth="1px" CellPadding="3" CssClass="table table-bordered dataTable"
                                                                 ShowHeaderWhenEmpty="True" AutoGenerateColumns="False" ShowFooter="true" OnRowCommand="GRAttendees_RowCommand">
                                                                 <FooterStyle BackColor="White" ForeColor="#000066" />
                                                                 <HeaderStyle BackColor="cornflowerblue" Font-Bold="True" ForeColor="White" />
                                                                 <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                                                                 <RowStyle ForeColor="#000066" />
                                                                 <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                                                                 <SortedAscendingCellStyle BackColor="#F1F1F1" />
                                                                 <SortedAscendingHeaderStyle BackColor="#007DBB" />
                                                                 <SortedDescendingCellStyle BackColor="#CAC9C9" />
                                                                 <SortedDescendingHeaderStyle BackColor="#00547E" />
                                                                 <Columns>
                                                                     <asp:TemplateField HeaderText="Name">
                                                                         <ItemTemplate>
                                                                             <asp:TextBox ID="txtattname" runat="server" CssClass="form-control form-control-sm" Text='<%#DataBinder.Eval(Container.DataItem, "attname")%>'></asp:TextBox>
                                                                         </ItemTemplate>
                                                                         <HeaderStyle Height="30px"></HeaderStyle>
                                                                         <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                                         <FooterTemplate>
                                                                             <asp:TextBox ID="txtNameFooter" runat="server" CssClass="form-control form-control-sm" MaxLength="60" />
                                                                         </FooterTemplate>
                                                                     </asp:TemplateField>
                                                                     <asp:TemplateField HeaderText="Position">
                                                                         <ItemTemplate>
                                                                             <asp:TextBox ID="txtattposition" runat="server" CssClass="form-control form-control-sm" Text='<%#DataBinder.Eval(Container.DataItem, "attposition")%>'></asp:TextBox>
                                                                         </ItemTemplate>
                                                                         <HeaderStyle Height="30px"></HeaderStyle>
                                                                         <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                                                         <FooterTemplate>
                                                                             <asp:TextBox ID="txtPositionFooter" runat="server" CssClass="form-control form-control-sm" MaxLength="50" />
                                                                         </FooterTemplate>
                                                                     </asp:TemplateField>
                                                                     <asp:TemplateField HeaderText="Contact No.">
                                                                         <ItemTemplate>
                                                                             <asp:TextBox ID="txtattcontact" runat="server" CssClass="form-control form-control-sm" Text='<%#DataBinder.Eval(Container.DataItem, "attcontact")%>' onkeypress="return isnumerickey(event);" MaxLength="12"></asp:TextBox>
                                                                         </ItemTemplate>
                                                                         <HeaderStyle Height="30px"></HeaderStyle>
                                                                         <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                                                         <FooterTemplate>
                                                                             <asp:TextBox ID="txtContactFooter" runat="server" CssClass="form-control form-control-sm" MaxLength="16" onkeypress="return isnumerickey(this);" />
                                                                         </FooterTemplate>
                                                                     </asp:TemplateField>
                                                                     <asp:TemplateField>
                                                                         <EditItemTemplate>
                                                                             <asp:ImageButton ImageUrl="~/Images/save.png" runat="server" CommandName="Update" ToolTip="Update" Width="20px" Height="20px" />
                                                                             <asp:ImageButton ImageUrl="~/Images/cancel.png" runat="server" CommandName="Cancel" ToolTip="Cancel" Width="20px" Height="20px" />
                                                                         </EditItemTemplate>
                                                                         <FooterTemplate>
                                                                             <asp:ImageButton ImageUrl="~/Images/save.png" runat="server" CommandName="AddNew" ToolTip=" Save and Add New" OnClientClick="return preventHtml5Validation(this);" Width="20px" Height="20px" />
                                                                         </FooterTemplate>
                                                                     </asp:TemplateField>
                                                                 </Columns>
                                                             </asp:GridView>


                                                             <%-- <div class="text-center p-2">
                                                         <asp:Label ID="vx" runat="server"></asp:Label>
                                                         <asp:LinkButton ID="lnkAddrow" runat="server" CssClass="btn btn-info" OnClick="lnkAddrow_Click"><i class="fa fa-plus"></i> Add Row</asp:LinkButton>
                                                     </div>--%>
                                                         </asp:Panel>
                                                     </div>
                                                 </ContentTemplate>

                                             </asp:UpdatePanel>
                                         </div>
                                     </div>
                                   <div>
                                       <div class="text-right p-3">
                                           <asp:Button ID="btnSave" class="btn btn-success waves-light text-white" runat="server" Text="Save" OnClick="btnSave_Click" OnClientClick="return sweetAlertsave(this,'Are you sure want to save ?');" />
                                           <asp:Button ID="btnUpdate" class="btn btn-success waves-light text-white" runat="server" Text="Update" Visible="false" />
                                           <asp:Button ID="btnDelete" class="btn btn-success waves-light text-white" runat="server" Text="Delete" Visible="false" />
                                           <asp:Button ID="btnCancel" class="btn btn-success waves-light text-white" runat="server" Text="Cancel" OnClick="btnCancel_Click" OnClientClick="redirectFromLead();" />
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
                                         <asp:Literal ID="litpresentation" runat="server"></asp:Literal>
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
                                    <asp:GridView ID="GRDT" runat="server" CssClass="table table-bordered table-bordered js-basic-example dataTable" ShowHeaderWhenEmpty="True" AutoGenerateColumns="False" OnRowCommand="GRDT_RowCommand" OnRowDataBound="GRDT_RowDataBound">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Reff No.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblreffno" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "reffno")%>'></asp:Label> 
                                                    <asp:HiddenField ID="hdnpresentationid" runat="server" Value='<%#DataBinder.Eval(Container.DataItem, "id")%>'></asp:HiddenField>
                                                    <asp:HiddenField ID="hdnleadsid" runat="server" Value='<%#DataBinder.Eval(Container.DataItem, "leads_id")%>' />
                                                </ItemTemplate>
                                                <HeaderStyle Height="30px" CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                                <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Presentation Name">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblpresentationName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "presentation_name")%>'></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle Height="30px" CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                                <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Institution Name" >
                                                <ItemTemplate>
                                                    <asp:Label ID="lblcustname" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "nama_lembaga")%>'></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle Height="30px" CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                                <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Location">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbllocation" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "location")%>'></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle Height="30px" CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                                <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Start Date">
                                                <HeaderStyle CssClass="text-center font-weight-bold bg-light" />
                                                <ItemStyle HorizontalAlign="Center" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lbldate1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "start_date")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="End Date">
                                                <HeaderStyle CssClass="text-center font-weight-bold bg-light" />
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
                                            <asp:TemplateField HeaderText="Duration" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblduration" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "duration")%>'></asp:Label>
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
                                            <asp:TemplateField HeaderText="Productid" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblproduct" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "product_id")%>'></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle Height="30px" CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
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
                                                                 NavigateUrl="~/Files/Presentation_template.xlsx"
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
                <asp:PostBackTrigger ControlID="btnUpload" />
                <asp:PostBackTrigger ControlID="btnSave" />
                <asp:PostBackTrigger ControlID="btnshow" />
                <asp:PostBackTrigger ControlID="txtendtime" />
                <asp:PostBackTrigger ControlID="GRDT" />
                <asp:PostBackTrigger ControlID="ddlmember" />
               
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

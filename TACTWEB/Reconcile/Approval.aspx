<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Approval.aspx.cs" Inherits="TACT.WEB.Reconcile.Approval" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Leader Approval</title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0, user-scalable=no" />
    <meta content="A fully featured admin theme which can be used to build CRM, CMS, etc." name="description" />
    <meta content="Coderthemes" name="author" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />

     <!-- Plugins css-->
    <link href="../plugins/bootstrap-select/css/bootstrap-select.min.css" rel="stylesheet" />

    <!-- App css -->
    <link href="../assets/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <link href="../assets/icons.css" rel="stylesheet" type="text/css" />
    <link href="../assets/style.css?=1" rel="stylesheet" type="text/css" />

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

        .wrap-text {
            word-wrap:break-word;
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
            function jv_openModal_coldcalling() {
                setTimeout(function () { $('#lnkopenColdcallingmodal').click(); $("div").remove(".tooltip"); window.top.cekResize(); }, 200);
            }

            function jv_openModal_proposal() {
                setTimeout(function () { $('#lnkopenProposalmodal').click(); $("div").remove(".tooltip"); window.top.cekResize(); }, 200);
            }

            function jv_openModal_presentation() {
                setTimeout(function () { $('#lnkopenPresentationmodal').click(); $("div").remove(".tooltip"); window.top.cekResize(); }, 200);
            }

            function jv_openModal_appointment() {
                setTimeout(function () { $('#lnkopenAppointmentmodal').click(); $("div").remove(".tooltip"); window.top.cekResize(); }, 200);
            }

            function jv_openModal_reject() {
                setTimeout(function () { $('#lnkopenRejectedmodal').click(); $("div").remove(".tooltip"); window.top.cekResize(); }, 100);
            }

            function jv_openModal_list() {
                setTimeout(function () { $('#lnkOpenlist').click(); $("div").remove(".tooltip"); window.top.cekResize(); }, 200);
            }

            history.pushState(null, null, location.href);
            window.onpopstate = function () {
                history.go(1);
            };

            function redirect() {
                location.href = 'Submit.aspx';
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
                            confirmButtonClass: 'btn btn-confirm mt-2'
                        }
                    ).then(function () {
                        $('#modalList').modal('toggle');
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

                $('#txtstartdate').datepicker({
                    autoclose: true,
                    format: 'dd-M-yyyy',
                    // format: 'yyyy-mm-dd',
                    todayHighlight: true,   
                });

                $('#txtenddate').datepicker({
                    autoclose: true,
                    format: 'dd-M-yyyy',
                    // format: 'yyyy-mm-dd',
                    todayHighlight: true,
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
                        retrieve: true

                    });
                }

                $(function () {
                    BindDataTable();

                    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(BindDataTable);
                });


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
                                    <span><h5 class="header-title text-muted">APPROVAL ACTIVITIES PAGE</h5></span>
                                 </div>
                             </div>
                         </div>
                 </asp:Panel>

                 <asp:Panel ID="pnlfront" runat="server" CssClass="ml-2 bg-white rounded shadow">
                     <div class="container-fluid row">      
                            <div class="form-row p-4">
                                <div class="form-group col-sm-12 col-md-2 col-xl-2">
                                    <label class="col-form-label">Your Members</label>
                                    <asp:DropDownList ID="ddlmembers" runat="server" CssClass="form-control form-control-sm" data-style="btn-success">
                                    </asp:DropDownList>
                                </div>
                                <div class="form-group col-sm-12 col-md-2 col-xl-2">
                                    <label class="col-form-label">Activities Type</label>
                                    <asp:DropDownList ID="ddltype" runat="server" CssClass="form-control form-control-sm" data-style="btn-success">
                                        <asp:ListItem Value="">Choose Activities</asp:ListItem>
                                        <asp:ListItem Value=" and info.activities_name = 'Cold Calling'">Cold Calling</asp:ListItem>
                                        <asp:ListItem Value=" and info.activities_name = 'Proposal'">Proposal</asp:ListItem>
                                        <asp:ListItem Value=" and info.activities_name = 'Presentation'">Presentation</asp:ListItem>
                                        <asp:ListItem Value=" and info.activities_name = 'Appointment'">Appointment</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="form-group col-sm-12 col-md-2 col-xl-2">
                                    <label class="col-form-label">Activities Status</label>
                                    <asp:DropDownList ID="ddlstatus" runat="server" CssClass="form-control form-control-sm" data-style="btn-success">
                                        <asp:ListItem Value="">Choose Status</asp:ListItem>
                                        <asp:ListItem Value=" and info.approval_status = 'pending'">PENDING</asp:ListItem>
                                        <asp:ListItem Value=" and info.approval_status = 'requested'">REQUESTED</asp:ListItem>
                                        <asp:ListItem Value=" and info.approval_status = 'approved'">APPROVED</asp:ListItem>
                                        <asp:ListItem Value=" and info.approval_status = 'rejected'">REJECTED</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="form-group col-sm-12 col-md-2 col-xl-2">
                                    <label class="col-form-label">Start Date</label>
                                    <asp:TextBox ID="txtstartdate" runat="server" CssClass="form-control form-control-sm tanggal"></asp:TextBox>
                                </div>
                                <div class="form-group col-sm-12 col-md-2 col-xl-2">
                                    <label class="col-form-label">End Date</label>
                                    <asp:TextBox ID="txtenddate" runat="server" CssClass="form-control form-control-sm tanggal"></asp:TextBox>
                                </div>
                                <div class="form-group col-sm-12 col-md-2 col-xl-2">
                                    <label class="col-form-label d-block">&nbsp;&nbsp;&nbsp;</label>
                                    <asp:Button CssClass="btn btn-sm btn-info" ID="btnSearch" runat="server" Text="Show" OnClick="btnSearch_Click"></asp:Button>
                                </div>

                            </div>
                             <div class="card-box">
                                 
                                 <%--<h4 class="m-t-0 header-title text-muted">COLD CALLING HISTORY</h4>--%>
                                 <div class="form-row p-3">
                                     <div class="form-group" style="width: 100%;">
                                         <asp:GridView ID="GRDT" runat="server" CssClass="table table-bordered table-bordered js-basic-example dataTable" ShowHeaderWhenEmpty="True" AutoGenerateColumns="False" OnRowCommand="GRDT_RowCommand" OnRowDataBound="GRDT_RowDataBound">
                                             <Columns>
                                                <%--<asp:TemplateField HeaderText="No.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblno" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "rownumber")%>'></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle Height="30px" CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                </asp:TemplateField>--%>
                                                 <asp:TemplateField HeaderText="Reff No.">
                                                     <ItemTemplate>
                                                         <asp:Label ID="lblreffno" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "reffno")%>'></asp:Label>
                                                         <asp:HiddenField ID="hdnid" runat="server" />
                                                     </ItemTemplate>
                                                     <HeaderStyle Height="30px" CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                                     <ItemStyle HorizontalAlign="center"></ItemStyle>
                                                 </asp:TemplateField>
                                                 <asp:TemplateField HeaderText="Submitted Date">
                                                     <ItemTemplate>
                                                         <asp:Label ID="lbldatesubmit" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "created_date")%>'></asp:Label>
                                                     </ItemTemplate>
                                                     <HeaderStyle Height="30px" CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                                     <ItemStyle HorizontalAlign="center"></ItemStyle>
                                                 </asp:TemplateField>
                                                 <asp:TemplateField HeaderText="Submitted By">
                                                     <ItemTemplate>
                                                         <asp:Label ID="lblsubmitby" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "created_by")%>'></asp:Label>
                                                     </ItemTemplate>
                                                     <HeaderStyle Height="30px" CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                                     <ItemStyle HorizontalAlign="center"></ItemStyle>
                                                 </asp:TemplateField>
                                                 <asp:TemplateField HeaderText="Status">
                                                     <ItemTemplate>
                                                         <asp:Label ID="lblapprovalstatus" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "approval_status").ToString().ToUpper()%>'></asp:Label>
                                                     </ItemTemplate>
                                                     <HeaderStyle Height="30px" CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                                     <ItemStyle HorizontalAlign="center"></ItemStyle>
                                                 </asp:TemplateField>

                                                 <asp:TemplateField HeaderText="Action">
                                                     <HeaderStyle CssClass="text-center font-weight-bold bg-light" Width="10%"></HeaderStyle>
                                                     <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                     <ItemTemplate>
                                                         <asp:LinkButton ID="btnEdit" runat="server" data-toggle="tooltip" data-placement="left" title="View Details" CommandName="SET" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>"> <i class="fa fa-eye"></i></asp:LinkButton>
                                                     </ItemTemplate>
                                                 </asp:TemplateField>
                                             </Columns>
                                         </asp:GridView>
<%--                                         <asp:GridView ID="GRDT" runat="server" CssClass="table table-bordered table-bordered js-basic-example dataTable" ShowHeaderWhenEmpty="True" AutoGenerateColumns="False" OnRowCommand="GRDT_RowCommand" OnRowDataBound="GRDT_RowDataBound">
                                             <Columns>
                                                asp:TemplateField HeaderText="Submit">
                                                     <ItemTemplate>
                                                         <asp:CheckBox ID="chk" runat="server"></asp:CheckBox>
                                                     </ItemTemplate>
                                                     <HeaderStyle Height="30px" CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                                     <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                 </asp:TemplateField>
                                                 <asp:TemplateField HeaderText="Reff No.">
                                                     <ItemTemplate>
                                                         <asp:Label ID="lblreffno" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "reffno")%>'></asp:Label>
                                                         <asp:HiddenField ID="hdnid" runat="server" Value='<%#DataBinder.Eval(Container.DataItem, "id")%>' />
                                                     </ItemTemplate>
                                                     <HeaderStyle Height="30px" CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                                     <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                 </asp:TemplateField>
                                                 <asp:TemplateField HeaderText="Activities Name">
                                                     <ItemTemplate>
                                                         <asp:Label ID="lblactivities" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "activities_name")%>'></asp:Label>
                                                     </ItemTemplate>
                                                     <HeaderStyle Height="30px" CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                                     <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                                 </asp:TemplateField>
                                                 <asp:TemplateField HeaderText="Submitted Date">
                                                     <HeaderStyle CssClass="text-center font-weight-bold bg-light" />
                                                     <ItemStyle HorizontalAlign="Center" />
                                                     <ItemTemplate>
                                                         <asp:Label ID="lbldate1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "created_date")%>'></asp:Label>
                                                     </ItemTemplate>
                                                 </asp:TemplateField>
                                                 <asp:TemplateField HeaderText="Submitted By">
                                                     <HeaderStyle CssClass="text-center font-weight-bold bg-light" />
                                                     <ItemStyle HorizontalAlign="Center" />
                                                     <ItemTemplate>
                                                         <asp:Label ID="lbldate2" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "fullname")%>'></asp:Label>
                                                     </ItemTemplate>
                                                 </asp:TemplateField>

                                                 <asp:TemplateField HeaderText="Remarks">
                                                     <ItemTemplate>
                                                         <asp:Label ID="lblremark" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "remark")%>'></asp:Label>
                                                     </ItemTemplate>
                                                     <HeaderStyle Height="30px" CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                                     <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                 </asp:TemplateField>
                                                 <asp:TemplateField HeaderText="Status">
                                                     <ItemTemplate>
                                                         <asp:Label ID="lblstatus" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "approval_status")%>'></asp:Label>
                                                     </ItemTemplate>
                                                     <HeaderStyle Height="30px" CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                                     <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                 </asp:TemplateField>

                                                 <asp:TemplateField HeaderText="Action">
                                                     <HeaderStyle CssClass="text-center font-weight-bold bg-light" Width="10%"></HeaderStyle>
                                                     <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                     <ItemTemplate>
                                                         <asp:LinkButton ID="btnEdit" runat="server" data-toggle="tooltip" data-placement="left" title="View Details" CommandName='<%#DataBinder.Eval(Container.DataItem, "activities_name")%>' CommandArgument="<%# ((GridViewRow) Container).RowIndex %>"> <i class="fa fa-eye"></i></asp:LinkButton>
                                                         <asp:LinkButton ID="btnDiscard" runat="server" Visible="false" data-toggle="tooltip" data-placement="left" title="Cancel Request" CommandName='<%# "DEL "+DataBinder.Eval(Container.DataItem, "activities_name")%>' CommandArgument="<%# ((GridViewRow) Container).RowIndex %>" OnClientClick="return sweetAlertsave(this,'Are you sure want to Cancel ?');"> <i class="fa fa-repeat"></i></asp:LinkButton>
                                                     </ItemTemplate>
                                                 </asp:TemplateField>
                                             </Columns>
                                         </asp:GridView>-

                                     </div>
                                     
                                 </div>
                                 
                             </div>
                        
                     </div>

                 </asp:Panel>
                 <!-- Panel Edit -->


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

                 <asp:LinkButton ID="lnkOpenlist" runat="server" data-toggle="modal" data-target="#modalList"></asp:LinkButton>
                 <div id="modalList" class="modal fade" tabindex="-1" role="dialog" aria-labelledby="myLargeModalLabel" data-backdrop="static" data-keyboard="false" aria-hidden="true" aria-modal="true" style="display: none;">
                     <div class="modal-dialog modal-xl">
                         <div class="modal-content">
                             <div class="modal-header">
                                 <button type="button" class="close" data-dismiss="modal" id="Button4" runat="server" onclick="window.location.reload();">×</button>
                                 <h4 class="modal-title" id="myLargeModalLabel4">Activities Info</h4>
                             </div>
                             <div class="modal-body">
                                 <!-- Form row -->
                                 <div class="row">
                                     <div class="col-lg-12">
                                         <div class="row">
                                             <div class="col-md-12 p-3">
                                                    <asp:HiddenField ID="reconreffno" runat="server" />
                                                         <div class="form-group col-6">
                                                             <label class="col-form-label">Created By</label>
                                                             <asp:Label ID="lblusername" CssClass="form-control" runat="server"></asp:Label>
                                                         </div>
                                                        
                                                         <div class="form-group col-6">
                                                             <label class="col-form-label">Submitted Date</label>
                                                             <asp:Label ID="lblsubmitteddate" CssClass="form-control" runat="server"></asp:Label>
                                                         </div>                        
                                                
                                             </div>
                                         </div>

                                         <div class="row">

                                             <div class="col-md-12 table-responsive">
                                                 <asp:GridView ID="GRDetail" runat="server" CssClass="table table-bordered table-bordered js-basic-example" ShowHeaderWhenEmpty="True" AutoGenerateColumns="False" OnRowCommand="GRDetail_RowCommand" OnRowDataBound="GRDetail_RowDataBound">
                                                     <Columns>                       
                                                         <asp:TemplateField HeaderText="Reff No.">
                                                             <ItemTemplate>
                                                                 <asp:Label ID="lblreffno" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "reffno")%>'></asp:Label>
                                                                 <asp:HiddenField ID="hdnid" runat="server" Value='<%#DataBinder.Eval(Container.DataItem, "id")%>' />
                                                             </ItemTemplate>
                                                             <HeaderStyle Width="10%" CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                                             <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                         </asp:TemplateField>
                                                         <asp:TemplateField HeaderText="Activities Name">
                                                             <ItemTemplate>
                                                                 <asp:Label ID="lblactivities" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "activities_name")%>'></asp:Label>
                                                             </ItemTemplate>
                                                             <HeaderStyle Width="15%" CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                                             <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                                         </asp:TemplateField>
                                                         <asp:TemplateField HeaderText="Customer Name">
                                                             <ItemTemplate>
                                                                 <asp:Label ID="lblcustomer" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "cust_name")%>'></asp:Label>
                                                             </ItemTemplate>
                                                             <HeaderStyle Width="15%" CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                                             <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                                         </asp:TemplateField>
                                                         <asp:TemplateField HeaderText="Start Date">
                                                             <HeaderStyle CssClass="text-center font-weight-bold bg-light" Width="10%" />
                                                             <ItemStyle HorizontalAlign="Center" />
                                                             <ItemTemplate>
                                                                 <asp:Label ID="lbldate1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "start_date")%>'></asp:Label>
                                                             </ItemTemplate>
                                                         </asp:TemplateField>
                                                         <asp:TemplateField HeaderText="End Date">
                                                             <HeaderStyle CssClass="text-center font-weight-bold bg-light" Width="10%" />
                                                             <ItemStyle HorizontalAlign="Center" />
                                                             <ItemTemplate>
                                                                 <asp:Label ID="lbldate2" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "end_date")%>'></asp:Label>
                                                             </ItemTemplate>
                                                         </asp:TemplateField>

                                                         <asp:TemplateField HeaderText="Remarks">
                                                             <ItemTemplate>
                                                                 <asp:Label ID="lblremark" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "remark")%>'></asp:Label>
                                                             </ItemTemplate>
                                                             <HeaderStyle Height="30px" CssClass="text-center font-weight-bold bg-light" Width="15%"></HeaderStyle>
                                                             <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                                         </asp:TemplateField>
                                                         <asp:TemplateField HeaderText="Status" Visible="false">
                                                             <ItemTemplate>
                                                                 <asp:Label ID="lblstatus" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "approval_status")%>'></asp:Label>
                                                             </ItemTemplate>
                                                             <HeaderStyle CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                                             <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                         </asp:TemplateField>

                                                         <asp:TemplateField HeaderText="Action">
                                                             <HeaderStyle CssClass="text-center font-weight-bold bg-light" Width="10%"></HeaderStyle>
                                                             <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                             <ItemTemplate>
                                                                 <asp:LinkButton ID="btnInfo" runat="server" data-toggle="tooltip" data-placement="left" title="View Details" CommandName='<%#DataBinder.Eval(Container.DataItem, "activities_name")%>' CommandArgument="<%# ((GridViewRow) Container).RowIndex %>"> <i class="fa fa-eye"></i></asp:LinkButton>
                                                             </ItemTemplate>
                                                         </asp:TemplateField>
                                                     </Columns>
                                                 </asp:GridView>
                                             </div>
                                         </div>
                                         <!-- end row -->
                                     </div>
                                 </div>
                             </div>
                             <!-- Modal footer -->
                             <div class="modal-footer">
                                 <div class="col-12 text-center p-3">
                                     <asp:Button ID="btnapprove" class="btn btn-success waves-light text-white" runat="server" Text="Approve" OnClick="btnSubmit_Click" OnClientClick="return sweetAlertsave(this,'Are you sure want to approve ?');" />
                                     <asp:Button ID="btnreject" class="btn btn-danger waves-light text-white" runat="server" UseSubmitBehavior="false" Text="Reject" OnClick="btnReject_Click" />
                                 </div>
                             </div>
                             
                         </div>
                         <!-- /.modal-content -->
                     </div>
                 </div>

                 <asp:LinkButton ID="lnkopenColdcallingmodal" runat="server" data-toggle="modal" data-target="#modalColdcalling"></asp:LinkButton>
                 <div id="modalColdcalling" class="modal fade bs-example-modal-lg" tabindex="-1" role="dialog" aria-labelledby="myLargeModalLabel" data-backdrop="static" data-keyboard="false" aria-hidden="true" aria-modal="true" style="display: none;">
                     <div class="modal-dialog modal-lg">
                         <div class="modal-content">
                             <div class="modal-header">
                                 <button type="button" class="close" data-toggle="modal" data-dismiss="modal" id="btnclose" data-target="#modalList" runat="server">×</button>
                                 <h4 class="modal-title" id="myLargeModalLabel">Cold Calling Activities Info</h4>
                             </div>
                             <div class="modal-body">
                                 <!-- Form row -->
                                 <div class="row">
                                     <div class="col-lg-12">
                                         
                                         <div class="row">

                                             <div class="col-md-12">
                                                 <div class="card-body">
                                                     <div class="form-group">
                                                         <label class="col-form-label p-1">Destination Number</label>
                                                         <asp:Label ID="lblNumber" CssClass="form-control" runat="server"></asp:Label>
                                                     </div>

                                                     <div class="form-group">
                                                         <label class="col-form-label p-1">Customer Name</label>
                                                         <asp:Label ID="lblName" CssClass="form-control" runat="server"></asp:Label>
                                                     </div>
                                                     <div class="row form-group">
                                                         <div class="col">
                                                             <label class="col-form-label p-1">Start Date</label>
                                                             <asp:Label ID="lblstart" CssClass="form-control" runat="server"></asp:Label>
                                                         </div>
                                                         <div class="col">
                                                             <label class="col-form-label p-1">Start Time</label>
                                                             <asp:Label ID="lblstarttime" CssClass="form-control" runat="server"></asp:Label>
                                                         </div>
                                                     </div>

                                                     <div class="row form-group">
                                                         <div class="col">
                                                             <label class="col-form-label p-1">End Date</label>
                                                             <asp:Label ID="lblend" CssClass="form-control" runat="server"></asp:Label>
                                                         </div>
                                                         <div class="col">
                                                             <label class="col-form-label p-1">End Time</label>
                                                             <asp:Label ID="lblendtime" CssClass="form-control" runat="server"></asp:Label>
                                                         </div>
                                                     </div>

                                                     <label class="col-form-label p-2">Duration</label>
                                                     <div class="form-group d-flex">
                                                         <asp:Label ID="lblDuration" CssClass="form-control" runat="server"></asp:Label>
                                                         <div class="input-group-append">
                                                             <span class="input-group-text" id="basic-addon2">Minutes</span>
                                                         </div>
                                                     </div>
                                                     <div class="row form-group">
                                                         <div class="col">
                                                             <label class="col-form-label p-2">Result</label>
                                                             <asp:Label ID="lblstatuscoldcalling" CssClass="form-control" runat="server"></asp:Label>
                                                         </div>
                                                     </div>
                                                     <div class="row form-group">
                                                         <div class="col">
                                                             <label class="col-form-label p-1">Remarks</label>
                                                             <asp:Label ID="lblremarkcoldcalling" CssClass="form-control" runat="server"></asp:Label>
                                                         </div>
                                                     </div>
                                                 </div>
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

                 <asp:LinkButton ID="lnkopenProposalmodal" runat="server" data-toggle="modal" data-target="#modalProposal"></asp:LinkButton>
                 <div id="modalProposal" class="modal fade bs-example-modal-lg" tabindex="-1" role="dialog" aria-labelledby="myLargeModalLabel" data-backdrop="static" data-keyboard="false" aria-hidden="true" aria-modal="true" style="display: none;">
                     <div class="modal-dialog modal-lg">
                         <div class="modal-content">
                             <div class="modal-header">
                                 <button type="button" class="close" data-toggle="modal" data-dismiss="modal" id="Button1" runat="server" data-target="#modalList">×</button>
                                 <h4 class="modal-title" id="myLargeModalLabel2">Proposal Activities Info</h4>
                             </div>
                             <div class="modal-body">
                                 <!-- Form row -->
                                 <div class="row">
                                     <div class="col-lg-12">
                                        
                                         <div class="row">

                                             <div class="col-md-6">

                                                 <div class="card-body">
                                                     <div class="form-group">
                                                         <label class="col-9 col-form-label p-1">Proposal Date</label>
                                                         <asp:Label ID="lblproposaldate" CssClass="form-control" runat="server"></asp:Label>
                                                     </div>
                                                     <div class="form-group">
                                                         <label class="col-6 col-form-label p-1">Institution Name</label>
                                                         <div class="d-flex">
                                                             <asp:Label ID="lbllembaga" CssClass="form-control" runat="server"></asp:Label>
                                                             <asp:HiddenField ID="hdnreffno" runat="server" />
                                                         </div>
                                                     </div>

                                                     <div class="form-group">
                                                         <label class="col-9 col-form-label p-1">Product</label>
                                                         <asp:Label ID="lblproduct" CssClass="form-control" runat="server"></asp:Label>
                                                     </div>
                                                     <div class="form-group">
                                                         <label class="col-9 col-form-label p-1">Distribution</label>
                                                         <asp:Label ID="lbldistribution" CssClass="form-control" runat="server"></asp:Label>
                                                     </div>
                                                     <div class="form-group">
                                                         <label class="col-9 col-form-label p-1">Contribution</label>
                                                         <div class="input-group">
                                                             <span class="input-group-text">RP</span>
                                                             <asp:Label ID="lblcontribution" CssClass="form-control" runat="server"></asp:Label>
                                                         </div>
                                                     </div>
                                                     <div class="form-group">
                                                         <label class="col-9 col-form-label p-1">Budget</label>
                                                         <div class="input-group">
                                                             <span class="input-group-text">RP</span>
                                                             <asp:Label ID="lblbudget" CssClass="form-control" runat="server"></asp:Label>
                                                         </div>
                                                     </div>
                                                     <div class="form-group">
                                                         <label class="col-9 col-form-label p-1">Commission</label>
                                                         <div class="input-group">
                                                             <span class="input-group-text">RP</span>
                                                             <asp:Label ID="lblcommission" CssClass="form-control" runat="server"></asp:Label>
                                                         </div>
                                                     </div>

                                                 </div>


                                             </div>

                                             <div class="col-md-6">
                                                 <div class="card-body">
                                                     <div class="form-group">
                                                         <label class="col-9 col-form-label p-1">Effective Policy Date</label>
                                                         <asp:Label ID="lbleffdate" CssClass="form-control" runat="server"></asp:Label>
                                                     </div>

                                                     <div class="form-group">
                                                         <label class="col-9 col-form-label p-1">Existing Provider</label>
                                                         <asp:Label ID="lblprovider" CssClass="form-control" runat="server"></asp:Label>
                                                     </div>

                                                     <div class="form-group">
                                                         <label class="col-9 col-form-label p-1">Region</label>
                                                         <asp:Label ID="lblregion" CssClass="form-control" runat="server"></asp:Label>
                                                     </div>
                                                     <div class="form-group">
                                                         <label class="col-9 col-form-label p-1">Category</label>
                                                         <asp:Label ID="lblcategory" CssClass="form-control" runat="server">
                                                         </asp:Label>
                                                     </div>
                                                     <div class="form-group">
                                                         <label class="col-9 col-form-label p-1">Status</label>
                                                         <asp:Label ID="lblstatus" CssClass="form-control" runat="server">
                                             
                                                         </asp:Label>
                                                     </div>
                                                     <div class="form-group">
                                                         <label class="col-form-label p-1">Duration</label>
                                                         <div class="input-group">
                                                             <asp:Label ID="lblDurationproposal" CssClass="form-control" runat="server"></asp:Label>
                                                             <div class="input-group-append">
                                                                 <span class="input-group-text" id="basic-addon3">Minutes</span>
                                                             </div>
                                                         </div>
                                                     </div>
                                                     <div class="form-group">
                                                         <label class="col-9 col-form-label p-1">Remarks</label>
                                                         <asp:Label ID="lblRemarkproposal" CssClass="form-control" runat="server" Height="100"></asp:Label>
                                                     </div>
                                                 </div>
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

                 <asp:LinkButton ID="lnkopenPresentationmodal" runat="server" data-toggle="modal" data-target="#modalPresentation"></asp:LinkButton>
                 <div id="modalPresentation" class="modal fade bs-example-modal-lg" tabindex="-1" role="dialog" aria-labelledby="myLargeModalLabel" data-backdrop="static" data-keyboard="false" aria-hidden="true" aria-modal="true" style="display: none;">
                     <div class="modal-dialog modal-lg">
                         <div class="modal-content">
                             <div class="modal-header">
                                 <button type="button" class="close" data-toggle="modal" data-dismiss="modal" id="Button2" runat="server" data-target="#modalList">×</button>
                                 <h4 class="modal-title" id="myLargeModalLabel3">Presentation Activities Info</h4>
                             </div>
                             <div class="modal-body">
                                 <!-- Form row -->
                                 <div class="row">
                                     <div class="col-lg-12">
                                         <div class="row">
                                             
                                         </div>

                                         <div class="row">
                                             <div class="col-md-6">
                                                 <div class="card-body">
                                                     <div class="form-group">
                                                         <label class="col-form-label p-1">Presentation Name</label>
                                                         <div class="d-flex">
                                                             <asp:Label ID="lblpresentationname" CssClass="form-control wrap-text" Height="100px" runat="server"></asp:Label>
                                                         </div>
                                                     </div>
                                                     <div class="form-group">
                                                         <label class="col-form-label p-1">Institution Name</label>
                                                         <div class="d-flex">
                                                             <asp:Label ID="lbllembagapresentation" CssClass="form-control" runat="server"></asp:Label>
                                                         </div>
                                                     </div>
                                                     <div class="form-group">
                                                         <label class="col-form-label p-1">Location</label>
                                                         <asp:Label ID="lbllokasi" CssClass="form-control" runat="server"></asp:Label>
                                                     </div>
                                                     <div class="form-group">
                                                         <label class="col-form-label p-1">Product</label>
                                                         <asp:Label ID="lblproductpresentation" CssClass="form-control" runat="server"></asp:Label>
                                                     </div>

                                                     <div class="form-group">
                                                         <label class="col-form-label p-1">Remarks</label>
                                                         <asp:Label ID="lblremarkpresentation" CssClass="form-control" runat="server" Height="100"></asp:Label>
                                                     </div>               
                                                 </div>

                                             </div>

                                             <div class="col-md-6">
                                                 <div class="card-body">
                                                     <div class="form-group">
                                                         <label class="col-form-label p-1">Start Date</label>
                                                         <asp:Label ID="lblstart1" CssClass="form-control" runat="server"></asp:Label>
                                                     </div>

                                                     <div class="form-group">
                                                         <label class="col-form-label p-1">Start Time</label>
                                                         <asp:Label ID="lblstarttime1" CssClass="form-control" runat="server"></asp:Label>
                                                     </div>

                                                     <div class="form-group">
                                                         <label class="col-form-label p-1">End Date</label>
                                                         <asp:Label ID="lblend1" CssClass="form-control" runat="server"></asp:Label>
                                                     </div>
                                                     <div class="form-group">
                                                         <label class="col-form-label p-1">End Time</label>
                                                         <asp:Label ID="lblendtime1" CssClass="form-control" runat="server"></asp:Label>
                                                     </div>

                                                     <div class="form-group">
                                                         <label class="col-form-label p-1">Duration</label>
                                                         <div class="input-group">
                                                             <asp:Label ID="lbldurationpresentation" CssClass="form-control" runat="server"></asp:Label>
                                                             <div class="input-group-append">
                                                                 <span class="input-group-text" id="basic-addon4">Minutes</span>
                                                             </div>
                                                         </div>
                                                     </div>
                                                 </div>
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

                 <asp:LinkButton ID="lnkopenAppointmentmodal" runat="server" data-toggle="modal" data-target="#modalAppointment"></asp:LinkButton>
                 <div id="modalAppointment" class="modal fade bs-example-modal-lg" tabindex="-1" role="dialog" aria-labelledby="myLargeModalLabel" data-backdrop="static" data-keyboard="false" aria-hidden="true" aria-modal="true" style="display: none;">
                     <div class="modal-dialog modal-lg">
                         <div class="modal-content">
                             <div class="modal-header">
                                 <button type="button" class="close" data-toggle="modal" data-dismiss="modal" id="Button5" runat="server" data-target="#modalList">×</button>
                                 <h4 class="modal-title" id="myLargeModalLabel5">Appointment Activities Info</h4>
                             </div>
                             <div class="modal-body">
                                 <!-- Form row -->
                                 <div class="row">
                                     <div class="col-lg-12">
                                         <div class="row">
                                         </div>

                                         <div class="row">
                                             <div class="col-md-6">
                                                 <div class="card-body">
                                                     <div class="form-group">
                                                         <label class="col-6 col-form-label p-1">Appointment Title</label>
                                                         <div class="d-flex">
                                                             <asp:Label ID="lbltitleappointment" CssClass="form-control" runat="server"></asp:Label>
                                                             <asp:HiddenField ID="hdnreffnoappointmentid" runat="server" />
                                                         </div>
                                                     </div>

                                                     <div class="form-group">
                                                         <label class="col-9 col-form-label p-1">Product</label>
                                                         <asp:Label ID="lblproductappointment" CssClass="form-control" runat="server"></asp:Label>
                                                     </div>
                                                     <div class="form-group">
                                                         <label class="col-9 col-form-label p-1">Institution Name</label>
                                                         <asp:Label ID="lblinstitutionappointment" CssClass="form-control" runat="server"></asp:Label>
                                                     </div>
                                                     <div class="row form-group">
                                                         <div class="col">
                                                             <label class="col-form-label p-1">Start Date</label>
                                                             <asp:Label ID="lblstartappointment" CssClass="form-control" runat="server"></asp:Label>
                                                         </div>
                                                         <div class="col">
                                                             <label class="col-form-label p-1">Start Time</label>
                                                             <asp:Label ID="lblstarttimeappointment" CssClass="form-control" runat="server"></asp:Label>
                                                         </div>
                                                     </div>
                                                     <div class="row form-group">
                                                         <div class="col">
                                                             <label class="col-form-label p-1">End Date</label>
                                                             <asp:Label ID="lblendappointment" CssClass="form-control" runat="server"></asp:Label>
                                                         </div>
                                                         <div class="col">
                                                             <label class="col-form-label p-1">End Time</label>
                                                             <asp:Label ID="lblendtimeappointment" CssClass="form-control" runat="server"></asp:Label>
                                                         </div>
                                                     </div>
                                                 </div>
                                             </div>

                                             <div class="col-md-6">
                                                 <div class="card-body">
                                                     <div class="form-group">
                                                         <label class="col-9 col-form-label p-1">PIC Name</label>
                                                         <asp:Label ID="lblpicnameappointment" CssClass="form-control" runat="server"></asp:Label>
                                                     </div>

                                                     <div class="form-group">
                                                         <label class="col-9 col-form-label p-1">PIC Number</label>
                                                         <asp:Label ID="lblpicnumberappointment" CssClass="form-control" runat="server"></asp:Label>
                                                     </div>

                                                     <div class="form-group">
                                                         <label class="col-form-label p-1">Duration</label>
                                                         <div class="input-group">
                                                             <asp:Label ID="lbldurationappointment" CssClass="form-control" runat="server"></asp:Label>
                                                             <div class="input-group-append">
                                                                 <span class="input-group-text" id="basic-addon5">Minutes</span>
                                                             </div>
                                                         </div>
                                                     </div>
                                                     <div class="form-group">
                                                         <label class="col-9 col-form-label p-1">Remarks</label>
                                                         <asp:Label ID="lblremarkappointment" CssClass="form-control" runat="server"></asp:Label>
                                                     </div>
                                                    
                                                 </div>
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

                 <asp:LinkButton ID="lnkopenRejectedmodal" runat="server" data-toggle="modal" data-target="#modalRejected"></asp:LinkButton>
                 <div id="modalRejected" class="modal fade bs-example-modal-lg" tabindex="-1" role="dialog" aria-labelledby="myLargeModalLabel" data-backdrop="static" data-keyboard="false" aria-hidden="true" aria-modal="true" style="display: none;">
                     <div class="modal-dialog modal-sm">
                         <div class="modal-content">
                             <div class="modal-header">
                                 <button type="button" class="close" data-toggle="modal" data-dismiss="modal" id="Button3" data-target="#modalList" runat="server">×</button>
                                 <h4 class="modal-title" id="myLargeModalLabelx">Reject</h4>
                             </div>
                             <div class="modal-body">
                                 <!-- Form row -->
                                 <div class="row">     
                                         <div class="row">
                                             <div class="col-12 p-1">
                                                 <div class="card-body">
                                                     <div class="form-row">                                                        
                                                            <label class="col-form-label">Reason</label>
                                                            <asp:TextBox ID="txtreason" CssClass="form-control" runat="server" Rows="3" MaxLength="100" TextMode="MultiLine"></asp:TextBox>      
                                                             <div class="w-100 text-right mt-1">
                                                                 <asp:Button ID="btnokreject" runat="server" CssClass="btn btn-danger" Text="OK" OnClick="btnokreject_Click" />
                                                             </div>      
                                                     </div>
                                                 </div>
                                             </div>
                                         </div>                          
                                 </div>
                             </div>
                         </div>
                         <!-- /.modal-content -->
                     </div>
                 </div>

            </div> 
  
        <!-- end wrapper -->
        </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnSearch" />
               <%-- <asp:PostBackTrigger ControlID="txtendtime" />
                 <asp:PostBackTrigger ControlID="ddlstatus" />--%>
                <asp:PostBackTrigger ControlID="GRDT" />
                <asp:PostBackTrigger ControlID="btnapprove" />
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

<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Monitoring.aspx.cs" Inherits="TACT.WEB.Summary.Monitoring" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Data Monitoring</title>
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
            function jv_openModal() {
                setTimeout(function () { $('#lnkopenmodal').click(); $("div").remove(".tooltip"); window.top.cekResize(); }, 200);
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

                return (hours * 60) + parseInt(minutes < 9 ? "0" : "") + minutes;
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
                        stateSave: true,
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
                
                 <!-- Panel Header -->
                 <asp:Panel ID="pnlHeader" runat="server">
                    <div class="col-12">
                        <div class="form-group d-flex" id="headersec">
                            <div class="col justify-content-start text-left">
                            <span><h5 class="header-title text-muted">DATA MONITORING PAGE</h5></span>
                            </div>
                        </div>
                    </div>

                     <div class="row justify-content-lg-end w-100">
                         <div class="col-md-3 col-xl-3 mb-2">
                             <div class="card bg-c-pink order-card rounded">
                                 <div class="card-block card-img-top justify-content-end align-content-end">
                                     <h5 class="m-b-20 text-white">Total Premi</h5>
                                     <h5 class="text-white"><small><span>Rp </span><span id="dashboard_premi" runat="server">0</span></small></h5>
                                 </div>
                             </div>
                         </div>
                     </div>
                 </asp:Panel>

                 <asp:Panel ID="pnlfront" runat="server" CssClass="ml-2 bg-white rounded shadow">
                     <div class="container-fluid row">
                         <div class="form-row p-4">
                             <div class="form-group col-sm-12 col-md-2 col-xl-2">
                                 <label class="col-form-label">Policy No.</label>
                                 <asp:TextBox ID="txtpolicyno" runat="server" CssClass="form-control form-control-sm">         
         
                                 </asp:TextBox>
                             </div>
                             <div class="form-group col-sm-12 col-md-2 col-xl-2">
                                 <label class="col-form-label">Customer Name</label>
                                 <asp:TextBox ID="txtcustomername" runat="server" CssClass="form-control form-control-sm">         
         
                                 </asp:TextBox>
                             </div>
                             <div class="form-group col-sm-12 col-md-3 col-xl-3">
                                 <label class="col-form-label">Product</label>
                                 <asp:DropDownList ID="ddlproduct" runat="server" CssClass="form-control form-control-sm">         
                                     
                                 </asp:DropDownList>
                             </div>
                             <div class="form-group col-sm-12 col-md-2 col-xl-2 d-none">
                                 <label class="col-form-label">Status</label>
                                 <asp:DropDownList ID="ddlstatus" runat="server" CssClass="form-control form-control-sm">
                                    
                                 </asp:DropDownList>
                             </div>
                             <div class="form-group col-sm-12 col-md-2 col-xl-2">
                                 <label class="col-form-label">Start Date</label>
                                 <asp:TextBox ID="txtstartdate" runat="server" CssClass="form-control form-control-sm tanggal" AutoCompleteType="Disabled"></asp:TextBox>
                             </div>
                             <div class="form-group col-sm-12 col-md-2 col-xl-2">
                                 <label class="col-form-label">End Date</label>
                                 <asp:TextBox ID="txtenddate" runat="server" CssClass="form-control form-control-sm tanggal" AutoCompleteType="Disabled"></asp:TextBox>
                             </div>
                             <div class="form-group col-sm-12 col-md-2 col-xl-2">
                                 <label class="col-form-label d-block">&nbsp;&nbsp;&nbsp;</label>
                                 <asp:Button CssClass="btn btn-sm btn-info position-absolute bottom-0" ID="btnSearch" runat="server" Text="Show" OnClick="btnSearch_Click"></asp:Button>
                             </div>

                         </div>

                         <div class="card-box">
                                 <div class="form-row p-3">
                                     <div class="form-group" style="width: 100%;">
                                         
                                         <asp:GridView ID="GRDT" runat="server" CssClass="table table-bordered table-bordered js-basic-example dataTable" ShowHeaderWhenEmpty="True" AutoGenerateColumns="False" OnRowCommand="GRDT_RowCommand">
                                             <Columns>
                                                 <asp:TemplateField HeaderText="Policy No.">
                                                     <ItemTemplate>
                                                         <asp:Label ID="lblpolicyno" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "policy_no")%>'></asp:Label>
                                                     </ItemTemplate>
                                                     <HeaderStyle Height="30px" CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                                     <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                 </asp:TemplateField>
                                                 <asp:TemplateField HeaderText="Customer Name">
                                                     <ItemTemplate>
                                                         <asp:Label ID="lblcustomername" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "company_name")%>'></asp:Label> 
                                                     </ItemTemplate>
                                                     <HeaderStyle Height="30px" CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                                     <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                                 </asp:TemplateField>
                                                 <asp:TemplateField HeaderText="Product">
                                                     <ItemTemplate>
                                                         <asp:Label ID="lblproduct" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "product_name")%>'></asp:Label>
                                                     </ItemTemplate>
                                                     <HeaderStyle Height="30px" CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                                     <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                                 </asp:TemplateField>
                                                 <asp:TemplateField HeaderText="Start Date">
                                                     <HeaderStyle CssClass="text-center font-weight-bold bg-light" />
                                                     <ItemStyle HorizontalAlign="Center" />
                                                     <ItemTemplate>
                                                         <asp:Label ID="lbldate1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "policy_start_date")%>'></asp:Label>
                                                     </ItemTemplate>
                                                 </asp:TemplateField>
                                                 <asp:TemplateField HeaderText="End Date">
                                                     <HeaderStyle CssClass="text-center font-weight-bold bg-light" />
                                                     <ItemStyle HorizontalAlign="Center" />
                                                     <ItemTemplate>
                                                         <asp:Label ID="lbldate2" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "policy_end_date")%>'></asp:Label>
                                                     </ItemTemplate>
                                                 </asp:TemplateField>
                                                 
                                                 <asp:TemplateField HeaderText="Premium">
                                                     <ItemTemplate>
                                                         <asp:Label ID="lblpremium" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "premium", "{0:N0}")%>'></asp:Label>
                                                     </ItemTemplate>
                                                     <HeaderStyle Height="30px" CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                                     <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                 </asp:TemplateField>
                                                 <asp:TemplateField HeaderText="Agent Name">
                                                     <ItemTemplate>
                                                         <asp:Label ID="lblagent" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "agent_name")%>'></asp:Label>
                                                     </ItemTemplate>
                                                     <HeaderStyle Height="30px" CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                                     <ItemStyle HorizontalAlign="Left"></ItemStyle>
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
                 
            </div> 
            
            <asp:LinkButton ID="lnkopenmodal" runat="server" data-toggle="modal" data-target="#modalInfo"></asp:LinkButton>
            <div id="modalInfo" class="modal fade bs-example-modal-lg" tabindex="-1" role="dialog" aria-labelledby="myLargeModalLabel" data-backdrop="static" data-keyboard="false" aria-hidden="true" aria-modal="true" style="display: none;">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal" id="btnclose" runat="server">×</button>
                            <h4 class="modal-title" id="myLargeModalLabel">Policy Proposal Info</h4>
                        </div>

                        <div class="modal-body">
                            <!-- Form row -->
                            <div class="row">
                                <div class="col-lg-12">
                                    <div class="row">
                                        <div class="col-md-12 p-3">
                                            <div class="form-group col-6">
                                                <label class="col-form-label">Policy No.</label>
                                                <asp:Label ID="lblpolicynoinfo" CssClass="form-control" runat="server"></asp:Label>
                                            </div>

                                            <div class="form-group col-6">
                                                <label class="col-form-label">Quotation Close By</label>
                                                <asp:Label ID="lblquocloseby" CssClass="form-control" runat="server"></asp:Label>
                                            </div>

                                            <div class="form-group col-6">
                                                <label class="col-form-label">Policy Enrolled By</label>
                                                <asp:Label ID="lblpolicyenrolledby" CssClass="form-control" runat="server"></asp:Label>
                                            </div>

                                            <div class="form-group col-6">
                                                <label class="col-form-label">Policy Printed Date</label>
                                                <asp:Label ID="lblpolicyprinted" CssClass="form-control" runat="server"></asp:Label>
                                            </div>

                                            <div class="form-group col-6">
                                                <label class="col-form-label">Invoice Settle By</label>
                                                <asp:Label ID="lblinvoicesettleby" CssClass="form-control" runat="server"></asp:Label>
                                            </div>

                                            <div class="form-group col-6">
                                                <label class="col-form-label">Invoice Settle Date</label>
                                                <asp:Label ID="lblinvoicesettledate" CssClass="form-control" runat="server"></asp:Label>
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
            
        <!-- end wrapper -->
        </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnSearch" />
               <%-- <asp:PostBackTrigger ControlID="txtendtime" />
                 <asp:PostBackTrigger ControlID="ddlstatus" />--%>
                <asp:PostBackTrigger ControlID="GRDT" />
               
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

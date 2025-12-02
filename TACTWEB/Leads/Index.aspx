<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Index.aspx.cs" Inherits="TACT.WEB.Leads.Index" %>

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

        .modal-dialog {
            height: 90%; /* = 90% of the .modal-backdrop block = %90 of the screen */
        }

        .modal-content {
            height: 100%; /* = 100% of the .modal-dialog block */
        }

        .modal-body {
            overflow: auto;
        }

        .activity-list {
            list-style: none;
            margin: 0;
            padding: 7px;
        }

            .activity-list li {
                background-color: cornflowerblue;
                position: relative;
                color: #fff;
                padding: 10px;
                border-radius: 5px;
                padding-right: 25px;
                text-align: justify;
                margin-top: 10px;
                width: 70%;
            }

            .activity-list li i {
                position: absolute;
                right: 10px;
                top: 10px;
                border-radius: 5px;
                justify-content: center;
                align-items: center;
                width: 25px;
                height: 25px;
            }

        .timeline {
            border-left: 1px solid hsl(0, 0%, 90%);
            position: relative;
            list-style: none;
        }

        .timeline .timeline-item {
            position: relative;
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
                        // window.location.href = "index.aspx?add=success&leads=";
                        window.location.reload(true);
                    })
                }, 100);

            }

            function AddSuccess(errMsg) {
                setTimeout(function () {

                    swal(
                        {
                            type: 'success',
                            title: errMsg,
                            confirmButtonClass: 'btn btn-confirm mt-2'
                        }
                    ).then(function () {
                        // window.location.reload(true);
                        window.location.href = "index.aspx?add=success&leads=";
                    })
                }, 100);

            }

            function EditSuccess(errMsg) {
                setTimeout(function () {

                    swal(
                        {
                            type: 'success',
                            title: errMsg,
                            confirmButtonClass: 'btn btn-confirm mt-2'
                        }
                    ).then(function () {
                        // window.location.reload(true);
                        window.location.href = "index.aspx?edit=success&leads=";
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
             <asp:LinkButton ID="LinkButton1" runat="server"></asp:LinkButton>   <!-- delete  -->
            <%--<asp:LinkButton ID="LinkButton1" runat="server" OnClick="LinkButton1_Click"></asp:LinkButton>--%>   <!-- delete  -->
             <div class="container-fluid">
             
                 <!-- Panel Header -->
                 <asp:Panel ID="pnlHeader" runat="server"> 
                         <div class="col-12">
                             <div class="form-group d-flex" id="headersec">
                                 <div class="col justify-content-start text-left" style="padding-left: 0">
                                    <span><h5 class="header-title text-muted">LEADS PAGE</h5></span>
                                 </div>

                                 <div class="col justify-content-end text-right">
                                    <asp:LinkButton ID="lnkAdd" runat="server" CssClass="btn btn-info" OnClick="lnkAdd_Click"><i class="fa fa-plus"></i> Add New</asp:LinkButton>&nbsp;
                                     <asp:LinkButton ID="lnkImport" runat="server" CssClass="btn btn-info" OnClick="lnkImport_Click"><i class="fa fa-download"></i> Import</asp:LinkButton>
                                  </div>
                             </div>
                         </div>
                        
                    
                 </asp:Panel>

                 <asp:Panel ID="pnlResult" runat="server" Visible="false" CssClass="rounded bg-white shadow">
                      <div class="row clearfix">
                           <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
                               <div class="row overflow-auto" style="max-height: 910px">
                                   <div>
                                       <div class="card-box ribbon-box">
                                           <div class="ribbon ribbon-custom">ADD / EDIT LEAD</div>
                                           <p class="text-muted font-14 m-b-30"></p>
                                           <div class="form-group col-md-12 p-3 mt-2">
                                               <asp:Panel ID="pnlInput" runat="server" CssClass="rounded">
                                                   <div>
                                                       <div class="card-body p-2">
                                                           <asp:HiddenField ID="isedit" runat="server" Value="no" />
                                                           <div class="form-group">
                                                               <label class="col-form-label p-1">Leads Name</label>
                                                               <div class="d-flex">
                                                                   <asp:TextBox ID="txtleadsname" CssClass="form-control" runat="server" required="required" MaxLength="100"></asp:TextBox>
                                                                   <asp:HiddenField ID="hdnreffno" runat="server" />
                                                                   <asp:HiddenField ID="hdnid" runat="server" Value="0" />
                                                               </div>
                                                           </div>
                                                           <div class="form-group">
                                                               <label class="col-form-label p-1">Leads Date</label>
                                                               <div class="d-flex">
                                                                   <asp:TextBox ID="txtleadsdate" CssClass="form-control tanggal" runat="server" required="required"></asp:TextBox>
                                                               </div>
                                                           </div>
                                                           <div class="form-group">
                                                               <label class="col-form-label p-1">Assigned To</label>
                                                               <asp:DropDownList ID="ddlassigned" CssClass="form-control" runat="server" required="required">
                                                               </asp:DropDownList>
                                                           </div>
                                                           <div class="form-group">
                                                               <label class="col-form-label p-1">Stage</label>
                                                               <asp:DropDownList ID="ddlstage" CssClass="form-control" runat="server" required="required">
                                                               </asp:DropDownList>
                                                           </div>
                                                           <div class="form-group">
                                                               <label class="col-form-label p-1">Remarks</label>
                                                               <asp:TextBox ID="txtremark" CssClass="form-control" runat="server" TextMode="MultiLine" Rows="3" MaxLength="500"></asp:TextBox>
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
                             <label class="col-form-label">Leads Stage </label>
                             <asp:DropDownList ID="ddlstagefilter" runat="server" CssClass="form-control form-control-sm"></asp:DropDownList>
                         </div>
                        <div class="form-group col-sm-12 col-md-1 col-xl-1">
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
                                                    <asp:HiddenField ID="hdnleadsid" runat="server" Value='<%#DataBinder.Eval(Container.DataItem, "id")%>'></asp:HiddenField> 
                                                    <asp:HiddenField ID="hdnstage" runat="server" Value='<%#DataBinder.Eval(Container.DataItem, "stage")%>'></asp:HiddenField> 
                                                </ItemTemplate>
                                                <HeaderStyle Width="10%" CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                                <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                            </asp:TemplateField>
                                       
                                            <asp:TemplateField HeaderText="Leads Name" >
                                                <ItemTemplate>
                                                    <asp:Label ID="lblleadsname" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "lead_name")%>'></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                                <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                            </asp:TemplateField>
                                           
                                            <asp:TemplateField HeaderText="Leads Date">
                                                <HeaderStyle CssClass="text-center font-weight-bold bg-light" />
                                                <ItemStyle HorizontalAlign="Center" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lbldate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "lead_date")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                           
                                            <asp:TemplateField HeaderText="Assigned To">
                                                <HeaderStyle CssClass="text-center font-weight-bold bg-light" />
                                                <ItemStyle HorizontalAlign="Center" />
                                                <ItemTemplate>
                                                    <asp:HiddenField ID="hdnassignedto" runat="server" Value='<%#DataBinder.Eval(Container.DataItem, "assign_to")%>' />
                                                    <asp:Label ID="lblassigned" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "assignedto")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Stage">
                                                <HeaderStyle CssClass="text-center font-weight-bold bg-light" />
                                                <ItemStyle HorizontalAlign="Center" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblstaging" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "stage_name")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Remarks">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblremark" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "remark")%>'></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle Height="30px" CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                                <ItemStyle></ItemStyle>
                                            </asp:TemplateField>
                                          
                                            <asp:TemplateField HeaderText="Action">
                                                <HeaderStyle CssClass="text-center font-weight-bold bg-light" Width="10%"></HeaderStyle>
                                                <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="btnView" runat="server" data-toggle="tooltip" data-placement="left" title="View Detail" CommandName="SET" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>"> <i class="mdi mdi-eye"></i></asp:LinkButton>
                                                    <asp:LinkButton ID="btnEdit" runat="server" data-toggle="tooltip" data-placement="left" title="EDIT" CommandName="SETEDIT" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>"> <i class="fa fa-edit"></i></asp:LinkButton>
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
                <div class="modal-dialog modal-xl">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal" id="btnclose" onclick="window.location.href ='index.aspx'" runat="server">×</button>
                            <h4 class="modal-title" id="myLargeModalLabel">Leads Detail Info</h4>
                        </div>

                        <div class="modal-body">
                            <div class="container-fluid">
                            <!-- Form row -->
                                <div class="row mb-3 rounded">
                                    <div class="col-lg-12">
                                        <div class="row justify-content-lg-center bg-light p-2">   
                                            <div class="col-md-3 col-xl-3 mb-2 h-100">
                                                <div class="p-3 bg-white rounded" style="border-left: 5px solid lightblue;">
                                                    <div class="card-block">   
                                                        <h6 class="m-b-20 p-2 text-muted">Title</h6>
                                                        <span class="font-weight-bold d-inline-block p-2" id="dashboard_1" runat="server"></span>                        
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-md-3 col-xl-3 mb-2 h-100">
                                                <div class="p-3 bg-white rounded" style="border-left: 5px solid lightblue;">
                                                    <div class="card-block">
                                                        <h6 class="m-b-20 p-2 text-muted">Assigned to</h6>
                                                        <span class="font-weight-bold d-inline-block p-2" id="dashboard_2" runat="server"></span>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-md-3 col-xl-3 mb-2">
                                                <div class="p-3 bg-white rounded" style="border-left: 5px solid lightblue;">
                                                    <div class="card-block">
                                                        <h6 class="m-b-20 p-2 text-muted">Created Date</h6>
                                                        <span class="font-weight-bold d-inline-block p-2" id="dashboard_3" runat="server"></span>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-md-3 col-xl-3 mb-2">
                                                <%--<div class="p-3 bg-white rounded" style="border-left: 5px solid lightblue;">
                                                    <div class="card-block">
                                                        <div class="form-group">
                                                            <label class="text-muted">Current Stage</label>
                                                            <asp:DropDownList ID="ddlstageupdate" runat="server" CssClass="form-control form-control-sm">

                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>
                                                </div>--%>
                                                <div class="p-3 bg-white rounded" style="border-left: 5px solid lightblue;">
                                                    <div class="card-block">
                                                        <h6 class="m-b-20 p-2 text-muted">Current Stage</h6>
                                                        <span class="font-weight-bold d-inline-block p-2" id="dashboard_4" runat="server"></span>
                                                    </div>
                                                </div>
                                            </div>
                                    </div>
                                
                                    </div>
                                </div>
                                <div class="row rounded">
                                    <ul class="nav nav-tabs">
                                        <li>
                                            <a class="nav-link active" aria-current="page" data-toggle="tab" href="#tab_1">Cold Calling</a>    
                                        </li>
                                        <li>
                                            <a class="nav-link" data-toggle="tab" href="#tab_2">Proposal</a>
                                        </li>
                                        <li>
                                            <a class="nav-link" data-toggle="tab" href="#tab_3">Appointments</a>
                                        </li>
                                        <li>
                                            <a class="nav-link" data-toggle="tab" href="#tab_4">Presentation</a>
                                        </li>
                                        <li>
                                            <a class="nav-link" data-toggle="tab" href="#tab_5">Leads History</a>
                                        </li>
                                    </ul>

                                    <div class="tab-content" id="nav-tabContent">
                                        <div id="tab_1" class="tab-pane fade in show active p-2" role="tabpanel">
                                            <div class="col justify-content-end text-right">
                                                <asp:LinkButton ID="lnkaddcoldcalling" runat="server" CssClass="btn btn-info" OnClick="lnkaddcoldcalling_Click"><i class="fa fa-plus"></i> Add Cold Calling</asp:LinkButton>
                                            </div>
                                            <label class="page-title font-weight-bold m-b-20">Cold Calling Timeline</label>
                                             <div class="container-fluid p-2">
                                                <asp:Literal ID="litcoldcalling" runat="server"></asp:Literal>        
                                              </div>
                                        </div>

                                        <div id="tab_2" class="tab-pane fade in p-2" role="tabpanel">
                                            <div class="col justify-content-end text-right">
                                                <asp:LinkButton ID="lnkaddproposal" runat="server" CssClass="btn btn-info" OnClick="lnkaddproposal_Click"><i class="fa fa-plus"></i> Add Proposal</asp:LinkButton>
                                            </div>
                                            <label class="page-title font-weight-bold m-b-20">Proposal Timeline</label>
                                             <div class="container-fluid p-2">
                                                <asp:Literal ID="litproposal" runat="server"></asp:Literal>
                                             </div>
                                        </div>
                                     
                                        <div id="tab_3" class="tab-pane fade in p-2" role="tabpanel">
                                            <div class="col justify-content-end text-right">
                                                <asp:LinkButton ID="lnkaddappointment" runat="server" CssClass="btn btn-info" OnClick="lnkaddappointment_Click"><i class="fa fa-plus"></i> Add Appointment</asp:LinkButton>
                                            </div>
                                            <label class="page-title font-weight-bold m-b-20">Appointment Timeline</label>
                                             <div class="container-fluid p-2">
                                                <asp:Literal ID="litappointment" runat="server"></asp:Literal>
                                             </div>
                                        </div>
                                        <div id="tab_4" class="tab-pane fade in p-2" role="tabpanel">
                                            <div class="col justify-content-end text-right">
                                                <asp:LinkButton ID="lnkaddpresentation" runat="server" CssClass="btn btn-info" OnClick="lnkaddpresentation_Click"><i class="fa fa-plus"></i> Add Presentation</asp:LinkButton>
                                            </div>
                                            <label class="page-title font-weight-bold m-b-20">Presentation Timeline</label>
                                            <div class="container-fluid p-2">
                                                <asp:Literal ID="litpresentation" runat="server"></asp:Literal>
                                            </div>
                                        </div>
                                        <div id="tab_5" class="tab-pane fade in p-2" role="tabpanel">
                                            <label class="page-title font-weight-bold m-b-20 mt-2">Leads Timeline</label>
                                            <div class="container-fluid p-3">
                                                <asp:Literal ID="lithistory" runat="server"></asp:Literal>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                </div>
                            </div>
                       
                         <div class="modal-footer">
                         
                         </div>
                    </div>
                </div>
                <!-- /.modal-content -->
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
                                                        <asp:HyperLink ID="hyperlink1"
                                                            NavigateUrl="~/Files/Leads_template.xlsx"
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

            <!-- end wrapper -->
        </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="lnkAdd" />
                <asp:PostBackTrigger ControlID="btnSave" />
                <asp:PostBackTrigger ControlID="btnshow" />
                <asp:PostBackTrigger ControlID="GRDT" />
                <asp:PostBackTrigger ControlID="ddlmember" />
                <asp:PostBackTrigger ControlID="ddlstagefilter" />
                <asp:PostBackTrigger ControlID="lnkImport" />
                <asp:PostBackTrigger ControlID="btnUpload" />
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

<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Index.aspx.cs" Inherits="TACT.WEB.Summary.Index" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Proposals Summary</title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0, user-scalable=no" />
    <meta content="A fully featured admin theme which can be used to build CRM, CMS, etc." name="description" />
    <meta content="Coderthemes" name="author" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />

    <link href="https://fonts.googleapis.com/icon?family=Material+Icons+Round" rel="stylesheet" />
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.7.2/css/fontawesome.min.css" integrity="sha512-v8QQ0YQ3H4K6Ic3PJkym91KoeNT5S3PnDKvqnwqFD1oiqIl653crGZplPdU5KKtHjO0QKcQ2aUlQZYjHczkmGw==" crossorigin="anonymous" referrerpolicy="no-referrer" />
    <script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/Chart.js/2.7.3/Chart.min.js"></script>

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
    <script src="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.7.2/js/all.min.js" integrity="sha512-b+nQTCdtTBIRIbraqNEwsjB6UvL3UEMkXnhzd8awtCYh0Kcsjl9uEgwVFVbhoj3uu1DO1ZMacNvLoyJJiNfcvg==" crossorigin="anonymous" referrerpolicy="no-referrer"></script>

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

        table th {
            font-size: 0.85em;
        }

        table td {
            font-size: 0.83em;
        }

        .chart-box {
            position:relative; 
            padding-top: 125%;
        }

        canvas {
            /*width:500px !important;*/
            height: 250px !important;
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


        function InIEvent() {
            $("div").remove(".tooltip");
            $.getScript("../Javascript/jquery.core.js");


            $('.tanggal').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy',
                todayHighlight: true

            });

            function BindDataTable() {
                var table = $('#GRSUM2').dataTable({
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
            }

            $(function () {
               // BindDataTable();

               // Sys.WebForms.PageRequestManager.getInstance().add_endRequest(BindDataTable);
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
                                    <h5 class="header-title text-muted">SUMMARY REPORT</h5>
                                </span>
                            </div>    
                        </div>
                    </div>
                    <div class="row justify-content-lg-center" style="width: 100%">
                        <div class="form-group d-flex justify-content-center mb-2 p-2">
                            <label class="p-1">Agent Name</label>
                            <div class="input-group date col-md-2">
                                <asp:DropDownList ID="ddlagent" runat="server" CssClass="form-control form-control-sm" AutoPostBack="true">
                                </asp:DropDownList>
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

               
                <div class="row justify-content-lg-center w-100 p-3">
                    <div class="col-12 mb-2">
                        <div class="card bg-white mr-2">
                            <div class="card-block">
                                <div class="page-title p-2">
                                    <label class="col-form-label">Kontribusi Per Channel</label>
                                </div>
                                <asp:GridView ID="GRSUM1" runat="server" CssClass="table table-bordered table-bordered" ShowHeaderWhenEmpty="True" AutoGenerateColumns="False" ShowFooter="true" OnRowDataBound="GRSUM1_RowDataBound">
                                    <Columns>
                                         <asp:TemplateField HeaderText="Channel">
                                            <ItemTemplate>
                                                <asp:Label ID="lblchannel" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "label")%>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Kontribusi (Rp)">
                                            <ItemTemplate>
                                                <asp:Label ID="lblkontribusi" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "kontribusi", "{0:N2}")%>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                            <div class="card-block">
                                <canvas id="myChartx"></canvas>
                            </div>    
                        </div>                   
                    </div>

                    <div class="col-12 mb-2">
                        <div class="card bg-white">
                            <div class="card-block">
                                <div class="page-title p-2">
                                    <label class="col-form-label">Kontribusi Per Status</label>
                                </div>
                                <asp:GridView ID="GRSUM2" runat="server" CssClass="table table-bordered table-bordered" ShowHeaderWhenEmpty="True" AutoGenerateColumns="False" ShowFooter="true" OnRowDataBound="GRSUM2_RowDataBound">
                                    <Columns>        
                                        <asp:TemplateField HeaderText="Status">
                                            <ItemTemplate>
                                                <asp:Label ID="lblstatus" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "label")%>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle Height="30px" CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Total Proposal">
                                            <ItemTemplate>
                                                <asp:Label ID="lbltotproposal" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "jml_proposal")%>'></asp:Label>
                                            </ItemTemplate>
                                           <%-- <FooterTemplate>
                                                <div style="text-align: center; font-weight: 600"">
                                                    <asp:Label ID="lbltot1" runat="server" Text="0"></asp:Label>
                                                </div>
                                            </FooterTemplate>--%>
                                            <HeaderStyle Height="30px" CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Persen Proposal">
                                            <ItemTemplate>
                                                <asp:Label ID="lblperproposal" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "persen_proposal", "{0:N0}")%>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle Height="30px" CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Total Kontribusi">
                                            <ItemTemplate>
                                                <asp:Label ID="lbltotkontribusi" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "tot_kontribusi", "{0:N2}")%>'></asp:Label>
                                            </ItemTemplate>
                                            <%--<FooterTemplate>
                                                <div style="text-align: center; font-weight: 600">
                                                    <asp:Label ID="lbltot2" runat="server" Text="0"></asp:Label>
                                                </div>
                                            </FooterTemplate>--%>
                                            <HeaderStyle Height="30px" CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Center"></ItemStyle> 
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Persen Kontribusi">
                                            <ItemTemplate>
                                                <asp:Label ID="lblperkontribusi" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "persen_kontribusi", "{0:N0}") %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle Height="30px" CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                            <div class="card-block">
                                <canvas id="myCharty"></canvas>
                            </div>
                        </div>
                    </div>

                    <div class="col-12 mb-2">
                        <div class="card bg-white mr-2">
                            <div class="card-block">
                                <div class="page-title p-2">
                                    <label class="col-form-label">Kontribusi Per Category</label>
                                </div>
                                <asp:GridView ID="GRSUM3" runat="server" CssClass="table table-bordered table-bordered" ShowHeaderWhenEmpty="True" AutoGenerateColumns="False" ShowFooter="true" OnRowDataBound="GRSUM3_RowDataBound">
                                    <Columns>                     
                                        <asp:TemplateField HeaderText="Category">
                                            <ItemTemplate>
                                                <asp:Label ID="lblcategory" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "label")%>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Total Proposal">
                                            <ItemTemplate>
                                                <asp:Label ID="lbltotproposal1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "jml_proposal", "{0:N0}")%>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle Height="30px" CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Total Kontribusi">
                                            <ItemTemplate>
                                                <asp:Label ID="lbltotkontribusi1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "tot_kontribusi", "{0:N2}")%>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle Height="30px" CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                            <div class="card-block">
                                <canvas id="myChartz"></canvas>
                            </div>         
                        </div>
                    </div>

                    <div class="col-12 mb-2">
                         <div class="card bg-white mr-2">
                             <div class="card-block">
                                 <div class="page-title p-2">
                                     <label class="col-form-label">Kontribusi Per Case</label>
                                 </div>
                                 <asp:GridView ID="GRSUM4" runat="server" CssClass="table table-bordered table-bordered" ShowHeaderWhenEmpty="True" AutoGenerateColumns="False" ShowFooter="true" OnRowDataBound="GRSUM3_RowDataBound">
                                     <Columns>
                                         <asp:TemplateField HeaderText="CASE">
                                             <ItemTemplate>
                                                 <asp:Label ID="lblcase" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "label")%>'></asp:Label>
                                             </ItemTemplate>
                                             <HeaderStyle CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                             <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                         </asp:TemplateField>
                                        
                                         <asp:TemplateField HeaderText="Jumlah Polis">
                                             <ItemTemplate>
                                                 <asp:Label ID="lbltotpolis" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "tot_proposal", "{0:N0}")%>'></asp:Label>
                                             </ItemTemplate>
                                             <HeaderStyle Height="30px" CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                             <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                         </asp:TemplateField>
                                         <asp:TemplateField HeaderText="Premi (Rp)">
                                             <ItemTemplate>
                                                 <asp:Label ID="lbltotpremi" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "premi", "{0:N2}")%>'></asp:Label>
                                             </ItemTemplate>
                                             <HeaderStyle Height="30px" CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                             <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                         </asp:TemplateField>
                                     </Columns>
                                 </asp:GridView>
                             </div>
                             
                             </div>
                    </div>
                </div>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="txtperiod1" /> 
                <asp:PostBackTrigger ControlID="txtperiod2" />
                <asp:PostBackTrigger ControlID="ddlagent" />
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
<script type="text/javascript">
    const xValues = <%=data_channel %>;
    const yValues = <%=data_per_channel %>;
    const barColors = [
        "#00bfff",
        "#0080ff",
        "#0040ff",
        "#73b4ff",
        "#20B2AA",
        "#008B8B"
    ];

    new Chart("myChartx", {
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
                text: 'Summary Per Channel'
            },
            legend: {
                display: true,
                position: 'left',
            },
            Response: true
        }
    });

    const aValues = <%=data_status %>;
    const bValues = <%=data_per_status %>;

    new Chart("myCharty", {
        type: "pie",
        data: {
            labels: aValues,
            datasets: [{
                backgroundColor: barColors,
                // borderColor: "rgba(0,0,255,0.1)",
                data: bValues,
                //   label: 'In Ratusan',
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            title: {
                display: true,
                text: 'Summary Per Status'
            },
            legend: {
                display: true,
                position: 'left',
            },
            Response: true
        }
    });

    const cValues = <%=data_category %>;
    const dValues = <%=data_per_category %>;

    new Chart("myChartz", {
        type: "pie",
        data: {
            labels: cValues,
            datasets: [{
                backgroundColor: barColors,
                // borderColor: "rgba(0,0,255,0.1)",
                data: dValues,
                //   label: 'In Ratusan',
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            title: {
                display: true,
                text: 'Summary Per Category'
            },
            legend: {
                display: true,
                position: 'left',
            },
            Response: true
        }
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
<script src="../plugins/bootstrap-select/js/bootstrap-select.js" type="text/javascript"></script>

<!-- Tooltipster js -->
<script src="../plugins/tooltipster/tooltipster.bundle.min.js"></script>

<script src="../plugins/bootstrap-datepicker/js/bootstrap-datepicker.min.js"></script>

<!-- Required datatable js -->
<script src="../plugins/datatables/jquery.dataTables.min.js"></script>
<script src="../plugins/datatables/dataTables.bootstrap4.min.js"></script>
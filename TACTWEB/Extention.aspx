<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Extention.aspx.cs" Inherits="TACT.Extention" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title></title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0, user-scalable=no" />
    <meta content="A fully featured admin theme which can be used to build CRM, CMS, etc." name="description" />
    <meta content="Coderthemes" name="author" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />

    <style>
        table.dataTable td {
        font-size: 0.88em;
}
    </style>

    <!-- Icons css -->
    <link href="/assets/icons.css?t=5" rel="stylesheet" type="text/css" />

    <!-- Tooltipster css -->
    <link rel="stylesheet" href="/plugins/tooltipster/tooltipster.bundle.min.css" />

    <!-- Plugins css-->
    <link href="/plugins/bootstrap-select/css/bootstrap-select.min.css" rel="stylesheet" />


    <!-- App css -->
    <link href="/assets/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <link href="/assets/style.css" rel="stylesheet" type="text/css" />
    <script src="Javascript/modernizr.min.js"></script>

    <link href="assets/jquery-ui.css" rel="stylesheet" />

    <link href="/plugins/bootstrap-datepicker/css/bootstrap-datepicker.min.css" rel="stylesheet" />

    <!-- Modal -->
    <link href="/plugins/custombox/css/custombox.min.css" rel="stylesheet" />

    <!-- Toastr css -->
    <link href="/plugins/jquery-toastr/jquery.toast.min.css" rel="stylesheet" />

    <!-- Sweet Alert css -->
    <link href="/plugins/sweet-alert/sweetalert2.min.css" rel="stylesheet" type="text/css" />

    <!-- DataTables -->
    <link href="/plugins/datatables/dataTables.bootstrap4.min.css" rel="stylesheet" type="text/css" />
    <link href="/plugins/datatables/buttons.bootstrap4.min.css" rel="stylesheet" type="text/css" />

    <!-- Responsive datatable examples -->
    <link href="/plugins/datatables/responsive.bootstrap4.min.css" rel="stylesheet" type="text/css" />

    <!-- jQuery  -->
    <script src="Javascript/jquery-1.12.0.min.js"></script>
    <script src="Javascript/popper.min.js"></script>
    <script src="Javascript/bootstrap.min.js"></script>
    <script src="Javascript/waves.js"></script>
    <script src="Javascript/jquery.slimscroll.js"></script>
    <script src="Javascript/jquery-ui.js"></script>

    <!-- Modal-Effect -->
    <script src="/plugins/custombox/js/custombox.min.js"></script>
    <script src="/plugins/custombox/js/legacy.min.js"></script>

    <script type="text/javascript">

        function jv_openModal_root() {
            setTimeout(function () { $('#lnkopenGroup').click(); $("div").remove(".tooltip"); window.top.cekResize(); }, 200);
        }

        
        function redirect() {
            location.href = 'Users.aspx ';
        }
        function SweetAlert(errMsg) {

            setTimeout(function () {
                swal(
                    {
                        title: errMsg,
                        type : 'success',
                        showConfirmButton: false,
                        timer: 3000
                    }
                ).catch(swal.noop)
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
                    type: 'warning',
                    showCancelButton: true,
                    confirmButtonText: "Yes",
                    cancelButtonText: "No",
                })
                    .then(function () {
                        // Set data-confirmed attribute to indicate that the action was confirmed
                        btnSimpan.dataset.confirmed = true;
                        btnSimpan.click();
                        btnSimpan.disabled = true;
                        return true;

                    }).catch(function (reason) {
                        // The action was canceled by the user
                        return false
                    });
            }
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

        $(document).ready(InIEvent);
        function InIEvent() {
            $("div").remove(".tooltip");
            $.getScript("Javascript/jquery.core.js");

            $('#LnkAdd, #lnkCari, #lnkSaveGR').tooltipster({
                animation: 'grow'
            });

            $('#modalGroup').on('shown.bs.modal', function () {
                $('#modalGroup').animate({ scrollTop: 0 }, 'slow');
            });

            $('.selectpicker').selectpicker();

            $(function () {
                var table = $('#GRExt').dataTable({
                    "order": [],
                    "columnDefs": [{
                        "targets": 'no-sort',
                        "orderable": false,
                    }],
                    ordering: [[0, 'asc']],
                    "scrollX": true,
                    retrieve: true
                });

                var tableGroup = $('#DGGroup').dataTable({
                    "order": [],
                    "columnDefs": [{
                        "targets": 'no-sort',
                        "orderable": false,
                    }],
                    lengthMenu: [
                        [-1],
                        ['All']
                    ]
                });

               
                $("#DGGroup_filter").hide();

            });

            $('#DGGroup thead th').css('background-color', '#f8f9fa');

            $(".dataTables_scrollHeadInner").css({ "width": "100%" });

            $(".table ").css({ "width": "100%" });

            $('form').parsley();
        }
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
                <div class="container-fluid">
                    <!-- Form row -->
                    <div class="row">
                        <div class="col-lg-12">
                            <div class="card-box ribbon-box rounded bg-white rounded shadow">
                                <div class="ribbon ribbon-custom">Master Extention Setting</div>
                                <p class="text-muted m-b-30 font-13">
                                    <asp:LinkButton ID="lnkRefreshModal" runat="server" />
                                    <asp:Panel ID="pnlFront" runat="server">
                                        <div class="row p-3">
                                            <div class="col-md-12">
                                                <div class="card-box">
                                                    <div class="form-row d-none">
                                                        <div class="form-group col-md-6">
                                                            <div class="form-group">
                                                                <label class="col-form-label">Search By</label>
                                                                <div class="form-row">
                                                                    <div class="form-group col-md-6">
                                                                        <asp:DropDownList ID="ddlSearch" runat="server" CssClass="form-control" data-style="btn-success">
                                                                            <asp:ListItem Value=" and UserName ">User ID</asp:ListItem>
                                                                            <asp:ListItem Value=" and Name ">User Name</asp:ListItem>
                                                                        </asp:DropDownList>
                                                                    </div>
                                                                    <div class="form-group col-md-6">
                                                                        <asp:TextBox CssClass="form-control" ID="txtSearch" runat="server"></asp:TextBox>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="form-row">
                                                        <div class="col-sm-12">
                                                            <div class="text-right m-t-30">
                                                                <asp:LinkButton runat="server" ID="lnkCari" CssClass="btn btn-icon waves-effect waves-light btn-info d-none" title="Cari"> <i class="mdi mdi-account-search"></i></asp:LinkButton>
                                                                <asp:LinkButton runat="server" ID="LnkAdd" CssClass="btn waves-effect waves-light btn-info" title="Add new Extention" OnClick="LnkAdd_Click"> <i class="fa fa-plus"></i> Add New</asp:LinkButton>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-md-12">
                                                <div class="card-box">
                                                    <div class="form-row">
                                                        <div class="form-group" style="width: 100%;">
                                                            <asp:GridView ID="GRExt" runat="server" CssClass="table table-bordered table-bordered dt-responsive nowrap" ShowHeaderWhenEmpty="true" OnRowCommand="GRExt_RowCommand"
                                                                AutoGenerateColumns="False">
                                                                <Columns>
                                                                    <asp:TemplateField HeaderText="No">
                                                                        <HeaderStyle CssClass="align-center bg-light" Width="10%"></HeaderStyle>
                                                                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblNO" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "RowNumber")%>'></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="Extention Number">
                                                                        <HeaderStyle CssClass="align-center bg-light"></HeaderStyle>
                                                                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblextentionid" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "ext")%>'></asp:Label>                                                       
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="IP Address">
                                                                        <HeaderStyle CssClass="align-center bg-light"></HeaderStyle>
                                                                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblip" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "ip_address")%>'></asp:Label>
                                                                            <asp:HiddenField ID="hdnpassword" runat="server" Value='<%#DataBinder.Eval(Container.DataItem, "password")%>'></asp:HiddenField>
                                                                            <%--<asp:HiddenField ID="hdnIsAktif" runat="server" Value='<%#DataBinder.Eval(Container.DataItem, "aktif")%>'></asp:HiddenField>--%>
                                                                            <%--<asp:HiddenField ID="hdnIsSuperAdmin" runat="server" Value='<%#DataBinder.Eval(Container.DataItem, "IsSuperAdmin")%>'></asp:HiddenField>--%>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="Action">
                                                                        <HeaderStyle CssClass="align-center bg-light" Width="10%"></HeaderStyle>
                                                                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                                        <ItemTemplate>
                                                                            <asp:LinkButton ID="lnkEdit" data-placement="top" data-toggle="tooltip" class="tooltips" data-original-title="Edit" runat="server" CommandName="SET" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>"><i class="fa fa-edit fa-lg"></i></asp:LinkButton>
                                                                            <asp:LinkButton ID="btnDelete" runat="server" UseSubmitBehavior="False" data-toggle="tooltip" data-placement="left" title="Delete" CommandName="SETDEL" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>" OnClientClick="return sweetAlertConfirm(this, 'Are you sure ?');"><i class="fa fa-trash"></i></asp:LinkButton>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                </Columns>
                                                            </asp:GridView>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </asp:Panel>
                                    <asp:Panel ID="pnlEdit" Visible="false" runat="server">
                                        <div class="row p-3">
                                            <div class="col-lg-12">
                                                <div class="card-box">
                                                    <%--  <h4 class="header-title m-t-0 m-b-20">List Menu</h4>--%>
                                                    <div class="row">
                                                        <div class="col-md-6">
                                                            <div class="card-box">
                                                                <asp:HiddenField ID="isedit" runat="server" Value="no" />
                                                                <div class="form-horizontal">
                                                                    <div class="form-group row">
                                                                        <label for="inputpid" class="col-3 col-form-label">Extention Number</label>
                                                                        <div class="col-9">
                                                                            <asp:TextBox CssClass="form-control" ID="txtextention" required="required" runat="server" MaxLength="4" onkeypress="return isnumerickey(event);"></asp:TextBox>
                                                                        </div>
                                                                    </div>

                                                                    <div class="form-group row">
                                                                        <label for="inputpid" class="col-3 col-form-label">Password</label>
                                                                        <div class="col-9">
                                                                            <asp:TextBox CssClass="form-control" ID="txtpassword" runat="server" MaxLength="10" AutoCompleteType="Disabled"></asp:TextBox>
                                                                        </div>
                                                                    </div>

                                                                    <div class="form-group row">
                                                                        <label for="inputpid" class="col-3 col-form-label">IP Address</label>
                                                                        <div class="col-9">
                                                                            <asp:TextBox CssClass="form-control" ID="txtip" runat="server" MaxLength="13"></asp:TextBox>
                                                                        </div>
                                                                    </div>

                                                                    <%--       <div class="form-group row justify-content-end">
                                                                        <div class=" col-9">
                                                                            <div class="checkbox checkbox-primary">
                                                                                <asp:CheckBox ID="chkIsActive" runat="server" />
                                                                                <label for="chkIsActive">
                                                                                    Is Active
                                                                                </label>
                                                                            </div>
                                                                        </div>
                                                                    </div>--%>

                                                                    <div class="form-group mb-0 justify-content-end row">
                                                                        <div class="col-9">
                                                                            <asp:Button ID="btnSimpan" CssClass="btn btn-outline-primary" runat="server" Text="SAVE" OnClick="btnSimpan_Click" OnClientClick="return sweetAlertsave(this,'Are you sure want to save ?');" />
                                                                            <asp:LinkButton ID="btnCancel" CssClass="btn btn-outline-primary" runat="server" Text="CANCEL" OnClick="btnCancel_Click" OnClientClick="window.location.reload(true);" />
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <!-- end card-box -->
                                            </div>
                                            <!-- end col -->
                                        </div>
                                    </asp:Panel>
                                </p>
                            </div>
                        </div>
                    </div>
                    <!-- end row -->

                    <asp:LinkButton ID="lnkopenGroup" runat="server" data-toggle="modal" data-target="#modalGroup"></asp:LinkButton>
                   
                    <!-- /.modal-dialog -->
                </div>
                <!-- /.modal -->

                </div>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="lnkCari" />
                <asp:PostBackTrigger ControlID="btnSimpan" />
                <asp:PostBackTrigger ControlID="lnkRefreshModal" />
            </Triggers>
        </asp:UpdatePanel>

            <div class="float-right mb-2 d-flex">

    </div>

    </form>
</body>
<script src="/plugins/bootstrap-select/js/bootstrap-select.js" type="text/javascript"></script>
<!-- App js -->
<script src="Javascript/jquery.app.js"></script>
<!-- Toastr js -->
<script src="/plugins/jquery-toastr/jquery.toast.min.js" type="text/javascript"></script>
<!-- Sweet Alert Js  -->
<script src="/plugins/sweet-alert/sweetalert2.min.js"></script>

<!-- Parsley js -->
    <script type="text/javascript" src="/plugins/parsleyjs/parsley.min.js"></script>
    <script src="/plugins/bootstrap-datepicker/js/bootstrap-datepicker.min.js"></script>

<!-- Tooltipster js -->
<script src="/plugins/tooltipster/tooltipster.bundle.min.js"></script>

<!-- Required datatable js -->
<script src="/plugins/datatables/jquery.dataTables.min.js"></script>
<script src="/plugins/datatables/dataTables.bootstrap4.min.js"></script>

<!-- Responsive examples -->
<script src="/plugins/datatables/dataTables.responsive.min.js"></script>
<script src="/plugins/datatables/responsive.bootstrap4.min.js"></script>
</html>
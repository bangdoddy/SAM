<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Edit_profile.aspx.cs" Inherits="MasterTemplate_Edit_profile" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">

    <!-------------------------------------------- Default Start ------------------------------------------------------>

    <meta charset="utf-8" />
    <title>Edit Profile</title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0, user-scalable=no" />
    <meta content="A fully featured admin theme which can be used to build CRM, CMS, etc." name="description" />
    <meta content="Coderthemes" name="author" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />

    <style>
        div.swal2-shown:not(.swal2-no-backdrop):not(.swal2-toast-shown) {
            overflow-y: visible !important;
            height: 800px
        }
    </style>

    <!-- Tooltipster css -->
    <link rel="stylesheet" href="/plugins/tooltipster/tooltipster.bundle.min.css" />

    <!-- Plugins css-->
    <link href="/plugins/bootstrap-select/css/bootstrap-select.min.css" rel="stylesheet" />

    <!-- App css -->
    <link href="/assets/css/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <link href="/assets/css/icons.css" rel="stylesheet" type="text/css" />
    <link href="/assets/css/style.css" rel="stylesheet" type="text/css" />

    <!-- Modal -->
    <link href="/plugins/custombox/css/custombox.min.css" rel="stylesheet" />

     <!-- Date picker css -->
    <link href="/plugins/bootstrap-datepicker/css/bootstrap-datepicker.min.css" rel="stylesheet" />

    <!-- Toastr css -->
    <link href="/plugins/jquery-toastr/jquery.toast.min.css" rel="stylesheet" />

    <!-- Sweet Alert css -->
    <link href="/plugins/sweet-alert/sweetalert2.min.css" rel="stylesheet" type="text/css" />

    <script src="/assets/js/modernizr.min.js"></script>

    <!-- DataTables -->
    <link href="/plugins/datatables/dataTables.bootstrap4.min.css" rel="stylesheet" type="text/css" />
    <link href="/plugins/datatables/buttons.bootstrap4.min.css" rel="stylesheet" type="text/css" />

    <!-- Responsive datatable examples -->
    <link href="/plugins/datatables/responsive.bootstrap4.min.css" rel="stylesheet" type="text/css" />

    <!-- jQuery  -->
    <script src="/Javascript/jquery-1.12.0.min.js"></script>
    <script src="/assets/js/popper.min.js"></script>
    <script src="/assets/js/bootstrap.min.js"></script>
    <script src="/assets/js/waves.js"></script>
    <script src="/assets/js/jquery.slimscroll.js"></script>

    <!-- Modal-Effect -->
    <script src="/plugins/custombox/js/custombox.min.js"></script>
    <script src="/plugins/custombox/js/legacy.min.js"></script>

    <script type="text/javascript">

        function jv_openModal_root() {
            setTimeout(function () { $('#lnkopenGroup').click(); $("div").remove(".tooltip"); window.top.cekResize(); }, 200);
        }

            function Alert(h, t, p, i, fr) {
            setTimeout(function () {
                $.toast({
                    heading: h,
                    text: t,
                    position: p,
                    loaderBg: '#5ba035',
                    icon: i,
                    hideAfter: 2000,
                    stack: 1,
                    afterHidden: function () {
                        if (fr == '1') {
                            window.location.href = 'Changepassword.aspx';
                        }
                    }
                });
            }, 0);
        }

        function SweetAlertAfterSave(errMsg, NanoText) {
            setTimeout(function () {
                swal(
                    {
                        title: errMsg,
                        html: NanoText,
                        confirmButtonClass: 'btn btn-confirm mt-2'
                    }).then(function () {
                        window.location.href = 'Changepassword.aspx';
                    })
            }, 100);
       } 

        function SweetAlert(errMsg, NanoText) {
            setTimeout(function () {
                swal(
                    {
                        title: errMsg,
                        html: NanoText,
                        confirmButtonClass: 'btn btn-confirm mt-2'
                    }
                ).catch(swal.noop)
            }, 100);
        }

        $(document).ready(InIEvent);
        function InIEvent() {
            $("div").remove(".tooltip");
            $.getScript("../assets/js/jquery.core.js");

            $('#LnkAdd, #lnkCari, #lnkSaveGR').tooltipster({
                animation: 'grow'
            });

            $('.selectpicker').selectpicker();

            $(function () {
                var table = $('#GRUser').dataTable({
                    "order": [],
                    "columnDefs": [{ "targets": 'no-sort', "orderable": false }, { responsivePriority: 1, targets: 0 },
                    { responsivePriority: 2, targets: -1 }],
                    ordering: [[0, 'asc']],
                    "scrollX": true,
                    retrieve: true
                });
            });

            $('#txtTalhir').datepicker({
                format: 'dd-mm-yyyy',
                autoclose: true,
                todayHighlight: true
            });  

            $('form').parsley();
        }
    </script>
    <script type="text/javascript">  
        $(document).ready(function () {
           
        });
    </script>  

</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <script type="text/javascript">
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(InIEvent);
        </script>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <div class="container-fluid">
                    <!-- Form row -->
                    <div class="row">
                        <div class="col-lg-6 p-2">
                            <div class="card-box ribbon-box">
                                <div class="ribbon ribbon-custom p-2">Edit Profile</div>
                                <p class="text-muted m-b-30 font-13">
                                </p>
                                </p>
                            <div class="form-row">
                                <div class="form-group col-md-12">
                                    <label for="username" style="margin-bottom: 35px;">Username</label>
                                    <div class="input-group">
                                        <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                                       <%-- <div class="input-group-append">
                                            <button id="show_password" class="btn btn-primary" type="button">
                                                <span class="fa fa-eye-slash icon"></span>
                                            </button>
                                        </div>--%>
                                    </div>
                                </div>

                                <div class="form-group col-md-12">
                                    <label for="nama" style="margin-bottom: 35px;">Nama Lengkap</label>
                                    <div class="input-group">
                                        <asp:TextBox ID="txtNama" runat="server" CssClass="form-control" MaxLength="50"></asp:TextBox>
                                        <%-- <div class="input-group-append">
                                        <button id="show_password" class="btn btn-primary" type="button">
                                            <span class="fa fa-eye-slash icon"></span>
                                        </button>
                                    </div>--%>
                                    </div>
                                </div>

                                <%--</div>
                                <div class="form-row">--%>
                                <div class="form-group col-md-12">
                                    <label for="talhir" style="margin-bottom: 35px;">Tanggal Lahir</label>
                                    <div class="input-group">
                                        <asp:HiddenField ID="txtPassword" runat="server" />
                                        <asp:TextBox ID="txtTalhir" CssClass="form-control" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                                <%--</div>--%>

                                <%--<div class="form-row">--%>

                                <div class="form-group col-md-12 mb-4">
                                    <label>Bagian</label>
                                    <asp:DropDownList ID="ddlBagian" runat="server" AutoPostBack="true" CssClass="ddl selectpicker show-tick" data-style="btn-success">
                                       
                                    </asp:DropDownList>
                                </div>
                               
                                <div class="form-group col-md-12">
                                    <label for="email" style="margin-bottom: 35px;">E-Mail</label>
                                    <div class="input-group">
                                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" MaxLength="50"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                                <div class="text-right m-t-30">
                                    <asp:Button ID="btnSave" CssClass="btn btn-outline-primary" runat="server" Text="Save" OnClick="btnSubmit_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                    <!-- end row -->
                </div>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnSave" />
            </Triggers>
        </asp:UpdatePanel>

    </form>
</body>
<script src="/plugins/bootstrap-select/js/bootstrap-select.js" type="text/javascript"></script>
<!-- App js -->
<script src="/assets/js/jquery.app.js"></script>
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


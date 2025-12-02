<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="User_profile.aspx.cs" Inherits="TACT.WEB.User_profile" %>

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

        label {
            font-weight: 600;
        }

        li.parsley-required {
            color: red;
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
<link href="/assets/style.css?t=2" rel="stylesheet" type="text/css" />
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

        function previewFile() {
            var preview = document.querySelector('#<%=profilepic.ClientID %>');
            var file = preview.files[0];
            var reader = new FileReader();

            reader.onloadend = function () {
                preview.src = reader.result;
            }

            console.log(file.name);
            if (file) {
                // reader.readAsDataURL(file.name);
                preview.src = URL.createObjectURL(file);
            } else {
                preview.src = "";
            }
        }

        $(document).ready(InIEvent);
        function InIEvent() {
            $("div").remove(".tooltip");
            $.getScript("../javascript/jquery.core.js");

            $('#LnkAdd, #lnkCari, #lnkSaveGR').tooltipster({
                animation: 'grow'
            });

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

            profilepic.onchange = evt => {
                const [file] = profilepic.files
                if (file) {
                    imgProfile.src = URL.createObjectURL(file)
                }
            }
          }
    </script>
    <script type="text/javascript">  
        $(document).ready(function () {
           
        });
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
                            <div class="card-box ribbon-box bg-white shadow">
                                <div class="ribbon ribbon-custom p-2">Edit My Profile</div>
                                <p class="text-muted m-b-30 font-13"></p>
                                <div class="row p-3">
                                    <div class="col-6">
                                         <div class="card-body">
                                            <div class="form-group">
                                                <label>Username</label>
                                                <div class="input-group">
                                                    <asp:TextBox ID="txtusername" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                                                   <%-- <div class="input-group-append">
                                                        <button id="show_password" class="btn btn-primary" type="button">
                                                            <span class="fa fa-eye-slash icon"></span>
                                                        </button>
                                                    </div>--%>
                                                </div>
                                            </div>

                                            <div class="form-group">
                                                <label>Full Name</label>
                                                <div class="input-group">
                                                    <asp:TextBox ID="txtname" runat="server" CssClass="form-control" MaxLength="50"></asp:TextBox>
                                                    <asp:HiddenField ID="hdnPassword" runat="server" />
                                                </div>
                                            </div>
                               
                                            <div class="form-group">
                                                <label>E-Mail</label>
                                                <div class="input-group">
                                                    <asp:TextBox ID="txtemail" runat="server" CssClass="form-control" MaxLength="50"></asp:TextBox>
                                                </div>
                                            </div>

                                             <div class="form-group">
                                                 <label>Password</label>
                                                 <div class="input-group">
                                                     <asp:TextBox ID="txtpassword" runat="server" CssClass="form-control" MinLength="6" TextMode="Password"></asp:TextBox>
                                                 </div>
                                             </div>
                                         </div>
                                    </div>

                                    <div class="col-6">
                                       
                                        <div class="card-body">
                                            <div class="form-group">
                                                <asp:Image ID="imgProfile" runat="server" Width="200" CssClass="rounded-3" />
                                            </div
                                            <label class="col-form-label-lg">Change your Profile picture</label>
                                            <div class="d-flex">
                                                <asp:FileUpload ID="profilepic" runat="server" CssClass="form-control" /> 
                                                <asp:Label ID="lblmsg" runat="server"></asp:Label>
                                                <asp:Button ID="btnupload" runat="server" CssClass="btn btn-success" Text="Upload" OnClick="btnupload_Click" Visible="false" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="text-right p-3">
                                    <asp:Button ID="btnSave" CssClass="btn btn-outline-primary" runat="server" Text="Save" OnClick="btnSave_Click" />
                                    <asp:Button ID="btnCancel" CssClass="btn btn-outline-primary" runat="server" Text="Cancel" OnClientClick="window.location.href = 'home.aspx';" />
                                </div>
                            </div>
                        </div>
                    </div>
                    <!-- end row -->
                </div>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnSave" />
                <asp:PostBackTrigger ControlID="btnupload" />
            </Triggers>
        </asp:UpdatePanel>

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

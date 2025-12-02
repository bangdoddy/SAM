<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Organisation.aspx.cs" Inherits="TACT.WEB.Organisation" %>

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
    </style>

   

 <!-- App css -->
 <link href="assets/bootstrap.min.css" rel="stylesheet" type="text/css" />
 <link href="assets/icons.css" rel="stylesheet" type="text/css" />
 <link href="assets/style.css" rel="stylesheet" type="text/css" />

          <!-- Plugins css-->
<link href="plugins/select2/css/select2.css" rel="stylesheet" />

 <link href="assets/jquery-ui.css" rel="stylesheet" />

 <link href="plugins/bootstrap-datepicker/css/bootstrap-datepicker.min.css" rel="stylesheet" />

 <!-- Sweet Alert css -->
 <link href="plugins/sweet-alert/sweetalert2.min.css" rel="stylesheet" type="text/css" />


 <!-- jQuery  -->
 <script src="Javascript/jquery-1.12.0.min.js"></script>
 <script src="Javascript/popper.min.js"></script>
 <script src="Javascript/bootstrap.min.js"></script>
 <script src="Javascript/modernizr.min.js"></script>
 <script src="Javascript/waves.js"></script>
 <script src="Javascript/jquery.slimscroll.js"></script>
 <script src="Javascript/jquery-ui.js"></script>

     <!-- Toastr css -->
 <link href="plugins/jquery-toastr/jquery.toast.min.css" rel="stylesheet" />
 
     <!-- Modal -->
 <link href="plugins/custombox/css/custombox.min.css" rel="stylesheet" />
 
 <!-- Tooltipster css -->
 <link rel="stylesheet" href="plugins/tooltipster/tooltipster.bundle.min.css" />
     <!-- DataTables -->
 <link href="plugins/datatables/dataTables.bootstrap4.min.css" rel="stylesheet" type="text/css" />
 <link href="plugins/datatables/buttons.bootstrap4.min.css" rel="stylesheet" type="text/css" />

 <!-- Responsive datatable examples -->
 <link href="plugins/datatables/responsive.bootstrap4.min.css" rel="stylesheet" type="text/css" />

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
                        btnSimpan.disabled = true;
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
            $.getScript("Javascript/jquery.core.js");

          
            $('.select2Tags').each(function (index, element) {
                $(this).select2({
                    tags: true,
                    tokenSeparators: [',']
                });
            });

            $('#ddlmember').select2({
                placeholder: 'Type member name'
            });


            $("#ddlleader").select2({
                placeholder: {
                    id: -1,
                    text: "Type leader name" //Should be text not placeholder
                }
            });

            $('#GRMember').on('draw.dt', function () {
                $('select').select2();
            });

            ////////////////////////////////////////////////////////////////////////////////////////

            var selectedValue = $("option:selected", $('#ddlleader')).val();
            var GetSelectedValue = $('#<%= hdnmember.ClientID %>').val();

            $('#ddlmember').find('option[value="' + selectedValue + '"]').remove();

            $('#ddlleader').change(function() {
                
                var selectedValue = $("option:selected", this).val();

                $('#ddlmember').find('option[value="' + selectedValue + '"]').remove();
            });

            let hasil = '';

            $('[id*=ddlmember]').on('change', function () {
                
                hasil = $(this).val();

                $('[id*=hdnmember]').val(hasil);
            });   

            if (GetSelectedValue) {
                var valuesArray = GetSelectedValue.split(',');

                $('[id*=ddlmember]').val(valuesArray).trigger('change');
            } else {
                console.log($('#<%= hdnmember.ClientID %>').val());
            }

            $(function () {
                var table = $('#GRMember').dataTable({
                    "order": [],
                    "columnDefs": [{
                        "targets": 'no-sort',
                        "orderable": false,
                    }],
                    ordering: [[0, 'asc']],
                    "scrollX": true,
                    retrieve: true,
                });
            });


            $('form').parsley();
        }
    </script>

    <style>
        .bootstrap-tagsinput .tag {
  background: gray;
  border: 1px solid black;
  padding: 0 6px;
  margin-right: 2px;
  color: white;
  border-radius: 4px;
}
    </style>
</head>
<body>
    <!-- Page Loader -->
    <div class="loader-container">
        <div class="loader"></div>
    </div>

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
                                <div class="ribbon ribbon-custom">Organization Setting</div>
                                <p class="text-muted m-b-30 font-13">
                                    <asp:LinkButton ID="lnkRefreshModal" runat="server" />
                                    
                                    <asp:Panel ID="pnlEdit" runat="server" Visible="false">
                                        <div class="row p-3">
                                            <div class="col-lg-12">
                                                <div class="card-box">
                                                    <%--  <h4 class="header-title m-t-0 m-b-20">List Menu</h4>--%>
                                                    <div class="row">
                                                        <div class="col-md-6">
                                                            <div class="card-box">
                                                                <div class="form-horizontal">
                                                                    <div class="form-group row">
                                                                        <asp:HiddenField ID="isedit" runat="server" Value="no" />
                                                                        <label for="inputpid" class="col-3 col-form-label">Organization Name</label>
                                                                        <div class="col-9">
                                                                            <asp:HiddenField ID="hdnorganizationid" runat="server" Value="0" />
                                                                            <asp:TextBox CssClass="form-control" ID="txtname" required="required" runat="server"></asp:TextBox>
                                                                        </div>
                                                                    </div>

                                                                    <div class="form-group row">
                                                                       <label for="inputpid" class="col-3 col-form-label">Report To</label>
                                                                       <div class="col-9">
                                                                           <asp:DropDownList ID="ddlleader" runat="server" CssClass="form-control" AutoPostBack="true">
                                                                               
                                                                           </asp:DropDownList>
                                                                       </div>
                                                                    </div>

                                                                    <div class="form-group row">
                                                                        <label for="inputpid" class="col-3 col-form-label">Members</label>
                                                                        <div class="col-9">
                                                                            <asp:DropDownList ID="ddlmember" runat="server" CssClass="form-control select2Tags" multiple="multiple">
                                                                                
                                                                            </asp:DropDownList>
                                                                            <asp:HiddenField ID="hdnmember" runat="server" />
                                                                        </div>
                                                                    </div>
                                                           
                                                                    <div class="form-group row justify-content-end">
                                                                        <div class=" col-9">
                                                                            <div class="checkbox checkbox-primary">
                                                                                <asp:CheckBox ID="chkIsActive" runat="server" />
                                                                                <label for="chkIsActive">
                                                                                    Is Active
                                                                                </label>
                                                                            </div>
                                                                        </div>
                                                                    </div>

                                                                    <div class="form-group mb-0 justify-content-end row">
                                                                        <div class="col-9 text-right">
                                                                            <asp:Button ID="btnSimpan" CssClass="btn btn-outline-primary" runat="server" Text="SAVE" OnClick="btnSimpan_Click" OnClientClick="return sweetAlertsave(this,'Are you sure want to save ?');" />                                                              
                                                                            <asp:LinkButton ID="btnCancel" CssClass="btn btn-outline-primary" runat="server" Text="CANCEL" OnClick="btnCancel_Click" />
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

                                    <asp:Panel ID="pnlHeader" runat="server">
                                        <div class="row">
                                            <div class="col-12">
                                                <div class="form-group d-flex col-md-12 justify-content-end text-right" id="param">
                                                    <asp:Button ID="btnAdd" CssClass="btn btn-info" runat="server" Text="Add New" OnClick="btnAdd_Click" />   
                                                </div>
                                            </div>

                                        </div>
                                    </asp:Panel>

                                    <asp:Panel ID="pnlFront" runat="server">
                                        <div class="row">
                                            <div class="col-md-12">
                                                <div class="card-box">
                                                    <div class="form-row">
                                                        <div class="form-group" style="width: 100%;">
                                                            <asp:GridView ID="GRMember" runat="server" CssClass="table table-bordered table-bordered dt-responsive nowrap" Width="100%" ShowHeaderWhenEmpty="true" OnRowDataBound="GRMember_RowDataBound" OnRowCommand="GRMember_RowCommand"
                                                                AutoGenerateColumns="False">
                                                                <Columns>
                                                                    <asp:TemplateField HeaderText="No">
                                                                        <HeaderStyle CssClass="align-center bg-light" Width="10%"></HeaderStyle>
                                                                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblNO" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "Rownumber")%>'></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="Organization" Visible="false">
                                                                        <HeaderStyle CssClass="align-center bg-light"></HeaderStyle>
                                                                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblorganizationid" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "organizationid")%>'></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="Organization Name">
                                                                        <HeaderStyle CssClass="align-center bg-light"></HeaderStyle>
                                                                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "organizationname")%>'></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="Report To">
                                                                        <HeaderStyle CssClass="align-center bg-light" Width="15%"></HeaderStyle>
                                                                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblleadername" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "leadername")%>'></asp:Label>
                                                                            <asp:HiddenField ID="hdnleaderid" runat="server" Value='<%#DataBinder.Eval(Container.DataItem, "leaderid")%>' />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="Members">
                                                                        <HeaderStyle CssClass="align-center bg-light"></HeaderStyle>
                                                                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblmember" runat="server" CssClass="text-muted"></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="Action">
                                                                        <HeaderStyle CssClass="align-center bg-light" Width="10%"></HeaderStyle>
                                                                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                                        <ItemTemplate>
                                                                            <asp:LinkButton ID="btnEdit" data-placement="top" data-toggle="tooltip" class="tooltips" data-original-title="Edit" runat="server" CommandName="GRUPEDT" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>"><i class="fa fa-edit"></i></asp:LinkButton>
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
                                </p>
                            </div>
                        </div>
                    </div>
                    <!-- end row -->

                    <asp:LinkButton ID="lnkopenGroup" runat="server" data-toggle="modal" data-target="#modalGroup"></asp:LinkButton>
                    <div id="modalGroup" class="modal fade bs-example-modal-lg" tabindex="-1" role="dialog" aria-labelledby="myLargeModalLabel" data-backdrop="static" data-keyboard="false" aria-hidden="true" style="display: none;">
                        <div class="modal-dialog modal-lg">
                            <div class="modal-content">
                                <div class="modal-header">
                                    <button type="button" class="close" data-dismiss="modal" aria-hidden="true"  id="btnclose" runat="server" onclick="redirect()">×</button>
                                    <h4 class="modal-title" id="myLargeModalLabel">Set Users Group</h4>
                                </div>
                                <div class="modal-body">
                                    <!-- Form row -->
                                    <div class="row">
                                        <div class="col-lg-12">
                                            
                                            
                                        </div>
                                    </div>
                                </div>
                                <!-- end row -->
                            </div>
                        </div>
                        <!-- /.modal-content -->
                    </div>
                    <!-- /.modal-dialog -->
                </div>
                <!-- /.modal -->

                </div>
            </ContentTemplate>
            <Triggers>
               <%-- <asp:PostBackTrigger ControlID="lnkCari" />--%>
                <asp:PostBackTrigger ControlID="btnSimpan" />
                <asp:PostBackTrigger ControlID="lnkRefreshModal" />
                <asp:PostBackTrigger ControlID="ddlmember" />
            </Triggers>
        </asp:UpdatePanel>

            <div class="float-right mb-2 d-flex">

    </div>

    </form>
</body>

    <!-- Parsley js -->
    <script type="text/javascript" src="plugins/parsleyjs/parsley.min.js"></script>

    <script src="plugins/bootstrap-datepicker/js/bootstrap-datepicker.min.js"></script>

    <!-- Sweet Alert Js  -->
    <script src="plugins/sweet-alert/sweetalert2.min.js"></script>
    <!-- Tooltipster js -->
    <script src="plugins/tooltipster/tooltipster.bundle.min.js"></script>

    <!-- Required datatable js -->
    <script src="plugins/datatables/jquery.dataTables.min.js"></script>
    <script src="plugins/datatables/dataTables.bootstrap4.min.js"></script>

    <!-- Responsive examples -->
    <script src="plugins/datatables/dataTables.responsive.min.js"></script>
    <script src="plugins/datatables/responsive.bootstrap4.min.js"></script>

     <script src="plugins/select2/js/select2.js" type="text/javascript"></script>

    <!-- App js -->
    <script src="Javascript/jquery.app.js"></script>



<!-- Toastr js -->
<script src="plugins/jquery-toastr/jquery.toast.min.js" type="text/javascript"></script>
</html>

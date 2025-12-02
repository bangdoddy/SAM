<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Proposal.aspx.cs" Inherits="TACT.WEB.Proposal.Proposal" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Input Daftar Terduga Organisasi Terorisme</title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0, user-scalable=no" />
    <meta content="A fully featured admin theme which can be used to build CRM, CMS, etc." name="description" />
    <meta content="Coderthemes" name="author" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />

     <!-- Plugins css-->
   <link href="../plugins/select2/css/select2.css" rel="stylesheet" />

    <!-- App css -->
    <link href="../assets/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <link href="../assets/icons.css" rel="stylesheet" type="text/css" />
    <link href="../assets/style.css" rel="stylesheet" type="text/css" />

    <script src="../javascript/modernizr.min.js"></script>

    <link href="../assets/jquery-ui.css" rel="stylesheet" />

    <link href="../plugins/bootstrap-datepicker/css/bootstrap-datepicker.min.css" rel="stylesheet" />
    <%--<link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/bootstrap-datetimepicker/4.7.14/css/bootstrap-datetimepicker.css" integrity="sha512-cOGz9gyEibwgs1MVDCcfmQv6mPyUkfvrV9TsRbTuOA12SQnLzBROihf6/jK57u0YxzlxosBFunSt4V75K6azMw==" crossorigin="anonymous" referrerpolicy="no-referrer" />--%>
    <link href="../plugins/bootstrap-datetimepicker/bootstrap-datetimepicker.css" rel="stylesheet" />

    <link href="../plugins/dropzone/dropzone.css" rel="stylesheet" />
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
        div.swal2-shown:not(.swal2-no-backdrop):not(.swal2-toast-shown) {
            overflow-y: visible !important;
            height: 800px
        }

        label {
            font-weight: 600;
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

        table.dataTable td {
            font-size: 0.88em;
        }

        li.parsley-required {
            color: red;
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

            function Comma(Num) {

                console.log('<%=CultureName%>');
                 var splitnya;
                 var koma;

                 var region = '<%=CultureName%>';

                 if (region == 'id-ID') {
                     splitnya = '.';
                     koma = ',';
                 }
                 else {
                     splitnya = ',';
                     koma = '.';
                 }

                 Num += '';
                 Num = Num.replace(splitnya, ''); Num = Num.replace(splitnya, ''); Num = Num.replace(splitnya, '');
                 Num = Num.replace(splitnya, ''); Num = Num.replace(splitnya, ''); Num = Num.replace(splitnya, '');
                 x = Num.split(koma);
                 x1 = x[0];
                 x2 = x.length > 1 ? koma + x[1] : '';
                 var rgx = /(\d+)(\d{3})/;


                 while (rgx.test(x1))
                     x1 = x1.replace(rgx, '$1' + splitnya + '$2');


                 return x1 + x2;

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

             <%-- $('#<%=txtend.ClientID%>').on('change', function () {
                   
                 var firstDate = new Date($('#<%=txtstart.ClientID%>').val());
                 var secondDate = new Date($('#<%=txtend.ClientID%>').val());

                  const firstDateInMs = firstDate.getTime()
                  const secondDateInMs = secondDate.getTime()

                  const differenceBtwDates = secondDateInMs - firstDateInMs

                  const aDayInMs = (24 * 60 * 60 * 1000)

                  const daysDiff = Math.round(differenceBtwDates / aDayInMs) + 1

                  $('#<%=txtDuration.ClientID%>').val(daysDiff);
                });--%>

                $('.startdate').datepicker({
                    autoclose: true,
                    format: 'yyyy-mm-dd',
                    todayHighlight: true,
                    startDate: "-2d",
                    endDate: "today"
                });

                $('.enddate').datepicker({
                    autoclose: true,
                    format: 'yyyy-mm-dd',
                    todayHighlight: true,
                    startDate: "-1d",
                    endDate: "today"
                });

                $('.tanggal').datepicker({
                    autoclose: true,
                    format: 'dd-M-yyyy',
                    todayHighlight: true,
                    startDate: "-1d",
                    endDate: "today"
                });

                $('#ddlproduct').select2({
                    placeholder: "Choose product" //Should be text not placeholder
                });

                $('#ddlregion').select2({
                    placeholder: {
                        id: -1,
                        text: "Choose regions" //Should be text not placeholder
                    }
                });

                $('#ddldistribution').select2({
                    placeholder: {
                        id: -1,
                        text: "Choose channel type" //Should be text not placeholder
                    }
                });

                $('#ddlcategory').select2({
                    placeholder: {
                        id: -1,
                        text: "Choose category" //Should be text not placeholder
                    }
                });

                $('#ddlstatus').select2({
                    placeholder: {
                        id: -1,
                        text: "Choose status" //Should be text not placeholder
                    }
                });

                let hasil = '';
                let i = 0;

                if ($('#mydropzone').length) {
                    Dropzone.autoDiscover = false;

                    var myDropzone = new Dropzone("#mydropzone", {
                        url: "~/Proposal/FileUploadHandler.ashx",
                        paramName: "file", // The name used to transfer the file
                        maxFilesize: 10, // MB
                        maxFiles: 10,
                        acceptedFiles: ".jpg,.jpeg,.png,.gif,.pdf,.doc,.docx",
                        addRemoveLinks: true,
                        dictDefaultMessage: "Drop files here or click to upload",
                        dictResponseError: "Server not Configured",
                        dictRemoveFile: "Remove"
                    });

                    myDropzone.on("uploadprogress", function (file, progress) {
                        console.log("Upload progress: " + progress + "%");
                    });

                    let arr = [];

                    myDropzone.on("success", function (file, response) {
                        console.log("File uploaded successfully");
                        // console.log(Dropzone.getElement("#mydropzone").getElementsByClassName("dz-filename")[0].innerText);

                        arr.push(file.name);

                        $('[id*=hdnfiles]').val(arr);

                        // $('[id*=lstfiles]').append("<option value='"+i+"'>"+hasil+"</option>");
                    });

                    myDropzone.on("error", function (file, response) {
                        console.log("Error uploading file");
                    });

                    myDropzone.on("addedfile", function (file) {

                        // var arr = myDropzone.files;

                        // arr.forEach((element) => {      

                        // });
                        // $('#mydropzone').append('<input type="hidden" id="filelist' + myDropzone.files.length + '" value="' + uploadList + '" />');
                    });
                }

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
                                    <span><h5 class="header-title text-muted">PROPOSAL ACTIVITIES</h5></span>
                                 </div>

                                 <div class="col justify-content-end text-right">
                                    <asp:LinkButton ID="lnkAdd" runat="server" CssClass="btn btn-info" OnClick="lnkAdd_Click"><i class="fa fa-plus"></i> Add New</asp:LinkButton>
                                     <%--<asp:Button ID="btnAdd" runat="server" CssClass="btn btn-info" Text="Add New" OnClick="btnAdd_Click" />--%>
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
                                                 <div class="col-6 float-start">
                                                    <div class="card-body p-2">
                                                     <asp:HiddenField ID="isedit" runat="server" Value="no" />
                                                        <div class="form-group">
                                                            <label class="col-9 col-form-label p-1">Proposal Date</label>
                                                            <asp:TextBox ID="txtproposaldate" CssClass="form-control tanggal" runat="server" required="required" AutoCompleteType="Disabled"></asp:TextBox>
                                                        </div>
                                                        <div class="form-group">
                                                            <label class="col-6 col-form-label p-1">Institution Name</label>
                                                            <div class="d-flex">
                                                                <asp:TextBox ID="txtlembaga" CssClass="form-control" runat="server" required="required"></asp:TextBox>
                                                                <asp:HiddenField ID="hdnreffno" runat="server" />
                                                            </div>
                                                        </div>
                                                    
                                                   <%-- <div class="form-group">
                                                        <label class="col-9 col-form-label p-1">PIC Number</label>
                                                        <asp:TextBox ID="txtpicnumber" CssClass="form-control" runat="server" required="required" MaxLength="16" onkeypress="return isnumerickey(event);"></asp:TextBox>
                                                    </div>--%>
                                                        <div class="form-group">
                                                            <label class="col-9 col-form-label p-1">Product</label>
                                                            <asp:DropDownList ID="ddlproduct" CssClass="form-control" runat="server" required="required">
                                                                <asp:ListItem Value="" Text=""></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </div>
                                                        <div class="form-group">
                                                            <label class="col-9 col-form-label p-1">Distribution</label>
                                                            <asp:DropDownList ID="ddldistribution" CssClass="form-control" runat="server" required="required"></asp:DropDownList>
                                                        </div>
                                                        <div class="form-group">
                                                            <label class="col-9 col-form-label p-1">Contribution</label>
                                                            <div class="input-group">
                                                                <span class="input-group-text">RP</span>
                                                                <asp:TextBox ID="txtcontribution" CssClass="form-control" runat="server" required="required" onkeypress="return isnumerickey(event);" onkeyup="javascript:this.value=Comma(this.value);" AutoCompleteType="Disabled"></asp:TextBox>
                                                            </div>
                                                        </div>
                                                        <div class="form-group">
                                                            <label class="col-9 col-form-label p-1">Budget</label>
                                                            <div class="input-group">
                                                                <span class="input-group-text">RP</span>
                                                                <asp:TextBox ID="txtbudget" CssClass="form-control" runat="server" required="required" onkeypress="return isnumerickey(event);" onkeyup="javascript:this.value=Comma(this.value);" AutoCompleteType="Disabled"></asp:TextBox>
                                                            </div>
                                                        </div>
                                                        <div class="form-group">
                                                            <label class="col-9 col-form-label p-1">Commission</label>
                                                            <div class="input-group">
                                                                <span class="input-group-text">RP</span>
                                                                <asp:TextBox ID="txtcommission" CssClass="form-control" runat="server" required="required" onkeypress="return isnumerickey(event);" onkeyup="javascript:this.value=Comma(this.value);" AutoCompleteType="Disabled"></asp:TextBox>
                                                            </div>
                                                        </div>
                                                        <div class="row form-group">
                                                            <div class="col">
                                                                <label class="col-9 col-form-label p-1">Effective Policy Date</label>
                                                                <asp:TextBox ID="txteffdate" CssClass="form-control startdate" runat="server" required="required" AutoCompleteType="Disabled"></asp:TextBox>
                                                            </div>
                                                        </div>
                                                        <div class="form-group">
                                                            <label class="col-9 col-form-label p-1">Existing Provider</label>
                                                            <asp:TextBox ID="txtprovider" CssClass="form-control" runat="server"></asp:TextBox>
                                                        </div>
                                                       
                                                    <%-- <div class="row form-group">
                                                          <div class="col">
                                                              <label class="col-9 col-form-label p-1">Start Date</label>
                                                              <asp:TextBox ID="txtstart" CssClass="form-control startdate" runat="server" required="required" AutoCompleteType="Disabled"></asp:TextBox>
                                                          </div>
                                                         <div class="col">
                                                             <label class="col-form-label p-1">End Date</label>
                                                             <asp:TextBox ID="txtend" CssClass="form-control enddate" runat="server" required="required" AutoCompleteType="Disabled"></asp:TextBox>
                                                         </div>
                                                     </div>--%>
                                                    </div>
                                                 </div>

                                                 <div class="col-5 float-start">
                                                     <div class="form-group">
                                                         <label class="col-9 col-form-label p-1">Region</label>
                                                         <asp:DropDownList ID="ddlregion" CssClass="form-control" runat="server" required="required"></asp:DropDownList>
                                                     </div>
                                                     <div class="form-group">
                                                         <label class="col-9 col-form-label p-1">Category</label>
                                                         <asp:DropDownList ID="ddlcategory" CssClass="form-control" runat="server" required="required">
                                                             
                                                         </asp:DropDownList>
                                                     </div>
                                                     <div class="form-group">
                                                         <label class="col-9 col-form-label p-1">Status</label>
                                                         <asp:DropDownList ID="ddlstatus" CssClass="form-control" runat="server" required="required">
                                                             <asp:ListItem Value="onprocess" Text="ON PROCESS"></asp:ListItem>
                                                             <asp:ListItem Value="closing" Text="CLOSING"></asp:ListItem>
                                                             <asp:ListItem Value="loss" Text="LOSS"></asp:ListItem>
                                                         </asp:DropDownList>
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
                                                     <div class="form-group">
                                                         <label class="col-6 col-form-label p-1">Upload Document(s)</label>
                                                         <div class="container">
                                                             <div id="mydropzone" runat="server" class="form-control dropzone" style="height: 20vh">
                                                                 <asp:HiddenField ID="hdnfiles" runat="server" />
                                                             </div>
                                                             <div id="filelist" class="table-responsive" runat="server">
                                                                 <table class="table table-borderless">
                                                                     <asp:Literal ID="litFile" runat="server"></asp:Literal>
                                                                 </table>
                                                             </div>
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
                     <div class="row">
                         <div class="col-md-12">
                             <div class="card-box">
                                 <div class="col-12">
                                     <div class="form-group">
                                         <label class="col-form-label">Show Data from </label>
                                         <asp:DropDownList ID="ddlmember" runat="server" CssClass="form-control" BackColor="#ffff99" AutoPostBack="true" OnSelectedIndexChanged="ddlmember_SelectedIndexChanged"></asp:DropDownList>
                                     </div>
                                 </div>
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
                                                 <asp:TemplateField HeaderText="Date">
                                                     <HeaderStyle CssClass="text-center font-weight-bold bg-light" Width="15%" />
                                                     <ItemStyle HorizontalAlign="Center" />
                                                     <ItemTemplate>
                                                         <asp:Label ID="lbldate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "created_date")%>'></asp:Label>
                                                     </ItemTemplate>
                                                 </asp:TemplateField>
                                                 <asp:TemplateField HeaderText="Institution Name">
                                                     <ItemTemplate>
                                                         <asp:Label ID="lblcustName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "nama_lembaga")%>'></asp:Label>
                                                     </ItemTemplate>
                                                     <HeaderStyle Height="30px" CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                                     <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                                 </asp:TemplateField>
                                                 <asp:TemplateField HeaderText="Product">
                                                     <ItemTemplate>
                                                         <asp:Label ID="lblproductname" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "product_name")%>'></asp:Label>
                                                     </ItemTemplate>
                                                     <HeaderStyle Height="30px" CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                                     <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                 </asp:TemplateField>
                                                
                                                 <asp:TemplateField HeaderText="Product ID" Visible="false">
                                                     <ItemTemplate>
                                                         <asp:Label ID="lblproduct" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "product_id")%>'></asp:Label>
                                                     </ItemTemplate>
                                                     <HeaderStyle Height="30px" CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                                     <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                 </asp:TemplateField>
                                                 
                                                 <asp:TemplateField HeaderText="Duration" Visible="false">
                                                     <ItemTemplate>
                                                         <asp:Label ID="lblduration" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "duration")%>'></asp:Label>
                                                     </ItemTemplate>
                                                     <HeaderStyle Height="30px" CssClass="text-center font-weight-bold bg-light"></HeaderStyle>
                                                     <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                 </asp:TemplateField>
                                                                                                 
                                                 <asp:TemplateField HeaderText="Remarks" Visible="true">
                                                     <ItemTemplate>
                                                         <asp:Label ID="lblremark" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "remark")%>'></asp:Label>
                                                         <asp:HiddenField ID="hdndistribution" runat="server" Value='<%#DataBinder.Eval(Container.DataItem, "distribution")%>' />
                                                         <asp:HiddenField ID="hdnbudget" runat="server" Value='<%#DataBinder.Eval(Container.DataItem, "budget")%>' />
                                                         <asp:HiddenField ID="hdncontribution" runat="server" Value='<%#DataBinder.Eval(Container.DataItem, "contrib")%>' />
                                                         <asp:HiddenField ID="hdncommission" runat="server" Value='<%#DataBinder.Eval(Container.DataItem, "komisi")%>' />
                                                         <asp:HiddenField ID="hdnprovider" runat="server" Value='<%#DataBinder.Eval(Container.DataItem, "provider")%>' />
                                                         <asp:HiddenField ID="hdneffdate" runat="server" Value='<%#DataBinder.Eval(Container.DataItem, "eff_date")%>' />
                                                         <asp:HiddenField ID="hdnregion" runat="server" Value='<%#DataBinder.Eval(Container.DataItem, "region")%>' />
                                                         <asp:HiddenField ID="hdncategory" runat="server" Value='<%#DataBinder.Eval(Container.DataItem, "category")%>' />
                                                         <asp:HiddenField ID="hdnstatus" runat="server" Value='<%#DataBinder.Eval(Container.DataItem, "status")%>' />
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
            
        <!-- end wrapper -->
        </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="lnkAdd" />
                <asp:PostBackTrigger ControlID="btnSave" />
                <asp:PostBackTrigger ControlID="ddlmember" />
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
<%--<script src="https://cdnjs.cloudflare.com/ajax/libs/bootstrap-datetimepicker/4.7.14/js/bootstrap-datetimepicker.min.js" integrity="sha512-PDFb+YK2iaqtG4XelS5upP1/tFSmLUVJ/BVL8ToREQjsuXC5tyqEfAQV7Ca7s8b7RLHptOmTJak9jxlA2H9xQA==" crossorigin="anonymous" referrerpolicy="no-referrer"></script>--%>
<script src="../plugins/bootstrap-datetimepicker/bootstrap-datetimepicker.min.js"></script>
<script src="../plugins/dropzone/dropzone.js"></script>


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
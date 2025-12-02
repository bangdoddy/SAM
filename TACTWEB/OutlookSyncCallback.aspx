<%@ Page Async="true" Language="C#" AutoEventWireup="true" CodeBehind="OutlookSyncCallback.aspx.cs" Inherits="TACT.WEB.OutlookSyncCallback" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Outlook Sync - Authorization Callback</title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0, user-scalable=no" />
    <meta content="Authorization callback for Outlook Sync" name="description" />
    <meta content="Coderthemes" name="author" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />

    <!-- App css -->
    <link href="/assets/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <link href="/assets/style.css" rel="stylesheet" type="text/css" />

    <!-- Sweet Alert css -->
    <link href="/plugins/sweet-alert/sweetalert2.min.css" rel="stylesheet" type="text/css" />

    <!-- jQuery  -->
    <script src="Javascript/jquery-1.12.0.min.js"></script>
    <script src="Javascript/bootstrap.min.js"></script>

    <script type="text/javascript">
        function showSuccess(message) {
            Swal.fire({
                title: 'Success!',
                text: message,
                icon: 'success',
                confirmButtonText: 'OK'
            }).then((result) => {
                if (result.isConfirmed) {
                    window.close();
                }
            });
        }

        function showError(message) {
            Swal.fire({
                title: 'Error!',
                text: message,
                icon: 'error',
                confirmButtonText: 'OK'
            }).then((result) => {
                if (result.isConfirmed) {
                    window.close();
                }
            });
        }

        function autoCloseWindow() {
            setTimeout(function() {
                window.close();
            }, 3000);
        }

        function showError(message) {

            setTimeout(function () {
                swal(
                    {
                        title: message,
                        type: 'warning',
                        showConfirmButton: false,
                        confirmButtonText: 'OK',
                        timer: 4000
                    }
                ).catch(swal.noop)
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
    </script>

</head>
<body>
    <form id="form1" runat="server">
        <div class="container-fluid">
            <div class="row justify-content-center">
                <div class="col-lg-6">
                    <div class="card-box mt-5">
                        <div class="text-center">
                            <h4 class="header-title mb-3">Outlook Sync Authorization</h4>
                            
                            <div id="loadingDiv" runat="server">
                                <div class="spinner-border text-primary" role="status">
                                    <span class="sr-only">Processing...</span>
                                </div>
                                <p class="mt-3 text-muted">Processing your authorization...</p>
                            </div>
                            
                            <div id="resultDiv" runat="server" visible="false">
                                <asp:Literal ID="litResult" runat="server"></asp:Literal>
                                <p class="mt-3 text-muted">This window will close automatically in a few seconds.</p>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- Sweet Alert -->
        <script src="/plugins/sweet-alert/sweetalert2.min.js"></script>
    </form>
</body>
</html>
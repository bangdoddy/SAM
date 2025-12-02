<%@ Page Async="true" Language="C#" AutoEventWireup="true" CodeBehind="OutlookSyncSettings.aspx.cs" Inherits="TACT.WEB.OutlookSyncSettings" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Outlook Sync Settings</title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0, user-scalable=no" />
    <meta content="A fully featured admin theme which can be used to build CRM, CMS, etc." name="description" />
    <meta content="Coderthemes" name="author" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />

    <!-- Icons css -->
    <link href="/assets/icons.css?t=5" rel="stylesheet" type="text/css" />

    <!-- App css -->
    <link href="/assets/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <link href="/assets/style.css" rel="stylesheet" type="text/css" />
    <script src="Javascript/modernizr.min.js"></script>

    <link href="assets/jquery-ui.css" rel="stylesheet" />

    <!-- Sweet Alert css -->
    <link href="/plugins/sweet-alert/sweetalert2.min.css" rel="stylesheet" type="text/css" />

    <!-- Toastr css -->
    <link href="/plugins/jquery-toastr/jquery.toast.min.css" rel="stylesheet" />

    <!-- DataTables -->
    <link href="/plugins/datatables/dataTables.bootstrap4.min.css" rel="stylesheet" type="text/css" />
    <link href="/plugins/datatables/buttons.bootstrap4.min.css" rel="stylesheet" type="text/css" />
    <link href="/plugins/datatables/responsive.bootstrap4.min.css" rel="stylesheet" type="text/css" />

    <!-- jQuery  -->
    <script src="Javascript/jquery-1.12.0.min.js"></script>
    <script src="Javascript/popper.min.js"></script>
    <script src="Javascript/bootstrap.min.js"></script>
    <script src="Javascript/waves.js"></script>
    <script src="Javascript/jquery.slimscroll.js"></script>
    <script src="Javascript/jquery-ui.js"></script>

    <script type="text/javascript">
        function showSuccess(message) {
            Swal.fire({
                title: 'Success!',
                text: message,
                icon: 'success',
                confirmButtonText: 'OK'
            });
        }

        function showError(message) {
            Swal.fire({
                title: 'Error!',
                text: message,
                icon: 'error',
                confirmButtonText: 'OK'
            });
        }

        function showInfo(message) {
            Swal.fire({
                title: 'Information',
                text: message,
                icon: 'info',
                confirmButtonText: 'OK'
            });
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

        $(document).ready(function () {
            $('#gvSyncLog').DataTable({
                "order": [[0, 'desc']],
                "scrollX": true,
                retrieve: true
            });
        });

        function copyAuthUrl() {
            var authUrlTextbox = document.getElementById('<%= txtAuthUrl.ClientID %>');
            if (authUrlTextbox.value) {
                authUrlTextbox.select();
                authUrlTextbox.setSelectionRange(0, 99999); // For mobile devices
                document.execCommand('copy');
                SweetAlert('Authorization URL copied to clipboard!');
            } else {
                WarningAlert('No authorization URL to copy. Please generate one first.');
            }
        }
    </script>

</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server" EnableCdn="true"></asp:ScriptManager>

        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <div class="container-fluid">
                    <!-- Form row -->
                    <div class="row">
                        <div class="col-lg-12">
                            <div class="card-box ribbon-box rounded bg-white p-2 rounded shadow">
                                <div class="ribbon ribbon-custom">Outlook Sync Settings</div>
                                <p class="text-muted m-b-30 font-13">
                                    Configure Microsoft Graph API settings for Outlook calendar synchronization
                                </p>
                                
                                <div class="row">
                                    <div class="col-lg-8">
                                        <div class="card-box">
                            <h4 class="header-title mb-3">Microsoft Graph API Configuration</h4>
                            
                            <div class="form-group">
                                <label for="txtClientId">Client ID <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtClientId" runat="server" CssClass="form-control" placeholder="Enter Azure App Client ID" MaxLength="200"></asp:TextBox>
                                <small class="form-text text-muted">Azure Active Directory Application Client ID</small>
                            </div>

                            <div class="form-group">
                                <label for="txtClientSecret">Client Secret <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtClientSecret" runat="server" CssClass="form-control" TextMode="Password" placeholder="Enter Azure App Client Secret" MaxLength="500"></asp:TextBox>
                                <small class="form-text text-muted">Azure Active Directory Application Client Secret</small>
                            </div>

                            <div class="form-group">
                                <label for="txtTenantId">Tenant ID <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtTenantId" runat="server" CssClass="form-control" placeholder="Enter Azure Tenant ID" MaxLength="200"></asp:TextBox>
                                <small class="form-text text-muted">Azure Active Directory Tenant ID</small>
                            </div>

                            <div class="form-group">
                                <label for="txtApiKey">API Key (Optional)</label>
                                <asp:TextBox ID="txtApiKey" runat="server" CssClass="form-control" placeholder="Enter additional API key if required" MaxLength="500"></asp:TextBox>
                                <small class="form-text text-muted">Additional API key for enhanced security (optional)</small>
                            </div>

                            <div class="form-group">
                                <div class="custom-control custom-checkbox">
                                    <asp:CheckBox ID="chkRealtimeSync" runat="server" CssClass="custom-control-input" />
                                    <label class="custom-control-label" for="chkRealtimeSync">Enable Real-time Sync</label>
                                </div>
                                <small class="form-text text-muted">When enabled, appointments will be automatically synced to Outlook when created or updated</small>
                            </div>

                            <div class="form-group">
                                <asp:Button ID="btnSave" runat="server" CssClass="btn btn-primary" Text="Save Settings" OnClick="btnSave_Click" />
                                <asp:Button ID="btnTest" runat="server" CssClass="btn btn-info ml-2" Text="Test Connection" OnClick="btnTest_Click" />
                                <asp:Button ID="btnSyncNow" runat="server" CssClass="btn btn-success ml-2" Text="Sync All Now" OnClick="btnSyncNow_Click" />
                            </div>
                        </div>
                    </div>

                    <div class="col-lg-4">
                        <div class="card-box">
                            <h4 class="header-title mb-3">Sync Status</h4>
                            
                            <div class="form-group">
                                <label>Last Sync Date:</label>
                                <p class="text-muted"><asp:Literal ID="litLastSyncDate" runat="server"></asp:Literal></p>
                            </div>

                            <div class="form-group">
                                <label>Connection Status:</label>
                                <p><asp:Literal ID="litConnectionStatus" runat="server"></asp:Literal></p>
                            </div>

                            <div class="form-group">
                                <label>Total Appointments:</label>
                                <p class="text-muted"><asp:Literal ID="litTotalAppointments" runat="server"></asp:Literal></p>
                            </div>

                            <div class="form-group">
                                <label>Synced Appointments:</label>
                                <p class="text-success"><asp:Literal ID="litSyncedAppointments" runat="server"></asp:Literal></p>
                            </div>

                            <div class="form-group">
                                <label>Pending Sync:</label>
                                <p class="text-warning"><asp:Literal ID="litPendingSync" runat="server"></asp:Literal></p>
                            </div>
                        </div>

                        <div class="card-box">
                            <h4 class="header-title mb-3">Setup Instructions</h4>
                            <ol class="text-muted small">
                                <li>Register an application in Azure Active Directory</li>
                                <li>Configure API permissions for Microsoft Graph (Calendars.ReadWrite)</li>
                                <li>Generate a client secret</li>
                                <li>Copy the Client ID, Client Secret, and Tenant ID</li>
                                <li>Paste the values in the form above</li>
                                <li>Test the connection and save settings</li>
                            </ol>
                        </div>
                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-12">
                                        <div class="card-box">
                                            <h4 class="header-title mb-3">User Authentication (Delegated Permissions)</h4>
                                            <p class="text-muted mb-3">
                                                For delegated permissions, each user must consent to allow the application to access their Outlook calendar.
                                            </p>
                                            
                                            <div class="row">
                                                <div class="col-lg-6">
                                                    <div class="form-group">
                                                        <label for="txtUserEmail">User Email</label>
                                                        <asp:TextBox ID="txtUserEmail" runat="server" CssClass="form-control" placeholder="Enter user email for authentication" MaxLength="255"></asp:TextBox>
                                                        <small class="form-text text-muted">Email of the user who needs to grant consent</small>
                                                    </div>
                                                    
                                                    <div class="form-group">
                                                        <asp:Button ID="btnGenerateAuthUrl" runat="server" CssClass="btn btn-warning" Text="Generate Authorization URL" OnClick="btnGenerateAuthUrl_Click" />
                                                        <asp:Button ID="btnSyncWithUserConsent" runat="server" CssClass="btn btn-success ml-2" Text="Sync with User Token" OnClick="btnSyncWithUserConsent_Click" Enabled="false" />
                                                    </div>
                                                </div>
                                                
                                                <div class="col-lg-6">
                                                    <div class="form-group">
                                                        <label>Authorization Status:</label>
                                                        <p><asp:Literal ID="litAuthStatus" runat="server" Text="<span class='text-muted'>Not authenticated</span>"></asp:Literal></p>
                                                    </div>
                                                    
                                                    <div class="form-group">
                                                        <label>Authorization URL:</label>
                                                        <div class="input-group">
                                                            <asp:TextBox ID="txtAuthUrl" runat="server" CssClass="form-control" ReadOnly="true" placeholder="Authorization URL will appear here"></asp:TextBox>
                                                            <div class="input-group-append">
                                                                <asp:Button ID="btnCopyUrl" runat="server" CssClass="btn btn-outline-secondary" Text="Copy" OnClientClick="copyAuthUrl(); return false;" />
                                                            </div>
                                                        </div>
                                                        <small class="form-text text-muted">Share this URL with the user to grant consent</small>
                                                    </div>
                                                </div>
                                            </div>
                                            
                                            <div class="alert alert-info" role="alert">
                                                <h6 class="alert-heading">How to use Delegated Permissions:</h6>
                                                <ol class="mb-0 small">
                                                    <li>Enter the user's email address</li>
                                                    <li>Click "Generate Authorization URL"</li>
                                                    <li>Copy and share the URL with the user</li>
                                                    <li>User clicks the URL and grants consent</li>
                                                    <li>After consent, you can sync appointments to their calendar</li>
                                                </ol>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-12">
                                        <div class="card-box">
                                            <h4 class="header-title mb-3">Sync Activity Log</h4>
                                            
                                            <div class="table-responsive">
                                                <asp:GridView ID="gvSyncLog" runat="server" CssClass="table table-bordered table-striped" 
                                                    AutoGenerateColumns="false" EmptyDataText="No sync activities found">
                                                    <Columns>
                                                        <asp:BoundField DataField="logdate" HeaderText="Date" DataFormatString="{0:dd-MMM-yyyy HH:mm}" />
                                                        <asp:BoundField DataField="SyncType" HeaderText="Appointment" />
                                                        <asp:BoundField DataField="useremail" HeaderText="User Email" />
                                                        <asp:BoundField DataField="status" HeaderText="Status" />
                                                        <asp:BoundField DataField="message" HeaderText="Message" />
                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
            </ContentTemplate>
        </asp:UpdatePanel>

        <!-- Sweet Alert -->
        <script src="/plugins/sweet-alert/sweetalert2.min.js"></script>
        <!-- Toastr -->
        <script src="/plugins/jquery-toastr/jquery.toast.min.js"></script>
        <!-- DataTables -->
        <script src="/plugins/datatables/jquery.dataTables.min.js"></script>
        <script src="/plugins/datatables/dataTables.bootstrap4.min.js"></script>
        <script src="/plugins/datatables/dataTables.responsive.min.js"></script>
        <script src="/plugins/datatables/responsive.bootstrap4.min.js"></script>

    </form>
</body>
</html>
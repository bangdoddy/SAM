<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SipSettings.aspx.cs" Inherits="TACT.WEB.Settings.SipSettings" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>SIP Settings</title>
    <link href="../assets/bootstrap.min.css" rel="stylesheet" />
     <link href="../assets/style.css" rel="stylesheet" type="text/css" />

     <script src="../javascript/modernizr.min.js"></script>

     <link href="../assets/jquery-ui.css" rel="stylesheet" />

     <link href="../plugins/bootstrap-datepicker/css/bootstrap-datepicker.min.css" rel="stylesheet" />
     <link href="../plugins/bootstrap-datetimepicker/bootstrap-datetimepicker.css" rel="stylesheet" />

     <!-- Sweet Alert css -->
     <link href="../plugins/sweet-alert/sweetalert2.min.css" rel="stylesheet" type="text/css" />

    <script>
        function SweetAlert(errMsg) {

            setTimeout(function () {

                swal(
                    {
                        type: 'success',
                        title: errMsg,
                        showConfirmButton: false,
                        timer: 4000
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
         <asp:ScriptManager ID="ScriptManager1" runat="server" EnableCdn="true"></asp:ScriptManager>
        <div class="container mt-4">
            <h5 class="mb-3">SIP/WebRTC Settings</h5>
            <div class="row">
                <div class="col-md-6">
                    <div class="form-group">
                        <label>Server</label>
                        <asp:TextBox ID="txtServer" runat="server" CssClass="form-control" Placeholder="sbc.example.com"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        <label>WSS URI</label>
                        <asp:TextBox ID="txtWss" runat="server" CssClass="form-control" Placeholder="wss://sbc.example.com:5090"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        <label>SIP Password</label>
                        <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control" Placeholder="••••••"></asp:TextBox>
                    </div>
                   
                    <asp:Literal ID="litMsg" runat="server"></asp:Literal>
                </div>
                <div class="col-md-6">
                    <div class="form-group">
                        <label>Your Extension</label>
                        <asp:TextBox ID="txtExt" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        <label>Display Name</label>
                        <asp:TextBox ID="txtDisplay" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                    </div>
                </div>
            </div>
            <div class="row p-2">
                 <div class="d-flex justify-content-end">
                    <asp:Button ID="btnSave" runat="server" CssClass="btn btn-info" Text="Save" OnClick="btnSave_Click" />
                 </div>
            </div>
        </div>
    </form>
</body>

<!-- Sweet Alert Js  -->
<script src="../plugins/sweet-alert/sweetalert2.min.js"></script>
</html>



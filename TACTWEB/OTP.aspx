<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="OTP.aspx.cs" Inherits="TACT.WEB.OTP" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Verify OTP</title>
    <link rel="icon" type="Login_v3/image/png" href="Login_v3/images/icons/takaful.ico"/>
    <link href="assets/bootstrap.min.css" rel="stylesheet" />

    <link rel="stylesheet" type="text/css" href="Login_v3/css/util.css"/>
	<link rel="stylesheet" type="text/css" href="Login_v3/css/main.css?t=1"/>
    <link href="assets/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <link href="assets/style.css" rel="stylesheet" type="text/css" />
    <link href="plugins/sweet-alert/sweetalert2.min.css" rel="stylesheet" type="text/css" />

    <script src="Javascript/jquery-1.12.0.min.js"></script>
    <script src="Javascript/bootstrap.min.js"></script>
    <script src="Javascript/modernizr.min.js"></script>
    <script src="plugins/sweet-alert/sweetalert2.min.js"></script>
    <style>
        .required:before {
            content: " *";
            color: red;
        }
    </style>
    <script>
        function SweetAlert(errMsg) {

            setTimeout(function () {
                swal(
                    {
                        title: errMsg,
                        type: 'success',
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

        
        var countDownDate = 60;

        var x = setInterval(function () {
            
            countDownDate--;

            document.getElementById("timer").innerHTML = "( " + countDownDate + " )";

            if (countDownDate <= 0) {
                clearInterval(x);
                // document.getElementById("timer").innerHTML = "EXPIRED";
                document.getElementById("btnResend").disabled = false;
                document.getElementById("expired").style.display = "none";

                $.ajax({
                    url: "OTP.aspx/ResetOTP",
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    processData: false,
                    cache: false,
                    success: function (result) {
                        console.log(result.d);
                    },
                    failure: function (response) {
                        alert(response.d);
                    }
                });

            }
        }, 1000);

        $(document).ready(function () {
            x();

            $('.selectpicker').selectpicker();
   
        });
        
    </script>
</head>

<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server" EnableCdn="true"></asp:ScriptManager>
   
        <div class="wrap-login100" style="position: absolute; top: 20%; left: 0; right: 0; margin: auto;">
            <div class="form-group">
                <label class="text-white font-weight-bold">Masukan OTP</label>
                <div class="d-flex">
                    <asp:TextBox ID="txtOTP" runat="server" CssClass="form-control" MaxLength="6" onkeypress="return isnumerickey(event);" AutoCompleteType="Disabled"></asp:TextBox>&nbsp;       
                </div>
               <asp:Label ID="errmsg" runat="server" CssClass="text-danger p-1" Visible="false" Text="Invalid OTP. Please try again"></asp:Label>
                <div class="p-2">
                    <span></span>
                    <span class="text-white">Periksa email anda yang terdaftar untuk mengetahui kode OTP anda. 
                    <span id="hiddenotp" name="hiddenotp" runat="server" />
                    <span id="expired" class="font-weight-bold"><span id="timer" runat="server" class="p-1"></span></span></span>
                </div>

                <div class="d-flex p-3 justify-content-center">
                    <asp:Button ID="btnLogin" runat="server" Text="VERIFY" OnClick="btnLogin_Click" CssClass="login100-form-btn p-2 mr-2" />
                    <asp:Button ID="btnResend" runat="server" Text="RESEND" OnClick="btnResend_Click" OnClientClick="x();" CssClass="login100-form-btn p-2" Enabled="false" />
                </div>
            </div>
        </div>
        
    </form>
</body>
<script src="Javascript/bootstrap.min.js"></script>

</html>

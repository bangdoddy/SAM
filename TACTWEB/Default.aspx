<%@ Page Language="C#" MasterPageFile="~/Site.master"  AutoEventWireup="true" CodeBehind="Default.aspx.cs" %>

<asp:Content ID="dasbor" ContentPlaceHolderID="MainContent" runat="Server">
    <iframe id="FormFrame" name="FormFrame" frameborder="0" runat="server" style="width: 100%" allowtransparency="true" scrolling="no"></iframe>


<script type="text/javascript">

    function getDocHeight(doc) {
        doc = doc || document;
        // stackoverflow.com/questions/1145850/
        var body = doc.body, html = doc.documentElement;
        var height = Math.max(body.scrollHeight, body.offsetHeight,
            html.clientHeight, html.scrollHeight, html.offsetHeight);

        return height;
    }

    function setIframeHeight(id) {

        var ifrm = document.getElementById(id);
        var doc = ifrm.contentDocument ? ifrm.contentDocument :
            ifrm.contentWindow.document;


        ifrm.style.visibility = 'hidden';
        ifrm.style.height = "1000px"; // reset to minimal height ...
        // IE opt. for bing/msn needs a bit added or scrollbar appears

        ifrm.style.height = getDocHeight(doc) + 4 + "px";

        ifrm.style.visibility = 'visible';

    }

    document.getElementById('MainContent_FormFrame').onload = function () { // Adjust the Id accordingly
        setIframeHeight(this.id);
    }

    function cekResize() {
        setTimeout(function (e) {
            //alert(jQuery(window.frames[0].document).height());
            setIframeHeight('MainContent_FormFrame');
        }, 50);

    }


    window.onresize = function () {
        setIframeHeight('MainContent_FormFrame');
    };

    function out() {
        window.location.reload();
    }

    function customResize() {
       
        window.top.cekResize();
    }
    function jv_openModal_root() {

        window.top.cekResize();
    }
    function onLoad() {
        window.onresize = customResize;
    }
</script>


</asp:Content>
<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Landscape.Web.Login" Async="true" %>

<asp:Content ID="Content2" ContentPlaceHolderID="Content" runat="server">
    <div id="divSiteSplash" class="background_gray_434A54" style="height: 100%; width: 100%;">
    </div>
    
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="LeftPanel" runat="server">
    <%--<table style="margin-top:-1vw; margin-left:-1vw" class="fadeIn">
        <tr>
	        <th><div class="VerticalTextBig"><div class="VerticalTextBig_inner">LOGIN&nbsp;&nbsp;</div></div></th>
        </tr>
    </table>--%>
   
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentAlarms" runat="server">


    <div>
        <div class="login-box">
            <div class="login-logo">
            </div>
            <!-- /.login-logo -->
            <div class="login-box-body zoom" style="transform-origin: right;">
                <img src="img/landscapeLogoFull.png" width="150px" style="margin-left: 51px; margin-bottom: 30px;" />
                <p class="login-box-msg">§§FORM/WELCOME</p>


                <div class="form-group has-feedback">
                    <asp:TextBox runat="server" ID="username" CssClass="form-control" ClientIDMode="Static" placeholder="§§FORM/USERNAME" />
                    <span class="fa fa-user form-control-feedback"></span>
                </div>
                <div class="form-group has-feedback">
                    <asp:TextBox runat="server" ID="password" TextMode="Password" CssClass="form-control" ClientIDMode="Static" placeholder="§§FORM/PASSWORD" />
                    <span class="fa fa-lock form-control-feedback"></span>
                </div>
                <div class="row">
                    <div class="col-md-7">
                    </div>
                    <!-- /.col -->
                    <div class="col-md-5">
                        <asp:Button ID="BtnConfirm" runat="server" OnClick="BtnConfirm_Click" OnClientClick="if($('#Content_DivInfo').length>0)$('#Content_DivInfo')[0].style.visibility='hidden';" CssClass="btn btn-primary btn-block btn-flat" Text="§§FORM/SIGN_IN" />
                    </div>
                    <!-- /.col -->
                </div>

                <img src="img/B80G-ORIZZONTALE-COLORI_TRASP.svg" style="height: 100px; margin-top: 40px;" />

            </div>
            <!-- /.login-box-body -->
        </div>
    </div>


    <br />

    <div id="DivInfo" style="text-align: center" runat="server">
        <div id="divInfo2"></div>
        <asp:Image ID="ImgAlert1" runat="server" Style="vertical-align: middle; width: 3%" src="img\alert.png" Visible="false" />
        <asp:Label runat="server" ID="LblInfo" CssClass="LabelLoginError">&nbsp;</asp:Label>
        <asp:Image ID="ImgAlert2" runat="server" Style="vertical-align: middle; width: 3%" src="img\alert.png" Visible="false" />
    </div>

    <script type="text/javascript">

        
        $(document).on('click', 'input[type="submit"]', function(e) {
           $.cookie("loginDate", Date.now());
        });


        $(document).ready(function () {

            hideContentInfo();
            if (!_vars)
                $.cookie("locked", "0");


            $("#divSiteSplash").css("background-image", "url(img/logo_enel.png)");


            document.getElementById("ctl00_ContentAlarms_BtnConfirm").addEventListener("click", function () {
                const usernameInput = document.getElementById("username");
                if (usernameInput && usernameInput.value.includes("@")) {
                    $.alert(msgLoginAD, {
                        type: 'info',
                        closeTime: 10000
                    });
                }
            });




            //RDD set cookie spostato in Main.Master per Identity Server
<%--            $.cookie("lockEnabled", "<%=Application["LockEnabled"].ToString().ToLower()%>");
            $.cookie("lockModalHideTimeoutMs", "<%=Application["LockModalHideTimeoutMs"].ToString()%>");
            $.cookie("lockModalLockTimeoutMs", "<%=Application["LockModalLockTimeoutMs"].ToString()%>");
            $.cookie("streamingDeviceTypeID", "<%=Application["StreamingDeviceTypeID"].ToString()%>");
            $.cookie("browserDeviceID", "<%=Application["BrowserDeviceID"].ToString()%>");
            $.cookie("streamingCommandTypeID", "<%=Application["StreamingCommandTypeID"].ToString()%>");
            $.cookie("licenseCheck", "<%=Application["LicenseCheck"].ToString()%>");
            $.cookie("multicastStreaming", "<%=Application["EnableMulticastStreaming"].ToString()%>");
            $.cookie("psimMode", "<%=Application["PsimMode"].ToString()%>");

            <%// disattivo il logout automatico se sono in debug (per usare breakpoints javascript)  %>

            <% #if DEBUG %>
                $.cookie("skipAutoLogout", "true");
                $.cookie("debug", "true");
            <% #else %>
                $.cookie("skipAutoLogout", "false");
                $.cookie("debug", "false");
            <% #endif %>

            if ("<%=AppRecycled%>" == "True" && $("#divInfo2").length > 0)
                $("#divInfo2").html("<div class='fadeIn' style='color:white; animation-delay: 2s; animation-iteration-count: 8; animation-duration: 0.2s;'>§§MSG/APP_UPDATED</div>");

            if("<%=Application["DefaultSiteID"].ToString()%>" != "0")
                $.cookie("currentSiteID", "<%=Application["DefaultSiteID"].ToString()%>");

            $.cookie("activeTenantID", "");--%>

            sessionStorage.clear();

        //RDD
            $("#button_mapBar").hide();
            $("#link-embedded-technological-tree").hide();
        //FG
            $("#divOffline").hide();
        });
    </script>

</asp:Content>

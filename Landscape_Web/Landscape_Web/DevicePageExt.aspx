<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="DevicePageExt.aspx.cs" Inherits="Landscape.Web.DevicePageExt" %>
<%@ Register Src="~/controls/NavMenu.ascx" TagPrefix="uc1" TagName="NavMenu" %>

<asp:Content ID="Content1" ContentPlaceHolderID="LeftPanel" runat="server">

    <% #if DEBUG %>
        <script type="text/javascript" src="js/pages/devicePage.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
        <script type="text/javascript" src="dist/pages/devicePage.min.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #endif %>

    <section id="sidebar-menu" class="sidebar">
        <!-- Sidebar user panel -->
        <!-- Logo -->
        <a href="./" class="logo">
            <!-- mini logo for sidebar mini 50x50 pixels -->
            <span class="logo-mini"></span>
            <!-- logo for regular state and mobile devices -->
            <span class="logo-lg"></span>
            <img src="img/LandscapeLogo.png"  />
        </a>

        <ul id="tblLeft" class="sidebar-menu" data-widget="tree">
                
       </ul>
    </section>
   <%-- <div style="position:relative;height:100%;-moz-user-select: none;
        -webkit-user-select: none; -ms-user-select: none; user-select: none; -o-user-select: none;" >

        <table id="tblLeft" style="height:100%; width:100%"; border="0">
            <tr>
                <td class='menuTitle'>DISPOSITIVI</td>
            </tr>
            <tr style="vertical-align:top;">
                <td>
                    <div id="divWrapTree" style="height:86vh; width:100%; overflow-y: auto; overflow-x: hidden; position:absolute;" >
                        <div id="divTree" style="position:relative; transition:all 0.3s; width:100%" class="tree"  >
                        </div>  
                    </div>
                </td>
            </tr>
        </table>
    </div>--%>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="Content" runat="server">
     <div id='loading' style="width:100%; height:100%;" >
        <div class="spinner" style="top:40%; left:48%;transform:translate(-52%,-60%); position:absolute" >
            <div class="bounce1"></div>
            <div class="bounce2"></div>
            <div class="bounce3"></div>
        </div>
    </div>

    <div id="divLevels" style="left:15%; top:11%; width:60%; height:80%; display:none; z-index:2;" class="WindowDark">
        <div id='divLevelsLoading' style="width:100%; height:100%">
            <div class="spinner" style="top:40%; left:48%;transform:translate(-52%,-60%); position:absolute" >
                <div class="bounce1"></div>
                <div class="bounce2"></div>
                <div class="bounce3"></div>
            </div>
        </div>

        <table id="tblLevels" style="width:100%; height:100%; display:none">
             <tr style="height:4vh; cursor:default;">
                <td class="formLabel" style="font-size:1.2vw; width:100%; text-align:center">NOTIFICHE ALLARMI</td>
                 <td style="right:30px" onclick="$('.popover').remove(); $('#divLevels').hide();">
                    <img src="img/closeWhite.png" title="Chiudi" style="width:0.8vw;vertical-align:middle;position:relative;" />
                </td>   
            </tr>
            <tr>
                <td colspan="2">
                    <iframe id="frLevels" style="width:100%; height:100%;"></iframe>
                </td>
            </tr>
        </table>

        <div style="position:absolute; left:1%; top:1%">
            <img id="imgLevelInfo" src="img/info.png" style="width:1vw;vertical-align:middle;position:relative; opacity:0.4" />
        </div>
    </div>

    <div style="left: 0px; height:60vh; width:100%; height:100%; overflow-x: hidden; overflow-y: hidden; position:relative;" >
        <div id="divPageRoot" style="position:relative; width:100%; height:100%;z-index:1; display:none">
        </div>
    </div>    
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentInfo" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="ContentAlarms" runat="server">
    <%--<table style="height:100%; width:100%">
        <tr>
            <td id="alarmTitle" class='menuTitle'>ALLARMI</td>
        </tr>
       <tr>
            <td>
                <div id="divLocationAlarms" style="height:100%;overflow:hidden;" ></div>
            </td>
        </tr>
    </table>--%>
    
    <table style="height: 100%; width: 100%">
        <%--<tr>
            <td id="alarmTitle" class='menuTitle'>§§TBL/LOCAL_ALARMS</td>
        </tr>--%>
       <tr>
            <td>
                <div id="divLocationAlarms" style="height: 100%; overflow: hidden;"></div>
            </td>
        </tr>
    </table>
  
</asp:Content>

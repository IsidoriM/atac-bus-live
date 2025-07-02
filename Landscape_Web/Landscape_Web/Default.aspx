<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="Landscape.Web.ViewLocation" %>

<asp:Content ID="Content1" ContentPlaceHolderID="LeftPanel" runat="server">

    <% #if DEBUG %>
    <script type="text/javascript" src="js/pages/default.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
    <script type="text/javascript" src="dist/pages/default.min.js?v=<%=Application["Version"].ToString()%>"></script>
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

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="Content" runat="server">
    <div id="divMap" class="map" style="height:100%;width:100%; position:absolute;">
        <div id="popup" style="background-color:white;margin-top:0px;"></div>
        <div id="mouse-position" style="background-color:white; right:0; position:absolute; z-index:9999; opacity:0.7"></div>
    </div> 
    <div id="divSiteSplash" class="background_gray_434A54" style="height: 100%; width: 100%;"></div>


    <div id="divCamWindowContainer"></div>

    <div id="divPlanCont" style="width: 100%; height: 100%">
        <div id="divPlan"
            style="opacity: 0; z-index: 1; width: 100%; height: 100%; background-size: 100% auto; background-repeat: no-repeat; border-collapse: collapse; -moz-user-select: none; -webkit-user-select: none; -ms-user-select: none; user-select: none; -o-user-select: none; position: relative"
            data-bind="attr: { oncontextmenu: 'return false' }, contextMenu: menu.menu(0, 0)">

            <div id="divZoom" class="LabelBig" style="z-index: 1; position: absolute; font-size: 2vw; top: 0.2vw; right: 1vw; background-color: white; color: black; opacity: 0.7; visibility: hidden">
                <img src="img/zoom.png" style="height: 1.6vw; display: inline; margin-top: -0.5vw; margin-left: 0.5vw" />
                <div id="divZoomLabel" style="display: inline; margin-right: 0.5vw"></div>
            </div>
            <div id="divInfo" class="LabelBig" style="z-index: 1; position: absolute; font-size: 1vw; bottom: 0.2vw; background-color: white; color: black; opacity: 0.6"></div>
            <img id="imgTmp" src="#" style="display: none" />
            <div id="divPageRoot" style="position: relative; display: none;"></div>
        </div>
    </div>

    <div id="divSubPlanImg" style="position: absolute; top: 0; left: 0; background-color: #092f56; padding: 1px; visibility: collapse; z-index: 99999">
    </div>

    <div id="divSubPlan" style="padding: 0; bottom: 0; position: absolute; display: none; border: 1px solid #092f56; z-index: 1">     
    </div>
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="ContentAlarms" runat="server">

    <table style="height: 100%; width: 100%">
        <%--<tr>
            <td id="alarmTitle" class='menuTitle'>ALLARMI LOCALI</td>
        </tr>--%>
        <tr>
            <td>
                <div id="divLocationAlarms" style="height: 100%; overflow: hidden;"></div>
            </td>
        </tr>
    </table>

</asp:Content>


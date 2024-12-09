<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="ConfigMainSystem.aspx.cs" Inherits="Landscape.Web.ConfigMainSystem" %>
<%@ Register Src="~/controls/NavMenu.ascx" TagPrefix="uc1" TagName="NavMenu" %>

<asp:Content ID="Content1" ContentPlaceHolderID="LeftPanel" runat="server">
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
    <table border='0' style='height:50%;width:100%;opacity:1; margin-top:16%'>
        <tr>
            <td style='text-align:center'>
                <%--RDD--%>
                <div style="color:white; font-size: 200px;">
                    <i class="fa fa-desktop"></i>
                </div>
                <%--<img style='height:13vw' src='img/systemLarge_NEW.png'/>--%>
                <%--<img style='height:13vw' src='img/systemLarge.png'/>--%>
            </td>
        </tr>
        <tr>
            <td class='LabelBig' style='text-align:center; vertical-align:top'>§§MAIN/TITLE</td>
        </tr>
    </table>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentInfo" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="ContentAlarms" runat="server">
    <uc1:NavMenu runat="server" ID="NavMenu" />

    <script type="text/javascript">
        $(document).ready(function () {
            initSysConfigMenu();
        });
    </script>
</asp:Content>

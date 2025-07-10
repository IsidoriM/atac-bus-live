<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="True" CodeBehind="NoAuth.aspx.cs" Inherits="Landscape.Web.NoAuth" %>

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
            <img src="img/LandscapeLogo.png" />
        </a>

        <ul id="tblLeft" class="sidebar-menu" data-widget="tree">
        </ul>
    </section>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="Content" runat="server">

    <table id="tblPaging" border="0" class="tblPaging-table-noauth">

        <tr style="text-align: center">
            <td class="LabelBig" colspan="2" style="top: 0px; position: relative; width: 95%; height: 100px; max-height: 150px;">§§TBL/TITLE
            </td>
        </tr>

        <tr style="text-align: center;max-height: 200px !important;">
            
            <td >

                <div>
                     <img src="img/alert.png" style="width: 20%;"/>
                </div>
            
            </td>
        </tr>

         

    </table>


    <script id="paging-control" type="text/html"></script>

    <% #if DEBUG %>
    <script type="text/javascript" src="js/pages/noAuth.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
    <script type="text/javascript" src="dist/pages/noAuth.min.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #endif %>
    
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentInfo" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="ContentAlarms" runat="server" Visible="false">
    <style>
    </style>
</asp:Content>

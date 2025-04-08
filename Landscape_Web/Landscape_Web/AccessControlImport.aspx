<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="AccessControlImport.aspx.cs" Inherits="Landscape.Web.AccessControlImport" %>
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
   
    <a class="aAcsImp" href="Template_ACS_Import.xlsx">Scarica</a>&nbsp;il modello, inserisci i dati richiesti e&nbsp;<label for="files" style="margin-bottom:0 !important"><a class="aAcsImp">importalo</a>&nbsp;nel sistema.</label>

    <input type="file" id="files" style="display:none;" accept=".xlsx" />

  <%--  <label for="files">
       
        <span class="formButton">§§BTN/IMPORT</span>
    </label>--%>

    <label for="files" class="formButton" style="cursor:pointer;">
        §§BTN/IMPORT
    </label>

   
    
    <%--<button class="formButton orizontal_button" onclick="$('#files').click();">§§BTN/IMPORT</button>--%>
    
    
    
    <script id="paging-control" type="text/html"></script>

    <% #if DEBUG %>
    <script type="text/javascript" src="js/pages/accessControlImport.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
    <script type="text/javascript" src="dist/pages/accessControlImport.min.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #endif %>

    <script>
        $(document).ready(function () {
            console.log("READY OK");

            $("#files").on("change", function (e) {
                console.log("CAMBIATO IL FILE");
            });

            $("#files").on("click", function () {
                console.log("CLICK SUL FILE");
            });
        });
    </script>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentInfo" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="ContentAlarms" runat="server">
    <uc1:NavMenu runat="server" ID="NavMenu" />

    <script type="text/javascript">
        $(document).ready(function () {
            initAccessControlMenu();
        });
    </script>
</asp:Content>



<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="AccessControlGates.aspx.cs" Inherits="Landscape.Web.AccessControlGates" %>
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

    <style>

        #tdContent {
            display: flex
        }

        #matrix {
            border-collapse: collapse;
        }
    
        #matrix td {
          text-align: center;
          padding: 0.5vw;
        }
    
       .itemPresent {
            color: black;
            background-color: #607893;
            width : 6vw;
            height: 6vw;
            margin: auto;
            border-radius: 1vw;
            border: 0.15vw solid #b0b0b0;
            cursor: pointer;
            font-weight: bold;
            opacity: 0;
            transition: background-color 0.2s ease;
        }

        .itemPresent:hover {
            filter: brightness(130%);
        }

        @keyframes fade-in {
            0% { opacity: 0; }
            100% { opacity: 1; }
        }

        @keyframes fade-in-disabled {
            0% { opacity: 0; }
            100% { opacity: 0.4; }
        }

        .itemPresentDisabled {
            color: black;
            background-color: gray;
            width : 6vw;
            height: 6vw;
            margin: auto;
            border-radius: 1vw;
            border: 0.15vw solid #b0b0b0;
            cursor:not-allowed;
            font-weight: bold;
            opacity: 0
        }

        .itemPresentCommandSent {
            color: black;
            background-color: cyan;
            width : 6vw;
            height: 6vw;
            margin: auto;
            border-radius: 1vw;
            border: 0.15vw solid #b0b0b0;
            cursor: wait;
            font-weight: bold;
            transition: background-color 0.2s ease;
        }

        .itemSelected {
            color: black;
            background-color: #3e72ae;
            width : 6vw;
            height: 6vw;
            margin: auto;
            border-radius: 1vw;
            border: 0.15vw solid #ffffff;
            cursor: pointer;
            font-weight: bold;
            transition: background-color 0.2s ease;
        }

       .itemSelected:hover {
            filter: brightness(130%);
        }

        .itemEmpty {
            color: #393e40;
            background-color:transparent;
            width : 6vw;
            height: 6vw;
            margin: auto;
            border-radius: 1vw;
            font-weight: bold;
            opacity: 0;
            border: 0.15vw solid #393e40;
        }

        .itemLabel {
            display: flex;
            align-items: center;
            justify-content: center;
            height: 100%;
        }

        .markerDiv {
            top: 0.1vw;
            right: 0.1vw;
            position: absolute;
            width: 1.3vw;
            height: 1.3vw;
            background-repeat: no-repeat;
            background-position: right;
            background-size:cover;
        }
    </style>

    <table id="matrix" style="margin: 0 auto">
        <tbody data-bind="foreach: grid">
            <tr data-bind="foreach: $data">
                <td>
                    <div data-bind="css: $data.cssClass, event: { click: onItemClick }, style: { backgroundColor: statusBgColor() }" style="position:relative">
                        <div class="itemLabel" data-bind="text: displayName"></div>
                        <div class="markerDiv" data-html="true" data-container="body" data-trigger="hover" data-bind="style: { 'background-image': deviceImage }, bootstrapPopover : {content : popOverHtml  }"></div>
                    </div>
                </td>
            </tr>
        </tbody>
    </table>

    <% #if DEBUG %>
    <script type="text/javascript" src="js/pages/accessControlGates.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
    <script type="text/javascript" src="dist/pages/accessControlGates.min.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #endif %>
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


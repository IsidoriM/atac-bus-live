<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="Ticket.aspx.cs" Inherits="Landscape.Web.Ticket" %>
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

    <table id="tblTicketConfig" class="fadeIn" border="0" style="top:0; position:relative; width:100%; height:100%; display:none">
        <tr style="text-align:center">
            <td class="LabelBig" id="tdTitle" colspan="1" style="text-align:center;"></td>
            <td rowspan="3" style="text-align:center">
                <div id="divTicketForm" style="margin-left:0.5vw"></div>
            </td>
        </tr>
        <tr id="trItems" style="text-align:center">
            <td colspan="1" style="vertical-align:top;height:32vw;">
                <div id="divEmpty" class="formLabel" style="visibility:collapse; position:absolute;">&nbsp;§§MSG/EMPTY</div>
                <table id="tblData" class="dataTable" style="width:98%; min-width:40vw; margin: 0 auto;vertical-align:top;">
                <thead>
                    <tr>
                        <th>§§TBL/NUMBER</th>
                        <th>§§TBL/CREATION_DATE</th>
                        <th>§§TBL/USER</th>
                        <th>§§TBL/DEVICE</th>
                        <th>§§TBL/ALARM</th>
                    </tr>
                </thead>
                <tbody data-bind="foreach: page">          
                    <tr style="line-height:2vw" data-bind="click: $root.select.bind($data, $index()), css: { dataTableSelectedRow: $root.selected() === $data }">
                        <td style="width:3vw" data-bind="text: TicketID"></td>
                        <td style="width:1vw" data-bind="text: smallDate(TicketUpdDate)"></td>
                        <td style="width:4vw" data-bind="text: AssignedUserName ? AssignedUserName : OwnerUserName"></td>
                        <td style="width:8vw" data-bind="text: DeviceName"></td>
                        <td style="width:10vw" data-bind="text: DeviceStatus"></td>
                    </tr>
                </tbody>
            </table>
        </td>
    </tr>
        <tr id="trPaging" style="vertical-align:bottom; text-align:center">
            <td id="tdPaging">
                <!--ko paging-control: { pageIndex: pageIndex, itemCount: itemCount, perPage: perPage }--><!--/ko-->
            </td>
        </tr>
    </table>

    <script id="paging-control" type="text/html"></script>
  
    <% #if DEBUG %>
        <script type="text/javascript" src="js/pages/ticket.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
        <script type="text/javascript" src="dist/pages/ticket.min.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #endif %>
    
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentInfo" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="ContentAlarms" runat="server">
    <uc1:NavMenu runat="server" ID="NavMenu" />

        <script type="text/javascript">
            $(document).ready(function () {
                initTicketMenu();
            });
        </script>
</asp:Content>

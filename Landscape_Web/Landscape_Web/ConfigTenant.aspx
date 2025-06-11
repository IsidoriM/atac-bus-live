<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="ConfigTenant.aspx.cs" Inherits="Landscape.Web.ConfigTenant" %>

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

    <!-- disattivo tutti i pulsanti in modo permanente -->
    <style>
        .formButton {
            font-family: Arial;
            color: gray !important;
            font-size: 1vw;
            background: #333333 !important;
            border: solid darkgray 1px;
            text-decoration: none;
            pointer-events: none;
            text-transform: uppercase;
        }
    </style>

    <table id="tblPaging" border="0" style="top: 0; position: relative; width: 100%; height: 100%; display: none;" data-bind="visible: true">

        <tr style="text-align: center;height: 4vw;">
            <td class="LabelBig" colspan="2" style="text-align: center;">§§TBL/TITLE
            </td>
        </tr>
        <tr style="text-align: center">
            <td style="vertical-align: top; height: 32vw;">
                <div id="divEmpty" class="formLabel" style="visibility: collapse; position: absolute;">&nbsp;§§MSG/EMPTY</div>

                <table id="tblData" class="table-test" style="visibility: visible; width: 98%; min-width: 30vw; margin: 0 auto; vertical-align: top; max-width: none; display: inline-table; margin-bottom: 2px;">
                    <thead class="tabel-test-thead">
                        <tr>
                            <th id="tenant-id">§§TBL/ID</th>
                            <th id="tenant-name" onclick="onSearchName(this,'§§TBL/NAME')">
                                <span class="rounded"></span>
                                §§TBL/NAME&nbsp;
                                <img src="img/search.png" style="height: 13px" />&nbsp;
                                <img id="searchText_Reset" style="display: none; height: 13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchText');" src="img/closeRed.png" />
                            </th>
                            <th id="tenant-desc">§§TBL/DESCR</th>
                        </tr>
                    </thead>
                    <tbody data-bind="foreach: page" style="top: 2px; position: relative;">   
                        <tr style="line-height: 2vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">
                            <td style="width: 4vw" data-bind="text: TenantID"></td>
                            <td style="width: 13vw" class="tenantName" data-bind="text: TenantName"></td>
                            <td data-bind="text: TenantDescr"></td>
                        </tr>
                    </tbody>
                </table>
                                      <!-- CONTATORE -->
            <table class="dataTable" style="width: 98%; min-width: 20vw; margin: 0 auto; vertical-align: top;">
    <thead>
        <tr>
            <th>
                <div id="divTotale" style="visibility: collapse; display: flex; flex-direction: column;">
                    <div style="position: relative">
                        <div style="position: absolute; margin: 0; top: 50%; transform: translateY(-50%);">
                            §§MSG/TOTAL_GRID&nbsp;:&nbsp;
                            <div id="numRecTotale" style="display: inline; margin-bottom: 5px; margin-right: 5px;"></div>
                        </div>
                         
                        <div id="tdPaging" style="float: right">                             
                            <!--ko paging-control: { pageIndex: pageIndex, itemCount: itemCount, perPage: perPage }-->
                            <!--/ko-->
                        </div>

                    </div>
                </div>
            </th>
        </tr>
    </thead>
</table>

            </td>
            <td style="vertical-align: top; display: inline-block;">
                <table border="0" class="formTable responsive" style="border-radius: 6px; padding-top: 10px; margin-top: 10px; border: 2px solid white;">
                    <tr>
                        <td class="formLabel">§§TBL/NAME</td>
                        <td>
                            <input id="txtTenantName" class="formInput" style="width: 100%" type="text" data-bind="value: selected() ? selected().TenantName : '', css: { formInputDisabled: _vars.RoleID != adminRoleID }" disabled="disabled"/></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/DESCR</td>
                        <td>
                            <input id="txtTenantDescr" class="formInput" style="width: 100%" type="text" data-bind="value: selected() ? selected().TenantDescr : '', css: { formInputDisabled: _vars.RoleID != adminRoleID }" disabled="disabled" /></td>
                    </tr>

                     <tr>
                         <td class="formLabel">§§TBL/REGIONS<br />
                             
                         </td>
                         <td>
                             <ul data-bind="foreach: Region" style="background-color: #333333; padding: 10px;">
                                <li>
                                    <input type="checkbox" class="formCheckbox" style="vertical-align: -3px;" value="" data-bind="checkedValue: RegionID, checked: regionChecked($data), enable: false"/><span class="formInput" style="padding-left:2px" data-bind="text: RegionName, style: { color: regionChecked($data) ? 'white' : '#666666' }"></span>
                                </li>
                            </ul>
                         </td>
                     </tr>
                   
                    <tr data-bind="visible: _vars.RoleID == adminRoleID">
                        <td colspan="2" style="text-align: center;">
                            <input type="button" class="formButton" id="btnConfirm" value="§§BTN/CREATE" onclick="btnOnConfirm();" />
                            &nbsp;
                            <input type="button" class="formButtonDisabled" id="btnDelete" value="§§BTN/DEL" onclick="btnOnDelete();" />
                        </td>
                    </tr>
                </table>

                <br />
                <br />
                <input type="button" data-bind="visible: _vars.RoleID == adminRoleID" class="formButton" id="btnNew" value="Nuovo" style="width: 10vw; visibility: hidden" onclick="btnOnNew();" />
            </td>
        </tr>
      
    </table>

    <script id="paging-control" type="text/html"></script>
    <% #if DEBUG %>
    <script type="text/javascript" src="js/pages/configTenant.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
    <script type="text/javascript" src="dist/pages/configTenant.min.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #endif %>

</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentInfo" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="ContentAlarms" runat="server">
    <uc1:NavMenu runat="server" ID="NavMenu" />

    <script type="text/javascript">
        $(document).ready(function () {
            initAnagConfigMenu();
        });

    </script>
</asp:Content>

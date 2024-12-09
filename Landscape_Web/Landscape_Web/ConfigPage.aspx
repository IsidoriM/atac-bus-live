<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="ConfigPage.aspx.cs" Inherits="Landscape.Web.ConfigPage" %>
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

    <table id="tblPaging" border="0" style="top:0; position:relative; width:100%; height:100%; display:none;" data-bind="visible: true">

        <tr style="text-align:center">
            <td class="LabelBig" colspan="2" style="text-align:center;">§§TBL/TITLE</td>
        </tr>
        <tr style="text-align:center">
            <td style="vertical-align:top;height:32vw;">
                 <div id="divEmpty" class="formLabel" style="visibility:collapse; position:absolute;">&nbsp;§§MSG/EMPTY</div>
                 <table id="tblData" class="dataTable" style="width:98%; min-width:20vw; margin: 0 auto;vertical-align:top;">
                    <thead>
                        <tr>
                            <th>§§TBL/ID</th>
                            <th onclick="onSearch()">§§TBL/NAME</th>
                        </tr>
                    </thead>
                    <tbody data-bind="foreach: page">          
                        <tr style="line-height:2vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">
                            <td style="width:3vw" data-bind="text: PageID"></td>
                            <td data-bind="text: PageName"></td>
                        </tr>
                    </tbody>
                </table>
            </td>
            <td style="vertical-align: top; display: inline-block;">
                <table border="0" class="formTable">
                    <tr style="height:21vw">
                        <td style="vertical-align:top;">
                            <table border="0" class="formTable" style="width: 30vw"> 
                                <tr>
                                    <td class="formLabel" style="width:10vw">§§TBL/NAME</td>
                                    <td><input id="txtPageName"  class="formInput" style="width:18vw" type="text" data-bind="value: selected() ? selected().PageName : ''" /></td>
                                </tr>
                                <tr>
                                    <td class="formLabel" style="width:10vw">§§TBL/DESCR</td>
                                    <td><input id="txtPageDescr"  class="formInput" style="width:18vw" type="text" data-bind="value: selected() ? selected().PageDescr : ''" /></td>
                                </tr>
                                <tr>
                                    <td class="formLabel">§§TBL/OBJECT</td>
                                    <td>
                                        <select id="ddlPageObject" class="formInput" data-bind="options: PageObjects, optionsText: 'PageObjectName', optionsValue: 'PageObjectID', value: PageObjectType, optionsCaption: selCaption" />
                                    </td>
                                </tr>
                                <tr>
                                    <td class="formLabel">
                                        <div data-bind="if: PageObjectType() == 1">
                                           §§TBL/DEV_TYPE
                                        </div>
                                        <div data-bind="if: PageObjectType() == 2">
                                           §§TBL/MODEL_TYPE
                                        </div>
                                        <div data-bind="if: PageObjectType() == 3">
                                            §§TBL/DEVICE
                                        </div>
                                        <div data-bind="if: PageObjectType() == 4">
                                            §§TBL/LOCATIONS
                                        </div>
                                        <div data-bind="if: PageObjectType() == null">
                                            §§TBL/TYPE
                                        </div>
                                    </td>
                                    <td>
                                        <div data-bind="if: PageObjectType() == 1">
                                            <select id="ddlPageDeviceTypeID" class="formInput" data-bind="options: DeviceType, optionsText: 'DeviceTypeName', optionsValue: 'DeviceTypeID', value: selectedPageDeviceTypeID, optionsCaption: selCaption"></select>
                                        </div>
                                        <div data-bind="if: PageObjectType() == 2">
                                            <select id="ddlPageDeviceModelID" class="formInput" data-bind="options: DeviceModel, optionsText: 'DeviceModelName', optionsValue: 'DeviceModelID', value: selectedPageDeviceModelID, optionsCaption: selCaption"></select>
                                        </div>
                                        <div data-bind="if: PageObjectType() == 3">
                                            <select id="ddlPageDeviceID" class="formInput" data-bind="options: Device, optionsText: 'DeviceName', optionsValue: 'DeviceID', value: selectedPageDeviceID, optionsCaption: selCaption"></select>
                                        </div>
                                        <div data-bind="if: PageObjectType() == 4">
                                            <select multiple="multiple" id="ddlPageLocationID" size="6" class="formInput" style="width:100%" data-bind="options: Location, optionsText: 'LocationName', optionsValue: 'LocationID', selectedOptions: selLocations"></select>
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2" style="text-align:center;">
                                        <input type="button" class="formButton" id="btnConfirm" value="§§BTN/CREATE" onclick="btnOnConfirm();"/>
                                        &nbsp;
                                        <input type="button" class="formButtonDisabled" id="btnDelete" value="§§BTN/DEL" onclick="btnOnDelete();"/>
                                        &nbsp;
                                        <input type="button" class="formButtonDisabled" id="btnNew" value="§§BTN/NEW" onclick="btnOnNew();"/>
                                         &nbsp;
                                        <input type="button" class="formButtonDisabled" id="btnEdit" value="§§BTN/CONFIG" onclick="btnOnEdit();"/>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr> 
                </table>
            </td>
        </tr>
        <tr style="vertical-align:bottom; text-align:center">
            <td id="tdPaging">
                <!--ko paging-control: { pageIndex: pageIndex, itemCount: itemCount, perPage: perPage }--><!--/ko-->
            </td>
        </tr>
    </table>
     
    <script id="paging-control" type="text/html"></script>
  
     <% #if DEBUG %>
        <script type="text/javascript" src="js/pages/configPage.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
        <script type="text/javascript" src="dist/pages/configPage.min.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #endif %>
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

<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="AccessControlLog.aspx.cs" Inherits="Landscape.Web.AccessControlLog" %>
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

  <div style="margin:25px;">
    <div id="divAlarms" style="height:100%">
        <div id='loading' style="width:100%; height:100%" data-bind="visible: paging.isLoading()">
            <div class="spinner" style="top:40%; left:48%;transform:translate(-52%,-60%); position:absolute" >
                <div class="bounce1"></div>
                <div class="bounce2"></div>
                <div class="bounce3"></div>
            </div>
        </div>
        <div style="width:100%; height:100%" data-bind="visible: !paging.isLoading()">
            <table id="TblAlarmsLog" class="dataTable" style="width:100%;" data-bind="visible: true">
                <thead style="text-transform: uppercase">
                    <tr>
                        <th>
                            §§TBL/DATE
                        </th>
                        <th>
                            §§TBL/EVENT
                        </th>
                        <th>
                            §§TBL/LOCATION
                        </th>
                        <th>
                           §§TBL/DEVICE
                        </th>
                        <th>
                            §§TBL/USER
                        </th>
                        <th>
                            §§TBL/KEY
                        </th>
                    </tr>
                </thead>
                  <tbody data-bind="foreach: page">
                    <tr>
                        <td class="tdAlarmTable" style="width:10vw;font-size:0.8vw;user-select:none"  data-bind="text: fullDate(AcsAccessDate)"></td>
                        <td data-bind="html: AcsAccessNotes ? (AcsEventName + ' <span style=\'color:lightgray\'>(' + AcsAccessNotes + ')</span>' ) : AcsEventName, style: { color: eventColor(AcsEventID) }" style="font-size:0.8vw"></td>
                        <td class="tdAlarmTable" style="font-size:0.8vw" data-bind="text: LocationName"></td>
                        <td data-bind="text: DeviceName" style="font-size:0.8vw"></td>
                        <td data-bind="text: AcsUser" style="font-size:0.8vw"></td>
                        <td data-bind="text: AcsBadgeSN ? (AcsBadgeTypeName + '&nbsp;#' + AcsBadgeSN + '&nbsp(' + AcsBadgeCode + ')') : AcsBadgeCode, style: { color: eventColor(AcsEventID, ColorText) } " style="font-size:0.8vw;"></td>
                    </tr>
                </tbody>
            </table>
            
            <div style="position: relative; left: 50%;">
                <table style="transform:translate(-50%,0)">
                    <tr style="vertical-align:bottom; text-align:center;">
                        <td id="tdPaging" data-bind="visible: page().length">
                            <!--ko paging-control: { pageIndex: pageIndex, itemCount: itemCount, perPage: perPage }--><!--/ko-->
                        </td>
                    </tr>
                </table>
            </div>
        </div>
    </div>
 </div>
    <script id="paging-control" type="text/html"></script>

     <% #if DEBUG %>
        <script type="text/javascript" src="js/pages/accessControlLog.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
        <script type="text/javascript" src="dist/pages/accessControlLog.min.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #endif %>
    
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentInfo" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="ContentAlarms" runat="server">
     <table style="height:100%; width:100%; display:none;">
        <tr>
            <td id="alarmTitle" class='menuTitle'></td>
        </tr>
        <tr>
            <td>
                <div id="divLocationAlarms" style="height:100%;overflow:hidden;" ></div>
            </td>
        </tr>
    </table>

    <table border="0" id="tblMenu" style="width:100%;height:100%;border-collapse:collapse" data-bind="visible: true">
        <tr>
            <td class='menuTitle'>§§FILTER/TITLE</td>
        </tr>
        <tr>
            <td>
                <div id="divAlarmsForm" style="vertical-align:top; height:100%; width:100%;">
                    <table border="0" style="border-collapse:separate; border-spacing:0.2vw; margin-top:1vw; width:100%">
                        <tr>
                            <td class="formLabel">§§FILTER/DATE_START<br/>
                                <input type="text" id="txtDtStart" class="formInput" style="width:6.5vw"/>
                                <input type="button" id="btnDtStart" class="formButtonDate" value=">>"/>
                            </td>
                        </tr>
                        <tr>
                            <td class="formLabel">§§FILTER/DATE_END<br/>
                                <input type="text" id="txtDtEnd" class="formInput" style="width:6.5vw"/>
                                <input type="button" id="btnDtEnd" class="formButtonDate" value=">>"/>
                            </td>
                        </tr>
                        <tr>
                            <td data-bind="visible:_vars.Tenants.length > 1" class="formLabel">§§FILTER/TENANT<br />
                                <ul data-bind="foreach: Tenants" style="max-height:12vh; overflow-y:auto">
                                    <li>
                                        <input type="checkbox" class="formCheckbox" style="vertical-align: -3px;" value="" data-bind="checkedValue: TenantID, checked: selectedTenants"/><span class="formInput" style="padding-left:2px" data-bind="text: TenantName"></span>
                                    </li>
                                </ul>
                            </td>
                        </tr>
                        <tr>
                            <td class="formLabel" data-bind="visible: sites().length > 1">Sito<br/>
                                <div>
                                    <select id="ddlSiteID" style="width:100%" class="formInput" data-bind="options: filteredSites, optionsText: 'SiteName', optionsValue: 'SiteID', optionsCaption: selCaptionAll, value: selectedSiteID"></select>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td class="formLabel">§§FILTER/LOCATION<br/>
                                <div data-bind="if: filteredLocations().length > 0">
                                    <select id="ddlLocationID" style="width:100%"  class="formInput" data-bind="options: filteredLocations, optionsText: 'LocationName', optionsValue: 'LocationID', optionsCaption: selCaptionAll, value: selectedLocationID"></select>
                                </div>
                                <div data-bind="if: filteredLocations().length < 1">
                                    <strong>§§FILTER/EMPTY</strong>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td class="formLabel" id="tdArea" style="display:none">§§FILTER/AREA<br/>
                                <div data-bind="if: filteredAreas().length > 0">
                                    <select id="ddAreaID" style="width:100%"  class="formInput" data-bind="options: filteredAreas, optionsText: 'AcsAreaName', optionsValue: 'AcsAreaID', optionsCaption: selCaptionAll, value: selectedAreaID"></select>
                                </div>
                                <div data-bind="if: filteredAreas().length < 1">
                                    <strong>§§FILTER/EMPTY</strong>
                                </div>
                            </td>
                        </tr>
                         <tr>
                            <td class="formLabel" data-bind="visible: events().length > 0">§§FILTER/EVENT<br/>
                                <div>
                                    <select id="ddlAcsEventID" style="width:100%" class="formInput" data-bind="options: events, optionsText: 'AcsEventName', optionsValue: 'AcsEventID', optionsCaption: selCaptionAll, value: selectedAcsEventID"></select>
                                </div>
                            </td>
                        </tr>
                         <tr>
                            <td class="formLabel">§§FILTER/GROUP<br/>
                                <div data-bind="if: groups().length > 0">
                                    <input type="text" id="txtAcsGateGroupID" style="width:100%" class="formInput" data-bind="jqAuto: { autoFocus: false }, jqAutoSource: groups, jqAutoValue: selectedAcsGateGroupID, jqAutoSourceLabel: 'displayName', jqAutoSourceInputValue: 'AcsGateGroupName', jqAutoSourceValue: 'AcsGateGroupID'" />
                                </div>
                                <div data-bind="if: groups().length < 1">
                                    <strong>§§FILTER/EMPTY</strong>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td class="formLabel">§§FILTER/DEVICE<br/>
                                <div data-bind="if: filteredDevices().length > 0">
                                    <input type="text" id="txtDeviceID" style="width:100%" class="formInput" data-bind="jqAuto: { autoFocus: false }, jqAutoSource: filteredDevices, jqAutoValue: selectedDeviceID, jqAutoSourceLabel: 'displayName', jqAutoSourceInputValue: 'DeviceName', jqAutoSourceValue: 'DeviceID'" />
                                </div>
                                <div data-bind="if: filteredDevices().length < 1">
                                    <strong>§§FILTER/EMPTY</strong>
                                </div>
                            </td>
                        </tr>
                         <tr>
                            <td class="formLabel">§§FILTER/CATEGORY<br/>
                                <div data-bind="if: categories().length > 0">
                                    <input type="text" id="txtAcsCategoryID" style="width:100%" class="formInput" data-bind="jqAuto: { autoFocus: false }, jqAutoSource: categories, jqAutoValue: selectedAcsCategoryID, jqAutoSourceLabel: 'displayName', jqAutoSourceInputValue: 'AcsCategoryName', jqAutoSourceValue: 'AcsCategoryID'" />
                                </div>
                                <div data-bind="if: categories().length < 1">
                                    <strong>§§FILTER/EMPTY</strong>
                                </div>
                            </td>
                        </tr>
                         <tr>
                            <td class="formLabel">§§FILTER/USER<br/>
                                <div data-bind="if: users().length > 0">
                                    <input type="text" id="txtAcsUserID" style="width:100%" class="formInput" data-bind="jqAuto: { autoFocus: false }, jqAutoSource: users, jqAutoValue: selectedUserID, jqAutoSourceLabel: 'displayName', jqAutoSourceInputValue: 'AcsUserFullName', jqAutoSourceValue: 'AcsUserID'" />
                                </div>
                                <div data-bind="if: users().length < 1">
                                    <strong>§§FILTER/EMPTY</strong>
                                </div>
                            </td>
                        </tr>
                         <tr>
                            <td class="formLabel">§§FILTER/KEY<br/>
                                <div data-bind="if: badges().length > 0">
                                    <input type="text" id="txtAcsBadgeID" style="width:100%" class="formInput" data-bind="jqAuto: { autoFocus: false }, jqAutoSource: badges, jqAutoValue: selectedAcsBadgeID, jqAutoSourceLabel: 'displayName', jqAutoSourceInputValue: 'AcsBadgeSN', jqAutoSourceValue: 'AcsBadgeID'" />
                                </div>
                                <div data-bind="if: badges().length < 1">
                                    <strong>§§FILTER/EMPTY</strong>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td class="formLabel">
                                <input type="checkbox" class="formCheckbox" style="vertical-align: -3px;" value="" data-bind="checked: attribs"/><span class="formInput" style="padding-left:3px">§§FILTER/ATTRIBS </span>
                            </td>
                        </tr>
                        <tr style="height:6vh">
                            <td class="formLabel" style="text-align:center">
                                <span data-bind="html: alarmCountText"></span>
                            </td>
                        </tr>
                        <tr>
                            <td class="formLabel" style="text-align:center;height:3vw">
                                <img src="img/fileType/pdf.png" title="§§FILTER/EXPORT_PDF" onclick="pdfExport();" style="width:2vw"/>
                                <img src="img/fileType/csv.png" title="§§FILTER/EXPORT_CSV" onclick="csvExport();" style="width:2vw"/>
                                <img src="img/fileType/xls.png" title="§§FILTER/EXPORT_XLS" onclick="xlsExport();" style="width:2vw"/>
                                &nbsp;&nbsp;&nbsp;
                                <img src="img/refresh.png" title="§§FILTER/UPDATE" onclick="getAlarms();" style="width:2vw"/>
                            </td>
                        </tr>
                    </table>
                </div>
            </td>
        </tr>
    </table>
</asp:Content>

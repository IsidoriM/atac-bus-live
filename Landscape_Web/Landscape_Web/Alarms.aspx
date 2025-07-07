<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="Alarms.aspx.cs" Inherits="Landscape.Web.Alarms" %>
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
        <div id='loading' style="width:100%; height:100%" data-bind="visible: alarm.isLoading() ">
            <div class="spinner" style="top:40%; left:48%;transform:translate(-52%,-60%); position:absolute" >
                <div class="bounce1"></div>
                <div class="bounce2"></div>
                <div class="bounce3"></div>
            </div>
        </div>
        <div class="fixed-table-container zupa" style="width:100%; height:100%" data-bind="visible: !alarm.isLoading()">
          <div class="header-background"></div>
          <div class="fixed-table-container-inner" style="width:100%; height:600px;">
            <table class="fixedHeaderTable" style="width:100%;" data-bind="visible: true">
              <thead style="text-transform: uppercase">
                <tr>
                    <th>
                        <div class="th-center"><div class="th-inner"><span>§§TBL/DATE</span></div></div>
                    </th>
                    <th>
                        <div class="th-center"><div class="th-inner"><span>&nbsp;</span></div></div>
                    </th>
                    <th>
                        <div class="th-center"><div class="th-inner"><span>§§TBL/DEVICE</span></div></div>
                    </th>
                    <th>
                        <div class="th-center"><div class="th-inner"><span>§§TBL/ALARM</span></div></div>
                    </th>
                    <th>
                        <div class="th-center"><div class="th-inner"><span>§§TBL/STATE</span></div></div>
                    </th>
                    <th>
                        <div class="th-center"><div class="th-inner"><span>§§TBL/TYPE</span></div></div>
                    </th>
                    <th>
                        <div class="th-center"><div class="th-inner"><span>§§TBL/SITE</span></div></div>
                    </th>
                    <th>
                        <div class="th-center"><div class="th-inner"><span>§§TBL/LOCATION</span></div></div>
                    </th>
                </tr>
              </thead>
              <tbody data-bind="foreach: $root.alarm.alarms">
                <tr class="trAlarmTable" data-bind="event: { click: $root.alarm.onAlarmClick }, attr: { oncontextmenu: 'return false', id: 'trAlarm' + $index() }, contextMenu: _vars.RoleID == adminRoleID || _vars.RoleID == operatorRoleID ? $root.menu($index()) : undefined, style: { color: IsArea() ? 'black' : TextColor, backgroundColor: IsArea() ? 'red' : TextBgColor }">
                    <td class="tdAlarmTable" style="font-size:0.8vw; width:1vw; user-select: none"  data-bind="attr: { id: 'tdAlarmDate' + $index() }, style: { backgroundColor: colorLum((IsArea() ? '#FF0000' : TextBgColor()), -0.2) }, text: fullDate(StatusUpdate())"></td>
                    <td class="tdAlarmTableIcon" style="width:3vw;" data-bind="style: { backgroundImage: deviceImage(IconId()) }">
                        <img src="img/procedureAlarm.png" data-bind="visible: StatusProcedureID() /*&& StatusDeviceParentID() == DeviceID()*/" style="float:right; margin-right:0.2vw; margin-top:0vw; height:1vw; opacity:0.5" />
                    </td>
                    <td class="tdAlarmTable" style="font-size:0.8vw" data-bind="text: DeviceName"></td>
                    <td class="tdAlarmTable" style="font-size:0.8vw" data-bind="text: MultiAttribName() + ':&nbsp' + StatusDescr()"></td>
                    <td class="tdAlarmTable" style="font-size:0.8vw" data-bind="text: AlarmStateName"></td>
                    <td class="tdAlarmTable" style="font-size:0.8vw" data-bind="text: DeviceTypeName"></td>
                    <td class="tdAlarmTable" style="font-size:0.8vw" data-bind="text: SiteName"></td>
                    <td class="tdAlarmTable" style="font-size:0.8vw" data-bind="text: LocationName"></td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>
    </div>

    <div id="divNewTicket" style="display:none;left:35%;top:7%; z-index:99999" class="WindowDark">
        <div class="LabelWindowTitle" style="height:2vh;width:100%;text-align:right">
            <img src="img/close.png" style="width:1vw;" onclick="hideTicketWindow();" />
        </div>
        <div id="divNewTicketForm" style="margin-top:-1.3vw"></div>
    </div>

    <% #if DEBUG %>
        <script type="text/javascript" src="js/pages/alarms.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
        <script type="text/javascript" src="dist/pages/alarms.min.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #endif %>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentInfo" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="ContentAlarms" runat="server">
 <table border="0" id="tblMenu" style="width:100%;height:100%;border-collapse:collapse" data-bind="visible: true">
        <tr>
            <td class='menuTitle'>§§FILTER/TITLE</td>
        </tr>
        <tr>
            <td>
                <div id="divAlarmsForm" style="vertical-align:top; height:100%; width:100%; visibility: hidden">
                    <table border="0" style="border-collapse:separate; border-spacing:0.5vw; margin-top:1vw; width:100%">
                        <%--<tr>
                            <td class="formLabel" data-bind="visible:_vars.Tenants.length > 1">§§FILTER/TENANT<br />
                                <select multiple="multiple" id="ddlTenantID" size="4" class="formInput" style="width:100%" data-bind="options: Tenants, optionsText: 'TenantName', optionsValue: 'TenantID', selectedOptions: selectedTenants"></select>
                            </td>
                        </tr>--%>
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
                            <td class="formLabel" data-bind="visible: sites().length > 1">§§FILTER/SITE<br/>
                                <div style="width:100%">
                                    <select id="ddlSiteID" style="width:100%" class="formInput" data-bind="options: filteredSites, optionsText: 'SiteName', optionsValue: 'SiteID', optionsCaption: selCaptionAll, value: selectedSiteID"></select>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td class="formLabel">§§FILTER/LOCATION<br/>
                                <div style="width:100%" data-bind="if: filteredLocations().length > 0">
                                    <select id="ddlLocationID" style="width:100%" class="formInput" data-bind="options: filteredLocations, optionsText: 'LocationName', optionsValue: 'LocationID', optionsCaption: selCaptionAll, value: selectedLocationID"></select>
                                </div>
                                <div style="width:100%" data-bind="if: filteredLocations().length < 1">
                                    <strong>§§FILTER/EMPTY</strong>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td class="formLabel">§§FILTER/DEV_TYPE<br/>
                                <div data-bind="if: deviceTypes().length > 0">
                                    <select id="ddlDeviceTypeID" style="width:100%" class="formInput" data-bind="options: deviceTypes, optionsText: 'DeviceTypeName', optionsValue: 'DeviceTypeID', optionsCaption: selCaptionAll, value: selectedDeviceType"></select>
                                </div>
                                <div data-bind="if: deviceTypes().length < 1">
                                    <strong>§§FILTER/EMPTY</strong>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td class="formLabel">§§FILTER/DEV_MODEL<br/>
                                <div data-bind="if: filteredModels().length > 0">
                                    <select id="ddlDeviceModelID" style="width:100%" class="formInput" data-bind="options: filteredModels, optionsText: 'DeviceModelName', optionsValue: 'DeviceModelID', optionsCaption: selCaptionAll, value: selectedDeviceModelID"></select>
                                </div>
                                <div data-bind="if: filteredModels().length < 1">
                                    <strong>§§FILTER/EMPTY</strong>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td class="formLabel">§§FILTER/DEVICE<br/>
                                <div data-bind="if: filteredDevices().length > 0">
                                    <%--<select id="ddlDeviceID" style="width:100%" class="formInput" data-bind="options: filteredDevices, optionsText: 'DeviceName', optionsValue: 'DeviceID', optionsCaption: selCaptionAll, value: selectedDeviceID"></select>--%>
                                    <input type="text" id="txtDeviceID" style="width:100%" class="formInput" data-bind="jqAuto: { autoFocus: false }, jqAutoSource: filteredDevices, jqAutoValue: selectedDeviceID, jqAutoSourceLabel: 'displayName', jqAutoSourceInputValue: 'DeviceName', jqAutoSourceValue: 'DeviceID'" />
                                </div>
                                <div data-bind="if: filteredDevices().length < 1">
                                    <strong>§§FILTER/EMPTY</strong>
                                </div>
                            </td>
                        </tr>
                        <tr style="display:none;">
                            <td class="formLabel">§§FILTER/ATTRIB<br/>
                                <div data-bind="if: filteredAttribs().length > 0">
                                    <select id="ddlAttribID" style="width:100%" class="formInput" data-bind="options: filteredAttribs, optionsText: 'AttribName', optionsValue: 'AttribID', optionsCaption: selCaptionAll, value: selectedAttribID"></select>
                                </div>
                                <div data-bind="if: filteredAttribs().length < 1">
                                    <strong>§§FILTER/EMPTY</strong>
                                </div>
                            </td>
                        </tr>
                        <tr style="display:none;">
                            <td class="formLabel">§§FILTER/PRIORITY<br/>
                                <select id="ddlStatePriorityID" style="width:100%" class="formInput" data-bind="options: priority, optionsText: 'StatePriorityName', optionsValue: 'StatePriorityID', optionsCaption: selCaptionAll, value: selectedPriorityID"></select>
                            </td>
                        </tr>
                        <tr style="display:none;">
                            <td class="formLabel">§§FILTER/ALARM<br/>
                                <div data-bind="if: filteredStates().length > 0">
                                    <select id="ddlMultiAttribStateID" style="width:100%" class="formInput" data-bind="options: filteredStates, optionsText: function (i) { return i.MultiAttribName() + ':&nbsp;' + i.MultiAttribStateName() }, optionsValue: 'MultiAttribStateID', optionsCaption: selCaptionAll, value: selectedState"></select>
                                </div>
                                <div data-bind="if: filteredStates().length < 1">
                                    <strong>§§FILTER/EMPTY</strong>
                                </div>
                            </td>
                        </tr>
                        <tr style="height:6vh">
                            <td class="formLabel" style="text-align:center">
                                <span data-bind="html: alarmCount"></span>
                            </td>
                        </tr>
                        <tr>
                            <td class="formLabel" style="text-align:center;">
                                <img src="img/fileType/pdf.png" title="§§FILTER/EXPORT_PDF" onclick="pdfExport();" style="width:2vw"/>
                                <img src="img/fileType/csv.png" title="§§FILTER/EXPORT_CSV" onclick="csvExport();" style="width:2vw"/>
                                <img src="img/fileType/xls.png" title="§§FILTER/EXPORT_XLS" onclick="xlsExport();" style="width:2vw"/>
                            </td>
                        </tr>
                    </table>
                </div>
            </td>
        </tr>
    </table>
</asp:Content>

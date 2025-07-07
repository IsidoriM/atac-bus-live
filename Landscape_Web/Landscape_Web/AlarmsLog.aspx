<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="AlarmsLog.aspx.cs" Inherits="Landscape.Web.AlarmsLog" %>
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
        <div class="fixed-table-container zupa" style="width:100%; height:100%" data-bind="visible: !paging.isLoading()">
            <div class="header-background"> </div>
            <div class="fixed-table-container-inner" style="width:100%; height:100%;">
            <table id="TblAlarmsLog" class="fixedHeaderTable" style="width:100%;" data-bind="visible: true">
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
                        <div class="th-center"><div class="th-inner"><span>§§TBL/USER</span></div></div>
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
                    <th id="thClassification" style="min-width:4vw; display:none">
                        <div class="th-center"><div class="th-inner"><span>§§TBL/CLASS</span></div></div>
                    </th>
                    <th id="thExernalFeedback" style="min-width:4vw; display:none">
                        <div class="th-center"><div class="th-inner"><span>§§TBL/FEEDBACK_EXERNAL</span></div></div>
                    </th>
                    <th id="thUserFeedbackDate" style="min-width:4vw; display:none">
                        <div class="th-center"><div class="th-inner"><span>§§TBL/FEEDBACK_USER_DATE</span></div></div>
                    </th>
                    <th id="thUserFeedbackName" style="min-width:4vw; display:none">
                        <div class="th-center"><div class="th-inner"><span>§§TBL/FEEDBACK_USER</span></div></div>
                    </th>
                </tr>
                </thead>
                <tbody data-bind="foreach: page">
                <tr class="trAlarmTable" data-bind="event: { click: onAlarmClick }, attr: { oncontextmenu: 'return false' }, style: { color: StatePriorityColorText }, contextMenu: $root.menu($index())">
                    <td class="tdAlarmTable" style="width:1vw;font-size:0.8vw;user-select:none"  data-bind="text: fullDate(StatusHistoryDate)"></td>
                    <td class="tdAlarmTableIcon" style="width:4vw;font-size:0.8vw"><image style="height: 1vw;" data-bind="attr:{src:deviceImageHtml(IconId)}"></image><span class="dot" data-bind="style: {backgroundColor: StatePriorityColorBg }"></span></td>
                    <td data-bind="text: DeviceName" style="font-size:0.8vw"></td>
                    <td data-bind="text: UserName" style="font-size:0.8vw"></td>
                    <td class="tdAlarmTable" style="font-size:0.8vw" data-bind="text: MultiAttribName + ':&nbsp' + MultiAttribStateName + (StatusHistoryValueVarchar ? '&nbsp;(' + StatusHistoryValueVarchar + ')' : '')"></td>
                    <td class="tdAlarmTable" style="font-size:0.8vw" data-bind="text: AlarmStateName"></td>
                    <td class="tdAlarmTable" style="font-size:0.8vw" data-bind="text: DeviceTypeName"></td>
                    <td class="tdAlarmTable" style="font-size:0.8vw" data-bind="text: SiteName"></td>
                    <td class="tdAlarmTable" style="font-size:0.8vw" data-bind="text: LocationName"></td>
                    <td class="tdAlarmTable"  id="tdClassification" style="font-size:0.8vw; display:none" data-bind="text: MultiAttribStateClassDescr"></td>
                    <td class="tdAlarmTable" id="tdExernalFeedback" style="font-size:0.8vw; display:none" data-bind="text: StatusHistoryFeedbackDate"></td>
                    <td class="tdAlarmTable"  id="tdUserFeedbackDate" style="font-size:0.8vw; display:none" data-bind="text: fullDate(StatusHistoryUserFeedbackDate)"></td>
                    <td class="tdAlarmTable" id="tdUserFeedback" style="font-size:0.8vw; display:none" data-bind="text: StatusHistoryUserFeedbackName"></td>
                </tr>
                </tbody>
            </table>
            
            </div>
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
        <script type="text/javascript" src="js/pages/alarmsLog.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
        <script type="text/javascript" src="dist/pages/alarmsLog.min.js?v=<%=Application["Version"].ToString()%>"></script>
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
                                    <%--<button data-bind="jqAutoCombo: 'txtDeviceID'" onclick="return false;">...</button>--%>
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
                        <tr style="display:none;">
                            <td class="formLabel">§§FILTER/STATE_MIN<br/>
                                <select id="ddlAlarmStateID" style="width:100%" class="formInput" data-bind="options: alarmStates, optionsText: 'AlarmStateName', optionsValue: 'AlarmStateID', optionsCaption: selCaptionAll, value: selectedAlarmState"></select>
                            </td>
                        </tr>
                        <tr style="display:none;">
                            <td class="formLabel" id="tdClassForm" style="display:none" >§§FILTER/CLASS<br/>
                                <div>
                                    <select id="ddlMultiAttribStateClassID" style="width:100%" class="formInput" data-bind="options: filteredMultiAttribStateClass, optionsText: 'MultiAttribStateClassDescr', optionsValue: 'MultiAttribStateClassID', optionsCaption: selCaptionAll, value: selectedMultiAttribStateClassID"></select>
                                </div>
                            </td>
                        </tr>
                        <tr style="height:4vh">
                            <td class="formLabel" style="text-align:center">
                                <span data-bind="html: alarmCountText"></span>
                            </td>
                        </tr>
                        <tr>
                            <td class="formLabel" style="text-align:center;height:3vw">
                                <img src="img/fileType/pdf.png" title="§§FILTER/EXPORT_PDF" onclick="pdfCheckLimit();" style="width:2vw"/>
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

<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="Stats.aspx.cs" Inherits="Landscape.Web.Stats" %>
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
    <div id="divStats" style="height:100%">
        <div id='loading' style="width:100%; height:100%" data-bind="visible: isLoading()">
            <div class="spinner" style="top:40%; left:48%;transform:translate(-52%,-60%); position:absolute" >
                <div class="bounce1"></div>
                <div class="bounce2"></div>
                <div class="bounce3"></div>
            </div>
        </div>
        <table style="height:100%; width:100%; vertical-align:top" border="0" data-bind="visible: !isLoading()">
            <tr>
                <td style="vertical-align:top" >
                    <table id="tblData" class="dataTable" border="0" data-bind="visible: viewMode() == 1 && selectedGroupModeID() && selectedTimeModeID()">
                      <thead style="text-transform: uppercase">
                        <tr>
                            <th>
                                <div>
                                    <div>
                                        <div data-bind="if: selectedTimeModeID() == 1"><span data-bind="text: '§§TBL/DAY'"></span></div>
                                        <div data-bind="if: selectedTimeModeID() == 2"><span data-bind="text: '§§TBL/MONTH'"></span></div>
                                        <div data-bind="if: selectedTimeModeID() == 3"><span data-bind="text: '§§TBL/YEAR'"></span></div>
                                    </div>
                                </div>
                            </th>
                            <th data-bind="visible: selectedGroupModeID() != 1">
                                <div>
                                    <div>
                                        <div data-bind="if: selectedGroupModeID() == 2"><span data-bind="text: '§§TBL/DEVICE'"></span></div>
                                        <div data-bind="if: selectedGroupModeID() == 3"><span data-bind="text: '§§TBL/TYPE'"></span></div>
                                        <div data-bind="if: selectedGroupModeID() == 4"><span data-bind="text: '§§TBL/MODEL'"></span></div>
                                        <div data-bind="if: selectedGroupModeID() == 5"><span data-bind="text: '§§TBL/LOCATION'"></span></div>
                                        <div data-bind="if: selectedGroupModeID() == 6"><span data-bind="text: '§§TBL/SITE'"></span></div>
                                    </div>
                                </div>
                            </th>
                            <th>
                                <div><div><span>§§FILTER/ALARM</span></div></div>
                            </th>
                            <th>
                                <div><div><span data-bind="html: countMode() == 1 ? '§§TBL/EVENT_COUNT' : '§§TBL/DURATION'"></span></div></div>
                            </th>
                        </tr>
                      </thead>
                      <tbody data-bind="foreach: page">
                        <tr data-bind="attr: { oncontextmenu: 'return false' }">
                            <td class="tdAlarmTable" style="width:8vw">
                                <div data-bind="if: selectedTimeModeID() == 1"><span data-bind="text: dateDay(Day)"></span></div>
                                <div data-bind="if: selectedTimeModeID() == 2"><span data-bind="text: monthList[Month - 1] + ' ' + Year"></span></div>
                                <div data-bind="if: selectedTimeModeID() == 3"><span data-bind="text: Year"></span></div>
                            </td>
                            <td class="tdAlarmTable" style="width:8vw" data-bind="visible: selectedGroupModeID() != 1">
                                <div data-bind="if: selectedGroupModeID() == 2"><span data-bind="text: DeviceName"></span></div>
                                <div data-bind="if: selectedGroupModeID() == 3"><span data-bind="text: DeviceTypeName"></span></div>
                                <div data-bind="if: selectedGroupModeID() == 4"><span data-bind="text: DeviceModelName"></span></div>
                                <div data-bind="if: selectedGroupModeID() == 5"><span data-bind="text: LocationName"></span></div>
                                <div data-bind="if: selectedGroupModeID() == 6"><span data-bind="text: SiteName"></span></div>
                            </td>
                            <td class="tdAlarmTable" style="width:20vw" data-bind="text: AlarmDescr"></td>
                            <td class="tdAlarmTable" style="width:8vw" data-bind="text: Count"></td>
                        </tr>
                      </tbody>
                    </table>
                </td>
            </tr>
            <tr>
                <td>
                    <%--<canvas id="myChart" width="400" height="100"></canvas>--%>
                    <img id="imgChart" src="#" data-bind="attr: { src: viewMode() == 2 ? chartImgSrc : chartPieImgSrc, width: viewMode() != 1 ? '100%' : '0%' }" />
                </td>
            </tr>
            <tr style="vertical-align:bottom; text-align:center;">
                <td id="tdPaging" data-bind="visible: viewMode() == 1 && page().length">
                    <!--ko paging-control: { pageIndex: pageIndex, itemCount: itemCount, perPage: perPage }--><!--/ko-->
                </td>
            </tr>
        </table>
    </div>
    </div>

    <script id="paging-control" type="text/html"></script>

     <% #if DEBUG %>
        <script type="text/javascript" src="js/pages/stats.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
        <script type="text/javascript" src="dist/pages/stats.min.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #endif %>
    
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
                <div id="divStatsForm" style="vertical-align:top; height:100%; width:100%; visibility: hidden">
                    <table border="0" style="border-collapse:separate; border-spacing:0.3vw; width:100%;">
                        <tr>
                            <td class="formLabel">§§FILTER/DATE_START<br/>
                                <input type="text" id="txtDtStart"  class="formInput" style="width:6.5vw"/>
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
                            <td class="formLabel">§§FILTER/GROUP<br/>
                                <select id="ddlGroupMode" class="formInput" style="width:100%" data-bind="options: groupMode, optionsText: 'text', optionsValue: 'id', optionsCaption: selCaption, value: selectedGroupModeID"></select>
                            </td>
                        </tr>
                        <tr>
                            <td class="formLabel">§§FILTER/TIME<br/>
                                <select id="ddlTimeMode" class="formInput" style="width:100%" data-bind="options: timeMode, optionsText: 'text', optionsValue: 'id', optionsCaption: selCaption, value: selectedTimeModeID"></select>
                            </td>
                        </tr>
                        <tr>
                            <td class="formLabel" data-bind="visible: sites().length > 1">§§FILTER/SITE<br/>
                                <div>
                                    <select id="ddlSiteID" class="formInput" style="width:100%" data-bind="options: sites, optionsText: 'SiteName', optionsValue: 'SiteID', optionsCaption: selCaptionAll, value: selectedSiteID"></select>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td class="formLabel">§§FILTER/LOCATION<br/>
                                <div data-bind="if: filteredLocations().length > 0">
                                    <select id="ddlLocationID" class="formInput" style="width:100%" data-bind="options: filteredLocations, optionsText: 'LocationName', optionsValue: 'LocationID', optionsCaption: selCaptionAll, value: selectedLocationID"></select>
                                </div>
                                <div data-bind="if: filteredLocations().length < 1">
                                    <strong>§§FILTER/EMPTY</strong>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td class="formLabel">§§FILTER/DEV_TYPE<br/>
                                <div data-bind="if: deviceTypes().length > 0">
                                    <select id="ddlDeviceTypeID" class="formInput" style="width:100%" data-bind="options: deviceTypes, optionsText: 'DeviceTypeName', optionsValue: 'DeviceTypeID', optionsCaption: selCaptionAll, value: selectedDeviceType"></select>
                                </div>
                                <div data-bind="if: deviceTypes().length < 1">
                                    <strong>§§FILTER/EMPTY</strong>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td class="formLabel">§§FILTER/DEV_MODEL<br/>
                                <div data-bind="if: filteredModels().length > 0">
                                    <select id="ddlDeviceModelID" class="formInput" style="width:100%" data-bind="options: filteredModels, optionsText: 'DeviceModelName', optionsValue: 'DeviceModelID', optionsCaption: selCaptionAll, value: selectedDeviceModelID"></select>
                                </div>
                                <div data-bind="if: filteredModels().length < 1">
                                    <strong>§§FILTER/EMPTY</strong>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td class="formLabel">§§FILTER/DEVICE<br/>
                                <div data-bind="if: filteredDevices().length > 0">
                                    <%--<select id="ddlDeviceID" class="formInput" style="width:100%" data-bind="options: filteredDevices, optionsText: 'DeviceName', optionsValue: 'DeviceID', optionsCaption: selCaptionAll, value: selectedDeviceID"></select>--%>
                                    <input type="text" id="txtDeviceID" style="width:100%" class="formInput" data-bind="jqAuto: { autoFocus: false }, jqAutoSource: filteredDevices, jqAutoValue: selectedDeviceID, jqAutoSourceLabel: 'displayName', jqAutoSourceInputValue: 'DeviceName', jqAutoSourceValue: 'DeviceID'" />
                                </div>
                                <div data-bind="if: filteredDevices().length < 1">
                                    <strong>§§FILTER/EMPTY</strong>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td class="formLabel">§§FILTER/ATTRIB<br/>
                                <div data-bind="if: filteredAttribs().length > 0">
                                    <select id="ddlAttribID" class="formInput" style="width:100%" data-bind="options: filteredAttribs, optionsText: 'AttribName', optionsValue: 'AttribID', optionsCaption: selCaptionAll, value: selectedAttribID"></select>
                                </div>
                                <div data-bind="if: filteredAttribs().length < 1">
                                    <strong>§§FILTER/EMPTY</strong>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td class="formLabel">§§FILTER/ALARM<br/>
                                <div data-bind="if: filteredStates().length > 0">
                                    <select id="ddlMultiAttribStateID" style="width:100%" class="formInput" data-bind="options: filteredStates, optionsText: 'MultiAttribStateName', optionsValue: 'MultiAttribStateID', optionsCaption: selCaptionAll, value: selectedState"></select>
                                </div>
                                <div data-bind="if: filteredStates().length < 1">
                                    <strong>§§FILTER/EMPTY</strong>
                                </div>
                            </td>
                        </tr>
                        <tr style="height:10px">
                        </tr>
                        <tr>
                            <td class="formLabel">
                                §§CONFIG/COMP_MODE
                            </td>
                        </tr>
                        <tr>
                            <td class="formLabel">
                                <input name="optCountMode" type="radio"  data-bind="checked: countMode, checkedValue: 2" onclick="    countModeChanged();"/>                     
                                §§CONFIG/DURATION
                            </td>
                        </tr>
                        <tr>
                            <td class="formLabel">
                                <input name="optCountMode" type="radio" data-bind="checked: countMode, checkedValue: 1" onclick="    countModeChanged();"/>                        
                                §§CONFIG/EVENT_COUNT
                            </td>
                        </tr>                  
                         <tr>
                            <td class="formLabel">
                                §§CONFIG/DISPLAY_AS
                            </td>
                        </tr>
                        <tr>
                            <td class="formLabel">
                                <input name="optViewMode" type="radio" data-bind="checked: viewMode, checkedValue: 1"/>
                                §§CONFIG/RESULT_TEXT
                            </td>
                        </tr>
                        <tr>
                            <td class="formLabel">
                                <input name="optViewMode" type="radio"  data-bind="checked: viewMode, checkedValue: 2"/>
                                §§CONFIG/RESULT_GRAPH
                            </td>
                        </tr>
                        <tr>                        
                             <td class="formLabel">
                                <input name="optViewMode" type="radio"  data-bind="checked: viewMode, checkedValue: 3"/>
                                §§CONFIG/RESULT_DISTRIB
                            </td>
                        </tr>
                        <tr style="height:6vh">
                            <td class="formLabel" style="text-align:center">
                                <span id="spnItemsCount"></span>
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

     <%--<table id="tblViewMode" border="0" style="width:100%;border-collapse:collapse;">
        <tr>
            <td class='menuTitle' colspan="2">§§CONFIG/TITLE</td>
        </tr>
        <tr>
            <td style="height:1vw">
            </td>
        </tr>
        <tr>
            <td class="formLabel" colspan="2">
                §§CONFIG/COMP_MODE
            </td>
        </tr>
        <tr>
            <td>
                <input name="optCountMode" type="radio"  data-bind="checked: countMode, checkedValue: 2" onclick="countModeChanged();"/>
            </td>
            <td class="formLabel">
                §§CONFIG/DURATION
            </td>
        </tr>
        <tr>
            <td style="width:1.5vw">
                <input name="optCountMode" type="radio" data-bind="checked: countMode, checkedValue: 1" onclick="countModeChanged();"/>
            </td>
            <td class="formLabel">
                §§CONFIG/EVENT_COUNT
            </td>
        </tr>
        <tr>
            <td style="height:1vw">
            </td>
        </tr>
         <tr>
            <td class="formLabel" colspan="2">
                §§CONFIG/DISPLAY_AS
            </td>
        </tr>
        <tr>
            <td style="width:1.5vw">
                <input name="optViewMode" type="radio" data-bind="checked: viewMode, checkedValue: 1"/>
            </td>
            <td class="formLabel">
                §§CONFIG/RESULT_TEXT
            </td>
        </tr>
        <tr>
            <td>
                <input name="optViewMode" type="radio"  data-bind="checked: viewMode, checkedValue: 2"/>
            </td>
            <td class="formLabel">
                §§CONFIG/RESULT_GRAPH
            </td>
        </tr>
        <tr>
            <td>
                <input name="optViewMode" type="radio"  data-bind="checked: viewMode, checkedValue: 3"/>
            </td>
             <td class="formLabel">
                §§CONFIG/RESULT_DISTRIB
            </td>
        </tr>
    </table>--%>
</asp:Content>

<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="UserLog.aspx.cs" Inherits="Landscape.Web.UserLogPage" %>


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
    <div id="divUser" style="height:100%">
        <div id='loading' style="width:100%; height:100%" data-bind="visible: isLoading()">
            <div class="spinner" style="top:40%; left:48%;transform:translate(-52%,-60%); position:absolute" >
                <div class="bounce1"></div>
                <div class="bounce2"></div>
                <div class="bounce3"></div>
            </div>
        </div>
        <table id="tblUser" border="0" style="top:0; position:relative; width:100%; height:100%; display:none;" data-bind="visible: !isLoading()">
            <tr style="text-align:center; height:30vw">
                <td style="vertical-align:top;height:32vw;">
                     <div id="divEmpty" class="formLabel" style="visibility:collapse; position:absolute;">&nbsp;Nessun elemento presente</div>
                     <table id="tblData" class="dataTable" style="width:100%; margin: 0 auto;vertical-align:top;">
                        <thead style="text-transform: uppercase">
                            <tr>
                                <th>§§TBL/DATE</th>
                                <th>§§TBL/USER</th>
                                <th>§§TBL/SITE</th>
                                <th>§§TBL/LOCATION</th>
                                <th>§§TBL/DEVICE</th>
                                <th>§§TBL/EVENT</th>
                            </tr>
                        </thead>
                        <tbody data-bind="foreach: page">          
                            <tr class="trAlarmTable" style="line-height:1.5vw;border:0" data-bind="attr: { oncontextmenu: 'return false' }, contextMenu: _vars.RoleID == adminRoleID || _vars.RoleID == operatorRoleID ? $root.menu($index()) : undefined">
                                <td style="width:10vw;font-size:0.95vw" data-bind="text: fullDate(UserLogDate)"></td>
                                <td style="font-size:0.95vw" data-bind="text: UserName"></td>
                                <td style="font-size:0.95vw" data-bind="text: SiteName"></td>
                                <td style="font-size:0.95vw" data-bind="text: LocationName"></td>
                                <td style="font-size:0.95vw" data-bind="text: DeviceName"></td>
                                <td style="font-size:0.95vw" data-bind="text: UserLogName"></td>
                            </tr>
                        </tbody>
                    </table>
                </td>
            </tr>
            <tr style="vertical-align:bottom; text-align:center;">
                <td id="tdPaging" data-bind="visible: page().length">
                    <!--ko paging-control: { pageIndex: pageIndex, itemCount: itemCount, perPage: perPage }--><!--/ko-->
                </td>
            </tr>
        </table>
    </div>
    </div>

    <script id="paging-control" type="text/html"></script>
  

      <% #if DEBUG %>
        <script type="text/javascript" src="js/pages/userLog.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
        <script type="text/javascript" src="dist/pages/userLog.min.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #endif %>

    
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentInfo" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="ContentAlarms" runat="server">
    <table style="height:100%; width:100%; display:none;">
        <tr>
            <td id="alarmTitle" class='menuTitle'>ALLARMI SITO</td>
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
                <div id="divUserLogForm" style="vertical-align:top; height:100%; visibility:hidden">
                    <table border="0" style="border-collapse:separate; border-spacing:0.5vw; margin-top:1vw; width:100%">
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
                            <td class="formLabel">§§FILTER/EVENT<br/>
                                <select id="ddlModeID" style="width:100%" class="formInput" data-bind="options: modes, optionsText: 'ModeName', optionsValue: 'ModeID', optionsCaption: selCaptionAll, value: selectedModeID"></select>
                            </td>
                        </tr>
                        <tr>
                            <td class="formLabel">§§FILTER/USER<br/>
                                <select id="ddlUserID" style="width:100%" class="formInput" data-bind="options: users, optionsText: 'UserName', optionsValue: 'UserID', optionsCaption: selCaptionAll, value: selectedUserID"></select>
                            </td>
                        </tr>
                        <tr>
                            <td class="formLabel" data-bind="visible: sites().length > 1">§§FILTER/SITE<br/>
                                <div>
                                    <select id="ddlSiteID" style="width:100%" class="formInput" data-bind="options: sites, optionsText: 'SiteName', optionsValue: 'SiteID', optionsCaption: selCaptionAll, value: selectedSiteID"></select>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td class="formLabel">§§FILTER/LOCATION<br/>
                                <div data-bind="if: filteredLocations().length > 0">
                                    <select id="ddlLocationID" style="width:100%" class="formInput" data-bind="options: filteredLocations, optionsText: 'LocationName', optionsValue: 'LocationID', optionsCaption: selCaptionAll, value: selectedLocationID"></select>
                                </div>
                                <div data-bind="if: filteredLocations().length < 1">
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
                        <tr>
                            <td class="formLabel">§§FILTER/ATTRIB<br/>
                                <div data-bind="if: filteredAttribs().length > 0">
                                    <select id="ddlAttribID" style="width:100%" class="formInput" data-bind="options: filteredAttribs, optionsText: 'AttribName', optionsValue: 'AttribID', optionsCaption: selCaptionAll, value: selectedAttribID"></select>
                                </div>
                                <div data-bind="if: filteredAttribs().length < 1">
                                    <strong>§§FILTER/EMPTY</strong>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td class="formLabel">§§FILTER/TICKET_ID<br/>
                                <input type="text" id="txtTicketID" style="width:100%" class="formInput" style="width:9vw" data-bind="textInput: selectedTicketID"/>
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
</asp:Content>

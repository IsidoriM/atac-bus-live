<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="True" CodeBehind="ConfigNoticeState.aspx.cs" Inherits="Landscape.Web.ConfigNoticeState" %>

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

    <style type="text/css">
        .pagination {
            margin: 0px !important;
        }
    </style>
    <div>
        
        <table id="tblPaging" border="0" style="top: 0; position: relative; width: 100%; height: 100%; display: none;" data-bind="visible: true">

            <tr style="text-align: center; height: 8%" id="trLevelTitle">
                <td class="LabelBig" style="text-align: center;">§§TBL/TITLE<br />
                </td>
            </tr>

            <tr>
                <td>&nbsp;</td>
            </tr>

            <tr>
                <td class="formLabel">
                    <div data-bind="visible: !devicePageMode()" >
                         &nbsp;Tenant:&nbsp;<b> <!-- ko text: currentTenantName() --><!-- /ko --></b>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                         Sito:&nbsp;&nbsp;
                        <select id="ddlSiteID" class="formInput" data-bind="options: sites, optionsText: 'SiteName', optionsValue: 'SiteID', value: selSiteID, optionsCaption: selCaptionAll"></select>
                        &nbsp;&nbsp;&nbsp;&nbsp;
                        Ubicazione:&nbsp;&nbsp;
                        <select id="ddlLocationID" class="formInput" data-bind="options: filteredLocations, optionsText: 'LocationName', optionsValue: 'LocationID', value: selLocationID, optionsCaption: selCaptionAll"></select>
                    </div>

                    <div style="position:absolute; right:1%; top:2%" data-bind="visible: !devicePageMode()">
                        <img id="imgLevelInfo" src="img/info.png" style="width:1.5vw;vertical-align:middle;position:relative; opacity:0.7" />
                    </div>
                </td>
            </tr>

            <tr>
                <td>&nbsp;</td>
            </tr>

            <tr style="text-align: center; vertical-align: top">
                <td>
                    <table style="margin: 0 auto; width: 100%">
                        <tr>
                            <td>
                                <div id="divEmpty" class="formLabel" style="visibility: collapse; position: absolute;">&nbsp;§§MSG/EMPTY</div>
                                <table id="tblData" class="dataTable" style="margin: 0 auto; vertical-align: top;">
                                    <thead>
                                        <tr>
                                            <th>§§TBL/LOCATION</th>
                                            <th style="width: 18%" onclick="onSearch()">§§TBL/DEV&nbsp;
                                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                                <img id="searchText_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchText');" src="img/closeRed.png"/>
                                            </th>
                                            <th style="width: 18%" onclick="onSearchAttrib()">§§TBL/ATTR&nbsp;
                                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                                <img id="searchTextAttrib_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTextAttrib');" src="img/closeRed.png"/>
                                            </th>
                                            <th>§§TBL/STATE</th>
                                            <th>§§TBL/NOTIFY</th>
                                            <th style="width: 15%">§§TBL/DELAY</th>
                                            <th ></th>
                                        </tr>
                                    </thead>
                                    <tbody data-bind="foreach: page">
                                        <tr style="line-height: 2vw; font-size: 10vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">
                                            <!-- ko if: $root.paging.selected() != $data -->
                                            <td data-bind="text: $data.SiteName + '\\' + $data.LocationName"></td>
                                            <td data-bind="text: $data.DeviceName"></td>
                                            <td data-bind="text: $data.MultiAttribName"></td>
                                            <td data-bind="text: $data.MultiAttribStateName"></td>
                                            <td data-bind="text: $data.NotifyLevelName"></td>   
                                            <td data-bind="text: $data.NotifyLevelSetDelay ? $data.NotifyLevelSetDelay + ' secondi' : 'nessuno'"></td>
                                            <!-- /ko -->
                                            <!-- ko if: $root.paging.selected() == $data -->
                                            <td>
                                                *
                                            </td>
                                            <td>
                                                <select id="ddlDevice" class="formInput" style="width:100%; text-align-last: left" data-bind="options: filteredDevices, optionsText: 'DeviceName', optionsValue: 'DeviceID', value: selDeviceID, optionsCaption: selCaption"></select>
                                            </td>
                                            <td>
                                                <select id="ddlMultiAttrib" class="formInput" style="text-align-last: left" data-bind="visible: multiAttribVisible, options: filteredAttribs, optionsText: 'MultiAttribName', optionsValue: 'MultiAttribID', value: selMultiAttribID, optionsCaption: selCaption"></select>
                                            </td>
                                            <td>
                                                <select id="ddlMultiAttribState" class="formInput" style="text-align-last: left" data-bind="visible: selMultiAttribID, options: filteredMultiAttribStates, optionsText: 'MultiAttribStateName', optionsValue: 'MultiAttribStateID', value: selMultiAttribStateID, optionsCaption: selCaption"></select>
                                            </td>
                                            <td>
                                                <select id="ddlLevelNumber" class="formInput" style="text-align-last: left" data-bind="visible: selMultiAttribStateID, options: filteredLevels, optionsText: 'NotifyLevelName', optionsValue: 'NotifyLevelID', value: selNotifyLevelNumber, optionsCaption: selCaption"></select>
                                            </td>
                                            <td>
                                                <div data-bind="visible: selNotifyLevelNumber() && selMultiAttribStateID()">
                                                    <img src="img/BtnMinus.png" style="width:1.5vw" data-bind="event: { click: onDelayMinus }"/>
                                                    <input id="txtNotifyLevelSetDelay" class="formInput" style="width:4vw; height:1.4vw; text-align:center" type="text" data-bind="value: $data.NotifyLevelSetDelay" />
                                                    <img src="img/BtnPlus.png" style="width:1.5vw" data-bind="event: { click: onDelayPlus }" />
                                                </div>
                                            </td>
                                            <!-- /ko -->
                                            <td style="text-align: right">
                                                <img src="img/confirm.png" data-bind="visible: $root.paging.selected() === $data, event: { click: onConfirm }" style="margin-right: 0.5vw" title="§§BTN/CONFIRM" class="imgConfirmAction" />
                                                <img src="img/delete.png" data-bind="visible: $root.paging.selected() === $data, event: { click: onDel }"  title="§§BTN/DEL" class="imgDeleteAction" />
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <span data-bind="visible: !$root.paging.addMode()" style="cursor: default; font-size: 1.5vw; float: right; color:white" title="§§BTN/ADD" onclick="addNotify();">+&nbsp</span>
                            </td>
                        </tr>

                    </table>
                </td>
            </tr>

            <tr style="vertical-align: top; text-align: center; height: 10vh">
                <td id="tdPaging" style="">
                    <!--ko paging-control: { pageIndex: pageIndex, itemCount: itemCount, perPage: perPage }-->
                    <!--/ko-->
                </td>
            </tr>

        </table>
    </div>
    <%--<div class="col-md-3">

        <div id="levelContentRight">

            <div style="height: 36vh; overflow-y: auto; overflow-x: hidden">
                <table id="tblLevelInfo" border="0" style="color: white;">
                    <thead style="font-size: 0.8vw">
                        <tr>
                            <th style="font-weight: normal; width: 25%">§§TBL_INFO/LEVEL</th>
                        </tr>
                    </thead>
                    <tr>
                        <td style="height: 1vh"></td>
                    </tr>
                    <tbody data-bind="foreach: notifyLevelInfo" style="font-size: 0.6vw;">
                        <tr>
                            <td>
                                <span data-bind="text: NotifyLevelName" style="text-transform: uppercase"></span><br />
                                <span data-bind="html: Actions ? Actions : '§§TBL_INFO/EMPTY'" style="color: white; opacity: 0.5"></span>
                            </td>
                        </tr>
                        <tr>
                            <td style="height: 1vh"></td>
                        </tr>
                    </tbody>
                </table>
            </div>
        </div>
    </div>--%>
    <script id="paging-control" type="text/html"></script>

    <% #if DEBUG %>
    <script type="text/javascript" src="js/pages/configNoticeState.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
    <script type="text/javascript" src="dist/pages/configNoticeState.min.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #endif %>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentInfo" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="ContentAlarms" runat="server">
    <uc1:NavMenu runat="server" ID="NavMenu" />

    <script type="text/javascript">
        $(document).ready(function () {

            if (!getParam("d"))
                initNotifyMenu();
            else {
                $('#levelContentRight').hide();
                $('#trLevelTitle').hide();
                $('#trMainContentInfo').hide();
                $('#tdMainLeft').hide();

                $('.dataTable td').css("font-size", "1.5vw");
                $('.dataTable tr').css("line-height", "2.3vw");
                $('.formInput').css("font-size", "1.5vw");
                $('.formInput').css("height", "2.3vw");
                $('th').css("font-size", "1.5vw");
            }
        });
    </script>


</asp:Content>

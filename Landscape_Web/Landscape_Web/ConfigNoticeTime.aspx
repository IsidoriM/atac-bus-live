<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="ConfigNoticeTime.aspx.cs" Inherits="Landscape.Web.ConfigNoticeTime" %>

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

    <table id="tblPaging" border="0" style="top: 0; position: relative; width: 100%; height: 100%; display: none;" data-bind="visible: true">

        <tr style="text-align: center">
            <td class="LabelBig" colspan="2" style="text-align: center;">§§TBL/TITLE</td>
        </tr>

        <tr style="text-align: center">
            <td style="vertical-align: top; height: 32vw;">
                <div id="divEmpty" class="formLabel" style="visibility: collapse; position: absolute;">&nbsp;§§MSG/EMPTY</div>
                <table id="tblData" class="dataTable" style="width: 98%; min-width: 20vw; margin: 0 auto; vertical-align: top;">
                    <thead>
                        <tr>
                            <th onclick="onSearchNotifyTimeID()">§§TBL/ID&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchTextNotifyTimeID_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTextNotifyTimeID');" src="img/closeRed.png"/>
                            </th>
                            <th onclick="onSearchNotifyTimeName()">§§TBL/NAME&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchTextNotifyTimeName_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTextNotifyTimeName');" src="img/closeRed.png"/>
                            </th>
                        </tr>
                    </thead>
                    <tbody data-bind="foreach: page">
                        <tr style="line-height: 2vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">
                            <td <%--style="width: 4vw"--%> data-bind="text: NotifyTimeID"></td>
                            <td data-bind="text: NotifyTimeName"></td>
                        </tr>
                    </tbody>
                </table>
                <table class="dataTable" style="width: 98%; min-width: 20vw; margin: 0 auto; vertical-align: top;">
                    <thead>
                        <tr>
                            <th>
                                <div id="divTotale" style="visibility: collapse">&nbsp;§§MSG/TOTAL_GRID&nbsp;:&nbsp; <div id="numRecTotale" style="display:inline; margin-bottom: 5px"></div> </div>
                            </th>
                        </tr>
                    </thead>
                </table>
            </td>
            <td style="vertical-align: top; display: inline-block;">
                <table border="0" class="formTable">
                    <tr>
                        <td class="formLabel">§§TBL/NAME</td>
                        <td>
                            <input id="txtNotifyTimeName" class="formInput" style="width: 100%" type="text" data-bind="value: selected() ? selected().NotifyTimeName : ''" /></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/START</td>
                        <td>
                            <input id="dtNotifyTimeHourStart" class="formInput" style="width: 100%" type="text" data-bind="value: selected() ? selected().NotifyTimeHourStart : ''" /></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/END</td>
                        <td>
                            <input id="dtNotifyTimeHourEnd" class="formInput" style="width: 100%" type="text" data-bind="value: selected() ? selected().NotifyTimeHourEnd : ''" /></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§WEEK/DAY_1</td>
                        <td style="text-align: left">
                            <input id="chkNotifyTimeWeekDay1" class="formCheckbox" type="checkbox" data-bind="checked: selected() ? selected().NotifyTimeWeekDay1 : false" /></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§WEEK/DAY_2</td>
                        <td style="text-align: left">
                            <input id="chkNotifyTimeWeekDay2" class="formCheckbox" type="checkbox" data-bind="checked: selected() ? selected().NotifyTimeWeekDay2 : false" /></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§WEEK/DAY_3</td>
                        <td style="text-align: left">
                            <input id="chkNotifyTimeWeekDay3" class="formCheckbox" type="checkbox" data-bind="checked: selected() ? selected().NotifyTimeWeekDay3 : false" /></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§WEEK/DAY_4</td>
                        <td style="text-align: left">
                            <input id="chkNotifyTimeWeekDay4" class="formCheckbox" type="checkbox" data-bind="checked: selected() ? selected().NotifyTimeWeekDay4 : false" /></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§WEEK/DAY_5</td>
                        <td style="text-align: left">
                            <input id="chkNotifyTimeWeekDay5" class="formCheckbox" type="checkbox" data-bind="checked: selected() ? selected().NotifyTimeWeekDay5 : false" /></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§WEEK/DAY_6</td>
                        <td style="text-align: left">
                            <input id="chkNotifyTimeWeekDay6" class="formCheckbox" type="checkbox" data-bind="checked: selected() ? selected().NotifyTimeWeekDay6 : false" /></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§WEEK/DAY_0</td>
                        <td style="text-align: left">
                            <input id="chkNotifyTimeWeekDay7" class="formCheckbox" type="checkbox" data-bind="checked: selected() ? selected().NotifyTimeWeekDay7 : false" /></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§WEEK/HOLIDAY</td>
                        <td style="text-align: left">
                            <input id="chkNotifyTimeHoliday" class="formCheckbox" type="checkbox" data-bind="checked: selected() ? selected().NotifyTimeHoliday : false" /></td>
                    </tr>
                    <tr>
                        <td colspan="2" style="text-align: center;">
                            <input type="button" class="formButton" id="btnConfirm" value="§§BTN/CREATE" onclick="btnOnConfirm();" />
                            &nbsp;
                            <input type="button" class="formButtonDisabled" id="btnDelete" value="§§BTN/DEL" onclick="btnOnDelete();" />
                        </td>
                    </tr>
                </table>
                <br />
                <br />
                <input type="button" class="formButton" id="btnNew" value="§§BTN/NEW" style="width: 10vw; visibility: hidden" onclick="btnOnNew();" />
            </td>
        </tr>
        <tr style="vertical-align: bottom; text-align: center">
            <td id="tdPaging">
                <!--ko paging-control: { pageIndex: pageIndex, itemCount: itemCount, perPage: perPage }-->
                <!--/ko-->
            </td>
        </tr>
    </table>

    <script id="paging-control" type="text/html"></script>
    <% #if DEBUG %>
    <script type="text/javascript" src="js/pages/configNoticeTime.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
    <script type="text/javascript" src="dist/pages/configNoticeTime.min.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #endif %>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentInfo" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="ContentAlarms" runat="server">
    <uc1:NavMenu runat="server" ID="NavMenu" />

    <script type="text/javascript">
        $(document).ready(function () {
            initNotifyMenu();
        });
    </script>
</asp:Content>


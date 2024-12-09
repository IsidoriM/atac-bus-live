<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="ConfigStatePriorityColor.aspx.cs" Inherits="Landscape.Web.ConfigStatePriorityColor" %>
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
                            <th onclick="onSearch()">§§TBL/PRIORITY&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchText_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchText');" src="img/closeRed.png"/>
                            </th>
                            <th>§§TBL/ALARM_STATE</th>
                        </tr>
                    </thead>
                    <tbody data-bind="foreach: page">          
                        <tr style="line-height:2vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">
                            <td style="width:4vw" data-bind="text: StatePriorityColorID"></td>
                            <td  data-bind="text: StatePriorityName"></td>
                            <td  data-bind="text: AlarmStateName"></td>
                        </tr>
                    </tbody>
                </table>
            </td>
            <td style="vertical-align: top; display: inline-block;">
                <table border="0" class="formTable">
                    <tr>
                        <td class="formLabel">§§TBL/TYPE</td>
                         <td><select id="ddlType" class="formInput" data-bind="options: Types, optionsText: 'TypeName', optionsValue: 'TypeID', value: selected() ? (selected().StatePriorityColorIsArea == 1 ? 2 : 1) : 0, optionsCaption: selCaption"></select></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/CONDITION</td>
                         <td><select id="ddlStatePriorityColorAreaAlarm" class="formInputDisabled" data-bind="options: AreaAlarm, optionsText: 'AreaAlarmName', optionsValue: 'AreaAlarmID', optionsCaption: selCaptionOptional"></select></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/PRIORITY</td>
                         <td><select id="ddlStatePriorityColorStatePriorityID" class="formInput" data-bind="options: StatePriority, optionsText: 'StatePriorityName', optionsValue: 'StatePriorityID', value: selected() ? selected().StatePriorityColorStatePriorityID : 0, optionsCaption: selCaptionOptional, css: { formInputDisabled: selected() && selected().StatePriorityColorIsArea == 1 }"></select></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/ALARM_STATE</td>
                         <td><select id="ddlStatePriorityColorAlarmStateID" class="formInput" data-bind="options: AlarmState, optionsText: 'AlarmStateName', optionsValue: 'AlarmStateID', value: selected() ? selected().StatePriorityColorAlarmStateID : 0, optionsCaption: selCaptionOptional"></select></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/TXT_COLOR</td>
                         <td><input id="txtStatePriorityColorText" class="colorInput" style="width:40%" type="text" data-bind="value: selected() ? selected().StatePriorityColorText : ''"/></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/BG_COLOR</td>
                         <td><input id="txtStatePriorityColorBg" class="colorInput" style="width:40%" type="text" data-bind="value: selected() ? selected().StatePriorityColorBg : ''"/></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/MARKER_COLOR</td>
                         <td><input id="txtStatePriorityColorMarker" class="colorInput" style="width:40%" type="text" data-bind="value: selected() ? selected().StatePriorityColorMarker : ''"/></td>
                    </tr>
                    <tr>
                        <td colspan="2" style="text-align:center;">
                            <input type="button" class="formButton" id="btnConfirm" value="§§BTN/CREATE" onclick="btnOnConfirm();"/>
                            &nbsp;
                            <input type="button" class="formButtonDisabled" id="btnDelete" value="§§BTN/DEL" onclick="btnOnDelete();"/>
                        </td>
                    </tr>
                </table>
                <br/><br/>
                <input type="button" class="formButton" id="btnNew" value="§§BTN/NEW" style="width:10vw; visibility:hidden" onclick="btnOnNew();"/>
            </td>
        </tr>
        <tr style="vertical-align:bottom; text-align:center">
            <td id="tdPaging">
                <!--ko paging-control: { pageIndex: pageIndex, itemCount: itemCount, perPage: perPage }--><!--/ko-->
            </td>
        </tr>
    </table>

    <script id="paging-control" type="text/html"></script>
  
    <script id="jsbin-javascript">
        
        var items;
        var pageSize = 14;
        var imgOk = false;
        var searchText = null;

        //RDD search
        var searchFilterDeafult = {
            "searchText": null
        };
        function searchFilterDeafultReset(elem, param) {
            eval(param + "=" + searchFilterDeafult[param]);
            $(elem).css("display", "none");
            pagingPageNumber = 0;
            getNextPage();
        }

        var buildVmEval;

        document.getElementById("paging-control").innerHTML = pagingControlStr;

        $(".colorInput").spectrum({
            showInput: true,
            preferredFormat: "hex"
        });

        function validateForm(){
            document.getElementById("paging-control")
        }

        function itemUpd(result) {
            ret = result;

            if (ret > 0) {
                $.alert(msgDataUpdated, { type: 'success' });
                setNewItemMode();
            }
            else if (ret == -2)
                bootbox.alert("§§MSG/EXISTS", function (result) { setDefaultFocus(); });
            else
                $.alert(msgDataUpdateError);

            pagingPageNumber--;
            getNextPage();
        }

        function selectedID(){
            var item = pagingViewModel.selected();
            if (item == null) return null;
            return typeof item.StatePriorityColorID == "function" ? item.StatePriorityColorID() : item.StatePriorityColorID;
        }

        function setDefaultFocus(){
            setTimeout(function () { $("#ddlType")[0].focus() }, 100);
        }

        function setNewItemMode(){
            pagingViewModel.select(-1, null);

            $("#ddlType")[0].selectedIndex = 0;
            $("#ddlStatePriorityColorAreaAlarm")[0].selectedIndex = 0;
            $("#ddlStatePriorityColorStatePriorityID")[0].selectedIndex = 0;
            $("#ddlStatePriorityColorAlarmStateID")[0].selectedIndex = 0;
            $("#txtStatePriorityColorText")[0].value = "";
            $("#txtStatePriorityColorBg")[0].value = "";
            $("#txtStatePriorityColorMarker")[0].value = "";

            $("#btnNew")[0].style.visibility = "hidden";
            $("#btnConfirm")[0].value = "§§BTN/CREATE";
            $("#btnDelete")[0].className = "formButtonDisabled";
            setDefaultFocus();
        }

        function onSelectionChanged(){
            if (selectedID() != null) {
                if ($("#ddlType")[0].value != 2)
                    $("#ddlStatePriorityColorAreaAlarm")[0].selectedIndex = 0;
                else {
                    $("#ddlStatePriorityColorStatePriorityID")[0].selectedIndex = 0;
                    $("#ddlStatePriorityColorAreaAlarm")[0].value = items[pagingViewModel.selectedIndex()].StatePriorityColorAreaAlarm | 0;
                }

                $("#btnNew")[0].style.visibility = "visible";
                $("#btnConfirm")[0].value = "§§BTN/SAVE";
                $("#btnDelete")[0].className = "formButton";
                enableAreaAlarmToggle();

                $("#txtStatePriorityColorText").spectrum("set", items[pagingViewModel.selectedIndex()].StatePriorityColorText);
                $("#txtStatePriorityColorBg").spectrum("set", items[pagingViewModel.selectedIndex()].StatePriorityColorBg);
                $("#txtStatePriorityColorMarker").spectrum("set", items[pagingViewModel.selectedIndex()].StatePriorityColorMarker);
            }
        }

        function btnOnNew(){
            setNewItemMode();
        }

        function updateItem(){
            _api("GetIntObj", "StatePriorityColor", "StatePriorityColorUpd",{
                StatePriorityColorID: selectedID(),
                StatePriorityColorIsArea: $("#ddlType")[0].value == 2 ? 1 : 0,
                StatePriorityColorAreaAlarm: $("#ddlStatePriorityColorAreaAlarm")[0].value,
                StatePriorityColorStatePriorityID: $("#ddlStatePriorityColorStatePriorityID")[0].value,
                StatePriorityColorAlarmStateID: $("#ddlStatePriorityColorAlarmStateID")[0].value,
                StatePriorityColorText: $("#txtStatePriorityColorText")[0].value,
                StatePriorityColorBg: $("#txtStatePriorityColorBg")[0].value,
                StatePriorityColorMarker: $("#txtStatePriorityColorMarker")[0].value,
            }, itemUpd);
        }

        function btnOnConfirm(){
            var msg = "", item;

            if ($("#ddlType")[0].selectedIndex == 0) {
                msg = "§§MSG/SELECT_TYPE";
                item = $("#ddlType")[0];
            }
            else if ($("#ddlType")[0].value == 2 && $("#ddlStatePriorityColorAreaAlarm")[0].selectedIndex == 0) {
                msg = "§§MSG/SELECT_CONDITION";
                item = $("#ddlStatePriorityColorAreaAlarm")[0];
            }
            else if ($("#ddlStatePriorityColorStatePriorityID")[0].selectedIndex == 0) {
                msg = "§§MSG/SELECT_PRIORITY";
                item = $("#ddlStatePriorityColorStatePriorityID")[0];
            }
            else if ($("#ddlStatePriorityColorAlarmStateID")[0].selectedIndex == 0) {
                msg = "§§MSG/SELECT_STATE";
                item = $("#ddlStatePriorityColorAlarmStateID")[0];
            }

            if (msg != "")
                bootbox.alert(msg, function (result) { setTimeout(function () { item.focus() }, 100); });
            else
                updateItem();
        }

        function btnOnDelete(){
            bootbox.confirm(msgItemDeleteConfirm, function (result) {

                if (result)
                    _api("GetInt", "StatePriorityColor", "StatePriorityColorDel", selectedID(), itemUpd);
            });
        }

        function enableAreaAlarmToggle() {
            if ($("#ddlType")[0].value == 2)
                $("#ddlStatePriorityColorAreaAlarm")[0].className = "formInput";
            else
                $("#ddlStatePriorityColorAreaAlarm")[0].className = "formInputDisabled";
        }

        $("#ddlType").change(function () {
            enableAreaAlarmToggle();
        });

        function onSearch() {
            bootbox.prompt({
                title: msgItemFind,
                value: searchText,
                callback: function (result) {
                    result != null ? $("#searchText_Reset").css("display", "inline") : $("#searchText_Reset").css("display", "none");
                    searchText = result;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            });
        }

        function getItem(result) {
            if (result.length == 0) 
                    $.alert(msgItemNotFound, { type: 'info' });
            else {
                $("#tblData")[0].style.visibility = "visible";
                $("#tdPaging")[0].style.visibility = "visible";
                $("#divEmpty")[0].style.visibility = "collapse";
            }

            items = result;

            if (typeof result[0] == "undefined")
                updatePaging(0, 0, items, onSelectionChanged, buildVmEval);
            else {
                if (pagingPageNumber > result[0].TotalPages)
                    pagingPageNumber--;

                updatePaging(result[0].TotalCount, result[0].TotalPages, items, onSelectionChanged, buildVmEval);
            }
        }

        function getNextPage(){
            pagingPageNumber++;
            _api("GetList", "StatePriorityColor", "StatePriorityColorGet", "0/" + pagingPageNumber + "/" + pagingPageSize + "/" + searchText, getItem);
        }

        function getPrevPage() {
            pagingPageNumber--;
            _api("GetList", "StatePriorityColor", "StatePriorityColorGet", "0/" + pagingPageNumber + "/" + pagingPageSize + "/" + searchText, getItem);
        }

        $(document).ready(function () {
            $(document).ready(function () {

                buildVmEval =   "self.StatePriority = ko.observableArray([ {StatePriorityID: 1, StatePriorityName: '§§PRIORITY/ID_1'}," +
                                                                            "{StatePriorityID: 2, StatePriorityName: '§§PRIORITY/ID_2'}," +
                                                                            "{StatePriorityID: 3, StatePriorityName: '§§PRIORITY/ID_3'}," +
                                                                            "{StatePriorityID: 4, StatePriorityName: '§§PRIORITY/ID_4'}," +
                                                                            "{StatePriorityID: 5, StatePriorityName: '§§PRIORITY/ID_5'}," +
                                                                            "{StatePriorityID: 6, StatePriorityName: '§§PRIORITY/ID_6'}," +
                                                                            "{StatePriorityID: 7, StatePriorityName: '§§PRIORITY/ID_7'}" +
                                                                            "]);" +

                                "self.AlarmState = ko.observableArray([     {AlarmStateID:  1, AlarmStateName: '§§ALARM_STATE/ID_1'}," +
                                                                            "{AlarmStateID: 2, AlarmStateName: '§§ALARM_STATE/ID_2'}," +
                                                                            "{AlarmStateID: 3, AlarmStateName: '§§ALARM_STATE/ID_3'}," +
                                                                            "{AlarmStateID: 4, AlarmStateName: '§§ALARM_STATE/ID_4'}]);" +

                                "self.Types = ko.observableArray([           {TypeID:  1, TypeName: '§§TYPES/ID_1'}," +
                                                                            "{TypeID:  2, TypeName: '§§TYPES/ID_2'}]);" +

                                "self.AreaAlarm = ko.observableArray([      {AreaAlarmID:  0, AreaAlarmName: '§§AREA/ID_1'}," +
                                                                            "{AreaAlarmID: 1, AreaAlarmName: '§§AREA/ID_2'}]);";
                pagingPageSize = pageSize;
                getNextPage();
                setDefaultFocus();
            });
        });
   
    </script>
    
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

<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="ConfigMultiAttribState.aspx.cs" Inherits="Landscape.Web.ConfigMultiAttribState" %>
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
                            <th onclick="onIDSearch()">§§TBL/ID&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchIDText_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchIDText');" src="img/closeRed.png"/>
                            </th>
                            <th onclick="onSearch()">§§TBL/STATUS&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchText_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchText');" src="img/closeRed.png"/>
                            </th>
                            <th onclick="onSearchAttrib()">§§TBL/MULTIATTR&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchTextAttrib_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTextAttrib');" src="img/closeRed.png"/>
                            </th>
                        </tr>
                    </thead>
                    <tbody data-bind="foreach: page">          
                        <tr style="line-height:2vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">
                            <td style="width:6vw" data-bind="text: MultiAttribStateID"></td>
                            <td  data-bind="text: MultiAttribStateName"></td>
                            <td data-bind="text: MultiAttribName"></td>
                        </tr>
                    </tbody>
                </table>
            </td>
            <td style="vertical-align: top; display: inline-block;">
                <table border="0" class="formTable">
                    <tr>
                        <td class="formLabel">§§TBL/NAME</td>
                        <td><input id="txtMultiAttribStateName"  class="formInput" style="width:100%" type="text" data-bind="value: selected() ? selected().MultiAttribStateName : ''" /></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/DESCR</td>
                        <td><input id="txtMultiAttribStateDescr" class="formInput" style="width:100%" type="text" data-bind="value: selected() ? selected().MultiAttribStateDescr : ''"/></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/MULTIATTR</td>
                         <td><select id="ddlMultiAttribID" class="formInput" data-bind="options: MultiAttrib, optionsText: 'MultiAttribName', optionsValue: 'MultiAttribID', value: selected() ? selected().MultiAttribStateMultiAttribID : 0, optionsCaption: selCaption"></select></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/PRIORITY</td>
                         <td><select id="ddlPriorityID" class="formInput" data-bind="options: StatePriority, optionsText: 'StatePriorityName', optionsValue: 'StatePriorityID', value: selected() ? selected().MultiAttribStatePriorityID : 0, optionsCaption: selCaption"></select></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/ICON</td>
                         <td><select id="ddlIconID" class="formInput" data-bind="options: Icons, optionsText: 'IconName', optionsValue: 'IconID', value: selected() ? selected().MultiAttribStateIconID : -1, optionsCaption: selCaptionOptional"></select></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/ASSIGN_CHILD</td>
                        <td style="text-align:left"><input id="chkMultiAttribStateToChildren" class="formCheckbox" type="checkbox" data-bind="checked: selected() ? selected().MultiAttribStateToChildren : 0"/></td>
                    </tr>
                     <tr>
                        <td class="formLabel">§§TBL/SHOW_IF_OFFLINE</td>
                        <td style="text-align:left"><input id="chkMultiAttribStateNoHide" class="formCheckbox" type="checkbox" data-bind="checked: selected() ? selected().MultiAttribStateNoHide : 0"/></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/TEXT_COLOR</td>
                         <td><input id="txtMultiAttribStateColorText" class="colorInput" style="width:40%" type="text" data-bind="value: selected() ? selected().MultiAttribStateColorText : ''"/></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/BG_COLOR</td>
                         <td><input id="txtMultiAttribStateColorBg" class="colorInput" style="width:40%" type="text" data-bind="value: selected() ? selected().MultiAttribStateColorBg : ''"/></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/MARKER_COLOR</td>
                         <td><input id="txtMultiAttribStateColorMarker" class="colorInput" style="width:40%" type="text" data-bind="value: selected() ? selected().MultiAttribStateColorMarker : ''"/></td>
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
        var searchText = null;
        var searchIDText = 0;
        var searchTextAttrib = null;

        //RDD search
        var searchFilterDeafult = {
            "searchText": null,
            "searchIDText": 0,
            "searchTextAttrib": null
        };
        function searchFilterDeafultReset(elem, param) {
            eval(param + "=" + searchFilterDeafult[param]);
            $(elem).css("display", "none");
            pagingPageNumber = 0;
            getNextPage();
        }


        var multiAttribs;
        var buildVmEval = "self.StatePriority = ko.observableArray([ {StatePriorityID: 1, StatePriorityName: '§§PRIORITY/MAINT'}," +
                                                                    "{StatePriorityID: 2, StatePriorityName: '§§PRIORITY/ALARM'}," +
                                                                    "{StatePriorityID: 3, StatePriorityName: '§§PRIORITY/OFFLINE'}," +
                                                                    "{StatePriorityID: 4, StatePriorityName: '§§PRIORITY/FAILURE'}," +
                                                                    "{StatePriorityID: 5, StatePriorityName: '§§PRIORITY/IMPORTANT'}," +
                                                                    "{StatePriorityID: 6, StatePriorityName: '§§PRIORITY/ONLINE'}," +
                                                                    "{StatePriorityID: 7, StatePriorityName: '§§PRIORITY/OK'}" +
                                                                    "]);";

        document.getElementById("paging-control").innerHTML = pagingControlStr;

        $(".colorInput").spectrum({
            showInput: true,
            preferredFormat: "hex"
        });

        function validateForm() {
            document.getElementById("paging-control")
        }

        function itemUpd(result) {
            ret = result;

            if (ret > 0) {
                $.alert(msgDataUpdated, { type: 'success' });
                setNewItemMode();
            }
            else
                $.alert(msgDataUpdateError);

            pagingPageNumber--;
            getNextPage();
        }

        function selectedID() {
            var item = pagingViewModel.selected();
            if (item == null) return null;
            return typeof item.MultiAttribStateID == "function" ? item.MultiAttribStateID() : item.MultiAttribStateID;
        }

        function setDefaultFocus() {
            setTimeout(function () { $("#txtMultiAttribStateName")[0].focus() }, 100);
        }

        function setNewItemMode() {
            pagingViewModel.select(-1, null);

            $("#txtMultiAttribStateName")[0].value = "";
            $("#txtMultiAttribStateDescr")[0].value = "";
            $("#ddlMultiAttribID")[0].selectedIndex = 0;
            $("#ddlPriorityID")[0].selectedIndex = 0;
            $("#ddlIconID")[0].selectedIndex = 0;
            $("#ddlMultiAttribID")[0].value = "";
            $("#chkMultiAttribStateToChildren")[0].value = "";
            $("#chkMultiAttribStateNoHide")[0].value = "";
            $("#btnNew")[0].style.visibility = "hidden";
            $("#btnDelete")[0].className = "formButtonDisabled";
            $("#btnConfirm")[0].value = "§§BTN/NEW";
            setDefaultFocus();
        }

        function onSelectionChanged() {
            if (selectedID() != null) {
                $("#btnNew")[0].style.visibility = "visible";
                $("#btnConfirm")[0].value = "Salva";
                $("#btnDelete")[0].className = "formButton";
                $("#ddlIconID")[0].selectedIndex = 0;
                $("#txtMultiAttribStateColorText").spectrum("set", items[pagingViewModel.selectedIndex()].MultiAttribStateColorText);
                $("#txtMultiAttribStateColorBg").spectrum("set", items[pagingViewModel.selectedIndex()].MultiAttribStateColorBg);
                $("#txtMultiAttribStateColorMarker").spectrum("set", items[pagingViewModel.selectedIndex()].MultiAttribStateColorMarker);
            }
        }

        function btnOnNew() {
            setNewItemMode();
        }

        function updateItem() {
            _api("GetIntObj", "MultiAttribState", "MultiAttribStateUpd", {
                MultiAttribStateID: selectedID(),
                MultiAttribStateName: $("#txtMultiAttribStateName")[0].value,
                MultiAttribStateDescr: $("#txtMultiAttribStateDescr")[0].value,
                MultiAttribStateMultiAttribID: $("#ddlMultiAttribID")[0].value,
                MultiAttribStatePriorityID: $("#ddlPriorityID")[0].value,
                MultiAttribStateIconID: $("#ddlIconID")[0].value,
                MultiAttribStateToChildren: $("#chkMultiAttribStateToChildren")[0].checked,
                MultiAttribStateNoHide: $("#chkMultiAttribStateNoHide")[0].checked,
                MultiAttribStateColorText: $("#txtMultiAttribStateColorText")[0].value,
                MultiAttribStateColorBg: $("#txtMultiAttribStateColorBg")[0].value,
                MultiAttribStateColorMarker: $("#txtMultiAttribStateColorMarker")[0].value,
            }, itemUpd);
        }

        function btnOnConfirm() {
            var msg = "", item;

            if ($("#txtMultiAttribStateName")[0].value == "") {
                msg = "§§MSG/SELECT_MATTRIB_NAME";
                item = $("#txtMultiAttribStateName")[0];
            }
            else if ($("#ddlMultiAttribID")[0].selectedIndex == 0) {
                msg = "§§MSG/SELECT_MATTRIB";
                item = $("#ddlMultiAttribID")[0];
            }
            else if ($("#ddlPriorityID")[0].selectedIndex == 0) {
                msg = "§§MSG/SELECT_PRIORITY";
                item = $("#ddlMultiAttribID")[0];
            }

            if (msg != "")
                bootbox.alert(msg, function (result) { setTimeout(function () { item.focus() }, 100); });
            else
                updateItem();
        }

        function btnOnDelete() {
            bootbox.confirm(msgItemDeleteConfirm, function (result) {
                if (result)
                    _api("GetInt", "MultiAttribState", "MultiAttribStateDel", selectedID(), itemUpd);
            });
        }

        function onIDSearch() {
            bootbox.prompt({
                title: msgItemFind,
                value: searchIDText == 0 ? "" : searchIDText,
                callback: function (result) {
                    result != null ? $("#searchIDText_Reset").css("display", "inline") : $("#searchIDText_Reset").css("display", "none");
                    searchIDText = result;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            });
        }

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

        function onSearchAttrib() {
            bootbox.prompt({
                title: msgItemFind,
                value: searchTextAttrib,
                callback: function (result) {
                    result != null ? $("#searchTextAttrib_Reset").css("display", "inline") : $("#searchTextAttrib_Reset").css("display", "none");
                    searchTextAttrib = result;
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

        function getNextPage() {
            pagingPageNumber++;
            _api("GetList", "MultiAttribState", "MultiAttribStateGet", searchIDText + "/0/0/" + pagingPageNumber + "/" + pagingPageSize + "/" + searchText + "/" + searchTextAttrib, getItem);
        }

        function getPrevPage() {
            pagingPageNumber--;
            _api("GetList", "MultiAttribState", "MultiAttribStateGet", searchIDText + "/0/0/" + pagingPageNumber + "/" + pagingPageSize + "/" + searchText + "/" + searchTextAttrib, getItem);
        }

        function getIcon(result) {
            buildVmEval += "self.MultiAttrib = ko.observableArray(" + JSON.stringify(multiAttribs) + ");" +
                            "self.Icons = ko.observableArray(" + JSON.stringify(result) + ");";
            pagingPageSize = pageSize;
            getNextPage();
            setDefaultFocus();
        }

        function getMultiAttrib(result) {
            multiAttribs = result;
            _api("GetList", "Icon", "IconGet", "0/0/0/0/NULL", getIcon);
        }

        function getData() {
            _api("GetList", "MultiAttrib", "MultiAttribGet", "0/0/0/NULL", getMultiAttrib);
        }

        $(document).ready(function () {
            getData();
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

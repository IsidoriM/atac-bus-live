<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="ConfigAttribAssign.aspx.cs" Inherits="Landscape.Web.ConfigAttribAssign" %>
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
                            <th onclick="onSearch()">§§TBL/HEAD_ATTR&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchText_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchText');" src="img/closeRed.png"/>
                            </th>
                            <th onclick="onSearchModel()">§§TBL/HEAD_MODEL&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchModelText_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchModelText');" src="img/closeRed.png"/>
                            </th>
                            <th onclick="onSearchType()">§§TBL/HEAD_TYPE&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchTypeText_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTypeText');" src="img/closeRed.png"/>
                            </th>
                        </tr>
                    </thead>
                    <tbody data-bind="foreach: page">          
                        <tr style="line-height:2vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">
                            <td style="width:4vw" data-bind="text: AttribAssignID"></td>
                            <td style="width:10vw" data-bind="text: AttribName"></td>
                            <td style="width:10vw" data-bind="text: DeviceModelName"></td>
                            <td style="width:10vw" data-bind="text: DeviceTypeName"></td>
                        </tr>
                    </tbody>
                </table>
            </td>
            <td style="vertical-align: top; display: inline-block;">
                <table border="0" class="formTable">
                    <tr>
                        <td class="formLabel">§§TBL/ATTR</td>
                         <td><select id="ddlAttribAssignAttribID" class="formInput" data-bind="options: Attrib, optionsText: 'AttribName', optionsValue: 'AttribID', value: selected() ? selected().AttribAssignAttribID : 0, optionsCaption: selCaption"></select></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/DEV_TYPE</td>
                         <td><select id="ddlAttribAssignDeviceTypeID" class="formInput" data-bind="options: DeviceType, optionsText: 'DeviceTypeName', optionsValue: 'DeviceTypeID', value: selected() ? selected().AttribAssignDeviceTypeID : 0, optionsCaption: selCaptionOptional"></select></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/DEV_MODEL</td>
                         <td><select id="ddlAttribAssignDeviceModelID" class="formInput" data-bind="options: DeviceModel, optionsText: 'DeviceModelName', optionsValue: 'DeviceModelID', value: selected() ? selected().AttribAssignDeviceModelID : 0, optionsCaption: selCaptionOptional"></select></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/MANDATORY</td>
                        <td style="text-align:left"><input id="chkAttribAssignValueMandatory" class="formCheckbox" type="checkbox" data-bind="checked: selected() ? selected().AttribAssignValueMandatory : 0"/></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/TOOLTIP_SHOW</td>
                        <td style="text-align:left"><input id="chkAttribAssignToolTip" class="formCheckbox" type="checkbox" data-bind="checked: selected() ? selected().AttribAssignToolTip : 0"/></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/TOOLTIP_ORDER</td>
                        <td><input id="txtAttribAssignToolTipOrder" class="formInput" style="width:30%" type="text" data-bind="value: selected() ? selected().AttribAssignToolTipOrder : ''" /></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/ENABLE_NULL</td>
                        <td style="text-align:left"><input id="chkAttribAssignValueNullable" class="formCheckbox" type="checkbox" data-bind="checked: selected() ? selected().AttribAssignValueNullable : 0"/></td>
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
        var searchTypeText = null;
        var searchModelText = null;

        //RDD search
        var searchFilterDeafult = {
            "searchText": null,
            "searchTypeText": null,
            "searchModelText": null
        };
        function searchFilterDeafultReset(elem, param) {
            eval(param + "=" + searchFilterDeafult[param]);
            $(elem).css("display", "none");
            pagingPageNumber = 0;
            getNextPage();
        }

        var buildVmEval = "";
        var attribs, deviceModels, deviceTypes;

        document.getElementById("paging-control").innerHTML = pagingControlStr;

        function validateForm() {
            document.getElementById("paging-control")
        }

        function itemUpd(result) {
            ret = result;

            if (ret > 0) {
                $.alert(msgDataUpdated, { type: 'success' });
                setNewItemMode();
            }
            else if (ret == -2) {
                bootbox.alert("§§MSG/EXIST", function (result) { setDefaultFocus(); });
            }
            else if (ret == -3) {
                bootbox.alert("§§MSG/ASSIGNED", function (result) { setDefaultFocus(); });
            }
            else
                $.alert(msgDataUpdateError);

            pagingPageNumber--;
            getNextPage();
        }

        function selectedID() {
            var item = pagingViewModel.selected();
            if (item == null) return null;
            return typeof item.AttribAssignID == "function" ? item.AttribAssignID() : item.AttribAssignID;
        }

        function setDefaultFocus() {
            setTimeout(function () { $("#ddlAttribAssignAttribID")[0].focus() }, 100);
        }

        function setNewItemMode() {
            pagingViewModel.select(-1, null);

            $("#ddlAttribAssignAttribID")[0].selectedIndex = 0;
            $("#ddlAttribAssignDeviceTypeID")[0].selectedIndex = 0;
            $("#ddlAttribAssignDeviceModelID")[0].selectedIndex = 0;
            $("#chkAttribAssignValueMandatory")[0].checked = 0;
            $("#chkAttribAssignValueNullable")[0].checked = 0;
            $("#chkAttribAssignToolTip")[0].checked = 0;
            $("#txtAttribAssignToolTipOrder")[0].value = "";
            $("#btnNew")[0].style.visibility = "hidden";
            $("#btnConfirm")[0].value = "§§BTN/CREATE";
            $("#btnDelete")[0].className = "formButtonDisabled";
            setDefaultFocus();
        }

        function onSelectionChanged() {
            if (selectedID() != null) {
                $("#ddlAttribAssignDeviceTypeID")[0].selectedIndex = 0;
                $("#ddlAttribAssignDeviceModelID")[0].selectedIndex = 0;
                $("#btnNew")[0].style.visibility = "visible";
                $("#btnConfirm")[0].value = "§§BTN/SAVE";
                $("#btnDelete")[0].className = "formButton";
                $("#btnConfirm")[0].className = "formButton";
            }
        }

        function btnOnNew() {
            setNewItemMode();
        }

        function updateItem() {
            _api("GetIntObj", "AttribAssign", "AttribAssignUpd",{
                    AttribAssignID: selectedID(),
                    AttribAssignAttribID: $("#ddlAttribAssignAttribID")[0].value,
                    AttribAssignDeviceTypeID: $("#ddlAttribAssignDeviceTypeID")[0].value,
                    AttribAssignDeviceModelID: $("#ddlAttribAssignDeviceModelID")[0].value,
                    AttribAssignValueMandatory: $("#chkAttribAssignValueMandatory")[0].checked,
                    AttribAssignValueNullable: $("#chkAttribAssignValueNullable")[0].checked,
                    AttribAssignToolTip: $("#chkAttribAssignToolTip")[0].checked,
                    AttribAssignToolTipOrder: $("#txtAttribAssignToolTipOrder")[0].value

                }, itemUpd);
        }

        function btnOnConfirm() {
            var msg = "", item;

            if ($("#ddlAttribAssignAttribID")[0].selectedIndex == 0) {
                msg = "§§MSG/SELECT_ATTR";
                item = $("#ddlAttribAssignAttribID")[0];
            }
            else if (($("#ddlAttribAssignDeviceTypeID")[0].selectedIndex == 0 &&
                        $("#ddlAttribAssignDeviceModelID")[0].selectedIndex == 0) ||
                        ($("#ddlAttribAssignDeviceTypeID")[0].selectedIndex > 0 &&
                        $("#ddlAttribAssignDeviceModelID")[0].selectedIndex > 0)) {
                msg = "§§MSG/SELECT_ONE";
                item = $("#ddlAttribAssignDeviceTypeID")[0];
            }
            else if ($("#txtAttribAssignToolTipOrder")[0].value != "" && !isInt($("#txtAttribAssignToolTipOrder")[0].value)) {
                msg = "§§MSG/SELECT_INT";
                item = $("#txtAttribAssignToolTipOrder")[0];
            }

            if (msg != "")
                bootbox.alert(msg, function (result) { setTimeout(function () { item.focus() }, 100); });
            else
                updateItem();
        }

        function btnOnDelete() {
            bootbox.confirm(msgItemDeleteConfirm, function (result) {
                if (result)
                    _api("GetInt", "AttribAssign", "AttribAssignDel", selectedID(), itemUpd);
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

        function onSearchModel() {
            bootbox.prompt({
                title: msgItemFind,
                value: searchModelText,
                callback: function (result) {
                    result != null ? $("#searchModelText_Reset").css("display", "inline") : $("#searchModelText_Reset").css("display", "none");
                    searchModelText = result;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            });
        }

        function onSearchType() {
            bootbox.prompt({
                title: msgItemFind,
                value: searchTypeText,
                callback: function (result) {
                    result != null ? $("#searchTypeText_Reset").css("display", "inline") : $("#searchTypeText_Reset").css("display", "none");
                    searchTypeText = result;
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
            _api("GetList", "AttribAssign", "AttribAssignGet", "0/" + pagingPageNumber + "/" + pagingPageSize + "/" + searchText + "/" + searchTypeText + "/" + searchModelText, getItem);
        }

        function getPrevPage() {
            pagingPageNumber--;
            _api("GetList", "AttribAssign", "AttribAssignGet", "0/" + pagingPageNumber + "/" + pagingPageSize + "/" + searchText + "/" + searchTypeText + "/" + searchModelText, getItem);
        }

        function getAttrib(result) {
            attribs = result;
        }

        function getDeviceType(result) {
            deviceTypes = result;
        }

        function getDeviceModel(result) {
            deviceModels = result;
        }

        function dataGet() {
            _api("GetList", "Attrib", "AttribGet", "0/0/0/0/NULL", getAttrib);
            _api("GetList", "DeviceType", "DeviceTypeGet", "0/0/0/NULL", getDeviceType);
            _api("GetList", "DeviceModel", "DeviceModelGet", "0/0/0/NULL", getDeviceModel);
        }

        $(document).ready(function () {

            dataGet();

            $(document).ajaxStop(function () {
                $(this).unbind("ajaxStop");

                buildVmEval = "self.Attrib = ko.observableArray(" + JSON.stringify(attribs) + ");" +
                                "self.DeviceModel = ko.observableArray(" + JSON.stringify(deviceModels) + ");" +
                                "self.DeviceType = ko.observableArray(" + JSON.stringify(deviceTypes) + ");";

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

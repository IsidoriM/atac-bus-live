<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="ConfigDeviceModel.aspx.cs" Inherits="Landscape.Web.ConfigDeviceModel" %>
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
                            <th onclick="onSearch()">§§TBL/MODEL&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchText_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchText');" src="img/closeRed.png"/>
                            </th>
                            <th>§§TBL/DEV_TYPE</th>
                        </tr>
                    </thead>
                    <tbody data-bind="foreach: page">          
                        <tr style="line-height:2vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">
                            <td style="width:4vw" data-bind="text: DeviceModelID"></td>
                            <td style="width:15vw" data-bind="text: DeviceModelName"></td>
                            <td data-bind="text: DeviceTypeName"></td>
                        </tr>
                    </tbody>
                </table>
            </td>
            <td style="vertical-align: top; display: inline-block;">
                <table border="0" class="formTable">
                    <tr>
                        <td class="formLabel">§§TBL/NAME</td>
                        <td><input id="txtDeviceModelName"  class="formInput" style="width:100%" type="text" data-bind="value: selected() ? selected().DeviceModelName : ''" /></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/DESCR</td>
                        <td><input id="txtDeviceModelDescr" class="formInput" style="width:100%" type="text" data-bind="value: selected() ? selected().DeviceModelDescr : ''"/></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/TYPE</td>
                         <td><select id="ddlDeviceModelDeviceTypeID" class="formInput" data-bind="options: DeviceType, optionsText: 'DeviceTypeName', optionsValue: 'DeviceTypeID', value: selected() ? selected().DeviceModelDeviceTypeID : 0, optionsCaption: selCaption"></select></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/BRAND</td>
                         <td><select id="ddlDeviceModelDeviceBrandID" class="formInput" data-bind="options: DeviceBrand, optionsText: 'DeviceBrandName', optionsValue: 'DeviceBrandID', value: selected() ? selected().DeviceModelDeviceBrandID : 0, optionsCaption: selCaption"></select></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/IMAGE</td>
                         <td><select id="ddlDeviceModelImgIconID" class="formInput" data-bind="options: Icon, optionsText: 'IconName', optionsValue: 'IconID', value: selected() ? selected().DeviceModelImgIconID : 0, optionsCaption: selCaptionOptional"></select></td>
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

        var deviceTypes, deviceBrands, icons;

        document.getElementById("paging-control").innerHTML = pagingControlStr;

        function validateForm()
        {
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

        function selectedID(){
            var item = pagingViewModel.selected();
            if (item == null) return null;
            return typeof item.DeviceModelID == "function" ? item.DeviceModelID() : item.DeviceModelID;
        }

        function setDefaultFocus(){
            setTimeout(function () { $("#txtDeviceModelName")[0].focus() }, 100);
        }

        function setNewItemMode(){
            pagingViewModel.select(-1, null);

            $("#txtDeviceModelName")[0].value = "";
            $("#txtDeviceModelDescr")[0].value = "";
            $("#ddlDeviceModelDeviceBrandID")[0].selectedIndex = 0;
            $("#ddlDeviceModelDeviceTypeID")[0].selectedIndex = 0;
            $("#ddlDeviceModelImgIconID")[0].selectedIndex = 0;

            $("#btnNew")[0].style.visibility = "hidden";
            $("#btnConfirm")[0].value = "§§BTN/CREATE";
            $("#btnDelete")[0].className = "formButtonDisabled";
            setDefaultFocus();
        }

        function onSelectionChanged(){
            if (selectedID() != null) {
                $("#btnNew")[0].style.visibility = "visible";
                $("#btnConfirm")[0].value = "§§BTN/SAVE";
                $("#btnDelete")[0].className = "formButton";
                $("#ddlDeviceModelImgIconID")[0].selectedIndex = 0;
            }
        }

        function btnOnNew(){
            setNewItemMode();
        }

        function updateItem(){
            _api("GetIntObj", "DeviceModel", "DeviceModelUpd",{
                    DeviceModelID: selectedID(),
                    DeviceModelName: $("#txtDeviceModelName")[0].value,
                    DeviceModelDescr: $("#txtDeviceModelDescr")[0].value,
                    DeviceModelDeviceBrandID: $("#ddlDeviceModelDeviceBrandID")[0].value,
                    DeviceModelDeviceTypeID: $("#ddlDeviceModelDeviceTypeID")[0].value,
                    DeviceModelImgIconID: $("#ddlDeviceModelImgIconID")[0].value,

                }, itemUpd);
        }

        function btnOnConfirm(){
            var msg = "", item;

            if ($("#txtDeviceModelName")[0].value == "") {
                msg = "§§MSG/SELECT_MODEL";
                item = $("#txtDeviceModelName")[0];
            }
            else if ($("#ddlDeviceModelDeviceTypeID")[0].selectedIndex == 0) {
                msg = "§§MSG/SELECT_TYPE";
                item = $("#ddlDeviceModelDeviceTypeID")[0];
            }
            else if ($("#ddlDeviceModelDeviceBrandID")[0].selectedIndex == 0) {
                msg = "§§MSG/SELECT_BRAND";
                item = $("#ddlDeviceModelDeviceBrandID")[0];
            }

            if (msg != "")
                bootbox.alert(msg, function (result) { setTimeout(function () { item.focus() }, 100); });
            else
                updateItem();
        }

        function btnOnDelete(){
            bootbox.confirm(msgItemDeleteConfirm, function (result) {

                if (result)
                    _api("GetInt", "DeviceModel", "DeviceModelDel", selectedID(), itemUpd);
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

        function getNextPage()
        {
            pagingPageNumber++;
            _api("GetList", "DeviceModel", "DeviceModelGet", "0/" + pagingPageNumber + "/" + pagingPageSize + "/" + searchText, getItem);
        }

        function getPrevPage() {
            pagingPageNumber--;
            _api("GetList", "DeviceModel", "DeviceModelGet", "0/" + pagingPageNumber + "/" + pagingPageSize + "/" + searchText, getItem);
        }

        function getType(result){
            deviceTypes = result;
        }

        function getBrand(result) {
            deviceBrands = result;
        }

        function getIcon(result) {
            icons = result;
        }

        function dataGet()
        {
            _api("GetList", "DeviceType", "DeviceTypeGet", "0/0/0/NULL", getType);
            _api("GetList", "DeviceBrand", "DeviceBrandGet", "0/0/0/NULL", getBrand);
            _api("GetList", "Icon", "IconGet", "0/0/0/0/NULL", getIcon);
        }
        
        $(document).ready(function () {

            dataGet();

            $(document).ajaxStop(function () {
                $(this).unbind("ajaxStop");

                buildVmEval =   "self.DeviceType = ko.observableArray(" + JSON.stringify(deviceTypes) + ");" + 
                                "self.DeviceBrand = ko.observableArray(" + JSON.stringify(deviceBrands) + ");" +
                                "self.Icon = ko.observableArray(" + JSON.stringify(icons) + ");";
                        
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

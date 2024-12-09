<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="ConfigDeviceType.aspx.cs" Inherits="Landscape.Web.ConfigDeviceType" %>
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
                            <th onclick="onSearch()">
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchText_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchText');" src="img/closeRed.png"/>
                            </th>
                            <th>§§TBL/DESCR</th>
                        </tr>
                    </thead>
                    <tbody data-bind="foreach: page">          
                        <tr style="line-height:2vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">
                            <td style="width:4vw" data-bind="text: DeviceTypeID"></td>
                            <td style="width:15vw" data-bind="text: DeviceTypeName"></td>
                            <td data-bind="text: DeviceTypeDescr"></td>
                        </tr>
                    </tbody>
                </table>
            </td>
            <td style="vertical-align: top; display: inline-block;">
                <table border="0" class="formTable">
                    <tr>
                        <td class="formLabel">§§TBL/TITLE</td>
                        <td><input id="txtDeviceTypeName"  class="formInput" style="width:100%" type="text" data-bind="value: selected() ? selected().DeviceTypeName : ''" /></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/DESCR</td>
                        <td><input id="txtDeviceTypeDescr" class="formInput" style="width:100%" type="text" data-bind="value: selected() ? selected().DeviceTypeDescr : ''"/></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/URL</td>
                        <td><input id="txtDevicePageUrl"  class="formInput" style="width:100%" type="text" data-bind="value: selected() ? selected().DevicePageUrl : ''" /></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/TYPE</td>
                         <td><select id="ddlDeviceTypeDeviceClassID" class="formInput" data-bind="options: DeviceClass, optionsText: 'DeviceClassName', optionsValue: 'DeviceClassID', value: selected() ? selected().DeviceTypeDeviceClassID : 0, optionsCaption: selCaption"></select></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/MARKER</td>
                         <td><select id="ddlDeviceTypeIconID" class="formInput" data-bind="options: Icon, optionsText: 'IconName', optionsValue: 'IconID', value: selected() ? selected().DeviceTypeIconID : 0, optionsCaption: selCaptionOptional"></select></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/IMAGE</td>
                         <td><select id="ddlDeviceTypeImgIconID" class="formInput" data-bind="options: Icon, optionsText: 'IconName', optionsValue: 'IconID', value: selected() ? selected().DeviceTypeImgIconID : 0, optionsCaption: selCaptionOptional"></select></td>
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
        var icons;
        var buildVmEval;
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

        
        document.getElementById("paging-control").innerHTML = pagingControlStr;

        function validateForm(){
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
            return typeof item.DeviceTypeID == "function" ? item.DeviceTypeID() : item.DeviceTypeID;
        }

        function setDefaultFocus(){
            setTimeout(function () { $("#txtDeviceTypeName")[0].focus() }, 100);
        }

        function setNewItemMode(){
            pagingViewModel.select(-1, null);

            $("#txtDeviceTypeName")[0].value = "";
            $("#txtDeviceTypeDescr")[0].value = "";
            $("#txtDevicePageUrl")[0].value = "";
            $("#ddlDeviceTypeDeviceClassID")[0].selectedIndex = 0;
            $("#ddlDeviceTypeIconID")[0].selectedIndex = 0;
            $("#ddlDeviceTypeImgIconID")[0].selectedIndex = 0;

            $("#btnNew")[0].style.visibility = "hidden";
            $("#btnConfirm")[0].value = "§§BTN/CREATE";
            $("#btnDelete")[0].className = "formButtonDisabled";
            setDefaultFocus();
        }

        function onSelectionChanged(){
            if (selectedID() != null) {
                $("#btnNew")[0].style.visibility = "visible";
                $("#ddlDeviceTypeIconID")[0].selectedIndex = 0;
                $("#ddlDeviceTypeImgIconID")[0].selectedIndex = 0;
                $("#btnConfirm")[0].value = "§§BTN/SAVE";
                $("#btnDelete")[0].className = "formButton";
            }
        }

        function btnOnNew(){
            setNewItemMode();
        }

        function updateItem(){
            _api("GetIntObj", "DeviceType", "DeviceTypeUpd",{
                    DeviceTypeID: selectedID(),
                    DeviceTypeName: $("#txtDeviceTypeName")[0].value,
                    DeviceTypeDescr: $("#txtDeviceTypeDescr")[0].value,
                    DevicePageUrl: $("#txtDevicePageUrl")[0].value,
                    DeviceTypeDeviceClassID: $("#ddlDeviceTypeDeviceClassID")[0].value,
                    DeviceTypeIconID: $("#ddlDeviceTypeIconID")[0].value,
                    DeviceTypeImgIconID: $("#ddlDeviceTypeImgIconID")[0].value,
                }, itemUpd);
        }

        function btnOnConfirm(){
            var msg = "", item;

            if ($("#txtDeviceTypeName")[0].value == "") {
                msg = "§§MSG/SELECT_DEV_TYPE";
                item = $("#txtDeviceTypeName")[0];
            }
            else if ($("#ddlDeviceTypeDeviceClassID")[0].selectedIndex == 0) {
                msg = "§§MSG/SELECT_TYPE";
                item = $("#ddlDeviceTypeDeviceClassID")[0];
            }

            if (msg != "")
                bootbox.alert(msg, function (result) { setTimeout(function () { item.focus() }, 100); });
            else
                updateItem();
        }

        function btnOnDelete()
        {
            bootbox.confirm(msgItemDeleteConfirm, function (result) {

                if (result)
                    _api("GetInt", "DeviceType", "DeviceTypeDel", selectedID(), itemUpd);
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

        function getNextPage(){
            pagingPageNumber++;
            _api("GetList", "DeviceType", "DeviceTypeGet", "0/" + pagingPageNumber + "/" + pagingPageSize + "/" + searchText, getItem);
        }

        function getPrevPage() {
            pagingPageNumber--;
            _api("GetList", "DeviceType", "DeviceTypeGet", "0/" + pagingPageNumber + "/" + pagingPageSize + "/" + searchText, getItem);
        }

        function getIcon(result) {
            icons = result;
        }

        function dataGet() {
            _api("GetList", "Icon", "IconGet", "0/0/0/0/NULL", getIcon);
        }

        $(document).ready(function () {
            $(document).ready(function () {

                dataGet();

                $(document).ajaxStop(function () {
                    $(this).unbind("ajaxStop");

                    buildVmEval = "self.DeviceClass = ko.observableArray([{DeviceClassID: 1, DeviceClassName: '§§CLASS/DEVICE'}," +
                                                                        "{DeviceClassID: 2, DeviceClassName: '§§CLASS/SENSOR'}," +
                                                                        "{DeviceClassID: 3, DeviceClassName: '§§CLASS/PML'}," +
                                                                        "{DeviceClassID: 4, DeviceClassName: '§§CLASS/AREA'}]);"+
                                  "self.Icon = ko.observableArray(" + JSON.stringify(icons) + ");";

                    pagingPageSize = pageSize;
                    getNextPage();
                    setDefaultFocus();
                });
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

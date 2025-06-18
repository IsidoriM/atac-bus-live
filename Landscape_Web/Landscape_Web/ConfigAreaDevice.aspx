<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="ConfigAreaDevice.aspx.cs" Inherits="Landscape.Web.ConfigAreaDevice" %>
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
            <td colspan="1" style="vertical-align:top;height:32vw;">
                 <div id="divEmpty" class="formLabel" style="visibility:collapse; position:absolute;">&nbsp;§§MSG/EMPTY</div>
                 <table id="tblData" class="dataTable" style="width:98%; min-width:20vw; margin: 0 auto;vertical-align:top;">
                    <thead>
                        <tr>
                            <th>§§TBL/ID</th>
                            <th onclick="onSearch()">§§TBL/AREA&nbsp;
	                            <img src="img/search.png" style="height:13px"/>&nbsp;
	                            <img id="searchText_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchText');" src="img/closeRed.png"/>
                            </th>
                            <th onclick="onSearchDevice()">§§TBL/DEV&nbsp;
	                            <img src="img/search.png" style="height:13px"/>&nbsp;
	                            <img id="searchTextDevice_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTextDevice');" src="img/closeRed.png"/>
                            </th>
                        </tr>
                    </thead>
                    <tbody data-bind="foreach: page">          
                        <tr style="line-height:2vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">
                            <td style="width:4vw" data-bind="text: AreaDeviceID"></td>
                            <td style="width:10vw" data-bind="text: AreaName"></td>
                            <td style="width:10vw" data-bind="text: DeviceName"></td>
                        </tr>
                    </tbody>
                </table>
            </td>
            <td style="vertical-align: top; display: inline-block;">
                <table border="0" class="formTable">
                    <tr>
                        <td class="formLabel">§§TBL/AREA</td>
                         <td><select id="ddlAreaDeviceAreaID" class="formInput" data-bind="options: Area, optionsText: 'AreaName', optionsValue: 'AreaID', value: selected() ? selected().AreaDeviceAreaID : 0, optionsCaption: selCaption"></select></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/DEV</td>
                         <td><select id="ddlAreaDeviceDeviceID" class="formInput" data-bind="options: Device, optionsText: 'DeviceName', optionsValue: 'DeviceID', value: selected() ? selected().AreaDeviceDeviceID : 0, optionsCaption: selCaption"></select></td>
                    </tr>
                    <tr>
                        <td colspan="2" style="text-align:center">
                            <input type="button" class="formButton" id="btnConfirm" value="§§BTN/CREATE" onclick="btnOnConfirm();"/>
                            &nbsp;
                            <input type="button" class="formButtonDisabled" id="btnDelete" value="§§BTN/DEL" onclick="btnOnDelete();"/>
                        </td>
                    </tr>
                    
                </table>
                <br/><br/>
                <input type="button" class="formButton" id="btnNew" value="§§TBL/NEW" style="width:10vw; visibility:hidden" onclick="btnOnNew();"/>
            </td>
        </tr>
        <tr style="vertical-align:bottom; text-align:center">
            <td id="tdPaging" class="counter-table">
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
        var searchTextDevice = null;
        
        var buildVmEval = "";
        var device, area;

        //RDD search
        var searchFilterDeafult = {
            "searchText": null,
            "searchTextDevice": null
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
            return typeof item.AreaDeviceID == "function" ? item.AreaDeviceID() : item.AreaDeviceID;
        }

        function setDefaultFocus(){
            setTimeout(function () { $("#ddlAreaDeviceAreaID")[0].focus() }, 100);
        }

        function setNewItemMode(){
            pagingViewModel.select(-1, null);

            $("#ddlAreaDeviceAreaID")[0].selectedIndex = 0;
            $("#ddlAreaDeviceDeviceID")[0].selectedIndex = 0;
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
                $("#btnConfirm")[0].className = "formButton";
            }
        }

        function btnOnNew(){
            setNewItemMode();
        }

        function updateItem(){
            _api("GetIntObj", "AreaDevice", "AreaDeviceUpd",{
                AreaDeviceID: selectedID(),
                AreaDeviceAreaID: $("#ddlAreaDeviceAreaID")[0].value,
                AreaDeviceDeviceID: $("#ddlAreaDeviceDeviceID")[0].value

            }, itemUpd);
        }

        function btnOnConfirm(){
            var msg = "", item;

            if ($("#ddlAreaDeviceAreaID")[0].selectedIndex == 0) {
                msg = "Selezionare l'area";
                item = $("#ddlAreaDeviceAreaID")[0];
            }
            else if ($("#ddlAreaDeviceDeviceID")[0].selectedIndex == 0) {
                msg = "Selezionare il dispositivo";
                item = $("#ddlAreaDeviceDeviceID")[0];
            }

            if (msg != "")
                bootbox.alert(msg, function (result) { setTimeout(function () { item.focus() }, 100); });
            else
                updateItem();
        }

        function btnOnDelete(){
            bootbox.confirm(msgItemDeleteConfirm, function (result) {
                if (result)
                    _api("GetInt", "AreaDevice", "AreaDeviceDel", selectedID(), itemUpd);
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

        function onSearchDevice() {
            bootbox.prompt({
                title: msgItemFind,
                value: searchTextDevice,
                callback: function (result) {
                    result != null ? $("#searchTextDevice_Reset").css("display", "inline") : $("#searchTextDevice_Reset").css("display", "none");
                    searchTextDevice = result;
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
            _api("GetList", "AreaDevice", "AreaDeviceGet", "0/" + pagingPageNumber + "/" + pagingPageSize + "/" + searchText + "/" + searchTextDevice, getItem);
        }

        function getPrevPage() {
            pagingPageNumber--;
            _api("GetList", "AreaDevice", "AreaDeviceGet", "0/" + pagingPageNumber + "/" + pagingPageSize + "/" + searchText + "/" + searchTextDevice, getItem);
        }

        function getArea(result) {
            area = result;
        }

        function getDevice(result) {
            device = result;
        }

        function dataGet() {
            _api("GetList", "Device", "DeviceGet", "0/0/" + _currentSiteID() + "/0/0/0/0/NULL/NULL/NULL/0/0", getDevice);
            _api("GetList", "Area", "AreaGet", "0/" + _currentSiteID() + "/0/0/NULL", getArea);
        }

        $(document).ready(function () {

            if (_currentSiteID() == -1)
                document.location = "Default.aspx";

            dataGet();

            $(document).ajaxStop(function () {
                $(this).unbind("ajaxStop");

                buildVmEval =   "self.Device = ko.observableArray(" + JSON.stringify(device) + ");" +
                                "self.Area = ko.observableArray(" + JSON.stringify(area) + ");";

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
            initAnagConfigMenu();
        });
    </script>
</asp:Content>

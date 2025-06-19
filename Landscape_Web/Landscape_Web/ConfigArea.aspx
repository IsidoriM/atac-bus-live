<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="ConfigArea.aspx.cs" Inherits="Landscape.Web.ConfigArea" %>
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
                            <th onclick="onSearch()">§§TBL/NAME&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchText_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchText');" src="img/closeRed.png"/>
                            </th>
                            <th>§§TBL/DESCR</th>
                        </tr>
                    </thead>
                    <tbody data-bind="foreach: page">          
                        <tr style="line-height:2vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">
                            <td style="width:4vw" data-bind="text: AreaID"></td>
                            <td style="width:13vw" data-bind="text: AreaName"></td>
                            <td data-bind="text: AreaDescr"></td>
                        </tr>
                    </tbody>
                </table>
            </td>
            <td style="vertical-align: top; display: inline-block;">
                <table border="0" class="formTable">
                    <tr>
                        <td class="formLabel">§§TBL/NAME</td>
                        <td><input id="txtAreaName"  class="formInput" style="width:100%" type="text" data-bind="value: selected() ? selected().AreaName : ''" /></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/DESCR</td>
                        <td><input id="txtAreaDescr" class="formInput" style="width:100%" type="text" data-bind="value: selected() ? selected().AreaDescr : ''"/></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/PLAN</td>
                        <td style="text-align:left"><input id="chkAreaIsPhysical" class="formCheckbox" type="checkbox" data-bind="checked: selected() ? selected().AreaIsPhysical : 0"/></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/SITE</td>
                         <td><select id="ddlAreaSiteID" class="formInput" data-bind="options: Site, optionsText: 'SiteName', optionsValue: 'SiteID', value: selected() ? selected().AreaSiteID : 0, optionsCaption: selCaption"></select></td>
                    </tr>
                    <tr style="height:1vw">
                         <td class="formLabel">§§TBL/LOC</td>
                         <td><select id="ddlAreaLocationID" class="formInputDisabled" data-bind="options: Location, optionsText: 'LocationName', optionsValue: 'LocationID', value: selected() ? selected().AreaLocationID : 0, optionsCaption: selCaptionOptional"></select></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/ICON</td>
                         <td><select id="ddlAreaIconID" class="formInput" data-bind="options: Icons, optionsText: 'IconName', optionsValue: 'IconID', value: selected() ? selected().AreaIconID : -1, optionsCaption: selCaptionOptional"></select></td>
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
        var locations, sites, icons;
        var buildVmEval;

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
            return typeof item.AreaID == "function" ? item.AreaID() : item.AreaID;
        }

        function setDefaultFocus(){
            setTimeout(function () { $("#txtAreaName")[0].focus() }, 100);
        }

        function setNewItemMode(){
            pagingViewModel.select(-1, null);

            $("#txtAreaName")[0].value = "";
            $("#txtAreaDescr")[0].value = "";

            $("#chkAreaIsPhysical")[0].checked = 0;
            $("#ddlAreaSiteID")[0].selectedIndex = 0;
            $("#ddlAreaLocationID")[0].selectedIndex = 0;
            $("#ddlAreaIconID")[0].selectedIndex = 0;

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
                $("#ddlAreaLocationID")[0].selectedIndex = 0;
                $("#ddlAreaIconID")[0].selectedIndex = 0;
            }

            enableLocationToggle();
        }

        function enableLocationToggle() {
            if ($("#chkAreaIsPhysical")[0].checked) {
                $("#ddlAreaLocationID")[0].className = "formInput";
            }
            else {
                $("#ddlAreaLocationID")[0].className = "formInputDisabled";
                $("#ddlAreaLocationID")[0].selectedIndex = 0;
            }
        }

        $("#chkAreaIsPhysical").change(function () {
            enableLocationToggle();
        });

        function btnOnNew(){
            setNewItemMode();
        }

        function updateItem(){
            _api("GetIntObj", "Area", "AreaUpd",{
                    AreaID: selectedID(),
                    AreaName: $("#txtAreaName")[0].value,
                    AreaDescr: $("#txtAreaDescr")[0].value,
                    AreaIsPhysical: $("#chkAreaIsPhysical")[0].checked,
                    AreaSiteID: $("#ddlAreaSiteID")[0].value,
                    AreaLocationID: $("#ddlAreaLocationID")[0].value,
                    AreaIconID: $("#ddlAreaIconID")[0].value
                }, itemUpd);
        }

        function btnOnConfirm(){
            var msg = "", item;

            if ($("#txtAreaName")[0].value == "") {
                msg = "§§MSG/SELECT_AREA";
                item = $("#txtAreaName")[0];
            }
            else if ($("#ddlAreaSiteID")[0].selectedIndex==0) {
                msg = "§§MSG/SELECT_SITE";
                item = $("#ddlAreaSiteID")[0];
            }
            else if ($("#chkAreaIsPhysical")[0].checked && $("#ddlAreaLocationID")[0].selectedIndex == 0) {
                msg = "§§MSG/SELECT_LOC";
                item = $("#ddlAreaLocationID")[0];
            }
            else if (!$("#chkAreaIsPhysical")[0].checked && $("#ddlAreaLocationID")[0].selectedIndex > 0) {
                msg = "§§MSG/SELECT_LOC_UNN";
                item = $("#ddlAreaLocationID")[0];
            }

            if (msg != "")
                bootbox.alert(msg, function (result) { setTimeout(function () { item.focus() }, 100); });
            else
                updateItem();
        }

        function btnOnDelete(){
            bootbox.confirm(msgItemDeleteConfirm, function (result) {
                if (result)
                    _api("GetInt", "Area", "AreaDel", selectedID(), itemUpd);
            });
        }

        function onSearch()
        {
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
            _api("GetList", "Area", "AreaGet", "0/0/" + pagingPageNumber + "/" + pagingPageSize + "/" + searchText, getItem);
        }

        function getPrevPage() {
            pagingPageNumber--;
            _api("GetList", "Area", "AreaGet", "0/0/" + pagingPageNumber + "/" + pagingPageSize + "/" + searchText, getItem);
        }

        function getLocation(result) {
            locations = result;
        }

        function getSite(result) {
            sites = result;
        }

        function getIcon(result) {
            icons = result;
        }

        function dataGet() {
            _api("getList", "Location", "LocationGet", "0/0/" + _currentSiteID() + "/0/0/0/NULL", getLocation);
            _api("getList", "Site", "SiteGet", "0/0/0/NULL", getSite);
            _api("GetList", "Icon", "IconGet", "0/0/0/0/NULL", getIcon);  
        }

        $(document).ready(function () {

            if (_currentSiteID() == -1)
                document.location = "Default.aspx";

            dataGet();

            $(document).ajaxStop(function () {
                $(this).unbind("ajaxStop");
                buildVmEval =   "self.Location = ko.observableArray(" + JSON.stringify(locations) + ");" +
                                "self.Site = ko.observableArray(" + JSON.stringify(sites) + ");" +
                                "self.Icons = ko.observableArray(" + JSON.stringify(icons) + ");";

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

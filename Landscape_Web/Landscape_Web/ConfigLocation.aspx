<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="ConfigLocation.aspx.cs" Inherits="Landscape.Web.ConfigLocation" %>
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
                            <th>§§TBL/SITE</th>
                            <th>§§TBL/TENANT</th>
                        </tr>
                    </thead>
                    <tbody data-bind="foreach: page">          
                        <tr style="line-height:2vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">
                            <td style="width:4vw" data-bind="text: LocationID"></td>
                            <td style="width:13vw" data-bind="text: LocationName"></td>
                            <td style="width:13vw" data-bind="text: SiteName"></td>
                            <td style="width:13vw" data-bind="text: SiteTenantName"></td>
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
                        <td><input id="txtLocationName"  class="formInput" style="width:100%" type="text" data-bind="value: selected() ? selected().LocationName : '', css: { formInputDisabled: _vars.RoleID != adminRoleID }" /></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/DESCR</td>
                        <td><input id="txtLocationDescr" class="formInput" style="width:100%" type="text" data-bind="value: selected() ? selected().LocationDescr : '', css: { formInputDisabled: _vars.RoleID != adminRoleID }"/></td>
                    </tr>
                    <tr>
                    <td class="formLabel">§§TBL/TENANT_ID</td>
                        <td>
                            <select id="ddlLocationTenantID" class="formInput" data-bind="options: Tenants, optionsText: 'TenantName', optionsValue: 'TenantID', value: selectedTenantID, optionsCaption: selCaption, css: { formInputDisabled: _vars.RoleID != adminRoleID }"></select>
                        </td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/SITE</td>
                        <td><select id="ddlLocationSiteID" class="formInput" data-bind="options: filteredSites, optionsText: 'SiteName', optionsValue: 'SiteID', value: selectedSiteID, optionsCaption: selCaption, css: { formInputDisabled: _vars.RoleID != adminRoleID }"></select></td>
                    </tr>
                     <tr data-bind="visible: filteredLocations().length>0">
                        <td class="formLabel">§§TBL/PARENT</td>
                        <td >
                            <select id="ddlParentLocationID" class="formInput" data-bind="options: filteredLocations, optionsText: 'LocationName', optionsValue: 'LocationID', value: selectedParentLocationID, optionsCaption: selCaptionOptional, css: { formInputDisabled: _vars.RoleID != adminRoleID }"></select>
                        </td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/PLAN</td>
<%--                         <td><select id="ddlLocationPlanID" class="formInput" data-bind="options: filteredPlans, optionsText: 'PlanName', optionsValue: 'PlanID', value: selected() ? selected().LocationPlanID : 0, optionsCaption: selCaptionOptional, css: { formInputDisabled: _vars.RoleID != adminRoleID }"></select></td>--%>
                        <td>
                            <input class="formInput" type="file" id="files" name="files[]" style="margin-top:5px" />
                            <img id="imgPlanImage" style="height:10vw"/>
                        </td>
                    </tr>
                    <tr style="visibility:collapse">
                        <td class="formLabel">§§TBL/VIEW</td>
                         <td><select id="ddlLocationViewID" class="formInput" data-bind="options: View, optionsText: 'ViewName', optionsValue: 'ViewID', value: selectedViewID, optionsCaption: selCaptionOptional, css: { formInputDisabled: _vars.RoleID != adminRoleID }"></select></td>
                    </tr>
                    <tr data-bind="visible: _vars.RoleID == adminRoleID">
                        <td colspan="2" style="text-align:center;">
                            <input type="button" class="formButton" id="btnConfirm" value="§§BTN/CREATE" onclick="btnOnConfirm();"/>
                            &nbsp;
                            <input type="button" class="formButtonDisabled" id="btnDelete" value="§§BTN/DEL" onclick="btnOnDelete();"/>
                        </td>
                    </tr>
                </table>
                <br/><br/>
                <input type="button" data-bind="visible: _vars.RoleID == adminRoleID" class="formButton" id="btnNew" value="§§BTN/NEW" style="width:10vw; visibility:hidden" onclick="btnOnNew();"/>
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
        var views = null;
        var searchText = null;
        var searchSiteText = null;
        var parentLocations = null;
        var tenants = null;
        var savedImageId = null;
        var maxImageWidth = 8000;
        var maxImageSize = 3;

        var searchFilterDeafult = {
            "searchText": null,
            "searchSiteText": null
        };
        function searchFilterDeafultReset(elem, param) {
            eval(param + "=" + searchFilterDeafult[param]);
            $(elem).css("display", "none");
            pagingPageNumber = 0;
            getNextPage();
        }

        var buildVmEval;
        var sites, plans;

        document.getElementById("paging-control").innerHTML = pagingControlStr;

        function validateForm() {
            document.getElementById("paging-control")
        }

        function itemUpd(result) {
            ret = result;

            if (ret > 0) {
                $.alert(msgDataUpdated, { type: 'success' });
                //setNewItemMode();
            }
            else
                $.alert(msgDataUpdateError);

            pagingPageNumber--;
            getNextPage();
        }

        function selectedID() {

            if (!pagingViewModel)
                return null;

            var item = pagingViewModel.selected();
            if (item == null) return null;
            return typeof item.LocationID == "function" ? item.LocationID() : item.LocationID;
        }

        function setDefaultFocus() {
            setTimeout(function () { $("#txtLocationName")[0].focus() }, 100);
        }

        function setNewItemMode() {
            pagingViewModel.select(-1, null);

            $("#txtLocationName")[0].value = "";
            $("#txtLocationDescr")[0].value = "";
            $("#ddlLocationSiteID")[0].selectedIndex = 0;
            //$("#ddlLocationPlanID")[0].selectedIndex = 0;
            $("#ddlParentLocationID")[0].selectedIndex = 0;
            $("#ddlLocationViewID")[0].selectedIndex = 0;
            $("#btnNew")[0].style.visibility = "hidden";
            $("#btnConfirm")[0].value = "§§BTN/CREATE";
            $("#btnDelete")[0].className = "formButtonDisabled";
            $("#ddlLocationTenantID")[0].selectedIndex = 0;
            // pulizia della parte di selezione
            $("#files")[0].value = "";
            $("#imgPlanImage")[0].src = emptyImageSrc;

            setDefaultFocus();
        }

        function onSelectionChanged() {
            if (selectedID() != null) {
                $("#btnNew")[0].style.visibility = "visible";
                $("#btnConfirm")[0].value = "§§BTN/SAVE";
                $("#btnDelete")[0].className = "formButton";

                pagingViewModel.selectedTenantID(pagingViewModel.selected().SiteTenantID);
                pagingViewModel.selectedSiteID(pagingViewModel.selected().LocationSiteID);
                pagingViewModel.selectedParentLocationID(pagingViewModel.selected().ParentLocationID);
                pagingViewModel.selectedViewID(pagingViewModel.selected().LocationViewID);
                
                $("#imgPlanImage")[0].src = emptyImageSrc;

                if (pagingViewModel.selected().LocationPlanID)
                    _api("getList", "Plan", "PlanImgGet", pagingViewModel.selected().LocationPlanID + "/0", getPlanImg);
            }
        }

        function btnOnNew() {
            setNewItemMode();
        }

        function getSelectedTenants() {
            var tenants = [];

            $('#ddlLocationTenantID > option:selected').each(function () {
                tenants.push($(this)[0].value);
            });

            return tenants;
        }

        function updateItem() {
            _api("GetIntObj", "Location", "LocationUpd", {
                LocationID: selectedID(),
                LocationName: $("#txtLocationName")[0].value,
                LocationDescr: $("#txtLocationDescr")[0].value,
                LocationSiteID: $("#ddlLocationSiteID")[0].value,
                LocationPlanID: savedImageId, //$("#ddlLocationPlanID")[0].value,
                ParentLocationID: $("#ddlParentLocationID")[0].value,
                LocationLongitude: 0,
                LocationLatitude: 0,
                LocationViewID: $("#ddlLocationViewID")[0].value
            }, itemUpd);
        }

        // comincio con il salvataggio della planimetria, nei vari campi
        // metto gli stessi dati della 
        function updatePlan() {
            if (pagingViewModel.selected()) {
                // salvo modifica
                if ($("#files")[0].value != "") {
                    _api("GetIntObj", "Plan", "PlanUpd", {
                        PlanID: pagingViewModel.selected() ? pagingViewModel.selected().LocationPlanID : null, //selectedID(),
                        PlanName: $("#txtLocationName")[0].value,
                        PlanFileName: pagingViewModel.selectedPlanFileName(),
                        PlanDescr: $("#txtLocationDescr")[0].value,
                        PlanSiteID: $("#ddlLocationSiteID")[0].value,
                        PlanImage: getBase64Data($("#imgPlanImage")[0].src)
                    }, planUpd);
                } else {
                    planUpd(-3);
                }
            } else {
                // nuovo inserimento
                if ($("#files")[0].value != "") {
                    _api("GetIntObj", "Plan", "PlanUpd", {
                        PlanID: pagingViewModel.selected() ? pagingViewModel.selected().LocationPlanID : null, //selectedID(),
                        PlanName: $("#txtLocationName")[0].value,
                        PlanFileName: pagingViewModel.selectedPlanFileName(),
                        PlanDescr: $("#txtLocationDescr")[0].value,
                        PlanSiteID: $("#ddlLocationSiteID")[0].value,
                        PlanImage: getBase64Data($("#imgPlanImage")[0].src)
                    }, planUpd);
                } else {
                    planUpd(-3);
                }

            }
        }

        function planUpd(result) {
            ret = result;

            if (ret > 0) {
                savedImageId = ret;
                updateItem();
            }
            else if (ret == -3) {
                savedImageId = pagingViewModel.selected().LocationPlanID;
                updateItem();
            }
            else if (ret == -2)
                bootbox.alert("File non valido o risoluzione troppo alta");
            else
                $.alert(msgDataUpdateError);
            //    pagingPageNumber--;
            //    getNextPage();
        }

        function getPlanImg(result) {

            if (result == -1)
                return;

            pagingViewModel.selectedPlanFileName(result[0].PlanFileName);
            imgData = result[0].PlanImage;

            if (pagingViewModel.selectedPlanFileName().indexOf(".svg") > -1)
                $("#imgPlanImage")[0].src = 'data:image/svg+xml;base64,' + imgData;
            else
                $("#imgPlanImage")[0].src = 'data:image;base64,' + imgData;
        }


        function btnOnConfirm() {
            //var selTenants = getSelectedTenants();
            var msg = "", item;

            if ($("#txtLocationName")[0].value == "") {
                msg = "§§MSG/SELECT_LOC";
                item = $("#txtLocationName")[0];
            }
            else if ($("#ddlLocationSiteID")[0].value == "") {
                msg = "§§MSG/SELECT_SITE";
                item = $("#ddlLocationSiteID")[0];
            }
            //else if ($("#imgPlanImage")[0].src.length < 128) {
            //    msg = "§§MSG/SELECT_IMG";
            //    item = $("#files")[0];
            //}
            //else if ($("#files")[0].value != "" && !imgOk) {
            //    msg = "§§MSG/IMG_ERROR";
            //    item = $("#files")[0];
            //}

            //else if (selTenants.length == 0) {
            //    msg = "§§MSG/NO_TENANTS";
            //    item = $("#ddlUserTenantID")[0];
            //}

            if (msg != "")
                bootbox.alert(msg, function (result) { setTimeout(function () { item.focus() }, 100); });
            else
                updatePlan();
            //updateItem();
        }

        function btnOnDelete() {
            bootbox.confirm(msgItemDeleteConfirm, function (result) {
                if (result)
                    _api("GetInt", "Location", "LocationDel", selectedID(), itemUpd);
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

        function onSiteSearch() {
            bootbox.prompt({
                title: msgItemFind,
                value: searchSiteText,
                callback: function (result) {
                    result != null ? $("#searchSiteText_Reset").css("display", "inline") : $("#searchSiteText_Reset").css("display", "none");
                    searchSiteText = result;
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
                $("#divTotale")[0].style.visibility = "visible";
                $("#numRecTotale").text(result.length + "/" + result[0].TotalCount);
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
            _api("GetList", "Location", "LocationAdminGet", "0/0/0/0/" + pagingPageNumber + "/" + pagingPageSize + "/" + searchText, getItem);
        }

        function getPrevPage() {
            pagingPageNumber--;
            _api("GetList", "Location", "LocationAdminGet", "0/0/0/0/" + pagingPageNumber + "/" + pagingPageSize + "/" + searchText, getItem);
        }

        function getSite(result) {
            sites = result;
        }

        function getPlan(result) {
            plans = result;
        }

        function getParentLocation(result) {
            parentLocations = result;
        }

        function getView(result) {
            views = result;
        }

        function getTenant(result) {
            tenants = result;
        }

        function dataGet() {
            _api("getList", "Site", "SiteGet", "0/NULL/NULL/NULL/NULL/0/0", getSite);
            _api("getList", "Plan", "PlanGet", "0/0/0/0/NULL/NULL", getPlan);
            _api("GetList", "Location", "LocationGet", "0/0/0/0/0/0/NULL", getParentLocation);
            _api("GetList", "View", "ViewGet", "0/0/0/NULL/0", getView);
            _api("getList", "Tenant", "TenantGet", "0/NULL/0/0", getTenant);
        }

        var currPlanFileName;

        function onFileSelect(evt) {
            var files = evt.target.files;

            for (var i = 0, f; f = files[i]; i++) {

                if (!f.type.match('image.*')) {

                    imgOk = false;
                    continue;
                }

                var reader = new FileReader();

                currPlanFileName = f.name;

                reader.onload = (function (theFile) {
                    return function (e) {
                        var image = new Image();
                        image.src = e.target.result;
                        pagingViewModel.selectedPlanFileName(currPlanFileName);

                        //salto i controlli per supportare le immagini SVG
                        if (image.width > maxImageWidth || image.height > maxImageWidth) {
                            bootbox.alert("§§MSG/IMG_WIDTH " + maxImageWidth + " pixels.");
                            return;
                        }
                        if (e.loaded / 1000000 > maxImageSize) {
                            bootbox.alert("§§MSG/IMG_SIZE " + maxImageSize + "MB.");
                            return;
                        }

                        $("#imgPlanImage")[0].src = e.target.result;
                        imgOk = true;
                    };
                })(f);

                reader.readAsDataURL(f);
            }
        }

        var isUpdating = false;

        $(document).ready(function () {

            dataGet();

            $(document).ajaxStop(function () {
                $(this).unbind("ajaxStop");

                buildVmEval =   "self.Site = ko.observableArray(" + JSON.stringify(sites) + ");" +
                                "self.Plan = ko.observableArray(" + JSON.stringify(plans) + ");" +
                                "self.View = ko.observableArray(" + JSON.stringify(views) + ");" +
                                "self.selectedPlanFileName = ko.observable();" +
                                "self.ParentLocation = ko.observableArray(" + JSON.stringify(parentLocations) + ");" +
                                "self.selectedSiteID = ko.observable();" +
                                "self.selectedViewID = ko.observable();" +
                                "self.selectedParentLocationID = ko.observable();" +
                                "self.selectedTenantID = ko.observable();" +
                                "self.Tenants = ko.observableArray(" + JSON.stringify(tenants) + ");" +
                                "self.filteredPlans = ko.computed(function () {" +
                                    "if (!self.selectedSiteID())" +
                                        "return self.Plan();" +
                                    "return ko.utils.arrayFilter(self.Plan(), function (x) {" +
                                    "return (x.PlanSiteID === self.selectedSiteID());" +
                                "});}, this);" +
                                "self.filteredSites = ko.computed(function () {" +
                                    "if (!self.selectedTenantID())" +
                                        "return self.Site();" +
                                    "return ko.utils.arrayFilter(self.Site(), function (x) {" +
                                    "return (x.SiteTenantID === self.selectedTenantID());" +
                                "});}, this);" +
                                "self.filteredLocations = ko.computed(function () {" +
                                    "if (!self.selected() || !self.selectedSiteID())" +
                                        "return [];" +
                                     "return ko.utils.arrayFilter(self.ParentLocation(), function (x) {" +
                                     "return (x.LocationSiteID === self.selectedSiteID()) && (x.LocationID !== self.selected().LocationID);" +
                                "});}, this);";


                pagingPageSize = pageSize;
                getNextPage();
                setDefaultFocus();

                $("#files")[0].addEventListener('change', onFileSelect, false);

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

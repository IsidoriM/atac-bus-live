var items, tenants, siteSubtype;
var pageSize = 14;
var imgOk = false;
var searchText = null;
var searchRegionText = null;
var searchProvinceText = null;
var siteTenants;
var city;

//RDD search
var searchFilterDeafult = {
    "searchText": null,
    "searchRegionText": null,
    "searchProvinceText": null
};
function searchFilterDeafultReset(elem, param) {
    eval(param + "=" + searchFilterDeafult[param]);
    $(elem).css("display", "none");
    pagingPageNumber = 0;
    getNextPage();
}

var buildVmEval;

document.getElementById("paging-control").innerHTML = pagingControlStr;

function btnOnSetPosition() {
    _apiSetCurrentSiteInfo(null);
    _setCurrentSiteID(-1);
    window.open("Default.aspx?" + "id=" + selectedID(), "_blank");
}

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
    return typeof item.SiteID == "function" ? item.SiteID() : item.SiteID;
}

function setDefaultFocus() {
    setTimeout(function () { $("#txtSiteName")[0].focus() }, 100);
}

function setNewItemMode() {
    pagingViewModel.select(-1, null);

    $("#txtSiteName")[0].value = "";
    $("#txtSiteDescr")[0].value = "";
    $("#btnNew")[0].style.visibility = "hidden";
    $("#btnConfirm")[0].value = "§§BTN/CREATE";
    $("#btnDelete")[0].className = "formButtonDisabled";
    $("#btnSetPosition")[0].className = "formButtonDisabled";
    $("#ddlSiteSubtypeID")[0].selectedIndex = 0;
    pagingViewModel.selectedSiteCityID._manualChange = false;
    pagingViewModel.selectedSiteCityID(0);
    pagingViewModel.selectedSiteCityID._manualChange = true;
    pagingViewModel.selectedSubtypeID(0);
    setDefaultFocus();
}

function onSelectionChanged() {
    if (selectedID() != null) {
        $("#btnNew")[0].style.visibility = "visible";
        $("#btnConfirm")[0].value = "§§BTN/SAVE";
        $("#btnDelete")[0].className = "formButton";
        $("#btnSetPosition")[0].className = "formButton";
        siteTenantGet();
        pagingViewModel.selectedSiteCityID._manualChange = false;
        pagingViewModel.selectedSiteCityID(pagingViewModel.selected().SiteCityID);
        pagingViewModel.selectedSiteCityID._manualChange = true;
        pagingViewModel.selectedSubtypeID(pagingViewModel.selected().SiteSubtypeID);
    }
}

function btnOnNew() {
    setNewItemMode();
}

function updateItem() {
    _api("GetIntObj", "Site", "SiteUpd", {
        SiteID: selectedID(),
        SiteName: $("#txtSiteName")[0].value,
        SiteDescr: $("#txtSiteDescr")[0].value,
        SiteLatitude: $("#txtSiteLatitude")[0].value,
        SiteLongitude: $("#txtSiteLongitude")[0].value,
        SiteCityID: pagingViewModel.selectedSiteCityID(),
        SiteSubtypeID: pagingViewModel.selectedSubtypeID()
    }, itemUpd);
}

function btnOnConfirm() {
    var msg = "", item;

    if ($("#txtSiteName")[0].value == "") {
        msg = "§§MSG/SELECT_NAME";
        item = $("#txtSiteName")[0];
    }
    else if (!pagingViewModel.selectedSubtypeID()) {
        msg = "§§MSG/SELECT_SUBTYPE";
        item = $("#ddlSiteSubtypeID")[0];
    }
    else if (!pagingViewModel.selectedSiteCityID()) {
        msg = "§§MSG/SELECT_CITY";
        item = $("#ddlSiteCity")[0];
    }

    if (msg != "")
        bootbox.alert(msg, function (result) { setTimeout(function () { item.focus() }, 100); });
    else
        updateItem();
}

function btnOnDelete() {
    bootbox.confirm("§§MSG/DELETE", function (result) {
        if (result)
            _api("GetInt", "Site", "SiteDel", selectedID(), itemUpd);
    });
}

function onSearch() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchText,
        callback: function (result) {
            debugger
            result != null ? $("#searchText_Reset").css("display", "inline") : $("#searchText_Reset").css("display", "none");
            searchText = result;
            pagingPageNumber = 0;
            getNextPage();
        }
    });
}

function onRegionSearch() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchRegionText,
        callback: function (result) {
            result != null ? $("#searchRegionText_Reset").css("display", "inline") : $("#searchRegionText_Reset").css("display", "none");
            searchRegionText = result;
            pagingPageNumber = 0;
            getNextPage();
        }
    });
}

function onProvinceSearch() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchProvinceText,
        callback: function (result) {
            result != null ? $("#searchProvinceText_Reset").css("display", "inline") : $("#searchProvinceText_Reset").css("display", "none");
            searchProvinceText = result;
            pagingPageNumber = 0;
            getNextPage();
        }
    });
}

function getItem(result) {
    if (result.length == 0) {
        $.alert(msgItemNotFound, { type: 'info' });
        $("#numRecTotale").text("0/0");
    }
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

    var orderBy = "NULL";

    if (pagingViewModel)
        orderBy = pagingViewModel.OrderBy();

    _api("GetList", "Site", "SiteGet", "0/" + searchText + "/" + searchProvinceText + "/" + searchRegionText + "/" + orderBy + "/" + pagingPageNumber + "/" + pagingPageSize, getItem);
}

function getPrevPage() {
    pagingPageNumber--;
    _api("GetList", "Site", "SiteGet", "0/" + searchText + "/" + searchProvinceText + "/" + searchRegionText + "/NULL/" + pagingPageNumber + "/" + pagingPageSize, getItem);
}

function getTenant(result) {
    tenants = result;
}

function getCity(result) {
    city = result;
}

function getSiteSubtype(result) {
    siteSubtype = result;
}

function dataGet() {
    _api("getList", "Tenant", "TenantGet", "0/NULL/0/0", getTenant);
    _api("getList", "City", "CityGet", "", getCity);
    _api("getList", "Site", "SiteSubtypeGet", "", getSiteSubtype);
}

function getSiteTenant(result) {
    if (result == -1)
        return;

    siteTenants = result.map(function (s) { return s.TenantID; });
    ko.mapping.fromJS(siteTenants, {}, pagingViewModel.SiteTenants);
}

function siteTenantGet() {
    _api("getList", "Site", "SiteTenantGet", selectedID(), getSiteTenant);
}

var mapLocation;
var dialogMapLocation;
function openMapSelectLatLong() {
    var cLat = $("#txtSiteLatitude").val();
    var cLng = $("#txtSiteLongitude").val();
    var t = '<table><tr><td>§§MODAL/MAP_LAT</td><td><input type="button" class="formButton" id="modal_map_lat" value="' + cLat + '" /></td><td>§§MODAL/MAP_LONG</td><td><input type="button" class="formButton" id="modal_map_lng" value="' + cLng + '" /></td></tr></table>';
    dialogMapLocation = bootbox.dialog({
        title: '§§MODAL/MAP_TITLE',
        message: '<div>' + t + '</div><div id="locationLatLongMap" class="modal-map-content"></div>',
        className: "modal-map",
        buttons: {
            cancel: {
                callback: function () {
                }
            },
            ok: {
                callback: function () {
                    $("#txtSiteLatitude").val(document.getElementById('modal_map_lat').value);
                    $("#txtSiteLongitude").val(document.getElementById('modal_map_lng').value);
                }
            }
        }
    });
    mapLocation = L.map('locationLatLongMap').setView([cLat, cLng], 7);
    var marker = L.marker([cLat, cLng], {
        draggable: true
    }).addTo(mapLocation);

    var bounds = new L.LatLngBounds(new L.LatLng(40, 7), new L.LatLng(55, 10));
    var l = L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
        attribution: '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors'
    });
    mapLocation.addLayer(l).fitBounds(bounds);
    L.control.coordinates({
        useLatLngOrder: true
    }).addTo(mapLocation);
    mapLocation.setView([cLat, cLng], 7);

    marker.on('dragend', function (e) {
        document.getElementById('modal_map_lat').value = Number.parseFloat(marker.getLatLng().lat).toFixed(4);
        document.getElementById('modal_map_lng').value = Number.parseFloat(marker.getLatLng().lng).toFixed(4);
    });

    //mapLocation.on('click', function (e) {
    //    //alert(e.latlng.lat + " " + e.latlng.lng);
    //    selectLatLong(e.latlng.lat, e.latlng.lng);
    //});

    dialogMapLocation.on('shown.bs.modal', function () {
        setTimeout(function () {
            mapLocation.invalidateSize();
        }, 10);
    });
}

$('#ddlSiteCity').on('keydown', function (event) {
    if (event.key === "Tab")
        return;

    // resetta l'ID della città selezionata
    pagingViewModel.selectedSiteCityID(0);

    $('#txtSiteLatitude').val("");
    $('#txtSiteLongitude').val("");
});

function updateFields(selectedCity) {
    if (selectedCity) {
        console.log("COORDINATE");
        $('#txtSiteLatitude').val(selectedCity.CityLatitude);
        $('#txtSiteLongitude').val(selectedCity.CityLongitude);
    }
}

$(document).ready(function () {
    $(document).ready(function () {

        dataGet();

        $(document).ajaxStop(function () {
            $(this).unbind("ajaxStop");
            buildVmEval =   "self.Tenants = ko.observableArray(" + JSON.stringify(tenants) + ");" +
                            "self.City = ko.observableArray(" + JSON.stringify(city) + ");" +
                            "self.Subtype = ko.observableArray(" + JSON.stringify(siteSubtype) + ");" +
                            "self.selectedSiteCityID = ko.observable();" +
                            "self.selectedSubtypeID = ko.observable();" +
                            OrderByBinding("SiteName") +
                            "self.selectedSiteCityID.subscribe(function(newValue) {" +
                                "var selectedCity = self.City().find(function(city) {" +
                                    "return city.CityID === newValue;" +
                                "});" +
                                "if (self.selectedSiteCityID._manualChange) " +
                                    "updateFields(selectedCity);" +
                            "});";

            pagingPageSize = pageSize;
            getNextPage();
            setDefaultFocus();
        });
    });
});
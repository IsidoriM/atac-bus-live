var items;
var params = {};
var pageSize = 20;
var loadingDetails = true;
var lastChange = null;
var currentDeviceID = 0;
var serialNumbTimer = null;
var deviceNameTimer = null;

var attribObj = function () {
    this.attrib = null;
    this.tagID = "";
};

document.getElementById("paging-control").innerHTML = pagingControlStr;

function goToDevicePage() {
    window.location.href = "ConfigDevice.aspx?id=" + selectedID();
}

function selectedID() {
    var item = pagingViewModel.selected();
    if (item == null) return null;
    return typeof item.DeviceID == "function" ? item.DeviceID() : item.DeviceID;
}

function onSelectionChanged() {
    if (selectedID() != null)
        currentDeviceID = pagingViewModel.pagingViewModel.selected().DeviceID;
}

function getItem(result) {

    items = result;

    if (typeof result[0] == "undefined")
        updatePagingCustom(0, 0, items, onSelectionChanged);
    else {
        if (pagingPageNumber > result[0].TotalPages)
            pagingPageNumber--;

        contextMenuInit();
        updatePagingCustom(result[0].TotalCount, result[0].TotalPages, items, onSelectionChanged);
    }

    $('#spnItemsCount')[0].innerHTML = "<strong>" + (items.length ? items[0].TotalCount : 0) + "</strong> §§MSG/COUNT";

    if (loadingDetails)
        getData();
}

function pdfExport() {

    if ($.cookie("defaultLocationID")) {
        bootbox.alert("La funzionalità è attivabile solo da pc desktop");
        return;
    }

    var names = {};
    if ($("#ddlSiteID").length) names.SiteName = $("#ddlSiteID option:selected").text();
    if ($("#ddlLocationID").length) names.LocationName = $("#ddlLocationID option:selected").text();
    if ($("#ddlDeviceTypeID").length) names.DeviceTypeName = $("#ddlDeviceTypeID option:selected").text();
    if ($("#ddlDeviceBrandID").length) names.BrandName = $("#ddlDeviceBrandID option:selected").text();
    if ($("#ddlDeviceModelID").length) names.ModelName = $("#ddlDeviceModelID option:selected").text();
    if ($("#txtSerialNumb").length) names.SerialNumb = $("#txtSerialNumb")[0].value;
    if ($("#txtDeviceName").length) names.DeviceName = $("#txtDeviceName")[0].value;
    window.open('Asset.aspx?par=' + JSON.stringify(params) + "&nms=" + JSON.stringify(names) + "&format=pdf", '_blank');
}

function csvExport() {

    if ($.cookie("defaultLocationID")) {
        bootbox.alert("La funzionalità è attivabile solo da pc desktop");
        return;
    }

    var names = {};
    if ($("#ddlSiteID").length) names.SiteName = $("#ddlSiteID option:selected").text();
    if ($("#ddlLocationID").length) names.LocationName = $("#ddlLocationID option:selected").text();
    if ($("#ddlDeviceTypeID").length) names.DeviceTypeName = $("#ddlDeviceTypeID option:selected").text();
    if ($("#ddlDeviceBrandID").length) names.BrandName = $("#ddlDeviceBrandID option:selected").text();
    if ($("#ddlDeviceModelID").length) names.ModelName = $("#ddlDeviceModelID option:selected").text();
    if ($("#txtSerialNumb").length) names.SerialNumb = $("#txtSerialNumb")[0].value;
    if ($("#txtDeviceName").length) names.DeviceName = $("#txtDeviceName")[0].value;
    window.open('Asset.aspx?par=' + JSON.stringify(params) + "&nms=" + JSON.stringify(names) + "&format=csv", '_blank');
}

function xlsExport() {

    if ($.cookie("defaultLocationID")) {
        bootbox.alert("La funzionalità è attivabile solo da pc desktop");
        return;
    }

    var names = {};
    if ($("#ddlSiteID").length) names.SiteName = $("#ddlSiteID option:selected").text();
    if ($("#ddlLocationID").length) names.LocationName = $("#ddlLocationID option:selected").text();
    if ($("#ddlDeviceTypeID").length) names.DeviceTypeName = $("#ddlDeviceTypeID option:selected").text();
    if ($("#ddlDeviceBrandID").length) names.BrandName = $("#ddlDeviceBrandID option:selected").text();
    if ($("#ddlDeviceModelID").length) names.ModelName = $("#ddlDeviceModelID option:selected").text();
    if ($("#txtSerialNumb").length) names.SerialNumb = $("#txtSerialNumb")[0].value;
    if ($("#txtDeviceName").length) names.DeviceName = $("#txtDeviceName")[0].value;
    window.open('Asset.aspx?par=' + JSON.stringify(params) + "&nms=" + JSON.stringify(names) + "&format=xls", '_blank');
}

function getDevices() {

    if (pagingViewModel) {
        params.SiteID = pagingViewModel.selectedSiteID() ? pagingViewModel.selectedSiteID() : 0;
        params.LocationID = pagingViewModel.selectedLocationID() ? pagingViewModel.selectedLocationID() : 0;
        params.ClassID = pagingViewModel.selectedClassID() ? pagingViewModel.selectedClassID() : 0;
        params.DeviceBrandID = pagingViewModel.selectedDeviceBrandID() ? pagingViewModel.selectedDeviceBrandID() : 0;
        params.DeviceTypeID = pagingViewModel.selectedDeviceTypeID() ? pagingViewModel.selectedDeviceTypeID() : 0;
        params.DeviceModelID = pagingViewModel.selectedDeviceModelID() ? pagingViewModel.selectedDeviceModelID() : 0;
        params.DeviceName = pagingViewModel.selectedDeviceName() ? "'" + pagingViewModel.selectedDeviceName() + "'" : "NULL";
        params.DeviceSerialNumb = pagingViewModel.selectedDeviceSerialNumb() ? pagingViewModel.selectedDeviceSerialNumb() : "NULL";
    }
    else {
        params.SiteID = 0;
        params.ClassID = getParam("c") ? getParam("c") : 0;
        params.LocationID = getParam("l") ? getParam("l") : 0;;
        params.DeviceBrandID = 0;
        params.DeviceTypeID = 0;
        params.DeviceModelID = 0;
        params.DeviceName = "NULL";
        params.DeviceSerialNumb = "NULL";
    }

    _api("GetList",
            "Device",
            "DeviceGet",
            "0/" +
            params.ClassID + "/" +
            params.SiteID + "/" +
            params.LocationID + "/" +
            params.DeviceBrandID + "/" +
            params.DeviceTypeID + "/" +
            params.DeviceModelID + "/" +
            params.DeviceName + "/" +
            "NULL/" +
            params.DeviceSerialNumb + "/" +
            pagingPageNumber + "/" +
            pagingPageSize,
            getItem);
}

function getNextPage() {
    pagingPageNumber++;
    getDevices();
}

function getPrevPage() {
    pagingPageNumber--;
    getDevices();
}

function formChanged() {
    pagingPageNumber = 0;
    getNextPage();
    lastChange = new Date();
}

$(document).on('change', "#divAssetForm", function () {
    if (!loadingDetails && (!lastChange || (new Date()) - lastChange > 600)) {
        formChanged();
    }
});

$(document).on('input', "#txtSerialNumb", function () {
    if (serialNumbTimer) clearTimeout(serialNumbTimer);
    serialNumbTimer = setTimeout(function () {
        formChanged();
    }, 700)
});

$(document).on('input', "#txtDeviceName", function () {
    if (deviceNameTimer) clearTimeout(deviceNameTimer);
    deviceNameTimer = setTimeout(function () {
        formChanged();
    }, 700)
});

function getLocation(result) { ko.mapping.fromJS(result, {}, pagingViewModel.locations); }
function getDeviceModel(result) { ko.mapping.fromJS(result, {}, pagingViewModel.models); }
function getDeviceType(result) { ko.mapping.fromJS(result, {}, pagingViewModel.deviceTypes); }
function getSite(result) { ko.mapping.fromJS(result, {}, pagingViewModel.sites); }
function getDeviceBrand(result) { ko.mapping.fromJS(result, {}, pagingViewModel.deviceBrands); }

function getData() {
    _api("GetList", "Site", "SiteGet", "0/NULL/NULL/NULL/NULL/0/0", getSite);
    _api("GetList", "Location", "LocationGet", "0/0/0/0/0/0/NULL", getLocation);
    _api("GetList", "DeviceModel", "DeviceModelGet", "0/0/0/NULL", getDeviceModel);
    _api("GetList", "DeviceType", "DeviceTypeGet", "0/0/0/NULL", getDeviceType);
    _api("GetList", "DeviceBrand", "DeviceBrandGet", "0/0/0/NULL", getDeviceBrand);

    $(document).ajaxStop(function () {
        $(this).unbind("ajaxStop");
        loadingDetails = false;
        $("#divAssetForm")[0].style.visibility = "visible";
    });
}

function updatePagingCustom(totalCount, totalPages, data, selectionChanged) {
    pagingTotalCount = totalCount;
    pagingTotalPages = totalPages;
    pagingOnselectionChanged = selectionChanged;

    if (!pagingInitDone) {
        pagingData = data;
        pagingViewModel = buildPagingViewModel(data);

        pagingViewModel.locations = ko.observableArray([]);
        pagingViewModel.models = ko.observableArray([]);
        pagingViewModel.deviceTypes = ko.observableArray([]);
        pagingViewModel.sites = ko.observableArray([]);
        pagingViewModel.deviceBrands = ko.observableArray([]);

        pagingViewModel.deviceClass = self.DeviceClass = ko.observableArray([{ DeviceClassID: 1, DeviceClassName: 'Apparato' },
                                                                            { DeviceClassID: 2, DeviceClassName: 'Sensore' },
                                                                            { DeviceClassID: 3, DeviceClassName: 'PML' }]);

        self.selectedLocationID = getParam("l") ? ko.observable(getParam("l")) : ko.observable();
        self.selectedSiteID = ko.observable();
        self.selectedDeviceTypeID = ko.observable();
        self.selectedDeviceModelID = ko.observable();
        self.selectedDeviceBrandID = ko.observable();
        self.selectedDeviceSerialNumb = ko.observable();
        self.selectedDeviceName = ko.observable();
        self.selectedClassID = getParam("c") ? ko.observable(getParam("c")) : ko.observable();
        self.menu = contextMenu();

        pagingViewModel.filteredDeviceTypes = ko.computed(function () {
            if (!self.selectedClassID())
                return self.deviceTypes();

            return ko.utils.arrayFilter(self.deviceTypes(), function (x) {
                return (x.DeviceTypeDeviceClassID() === self.selectedClassID());
            });
        }, this);

        pagingViewModel.filteredLocations = ko.computed(function () {
            if (!self.selectedSiteID())
                return self.locations();

            return ko.utils.arrayFilter(self.locations(), function (x) {
                return (x.LocationSiteID() === self.selectedSiteID());
            });
        }, this);

        pagingViewModel.filteredModels = ko.computed(function () {
            return ko.utils.arrayFilter(self.models(), function (x) {
                return ((!self.selectedDeviceTypeID() || x.DeviceModelDeviceTypeID() === self.selectedDeviceTypeID()) &&
                        (!self.selectedDeviceBrandID() || x.DeviceModelDeviceBrandID() === self.selectedDeviceBrandID()));
            });
        }, this);

        self.deviceImage = function (iconID) {
            if (iconID > 0)
                return "url(data:image;base64," + _icons[iconID].IconImg + ")";
            else
                return "";
        };

        ko.applyBindings({ paging: pagingViewModel }, $("#tblPaging")[0]);
        ko.applyBindings({ paging: pagingViewModel }, $("#tblMenu")[0]);
        pagingInitDone = true;
    }
    else {
        pagingData = data;
        pagingViewModel.page(pagingData);

        if (pagingPageNumber == 1)
            pagingPageOffset = 0;

        pagingViewModel.pageIndex(pagingPageNumber - 1);
        pagingViewModel.update.valueHasMutated();
    }
}

function contextMenu() {

    return function (index) {

        var menuList = [];

        menuList.push({
            text: '§§MENU/SHOW_PLAN',
            action: function () {
                window.open("ViewLocation.aspx?" +
                            "id=" + items[index].DeviceLocationID + "&" +
                            "devID=" + items[index].DeviceID,
                            "_blank");
            }
        });

        menuList.push({
            text: '§§MENU/SHOW_ANAG',
            action: function () {
                window.open('ConfigDevice.aspx?id=' + items[index].DeviceID, 'name');
            }
        });

        menuList.push({
            text: '§§MENU/CANCEL',
            action: function () { }
        });

        if (menuList.length > 0)
            return menuList;
    };
}

function onAlarmTableEnter(deviceID, locationID, siteID, deviceClassID) {
    if (deviceClassID != 3) {
        if (siteID != _currentSiteID()) {
            _setCurrentSiteID(siteID);
            ticketDataGet();
        }

        window.location = "ViewLocation.aspx?" + "id=" + locationID + "&" + "devID=" + deviceID;
    }
}

$(document).ready(function () {

    //if (_currentSiteID() == -1)
    //    document.location = "Default.aspx";

    $(document).ajaxStop(function () {
        $(this).unbind("ajaxStop");

        $('#divLocationAlarms').append($('<div style="height:100%"/>').load('controls/alarmTable.html?' + $.cookie("Version"), function () {
            alarmTableInit(onAlarmTableEnter);
        }));

        pagingPageSize = pageSize;
        getNextPage();
    });
});
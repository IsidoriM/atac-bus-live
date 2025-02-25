var items;
var params = {};
var pageSize = 24;
var loadingDetails = true;
var lastChange = null;
var currentDeviceID = 0;
var ticketIDTimer = null;

var attribObj = function () {
    this.attrib = null;
    this.tagID = "";
};

document.getElementById("paging-control").innerHTML = pagingControlStr;

$(document).on('change', "#txtDtStart", function (e) {
    if (dateFormat($("#txtDtStart")[0].value, dateFormatString)) { getUserLog(); return; }
    bootbox.alert("§§MSG/WRONG_START_DATE",
                    function (result) {
                        setTimeout(function () { $("#txtDtStart")[0].focus() }, 100);
                    });
});

$(document).on('change', "#txtDtEnd", function (e) {
    if (dateFormat($("#txtDtEnd")[0].value, dateFormatString)) { getUserLog(); return; }
    bootbox.alert("§§MSG/WRONG_END_DATE",
                    function (result) {
                        setTimeout(function () { $("#txtDtEnd")[0].focus() }, 100);
                    });
});

$(document).on('input', "#txtTicketID", function () {
    if (ticketIDTimer) clearTimeout(ticketIDTimer);
    ticketIDTimer = setTimeout(function () {
        getUserLog();
    }, 700)
});

function dtStartChanged(ev) {
    $(this).datepicker("hide");
    if (typeof ev.date == "undefined") return;
    $(this)[0].value = ">>";
    $("#txtDtStart")[0].value = ev.date.formatDate(dateFormatString);
    getUserLog();
}

function dtEndChanged(ev) {
    $(this).datepicker("hide");
    if (typeof ev.date == "undefined") return;
    $(this)[0].value = ">>";
    $("#txtDtEnd")[0].value = ev.date.formatDate(dateFormatString);
    getUserLog();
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

        updatePagingCustom(result[0].TotalCount, result[0].TotalPages, items, onSelectionChanged);
    }

    $('#spnItemsCount')[0].innerHTML = "<strong>" + (items.length ? items[0].TotalCount : 0) + "</strong> eventi trovati";

    if (loadingDetails)
        getData();

    pagingViewModel.isLoading(false);
}

function pdfExport() {

    if ($.cookie("defaultLocationID")) {
        bootbox.alert("La funzionalità è attivabile solo da pc desktop");
        return;
    }

    var names = {};
    if ($("#ddlSiteID").length) names.SiteName = $("#ddlSiteID option:selected").text();
    if ($("#ddlLocationID").length) names.LocationName = $("#ddlLocationID option:selected").text();
    if ($("#txtDeviceName").length) names.DeviceName = $("#txtDeviceName")[0].value;
    if ($("#ddlUserID").length) names.UserName = $("#ddlUserID option:selected").text();
    window.open('UserLog.aspx?par=' + JSON.stringify(params) + "&nms=" + JSON.stringify(names) + "&format=pdf", '_blank');
}

function csvExport() {

    if ($.cookie("defaultLocationID")) {
        bootbox.alert("La funzionalità è attivabile solo da pc desktop");
        return;
    }

    var names = {};
    if ($("#ddlSiteID").length) names.SiteName = $("#ddlSiteID option:selected").text();
    if ($("#ddlLocationID").length) names.LocationName = $("#ddlLocationID option:selected").text();
    if ($("#txtDeviceName").length) names.DeviceName = $("#txtDeviceName")[0].value;
    if ($("#ddlUserID").length) names.UserName = $("#ddlUserID option:selected").text();
    window.open('UserLog.aspx?par=' + JSON.stringify(params) + "&nms=" + JSON.stringify(names) + "&format=csv", '_blank');
}

function xlsExport() {

    if ($.cookie("defaultLocationID")) {
        bootbox.alert("La funzionalità è attivabile solo da pc desktop");
        return;
    }

    var names = {};
    if ($("#ddlSiteID").length) names.SiteName = $("#ddlSiteID option:selected").text();
    if ($("#ddlLocationID").length) names.LocationName = $("#ddlLocationID option:selected").text();
    if ($("#txtDeviceName").length) names.DeviceName = $("#txtDeviceName")[0].value;
    if ($("#ddlUserID").length) names.UserName = $("#ddlUserID option:selected").text();
    window.open('UserLog.aspx?par=' + JSON.stringify(params) + "&nms=" + JSON.stringify(names) + "&format=xls", '_blank');
}

function getUserLog() {
    if (pagingViewModel) pagingViewModel.isLoading(true);
    params = { PageNumber: pagingPageNumber, PageSize: pageSize };

    if (pagingViewModel) {

        params.mode = pagingViewModel.selectedModeID() ? pagingViewModel.selectedModeID() : 0;
        params.SiteID = pagingViewModel.selectedSiteID() ? pagingViewModel.selectedSiteID() : 0;
        params.LocationID = pagingViewModel.selectedLocationID() ? pagingViewModel.selectedLocationID() : 0;
        params.AttribID = pagingViewModel.selectedAttribID() ? pagingViewModel.selectedAttribID() : 0;
        params.TicketID = pagingViewModel.selectedTicketID() ? pagingViewModel.selectedTicketID() : 0;
        params.LogUserID = pagingViewModel.selectedUserID() ? pagingViewModel.selectedUserID() : 0;
        params.DeviceID = pagingViewModel.selectedDeviceID() ? pagingViewModel.selectedDeviceID() : 0;
    }
    else {

        params.mode = 0;
        params.SiteID = 0;
        params.LocationID = 0;
        params.AttribID = 0;
        params.TicketID = 0;
        params.LogUserID = 0;
        params.DeviceID = 0;
    }

    if ($("#txtDtStart")[0].value) params.DateFrom = dateFormat($("#txtDtStart")[0].value, dateFormatString);
    if ($("#txtDtEnd")[0].value) params.DateTo = dateFormat($("#txtDtEnd")[0].value, dateFormatString);

    //params.DateFrom = "NULL";
    //params.DateTo = "NULL";

    _api("GetListObj",
            "UserLog",
            "UserLogGet",
            params,
            getItem);
}

function getNextPage() {
    pagingPageNumber++;
    getUserLog();
}

function getPrevPage() {
    pagingPageNumber--;
    getUserLog();
}

function formChanged() {
    pagingPageNumber = 0;
    getNextPage();
    lastChange = new Date();
}

$(document).on('change', "#divUserLogForm", function (e) {
    if (!loadingDetails && (!lastChange || (new Date()) - lastChange > 600)) {

        if (e.target.id == "txtDtStart" || e.target.id == "txtDtEnd" ||
            e.target.id == "btnDtStart" || e.target.id == "btnDtEnd" ||
            e.target.id == "txtDeviceID")
            return;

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
function getSite(result) { ko.mapping.fromJS(result, {}, pagingViewModel.sites); }
function getDevice(result) { ko.mapping.fromJS(result, {}, pagingViewModel.devices); }
function getUser(result) { ko.mapping.fromJS(result, {}, pagingViewModel.users); }

function getAttrib(result) {
    ko.mapping.fromJS(result.filter(function (x) {
        return x.AttribMultiAttribID > 0
    }), {}, pagingViewModel.attribs);
}

function getData() {
    $(this).unbind("ajaxStop");
    _api("GetList", "Site", "SiteGet", "0/NULL/NULL/NULL/NULL/0/0", getSite);
    _api("GetList", "Location", "LocationGet", "0/0/0/0/0/0/NULL", getLocation);
    _api("GetList", "Device", "DeviceGet", "0/0/0/0/0/0/0/NULL/NULL/NULL/0/0", getDevice);
    _api("getList", "User", "UserGet", "0/0/0/0/0/NULL/NULL/NULL", getUser);
    _api("GetList", "AttribAssign", "AttribAssignDeviceModelGet", "0/0", getAttrib);

    $(document).ajaxStop(function () {
        $(this).unbind("ajaxStop");
        loadingDetails = false;
        $("#divUserLogForm")[0].style.visibility = "visible";
        setTimeout(function () { $('#txtDeviceID').val(selCaptionAll) }, 500);
    });
}

function updatePagingCustom(totalCount, totalPages, data, selectionChanged) {
    pagingTotalCount = totalCount;
    pagingTotalPages = totalPages;
    pagingOnselectionChanged = selectionChanged;

    if (!pagingInitDone) {
        pagingData = data;
        pagingViewModel = buildPagingViewModel(data);
        pagingViewModel.isLoading = ko.observable(false);
        pagingViewModel.locations = ko.observableArray([]);
        pagingViewModel.sites = ko.observableArray([]);
        pagingViewModel.devices = ko.observableArray([]);
        pagingViewModel.users = ko.observableArray([]);
        pagingViewModel.attribs = ko.observableArray([]);
        pagingViewModel.modes = ko.observableArray([{ ModeID: 1, ModeName: '§§MODE/DEVICE_STATUS' },
                                                    { ModeID: 2, ModeName: '§§MODE/TICKET_AND_PROCS' }]);

        pagingViewModel.selectedLocationID = getParam("l") ? ko.observable(getParam("l")) : ko.observable();
        pagingViewModel.selectedSiteID = ko.observable();
        pagingViewModel.selectedDeviceID = ko.observable();
        pagingViewModel.selectedUserID = ko.observable();
        pagingViewModel.selectedAttribID = ko.observable();
        pagingViewModel.selectedTicketID = ko.observable();
        pagingViewModel.selectedModeID = ko.observable();
        pagingViewModel.menu = contextMenu();

        self.selectedDeviceChanged = ko.computed(function () {
            var x = self.selectedDeviceID();
            if (!loadingDetails) {
                pagingPageNumber = 0;
                getNextPage();
            }
        }, this);

        pagingViewModel.filteredAttribs = ko.computed(function () {
            var attribs = pagingViewModel.attribs();

            if (!self.selectedDeviceID())
                return arrayObjDistinct(attribs, function (x) { return x.AttribID(); });

            var modelID = self.devices().filter(function (x) { return x.DeviceID() == self.selectedDeviceID(); })[0].DeviceDeviceModelID();
            var attribs = self.attribs().filter(function (x) { return x.DeviceModelID() == modelID; })
            return arrayObjDistinct(attribs, function (x) { return x.AttribID(); });

        }, this);

        pagingViewModel.filteredDevices = ko.computed(function () {

            var devs = pagingViewModel.devices();

            if (!self.selectedSiteID() &&
                !self.selectedLocationID()) {
                devs.unshift({ DeviceID: 0, DeviceName: selCaptionAll });
                return devs;
            }

            if (pagingViewModel.selectedSiteID())
                devs = devs.filter(function (x) { return x.DeviceSiteID() == self.selectedSiteID(); })

            if (pagingViewModel.selectedLocationID())
                devs = devs.filter(function (x) { return x.DeviceLocationID() == self.selectedLocationID(); })

            devs.unshift({ DeviceID: 0, DeviceName: selCaptionAll });
            return devs;

        }, this);

        pagingViewModel.filteredLocations = ko.computed(function () {
            if (!self.selectedSiteID())
                return self.locations();

            return ko.utils.arrayFilter(self.locations(), function (x) {
                return (x.LocationSiteID() === self.selectedSiteID());
            });
        }, this);

        self.deviceImage = function (iconID) {
            if (iconID > 0)
                return "url(data:image;base64," + _icons[iconID].IconImg + ")";
            else
                return "";
        };

        var _menu = function (index) {

            var menuList = [];

            menuList.push({
                text: '§§MENU/SHOW_ANAG',
                action: function () {
                    window.open("ConfigUser.aspx?id=" + items[index].UserLogUserID,
                                "_blank");
                }
            });

            menuList.push({
                text: '§§MENU/CANCEL',
                action: function () { }
            });

            if (menuList.length > 0)
                return menuList;
        };

        ko.applyBindings({ alarm: pagingViewModel }, $("#tblMenu")[0]);
        ko.applyBindings({ alarm: pagingViewModel, menu: _menu }, $("#divUser")[0]);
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
            text: '§§MENU/CONFIG',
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

    $("#txtDtStart")[0].value = getCurrentDate(-1);
    $("#txtDtEnd")[0].value = getCurrentDate();

    $("#btnDtStart").datepicker({
        format: dateFormatString,
        language: datePickerLanguage,
        autoclose: true,
        todayHighlight: true,
        toggleActive: false
    }).on('hide', dtStartChanged);

    $('#btnDtStart').click(function () {
        $('#btnDtStart').datepicker('show');
    });

    $("#btnDtEnd").datepicker({
        format: dateFormatString,
        language: datePickerLanguage,
        autoclose: true,
        todayHighlight: true,
        toggleActive: false
    }).on('hide', dtEndChanged);

    $('#btnDtEnd').click(function () {
        $('#btnDtEnd').datepicker('show');
    });

    $('#divLocationAlarms').append($('<div style="height:100%"/>').load('controls/alarmTable.html?' + $.cookie("Version"), function () {
        alarmTableInit(onAlarmTableEnter);
    }));

    pagingPageSize = pageSize;
    getNextPage();
});
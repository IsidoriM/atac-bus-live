var alarmList;
var lastParams;
var pageSize = 35;
var lastChange = null;
var pagingViewModel = null;
var locations, models, states, devices, sites,areas;
var alarmSelectedIndex = null;
var loadingDetails = true;
var blinkTime = 10000;
var tenants;

document.getElementById("paging-control").innerHTML = pagingControlStr;

function pdfExport() {
    var names = {};
    if ($("#ddlSiteID").length) names.SiteName = $("#ddlSiteID option:selected").text();
    if ($("#ddlLocationID").length) names.LocationName = $("#ddlLocationID option:selected").text();
    if ($("#txtDeviceID").length) names.DeviceName = $("#txtDeviceID")[0].value;
    if ($("#txtAcsUserID").length) names.AcsUserFullName = $("#txtAcsUserID")[0].value;
    if ($("#txtAcsBadgeID").length) names.AcsBadgeSN = $("#txtAcsBadgeID")[0].value;
    if ($("#txtAcsGateGroupID").length) names.AcsGateGroupName = $("#txtAcsGateGroupID")[0].value;
    if ($("#txtAcsCategoryID").length) names.AcsCategoryName = $("#txtAcsCategoryID")[0].value;
    if ($("#ddlAcsEventID").length) names.AcsEventName = $("#ddlAcsEventID option:selected").text();
    window.open('AccessControlLog.aspx?par=' + JSON.stringify(lastParams) + "&nms=" + JSON.stringify(names) + "&format=pdf", '_blank');
}

function csvExport() {
    var names = {};
    if ($("#ddlSiteID").length) names.SiteName = $("#ddlSiteID option:selected").text();
    if ($("#ddlLocationID").length) names.LocationName = $("#ddlLocationID option:selected").text();
    if ($("#txtDeviceID").length) names.DeviceName = $("#txtDeviceID")[0].value;
    if ($("#txtAcsUserID").length) names.AcsUserFullName = $("#txtAcsUserID")[0].value;
    if ($("#txtAcsBadgeID").length) names.AcsBadgeSN = $("#txtAcsBadgeID")[0].value;
    if ($("#txtAcsGateGroupID").length) names.AcsGateGroupName = $("#txtAcsGateGroupID")[0].value;
    if ($("#txtAcsCategoryID").length) names.AcsCategoryName = $("#txtAcsCategoryID")[0].value;
    if ($("#ddlAcsEventID").length) names.AcsEventName = $("#ddlAcsEventID option:selected").text();
    window.open('AccessControlLog.aspx?par=' + JSON.stringify(lastParams) + "&nms=" + JSON.stringify(names) + "&format=csv", '_blank');
}

function xlsExport() {
    var names = {};
    if ($("#ddlSiteID").length) names.SiteName = $("#ddlSiteID option:selected").text();
    if ($("#ddlLocationID").length) names.LocationName = $("#ddlLocationID option:selected").text();
    if ($("#txtDeviceID").length) names.DeviceName = $("#txtDeviceID")[0].value;
    if ($("#txtAcsUserID").length) names.AcsUserFullName = $("#txtAcsUserID")[0].value;
    if ($("#txtAcsBadgeID").length) names.AcsBadgeSN = $("#txtAcsBadgeID")[0].value;
    if ($("#txtAcsGateGroupID").length) names.AcsGateGroupName = $("#txtAcsGateGroupID")[0].value;
    if ($("#txtAcsCategoryID").length) names.AcsCategoryName = $("#txtAcsCategoryID")[0].value;
    if ($("#ddlAcsEventID").length) names.AcsEventName = $("#ddlAcsEventID option:selected").text();
    window.open('AccessControlLog.aspx?par=' + JSON.stringify(lastParams) + "&nms=" + JSON.stringify(names) + "&format=xls", '_blank');
}


function getLocation(result) { ko.mapping.fromJS(result, {}, pagingViewModel.locations); }
function getArea(result) { ko.mapping.fromJS(result, {}, pagingViewModel.areas); }
function getState(result) { ko.mapping.fromJS(result, {}, pagingViewModel.states); }
function getDevice(result) { ko.mapping.fromJS(result, {}, pagingViewModel.devices); }
function getSite(result) { ko.mapping.fromJS(result, {}, pagingViewModel.sites); }
function getUser(result) { ko.mapping.fromJS(result, {}, pagingViewModel.users); }
function getBadge(result) { ko.mapping.fromJS(result, {}, pagingViewModel.badges); }
function getGroup(result) { ko.mapping.fromJS(result, {}, pagingViewModel.groups); }
function getCategory(result) { ko.mapping.fromJS(result, {}, pagingViewModel.categories); }
function getEvent(result) { ko.mapping.fromJS(result, {}, pagingViewModel.events); }

function getAttrib(result) {
    ko.mapping.fromJS(result.filter(function (x) {
        return x.AttribMultiAttribID > 0
    }), {}, pagingViewModel.attribs);
}

function getData() {
    _api("GetList", "Site", "SiteUserGet", "", getSite);
    _api("GetList", "Location", "LocationUserGet", "", getLocation);
    _api("GetList", "AcsArea", "AcsAreaGet", "0/NULL/0/NULL/0/0", getArea);
    _api("GetList", "Device", "DeviceGet", "0/0/0/0/0/1018/0/NULL/NULL/NULL/0/0", getDevice);
    _api("GetList", "AcsUser", "AcsUserGet", "0/NULL/NULL/NULL/NULL/NULL/NULL/NULL/NULL/NULL/NULL/NULL/NULL/NULL/0/0/0/0", getUser);
    _api("GetList", "AcsBadge", "AcsBadgeGet", "0/NULL/NULL/NULL/0/NULL/0/0/0", getBadge);
    _api("GetList", "AcsGateGroup", "AcsGateGroupGet", "0/NULL/0/NULL/0/0", getGroup);
    _api("GetList", "AcsCategory", "AcsCategoryGet", "0/NULL/NULL/NULL/NULL/0/0", getCategory);
    _api("GetList", "AcsAccess", "AcsEventGet", "", getEvent);

    tenants = _vars.Tenants;
    ko.mapping.fromJS(tenants, {}, pagingViewModel.Tenants);

    $(document).ajaxStop(function () {
        $(this).unbind("ajaxStop");
        loadingDetails = false;
        setTimeout(function () { $('#txtDeviceID').val(selCaptionAll) }, 500);
        setTimeout(function () { $('#txtAcsUserID').val(selCaptionAll) }, 500);
        setTimeout(function () { $('#txtAcsBadgeID').val(selCaptionAll) }, 500);
        setTimeout(function () { $('#txtAcsGateGroupID').val(selCaptionAll) }, 500);
        setTimeout(function () { $('#txtAcsCategoryID').val(selCaptionAll) }, 500);
        $("#divAlarmsForm")[0].style.visibility = "visible";
    });
}

function alarmsGet(result) {

    alarmList = result;

    if (typeof result[0] == "undefined") {
        updatePagingCustom(0, 0, alarmList, onSelectionChanged);
        pagingViewModel.alarmsCount(0);
    }
    else {
        if (pagingPageNumber > result[0].TotalPages)
            pagingPageNumber--;

        updatePagingCustom(alarmList[0].TotalCount, alarmList[0].TotalPages, alarmList, onSelectionChanged);
        pagingViewModel.alarmsCount(alarmList[0].TotalCount);
    }

    pagingViewModel.isLoading(false);

    if (loadingDetails)
        getData();
}

function onSelectionChanged() {

}

function getAlarms() {
    var params = { TopPriorityOnly: true };

    if (pagingViewModel) {
        pagingViewModel.isLoading(true);
        if (pagingViewModel.selectedSiteID()) params.SiteID = self.selectedSiteID();
        if (pagingViewModel.selectedLocationID()) params.LocationID = self.selectedLocationID();
        if (pagingViewModel.selectedAreaID()) params.AcsAreaID = self.selectedAreaID();
        if (pagingViewModel.selectedDeviceID()) params.DeviceID = self.selectedDeviceID();
        if (pagingViewModel.selectedUserID()) params.AcsUserID = self.selectedUserID();
        if (pagingViewModel.selectedAcsBadgeID()) params.AcsBadgeID = self.selectedAcsBadgeID();
        if (pagingViewModel.selectedAcsGateGroupID()) params.AcsGateGroupID = self.selectedAcsGateGroupID();
        if (pagingViewModel.selectedAcsCategoryID()) params.AcsCategoryID = self.selectedAcsCategoryID();
        if (pagingViewModel.selectedAcsEventID()) params.AcsEventID = self.selectedAcsEventID();
        params.ShowAttribs = self.attribs() ? 1 : 0;
        params.Tenants = self.selectedTenants();
    }
    else {
        params.SiteID = 0;
        params.LocationID = 0;
        params.AcsAreaID = 0;
        params.DeviceID = 0;
        params.AcsUserID = 0;
        params.AcsBadgeID = 0;
        params.AcsGateGroupID = 0;
        params.AcsCategoryID = 0;
        params.AcsEventID = 0;
        params.ShowAttribs = 0;
        params.Tenants = [];
    }
    
    params.PageNumber = pagingPageNumber;
    params.PageSize = pagingPageSize;
    if ($("#txtDtStart")[0].value) params.DateFrom = dateFormat($("#txtDtStart")[0].value, dateFormatString);
    if ($("#txtDtEnd")[0].value) params.DateTo = dateFormat($("#txtDtEnd")[0].value, dateFormatString).replace("00:00:00", "23:59:59");
    _api("GetListObj", "AcsAccess", "AcsAccessGet", params, alarmsGet);

    lastParams = params;
}

$(document).on('change', "#divAlarmsForm", function (e) {
    if (!loadingDetails && (!lastChange || (new Date()) - lastChange > 500)) {

        if (!e.originalEvent || e.target.id == "txtDeviceID")
            return; // skip date input

        pagingPageNumber = 0;
        getNextPage();
        lastChange = new Date();
    }
});


function updatePagingCustom(totalCount, totalPages, data, selectionChanged) {
    pagingTotalCount = totalCount;
    pagingTotalPages = totalPages;
    pagingOnselectionChanged = selectionChanged;

    if (!pagingInitDone) {
        pagingData = data;
        pagingViewModel = buildPagingViewModel(data);

        pagingViewModel.attribs = ko.observable(false);
        pagingViewModel.isLoading = ko.observable(true);
        pagingViewModel.sites = ko.observableArray([]);
        pagingViewModel.locations = ko.observableArray([]);
        pagingViewModel.devices = ko.observableArray([]);
        pagingViewModel.users = ko.observableArray([]);
        pagingViewModel.badges = ko.observableArray([]);
        pagingViewModel.groups = ko.observableArray([]);
        pagingViewModel.categories = ko.observableArray([]);
        pagingViewModel.events = ko.observableArray([]);
        pagingViewModel.areas = ko.observableArray([]);
        pagingViewModel.selectedLocationID = ko.observable();
        pagingViewModel.selectedAreaID = ko.observable();
        pagingViewModel.selectedSiteID = ko.observable(0);
        pagingViewModel.selectedDeviceID = ko.observable();
        pagingViewModel.selectedUserID = ko.observable();
        pagingViewModel.selectedAcsBadgeID = ko.observable();
        pagingViewModel.selectedAcsGateGroupID = ko.observable();
        pagingViewModel.selectedAcsCategoryID = ko.observable();
        pagingViewModel.selectedAcsEventID = ko.observable();

        pagingViewModel.alarmsCount = ko.observable(0);
        self.Tenants = ko.observableArray([]);
        self.selectedTenants = ko.observableArray([]);

        // se ho un solo tenant lo seleziono
        if(_vars.Tenants.length == 1)
            self.selectedTenants = ko.observableArray([_vars.Tenants[0].TenantID]);

        pagingViewModel.eventColor = function (AcsEventID, ColorText) {

            if (AcsEventID == 0)
                return ColorText;
            else if (AcsEventID == 9)
                return "lightgreen";
            else if (AcsEventID != 1 && AcsEventID != 10)
                return "red";
        };

        pagingViewModel.eventBgColor = function (AcsEventID, ColorBg, obj) {

            if (AcsEventID == 0)
                return ColorBg;
            else
                return $(obj).css("background-color");//colore originale della riga (ereditato dalla classe)
        };

        pagingViewModel.selectedDeviceChanged = ko.computed(function () {
            var x = self.selectedDeviceID();
            if (!loadingDetails) {
                pagingPageNumber = 0;
                getNextPage();
            }
        }, this);

        pagingViewModel.alarmCountText = ko.computed(function () {
            return "<strong>" + self.alarmsCount() + "</strong> §§MSG/ALARMS_COUNT";
        }, this);

        pagingViewModel.filteredSites = ko.computed(function () {
            var result;
            var tenants = self.selectedTenants();

            result = ko.utils.arrayFilter(self.sites(), function (x) {
                return tenants.length == 0 || tenants.indexOf(x.SiteTenantID()) != -1;
            });

            return arrayObjDistinct(result, function (x) { return x.SiteID(); });
        }, this);

        pagingViewModel.filteredLocations = ko.computed(function () {
            var tenants = self.selectedTenants();
            var siteID = self.selectedSiteID();
            var result;

            result = ko.utils.arrayFilter(self.locations(), function (x) {
                return  (tenants.length == 0 || tenants.indexOf(x) != -1) &&
                        (!siteID || x.LocationSiteID() === siteID);
            });

            return arrayObjDistinct(result, function (x) { return x.LocationID(); });
        }, this);

        pagingViewModel.filteredAreas = ko.computed(function () {

            var tenants = self.selectedTenants();
            var siteID = self.selectedSiteID();
            var result;

            result = self.areas();

            return result
        }, this);


        pagingViewModel.filteredDevices = ko.computed(function () {

            var devs = self.devices();

            if (!self.selectedSiteID() &&
                !self.selectedLocationID()) {
                devs.unshift({ DeviceID: 0, DeviceName: selCaptionAll });
                return devs;
            }

            if (self.selectedSiteID())
                devs = devs.filter(function (x) { return x.DeviceSiteID && x.DeviceSiteID() == self.selectedSiteID(); })

            if (self.selectedLocationID())
                devs = devs.filter(function (x) { return x.DeviceLocationID && x.DeviceLocationID() == self.selectedLocationID(); })

            devs.unshift({ DeviceID: 0, DeviceName: selCaptionAll });
            return devs;

        }, this);


        ko.applyBindings({ paging: pagingViewModel }, $("#divAlarms")[0]);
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

function getNextPage() {
    pagingPageNumber++;
    getAlarms();
}

function getPrevPage() {
    pagingPageNumber--;
    getAlarms();
}

function statusChanged() {
    getAlarms();
}

function dtStartChanged(ev) {
    $(this).datepicker("hide");
    if (typeof ev.date == "undefined")
        return;
    $(this)[0].value = ">>";
    $("#txtDtStart")[0].value = ev.date.formatDate(dateFormatString);
    pagingPageNumber = 0;
    getNextPage();
}

function dtEndChanged(ev) {
    $(this).datepicker("hide");
    if (typeof ev.date == "undefined")
        return;
    $(this)[0].value = ">>";
    $("#txtDtEnd")[0].value = ev.date.formatDate(dateFormatString);
    pagingPageNumber = 0;
    getNextPage();
}

function initPage() {

    $("#txtDtStart")[0].value = getCurrentDate(-2);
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

    hideContentInfo();
}

//function onAlarmTableEnter(deviceID, locationID, siteID, deviceClassID) {
//    if (deviceClassID != 3) {
//        if (siteID != _currentSiteID()) {
//            _setCurrentSiteID(siteID);
//            ticketDataGet();
//        }

//        window.location = "ViewLocation.aspx?" + "id=" + locationID + "&" + "devID=" + deviceID;
//    }
//}

$(document).ready(function () {
    if ($.cookie("AreaEnable") == "True") {
        $("#tdArea").show();
    }
    //if (_currentSiteID() == -1)
    //    document.location = "Default.aspx";

    //$('#divLocationAlarms').append($('<div style="height:100%"/>').load('controls/alarmTable.html?' + $.cookie("Version"), function () {
    //    alarmTableInit(onAlarmTableEnter);
    //}));

    initPage();
    pagingPageSize = pageSize;
    getNextPage();
});
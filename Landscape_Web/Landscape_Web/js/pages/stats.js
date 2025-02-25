var params;
var statList;
var pageSize = 25;
var lastChange = null;
var locations, models, states, devices, sites;
var alarmSelectedIndex = null;
var loadingDetails = true;
var blinkTime = 10000;

document.getElementById("paging-control").innerHTML = pagingControlStr;

function dtStartChanged(ev) {
    $(this).datepicker("hide");
    if (typeof ev.date == "undefined") return;
    $(this)[0].value = ">>";
    $("#txtDtStart")[0].value = ev.date.formatDate(dateFormatString);
    getStats();
}

function dtEndChanged(ev) {
    $(this).datepicker("hide");
    if (typeof ev.date == "undefined") return;
    $(this)[0].value = ">>";
    $("#txtDtEnd")[0].value = ev.date.formatDate(dateFormatString);
    getStats();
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
    if ($("#ddlDeviceModelID").length) names.DeviceModelName = $("#ddlDeviceModelID option:selected").text();
    if ($("#txtDeviceID").length) names.DeviceName = $("#txtDeviceID")[0].value;
    if ($("#ddlAttribID").length) names.AttribName = $("#ddlAttribID option:selected").text();
    if ($("#ddlMultiAttribStateID").length) names.MultiAttribStateName = $("#ddlMultiAttribStateID option:selected").text();
    window.open('Stats.aspx?par=' + JSON.stringify(params) + "&nms=" + JSON.stringify(names) + "&format=pdf", '_blank');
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
    if ($("#ddlDeviceModelID").length) names.DeviceModelName = $("#ddlDeviceModelID option:selected").text();
    if ($("#txtDeviceID").length) names.DeviceName = $("#txtDeviceID")[0].value;
    if ($("#ddlAttribID").length) names.AttribName = $("#ddlAttribID option:selected").text();
    if ($("#ddlMultiAttribStateID").length) names.MultiAttribStateName = $("#ddlMultiAttribStateID option:selected").text();
    window.open('Stats.aspx?par=' + JSON.stringify(params) + "&nms=" + JSON.stringify(names) + "&format=csv", '_blank');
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
    if ($("#ddlDeviceModelID").length) names.DeviceModelName = $("#ddlDeviceModelID option:selected").text();
    if ($("#txtDeviceID").length) names.DeviceName = $("#txtDeviceID")[0].value;
    if ($("#ddlAttribID").length) names.AttribName = $("#ddlAttribID option:selected").text();
    if ($("#ddlMultiAttribStateID").length) names.MultiAttribStateName = $("#ddlMultiAttribStateID option:selected").text();
    window.open('Stats.aspx?par=' + JSON.stringify(params) + "&nms=" + JSON.stringify(names) + "&format=xls", '_blank');
}


function getLocation(result) { ko.mapping.fromJS(result, {}, pagingViewModel.locations); }
function getDeviceModel(result) { ko.mapping.fromJS(result, {}, pagingViewModel.models); }
function getState(result) { ko.mapping.fromJS(result, {}, pagingViewModel.states); }
function getDeviceType(result) { ko.mapping.fromJS(result, {}, pagingViewModel.deviceTypes); }
function getDevice(result) { ko.mapping.fromJS(result, {}, pagingViewModel.devices); }
function getSite(result) { ko.mapping.fromJS(result, {}, pagingViewModel.sites); }
function getAlarmState(result) { ko.mapping.fromJS(result, {}, pagingViewModel.alarmStates); }

function getAttrib(result) {
    ko.mapping.fromJS(result.filter(function (x) {
        return x.AttribMultiAttribID > 0
    }), {}, pagingViewModel.attribs);
}

function getData() {
    _api("GetList", "Site", "SiteGet", "0/NULL/NULL/NULL/NULL/0/0", getSite);
    _api("GetList", "Location", "LocationGet", "0/0/0/0/0/0/NULL", getLocation);
    _api("GetList", "DeviceModel", "DeviceModelGet", "0/0/0/NULL", getDeviceModel);
    _api("GetList", "Device", "DeviceGet", "0/0/0/0/0/0/0/NULL/NULL/NULL/0/0", getDevice);
    _api("GetList", "MultiAttribState", "MultiAttribStateGet", "0/0/0/0/0/NULL/NULL", getState);
    _api("GetList", "DeviceType", "DeviceTypeGet", "0/0/0/NULL", getDeviceType);
    _api("GetList", "AttribAssign", "AttribAssignDeviceModelGet", "0/0", getAttrib);
    _api("GetList", "AlarmState", "AlarmStateGet", "0", getAlarmState);
}

function statsGet(result) {
    //RDD
    if (result == -1)
        return;

    statList = result.Data.filter(function (x) { return x.AlarmDescr != "" });
    if (pagingPageNumber <= 1) {
        let countDataFilter = result.Data.filter(function (x) { return x.AlarmDescr == "" });

        count = result.Data.length > 0 && countDataFilter[0] != null ? countDataFilter[0].Count : 0;
    }
    if (!count)
        $('#spnItemsCount')[0].innerHTML = msgItemNotFound;
    else
        $('#spnItemsCount')[0].innerHTML = "§§MSG/COUNT <strong>" + count + "</strong>";

    if (typeof result.Data[0] == "undefined")
        updatePagingCustom(0, 0, statList);
    else {
        if (pagingPageNumber > result.Data[0].TotalPages)
            pagingPageNumber--;

        updatePagingCustom(result.Data[0].TotalCount, result.Data[0].TotalPages, statList);
    }

    pagingViewModel.chartImgSrc(result.LineChart);
    pagingViewModel.chartPieImgSrc(result.PieChart);
    pagingViewModel.isLoading(false);
}

function getStats() {

    if ($("#txtDtStart")[0].value == "" || $("#txtDtEnd")[0].value == "")
        return;

    pagingViewModel.isLoading(true);
    params = { ChartType: 0, PageNumber: pagingPageNumber, PageSize: pageSize };
    params.CountMode = pagingViewModel.countMode();
    params.GroupMode = pagingViewModel.selectedGroupModeID();
    params.TimeMode = pagingViewModel.selectedTimeModeID();
    if (pagingViewModel.selectedSiteID()) params.SiteID = self.selectedSiteID();
    if (pagingViewModel.selectedLocationID()) params.LocationID = self.selectedLocationID();
    if (pagingViewModel.selectedDeviceType()) params.DeviceTypeID = self.selectedDeviceType();
    if (pagingViewModel.selectedDeviceModelID()) params.DeviceModelID = self.selectedDeviceModelID();
    if (pagingViewModel.selectedDeviceID()) params.DeviceID = self.selectedDeviceID();
    if (pagingViewModel.selectedAttribID()) params.AttribID = self.selectedAttribID();
    if (pagingViewModel.selectedState()) params.MultiAttribStateID = self.selectedState();
    if ($("#txtDtStart")[0].value) params.DateFrom = dateFormat($("#txtDtStart")[0].value, dateFormatString);
    if ($("#txtDtEnd")[0].value) params.DateTo = dateFormat($("#txtDtEnd")[0].value, dateFormatString);

    _api("GetObjObj", "StatusHistoryStat", "StatusHistoryStatGet", params, statsGet);
}

$(document).on('change', "#divStatsForm", function (e) {
    if (!loadingDetails && (!lastChange || (new Date()) - lastChange > 600)) {

        if (e.target.id == "txtDtStart" || e.target.id == "txtDtEnd" ||
            e.target.id == "btnDtStart" || e.target.id == "btnDtEnd" ||
            e.target.id == "txtDeviceID")
            return;

        pagingPageNumber = 0;
        getNextPage();
        lastChange = new Date();
    }
});

function countModeChanged() {
    setTimeout(function () {
        pagingPageNumber = 0;
        getNextPage();
    }, 100);
}

$(document).on('change', "#txtDtStart", function (e) {
    if (dateFormat($("#txtDtStart")[0].value, dateFormatString)) { getStats(); return; }
    bootbox.alert(  "§§MSG/WRONG_START_DATE",
                    function (result) {
                        setTimeout(function () { $("#txtDtStart")[0].focus() }, 100);
                    });
});

$(document).on('change', "#txtDtEnd", function (e) {
    if (dateFormat($("#txtDtEnd")[0].value, dateFormatString)) { getStats(); return; }
    bootbox.alert(  "§§MSG/WRONG_END_DATE",
                    function (result) {
                        setTimeout(function () { $("#txtDtEnd")[0].focus() }, 100);
                    });
});

function getNextPage() {
    pagingPageNumber++;
    getStats();
}

function getPrevPage() {
    pagingPageNumber--;
    getStats();
}

function initViewModel() {
    pagingViewModel = buildPagingViewModel(null);
    pagingViewModel.isLoading = ko.observable(false);
    pagingViewModel.sites = ko.observableArray([]);
    pagingViewModel.locations = ko.observableArray([]);
    pagingViewModel.models = ko.observableArray([]);
    pagingViewModel.deviceTypes = ko.observableArray([]);
    pagingViewModel.devices = ko.observableArray([]);
    pagingViewModel.states = ko.observableArray([]);
    pagingViewModel.attribs = ko.observableArray([]);
    pagingViewModel.alarmStates = ko.observableArray([]);

    pagingViewModel.groupMode = ko.observableArray([{ id: 1, text: '§§GROUP_BY/ALARM' },
                                                    { id: 2, text: '§§GROUP_BY/DEVICE' },
                                                    { id: 3, text: '§§GROUP_BY/TYPE' },
                                                    { id: 4, text: '§§GROUP_BY/MODEL' },
                                                    { id: 5, text: '§§GROUP_BY/LOCATION' },
                                                    { id: 6, text: '§§GROUP_BY/SITE' }]);

    pagingViewModel.timeMode = ko.observableArray([ { id: 1, text: '§§TIME_MODE/DAY' },
                                                    { id: 2, text: '§§TIME_MODE/MONTH' },
                                                    { id: 3, text: '§§TIME_MODE/YEAR' }]);

    pagingViewModel.selectedLocationID = ko.observable();
    pagingViewModel.selectedSiteID = ko.observable();
    pagingViewModel.selectedDeviceType = ko.observable();
    pagingViewModel.selectedDeviceModelID = ko.observable();
    pagingViewModel.selectedDeviceID = ko.observable();
    pagingViewModel.selectedAttribID = ko.observable();
    pagingViewModel.selectedState = ko.observable();
    pagingViewModel.selectedGroupModeID = ko.observable(2);
    pagingViewModel.selectedTimeModeID = ko.observable(1);
    pagingViewModel.viewMode = ko.observable(1);
    pagingViewModel.countMode = ko.observable(2);
    pagingViewModel.chartImgSrc = ko.observable();
    pagingViewModel.chartPieImgSrc = ko.observable();

    self.selectedDeviceChanged = ko.computed(function () {
        var x = self.selectedDeviceID();
        if (!loadingDetails) {
            pagingPageNumber = 0;
            getNextPage();
        }
    }, this);

    pagingViewModel.filteredLocations = ko.computed(function () {
        if (!pagingViewModel.selectedSiteID())
            return pagingViewModel.locations();

        return ko.utils.arrayFilter(pagingViewModel.locations(), function (x) {
            return (x.LocationSiteID() === pagingViewModel.selectedSiteID());
        });
    }, this);

    pagingViewModel.filteredModels = ko.computed(function () {
        if (!pagingViewModel.selectedDeviceType())
            return pagingViewModel.models();

        return ko.utils.arrayFilter(pagingViewModel.models(), function (x) {
            return (x.DeviceModelDeviceTypeID() === pagingViewModel.selectedDeviceType());
        });
    }, this);

    self.filteredAttribs = ko.computed(function () {
        var attribs = self.attribs();

        if (attribs.length == 0)
            return attribs;

        if (self.selectedDeviceID()) {
            var modelID = self.devices().filter(function (x) { return x.DeviceID && x.DeviceID() == self.selectedDeviceID(); })[0].DeviceDeviceModelID();
            attribs = self.attribs().filter(function (x) { return x.DeviceModelID() == modelID; })
        }
        else if (self.selectedDeviceModelID()) {
            attribs = self.attribs().filter(function (x) { return x.DeviceModelID && x.DeviceModelID() == self.selectedDeviceModelID(); })
        }
        else if (self.selectedDeviceType()) {
            attribs = self.attribs().filter(function (x) { return x.DeviceTypeID && x.DeviceTypeID() == self.selectedDeviceType(); })
        }

        return arrayObjDistinct(attribs, function (x) { return x.AttribID(); });

    }, this);

    pagingViewModel.filteredStates = ko.computed(function () {

        var attribStates = pagingViewModel.states();

        if (pagingViewModel.selectedDeviceID()) {
            var modelID = pagingViewModel.devices().filter(function (x) {
                return x.DeviceID && x.DeviceID() == pagingViewModel.selectedDeviceID();
            })[0].DeviceDeviceModelID();

            attribStates = attribStates.filter(function (s) {
                return pagingViewModel.filteredAttribs().some(function (a) {
                    return a.AttribMultiAttribID() === s.MultiAttribStateMultiAttribID();
                });
            })
        }
        else if (pagingViewModel.selectedDeviceModelID()) {
            attribStates = attribStates.filter(function (s) {
                return pagingViewModel.filteredAttribs().some(function (a) {
                    return a.AttribMultiAttribID() === s.MultiAttribStateMultiAttribID();
                });
            })
        }

        if (pagingViewModel.selectedAttribID()) {
            attribStates = attribStates.filter(function (x) {
                return x.AttribID() == pagingViewModel.selectedAttribID();
            })
        }

        return attribStates;
    }, this);

    pagingViewModel.filteredDevices = ko.computed(function () {

        var devs = self.devices();

        if (!self.selectedSiteID() &&
            !self.selectedLocationID() &&
            !self.selectedDeviceType() &&
            !self.selectedDeviceModelID()) {
            devs.unshift({ DeviceID: 0, DeviceName: selCaptionAll });
            return devs;
        }

        if (self.selectedSiteID())
            devs = devs.filter(function (x) { return x.DeviceSiteID && x.DeviceSiteID() == self.selectedSiteID(); })

        if (self.selectedLocationID())
            devs = devs.filter(function (x) { return x.DeviceLocationID && x.DeviceLocationID() == self.selectedLocationID(); })

        if (self.selectedDeviceType())
            devs = devs.filter(function (x) { return x.DeviceModelDeviceTypeID && x.DeviceModelDeviceTypeID() == self.selectedDeviceType(); })

        if (self.selectedDeviceModelID())
            devs = devs.filter(function (x) { return x.DeviceDeviceModelID && x.DeviceDeviceModelID() == self.selectedDeviceModelID(); })

        devs.unshift({ DeviceID: 0, DeviceName: selCaptionAll });
        return devs;

    }, this);

    //ko.applyBindings(pagingViewModel);
    ko.applyBindings(pagingViewModel, $("#divStats")[0]);
    ko.applyBindings(pagingViewModel, $("#tblMenu")[0]);

    pagingInitDone = true;
}

function updatePagingCustom(totalCount, totalPages, data, selectionChanged) {
    pagingTotalCount = totalCount;
    pagingTotalPages = totalPages;

    if (!pagingInitDone) {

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

function initPage() {
    hideContentInfo();

    $("#txtDtStart")[0].value = getCurrentDate();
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

    initViewModel();
    pagingPageSize = pageSize;
    getNextPage();

    getData();

    $(document).ajaxStop(function () {
        $(this).unbind("ajaxStop");
        loadingDetails = false;
        $("#divStatsForm")[0].style.visibility = "visible";
        setTimeout(function () { $('#txtDeviceID').val(selCaptionAll) }, 500);
    });
}

$(document).ready(function () {
    //if (_currentSiteID() == -1)
    //    document.location = "Default.aspx";
    initPage();
});
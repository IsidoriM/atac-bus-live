var params;
var statList;
var pageSize = 25;
var lastChange = null;
var locations, models, states, devices, sites;
var alarmSelectedIndex = null;
var loadingDetails = true;
var blinkTime = 10000;
var maxStatRecords = 5000;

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
    window.open('StatsValue.aspx?par=' + JSON.stringify(params) + "&nms=" + JSON.stringify(names) + "&format=pdf", '_blank');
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
    window.open('StatsValue.aspx?par=' + JSON.stringify(params) + "&nms=" + JSON.stringify(names) + "&format=csv", '_blank');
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
    window.open('StatsValue.aspx?par=' + JSON.stringify(params) + "&nms=" + JSON.stringify(names) + "&format=xls", '_blank');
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
        return x.AttribValueStat == 1
    }), {}, pagingViewModel.attribs);
}

function getData() {
    _api("GetList", "Site", "SiteGet", "0/NULL/NULL/NULL/NULL/0/0", getSite);
    _api("GetList", "Location", "LocationGet", "0/0/0/0/0/0/NULL", getLocation);
    _api("GetList", "DeviceModel", "StatValueDeviceModelGet", "", getDeviceModel);
    _api("GetList", "Device", "DeviceGet", "0/0/0/0/0/0/0/NULL/NULL/NULL/0/0", getDevice);
    _api("GetList", "MultiAttribState", "MultiAttribStateGet", "0/0/0/0/0/NULL/NULL", getState);
    _api("GetList", "DeviceType", "StatValueDeviceTypeGet", "", getDeviceType);
    _api("GetList", "AttribAssign", "AttribAssignDeviceModelGet", "0/0", getAttrib);
    _api("GetList", "AlarmState", "AlarmStateGet", "0", getAlarmState);
}

function statsGet(result) {
    statList = result.Data;
    count = result.Count;

    if (!count)
        $('#spnItemsCount')[0].innerHTML = msgItemNotFound;
    else
        $('#spnItemsCount')[0].innerHTML = "§§MSG/COUNT <strong>" + count + "</strong>" +
            (count > maxStatRecords ? "<br/><div style='color:red'>§§MSG/IMPROVE_SEARCH</div>" : "");

    if (count > maxStatRecords)
        $('#btnPdfExp').hide();
    else
        $('#btnPdfExp').show();

    if (typeof result.Data[0] == "undefined")
        updatePagingCustom(0, 0, statList);
    else {
        if (pagingPageNumber > result.Data[0].TotalPages)
            pagingPageNumber--;

        updatePagingCustom(count, statList[0].TotalPages, statList);
    }
    pagingViewModel.chartImgSrc(result.LineChart);
    pagingViewModel.isLoading(false);
}

function getStats() {

    if ($("#txtDtStart")[0].value == "" || $("#txtDtEnd")[0].value == "")
        return;

    pagingViewModel.isLoading(true);
    params = { PageNumber: pagingPageNumber, PageSize: pageSize };
    params.GroupMode = pagingViewModel.selectedTimeModeID();
    params.FunctMode = pagingViewModel.selectedFunctionModeID();
    params.ChartMode = pagingViewModel.viewMode() == 1 ? 0 : 1;
    params.SiteID = pagingViewModel.selectedSiteID();

    if (pagingViewModel.selectedLocationID()) params.LocationID = pagingViewModel.selectedLocationID();
    if (pagingViewModel.selectedDeviceType()) params.DeviceTypeID = pagingViewModel.selectedDeviceType();
    if (pagingViewModel.selectedDeviceModelID()) params.DeviceModelID = pagingViewModel.selectedDeviceModelID();
    if (pagingViewModel.selectedDeviceID()) params.DeviceID = !pagingViewModel.deviceParent() ? pagingViewModel.selectedDeviceID() : 0;
    params.DeviceParentID = pagingViewModel.deviceParent() ? pagingViewModel.selectedDeviceID() : 0;

    params.ValueMin = isInt(pagingViewModel.valueMin()) ? pagingViewModel.valueMin() : 99999999;
    params.ValueMax = isInt(pagingViewModel.valueMax()) ? pagingViewModel.valueMax() : 99999999;

    if (pagingViewModel.selectedAttribID()) params.AttribID = pagingViewModel.selectedAttribID();
    if ($("#txtDtStart")[0].value) params.DateStart = dateFormat($("#txtDtStart")[0].value, dateFormatString);
    if ($("#txtDtEnd")[0].value) params.DateEnd = dateFormat($("#txtDtEnd")[0].value, dateFormatString);

    _api("GetObjObj", "StatValue", "StatValueGet", params, statsGet);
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
    bootbox.alert("§§MSG/WRONG_START_DATE",
                    function (result) {
                        setTimeout(function () { $("#txtDtStart")[0].focus() }, 100);
                    });
});

$(document).on('change', "#txtDtEnd", function (e) {
    if (dateFormat($("#txtDtEnd")[0].value, dateFormatString)) { getStats(); return; }
    bootbox.alert("§§MSG/WRONG_END_DATE",
                    function (result) {
                        setTimeout(function () { $("#txtDtEnd")[0].focus() }, 100);
                    });
});

$(document).on('change', "#txtValueMin", function (e) {
    if ($("#txtValueMin")[0].value.length > 0 && !isInt($("#txtValueMin")[0].value)) {
        $("#tdValueMin").css('color', 'red');
        $("#txtValueMin").css('color', 'red');
    }
    else {
        $("#tdValueMin").css('color', '');
        $("#txtValueMin").css('color', '');
    }
});

$(document).on('change', "#txtValueMax", function (e) {
    if ($("#txtValueMax")[0].value.length > 0 && !isInt($("#txtValueMax")[0].value)) {
        $("#tdValueMax").css('color', 'red');
        $("#txtValueMax").css('color', 'red');
    }
    else {
        $("#tdValueMax").css('color', '');
        $("#txtValueMax").css('color', '');
    }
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

    pagingViewModel.timeMode = ko.observableArray([{ id: 6, text: '§§TIME_MODE/MINUTE' },
                                                    { id: 4, text: '§§TIME_MODE/HOUR' },
                                                    { id: 1, text: '§§TIME_MODE/DAY' },
                                                    { id: 2, text: '§§TIME_MODE/WEEK' },
                                                    { id: 3, text: '§§TIME_MODE/MONTH' },
                                                    { id: 5, text: '§§TIME_MODE/YEAR' }]);

    pagingViewModel.functionMode = ko.observableArray([{ id: 1, text: '§§FUNCTION/AVG' },
                                                        { id: 2, text: '§§FUNCTION/MIN' },
                                                        { id: 3, text: '§§FUNCTION/MAX' }]);

    pagingViewModel.selectedLocationID = ko.observable();
    pagingViewModel.selectedSiteID = ko.observable();
    pagingViewModel.selectedDeviceType = ko.observable();
    pagingViewModel.selectedDeviceModelID = ko.observable();
    pagingViewModel.selectedDeviceID = ko.observable();
    pagingViewModel.selectedAttribID = ko.observable();
    pagingViewModel.selectedState = ko.observable();
    pagingViewModel.selectedTimeModeID = ko.observable(1);
    pagingViewModel.selectedFunctionModeID = ko.observable(1);
    pagingViewModel.viewMode = ko.observable(1);
    pagingViewModel.chartImgSrc = ko.observable();
    pagingViewModel.deviceParent = ko.observable(false);
    pagingViewModel.valueMin = ko.observable();
    pagingViewModel.valueMax = ko.observable();

    pagingViewModel.selectedDeviceChanged = ko.computed(function () {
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

    initViewModel();
    pagingPageSize = pageSize;
    getData();

    $(document).ajaxStop(function () {
        $(this).unbind("ajaxStop");
        loadingDetails = false;
        $("#divStatsForm")[0].style.visibility = "visible";
        setTimeout(function () { $('#txtDeviceID').val(selCaptionAll) }, 500);
        getNextPage();
    });
}

$(document).ready(function () {
    //if (_currentSiteID() == -1)
    //    document.location = "Default.aspx";
    initPage();
});
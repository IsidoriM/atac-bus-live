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
    var names = {};
    if ($("#ddlDeviceID").length) names.DeviceName = $("#ddlDeviceID option:selected").text();
    if ($("#ddlAttribID").length) names.AttribName = $("#ddlAttribID option:selected").text();
    params.typeExport = "PDF";
    window.open('StatsCount.aspx?par=' + JSON.stringify(params) + "&nms=" + JSON.stringify(names), '_blank');
}

function csvExport() {
    var names = {};
    if ($("#ddlDeviceID").length) names.DeviceName = $("#ddlDeviceID option:selected").text();
    if ($("#ddlAttribID").length) names.AttribName = $("#ddlAttribID option:selected").text();
    params.typeExport = "CSV";
    window.open('StatsCount.aspx?par=' + JSON.stringify(params) + "&nms=" + JSON.stringify(names), '_blank');
}

//function getLocation(result) { ko.mapping.fromJS(result, {}, pagingViewModel.locations); }
//function getDeviceModel(result) { ko.mapping.fromJS(result, {}, pagingViewModel.models); }
//function getState(result) { ko.mapping.fromJS(result, {}, pagingViewModel.states); }
function getDevice(result) {
    result = _.filter(result, function (a) { return a.DeviceID == 1170 || a.DeviceID ==1169 ; });
    ko.mapping.fromJS(result, {}, pagingViewModel.devices);
}
//function getDevice(result) { ko.mapping.fromJS(result, {}, pagingViewModel.devices); }
//function getSite(result) { ko.mapping.fromJS(result, {}, pagingViewModel.sites); }
//function getAlarmState(result) { ko.mapping.fromJS(result, {}, pagingViewModel.alarmStates); }

function getAttrib(result) {
    result = _.filter(result, function (a) { return a.AttribID == 1201 || a.AttribID == 1308; });
    ko.mapping.fromJS(result, {}, pagingViewModel.attribs);
}

function getData() {

//    _api("GetList", "Site", "SiteGet", "0/0/0/NULL", getSite);
//    _api("GetList", "Location", "LocationGet", "0/0/0/0/0/0/NULL", getLocation);
//    _api("GetList", "DeviceModel", "StatValueDeviceModelGet", "", getDeviceModel);
//    _api("GetList", "Device", "DeviceGet", "0/0/0/0/0/0/0/NULL/NULL/NULL/0/0", getDevice);
//    _api("GetList", "MultiAttribState", "MultiAttribStateGet", "0/0/0/0/0/NULL/NULL", getState);
    _api("GetList", "Device", "DeviceGet", "0/0/0/0/0/0/0/NULL/NULL/NULL/0/0", getDevice);
    //_api("GetList", "DeviceType", "DeviceTypeGet", "0/0/0/NULL", getDeviceType);
    _api("GetList", "AttribAssign", "AttribAssignDeviceModelGet", "0/0", getAttrib);
//    _api("GetList", "AlarmState", "AlarmStateGet", "0", getAlarmState);
}

function statsGet(result) {
    statList = result.Data;
    count = result.Count;

    if (!count)
        $('#spnItemsCount')[0].innerHTML = msgItemNotFound;
    else
        $('#spnItemsCount')[0].innerHTML = "§§MSG/COUNT <strong>" + count + "</strong>" +
            (count > maxStatRecords ? "<br/><div style='color:red'>§§MSG/IMPROVE_SEARCH</div>" : "");

    if (count > maxStatRecords) {
        $('#btnPdfExp').hide();
        $('#btnCsvExp').hide();
    }
    else {
        $('#btnPdfExp').show();
        $('#btnCsvExp').show();
    }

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
    params.ChartMode = pagingViewModel.viewMode() == 1 ? 0 : 1;

    
    if (pagingViewModel.selectedDevice()) params.DeviceID = parseInt($("#ddlDeviceID option:selected").val());


    if (pagingViewModel.selectedAttribID()) params.AttribID = parseInt($("#ddlAttribID option:selected").val());
    if ($("#txtDtStart")[0].value) params.DateStart = dateFormat($("#txtDtStart")[0].value, dateFormatString);
    if ($("#txtDtEnd")[0].value) params.DateEnd = dateFormat($("#txtDtEnd")[0].value, dateFormatString);

    _api("GetObjObj", "StatCount", "StatCountRGet", params, statsGet);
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
                        setTimeout(function () { $("#txtDtStart")[0].focus(); }, 100);
                    });
});

$(document).on('change', "#txtDtEnd", function (e) {
    if (dateFormat($("#txtDtEnd")[0].value, dateFormatString)) { getStats(); return; }
    bootbox.alert("§§MSG/WRONG_END_DATE",
                    function (result) {
                        setTimeout(function () { $("#txtDtEnd")[0].focus(); }, 100);
                    });
});


$(document).on('change', "#ddlDeviceID", function (e) {
    changeDdlDeviceID();
});

function changeDdlDeviceID() {
    var idDevice = parseInt($("#ddlDeviceID option:selected").val());
    var listAttributeID = $('#ddlAttribID option');
    $.each(listAttributeID, function (index2, value2) {
        $(value2).prop({ defaultSelected: false });
    });
    $.each(listAttributeID, function (index2, value2) {
        var idOpt = parseInt($(value2).val());
        if (idDevice == 1170) {
            if (idOpt == 1201)
                $(value2).prop({ defaultSelected: true });
        }
        else if (idDevice == 1169) {
            if (idOpt == 1308)
                $(value2).prop({ defaultSelected: true });
        }
    });
}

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
    pagingViewModel.devices = ko.observableArray([]);
    pagingViewModel.attribs = ko.observableArray([]);

    pagingViewModel.timeMode = ko.observableArray([{ id: 1, text: '§§TIME_MODE/CYCLE' },
                                                    { id: 2, text: '§§TIME_MODE/HOUR' },
                                                    { id: 3, text: '§§TIME_MODE/DAY' },
                                                    { id: 4, text: '§§TIME_MODE/MONTH' },
                                                    { id: 5, text: '§§TIME_MODE/YEAR' }]);


    pagingViewModel.selectedDevice = ko.observable();
    pagingViewModel.selectedAttribID = ko.observable();
    pagingViewModel.selectedTimeModeID = ko.observable(1);
    pagingViewModel.viewMode = ko.observable(1);
    pagingViewModel.chartImgSrc = ko.observable();

    

    self.filteredAttribs = ko.computed(function () {
        var attribs = self.attribs();
            return attribs;
    }, this);

    

    ko.applyBindings(pagingViewModel);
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
        changeDdlDeviceID();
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
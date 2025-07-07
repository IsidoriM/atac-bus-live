var alarmList;
var lastParams;
var pageSize = 30;
var lastChange = null;
var pagingViewModel = null;
var locations, models, states, devices, sites, multiAttribStateClass;
var alarmSelectedIndex = null;
var loadingDetails = true;
var blinkTime = 10000;
var pdfLimitExport = 2000;
document.getElementById("paging-control").innerHTML = pagingControlStr;

function pdfCheckLimit() {
    if (self.alarmsCount() > 1000) {
        bootbox.confirm({
            message: '§§MSG/PDF_OUT_RANGE',
            
            callback: function (result) {
                pdfExport();
            }
        });
    }
    else {
        pdfExport();
    }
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
    if ($("#ddlStatePriorityID").length) names.StatePriorityName = $("#ddlStatePriorityID option:selected").text();
    if ($("#ddlMultiAttribStateID").length) names.MultiAttribStateName = $("#ddlMultiAttribStateID option:selected").text();
    if ($("#ddlAlarmStateID").length) names.AlarmStateName = $("#ddlAlarmStateID option:selected").text();
    if ($("#ddlMultiAttribStateClassID").length) names.MultiAttribStateClassDescr = $("#ddlMultiAttribStateClassID option:selected").text();
    window.open('AlarmsLog.aspx?par=' + JSON.stringify(lastParams) + "&nms=" + JSON.stringify(names) + "&format=pdf", '_blank');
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
    if ($("#ddlStatePriorityID").length) names.StatePriorityName = $("#ddlStatePriorityID option:selected").text();
    if ($("#ddlMultiAttribStateID").length) names.MultiAttribStateName = $("#ddlMultiAttribStateID option:selected").text();
    if ($("#ddlAlarmStateID").length) names.AlarmStateName = $("#ddlAlarmStateID option:selected").text();
    if ($("#ddlMultiAttribStateClassID").length) names.MultiAttribStateClassDescr = $("#ddlMultiAttribStateClassID option:selected").text();
    window.open('AlarmsLog.aspx?par=' + JSON.stringify(lastParams) + "&nms=" + JSON.stringify(names) + "&format=csv", '_blank');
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
    if ($("#ddlStatePriorityID").length) names.StatePriorityName = $("#ddlStatePriorityID option:selected").text();
    if ($("#ddlMultiAttribStateID").length) names.MultiAttribStateName = $("#ddlMultiAttribStateID option:selected").text();
    if ($("#ddlAlarmStateID").length) names.AlarmStateName = $("#ddlAlarmStateID option:selected").text();
    if ($("#ddlMultiAttribStateClassID").length) names.MultiAttribStateClassDescr = $("#ddlMultiAttribStateClassID option:selected").text();
    window.open('AlarmsLog.aspx?par=' + JSON.stringify(lastParams) + "&nms=" + JSON.stringify(names) + "&format=xls", '_blank');
}


function getLocation(result) { ko.mapping.fromJS(result, {}, pagingViewModel.locations); }
function getDeviceModel(result) { ko.mapping.fromJS(result, {}, pagingViewModel.models); }
function getState(result) { ko.mapping.fromJS(result, {}, pagingViewModel.states); }
function getDeviceType(result) { ko.mapping.fromJS(result, {}, pagingViewModel.deviceTypes); }
function getDevice(result) { ko.mapping.fromJS(result, {}, pagingViewModel.devices); }
function getSite(result) { ko.mapping.fromJS(result, {}, pagingViewModel.sites); }
function getAlarmState(result) { ko.mapping.fromJS(result, {}, pagingViewModel.alarmStates); }
function getMultiAttribStateClass(result) {
    //FG aggiunta di un attributo che seleziona tutti quelli diversi da null
    var multiattributebase = { MultiAttribStateClassID: -1, MultiAttribStateClassDescr: '§§MENU/ALL_CLASS' };
    //result.push(multiattributebase);
    result = [multiattributebase, ...result]
    ko.mapping.fromJS(result, {}, pagingViewModel.multiAttribStateClass);
    
 
}

function getAttrib(result) {
    ko.mapping.fromJS(result.filter(function (x) {
        return x.AttribMultiAttribID > 0
    }), {}, pagingViewModel.attribs);
}

function getData() {
    _api("GetList", "Site", "SiteUserGet", "", getSite);
    _api("GetList", "Location", "LocationUserGet", "", getLocation);
    _api("GetList", "DeviceModel", "DeviceModelGet", "0/0/0/NULL", getDeviceModel);
    _api("GetList", "Device", "DeviceGet", "0/0/0/0/0/0/0/NULL/NULL/NULL/0/0", getDevice);
    _api("GetList", "MultiAttribState", "MultiAttribStateGet", "0/0/0/0/0/NULL/NULL", getState);
    _api("GetList", "DeviceType", "DeviceTypeGet", "0/0/0/NULL", getDeviceType);
    _api("GetList", "AttribAssign", "AttribAssignDeviceModelGet", "0/0", getAttrib);
    _api("GetList", "AlarmState", "AlarmStateGet", "0", getAlarmState);
    _api("GetList", "MultiAttribStateClass", "MultiAttribStateClassGet", "0/NULL/0/0", getMultiAttribStateClass);

    // Selzione filtri caricamento pagina
    if (_vars.Tenants?.length > 0)
        self.selectedTenants = ko.observableArray(_vars.Tenants.map(function (tenant) { return tenant.TenantID; }));

    tenants = _vars.Tenants;
    ko.mapping.fromJS(tenants, {}, pagingViewModel.Tenants);

    $(document).ajaxStop(function () {
        $(this).unbind("ajaxStop");
        loadingDetails = false;
        setTimeout(function () { $('#txtDeviceID').val(selCaptionAll) }, 500);
        $("#divAlarmsForm")[0].style.visibility = "visible";
    });
}

function alarmsGet(result) {
    alarmList = result;
    contextMenuInit();

    if (typeof result[0] == "undefined") {
        updatePagingCustom(0, 0, alarmList, onSelectionChanged);
        pagingViewModel.alarmsCount(0);
    }
    else {
        if (pagingPageNumber > result[0].TotalPages)
            pagingPageNumber--;

        contextMenuInit();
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
        if (pagingViewModel.selectedDeviceType()) params.DeviceTypeID = self.selectedDeviceType();
        if (pagingViewModel.selectedDeviceModelID()) params.DeviceModelID = self.selectedDeviceModelID();
        if (pagingViewModel.selectedDeviceID()) params.DeviceID = self.selectedDeviceID();
        if (pagingViewModel.selectedAttribID()) params.AttribID = self.selectedAttribID();
        if (pagingViewModel.selectedPriorityID()) params.MaxPriorityID = self.selectedPriorityID();
        if (pagingViewModel.selectedState()) params.MultiAttribStateID = self.selectedState();
        if (pagingViewModel.selectedAlarmState()) params.MaxAlarmStateID = self.selectedAlarmState();
        if (pagingViewModel.selectedMultiAttribStateClassID()) params.MultiAttribStateClassID = self.selectedMultiAttribStateClassID();
        params.Tenants = self.selectedTenants();
    }
    else {
        params.SiteID = 0;
        params.LocationID = 0;
        params.DeviceTypeID = 0;
        params.DeviceModelID = 0;
        params.DeviceID = 0;
        params.AttribID = 0;
        params.MaxPriorityID = statePriorityInfo;
        params.MultiAttribStateID = 0;
        params.MaxAlarmStateID = 0;
        params.Tenants = [_vars.TenantID];
        params.MultiAttribStateClassID = 0;
    }

    params.PageNumber = pagingPageNumber;
    params.PageSize = pagingPageSize;
    if ($("#txtDtStart")[0].value) params.DateMin = dateFormat($("#txtDtStart")[0].value, dateFormatString);
    if ($("#txtDtEnd")[0].value) params.DateMax = dateFormat($("#txtDtEnd")[0].value, dateFormatString).replace("00:00:00", "23:59:59");
    _api("GetListObj", "Status", "StatusHistoryGet", params, alarmsGet);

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

        pagingViewModel.isLoading = ko.observable(true);
        pagingViewModel.alarms = ko.observableArray([]);
        pagingViewModel.sites = ko.observableArray([]);
        pagingViewModel.locations = ko.observableArray([]);
        pagingViewModel.models = ko.observableArray([]);
        pagingViewModel.deviceTypes = ko.observableArray([]);
        pagingViewModel.devices = ko.observableArray([]);
        pagingViewModel.states = ko.observableArray([]);
        pagingViewModel.priority = statePriorityList;
        pagingViewModel.attribs = ko.observableArray([]);
        pagingViewModel.alarmStates = ko.observableArray([]);
        pagingViewModel.multiAttribStateClass = ko.observableArray([]);

        pagingViewModel.selectedLocationID = ko.observable();
        pagingViewModel.selectedSiteID = ko.observable();
        pagingViewModel.selectedDeviceType = ko.observable();
        pagingViewModel.selectedDeviceModelID = ko.observable();
        pagingViewModel.selectedDeviceID = ko.observable();
        pagingViewModel.selectedPriorityID = ko.observable(7);
        pagingViewModel.selectedAttribID = ko.observable();
        pagingViewModel.selectedState = ko.observable();
        pagingViewModel.selectedAlarmState = ko.observable(1);
        pagingViewModel.alarmsCount = ko.observable(0);
        pagingViewModel.selectedMultiAttribStateClassID = ko.observable();

        self.Tenants = ko.observableArray([]);
      //  self.selectedTenants = ko.observableArray([_vars.TenantID]);
        self.selectedTenants = ko.observableArray(self.Tenants().map(function (tenant) { return tenant.TenantID(); }));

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
                return (tenants.length == 0 || tenants.indexOf(x.TenantID()) != -1) &&
                    (!siteID || x.LocationSiteID() === siteID);
            });

            return arrayObjDistinct(result, function (x) { return x.LocationID(); });
        }, this);

        pagingViewModel.filteredModels = ko.computed(function () {
            if (!self.selectedDeviceType())
                return self.models();

            return ko.utils.arrayFilter(self.models(), function (x) {
                return (x.DeviceModelDeviceTypeID() === self.selectedDeviceType());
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

            var attribStates = self.states();

            if (self.selectedDeviceID()) {
                var modelID = self.devices().filter(function (x) {
                    return x.DeviceID && x.DeviceID() == self.selectedDeviceID();
                })[0].DeviceDeviceModelID();

                attribStates = attribStates.filter(function (s) {
                    return self.filteredAttribs().some(function (a) {
                        return a.AttribMultiAttribID() === s.MultiAttribStateMultiAttribID();
                    });
                })
            }
            else if (self.selectedDeviceModelID()) {
                attribStates = attribStates.filter(function (s) {
                    return self.filteredAttribs().some(function (a) {
                        return a.AttribMultiAttribID() === s.MultiAttribStateMultiAttribID();
                    });
                })
            }

            if (self.selectedAttribID()) {
                attribStates = attribStates.filter(function (x) {
                    return x.AttribID() == self.selectedAttribID();
                })
            }

            if (self.selectedPriorityID()) {
                attribStates = attribStates.filter(function (x) {
                    return x.MultiAttribStatePriorityID() > 1 && x.MultiAttribStatePriorityID() <= self.selectedPriorityID();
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

        pagingViewModel.deviceImage = function (iconID) {
            if (iconID > 0)
                return "url(data:image;base64," + _icons[iconID].IconImg + ")";
            else
                return "url(img/nullDevice.png)";
        };


        pagingViewModel.deviceImageHtml = function (iconID) {
            if (iconID > 0)
                return "data:image;base64," + _icons[iconID].IconImg;
            else
                return "";
        };

        pagingViewModel.onAlarmClick = function (data, event) {
            if (data.DeviceClassID != 3)
                window.open("ViewLocation.aspx?" +
                            "id=" + data.LocationID + "&" +
                            "devID=" + data.DeviceID,
                            "_blank");
        }

        pagingViewModel.filteredMultiAttribStateClass = ko.computed(function () {
                return self.multiAttribStateClass();
        }, this);

        var _menu = function (index) {

            var menuList = [];

            if (alarmList[index].DeviceClassID != 3)
                menuList.push({
                    text: '§§MENU/PLAN',
                    action: function () {

                        window.open("ViewLocation.aspx?" +
                                    "id=" + alarmList[index].LocationID + "&" +
                                    "devID=" + alarmList[index].DeviceID,
                                    "_blank");
                    }
                });

            menuList.push({
                text: '§§MENU/ANAG_DEVICE',
                action: function () {
                    window.open('ConfigDevice.aspx?id=' + alarmList[index].DeviceID, 'name');
                }
            });

            if (alarmList[index].CamRecRequestID > 0)
                menuList.push({
                    text: '§§MENU/PLAYBACK',
                    action: function () {
                        showPlayback(alarmList[index].StatusHistoryID);
                    }
                });

            if (menuList.length > 0)
                menuList.push({
                    text: '§§MENU/CANCEL',
                    action: function () { }
                });

            if (menuList.length > 0)
                return menuList;
        };

        ko.applyBindings({ paging: pagingViewModel, menu: _menu }, $("#divAlarms")[0]);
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
    
    if ($.cookie("FeedbackCommandTypeID") > 0) {
        $("#tdUserFeedback").show();
        $("#tdUserFeedbackDate").show();
        $("#thUserFeedbackName").show();
        $("#thUserFeedbackDate").show();
    }
    //if (_currentSiteID() == -1)
    //    document.location = "Default.aspx";

    $('#divLocationAlarms').append($('<div style="height:100%"/>').load('controls/alarmTable.html?' + $.cookie("Version"), function () {
        alarmTableInit(onAlarmTableEnter);
    }));

    initPage();
    pagingPageSize = pageSize;
    getNextPage();
});
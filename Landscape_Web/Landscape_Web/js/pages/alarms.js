var alarmList;
var lastParams;
var lastChange = null;
var alarmViewModel = null;
var locations, models, states, devices, sites;
var alarmSelectedIndex = null;
var loadingDetails = true;
var blinkTime = 10000;
var loadingTimer;
var tenants = null;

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
    window.open('Alarms.aspx?par=' + JSON.stringify(lastParams) + "&nms=" + JSON.stringify(names) + "&format=pdf", '_blank');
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
    window.open('Alarms.aspx?par=' + JSON.stringify(lastParams) + "&nms=" + JSON.stringify(names) + "&format=csv", '_blank');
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
    window.open('Alarms.aspx?par=' + JSON.stringify(lastParams) + "&nms=" + JSON.stringify(names) + "&format=xls", '_blank');
}


function ticketUpdateDone(procedure) {
    if (!procedure)
        hideTicketWindow();
}

function showTicketWindow() {
    $("#divNewTicket")[0].style.display = "block";
}

function hideTicketWindow() {
    $("#divNewTicket")[0].style.display = "none";
    setNewTicketMode();
}

function manageAlarm() {
    var alarm = alarmList[alarmSelectedIndex];
    TicketSetData(alarm);
    showTicketWindow();
}

function alarmClosed(result) {
    if (result > 0) {
        $.alert(msgDataUpdated, { type: 'success' });
    }
    else
        $.alert(msgDataUpdateError);
}

function alarmTableChecked(result) {
    if (result.length > 0 && result[0].ProcedureMandatory) {
        manageAlarm();
        bootbox.alert("§§MSG/SELECT_PROC");
    }
    else {
        closeAlarm();
    }
}

function alarmTableCheckClose() {
    _api("GetList",
        "Procedure",
        "ProcedureAlarmGet",
        alarmList[alarmSelectedIndex].DeviceID + "/" +
        alarmList[alarmSelectedIndex].StatusMultiAttribStateID,
        alarmTableChecked);
}

function closeAlarm() {
    var alarm = alarmList[alarmSelectedIndex];

    if (typeof hideAllPopOver != "undefined")
        hideAllPopOver();

    if (!ticketFormInitDone)
        return;

    bootbox.confirm("§§MSG/CONFIRM_CLOSE", function (result) {
        if (result)
            _api("GetInt",
            "Status",
            "StatusAlarmStateUpd",
            alarm.SiteID + "/" +
            alarm.StatusID + "/" +
            alarmClosedStateID,
            alarmClosed);
    });
}

function getLocation(result) { ko.mapping.fromJS(result, {}, alarmViewModel.locations); }
function getDeviceModel(result) { ko.mapping.fromJS(result, {}, alarmViewModel.models); }
function getState(result) { ko.mapping.fromJS(result, {}, alarmViewModel.states); }
function getDeviceType(result) { ko.mapping.fromJS(result, {}, alarmViewModel.deviceTypes); }
function getDevice(result) { ko.mapping.fromJS(result, {}, alarmViewModel.devices); }
function getSite(result) { ko.mapping.fromJS(result, {}, alarmViewModel.sites); }
function getAlarmState(result) { ko.mapping.fromJS(result, {}, alarmViewModel.alarmStates); }

function getAttrib(result) {
    ko.mapping.fromJS(result.filter(function (x) {
        return x.AttribMultiAttribID > 0
    }), {}, alarmViewModel.attribs);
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

    // Selzione filtri caricamento pagina
    if (_vars.Tenants?.length > 0)
        self.selectedTenants = ko.observableArray(_vars.Tenants.map(function (tenant) { return tenant.TenantID; }));

    tenants = _vars.Tenants;
    ko.mapping.fromJS(tenants, {}, alarmViewModel.Tenants);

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
    ko.mapping.fromJS(alarmList, {}, alarmViewModel.alarms);
    clearTimeout(loadingTimer);
    loadingTimer = null;
    alarmViewModel.isLoading(false);
}

function getAlarms() {
    if (!loadingTimer)
        loadingTimer = setTimeout(function () {
            alarmViewModel.isLoading(true)
        }, 2000);

    var params = {};
    if (self.selectedSiteID()) params.SiteID = self.selectedSiteID();
    if (self.selectedLocationID()) params.LocationID = self.selectedLocationID();
    if (self.selectedDeviceType()) params.DeviceTypeID = self.selectedDeviceType();
    if (self.selectedDeviceModelID()) params.DeviceModelID = self.selectedDeviceModelID();
    if (self.selectedDeviceID()) params.DeviceID = self.selectedDeviceID();
    if (self.selectedAttribID()) params.AttribID = self.selectedAttribID();
    if (self.selectedPriorityID()) params.MaxPriorityID = self.selectedPriorityID();
    if (self.selectedState()) params.MultiAttribStateID = self.selectedState();
    params.Tenants = self.selectedTenants();

    _api("GetListObj", "Status", "StatusAlarmGet", params, alarmsGet);
    lastParams = params;
}

$(document).on('change', "#divAlarmsForm", function (e) {
    if (!loadingDetails && (!lastChange || (new Date()) - lastChange > 600) && e.target.id != "txtDeviceID") {
        getAlarms();
        lastChange = new Date();
    }
});

function AlarmViewModel() {
    var self = this;
    self.isLoading = ko.observable(true);
    self.alarms = ko.observableArray([]);
    self.sites = ko.observableArray([]);
    self.locations = ko.observableArray([]);
    self.models = ko.observableArray([]);
    self.deviceTypes = ko.observableArray([]);
    self.devices = ko.observableArray([]);
    self.states = ko.observableArray([]);
    self.priority = statePriorityList;
    self.attribs = ko.observableArray([]);
    self.alarmStates = ko.observableArray([]);

    self.selectedLocationID = getParam("l") ? ko.observable(getParam("l")) : ko.observable();
    self.selectedSiteID = ko.observable();
    self.selectedDeviceType = ko.observable();
    self.selectedDeviceModelID = ko.observable();
    self.selectedDeviceID = ko.observable();
    self.selectedPriorityID = ko.observable(4);
    self.selectedAttribID = ko.observable();
    self.selectedState = ko.observable();

    self.Tenants = ko.observableArray([]);
    //self.selectedTenants = ko.observableArray([_vars.TenantID]);
    self.selectedTenants = ko.observableArray(self.Tenants().map(function (tenant) { return tenant.TenantID(); }));

    self.selectedDeviceChanged = ko.computed(function () {
        var x = self.selectedDeviceID();
        if (!loadingDetails) {
            getAlarms();
        }
    }, this);

    self.alarmCount = ko.computed(function () {
        return "<strong>" + self.alarms().length + "</strong> §§MSG/ALARMS_COUNT";
    }, this);

    self.filteredSites = ko.computed(function () {
        var result;
        var tenants = self.selectedTenants();

        result = ko.utils.arrayFilter(self.sites(), function (x) {
            return tenants.length == 0 || tenants.indexOf(x.SiteTenantID()) != -1;
        });

        return arrayObjDistinct(result, function (x) { return x.SiteID(); });
    }, this);

    self.filteredLocations = ko.computed(function () {

        var tenants = self.selectedTenants();
        var siteID = self.selectedSiteID();
        var result;

        result = ko.utils.arrayFilter(self.locations(), function (x) {
            return (tenants.length == 0 || tenants.indexOf(x.SiteTenantID()) != -1) &&
                (!siteID || x.LocationSiteID() === siteID);
        });

        return arrayObjDistinct(result, function (x) { return x.LocationID(); });
    }, this);

    self.filteredModels = ko.computed(function () {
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

    self.filteredStates = ko.computed(function () {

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

    self.filteredDevices = ko.computed(function () {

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

    self.deviceImage = function (iconID) {
        if (iconID > 0)
            return "url(data:image;base64," + _icons[iconID].IconImg + ")";
        else
            return "";
    };

    self.onAlarmClick = function (data, event) {
        if (data.DeviceClassID() != 3)
            window.open("ViewLocation.aspx?" +
                        "id=" + data.LocationID() + "&" +
                        "devID=" + data.DeviceID(),
                        "_blank");
    }
    return self;
}

function statusChanged() {
    getAlarms();
}

function alarmsAttribChanged(status) {
    if (status.MultiAttribID > 0)
        statusChanged();
}

function initPage() {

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

        if (alarmList[index].AlarmStateID == 1)
            menuList.push({
                text: '§§MENU/MANAGE_ALARM',
                action: function () {
                    alarmSelectedIndex = index;
                    manageAlarm();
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
                    showPlayback(alarmList[index].StatusStatusHistoryID);
                }
            });

        //if (alarmList[index].AlarmStateID != alarmClosedStateID)
        //    menuList.push({
        //        text: 'Chiudi allarme',
        //        action: function () {
        //            alarmSelectedIndex = index;
        //            alarmTableCheckClose();
        //        }
        //    });

        if (menuList.length > 0)
            menuList.push({
                text: '§§MENU/CANCEL',
                action: function () { }
            });

        if (menuList.length > 0)
            return menuList;
    };

    $('#divNewTicketForm').append($('<div/>').load('controls/ticketForm.html?' + $.cookie("Version"), function () {
        TicketFormInit(ticketUpdateDone);
    }));

    hideContentInfo();
    alarmViewModel = AlarmViewModel();
    ko.applyBindings({ alarm: alarmViewModel, menu: _menu }, $("#divAlarms")[0]);
    ko.applyBindings({ alarm: alarmViewModel }, $("#tblMenu")[0]);
    getAlarms();
    getData();
  //  _addAttribChangeListener(alarmsAttribChanged);
    _addSiteStatusChangedListener(statusChanged);
}

function setBlinking() {
    $('td[id^="tdAlarmDate"]').each(function () {
        i = $(this)[0].id.match(/tdAlarmDate(\d+)/)[1];
        var date = alarmList[i].StatusUpdate;
        var statusUpdate = dateParse(date);
        var row = $("#trAlarm" + i)[0];

        if ((new Date()) - statusUpdate < blinkTime)
            row.className = "trAlarmTableBlink";
        else
            row.className = "trAlarmTable";
    });
}

$(document).ready(function () {
    //if (_currentSiteID() == -1)
    //    document.location = "Default.aspx";
    setInterval(function () { setBlinking(); }, 1000);
    initPage();
});
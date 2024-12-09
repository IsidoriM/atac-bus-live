var firstRender = true;
var deviceID = null;
var pageID = null;
var pageViewModel = null;
var loadingDetails = true;
var currentTool = null;
var pageItems = null;
var commandTypes = null;
var pageLayout = null;
var blinkTime = 10000;
var _deviceParentID = null;
var _device = null;
var _parentAttribs = new Array();
var _parentStatus = null;
var LAYOUT_TREE_ALARMS = 1, LAYOUT_TREE = 2, LAYOUT_ALARMS = 3, LAYOUT_PAGE = 4;
var _status;
var updateStatusInProgress = false;
var checkDataTimer = null;
var treeCreated = false;
var updateStatusCount = 0;
var deviceStatusCount = 0;

var buildUL = function (parent, items) {
    $.each(items, function () {
        if (this.label) {

            if (this.item.AreaID || !this.item.DeviceShowTree) return true;

            var marker = createMarker("divNode" + this.item.DeviceID,
                                        this.item.DeviceName,
                                        this.item.StatusDescr,
                                        this.item.IconId,
                                        this.item.MarkerColor);

            marker.className = "markerTree";

            var li = $("<li style='line-height: 1.8vw; text-align: left;'>" +
                            marker.outerHTML +
                            "<a>" +
                                this.item.DeviceName +
                            "</a>" +
                        "</li>");

            li.appendTo(parent);

            if (this.items && this.items.length > 0) {
                var ul = $("<ul id='ulTree'></ul>");
                ul.appendTo(li);
                buildUL(ul, this.items);
            }
        }
    });
}

function redrawTree(status) {
    for (i = 0; i < status.length; i++) {
        if (status[i].IsArea) continue;
        var divItem = $("#divNode" + status[i].DeviceID)[0];
        if (!divItem) continue;
        updateMarker("divNode" + status[i].DeviceID,
                        status[i].DeviceName,
                        status[i].StatusDescr,
                        status[i].IconId,
                        status[i].MarkerColor);
        divItem.className = "markerTree";
    }
}

function updateTree(status, rebuild) {
    //technological tree update is attached to listener '_addAttribChangeListener'
    //updateTechnologicalTreeListener();
}

function onDeviceNodeEnter(deviceID, locationID, deviceClassID, deviceParentID) {
    var fromParent = false;
    if (!_status)
        return;

    device = _status.filter(function (x) { return x.DeviceID == deviceID })[0];
    if (device) {
        document.location = "ViewLocation.aspx?id=" + locationID + "&devID=" + deviceID + "&devParID=" + deviceParentID;
        return;
    }
    else {
        document.location = "ViewLocation.aspx?id=" + locationID + "&devID=" + deviceID + "&devParID=" + deviceParentID;;
        return;
    }
}

function onAlarmTableEnter(deviceID, locationID, siteID, deviceClassID, deviceParentID) {
    onDeviceNodeEnter(deviceID, locationID, deviceClassID, deviceParentID);
}

function getPage(result) { pageID = result[0].PageID; pageViewModel.currentPage(result[0]); getData(); }
function getPageItem(result) { pageItems = result; }
function getCommandType(result) { commandTypes = result; pageViewModel.commandType(result); getDataAddCount(); }
function getDevice(result) {
    _device = result.filter(function (x) {
        return x.DeviceID == deviceID
    })[0];
    pageViewModel.device(_device);
    getDataAddCount();
}
function getDeviceModelAttrib(result) { pageViewModel.deviceModelAttrib(result); getDataAddCount(); }
function getMultiAttribState(result) { pageViewModel.multiAttribState(result); getDataAddCount(); }
function getMultiAttrib(result) { pageViewModel.multiAttrib(result); getDataAddCount(); }

function updateLayout(mode) {
    if (!window.location.pathname.endsWith("DevicePageExt.aspx")) {
        if (mode == 1) {
            $('#tdMainContent').attr("colspan", 1);
            $('#tdMainLeft')[0].style.display = "block";
            $('#tdMainRight')[0].style.display = "block";
        }
        else if (mode == 2) {
            $('#tdMainContent').attr("colspan", 2);
            $('#tdMainLeft')[0].style.display = "block";
            $('#tdMainRight')[0].style.display = "none";
        }
        else if (mode == 3) {
            $('#tdMainContent').attr("colspan", 2);
            $('#tdMainLeft')[0].style.display = "none";
            $('#tdMainRight')[0].style.display = "block";
        }
        else if (mode == 4) {
            $('#tdMainContent').attr("colspan", 3);
            $('#tdMainLeft')[0].style.display = "none";
            $('#tdMainRight')[0].style.display = "none";
        }
    }
    else {
        $('#tdMainContent').attr("colspan", 3);
        $('#tdMainLeft')[0].style.display = "none";
        $('#tdMainRight')[0].style.display = "none";
    }
}

function updateScrolls(scrollX, scrollY) {
    scrollX = scrollX == 1 ? 'Scroll' : (scrollX == 2 ? 'auto' : 'hidden');
    scrollY = scrollY == 1 ? 'Scroll' : (scrollY == 2 ? 'auto' : 'hidden');
    $('#divPageRoot').css('overflowX', scrollX);
    $('#divPageRoot').css('overflowY', scrollY);
}

var getDataCount = 0;


function getDataAddCount(){
    getDataCount += 1;
    if (getDataCount == 5) {
        loadingDetails = false;
        updateStatus();
        getDataCount = 0;
    }
    
}

function getData() {

        var devID = 0, devTypeID = 0, devModelID = 0;
        if (pageViewModel.currentPage().PageDeviceID > 0)
            devID = pageViewModel.currentPage().PageDeviceID;
        else if (pageViewModel.currentPage().PageDeviceModelID > 0)
            devModelID = pageViewModel.currentPage().PageDeviceModelID;
        else if (pageViewModel.currentPage().PageDeviceTypeID > 0)
            devTypeID = pageViewModel.currentPage().PageDeviceTypeID;

        updateScrolls(pageViewModel.currentPage().PageScrollX, pageViewModel.currentPage().PageScrollY);
        updateLayout(pageViewModel.currentPage().PageLayout);
        pageLayout = pageViewModel.currentPage().PageLayout;

    if ((pageLayout == LAYOUT_ALARMS || pageLayout == LAYOUT_TREE_ALARMS) )
            $('#divLocationAlarms').append($('<div style="height:100%"/>').load('controls/alarmEventTable.html?' + $.cookie("Version"), function () {
                alarmTableInit(onAlarmTableEnter, 0, deviceID);
            }));

        _api("GetList", "AttribAssign", "AttribAssignDeviceModelGet", "0/0", getDeviceModelAttrib);
        _api("GetList", "MultiAttrib", "MultiAttribGet", "0/0/0/NULL", getMultiAttrib);
        _api("GetList", "MultiAttribState", "MultiAttribStateGet", "0/0/0/0/0/NULL/NULL", getMultiAttribState);
        _api("GetList", "CommandType", "CommandTypeGet", "0/0/0/NULL", getCommandType);
        _api("GetList", "Device", "DeviceGet", devID + "/0/0/0/0/" + devTypeID + "/" + devModelID + "/NULL/NULL/NULL/0/0", getDevice);

}

function setBlinking() {
    $('td[id^="evtTd"]').each(function () {
        i = $(this)[0].id.match(/evtTd(\d+)/)[1];
        var date = pageViewModel.statusHistory()[i].StatusHistoryDate();
        var statusUpdate = dateParse(date);
        var row = $("#evtTr" + i)[0];

        if ((new Date()) - statusUpdate < blinkTime) {
            row.className = "trPageAlarmTableBlink";
        }
        else
            row.className = "";
    });
}

function getStatusAttrib(result) {
    result.push.apply(result, _parentAttribs);

    result.sort(function (a, b) {
        var A = a.DeviceName.toLowerCase(), B = b.DeviceName.toLowerCase();
        if (A < B) return -1
        if (A > B) return 1
        return 0;
    });

    _status = result;
    pageViewModel.deviceStatusDevice(arrayObjDistinct(_status, function (x) { return x.DeviceID; }));
    pageViewModel.deviceStatus(_status);
    getDeviceStatusAddCount();
}

function updateStatusCountAdd() {
    updateStatusCount++;

    if (updateStatusCount == 2) {
        updateStatusCount = 0;
        getDeviceStatus();
    }
}
function getParentStatusAttrib(result) {
    _parentAttribs = result;
    updateStatusCountAdd();
}
    
function getStatus(result) {
    result.push.apply(result, _parentStatus);
    pageViewModel.statusMarkers(result);
    getDeviceStatusAddCount();
}

function getParentStatus(result) {
    var status = result.filter(function (x) {
        return x.DeviceTypeID != _device.DeviceModelDeviceTypeID
    });
    status.forEach(function (e) { e.getFromParent = 1; });
    _parentStatus = status;

    updateStatusCountAdd();
}

function getStatusHistory(result) {
    pageViewModel.statusHistory(result);
}

function updateStatusHistory() {

    var devID;

    if ((evtDeviceID > 0 || evtTagID > 0) && evtAttribs && evtAttribs.length > 0) {
        if (evtTagID > 0)
            devID = pageViewModel.deviceStatusTag().filter(function (x) { return x.TagID === evtTagID })[0].DeviceID;
        else
            devID = evtDeviceID;

        _api("GetListObj", "Status", "StatusHistoryGet", {
            DeviceID: devID,
            GetChildren: evtChild,
            HideArea: true,
            HidePML: true,
            MaxPriorityID: statePriorityInfo,
            MaxRows: evtMaxRows,
            AttribList: evtAttribs.map(function (s) { return s.attribID; }).toString(),
            Tenants: [_vars.TenantID]
        }, getStatusHistory);
    }
}

function updateStaffHistory() {
    var devID = null;
    if (staffTagID > 0)
        devID = pageViewModel.deviceStatusTag().filter(function (x) { return x.TagID === staffTagID })[0].DeviceID;
    else
        devID = staffDeviceID == -3 ? _pageDeviceID : staffDeviceID;

    getRFTagHistory(0, devID);
}

function getDeviceStatusAddCount() {
    deviceStatusCount += 1;

    if (deviceStatusCount == 2) {
        deviceStatusCount = 0;
        updateStatusInProgress = false;

            if (firstRender) {
                renderPage(true, deviceID);
                firstRender = false;
            }
            resizeImgPanels();
            resizeLabelFonts();
            updateStatusMarkers();
            redrawPagePopover();
            setTimeout(function () { updateGauges(); }, 500);

            if (pageLayout == LAYOUT_TREE || pageLayout == LAYOUT_TREE_ALARMS)
                updateTree(pageViewModel.statusMarkers());
    }
}

function getDeviceStatus() {

        _api("GetListObj", "Status", "StatusDeviceGet", {
            DeviceID: deviceID,
            GetChildren: true,
            HideArea: true,
            HidePML: true
        }, getStatus);

        _api("GetListObj", "Status", "StatusAttribGet", {
            DeviceID: deviceID,
            GetChildren: true,
            HideArea: true,
            HidePML: true,
            PageID: pageID
        }, getStatusAttrib);

        updateStatusHistory();
}

function updateStatus() {

    if (!deviceID || updateDisabled || pageViewModel.device().length == 0 ||
        loadingDetails || updateStatusInProgress)
        return;

    updateStatusInProgress = true;

    if (pageViewModel.currentPage().PageGetParent) {
        _deviceParentID = pageViewModel.device().DeviceParentID;

        updateStatusCount = 0;

        _api("GetListObj", "Status", "StatusAttribGet", {
            DeviceID: _deviceParentID,
            GetChildren: true,
            HideArea: true,
            HidePML: true,
            PageID: pageID,
            ExcludeDeviceType: _device.DeviceModelDeviceTypeID
        }, getParentStatusAttrib);

        _api("GetListObj", "Status", "StatusDeviceGet", {
            DeviceID: _deviceParentID,
            GetChildren: true,
            HideArea: true,
            HidePML: true
        }, getParentStatus);

    }
    else {
        getDeviceStatus();
    }
}

function initPage() {
    pageViewModel = new PageViewModel(true);
    _api("GetList", "Page", "PageGet", "0/" + deviceID + "/0/0/0", getPage, null, false);
    _addSiteStatusChangedListener(updateStatus);
    setInterval(function () { updateStatus(); }, 5000);//ricarico per aggiornamento valori
}

$(document).ready(function () {
    deviceID = getParam("id");
    initPage();
    setInterval(function () { setBlinking(); }, 1000);
    //RDD
    $('#link-embedded-technological-tree').show();
});
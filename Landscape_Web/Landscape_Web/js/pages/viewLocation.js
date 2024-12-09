var pageViewModel = null;
var action = getParam("action");
var deviceID = getParam("devID");
var deviceParentID = getParam("devParID");
var pageDeviceID = getParam("pageDevID");
var statusID = getParam("stsID");
var locationID = getParam("id");
var selectGate = getParam("selGate") == "1";
var mouseOverSubLocation = false;
var mouseOverSubLocationImg = false;
var treeCreated = false;
var locations;
var locationStatus;
var locationAlarms;
var locationStatusAttribs;
var markers = [];
var divPlanBgHeight = 100;
var divPlanBgWidth = 100;
var divPlanBgPositionX = 0;
var divPlanBgPositionY = 0;
var divPlanMouseX = 0;
var divPlanMouseY = 0;
var mouseX = 0;
var mouseY = 0;
var divPlanMouseZoomX = 0;
var divPlanMouseZoomY = 0;
var divPlanDragX = 0;
var divPlanDragY = 0;
var divPlanDrag = false;
var divMarkerDrag = false;
var divPlanDragEnabled = true;
var zoomMarkerInProgress = false;
var divMarkerDragID = 0;
var divMarkerDragX = 0;
var divMarkerDragY = 0;
var divPlanZoom = 0;
var divPlanMaxZoom = 7;
var divPlanMinZoom = 0;
var divPlanZoomSize = 1.2;
var planImgWidth = 0;
var planImgHeight = 0;
var divPlanDragBgPositionX = 0;
var divPlanDragBgPositionY = 0;
var maxMarkerWidth = 3;
var lastUpdate = "";
var markerAngle = 0;
var notPosMarkerCount = 0;
var redrawZoomMarkerTimer = null;
var lastZoomMarker = 0;
var deviceNodeEnterTimeout = null;
var deviceNodeLeaveTimer = null;
var resizeLocationTimer = null;
var areaShapes = new Array();
var menuMarker;
var menuViewModel = null;
var menuModePlan = 0;
var menuModeDevice = 1;
var menuModeArea = 2;
var menuModeLink = 3;
var filterViewModel;
var subLocationViewModel;
var prevDivPlanMouseX = 0;
var prevDivPlanMouseY = 0;
var updStatusInProgress = false;
var redrawTimer = null;
var zoomLabelTimer = null;
var pinchZoom = 0;
var pinchTimer = null;
var pinchInProgress = false;
var pageID = null;
var pageItems;
var commandTypes;
var firstRender = true;
var _deviceParentID = null;
var _device = null;
var lastTap = null;
var fullScreenPlanClick = false;
var _rebuildStatus = false;
var filteredLocationStatus = [];
var notPosMarkerCount;
var globalMarkerListeners = false;
var touchDevice = false;
var locationInfo;
var planLoaded = false;
var mrkLoclastTap = null;

var buildUL = function (parent, items) {
    $.each(items, function () {
        if (this.label) {

            if (this.item.AreaID || !this.item.DeviceShowTree) return true;

            var marker = createMarker("divNode" + this.item.ElementID,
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

function updateStatusMarkers() {
    for (i = 0; i < locationStatus.length; i++) {
        if (!$("#markerDevice" + locationStatus[i].ElementID)[0])
            continue;

        updateMarker("markerDevice" + locationStatus[i].ElementID,
            locationStatus[i].DeviceName,
            locationStatus[i].StatusDescr,
            locationStatus[i].IconId,
            locationStatus[i].MarkerColor);

        if (locationStatus[i].MultiAttribStatePriorityID != statePriorityAlarm &&
            locationStatus[i].MultiAttribStatePriorityID != statePriorityOffline &&
            locationStatus[i].MultiAttribStatePriorityID != statePriorityFailure) {
            marker = $("#markerDevice" + locationStatus[i].ElementID);
            if (marker[0] != undefined && marker.hasClass("markerBlink"))
                marker.removeClass("markerBlink");
        }
    }
}

function redrawTree(status) {
    var divItem;
    for (i = 0; i < status.length; i++) {
        if (status[i].IsArea) continue;
        divItem = $("#divNode" + status[i].ElementID)[0];
        if (!divItem) continue;
        updateMarker("divNode" + status[i].ElementID,
            status[i].DeviceName,
            status[i].StatusDescr,
            status[i].IconId,
            status[i].MarkerColor);
        divItem.className = "markerTree";
    }
}

function onDeviceNodeEnter(deviceID, locationID, deviceClassID, deviceParentID) {

    if (!planLoaded) {
        showTechTree(false, true);
        $.alert("§§TEXT/NO_PLAN", { type: 'info', closeTime: 6000 });
        return;
    }

    hideTechTree();
    redrawMarkers();

    var fromParent = false;
    if (markers == null || !locationStatus)
        return;

    zoomMarkerInProgress = true;

    if (lastZoomMarker) {
        marker = markers.filter(function (x) { return x.deviceID.indexOf(lastZoomMarker + "-") == 0 })[0];
        marker.div.className = "marker";
    }

    device = locationStatus.filter(function (x) { return x.DeviceID == deviceID })[0];
    if (device) {
        if (device.LocationID != getParam("id") && device.DeviceSubLocationID != getParam("id")) {
            document.location = "ViewLocation.aspx?id=" + device.LocationID + "&devID=" + deviceID;
            return;
        }
    }
    else {
        if (locationID > 0 && locationID != getParam("id")) {
            document.location = "ViewLocation.aspx?id=" + locationID + "&devID=" + deviceID;
            return;
        }
    }

    /////////////////////

    marker = markers.filter(function (x) { return x.deviceID.indexOf(deviceID + "-") == 0 })[0];

    if (marker == undefined) {
        marker = markers.filter(function (x) { return x.deviceID == deviceParentID })[0];
        fromParent = true;
    }

    if (marker == undefined)
        return;

    marker.div.className = "markerSelect";

    /////////////////////
    if (deviceNodeLeaveTimer)
        clearTimeout(deviceNodeLeaveTimer);

    deviceNodeLeaveTimer = setTimeout(function () {
        var marker = markers.filter(function (x) { return x.deviceID.indexOf(lastZoomMarker + "-") == 0 })[0];
        $(marker.div).popover('hide');
        marker.div.className = "marker";
    }, 3000);

    //if (lastZoomMarker != deviceID)
        zoomMarker(marker);
    //else
    //    $(marker.div).popover('show');

    lastZoomMarker = fromParent ? deviceParentID : deviceID;

    setTimeout(function () {
        zoomMarkerInProgress = false;
    }, 500)
}


function statusToTree(list) {
    var map = {}, node, roots = [], i;
    for (i = 0; i < list.length; i += 1) {
        map[list[i].DeviceID] = i;
    }
    for (i = 0; i < list.length; i += 1) {
        node = list[i];
        node.text = node.DeviceName;
        node.icon = "glyphicon-music";

        if (node.DeviceParentID !== 0) {
            if (typeof (list[map[node.DeviceParentID]].nodes) == "undefined")
                list[map[node.DeviceParentID]].nodes = [];

            list[map[node.DeviceParentID]].nodes.push(node);
        } else {
            roots.push(node);
        }
    }
    return roots;
}

//var first = true;

//function updateTree(status, rebuild) {
//    if (!first)
//        return;

//    var tree = statusToTree(status);

//    first = false;
//    $('#divTree').treeview({
//        data: tree,
//        borderColor: 'transparent',
//        backColor: 'transparent'
//    });
//}


//


function updateTree(status, rebuild) {
   //technological tree update is attached to listener '_addAttribChangeListener'
    //updateTechnologicalTreeListener();
}

var markerObj = function () {
    this.deviceID = -1;
    this.div = null;
    this.left = -1;
    this.top = -1;
    this.nodeLevel = -1;
};

function scaleMode() {
    //true: adapt width, false: adapt height
    var divPlan = document.getElementById("divPlan");
    return (divPlan.clientWidth / planImgWidth) < (divPlan.clientHeight / planImgHeight);
}

function toViewPos(top, left) {
    var divPlan = document.getElementById("divPlan");
    if (scaleMode()) {
        r = divPlan.clientWidth * divPlanBgWidth / 100;
        left = left / (planImgWidth / r) + divPlanBgPositionX | 0;
        top = top / (planImgWidth / r) + divPlanBgPositionY | 0;
    }
    else {
        r = divPlan.clientHeight * divPlanBgHeight / 100;
        left = left / (planImgHeight / r) + divPlanBgPositionX | 0;
        top = top / (planImgHeight / r) + divPlanBgPositionY | 0;
    }
    return {
        top: top,
        left: left
    };
}

function toImgPos(top, left) {
    var divPlan = document.getElementById("divPlan");
    if (scaleMode()) {
        r = divPlan.clientWidth * divPlanBgWidth / 100;
        left = planImgWidth / r * (left - divPlanBgPositionX) | 0;
        top = planImgWidth / r * (top - divPlanBgPositionY) | 0;
    }
    else {
        r = divPlan.clientHeight * divPlanBgHeight / 100;
        left = planImgHeight / r * (left - divPlanBgPositionX) | 0;
        top = planImgHeight / r * (top - divPlanBgPositionY) | 0;
    }
    return {
        top: top,
        left: left
    };
}

function addMarker(id, name, statusDescr, iconId, left, top, color, nodeLevel, deviceTypeID, deviceID) {

    var container_width = planImgWidth;
    var container_height = planImgHeight;
    var radius, step, pos;
    var marker = new markerObj();
    var markerDiv = createMarker("markerDevice" + id, name, statusDescr, iconId, color, deviceID, deviceTypeID);

    if (left == 0 && top == 0) {
        radius = planImgHeight * 0.2;
        step = (2 * Math.PI) / notPosMarkerCount;

        left = container_width / 2 + radius * Math.cos(markerAngle);
        top = container_height / 2 + radius * Math.sin(markerAngle);

        markerDiv.style.opacity = 0.6;
        markerAngle += step;
    }

    marker.left = left;
    marker.top = top;

    pos = toViewPos(top, left)
    markerDiv.style.left = pos.left + 'px';
    markerDiv.style.top = pos.top + 'px';

    marker.deviceID = id;
    marker.div = markerDiv;
    marker.nodeLevel = nodeLevel;

    markers[markers.length] = marker;
    divPlan.appendChild(markerDiv);
    return markerDiv;
}

function redrawPopover() {
    if (locationStatusAttribs == null || locationStatus == null)
        return;
    
    $('.marker').each(function () {
        var iconImg = "";
        var deviceStatus;
        var deviceAttribs;
        var attribString = "";
        var attrTbl = "<table border='0'>{0}</table>";
        var devRowImg = "<tr><td class='popoverDeviceName'>{1}<br/><img src='{0}' style='height:4vw'/></td></tr><tr><td style='height:2vh'></td></tr>";
        var devRow = "<tr><td class='popoverDeviceName' colspan='2'>{0}</td></tr>";
        var attrRow = "<tr><td class='popoverAttribName'>{0}&nbsp;<strong>{1}</strong></td></tr>";
        var alrmRow = "<tr><td class='popoverAttribName'>{0}&nbsp;<span style='background-color:{3}'>&nbsp;<strong>{1}</strong></span></td></tr>"
        var parentRow = "<tr><td class='popoverAttribName'>§§TEXT/SOURCE&nbsp;<strong>{0}</strong></td></tr>";
        var atTag = "<div class='PopoverAttribName'>";
        var atTagE = "</div>";
        var deviceID = $(this)[0].id.match(/markerDevice(\d+)/)[1];
        deviceAttribs = locationStatusAttribs.filter(function (x) { return x.DeviceID == deviceID && x.ToolTip == true });
        deviceStatus = locationStatus.filter(function (x) { return x.DeviceID == deviceID })[0];

        if (!deviceStatus)
            return false;

        if (deviceStatus.IconImgId > 0) {
            iconImg = "data:image;base64," + _icons[deviceStatus.IconImgId].IconImg;
            attribString = devRowImg.format(iconImg, deviceStatus.DeviceName);
        }
        else {
            attribString = devRow.format(deviceStatus.DeviceName);
        }

        attribString += attrRow.format("§§TEXT/TYPE", deviceStatus.DeviceTypeName) +
                        attrRow.format("§§TEXT/MODEL", deviceStatus.DeviceModelName);

        attribString += deviceStatus.DeviceSerialNumb != "" ?
            attrRow.format("S/N:", deviceStatus.DeviceSerialNumb) :
            "";

        $(deviceAttribs).each(function () {
            if (deviceStatus.StatusAttribID != $(this)[0].AttribID)
                attribString += attrRow.format($(this)[0].AttribName + ": ", $(this)[0].DisplayValue);
        });

        attribString += deviceStatus.StatusDescr != "" ?
            alrmRow.format("", deviceStatus.StatusDescr, deviceStatus.TextColor, deviceStatus.TextBgColor) :
            alrmRow.format("", "Stato: <strong>§§TEXT/UNASSIGNED</strong>", "white", "darkgray");

        if (deviceStatus.FromParent && deviceStatus.StatusDeviceParentID > 0) {
            attribString += parentRow.format(deviceStatus.StatusDeviceParentName);
        }
        if (deviceStatus.FromChildren && deviceStatus.StatusDeviceChildID > 0) {
            attribString += parentRow.format(deviceStatus.StatusDeviceChildName);
        }

        $(this)[0].setAttribute("data-content", attrTbl.format(attribString));
        if ($(this).data()['bs.popover'] && $(this).data()['bs.popover'].tip().hasClass('in')) {
            //aggiornamento popover attivo
            $(this).data()['bs.popover'].tip().find(".popover-content").html(attribString)
        }
    });

    enablePopOvers();
}

function redrawMarkers() {

    var i, marker, pos, newWidth, newHeight;
    for (i = 0; i < markers.length; i++) {
        marker = markers[i];
        pos = toViewPos(marker.top, marker.left);

        newWidth = 1.1 + (divPlanZoom * 0.1);
        //newWidth = 1.22 + (divPlanZoom * 0.2);
        newHeight = newWidth;

        markers[i].div.style.left = pos.left + 'px';
        markers[i].div.style.top = pos.top + 'px';
        if (!divPlanDrag)
            markers[i].div.style.visibility = 'visible';
        markers[i].div.style.width = newWidth + 'vw';
        markers[i].div.style.height = newHeight + 'vw';
        markers[i].div.style.marginLeft = "-" + newWidth / 2 + 'vw';
        markers[i].div.style.marginTop = "-" + newHeight / 2 + 'vw';
    }
    redrawPopover();
}

function addPlanListeners() {
    $('#divPlan').off('mousemove touchmove'); // 'mousemove touchmove'
    $('#divPlan').on('mousemove touchmove', function (e) { // 'mousemove touchmove'

        if (pinchInProgress)
            return;

        var pos;
        var divPlan = document.getElementById("divPlan");
        var offset = $(this).offset();

        //RDD
        startMapBarTimeout();

        if (e.targetTouches != undefined) {
            var x = e.targetTouches[0].pageX - offset.left | 0;
            var y = e.targetTouches[0].pageY - offset.top | 0;
            //  console.log("mousemove " + e.targetTouches[0].pageX + " " + e.targetTouches[0].pageY);
        }
        else {
            var x = e.pageX - offset.left | 0;
            var y = e.pageY - offset.top | 0;
        }

        divPlanMouseX = x;
        divPlanMouseY = y;
        document.body.style.cursor = divPlanDrag ? 'move' : 'default';
        pos = toImgPos(divPlanMouseY, divPlanMouseX);
        divPlanMouseZoomX = pos.left;
        divPlanMouseZoomY = pos.top;
        //RDD
        //divInfo.innerHTML = "[" + divPlanMouseZoomX + ", " + divPlanMouseZoomY + "]";
        //RDD
        //divInfo_NEW.innerHTML = "[" + divPlanMouseZoomX + ", " + divPlanMouseZoomY + "]";

        if (divPlanDrag)
            movePlan();
        else if (divMarkerDrag)
            moveMarker();
    });

    $('#divPlan').off('mousedown');
    $("#divPlan").on("mousedown", function (event) {

        if (divMarkerDrag || mouseOverSubLocation ||
            (typeof event.target.className == "string" && event.target.className.indexOf("formButton") > -1) ||
            event.target.className == "marker" ||
            event.target.className == "imgPage" ||
            event.target.className == "lblPage" ||
            event.target.className == "pnlImgPage")
            return;

        event.which = event.which ? event.which : 1;

        switch (event.which) {
            case 1: // left click

                if (!divPlanDragEnabled || dragAreaVertex || newPolyInProgress)
                    return;

                divPlanDragX = divPlanMouseX;
                divPlanDragY = divPlanMouseY;
                divPlanDragBgPositionX = divPlanBgPositionX;
                divPlanDragBgPositionY = divPlanBgPositionY;
                divPlanDrag = true;
                //hideMarkers();
                disablePopOvers();
                clearAreas();
                break;
            case 3:// right click

                disablePopOvers();

                if (!newPolyInProgress)
                    break;

                newPolyInProgress = false;
                disableEditArea();
                saveCurrentArea();
                break;
        }

        setTimeout(function () {
            // reset menu mode
            if (menuViewModel.mode() != menuModePlan)
                menuViewModel.mode(menuModePlan);
        }, 500)

    });
}

function saveMarkerPos(devID) {
    var device = locationStatus.filter(function (x) { return x.DeviceID == devID })[0];
    marker = markers.filter(function (x) { return x.deviceID.indexOf(devID + "-") > -1 })[0];
    marker.left = divPlanMouseZoomX;
    marker.top = divPlanMouseZoomY;
    marker.div.style.opacity = 1;
    isSubPlan = device.DeviceSubLocationID == locationID ? true : false;
    _api("GetInt", "Device", "DevicePosUpd", devID + "/" + divPlanMouseZoomX + "/" + divPlanMouseZoomY + "/" + isSubPlan, null, true);
    divMarkerDrag = false;
    enablePopOvers();
    //updateLocationStatus(true);
    //redrawPopover();
}

function onMarkerClick(e) {

    if (e.pointers[0].which == 1) {
        var id = $(e.target).attr('id');
        var deviceID = $(e.target)[0].id.match(/markerDevice(\d+)/)[1];
        var device = locationStatus.filter(function (x) { return x.DeviceID == deviceID })[0];

        if (linkDeviceMode) {
            setDeviceLink(deviceID);
        }
        else if (divMarkerDrag) {
            saveMarkerPos(deviceID);
        }
        else {
            goToDevicePage(device);
        }
    }
}

function addMarkerListeners() {

    $('.marker').popover({ html: true, container: 'body' });

    if (globalMarkerListeners)
        return;

    globalMarkerListeners = true;

    setTimeout(function () {

        $('.marker').each(function () {
            var $this = $(this);
            var mc = new Hammer(this);
            mc.get('doubletap').set({ interval: 2000 });

            mc.on("tap", function (e) {

                if (e.pointerType == "touch")
                    return;

                // workaround for multiple tap trigger
                if ((!mrkLoclastTap || (new Date()) - mrkLoclastTap > 600)) {
                    onMarkerClick(e);
                    mrkLoclastTap = new Date();
                }
            });
            mc.on("doubletap", function (e) {
                onMarkerClick(e);
            });
        });

    }, 500);

    $(document).on("mouseenter", ".marker", function () {
        divPlanDragEnabled = false;
        if (menuViewModel.mode() != menuModeDevice)
            menuViewModel.mode(menuModeDevice);
    });

    $(document).on("mouseleave", ".marker", function () {
        divPlanDragEnabled = true;
        if (menuViewModel.mode() != menuModePlan)
            menuViewModel.mode(menuModePlan);
    });

    
}

function hidePage() {
    $('#divPageRoot').hide();
}

function showPage() {
    if (!firstRender)
        $('#divPageRoot').fadeIn();
}

function hideMarkers() {
    var marker;
    for (i = 0; i < markers.length; i++) {
        marker = markers[i];
        markers[i].div.style.visibility = 'hidden';
    }
}

function onBtnPlusClick() {
    divPlanDrag = false;
    zoomIn(divPlan.clientWidth * 0.5, divPlan.clientHeight * 0.5);
}

function onBtnMinusClick() {
    divPlanDrag = false;
    zoomOut(divPlan.clientWidth * 0.5, divPlan.clientHeight * 0.5);
}


function setPagePosition() {

    var planWidth, planHeight, planHeightPx, planWidthPx;
    var divPlan = document.getElementById("divPlan");
    var divPageRoot = document.getElementById("divPageRoot");

    divPageRoot.style.left = divPlan.style.backgroundPositionX;
    divPageRoot.style.top = divPlan.style.backgroundPositionY;

    if (scaleMode()) {
        planWidth = divPlanBgWidth;
        planHeightPx = divPlan.clientWidth * (planImgHeight / planImgWidth);
        planHeight = (planWidth * planHeightPx) / divPlan.clientHeight;
    }
    else {
        planHeight = divPlanBgHeight;
        planWidthPx = divPlan.clientHeight * (planImgWidth / planImgHeight);
        planWidth = (planHeight * planWidthPx) / divPlan.clientWidth;
    }

    divPageRoot.style.width = planWidth + "%";
    divPageRoot.style.height = planHeight + "%";
    resizeImgPanels();
    resizeLabelFonts();
    showPage();
}

function fitPlan() {
    disablePopOvers();
    clearAreas();
    divPlanBgHeight = 100;
    divPlanBgWidth = 100;
    divPlanBgPositionX = 0;
    divPlanBgPositionY = 0;
    divPlanZoom = 0;
    divPlanDrag = false;

    if (scaleMode()) {
        divPlan.style.backgroundSize = "100% auto";
    }
    else {
        divPlan.style.backgroundSize = "auto 100%";
    }

    divPlan.style.backgroundPositionX = divPlanBgPositionX + "px";
    divPlan.style.backgroundPositionY = divPlanBgPositionY + "px";
    centerPlan();
    updateZoomLabel();
    setPagePosition();
}

function onBtnFitClick() {
    fitPlan();
}

function centerPlan() {

    var divCenter, planCenter;
    var divPlan = document.getElementById("divPlan");

    if (scaleMode()) {
        divCenter = divPlan.clientHeight * 0.5;
        planCenter = planImgHeight * (divPlan.clientWidth / planImgWidth) * 0.5;
        divPlanBgPositionY = divCenter - planCenter;
        divPlan.style.backgroundPositionY = divPlanBgPositionY + "px";
    }
    else {
        divCenter = divPlan.clientWidth * 0.5;
        planCenter = planImgWidth * (divPlan.clientHeight / planImgHeight) * 0.5;
        divPlanBgPositionX = (divCenter - planCenter);
        divPlan.style.backgroundPositionX = divPlanBgPositionX + "px";
    }

    redrawObjects();
    setPagePosition();
}

$('body').mouseup(function (event) {
    if (zoomMarkerInProgress || divMarkerDrag)
        return;

    if (divPlanDrag) {
        resizeImgPanels();
        resizeLabelFonts();
    }

    var divPlan = document.getElementById("divPlan");
    document.body.style.cursor = 'default';
    divPlan.style.imageRendering = "auto";
    divPlanDrag = false;
    circleMouseUp();
    redrawObjects();

});

$(window).on("window:resize", function (e) {
    if (resizeLocationTimer)
        clearTimeout(resizeLocationTimer);

    hideMarkers();
    fitPlan();
    redrawObjects();

    resizeLocationTimer = setTimeout(function () {
        fitPlan();
        redrawObjects();
    }, 500);
})

function moveMarker() {
    var marker = $('div[id^="markerDevice' + divMarkerDragID + '-"]')[0];
    marker.style.left = divPlanMouseX + "px";
    marker.style.top = divPlanMouseY + "px";
}

function movePlan() {
    var divPlan = document.getElementById("divPlan");
    divPlanBgPositionX = divPlanDragBgPositionX + divPlanMouseX - divPlanDragX;
    divPlanBgPositionY = divPlanDragBgPositionY + divPlanMouseY - divPlanDragY;
    divPlan.style.backgroundPositionX = divPlanBgPositionX + "px";
    divPlan.style.backgroundPositionY = divPlanBgPositionY + "px";
    divPlan.style.imageRendering = "pixelated";
    setPagePosition();
    redrawMarkers();
}

function zoomByPinch(zoomIN, ev) {
    pinchInProgress = true;

    clearTimeout(pinchTimer);
    pinchTimer = setTimeout(function () {
        pinchZoom = 0;
        pinchInProgress = false;
    }, 1000);

    var offset = $('#divPlan').offset();
    divPlanMouseX = ev.detail.center.x - offset.left | 0;;
    divPlanMouseY = ev.detail.center.y - offset.top | 0;

    pinchZoom = zoomIN ? pinchZoom + 1 : pinchZoom - 1;

    if (pinchZoom >= 2) {
        pinchZoom = 0;
        zoomIn(divPlanMouseX, divPlanMouseY);
    }
    else if (pinchZoom <= -2) {
        pinchZoom = 0;
        zoomOut(divPlanMouseX, divPlanMouseY);
    }
}

function addWheelHandler() {
    var panTimer = null;
    var target = $("#divPlan")[0];

    if (divPlan.addEventListener)
        target.addEventListener("mousewheel", MouseWheelHandler, false);
    else
        target.attachEvent("onmousewheel", MouseWheelHandler);

    // workaround for Hammer JS halt on Chrome
    var region = ZingTouch.Region($("#divPlanCont")[0]);

    zingTouchAllowEvents(region)

    region.bind(target, 'pinch', function (e) { //DISABILITATO CAUSA BLOCCO BROWSER SU ALL-IN-ONE
        zoomByPinch(false, e);
    })

    region.bind(target, 'expand', function (e) {
        zoomByPinch(true, e);
    })

    region.bind(target, 'pan', function (e) {
        if (divPlanDrag)
            return;

        clearTimeout(panTimer);
        //var offset = $('#divPlan').offset();
        //divPlanMouseX = e.detail.events[0].clientX - offset.left | 0;;
        //divPlanMouseY = e.detail.events[0].clientY - offset.top | 0;
        $("#divPlan").mouseup();
        $("#divPlan").mousedown();
        panTimer = setTimeout(function () {
            $("#divPlan").mouseup();
        }, 500)
    })
}

function resetQuality() {
    var divPlan = document.getElementById("divPlan");
    divPlan.style.imageRendering = "auto";
}

function redrawZoomMarkers(marker) {
    redrawObjects();
    document.getElementById("divPlan").style.transition = "";
    //$(marker.div).popover('show'); //mostra il pop-over sul marker evidenziato
}

//function destroyAllPopOver() {
//    $('div[id^="markerDevice"]').each(function () {
//        $(this).popover('destroy');
//    });
//}

function disablePopOvers() {
    $('div[id^="markerDevice"]').each(function () {
        $(this).popover('disable');
    });
}

function enablePopOvers() {
    $('div[id^="markerDevice"]').each(function () {
        $(this).popover('enable');
    });
}

$('#divSubPlan').mouseenter(function () {
    mouseOverSubLocation = true;
});

$('#divSubPlan').mouseleave(function () {
    redrawZoomMarkerTimer = setTimeout(function () {
        if (mouseOverSubLocationImg) return;
        if (mouseOverSubLocation) hideSubPlan();
        mouseOverSubLocation = false;
    }, 500)
});

$('#divSubPlanImg').mouseenter(function () {
    mouseOverSubLocationImg = true;
});

$('#divSubPlanImg').mouseleave(function () {
    mouseOverSubLocationImg = false;
});

function zoomMarker(marker) {
    var divCenterX, divCenterY, planPointX, planPointY;
    var divPlan = document.getElementById("divPlan");

    disablePopOvers();
    clearAreas();
    hideMarkers();
    hidePage();
    //startMapBarTimeout();

    divPlan.style.transition = "all 0.5s";
    divPlanZoom = 2;
    divPlanBgHeight = ((1 + (divPlanZoomSize - 1) * divPlanZoom)) * 100 | 0;

    divCenterX = divPlan.clientWidth * 0.5;
    divCenterY = divPlan.clientHeight * 0.5;

    if (scaleMode()) {
        r = divPlan.clientWidth * divPlanBgWidth / 100;
        planPointX = marker.left / (planImgWidth / r);
        planPointY = marker.top / (planImgWidth / r);
        divPlanBgPositionX = (divCenterX - planPointX) | 0;
        divPlanBgPositionY = (divCenterY - planPointY) | 0;
        divPlan.style.backgroundSize = divPlanBgWidth + "% auto";
    }
    else {
        r = divPlan.clientHeight * divPlanBgHeight / 100;
        planPointX = marker.left / (planImgHeight / r);
        planPointY = marker.top / (planImgHeight / r);
        divPlanBgPositionX = (divCenterX - planPointX) | 0;
        divPlanBgPositionY = (divCenterY - planPointY) | 0;
        divPlan.style.backgroundSize = "auto " + divPlanBgHeight + "%";
    }

    divPlan.style.backgroundPositionX = divPlanBgPositionX + "px";
    divPlan.style.backgroundPositionY = divPlanBgPositionY + "px";

    redrawZoomMarkerTimer = setTimeout(function () {
        redrawZoomMarkers(marker);
        setPagePosition();
    }, 600)
}

function updateZoomLabel() {
    $("#divZoom")[0].style.visibility = "visible";
    $("#divZoomLabel").html((divPlanZoom + 1) + "x");

    if (zoomLabelTimer)
        clearTimeout(zoomLabelTimer);

    zoomLabelTimer = setTimeout(function () {
        $("#divZoom")[0].style.visibility = "hidden";
    }, 2000)
}

function zoomIn(x, y) {

    var divPlan = document.getElementById("divPlan");
    disablePopOvers();
    hideMarkers();
    clearAreas();
    divPlan.style.imageRendering = "pixelated";
    //divPlan.style.transition = "background-size .2s ease-in, background-position .2s ease-in";

    setTimeout(resetQuality, 500);
    if (divPlanZoom + 1 <= divPlanMaxZoom) {

        divPlanBgPositionX -= (x - divPlanBgPositionX) * (divPlanZoomSize - 1);
        divPlanBgPositionY -= (y - divPlanBgPositionY) * (divPlanZoomSize - 1);
        divPlanZoom += 1;

        if (scaleMode()) {
            divPlanBgWidth *= divPlanZoomSize;
            divPlan.style.backgroundSize = divPlanBgWidth + "% auto";
        }
        else {
            divPlanBgHeight *= divPlanZoomSize;
            divPlan.style.backgroundSize = "auto " + divPlanBgHeight + "%";
        }

        divPlan.style.backgroundPositionX = divPlanBgPositionX + "px";
        divPlan.style.backgroundPositionY = divPlanBgPositionY + "px";
    }

    if (redrawTimer) clearInterval(redrawTimer);
    redrawTimer = setTimeout(redrawObjects, 500);
    updateZoomLabel();
    setPagePosition();
}

function zoomOut(x, y) {
    var divPlan = document.getElementById("divPlan");
    disablePopOvers();
    hideMarkers();
    clearAreas();
    divPlan.style.imageRendering = "pixelated";
    //divPlan.style.transition = "background-size .2s ease-in, background-position .2s ease-in";
    setTimeout(resetQuality, 500);

    if (divPlanZoom - 1 >= divPlanMinZoom) {
        var divPlan = document.getElementById("divPlan");

        divPlanBgPositionX -= (x - divPlanBgPositionX) * (1 / divPlanZoomSize - 1);
        divPlanBgPositionY -= (y - divPlanBgPositionY) * (1 / divPlanZoomSize - 1);
        divPlanZoom -= 1;

        if (scaleMode()) {
            divPlanBgWidth /= divPlanZoomSize;
            divPlan.style.backgroundSize = divPlanBgWidth + "% auto";
        }
        else {
            divPlanBgHeight /= divPlanZoomSize;
            divPlan.style.backgroundSize = "auto " + divPlanBgHeight + "%";
        }

        divPlan.style.backgroundPositionX = divPlanBgPositionX + "px";
        divPlan.style.backgroundPositionY = divPlanBgPositionY + "px";
    }

    if (redrawTimer) clearInterval(redrawTimer);
    redrawTimer = setTimeout(redrawObjects, 500);
    updateZoomLabel();
    setPagePosition();
}

function MouseWheelHandler(e) {
    e.preventDefault(); // prevent browser scroll
    if (mouseOverSubLocation)
        return;

    var divPlan = document.getElementById("divPlan");
    var e = window.event || e;
    var delta = Math.max(-1, Math.min(1, (e.wheelDelta || -e.detail)));

    if (delta == 1)
        zoomIn(divPlanMouseX, divPlanMouseY);
    else
        zoomOut(divPlanMouseX, divPlanMouseY);
}

var hideSubPlanTimer = null;
function showSubLocImg(top) {
    var divLeft, imgHeight, divWidth;
    divLeft = parseInt($('#divSubPlan')[0].style.left, 10);
    imgHeight = $('#divSubPlanImg')[0].clientHeight;
    divWidth = $('#divSubPlan')[0].clientWidth;
    $('#divSubPlanImg')[0].style.left = divLeft + (divWidth * .6) + "px";
    $('#divSubPlanImg')[0].style.top = (top - imgHeight) + "px";
    $('#divSubPlanImg')[0].style.visibility = "visible";

    if (hideSubPlanTimer) clearTimeout(hideSubPlanTimer);
    hideSubPlanTimer = setTimeout(function () { hideSubLocImg(); }, 3000);
}

function hideSubLocImg() {
    $('#divSubPlanImg')[0].style.visibility = "collapse";
}

function SubLocationModel() {
    self = this;
    self.subLocations = ko.observableArray([]);
    self.onSubLocationClick = function (data, event) {
        document.location = "ViewLocation.aspx?id=" + data.LocationID;
    }
    self.subLocationOver = function (data, event) {
        $('#imgSubPlan')[0].src = "data:image;base64," + data.PlanThumb;
        hideSubLocImg();
        setTimeout(function () {
            showSubLocImg($(event.currentTarget).offset().top);
        }, 100);
    };
    self.subLocationOut = function (item) {

    };
    self.subLocationThumbSrc = function (locationID) {
        if (!locationID)
            return null;

        subLocation = self.subLocations().filter(function (x) {
            return x.LocationID == locationID;
        })[0];

        return "data:image;base64," + subLocation.PlanThumb;
    };
    return self;
}

var subPlanMouseX, subPlanMouseY;

$('#divSubPlan').on('mousemove', function (e) {
    subPlanMouseX = e.pageX;
    subPlanMouseY = e.pageY;
});

function MenuViewModel() {
    self = this;
    self.menu = ko.observable();
    self.mode = ko.observable(0);
    self.isAreaMode = ko.computed(function () { return self.mode() == menuModeArea; }, this);
    self.isDeviceMode = ko.computed(function () { return self.mode() == menuModeDevice; }, this);
    self.isPlanMode = ko.computed(function () { return self.mode() == menuModePlan; }, this);
    self.isLinkMode = ko.computed(function () { return self.mode() == menuModeLink; }, this);
    return self;
}
function createMenu(deviceID, deviceTypeID) {

    var menuList = [];

    if (_vars.RoleID == adminRoleID)
        menuList.push({
            text: '§§TEXT/VERTEX',
            action: function () { editArea(); },
            visible: isAreaMode
        });

    if (_vars.RoleID == adminRoleID)
        menuList.push({
            text: '§§TEXT/REDRAW_AREA',
            action: function () { createArea(); },
            visible: isAreaMode
        });

  //  if ($.inArray(deviceTypeID, streamingDeviceTypeID) != -1)
        //menuList.push({
        //    text: 'Mostra video',
        //    visible: isDeviceMode,
        //    action: function () {
        //        startStreaming(11);
        //    }
        //});

    if (_vars.RoleID == adminRoleID || _vars.RoleID == operatorRoleID)
        menuList.push({
            text: '§§TEXT/CONFIGURE',
            visible: isDeviceMode,
            action: function () {
                window.open('ConfigDevice.aspx?id=' + deviceID, 'name');
            }
        });

    if (_vars.RoleID == adminRoleID)
        menuList.push({
            text: '§§TEXT/CONNECT',
            visible: isDeviceMode,
            action: function () {
                startDeviceLink(deviceID);
            }
        });

    if (_vars.RoleID == adminRoleID || _vars.RoleID == operatorRoleID)
        menuList.push({
            text: '§§TEXT/MOVE',
            visible: isDeviceMode,
            action: function () {
                //destroyAllPopOver();
                disablePopOvers();
                divMarkerDrag = true;
                divMarkerDragID = deviceID;
                clearDeviceLinks();
            }
        });

    if (_vars.RoleID == adminRoleID)
        menuList.push({
            text: '§§TEXT/DELETE',
            visible: isLinkMode,
            action: function () {
                removeDeviceLink(linkDeviceID1);
            }
        });

    if (menuList.length > 0)
        menuList.push({
            text: '§§TEXT/CANCEL',
            visible: mode,
            action: function () { }
        });

    if (menuList.length > 0)
        return menuList;
}

function startDeviceLink(DeviceID) {
    linkDeviceMode = true;
    linkDeviceID1 = DeviceID;
    $.alert("§§TEXT/DEV_CONNECT",
            { type: 'info', closeTime: 3000 });
}

function setDeviceLink(linkDeviceID2) {
    setTimeout(function () { linkDeviceMode = false; }, 1000);
    _api("GetInt", "Device", "DeviceLinkUpd", linkDeviceID1 + "/" + linkDeviceID2);
    locationStatus.filter(function (x) {
        return x.DeviceID == linkDeviceID1 && !x.IsArea
    })[0].DeviceLinkID = linkDeviceID2;
}

function removeDeviceLink(removeDeviceLink) {
    _api("GetInt", "Device", "DeviceLinkUpd", linkDeviceID1 + "/0");
    locationStatus.filter(function (x) {
        return x.DeviceID == linkDeviceID1 && !x.IsArea
    })[0].DeviceLinkID = null;
    redrawObjects();
}

function addMarkers(status) {
    
    markers = [];
    $('.marker').remove();

    notPosMarkerCount = status.filter(function (x) { return x.DevicePlanPosX == 0 && x.DevicePlanPosY == 0 }).length;

    for (i = 0; i < status.length; i++) {

        if (status[i].AreaID || !status[i].DeviceShowPlan)
            continue;

        if (status[i].LocationID == locationID)
            addMarker(status[i].ElementID,
                status[i].DeviceName,
                status[i].StatusDescr,
                status[i].IconId,
                status[i].DevicePlanPosX,
                status[i].DevicePlanPosY,
                status[i].MarkerColor,
                status[i].NodeLevel,
                status[i].DeviceTypeID,
                status[i].DeviceID);

        else if (status[i].DeviceSubLocationID == locationID)
            addMarker(status[i].ElementID,
                status[i].DeviceName,
                status[i].StatusDescr,
                status[i].IconId,
                status[i].DeviceSubPlanPosX,
                status[i].DeviceSubPlanPosY,
                status[i].MarkerColor,
                status[i].NodeLevel,
                status[i].DeviceTypeID,
                status[i].DeviceID);
    }

    ko.cleanNode($("#divPlan")[0]);
    menuViewModel = MenuViewModel();
    menuViewModel.menu = createMenu;
    ko.applyBindings({
        menu: menuViewModel,
        page: pageViewModel
    }, $("#divPlan")[0]);

    addPlanListeners();
    addMarkerListeners();
}


function updateNullAreas() {
    nullAreaPolyY = nullAreaPolyYDefault;

    $.each(locationStatus, function (index, item) {
        if (item.IsArea && !item.AreaPolygon)
            item.AreaPolygon = JSON.stringify(nullAreaPoly());
    });
}

function updateUI(result, rebuild) {
    updateNullAreas();
    if (rebuild)
    //if (rebuild || !$('.marker').length)
        addMarkers(result);
    else
        updateStatusMarkers();

    updateTree(result, rebuild);
    redrawObjects();
}

function redrawObjects() {
    redrawMarkers();
    redrawAreas();
    redrawDeviceLinks();
}

var locationStatusCount = 0;

function locationStatusCountAdd() {
    locationStatusCount++;
    if (locationStatusCount == 2) {
        locationStatusCount = 0;
        updStatusInProgress = false;

        updateUI(locationStatus, _rebuildStatus);
        if (firstRender) {
            loadDeviceTypes();
            renderPage(true, pageDeviceID);
            firstRender = false;
            setTimeout(function () {
                

                if (selectGate) {
                    selectedAreaID = 999999;
                    selectedAreaIndex = 0;
                    areas = new Array();
                    areas.push(
                        { AreaID: 999999}
                    );
                    locationStatus.push({
                        DeviceID:0,
                        IsArea: true,
                        AreaID: 999999,
                        AreaIsPhysical: true
                    }
                    );
                    createArea();
                }
                else if (!deviceID || action)
                    return;

                onDeviceNodeEnter(deviceID, 0, 0, deviceParentID);
                
            }, 500)
        }
        resizeImgPanels();
        resizeLabelFonts();
        updateStatusMarkers();
        redrawPopover();
        setTimeout(function () { updateGauges(); }, 500);
    }
}

function updateLocationStatus(rebuild) {

    if (updStatusInProgress || updateDisabled)
        return;

    updStatusInProgress = true;
    _rebuildStatus = rebuild;

    _api("GetListObj", "Status", "StatusDeviceGet",
        { LocationID: locationID, HideArea: false, HidePML: true },
        getStatus);

    _api("GetListObj", "Status", "StatusAttribGet", {
        LocationID: locationID,
        PageID: pageID,
        ToolTipOnly: true
    },
        getStatusAttrib); // updateTooltips

    updateStatusHistory();
}

function onAlarmTableEnter(deviceID, locationID, siteID, deviceClassID, deviceParentID) {
    onDeviceNodeEnter(deviceID, locationID, deviceClassID, deviceParentID);
}

function onAlarmTableLeave(deviceID) {
    if (deviceNodeEnterTimeout)
        clearTimeout(deviceNodeEnterTimeout);

    onDeviceNodeLeave(deviceID);
}

/////////////////////////////////// AREAS ////////////////////////////////////

var gr;
var newPoly;
var graphicsDiv;
var activeCircle;
var areaCount = 0;
var editAreaTimeout;
var subLocation;
var hideAreaTitleTimer;
var newPolyStatusIndex;
var areas = new Array();
var polygons = new Array();
var circles = new Array();
var areaCirle = new Array();
var areaPoly = new Array();
var areaCircleSize = 5;
var dragAreaVertex = false;
var mouseX = 0, mouseY = 0;
var newPolyPointsCount = 0;
var areaEditEnabled = false;
var newPolyInProgress = false;
var selectedAreaID, selectedAreaIndex = -1;
var brushCircle = new jxBrush(new jxColor('blue'));
var penPolyBorder = new jxPen(new jxColor("cyan"), 1);
var brushPolygon = new jxBrush(new jxColor('rgba(0, 255, 255, 0.15)'));
var penPolyBorderAlarm = new jxPen(new jxColor("red"), 1);
var brushPolygonAlarm = new jxBrush(new jxColor('rgba(255, 0, 0, 0.15)'));

var penLinkBorder = new jxPen(new jxColor("rgba(0, 255, 0, 0.5)"), 2);
var penLinkBorderAlarm = new jxPen(new jxColor("rgba(255, 0, 0, 0.5)"), 2);

var nullAreaPolyX = 50;
var nullAreaPolyYDefault = 20;
var nullAreaPolyY = nullAreaPolyYDefault;

function nullAreaPoly() {
    c = 0.05 * planImgHeight;
    points = [{ x: nullAreaPolyX, y: nullAreaPolyY },
    { x: 6 * c, y: nullAreaPolyY },
    { x: 6 * c, y: 1.1 * c + nullAreaPolyY },
    { x: nullAreaPolyX, y: 1.1 * c + nullAreaPolyY }];
    nullAreaPolyY += c * 1.5;
    return points;
}

function initJsDraw() {
    graphicsDiv = $("#divPlan")[0];
    gr = new jxGraphics(graphicsDiv);
    graphicsDiv.onmousemove = getMouseXY;
}

function disableEditArea() {
    editAreaTimeout = setTimeout(function () {
        areaEditEnabled = false;
        clearAreas();
        redrawAreas();
        redrawDeviceLinks();
    }, 6000)
}

function getMouseXY(e) {

    if (document.all) { //For IE
        mouseX = event.clientX + document.body.parentElement.scrollLeft;
        mouseY = event.clientY + document.body.parentElement.scrollTop;
    }
    else {
        mouseX = e.pageX;
        mouseY = e.pageY;
    }
    mouseX = mouseX < 0 ? 0 : mouseX;
    mouseY = mouseY < 0 ? 0 : mouseY;
    mouseX = mouseX - graphicsDiv.offsetLeft;
    mouseY = mouseY - graphicsDiv.offsetTop;

    if (!dragAreaVertex || !activeCircle) return;
    activeCircle.center = new jxPoint(mouseX, mouseY);
    activeCircle.draw(gr);

    for (a = 0; a < areaCount; a++) {
        for (c = 0; c < areaCirle[a].length; c++) {
            if (areaCirle[a][c] == activeCircle) {
                areaCirle[a][c] = activeCircle;
                areaPoly[a].points[c].x = mouseX;
                areaPoly[a].points[c].y = mouseY;
                areaPoly[a].draw(gr);
                if (editAreaTimeout) clearTimeout(editAreaTimeout);
                disableEditArea();
                return;
            }
        }
    }
    return true;
}

function SetColorSinglePolygon(iPolygon, vColor) {
    for (yP = 0; yP < circles[iPolygon].length; yP++) {
        circles[iPolygon][yP].brush = new jxBrush(new jxColor(vColor));
        circles[iPolygon][yP].draw(gr);
    }
}

function SetColorVertices(vColor) {
    for (indexOfSetColorToVertices = 0; indexOfSetColorToVertices < polygons.length; indexOfSetColorToVertices++) {
        SetColorSinglePolygon(indexOfSetColorToVertices, vColor);
    }
}

function circleMouseDown(evt, obj) {
    dragAreaVertex = true;
    activeCircle = obj;
}

function saveCurrentArea() {
    _api("GetIntObj", "Area", "AreaPolygonUpd", {
        AreaID: selectedAreaID,
        AreaPolygon: locationStatus[getAreaStatusIndex(selectedAreaID)].AreaPolygon
    });
}

function circleMouseUp() {
    if (!activeCircle) return;
    dragAreaVertex = false;
    activeCircle = null;
    areas[selectedAreaIndex].AreaPolygon = JSON.stringify(polyToImgPos(areaPoly[selectedAreaIndex].points));

    _api("GetIntObj", "Area", "AreaPolygonUpd", {
        AreaID: selectedAreaID,
        AreaPolygon: areas[selectedAreaIndex].AreaPolygon
    });
}

function polyToImgPos(poly) {
    var newPoly = new Array();
    for (i = 0; i < poly.length; i++) {
        pos = toImgPos(poly[i].y, poly[i].x);
        newPoly[i] = { x: pos.left, y: pos.top };
    }
    return newPoly;
}

function polyToViewPos(poly) {
    var newPoly = new Array();
    for (i = 0; i < poly.length; i++) {
        pos = toViewPos(poly[i].y, poly[i].x);
        newPoly[i] = { x: pos.left, y: pos.top };
    }
    return newPoly;
}

function polyCenter(poly) {
    var x1 = 999999, y1 = 999999, x2 = 0, y2 = 0;
    for (i = 0; i < poly.length; i++) {
        x1 = poly[i].x < x1 ? poly[i].x : x1;
        y1 = poly[i].y < y1 ? poly[i].y : y1;
        x2 = poly[i].x > x2 ? poly[i].x : x2;
        y2 = poly[i].y > y2 ? poly[i].y : y2;
    }
    return { x: x1 + ((x2 - x1) / 2), y: y1 + ((y2 - y1) / 2) };
}

function showAreaName(areaIndex, alarmed) {
    if (areaEditEnabled) return;
    center = polyCenter(areaPoly[areaIndex].points);
    hideAreaName();
    center.x -= areas[areaIndex].DeviceName.length * 3;
    center.y -= 10;
    className = alarmed ? "areaTitleAlarm" : "areaTitle";

    $("#divPlan").append("<div class='" + className + "' " +
        "style='left:" + center.x + "px; top:" + center.y + "px;'>" +
        areas[areaIndex].DeviceName + "</div>");
}

function hideAreaName() {
    $('.areaTitle').remove();
    $('.areaTitleAlarm').remove();
}

function editArea() {
    areaEditEnabled = true;
    clearAreas();
    redrawAreas();
    redrawDeviceLinks();
    disableEditArea();
}

function createArea() {
    newPolygonToggle();
    $.alert("§§TEXT/CREATE_AREA",
            { type: 'info', closeTime: 7000 });
}

function getSelectedAreaIndex(obj) {
    for (i = 0; i < areaPoly.length; i++) {
        if (areaPoly[i] == obj)
            return i;
    }
    return null;
}

function drawArea(poly, areaIndex, areaID, alarmed) {
    areaCirle[areaIndex] = new Array();
    areaPoly[areaIndex] = new Array();
    poly = polyToViewPos(poly);

    if (alarmed)
        areaPoly[areaIndex] = new jxPolygon(poly, penPolyBorderAlarm, brushPolygonAlarm);
    else
        areaPoly[areaIndex] = new jxPolygon(poly, penPolyBorder, brushPolygon);

    $(areaPoly[areaIndex]).bind('mousemove', function (evt, obj) {
        if (areaEditEnabled || menuViewModel.mode() == menuModeArea) return;
        menuViewModel.mode(menuModeArea);
        selectedAreaIndex = areaIndex;
        selectedAreaID = areaID;
        mouseOnArea = true;
        showAreaName(selectedAreaIndex, areas[selectedAreaIndex].AlarmArea);
        clearTimeout(hideAreaTitleTimer);
        hideAreaTitleTimer = setTimeout(function () { hideAreaName(); }, 4000)
    });

    $(areaPoly[areaIndex]).bind('mouseout', function (evt, obj) {
        if (menuViewModel.mode() == menuModePlan) return;
        menuViewModel.mode(menuModePlan);
        mouseOnArea = false;
        clearTimeout(hideAreaTitleTimer);
        hideAreaTitleTimer = setTimeout(function () { hideAreaName(); }, 4000)
    });

    if (!(newPolyInProgress && selectedAreaIndex == areaIndex))
        areaPoly[areaIndex].draw(gr);

    for (i = 0; i < poly.length; i++) {
        circle = new jxCircle(new jxPoint(poly[i].x, poly[i].y), areaCircleSize, penPolyBorder, brushCircle);
        areaCirle[areaIndex][i] = circle;

        if ((areaEditEnabled || newPolyInProgress) && selectedAreaIndex == areaIndex) {
            circle.draw(gr);
            circle.addEventListener('mousedown', circleMouseDown);
        }
    }

    areaCount++;
}

function redrawAreas() {
    if (!locationStatus) return;
    clearAreas();
    for (var s = 0; s < locationStatus.length; s++) {
        if (locationStatus[s].IsArea && locationStatus[s].AreaIsPhysical && locationStatus[s].AreaPolygon) {
            areas[areas.length] = locationStatus[s];
            drawArea(JSON.parse(locationStatus[s].AreaPolygon), areaCount, locationStatus[s].AreaID, locationStatus[s].AlarmArea);
        }
    }
    gr.redrawAll();
}

function clearAreas() {
    hideAreaName();
    clearDeviceLinks();
    for (var a = 0; a < areaCount; a++) {
        gr.remove(areaPoly[a]);
        for (var c = 0; c < areaCirle[a].length; c++)
            gr.remove(areaCirle[a][c]);
    }
    areaCount = 0;
    areas = new Array();
    areaCirle = new Array();
    areaPoly = new Array();
}

function newPolygonToggle() {
    graphicsDiv.onclick = PutPoint;
    newPolyPointsCount = 0;
    areaEditEnabled = true;
    newPolyInProgress = true;
    newPolyStatusIndex = getAreaStatusIndex(areas[selectedAreaIndex].AreaID);
    newPoly = new jxPolygon(new Array, penPolyBorder, brushPolygon);
    locationStatus[newPolyStatusIndex].AreaPolygon = JSON.stringify(polyToImgPos(newPoly.points));
    redrawAreas();
}

function getAreaStatusIndex(areaID) {
    for (i = 0; i < locationStatus.length; i++) {
        if (locationStatus[i].IsArea && locationStatus[i].AreaID == areaID)
            return i;
    }
    return null;
}

function PutPoint(e) {
    if (!newPolyInProgress) return;
    newPoly.points[newPolyPointsCount] = new jxPoint(mouseX, mouseY);
    locationStatus[newPolyStatusIndex].AreaPolygon = JSON.stringify(polyToImgPos(newPoly.points));
    newPolyPointsCount++;
    redrawAreas();
}

//////////////////////////////////// DEVICE LINKS /////////////////////////////////////////////

var linkDeviceID1;
var linkDeviceMode = false;
var deviceLinks = new Array();

function clearDeviceLinks() {
    $.each(deviceLinks, function (index, item) {
        item.remove();
    });
    deviceLinks = new Array();
}

function mouseOnLink(evt, obj) {
    if (menuViewModel.mode() != menuModeLink)
        menuViewModel.mode(menuModeLink);
    linkDeviceID1 = obj.deviceID;
}

function redrawDeviceLinks() {

    clearDeviceLinks();

    $.each(locationStatus, function (index, item) {
        if (item.DeviceLinkID && !item.AreaID) {
            marker1 = markers.filter(function (x) { return x.deviceID.indexOf(item.DeviceID + "-") == 0 })[0];
            marker2 = markers.filter(function (x) { return x.deviceID.indexOf(item.DeviceLinkID + "-") == 0 })[0];
            status1 = locationStatus.filter(function (x) { return x.DeviceID == item.DeviceID })[0];
            status2 = locationStatus.filter(function (x) { return x.DeviceID == item.DeviceLinkID })[0];

            if (!marker1 || !marker2 || !status1 || !status2)
                return true;

            line = polyToViewPos([{ x: marker1.left, y: marker1.top }, { x: marker2.left, y: marker2.top }]);

            if (status1.MultiAttribStatePriorityID == statePriorityAlarm ||
                status2.MultiAttribStatePriorityID == statePriorityAlarm)
                poly = new jxPolygon(line, penLinkBorderAlarm, null);
            else
                poly = new jxPolygon(line, penLinkBorder, null);

            poly.deviceID = item.DeviceID;
            poly.addEventListener('mousemove', mouseOnLink);
            deviceLinks.push(poly);
            poly.draw(gr);
        }
    });
}

///////////////////////////////////////////////////////////////////////////////////////////

function getDeviceType(result) {
    filterViewModel.deviceType(result);
    loadingDetails = false;
    updateLocationStatus();
}

function getData() {
    _api("GetList", "DeviceType", "DeviceTypeGet", "0/0/0/NULL", getDeviceType);
}

function FilterViewModel() {
    var self = this;
    self.deviceType = ko.observableArray();
    self.selectedDeviceTypes = ko.observableArray([]);
    self.selectedDeviceTypesAll = ko.observable();

    self.selectedDeviceTypesChanged = ko.computed(function () {
        var x = self.selectedDeviceTypes(); // needed for trigger
        if (locationStatus) {
            filteredLocationStatus = self.locationStatus.filter(function (status) {
                return self.selectedDeviceTypes().indexOf(status.DeviceTypeID) !== -1;
            });
            updateUI(filteredLocationStatus, true);
            saveDeviceTypes();
        }
        return null;
    }, this);

    self.selectedDeviceTypesAllChanged = ko.computed(function () {
        var x = self.selectedDeviceTypesAll(); // needed for trigger
        if (locationStatus) {
            if (self.selectedDeviceTypesAll())
                devTypeID = self.deviceType().map(function (d) { return d.DeviceTypeID; });
            else
                devTypeID = [];
            self.selectedDeviceTypes(devTypeID);
        }
        return null;
    }, this);
    return self;
}

function getSubLocation(result) {
    subLocation = result;
    menuViewModel.subLocations(subLocation);
}

function loadDeviceTypes() {
    var key = "ViewLocationDeviceTypes" + locationID;
    var str = $.cookie(key)

    if (str) {
        obj = JSON.parse(str);

        if (obj.length == menuViewModel.deviceType().length)
            menuViewModel.selectedDeviceTypesAll(true);
        else
            menuViewModel.selectedDeviceTypes(obj);
    }
    else {
        menuViewModel.selectedDeviceTypesAll(true);
    }
}

function saveDeviceTypes() {
    var key = "ViewLocationDeviceTypes" + locationID;
    var str = JSON.stringify(menuViewModel.selectedDeviceTypes());
    $.cookie(key, str, { expires: 365 });
}

function onManageAlarm() {
    for (i = 0; i < _alarmTableAlarms.length; i++) {
        if (_alarmTableAlarms[i].StatusID == statusID) {
            _alarmSelectedIndex = i;
            if (action == "close")
                alarmTableCheckClose();
            else
                manageAlarm();
        }
    }
}

function onTicketInitFormDone() {
    if (action) onManageAlarm();
}

function showSubPlan() {
    var linkLeftRect = document.getElementById('aSubPlan').getBoundingClientRect();
    var bodyRect = document.body.getBoundingClientRect();
    var linkLeft = linkLeftRect.left;
    var linkTop = bodyRect.bottom - linkLeftRect.bottom + 25;
    $("#divSubPlan")[0].style.bottom = linkTop + 'px';
    $("#divSubPlan")[0].style.left = linkLeft + 'px';
    //$('#imgSubPlan')[0].src = "img/plan.png";
    $("#divSubPlan")[0].style.display = "block";
}

function hideSubPlan() {
    $("#divSubPlan")[0].style.display = "none";
    hideSubLocImg();
}

function onSubPlanClick() {

    if ($('#divSubPlan')[0].style.visibility == "visible")
        hideSubPlan();
    else
        showSubPlan();
}

function onBtnFullScreenClick() {
    if (!screenfull)
        return;

    fullScreenPlanClick = true;
    setTimeout(function () { fitPlan(); }, 50)
    screenfull.toggle();
}

if (screenfull)
    document.addEventListener(screenfull.raw.fullscreenchange, function () {

        if (!fullScreenPlanClick)
            return;

        //if (_siteFullScreenClick) {
        //    _siteFullScreenClick = false;
        //    return;
        //}

        if (screenfull.isFullscreen) {
            $('#trMainHeader')[0].style.display = "none";
            $('#tdMainLeft')[0].style.display = "none";
            $('#tdMainRight')[0].style.display = "none";
            $('#trMainFooter')[0].style.display = "none";
            $('#trMainContentInfo')[0].style.display = "none";
            redrawMarkers();
        }
        else {
            $('#trMainHeader')[0].style.display = "table-row";
            $('#tdMainLeft')[0].style.display = "block";
            $('#tdMainRight')[0].style.display = "block";
            $('#trMainFooter')[0].style.display = "table-row";
            $('#trMainContentInfo')[0].style.display = "table-row";
            setTimeout(function () { fitPlan(); }, 50)
        }

        fullScreenPlanClick = false;
    }, false);

function getStatusAttrib(result) {
    locationStatusAttribs = result;
    pageViewModel.deviceStatus(result);
    //pageViewModel.deviceStatusDevice(arrayObjDistinct(result, function (x) { return x.DeviceID; }));
    locationStatusCountAdd();
}

function getStatus(result) {

    if (newPolyInProgress)
        return;

    locationStatus = result;
    pageViewModel.statusMarkers(result);
    pageViewModel.deviceStatusDevice(arrayObjDistinct(result, function (x) { return x.DeviceID; }));
    locationStatusCountAdd();
}

function getStatusHistory(result) {
    pageViewModel.statusHistory(result);
}

function updateStatusHistory() {
    var deviceID;
    if ((evtDeviceID > 0 || evtTagID > 0) && evtAttribs && evtAttribs.length > 0) {
        if (evtTagID > 0)
            deviceID = pageViewModel.deviceStatusTag().filter(function (x) { return x.TagID === evtTagID })[0].DeviceID;
        else
            deviceID = evtDeviceID;

        _api("GetListObj", "Status", "StatusHistoryGet", {
            DeviceID: deviceID,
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

function updateLocationInfo() {
    if (!_locationInfo)
        return;

    if (_locationInfo.ParentLocationName.length > 0) {
        locationName = "<a class='LabelInfoNameLink' href='ViewLocation.aspx?id=" +
            _locationInfo.ParentLocationID + "'>" +
            _locationInfo.ParentLocationName + "</a>" + "\\" +
            _locationInfo.LocationName;
    }
    else {

        if (_locationInfo.HasChildren)
            locationName = _locationInfo.LocationName + "\\<a id='aSubPlan' class='LabelInfoNameButton' onclick='onSubPlanClick()' title='Seleziona ubicazione dettaglio'>+</a>";
        else
            locationName = _locationInfo.LocationName;
    }
    //RDD
    //setInfoBar(1, locationName, _locationInfo.Devices, _locationInfo.Sensors, _locationInfo.Areas,
    //            _locationInfo.Alarms, locationID, false, _locationInfo.MaxStatePriorityColorBg);

    //updateHeader();
}

function getPage(result) {
    if (result.length == 0)
        return;
    pageID = result[0].PageID;
    pageViewModel.currentPage(result[0]);
}
function getPageItem(result) { pageItems = result; /*pageViewModel.pageItem(result);*/ }
function getCommandType(result) { commandTypes = result; pageViewModel.commandType(result); }
function getDevice(result) {
    _device = result.filter(function (x) {
        return x.DeviceID == pageViewModel.currentPage().PageTestDeviceID
    })[0];
    pageViewModel.device(result);
}
function getDeviceModelAttrib(result) { pageViewModel.deviceModelAttrib(result); }
function getMultiAttribState(result) { pageViewModel.multiAttribState(result); }
function getMultiAttrib(result) { pageViewModel.multiAttrib(result); }

function getPageData() {
    _api("GetList", "Page", "PageGet", "0/0/" + getParam("id") + "/0/0", getPage, null, true);

    if (!pageID)
        return;

    var devID = 0, devTypeID = 0, devModelID = 0, locationID = 0;
    if (pageViewModel.currentPage().PageDeviceID > 0)
        devID = pageViewModel.currentPage().PageDeviceID;
    else if (pageViewModel.currentPage().PageDeviceModelID > 0)
        devModelID = pageViewModel.currentPage().PageDeviceModelID;
    else if (pageViewModel.currentPage().PageDeviceTypeID > 0)
        devTypeID = pageViewModel.currentPage().PageDeviceTypeID;
    else if (pageViewModel.currentPage().PageLocationID > 0)
        locationID = pageViewModel.currentPage().PageLocationID;

    pageLayout = pageViewModel.currentPage().PageLayout;

    _api("GetList", "AttribAssign", "AttribAssignDeviceModelGet", "0/0", getDeviceModelAttrib);
    _api("GetList", "MultiAttrib", "MultiAttribGet", "0/0/0/NULL", getMultiAttrib);
    _api("GetList", "MultiAttribState", "MultiAttribStateGet", "0/0/0/0/0/NULL/NULL", getMultiAttribState);
    _api("GetList", "CommandType", "CommandTypeGet", "0/0/0/NULL", getCommandType);
    _api("GetList", "Device", "DeviceGet", devID + "/0/0/0/0/" + devTypeID + "/" + devModelID + "/NULL/NULL/NULL/0/0", getDevice);
}

function initPage() {
    pageViewModel = new PageViewModel(true);
    getPageData();
}

function initViewLocation() {
    initPage();
    getData();
    _api("GetList", "Location", "LocationPlanThumbGet", "0/" + locationID + "/0/0", getSubLocation);
    filterViewModel = FilterViewModel();


    ko.applyBindings({
        filters: filterViewModel
    }, $("#tblLeft")[0]);

    menuViewModel = MenuViewModel();
    menuViewModel.menu = createMenu;

    subLocationViewModel = SubLocationModel();

    ko.applyBindings({
        subLocation: subLocationViewModel
    }, $("#divSubPlan")[0]);

    initJsDraw();

    $('#tdContent').append($('<div/>').load("controls/mapBar.html?" + $.cookie("Version")));

    $('#divLocationInfo').append($('<div/>').load('controls/infoBar.html?' + $.cookie("Version"), function () {
        _addLocationChangedListener(updateLocationInfo);
    }));

    $('#divLocationAlarms').append($('<div style="height:100%"/>').load('controls/alarmEventTable.html?' + $.cookie("Version"), function () {
        alarmTableInit(onAlarmTableEnter, locationID);
    }));

    _setCurrentLocation(locationID);
    _addSiteStatusChangedListener(updateLocationStatus);
    setInterval(function () { updateLocationStatus(); }, 5000);//ricarico per aggiornamento valori
    _getInfo();
    
    //RDD
    //showContentInfo();
    //setLinkMapBar();

    $(document).ajaxStop(function () {
        $(this).unbind("ajaxStop");
    });

    //RDD
    $('#link-embedded-technological-tree').show();
    $('#button_mapBar').show();

    $('#sectionContent').removeClass("background_gray_434A54");
}

$(document).ready(function () {
    
    //if (_currentSiteID() == -1)
    //    document.location = "./";

    var defaultLocationID = getParam("locId");

    if (defaultLocationID > 0)
        $.cookie("defaultLocationID", defaultLocationID);

    _api("GetList", "Location", "LocationPlanImageGet", locationID + "/0/0",
        function (result) {

            var format = "data:image";

            var divPlan = document.getElementById("divPlan");
            var loc = result;

            if (loc == -1 || loc.length == 0 || !loc[0].PlanImage) {
                showTechTree(false, true);
                $.alert("§§TEXT/NO_PLAN", { type: 'info', closeTime: 6000 });
                return;
            }

            var isSvg = loc[0].PlanFileName.indexOf('.svg') > -1;

            if (isSvg) {
                format = "data:image/svg+xml";
                divPlanMaxZoom = 19;
            }

            // get real size of plan image
            var imgTmp = document.getElementById('imgTmp');
            imgTmp.src = format + ";base64," + loc[0].PlanImage;

            imgTmp.onload = function () {
                planImgWidth = imgTmp.naturalWidth;
                planImgHeight = imgTmp.naturalHeight;
                imgTmp.src = "";
                divPlan.style.backgroundImage = "url(" + format + ";base64," + loc[0].PlanImage + ")";
                fitPlan();
                addWheelHandler();
                setTimeout(function () {
                    if (isSvg)
                        $("#divPlan").attr('class', 'fadeInSvg');
                    else
                        $("#divPlan").attr('class', 'fadeIn');
                }, 250);
                initViewLocation();
                planLoaded = true;
                //setTimeout(function () { $("#divPlan").addClass("shadowz"); }, 3000);
            }
        }
    );
});

function openTechTreeOnLocation(locationActualId) {
    var locationActualId_String = 'location_' + locationActualId;
    $("#techTreeModal").modal("show");
    $.each(attrs_d3_diag.TREE_DATA[0]['children'], function (key, value) {
        if (value.id == locationActualId_String) {
            d3tree.click(value);
            return;
        }
    });
}

var locationTree;
function getLocationTree(result) {
    locationTree = result;
    if (locationTree != undefined) {
        //var locationActual = locationTree.find(x => x.LocationID === parseInt(locationID));
        var locationActual = locationTree.find(function (x) { return x.LocationID === parseInt(locationID) });
        pageViewModel.locationTree(locationTree);

        if (locationActual != undefined) {

            pageViewModel.currentLocationName(locationActual.LocationName);
            pageViewModel.currentLocationID(locationActual.LocationID);

            $("#locationActual_Name").html(locationActual.LocationName);
            var linkLocationBase = "ViewLocation.aspx?id=";
            var locationActual_Parent = undefined;
            var locationActual_Parent_ID = locationActual.ParentLocationID;
            if (locationActual_Parent_ID != 0) {
                //locationActual_Parent = locationTree.find(x => x.LocationID === locationActual_Parent_ID);
                locationActual_Parent = locationTree.find(function (x) { return x.LocationID === locationActual_Parent_ID });
                $("#locationActual_Parent").attr("title", locationActual_Parent.LocationName);
                $("#locationActual_Parent").attr("onclick", "window.location.href='" + linkLocationBase + locationActual_Parent_ID + "'");

                pageViewModel.parentLocationName(locationActual_Parent.LocationName);
                pageViewModel.parentLocationID(locationActual_Parent.LocationID);

            } else {
                $("#locationActual_Parent").css('color', 'gray');
            }
            var locationActual_Brothers = [];
            if (locationActual_Parent != undefined) {
                //locationActual_Brothers = locationTree.filter(x => x.ParentLocationID === locationActual_Parent_ID);
                locationActual_Brothers = locationTree.filter(function (x) { return x.ParentLocationID === locationActual_Parent_ID });
            } else {
                //locationActual_Brothers = locationTree.filter(x => x.ParentLocationID === 0);
                locationActual_Brothers = locationTree.filter(function (x) { return x.ParentLocationID === 0 });
            }
            if (locationActual_Brothers.length > 0) {
                //var locationActual_Index = locationActual_Brothers.findIndex(x => x.LocationID === locationActual.LocationID);
                var locationActual_Index = locationActual_Brothers.findIndex(function (x) { return x.LocationID === locationActual.LocationID });

                pageViewModel.setNextPrevLocations(locationActual_Brothers, locationActual_Index);

                if (locationActual_Index > 0) {
                    var locationActual_Brother_Left = locationActual_Brothers[locationActual_Index - 1];
                    $("#locationActual_Brother_Left").attr("title", locationActual_Brother_Left.LocationName);
                    $("#locationActual_Brother_Left").attr("onclick", "window.location.href='" + linkLocationBase + locationActual_Brother_Left.LocationID + "'");
                } else {
                    $("#locationActual_Brother_Left").css('color', 'gray');
                }
                if (locationActual_Index < (locationActual_Brothers.length - 1)) {
                    var locationActual_Brother_Right = locationActual_Brothers[locationActual_Index + 1];
                    $("#locationActual_Brother_Right").attr("title", locationActual_Brother_Right.LocationName);
                    $("#locationActual_Brother_Right").attr("onclick", "window.location.href='" + linkLocationBase + locationActual_Brother_Right.LocationID + "'");
                } else {
                    $("#locationActual_Brother_Right").css('color', 'gray');
                }
            }
            //var locationActual_Children = locationTree.filter(x => x.ParentLocationID === locationActual.LocationID);
            var locationActual_Children = locationTree.filter(function (x) { return x.ParentLocationID === locationActual.LocationID });
            if (locationActual_Children.length > 0) {
                var locationActual_Child = locationActual_Children[0];
                $("#locationActual_Child").attr("title", locationActual_Child.LocationName);
                $("#locationActual_Child").attr("onclick", "window.location.href='" + linkLocationBase + locationActual_Child.LocationID + "'");
            } else {
                $("#locationActual_Child").css('color', 'gray');
            }

            //$("#loationTechTree").html('<i class="fa fa-sitemap fa-rotate-270" title="Albero Tecnologico" onclick="showTechTree(true,true)"></i>');
        }

    }
}
function setLinkMapBar() {
   // _api("getList", "Location", "LocationGet", "0/0/" + _currentSiteID() + "/0/0/0/NULL", getLocationTree);
    _api("getList", "Location", "LocationGet", "0/0/0/0/0/0/NULL", getLocationTree);
}
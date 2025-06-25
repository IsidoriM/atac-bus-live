var map;
var layerMarkersMap = [];
var locMap = [];
var locImage = [];
var siteMap = [];
var siteImage = [];
var centerLat, centerLng = 0;

function initDivMap() {
    //hideTechTree();
    if (!$("#divMap").length)
        return;
    map = L.map('divMap', {
        zoomControl: false
    }).setView([45.518017, 9.228453], 7);

    L.control.zoom({
        position: 'topright'
    }).addTo(map);
    //L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
    //    attribution: '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors'
    //}).addTo(map);

    var bounds = new L.LatLngBounds(new L.LatLng(40, 7), new L.LatLng(55, 10));
    var l = L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
        attribution: '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors'
    });
    map.addLayer(l).fitBounds(bounds);
    L.control.coordinates().addTo(map);
    //var bounds = new L.LatLngBounds(new L.LatLng(40, 7), new L.LatLng(55, 10));
    //map.addLayer(service).fitBounds(bounds);
    ////add standard controls
    //L.control.coordinates().addTo(map);
    initMarkers();
    _addSiteStatusChangedListener (initMarkers);
}

function initMarkers() {
    _api("GetList", "Site", "SiteGet", "0/NULL/NULL/NULL/NULL/0/0", getSiteToMap);
    //_api("GetList", "Location", "LocationGet", "0/0/0/0/0/0/NULL", getLocationToMap);
}


function getSiteToMap(result) {
    if (result.length > 0) {
        let sumLat = 0, sumLng = 0;

        result.forEach(p => {
            sumLat += p.SiteLatitude;
            sumLng += p.SiteLongitude;
        });
        centerLat = sumLat / result.length;
        centerLng = sumLng / result.length;


        for (var i = 0; i < result.length; i++) {
            var loadImg = 0;
            var siteID = result[i].SiteID;
            _api("GetList", "Site", "SiteInfoGet", result[i].SiteID, getSiteInfoToMap(result[i],i));
        }
    }
}

var getSiteInfoToMap = function (site,count) {

    return function (result) {
        if (result.length > 0) {
            var siteId = site.SiteID;
            var siteInfo = sumSites(result);
            var color = siteInfo.StatePriorityColorBg == "" ? "#5EF06A" : siteInfo.StatePriorityColorBg;
            if (siteImage[siteId] == undefined && siteInfo.SiteImgIconID > 0)
                siteImage[siteId] = { image: _icons[siteInfo.SiteImgIconID].IconImg };
            siteMap[siteId] = { site: site, info: siteInfo };

            //update info
            if ($("#site_map_info_table_" + siteId).length) {
                var attribString = createInfo(siteId);
                $("#site_map_info_" + siteId).tooltipster('content', attribString);
                $('#marker-icon-site_' + siteId).attr("fill", color);
                return;
            }
            if ($('#marker-icon-site_' + siteId).length) {
                $('#marker-icon-site_' + siteId).attr("fill", color);
                return;
            }
            var content = "";
            var tempInput = "";
            tempInput += '<td class="tlt_btn_td"><a id="site_map_info_' + siteId + '" onclick="createSiteInfoTooltip(' + siteId + ');" class="btn btn-default touch_info" ><i class="fa fa-info fa-lg"></i></a></td>';
            tempInput += '<td class="tlt_btn_td"><a class="btn btn-default" onclick="showTechTreeInSite(' + siteId + ')"><i class="fa fa-sitemap"></i></a></td>';
            //tempInput += '<td class="tlt_btn_td"><a class="btn btn-default" onclick="document.location = \'ViewLocation.aspx?id=' + siteId + '\'"><i class="fa fa-sitemap"></i></a></td>';
            //tempInput += '<td class="tlt_btn_td"><a class="btn btn-default" onclick="startStreaming(0,' + site.LocationViewID + ');  "><i class="fa fa-video-camera fa-lg"></i></a></td>';

            content = '<table style="    position: relative;" id="site_map_tooltip_' + siteId + '"><tr>' + tempInput + '</tr></table>';

            //var svg = '<svg version="1.1" id="marker-icon-location_' + locationId + '" fill="' + color + '" xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" x="0px" y="0px" width="40px" height="40px" viewBox="0 0 425.963 425.963" style="enable-background:new 0 0 425.963 425.963;" xml:space="preserve"><g><path d="M213.285,0h-0.608C139.114,0,79.268,59.826,79.268,133.361c0,48.202,21.952,111.817,65.246,189.081c32.098,57.281,64.646,101.152,64.972,101.588c0.906,1.217,2.334,1.934,3.847,1.934c0.043,0,0.087,0,0.13-0.002c1.561-0.043,3.002-0.842,3.868-2.143c0.321-0.486,32.637-49.287,64.517-108.976c43.03-80.563,64.848-141.624,64.848-181.482C346.693,59.825,286.846,0,213.285,0z M274.865,136.62c0,34.124-27.761,61.884-61.885,61.884c-34.123,0-61.884-27.761-61.884-61.884s27.761-61.884,61.884-61.884C247.104,74.736,274.865,102.497,274.865,136.62z"/></g></svg>';
            //var icon = L.divIcon({ html: svg, iconSize: [0, 0], iconAnchor: [20, 30] });

//            var svg = '<div style="color:black; font-size: 12px; font-weight: bold">' + site.SiteName +'</div><svg enable-background="new 0 0 2481 2073" viewBox="0 0 2481 2073" x="0px" y="0px" width="60px" height="60px" xmlns="http://www.w3.org/2000/svg"><path id="marker-icon-site_' + siteId + '" fill="' + color + '" fill-rule="evenodd" stroke="#000" stroke-miterlimit="10" stroke-width="37" d="m730.94 1839.6c-38.766-190.3-107.12-348.66-189.9-495.44-61.407-108.87-132.54-209.36-198.36-314.94-21.972-35.244-40.934-72.477-62.047-109.05-42.216-73.137-76.444-157.94-74.269-267.93 2.125-107.47 33.208-193.68 78.03-264.17 73.719-115.94 197.2-210.99 362.88-235.97 135.47-20.424 262.48 14.082 352.54 66.748 73.6 43.038 130.6 100.53 173.92 168.28 45.22 70.716 76.359 154.26 78.971 263.23 1.337 55.83-7.805 107.53-20.684 150.42-13.034 43.409-33.996 79.695-52.646 118.45-36.406 75.659-82.049 144.98-127.86 214.35-136.44 206.61-264.5 417.31-320.58 706.03z" /><path fill-rule="evenodd" opacity=".6" d="m731.38 1934.4c131.6-120.86 211.31-235.98 269.14-350.49 42.892-84.942 70.542-169.17 106.95-254.06 12.156-28.34 28.508-56.568 42.519-85.3 28.018-57.449 72.657-118.13 169.03-178.1 94.16-58.588 193.96-93.756 291.58-114.7 160.56-34.442 344.28-37.299 502.59 15.593 129.44 43.246 204.67 113.47 233.78 178.86 23.783 53.438 21.428 108.18-1.045 163.1-23.455 57.32-69.568 116.06-161.1 177.39-46.898 31.417-98.9 56.333-146.41 74.868-48.088 18.761-96.6 30.392-145.33 44.32-95.119 27.188-192.42 47.153-289.89 67.076-290.32 59.339-577.25 124.32-871.81 261.43z" /><path fill-rule="evenodd" d="m912.88 651.05a183.33 183.33 0 1 0 -366.67 0 183.33 183.33 0 1 0 366.67 0" /></svg >';
            var svg = '<svg enable-background="new 0 0 2481 2073" viewBox="0 0 2481 2073" x="0px" y="0px" width="60px" height="60px" xmlns="http://www.w3.org/2000/svg"><path id="marker-icon-site_' + siteId + '" fill="' + color + '" fill-rule="evenodd" stroke="#000" stroke-miterlimit="10" stroke-width="37" d="m730.94 1839.6c-38.766-190.3-107.12-348.66-189.9-495.44-61.407-108.87-132.54-209.36-198.36-314.94-21.972-35.244-40.934-72.477-62.047-109.05-42.216-73.137-76.444-157.94-74.269-267.93 2.125-107.47 33.208-193.68 78.03-264.17 73.719-115.94 197.2-210.99 362.88-235.97 135.47-20.424 262.48 14.082 352.54 66.748 73.6 43.038 130.6 100.53 173.92 168.28 45.22 70.716 76.359 154.26 78.971 263.23 1.337 55.83-7.805 107.53-20.684 150.42-13.034 43.409-33.996 79.695-52.646 118.45-36.406 75.659-82.049 144.98-127.86 214.35-136.44 206.61-264.5 417.31-320.58 706.03z" /><path fill-rule="evenodd" opacity=".6" d="m731.38 1934.4c131.6-120.86 211.31-235.98 269.14-350.49 42.892-84.942 70.542-169.17 106.95-254.06 12.156-28.34 28.508-56.568 42.519-85.3 28.018-57.449 72.657-118.13 169.03-178.1 94.16-58.588 193.96-93.756 291.58-114.7 160.56-34.442 344.28-37.299 502.59 15.593 129.44 43.246 204.67 113.47 233.78 178.86 23.783 53.438 21.428 108.18-1.045 163.1-23.455 57.32-69.568 116.06-161.1 177.39-46.898 31.417-98.9 56.333-146.41 74.868-48.088 18.761-96.6 30.392-145.33 44.32-95.119 27.188-192.42 47.153-289.89 67.076-290.32 59.339-577.25 124.32-871.81 261.43z" /><path fill-rule="evenodd" d="m912.88 651.05a183.33 183.33 0 1 0 -366.67 0 183.33 183.33 0 1 0 366.67 0" /></svg >';
            var icon = L.divIcon({ html: svg, iconSize: [0, 0], iconAnchor: [20, 50] });

            layerMarkersMap.push(L.marker([site.SiteLatitude, site.SiteLongitude], { icon: icon })
                .bindTooltip(site.SiteName,
                    {
                        permanent: true,
                        direction: 'right',
                        opacity: 0.6,
                        className: 'labelstyle'
                    }, { className: 'labelstyle'})
                .addTo(map)
                .bindPopup(content));

 
            // Versione ultimo punto
            //if (result.length == count)
            //    map.setView([site.SiteLatitude, site.SiteLongitude], 7);

            // Versione media aritmetica
            if (result.length == count) {
                map.setView([centerLat, centerLng], 7);
            }
            //.openPopup();
        }
    };
};


function createSiteInfoTooltip(siteId) {
    var attribString = createSiteInfo(siteId);
    $("#site_map_info_" + siteId)
        .tooltipster({
            trigger: 'custom',
            triggerOpen: {
                click: true
            },
            triggerClose: {
                click: false,
                scroll: false,
                originClick: true
            },
            functionAfter: tooltipSiteInfoMapDestroy,
            trackOrigin: true,
            trackerInterval: 10,
            contentAsHTML: true,
            delay: 50, interactive: true,
            theme: ['tooltipster-default', 'tooltipster-default-customized']
        })
        .tooltipster('content', attribString)
        .tooltipster('open');
}

function createSiteInfo(siteId) {
    var iconImg = "";
    var siteInfo = siteMap[siteId].info;
    var attribString = "";
    var attrTbl = "<table id='site_map_info_table_" + siteId + "' border='0' class='touch_info'>{0}</table>";
    //var devRowImg = "<tr><td class='touch_info' colspan='2'><strong>{1}</strong><br/><br/><img src='{0}' style='height:0vw'/></td></tr><tr><td style='height:2vh'></td></tr>";
    var devRowImg = "<tr><td class='touch_info' colspan='2'><strong>{0}</strong></td></tr>";
    var devRow = "<tr><td class='touch_info'>§§TBL/DEVICES:</td><td><strong>{0}</strong></td></tr>";
    var attrRow = "<tr><td class='popoverAttribName'>{0}&nbsp;<strong>{1}</strong></td></tr>";
    var alrmRow = "<tr><td class='touch_info'>§§TBL/ALARMS:</td><td><strong>{0}</strong></td></tr>";
    if (siteImage[siteId])
        iconImg = "data:image;base64," + siteImage[siteId].image;
    attribString += devRowImg.format(siteMap[siteId].site.SiteName);
    attribString += devRow.format(siteInfo.Devices + siteInfo.Sensors);
    attribString += alrmRow.format(siteInfo.Alarms);
    attribString = attrTbl.format(attribString);
    return attribString;
}

function tooltipSiteInfoMapDestroy(e, a) {
    $("#" + a.origin.id).tooltipster('destroy');
}


//var tooltipSiteNodeMap = function (n) {
//    return function (instance, helper) {
//        var nodeID = n.id;
//        var deviceID = n.id.split('-')[0];
//        var locationId = 0;
//        var parentNode = n.parent;

//        while (!parentNode.location) {
//            parentNode = parentNode.parent;
//        }
//        locationId = parentNode.id.replace('location_', '');

//        nodeTooltipInfoDestroy();
//        //alert(acsGateGroupID);
//        //var arrInd = $(instance.elementOrigin()).find('a').first().data("option-array-index");
//        //var acsGateGroupID = $('#ddlAcsAuthCategoryGroup').find('optgroup, option').eq(arrInd).val();
//        var tempInput = "";
//        tempInput += '<td class="tlt_btn_td"><a id="touch_info_' + nodeID + '" onchange="redrawPopoverTechTree()" onclick="" class="btn btn-default touch_info" ><i class="fa fa-info fa-lg"></i></a></td>';
//        tempInput += '<td class="tlt_btn_td"><a class="btn btn-default" onclick="window.open(\'ConfigDevice.aspx?id=' + deviceID + '\',\'_blank\')"><i class="fa fa-cog fa-lg"></i></a></td>';
//        tempInput += '<td class="tlt_btn_td"><a class="btn btn-default" onclick="onDeviceNodeTreeEnter(' + deviceID + ',' + locationId + ' , 0, 0);"><i class="fa fa-map fa-lg"></i></a></td>';
//        tempInput += '<td class="tlt_btn_td"><a class="btn btn-default" onclick="touchBtnDevice(\'' + nodeID + '\'); "><i class="fa fa-microchip fa-lg"></i></a></td>';

//        instance.content('<table id="tooltipSiteNodeMap_' + nodeID + '"><tr>' + tempInput + '</tr></table>');
//    };
//};

function getLocationToMap(result) {
    if (result.length > 0) {
        for (var i = 0; i < result.length; i++) {
            if (result[i].ParentLocationID != 0)
                continue;
            var loadImg = 0;
            var locID = result[i].LocationID;
            if (locImage[locID] == undefined)
                loadImg = 1;
            _api("GetList", "Location", "LocationInfoGet", result[i].LocationID + "/" + loadImg, getLocationInfoToMap(result[i]));
        }
    }
}

var getLocationInfoToMap = function (loc) {
    return function (result) {
        if (result.length > 0) {
            var locationId = loc.LocationID;
            var locInfo = result[0];
            var color = locInfo.StatePriorityColorBg == "" ? "#5EF06A" : locInfo.StatePriorityColorBg;
            if (locImage[locationId] == undefined)
                locImage[locationId] = { image: locInfo.PlanThumb };
            locMap[locationId] = { location: loc, info: locInfo };

            //update info
            if ($("#location_map_info_table_" + locationId).length) {
                var attribString = createInfo(locationId);
                $("#location_map_info_" + locationId).tooltipster('content', attribString);
                $('#marker-icon-location_' + locationId).attr("fill", color);
                return;
            }
            if ($('#marker-icon-location_' + locationId).length) {
                $('#marker-icon-location_' + locationId).attr("fill", color);
                return;
            }
            var content = "";
            var tempInput = "";
            tempInput += '<td class="tlt_btn_td"><a id="location_map_info_' + locationId + '" onclick="createLocationInfoTooltip(' + locationId + ');" class="btn btn-default touch_info" ><i class="fa fa-info fa-lg"></i></a></td>';
            tempInput += '<td class="tlt_btn_td"><a class="btn btn-default" onclick="document.location = \'ViewLocation.aspx?id=' + locationId + '\'"><i class="fa fa-map fa-lg"></i></a></td>';
            //tempInput += '<td class="tlt_btn_td"><a class="btn btn-default" onclick="startStreaming(0,' + loc.LocationViewID + ');  "><i class="fa fa-video-camera fa-lg"></i></a></td>';

            content = '<table style="    position: relative;" id="location_map_tooltip_' + locationId + '"><tr>' + tempInput + '</tr></table>';

            //var svg = '<svg version="1.1" id="marker-icon-location_' + locationId + '" fill="' + color + '" xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" x="0px" y="0px" width="40px" height="40px" viewBox="0 0 425.963 425.963" style="enable-background:new 0 0 425.963 425.963;" xml:space="preserve"><g><path d="M213.285,0h-0.608C139.114,0,79.268,59.826,79.268,133.361c0,48.202,21.952,111.817,65.246,189.081c32.098,57.281,64.646,101.152,64.972,101.588c0.906,1.217,2.334,1.934,3.847,1.934c0.043,0,0.087,0,0.13-0.002c1.561-0.043,3.002-0.842,3.868-2.143c0.321-0.486,32.637-49.287,64.517-108.976c43.03-80.563,64.848-141.624,64.848-181.482C346.693,59.825,286.846,0,213.285,0z M274.865,136.62c0,34.124-27.761,61.884-61.885,61.884c-34.123,0-61.884-27.761-61.884-61.884s27.761-61.884,61.884-61.884C247.104,74.736,274.865,102.497,274.865,136.62z"/></g></svg>';
            //var icon = L.divIcon({ html: svg, iconSize: [0, 0], iconAnchor: [20, 30] });

            var svg = '<svg enable-background="new 0 0 2481 2073" viewBox="0 0 2481 2073" x="0px" y="0px" width="60px" height="60px" xmlns="http://www.w3.org/2000/svg"><path id="marker-icon-location_' + locationId + '" fill="' + color + '" fill-rule="evenodd" stroke="#000" stroke-miterlimit="10" stroke-width="37" d="m730.94 1839.6c-38.766-190.3-107.12-348.66-189.9-495.44-61.407-108.87-132.54-209.36-198.36-314.94-21.972-35.244-40.934-72.477-62.047-109.05-42.216-73.137-76.444-157.94-74.269-267.93 2.125-107.47 33.208-193.68 78.03-264.17 73.719-115.94 197.2-210.99 362.88-235.97 135.47-20.424 262.48 14.082 352.54 66.748 73.6 43.038 130.6 100.53 173.92 168.28 45.22 70.716 76.359 154.26 78.971 263.23 1.337 55.83-7.805 107.53-20.684 150.42-13.034 43.409-33.996 79.695-52.646 118.45-36.406 75.659-82.049 144.98-127.86 214.35-136.44 206.61-264.5 417.31-320.58 706.03z" /><path fill-rule="evenodd" opacity=".6" d="m731.38 1934.4c131.6-120.86 211.31-235.98 269.14-350.49 42.892-84.942 70.542-169.17 106.95-254.06 12.156-28.34 28.508-56.568 42.519-85.3 28.018-57.449 72.657-118.13 169.03-178.1 94.16-58.588 193.96-93.756 291.58-114.7 160.56-34.442 344.28-37.299 502.59 15.593 129.44 43.246 204.67 113.47 233.78 178.86 23.783 53.438 21.428 108.18-1.045 163.1-23.455 57.32-69.568 116.06-161.1 177.39-46.898 31.417-98.9 56.333-146.41 74.868-48.088 18.761-96.6 30.392-145.33 44.32-95.119 27.188-192.42 47.153-289.89 67.076-290.32 59.339-577.25 124.32-871.81 261.43z" /><path fill-rule="evenodd" d="m912.88 651.05a183.33 183.33 0 1 0 -366.67 0 183.33 183.33 0 1 0 366.67 0" /></svg >';
            var icon = L.divIcon({ html: svg, iconSize: [0, 0], iconAnchor: [20, 50] });

            layerMarkersMap.push(L.marker([loc.LocationLatitude, loc.LocationLongitude], { icon: icon }).addTo(map)
                .bindPopup(content));
            map.setView([loc.LocationLatitude, loc.LocationLongitude], 7);
            //.openPopup();
        }
    };
};

function createLocationInfoTooltip(locationId) {
    var attribString = createLocationInfo(locationId);
    $("#location_map_info_" + locationId)
        .tooltipster({
            trigger: 'custom',
            triggerOpen: {
                click: true
            },
            triggerClose: {
                click: false,
                scroll: false,
                originClick: true
            },
            functionAfter: tooltipLocationInfoMapDestroy,
            trackOrigin: true,
            trackerInterval: 10,
            contentAsHTML: true,
            delay: 50, interactive: true,
            theme: ['tooltipster-default', 'tooltipster-default-customized']
        })
        .tooltipster('content', attribString)
        .tooltipster('open');
}

function createLocationInfo(locationId) {
    var locInfo = locMap[locationId].info;
    var attribString = "";
    var attrTbl = "<table id='location_map_info_table_" + locationId + "' border='0' class='touch_info'>{0}</table>";
    var devRowImg = "<tr><td class='touch_info' colspan='2'><strong>{1}</strong><br/><br/><img src='{0}' style='height:4vw'/></td></tr><tr><td style='height:2vh'></td></tr>";
    var devRow = "<tr><td class='touch_info'>§§TBL/DEVICES:</td><td><strong>{0}</strong></td></tr>";
    var attrRow = "<tr><td class='popoverAttribName'>{0}&nbsp;<strong>{1}</strong></td></tr>";
    var alrmRow = "<tr><td class='touch_info'>§§TBL/ALARMS:</td><td><strong>{0}</strong></td></tr>";
    iconImg = "data:image;base64," + locImage[locationId].image;
    attribString += devRowImg.format(iconImg, locInfo.LocationName);
    attribString += devRow.format(locInfo.Devices + locInfo.Sensors);
    attribString += alrmRow.format(locInfo.Alarms);
    attribString = attrTbl.format(attribString);
    return attribString;
}

function tooltipLocationInfoMapDestroy(e, a) {
    $("#" + a.origin.id).tooltipster('destroy');
}

//var tooltipLocationNodeMap = function (n) {
//    return function (instance, helper) {
//        var nodeID = n.id;
//        var deviceID = n.id.split('-')[0];
//        var locationId = 0;
//        var parentNode = n.parent;

//        while (!parentNode.location) {
//            parentNode = parentNode.parent;
//        }
//        locationId = parentNode.id.replace('location_', '');

//        nodeTooltipInfoDestroy();
//        //alert(acsGateGroupID);
//        //var arrInd = $(instance.elementOrigin()).find('a').first().data("option-array-index");
//        //var acsGateGroupID = $('#ddlAcsAuthCategoryGroup').find('optgroup, option').eq(arrInd).val();
//        var tempInput = "";
//        tempInput += '<td class="tlt_btn_td"><a id="touch_info_' + nodeID + '" onchange="redrawPopoverTechTree()" onclick="" class="btn btn-default touch_info" ><i class="fa fa-info fa-lg"></i></a></td>';
//        tempInput += '<td class="tlt_btn_td"><a class="btn btn-default" onclick="window.open(\'ConfigDevice.aspx?id=' + deviceID + '\',\'_blank\')"><i class="fa fa-cog fa-lg"></i></a></td>';
//        tempInput += '<td class="tlt_btn_td"><a class="btn btn-default" onclick="onDeviceNodeTreeEnter(' + deviceID + ',' + locationId + ' , 0, 0);"><i class="fa fa-map fa-lg"></i></a></td>';
//        tempInput += '<td class="tlt_btn_td"><a class="btn btn-default" onclick="touchBtnDevice(\'' + nodeID + '\'); "><i class="fa fa-microchip fa-lg"></i></a></td>';

//        instance.content('<table id="tooltipLocationNodeMap_' + nodeID + '"><tr>' + tempInput + '</tr></table>');
//    };
//};

function updateMarkers() { }
function adaptDivMap() { }

//var map;
//var lat = 44.355;
//var lon = 11.71;
//var zoom = 13;

//function initDivMap() {

//    map = new OpenLayers.Map("divMap", {
//        controls: [
//            new OpenLayers.Control.Navigation(),
//            new OpenLayers.Control.PanZoomBar(),
//            new OpenLayers.Control.ScaleLine(),
//            new OpenLayers.Control.Permalink('permalink'),
//            new OpenLayers.Control.MousePosition(),
//            new OpenLayers.Control.Attribution()
//        ],
//        projection: new OpenLayers.Projection("EPSG:900913"),
//        displayProjection: new OpenLayers.Projection("EPSG:4326")
//    });

//    var mapnik = new OpenLayers.Layer.OSM("OpenStreetMap (Mapnik)");

//    map.addLayer(mapnik);

//    var lonLat = new OpenLayers.LonLat(lon, lat)
//        .transform(
//            new OpenLayers.Projection("EPSG:4326"), // transform from WGS 1984
//            map.getProjectionObject() // to Spherical Mercator Projection
//        );

//    map.setCenter(lonLat, zoom);

//}

function onPwdSuccess(result) {
    if (result == 1) {
        bootbox.alert("§§MSG/PWD_DONE");

        setTimeout(function () {
            location.href = "Login.aspx?logout=1";
        }, 5000);
        
    }
    else {
        $.alert(result);
        setTimeout(function () { changePwd() }, 4000);
    }
}

function changePwd() {
   
    bootbox.prompt({
        title: "§§MSG/CHANGE_PWD",
        inputType: "password",
        callback: function (newPwd) {
            if (!newPwd) {
                $.alert("§§MSG/CANCEL");
                setTimeout(function () { changePwd() }, 4000);
                done = false
                return;
            }
            else if (!isValidPassword(newPwd) ){
                $.alert("La password deve contenere almeno 8 caratteri, inclusi una lettera maiuscola, una lettera minuscola, un numero e un carattere speciale.",
                        { type: 'error', closeTime: 8000 });

                setTimeout(function () { changePwd() }, 8500);
                done = false;
                return;
            }

            bootbox.prompt({
                title: "§§MSG/PWD_OLD",
                inputType: "password",
                callback: function (oldPwd) {

                    if (!oldPwd) {
                        $.alert("§§MSG/CANCEL");
                        setTimeout(function () { changePwd() }, 4000);
                        done = false
                        return;
                    }

                    _userChangeMyPwd(oldPwd, newPwd, onPwdSuccess);
                    return true;
                }
            });

        }
    });
}

function initDefault() {

    var defaultLocationID = getParam("locId");

    if (defaultLocationID > 0)
        $.cookie("defaultLocationID", defaultLocationID);
   
    _api("GetList", "Site", "SiteGet", "0/NULL/NULL/NULL/NULL/0/0", getSite);
    $('#alarmTitle').html("");
    $('#divLocationAlarms').append($('<div style="height:100%"/>').load('controls/alarmEventTable.html?' + $.cookie("Version"), function () {
        alarmTableInit(onAlarmTableEnter);
    }));

    if (_vars.PwdChangeRequired)
        changePwd();
   
}

$(document).ready(function () {
    initDefault();
});

function getSite(result) {
    sites = result;
    $("#divLoading").remove();

    if (result.length == 1 && !getParam("id")) {
        onSiteClick(result[0].SiteID, 0, result[0].SiteName);
    }
    else {
        initNavMenu();
        //RDD
        //updateMarkers();

        //RDD
        //setTimeout(function () {
        //    adaptDivMap();
        //    if (map) map.updateSize();
        //}, 100)
        //RDD
            //$('#divMap').append($('<div/>').load("controls/mapBar.html?" + $.cookie("Version")));
   
        hideContentInfo();
        if (getParam("id"))
            bootbox.alert("§§MSG/CLICK_PLACE");
    }
}

function onBtnPlusClick() {
    mapZoomIn();
}

function onBtnMinusClick() {
    mapZoomOut();
}

function onBtnFitClick() {
    mapAdaptZoom();
}

function onBtnFullScreenClick() {
    if (screenfull)
        screenfull.toggle();
}

$(window).on('resize', function () {
    adaptDivMap();
});

if (screenfull)
    document.addEventListener(screenfull.raw.fullscreenchange, function (e) {

        setTimeout(function () {
            adaptDivMap();
            if (map) map.updateSize();
        }, 500);

        if (_siteFullScreenClick) {
            _siteFullScreenClick = false;
            return;
        }

        //if (screenfull.isFullscreen) {
        //    //$('#trMainHeader')[0].style.display = "none";
        //    $('#tdMainLeft')[0].style.display = "none";
        //    $('#tdMainRight')[0].style.display = "none";
        //    $('#trMainFooter')[0].style.display = "none";
        //}
        //else {
        //    //$('#trMainHeader')[0].style.display = "table-row";
        //    $('#tdMainLeft')[0].style.display = "block";
        //    $('#tdMainRight')[0].style.display = "block";
        //    $('#trMainFooter')[0].style.display = "table-row";
        //}
    }, false);

function onAlarmTableEnter(deviceID, locationID, siteID, deviceClassID, deviceParentID) {
    if (deviceClassID != 3) {
        if (siteID != _currentSiteID()) {
            _setCurrentSiteID(siteID);
            ticketDataGet();
        }
        window.location = "ViewLocation.aspx?" + "id=" + locationID + "&" + "devID=" + deviceID + "&" + "devParID=" + deviceParentID;;
    }
}
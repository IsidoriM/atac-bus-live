var _vars = null;
var _icons = null;
var _locationID = -1;
var _siteInfo;
var _siteAlert;
var _siteAlertChanged = false;
var _locationInfo;
var _lastUpdate;
var _siteLastUpdate;
var _siteListeners = [];
var _locationListeners = [];
var _viewingCamDeviceID = [];
var _selectedCamDeviceID;
var _camAlarmTitle = "";
var _camViewCount = -1;
var _camViewActiveCount = 0;
var _ajaxTimeout = 40000;
var _ajaxDateTimeTimeout = 30000;
var _goLoginInProgress = false;
var _idleTimer;
var _unlockUserChanged = false;
var _lockModal = null;
var _lockModalTimer = null;
var _lockModalTimerRemove = null;
var _sessionTimeoutSec = parseInt($.cookie("sessionTimeoutSec"));
var _sessionInactivityTimeoutSec = parseInt($.cookie("sessionInactivityTimeoutSec"));
var _tabLocked = false;
var _lastUpdateReceived = new Date;
var _lastSiteUpdateReceived = new Date;

var _commandResult;
var _commandTimeout = 5000;
var _commandsSent = [];
var _cmdClosedListeners = [];
var _attribChangeListeners = [];
var _licKey = null;
var _skipAutoLogout = $.cookie("skipAutoLogout") == "true";
//RDD modalità touch
var modeTouch = true;
//RDD openlayer
var activeOL = true;
var showOL = true;

function createMarker(id, name, statusDescr, iconId, color, deviceID, deviceTypeID, noMenu) {

    var markerDiv = document.createElement("div");
    var imgSrc = iconId > 0 && _icons[iconId] ? _icons[iconId].IconImg : null;

    statusDescr = statusDescr != "" ? statusDescr : "?";
    color = color != "" ? color : "gray";
    markerDiv.setAttribute("id", id);
    markerDiv.setAttribute("class", "marker");
    markerDiv.setAttribute("name", name);
    markerDiv.setAttribute("data-toggle", "popover");
    markerDiv.setAttribute("data-trigger", "hover");
    markerDiv.setAttribute("data-placement", "auto right");
    markerDiv.setAttribute("data-content", "");
    markerDiv.setAttribute("oncontextmenu", "return false;");

    if (!noMenu)
        markerDiv.setAttribute("data-bind", "stopBinding: true, contextMenu: menu.menu(" + deviceID + "," + deviceTypeID + ")");

    $(markerDiv).bind('contextmenu', function (e) {
        return false;
    });

    if (imgSrc != null)
        markerDiv.style.backgroundImage = "url(data:image;base64," + imgSrc + ")";

    markerDiv.style.backgroundColor = color;

    return markerDiv;
}

function updateMarker(id, name, statusDescr, iconId, color) {
    var imgSrc, markerDiv = document.getElementById(id);

    if (markerDiv == null)
        return;

    imgSrc = iconId > 0 ? _icons[iconId].IconImg : null;

    statusDescr = statusDescr != "" ? statusDescr : "?";
    color = color != "" ? color : "gray";

    if (imgSrc != null)
        markerDiv.style.backgroundImage = "url(data:image;base64," + imgSrc + ")";

    markerDiv.style.backgroundColor = color;
}

function _goLogin() {

    //FG
    if (/*_skipAutoLogout ||*/
    //if (_skipAutoLogout ||
        window.location.href.indexOf("Login.aspx") > -1 ||
        _goLoginInProgress)
        return;

    _goLoginInProgress = true;
    $('<div class="modal-backdrop fadeInSlow"></div>').appendTo(document.body);
    createjs.Sound.play("logout");

    setTimeout(function () {
        window.location.href = "Login.aspx?ref=" +
            window.location.pathname +
            window.location.search;
    }, 1500);
}

function _js(result, ignoreExpired) {

    if (typeof result.d != "undefined")
        result = result.d;

    ignoreExpired = typeof ignoreExpired == "undefined" ? false : true;

    if (result == "error")
        return -1;
    else if (result == "expired")
        if (ignoreExpired)
            return -1;
        else {
            //alert("expired");
            _goLogin();
        }
    else
        try { return JSON.parse(result); }
        catch (e) { return result; }
}

function _apiSetCurrentSiteInfo(siteInfo, onSuccess, onError) {
    return $.ajax({
        type: "POST",
        url: "MethodsSession.aspx/SetCurrentSiteInfo",
        data: JSON.stringify({ Info: siteInfo }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (msg) { if (onSuccess) onSuccess(_js(msg)); },
        error: function (msg) { if (onError) onError(_js(msg)); },
        timeout: _ajaxTimeout
    });
}

function _apiUpdateUserInfo(onSuccess, onError) {

    return $.ajax({
        type: "POST",
        url: "MethodsSession.aspx/UpdateUserInfo",
        data: "",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (msg) { if (onSuccess) onSuccess(_js(msg)); },
        error: function (msg) { if (onError) onError(_js(msg)); },
        timeout: _ajaxTimeout
    });
}

function _apiSetCurrentTenant(tenantID, onSuccess, onError) {
    return $.ajax({
        type: "POST",
        url: "MethodsSession.aspx/SetCurrentTenant",
        data: JSON.stringify({ TenantID: tenantID }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (msg) { if (onSuccess) onSuccess(_js(msg)); },
        error: function (msg) { if (onError) onError(_js(msg)); },
        timeout: _ajaxTimeout
    });
}

function _apiUnlock(user, pwd, onSuccess, onError) {
    return $.ajax({
        type: "POST",
        url: "MethodsSession.aspx/Unlock",
        data: JSON.stringify({ U: user, P: pwd }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (msg) { if (onSuccess) onSuccess(_js(msg)); },
        error: function (msg) { if (onError) onError(_js(msg)); },
        timeout: _ajaxTimeout
    });
}

function _currentSiteID() {
    var siteID = $.cookie("currentSiteID");
    return siteID ? siteID | 0 : -1;
}

function _setCurrentSiteID(siteID) {
    $.cookie("currentSiteID", siteID);
}

function _apiSetTemp(data, onSuccess, onError) {
    return $.ajax({
        type: "POST",
        url: "MethodsSession.aspx/SetTemp",
        data: JSON.stringify({ Data: data }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (msg) { if (onSuccess) onSuccess(_js(msg)); },
        error: function (msg) { if (onError) onError(_js(msg)); },
        timeout: _ajaxTimeout
    });
}

function _apiGetSessionVariables(onSuccess, onError) {
    return $.ajax({
        type: "POST",
        url: "MethodsSession.aspx/GetSessionVariables",
        data: {},
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (msg) { if (onSuccess) onSuccess(_js(msg, true)); },
        error: function (msg) { if (onError) onError(_js(msg, true)); },
        timeout: _ajaxTimeout
    });
}

function _api(name, model, method, parameters, onSuccess, onError, sync) {
    if (!_vars)
        return null;

    return $.ajax({
        type: "POST",
        url: "Methods.aspx/" + name,
        data: JSON.stringify({ ClientID: _vars.ClientID, Model: model, Method: method, Parameters: parameters }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (msg) { if (onSuccess) onSuccess(_js(msg)); },
        error: function (msg) { if (onError) onError(_js(msg)); },
        timeout: name == "GetDateTime" ? _ajaxDateTimeTimeout : _ajaxTimeout,
        async: !sync
    });
}
function _apiFile(name, model, method, parameters, onSuccess, onError, sync) {
    if (!_vars)
        return null;

    return $.ajax({
        type: "POST",
        url: "Methods.aspx/" + name,
        data: JSON.stringify({ ClientID: _vars.ClientID, Model: model, Method: method, Parameters: parameters }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (msg) { if (onSuccess) onSuccess(_js(msg)); },
        error: function (msg) { if (onError) onError(_js(msg)); },
        timeout: 180000,
        async: !sync
    });
}

function _userAdd(userName, givenName, surname, fiscalCode, email, email2, phone, phone2, company, notes, roleID, tenantID, tenants, badgeClasses, maskPrivacy, pwdChangeRequired, key, userExpireDate,
                UserNotifyEmail, UserNotifySms, UserNotifyEmailOn, UserNotifySmsOn, UserNotifyTelegram, UserNotifyTelegramOn, UserVirtualReception, onSuccess, onError) {

    return $.ajax({
        type: "POST",
        url: "Methods.aspx/UserAdd",
        data: JSON.stringify({
            ClientID: _vars.ClientID, UserName: userName, GivenName: givenName, Surname: surname, FiscalCode: fiscalCode,
            Email: email, Email2: email2, Phone: phone, Phone2: phone2, Company: company, Notes: notes, RoleID: roleID,
            TenantID: (tenantID ? tenantID : 0), UserTenants: tenants, UserBadgeClasses: badgeClasses,
            UserMaskPrivacy: maskPrivacy, UserPwdChangeRequired: pwdChangeRequired,
            Key: key,
            UserExpireDate: userExpireDate,
            UserNotifyEmail: UserNotifyEmail, UserNotifySms: UserNotifySms, UserNotifyEmailOn: UserNotifyEmailOn, UserNotifySmsOn: UserNotifySmsOn,
            UserNotifyTelegram: UserNotifyTelegram, UserNotifyTelegramOn: UserNotifyTelegramOn,
            UserVirtualReception: UserVirtualReception

        }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (msg) { if (onSuccess) onSuccess(_js(msg)); },
        error: function (msg) { if (onError) onError(_js(msg)); },
        timeout: _ajaxTimeout
    });
}

function _userChangePwd(usId, key, onSuccess, onError) {
    return $.ajax({
        type: "POST",
        url: "Methods.aspx/UserChangePwd",
        data: JSON.stringify({ ClientID: _vars.ClientID, UsId: usId, Key: key }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (msg) { if (onSuccess) onSuccess(_js(msg)); },
        error: function (msg) { if (onError) onError(_js(msg)); },
        timeout: _ajaxTimeout
    });
}

function _userChangeMyPwd(oldKey, key, onSuccess, onError, sync) {
    if (!_vars)
        return null;
    return $.ajax({
        type: "POST",
        url: "MethodsSession.aspx/UserChangeMyPwd",
        data: JSON.stringify({ ClientID: _vars.ClientID, OldKey: oldKey, Key: key }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (msg) { if (onSuccess) onSuccess(_js(msg)); },
        error: function (msg) { if (onError) onError(_js(msg)); },
        timeout: _ajaxTimeout,
        async: !sync
    });
}

function _userChangeRole(username, roleNameNow, roleNameNew, onSuccess, onError) {
    return $.ajax({
        type: "POST",
        url: "Methods.aspx/UserChangeRole",
        data: JSON.stringify({ ClientID: _vars.ClientID, Username: username, RoleNameNow: roleNameNow, RoleNameNew: roleNameNew }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (msg) { if (onSuccess) onSuccess(_js(msg)); },
        error: function (msg) { if (onError) onError(_js(msg)); },
        timeout: _ajaxTimeout
    });
}

function _getIcons(onSuccess, onError, sync) {
    if (!_vars)
        return null;

    return $.ajax({
        type: "POST",
        url: "MethodsSession.aspx/GetIcons",
        data: JSON.stringify({ ClientID: _vars.ClientID }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (msg) { if (onSuccess) onSuccess(_js(msg)); },
        error: function (msg) { if (onError) onError(_js(msg)); },
        timeout: _ajaxTimeout,
        async: !sync
    });
}

function _setCurrentLocation(locationID) {
    _locationID = locationID;
}

function _addCommandClosedListener(functionRef) {
    _cmdClosedListeners.push(functionRef);
}

function _addAttribChangeListener(functionRef) {
    if (functionRef)
        _attribChangeListeners.push(functionRef);
}

function _delCommandClosedListener(functionRef) {
    var idx = _cmdClosedListeners.indexOf(functionRef);
    if (idx != -1) _cmdClosedListeners.splice(idx, 1);
}

function _runCommandClosedListeners(command) {
    for (var i = 0; i < _cmdClosedListeners.length; i++)
        _cmdClosedListeners[i](command);
}

function _runAttribChangeListeners(item) {
    for (var i = 0; i < _attribChangeListeners.length; i++)
        _attribChangeListeners[i](item);
}

function _addLocationChangedListener(functionRef) {
    _locationListeners.push(functionRef);
}

function _addSiteStatusChangedListener(functionRef) {
    _siteListeners.push(functionRef);
}

function _runSiteStatusChangedListeners() {

    for (var i = 0; i < _siteListeners.length; i++)
        _siteListeners[i]();
}

function _runLocationStatusChangedListeners() {
    for (var i = 0; i < _locationListeners.length; i++)
        _locationListeners[i]();
}

function sumSites(sites, SiteID) {

    var siteInfo = {};
    var minPriority = 1000;

    siteInfo.SiteName = "";
    siteInfo.Alarms = 0;
    siteInfo.Areas = 0;
    siteInfo.Devices = 0;
    siteInfo.Sensors = 0;
    siteInfo.PMLs = 0;
    siteInfo.MaxStatePriorityColorBg = "#5ef06a";
    siteInfo.StatePriorityColorBg = siteInfo.MaxStatePriorityColorBg;

    for (i = 0; i < sites.length; i++) {

        if (SiteID && sites[i].SiteID != SiteID)
            continue;

        siteInfo.Alarms += sites[i].Alarms;
        siteInfo.Areas += sites[i].Areas;
        siteInfo.Devices += sites[i].Devices;
        siteInfo.Sensors += sites[i].Sensors;
        siteInfo.PMLs += sites[i].PMLs;

        if (sites[i].MultiAttribStatePriorityID > 0 && sites[i].MultiAttribStatePriorityID < minPriority) {
            minPriority = sites[i].MultiAttribStatePriorityID;
            siteInfo.MaxStatePriorityColorBg = sites[i].StatePriorityColorBg;
            siteInfo.StatePriorityColorBg = sites[i].StatePriorityColorBg;
        }
    }

    return siteInfo;
}

function _getCurrentSiteInfo(result) {
    if (result == -1 || result == undefined)
        return;

    _siteInfo = sumSites(result);
    _runSiteStatusChangedListeners();
    _apiSetCurrentSiteInfo(_siteInfo);
}

function _getCurrentSiteAlert(result) {
    _siteAlert = result;
    _siteAlertChanged = true;

    if ($('#imgSiteAlert').length == 0)
        return;

    if (_siteAlert.length > 0)
        $('#imgSiteAlert')[0].style.display = "block";
    else
        $('#imgSiteAlert')[0].style.display = "none";
}

function _getLocationInfo(result) {
    if (result == -1)
        return;

    _locationInfo = result.sumGroupBy(null, 'Alarms')[0];
    _locationInfo.MaxStatePriorityColorBg = result[0].StatePriorityColorBg;
    _runLocationStatusChangedListeners();
}

function _checkLastUpdateTimeout() {

    // FIX Chrome 88+ che limita ad 1 minuto i timer dei tab in background per più di 5 minuti
    if (document.visibilityState === 'hidden')
        return;

    if ((new Date()) - _lastUpdateReceived >= _ajaxDateTimeTimeout)
        _goLogin();
}

function _getLastUpdate(result) {

    if (result == -1 && _vars) {
        _goLogin();
        return
    }
    if (typeof _lastUpdate == "undefined" || _lastUpdate != result)
        _getInfo();

    _lastUpdate = result;
    _lastUpdateReceived = new Date();
}

function _updateStatusError(result) {
    //if (result.status == 503 || result.statusText == "timeout") {
    //    //alert("_updateStatusError");
    //    //alert(result.status + " " + result.statusText);
    //    _goLogin();
    //}
}

function _updateStatus() {
    _api("GetDateTime", "Status", "GetLastUpdate", "", _getLastUpdate);
}

function _getSiteInfoStart(result) {
    _updateStatus();
    _siteLastUpdate = undefined;
}

function _lockApp() {
   _goLogin();
}

function _unlockCheck(result) {
    if (result.length == 36) {
        _vars.ClientID = result;
        _unlockApp();
        $.alert(msgUnlockDone, { type: 'success' });

        if (_unlockUserChanged)
            setTimeout(function () { location.reload(); }, 500);
    }
    else {
        $.alert(msgUnlockFailed);
    }
}

function _checkIdle() {

    if(!_sessionInactivityTimeoutSec)
        return;

    window.onload = _resetIdleTimer;
    document.onmousemove = _resetIdleTimer;
    document.onkeypress = _resetIdleTimer;

    $.cookie("lastUserActivity", Date.now());
    $.cookie("idleLogout", "0");

    function _idleExpired() {
        var dateNow = Date.now();
        var idleElapsed = (Date.now() - parseInt($.cookie("lastUserActivity"))) / 1000;
        var loginElapsed = (Date.now() - parseInt($.cookie("loginDate"))) / 1000;

       // console.log("elapsed: " + idleElapsed);
       // console.log("loginElapsed: " + loginElapsed);

        if(window.location.href.includes("Login.aspx"))
            return;

        if (idleElapsed > _sessionInactivityTimeoutSec || $.cookie("idleLogout") == "1") {
            _lockApp();
        }
        else if (loginElapsed > _sessionTimeoutSec) {
            _lockApp();
        }
    }

    function _resetIdleTimer() {

        if($.cookie("idleLogout") == "1")
            return;

        if (!$.cookie("lastUserActivity") || ($.cookie("lastUserActivity") < Date.now())) {
            $.cookie("lastUserActivity", Date.now());
        }

        clearTimeout(_idleTimer);
        _idleTimer = setTimeout(_idleExpired, _sessionInactivityTimeoutSec)
    }

    _idleExpired();
    _resetIdleTimer();

    setInterval(function () {
        _idleExpired();
    }, 3000);
};


 

function onCommandClose(command) {
    var index = _commandsSent.indexOf(command.CommandID);

    if (index > -1)
        _commandsSent.splice(index, 1);

    _runCommandClosedListeners(command);
}

function _updateInfo() {

    if (_locationID != -1)
        _api("GetList", "Location", "LocationInfoGet", _locationID + "/0", _getLocationInfo);

    _api("GetList", "Site", "SiteInfoGet", 0, _getCurrentSiteInfo);
    _api("GetList", "StatusAlert", "StatusAlertGet", 0, _getCurrentSiteAlert);
}

function onAttribChange(statusAttrib) {
    if (statusAttrib.MultiAttribID > 0)
        _runAttribChangeListeners(statusAttrib);
}

function _getInfo() {
    _updateInfo();
}

function _commandSent(result) {
    _commandResult = result.CommandID;
    if (_commandResult == -2)
        bootbox.alert(msgCommandFails);
    else if (_commandResult < 0)
        $.alert(msgSendCommandError);
}

function _checkCommandTimeout(CommandID) {
    var command = {};
    if (_commandsSent.indexOf(CommandID) > -1) {
        console.log("ERROR CommandID: " + CommandID);
        command.CommandID = CommandID;
        command.CommandTypeID = -1;
        _runCommandClosedListeners(command);
        //$.alert(msgCommandUnsent);
    }
}

function _sendCommand(DeviceID, CommandTypeID, Params, Direct, NoTimeout) {

    var params = {
        CommandDeviceID: DeviceID,
        CommandTypeID: CommandTypeID,
        CommandParams: Params,
        Direct: Direct
    };
    _api("GetObjObj", "Command", "CommandAdd", params, _commandSent, null, true);
    console.log("SEND CommandID: " + _commandResult);
    _commandsSent.push(_commandResult);

    if (!NoTimeout && _commandResult > 0)
        setTimeout(_checkCommandTimeout, _commandTimeout, _commandResult);

    return _commandResult;
}

function onCommandReceive(cmd) {
    var camDeviceID;
    
    if (document.hidden ||
        cmd.CommandDeviceID != browserDeviceID ||
        cmd.CommandTypeID != streamingCommandTypeID)
        return;

    // il browser ha ricevuto un comando di visualizzazione di una telecamera

    console.log("STREAMING COMMAND RECEIVED");

    camDeviceID = cmd.CommandParams | 0;

    // la videocamera è già mostrata nel tab corrente
    if (_viewingCamDeviceID.indexOf(camDeviceID) > -1)
        return;

    
    startLiteStreaming(camDeviceID, "- ALLARME");
    _viewingCamDeviceID.push(camDeviceID);
}

function usrCfgGet(userCfgPageName, onResult) {
    _api("GetList", "UserCfg", "UserCfgGet", userCfgPageName, function(resultList) {
        if (Array.isArray(resultList)) {
            resultList.forEach(item => {
                if (item && item.UserCfgValue) {
                    try {
                        item.UserCfgValue = JSON.parse(item.UserCfgValue);
                    } catch (e) { }
                }
            });
        }
        onResult(resultList);
    }, onResult);
}

function usrCfgSetProp(userCfgPageName, userCfgKeyName, propName, value, onResult){
    _api("GetIntObj", "UserCfg", "UserCfgUpd", {
        UserCfgPageName: userCfgPageName,
        UserCfgKeyName: userCfgKeyName,
        PropName: propName,
        Value: value
    }, onResult, onResult);
}

function usrCfgSetAllProps(userCfgPageName, userCfgKeyName, userCfgValue, onResult) {
    // se userCfgValue è un oggetto lo converto in stringa
    if (userCfgValue && typeof userCfgValue === 'object')
        userCfgValue = JSON.stringify(userCfgValue);

    _api("GetIntObj", "UserCfg", "UserCfgAllUpd", {
        UserCfgPageName: userCfgPageName,
        UserCfgKeyName: userCfgKeyName,
        UserCfgValue: userCfgValue
    }, onResult, onResult);
}

function initHub() {
    var connection = $.hubConnection(location.href.substring(0, location.href.lastIndexOf("/") + 1));
    var hub = connection.createHubProxy("eventsHub");
    hub.on("onCommandClose", onCommandClose);
    hub.on("onCommandReceive", onCommandReceive);
    hub.on("onAttribChange", onAttribChange);

    //connection.start({ jsonp: true })
    //            .done(function () {
    //            })
    //            .fail(function (a) {
    //                if(window.location.href.indexOf("Login.aspx") == -1)
    //                    bootbox.alert(msgSignalRFailed);
    //            });
    startTrackVisibility(connection);
}

function _start() {
    if (!_vars)
        return;

    setInterval(function () { _updateStatus(); _checkLastUpdateTimeout(); }, 1000);
    setTimeout(function () { _updateStatus(); }, 700);
    setTimeout(function () { _checkIdle(); }, 1000);
    //setTimeout(function () { _updateInfo() }, 1000);
    //setInterval(_runSiteStatusChangedListeners, 4000);
    initHub();

}
 
function startTrackVisibility(connection) {
    var hidden = "hidden";

    // Standards:
    if (hidden in document)
        document.addEventListener("visibilitychange", onchange);
    else if ((hidden = "mozHidden") in document)
        document.addEventListener("mozvisibilitychange", onchange);
    else if ((hidden = "webkitHidden") in document)
        document.addEventListener("webkitvisibilitychange", onchange);
    else if ((hidden = "msHidden") in document)
        document.addEventListener("msvisibilitychange", onchange);
    // IE 9 and lower:
    else if ("onfocusin" in document)
        document.onfocusin = document.onfocusout = onchange;
    // All others:
    else
        window.onpageshow = window.onpagehide
            = window.onfocus = window.onblur = onchange;

    function onchange(evt) {
        var v = "visible", h = "hidden",
            evtMap = {
                focus: v, focusin: v, pageshow: v, blur: h, focusout: h, pagehide: h
            };

        evt = evt || window.event;
        //    if (evt.type in evtMap)
        //        document.body.className = evtMap[evt.type];
        //    else
        //        document.body.className = this[hidden] ? "hidden" : "visible";
        var status = '';
        if (evt.type in evtMap)
            status = evtMap[evt.type];
        else
            status = this[hidden] ? "hidden" : "visible";

        if (status == 'visible') {
            connection.start({ jsonp: true })
                .done(function () {
                })
                .fail(function (a) {
                    //if(window.location.href.indexOf("Login.aspx") == -1)
                    //    bootbox.alert(msgSignalRFailed);
                });

            connection.stateChanged(function (state) {
                var stateConversion = { 0: 'connecting', 1: 'connected', 2: 'reconnecting', 4: 'disconnected' };
                console.log('SignalR: ' + stateConversion[state.oldState] + ' => ' + stateConversion[state.newState]);

                //fix disconnessione SignalR (es. tab in secondo piano per più di 5 minuti)
                if (state.oldState == 1 && state.newState == 4) {
                    console.log("SignalR: RESTARTING");
                    setTimeout(() => connection.start(), 0);
                }

            });

        } else {
            connection.stop();
        }

    }

    // set the initial state (but only if browser supports the Page Visibility API)
    if (document[hidden] !== undefined)
        onchange({ type: document[hidden] ? "blur" : "focus" });
};

$(document).ready(function () {
    _start();
});

document.addEventListener("visibilitychange", function () {
    // FIX Chrome 88+ che limita ad 1 minuto i timer dei tab in background per più di 5 minuti
    // https://usefulangle.com/web-updates/post/110/chrome-88-will-throttle-timers-1-minute

    if (document.visibilityState === 'visible')
        _lastUpdateReceived = new Date();
});

function updateChecboxSelectAll(idObj) {
    const checkboxes = document.querySelectorAll(`#${idObj} input[type="checkbox"]`);
    const isChecked = Array.from(checkboxes).some(c => c.checked);
    checkboxes.forEach(c => {
        c.checked = !isChecked;
    });
    const button = document.querySelector('[data-bb-handler="selectAll"]');
    button.textContent = isChecked ? bootBox_Select_All : bootBox_Deselect_All;
    return false;
}
function updateButtonSelectAll(idObj) {
    const checkboxes = document.querySelectorAll(`#${idObj} input[type="checkbox"]`);
    const isChecked = Array.from(checkboxes).some(c => c.checked);
    const button = document.querySelector('[data-bb-handler="selectAll"]');
    button.textContent = !isChecked ? bootBox_Select_All : bootBox_Deselect_All;
    return false;
}
// Rende Attivo il  draag nei bootbox .modal-content => .modal-header, .modal-footer
function activeDragBootbox() {
    const modalContent = $(".bootbox .modal-content");
    const modalHeader = $(".bootbox .modal-header");
    const modalFooter = $(".bootbox .modal-footer");
    const w = $(window).width()
    const h = $(window).height()

    if (modalContent.length)
        modalContent.draggable({
            handle: ".modal-header, .modal-footer",
            //containment: "window",
            containment: [0, -100, w-200, h-100],
            cursor: "grabbing",
            iframeFix: true,
            revertDuration: 10,
            start: function (event, ui) {
                $(".modal-header, .modal-footer").css("cursor", "grabbing");
            },
            stop: function (event, ui) {
                $(".modal-header, .modal-footer").css("cursor", "grab");
            }
        });
    if (modalHeader.length)
        modalHeader.css("cursor", "grab");
    if (modalFooter.length)
        modalFooter.css("cursor", "grab");

    const closeButton = $(".modal-header.ui-draggable-handle .bootbox-close-button.close");
    if (closeButton.length)
        closeButton.css({
            "transform": "scale(1.5)",
            "transition": "transform 0.2s ease, color 1s ease,text-shadow 0.8s ease",
            //"color": "#ef5757",
           // "text-shadow":"0 1px 0 red"

        });
    removeAriaHiddenFromBootbox()
}

function removeAriaHiddenFromBootbox() {
    const closeButton = $(".modal-header.ui-draggable-handle .bootbox-close-button.close");
    if (closeButton.length)
        closeButton.removeAttr('aria-hidden');
}

// Funzione di controllo  permessi  page-funzione with REDIRECT
function checkPermittedWithRedirect(page, functionName) {
    const redirect_page = 'NoAuth.aspx'
    var isAuthorized = checkPermitted(page, functionName) 
    if (!isAuthorized) {
        document.location.href = redirect_page;
        return false;
    }
    return isAuthorized
}

// Funzione di controllo  permessi  page-funzione 
function checkPermitted(page, action) {  
    if (typeof page == 'string')
        page = [page];

    return foundIdentity(page, action)   
}
function checkPermitted_page(action) {
    const authBotton = _vars.SecurityView.map(x => ({ key: x.AuthEntityName, value: x.AuthFunctionName }))
    var currentPageUrl = window.location.href;
    var aspxPage = currentPageUrl.match(/[^\/]+\.aspx/);
    if (aspxPage == null)
        return;
    var list_page = authBotton.filter(x => x.key == aspxPage[0])

    return list_page.some(x => x.value == action);
}
function foundIdentity_OLD(pages, action) {

    if ($.cookie('checkPermissions') == 'True') {
        if (Array.isArray(pages) && pages.length > 0) {
            var ability = checkMenuAbility(pages);
            if (ability === 1) {
                return true;
            }
            else if (ability === -1) {
                return false;
            }
            return _vars.SecurityView.some(x => pages.includes(x.AuthEntityName) && x.AuthFunctionName == action);
        } else {
            return false
        }
    } else
        return true;
    
}
function foundIdentity(pages, action) {

    if ($.cookie('checkPermissions') == 'True') {
        if (Array.isArray(pages) && pages.length > 0) {
            var ability = checkMenuAbility(pages);
            if (ability === 1) {
                return true;
            }
            else if (ability === -1) {
                return false;
            }

            if (Array.isArray(_vars.SecurityView) && _vars.SecurityView.length > 0) {
                return _vars.SecurityView.some(x =>
                    pages.includes(x.AuthEntityName) && x.AuthFunctionName === action
                );
            } else {
                return false;
            }
        } else {
            return false
        }


    } else
        return true;

}

function checkMenuAbility(pages) {
    let cont = 0;


    if (Array.isArray(pages) && pages.length == 1) {
        switch (pages[0]) {
            case 'ConfigMainSystem.aspx':
                cont = checkPermittedSystemMenu() == true ? 1 : -1;
                break;
            case 'ConfigMainAnag.aspx':
                cont = checkPermittedAnagraphicMenu() == true ? 1 : -1;
                break;
            case 'AccessControl.aspx':
                cont = checkPermittedAccessControlMenu() == true ? 1 : -1;
                break;
            case 'ConfigNotifyMenu.aspx':
                cont = checkPermittedNotifyMenu() == true ? 1 : -1;
                break;
            case 'NoAuth.aspx':
                cont = 1;
                break;
            case 'Login.aspx':
                cont = 1;
                break;
            default:
                break;
        }
        return cont;
    }
    
}
function checkPermittedSystemMenu() {
    const menu = ["ConfigIcon","ConfigMultiAttrib", "ConfigMultiAttribState", "ConfigDeviceStatusIcon", "ConfigAttrib",
        "ConfigDeviceBrand", "ConfigDeviceType", "ConfigDeviceModel", "ConfigTree", "ConfigAttribAssign", "ConfigStatePriorityColor",
        "ConfigCommandType", "ConfigNotice", "ConfigTag", "ConfigPage"];

    const menuWithAspx = menu.map(item => `${item}.aspx`);

    return foundIdentity(menuWithAspx, "VIEW_LINK");  
}
function checkPermittedAnagraphicMenu() {
    const menu = ["ConfigTenant", "ConfigSite", "ConfigLocation", "ConfigRolePermission", "ConfigDevice", "ConfigUser"];

    const menuWithAspx = menu.map(item => `${item}.aspx`);
    return foundIdentity(menuWithAspx, "VIEW_LINK");
}
// togliere AccessControlLog
function checkPermittedAccessControlMenu() {
    const menu = ["AccessControlPerson", "AccessControlKey", "AccessControlAssignment", "AccessControlZone", "AccessControlCategory",
        "AccessControlLog", "AccessControlCompany", "AccessControlRole", "AccessControlImport"];

    const menuWithAspx = menu.map(item => `${item}.aspx`);
    return foundIdentity(menuWithAspx, "VIEW_LINK");
}
function checkPermittedNotifyMenu() {
    const menu = ["AccessControlHoliday", "ConfigNoticeTime", "ConfigNoticeGroup", "ConfigNoticeLevel",
        "ConfigNoticeState", "ConfigNoticeTempl", "ConfigAlarmCommands"];

    const menuWithAspx = menu.map(item => `${item}.aspx`);
    return foundIdentity(menuWithAspx, "VIEW_LINK");
}
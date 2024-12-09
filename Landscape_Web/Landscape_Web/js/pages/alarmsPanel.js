var alarmList;
var lastParams;
var lastChange = null;
var alarmViewModel = null;
var locations, models, states, devices, sites;
var alarmSelectedIndex = null;
var loadingDetails = true;
var blinkTime = 20000;
var loadingTimer;
var maxElapsed = 5;
var _maxSoundPlayCount = 300;
var sensorDeviceTypeID = 12;
var sensorAttribID = 1017;

function initSounds() {
    createjs.Sound.removeSound("logout");
    createjs.Sound.removeSound("alarm");
    createjs.Sound.removeSound("offline");
    createjs.Sound.removeSound("failure");
    createjs.Sound.registerSound("audio/logout.mp3?v=1", "logout");
    createjs.Sound.registerSound("audio/alarm.mp3?v=1", "alarm");
    createjs.Sound.registerSound("audio/offline.mp3?v=1", "offline");
    createjs.Sound.registerSound("audio/failure.mp3?v=1", "failure");
    _soundPlayCount = 0;
}

function playAlarmSound(statePriorityAlarm) {

    var currentSiteAlarmsCount = $.cookie("currentSiteAlarmsCount") | 0;

    //if ($.cookie("currentSiteAlarmsCount") == undefined && _siteInfo.Alarms <= currentSiteAlarmsCount)
    //    return;

    //$.cookie("currentSiteAlarmsCount", _siteInfo.Alarms);
    if ($.cookie("playAudioInProgress") == "true") {
        return;
    }

    if (_soundPlayCount > _maxSoundPlayCount)
        initSounds();// workaround for WebAudioSoundInstance increase count (memory leak)

    var sndID = null;

    if (statePriorityAlarm == statePriorityAlarm)
        sndID = "alarm";
    if (statePriorityAlarm == statePriorityOffline)
        sndID = "offline";
    if (statePriorityAlarm == statePriorityFailure)
        sndID = "failure";

    if (sndID) {
        var date = new Date();
        date.setTime(date.getTime() + (8000));
        $.cookie("playAudioInProgress", true, { expires: date });
        var snd = createjs.Sound.play(sndID);
        console.log("PLAY SOUND");
        snd.on("complete", function (e) {
            $.cookie("playAudioInProgress", false);
            this.removeEventListener('ended', arguments.callee, false);
        });
        _soundPlayCount++;
    }

    //$.cookie("currentSiteAlarmsCount", _siteInfo.Alarms);
}

function getData() {

    $(document).ajaxStop(function () {
        $(this).unbind("ajaxStop");
        loadingDetails = false;
        setTimeout(function () { $('#txtDeviceID').val(selCaptionAll) }, 500);
    });
}

function alarmsGet(result) {
    alarmList = result;
    //alarmList = [];
    //alarmList.push.apply(alarmList, result);
    alarmViewModel.alarms(alarmList);
    clearTimeout(loadingTimer);
    
    //if (!loadingTimer)
    //    loadingTimer = setTimeout(function () {
            alarmViewModel.isLoading(false);
            loadingTimer = null;
            console.log("LOADED");
        //}, 1000);
}

function getAlarms() {
    var params = {};
    _api("GetListObj", "Status", "StatusAlarmGet", params, alarmsGet);
    lastParams = params;
}

function getSensors() {
    _api("GetListObj", "Status", "StatusAttribGet", {
        AttribID: sensorAttribID,
        DeviceTypeID: sensorDeviceTypeID
    },
    sensorsGet); 
}

function sensorsGet(result) {
    debugger
    alarmViewModel.sensors(result);
}

function AlarmViewModel() {
    var self = this;

    self.sound = ko.observable(true);
    self.isLoading = ko.observable(true);
    self.alarms = ko.observableArray([]);
    self.sensors = ko.observableArray([]);

    self.soundImg = ko.computed(function () {
        if (self.sound())
            return "img/speakerOn.png";
        else
            return "img/speakerOff.png";

    }, this);


    self.soundClick = function (iconID) {
        self.sound(!self.sound());
    };

    self.semaphoreImg = ko.computed(function () {

        if (!self.alarms() || self.alarms() < 1)
            return "img/semaphoreBig_Green.gif";

        var minPriority = Math.min.apply(Math, self.alarms().map(function (o) { return o.MultiAttribStatePriorityID; }))
        var lastElapsed = Math.min.apply(Math, self.alarms().map(function (o) { return o.Elapsed; }))

        if (minPriority == 2) {
            if (lastElapsed < maxElapsed && self.sound())
                playAlarmSound(statePriorityAlarm);
            return "img/semaphoreBig_Red.gif";
            
        }
        else if (minPriority == 3 || minPriority == 4) {
            if (lastElapsed < maxElapsed && self.sound())
                playAlarmSound(statePriorityFailure);
            return "img/semaphoreBig_Yellow.gif";
        }
        else {
            return "img/semaphoreBig_Green.png";
        }

        return "img/semaphoreBig_Green.png";
    }, this);

    self.alarmCount = ko.computed(function () {
        return "<strong>" + self.alarms().length + "</strong> §§MSG/ALARMS_COUNT";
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

    initSounds();
    alarmViewModel = AlarmViewModel();
    ko.applyBindings({ alarm: alarmViewModel }, $("#divAlarmsPanelMain")[0]);
    getAlarms();
    getData();
    _addSiteStatusChangedListener(alarmsAttribChanged);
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

    $("#trMainHeader").hide();
    $(".control-sidebar-bg").css("width", "50px")
    $(".control-sidebar").css("width", "50px")
    $(".main-sidebar").hide();
    $(".main-header").hide();
    $("#tech-tree-embedded").hide();
    $("#sectionContent").attr("class", "");

    setTimeout(function () {
        $('.content-wrapper').css('min-height', '100vh');
    }, 1000);

    getSensors();
    setInterval(function () { setBlinking(); }, 1000);
    setInterval(function () { getSensors(); }, 5000);
    initPage();
});
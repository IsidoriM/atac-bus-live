var calFirstDay = null;
var calLastDay = null;
var skedJobs = null;
var skedDayJobs = null;
var skedMonthJobs = null;
var skedViewModel;
var jobList;
var selectedDay = null;
var hours = [];
var minutes = [];

function itemUpd(result) {
    ret = result;

    if (ret > 0) {
        //$.alert(msgDataUpdated, { type: 'success' });
        getJobs();
    }
    else if (ret == -2) {
        bootbox.alert("§§MSG/ALREDY_PRESENT");
    }
    else
        $.alert(msgDataUpdateError);
}

function redrawCal() {
    $('#my-datepicker').datepicker('remove');
    $("#my-datepicker").datepicker({
        format: dateFormatString,
        language: datePickerLanguage,
        // todayHighlight: true,
        beforeShowDay: function (date) {
            var day = date.format(dateFormatString);
            if (!calFirstDay) calFirstDay = day;
            calLastDay = day;
            if (skedMonthJobs && ~skedMonthJobs.indexOf(day)) {
                return { classes: 'highlighted', tooltip: null };
            }
        }
    }).on('changeDate', function (e) {
        getDayJobs(e.date);
        skedViewModel.selectedDayTitle(e.date.formatDate(dateFormatString));
        selectedDay = e.date;
    });

    if (selectedDay)
        $("#my-datepicker").datepicker("setDate", selectedDay);
}

function pageInit() {
    for (i = 0; i < 24; i++) hours.push({ hour: i, hourText: String("0" + i).slice(-2) });
    //for (i = 0; i <= 59; i++) minutes.push({ minute: i, minuteText: String("0" + i).slice(-2) });
    for (i = 0; i <= 55; i += 5) minutes.push({ minute: i, minuteText: String("0" + i).slice(-2) });
    redrawCal();
    getJobs();
}

function jobsGet(result) {
    skedJobs = result;
    skedMonthJobs = skedJobs.map(function (s) { return dateParse(s.SkedDate).format(dateFormatString); });
    redrawCal();
    if (selectedDay) {
        getDayJobs(selectedDay);
    }
}

function getJobs() {
    _api("GetList", "SkedJob", "SkedDayJobGet",
        httpGetDate(dateFormat(calFirstDay, dateFormatString)) + "/" +
        httpGetDate(dateFormat(calLastDay, dateFormatString)) + "/" +
        _currentSiteID(),
        jobsGet);
}

function dayJobsGet(result) {
    skedDayJobs = result;
    skedViewModel.dayJobs(skedDayJobs);
}

function getDayJobs(day) {
    _api("GetList", "SkedJob", "SkedDayJobGet",
        httpGetDateFromDate(day) + "/" +
        httpGetDateFromDate(day) + "/" +
        _currentSiteID(),
        dayJobsGet);
}

function getJobList(result) {
    jobList = result;
    skedViewModel.jobs(jobList);
}

function getData() {
    _api("GetList", "SkedJob", "SkedJobGet", "0/" + _currentSiteID() + "/NULL/0/0", getJobList);
}

function emptyJob() {
    var self = this;
    self.SkedID = null;
    self.SkedJobID = null;
    self.SkedDate = jsDateToJSON(selectedDay);
    self.SkedJobName = "";
    self.SkedExecuted = null;
    return self;
}

function addJob() {
    skedDayJobs.push(new emptyJob());
    skedViewModel.dayJobs(skedDayJobs);
    skedViewModel.selectedJob(skedViewModel.dayJobs()[skedViewModel.dayJobs().length - 1]);
}

function SkedViewModel() {
    var self = this;
    self.jobs = ko.observableArray();
    self.dayJobs = ko.observableArray();
    self.selectedJob = ko.observable();
    self.selectedJobIndex = ko.observable();
    self.hours = ko.observableArray(hours);
    self.minutes = ko.observableArray(minutes);
    self.selectedDayTitle = ko.observable();
    self.selectJob = function (index, item) {
        self.selectedJob(item);
        self.selectedJobIndex(index);
        return true;
    };
    self.getHourVal = function (data) {
        return data.SkedDate ? dateParse(data.SkedDate).getHours() : 0;
    }
    self.getMinuteVal = function (data) {
        return data.SkedDate ? dateParse(data.SkedDate).getMinutes() : 0;
    }
    self.onDelJobClick = function (data, event) {
        if (self.selectedJob().SkedID)
            bootbox.confirm(msgItemDeleteConfirm, function (result) {
                _api("GetInt", "Sked", "SkedDel", self.selectedJob().SkedID + '/NULL', itemUpd);
            });
        else
            self.jobActions.remove(data);
    }

    self.onConfirmJobClick = function (data, event) {

        var msg = "", item;

        if ($("#ddlSkedHour")[0].selectedIndex == 0) {
            msg = "§§MSG/SELECT_HOUR"
            item = $("#ddlSkedHour")[0];
        }
        else if ($("#ddlSkedMinute")[0].selectedIndex == 0) {
            msg = "§§MSG/SELECT_MINUTES"
            item = $("#ddlSkedMinute")[0];
        }
        else if ($("#ddlSkedJobID")[0].selectedIndex == 0) {
            msg = "§§MSG/SELECT_PROGRAM"
            item = $("#ddlSkedJobID")[0];
        }

        if (msg != "") {
            bootbox.alert(msg, function (result) { setTimeout(function () { item.focus() }, 100); });
            return;
        }

        var d = data.SkedID > 0 ? dateParse(data.SkedDate) : selectedDay;
        var hours = $("#ddlSkedHour")[0].value;
        var minute = $("#ddlSkedMinute")[0].value;

        d.setHours(hours);
        d.setMinutes(minute);
        d.setSeconds(0);

        _api("GetIntObj", "Sked", "SkedUpd", {
            SkedID: data.SkedID,
            SkedSkedJobID: data.SkedJobID,
            SkedDate: jsDateToJSON(d)
        }, itemUpd);
    }
    return self;
}

function onCloneDay() {

    bootbox.prompt("§§MSG/WRONG_START_DATE",
                    function (dtStart) {
                        if (dtStart)
                            if (!dateFormat(dtStart, dateFormatString))
                                bootbox.alert("§§MSG/WRONG_DATE");
                            else
                                bootbox.prompt("§§MSG/WRONG_END_DATE",
                                function (dtEnd) {
                                    if (dtEnd)
                                        if (!dateFormat(dtEnd, dateFormatString))
                                            bootbox.alert("§§MSG/WRONG_DATE");
                                        else
                                            _api("GetIntObj", "Sked", "SkedCloneDay", {
                                                SkedDate: jsDateToJSON(selectedDay),
                                                SkedStartDate: dateFormat(dtStart, dateFormatString),
                                                SkedEndDate: dateFormat(dtEnd, dateFormatString)
                                            }, itemUpd);
                                });
                    });
}

function onDelDay() {
    bootbox.confirm("§§MSG/DEL_CONFIRM", function (result) {
        _api("GetInt", "Sked", "SkedDel", "0/" + httpGetDateFromDate(selectedDay), itemUpd);
    });
}

$(document).ready(function () {
    if (_currentSiteID() == -1)
        document.location = "Default.aspx";

    skedViewModel = new SkedViewModel();
    ko.applyBindings(skedViewModel, $("#tblViewDayJobs")[0]);

    getData();
    pageInit();
});

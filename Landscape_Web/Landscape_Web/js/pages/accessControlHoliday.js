var strSourceSingle = 'single';
var strSourceRecur = 'recur';
var currentYear = moment().year();
var holiday = [];
var holidayNational = [];
var city;

var $cal = $('#holiday_calendar');

function getAcsHolidayNational() {
    _api("getList", "AcsHoliday", "AcsHolidayNationalGet", "", dataGetAcsHolidayNational);
}

function dataGetAcsHolidayNational(result) {
    if (result.length >= 0) {
        holidayNational = result;
    } else
        $.alert(msgDataUpdateError);
}

function getAcsHoliday() {
    _api("getList", "AcsHoliday", "AcsHolidayGet", "0/NULL/0/0/0/0/0/0", createCalendar);
}

function createCalendar(result) {

    $("#btn_hol").remove();

    if (result.length >= 0) {
        holiday = result;
        var curEven = [];
        var singleeven = [];
        $.each(result, function (index, value) {
            if (value.AcsHolidayYear == null)
                curEven.push(
                    {
                        id: value.AcsHolidayID,
                        title: value.AcsHolidayName,
                        start: moment(value.AcsHolidayDay + "-" + value.AcsHolidayMonth + "-" + currentYear, "DD-MM-YYYY"),
                        cityID: value.AcsHolidayCityID,
                        tenantID: value.AcsHolidayTenantID
                    }
                );
            else
                singleeven.push(
                    {
                        id: value.AcsHolidayID,
                        title: value.AcsHolidayName,
                        start: moment(value.AcsHolidayDay + "-" + value.AcsHolidayMonth + "-" + value.AcsHolidayYear, "DD-MM-YYYY"),
                        cityID: value.AcsHolidayCityID,
                        tenantID: value.AcsHolidayTenantID
                    }
                );

        });

        var allSources = [
            {
                id: strSourceRecur,
                events: curEven,
                color: 'deepskyblue',
                textColor: 'white'
            },
            {
                id: strSourceSingle,
                events: singleeven,
                color: 'red',
                textColor: 'white'
            }
        ];
        $cal.fullCalendar({
            customButtons: {
                myCustomButton: {
                    text: 'custom!',
                    click: function () {
                        alert('clicked the custom button!');
                    }
                }
            },

            //handleWindowResize: true,
            lang: calendarLanguage,
            height: 'auto',
            header: {
                left: 'prev,next today',
                center: 'title myCustomButton',
                right: 'year,month'
            },
            defaultDate: moment().year(currentYear),
            defaultView: 'year',
            yearColumns: 4,
            selectable: true,
            selectHelper: true,
            selectConstraint: {
                start: '00:00',
                end: '24:00'
            },
            eventConstraint: {
                start: '00:00',
                end: '24:00',
            },
            select: function (start, end) {

               

                var dialog = bootbox.dialog({
                    title: '§§TBL/DIALOG_CREATE <span style="float:right;margin-right: 30px;">' + start.locale(calendarLanguage).format('DD-MMMM-YYYY') + '</span>',
                    message: msgForm('', 0, ''),
                    //size: 'large',
                    buttons: {
                        cancel: {
                            callback: function () {
                                $cal.fullCalendar('unselect');
                                console.log('Custom cancel clicked');
                            }
                        },
                        ok: {
                            callback: function () {
                                var cityName = $("#form_event_city")[0].value;
                                var nam = $('#form_event_name')[0].value;
                                var recur = $("#form_event_recur")[0].checked;
                                var cityID = cityByName(cityName);
                                //var eventData = {
                                //    title: nam,
                                //    start: start,
                                //    extendedProps: { recur: recur }
                                //};

                                if (cityName && cityID < 1 && cityName.toUpperCase() != "§§TBL/ALL_CITY") {
                                    $("#form_event_city")[0].value = "";
                                    $("#form_event_city")[0].focus();
                                    return false;
                                }

                                _api("GetIntObj", "AcsHoliday", "AcsHolidayUpd", {
                                    AcsHolidayName: nam,
                                    AcsHolidayYear: recur ? null : start.year(),
                                    AcsHolidayMonth: start.month() + 1,
                                    AcsHolidayDay: start.date(),
                                    AcsHolidayCityID: cityID,
                                    AcsHolidayTenantID: _vars.TenantID
                                }, updateCalendar);

                                console.log('Custom OK clicked');
                            }
                        }
                    }
                });
            },
            //select: function (start, end) {
            //    var title = prompt('Event Title:');
            //    var eventData;
            //    if (title) {
            //        eventData = {
            //            title: title,
            //            start: start,
            //            end: end
            //        };
            //        $(cal).fullCalendar('renderEvent', eventData, true); // stick? = true
            //    }
            //    $(cal).fullCalendar('unselect');
            //},
            firstDay: 0,
            editable: true,
            eventMouseover: function (event, jsEvent, view) {
                var rec = '';
                if (event.source.id == strSourceRecur)
                    rec = '§§TBL/RECUR';
                $(this).tooltipster({
                    animation: 'fade',
                    content: event.title + " " + rec,
                    contentAsHTML: true,
                    delay: 200,
                    interactive: true,
                    theme: 'tooltipster-punk',
                    debug: false
                });
            },
            eventDestroy: function (event, element, view) {
                //alert("removing stuff");
            },
            eventClick: function (calEvent, jsEvent, view) {
                //var r = confirm("Delete " + calEvent.title);
                //if (r === true) {
                //    $(cal).fullCalendar('removeEvents', calEvent._id);
                //}
                var title = calEvent.title;
                var start = calEvent.start;
                var idholiday = calEvent.id;
                var cityID = calEvent.cityID;
                var checkRecu = '';
                if (calEvent.source.id == strSourceRecur)
                    checkRecu = 'checked';

                if( (_vars.RoleID == adminRoleID) || (calEvent.tenantID == _vars.TenantID)) {

                    var dialog = bootbox.dialog({
                        title: '§§TBL/DIALOG_UPD_DEL <span style="float:right;margin-right: 30px;">' + start.locale(calendarLanguage).format('DD-MMMM-YYYY') + '</span>',
                        message: msgForm(title, cityID, checkRecu),
                        //size: 'large',
                        buttons: {
                            delete: {
                                label: '<i class="fa fa-trash-o" aria-hidden="true"></i>',
                                className: 'btn-danger float_left',
                                callback: function () {
                                    _api("GetInt", "AcsHoliday", "AcsHolidayDel", idholiday, updateCalendar);
                                    console.log('Custom delete clicked');
                                }
                            },
                            cancel: {
                                className: 'btn-default',
                                callback: function () {
                                    $cal.fullCalendar('unselect');
                                    console.log('Custom cancel clicked');
                                }
                            },
                            ok: {
                                className: 'btn-primary',
                                callback: function () {
                                    var cityName = $("#form_event_city")[0].value;
                                    var nam = $('#form_event_name')[0].value;
                                    var recur = $("#form_event_recur")[0].checked;
                                    var cityID = cityByName(cityName);
                                    //var eventData = {
                                    //    title: nam,
                                    //    start: start,
                                    //    extendedProps: { recur: recur }
                                    //};

                                    if (cityName && cityID < 1 && cityName.toUpperCase() != "§§TBL/ALL_CITY") {
                                        $("#form_event_city")[0].value = "";
                                        $("#form_event_city")[0].focus();
                                        return false;
                                    }
                                    //var eventData = {
                                    //    title: nam,
                                    //    start: start,
                                    //    extendedProps: { recur: recur }
                                    //};

                                    _api("GetIntObj", "AcsHoliday", "AcsHolidayUpd", {
                                        AcsHolidayID: idholiday,
                                        AcsHolidayName: nam,
                                        AcsHolidayYear: recur ? null : start.year(),
                                        AcsHolidayMonth: start.month() + 1,
                                        AcsHolidayDay: start.date(),
                                        AcsHolidayCityID: cityID
                                    }, updateCalendar);

                                    console.log('Custom OK clicked');
                                }
                            }
                        }
                    });
                }
                else {
                    var dialog = bootbox.dialog({ title: '§§TBL/ACCESS_DENIED', message: '§§TBL/CANNOT_MODIFY_HOLIDAY' });
                }
            },
            eventLimit: true, // allow "more" link when too many events
            eventSources: allSources,
            viewRender: function (view, element) {
                view.title = '§§TBL/TITLE ' + view.title;
                currentYear = view.intervalStart.format('YYYY');
                var events = $cal.fullCalendar('clientEvents');
                $.each(events, function (index, value) {
                    if (value.source.id == strSourceRecur) {
                        value.start.year(currentYear);
                        $cal.fullCalendar('updateEvent', value);
                    }
                });

                if (currentYear == (moment().year()) || currentYear == (moment().year() + 1)) {
                    $('#btn_hol').removeClass('fc-state-disabled');
                    $('#btn_hol').removeAttr('disabled');
                } else {
                    $('#btn_hol').addClass('fc-state-disabled');
                    $('#btn_hol').attr('disabled', 'disabled');
                }
            }
        });

        var hol = '<button id="btn_hol" type="button" class="fc-button fc-state-default fc-corner-left fc-corner-right "><i class="fa fa-cog" aria-hidden="true"></i></button>';
        /*fc-state-disabled " disabled="disabled"*/
        $('.fc-toolbar .fc-left').append(hol);
        $("#btn_hol").on('click', function () {
            var lHolidayDate = [];
            $.each(result, function (index, value) {
                start: moment(value.AcsHolidayDay + "-" + value.AcsHolidayMonth + "-" + value.AcsHolidayYear, "DD-MM-YYYY");

            });

            var lHol = '<tr><td class=""></td><td style="float:right"></td><td><input id="hol_nat_select_all" class="formCheckbox" type="checkbox" /></td></tr>';
                
            var holNat_curYear = _.where(holidayNational, { AcsHolidayYear: parseInt(currentYear) });
            var holNat_empty = true;
            $.each(holNat_curYear, function (index, value) {
                var present = false;
                $.each(result, function (index2, value2) {
                    if ((value2.AcsHolidayDay == value.AcsHolidayDay) && (value2.AcsHolidayMonth == value.AcsHolidayMonth) && ((value2.AcsHolidayYear == value.AcsHolidayYear) || (value2.AcsHolidayYear == null))) {
                        present = true;
                        return false;
                    }
                });
                if (!present) {
                    var dateHolNat = moment(value.AcsHolidayDay + "-" + value.AcsHolidayMonth + "-" + value.AcsHolidayYear, "DD-MM-YYYY");
                    lHol += '<tr><td class="">' + value.AcsHolidayName + '</td><td>' + dateHolNat.locale(calendarLanguage).format('DD-MMMM-YYYY') + '</td><td><input id="hol_nat_selected_' + value.AcsHolidayID + '" class="formCheckbox" type="checkbox" /></td></tr>';
                    holNat_empty = false;
                }
            }); 

            if (holNat_empty) {
                $.alert("§§TBL/DIALOG_EMPTY_NATIONAL", { type: 'info', closeTime: 3000 });
                return;
            }

            var dialog = bootbox.dialog({
                title: '§§TBL/DIALOG_HOL_NATIONAL <span style="float:right;margin-right: 30px;">' + currentYear + '</span>',
                message: '<table id="tbl_hol_nat" border="0" class="" style="width:100%">' + lHol + '</table>',
                //size: 'large',
                buttons: {
                    //delete: {
                    //    label: '<i class="fa fa-trash-o" aria-hidden="true"></i>',
                    //    className: 'btn-danger float_left',
                    //    callback: function () {
                    //        _api("GetInt", "AcsHoliday", "AcsHolidayDel", idholiday, updateCalendar);
                    //        console.log('Custom delete clicked');
                    //    }
                    //},
                    cancel: {
                        className: 'btn-default',
                        callback: function () {
                            //$cal.fullCalendar('unselect');
                            //console.log('Custom cancel clicked');
                        }
                    },
                    ok: {
                        className: 'btn-primary',
                        callback: function () {
                            var allInputSelected = $('#tbl_hol_nat input:checked').not("#hol_nat_select_all");
                            $.each(allInputSelected, function (index, value) {
                                var idHolNat = $(value).attr('id').split("hol_nat_selected_")[1];
                                var selectedHolNat = _.findWhere(holidayNational, { AcsHolidayID: parseInt(idHolNat) });
                                _api("GetIntObj", "AcsHoliday", "AcsHolidayUpd", {
                                    AcsHolidayName: selectedHolNat.AcsHolidayName,
                                    AcsHolidayYear: selectedHolNat.AcsHolidayYear,
                                    AcsHolidayMonth: selectedHolNat.AcsHolidayMonth,
                                    AcsHolidayDay: selectedHolNat.AcsHolidayDay
                                }, updateCalendar);
                            });
                            //var nam = $('#form_event_name')[0].value;
                            //var recur = $("#form_event_recur")[0].checked;
                            ////var eventData = {
                            ////    title: nam,
                            ////    start: start,
                            ////    extendedProps: { recur: recur }
                            ////};

                            //_api("GetIntObj", "AcsHoliday", "AcsHolidayUpd", {
                            //    AcsHolidayID: idholiday,
                            //    AcsHolidayName: nam,
                            //    AcsHolidayYear: recur ? null : start.year(),
                            //    AcsHolidayMonth: start.month() + 1,
                            //    AcsHolidayDay: start.date()
                            //}, updateCalendar);

                            //console.log('Custom OK clicked');
                        }
                    }
                }
            });
        });
    }
    else
        $.alert(msgDataUpdateError);

}

$(document).on('change', "#hol_nat_select_all", function (e) {
    //seleziona/deseleziona tutte le festività nazionali
    $('[id^="hol_nat_selected_"]').prop("checked", $(this).prop("checked"));
});

function updateCalendar(result) {
    if (result > 0) {
        //$cal.fullCalendar('removeEvents', null);
        $cal.fullCalendar('destroy');
        getAcsHoliday();
    }
    else
        $.alert(msgDataUpdateError);
}

function cityByName(cityName) {
    var item = city.filter(function (x) { return x.CityName.toUpperCase() == cityName.toUpperCase(); })
    return item.length > 0 ? item[0].CityID : 0;
}

function msgForm(title, cityID, checkRecu) {

    var cityName = city.filter(function (x) { return x.CityID == cityID; })
    cityName = cityName.length > 0 ? cityName[0].CityName : "§§TBL/ALL_CITY";

    setTimeout(function () {
        var items = city.map(function (v) {
            return v.CityName;
        });

        $("#form_event_city").autocomplete({
            source: items
        });
    }, 100);

     return '<table border="0" class="" style="width:100%;height:12vh">' +
                '<tr><td class="">§§TBL/NAME</td><td><input id="form_event_name" class="formInput" style="width: 100%" type="text" value="' + title + '"/></td></tr>' +
                '<tr>' +
                    '<td class="">§§TBL/CITY</td>' +
                    '<td>' +
                        '<div class="ui-widget formInput">' +
                            '<input type="text" class="formInput" style="width: 100%" id="form_event_city" value="' + cityName + '">' +
                        '</div>' +
                    '</td>' +
                 '</tr>' +
                '<tr><td class="">§§TBL/RECUR</td><td><input id="form_event_recur" class="formCheckbox" type="checkbox" ' + checkRecu + ' /></td></tr>' +
            '</table>';
}

function getCity(result) {
    city = result;
}

$(document).ready(function () {
    getAcsHolidayNational();

    $(document).ajaxStop(function () {
        $(this).unbind("ajaxStop");
        getAcsHoliday();
        _api("getList", "City", "CityGet", "", getCity);
    });
});

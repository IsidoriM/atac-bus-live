var items;
var icons;
var buildVmEval;
var pageSize = 14;
var imgOk = false;
var searchTextNotifyTimeID = 0;
var searchTextNotifyTimeName = null;

//RDD search
var searchFilterDeafult = {
    "searchTextNotifyTimeID": 0,
    "searchTextNotifyTimeName": null
};
function searchFilterDeafultReset(elem, param) {
    eval(param + "=" + searchFilterDeafult[param]);
    $(elem).css("display", "none");
    pagingPageNumber = 0;
    getNextPage();
}


document.getElementById("paging-control").innerHTML = pagingControlStr;

function validateForm() {
    document.getElementById("paging-control");
}

function itemUpd(result) {
    ret = result;

    if (ret > 0) {
        $.alert(msgDataUpdated, { type: 'success' });
        setNewItemMode();
    }
    else
        $.alert(msgDataUpdateError);

    pagingPageNumber--;
    getNextPage();
}

function selectedID() {
    var item = pagingViewModel.selected();
    if (item == null) return null;
    return typeof item.NotifyTimeID == "function" ? item.NotifyTimeID() : item.NotifyTimeID;
}

function setDefaultFocus() {
    setTimeout(function () { $("#txtNotifyTimeName")[0].focus(); }, 100);
}

function setNewItemMode() {
    pagingViewModel.select(-1, null);

    $("#txtNotifyTimeName")[0].value = "";
    $("#dtNotifyTimeHourStart")[0].value = "";
    $("#dtNotifyTimeHourEnd")[0].value = "";
    $("#chkNotifyTimeWeekDay1")[0].checked = false;
    $("#chkNotifyTimeWeekDay2")[0].checked = false;
    $("#chkNotifyTimeWeekDay3")[0].checked = false;
    $("#chkNotifyTimeWeekDay4")[0].checked = false;
    $("#chkNotifyTimeWeekDay5")[0].checked = false;
    $("#chkNotifyTimeWeekDay6")[0].checked = false;
    $("#chkNotifyTimeWeekDay7")[0].checked = false;
    $("#chkNotifyTimeHoliday")[0].checked = false;

    $("#btnNew")[0].style.visibility = "hidden";
    $("#btnConfirm")[0].value = "§§BTN/CREATE";
    $("#btnDelete")[0].className = "formButtonDisabled";
    setDefaultFocus();
}

function onSelectionChanged() {
    if (selectedID() != null) {
        $("#btnNew")[0].style.visibility = "visible";
        $("#btnConfirm")[0].value = "§§BTN/SAVE";
        $("#btnDelete")[0].className = "formButton";
    }
}

function btnOnNew() {
    setNewItemMode();
}

function updateItem() {
    _api("GetIntObj", "NotifyTime", "NotifyTimeUpd", {
        NotifyTimeID: selectedID(),
        NotifyTimeName: $("#txtNotifyTimeName")[0].value,
        NotifyTimeHourStart: $("#dtNotifyTimeHourStart")[0].value,
        NotifyTimeHourEnd: $("#dtNotifyTimeHourEnd")[0].value,
        NotifyTimeWeekDay1: $("#chkNotifyTimeWeekDay1")[0].checked,
        NotifyTimeWeekDay2: $("#chkNotifyTimeWeekDay2")[0].checked,
        NotifyTimeWeekDay3: $("#chkNotifyTimeWeekDay3")[0].checked,
        NotifyTimeWeekDay4: $("#chkNotifyTimeWeekDay4")[0].checked,
        NotifyTimeWeekDay5: $("#chkNotifyTimeWeekDay5")[0].checked,
        NotifyTimeWeekDay6: $("#chkNotifyTimeWeekDay6")[0].checked,
        NotifyTimeWeekDay7: $("#chkNotifyTimeWeekDay7")[0].checked,
        NotifyTimeHoliday: $("#chkNotifyTimeHoliday")[0].checked
    }, itemUpd);
}

function btnOnConfirm() {
    var msg = "", item;
    var dtNotifyTimeHourStart = $("#dtNotifyTimeHourStart")[0].value;
    var dtNotifyTimeHourEnd = $("#dtNotifyTimeHourEnd")[0].value;

    if ($("#chkNotifyTimeWeekDay1")[0].checked || $("#chkNotifyTimeWeekDay2")[0].checked || $("#chkNotifyTimeWeekDay3")[0].checked ||
        $("#chkNotifyTimeWeekDay4")[0].checked || $("#chkNotifyTimeWeekDay5")[0].checked || $("#chkNotifyTimeWeekDay6")[0].checked ||
        $("#chkNotifyTimeWeekDay7")[0].checked || $("#chkNotifyTimeHoliday")[0].checked) {
        if (dtNotifyTimeHourStart == "") {
            msg = "§§MSG/DATE_START_ERROR";
            item = $("#dtNotifyTimeHourStart")[0];
        } else if (dtNotifyTimeHourEnd == "") {
            msg = "§§MSG/DATE_END_ERROR";
            item = $("#dtNotifyTimeHourEnd")[0];
        } else if (dtNotifyTimeHourStart != "" || dtNotifyTimeHourEnd != "") {
            var startOk = false;
            var endOk = false;
            var pattern = /^(?:2[0-3]|[01][0-9]):[0-5][0-9]$/;
            if (dtNotifyTimeHourEnd != "") {
                if (!pattern.test(dtNotifyTimeHourEnd)) {
                    msg = "§§MSG/DATE_END_ERROR";
                    item = $("#dtNotifyTimeHourEnd")[0];
                } else
                    startOk = true;
            }
            if (dtNotifyTimeHourStart != "") {
                if (!pattern.test(dtNotifyTimeHourStart)) {
                    msg = "§§MSG/DATE_START_ERROR";
                    item = $("#dtNotifyTimeHourStart")[0];
                } else
                    endOk = true;
            }
            if (startOk && endOk) {
                var resStart = dtNotifyTimeHourStart.split(":");
                var dStart = new Date(0, 0, 0, resStart[0], resStart[1], 0, 0);
                var resEnd = dtNotifyTimeHourEnd.split(":");
                var dEnd = new Date(0, 0, 0, resEnd[0], resEnd[1], 0, 0);
                if (dEnd.getTime() <= dStart.getTime()) {
                    msg = "§§MSG/DATE_START_END_ERROR";
                    item = $("#dtNotifyTimeHourEnd")[0];
                }
            }
        }
    } else {
        msg = "§§MSG/DAY_MANDATORY";
        item = $("#chkNotifyTimeWeekDay1")[0];
    }
    if (msg != "")
        bootbox.alert(msg, function (result) { setTimeout(function () { item.focus() }, 100); });
    else
        updateItem();
}

function btnOnDelete() {
    bootbox.confirm("§§MSG/DELETE_CONFIRM", function (result) {

        if (result)
            _api("GetInt", "NotifyTime", "NotifyTimeDel", selectedID(), itemUpd);
    });
}

function onSearchNotifyTimeID() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchTextNotifyTimeID == 0 ? "" : searchTextNotifyTimeID,
        callback: function (result) {
            result != null ? $("#searchTextNotifyTimeID_Reset").css("display", "inline") : $("#searchTextNotifyTimeID_Reset").css("display", "none");
            searchTextNotifyTimeID = result != null ? result : 0;
            pagingPageNumber = 0;
            getNextPage();
        }
    });
}

function onSearchNotifyTimeName() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchTextNotifyTimeName,
        callback: function (result) {
            result != null ? $("#searchTextNotifyTimeName_Reset").css("display", "inline") : $("#searchTextNotifyTimeName_Reset").css("display", "none");
            searchTextNotifyTimeName = result;
            pagingPageNumber = 0;
            getNextPage();
        }
    });
}

function getItem(result) {

    if (result.length == 0) {
        $.alert(msgItemNotFound, { type: 'info' });
        $("#numRecTotale").text("0/0");
    }
    else {
        $("#tblData")[0].style.visibility = "visible";
        $("#tdPaging")[0].style.visibility = "visible";
        $("#divEmpty")[0].style.visibility = "collapse";
        $("#divTotale")[0].style.visibility = "visible";

        $("#numRecTotale").text(result.length + "/" + result[0].TotalCount);
    }

    items = result;

    if (typeof result[0] == "undefined")
        updatePaging(0, 0, items, onSelectionChanged, buildVmEval);
    else {
        if (pagingPageNumber > result[0].TotalPages)
            pagingPageNumber--;

        updatePaging(result[0].TotalCount, result[0].TotalPages, items, onSelectionChanged, buildVmEval);
    }
}

function getNextPage() {
    pagingPageNumber++;
    _api("GetList", "NotifyTime", "NotifyTimeGet", searchTextNotifyTimeID + "/" + searchTextNotifyTimeName + "///" + pagingPageNumber + "/" + pagingPageSize, getItem);
}

function getPrevPage() {
    pagingPageNumber--;
    _api("GetList", "NotifyTime", "NotifyTimeGet", searchTextNotifyTimeID + "/" + searchTextNotifyTimeName + "///" + pagingPageNumber + "/" + pagingPageSize, getItem);
}

$(document).ready(function () {

    $('#dtNotifyTimeHourStart').clockpicker({
        placement: 'bottom',
        align: 'right',
        autoclose: true,
        'default': '00:00'
    });
    $('#dtNotifyTimeHourEnd').clockpicker({
        placement: 'bottom',
        align: 'right',
        autoclose: true,
        'default': '23:59'
    });

    $(document).ajaxStop(function () {
        $(this).unbind("ajaxStop");


        pagingPageSize = pageSize;
        getNextPage();
        setDefaultFocus();
    });
});
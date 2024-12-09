var items;
var icons;
var buildVmEval;
var pageSize = 14;
var imgOk = false;
var searchTextAcsTimeID = 0;
var searchTextAcsTimeName = null;

//RDD search
var searchFilterDeafult = {
    "searchTextAcsTimeID": 0,
    "searchTextAcsTimeName": null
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
    return typeof item.AcsTimeID == "function" ? item.AcsTimeID() : item.AcsTimeID;
}

function setDefaultFocus() {
    setTimeout(function () { $("#txtAcsTimeName")[0].focus(); }, 100);
}

function setNewItemMode() {
    pagingViewModel.select(-1, null);

    $("#txtAcsTimeName")[0].value = "";
    $("#dtAcsTimeHourStart")[0].value = "";
    $("#dtAcsTimeHourEnd")[0].value = "";
    $("#chkAcsTimeWeekDay1")[0].checked = false;
    $("#chkAcsTimeWeekDay2")[0].checked = false;
    $("#chkAcsTimeWeekDay3")[0].checked = false;
    $("#chkAcsTimeWeekDay4")[0].checked = false;
    $("#chkAcsTimeWeekDay5")[0].checked = false;
    $("#chkAcsTimeWeekDay6")[0].checked = false;
    $("#chkAcsTimeWeekDay7")[0].checked = false;
    $("#chkAcsTimeHoliday")[0].checked = false;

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
    _api("GetIntObj", "AcsTime", "AcsTimeUpd", {
        AcsTimeID: selectedID(),
        AcsTimeName: $("#txtAcsTimeName")[0].value,
        AcsTimeHourStart: $("#dtAcsTimeHourStart")[0].value,
        AcsTimeHourEnd: $("#dtAcsTimeHourEnd")[0].value,
        AcsTimeWeekDay1: $("#chkAcsTimeWeekDay1")[0].checked,
        AcsTimeWeekDay2: $("#chkAcsTimeWeekDay2")[0].checked,
        AcsTimeWeekDay3: $("#chkAcsTimeWeekDay3")[0].checked,
        AcsTimeWeekDay4: $("#chkAcsTimeWeekDay4")[0].checked,
        AcsTimeWeekDay5: $("#chkAcsTimeWeekDay5")[0].checked,
        AcsTimeWeekDay6: $("#chkAcsTimeWeekDay6")[0].checked,
        AcsTimeWeekDay7: $("#chkAcsTimeWeekDay7")[0].checked,
        AcsTimeHoliday: $("#chkAcsTimeHoliday")[0].checked
    }, itemUpd);
}

function btnOnConfirm() {
    var msg = "", item;
    var dtAcsTimeHourStart = $("#dtAcsTimeHourStart")[0].value;
    var dtAcsTimeHourEnd = $("#dtAcsTimeHourEnd")[0].value;

    if ($("#chkAcsTimeWeekDay1")[0].checked || $("#chkAcsTimeWeekDay2")[0].checked || $("#chkAcsTimeWeekDay3")[0].checked ||
        $("#chkAcsTimeWeekDay4")[0].checked || $("#chkAcsTimeWeekDay5")[0].checked || $("#chkAcsTimeWeekDay6")[0].checked ||
        $("#chkAcsTimeWeekDay7")[0].checked || $("#chkAcsTimeHoliday")[0].checked) {
        if (dtAcsTimeHourStart == "") {
            msg = "§§MSG/DATE_START_ERROR";
            item = $("#dtAcsTimeHourStart")[0];
        } else if (dtAcsTimeHourEnd == "") {
            msg = "§§MSG/DATE_END_ERROR";
            item = $("#dtAcsTimeHourEnd")[0];
        } else if (dtAcsTimeHourStart != "" || dtAcsTimeHourEnd != "") {
            var startOk = false;
            var endOk = false;
            var pattern = /^(?:2[0-3]|[01][0-9]):[0-5][0-9]$/;
            if (dtAcsTimeHourEnd != "") {
                if (!pattern.test(dtAcsTimeHourEnd)) {
                    msg = "§§MSG/DATE_END_ERROR";
                    item = $("#dtAcsTimeHourEnd")[0];
                } else
                    startOk = true;
            }
            if (dtAcsTimeHourStart != "") {
                if (!pattern.test(dtAcsTimeHourStart)) {
                    msg = "§§MSG/DATE_START_ERROR";
                    item = $("#dtAcsTimeHourStart")[0];
                } else
                    endOk = true;
            }
            if (startOk && endOk) {
                var resStart = dtAcsTimeHourStart.split(":");
                var dStart = new Date(0, 0, 0, resStart[0], resStart[1], 0, 0);
                var resEnd = dtAcsTimeHourEnd.split(":");
                var dEnd = new Date(0, 0, 0, resEnd[0], resEnd[1], 0, 0);
                if (dEnd.getTime() <= dStart.getTime()) {
                    msg = "§§MSG/DATE_START_END_ERROR";
                    item = $("#dtAcsTimeHourEnd")[0];
                }
            }
        }
    } else {
        msg = "§§MSG/DAY_MANDATORY";
        item = $("#chkAcsTimeWeekDay1")[0];
    }
    if (msg != "")
        bootbox.alert(msg, function (result) { setTimeout(function () { item.focus() }, 100); });
    else
        updateItem();
}

function btnOnDelete() {
    bootbox.confirm("§§MSG/DELETE_CONFIRM", function (result) {

        if (result)
            _api("GetInt", "AcsTime", "AcsTimeDel", selectedID(), itemUpd);
    });
}

function onSearchAcsTimeID() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchTextAcsTimeID == 0 ? "" : searchTextAcsTimeID,
        callback: function (result) {
            result != null ? $("#searchTextAcsTimeID_Reset").css("display", "inline") : $("#searchTextAcsTimeID_Reset").css("display", "none");
            searchTextAcsTimeID = result != null ? result : 0;
            pagingPageNumber = 0;
            getNextPage();
        }
    });
}

function onSearchAcsTimeName() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchTextAcsTimeName,
        callback: function (result) {
            result != null ? $("#searchTextAcsTimeName_Reset").css("display", "inline") : $("#searchTextAcsTimeName_Reset").css("display", "none");
            searchTextAcsTimeName = result;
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
    _api("GetList", "AcsTime", "AcsTimeGet", searchTextAcsTimeID + "/" + searchTextAcsTimeName + "///" + pagingPageNumber + "/" + pagingPageSize, getItem);
}

function getPrevPage() {
    pagingPageNumber--;
    _api("GetList", "AcsTime", "AcsTimeGet", searchTextAcsTimeID + "/" + searchTextAcsTimeName + "///" + pagingPageNumber + "/" + pagingPageSize, getItem);
}

$(document).ready(function () {

    $('#dtAcsTimeHourStart').clockpicker({
        placement: 'bottom',
        align: 'right',
        autoclose: true,
        'default': '00:00'
    });
    $('#dtAcsTimeHourEnd').clockpicker({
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
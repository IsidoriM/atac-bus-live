var items;
var icons;
var buildVmEval;
var pageSize = 10;
var imgOk = false;
var searchTextAcsGateGroupID = 0;
var searchTextAcsGateGroupName = null;
var searchTextAcsGateGroupLocationName = null;
var AcsGateGroupLocation = "";
var deviceToUpdate = 0;
var deviceUpdated = 0;
var acsTimeToUpdate = 0;
var acsTimeUpdated = 0;

//RDD search
var searchFilterDeafult = {
    "searchTextAcsGateGroupID": 0,
    "searchTextAcsGateGroupName": null,
    "searchTextAcsGateGroupLocationName": null
};
function searchFilterDeafultReset(elem, param) {
    eval(param + "=" + searchFilterDeafult[param]);
    $(elem).css("display", "none");
    pagingPageNumber = 0;
    getNextPage();
}

function getParamsKeys() {
    var param = {};
    param["TBL/ID"] = "_INT_" + searchTextAcsGateGroupID;
    param["TBL/NAME"] = searchTextAcsGateGroupName;
    param["TBL/LOCATION"] = searchTextAcsGateGroupLocationName;
    return param;
}

function pdfExport() {

    if ($.cookie("defaultLocationID")) {
        bootbox.alert("La funzionalità è attivabile solo da pc desktop");
        return;
    }
    var param = getParamsKeys();

    window.open('AccessControlZone.aspx?par=' + JSON.stringify(param) + '&format=pdf', '_blank');
}

function csvExport() {

    if ($.cookie("defaultLocationID")) {
        bootbox.alert("La funzionalità è attivabile solo da pc desktop");
        return;
    }

    var param = getParamsKeys();

    window.open('AccessControlZone.aspx?par=' + JSON.stringify(param) + '&format=csv', '_blank');
}

function xlsExport() {

    if ($.cookie("defaultLocationID")) {
        bootbox.alert("La funzionalità è attivabile solo da pc desktop");
        return;
    }

    var param = getParamsKeys();

    window.open('AccessControlZone.aspx?par=' + JSON.stringify(param) + '&format=xls', '_blank');
}
document.getElementById("paging-control").innerHTML = pagingControlStr;

function validateForm() {
    document.getElementById("paging-control");
}

function selectedID() {
    var item = pagingViewModel.selected();
    if (item == null) return null;
    return typeof item.AcsGateGroupID == "function" ? item.AcsGateGroupID() : item.AcsGateGroupID;
}

function setDefaultFocus() {
    setTimeout(function () { $("#txtAcsGateGroupName")[0].focus() }, 100);
}

function setNewItemMode() {
    pagingViewModel.select(-1, null);

    $("#txtAcsGateGroupName")[0].value = "";
    $("#ddlAcsGateGroupLocation")[0].selectedIndex = 0;
    $("#td_ddlDevice").html("");
    dataGetAcsTime();

    $("#btnNew")[0].style.visibility = "hidden";
    $("#btnConfirm")[0].value = "§§BTN/CREATE";
    $("#btnDelete")[0].className = "formButtonDisabled orizontal_button";
    setDefaultFocus();
}
function btnOnNew() {
    setNewItemMode();
}

function updateItem() {
    _api("GetIntObj", "AcsGateGroup", "AcsGateGroupUpd", {
        AcsGateGroupID: selectedID(),
        AcsGateGroupName: $("#txtAcsGateGroupName")[0].value,
        AcsGateGroupLocationID: $("#ddlAcsGateGroupLocation").val()
    }, itemUpd);
}
function updateItemDevice(gateGroupID) {
    var deviceSelect = $('#ddlDevice_chosen .search-choice-close');
    deviceToUpdate = deviceSelect.length;
    $.each(deviceSelect, function (index, value) {
        var temp = $(value).data("option-array-index")+1;
        var deviceID = $('#ddlDevice option:nth-child(' + temp + ')').val();

        _api("GetIntObj", "AcsGateGroupDevice", "AcsGateGroupDeviceUpd", {
            DeviceID: deviceID,
            AcsGateGroupID: gateGroupID
        }, itemUpdDevice);
    });
}
function updateItemAcsTime(gateGroupID) {
    var acsTimeSelect = $('#ddlAcsTime_chosen .search-choice-close');
    acsTimeToUpdate = acsTimeSelect.length;
    $.each(acsTimeSelect, function (index, value) {
        var temp = $(value).data("option-array-index")+1;
        var acsTimeID = $('#ddlAcsTime option:nth-child(' + temp + ')').val();

        _api("GetIntObj", "AcsGroupFreeAccess", "AcsGroupFreeAccessUpd", {
            AcsTimeID: acsTimeID,
            AcsGateGroupID: gateGroupID
        }, itemUpdAcsTime);
    });
}

function itemDel(result) {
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

function itemUpd(result) {
    ret = result;

    if (ret > 0) {
        deviceToUpdate = 0;
        deviceUpdated = 0;
        acsTimeToUpdate = 0;
        acsTimeUpdated = 0;
        updateItemDevice(ret);
        updateItemAcsTime(ret);
    }
    else
        $.alert(msgDataUpdateError);


    $(document).ajaxStop(function () {
        $(this).unbind("ajaxStop");
        
        if ((deviceUpdated == deviceToUpdate) && (acsTimeUpdated == acsTimeToUpdate)) {
            $.alert(msgDataUpdated, { type: 'success' });
            setNewItemMode();
        }
        else
            $.alert(msgDataUpdateError);/* + "DEBUG" + deviceUpdated+deviceToUpdate+acsTimeUpdated+acsTimeToUpdate);*/

        setNewItemMode();
        pagingPageNumber--;
        getNextPage();
    });
}
function itemUpdDevice(result) {
    ret = result;

    if (ret > 0) {
        deviceUpdated++;
    }
}
function itemUpdAcsTime(result) {
    ret = result;

    if (ret > 0) {
        acsTimeUpdated++;
    }
}

function onSelectionChanged() {
    if (selectedID() != null) {
        $("#btnNew")[0].style.visibility = "visible";
        $("#btnConfirm")[0].value = "§§BTN/SAVE";
        $("#btnDelete")[0].className = "formButton orizontal_button";

        dataGetDevice($('#ddlAcsGateGroupLocation'));
        dataGetAcsTime();
        $(document).ajaxStop(function () {
            $(this).unbind("ajaxStop");
            _api("getList", "AcsGateGroupDevice", "AcsGateGroupDeviceGet", "0/0/" + selectedID() + "/0/0", getDataGetAcsGateGroupDevice);
            _api("getList", "AcsGroupFreeAccess", "AcsGroupFreeAccessGet", "0/" + selectedID() + "/0/0/0", getDataGetAcsGroupFreeAccess);
        });
    }
}


function btnOnConfirm() {
    var msg = "", item;

    if ($("#ddlAcsGateGroupLocation")[0].value == "") {
        msg = "§§MSG/SELECT_ACSGATEGROUPLOCATION";
        item = $("#ddlAcsGateGroupLocation")[0];
    } else if ($('#ddlDevice_chosen .search-choice-close').length == 0) {
        msg = "§§MSG/SELECT_DEVICE";
        item = $("#ddlDevice_chosen")[0];
    }
    //else if ($('#ddlAcsTime_chosen .search-choice-close').length == 0) {
    //    msg = "§§MSG/SELECT_TIMESLOT";
    //    item = $("#ddlAcsTime_chosen")[0];
    //}

    if (msg != "")
        bootbox.alert(msg, function (result) { setTimeout(function () { item.focus(); }, 100); });
    else
        updateItem();
}

function btnOnDelete() {
    bootbox.confirm(msgItemDeleteConfirm, function (result) {

        if (result)
            _api("GetInt", "AcsGateGroup", "AcsGateGroupDel", selectedID(), itemDel);
    });
}

function onSearchAcsGateGroupID() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchTextAcsGateGroupID == 0 ? "" : searchTextAcsGateGroupID,
        callback: function (result) {
            result != null ? $("#searchTextAcsGateGroupID_Reset").css("display", "inline") : $("#searchTextAcsGateGroupID_Reset").css("display", "none");
            searchTextAcsGateGroupID = result != null ? result : 0;
            pagingPageNumber = 0;
            getNextPage();
        }
    });
}

function onSearchAcsGateGroupName() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchTextAcsGateGroupName,
        callback: function (result) {
            result != null ? $("#searchTextAcsGateGroupName_Reset").css("display", "inline") : $("#searchTextAcsGateGroupName_Reset").css("display", "none");
            searchTextAcsGateGroupName = result;
            pagingPageNumber = 0;
            getNextPage();
        }
    });
}

function onSearchAcsGateGroupLocationName() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchTextAcsGateGroupLocationName,
        callback: function (result) {
            result != null ? $("#searchTextAcsGateGroupLocationName_Reset").css("display", "inline") : $("#searchTextAcsGateGroupLocationName_Reset").css("display", "none");
            searchTextAcsGateGroupLocationName = result;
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
        $("[name='layout_paging']").addClass("orizontal");
    }
}

function getNextPage() {
    pagingPageNumber++;
    _api("GetList", "AcsGateGroup", "AcsGateGroupGet", searchTextAcsGateGroupID + "/" + searchTextAcsGateGroupName + "/0/" + searchTextAcsGateGroupLocationName + "/" + pagingPageNumber + "/" + pagingPageSize, getItem);
}

function getPrevPage() {
    pagingPageNumber--;
    _api("GetList", "AcsGateGroup", "AcsGateGroupGet", searchTextAcsGateGroupID + "/" + searchTextAcsGateGroupName + "/0/" + searchTextAcsGateGroupLocationName + "/" + pagingPageNumber + "/" + pagingPageSize, getItem);
}

function getDataGetAcsGateGroupDevice(result) {
    if (result.length != 0) {
        var listDevice = $('#ddlDevice option');
        $.each(result, function (index, value) {
            $.each(listDevice, function (index2, value2) {
                if ($(value2).val() == value.DeviceID)
                    $(value2).prop({ defaultSelected: true });
            });
        });
        $('#ddlDevice').trigger("chosen:updated");
    }
}

function getDataGetAcsGroupFreeAccess(result) {
    if (result.length != 0) {
        var listAcsTime = $('#ddlAcsTime option');
        $.each(result, function (index, value) {
            $.each(listAcsTime, function (index2, value2) {
                if ($(value2).val() == value.AcsTimeID)
                    $(value2).prop({ defaultSelected: true });
            });
        });
        $('#ddlAcsTime ').trigger("chosen:updated");
    }
}

function dataGetDevice(sel) {
    $("#td_ddlDevice").html("");
    var selectLocationID = $(sel).val();
    if (selectLocationID != "") {
        _api("GetList", "Device", "DeviceGet", "0/0/0/" + selectLocationID + "/0/1018/0/NULL/NULL/NULL/0/0", getDataGetDevice);
        $("#btnMap").css("color", "lightgray");
    }
    else {
        $("#btnMap").css("color", "");
    }
}

function btnMapOnclick() {
    var selectLocationID = $("#ddlAcsGateGroupLocation").val();

    if (!selectLocationID)
        return;

    window.open('viewLocation.aspx?selGate=1&id=' + selectLocationID, 'name');
    
}

function getDataGetDevice(result) {
    $("#td_ddlDevice").append('<select class="chosen drop_up" multiple="true" style="display:none" id="ddlDevice" data-placeholder="§§MSG/SELECT_DEVICE"></select>');
    if (result.length == 0)
        $("#ddlDevice").append('<option value="">§§MSG/NOT_DEVICE</option>');
    else {
        $.each(result, function (index, value) {
            $("#ddlDevice").append('<option value="' + value.DeviceID + '">' + value.DeviceName + '</option>');
        });
        $("#ddlDevice").chosen(
            {
                width: "100%",
                inherit_select_classes: true
            }
        );
    }
}

function getDataGetLocation(result) {
    AcsGateGroupLocation = result;
}

function dataGetLocation() {
    _api("getList", "Location", "LocationGet", "0/0/0/0/0/0/NULL", getDataGetLocation);
}

function getDataGetAcsTime(result) {
    $("#td_ddlAcsTime").html('');
    $("#td_ddlAcsTime").append('<select class="chosen drop_up" multiple="true" style="display:none;" id="ddlAcsTime" data-placeholder="§§MSG/SELECT_TIMESLOT"></select>');
    if (result.length == 0)
        $("#ddlAcsTime").append('<option value="">§§MSG/NOT_TIMESLOT</option>');
    else {
        $.each(result, function (index, value) {
            $("#ddlAcsTime").append('<option value="' + value.AcsTimeID + '">' + value.AcsTimeName + '</option>');
        });
        $("#ddlAcsTime").chosen(
            {
                width: "100%",
                inherit_select_classes: true
            }
        );
    }
}

function dataGetAcsTime() {
    _api("getList", "AcsTime", "AcsTimeGet", "0/NULL/NULL/NULL/0/0", getDataGetAcsTime);
}

$(document).ready(function () {
    dataGetLocation();
    dataGetAcsTime();

    $(document).ajaxStop(function () {
        $(this).unbind("ajaxStop");

        buildVmEval = "self.AcsGateGroupLocation = ko.observableArray(" + JSON.stringify(AcsGateGroupLocation) + ");";

        pagingPageSize = pageSize;
        getNextPage();
        setDefaultFocus();
    });
});
var items;
var icons;
var buildVmEval;
var pageSize = 10;
var imgOk = false;
var searchTextAcsAreaID = 0;
var searchTextAcsAreaName = null;
var searchTextAcsAreaLocationName = 0;
var searchBoolAcsAreaIsOutside = null;
var AcsAreaLocation = "";


//RDD search
var searchFilterDeafult = {
    "searchTextAcsAreaID": 0,
    "searchTextAcsAreaName": null,
    "searchTextAcsAreaLocationName": 0,
    "searchBoolAcsAreaIsOutside": null
};
function searchFilterDeafultReset(elem, param) {
    eval(param + "=" + searchFilterDeafult[param]);
    $(elem).css("display", "none");
    pagingPageNumber = 0;
    getNextPage();
}

function getParamsKeys() {
    var param = {};
    param["TBL/ID"] = "_INT_" + searchTextAcsAreaID;
    param["TBL/NAME"] = searchTextAcsAreaName;
    param["TBL/LOCATION"] = searchTextAcsAreaLocationName;
    param["TBL/OUTSIDE"] = searchBoolAcsAreaIsOutside;
    return param;
}

function pdfExport() {

    if ($.cookie("defaultLocationID")) {
        bootbox.alert("La funzionalità è attivabile solo da pc desktop");
        return;
    }
    var param = getParamsKeys();

    window.open('AccessControlArea.aspx?par=' + JSON.stringify(param) + '&format=pdf', '_blank');
}

function csvExport() {

    if ($.cookie("defaultLocationID")) {
        bootbox.alert("La funzionalità è attivabile solo da pc desktop");
        return;
    }

    var param = getParamsKeys();

    window.open('AccessControlArea.aspx?par=' + JSON.stringify(param) + '&format=csv', '_blank');
}

function xlsExport() {

    if ($.cookie("defaultLocationID")) {
        bootbox.alert("La funzionalità è attivabile solo da pc desktop");
        return;
    }

    var param = getParamsKeys();

    window.open('AccessControlArea.aspx?par=' + JSON.stringify(param) + '&format=xls', '_blank');
}
document.getElementById("paging-control").innerHTML = pagingControlStr;

function validateForm() {
    document.getElementById("paging-control");
}

function selectedID() {
    var item = pagingViewModel.selected();
    if (item == null) return null;
    return typeof item.AcsAreaID == "function" ? item.AcsAreaID() : item.AcsAreaID;
}

function setDefaultFocus() {
    setTimeout(function () { $("#txtAcsAreaName")[0].focus() }, 100);
}

function setNewItemMode() {
    pagingViewModel.select(-1, null);

    $("#txtAcsAreaName")[0].value = "";
    $("#txtAcsAreaDescription")[0].value = "";
    $("#ddlAcsAreaLocation")[0].selectedIndex = 0;


    $("#btnNew")[0].style.visibility = "hidden";
    $("#btnConfirm")[0].value = "§§BTN/CREATE";
    $("#btnDelete")[0].className = "formButtonDisabled orizontal_button";
    setDefaultFocus();
}
function btnOnNew() {
    setNewItemMode();
}

function updateItem() {
    _api("GetIntObj", "AcsArea", "AcsAreaUpd", {
        AcsAreaID: selectedID(),
        AcsAreaName: $("#txtAcsAreaName")[0].value,
        AcsAreaDrescription: $("#txtAcsAreaDescription")[0].value,
        AcsLocationID: $("#ddlAcsAreaLocation").val(),
        AcsAreaIsOutside: $("#chkIsOutside").prop("checked") ? 1 : 0
    }, itemUpd);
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
        setNewItemMode();
        pagingPageNumber--;
        getNextPage();
    }
    else
        $.alert(msgDataUpdateError);





}


function onSelectionChanged() {
    if (selectedID() != null) {
        $("#btnNew")[0].style.visibility = "visible";
        $("#btnConfirm")[0].value = "§§BTN/SAVE";
        $("#btnDelete")[0].className = "formButton orizontal_button";
        $("#chkIsOutside").prop("checked", selected().AcsAreaIsOutside);

    }
}


function btnOnConfirm() {
    var msg = "", item;

    if ($("#ddlAcsAreaLocation")[0].value == "") {
        msg = "§§MSG/SELECT_ACSAREALOCATION";
        item = $("#ddlAcsAreaLocation")[0];
    }

    if (msg != "")
        bootbox.alert(msg, function (result) { setTimeout(function () { item.focus(); }, 100); });
    else
        updateItem();
}

function btnOnDelete() {
    bootbox.confirm(msgItemDeleteConfirm, function (result) {

        if (result)
            _api("GetInt", "AcsArea", "AcsAreaDel", selectedID(), itemDel);
    });
}

function onSearchAcsAreaID() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchTextAcsAreaID == 0 ? "" : searchTextAcsAreaID,
        callback: function (result) {
            result != null ? $("#searchTextAcsAreaID_Reset").css("display", "inline") : $("#searchTextAcsAreaID_Reset").css("display", "none");
            searchTextAcsAreaID = result != null ? result : 0;
            pagingPageNumber = 0;
            getNextPage();
        }
    });
}

function onSearchAcsAreaName() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchTextAcsAreaName,
        callback: function (result) {
            result != null ? $("#searchTextAcsAreaName_Reset").css("display", "inline") : $("#searchTextAcsAreaName_Reset").css("display", "none");
            searchTextAcsAreaName = result;
            pagingPageNumber = 0;
            getNextPage();
        }
    });
}

//function onSearchAcsAreaLocationName() {
//    bootbox.prompt({
//        title: msgItemFind,
//        value: searchTextAcsAreaLocationName,
//        callback: function (result) {
//            result != null ? $("#searchTextAcsAreaLocationName_Reset").css("display", "inline") : $("#searchTextAcsAreaLocationName_Reset").css("display", "none");
//            searchTextAcsAreaLocationName = result;
//            pagingPageNumber = 0;
//            getNextPage();
//        }
//    });
//}

function onSearchAcsAreaLocationName() {
    let inputOptionsArray = [];
    for (var i = 0; i < AcsAreaLocation.length; i++) {
        inputOptionsArray.push({ text: AcsAreaLocation[i].LocationName, value: AcsAreaLocation[i].LocationID })
    }
    bootbox.prompt({
        title: msgItemFind,
        inputType: 'select',
        inputOptions: inputOptionsArray,
        callback: function (result) {
            if (result != null) {
                searchTextAcsAreaLocationName = result;
                $("#searchTextAcsAreaLocationName_Reset").css("display", "inline")
            }
            else {
                searchTextAcsAreaLocationName = 0;
                $("#searchTextAcsAreaLocationName_Reset").css("display", "none");
            }

            pagingPageNumber = 0;
            getNextPage();
        }
    });
}

function onSearchAcsAreaIsOutside() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchBoolAcsAreaIsOutside,
        inputType: 'select',
        inputOptions: [{
            text: 'SI',
            value: 'true'
        },
        {
            text: 'No',
            value: 'false'
        }],
        callback: function (result) {
            result != null ? $("#searchBoolAcsAreaIsOutside_Reset").css("display", "inline") : $("#searchBoolAcsAreaIsOutside_Reset").css("display", "none");
            searchBoolAcsAreaIsOutside = result;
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
    items.forEach(element => {
        element.AcsAreaLocationName = AcsAreaLocation.find(x => x.LocationID == element.AcsLocationID).LocationName;
    });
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
    _api("GetList", "AcsArea", "AcsAreaGet", searchTextAcsAreaID + "/" + searchTextAcsAreaName + "/" + searchTextAcsAreaLocationName + "/" + searchBoolAcsAreaIsOutside + "/" + pagingPageNumber + "/" + pagingPageSize, getItem);
}

function getPrevPage() {
    pagingPageNumber--;
    _api("GetList", "AcsArea", "AcsAreaGet", searchTextAcsAreaID + "/" + searchTextAcsAreaName + "/" + searchTextAcsAreaLocationName + "/" + searchBoolAcsAreaIsOutside + "/" + pagingPageNumber + "/" + pagingPageSize, getItem);
}







function getDataGetLocation(result) {
    AcsAreaLocation = result;
}

function dataGetLocation() {
    _api("getList", "Location", "LocationGet", "0/0/0/0/0/0/NULL", getDataGetLocation);
}




$(document).ready(function () {
    dataGetLocation();


    $(document).ajaxStop(function () {
        $(this).unbind("ajaxStop");

        buildVmEval = "self.AcsLocation = ko.observableArray(" + JSON.stringify(AcsAreaLocation) + ");";

        pagingPageSize = pageSize;
        getNextPage();
        setDefaultFocus();
    });
});
var items;
var icons;
var buildVmEval;
var pageSize = 14;
var imgOk = false;
var searchTextAcsRoleID = 0;
var searchTextAcsRoleName = null
var searchTextAcsRoleDescription = null;


//RDD search
var searchFilterDeafult = {
    "searchTextAcsRoleID": 0,
    "searchTextAcsRoleName": null,
    "searchTextAcsRoleDescription": null,
};
function searchFilterDeafultReset(elem, param) {
    eval(param + "=" + searchFilterDeafult[param]);
    $(elem).css("display", "none");
    pagingPageNumber = 0;
    getNextPage();
}


function getParamsKeys() {
    var param = {};
    param["TBL/ID"] = "_INT_" + searchTextAcsRoleID;
    param["TBL/NAME"] = searchTextAcsRoleName;
    param["TBL/DESC"] = searchTextAcsRoleDescription;
    return param;
}

function pdfExport() {

    if ($.cookie("defaultLocationID")) {
        bootbox.alert("La funzionalità è attivabile solo da pc desktop");
        return;
    }
    var param = getParamsKeys();

    window.open('AccessControlRole.aspx?par=' + JSON.stringify(param) + '&format=pdf', '_blank');
}

function csvExport() {

    if ($.cookie("defaultLocationID")) {
        bootbox.alert("La funzionalità è attivabile solo da pc desktop");
        return;
    }

    var param = getParamsKeys();

    window.open('AccessControlRole.aspx?par=' + JSON.stringify(param) + '&format=csv', '_blank');
}

function xlsExport() {

    if ($.cookie("defaultLocationID")) {
        bootbox.alert("La funzionalità è attivabile solo da pc desktop");
        return;
    }

    var param = getParamsKeys();

    window.open('AccessControlRole.aspx?par=' + JSON.stringify(param) + '&format=xls', '_blank');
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
    } else {
        if (ret == -2) {
            $.alert("§§MSG/DELETE_CONNECT");
        }
        else
            $.alert(msgDataUpdateError);
    }

    pagingPageNumber--;
    getNextPage();
}

function selectedID() {
    var item = pagingViewModel.selected();
    if (item == null) return null;
    return typeof item.AcsRoleID == "function" ? item.AcsRoleID() : item.AcsRoleID;
}

function setDefaultFocus() {
    setTimeout(function () { $("#txtAcsRoleName")[0].focus() }, 100);
}

function setNewItemMode() {
    pagingViewModel.select(-1, null);

    $("#txtAcsRoleName")[0].value = "";
    $("#txtAcsRoleDescription")[0].value = "";
    $("#btnNew")[0].style.visibility = "hidden";
    $("#btnConfirm")[0].value = "§§BTN/CREATE";
    $("#btnDelete")[0].className = "formButtonDisabled orizontal_button";
    setDefaultFocus();
}

function onSelectionChanged() {
    if (selectedID() != null) {
        $("#btnNew")[0].style.visibility = "visible";
        $("#btnConfirm")[0].value = "§§BTN/SAVE";
        $("#btnDelete")[0].className = "formButton orizontal_button";


    }
}


function btnOnNew() {
    setNewItemMode();
}

function updateItem() {
    _api("GetIntObj", "AcsRole", "AcsRoleUpd", {
        AcsRoleID: selectedID(),
        AcsRoleName: $("#txtAcsRoleName")[0].value,
        AcsRoleDescription: $("#txtAcsRoleDescription")[0].value
    }, itemUpd);
}

function btnOnDelete() {
    bootbox.confirm(msgItemDeleteConfirm, function (result) {
        if (result)
            _api("GetInt", "AcsRole", "AcsRoleDel", selectedID(), itemUpd);
    });
}

function onSearchAcsRoleID() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchTextAcsRoleID == 0 ? "" : searchTextAcsRoleID,
        callback: function (result) {
            result != null ? $("#searchTextAcsRoleID_Reset").css("display", "inline") : $("#searchTextAcsRoleID_Reset").css("display", "none");
            searchTextAcsRoleID = result;
            pagingPageNumber = 0;
            getNextPage();
        }
    });
}

function onSearchAcsRoleName() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchTextAcsRoleName,
        callback: function (result) {
            result != null ? $("#searchTextAcsRoleName_Reset").css("display", "inline") : $("#searchTextAcsRoleName_Reset").css("display", "none");
            searchTextAcsRoleName = result;
            pagingPageNumber = 0;
            getNextPage();
        }
    });
}

function onSearchAcsRoleDescription() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchTextAcsRoleDescription,
        callback: function (result) {
            result != null ? $("#searchTextAcsRoleDescription_Reset").css("display", "inline") : $("#searchTextAcsRoleDescription_Reset").css("display", "none");
            searchTextAcsRoleDescription = result;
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


function btnOnConfirm() {

    updateItem();
}

function getNextPage() {
    pagingPageNumber++;
    _api("GetList", "AcsRole", "AcsRoleGet", + searchTextAcsRoleID + "/" + searchTextAcsRoleName + "/" + searchTextAcsRoleDescription + "/" + pagingPageNumber + "/" + pagingPageSize, getItem);
}

function getPrevPage() {
    pagingPageNumber--;
    _api("GetList", "AcsRole", "AcsRoleGet", + searchTextAcsRoleID + "/" + searchTextAcsRoleName + "/" + searchTextAcsRoleDescription + "/" + pagingPageNumber + "/" + pagingPageSize, getItem);
}


function getAcsBadgeType(result) {
    AcsBadgeType = result;

}


$(document).ready(function () {
    $(document).ready(function () {

        buildVmEval = "";

        $(document).ajaxStop(function () {
            $(this).unbind("ajaxStop");


            pagingPageSize = pageSize;
            getNextPage();
            setDefaultFocus();
        });


    });
});
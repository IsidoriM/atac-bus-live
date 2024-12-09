var items;
var icons;
var buildVmEval;
var pageSize = 15;
var imgOk = false;
var searchTextAcsUserLastName = null;
var searchTextAcsUserName = null;
var searchTextAcsBadgeCode = null;
var searchTextAcsBadgeCode2 = null;
var searchTextAcsBadgeSN = null;
var searchTextAcsUserFiscalCode = null;
var searchAcsUserTenantID = 0;
var searchAcsBadgeTenantID = 0;
var userBadges = [];
var tenants = [];
//RDD search
var searchFilterDeafult = {
    "searchAcsUserTenantID": 0,
    "searchTextAcsUserLastName": null,
    "searchTextAcsUserName": null,
    "searchTextAcsUserFiscalCode": null,
    "searchTextAcsBadgeCode": null,
    "searchTextAcsBadgeCode2": null,
    "searchTextAcsBadgeSN": null,
    "searchAcsBadgeTenantID": 0,
};
function searchFilterDeafultReset(elem, param) {
    eval(param + "=" + searchFilterDeafult[param]);
    $(elem).css("display", "none");
    pagingPageNumber = 0;
    getNextPage();
}
function onSearchAcsUserLastName() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchTextAcsUserLastName,
        callback: function (result) {
            result != null ? $("#searchTextAcsUserLastName_Reset").css("display", "inline") : $("#searchTextAcsUserLastName_Reset").css("display", "none");
            searchTextAcsUserLastName = result;
            pagingPageNumber = 0;
            getNextPage();
        }
    });
}
function onSearchAcsUserName() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchTextAcsUserName,
        callback: function (result) {
            result != null ? $("#searchTextAcsUserName_Reset").css("display", "inline") : $("#searchTextAcsUserName_Reset").css("display", "none");
            searchTextAcsUserName = result;
            pagingPageNumber = 0;
            getNextPage();
        }
    });
}

function onSearchAcsBadgeCode() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchTextAcsBadgeCode,
        callback: function (result) {
            if (result != null)
            {
                $("#searchTextAcsBadgeCode_Reset").css("display", "inline");
            }
            else {
                $("#searchTextAcsBadgeCode_Reset").css("display", "none");
            }
            searchTextAcsBadgeCode = result;
            pagingPageNumber = 0;
            getNextPage();
        }
    });
}
function onSearchAcsUserTenantID() {
    var myOptionArray = [];
    tenants.forEach(function (tenant) {
        myOptionArray.push({text: tenant.TenantName , value: tenant.TenantID})
    })
    bootbox.prompt({
        title: msgItemFind,
        value: searchAcsUserTenantID,
        inputType: 'select',
        inputOptions: myOptionArray,
        callback: function (result) {
            result != null ? $("#searchAcsUserTenant_Reset").css("display", "inline") : $("#searchAcsUserTenant_Reset").css("display", "none");
            searchAcsUserTenantID = result;
            pagingPageNumber = 0;
            getNextPage();
        }
    });
}

function onSearchAcsBadgeTenantID() {
    var myOptionArray = [];
    tenants.forEach(function (tenant) {
        myOptionArray.push({ text: tenant.TenantName, value: tenant.TenantID })
    })
    bootbox.prompt({
        title: msgItemFind,
        value: searchAcsBadgeTenantID,
        inputType: 'select',
        inputOptions: myOptionArray,
        callback: function (result) {
            result != null ? $("#searchAcsBadgeTenant_Reset").css("display", "inline") : $("#searchAcsBadgeTenant_Reset").css("display", "none");
            searchAcsBadgeTenantID = result;
            pagingPageNumber = 0;
            getNextPage();
        }
    });
}


function onSearchAcsBadgeSN() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchTextAcsBadgeSN,
        callback: function (result) {
            result != null ? $("#searchTextAcsBadgeSN_Reset").css("display", "inline") : $("#searchTextAcsBadgeSN_Reset").css("display", "none");
            searchTextAcsBadgeSN = result;
            pagingPageNumber = 0;
            getNextPage();
        }
    });
}

function onSearchUserFiscalCode() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchTextAcsUserFiscalCode,
        callback: function (result) {
            result != null ? $("#searchTextAcsUserFiscalCode_Reset").css("display", "inline") : $("#searchTextAcsUserFiscalCode_Reset").css("display", "none");
            searchTextAcsUserFiscalCode = result;
            pagingPageNumber = 0;
            getNextPage();
        }
    });
}


function getParamsKeys() {
    var param = {};
    param["TBL/NAME"] = searchTextAcsUserName;
    param["TBL/LASTNAME"] = searchTextAcsUserLastName;
    param["TBL/FISCAL_CODE"] = searchTextAcsUserFiscalCode;
    param["TBL/TENANT_USER"] = "_INT_" + searchAcsUserTenantID;
    param["TBL/BADGE_CODE"] = searchTextAcsBadgeCode;
    param["TBL/BADGE_SN"] = searchTextAcsBadgeSN;
    param["TBL/TENANT_BADGE"] = "_INT_" + searchAcsBadgeTenantID;
    return param;
}

function pdfExport() {

    if ($.cookie("defaultLocationID")) {
        bootbox.alert("La funzionalità è attivabile solo da pc desktop");
        return;
    }
    var param = getParamsKeys();

    window.open('AccessControlAssignment.aspx?par=' + JSON.stringify(param) + '&format=pdf', '_blank');
}

function csvExport() {

    if ($.cookie("defaultLocationID")) {
        bootbox.alert("La funzionalità è attivabile solo da pc desktop");
        return;
    }
    var param = getParamsKeys();

    window.open('AccessControlAssignment.aspx?par=' + JSON.stringify(param) + '&format=csv', '_blank');
}

function xlsExport() {

    if ($.cookie("defaultLocationID")) {
        bootbox.alert("La funzionalità è attivabile solo da pc desktop");
        return;
    }
    var param = getParamsKeys();
    window.open('AccessControlAssignment.aspx?par=' + JSON.stringify(param) + '&format=xls', '_blank');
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
    return typeof item.AcsCompanyID == "function" ? item.AcsCompanyID() : item.AcsCompanyID;
}


function onSelectionChanged() {
    if (selectedID() != null) {
        $("#btnNew")[0].style.visibility = "visible";
        $("#btnConfirm")[0].value = "§§BTN/SAVE";
        $("#btnDelete")[0].className = "formButton orizontal_button";
    }
}

function ondblclickUser() {
    window.open("AccessControlPerson.aspx?id=" + pagingViewModel.selected().AcsUserID, '_blank');
}

function ondblclickKey() {
    window.open("AccessControlKey.aspx?id=" + pagingViewModel.selected().AcsBadgeID, '_blank');
}

function btnOnImport() {
    showImportDialog();
}

function getItem(result) {
    
    userBadges = result;
    if (userBadges.length == 0) {
        $.alert(msgItemNotFound, { type: 'info' });
        $("#numRecTotale").text("0/0");
    }
    else {
        $("#tblData")[0].style.visibility = "visible";
        $("#tdPaging")[0].style.visibility = "visible";
        $("#divEmpty")[0].style.visibility = "collapse";
        $("#divTotale")[0].style.visibility = "visible";
        $("#numRecTotale").text(userBadges.length + "/" + userBadges[0].TotalCount);
    }
    items = userBadges;
    items.forEach(function (item) {
        item.AcsUserTenantName = tenants.find(t => t.TenantID == item.AcsUserTenantID).TenantName;
        item.AcsBadgeTenantName = tenants.find(t => t.TenantID == item.AcsBadgeTenantID).TenantName;

    });

    if (typeof userBadges[0] == "undefined")
        updatePaging(0, 0, items, onSelectionChanged, buildVmEval);
    else {
        if (pagingPageNumber > userBadges[0].TotalPages)
            pagingPageNumber--;
        updatePaging(result[0].TotalCount, userBadges[0].TotalPages, items, onSelectionChanged, buildVmEval);
        $("[name='layout_paging']").addClass("orizontal");
    }
}

function getNextPage() {
    pagingPageNumber++;
    getUserBadgeData();   
}

function getPrevPage() {
    pagingPageNumber--;
    getUserBadgeData();
}

function getUserBadgeData() {

    _api("getList", "AcsUserBadge", "AcsUserBadgeAssignmentGet", "0/0/0/" + searchTextAcsUserName + "/" + searchTextAcsUserLastName +
        "/" + searchTextAcsUserFiscalCode + "/" + searchAcsUserTenantID + "/" + searchTextAcsBadgeCode + "/" + searchTextAcsBadgeCode2 + "/" + searchTextAcsBadgeSN + "/" + searchAcsBadgeTenantID + "/" + pagingPageNumber + "/" + pagingPageSize, getItem);
}

function getDataInfo() {
    _api("getList", "Tenant", "TenantGet", "0/NULL/0/0", getTenant);

}
function getTenant(result) {
    tenants = result;
    getNextPage();
}
$(document).ready(function () {
    $(document).ready(function () {
        buildVmEval = "";
        $(document).ajaxStop(function () {
            $(this).unbind("ajaxStop");
          
            pagingPageSize = pageSize;
            getDataInfo();
        });
    });
});
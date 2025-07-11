var items;
var icons;
var buildVmEval;
var pageSize = 14;
var imgOk = false;
var searchTextAcsRoleID = 0;
var searchTextAcsRoleName = null
var searchTextAcsRoleDescription = null;

var stickyTable = null;
const nameUniqueTable = 'AccessControlRole1';



// VARIABILE DI CONFIGUARZIONE
const filterConfig = [
    {
        field: "id",
        label: "§§TBL/ID",
        order: "AcsRoleID",
        get filter_value() { return searchTextAcsRoleID; },
        set filter_value(value) { return searchTextAcsRoleID = value; },

        type: "number",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro ID: ${value}`)
    },
    {
        field: "name",
        label: "§§TBL/NAME",
        order: "AcsRoleName",
        get filter_value() { return searchTextAcsRoleName; },
        set filter_value(value) { return searchTextAcsRoleName = value; },
        type: "text",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro Nome: ${value}`)
    },
    {
        field: "desc",
        label: "§§TBL/DESC",
        order: "AcsRoleDesc",
        get filter_value() { return searchTextAcsRoleDescription; },
        set filter_value(value) { return searchTextAcsRoleDescription = value; },
        type: "text",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro Description: ${value}`)
    }
];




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

// filter ID  => number
function onSearchAcsRoleID(th, name_column) {

    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="number" id="searchTextAcsRoleID_Input"
                    value="${searchTextAcsRoleID && searchTextAcsRoleID !== 0 ? searchTextAcsRoleID : ''}" 
                    class="form-control" min='1'/>
            </div>
        `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    let selectedValue = null;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextAcsRoleID = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            },
            clear: {
                label: bootBox_Remove_All,
                className: "btn-danger",
                callback: function () {
                    clearAllFilter();
                }
            },
            confirm: {
                label: bootBox_Apply_One,
                className: "btn-primary",
                callback: function () {
                    let selectedValue = Number(document.getElementById("searchTextAcsRoleID_Input").value);
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextAcsRoleID = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextAcsRoleID_Input");
        activeDragBootbox();
    });

     
}

// filter Name  => string
function onSearchAcsRoleName(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="text" id="searchTextAcsRoleName_Input" value="${searchTextAcsRoleName || ''}" class="form-control"/>
            </div>
        `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    let selectedValue = null;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextAcsRoleName = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            },
            clear: {
                label: bootBox_Remove_All,
                className: "btn-danger",
                callback: function () {
                    clearAllFilter();
                }
            },
            confirm: {
                label: bootBox_Apply_One,
                className: "btn-primary",
                callback: function () {
                    let selectedValue = document.getElementById("searchTextAcsRoleName_Input").value;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextAcsRoleName = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextAcsRoleName_Input");
        activeDragBootbox();
    });
 
}

// filter Desc  => string
function onSearchAcsRoleDescription(th, name_column) {

    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="text" id="searchTextAcsRoleDescription_Input" value="${searchTextAcsRoleDescription || ''}" class="form-control"/>
            </div>
        `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    let selectedValue = null;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextAcsRoleDescription = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            },
            clear: {
                label: bootBox_Remove_All,
                className: "btn-danger",
                callback: function () {
                    clearAllFilter();
                }
            },
            confirm: {
                label: bootBox_Apply_One,
                className: "btn-primary",
                callback: function () {
                    let selectedValue = document.getElementById("searchTextAcsRoleDescription_Input").value;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextAcsRoleDescription = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextAcsRoleDescription_Input");
        activeDragBootbox();
    });

    
}

// Clear All filter
function clearAllFilter() {

    stickyTable.resetAllFilter(filterConfig, 'role')
    pagingPageNumber = 0;
    getNextPage();
}
 
function attachFocusAndEnter(elementId) {
    const element = document.getElementById(elementId);
    if (!element) return;


    element.focus();

    element.onkeydown = function (e) {
        if (e.key === 'Enter') { 
            let confirmButton = document.querySelector(".bootbox .btn-primary"); 
            if (confirmButton) {
                confirmButton.click();
            }
        }
    }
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
    var msg = "", item;

    if ($("#txtAcsRoleName")[0].value == "") {
        msg = "§§MSG/INSERT_ROLENAME";
        item = $("#txtAcsRoleName")[0];
    }

    if (msg != "")
        bootbox.alert(msg, function (result) { setTimeout(function () { item.focus(); }, 100); });
    else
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
        stickyTable = new StickyTable('tblData', nameUniqueTable)

        $(document).ajaxStop(function () {
            $(this).unbind("ajaxStop");


            pagingPageSize = pageSize;
            getNextPage();
            setDefaultFocus();
        });


    });
});
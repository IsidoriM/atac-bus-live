var items;
var icons;
var buildVmEval;
var pageSize = 14;
var imgOk = false;
var searchTextAcsCompanyID = 0;
var searchTextAcsCompanyName = null
var searchTextAcsCompanyDescription = null;

var stickyTable = null;
const nameUniqueTable = 'AccessControlCompany1';


// VARIABILE DI CONFIGUARZIONE
const filterConfig = [
    {
        field: "id",
        label: "§§TBL/ID",
        order: "AcsCompanyID",
        get filter_value() { return searchTextAcsCompanyID; },
        set filter_value(value) { return searchTextAcsCompanyID = value; },

        type: "number",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro ID: ${value}`)
    },
    {
        field: "name",
        label: "§§TBL/NAME",
        order: "AcsCompanyName",
        get filter_value() { return searchTextAcsCompanyName; },
        set filter_value(value) { return searchTextAcsCompanyName = value; },
        type: "text",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro Nome: ${value}`)
    },
    {
        field: "desc",
        label: "§§TBL/DESC",
        order: "AcsCompanyDesc",
        get filter_value() { return searchTextAcsCompanyDescription; },
        set filter_value(value) { return searchTextAcsCompanyDescription = value; },
        type: "text",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro Description: ${value}`)
    }
];



//RDD search
var searchFilterDeafult = {
    "searchTextAcsCompanyID": 0,
    "searchTextAcsCompanyName": null,
    "searchTextAcsCompanyDescription": null,
};
function searchFilterDeafultReset(elem, param) {
    eval(param + "=" + searchFilterDeafult[param]);
    $(elem).css("display", "none");
    pagingPageNumber = 0;
    getNextPage();
}

function getParamsKeys() {
    var param = {};
    param["TBL/ID"] = "_INT_" + searchTextAcsCompanyID;
    param["TBL/NAME"] = searchTextAcsCompanyName;
    param["TBL/DESC"] = searchTextAcsCompanyDescription;
    return param;
}

function pdfExport() {

    if ($.cookie("defaultLocationID")) {
        bootbox.alert("La funzionalità è attivabile solo da pc desktop");
        return;
    }
    var param = getParamsKeys();

    window.open('AccessControlCompany.aspx?par=' + JSON.stringify(param) + '&format=pdf', '_blank');
}

function csvExport() {

    if ($.cookie("defaultLocationID")) {
        bootbox.alert("La funzionalità è attivabile solo da pc desktop");
        return;
    }

    var param = getParamsKeys();

    window.open('AccessControlCompany.aspx?par=' + JSON.stringify(param) + '&format=csv', '_blank');
}

function xlsExport() {

    if ($.cookie("defaultLocationID")) {
        bootbox.alert("La funzionalità è attivabile solo da pc desktop");
        return;
    }

    var param = getParamsKeys();

    window.open('AccessControlCompany.aspx?par=' + JSON.stringify(param) + '&format=xls', '_blank');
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

function setDefaultFocus() {
    setTimeout(function () { $("#txtAcsCompanyName")[0].focus() }, 100);
}

function setNewItemMode() {
    pagingViewModel.select(-1, null);

    $("#txtAcsCompanyName")[0].value = "";
    $("#txtAcsCompanyDescription")[0].value = "";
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
    _api("GetIntObj", "AcsCompany", "AcsCompanyUpd", {
        AcsCompanyID: selectedID(),
        AcsCompanyName: $("#txtAcsCompanyName")[0].value,
        AcsCompanyDescription: $("#txtAcsCompanyDescription")[0].value
    }, itemUpd);
}

function btnOnDelete() {
    bootbox.confirm(msgItemDeleteConfirm, function (result) {
        if (result)
            _api("GetInt", "AcsCompany", "AcsCompanyDel", selectedID(), itemUpd);
    });
}


// filter ID  => number
function onSearchAcsCompanyID(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="number" id="searchTextAcsCompanyID_Input"
                    value="${searchTextAcsCompanyID && searchTextAcsCompanyID !== 0 ? searchTextAcsCompanyID : ''}" 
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
                    searchTextAcsCompanyID = selectedValue;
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
                    let selectedValue = Number(document.getElementById("searchTextAcsCompanyID_Input").value);
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextAcsCompanyID = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextAcsCompanyID_Input");
        activeDragBootbox();
    });
 
}

// filter NAME  => string
function onSearchAcsCompanyName(th, name_column) {

    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="text" id="searchTextAcsCompanyName_Input" value="${searchTextAcsCompanyName || ''}" class="form-control"/>
            </div>
        `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    let selectedValue = null;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextAcsCompanyName = selectedValue;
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
                    let selectedValue = document.getElementById("searchTextAcsCompanyName_Input").value;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextAcsCompanyName = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextAcsCompanyName_Input");
        activeDragBootbox();
    });
 
}

// filter Desc  => string
function onSearchAcsCompanyDescription(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="text" id="searchTextAcsCompanyDescription_Input" value="${searchTextAcsCompanyDescription || ''}" class="form-control"/>
            </div>
        `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    let selectedValue = null;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextAcsCompanyDescription = selectedValue;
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
                    let selectedValue = document.getElementById("searchTextAcsCompanyDescription_Input").value;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextAcsCompanyDescription = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextAcsCompanyDescription_Input");
        activeDragBootbox();
    });
 
}



// Clear All filter
function clearAllFilter() {

    stickyTable.resetAllFilter(filterConfig, 'company')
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

    if ($("#txtAcsCompanyName")[0].value == "") {
        msg = "§§MSG/INSERT_COMPANYNAME";
        item = $("#txtAcsCompanyName")[0];
    }
  
    if (msg != "")
        bootbox.alert(msg, function (result) { setTimeout(function () { item.focus(); }, 100); });
    else
        updateItem();
}

function getNextPage() {
    pagingPageNumber++;
    _api("GetList", "AcsCompany", "AcsCompanyGet",  + searchTextAcsCompanyID + "/" + searchTextAcsCompanyName + "/" + searchTextAcsCompanyDescription + "/"  + pagingPageNumber + "/" + pagingPageSize, getItem);
}

function getPrevPage() {
    pagingPageNumber--;
    _api("GetList", "AcsCompany", "AcsCompanyGet", + searchTextAcsCompanyID + "/" + searchTextAcsCompanyName + "/" + searchTextAcsCompanyDescription + "/" + pagingPageNumber + "/" + pagingPageSize, getItem);}


function getAcsBadgeType(result) {
    AcsBadgeType = result;

}


$(document).ready(function () {
    $(document).ready(function () {

        buildVmEval = "";

        // Inizializzazione // tab
        stickyTable = new StickyTable('tblData', nameUniqueTable)

        $(document).ajaxStop(function () {
            $(this).unbind("ajaxStop");

           
            pagingPageSize = pageSize;
            getNextPage();
            setDefaultFocus();
        });


    });
});
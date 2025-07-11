var items;
var themes;
var regions;
var pageSize = 14;
var imgOk = false;
var searchText = null;
var maxImageWidth = 8000;
var maxImageSize = 3;
var self = this;



var stickyTable = null;
const nameUniqueTable = 'ConfigTenant1';

// VARIABILE DI CONFIGUARZIONE
const filterConfig = [
    {
        field: "id",
        label: "§§TBL/ID",
        order: "TenantID",
        get filter_value() { return ""; },
        set filter_value(value) { return ""; },

        type: "number",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro ID: ${value}`)
    },
    {
        field: "name",
        label: "§§TBL/NAME",
        order: "TenantName",
        get filter_value() { return searchText; },
        set filter_value(value) { return searchText = value; },
        type: "text",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro Nome: ${value}`)
    },
    {
        field: "desc",
        label: "§§TBL/DESC",
        order: "TenantDesc",
        get filter_value() { return ""; },
        set filter_value(value) { return ""; },
        type: "text",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro Description: ${value}`)
    }
];


//RDD search
var searchFilterDeafult = {
    "searchText": null
};
function searchFilterDeafultReset(elem, param) {
    eval(param + "=" + searchFilterDeafult[param]);
    $(elem).css("display", "none");
    pagingPageNumber = 0;
    getNextPage();
}

var buildVmEval;

document.getElementById("paging-control").innerHTML = pagingControlStr;

function btnOnSetPosition() {
    _apiSetCurrentSiteInfo(null);
    _setCurrentSiteID(-1);
    window.open("Default.aspx?" + "id=" + selectedID(), "_blank");
}

function validateForm() {
    document.getElementById("paging-control")
}

function itemUpd(result) {
    ret = result;

    if (ret > 0) {

        $.alert(msgDataUpdated, { type: 'success' });
        setNewItemMode();

        // aggiorno l'elenco dei Tenant assegnati all'utente corrente
        // e ricarico la pagina per visualizzarli
        _apiUpdateUserInfo();
        setTimeout(function () { window.location.href = "ConfigTenant.aspx"; }, 1000);
        return;
    }
    else
        $.alert(msgDataUpdateError);

    pagingPageNumber--;
    getNextPage();
}

function selectedID() {
    var item = pagingViewModel.selected();
    if (item == null) return null;
    return typeof item.TenantID == "function" ? item.TenantID() : item.TenantID;
}

function setDefaultFocus() {
    setTimeout(function () { $("#txtTenantName")[0].focus() }, 100);
}


function setNewItemMode() {
    pagingViewModel.select(-1, null);

    $("#txtTenantName")[0].value = "";
    $("#txtTenantDescr")[0].value = "";
    $("#ddlThemeID")[0].selectedIndex = 0;
    $("#imgTenantImage")[0].src = emptyImageSrc;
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

    // aggiorno le associazioni regione-tenant
    dataGet();
}

function btnOnNew() {
    setNewItemMode();
}

function getSelectedRegions() {
    var selectedRegions = [];

    $('.formCheckbox:checked').each(function() {
        var regionID = ko.dataFor(this).RegionID;
        selectedRegions.push(regionID);
    });

    return selectedRegions;
}

function updateItem() {
    _api("GetIntObj", "Tenant", "TenantUpd", {
        TenantID: selectedID(),
        TenantName: $("#txtTenantName")[0].value,
        TenantDescr: $("#txtTenantDescr")[0].value,
        SiteRegions: getSelectedRegions()
    }, itemUpd);
}

function btnOnConfirm() {
    var msg = "", item;

    if ($("#txtTenantName")[0].value == "") {
        msg = "§§MSG/SELECT_NAME";
        item = $("#txtTenantName")[0];
    }

    if (msg != "")
        bootbox.alert(msg, function (result) { setTimeout(function () { item.focus() }, 100); });
    else
        updateItem();
}

function btnOnDelete() {
    bootbox.confirm(msgItemDeleteConfirm, function (result) {
        if (result)
            _api("GetInt", "Tenant", "TenantDel", selectedID(), itemUpd);
    });
}

function onSearch_OLD() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchText,
        callback: function (result) {
            result != null ? $("#searchText_Reset").css("display", "inline") : $("#searchText_Reset").css("display", "none");
            searchText = result;
            pagingPageNumber = 0;
            getNextPage();
        }
    });
}

// filter Name   => string
function onSearchName(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="text" id="searchText_Input" value="${searchText || ''}" class="form-control"/>
            </div>
        `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    let selectedValue = null;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchText = selectedValue;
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
                    let selectedValue = document.getElementById("searchText_Input").value;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchText = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchText_Input");
        activeDragBootbox();
    });
}


/*  Funzioni per attachFocus */
function attachFocusAndEnter(elementId) {
    const element = document.getElementById(elementId);
    if (!element) return;

    // Imposta il focus sull'elemento
    element.focus();

    // Aggiunge un listener per il keydown
    element.onkeydown = function (e) {
        if (e.key === 'Enter') { // Simula il click sul pulsante "Applica" 
            let confirmButton = document.querySelector(".bootbox .btn-primary"); // Trova il pulsante OK 
            if (confirmButton) {
                confirmButton.click();
            }
        }
    }
}

// Clear All filter
function clearAllFilter() {

    stickyTable.resetAllFilter(filterConfig, 'tenant')
    pagingPageNumber = 0;
    getNextPage();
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

        $("#numRecTotale").text(result.length + "/" + result.length);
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
    _api("GetList", "Tenant", "TenantGet", "0/" + searchText + "/" + pagingPageNumber + "/" + pagingPageSize, getItem);
}

function getPrevPage() {
    pagingPageNumber--;
    _api("GetList", "Tenant", "TenantGet", "0/" + searchText + "/" + pagingPageNumber + "/" + pagingPageSize, getItem);
}

function getRegion(result) {
    regions = result;

    if(pagingViewModel)
        pagingViewModel.Region(regions);
}

function dataGet() {
    _api("getList", "Site", "RegionGet", "", getRegion);
}

$(document).ready(function () {
    $(document).ready(function () {

        dataGet();
        // Inizializzazione // tab
        stickyTable = new StickyTable('tblData', nameUniqueTable)


        $(document).ajaxStop(function () {
            $(this).unbind("ajaxStop");
            buildVmEval =   "self.Region = ko.observableArray(" + JSON.stringify(regions) + ");" +
                            "self.regionChecked = function(item) {" +
                                "var b = self.Region();" +
                                "if (!self.selected())" +
                                    "return false;" +
                                "return item.TenantID === self.selected().TenantID;" +
                            "};"

            pagingPageSize = pageSize;
            getNextPage();
            setDefaultFocus();

            $('#btnNew').className = 'btnConfirm';
        });
    });
});
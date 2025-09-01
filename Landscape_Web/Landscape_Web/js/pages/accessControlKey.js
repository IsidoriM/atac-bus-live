var items;
var icons;
var buildVmEval;
var pageSize = 10;
var imgOk = false;

var searchTextAcsBadgeID = 0;
var searchTextAcsBadgeCode = null
var searchTextAcsBadgeCode2 = null;
var searchTextAcsBadgeSN = null;
var searchTextAcsBadgeTypeName = null;  // DEACTIVATED
var searchTextAcsBadgeClassification = null; // DEACTIVATED
var searchTextAcsTenant = null;
var searchBooleanAcsBadgeAssigned, searchBooleanAcsUserBadgeActive, searchTextAcsUserBadgeRevalHours, searchTxtAcsUserBadgeDateStart, searchTxtAcsUserBadgeDateEnd, searchTextAcsUserBadgeRevalStartHours, searchTextAcsUserBadgeRevalEndHours, SearchHideTooltip, searchTextAcsUserBadgeRevalI = null;

var plateBadgeTypeID = 5;
var typeBadgeCode2 = "Badge";
var typeBadgeCliq = "CLIQ";
// var allAcsBadgeClassification2 = []; // DEACTIVATED
var tenants = [];


var stickyTable = null;
var commonField = null;

var loadPresetScheduled = false;
var presetFilter = null;

const nameFilterDB = 'TableColumns_Badge';
const nameUniqueTable = 'AccessControlKey1';

//Ricaricamento pagina
var LoadPage = [];
var stateSingle = new Boolean(false);

//RDD search
var searchFilterDeafult = {
    "searchTextAcsBadgeID": 0,
    "searchTextAcsBadgeCode": null,
    "searchTextAcsBadgeCode2": null,
    "searchTextAcsBadgeSN": null,
    "searchTextAcsBadgeTypeName": null,
    "searchTextAcsBadgeClassification": null,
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
    return typeof item.AcsBadgeID == "function" ? item.AcsBadgeID() : item.AcsBadgeID;
}

function setDefaultFocus() {
    setTimeout(function () { $("#txtAcsBadgeCode")[0].focus() }, 100);
}

function setNewItemMode() {
    pagingViewModel.select(-1, null);
    // pagingViewModel.selectedAcsBadgeTypeID(4);  // DEACTIVATED
    pagingViewModel.selectedAcsTenantID(0);


    $("#txtAcsBadgeCode")[0].value = "";
    //  $("#txtAcsBadgeCode2")[0].value = "";  // DEACTIVATED
    $("#txtAcsBadgeSN")[0].value = "";
    //$("#ddlAcsBadgeType")[0].selectedIndex = 2;


    //$("#btnNew")[0].style.visibility = "hidden";
    $("#btnConfirm")[0].value = "§§BTN/CREATE";
    //$("#btnDelete")[0].className = "formButtonDisabled orizontal_button";
    // EnableBadgeOption("");
    setDefaultFocus();

    // FISSA
    // pagingViewModel.selectedAcsBadgeClassificationID(1); // DEACTIVATED
    // $("#ddlAcsBadgeClassification")[0].selectedIndex = 1; // DEACTIVATED

}

function onSelectionChanged() {
    if (selectedID() != null) {
        //$("#btnNew")[0].style.visibility = "visible";
        $("#btnConfirm")[0].value = "§§BTN/SAVE";
        $("#btnConfirm")[0].style.visibility = "visible";

        //$("#btnDelete")[0].className = "formButton orizontal_button";

        //   pagingViewModel.selectedAcsBadgeTypeID(pagingViewModel.selected().AcsBadgeTypeID);  // DEACTIVATED

        if (pagingViewModel.selected().AcsBadgeTenantID == 0)
            pagingViewModel.selectedAcsTenantID(undefined);
        else
            pagingViewModel.selectedAcsTenantID(pagingViewModel.selected().AcsBadgeTenantID);

        // DEACTIVATED
        //var a = pagingViewModel.selected().AcsBadgeTypeName;
        //EnableBadgeOption(a);

    }
}


// DEACTIVATED
function EnableBadgeOption(type) {
    let badge1 = "§§TBL/MIFARE";
    let badge2 = "§§TBL/LF";
    if (type == typeBadgeCode2) {
        //RDD BUG possibile bug di non caricamento della classificazione di una chiave appena creata e riselezionata
        //$("#trAcsBadgeClassification").show();

        if (!$("#labelCode")[0].innerHTML.includes(badge1)) {
            $("#labelCode")[0].innerHTML += badge1;
            $("[name='trBadgeCode2']")[0].innerHTML += badge2;
        }
        // DEACTIVATED
        // $("[name='trAcsBadgeClassification']")[0].style.visibility = "visible";
        // $("[name='trAcsBadgeClassification']")[1].style.visibility = "visible";
        $("[name='trBadgeCode2']")[0].style.visibility = "visible";
        $("[name='trBadgeCode2']")[1].style.visibility = "visible";

        // DEACTIVATED
        /*
         if (!pagingViewModel.selected() || pagingViewModel.selected().AcsBadgeClassificationID == 0)
            pagingViewModel.selectedAcsBadgeClassificationID(undefined);
        else {
            pagingViewModel.selectedAcsBadgeClassificationID(pagingViewModel.selected().AcsBadgeClassificationID);
        }
        */

    }
    else {
        if ($("#labelCode")[0].innerHTML.includes(badge1)) {
            $("#labelCode")[0].innerHTML = $("#labelCode")[0].innerHTML.replace(badge1, '');
            $("[name='trBadgeCode2']")[0].innerHTML = $("[name='trBadgeCode2']")[0].innerHTML.replace(badge2, '');
        }
        // $("#trAcsBadgeClassification").hide();
        // DEACTIVATED
        // $("[name='trAcsBadgeClassification']")[0].style.visibility = "visible";
        // $("[name='trAcsBadgeClassification']")[1].style.visibility = "visible";

        //  $("#trBadgeCode2")[0].style.visibility = "hidden";
        $("[name='trBadgeCode2']")[0].style.visibility = "hidden";
        $("[name='trBadgeCode2']")[1].style.visibility = "hidden";
        $("#txtAcsBadgeCode2")[0].value = "";

        // DEACTIVATED
        /*
         if (!pagingViewModel.selected() || pagingViewModel.selected().AcsBadgeClassificationID == 0)
            pagingViewModel.selectedAcsBadgeClassificationID(undefined);
        else {
            pagingViewModel.selectedAcsBadgeClassificationID(pagingViewModel.selected().AcsBadgeClassificationID);
        }
        */

    }
}


$(document).on('change', '#ddlAcsBadgeType', function () {
    var a = $(this).find(":selected").text();
    // EnableBadgeOption(a);
});

$(document).on('keyup', "#txtAcsBadgeSN", function (e) {

    // DEACTIVATED
    //if (pagingViewModel.selectedAcsBadgeTypeID() != plateBadgeTypeID)
    //    return;

    var licensePlate = $("#txtAcsBadgeSN")[0].value;

    if (!licensePlate) {

        $("#txtAcsBadgeCode")[0].value = "";
        return;
    }
    _api("GetString", "EncodingSelea", "Hash", licensePlate, function (hash) {
        $("#txtAcsBadgeCode")[0].value = hash;
    });

    //_api("GetString", "Wiegand24", "Hash", licensePlate, function (hash) {
    //    $("#txtAcsBadgeCode")[0].value = hash;
    //});
});

function btnOnNew() {
    setNewItemMode();
}

function updateItem() {
    _api("GetIntObj", "AcsBadge", "AcsBadgeUpd", {
        AcsBadgeID: selectedID(),
        AcsBadgeCode: $("#txtAcsBadgeCode")[0].value,
        AcsBadgeCode2: "", //$("#txtAcsBadgeCode2")[0].value,
        AcsBadgeSN: $("#txtAcsBadgeSN")[0].value,
        AcsBadgeTenantID: pagingViewModel.selectedAcsTenantID(),
        AcsBadgeTypeID: 4, //$("#ddlAcsBadgeType")[0].value,
        AcsBadgeClassificationID: 1// $("#ddlAcsBadgeClassification")[0].value // DEACTIVATED
    }, itemUpd);
}

function btnOnConfirm() {
    var msgerror = "";
    if (hasWhiteSpace($("#txtAcsBadgeCode")[0].value)) {
        msgerror = '§§MSG/CODE'
    }
    if (hasWhiteSpace($("#txtAcsBadgeSN")[0].value)) {
        msgerror = '§§MSG/NIC'
    }

    if (msgerror != "") {
        bootbox.confirm({
            message: msgerror + '§§MSG/WHITE_SPACE',
            buttons: {
                confirm: {
                    label: '§§MSG/CONTINUE',
                    className: 'btn-success'
                },
                cancel: {
                    label: '§§MSG/CANCEL',
                    className: 'btn-danger'
                }
            },
            callback: function (result) {
                if (result) {
                    var cod_badge = $("#txtAcsBadgeCode")[0].value;
                    var sn_badge = $("#txtAcsBadgeSN")[0].value;
                    checkBadge(cod_badge, sn_badge, continue_btnOnConfirm)
                }
            }
        });
    }
    else {
        var cod_badge = $("#txtAcsBadgeCode")[0].value;
        var sn_badge = $("#txtAcsBadgeSN")[0].value;
        checkBadge(cod_badge, sn_badge, continue_btnOnConfirm)

    }

}

function hasWhiteSpace(s) {
    return s.indexOf(' ') >= 0;
}

function getParamsKeys() {
    var param = {};
    param["TBL/ID"] = "_INT_" + searchTextAcsBadgeID;
    param["TBL/CODE"] = searchTextAcsBadgeCode;
    param["TBL/CODE_LF"] = searchTextAcsBadgeCode2;
    param["TBL/SN"] = searchTextAcsBadgeSN;
    param["TBL/TYPE"] = searchTextAcsBadgeTypeName;
    param["TBL/CLASS"] = searchTextAcsBadgeClassification;
    return param;
}

function getParamsKeysNew() {
    var param = {};
    param["TBL/ID"] = "_INT_" + searchTextAcsBadgeID;
    param["TBL/CODE"] = searchTextAcsBadgeCode;
    param["TBL/SN"] = searchTextAcsBadgeSN;
    param["TBL/ACTIVE"] = searchBooleanAcsUserBadgeActive;
    return param;
}

function pdfExport() {

    if ($.cookie("defaultLocationID")) {
        bootbox.alert("La funzionalità è attivabile solo da pc desktop");
        return;
    }
    var param = getParamsKeysNew();

    window.open('AccessControlKey.aspx?par=' + JSON.stringify(param) + '&format=pdf', '_blank');
}

function csvExport() {

    if ($.cookie("defaultLocationID")) {
        bootbox.alert("La funzionalità è attivabile solo da pc desktop");
        return;
    }

    var param = getParamsKeys();

    window.open('AccessControlKey.aspx?par=' + JSON.stringify(param) + '&format=csv', '_blank');
}

function xlsExport() {

    if ($.cookie("defaultLocationID")) {
        bootbox.alert("La funzionalità è attivabile solo da pc desktop");
        return;
    }

    var param = getParamsKeys();

    window.open('AccessControlKey.aspx?par=' + JSON.stringify(param) + '&format=xls', '_blank');
}


function continue_btnOnConfirm(result) {
    var msg = "", item;

    if ($("#lblTenantName")[0].selectedIndex == 0) {
        msg = "§§MSG/ENTER_TENANT";
        item = $("#lblTenantName")[0];
    }
    else if ($("#txtAcsBadgeCode")[0].value == "") {
        msg = "§§MSG/ENTER_CODE";
        item = $("#txtAcsBadgeCode")[0];
    }
    else if ($("#txtAcsBadgeSN")[0].value == "") {
        msg = "§§MSG/ENTER_SN";
        item = $("#txtAcsBadgeSN")[0];
    }

    else if (result != 0) {

        if (result == -2) {
            msg = "§§MSG/BADGE_PRESENT_CODE";
            item = $("#txtAcsBadgeCode")[0];
        }
        else {
            msg = "§§MSG/BADGE_PRESENT_SN";
            item = $("#txtAcsBadgeSN")[0];
        }
    }

    if (msg != "")
        bootbox.alert(msg, function (result) { setTimeout(function () { item.focus() }, 100); });
    else
        updateItem();
}

function btnOnDelete() {
    bootbox.confirm(msgItemDeleteConfirm, function (result) {
        if (result)
            _api("GetInt", "AcsBadge", "AcsBadgeDel", selectedID(), itemUpd);
    });
}

function onSearchAcsBadgeID_OLD() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchTextAcsBadgeID == 0 ? "" : searchTextAcsBadgeID,
        callback: function (result) {
            result != null ? $("#searchTextAcsBadgeID_Reset").css("display", "inline") : $("#searchTextAcsBadgeID_Reset").css("display", "none");
            searchTextAcsBadgeID = result;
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
            result != null ? $("#searchTextAcsBadgeCode_Reset").css("display", "inline") : $("#searchTextAcsBadgeCode_Reset").css("display", "none");
            searchTextAcsBadgeCode = result;
            pagingPageNumber = 0;
            getNextPage();
        }
    });
}

function onSearchAcsBadgeCode2() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchTextAcsBadgeCode2,
        callback: function (result) {
            result != null ? $("#searchTextAcsBadgeCode2_Reset").css("display", "inline") : $("#searchTextAcsBadgeCode2_Reset").css("display", "none");
            searchTextAcsBadgeCode2 = result;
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


//OLD
function onSearchAcsBadgeTypeName() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchTextAcsBadgeTypeName,
        callback: function (result) {
            result != null ? $("#searchTextAcsBadgeTypeName_Reset").css("display", "inline") : $("#searchTextAcsBadgeTypeName_Reset").css("display", "none");
            searchTextAcsBadgeTypeName = result;
            pagingPageNumber = 0;
            getNextPage();
        }
    });
}

// OLD
function onSearchAcsBadgeClassification() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchTextAcsBadgeClassification,
        callback: function (result) {
            result != null ? $("#searchTextAcsBadgeClassification_Reset").css("display", "inline") : $("#searchTextAcsBadgeClassification_Reset").css("display", "none");
            searchTextAcsBadgeClassification = result;
            pagingPageNumber = 0;
            getNextPage();
        }
    });
}

///////////////////////////////////////////  Section FILTER
///////////////////////////////////////////////////////////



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

    stickyTable.resetAllFilter(filterConfig, 'badge')
    pagingPageNumber = 0;
    getNextPage();
}



// filter ID  => number
function onSearchAcsBadgeID(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="number" id="searchTextAcsBadgeID_Input" 
                    value="${searchTextAcsBadgeID && searchTextAcsBadgeID !== 0 ? searchTextAcsBadgeID : ''}" 
                    class="form-control"/>
            </div>
        `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    let selectedValue = null;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextAcsBadgeID = selectedValue;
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
                    let selectedValue = Number(document.getElementById("searchTextAcsBadgeID_Input").value);
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextAcsBadgeID = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextAcsBadgeID_Input");
        activeDragBootbox();
    });
}

// filter Marcatura badge-code => string  
function onSearchAcsBadgeCode(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="email" id="searchTextAcsBadgeCode_Input"
                    value="${searchTextAcsBadgeCode || ''}" 
                    class="form-control"/>
            </div>
        `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    let selectedValue = null;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextAcsBadgeCode = selectedValue;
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
                    let selectedValue = document.getElementById("searchTextAcsBadgeCode_Input").value;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextAcsBadgeCode = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextAcsBadgeCode_Input");
        activeDragBootbox();
    });
}

// filter Etichetta badge-sn => string   
function onSearchAcsBadgeSN(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="email" id="searchTextAcsBadgeSN_Input"
                    value="${searchTextAcsBadgeSN || ''}" 
                    class="form-control"/>
            </div>
        `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    let selectedValue = null;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextAcsBadgeSN = selectedValue;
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
                    let selectedValue = document.getElementById("searchTextAcsBadgeSN_Input").value;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextAcsBadgeSN = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextAcsBadgeSN_Input");
        activeDragBootbox();
    });
}

// filter Unità terr / Tenant  => checkBox
function onSearchAcsBadgeTenant(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div>
                <div id="checkboxContainerT" class="div-body-dialog-bootbox">
                    ${reduceSelect(tenants).map(x => `
                        <div class="check-dialog-bootbox">
                            <input type="checkbox" id="${x.value}" value="${x.value}" 
                            ${(searchTextAcsTenant && searchTextAcsTenant.includes(x.value)) ? "checked" : ""}>
                            <label for="${x.value}">${x.text}</label>
                        </div>
                    `).join('')}
                </div>
            </div>
        `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    let selectedValues = null;

                    stickyTable.managerValueFilter(selectedValues, th, "checkbox", reduceSelect(tenants));
                    searchTextAcsTenant = selectedValues;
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
                    let selectedValues = Array.from(document.querySelectorAll('#checkboxContainerT input:checked'))
                        .map(input => Number(input.value));

                    stickyTable.managerValueFilter(selectedValues, th, "checkbox", reduceSelect(tenants));
                    searchTextAcsTenant = selectedValues;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            },
            selectAll: {
                label: bootBox_Select_All,
                className: "btn-secondary",
                callback: function () {
                    updateChecboxSelectAll("checkboxContainerT");
                    return false;
                }
            },
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("checkboxContainerT");
        $('#checkboxContainerT').click(function (e) {
            updateButtonSelectAll("checkboxContainerT");
        });
        activeDragBootbox();
    });
}

// filter Badge Assigned  => boolean
function onSearchAcsBadgeAssigned(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox" style="text-align: center;">
                <p style="font-weight: bold;">Badge Assegnato</p>
                <div class="bootbox-boolean-sticky">
                    <button id="btnAssignedFalse" class="btn btn-danger">
                        <img src="img/dashboard/access_ko.png" style="width: 30px;">
                    </button>
                    <button id="btnAssignedTrue" class="btn btn-success">
                        <img src="img/dashboard/access_ok.png" style="width: 30px;">
                    </button>
                </div>
            </div>
        `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    searchBooleanAcsBadgeAssigned = null;
                    stickyTable.managerValueFilter(null, th, 'boolean');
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

                    stickyTable.managerValueFilter(searchBooleanAcsBadgeAssigned, th, 'boolean');
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        // SELEZIONA AUTOMATICAMENTE IL BOTTONE BASATO SUL VALORE ATTUALE
        if (searchBooleanAcsBadgeAssigned === true) {
            document.getElementById("btnAssignedTrue").classList.add("active");
        } else if (searchBooleanAcsBadgeAssigned === false) {
            document.getElementById("btnAssignedFalse").classList.add("active");
        }

        document.getElementById("btnAssignedFalse").addEventListener("click", function () {
            searchBooleanAcsBadgeAssigned = false;
            this.classList.add("active");
            document.getElementById("btnAssignedTrue").classList.remove("active");
        });

        document.getElementById("btnAssignedTrue").addEventListener("click", function () {
            searchBooleanAcsBadgeAssigned = true;
            this.classList.add("active");
            document.getElementById("btnAssignedFalse").classList.remove("active");
        });
        activeDragBootbox();

    });
}

// filter Badge Active  => boolean
function onSearchAcsUserBadgeActive(th, name_column) {

    let class_danger = "btn btn-danger";
    let class_success = "btn btn-success";
    if (searchBooleanAcsUserBadgeActive != null) {
        if (searchBooleanAcsUserBadgeActive === true) {
            class_success += " active";
        } else if (searchBooleanAcsUserBadgeActive === false) {
            class_danger += " active";
        }
    }




    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `

       


            <div class="div-body-dialog-bootbox" style="text-align: center;">
                <p style="font-weight: bold;">Badge Attivato</p>
                <div class="bootbox-boolean-sticky">
                    <button id="btnActiveFalse" class="${class_danger}">
                        <img src="img/dashboard/access_ko.png" style="width: 30px;">
                    </button>
                    <button id="btnActiveTrue" class="${class_success}">
                        <img src="img/dashboard/access_ok.png" style="width: 30px;">
                    </button>
                </div>
            </div>
        `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    searchBooleanAcsUserBadgeActive = null;
                    stickyTable.managerValueFilter(null, th, 'boolean');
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
                    stickyTable.managerValueFilter(searchBooleanAcsUserBadgeActive, th, 'boolean');
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {


        document.getElementById("btnActiveFalse").addEventListener("click", function () {
            searchBooleanAcsUserBadgeActive = false;
            this.classList.add("active");
            document.getElementById("btnActiveTrue").classList.remove("active");
        });

        document.getElementById("btnActiveTrue").addEventListener("click", function () {
            searchBooleanAcsUserBadgeActive = true;
            this.classList.add("active");
            document.getElementById("btnActiveFalse").classList.remove("active");
        });
        activeDragBootbox();

    });
}

function onSearchTimeAdjustment(th, name_column) {

    commonField = new CommonField(name_column);
    const config = GetMessage(name_column);
   

    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: config , 


        buttons: {
            cancel: {
                label: bootBox_Remove_One,

                className: "btn-secondary",
                callback: function () {
                    SearchHideTooltip: true;
                    let selectedValue = null;
                    stickyTable.managerValueFilter(selectedValue, th, 'day_hour_min');
                    searchTextAcsUserBadgeRevalHours = selectedValue;
                    pagingPageNumber = 0
                    getNextPage();
                }
            },
            
            clear: {
                label: bootBox_Remove_All,
                className: "btn-danger",

                callback: function () {

                    
                }
            },
           
            confirm: {
                label: bootBox_Apply_One,
                className: "btn-primary",
                callback: function () {
                    let selected = bootBox_Apply_Selected;
                    var config = [];
                    var mapping = new Boolean(false);
                    config = commonField.splitTimeFromColumn(name_column); 
                    const configfield = commonField.SetMapField(th, config); 
                    GetPage(name_column);

                    

                   /*
                    let days = Number(document.getElementById("searchDays_Input_da").value);
                    let daysa = Number(document.getElementById("searchDays_Input_a").value);
                    let dayone = Number(document.getElementById("searchDays_Input").value);

                    if (daysa > 0) {

                        dayone = 0;
                        
                    }

                    

                    let hours = Number(document.getElementById("searchHours_Input-da").value);
                    let hoursa = Number(document.getElementById("searchHours_Input-a").value);
                    let hoursone = Number(document.getElementById("searchHours_Input").value);
                    

                    let minutes = Number(document.getElementById("searchMinutes_Input-da").value);
                    let minutesa = Number(document.getElementById("searchMinutes_Input-a").value);
                    let minutesone = Number(document.getElementById("searchMinutes_Input").value);

                    let totalMinutes = (days * 24 * 60) + (hours * 60) + minutes;
                    let totalMinutesa = (daysa * 24 * 60) + (hoursa * 60) + minutesa;
                    let totalMinuteone = (dayone * 24 * 60) + (hoursone * 60) + minutesone;

                  
                    
                    
                        if (selected == 'oRicerca Doppia') {
                           stickyTable.managerValueFilter(minuteone, th, 'day_hour_min');
                                                
                        }
                        else
                        {
                            if (totalMinuteone > 0) {
                                totalMinutes = totalMinuteone;

                            }


                            stickyTable.managerValueFilter(totalMinutes, totalMinutesa, th, 'day_hour_min');
                        }
                    
                  
                   

                    searchTextAcsUserBadgeRevalHours = totalMinutes;
                    searchTextAcsUserBadgeRevalHoursa = totalMinutesa;
                    searchTextAcsUserBadgeRevalHoursI = hoursa;
                    searchTextAcsUserBadgeRevalI = hoursone;



                    
                    searchTextAcsUserBadgeRevalStartHours = totalMinutes;
                    if (totalMinuteone > 0) {
                        searchTextAcsUserBadgeRevalStartHours = 0;
                    }
                    searchTextAcsUserBadgeRevalEndHours = totalMinutesa;
                    searchTextAcsUserBadgeRevalHours = null;
                    searchTxtAcsUserBadgeDateStart = null;
                    searchTxtAcsUserBadgeDateEnd = null;
                    searchTextAcsUserBadgeRevalHours = null;
                    
                    
                   
                    

                    if (selected = 'Ricerca Doppia') {

                        searchTextAcsUserBadgeRevalHours = totalMinuteone;
                        pagingPageNumber = 0;
                        getNextPage();

                    }
                    else {

                        if (totalMinutes > totalMinutesa) {
                            event.preventDefault();


                            onSearchTimeAdjustment(th, name_column);
                        }
                        else {

                            pagingPageNumber = 0;
                            getNextPage();
                        }
                    }
                    
                    */
                    

                    
                        
                    

                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchMinutes_Input");
        attachFocusAndEnter("searchHours_Input");
        attachFocusAndEnter("searchDays_Input_da");
        attachFocusAndEnter("searchDays_Input");


        var val = 0;
        showForm(1);

        for (let i = 0; i < LoadPage.length; i++) {

            
            if (i % 2 === 0) { val = LoadPage[i]; }
            

            else {
            let idobj= LoadPage[i];
                stateSingle = window.nullify(val);
                if (stateSingle == true) {
                    document.getElementById(idobj).value = Number(val);
                    if (i > 5) {
                        showForm(2);
                        
                    }
                    

                }
        };





        }
        
        /*

        // Se esiste un valore salvato, suddividerlo nei rispettivi campi
        
        if (searchTextAcsUserBadgeRevalStartHours && searchTextAcsUserBadgeRevalStartHours > 0 || searchTextAcsUserBadgeRevalEndHours && searchTextAcsUserBadgeRevalEndHours > 0
            && searchTextAcsUserBadgeRevalHours == 0 || searchTextAcsUserBadgeRevalHours > 0
        ) {

            document.getElementById("searchDays_Input").value = searchTextAcsUserBadgeRevalStartHours;
        }

            
            let totalMinutes = searchTextAcsUserBadgeRevalStartHours;
            let days = Math.floor(totalMinutes / (24 * 60));

            let totalMinutesone = searchTextAcsUserBadgeRevalHours;
            let dayone = Math.floor(totalMinutesone / (24 * 60));

            let totalMinutesa = searchTextAcsUserBadgeRevalHoursa;
            let daysa = Math.floor(totalMinutesa / (24 * 60));

            totalMinutes -= days * 24 * 60;
            totalMinutesa -= daysa * 24 * 60;

            let hours = Math.floor(totalMinutes / 60);
           

            let minutes = totalMinutes % 60;
            let minutesone = totalMinutesone % 60;
            let minutesa = totalMinutesa % 60;

            let hoursa = searchTextAcsUserBadgeRevalHoursI;
            let hoursone = searchTextAcsUserBadgeRevalI;


           

            document.getElementById("searchDays_Input_da").value = days;
            document.getElementById("searchDays_Input_a").value = daysa;
            document.getElementById("searchDays_Input").value = dayone;

            document.getElementById("searchHours_Input-da").value = hours;
            document.getElementById("searchHours_Input-a").value = hoursa;
            document.getElementById("searchHours_Input").value = hoursone;

            document.getElementById("searchMinutes_Input-da").value = minutes;
            document.getElementById("searchMinutes_Input-a").value = minutesa;
            document.getElementById("searchMinutes_Input").value = minutesone;

            
            if (dayone==0) {

                Form1.style.display = "none";
                Form2.style.display = "block";
            }

        }
        */
        activeDragBootbox();

    });
}
window.nullify = function (data) {
    return (isNumeric(data));
}

function isNumeric(value) {
    return /^-?\d+$/.test(value);
}
function GetMessage(name_column) {
    var config = [];

   

    config = commonField.splitTimeFromColumn(name_column);

    

    for (var i = 0; i < config.length; i++) {
        if (i == 0) {
            form = config[i];
            return form;
        }


    }

   
}

function GetPage(name_column) {

    var myArray = [];
    var myArray = [];
    LoadPage = [];

    config = commonField.splitTimeFromColumn(name_column); 

    for (var i = 0; i < config.length; i++) {
        if (i == 1) {
            let form = config[i];
            myArray = form.split(",");

            var x = document.getElementById(form);

            for (var j = 0; j < myArray.length; j++) {

                let form = myArray[j];
                var x = document.getElementById(form);

                if (x !== null)   {

                for (var i = 0; i < x.length; i++) {

                    
                        if (x.elements[i].getAttribute('type') == 'number') {
                            
                            idobj = x.elements[i].id;
                            let valobj = document.getElementById(idobj).value;
                            
                            LoadPage.push(document.getElementById(idobj).value, idobj);
                                              
                    }

                }

            }
           

            

                



            }
        }
    }

}


// filter START Rapp   => date  
function onSearchAcsBadgeStartDate(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="text" id="searchTxtAcsUserBadgeDateStart_Input"
                    value="${searchTxtAcsUserBadgeDateStart || ''}"  
                    placeholder="gg/MM/yyyy"
                    class="form-control"/>
            </div>
        `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    let selectedValue = null;
                    stickyTable.managerValueFilter(selectedValue, th, "date");
                    searchTxtAcsUserBadgeDateStart = selectedValue;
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
                    let selectedValue = document.getElementById("searchTxtAcsUserBadgeDateStart_Input").value || null;
                    stickyTable.managerValueFilter(selectedValue, th, "date");
                    searchTxtAcsUserBadgeDateStart = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        $("#searchTxtAcsUserBadgeDateStart_Input").datepicker({
            format: dateFormatNumericString,
            language: datePickerLanguage,
            autoclose: true,
            todayHighlight: true,
            toggleActive: false
        });

        // Mostra il datepicker quando si clicca sull'input
        $("#searchTxtAcsUserBadgeDateStart_Input").click(function () {
            $(this).datepicker("show");
        });

        attachFocusAndEnter("searchTxtAcsUserBadgeDateStart_Input");
        activeDragBootbox();
    });
}

// filter END Rapp   => date  
function onSearchAcsBadgeEndDate(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="text" id="searchTxtAcsUserBadgeDateEnd_Input"
                    value="${searchTxtAcsUserBadgeDateEnd || ''}"  
                    placeholder="gg/MM/yyyy"
                    class="form-control"/>
            </div>
        `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    let selectedValue = null;
                    stickyTable.managerValueFilter(selectedValue, th, "date");
                    searchTxtAcsUserBadgeDateEnd = selectedValue;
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
                    let selectedValue = document.getElementById("searchTxtAcsUserBadgeDateEnd_Input").value || null;
                    stickyTable.managerValueFilter(selectedValue, th, "date");
                    searchTxtAcsUserBadgeDateEnd = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        $("#searchTxtAcsUserBadgeDateEnd_Input").datepicker({
            format: dateFormatNumericString,
            language: datePickerLanguage,
            autoclose: true,
            todayHighlight: true,
            toggleActive: false
        });

        // Mostra il datepicker quando si clicca sull'input
        $("#searchTxtAcsUserBadgeDateEnd_Input").click(function () {
            $(this).datepicker("show");
        });

        // Imposta subito il focus sull'input
        attachFocusAndEnter("searchTxtAcsUserBadgeDateEnd_Input");
        activeDragBootbox();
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

        // $("#numRecTotale").text(result.length + "/" + result[0].TotalCount);
        /*  AGGIUNGE INPUT NUMBER PER CONTATORE  */

        var targetElement = document.getElementById("numRecTotale");

        if (targetElement && !document.getElementById("inputNumRecTotale")) {
            // Crea l'input text
            var inputElement = document.createElement("input");
            inputElement.id = 'inputNumRecTotale'
            inputElement.type = "number";
            inputElement.className = "formInput";
            inputElement.style.width = '50px';
            inputElement.value = result.List.length; // Usa la variabile di ambiente
            inputElement.onchange = newGet;

            // Inserisci l'input PRIMA di numRecTotale
            targetElement.parentNode.insertBefore(inputElement, targetElement);
        }
        // $("#numRecTotale").text(result.length + "/" + result[0].TotalCount);

        $("#numRecTotale").text("/" + result._TotalCount);
    }


    items = result.List;

    $.each(items, function (index, value) {

        // value.AcsUserBadgeRevalHours = formatTimeFromMinutes(value.AcsUserBadgeRevalHours);
        value['HtmlAcsUserBadgeRevalHours'] = formatTimeFromMinutes(value.AcsUserBadgeRevalHours);

        // value.AcsBadgeAssigned = formatBooleanImg(value.AcsBadgeAssigned);
        // value.AcsUserBadgeActive = formatBooleanImg(value.AcsUserBadgeActive);
        value['AcsBadgeAssignedImg'] = formatBooleanImgSrc(value.AcsBadgeAssigned);
        value['AcsUserBadgeActiveImg'] = formatBooleanImgSrc(value.AcsUserBadgeActive);


    });

    

    if (typeof result == "undefined") {

        // updatePaging(0, 0, items, onSelectionChanged, buildVmEval);
        updatePagingFilterTable(0, 0, items, onSelectionChanged, buildVmEval, nameUniqueTable);

    }
    else {
        if (pagingPageNumber > result._TotalPages)
            pagingPageNumber--;

        //updatePaging(result[0].TotalCount, result[0].TotalPages, items, onSelectionChanged, buildVmEval);
        updatePagingFilterTable(result._TotalCount, result._TotalPages, items, onSelectionChanged, buildVmEval, nameUniqueTable);

        $("[name='layout_paging']").addClass("orizontal");
    }

    if (getParam("id")) {
        setFirstItem();
    }
}
function formatBooleanImgSrc(value) {
    return value ? "img/dashboard/access_ok.png" : "img/dashboard/access_ko.png";
}
function getNextPage() {

    pagingPageNumber++;
    var obj = mappingAcsKeyForSearch()
    _api("GetObjObj", "AcsBadge", "AcsBadgeFilterGet", obj, getItem);
}

function getPrevPage() {

    pagingPageNumber--;
    var obj = mappingAcsKeyForSearch()

    _api("GetObjObj", "AcsBadge", "AcsBadgeFilterGet", obj, getItem);
}

function checkBadge(acsBadgeCode, acsBadgeSN, continueCheck) {
    var currID = selectedID() == null ? 0 : selectedID();
    _api("GetInt", "AcsBadge", "AcsBadgeExists", currID + '/' + safeParam(acsBadgeCode) + "/" + safeParam(acsBadgeSN), continueCheck);
}

function getAcsBadgeType(result) {
    AcsBadgeType = result;

}
// DEACTIVATED
function dataGetAcsBadgeType() {
    // _api("GetList", "AcsBadgeType", "AcsBadgeTypeGet", "0//0/0", getAcsBadgeType);
}

//DEACTIVATED
function DataGetAcsBadgeClassification() {
    // _api("getList", "AcsBadgeClassification", "AcsBadgeClassificationGet", "0/NULL/0/0", getDataGetAcsBadgeClassification);
}
function getDataGetAcsBadgeClassification(result) {
    // result = result.filter(function (x) { return x.Managed && x.AcsBadgeClassificationID > 0 });
    // allAcsBadgeClassification = result;
    // allAcsBadgeClassification2 = result;
}

function setFirstItem() {
    pagingViewModel.select(0, pagingViewModel.items[0]);
    if (searchTextAcsBadgeID != 0) $("#searchTextAcsBadgeID_Reset").css("display", "inline");
}



$(document).ready(function () {

    if (importEnable == "True")
        $('#divImport').show();
    else
        $('#divImport').hide();

    // dataGetAcsBadgeType();
    // DataGetAcsBadgeClassification(); // DEACTIVATED

    // Inizializzazione // tab
    stickyTable = new StickyTable('tblData', nameUniqueTable)
    dataGetAcsUserTenant();

    


    ko.observable.fn.formattedTime = function () {
        let self = this;
        return ko.pureComputed(function () {
            let totMins = parseInt(self(), 10);
            if (isNaN(totMins) || totMins <= 0) return "00/00:00";
            return formatTimeFromMinutes(totMins);
        });
    };


    $(document).ajaxStop(function () {
        searchTextAcsBadgeID = getParam("id") ? getParam("id") : 0;

        $(this).unbind("ajaxStop");

        buildVmEval = "self.selectedAcsBadgeTypeID = ko.observable();" +
            "self.selectedAcsTenantID = ko.observable(); ";
        // "self.AcsBadgeType = ko.observableArray(" + JSON.stringify(AcsBadgeType) + "); " + 
        // "self.BadgeCode2Enabled = ko.observable(false);" +
        //   "self.selectedAcsBadgeClassificationID = ko.observable(); "+
        // "self.allAcsBadgeClassification = ko.observableArray(" + JSON.stringify(allAcsBadgeClassification) + ");"; allAcsBadgeClassification

        pagingPageSize = pageSize;
        getNextPage();

        setDefaultFocus();

        // Attiva zona-filtro
        initFilterPanel(filterConfig, 'filterPanel');

        // inizializza 

        if (getParam("id") === null) {
            $(document).ajaxStop(function () {
                $(this).unbind("ajaxStop");
                setNewItemMode();

            });
        }

    });

    if (!String.prototype.format) {
        String.prototype.format = function () {
            var args = arguments;
            return this.replace(/{(\d+)}/g, function (match, number) {
                return typeof args[number] != 'undefined'
                    ? args[number]
                    : match
                    ;
            });
        };
    }

    // temporaneo: nascondo i pulsanti se non si è amministratore.
    // dopo l'importazione automatica delle chiavi con la PML,
    // questo pulsanti verranno completamente rimossi

});

function uploadDealcsv() { };
var csvdata;
/*------ Method for read uploded csv file ------*/
uploadDealcsv.prototype.getCsv = function (e) {

    let input = document.getElementById('dealCsv');
    input.addEventListener('change', function () {

        if (this.files && this.files[0]) {

            var myFile = this.files[0];

            var reader = new FileReader();

            reader.addEventListener('load', function (e) {

                csvdata = e.target.result;


            });
            reader.readAsDataURL(myFile);
            //reader.readAsBinaryString(myFile);
        }
    });



}

function successUpload(result) {
    $('#loading').modal('hide');
    if (result == -1) {
        bootbox.alert("§§MSG/TIMEOUT");
    }
    else if (result.Code == -1) {
        bootbox.alert("§§MSG/NUMBER_RANGE");
    }
    else if (result.Code == -2) {
        bootbox.alert("§§MSG/CSV_FORMAT");
    }
    else if (result.Code == 0) {
        bootbox.alert({
            message: "§§MSG/SUCCESS",
            callback: function () {
                location.reload(true);
            }
        });

    }
    else {
        // alert("Error at row " + result.Code + ", ColumnName " + result.Message + ", Value "+ result.Value)
        bootbox.alert("§§MSG/CSV_ERROR".format(result.Code, result.Message, result.Value));
    }
    // location.reload();

}

var parseCsv = new uploadDealcsv();
parseCsv.getCsv();

function btnImportClick() {
    $('#modalCsv').modal('show');
}

var readBadgeInProgress = false;
var typedKeys = "";
var readingCardText = "§§MSG/READER_WAIT";
var checkmarkHtml = '<img src="img/checkmarkBig.png" class="fadeIn" style="height:50px"></img>';

$(document).on('click', '#imgReadCard', function () {

    if (readBadgeInProgress)
        return;

    startCardReading();

    var dialog = '<table border="0" class="" style="width:100%">' +
        '<tr>' +
        '<td style="text-align:center">' +
        '<img src="img/card-reader.png" id="imgReadCard" style="width:70%;vertical-align:middle" />' +
        '</td>' +
        '</tr>' +
        '<tr style="line-height:400%" >' +
        '<td id="lblReaderInfo" style="text-align:center">' +
        readingCardText +
        '</td>' +
        '</tr>' +
        '</table>';

    var dialog = bootbox.dialog({
        title: '§§MSG/READER_TITLE',
        message: dialog,
        //size: 'small',
        buttons: {
            cancel: {
                label: '§§BTN/CANCEL',
                className: 'btn-default',
                callback: function () {
                    stopCardReading();
                }
            }
        },
        onEscape: function () {
            stopCardReading();
        }
    });
});


$(document).on('input', '#txtAcsBadgeCode', function () {
    // se nella textbox viene scritto un numero che sembra generato dal lettore lo cancello
    // perché va convertito in esadecimale e non preso così com'è
    var badgeCode = $("#txtAcsBadgeCode")[0].value;

    if (badgeCode.length == 10 && /^[0-9]+$/.test(badgeCode) && badgeCode.substring(0, 2) == "00") {
        $("#txtAcsBadgeCode")[0].value = "";
        $.alert("§§MSG/READER_INVALID_CODE");
    }
});

function startCardReading() {
    typedKeys = "";
    readBadgeInProgress = true;
    $("#lblReaderInfo").text(readingCardText);
}

function stopCardReading() {
    readBadgeInProgress = false;
}


window.onblur = function () {
    if (readBadgeInProgress)
        $("#lblReaderInfo").html('<div style="color:red">§§MSG/READER_BLUR</div>');
};

window.onfocus = function () {
    if (readBadgeInProgress)
        $("#lblReaderInfo").text(readingCardText);
};


$(document).keypress(function (e) {
    //esempio codice: 0011658943

    var badgeCode = "";

    if (!readBadgeInProgress)
        return;

    typedKeys += String.fromCharCode(e.which);

    if (typedKeys.length != 10)
        return;

    stopCardReading();

    if (!/^[0-9]+$/.test(typedKeys)) {
        $("#lblReaderInfo").html('<div style="color:red">§§MSG/READER_WRONG_CHARS</div>');
        setTimeout(function () { startCardReading() }, 4000);
    }
    else {
        var intVal = parseInt(typedKeys);

        if (intVal > 16777215) { //verifico che sia a 24 bit
            $("#lblReaderInfo").html('<div style="color:red">§§MSG/READER_WRONG_FORMAT</div>');
            setTimeout(function () { startCardReading() }, 4000);
            return;
        }

        $("#lblReaderInfo").html(checkmarkHtml);
        setTimeout(function () { bootbox.hideAll() }, 1000);
        badgeCode = intVal.toString(16).padStart(8, '0').toUpperCase();
        $("#txtAcsBadgeCode")[0].value = badgeCode;
        setDefaultFocus();
    }
});

$(document).on('click', '#btnSendCsv', function () {
    if (importEnable == "True") {
        if (csvdata != null) _api("GetObjObj", "AcsBadge", "AcsBadgeCSVUpload", getBase64Data(csvdata), successUpload);
        $('#modalCsv').modal('hide');
        $('#loading').modal('show');
    }

});


function formatTimeFromMinutes(totMins) {
    var mins = totMins % 60;
    var hours = Math.floor(totMins / 60) % 24;
    var days = Math.floor(totMins / (60 * 24));

    mins = isNaN(mins) ? 0 : mins;
    hours = isNaN(hours) ? 0 : hours;
    days = isNaN(days) ? 0 : days;

    var formattedDays = days.toString().padStart(2, "0");
    var formattedHours = hours.toString().padStart(2, "0");
    var formattedMins = mins.toString().padStart(2, "0");

    return `<span style="font-size:1.2em;">${formattedDays}/${formattedHours}:${formattedMins}</span>`;
}


function formatBooleanImg(value) {
    if (value == true) {
        return "<img src='img/dashboard/access_ok.png' style='width: 20px;'>";
    } else if (value == false) {
        return "<img src='img/dashboard/access_ko.png' style='width: 20px;'>";
    } else {
        return "";
    }
}

/*
var searchTextAcsBadgeID = 0;
var searchTextAcsBadgeCode = null
var searchTextAcsBadgeCode2 = null;
var searchTextAcsBadgeSN = null;
var searchTextAcsBadgeTypeName = null;
var searchTextAcsBadgeClassification = null;
*/

// Api lookup Tenant active - Gender-type
function dataGetAcsUserTenant() {
    _api("getList", "Tenant", "TenantGet", "0/NULL/0/0", getTenant);
}
function getTenant(result) {
    tenants = _vars.Tenants;
}

/*  Funzioni che mappano le liste per select e checbox */
function reduceSelect(type) {
    return tenants.map(tenant => ({
        text: tenant.TenantName,
        value: tenant.TenantID
    }));
}

// VARIABILE DI CONFIGUARZIONE
const filterConfig = [
    {
        field: "id",
        label: "§§TBL/ID",
        order: "AcsBadgeID",
        get filter_value() { return searchTextAcsBadgeID; },
        set filter_value(value) { return searchTextAcsBadgeID = value; },

        type: "number",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro ID: ${value}`)
    },
    {
        field: "code",
        label: "§§TBL/CODE",
        order: "AcsBadgeCode",
        get filter_value() { return searchTextAcsBadgeCode; },
        set filter_value(value) { return searchTextAcsBadgeCode = value; },
        type: "text",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro Badge Code: ${value}`)
    },
    {
        field: "sn",
        label: "§§TBL/SN",
        order: "AcsBadgeSN",
        get filter_value() { return searchTextAcsBadgeSN; },
        set filter_value(value) { return searchTextAcsBadgeSN = value; },
        type: "text",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro Etichetta: ${value}`)
    },

    {
        field: "tenant",
        label: "§§TBL/TENANT",
        order: "TenantName",
        get filter_value() { return searchTextAcsTenant; },
        set filter_value(value) { return searchTextAcsTenant = value; },

        type: "checkbox",

        include: true,
        get filterOptions() { return reduceSelect(tenants); },
        funzioneCallback: (value) => console.log(`Filtro TenantName: ${value}`)
    },
    {
        field: "assigned",
        label: "§§TBL/ASSIGNED",
        order: "AcsBadgeAssigned",
        get filter_value() { return searchBooleanAcsBadgeAssigned; },
        set filter_value(value) { return searchBooleanAcsBadgeAssigned = value; },
        type: "boolean",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro BadgeAssigned: ${value}`)
    },
    {
        field: "active",
        label: "§§TBL/ACTIVE",
        order: "AcsUserBadgeActive",
        get filter_value() { return searchBooleanAcsUserBadgeActive; },
        set filter_value(value) { return searchBooleanAcsUserBadgeActive = value; },
        type: "boolean",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro BadgeActive: ${value}`)
    },
    {
        field: "revalHours",
        label: "§§TBL/REVAL_HOURS",
        order: "AcsUserBadgeRevalHours",
        get filter_value() { return searchTextAcsUserBadgeRevalHours; },
        set filter_value(value) { return searchTextAcsUserBadgeRevalHours = value; },

        type: "day_hour_min",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro Reval Hours: ${value}`)
    },
    {
        field: "startDate",
        label: "§§TBL/START_DATE",
        order: "AcsUserBadgeDateStart",
        get filter_value() { return searchTxtAcsUserBadgeDateStart; },
        set filter_value(value) { return searchTxtAcsUserBadgeDateStart = value; },

        type: "date",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro StartDate: ${value}`)
    },
    {
        field: "endDate",
        label: "§§TBL/END_DATE",
        order: "AcsUserBadgeDateEnd",
        get filter_value() { return searchTxtAcsUserBadgeDateEnd; },
        set filter_value(value) { return searchTxtAcsUserBadgeDateEnd = value; },

        type: "date",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro EndDate: ${value}`)
    },
];


// Rendering view column  funzione aspx
function SetPresetViewTable(elements, data) {

    if (!loadPresetScheduled) {
        loadPresetScheduled = true;
        // Usa ko.tasks.schedule per eseguire la funzione dopo che tutti i binding sono completati.
        ko.tasks.schedule(function () {
            usrCfgGet('AccessControlKey.aspx', function (result) {
                this.presetFilter = result;
                if (presetFilter != null) {
                    var container = document.querySelector(".table-test");

                    if (container) {
                        container.style.visibility = "hidden";
                    }
                    let val = presetFilter.filter(x => x.UserCfgKeyName == nameFilterDB);
                    let hide = false;
                    if (val != null && val.length > 0) {
                        var userConfig = val[0].UserCfgValue;
                        Object.keys(userConfig).forEach(key => {
                            // Se il valore è false, aggiornare il checkbox e generare l'evento change
                            if (!userConfig[key]) {
                                hide = true;
                                let checkbox = document.getElementById(key);
                                if (checkbox) {
                                    $("#" + key).prop("checked", false);
                                    checkbox.dispatchEvent(new Event('change'));
                                }
                            }
                        });
                    }
                    if (hide) {
                        document.querySelector(".fa-eye").classList.add("hide-icon-eye");
                    } else {
                        document.querySelector(".fa-eye").classList.remove("hide-icon-eye");
                    }

                    // Una volta terminato l'update, ripristina la visibilità (questo genera un unico reflow)
                    if (container) {
                        container.style.visibility = "visible";
                    }
                }
                // Resetta il flag in modo da permettere chiamate future se l'array cambia.
                loadPresetScheduled = false;
            });
            loadPresetScheduled = false;
        });
    }
}

function SavePresetViewTable() {

    const checkboxes = document.querySelectorAll('.filter-row-section-1 input[type="checkbox"]');
    const checkboxData = {};

    checkboxes.forEach(checkbox => {
        checkboxData[checkbox.id] = checkbox.checked;
    });

    const jsonString = JSON.stringify(checkboxData);

    usrCfgSetAllProps('AccessControlKey.aspx', nameFilterDB, jsonString, function (result) {
        //console.log(result); // Stampalo per verificare il risultato
        if (result < 0) {
            console.error('Error on save selection.')
        }
    });
}

/*  Apertura filtro  */
function openFilterTable() {
    const df = document.getElementById('filterTable_badge');
    df.classList.toggle('show-filter');
}

/*  Funzione di inizializzazione del filtro  */ // tab
function initFilterPanel(config, idFilterPanel) {
    stickyTable.initFilterPanel(config, idFilterPanel);
}

/*  GESTISCE HIDDEN COLUMN CON CHECBOX NEI FILTRI */  // tab
function toogleColumn(e) {
    stickyTable.toogleColumn("badge-", 'filterPanel', e);
    //SavePresetViewTable();
}

/*  TOOGLE ASC-DESC  */ // tab
function toggleDescAsc(event) {
    stickyTable.toggleDescAsc(event);
    var obj = mappingAcsKeyForSearch()
    _api("GetObjObj", "AcsBadge", "AcsBadgeFilterGet", obj, getItem);
}

function newGet(e) {
    let value = parseInt(e.target.value);

    if (isNaN(value) || value < 1) {
        e.target.value = 1;
        value = 1;
    } else if (value > 100) {
        $.alert(msgAlertElementsOnTable, { type: 'warning', closeTime: 3000 });

    }
    e.target.blur();
    e.target.focus();
    pagingPageNumber = 0;
    pagingPageSize = value;
    //LoadPresetViewTable();
    getNextPage();
}

// MAPPATURA PER filtro query
function mappingAcsKeyForSearch() {

    // Array - Checkbox
    var searchTenant = searchTextAcsTenant ? tenants
        .filter(element => searchTextAcsTenant.includes(element.TenantID))
        .map(element => element.TenantID) : null;
    var searchTenantIds = [];
    if (searchTenant) {
        searchTenantIds = searchTenant;
    }

    // Aggiunta per evitare probelmi con la query nel db che torna 0 elem
    if (searchTextAcsBadgeID == 0)
        searchTextAcsBadgeID = null;

    // ORDER
    // console.log(stickyTable.orderTableX)
    let prop_order = order_prop = null;

    if (stickyTable.orderTableX != null) {
        prop_order = stickyTable.orderTableX.split('-');
        order_prop = filterConfig.filter(x => x.field == prop_order[1]);
    }

    var item = {
        AcsBadgeID: mapIdObj(searchTextAcsBadgeID),
        AcsBadgeCode: searchTextAcsBadgeCode,
        AcsBadgeSN: searchTextAcsBadgeSN,
        AcsBadgeAssigned: searchBooleanAcsBadgeAssigned,
        AcsUserBadgeActive: searchBooleanAcsUserBadgeActive,
        TenantIDs: searchTenant,
        AcsUserBadgeDateStart: searchTxtAcsUserBadgeDateStart,
        AcsUserBadgeDateEnd: searchTxtAcsUserBadgeDateEnd,
        AcsUserBadgeRevalStartHours: searchTextAcsUserBadgeRevalStartHours ? searchTextAcsUserBadgeRevalStartHours : null, // in minuti
        AcsUserBadgeRevalEndHours: searchTextAcsUserBadgeRevalEndHours ? searchTextAcsUserBadgeRevalEndHours : null, // in minuti
        AcsUserBadgeRevalHours: searchTextAcsUserBadgeRevalHours ? searchTextAcsUserBadgeRevalHours : null,
        OrderByField: order_prop ? order_prop[0].order : null,// "AcsUserID", //ok
        OrderByDir: prop_order ? prop_order[2] : null, //"desc" //ok
        PageNumber: pagingPageNumber, //ok
        PageSize: pagingPageSize  //ok

    }
    return item;
}

function mapIdObj(obj) {
    return obj != 0 ? obj : null;
}
function myFunction() {
    
    var checkBox = document.getElementById("myCheck");
    var text = document.getElementById("text");
    if (checkBox.checked == true) {
        text.style.display = "block";
        text.innerHTML = 'Range doppio';
        document.getElementById("searchDays_Input_da").value = "";
        document.getElementById("searchDays_Input_a").value = "";
        document.getElementById("searchHours_Input-da").value = "";
        document.getElementById("searchHours_Input-a").value = "";
        document.getElementById("searchMinutes_Input-da").value = "";
        document.getElementById("searchMinutes_Input-a").value = "";
        
        showForm(2);
    } else {

        text.innerHTML = 'Range Singolo ';
        document.getElementById("searchDays_Input").value = "";
        document.getElementById("searchMinutes_Input").value = "";
        document.getElementById("searchHours_Input").value = "";
        
        showForm(1);
    }
}
function showForm(x) {
    if (x == 1) { /* Check what form should be shown */
        Form1.style.display = "block";
        Form2.style.display = "none";
        
    } else if (x == 2) {
        Form1.style.display = "none";
        Form2.style.display = "block";
             
       

    }
}

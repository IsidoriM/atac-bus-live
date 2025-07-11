var items;
var icons;
var buildVmEval;

var stickyTable = null;
var loadPresetScheduled = false;
var presetFilter = null;

const nameFilterDB = 'TableColumns_AcsAssigment';
const nameUniqueTable = 'AccessControlAssignment1';

var searchTextAcsUserLastName, searchTextAcsUserName, searchTextAcsUserBadgeCode,
    searchTextAcsUserBadgeSN, searchTextAcsUserFiscalCode,
    searchTextAcsUserBadgeTenant, searchTxtAcsUserBadgeDateStart,
    searchTxtAcsUserBadgeDateEnd, searchBooleanAcsUserBadgeActive = null;
 
var pageSize = 15;
var imgOk = false;

var searchTextAcsBadgeCode2 = null;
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




 

// filter LastName   => string
function onSearchAssignmentLastName(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="text" id="searchTextAcsUserLastName_Input" value="${searchTextAcsUserLastName || ''}" class="form-control"/>
            </div>
        `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    let selectedValue = null;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextAcsUserLastName = selectedValue;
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
                    let selectedValue = document.getElementById("searchTextAcsUserLastName_Input").value;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextAcsUserLastName = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextAcsUserLastName_Input");
        activeDragBootbox();

    });
}

// filter Name   => string
function onSearchAssignmentName(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="text" id="searchTextAcsUserName_Input" value="${searchTextAcsUserName || ''}" class="form-control"/>
            </div>
        `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    let selectedValue = null;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextAcsUserName = selectedValue;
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
                    let selectedValue = document.getElementById("searchTextAcsUserName_Input").value;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextAcsUserName = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextAcsUserName_Input");
        activeDragBootbox();
    });
}

// filter CodFisc   => string
function onSearchAssignmentFiscalCode(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="text" id="searchTextAcsUserFiscalCode_Input" value="${searchTextAcsUserFiscalCode || ''}" class="form-control"/>
            </div>
        `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    let selectedValue = null;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextAcsUserFiscalCode = selectedValue;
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
                    let selectedValue = document.getElementById("searchTextAcsUserFiscalCode_Input").value;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextAcsUserFiscalCode = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextAcsUserFiscalCode_Input");
        activeDragBootbox();
    });
}

// filter Etichetta S/N   => string
function onSearchAssignmentSN(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="text" id="searchTextAcsUserBadgeSN_Input" value="${searchTextAcsUserBadgeSN || ''}" class="form-control"/>
            </div>
        `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    let selectedValue = null;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextAcsUserBadgeSN = selectedValue;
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
                    let selectedValue = document.getElementById("searchTextAcsUserBadgeSN_Input").value;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextAcsUserBadgeSN = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextAcsUserBadgeSN_Input");
        activeDragBootbox();
    });
}

// filter Badge Code   => string
function onSearchAssignmentBadgeCode(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="text" id="searchTextAcsUserBadgeCode_Input" value="${searchTextAcsUserBadgeCode || ''}" class="form-control"/>
            </div>
        `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    let selectedValue = null;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextAcsUserBadgeCode = selectedValue;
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
                    let selectedValue = document.getElementById("searchTextAcsUserBadgeCode_Input").value;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextAcsUserBadgeCode = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextAcsUserBadgeCode_Input");
        activeDragBootbox();
    });
}

// filter Unità terr / Tenant  => checkBox
function onSearchAssignmentTenant(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div>
                <div id="checkboxContainerT" class="div-body-dialog-bootbox">
                    ${reduceSelect(tenants).map(x => `
                        <div class="check-dialog-bootbox">
                            <input type="checkbox" id="${x.value}" value="${x.value}" 
                            ${(searchTextAcsUserBadgeTenant && searchTextAcsUserBadgeTenant.includes(x.value)) ? "checked" : ""}>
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

// filter Badge Active  => boolean
function onSearchAssignmentActive(th, name_column) {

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


// filter START Rapp   => date  
function onSearchAssignmentStartDate(th, name_column) {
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
function onSearchAssignmentEndDate(th, name_column) {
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


/*  Apertura filtro  */
function openFilterTable() {
    const df = document.getElementById('filterTable_assigment');
    df.classList.toggle('show-filter');
}

/*  Funzione di inizializzazione del filtro  */ // tab
function initFilterPanel(config, idFilterPanel) {
    stickyTable.initFilterPanel(config, idFilterPanel);
}



/*  Variabili da settare in pagina  */

const filterConfig = [
    {
        field: "lastname",
        label: "§§TBL/LASTNAME",
        order: "AcsUserLastName",
        get filter_value() { return searchTextAcsUserLastName; },
        set filter_value(value) { return searchTextAcsUserLastName = value; },
        type: "text",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro Cognome: ${value}`)
    },
    {
        field: "name",
        label: "§§TBL/NAME",
        order: "AcsUserName",
        get filter_value() { return searchTextAcsUserName; },
        set filter_value(value) { return searchTextAcsUserName = value; },
        type: "text",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro Nome: ${value}`)
    },
    {
        field: "codFIsc",
        label: "§§TBL/FISCAL_CODE",
        order: "AcsUserFiscalCode",
        get filter_value() { return searchTextAcsUserFiscalCode; },
        set filter_value(value) { return searchTextAcsUserFiscalCode = value; },
        type: "text",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro Nome: ${value}`)
    },
    {
        field: "tenant",
        label: "§§TBL/TENANT",
        order: "TenantName",
        get filter_value() { return searchTextAcsUserBadgeTenant; },
        set filter_value(value) { return searchTextAcsUserBadgeTenant = value; },
        type: "checkbox",
        include: true,
        get filterOptions() { return reduceSelect(tenants); },
        funzioneCallback: (value) => console.log(`Filtro TenantName: ${value}`)
    },
    {
        field: "badge",
        label: "§§TBL/BADGE_SN",
        order: "AcsBadgeSN",
        get filter_value() { return searchTextAcsUserBadgeSN; },
        set filter_value(value) { return searchTextAcsUserBadgeSN = value; },
        type: "text",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro Etichetta: ${value}`)
    },
    {
        field: "badgeCode",
        label: "§§TBL/BADGE_CODE",
        order: "AcsBadgeCode",
        get filter_value() { return searchTextAcsUserBadgeCode; },
        set filter_value(value) { return searchTextAcsUserBadgeCode = value; },
        type: "text",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro Marcatura/BadgeCOde: ${value}`)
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

 
 

/*  Funzione che mappa i tenant disponivbili */
function reduceSelect(type) {

    return tenants.map(tenant => ({
        text: tenant.TenantName,
        value: tenant.TenantID
    }));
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

    stickyTable.resetAllFilter(filterConfig, 'ass')
    pagingPageNumber = 0;
    getNextPage();
}


/*  TOOGLE ASC-DESC  */
function toggleDescAsc(event) {
    stickyTable.toggleDescAsc(event);
    var obj = mappingAssignmentForSearch()
    _api("GetObjObj", "AcsUserBadge", "AcsUserBadgeFilterGet", obj, getItem);
}



function ondblclickKey() {
    window.open("AccessControlKey.aspx?id=" + pagingViewModel.selected().AcsBadgeID, '_blank');
}

function getItem(result) {

    userBadges = result.List;
    if (userBadges.length == 0) {
        $.alert(msgItemNotFound, { type: 'info' });

        $("#numRecTotale").text("0/0");
    }
    else {
        $("#tblData")[0].style.visibility = "visible";
        $("#tdPaging")[0].style.visibility = "visible";
        $("#divEmpty")[0].style.visibility = "collapse";
        $("#divTotale")[0].style.visibility = "visible";

        /*  AGGIUNGE INPUT NUMBER PER CONTATORE  */

        var targetElement = document.getElementById("numRecTotale");

        if (targetElement && !document.getElementById("inputNumRecTotale")) {
            // Crea l'input text
            var inputElement = document.createElement("input");
            inputElement.id = 'inputNumRecTotale'
            inputElement.type = "number";
            inputElement.className = "formInput";
            inputElement.style.width = '70px';
            inputElement.style['text-align'] = 'end';
            inputElement.value = userBadges.length; // Usa la variabile di ambiente
            inputElement.onchange = newGet;

            // Inserisci l'input PRIMA di numRecTotale
            targetElement.parentNode.insertBefore(inputElement, targetElement);
        }
       // $("#numRecTotale").text(userBadges.length + "/" + userBadges[0].TotalCount);

        $("#numRecTotale").text("/" + result._TotalCount);
    }
    items = userBadges;

    items.forEach(function (item) {
        //item.AcsUserTenantName = tenants.find(t => t.TenantID == item.AcsUserTenantID).TenantName;
        //item.AcsBadgeTenantName = tenants.find(t => t.TenantID == item.AcsBadgeTenantID).TenantName;
        //item.TenantName = tenants.find(t => t.TenantID == item.AcsUserTenantID).TenantName;
        item['AcsUserBadgeActiveImg'] = formatBooleanImgSrc(item.AcsUserBadgeActive);

    });

    if (typeof userBadges == "undefined")
        updatePagingFilterTable(0, 0, items, onSelectionChanged, buildVmEval, nameUniqueTable);
    else {
        if (pagingPageNumber > result._TotalPages)
            pagingPageNumber--;
        updatePagingFilterTable(result._TotalCount, result._TotalPages, items, onSelectionChanged, buildVmEval, nameUniqueTable);
        $("[name='layout_paging']").addClass("orizontal");

    }
    const overlay = document.getElementById("overlay");
    overlay.setAttribute("hidden", true);
}

function formatBooleanImgSrc(value) {
    return value ? "img/dashboard/access_ok.png" : "img/dashboard/access_ko.png";
}

/*  RICARICA LA PAGINA CON L'INPUT NUMBER  numRecTotale */
function newGet(e) {
    let value = parseInt(e.target.value);

    if (isNaN(value) || value < 1) {
        e.target.value = 1;
        value = 1;
    } else if (value > 100) {
        $.alert('ATTENZIONE: Per non appesantire l\'esperienza utente si consiglia di non superare le 100 righe', { type: 'warning', closeTime: 3000 });

    }
    e.target.blur();
    e.target.focus();
    pagingPageNumber = 0;
    pagingPageSize = value;
    //LoadPresetViewTable();
    getNextPage();
}

/*  GESTISCE HIDDEN COLUMN CON CHECBOX NEI FILTRI */
function toogleColumn(e) {
    stickyTable.toogleColumn("ass-", 'filterPanel', e);
 
}

 
// Load view column
function LoadPresetViewTable() {
    usrCfgGet('AccessControlAssignment.aspx', function (result) {
        this.presetFilter = result;
    });
}

// Rendering view column  funzione aspx
function SetPresetViewTable(elements, data) {

    if (!loadPresetScheduled) {
        loadPresetScheduled = true;
        // Usa ko.tasks.schedule per eseguire la funzione dopo che tutti i binding sono completati.
        ko.tasks.schedule(function () {
            usrCfgGet('AccessControlAssignment.aspx', function (result) {
                this.presetFilter = result;

                if (presetFilter != null) {
                    // Supponiamo che l'intera area dell'aggiornamento (ad esempio, la tabella) sia contenuta in un elemento con id "tableContainer"
                    var container = document.querySelector(".table-test");

                    if (container) {
                        // Nascondi il container per evitare il flickering durante l'update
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

    usrCfgSetAllProps('AccessControlAssignment.aspx', nameFilterDB, jsonString, function (result) {
       // console.log(result); // Stampalo per verificare il risultato
        if (result < 0) {
            console.error('Error on save selection.')
        }
    });
}

function mappingAssignmentForSearch() {

    /*
    

var searchTextAcsUserLastName, searchTextAcsUserName, searchTextAcsUserBadgeCode,
    searchTextAcsUserBadgeSN, searchTextAcsUserFiscalCode,
    searchTextAcsUserBadgeTenant, searchTxtAcsUserBadgeDateStart,
    searchTxtAcsUserBadgeDateEnd, searchBooleanAcsUserBadgeActive = null;

    */

    // ORDER
    // console.log(stickyTable.orderTableX)
    let prop_order = order_prop = null;

    if (stickyTable.orderTableX != null) {
        prop_order = stickyTable.orderTableX.split('-');
        order_prop = filterConfig.filter(x => x.field == prop_order[1]);
    }


    var item = {
        AcsUserID: mapIdObj(null),
        AcsBadgeID: mapIdObj(null),
        AcsUserName: searchTextAcsUserName,
        AcsUserLastName: searchTextAcsUserLastName,
        AcsUserFiscalCode: searchTextAcsUserFiscalCode,
        AcsUserBadgeDateStart: searchTxtAcsUserBadgeDateStart,
        AcsUserBadgeDateEnd: searchTxtAcsUserBadgeDateEnd,
        AcsBadgeCode: searchTextAcsUserBadgeCode,
        AcsBadgeSN: searchTextAcsUserBadgeSN,
        AcsUserBadgeActive: searchBooleanAcsUserBadgeActive,
        TenantIDs: searchTextAcsUserBadgeTenant,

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


function getNextPage() {
    pagingPageNumber++;
    getUserBadgeData();   
}

function getPrevPage() {
    pagingPageNumber--;
    getUserBadgeData();
}

function getUserBadgeData() {

    var obj = mappingAssignmentForSearch()
    _api("GetObjObj", "AcsUserBadge", "AcsUserBadgeFilterGet", obj, getItem);

  //  _api("getList", "AcsUserBadge", "AcsUserBadgeAssignmentGet", "0/0/0/" + searchTextAcsUserName + "/" + searchTextAcsUserLastName +
  //      "/" + searchTextAcsUserFiscalCode + "/" + searchAcsUserTenantID + "/" + safeParam(searchTextAcsBadgeCode) + "/" + safeParam(searchTextAcsBadgeCode2) + "/" + searchTextAcsBadgeSN + "/" + searchAcsBadgeTenantID + "/" + pagingPageNumber + "/" + pagingPageSize, getItem);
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
        const overlay = document.getElementById("overlay");
        overlay.removeAttribute("hidden");
        stickyTable = new StickyTable('tblData', nameUniqueTable)
        buildVmEval = "";
        $(document).ajaxStop(function () {
            $(this).unbind("ajaxStop");
            pagingPageSize = pageSize;
            getDataInfo();

            // Attiva zona-filtro
            initFilterPanel(filterConfig, 'filterPanel');
             
        });
    });
});

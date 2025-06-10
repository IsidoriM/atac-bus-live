var items;
var icons;
var buildVmEval;

var stickyTable = null;
var loadPresetScheduled = false;
var presetFilter = null;

const nameFilterDB = 'TableColumns_AcsAssigment';
const nameUniqueTable = 'AccessControlAssignment1';

/*
 VARI FILTRI
 var searchTextAcsUserType, searchTextAcsTenant, searchAcsUserBirthPlace, searchAcsUserBirthDate,
    searchTxtAcsUserStartWorkDate, searchTxtAcsUserEndWorkDate,
    searchAcsUserGender, searchAcsUserNote, searchAcsUserEmail, searchTextAcsUserDocNum,
    searchAcsUserPhone, searchAcsUserIdentCode, searchTextAcsUserCompany,
    searchAcsUserOperUnit, searchAcsUserTerrCode = null; 

    VARIE LISTE
    var allAcsTenants = [];
    var allAcsUserType = [];
    var allAcsGender = [];
*/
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


/*  Apertura filtro  */
function openFilterTable() {
    //console.log(90);
    //initFilterPanel(filterConfig,'filterPanel');
    // filterTableTrDiv.show-filter
    const df = document.getElementById('filterTable_assigment');
    df.classList.toggle('show-filter');


}


/*  Variabili da settare in pagina  */

const filterConfig = [
    {
        field: "lastname",
        label: "Cognome",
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
        label: "Nome",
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
        label: "Codice fiscale",
        type: "text",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro codice fiscale: ${value}`)
    },
    {
        field: "ut",
        label: "Area Persone",
        type: "select",
        include: true,
        filterOptions: ()=> reduceSelect('ut-person'),
        funzioneCallback: (value) => console.log(`Filtro Area Persone: ${value}`)
    },
    {
        field: "badge",
        label: "Etichetta",
        type: "text",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro Etichetta: ${value}`)
    },
    {
        field: "badge-code",
        label: "Marcatura",
        type: "text",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro codice fiscale: ${value}`)
    },
    {
        field: "ut-keys",
        label: "Area Chiave",
        type: "multiselect",
        include: true,
        filterOptions: () => reduceSelect('ut-key'),
        funzioneCallback: (value) => console.log(`Filtro UT CHIAVE: ${value}`)
    }
    
];

 
/*  Funzione di inizializzazione del filtro  */
function initFilterPanel(config,idFilterPanel) {
    stickyTable.initFilterPanel(config, idFilterPanel);   

}

/*  Funzione che mappa i tenant disponivbili */
function reduceSelect(type) {
    console.log(type);

    return tenants.map(tenant => ({
        text: tenant.TenantName,
        value: tenant.TenantID
    }));
}
 
/*  TOOGLE ASC-DESC  */
function toggleDescAsc(event) {
    stickyTable.toggleDescAsc(event);
    // Mapping  add
   // chiamata add
}



function ondblclickKey() {
    window.open("AccessControlKey.aspx?id=" + pagingViewModel.selected().AcsBadgeID, '_blank');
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

        /*  AGGIUNGE INPUT NUMBER PER CONTATORE  */

        var targetElement = document.getElementById("numRecTotale");

        if (targetElement && !document.getElementById("inputNumRecTotale")) {
            // Crea l'input text
            var inputElement = document.createElement("input");
            inputElement.id = 'inputNumRecTotale'
            inputElement.type = "number";
            inputElement.className = "formInput";
            inputElement.style.width = '50px';
            inputElement.value = userBadges.length; // Usa la variabile di ambiente
            inputElement.onchange = newGet;

            // Inserisci l'input PRIMA di numRecTotale
            targetElement.parentNode.insertBefore(inputElement, targetElement);
        }
       // $("#numRecTotale").text(userBadges.length + "/" + userBadges[0].TotalCount);

        $("#numRecTotale").text("/" + userBadges[0].TotalCount);
    }
    items = userBadges;
    items.forEach(function (item) {
        item.AcsUserTenantName = tenants.find(t => t.TenantID == item.AcsUserTenantID).TenantName;
        item.AcsBadgeTenantName = tenants.find(t => t.TenantID == item.AcsBadgeTenantID).TenantName;

    });

    if (typeof userBadges[0] == "undefined")
        updatePagingFilterTable(0, 0, items, onSelectionChanged, buildVmEval, nameUniqueTable);
    else {
        if (pagingPageNumber > userBadges[0].TotalPages)
            pagingPageNumber--;
        updatePagingFilterTable(result[0].TotalCount, userBadges[0].TotalPages, items, onSelectionChanged, buildVmEval, nameUniqueTable);
        $("[name='layout_paging']").addClass("orizontal");

    }
    const overlay = document.getElementById("overlay");
     overlay.setAttribute("hidden", true);
}

/*  RICARICA LA PAGINA CON L'INPUT NUMBER  numRecTotale */
function newGet(e) {

    if (parseInt(e.target.value) > 100) {
        $.alert('ATTENZIONE' + ": Per non appesantire l'esperienza utente si consiglia di non superare le 100 righe", { type: 'info', closeTime: 3000 });

    }
    //  LoadPresetViewTable();
    pagingPageNumber = 0;
    pagingPageSize = e.target.value;;
    getDataInfo();
}

/*  GESTISCE HIDDEN COLUMN CON CHECBOX NEI FILTRI */
function toogleColumn(e) {
    stickyTable.toogleColumn("ass-", 'filterPanel', e);
 
}

/*  GESTISCE requestAnimationFrame a seconda del broswer */
window.requestAnimationFrame = window.requestAnimationFrame ||
    window.webkitRequestAnimationFrame ||
    window.mozRequestAnimationFrame ||
    function (callback) {
        return setTimeout(callback, 100 / 60);
    };


// Load view column
function LoadPresetViewTable() {
    //  console.log(9999)
    usrCfgGet('AccessControlAssignment.aspx', function (result) {
        this.presetFilter = result;
    });
}

// Rendering view column  funzione aspx
function SetPresetViewTable(elements, data) {
    // console.log(1111111)

    if (!loadPresetScheduled) {
        loadPresetScheduled = true;
        // Usa ko.tasks.schedule per eseguire la funzione dopo che tutti i binding sono completati.
        ko.tasks.schedule(function () {
            usrCfgGet('AccessControlAssignment.aspx', function (result) {
                this.presetFilter = result;
                //console.log(222222222)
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
        console.log(result); // Stampalo per verificare il risultato
        if (result < 0) {
            console.error('Error on save selection.')
        }
    });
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
        "/" + searchTextAcsUserFiscalCode + "/" + searchAcsUserTenantID + "/" + safeParam(searchTextAcsBadgeCode) + "/" + safeParam(searchTextAcsBadgeCode2) + "/" + searchTextAcsBadgeSN + "/" + searchAcsBadgeTenantID + "/" + pagingPageNumber + "/" + pagingPageSize, getItem);
}

function getDataInfo() {
    _api("getList", "Tenant", "TenantGet", "0/NULL/0/0", getTenant);

}
function getTenant(result) {
    tenants = result;
    console.log(tenants)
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
            console.log(pageSize)
            pagingPageSize = pageSize;
            getDataInfo();

            // Attiva zona-filtro
            initFilterPanel(filterConfig, 'filterPanel');
        });
    });
});

// CIMITERO
    /*

/*  Crea SELECT per filtro  * /
function createSelectFilter(item) {
    const inputElement = document.createElement('select');
    //inputElement.style.width = '100%';
    inputElement.required = true;

    const options = typeof item.filterOptions === 'function' ? item.filterOptions() : [];

    const placeholderOption = document.createElement('option');
    placeholderOption.value = "";
    placeholderOption.textContent = "Seleziona un'opzione ...";
    placeholderOption.style.color = 'grey';
    placeholderOption.selected = true;
    inputElement.appendChild(placeholderOption);

    options.forEach(opt => {
        const option = document.createElement('option');
        option.value = opt.value;
        option.textContent = opt.text;
        inputElement.appendChild(option);
    });
    inputElement.classList.add('formInput');

    return inputElement;
}

/*  Crea MULTI-SELECT/CHECKBOX per filtro  * /
function createMultiSelectFilter(item) {
    const inputElement = document.createElement('div');
    const options = typeof item.filterOptions === 'function' ? item.filterOptions() : item.filterOptions;

    options.forEach(opt => {
        const checkboxOption = document.createElement('input');
        checkboxOption.type = "checkbox";
        checkboxOption.value = opt.value;
        checkboxOption.classList.add('multiCheckbox');

        const optionLabel = document.createElement('label');
        optionLabel.appendChild(checkboxOption);
        optionLabel.appendChild(document.createTextNode(opt.text));

        checkboxOption.onchange = () => {
            const selectedValues = Array.from(inputElement.querySelectorAll('input:checked'))
                .map(cb => cb.value);
            item.funzioneCallback(selectedValues);
        };

        inputElement.appendChild(optionLabel);
    });

    inputElement.classList.add('tenant-check');
    inputElement.classList.add('formInput');

    return inputElement;
}

/*  Crea DATE FILTER per filtro  * /
function createDateFilter(item) {
    const wrapper = document.createElement('div');
    wrapper.style.display = "flex";
    wrapper.style.gap = '5px';

    const inputElement = document.createElement('input');
    inputElement.type = "date";
    inputElement.style.width = '80%';
    inputElement.classList.add('formInput');

    const vs_options = typeof item.filterOptions === 'function' ? item.filterOptions() :
        typeof item.filterOptions === 'object' ? item.filterOptions : [];

    const vsElement = document.createElement('select');
    vsElement.style.width = '20%';
    vsElement.classList.add('formInput');

    vs_options.forEach(opt => {
        const option = document.createElement('option');
        option.value = opt.value;
        option.textContent = opt.value;
        vsElement.appendChild(option);
    });

    vsElement.style.minWidth = '25px'
    wrapper.appendChild(vsElement);
    wrapper.appendChild(inputElement);
    vsElement.classList.add('formInput');
    inputElement.classList.add('formInput');

    return wrapper;
}

/*  Crea NUMBER per filtro  * /
function createNumberFilter(item) {
    const wrapper = document.createElement('div');
    wrapper.style.display = "flex";
    wrapper.style.gap = '5px';

    const inputElement = document.createElement('input');
    inputElement.type = "number";
    inputElement.style.width = '80%';
    inputElement.classList.add('formInput');

    const vs_options = typeof item.filterOptions === 'function' ? item.filterOptions() :
        typeof item.filterOptions === 'object' ? item.filterOptions : [];

    const vsElement = document.createElement('select');
    vsElement.style.width = '20%';
    vsElement.classList.add('formInput');

    vs_options.forEach(opt => {
        const option = document.createElement('option');
        option.value = opt.value;
        option.textContent = opt.value;
        vsElement.appendChild(option);
    });
    vsElement.style.minWidth = '25px'

    wrapper.appendChild(vsElement);
    wrapper.appendChild(inputElement);
    vsElement.classList.add('formInput');
    inputElement.classList.add('formInput');
    return wrapper;
}

    */
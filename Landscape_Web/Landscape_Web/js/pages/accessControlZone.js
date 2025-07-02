var items;
var icons;
var buildVmEval;
var pageSize = 10;
var imgOk = false;
var searchTextAcsGateGroupID = 0;
var AcsGateGroupLocation = "";
var deviceToUpdate = 0;
var deviceUpdated = 0;
var acsTimeToUpdate = 0;
var acsTimeUpdated = 0;


var tenants = null;
var searchTextAcsGateGroupName, searchTextAcsGateGroupTenant,
    searchTextAcsGateGroupLocationID,searchTextAcsGateGroupLocationName,
    searchTextAcsGateGroupRegionID, searchTextAcsGateGroupProvinceID,
    searchTextAcsGateGroupLocation, searchTextAcsGateGroupTenant, searchTextAcsGateGroupSite = null;

var sites, allBadgeRegions, allBadgeRegions2, allBadgeProvinces, allBadgeProvinces2 = null;



var stickyTable = null;
var loadPresetScheduled = false;
var presetFilter = null;

const nameFilterDB = 'TableColumns_AcsGateGroup';
const nameUniqueTable = 'AccessControlGateGroup1';

// VARIABILE DI CONFIGUARZIONE
const filterConfig = [
    {
        field: "id",
        label: "§§TBL/ID",
        order: "AcsGateGroupID",
        get filter_value() { return searchTextAcsGateGroupID; },
        set filter_value(value) { return searchTextAcsGateGroupID = value; },

        type: "number",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro ID: ${value}`)
    },
    {
        field: "name",
        label: "§§TBL/NAME",
        order: "AcsGateGroupName",
        get filter_value() { return searchTextAcsGateGroupName; },
        set filter_value(value) { return searchTextAcsGateGroupName = value; },
        type: "text",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro Name: ${value}`)
    },

    {
        field: "tenant",
        label: "§§TBL/TENANT",
        order: "TenantName",
        get filter_value() { return searchTextAcsGateGroupTenant; },
        set filter_value(value) { return searchTextAcsGateGroupTenant = value; },

        type: "checkbox",

        include: true,
        get filterOptions() { return reduceSelect(tenants); },
        funzioneCallback: (value) => console.log(`Filtro TenantName: ${value}`)
    }, 
    {
        field: "region",
        label: "§§TBL/REGION",
        order: "RegionID",
        get filter_value() { return searchTextAcsGateGroupRegionID; },
        set filter_value(value) { return searchTextAcsGateGroupRegionID = value; },
        type: "select",
        include: true,
        get filterOptions() { return reduceSelectGeneral(allLocationRegions); },

        funzioneCallback: (value) => console.log(`Filtro regione: ${value}`)
    },
    {
        field: "province",
        label: "§§TBL/PROVINCE",
        order: "ProvinceID",
        get filter_value() { return searchTextAcsGateGroupProvinceID; },
        set filter_value(value) { return searchTextAcsGateGroupProvinceID = value; },
        type: "select",
        include: true,
        get filterOptions() { return reduceSelectProvince(allSiteProvinces); },

        funzioneCallback: (value) => console.log(`Filtro provincia: ${value}`)
    },
    {
        field: "location",
        label: "§§TBL/LOCATION",
        order: "AcsGateGroupLocationID", // LocationName
        get filter_value() { return searchTextAcsGateGroupLocationID; },
        set filter_value(value) { return searchTextAcsGateGroupLocationID = value; },
        type: "select",
        include: true,
        get filterOptions() { return AcsGateGroupLocation; },

        funzioneCallback: (value) => console.log(`Filtro città: ${value}`)
    },
];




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
    pagingViewModel.selectedAcsTenantID(undefined);
    pagingViewModel.selectedSiteID(undefined);


    $("#txtAcsGateGroupName")[0].value = "";
    $("#ddlAcsGateGroupLocation")[0].selectedIndex = 0;
    $("#td_ddlDevice").html("");
    //dataGetAcsTime();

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
        AcsGateGroupLocationID: $("#ddlAcsGateGroupLocation").val(),
        TenantID: pagingViewModel.selectedAcsTenantID()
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
        //updateItemAcsTime(ret);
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

        if (pagingViewModel.selected().TenantID == 0)
            pagingViewModel.selectedAcsTenantID(undefined);
        else
            pagingViewModel.selectedAcsTenantID(pagingViewModel.selected().TenantID);

 

        if (pagingViewModel.selected().LocationSiteID == 0)
            pagingViewModel.selectedSiteID(undefined);
        else
            pagingViewModel.selectedSiteID(pagingViewModel.selected().LocationSiteID);


        dataGetDevice($('#ddlAcsGateGroupLocation'));
        // dataGetAcsTime();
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



// filter ID  => number
function onSearchAcsGateGroupID(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="number" id="searchTextAcsGateGroupID_Input"
                    value="${searchTextAcsGateGroupID && searchTextAcsGateGroupID !== 0 ? searchTextAcsGateGroupID : ''}" 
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
                    searchTextAcsGateGroupID = selectedValue;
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
                    let selectedValue = Number(document.getElementById("searchTextAcsGateGroupID_Input").value);
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextAcsGateGroupID = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextAcsGateGroupID_Input");
    });
}


// filter Name   => string
function onSearchAcsGateGroupName(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="text" id="searchTextAcsGateGroupName_Input" value="${searchTextAcsGateGroupName || ''}" class="form-control"/>
            </div>
        `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    stickyTable.managerValueFilter(null, th,'text');
                    searchTextAcsGateGroupName = null;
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
                    let selectedValue = document.getElementById("searchTextAcsGateGroupName_Input").value;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextAcsGateGroupName = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextAcsGateGroupName_Input");
    });
}

// filter Unità terr / Tenant  => checkBox
function onSearchAcsGateGroupTenant(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div>
                <div id="checkboxContainerT" class="div-body-dialog-bootbox">
                    ${reduceSelect(tenants).map(x => `
                        <div class="check-dialog-bootbox">
                            <input type="checkbox" id="${x.value}" value="${x.value}" 
                            ${(searchTextAcsGateGroupTenant && searchTextAcsGateGroupTenant.includes(x.value)) ? "checked" : ""}>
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
                    searchTextAcsGateGroupTenant = selectedValues;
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
                    searchTextAcsGateGroupTenant = selectedValues;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }, selectAll: {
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
 

        let selectedRegion = searchTextAcsGateGroupRegionID;
        let selectedProvince = searchTextAcsGateGroupProvinceID;
        let selectedLocation = searchTextAcsGateGroupLocationID;


        // Percorriamo tutti i checkbox dei tenant.
        if (selectedRegion != null || selectedProvince != null || selectedLocation != null)
            $("#checkboxContainerT input[type='checkbox']").each(function () {
                let tenantId = parseInt($(this).val());

                // Verifica la validità in base ai filtri "region" e "province"
                let validForRegion = isTenantValid(tenantId, selectedRegion, 'region');
                let validForProvince = isTenantValid(tenantId, selectedProvince, 'province');
                let validForLocation = isTenantValid(tenantId, selectedLocation, 'location');


                // Se un filtro non è definito, quel controllo è considerato "valido" (true) perché non vincola la ricerca.
                let isValid = validForRegion && validForProvince && validForLocation;

                $(this).prop("disabled", !isValid);
                if (!isValid) {
                    $(this).siblings("label").css({ "color": "#aaa", "opacity": "0.6" });
                }
            });
    });
}

function isTenantValid(tenantId, selectedParam, filterType) {

    if (!selectedParam) return true;

    if (filterType === 'region') {
        const region = allBadgeRegions.filter(c => c.Id.toString() == selectedParam);
        return tenantId === region[0].TenantID;
    }

    if (filterType === 'province') {
        const province = allBadgeProvinces.filter(c => c.Id.toString() == selectedParam);
        const region = allBadgeRegions.filter(r => r.Id == province[0].ProvinceRegion)
        return tenantId === region[0].TenantID;
    }

    if (filterType === 'location') {
        const location = locations.filter(c => c.LocationID.toString() == selectedParam);
        return tenantId === location[0].SiteTenantID;
    }

    if (filterType === 'site') {
        const site = sites.filter(c => c.SiteID.toString() == selectedParam);
        return tenantId === site[0].SiteTenantID;
    }

    return false; // Se filterType non corrisponde a quelli previsti.
}

// filter Regione =>  select
function onSearchAcsGateGroupRegion(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
        <div class="div-body-dialog-bootbox">
            <select id="searchTextAcsGateGroupRegion_Select" class="form-control">
                <option value="" ${!searchTextAcsGateGroupRegionID ? "selected" : ""}></option>
                ${reduceSelectGeneral(allBadgeRegions).map(x => `
                    <option value="${x.value}" ${searchTextAcsGateGroupRegionID && parseInt(searchTextAcsGateGroupRegionID) === x.value ? "selected" : ""}
                        data-region-id="${x.value}">
                        ${x.text}
                    </option>
                `).join('')}
            </select>
        </div>
    `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    let selectedValue = null;
                    stickyTable.managerValueFilter(selectedValue, th, "select", reduceSelectGeneral(allBadgeRegions));
                    searchTextAcsGateGroupRegionID = selectedValue;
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
                    let selectedValue = document.getElementById("searchTextAcsGateGroupRegion_Select").value || null;
                    stickyTable.managerValueFilter(selectedValue, th, "select", reduceSelectGeneral(allBadgeRegions));
                    searchTextAcsGateGroupRegionID = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextAcsGateGroupRegion_Select");
        filterRegionsOnOpen();
    });
}
function filterRegionsOnOpen() {
 
    let selectedProvince = searchTextAcsGateGroupProvinceID;
    let selectedLocation = searchTextAcsGateGroupLocationID;
    // Per il Tenant, ci aspettiamo un array; se è non vuoto lo usiamo per filtrare
    let selectedTenant = (searchTextAcsGateGroupTenant && searchTextAcsGateGroupTenant.length > 0) ? searchTextAcsGateGroupTenant : null;

    let optionsArray = [];

    // Applichiamo il filtro solo se almeno un filtro (Provincia, Città o Tenant) è attivo
    if (selectedProvince || selectedLocation || selectedTenant) {
        $("#searchTextAcsGateGroupRegion_Select option").each(function () {
            let regionID = $(this).attr("value");

            let validFromTenant = !selectedTenant ||
                allBadgeRegions.some(c => c.Id == regionID && selectedTenant.includes(c.TenantID));

            let validFromProvince = !selectedProvince ||
                allBadgeProvinces.some(p => p.Id == parseInt(selectedProvince) && p.ProvinceRegion == regionID);

 
            let validFromLocation = !selectedLocation || locations.some(c =>
                c.LocationID == selectedLocation &&
                allBadgeRegions.some(r => r.TenantID == c.SiteTenantID && r.Id == regionID)
            );

            let isRegionValid = validFromProvince  && validFromLocation && validFromTenant;

            // Applica lo stile per indicare che l'opzione non è selezionabile se non valida
            $(this).prop("disabled", !isRegionValid)
                .css("color", isRegionValid ? "" : "#aaa")
                .css("opacity", isRegionValid ? "" : "0.6");

            optionsArray.push({ element: this, isValid: isRegionValid });
        });
        // Ordiniamo: le opzioni valide (isValid true) vengono posizionate in cima
        optionsArray.sort((a, b) => b.isValid - a.isValid);
        optionsArray.forEach(opt => $("#searchTextAcsGateGroupRegion_Select").append(opt.element));
    }
}


// filter Provincia => select
function onSearchAcsGateGroupProvince(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
        <div class="div-body-dialog-bootbox">
            <select id="searchTextAcsGateGroupProvince_Select" class="form-control">
                <option value="" ${!searchTextAcsGateGroupProvinceID ? "selected" : ""}></option>
                ${reduceSelectProvince(allBadgeProvinces).map(x => `
                    <option value="${x.value}" ${searchTextAcsGateGroupProvinceID && parseInt(searchTextAcsGateGroupProvinceID) === x.value ? "selected" : ""}
                        data-region-id="${x.ProvinceRegion}">
                        ${x.text}
                    </option>
                `).join('')}
            </select>
        </div>
    `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    let selectedValue = null;
                    stickyTable.managerValueFilter(selectedValue, th, "select", reduceSelectProvince(allBadgeProvinces));
                    searchTextAcsGateGroupProvinceID = selectedValue;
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
                    let selectedValue = document.getElementById("searchTextAcsGateGroupProvince_Select").value || null;
                    stickyTable.managerValueFilter(selectedValue, th, "select", reduceSelectProvince(allBadgeProvinces));
                    searchTextAcsGateGroupProvinceID = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextAcsGateGroupProvince_Select");
        filterProvincesOnOpen();
    });
}
function filterProvincesOnOpen() {
 
    let selectedRegion = searchTextAcsGateGroupRegionID;
   
    let selectedLocation = searchTextAcsGateGroupLocationID;
    let selectedTenant = (searchTextAcsGateGroupTenant && searchTextAcsGateGroupTenant.length > 0) ? searchTextAcsGateGroupTenant : null;
    let optionsArray = [];

    $("#searchTextAcsGateGroupProvince_Select option").each(function () {
        let provinceRegionID = $(this).attr("data-region-id");
        let provinceValue = $(this).attr("value");

        // Condizione in base alla Regione: se una regione è selezionata, la provincia deve appartenere a quella Regione.
        let validFromRegion = !selectedRegion ||
            allBadgeRegions.some(r => r.Id == parseInt(selectedRegion) && r.Id == provinceRegionID);

        

        let validFromLocation = !selectedLocation || locations.some(c =>
            c.LocationID == selectedLocation &&
            sites.some(r => r.SiteID == c.LocationSiteID && r.CityProvinceID == provinceValue)
        );

        let validFromTenant = !selectedTenant ||
            allBadgeRegions.some(c => c.Id == provinceRegionID && selectedTenant.includes(c.TenantID));

        let isProvinceValid = validFromRegion  && validFromLocation && validFromTenant;

        $(this).prop("disabled", !isProvinceValid)
            .css("color", isProvinceValid ? "" : "#aaa")
            .css("opacity", isProvinceValid ? "" : "0.6");

        optionsArray.push({ element: this, isValid: isProvinceValid });
    });
    // Ordina le opzioni in modo che quelle valide risultino in cima
    optionsArray.sort((a, b) => b.isValid - a.isValid);
    optionsArray.forEach(opt => $("#searchTextAcsGateGroupProvince_Select").append(opt.element));
}

 
// filter Ubicazione - Location => select
function onSearchAcsGateGroupLocation_OLD(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
        <div class="div-body-dialog-bootbox">
            <select id="searchTextAcsGateGroupLocationID_Select" class="form-control">
                <option value="" ${!searchTextAcsGateGroupLocationID ? "selected" : ""}></option>
                ${reduceSelectLocation(AcsGateGroupLocation()).map(x => `
                    <option value="${x.value}" ${searchTextAcsGateGroupLocationID && parseInt(searchTextAcsGateGroupLocationID) === x.value ? "selected" : ""}
                         data-location-id="${x.LocationID}" data-tenant-id="${x.TenantID}" data-site-id="${x.LocationSiteID}">
                        ${x.text}
                    </option>
                `).join('')}
            </select>
        </div>
    `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    let selectedValue = null;
                    stickyTable.managerValueFilter(selectedValue, th, "select", reduceSelectLocation(AcsGateGroupLocation()));
                    searchTextAcsGateGroupLocationID = selectedValue;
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
                    let selectedValue = document.getElementById("searchTextAcsGateGroupLocationID_Select").value || null;
                    stickyTable.managerValueFilter(selectedValue, th, "select", reduceSelectLocation(AcsGateGroupLocation()));
                    searchTextAcsGateGroupLocationID = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextAcsGateGroupLocationID_Select");
        filterLocationsOnOpen();
    });
}
function filterLocationsOnOpen_OLD() {

    let selectedRegion = searchTextAcsGateGroupRegionID;
    let selectedProvince = searchTextAcsGateGroupProvinceID;
    let selectedTenant = (searchTextAcsGateGroupTenant && searchTextAcsGateGroupTenant.length > 0) ? searchTextAcsGateGroupTenant : null;
    let optionsArray = [];


    $("#searchTextAcsGateGroupLocationID_Select option").each(function () {
        let tenantID = $(this).attr("data-tenant-id");
        let locationSiteID = $(this).attr("data-site-id");
        let value = $(this).attr("value");



        let filterList = sites.filter(s => s.SiteTenantID == tenantID && s.SiteID == locationSiteID);
        let RegionID = filterList.length != 0 ? filterList[0].RegionID : null;
        let ProvinceID = filterList.length != 0 ? filterList[0].CityProvinceID : null;


        let validFromRegion = !selectedRegion ||
            allBadgeRegions.some(r => r.Id == parseInt(selectedRegion) && r.Id == RegionID);

        let validFromProvince = !selectedProvince ||
            ProvinceID == selectedProvince;

        let validFromTenant = !selectedTenant ||
            allBadgeRegions.some(c => c.Id == RegionID && selectedTenant.includes(c.TenantID));

        let isSiteValid = validFromRegion && validFromProvince && validFromTenant;

        $(this).prop("disabled", !isSiteValid)
            .css("color", isSiteValid ? "" : "#aaa")
            .css("opacity", isSiteValid ? "" : "0.6");

        optionsArray.push({ element: this, isValid: isSiteValid });
    });
    // Ordina le opzioni in modo che quelle valide risultino in cima
    optionsArray.sort((a, b) => b.isValid - a.isValid);
    optionsArray.forEach(opt => $("#searchTextAcsGateGroupLocationID_Select").append(opt.element));
}

function onSearchAcsGateGroupLocation(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
        <div class="div-body-dialog-bootbox">
            <input type="text" id="searchAcsGateGroupLocationInput" value="${searchTextAcsGateGroupLocation || ''}" class="form-control" placeholder="Cerca ubicazione...">
            <input type="hidden" id="searchAcsGateGroupLocationIDInput" value="${searchTextAcsGateGroupLocationID || ''}">
            <input type="hidden" id="searchAcsGateGroupTenantInput" value="${searchTextAcsGateGroupTenant || ''}">
            <input type="hidden" id="searchAcsGateGroupSiteInput" value="${searchTextAcsGateGroupSite || ''}">
        </div>
        `, 
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    stickyTable.managerValueFilter(null, th, "autocompleteselect", reduceSelectLocation(AcsGateGroupLocation()));
                    searchTextAcsGateGroupLocation = null;
                    searchTextAcsGateGroupLocationID = null;
                    searchTextAcsGateGroupTenant = null;
                    searchTextAcsGateGroupSite = null;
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
                    let selectedName = document.getElementById("searchAcsGateGroupLocationInput").value || null;
                    let selectedID = document.getElementById("searchAcsGateGroupLocationIDInput").value || null;
                    let selectedTenant = document.getElementById("searchAcsGateGroupTenantInput").value || null;
                    let selectedSite = document.getElementById("searchAcsGateGroupSiteInput").value || null;

                    if (!selectedID && (selectedName && selectedName !== '')) {
                        let matchedLocation = AcsGateGroupLocation().find(x => x.LocationName.toLowerCase() === selectedName.toLowerCase());
                        if (matchedLocation) {
                            selectedID = matchedLocation.LocationID;
                            selectedTenant = matchedLocation.TenantID;
                            selectedSite = matchedLocation.LocationSiteID;
                        }
                    }

                    if (selectedID != null) {
                        stickyTable.managerValueFilter(selectedName, th, "autocompleteselect", reduceSelectLocation(AcsGateGroupLocation()));
                        searchTextAcsGateGroupLocation = selectedName;
                        searchTextAcsGateGroupLocationID = selectedID;
                        searchTextAcsGateGroupTenant = selectedTenant;
                        searchTextAcsGateGroupSite = selectedSite;
                        pagingPageNumber = 0;
                        getNextPage();
                    } else {
                        bootbox.alert("Location not found");
                        return false;
                    }
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchAcsGateGroupLocationInput");
        filterLocationsOnOpen();
    });
}

function filterLocationsOnOpen() {
    $("#searchAcsGateGroupLocationInput").autocomplete({
        source: function (request, response) {
            let term = $.ui.autocomplete.escapeRegex(request.term);
            let matcher = new RegExp(term, "i");
            let selectedRegion = searchTextAcsGateGroupRegionID;
            let selectedProvince = searchTextAcsGateGroupProvinceID;
            let selectedTenant = (searchTextAcsGateGroupTenant && searchTextAcsGateGroupTenant.length > 0) ? searchTextAcsGateGroupTenant : null;

            let filteredLocations = AcsGateGroupLocation().filter(function (item) {
                if (!matcher.test(item.LocationName)) return false;
                // Recupera i dati del sito corrispondente per ottenere regione e provincia
                let matchingSites = sites.filter(s => s.SiteTenantID == item.SiteTenantID && s.SiteID == item.LocationSiteID);
                let regionID = matchingSites.length > 0 ? matchingSites[0].RegionID : null;
                let provinceID = matchingSites.length > 0 ? matchingSites[0].CityProvinceID : null;
                let validFromRegion = !selectedRegion || (regionID && parseInt(selectedRegion) === regionID);
                let validFromProvince = !selectedProvince || provinceID == selectedProvince;
                let validFromTenant = !selectedTenant || (selectedTenant && selectedTenant.includes(item.TenantID));
                return validFromRegion && validFromProvince && validFromTenant;
            });

            response(filteredLocations.slice(0, 50).map(function (item) {
                return {
                    label: item.LocationName,
                    value: item.LocationName,
                    LocationID: item.LocationID,
                    TenantID: item.TenantID,
                    LocationSiteID: item.LocationSiteID
                };
            }));
        },
        minLength: 1,
        delay: 300,
        select: function (event, ui) {
            $("#searchAcsGateGroupLocationInput").val(ui.item.value);
            $("#searchAcsGateGroupLocationIDInput").val(ui.item.LocationID);
            $("#searchAcsGateGroupTenantInput").val(ui.item.TenantID);
            $("#searchAcsGateGroupSiteInput").val(ui.item.LocationSiteID);

            searchTextAcsGateGroupLocation = ui.item.value;
            searchTextAcsGateGroupLocationID = ui.item.LocationID;
            searchTextAcsGateGroupTenant = ui.item.TenantID;
            searchTextAcsGateGroupSite = ui.item.LocationSiteID;

            return false;
        }
    });

    $("#searchAcsGateGroupLocationInput").on("keypress", function (event) {
        if (event.key === "Enter") {
            let name = $(this).val().trim();
            let matchedLocation = AcsGateGroupLocation().find(item => item.LocationName.toLowerCase() === name.toLowerCase());
            if (matchedLocation) {
                $("#searchAcsGateGroupLocationInput").val(matchedLocation.LocationName);
                $("#searchAcsGateGroupLocationIDInput").val(matchedLocation.LocationID);
                $("#searchAcsGateGroupTenantInput").val(matchedLocation.TenantID);
                $("#searchAcsGateGroupSiteInput").val(matchedLocation.LocationSiteID);

                searchTextAcsGateGroupLocation = matchedLocation.LocationName;
                searchTextAcsGateGroupLocationID = matchedLocation.LocationID;
                searchTextAcsGateGroupTenant = matchedLocation.TenantID;
                searchTextAcsGateGroupSite = matchedLocation.LocationSiteID;
            }
            $(".bootbox .btn-primary").click();
        }
    });

    // Aggiungi lo stile per visualizzare correttamente il menu autocomplete sopra il dialog
    let style = document.createElement('style');
    style.innerHTML = '.ui-autocomplete { z-index: 999999 !important; position: absolute !important; }';
    document.head.appendChild(style);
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
 
/*  Funzioni che mappano le liste per select e checbox */
function reduceSelect(type) {
    return tenants.map(tenant => ({
        text: tenant.TenantName,
        value: tenant.TenantID
    }));
}
function reduceSelectGeneral(list) {

    return list.map(item => ({
        text: item.Name,
        value: item.Id,
    }));
}
function reduceSelectProvince(list) {

    return list.map(item => ({
        text: item.Name,
        value: item.Id,
        ProvinceRegion: item.ProvinceRegion
    }));
}
function reduceSelectLocation(list) {
    return list.map(item => ({
        text: item.LocationName,
        value: item.LocationID,
        TenantID: item.SiteTenantID,
        LocationSiteID: item.LocationSiteID
    }));

}
// Clear All filter
function clearAllFilter() {

    stickyTable.resetAllFilter(filterConfig, 'gateGroup')
    pagingPageNumber = 0;
    getNextPage();
}


function getItem(result) {

    if (result.List.length == 0) {
        $.alert(msgItemNotFound, { type: 'info' });
        $("#numRecTotale").text("0/0");
    }
    else {
        $("#tblData")[0].style.visibility = "visible";
        $("#tdPaging")[0].style.visibility = "visible";
        $("#divEmpty")[0].style.visibility = "collapse";
        $("#divTotale")[0].style.visibility = "visible";

        $("#numRecTotale").text(result.List.length + "/" + result._TotalCount);
    }

    items = result.List;

    if (typeof result.List == "undefined")
        updatePaging(0, 0, items, onSelectionChanged, buildVmEval);
    else {
        if (pagingPageNumber > result._TotalPages)
            pagingPageNumber--;

        updatePaging(result._TotalCount, result._TotalPages, items, onSelectionChanged, buildVmEval);
        $("[name='layout_paging']").addClass("orizontal");
    }
}

function getNextPage() {
    pagingPageNumber++;
    var obj = mappingZoneForSearch()
    _api("GetObjObj", "AcsGateGroup", "AcsGateGroupFilterGet", obj, getItem);
  //  _api("GetList", "AcsGateGroup", "AcsGateGroupGet", searchTextAcsGateGroupID + "/" + searchTextAcsGateGroupName + "/0/" + searchTextAcsGateGroupLocationName + "/" + pagingPageNumber + "/" + pagingPageSize, getItem);
}

function getPrevPage() {
    pagingPageNumber--;
    var obj = mappingZoneForSearch()
    _api("GetObjObj", "AcsGateGroup", "AcsGateGroupFilterGet", obj, getItem);
   // _api("GetList", "AcsGateGroup", "AcsGateGroupGet", searchTextAcsGateGroupID + "/" + searchTextAcsGateGroupName + "/0/" + searchTextAcsGateGroupLocationName + "/" + pagingPageNumber + "/" + pagingPageSize, getItem);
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
function getSite(result) {
    sites = result;
}

function getLookup(res) {
    allBadgeRegions = res.Regions;
    allBadgeRegions2 = res.Regions

    allBadgeProvinces = res.Provinces;
    allBadgeProvinces2 = res.Provinces;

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

// Api lookup Tenant 
function dataGetAcsGateGroupTenant() {
    tenants = _vars.Tenants;
}

function dataGetAcsTime() {
   // _api("getList", "AcsTime", "AcsTimeGet", "0/NULL/NULL/NULL/0/0", getDataGetAcsTime);
}
function dataGetService() {
    _api("getList", "Site", "SiteGet", "0/NULL/NULL/NULL/NULL/0/0", getSite);
    _api("getObj", "LookupService", "LookupServiceGet", "", getLookup);
    dataGetAcsGateGroupTenant();

}
 
$(document).ready(function () {
    dataGetLocation();
    //dataGetAcsTime();
    dataGetService();

    stickyTable = new StickyTable('tblData', nameUniqueTable)

    $(document).ajaxStop(function () {
        $(this).unbind("ajaxStop");

        buildVmEval = "self.Site = ko.observableArray(" + JSON.stringify(sites) + ");" +
            "self.AcsGateGroupLocation = ko.observableArray(" + JSON.stringify(AcsGateGroupLocation) + "); " +
            "self.selectedSiteID = ko.observable();" +
            "self.selectedAcsTenantID = ko.observable();" +

            "self.filteredSites = ko.computed(function () {" +
            "if (!self.selectedAcsTenantID())" +
            "return self.Site();" +
            "return ko.utils.arrayFilter(self.Site(), function (x) {" +
            "return (x.SiteTenantID === self.selectedAcsTenantID());" +
            "});}, this); " +

            "self.filteredLocations = ko.computed(function () {" +
            "    if ((!self.selectedSiteID() && !self.selectedAcsTenantID())) {" +
            "         return self.AcsGateGroupLocation();" +
            "    }" +
            "   return ko.utils.arrayFilter(self.AcsGateGroupLocation(), function (x) {" +
            "   return (self.selectedSiteID() ? (x.LocationSiteID === self.selectedSiteID()) : true) && " +
            "   (self.selectedAcsTenantID() ? (x.SiteTenantID === self.selectedAcsTenantID()) : true) && " +
            "   (self.selected() ? (x.LocationID !== self.selected().LocationID) : true)" +
            "   });}, this); ";


        stickyTable.activeTooltipById('tooltip-message-gate','Selezionare un Ubicazione valida')


        pagingPageSize = pageSize;
        getNextPage();
        setDefaultFocus();
    });
});



// MAPPATURA PER filtro query
function mappingZoneForSearch() {



    // Array - Checkbox
    var searchTenant = searchTextAcsGateGroupTenant ? tenants
        .filter(element => searchTextAcsGateGroupTenant.includes(element.TenantID))
        .map(element => element.TenantID) : null;
    var searchTenantIds = [];
    if (searchTenant) {
        searchTenantIds = searchTenant;
    }


    let prop_order = order_prop = null;

    if (stickyTable.orderTableX != null) {
        prop_order = stickyTable.orderTableX.split('-');
        order_prop = filterConfig.filter(x => x.field == prop_order[1]);
    }
    

    var item = {
        AcsGateGroupID: mapIdObj(searchTextAcsGateGroupID),
        AcsGateGroupName: searchTextAcsGateGroupName,
        TenantIDs: searchTenantIds,
        RegionID: mapIdObj(searchTextAcsGateGroupRegionID),
        ProvinceID: mapIdObj(searchTextAcsGateGroupProvinceID),
        AcsGateGroupLocationID: mapIdObj(searchTextAcsGateGroupLocationID),
        LocationName: searchTextAcsGateGroupLocationName,

        OrderByField: order_prop ? order_prop[0].order : null, 
        OrderByDir: prop_order ? prop_order[2] : null, 
        PageNumber: pagingPageNumber,  
        PageSize: pagingPageSize 

    }
    return item;
}

function mapIdObj(obj) {
    return obj != 0 ? obj : null;
}


/*  RICARICA LA PAGINA CON L'INPUT NUMBER  numRecTotale */  // tab contatore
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
 
/*  TOOGLE ASC-DESC  */ // tab
function toggleDescAsc(event) {

    stickyTable.toggleDescAsc(event);
    var obj = mappingZoneForSearch()
    _api("GetObjObj", "AcsGateGroup", "AcsGateGroupFilterGet", obj, getItem);

}
 

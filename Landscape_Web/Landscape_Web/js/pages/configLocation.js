var items;
var pageSize = 6;
var imgOk = false;
var searchText = null;
var searchSiteText = null;
var parentLocations = null;
var tenants = null;
var savedImageId = null;
var maxImageWidth = 8000;
var maxImageSize = 3;

var stickyTable = null;
//var loadPresetScheduled = false;
//var presetFilter = null;
//const nameFilterDB = 'TableColumns_AcsDevice';
const nameUniqueTable = 'ConfigLocation1';

var searchTextLocationID, searchTextLocationName, searchTextLocationSaitID,
    searchTextLocationSourceID, searchTextLocationSiteID, searchTextLocationSite,
    searchTextLocationTenant, searchTextLocationRegion, searchTextLocationProvince,
    searchTextLocationCityID, searchTextLocationCity = null;

var allLocationRegions, allLocationRegions2, allLocationProvinces, allLocationProvinces2, city = null;

// VARIABILE DI CONFIGUARZIONE
const filterConfig = [
    {
        field: "id",
        label: "§§TBL/ID",
        order: "LocationID",
        get filter_value() { return searchTextLocationID; },
        set filter_value(value) { return searchTextLocationID = value; },
        type: "number",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro ID: ${value}`)
    },
    {
        field: "name",
        label: "§§TBL/NAME",
        order: "LocationName",
        get filter_value() { return searchTextLocationName; },
        set filter_value(value) { return searchTextLocationName = value; },
        type: "text",
        include: true,
        filterOptions: null, //  { return reduceSelectGeneral(allAcsUserType2); },
        funzioneCallback: (value) => console.log(`Filtro Badge Name: ${value}`)
    },
    {
        field: "sait",
        label: "§§TBL/ENEL_SAIT_ID",
        order: "EnelSaitID",
        get filter_value() { return searchTextLocationSaitID; },
        set filter_value(value) { return searchTextLocationSaitID = value; },
        type: "text",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro SN: ${value}`)
    },
    {
        field: "source",
        label: "§§TBL/ENEL_SOURCE_ID",
        order: "EnelSourceID",
        get filter_value() { return searchTextLocationSourceID; },
        set filter_value(value) { return searchTextLocationSourceID = value; },
        type: "text",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro SN: ${value}`)
    },
 
    {
        field: "tenant",
        label: "§§TBL/TENANT",
        order: "TenantName",
        get filter_value() { return searchTextLocationTenant; },
        set filter_value(value) { return searchTextLocationTenant = value; },

        type: "checkbox",

        include: true,
        get filterOptions() { return reduceSelect(tenants); },
        funzioneCallback: (value) => console.log(`Filtro Tipologia utente: ${value}`)
    },
    {
        field: "region",
        label: "§§TBL/REGION",
        order: "RegionID",
        get filter_value() { return searchTextLocationRegion; },
        set filter_value(value) { return searchTextLocationRegion = value; },
        type: "select",
        include: true,
        get filterOptions() { return reduceSelectGeneral(allLocationRegions); },

        funzioneCallback: (value) => console.log(`Filtro regione: ${value}`)
    },
    {
        field: "province",
        label: "§§TBL/PROVINCE",
        order: "ProvinceID",
        get filter_value() { return searchTextLocationProvince; },
        set filter_value(value) { return searchTextLocationProvince = value; },
        type: "select",
        include: true,
        get filterOptions() { return reduceSelectProvince(allSiteProvinces); },

        funzioneCallback: (value) => console.log(`Filtro provincia: ${value}`)
    },
    {
        field: "site",
        label: "§§TBL/SITE",
        order: "SiteName",
        get filter_value() { return searchTextLocationSite; },
        set filter_value(value) { return searchTextLocationSite = value; },
        type: "autocompleteselect",
        include: true,
        get filterOptions() { return reduceSelectSite(filteredSites()); },

        funzioneCallback: () => ["searchTextLocationSite", "searchTextLocationSiteID"]
    },
    {
        field: "city",
        label: "§§TBL/CITY",
        order: "SiteCityID",
        get filter_value() { return searchTextLocationCity; },
        set filter_value(value) { return searchTextLocationCity = value; },
        type: "autocompleteselect",
        include: true,
        get filterOptions() { return reduceSelectCity(city); },

        funzioneCallback: () => ["searchTextLocationCity", "searchTextLocationCityID"]
    },
];



var searchFilterDeafult = {
    "searchText": null,
    "searchSiteText": null
};
function searchFilterDeafultReset(elem, param) {
    eval(param + "=" + searchFilterDeafult[param]);
    $(elem).css("display", "none");
    pagingPageNumber = 0;
    getNextPage();
}

var buildVmEval;
var sites, plans;


function validateForm() {
    document.getElementById("paging-control")
}

function itemUpd(result) {
    ret = result;

    if (ret > 0) {
        $.alert(msgDataUpdated, { type: 'success' });
        //setNewItemMode();
    }
    else
        $.alert(msgDataUpdateError);

    pagingPageNumber--;
    getNextPage();
}

function selectedID() {

    if (!pagingViewModel)
        return null;

    var item = pagingViewModel.selected();
    if (item == null) return null;
    return typeof item.LocationID == "function" ? item.LocationID() : item.LocationID;
}

function setDefaultFocus() {
    setTimeout(function () { $("#txtLocationName")[0].focus() }, 100);
}

function setNewItemMode() {
    pagingViewModel.select(-1, null);

    $("#txtLocationName")[0].value = "";
    $("#txtLocationDescr")[0].value = "";
    $("#ddlLocationSiteID")[0].selectedIndex = 0;
    //$("#ddlLocationPlanID")[0].selectedIndex = 0;
    $("#ddlParentLocationID")[0].selectedIndex = 0;
    $("#btnNew")[0].style.visibility = "hidden";
    $("#btnConfirm")[0].value = "§§BTN/CREATE";
    $("#btnDelete")[0].className = "formButtonDisabled";
    $("#ddlLocationTenantID")[0].selectedIndex = 0;
    // pulizia della parte di selezione
    $("#files")[0].value = "";
    $("#imgPlanImage")[0].src = emptyImageSrc;

    setDefaultFocus();
}

function onSelectionChanged() {
    if (selectedID() != null) {
        $("#btnNew")[0].style.visibility = "visible";
        $("#btnConfirm")[0].value = "§§BTN/SAVE";
        $("#btnDelete")[0].className = "formButton";

        pagingViewModel.selectedTenantID(pagingViewModel.selected().TenantID);
        pagingViewModel.selectedSiteID(pagingViewModel.selected().LocationSiteID);
        pagingViewModel.selectedParentLocationID(pagingViewModel.selected().ParentLocationID);  // chri

        $("#imgPlanImage")[0].src = emptyImageSrc;

        if (pagingViewModel.selected().LocationPlanID)
            _api("getList", "Plan", "PlanImgGet", pagingViewModel.selected().LocationPlanID + "/0", getPlanImg);
    }
}

function btnOnNew() {
    setNewItemMode();
}

function getSelectedTenants() {
    var tenants = [];

    $('#ddlLocationTenantID > option:selected').each(function () {
        tenants.push($(this)[0].value);
    });

    return tenants;
}

function updateItem() {
    _api("GetIntObj", "Location", "LocationUpd", {
        LocationID: selectedID(),
        LocationName: $("#txtLocationName")[0].value,
        LocationDescr: $("#txtLocationDescr")[0].value,
        LocationSiteID: $("#ddlLocationSiteID")[0].value,
        LocationPlanID: savedImageId, //$("#ddlLocationPlanID")[0].value,
        ParentLocationID: $("#ddlParentLocationID")[0].value,
        LocationLongitude: 0,
        LocationLatitude: 0
    }, itemUpd);
}

// comincio con il salvataggio della planimetria, nei vari campi
// metto gli stessi dati della 
function updatePlan() {
    if (pagingViewModel.selected()) {
        // salvo modifica
        if ($("#files")[0].value != "") {
            _api("GetIntObj", "Plan", "PlanUpd", {
                PlanID: pagingViewModel.selected() ? pagingViewModel.selected().LocationPlanID : null, //selectedID(),
                PlanName: $("#txtLocationName")[0].value,
                PlanFileName: pagingViewModel.selectedPlanFileName(),
                PlanDescr: $("#txtLocationDescr")[0].value,
                PlanSiteID: $("#ddlLocationSiteID")[0].value,
                PlanImage: getBase64Data($("#imgPlanImage")[0].src)
            }, planUpd);
        } else {
            planUpd(-3);
        }
    } else {
        // nuovo inserimento
        if ($("#files")[0].value != "") {
            _api("GetIntObj", "Plan", "PlanUpd", {
                PlanID: pagingViewModel.selected() ? pagingViewModel.selected().LocationPlanID : null, //selectedID(),
                PlanName: $("#txtLocationName")[0].value,
                PlanFileName: pagingViewModel.selectedPlanFileName(),
                PlanDescr: $("#txtLocationDescr")[0].value,
                PlanSiteID: $("#ddlLocationSiteID")[0].value,
                PlanImage: getBase64Data($("#imgPlanImage")[0].src)
            }, planUpd);
        } else {
            planUpd(-3);
        }

    }
}

function planUpd(result) {
    ret = result;

    if (ret > 0) {
        savedImageId = ret;
        updateItem();
    }
    else if (ret == -3) {
        savedImageId = pagingViewModel.selected().LocationPlanID;
        updateItem();
    }
    else if (ret == -2)
        bootbox.alert("File non valido o risoluzione troppo alta");
    else
        $.alert(msgDataUpdateError);
    //    pagingPageNumber--;
    //    getNextPage();
}

function getPlanImg(result) {

    if (result == -1)
        return;

    pagingViewModel.selectedPlanFileName(result[0].PlanFileName);
    imgData = result[0].PlanImage;

    if (pagingViewModel.selectedPlanFileName().indexOf(".svg") > -1)
        $("#imgPlanImage")[0].src = 'data:image/svg+xml;base64,' + imgData;
    else
        $("#imgPlanImage")[0].src = 'data:image;base64,' + imgData;
}


function btnOnConfirm() {
    //var selTenants = getSelectedTenants();
    var msg = "", item;

    if ($("#txtLocationName")[0].value == "") {
        msg = "§§MSG/SELECT_LOC";
        item = $("#txtLocationName")[0];
    }
    else if ($("#ddlLocationTenantID")[0].value == "") {
        msg = "§§MSG/SELECT_TENANT";
        item = $("#ddlLocationTenantID")[0];
    }
    else if ($("#ddlLocationSiteID")[0].value == "") {
        msg = "§§MSG/SELECT_SITE";
        item = $("#ddlLocationSiteID")[0];
    }
    
    //else if ($("#imgPlanImage")[0].src.length < 128) {
    //    msg = "§§MSG/SELECT_IMG";
    //    item = $("#files")[0];
    //}
    //else if ($("#files")[0].value != "" && !imgOk) {
    //    msg = "§§MSG/IMG_ERROR";
    //    item = $("#files")[0];
    //}

    //else if (selTenants.length == 0) {
    //    msg = "§§MSG/NO_TENANTS";
    //    item = $("#ddlUserTenantID")[0];
    //}

    if (msg != "")
        bootbox.alert(msg, function (result) { setTimeout(function () { item.focus() }, 100); });
    else
        updatePlan();
    //updateItem();
}

function btnOnDelete() {
    bootbox.confirm(msgItemDeleteConfirm, function (result) {
        if (result)
            _api("GetInt", "Location", "LocationDel", selectedID(), itemUpd);
    });
}

function onSearch() {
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

function onSiteSearch() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchSiteText,
        callback: function (result) {
            result != null ? $("#searchSiteText_Reset").css("display", "inline") : $("#searchSiteText_Reset").css("display", "none");
            searchSiteText = result;
            pagingPageNumber = 0;
            getNextPage();
        }
    });
}

/// FILTRI TAB
// filter ID  => number
function onSearchLocationID(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="number" id="searchTextLocationID_Input"
                    value="${searchTextLocationID && searchTextLocationID !== 0 ? searchTextLocationID : ''}" 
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
                    searchTextLocationID = selectedValue;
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
                    let selectedValue = Number(document.getElementById("searchTextLocationID_Input").value);
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextLocationID = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextLocationID_Input");
    });
}

// filter Name   => string
function onSearchLocationName(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="text" id="searchTextLocationName_Input" value="${searchTextLocationName || ''}" class="form-control"/>
            </div>
        `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    let selectedValue = null;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextLocationName = selectedValue;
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
                    let selectedValue = document.getElementById("searchTextLocationName_Input").value;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextLocationName = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextLocationName_Input");
    });
}

// filter Site  => select
function onSearchLocationSite_OLD(th, name_column) {

    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase() + ' -SISTEMARE SITENAME - SITEID',
        message: `

        <div class="div-body-dialog-bootbox">
            <select id="searchTextLocationSite_Select" class="form-control">
                <option value="" ${!searchTextLocationSite ? "selected" : ""}></option>
                ${reduceSelectSite(sites).map(x => `
                    <option value="${x.value}" ${searchTextLocationSite && parseInt(searchTextLocationSite) === x.value ? "selected" : ""}
                        data-region-id="${x.RegionID}" data-tenant-id="${x.SiteTenantID}">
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
                    stickyTable.managerValueFilter(selectedValue, th, "select", reduceSelectSite(sites));
                    searchTextLocationSite = selectedValue;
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
                    let selectedValue = document.getElementById("searchTextLocationSite_Select").value || null;
                    stickyTable.managerValueFilter(selectedValue, th, "select", reduceSelectSite(sites));
                    searchTextLocationSite = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextLocationSite_Select");
        filterSitesOnOpen();
    });
}
function filterSitesOnOpen_OLD() {
    let selectedRegion = searchTextLocationRegion;
    let selectedProvince = searchTextLocationProvince;
    let selectedCity = searchTextLocationCityID;
    let selectedTenant = (searchTextLocationTenant && searchTextLocationTenant.length > 0) ? searchTextLocationTenant : null;
    let optionsArray = [];


    $("#searchTextLocationSite_Select option").each(function () {
        let siteRegionID = $(this).attr("data-region-id");
        let siteValue = $(this).attr("value");



        let filterList = sites.filter(s => s.SiteID == siteValue);
        let siteProvinceID = filterList.length != 0 ? filterList[0].CityProvinceID : null;


        let validFromRegion = !selectedRegion ||
            allLocationRegions.some(r => r.Id == parseInt(selectedRegion) && r.Id == siteRegionID);

        let validFromProvince = !selectedProvince ||
            siteProvinceID == selectedProvince;

        let validFromCity = !selectedCity || filterList.some(x => x.SiteCityID == selectedCity) ;

        let validFromTenant = !selectedTenant ||
            allLocationRegions.some(c => c.Id == siteRegionID && selectedTenant.includes(c.TenantID));

        let isSiteValid = validFromRegion && validFromProvince && validFromCity && validFromTenant;

        $(this).prop("disabled", !isSiteValid)
            .css("color", isSiteValid ? "" : "#aaa")
            .css("opacity", isSiteValid ? "" : "0.6");

        optionsArray.push({ element: this, isValid: isSiteValid });
    });
    // Ordina le opzioni in modo che quelle valide risultino in cima
    optionsArray.sort((a, b) => b.isValid - a.isValid);
    optionsArray.forEach(opt => $("#searchTextLocationSite_Select").append(opt.element));
}


function onSearchLocationSite(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
        <div class="div-body-dialog-bootbox">
            <input type="text" id="searchSiteInput" value="${searchTextLocationSite || ''}" class="form-control" placeholder="Cerca sito...">
            <input type="hidden" id="searchSiteIDInput" value="${searchTextLocationSiteID || ''}">
        </div>
        `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    stickyTable.managerValueFilter(null, th, "autocompleteselect", reduceSelectSite(sites));
                    searchTextLocationSite = null;
                    searchTextLocationSiteID = null;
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
                    let selectedName = document.getElementById("searchSiteInput").value || null;
                    let selectedID = document.getElementById("searchSiteIDInput").value || null;

                    if (selectedID == null && (selectedName != null && selectedName != '')) {
                        selectedID = sites.find(s => s.SiteName.toLowerCase() === selectedName.toLowerCase())?.SiteID;
                    }

                    if (selectedID != null) {
                        stickyTable.managerValueFilter(selectedName, th, "autocompleteselect", reduceSelectSite(sites));
                        searchTextLocationSite = selectedName;
                        searchTextLocationSiteID = selectedID;
                        pagingPageNumber = 0;
                        getNextPage();
                    }
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchSiteInput");
        initializeSiteAutocomplete();
    });
}
function initializeSiteAutocomplete() {
    $("#searchSiteInput").autocomplete({
        source: function (request, response) {
            let selectedRegion = searchTextLocationRegion;
            let selectedProvince = searchTextLocationProvince;
            let selectedCity = searchTextLocationCityID;
            let selectedTenant = (searchTextLocationTenant && searchTextLocationTenant.length > 0) ? searchTextLocationTenant : null;

            setTimeout(function () {
                let filteredSites = sites.filter(s =>
                    (!selectedRegion || s.RegionID == selectedRegion) &&
                    (!selectedProvince || s.CityProvinceID == selectedProvince) &&
                    (!selectedCity || s.SiteCityID == selectedCity) &&
                    (!selectedTenant || selectedTenant.includes(s.SiteTenantID)) &&
                    s.SiteName.toLowerCase().includes(request.term.toLowerCase())
                );

                filteredSites.sort((a, b) => {
                    let aValid = (!selectedRegion || a.RegionID == selectedRegion) &&
                        (!selectedProvince || a.CityProvinceID == selectedProvince) &&
                        (!selectedTenant || selectedTenant.includes(a.SiteTenantID));
                    let bValid = (!selectedRegion || b.RegionID == selectedRegion) &&
                        (!selectedProvince || b.CityProvinceID == selectedProvince) &&
                        (!selectedTenant || selectedTenant.includes(b.SiteTenantID));
                    return bValid - aValid;
                });

                response(filteredSites.slice(0, 50).map(s => ({
                    label: s.SiteName,
                    value: s.SiteName,
                    siteID: s.SiteID
                })));
            }, 0);
        },
        minLength: 1,
        delay: 300,
        select: function (event, ui) {

            $("#searchSiteInput").val(ui.item.value);
            $("#searchSiteIDInput").val(ui.item.siteID);
            searchTextLocationSite = ui.item.value;
            searchTextLocationSiteID = ui.item.siteID;

        }
    });

    $("#searchSiteInput").on("keypress", function (event) {
        if (event.key === "Enter") {
            let name = $(this).val().trim();
            let matchedSite = sites.find(s => s.SiteName.toLowerCase() === name.toLowerCase());
            if (matchedSite) {
                $("#searchSiteInput").val(matchedSite.SiteName);
                $("#searchSiteIDInput").val(matchedSite.SiteID);
                searchTextLocationSite = matchedSite.SiteID;
            }
            $(".bootbox .btn-primary").click();
        }
    });

    // Stile z-index per rendere visibile il menu
    let style = document.createElement('style');
    style.innerHTML = '.ui-autocomplete { z-index: 999999 !important; position: absolute !important; }';
    document.head.appendChild(style);
}


// filter Unità terr / Tenant  => checkBox
function onSearchLocationTenant(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div>
                <div id="checkboxContainerS" class="div-body-dialog-bootbox">
                    ${reduceSelect(tenants).map(x => `
                        <div class="check-dialog-bootbox">
                            <input type="checkbox" id="${x.value}" value="${x.value}" 
                            ${(searchTextLocationTenant && searchTextLocationTenant.includes(x.value)) ? "checked" : ""}>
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
                    searchTextLocationTenant = selectedValues;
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
                    let selectedValues = Array.from(document.querySelectorAll('#checkboxContainerS input:checked'))
                        .map(input => Number(input.value));

                     
                    stickyTable.managerValueFilter(selectedValues, th, "checkbox", reduceSelect(tenants));
                    searchTextLocationTenant = selectedValues;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }, selectAll: {
                label: bootBox_Select_All,
                className: "btn-secondary",
                callback: function () {
                    updateChecboxSelectAll("checkboxContainerS");
                    return false;
                }
            },
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("checkboxContainerS");
        $('#checkboxContainerS').click(function (e) {
            updateButtonSelectAll("checkboxContainerS");
        });

        let selectedRegion = searchTextLocationRegion;
        let selectedProvince = searchTextLocationProvince;
        let selectedSite = searchTextLocationSite;
        let selectedCity = searchTextLocationCityID;


        // Percorriamo tutti i checkbox dei tenant.
        if (selectedRegion != null || selectedProvince != null || selectedSite != null || selectedCity != null)
            $("#checkboxContainerS input[type='checkbox']").each(function () {
                let tenantId = parseInt($(this).val());

                // Verifica la validità in base ai filtri "region" e "province"
                let validForRegion = isTenantValid(tenantId, selectedRegion, 'region');
                let validForProvince = isTenantValid(tenantId, selectedProvince, 'province');
                let validForSite = isTenantValid(tenantId, selectedSite, 'site');
                let validForCity = isTenantValid(tenantId, selectedCity, 'city');

                // Se un filtro non è definito, quel controllo è considerato "valido" (true) perché non vincola la ricerca.
                let isValid = validForRegion && validForProvince && validForSite && validForCity;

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
        const region = allLocationRegions.filter(c => c.Id.toString() == selectedParam);
        return tenantId === region[0].TenantID;
    }

    if (filterType === 'province') {
        const province = allLocationProvinces.filter(c => c.Id.toString() == selectedParam);
        const region = allLocationRegions.filter(r => r.Id == province[0].ProvinceRegion)
        return tenantId === region[0].TenantID;
    }

    if (filterType === 'city') {
        const city_tmp = city.filter(c => c.CityID.toString() == selectedParam);
       return city_tmp.find(city =>  tenantId === city.TenantID )
  //  return tenantId === city_tmp[0].TenantID;
    }

    if (filterType === 'site') {
        const site = sites.some(c => c.SiteName.toLowerCase().includes(selectedParam.toLowerCase()) && c.SiteTenantID == tenantId);
        return site;
    }

    return false; // Se filterType non corrisponde a quelli previsti.
}


// filter Regione =>  select
function onSearchLocationRegion(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
        <div class="div-body-dialog-bootbox">
            <select id="searchTextLocationRegion_Select" class="form-control">
                <option value="" ${!searchTextLocationRegion ? "selected" : ""}></option>
                ${reduceSelectGeneral(allLocationRegions).map(x => `
                    <option value="${x.value}" ${searchTextLocationRegion && parseInt(searchTextLocationRegion) === x.value ? "selected" : ""}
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
                    stickyTable.managerValueFilter(selectedValue, th, "select", reduceSelectGeneral(allLocationRegions));
                    searchTextLocationRegion = selectedValue;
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
                    let selectedValue = document.getElementById("searchTextLocationRegion_Select").value || null;
                    stickyTable.managerValueFilter(selectedValue, th, "select", reduceSelectGeneral(allLocationRegions));
                    searchTextLocationRegion = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextLocationRegion_Select");
        filterRegionsOnOpen();
    });
}

// Filtro delle Regioni (update) – integra anche il controllo sul Tenant
function filterRegionsOnOpen() {
    let selectedProvince = searchTextLocationProvince;   
    let selectedCity = searchTextLocationCityID; 
    let selectedSite = searchTextLocationSite; 
    // Per il Tenant, ci aspettiamo un array; se è non vuoto lo usiamo per filtrare
    let selectedTenant = (searchTextLocationTenant && searchTextLocationTenant.length > 0) ? searchTextLocationTenant : null;

    let optionsArray = [];

    // Applichiamo il filtro solo se almeno un filtro (Provincia, Città o Tenant) è attivo
    if (selectedProvince || selectedCity || selectedTenant || selectedSite) {
        $("#searchTextLocationRegion_Select option").each(function () {
            let regionID = $(this).attr("value");
 
            let validFromProvince = !selectedProvince ||
                allLocationProvinces.some(p => p.Id == parseInt(selectedProvince) && p.ProvinceRegion == regionID);

            let validFromSite = !selectedSite ||
                filteredSites().some(p => p.SiteName.toLowerCase(selectedSite.toLowerCase()) && p.RegionID == regionID);
            
            let validFromCity = !selectedCity ||
                city.some(c => c.CityID == selectedCity && c.RegionID == regionID);

        
            let validFromTenant = !selectedTenant ||
                city.some(c => c.RegionID == regionID && selectedTenant.includes(c.TenantID));

            let isRegionValid = validFromProvince && validFromCity && validFromTenant && validFromSite;

            // Applica lo stile per indicare che l'opzione non è selezionabile se non valida
            $(this).prop("disabled", !isRegionValid)
                .css("color", isRegionValid ? "" : "#aaa")
                .css("opacity", isRegionValid ? "" : "0.6");

            optionsArray.push({ element: this, isValid: isRegionValid });
        });
        // Ordiniamo: le opzioni valide (isValid true) vengono posizionate in cima
        optionsArray.sort((a, b) => b.isValid - a.isValid);
        optionsArray.forEach(opt => $("#searchTextLocationRegion_Select").append(opt.element));
    }
}

// filter Provincia => select
function onSearchLocationProvince(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
        <div class="div-body-dialog-bootbox">
            <select id="searchTextLocationProvince_Select" class="form-control">
                <option value="" ${!searchTextLocationProvince ? "selected" : ""}></option>
                ${reduceSelectProvince(allLocationProvinces).map(x => `
                    <option value="${x.value}" ${searchTextLocationProvince && parseInt(searchTextLocationProvince) === x.value ? "selected" : ""}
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
                    stickyTable.managerValueFilter(selectedValue, th, "select", reduceSelectProvince(allLocationProvinces));
                    searchTextLocationProvince = selectedValue;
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
                    let selectedValue = document.getElementById("searchTextLocationProvince_Select").value || null;
                    stickyTable.managerValueFilter(selectedValue, th, "select", reduceSelectProvince(allLocationProvinces));
                    searchTextLocationProvince = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextLocationProvince_Select");
        filterProvincesOnOpen();
    });
}


// Filtro delle Province (update) – integra anche il controllo sul Tenant
function filterProvincesOnOpen() {
    let selectedRegion = searchTextLocationRegion;
    let selectedCity = searchTextLocationCityID;
    let selectedSite = searchTextLocationSite; 
    let selectedTenant = (searchTextLocationTenant && searchTextLocationTenant.length > 0) ? searchTextLocationTenant : null;
    let optionsArray = [];

    $("#searchTextLocationProvince_Select option").each(function () {
        let provinceRegionID = $(this).attr("data-region-id");
        let provinceValue = $(this).attr("value");
  
        let validFromRegion = !selectedRegion ||
            allLocationRegions.some(r => r.Id == parseInt(selectedRegion) && r.Id == provinceRegionID);
            
        let validFromCity = !selectedCity ||
            city.some(c => c.CityID == selectedCity && c.CityProvinceID == provinceValue);


        let validFromSite = !selectedSite ||
            filteredSites().some(p => p.SiteName.toLowerCase(selectedSite.toLowerCase()) && p.CityProvinceID == provinceValue);

        let validFromTenant = !selectedTenant ||
            city.some(c => c.CityProvinceID == provinceValue && selectedTenant.includes(c.TenantID));

        let isProvinceValid = validFromRegion && validFromCity && validFromTenant && validFromSite;

        $(this).prop("disabled", !isProvinceValid)
            .css("color", isProvinceValid ? "" : "#aaa")
            .css("opacity", isProvinceValid ? "" : "0.6");

        optionsArray.push({ element: this, isValid: isProvinceValid });
    });
    // Ordina le opzioni in modo che quelle valide risultino in cima
    optionsArray.sort((a, b) => b.isValid - a.isValid);
    optionsArray.forEach(opt => $("#searchTextLocationProvince_Select").append(opt.element));
}


// filter città => select
function onSearchLocationCity(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
        <div class="div-body-dialog-bootbox">
            <input type="text" id="searchCityInput" value="${searchTextLocationCity || ''}" class="form-control" placeholder="Cerca città...">
            <input type="hidden" id="searchCityIDInput" value="${searchTextLocationCityID || ''}">
        </div>
        `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {

                    stickyTable.managerValueFilter(null, th, "autocompleteselect", reduceSelectCity(city));
                    searchTextLocationCity = null;
                    searchTextLocationCityID = null;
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

                    let selectedValue = document.getElementById("searchCityInput").value || null;
                    let selectedIDValue = document.getElementById("searchCityIDInput").value || null;

                    if (selectedIDValue == null && (selectedValue != null && selectedValue != '')) {
                        selectedIDValue = city.find(l => l.CityName.toLowerCase() === selectedValue.toLowerCase())?.CityID;
                    }


                     if (selectedIDValue != undefined) {
                        stickyTable.managerValueFilter(selectedValue, th, "autocompleteselect", reduceSelectCity(city));
                        searchTextLocationCity = selectedValue;
                        searchTextLocationCityID = selectedIDValue;
                        pagingPageNumber = 0;
                        getNextPage();
                    }
            
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchCityInput");
        initializeAutocomplete();
    });
}


// Inizializza l’autocomplete sul campo #searchCityInput per le città
function initializeAutocomplete() {
    $("#searchCityInput").autocomplete({
        source: function (request, response) {
            let selectedSite = searchTextLocationSite;
            let selectedRegion = searchTextLocationRegion;
            let selectedProvince = searchTextLocationProvince;
            let selectedTenant = (searchTextLocationTenant && searchTextLocationTenant.length > 0) ? searchTextLocationTenant : null;

            // Eseguiamo il filtraggio in modo asincrono per non bloccare la UI
            setTimeout(function () {
                let filteredSites = sites.filter(s =>
                    (!selectedSite || s.SiteName.toLowerCase().includes(selectedSite.toLowerCase())) &&
                    (!selectedRegion || s.RegionID == selectedRegion) &&
                    (!selectedProvince || s.CityProvinceID == selectedProvince) &&
                    (!selectedTenant || selectedTenant.includes(s.SiteTenantID))
                );

                let filteredCities = city.filter(c =>
                    (!selectedRegion || c.RegionID == selectedRegion) &&
                    (!selectedProvince || c.CityProvinceID == selectedProvince) &&
                    (!selectedTenant || selectedTenant.includes(c.TenantID)) &&
                    (!selectedSite || filteredSites.some(site => site.SiteName.toLowerCase().includes(selectedSite.toLowerCase()) && site.SiteCityID === c.CityID)) &&
                    c.CityName.toLowerCase().includes(request.term.toLowerCase())
                );


                // Ordiniamo le città in modo che quelle valide (che rispettano tutti i filtri) vengano in cima
                filteredCities.sort((a, b) => {
                    let isAValid = (!selectedRegion || a.RegionID == selectedRegion) &&
                        (!selectedProvince || a.CityProvinceID == selectedProvince) &&
                        (!selectedTenant || selectedTenant.includes(a.TenantID));
                    let isBValid = (!selectedRegion || b.RegionID == selectedRegion) &&
                        (!selectedProvince || b.CityProvinceID == selectedProvince) &&
                        (!selectedTenant || selectedTenant.includes(b.TenantID));
                    return isBValid - isAValid; // Le validità (true=1) vengono ordinate in modo decrescente
                });

                // Limitiamo a max 50 risultati per prestazioni ottimali
                response(filteredCities.slice(0, 50).map(c => ({
                    label: c.CityName,
                    value: c.CityName,
                    cityID: c.CityID
                })));
            }, 0);
        },
        minLength: 1, // Attiva il suggerimento dopo almeno 1 carattere
        delay: 300,  // Debounce per ridurre il numero di richieste
        select: function (event, ui) {
            let selectedCity = city.find(c => c.CityID === ui.item.cityID);

            searchTextLocationCityID = ui.item.cityID;
            searchTextLocationCity = ui.item.value;

            $("#searchCityInput").val(ui.item.value);
            $("#searchCityIDInput").val(ui.item.cityID);

        }
    });
    $("#searchCityInput").on("keypress", function (event) {
        if (event.key === "Enter") {
            let enteredCityName = $(this).val().trim();
            let matchedCity = city.find(c => c.CityName.toLowerCase() === enteredCityName.toLowerCase());

            if (matchedCity) {
                searchTextLocationCity = matchedCity.CityName;
                searchTextLocationCityID = matchedCity.CityID;

                $("#searchCityInput").val(matchedCity.CityName);
                $("#searchCityIDInput").val(matchedCity.CityID);
            }
            $(".bootbox .btn-primary").click();
        }
    });
    // Aggiunge lo stile necessario per l'autocomplete (per essere visibile sopra ogni elemento)
    var style = document.createElement('style');
    style.innerHTML = '.ui-autocomplete { z-index: 999999 !important; position: absolute !important; }';
    document.head.appendChild(style);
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
function reduceSelectType(list) {

    return list.map(item => ({
        text: item.DeviceTypeName,
        value: item.DeviceTypeID,
    }));
}
function reduceSelectProvince(list) {

    return list.map(item => ({
        text: item.Name,
        value: item.Id,
        ProvinceRegion: item.ProvinceRegion
    }));
}
function reduceSelectSite(list) {

    return list.map(item => ({
        text: item.SiteName,
        value: item.SiteID,
        RegionID: item.RegionID,
        SiteTenantID: item.SiteTenantID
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

function reduceSelectCity(list) {

    return list.map(item => ({
        text: item.CityName,
        value: item.CityID,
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

    stickyTable.resetAllFilter(filterConfig, 'location')
    pagingPageNumber = 0;
    getNextPage();
}

/*  TOOGLE ASC-DESC  */ // tab
function toggleDescAsc(event) {
    stickyTable.toggleDescAsc(event);
    var obj = mappingAcsLocationForSearch()
    _api("GetObjObj", "Location", "LocationFilterGet", obj, getItem);
}


function getItem(result) {
 

    if (result.length == 0)
        $.alert(msgItemNotFound, { type: 'info' });
    else {
        $("#tblData")[0].style.visibility = "visible";
       // $("#tdPaging")[0].style.visibility = "visible";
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
            inputElement.value = result.List.length; // Usa la variabile di ambiente
            inputElement.onchange = newGet;

            // Inserisci l'input PRIMA di numRecTotale
            targetElement.parentNode.insertBefore(inputElement, targetElement);
        }
        //        $("#numRecTotale").text(result.length + "/" + result[0].TotalCount);

        $("#numRecTotale").text("/" + result._TotalCount);
    }

    items = result.List;

    if (typeof result== "undefined")
        updatePaging(0, 0, items, onSelectionChanged, buildVmEval);
    else {
        if (pagingPageNumber > result._TotalPages)
            pagingPageNumber--;

        updatePaging(result._TotalCount, result._TotalPages, items, onSelectionChanged, buildVmEval);
    }
}

function getNextPage() {
    pagingPageNumber++;
    //  LocationFilterGet

    var obj = mappingAcsLocationForSearch()
    _api("GetObjObj", "Location", "LocationFilterGet", obj, getItem);

    // _api("GetList", "Location", "LocationAdminGet", "0/0/0/0/" + pagingPageNumber + "/" + pagingPageSize + "/" + searchText, getItem);
}

function getPrevPage() {

    pagingPageNumber--;
    var obj = mappingAcsLocationForSearch()
    _api("GetObjObj", "Location", "LocationFilterGet", obj, getItem);
    //_api("GetList", "Location", "LocationAdminGet", "0/0/0/0/" + pagingPageNumber + "/" + pagingPageSize + "/" + searchText, getItem);
}

function getSite(result) {
    sites = result;
}

function getPlan(result) {
    plans = result;
}

function getParentLocation(result) {
    parentLocations = result;
}

function getTenant(result) {
    tenants = result;
}

// Caricamento lookup Gender-type
function getLookup(res) {

    allLocationRegions = res.Regions;
    allLocationRegions2 = res.Regions

    allLocationProvinces = res.Provinces;
    allLocationProvinces2 = res.Provinces;
}
function getCity(result) {
    city = result;
}
function dataGet() {
    _api("getList", "City", "CityGet", "", getCity);
    _api("getObj", "LookupService", "LookupServiceGet", "", getLookup);
    _api("getList", "Site", "SiteGet", "0/NULL/NULL/NULL/NULL/0/0", getSite);
    _api("getList", "Plan", "PlanGet", "0/0/0/0/NULL/NULL", getPlan);
    _api("GetList", "Location", "LocationGet", "0/0/0/0/0/0/NULL", getParentLocation);
    _api("getList", "Tenant", "TenantGet", "0/NULL/0/0", getTenant);
}

var currPlanFileName;

function onFileSelect(evt) {
    var files = evt.target.files;

    for (var i = 0, f; f = files[i]; i++) {

        if (!f.type.match('image.*')) {

            imgOk = false;
            continue;
        }

        var reader = new FileReader();

        currPlanFileName = f.name;

        reader.onload = (function (theFile) {
            return function (e) {
                var image = new Image();
                image.src = e.target.result;
                pagingViewModel.selectedPlanFileName(currPlanFileName);

                //salto i controlli per supportare le immagini SVG
                if (image.width > maxImageWidth || image.height > maxImageWidth) {
                    bootbox.alert("§§MSG/IMG_WIDTH " + maxImageWidth + " pixels.");
                    return;
                }
                if (e.loaded / 1000000 > maxImageSize) {
                    bootbox.alert("§§MSG/IMG_SIZE " + maxImageSize + "MB.");
                    return;
                }

                $("#imgPlanImage")[0].src = e.target.result;
                imgOk = true;
            };
        })(f);

        reader.readAsDataURL(f);
    }
}

var isUpdating = false;

$(document).ready(function () {
    document.getElementById("paging-control").innerHTML = pagingControlStr;

    // Inizializzazione // tab
    stickyTable = new StickyTable('tblData', nameUniqueTable)

    dataGet();

    $(document).ajaxStop(function () {
        $(this).unbind("ajaxStop");

        buildVmEval = "self.Site = ko.observableArray(" + JSON.stringify(sites) + ");" +
            "self.Plan = ko.observableArray(" + JSON.stringify(plans) + ");" +
            "self.selectedPlanFileName = ko.observable();" +
            "self.ParentLocation = ko.observableArray(" + JSON.stringify(parentLocations) + ");" +
            "self.selectedSiteID = ko.observable();" +
            "self.selectedParentLocationID = ko.observable();" +
            "self.selectedTenantID = ko.observable();" +
            "self.Tenants = ko.observableArray(" + JSON.stringify(tenants) + ");" +
            "self.filteredPlans = ko.computed(function () {" +
            "if (!self.selectedSiteID())" +
            "return self.Plan();" +
            "return ko.utils.arrayFilter(self.Plan(), function (x) {" +
            "return (x.PlanSiteID === self.selectedSiteID());" +
            "});}, this);" +
            "self.filteredSites = ko.computed(function () {" +
            "if (!self.selectedTenantID())" +
            "return self.Site();" +
            "return ko.utils.arrayFilter(self.Site(), function (x) {" +
            "return (x.SiteTenantID === self.selectedTenantID());" +
            "});}, this);" +
            "self.filteredLocations = ko.computed(function () {" +
            "if (!self.selected() || !self.selectedSiteID())" +
            "return [];" +
            "return ko.utils.arrayFilter(self.ParentLocation(), function (x) {" +
            "return (x.LocationSiteID === self.selectedSiteID()) && (x.LocationID !== self.selected().LocationID);" +
            "});}, this);";


        pagingPageSize = pageSize;
        getNextPage();
        setDefaultFocus();

        $("#files")[0].addEventListener('change', onFileSelect, false);

    });
});

function mappingAcsLocationForSearch() {

    /*
    var searchTextLocationID, searchTextLocationName, searchTextLocationSaitID, searchTextLocationSourceID,
    searchTextLocationSite, searchTextLocationTenant,searchTextLocationRegion, searchTextLocationProvince, searchTextLocationCity = null;
    */

    // ORDER
    // console.log(stickyTable.orderTableX)
    let prop_order = order_prop = null;

    if (stickyTable.orderTableX != null) {
        prop_order = stickyTable.orderTableX.split('-');
        order_prop = filterConfig.filter(x => x.field == prop_order[1]);
    }


    var item = {
        LocationID: mapIdObj(searchTextLocationID),
        LocationName: searchTextLocationName,
        EnelSaitID: searchTextLocationSaitID,
        EnelSourceID: searchTextLocationSourceID,
        LocationSiteID: null,
        SiteName: searchTextLocationSite,
        RegionID: mapIdObj(searchTextLocationRegion),
        ProvinceID: mapIdObj(searchTextLocationProvince),
        SiteCityID: mapIdObj(searchTextLocationCityID),
        TenantIDs: searchTextLocationTenant,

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

function setRegionForm() {
    if (!self.selectedSiteID()) return null;
    let site = sites.find(s => s.SiteID == self.selectedSiteID()); 
    return site ? site.RegionName : null;
}
function setProvinceForm() {
    if (!self.selectedSiteID()) return null;
    let site = sites.find(s => s.SiteID == self.selectedSiteID());
    return site ? site.ProvinceName : null;
}
function setCityForm() {
    if (!self.selectedSiteID()) return null;
    let site = sites.find(s => s.SiteID == self.selectedSiteID());
    return site ? site.CityName : null;
}

/*  RICARICA LA PAGINA CON L'INPUT NUMBER  numRecTotale */  // tab contatore
function newGet(e) {
    let value = parseInt(e.target.value);

    if (isNaN(value) || value < 1) {
        e.target.value = 1;
        value = 1;
    } else if (value > 100) {
      //  $.alert('ATTENZIONE: Per non appesantire l\'esperienza utente si consiglia di non superare le 100 righe', { type: 'warning', closeTime: 3000 });

    }
    e.target.blur();
    e.target.focus();
    pagingPageNumber = 0;
    pagingPageSize = value;
    //LoadPresetViewTable();
    getNextPage();

}

var items, tenants, siteSubtype, siteType;
var pageSize = 10;
var imgOk = false;
var searchText = null;
var searchRegionText = null;
var searchProvinceText = null;
var siteTenants;
var city;


var stickyTable = null;
var loadPresetScheduled = false;
var presetFilter = null;

const nameFilterDB = 'TableColumns_AcsSite';
const nameUniqueTable = 'ConfigSite1';

var searchTextSiteID, searchTextSiteTenant, searchTextSiteName, searchTextSiteType,
    searchTextSiteSubType, searchTextSiteEnelSaitID, searchTextSiteEnelSourceID, searchTextSiteRegion, searchTextSiteProvince,
    searchTextSiteCity = null;

var allSiteRegions, allSiteRegions2, allSiteProvinces, allSiteProvinces2 = null;

//RDD search
var searchFilterDeafult = {
    "searchText": null,
    "searchRegionText": null,
    "searchProvinceText": null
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
    }
    else
        $.alert(msgDataUpdateError);

    pagingPageNumber--;
    getNextPage();
}

function selectedID() {
    var item = pagingViewModel.selected();
    if (item == null) return null;
    return typeof item.SiteID == "function" ? item.SiteID() : item.SiteID;
}

function setDefaultFocus() {
    setTimeout(function () { $("#txtSiteName")[0].focus() }, 100);
}

function setNewItemMode() {
    pagingViewModel.select(-1, null);

    $("#txtSiteName")[0].value = "";
    $("#txtSiteDescr")[0].value = "";
    $("#btnNew")[0].style.visibility = "hidden";
    $("#btnConfirm")[0].value = "§§BTN/CREATE";
    $("#btnDelete")[0].className = "formButtonDisabled";
    $("#btnSetPosition")[0].className = "formButtonDisabled";
    $("#ddlSiteSubtypeID")[0].selectedIndex = 0;
    pagingViewModel.selectedSiteCityID._manualChange = false;
    pagingViewModel.selectedSiteCityID(0);
    pagingViewModel.selectedSiteCityID._manualChange = true;
    pagingViewModel.selectedTypeID(0);
    pagingViewModel.selectedSubtypeID(0);
    setDefaultFocus();
}

function onSelectionChanged() {
    
    if (selectedID() != null) {
        $("#btnNew")[0].style.visibility = "visible";
        $("#btnConfirm")[0].value = "§§BTN/SAVE";
        $("#btnDelete")[0].className = "formButton";
        $("#btnSetPosition")[0].className = "formButton";
        siteTenantGet();
        pagingViewModel.selectedSiteCityID._manualChange = false;
        pagingViewModel.selectedSiteCityID(pagingViewModel.selected().CityID);
        pagingViewModel.selectedSiteCityID._manualChange = true;
        // Settagio Type e subType
        var type_ID = siteSubtype.filter(x => x.SiteSubtypeID == pagingViewModel.selected().SiteSubtypeID)[0]?.SiteTypeID;
        pagingViewModel.selectedTypeID(type_ID);
        pagingViewModel.selectedSubtypeID(pagingViewModel.selected().SiteSubtypeID);
      
    }
}

function btnOnNew() {
    setNewItemMode();
}

function updateItem() {
    _api("GetIntObj", "Site", "SiteUpd", {
        SiteID: selectedID(),
        SiteName: $("#txtSiteName")[0].value,
        SiteDescr: $("#txtSiteDescr")[0].value,
        EnelSaitID: $("#txtSiteEnelSaitID")[0].value,
        EnelSourceID: $("#txtSiteEnelSourceID")[0].value,
        SiteLatitude: $("#txtSiteLatitude")[0].value,
        SiteLongitude: $("#txtSiteLongitude")[0].value,
        SiteCityID: pagingViewModel.selected() ? pagingViewModel.selected().CityID : pagingViewModel.selectedSiteCityID(),
        SiteSubtypeID: pagingViewModel.selectedSubtypeID()
    }, itemUpd);
}

function btnOnConfirm() {
    var msg = "", item;

    if ($("#txtSiteName")[0].value == "") {
        msg = "§§MSG/SELECT_NAME";
        item = $("#txtSiteName")[0];
    }
    else if (!pagingViewModel.selectedTypeID()) {
        msg = "§§MSG/SELECT_TYPE";
        item = $("#ddlSiteTypeID")[0];
    }
    else if (!pagingViewModel.selectedSubtypeID()) {
        msg = "§§MSG/SELECT_SUBTYPE";
        item = $("#ddlSiteSubtypeID")[0];
    }
    else if (!pagingViewModel.selectedSiteCityID()) {
        msg = "§§MSG/SELECT_CITY";
        item = $("#ddlSiteCity")[0];
    }

    if ($("#txtSiteEnelSaitID")[0].value.length >50) {
        msg = "§§MSG/MAX_ENELSAIT";
        item = $("#txtSiteEnelSaitID")[0];
    }
    if ($("#txtSiteEnelSourceID")[0].value.length > 50) {
        msg = "§§MSG/MAX_ENELSOURCE";
        item = $("#txtSiteEnelSourceID")[0];
    }
    /*
            SiteLatitude: $("#txtSiteLatitude")[0].value,
        SiteLongitude: $("#txtSiteLongitude")[0].value,
        SiteCityID: pagingViewModel.selected() ? pagingViewModel.selected().CityID : pagingViewModel.selectedSiteCityID(),
        SiteSubtypeID: pagingViewModel.selectedSubtypeID()
    */
    if (pagingViewModel.selected()) {
        if (pagingViewModel.selected().SiteLatitude != $("#txtSiteLatitude")[0].value) {
            $.alert('Change latitudine', { type: 'warning', closeTime: 300000 });

        }
        if (pagingViewModel.selected().SiteLongitude != $("#txtSiteLongitude")[0].value) {
            $.alert('Change longitudine', { type: 'warning', closeTime: 300000 });

        }
    }
    if (msg != "")
        bootbox.alert(msg, function (result) { setTimeout(function () { item.focus() }, 100); });
    else
        updateItem();
}

function btnOnDelete() {
    bootbox.confirm("§§MSG/DELETE", function (result) {
        if (result)
            _api("GetInt", "Site", "SiteDel", selectedID(), itemUpd);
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

function onRegionSearch() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchRegionText,
        callback: function (result) {
            result != null ? $("#searchRegionText_Reset").css("display", "inline") : $("#searchRegionText_Reset").css("display", "none");
            searchRegionText = result;
            pagingPageNumber = 0;
            getNextPage();
        }
    });
}

function onProvinceSearch() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchProvinceText,
        callback: function (result) {
            result != null ? $("#searchProvinceText_Reset").css("display", "inline") : $("#searchProvinceText_Reset").css("display", "none");
            searchProvinceText = result;
            pagingPageNumber = 0;
            getNextPage();
        }
    });
}

/* ZONA SEARCH BOOTBOX */

// filter ID  => number
function onSearchSiteID(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="number" id="searchTextSiteID_Input"
                    value="${searchTextSiteID && searchTextSiteID !== 0 ? searchTextSiteID : ''}" 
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
                    searchTextSiteID = selectedValue;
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
                    let selectedValue = Number(document.getElementById("searchTextSiteID_Input").value);
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextSiteID = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextSiteID_Input");
        activeDragBootbox();
    });
}

// filter Name   => string
function onSearchSiteName(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="text" id="searchTextSiteName_Input" value="${searchTextSiteName || ''}" class="form-control"/>
            </div>
        `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    let selectedValue = null;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextSiteName = selectedValue;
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
                    let selectedValue = document.getElementById("searchTextSiteName_Input").value;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextSiteName = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextSiteName_Input");
        activeDragBootbox();
    });
}

// filter SAIT   => string
function onSearchSiteEnelSAIT(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="text" id="searchTextSiteEnelSaitID_Select" value="${searchTextSiteEnelSaitID || ''}" class="form-control"/>
            </div>
        `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    let selectedValue = null;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextSiteEnelSaitID = selectedValue;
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
                    let selectedValue = document.getElementById("searchTextSiteEnelSaitID_Select").value;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextSiteEnelSaitID = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextSiteEnelSaitID_Select");
        activeDragBootbox();
    });
}


// filter SOURCE   => string
function onSearchSiteEnelSOURCE(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="text" id="searchTextSiteEnelSourceID_Select" value="${searchTextSiteEnelSourceID || ''}" class="form-control"/>
            </div>
        `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    let selectedValue = null;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextSiteEnelSourceID = selectedValue;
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
                    let selectedValue = document.getElementById("searchTextSiteEnelSourceID_Select").value;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextSiteEnelSourceID = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextSiteEnelSourceID_Select");
        activeDragBootbox();
    });
}


// filter Unità terr / Tenant  => checkBox
function onSearchSiteTenant(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div>
                <div id="checkboxContainerS" class="div-body-dialog-bootbox">
                    ${reduceSelect(tenants).map(x => `
                        <div class="check-dialog-bootbox">
                            <input type="checkbox" id="${x.value}" value="${x.value}" 
                            ${(searchTextSiteTenant && searchTextSiteTenant.includes(x.value)) ? "checked" : ""}>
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
                    searchTextSiteTenant = selectedValues;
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
                    searchTextSiteTenant = selectedValues;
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
        let selectedRegion = searchTextSiteRegion;
        let selectedProvince = searchTextSiteProvince;
        let selectedSite = searchTextSiteName;
        let selectedCity = searchTextSiteCity;


        // Percorriamo tutti i checkbox dei tenant.
        if (selectedRegion != null || selectedProvince != null || selectedSite != null || selectedCity != null)
            $("#checkboxContainerS input[type='checkbox']").each(function () {
                let tenantId = parseInt($(this).val());

                // Verifica la validità in base ai filtri "region" e "province"
                let validForRegion = isTenantValid(tenantId, selectedRegion, 'region');
                let validForProvince = isTenantValid(tenantId, selectedProvince, 'province');
                let validForSite = true;  //  isTenantValid(tenantId, selectedSite, 'site');        //  DISATTIVATA AL MOMENTO
                let validForCity = isTenantValid(tenantId, selectedCity, 'city');
 
                // Se un filtro non è definito, quel controllo è considerato "valido" (true) perché non vincola la ricerca.
                let isValid = validForRegion && validForProvince && validForSite && validForCity;

                $(this).prop("disabled", !isValid);
                if (!isValid) {
                    $(this).siblings("label").css({ "color": "#aaa", "opacity": "0.6" });
                }
            });
        activeDragBootbox();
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
        return city_tmp.find(city => tenantId === city.TenantID)
        //  return tenantId === city_tmp[0].TenantID;
    }

    if (filterType === 'site') {
        const site = sites.some(c => c.SiteName.toLowerCase().includes(selectedParam.toLowerCase()) && c.SiteTenantID == tenantId);
        return site;
    }

    return false; // Se filterType non corrisponde a quelli previsti.
}


// filter Tipo => select
function onSearchSiteType(th, name_column) {
    return;
    // disabilitato TMP
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
        <div class="div-body-dialog-bootbox">
            <select id="searchTextSiteType_Select" class="form-control">
                <option value="" ${!searchTextSiteType ? "selected" : ""}></option>
                ${reduceSelectType(siteType).map(x => `
                    <option value="${x.value}" ${searchTextSiteType && parseInt(searchTextSiteType) === x.value ? "selected" : ""}>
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
                    stickyTable.managerValueFilter(selectedValue, th, "select", reduceSelectType(siteType));
                    searchTextSiteType = selectedValue;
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
                    let selectedValue = document.getElementById("searchTextSiteType_Select").value || null;
                    stickyTable.managerValueFilter(selectedValue, th, "select", reduceSelectType(siteType));
                    searchTextSiteType = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextSiteType_Select");
        activeDragBootbox();
    });
}

// filter sotto-tipo => select
function onSearchSiteSubType(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
        <div class="div-body-dialog-bootbox">
            <select id="searchTextSiteSubType_Select" class="form-control">
                <option value="" ${!searchTextSiteSubType ? "selected" : ""}></option>
                ${reduceSelectGeneral(siteSubtype).map(x => `
                    <option value="${x.value}" ${searchTextSiteSubType && parseInt(searchTextSiteSubType) === x.value ? "selected" : ""}>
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
                    stickyTable.managerValueFilter(selectedValue, th, "select", reduceSelectGeneral(siteSubtype));
                    searchTextSiteSubType = selectedValue;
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
                    let selectedValue = document.getElementById("searchTextSiteSubType_Select").value || null;
                    stickyTable.managerValueFilter(selectedValue, th, "select", reduceSelectGeneral(siteSubtype));
                    searchTextSiteSubType = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextSiteSubType_Select");
        activeDragBootbox();
    });
}


// filter Regione =>  select
function onSearchSiteRegion(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
        <div class="div-body-dialog-bootbox">
            <select id="searchTextSiteRegion_Select" class="form-control">
                <option value="" ${!searchTextSiteRegion ? "selected" : ""}></option>
                ${reduceSelectGeneral(allSiteRegions).map(x => `
                    <option value="${x.value}" ${searchTextSiteRegion && parseInt(searchTextSiteRegion) === x.value ? "selected" : ""}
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
                    stickyTable.managerValueFilter(selectedValue, th, "select", reduceSelectGeneral(allSiteRegions));
                    searchTextSiteRegion = selectedValue;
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
                    let selectedValue = document.getElementById("searchTextSiteRegion_Select").value || null;
                    stickyTable.managerValueFilter(selectedValue, th, "select", reduceSelectGeneral(allSiteRegions));
                    searchTextSiteRegion = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextSiteRegion_Select");
        filterRegionsOnOpen();
        activeDragBootbox();
    });
}
// Filtro delle Regioni (update) – integra anche il controllo sul Tenant
function filterRegionsOnOpen() {
    let selectedProvince = searchTextSiteProvince;  // valore (singolo) o null
    let selectedCity = searchTextSiteCity;          // valore (singolo) o null
    // Per il Tenant, ci aspettiamo un array; se è non vuoto lo usiamo per filtrare
    let selectedTenant = (searchTextSiteTenant && searchTextSiteTenant.length > 0) ? searchTextSiteTenant : null;

    let optionsArray = [];

    // Applichiamo il filtro solo se almeno un filtro (Provincia, Città o Tenant) è attivo
    if (selectedProvince || selectedCity || selectedTenant) {
        $("#searchTextSiteRegion_Select option").each(function () {
            let regionID = $(this).attr("value");

            // Condizione basata sulla Provincia:
            // Se una provincia è selezionata, controlliamo che esista una provincia (in allSiteProvinces)
            // il cui ID corrisponda a quella selezionata e che sia legata a questo regionID.
            let validFromProvince = !selectedProvince ||
                allSiteProvinces.some(p => p.Id == parseInt(selectedProvince) && p.ProvinceRegion == regionID);

            // Condizione basata sulla Città:
            // Se è selezionata una città, verifichiamo che almeno una città abbia questo regionID.
            let validFromCity = !selectedCity ||
                city.some(c => c.CityName == selectedCity && c.RegionID == regionID);

            // Condizione basata sul Tenant:
            // Se è selezionato un Tenant, facciamo in modo di accettare solo se esiste almeno una città
            // che appartiene a questo regionID e che il suo TenantID sia presente nell'array selectedTenant.
            let validFromTenant = !selectedTenant ||
                city.some(c => c.RegionID == regionID && selectedTenant.includes(c.TenantID));

            let isRegionValid = validFromProvince && validFromCity && validFromTenant;

            // Applica lo stile per indicare che l'opzione non è selezionabile se non valida
            $(this).prop("disabled", !isRegionValid)
                .css("color", isRegionValid ? "" : "#aaa")
                .css("opacity", isRegionValid ? "" : "0.6");

            optionsArray.push({ element: this, isValid: isRegionValid });
        });
        // Ordiniamo: le opzioni valide (isValid true) vengono posizionate in cima
        optionsArray.sort((a, b) => b.isValid - a.isValid);
        optionsArray.forEach(opt => $("#searchTextSiteRegion_Select").append(opt.element));
    }
}


// filter Provincia => select
function onSearchSiteProvince(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
        <div class="div-body-dialog-bootbox">
            <select id="searchTextSiteProvince_Select" class="form-control">
                <option value="" ${!searchTextSiteProvince ? "selected" : ""}></option>
                ${reduceSelectProvince(allSiteProvinces).map(x => `
                    <option value="${x.value}" ${searchTextSiteProvince && parseInt(searchTextSiteProvince) === x.value ? "selected" : ""}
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
                    stickyTable.managerValueFilter(selectedValue, th, "select", reduceSelectProvince(allSiteProvinces));
                    searchTextSiteProvince = selectedValue;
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
                    let selectedValue = document.getElementById("searchTextSiteProvince_Select").value || null;
                    stickyTable.managerValueFilter(selectedValue, th, "select", reduceSelectProvince(allSiteProvinces));
                    searchTextSiteProvince = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextSiteProvince_Select");
        filterProvincesOnOpen();
        activeDragBootbox();
    });
}
// Filtro delle Province (update) – integra anche il controllo sul Tenant
function filterProvincesOnOpen() {
    let selectedRegion = searchTextSiteRegion;
    let selectedCity = searchTextSiteCity;
    let selectedTenant = (searchTextSiteTenant && searchTextSiteTenant.length > 0) ? searchTextSiteTenant : null;
    let optionsArray = [];

    $("#searchTextSiteProvince_Select option").each(function () {
        let provinceRegionID = $(this).attr("data-region-id");
        let provinceValue = $(this).attr("value");

        // Condizione in base alla Regione: se una regione è selezionata, la provincia deve appartenere a quella Regione.
        let validFromRegion = !selectedRegion ||
            allSiteRegions.some(r => r.Id == parseInt(selectedRegion) && r.Id == provinceRegionID);

        // Condizione in base alla Città: se una città è selezionata, deve esistere almeno una città
        // la cui provincia (_CityProvinceID_) corrisponda al valore corrente.
        let validFromCity = !selectedCity ||
            city.some(c => c.CityName == selectedCity && c.CityProvinceID == provinceValue);

        // Condizione in base al Tenant: se un tenant è selezionato, almeno una città in questa provincia
        // deve avere un TenantID incluso nei tenant selezionati.
        let validFromTenant = !selectedTenant ||
            city.some(c => c.CityProvinceID == provinceValue && selectedTenant.includes(c.TenantID));

        let isProvinceValid = validFromRegion && validFromCity && validFromTenant;

        $(this).prop("disabled", !isProvinceValid)
            .css("color", isProvinceValid ? "" : "#aaa")
            .css("opacity", isProvinceValid ? "" : "0.6");

        optionsArray.push({ element: this, isValid: isProvinceValid });
    });
    // Ordina le opzioni in modo che quelle valide risultino in cima
    optionsArray.sort((a, b) => b.isValid - a.isValid);
    optionsArray.forEach(opt => $("#searchTextSiteProvince_Select").append(opt.element));
}


// filter città => select
function onSearchSiteCity(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
        <div class="div-body-dialog-bootbox">
            <input type="text" id="searchCityInput" value="${searchTextSiteCity || ''}" class="form-control" placeholder="Cerca città...">
        </div>
    `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    let selectedValue = null;
                    stickyTable.managerValueFilter(selectedValue, th, "autocompleteselect", reduceSelectCity(city));
                    searchTextSiteCity = selectedValue;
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
                    stickyTable.managerValueFilter(selectedValue, th, "autocompleteselect", reduceSelectCity(city));
                    searchTextSiteCity = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchCityInput");
        initializeAutocomplete();
        activeDragBootbox();
    });
}
// Inizializza l’autocomplete sul campo #searchCityInput per le città
function initializeAutocomplete() {
    $("#searchCityInput").autocomplete({
        source: function (request, response) {
            let selectedRegion = searchTextSiteRegion;
            let selectedProvince = searchTextSiteProvince;
            let selectedTenant = (searchTextSiteTenant && searchTextSiteTenant.length > 0) ? searchTextSiteTenant : null;

            // Eseguiamo il filtraggio in modo asincrono per non bloccare la UI
            setTimeout(function () {
                let filteredCities = city.filter(c =>
                    (!selectedRegion || c.RegionID == selectedRegion) &&
                    (!selectedProvince || c.CityProvinceID == selectedProvince) &&
                    (!selectedTenant || selectedTenant.includes(c.TenantID)) &&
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
                response(filteredCities.slice(0, 50).map(c => c.CityName));
            }, 0);
        },
        minLength: 1, // Attiva il suggerimento dopo almeno 1 carattere
        delay: 300,  // Debounce per ridurre il numero di richieste
        select: function (event, ui) {
            let selectedCity = city.find(c => c.CityName === ui.item.value);
            // Salviamo (ad es.) il nome della città (o l'ID, a seconda delle necessità)
            searchTextSiteCity = selectedCity.CityName;
        }
    });

    // Aggiunge lo stile necessario per l'autocomplete (per essere visibile sopra ogni elemento)
    var style = document.createElement('style');
    style.innerHTML = '.ui-autocomplete { z-index: 999999 !important; position: absolute !important; }';
    document.head.appendChild(style);
}

/*  Funzione che mappa i tenant disponivbili */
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
        text: item.SiteTypeName,
        value: item.SiteTypeID,
    }));
}

function reduceSelectProvince(list) {

    return list.map(item => ({
        text: item.Name,
        value: item.Id,
        ProvinceRegion: item.ProvinceRegion
    }));
}

function reduceSelectCity(list) {

    return list.map(item => ({
        text: item.CityName,
        value: item.CityID,
    }));
}

function attachFocusAndEnter(elementId) {
    const element = document.getElementById(elementId);
    if (!element) return;

    // Imposta il focus sull'elemento
    element.focus();

    // Aggiunge un listener per il keydown
    element.onkeydown = function (e) {
        if (e.key === 'Enter') { // Simula il click sul pulsante Applica 
            let confirmButton = document.querySelector(".bootbox .btn-primary"); // Trova il pulsante OK 
            if (confirmButton) {
                confirmButton.click();
            }
        }
    }
}
// Clear All filter
function clearAllFilter() {

    stickyTable.resetAllFilter(filterConfig, 'site')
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

        $("#numRecTotale").text("/" + result._TotalCount);
        //$("#numRecTotale").text(result.length + "/" + result[0]._TotalCount);
    }

    items = result.List;
    
    if (typeof result == "undefined")
        //updatePaging(0, 0, items, onSelectionChanged, buildVmEval);
        updatePagingFilterTable(0, 0, items, onSelectionChanged, buildVmEval, nameUniqueTable);
    else {
        if (pagingPageNumber > result._TotalPages)
            pagingPageNumber--;

        updatePagingFilterTable(result._TotalCount, result._TotalPages, items, onSelectionChanged, buildVmEval, nameUniqueTable);
        //updatePaging(result._TotalCount, result._TotalPages, items, onSelectionChanged, buildVmEval);
    }
}

function getNextPage() {
    pagingPageNumber++;

    var orderBy = "NULL";

    if (pagingViewModel)
        orderBy = pagingViewModel.OrderBy();

    var obj = mappingSiteForSearch()

    _api("GetObjObj", "Site", "SiteFilterGet", obj, getItem);

   // _api("GetList", "Site", "SiteGet", "0/" + searchText + "/" + searchProvinceText + "/" + searchRegionText + "/" + orderBy + "/" + pagingPageNumber + "/" + pagingPageSize, getItem);
}

function getPrevPage() {
    pagingPageNumber--;

    var obj = mappingSiteForSearch()
     _api("GetObjObj", "Site", "SiteFilterGet", obj, getItem);
   //_api("GetList", "Site", "SiteGet", "0/" + searchText + "/" + searchProvinceText + "/" + searchRegionText + "/NULL/" + pagingPageNumber + "/" + pagingPageSize, getItem);
}

function getTenant(result) {
    tenants = result;
}

function getCity(result) {
    city = result;
}

function getSiteSubtype(result) {
    siteSubtype = result;
}

function getSiteType(result) {
    siteType = result;
}

function dataGet() {
    _api("getList", "Tenant", "TenantGet", "0/NULL/0/0", getTenant);
    _api("getList", "City", "CityGet", "", getCity);
    _api("getList", "Site", "SiteTypeGet", "", getSiteType);  // getSiteType
    _api("getList", "Site", "SiteSubtypeGet", "", getSiteSubtype);  
    _api("getObj", "LookupService", "LookupServiceGet", "", getLookup);

}

 
// Caricamento lookup Gender-type
function getLookup(res) {

    debugger;

    allSiteRegions = res.Regions;
    allSiteRegions2 = res.Regions

    allSiteProvinces = res.Provinces;
    allSiteProvinces2 = res.Provinces;
    /*
    var allSiteRegions, allSiteRegions2, allSiteProvince, allSiteProvince2 = null;

     allAcsGender = allAcsGender2 = res.Genders;
    allAcsUserType = allAcsUserType2 = res.AcsUserType;
    */
   
}

function getSiteTenant(result) {
    if (result == -1)
        return;

    siteTenants = result.map(function (s) { return s.TenantID; });
    ko.mapping.fromJS(siteTenants, {}, pagingViewModel.SiteTenants);
}

function siteTenantGet() {
    _api("getList", "Site", "SiteTenantGet", selectedID(), getSiteTenant);
}

var mapLocation;
var dialogMapLocation;
function openMapSelectLatLong() {
    var cLat = $("#txtSiteLatitude").val();
    var cLng = $("#txtSiteLongitude").val();
    var t = '<table><tr><td>§§MODAL/MAP_LAT</td><td><input type="button" class="formButton" id="modal_map_lat" value="' + cLat + '" /></td><td>§§MODAL/MAP_LONG</td><td><input type="button" class="formButton" id="modal_map_lng" value="' + cLng + '" /></td></tr></table>';
    dialogMapLocation = bootbox.dialog({
        title: '§§MODAL/MAP_TITLE',
        message: '<div>' + t + '</div><div id="locationLatLongMap" class="modal-map-content"></div>',
        className: "modal-map",
        buttons: {
            cancel: {
                callback: function () {
                }
            },
            ok: {
                callback: function () {
                    $("#txtSiteLatitude").val(document.getElementById('modal_map_lat').value);
                    $("#txtSiteLongitude").val(document.getElementById('modal_map_lng').value);
                }
            }
        }
    });
    mapLocation = L.map('locationLatLongMap').setView([cLat, cLng], 7);
    var marker = L.marker([cLat, cLng], {
        draggable: true
    }).addTo(mapLocation);

    var bounds = new L.LatLngBounds(new L.LatLng(40, 7), new L.LatLng(55, 10));
    var l = L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
        attribution: '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors'
    });
    mapLocation.addLayer(l).fitBounds(bounds);
    L.control.coordinates({
        useLatLngOrder: true
    }).addTo(mapLocation);
    mapLocation.setView([cLat, cLng], 7);

    marker.on('dragend', function (e) {
        document.getElementById('modal_map_lat').value = Number.parseFloat(marker.getLatLng().lat).toFixed(4);
        document.getElementById('modal_map_lng').value = Number.parseFloat(marker.getLatLng().lng).toFixed(4);
    });

    //mapLocation.on('click', function (e) {
    //    //alert(e.latlng.lat + " " + e.latlng.lng);
    //    selectLatLong(e.latlng.lat, e.latlng.lng);
    //});

    dialogMapLocation.on('shown.bs.modal', function () {
        setTimeout(function () {
            mapLocation.invalidateSize();
        }, 10);
    });
}

$('#ddlSiteCity').on('keydown', function (event) {
    if (event.key === "Tab")
        return;

    // resetta l'ID della città selezionata
    pagingViewModel.selectedSiteCityID(0);

    $('#txtSiteLatitude').val("");
    $('#txtSiteLongitude').val("");
});

function updateFields(selectedCity) {
    if (selectedCity) {
        $('#txtSiteLatitude').val(selectedCity.CityLatitude);
        $('#txtSiteLongitude').val(selectedCity.CityLongitude);
    }
}

 
    $(document).ready(function () {

        dataGet();
        LoadPresetViewTable();

        stickyTable = new StickyTable('tblData', nameUniqueTable)

        $(document).ajaxStop(function () {

            $(this).unbind("ajaxStop");
            buildVmEval = "self.Tenants = ko.observableArray(" + JSON.stringify(tenants) + ");" +
                "self.City = ko.observableArray(" + JSON.stringify(city) + ");" +
                "self.Type = ko.observableArray(" + JSON.stringify(siteType) + ");" +
                "self.Subtype = ko.observableArray(" + JSON.stringify(siteSubtype) + ");" +
                "self.selectedSiteCityID = ko.observable();" +
                "self.selectedTypeID = ko.observable();" +
                "self.selectedSubtypeID = ko.observable();" +
                OrderByBinding("SiteName") +
                "self.selectedSiteCityID.subscribe(function(newValue) {" +
                "var selectedCity = self.City().find(function(city) {" +
                "return city.CityID === newValue;" +
                "});" +
                "if (self.selectedSiteCityID._manualChange) " +
                "updateFields(selectedCity);" +
                "}); " +
                "self.filteredSubType = ko.computed(function () {" +
                "if (!self.selectedTypeID())" +
                "return self.Subtype();" +
                "return ko.utils.arrayFilter(self.Subtype(), function (x) {" +
                "return (x.SiteTypeID  === self.selectedTypeID());" +
                "});}, this); ";

            pagingPageSize = pageSize;

            getNextPage();
            setDefaultFocus();
            initFilterPanel(filterConfig, 'filterPanel');
        });
    });
 

// MAPPATURA PER filtro query
function mappingSiteForSearch() {

    /*
    
    
    // Mapping liste ID
    var searchusercompany = searchTextAcsUserCompany ? allAcsCompany2.find(element => String(element.AcsCompanyID) == searchTextAcsUserCompany) : null;
    var searchuserCompanyId = 0;
    if (searchusercompany) {
        searchuserCompanyId = searchusercompany.AcsCompanyID;
    }
    var searchuserRole = searchTextAcsUserRole ? allAcsRole2.find(element => String(element.AcsRoleID) == searchTextAcsUserRole) : null;
    var searchuserRoleId = 0;
    if (searchuserRole) {
        searchuserRoleId = searchuserRole.AcsRoleID;
    }

   

    // Select
    var searchGender = searchAcsUserGender ? allAcsGender2.find(element => String(element.Id) == searchAcsUserGender) : null;
    var searchGenderId = 0;
    if (searchGender) {
        searchGenderId = searchGender.Id;
    }

    // Select
    var searchType = searchTextAcsUserType ? allAcsUserType2.find(element => String(element.Id) == searchTextAcsUserType) : null;
    var searchTypeId = 0;
    if (searchType) {
        searchTypeId = searchType.Id;
    }

    // Aggiunta per evitare probelmi con la query nel db che torna 0 elem
    if (searchTextAcsUserID == 0)
        searchTextAcsUserID = null;

    // ORDER
    // console.log(stickyTable.orderTableX)
  

    var searchTextSiteID, searchTextSiteTenant, searchTextSiteName, searchTextSiteType,
    searchTextSiteSubType, searchTextSiteEnelSaitID, searchTextSiteEnelSourceID, searchTextSiteRegion, searchTextSiteProvince,
    searchTextSiteCity = null;

    */

    var searchCity = searchTextSiteCity ? city.find(element => element.CityName == searchTextSiteCity) : null;
    var searchCityId = 0;
    if (searchCity) {
        searchCityId = searchCity.CityID;
    }


    // Array - Checkbox
    var searchTenant = searchTextSiteTenant ? tenants
        .filter(element => searchTextSiteTenant.includes(element.TenantID))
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
        SiteID: (searchTextSiteID),
        SiteName: searchTextSiteName,
        TenantIDs: searchTenantIds,
        RegionID: mapIdObj(searchTextSiteRegion),
        ProvinceID: mapIdObj(searchTextSiteProvince),
        CityID: mapIdObj(searchCityId),
        SiteSubtypeID: mapIdObj(searchTextSiteSubType),
        EnelSaitID: searchTextSiteEnelSaitID,
        EnelSourceID: searchTextSiteEnelSourceID,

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



/*  Apertura filtro  */
function openFilterTable() {

    // initFilterPanel(filterConfig,'filterPanel');
    // filterTableTrDiv.show-filter
    const df = document.getElementById('filterTable_site');
    df.classList.toggle('show-filter');

}

/*

var searchTextSiteID, searchTextAcsTenant, searchTextSiteName, searchTextSiteType,
    searchTextSiteSubType, searchTextSiteRegion, searchTextSiteProvince,
    searchTextSiteCity = null;

*/
// VARIABILE DI CONFIGUARZIONE
const filterConfig = [
    {
        field: "id",
        label: "§§TBL/ID",
        order: "SiteID",
        get filter_value() { return searchTextSiteID; },
        set filter_value(value) { return searchTextSiteID = value; },

        type: "number",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro ID: ${value}`)
    },
    {
        field: "siteName",
        label: "§§TBL/NAME",
        order: "SiteName",
        get filter_value() { return searchTextSiteName; },
        set filter_value(value) { return searchTextSiteName = value; },
        type: "text",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro Tipo sito: ${value}`)
    },

    {
        field: "siteType",
        label: "§§TBL/SITE_TYPE",
        order: "SiteTypeID",
        get filter_value() { return searchTextSiteType; },
        set filter_value(value) { return searchTextSiteType = value; },
        type: "select",
        include: true,
        get filterOptions() { return reduceSelectType(siteType); },

        funzioneCallback: (value) => console.log(`Filtro tipo: ${value}`)
    },
    {
        field: "siteSubType",
        label: "§§TBL/SITE_SUBTYPE",
        order: "SiteSubtypeName",
        get filter_value() { return searchTextSiteSubType; },
        set filter_value(value) { return searchTextSiteSubType = value; },
        type: "select",
        include: true,
        get filterOptions() { return reduceSelect(siteSubtype); },

        funzioneCallback: (value) => console.log(`Filtro sotto tipo: ${value}`)
    },
    {
        field: "enelSiteID",
        label: "§§TBL/ENELSAIT",
        order: "EnelSaitID",
        get filter_value() { return searchTextSiteEnelSaitID; },
        set filter_value(value) { return searchTextSiteEnelSaitID = value; },
        type: "text",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro EnelSaitID: ${value}`)
    },
    {
        field: "enelSourceID",
        label: "§§TBL/ENELSOURCE",
        order: "EnelSourceID",
        get filter_value() { return searchTextSiteEnelSourceID; },
        set filter_value(value) { return searchTextSiteEnelSourceID = value; },
        type: "text",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro EnelSouceID: ${value}`)
    },
    {
        field: "tenant",
        label: "§§TBL/TENANT",
        order: "TenantName",
        get filter_value() { return searchTextSiteTenant; },
        set filter_value(value) { return searchTextSiteTenant = value; },

        type: "checkbox",

        include: true,
        get filterOptions() { return reduceSelect(tenants); },
        funzioneCallback: (value) => console.log(`Filtro Tipologia utente: ${value}`)
    },
    {
        field: "region",
        label: "§§TBL/REGION",
        order: "RegionName",
        get filter_value() { return searchTextSiteRegion; },
        set filter_value(value) { return searchTextSiteRegion = value; },
        type: "select",
        include: true,
        get filterOptions() { return reduceSelectGeneral(allSiteRegions); },

        funzioneCallback: (value) => console.log(`Filtro regione: ${value}`)
    },
    {
        field: "province",
        label: "§§TBL/PROVINCE",
        order: "ProvinceName",
        get filter_value() { return searchTextSiteProvince; },
        set filter_value(value) { return searchTextSiteProvince = value; },
        type: "select",
        include: true,
        get filterOptions() { return  reduceSelectProvince(allSiteProvinces); },

        funzioneCallback: (value) => console.log(`Filtro provincia: ${value}`)
    },
    {
        field: "city",
        label: "§§TBL/CITY",
        order: "CityName",
        get filter_value() { return searchTextSiteCity; },
        set filter_value(value) { return searchTextSiteCity = value; },
        type: "autocompleteselect",
        include: true,
        get filterOptions() { return reduceSelect(siteSubtype); },

        funzioneCallback: (value) => console.log(`Filtro città: ${value}`)
    },


];


/*  Funzione di inizializzazione del filtro  */ // tab
function initFilterPanel(config, idFilterPanel) {
    stickyTable.initFilterPanel(config, idFilterPanel);
}


/*  TOOGLE ASC-DESC  */ // tab
function toggleDescAsc(event) {

    stickyTable.toggleDescAsc(event);

    var obj = mappingSiteForSearch()
    _api("GetObjObj", "Site", "SiteFilterGet", obj, getItem);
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
    LoadPresetViewTable();
    getNextPage();

    $(document).ajaxStop(function () {
        $(this).unbind("ajaxStop");
        e.target.focus();
    });
}


/*  GESTISCE HIDDEN COLUMN CON CHECBOX NEI FILTRI */  // tab
function toogleColumn(e) {
 
    stickyTable.toogleColumn("site-", 'filterPanel', e);
    //SavePresetViewTable();
}

// Load view column
function LoadPresetViewTable() {
    usrCfgGet('ConfigSite.aspx', function (result) {
        this.presetFilter = result;
    });
}

// Rendering view column  funzione aspx
function SetPresetViewTable(elements, data) {

    if (!loadPresetScheduled) {
        loadPresetScheduled = true;
        // Usa ko.tasks.schedule per eseguire la funzione dopo che tutti i binding sono completati.
        ko.tasks.schedule(function () {

            usrCfgGet('ConfigSite.aspx', function (result) {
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

// Save view column
function SavePresetViewTable() {

    const checkboxes = document.querySelectorAll('.filter-row-section-1 input[type="checkbox"]');
    const checkboxData = {};

    checkboxes.forEach(checkbox => {
        checkboxData[checkbox.id] = checkbox.checked;
    });

    const jsonString = JSON.stringify(checkboxData);

    //console.log(jsonString)

    usrCfgSetAllProps('ConfigSite.aspx', nameFilterDB, jsonString, function (result) {
       // console.log(result); // Stampalo per verificare il risultato
        if (result < 0) {
            console.error('Error on save selection.')
        }
    });
}


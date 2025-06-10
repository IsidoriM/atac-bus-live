var items, tenants, siteSubtype;
var pageSize = 13;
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
        //$("#searchTextSiteID_Input").focus();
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
        //$("#searchTextSiteName_Input").focus();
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
            },
        }
    }).on('shown.bs.modal', function () {
        // Applica il focus (se necessario) e filtra i Tenant in base alla regione attualmente selezionata
        attachFocusAndEnter("checkboxContainerS");
        // Recuperiamo i filtri attivi per regione, provincia e città.
        let selectedRegion = searchTextSiteRegion;
        let selectedProvince = searchTextSiteProvince;
        let selectedCity = searchTextSiteCity;

        // Percorriamo tutti i checkbox dei tenant.
        if (selectedRegion != null || selectedProvince != null || selectedCity != null)
            $("#checkboxContainerS input[type='checkbox']").each(function () {
                let tenantId = parseInt($(this).val());

                // La condizione prevede:
                // • Se è definita una Regione, la città deve appartenere a quella Regione.
                // • Se è definita una Provincia, la città deve avere lo stesso CityProvinceID.
                // • Se è definita una Città, la città considerata deve corrispondere (ad esempio per nome o ID).
                //
                // Se un filtro non è definito, quel controllo è considerato "valido" (true) perché non vincola la ricerca.
                let isValid = city.some(c => {
                    let condRegion = !selectedRegion || (c.RegionID == selectedRegion);
                    let condProvince = !selectedProvince || (c.CityProvinceID == selectedProvince);
                    // Per la città uso sia l'ID che il nome, a seconda di come la variabile viene gestita:
                    let condCity = !selectedCity || (c.CityName === selectedCity || c.CityID == selectedCity);
                    let condTenant = (c.TenantID == tenantId);
                    return condTenant && condRegion && condProvince && condCity;
                });

                $(this).prop("disabled", !isValid);
                if (!isValid) {
                    $(this).siblings("label").css({ "color": "#aaa", "opacity": "0.6" });
                }
            });
    });
}

// filter Tipo => select
function onSearchSiteType(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
        <div class="div-body-dialog-bootbox">
            <select id="searchTextSiteType_Select" class="form-control">
                <option value="" ${!searchTextSiteType ? "selected" : ""}></option>
                ${reduceSelectGeneral(allSiteType).map(x => `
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
                    stickyTable.managerValueFilter(selectedValue, th, "select", reduceSelectGeneral(allSiteType));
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
                    stickyTable.managerValueFilter(selectedValue, th, "select", reduceSelectGeneral(allSiteType));
                    searchTextSiteType = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextSiteType_Select");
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
    });
}

// filter Regione =>  select

function onSearchSiteRegionOLD(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
        <div class="div-body-dialog-bootbox">
            <select id="searchTextSiteRegion_Select" class="form-control">
                <option value="" ${!searchTextSiteRegion ? "selected" : ""}></option>
                ${reduceSelectGeneral(allSiteRegions).map(x => `
                    <option value="${x.value}" ${searchTextSiteRegion && parseInt(searchTextSiteRegion) === x.value ? "selected" : ""}>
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
    });
}

// filter Provincia => select
function onSearchSiteProvinceOLD(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
        <div class="div-body-dialog-bootbox">
            <select id="searchTextSiteProvince_Select" class="form-control">
                <option value="" ${!searchTextSiteProvince ? "selected" : ""}></option>
                ${reduceSelectGeneral(allSiteProvinces).map(x => `
                    <option value="${x.value}" ${searchTextSiteProvince && parseInt(searchTextSiteProvince) === x.value ? "selected" : ""}>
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
                    stickyTable.managerValueFilter(selectedValue, th, "select", reduceSelectGeneral(allSiteProvinces));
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
                    stickyTable.managerValueFilter(selectedValue, th, "select", reduceSelectGeneral(allSiteProvinces));
                    searchTextSiteProvince = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextSiteProvince_Select");
    });
}


// filter città => select
function onSearchSiteCityOLD(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
        <div class="div-body-dialog-bootbox">
            <select id="searchTextSiteCity_Select" class="form-control">
                <option value="" ${!searchTextSiteCity ? "selected" : ""}></option>
                ${reduceSelectCity(city).map(x => `
                    <option value="${x.value}" ${searchTextSiteCity && parseInt(searchTextSiteCity) === x.value ? "selected" : ""}>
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
                    stickyTable.managerValueFilter(selectedValue, th, "select", reduceSelectCity(city));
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
                    let selectedValue = document.getElementById("searchTextSiteCity_Select").value || null;
                    stickyTable.managerValueFilter(selectedValue, th, "select", reduceSelectCity(city));
                    searchTextSiteCity = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextSiteCity_Select");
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
    });
}
// **Filtro Province e Città in base alla Regione selezionata**
function filterRegionsOnOpenOLD() {
    let selectedProvince = searchTextSiteProvince;
    let selectedCity = searchTextSiteCity;
    let optionsArray = [];

    if (selectedProvince || selectedCity) {
        $("#searchTextSiteRegion_Select option").each(function () {
            let regionID = $(this).attr("value");

            // Controlliamo se la Regione è compatibile con la Provincia o la Città selezionata
            let isRegionValid = (!selectedProvince || allSiteProvinces.some(p => p.Id == parseInt(selectedProvince) && p.ProvinceRegion == regionID))
                && (!selectedCity || city.some(c => c.CityName == selectedCity && c.RegionID == regionID));

            $(this).prop("disabled", !isRegionValid)
                .css("color", isRegionValid ? "" : "#aaa")
                .css("opacity", isRegionValid ? "" : "0.6");

            optionsArray.push({ element: this, isValid: isRegionValid });
        });
        optionsArray.sort((a, b) => b.isValid - a.isValid);

        // Aggiorniamo l'ordine nel DOM
        optionsArray.forEach(opt => $("#searchTextSiteRegion_Select").append(opt.element));
    }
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
    });
}

// **Filtro Città e Regioni in base alla Provincia selezionata**
function filterProvincesOnOpenOLD() {
    let selectedRegion = searchTextSiteRegion;
    let selectedCity = searchTextSiteCity;

    let optionsArray = [];

    $("#searchTextSiteProvince_Select option").each(function () {
        let provinceRegionID = $(this).attr("data-region-id");

        let isProvinceValid = (!selectedRegion || allSiteRegions.some(r => r.Id == parseInt(selectedRegion) && r.Id == provinceRegionID))
            && (!selectedCity || city.some(c => c.CityName == selectedCity && c.CityProvinceID == $(this).attr("value")));

        $(this).prop("disabled", !isProvinceValid)
            .css("color", isProvinceValid ? "" : "#aaa")
            .css("opacity", isProvinceValid ? "" : "0.6");

        optionsArray.push({ element: this, isValid: isProvinceValid });
    });

    // Ordiniamo mettendo in cima le province valide
    optionsArray.sort((a, b) => b.isValid - a.isValid);

    // Aggiorniamo l'ordine nel DOM
    optionsArray.forEach(opt => $("#searchTextSiteProvince_Select").append(opt.element));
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
    });
}

// Inizializza l'autocomplete su #searchCityInput
function initializeAutocompleteOLD() {
    $("#searchCityInput").autocomplete({
        source: function (request, response) {
            let selectedRegion = searchTextSiteRegion;
            let selectedProvince = searchTextSiteProvince;

            // Eseguiamo il filtraggio in modo asincrono per non bloccare la UI
            setTimeout(function () {
                let filteredCities = city.filter(c =>
                    (!selectedRegion || c.RegionID == selectedRegion) &&
                    (!selectedProvince || c.CityProvinceID == selectedProvince) &&
                    c.CityName.toLowerCase().includes(request.term.toLowerCase())
                );

                // Ordiniamo le città attive prima di inviarle al suggerimento
                filteredCities.sort((a, b) => {
                    let isAValid = (!selectedRegion || a.RegionID == selectedRegion) && (!selectedProvince || a.CityProvinceID == selectedProvince);
                    let isBValid = (!selectedRegion || b.RegionID == selectedRegion) && (!selectedProvince || b.CityProvinceID == selectedProvince);
                    return isBValid - isAValid;
                });

                // Limitiamo a max 50 risultati per migliorare le prestazioni
                response(filteredCities.slice(0, 50).map(c => c.CityName));
            }, 0); // Non blocca il thread principale
        },
        minLength: 1, // Attiva il suggerimento dopo 1 carattere
        delay: 300,  // **Debounce per ridurre il numero di chiamate**
        select: function (event, ui) {
            let selectedCity = city.find(c => c.CityName === ui.item.value);
            searchTextSiteCity = selectedCity.CityName;
        }
    });

    // Aggiungiamo lo stile per garantire visibilità
    var style = document.createElement('style');
    style.innerHTML = '.ui-autocomplete { z-index: 999999 !important; position: absolute !important; }';
    document.head.appendChild(style);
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
    console.log(type);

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

function reduceSelectCity(list) {
    console.log(list)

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
   // _api("GetObjObj", "Site", "SiteFilterGet", obj, getItem);
   _api("GetList", "Site", "SiteGet", "0/" + searchText + "/" + searchProvinceText + "/" + searchRegionText + "/NULL/" + pagingPageNumber + "/" + pagingPageSize, getItem);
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

function dataGet() {
    _api("getList", "Tenant", "TenantGet", "0/NULL/0/0", getTenant);
    _api("getList", "City", "CityGet", "", getCity);
    _api("getList", "Site", "SiteSubtypeGet", "", getSiteSubtype);
    _api("getObj", "LookupService", "LookupServiceGet", "", getLookup);

}

 
// Caricamento lookup Gender-type
function getLookup(res) {
    console.log(res)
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
        console.log("COORDINATE");
        $('#txtSiteLatitude').val(selectedCity.CityLatitude);
        $('#txtSiteLongitude').val(selectedCity.CityLongitude);
    }
}

$(document).ready(function () {
    $(document).ready(function () {

        dataGet();
        LoadPresetViewTable();

        stickyTable = new StickyTable('tblData', nameUniqueTable)

        $(document).ajaxStop(function () {
            $(this).unbind("ajaxStop");
            buildVmEval =   "self.Tenants = ko.observableArray(" + JSON.stringify(tenants) + ");" +
                            "self.City = ko.observableArray(" + JSON.stringify(city) + ");" +
                            "self.Subtype = ko.observableArray(" + JSON.stringify(siteSubtype) + ");" +
                            "self.selectedSiteCityID = ko.observable();" +
                            "self.selectedSubtypeID = ko.observable();" +
                            OrderByBinding("SiteName") +
                            "self.selectedSiteCityID.subscribe(function(newValue) {" +
                                "var selectedCity = self.City().find(function(city) {" +
                                    "return city.CityID === newValue;" +
                                "});" +
                                "if (self.selectedSiteCityID._manualChange) " +
                                    "updateFields(selectedCity);" +
                            "});";

            pagingPageSize = pageSize;
            getNextPage();
            setDefaultFocus();
            initFilterPanel(filterConfig, 'filterPanel');
        });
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
        SiteID: mapIdObj(searchTextSiteID),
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
        label: "ID",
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
        label: "Nome sito",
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
        label: "Tipo sito",
        order: "SiteTypeID",
        get filter_value() { return searchTextSiteType; },
        set filter_value(value) { return searchTextSiteType = value; },
        type: "select",
        include: true,
        get filterOptions() { return reduceSelect(siteSubtype); },

        funzioneCallback: (value) => console.log(`Filtro tipo: ${value}`)
    },
    {
        field: "siteSubType",
        label: "Sotto-Tipo sito",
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
        label: "SAIT ID",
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
        label: "SOURCE ID",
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
        label: "Area",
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
        label: "Regione",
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
        label: "Provincia",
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
        label: "Comune",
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

    if (parseInt(e.target.value) > 100) {
        
        $.alert('ATTENZIONE' + ": Per non appesantire l'esperienza utente si consiglia di non superare le 100 righe", { type: 'warning', closeTime: 3000 });

    }
    LoadPresetViewTable();
    pagingPageNumber = 0;
    pagingPageSize = e.target.value;
    getNextPage();
}

/*  GESTISCE HIDDEN COLUMN CON CHECBOX NEI FILTRI */  // tab
function toogleColumn(e) {
    

    
    stickyTable.toogleColumn("site-", 'filterPanel', e);
    //SavePresetViewTable();
}

// Load view column
function LoadPresetViewTable() {
    //  console.log(9999)
    usrCfgGet('ConfigSite.aspx', function (result) {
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

            usrCfgGet('ConfigSite.aspx', function (result) {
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

// Save view column
function SavePresetViewTable() {

    const checkboxes = document.querySelectorAll('.filter-row-section-1 input[type="checkbox"]');
    const checkboxData = {};

    checkboxes.forEach(checkbox => {
        checkboxData[checkbox.id] = checkbox.checked;
    });

    const jsonString = JSON.stringify(checkboxData);

    console.log(jsonString)

    usrCfgSetAllProps('ConfigSite.aspx', nameFilterDB, jsonString, function (result) {
        console.log(result); // Stampalo per verificare il risultato
        if (result < 0) {
            console.error('Error on save selection.')
        }
    });
}


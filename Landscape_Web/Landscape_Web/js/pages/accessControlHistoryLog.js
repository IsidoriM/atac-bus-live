var items;
var icons;
var buildVmEval;
var pageSize = 10;
var imgOk = false;
var activeShadow = false;  // creare uno switch sulla pagina per attivare disattivare  e chiamare newGetShadow() ?? valutare

var stickyTable = null;
var loadPresetScheduled = false;
var presetFilter = null;

const nameFilterDB = 'TableColumns_HistoryLog';
const nameUniqueTable = 'HistoryLog1';

// filter
var searchTextLogID, searchTextLogActions, searchTextLogTypes, searchTextLogEntity, searchTextLogGroup, searchTextLogMessage,
    searchTextLogGivenName, searchTextLogUserName, searchTextLogLastName, searchTextLogTenant,
    searchTextLogEntity, searchTextLogDataStart, searchTextLogDataEnd, searchTextLogIP, searchTextSection, searchTextLogFunction = null;

// Liste
var tenants = [];
var logActions = [];
var logTypes = [];
var logEntityAreas =[];

// On Search AREA
function onSearchLogId(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="number" id="searchTextLogID_Input"
                    value="${searchTextLogID && searchTextLogID !== 0 ? searchTextLogID : ''}" 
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
                    searchTextLogID = selectedValue;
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
                    let selectedValue = Number(document.getElementById("searchTextLogID_Input").value);
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextLogID = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextLogID_Input");
        activeDragBootbox();
    });
}

// filter Action  => checkBox
function onSearchLogAction(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div>
                <div id="checkboxContainerA" class="div-body-dialog-bootbox">
                    ${reduceSelectGeneral(logActions).map(x => `
                        <div class="check-dialog-bootbox">
                            <input type="checkbox" id="${x.value}" value="${x.value}"  
                            ${(searchTextLogActions && searchTextLogActions.includes(x.value)) ? "checked" : ""}> 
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

                    stickyTable.managerValueFilter(selectedValues, th, "checkbox", reduceSelectGeneral(logActions));
                    searchTextLogActions = selectedValues;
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
                    let selectedValues = Array.from(document.querySelectorAll('#checkboxContainerA input:checked'))
                        .map(input => Number( input.value));

                    stickyTable.managerValueFilter(selectedValues, th, "checkbox", reduceSelectGeneral(logActions));
                    searchTextLogActions = selectedValues;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }, selectAll: {
                label: bootBox_Select_All,
                className: "btn-secondary",
                callback: function () {
                    updateChecboxSelectAll("checkboxContainerA");
                    return false;
                }
            },
        }
    }).on('shown.bs.modal', function () {
        updateButtonSelectAll("checkboxContainerA");
        $('#checkboxContainerA').click(function (e) {
            updateButtonSelectAll("checkboxContainerA");
        });
        activeDragBootbox();
    });
}

// filter Type  => checkBox
function onSearchLogType(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div>
                <div id="checkboxContainerT" class="div-body-dialog-bootbox">
                    ${reduceSelectGeneral(logTypes).map(x => `
                        <div class="check-dialog-bootbox">
                            <input type="checkbox" id="${x.value}" value="${x.value}" 
                            ${(searchTextLogTypes && searchTextLogTypes.includes(x.value)) ? "checked" : ""}>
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

                    stickyTable.managerValueFilter(selectedValues, th, "checkbox", reduceSelectGeneral(logTypes));
                    searchTextLogTypes = selectedValues;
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

                    stickyTable.managerValueFilter(selectedValues, th, "checkbox", reduceSelectGeneral(logTypes));
                    searchTextLogTypes = selectedValues;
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
        updateButtonSelectAll("checkboxContainerT");
        $('#checkboxContainerT').click(function (e) {
            updateButtonSelectAll("checkboxContainerT");
        });
        activeDragBootbox();
    });
}

// filter START Rapp   => date  
function onSearchLogDate(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
            <label for="searchTextLogDataStart_Input">§§LABEL/START_DATA</label>

                <input type="text" id="searchTextLogDataStart_Input"
                    value="${searchTextLogDataStart || ''}"  
                    placeholder="gg/MM/yyyy"
                    class="form-control"/>

                    <label for="searchTextLogDataEnd_Input" style="margin-top:10px;">§§LABEL/END_DATA</label>
                     <input type="text" id="searchTextLogDataEnd_Input"
                    value="${searchTextLogDataEnd || ''}"  
                    placeholder="gg/MM/yyyy"
                    class="form-control"/>
            </div>
        `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    stickyTable.managerValueFilter(null, th, "date");
                    searchTextLogDataStart = null;
                    searchTextLogDataEnd = null;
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
                    let start = document.getElementById("searchTextLogDataStart_Input").value || null;
                    let end = document.getElementById("searchTextLogDataEnd_Input").value || null;

                    if (end < start)
                        $.alert('§§MSG/ALERT_DATA_RANGE', { type: 'warning', closeTime: 4000 });


                    stickyTable.managerValueFilter({start,end}, th, "dateRange");
                    searchTextLogDataStart = start;
                    searchTextLogDataEnd = end;

                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        $("#searchTextLogDataStart_Input, #searchTextLogDataEnd_Input").datepicker({
            format: dateFormatNumericString,
            language: datePickerLanguage,
            autoclose: true,
            todayHighlight: true,
            toggleActive: false
        });

        // Mostra il datepicker quando si clicca sull'input
        $("#searchTextLogDataStart_Input").click(function () {
            $(this).datepicker("show");
        });
        $("#searchTextLogDataEnd_Input").click(function () {
            $(this).datepicker("show");
        });

        // Imposta subito il focus sull'input
        attachFocusAndEnter("searchTextLogDataStart_Input");
        activeDragBootbox();
    });
}

// filter Type  => checkBox
function onSearchLogEntity(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div>
                <div id="checkboxContainerE" class="div-body-dialog-bootbox">
                    ${reduceSelectGeneral(logEntityAreas).map(x => `
                        <div class="check-dialog-bootbox">
                            <input type="checkbox" id="${x.value}" value="${x.value}" 
                            ${(searchTextLogEntity && searchTextLogEntity.includes(x.value)) ? "checked" : ""}>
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

                    stickyTable.managerValueFilter(selectedValues, th, "checkbox", reduceSelectGeneral(logEntityAreas));
                    searchTextLogEntity = selectedValues;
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
                    let selectedValues = Array.from(document.querySelectorAll('#checkboxContainerE input:checked'))
                        .map(input => Number(input.value));

                    stickyTable.managerValueFilter(selectedValues, th, "checkbox", reduceSelectGeneral(logEntityAreas));
                    searchTextLogEntity = selectedValues;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }, selectAll: {
                label: bootBox_Select_All,
                className: "btn-secondary",
                callback: function () {
                    updateChecboxSelectAll("checkboxContainerE");
                    return false;
                }
            },
        }
    }).on('shown.bs.modal', function () {
        updateButtonSelectAll("checkboxContainerE");
        $('#checkboxContainerE').click(function (e) {
            updateButtonSelectAll("checkboxContainerE");
        });
        activeDragBootbox();
    });
}

// filter GRUPPO -testo /image ?  => string 
function onSearchLogGroup(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="text" id="searchTextLogGroup_Input"
                    value="${searchTextLogGroup || ''}" 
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
                    searchTextLogGroup = selectedValue;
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
                    let selectedValue = document.getElementById("searchTextLogGroup_Input").value;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextLogGroup = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextLogGroup_Input");
        activeDragBootbox();
    });
}

// filter Unità terr / Tenant  => checkBox
function onSearchLogTenant(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div>
                <div id="checkboxContainerT" class="div-body-dialog-bootbox">
                    ${reduceSelect(tenants).map(x => `
                        <div class="check-dialog-bootbox">
                            <input type="checkbox" id="${x.value}" value="${x.value}" 
                            ${(searchTextLogTenant && searchTextLogTenant.includes(x.value)) ? "checked" : ""}>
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
                    searchTextLogTenant = selectedValues;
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
                    searchTextLogTenant = selectedValues;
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
        updateButtonSelectAll("checkboxContainerT");
        $('#checkboxContainerT').click(function (e) {
            updateButtonSelectAll("checkboxContainerT");
        });
        activeDragBootbox();
    });
}

// filter Username  => string 
function onSearchLogUserName(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="text" id="searchTextLogUserName_Input"
                    value="${searchTextLogUserName || ''}" 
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
                    searchTextLogUserName = selectedValue;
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
                    let selectedValue = document.getElementById("searchTextLogUserName_Input").value;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextLogUserName = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextLogUserName_Input");
        activeDragBootbox();
    });
}

// filter Nome   => string 
function onSearchLogGivenName(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="text" id="searchTextLogGivenName_Input"
                    value="${searchTextLogGivenName || ''}" 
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
                    searchTextLogGivenName = selectedValue;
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
                    let selectedValue = document.getElementById("searchTextLogGivenName_Input").value;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextLogGivenName = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextLogGivenName_Input");
        activeDragBootbox();
    });
}
// filter Cognome   => string 
function onSearchLogLastName(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="text" id="searchTextLogLastName_Input"
                    value="${searchTextLogLastName || ''}" 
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
                    searchTextLogLastName = selectedValue;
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
                    let selectedValue = document.getElementById("searchTextLogLastName_Input").value;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextLogLastName = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextLogLastName_Input");
        activeDragBootbox();
    });
}

// filter IP   => string 
function onSearchLogIP(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="text" id="searchTextLogIP_Input"
                    value="${searchTextLogIP || ''}" 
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
                    searchTextLogIP = selectedValue;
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
                    let selectedValue = document.getElementById("searchTextLogIP_Input").value;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextLogIP = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextLogIP_Input");
        activeDragBootbox();
    });
}

// filter Section/cont   => string 
function onSearchLogSection(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="text" id="searchTextSection_Input"
                    value="${searchTextSection || ''}" 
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
                    searchTextSection = selectedValue;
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
                    let selectedValue = document.getElementById("searchTextSection_Input").value;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextSection = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextSection_Input");
        activeDragBootbox();
    });
}
// filter Funzione   => string 
function onSearchLogFunction(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="text" id="searchTextLogFunction_Input"
                    value="${searchTextLogFunction || ''}" 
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
                    searchTextLogFunction = selectedValue;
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
                    let selectedValue = document.getElementById("searchTextLogFunction_Input").value;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextLogFunction = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextLogFunction_Input");
        activeDragBootbox();
    });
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


// Clear All filter
function clearAllFilter() {

    stickyTable.resetAllFilter(filterConfig, 'log')
    pagingPageNumber = 0;
    getNextPage();
}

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

// VARIABILE DI CONFIGUARZIONE
const filterConfig = [
    {
        field: "id",
        label: "§§TBL/ID",
        order: "AuditTrailID",
        get filter_value() { return searchTextLogID; },
        set filter_value(value) { return searchTextLogID = value; },

        type: "number",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro ID: ${value}`)
    },
    {
        field: "group",
        label: "§§TBL/GROUP",
        order: "AuditTrailGroupID",
        get filter_value() { return searchTextLogGroup; },
        set filter_value(value) { return searchTextLogGroup = value; },
        type: "text",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro gruppo: ${value}`)
    },
    {
        field: "type",
        label: "§§TBL/TYPE",
        order: "AuditTrailTypeName",  
        get filter_value() { return searchTextLogTypes; },
        set filter_value(value) { return searchTextLogTypes = value; },
        type: "checkbox",
        include: true,
        get filterOptions() { return reduceSelectGeneral(logTypes); },

        funzioneCallback: (value) => console.log(`Filtro Types: ${value}`)
    },
    {
        field: "date",
        label: "§§TBL/DATE",
        order: "AuditTrailDate",
        get filter_value() { return searchTextLogDataStart && searchTextLogDataEnd; },
        set filter_value(value) { return searchAcsUserBirthDate = value; },
        type: "dateRange",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => ["searchTextLogDataStart", "searchTextLogDataEnd"]
    },
    {
        field: "message",
        label: "§§TBL/MESSAGE",
        order: "AuditTrailMessage",
        get filter_value() { return searchTextLogMessage; },
        set filter_value(value) { return searchTextLogMessage = value; },
        type: "text",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro Message: ${value}`)
    },
    {
        field: "entity",
        label: "§§TBL/ENTITY",
        order: "AuditTrailEntityName", 
        get filter_value() { return searchTextLogEntity; },
        set filter_value(value) { return searchTextLogEntity = value; },
        type: "checkbox",
        include: true,
        get filterOptions() { return reduceSelect(entityAreas); },

        funzioneCallback: (value) => console.log(`Filtro Entity: ${value}`)
    },
    {
        field: "action",
        label: "§§TBL/ACTION",
        order: "AuditTrailActionTypeName",
        get filter_value() { return searchTextLogActions; },
        set filter_value(value) { return searchTextLogActions = value; },
        type: "checkbox",
        include: true,
        get filterOptions() { return reduceSelectGeneral(logActions); },

        funzioneCallback: (value) => console.log(`Filtro ACTION: ${value}`)
    },
    {
        field: "tenant",
        label: "§§TBL/TENANT",
        order: "TenantName",
        get filter_value() { return searchTextLogTenant; },
        set filter_value(value) { return searchTextLogTenant = value; },
        type: "checkbox",
        include: true,
        get filterOptions() { return reduceSelect(tenants); },
        funzioneCallback: (value) => console.log(`Filtro TenantName: ${value}`)
    },
    {
        field: "username",
        label: "§§TBL/USERNAME",
        order: "AuditTrailUserName",
        get filter_value() { return searchTextLogUserName; },
        set filter_value(value) { return searchTextLogUserName = value; },
        type: "text",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro Name: ${value}`)
    },
    {
        field: "givenname",
        label: "§§TBL/GIVENNAME",
        order: "AuditTrailUserGivenName",
        get filter_value() { return searchTextLogGivenName; },
        set filter_value(value) { return searchTextLogGivenName = value; },
        type: "text",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro GivenName: ${value}`)
    },
    {
        field: "lastname",
        label: "§§TBL/LASTNAME",
        order: "AuditTrailUserSurname",
        get filter_value() { return searchTextLogLastName; },
        set filter_value(value) { return searchTextLogLastName = value; },
        type: "text",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro LastName: ${value}`)
    },
    {
        field: "ip",
        label: "§§TBL/IP",
        order: "AuditTrailIPAddress",
        get filter_value() { return searchTextLogIP; },
        set filter_value(value) { return searchTextLogIP = value; },
        type: "text",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro IP: ${value}`)
    },
    {
        field: "section",
        label: "§§TBL/SECTION",
        order: "AuditTrailController",
        get filter_value() { return searchTextSection; },
        set filter_value(value) { return searchTextSection = value; },
        type: "text",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro SEZIONE: ${value}`)
    },
    {
        field: "function",
        label: "§§TBL/FUNCTION",
        order: "AuditTrailFunction",
        get filter_value() { return searchTextLogFunction; },
        set filter_value(value) { return searchTextLogFunction = value; },
        type: "text",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro FUNZIONE: ${value}`)
    }
];


function getTenant() {
    tenants = _vars.Tenants;
}

function dataGet() {
    // lookup log
    _api("getObj", "LookupService", "LookupAuditTrailGet","", getLookupsLogs);
}
function getNextPage() {
    pagingPageNumber++;
    var obj = mappingLogsForSearch()
    _api("GetObjObj", "AuditTrail", "AuditTrailFilterGet", obj, getItem);
}

function getPrevPage() {
    pagingPageNumber--;
    var obj = mappingLogsForSearch()
    _api("GetObjObj", "AuditTrail", "AuditTrailFilterGet", obj, getItem);
}


function mappingLogsForSearch() {

    /*
    // filter
var searchTextLogID, searchTextLogActions, searchTextLogTypes, searchTextLogEntity, searchTextLogGroup, searchTextLogMessage,
    searchTextLogGivenName, searchTextLogUserName, searchTextLogLastName, searchTextLogTenant,
    searchTextLogEntity, searchTextLogDataStart, searchTextLogDataEnd, searchTextLogIP, searchTextSection, searchTextLogFunction = null;
    */

    // Array - Checkbox
    // TENANT
    var searchTenant = searchTextLogTenant ? tenants
        .filter(element => searchTextLogTenant.includes(element.TenantID))
        .map(element => element.TenantID) : null;
    var searchTenantIds = [];
    if (searchTenant) {
        searchTenantIds = searchTenant;
    }

    // TYPES
    var search_Type = searchTextLogTypes ? logTypes
        .filter(element => searchTextLogTypes.includes(element.Id))
        .map(element => element.Id) : null;
    var searchTypeIds = [];
    if (search_Type) {
        searchTypeIds = search_Type;
    }
    // ENITITY
    var search_Entity = searchTextLogEntity ? logEntityAreas
        .filter(element => searchTextLogEntity.includes(element.Id))
        .map(element => element.Id) : null;
    var searchEntityIds = [];
    if (search_Entity) {
        searchEntityIds = search_Entity;
    }

    // Action
    var search_Action = searchTextLogActions ? logActions
            .filter(element => searchTextLogActions.includes(element.Id))
        .map(element => element.Id) : null;
    var searchActionIds = [];
        if (search_Action) {
            searchActionIds = search_Action;
    }


    // Aggiunta per evitare probelmi con la query nel db che torna 0 elem
    if (searchTextLogID == 0)
        searchTextLogID = null;

    // ORDER
    // console.log(stickyTable.orderTableX)
    let prop_order = order_prop = null;

    if (stickyTable.orderTableX != null) {
        prop_order = stickyTable.orderTableX.split('-');
        order_prop = filterConfig.filter(x => x.field == prop_order[1]);
    }

    var item = {
        AuditTrailID: searchTextLogID,
        AuditTrailUserName: searchTextLogUserName,
        AuditTrailUserGivenName: searchTextLogGivenName,
        AuditTrailUserSurname: searchTextLogLastName,
        AuditTrailIPAddress: searchTextLogIP,
        AuditTrailController: searchTextSection,
        AuditTrailFunction: searchTextLogFunction,
        AuditTrailDateStart: searchTextLogDataStart,
        AuditTrailDateEnd: searchTextLogDataEnd,
        AuditTrailGroupID: searchTextLogGroup,

        AuditTrailTypeIDs: searchTypeIds, // [],
        AuditTrailEntityIDs: searchEntityIds, // [],
        AuditTrailActionTypeIDs: searchActionIds, // [],
        AuditTrailTenantIDs: searchTenantIds ,//searchTenantIds, // [],

        OrderByField: order_prop ? order_prop[0].order : null,// "AcsUserID", //ok
        OrderByDir: prop_order ? prop_order[2] : null, //"desc" //ok
        PageNumber: pagingPageNumber, //ok
        PageSize: pagingPageSize  //ok
    };

    return item;
}
function mapIdObj(obj) {
    return obj != 0 ? obj : null;
}
function getLookupsLogs(result) {
    if (result == -1)
        return;

    this.logActions = result.AuditTrailActionTypes;
    this.logTypes = result.AuditTrailTypes;
    this.logEntityAreas = result.AuditTrailEntities;
}

// Setta riga
function getItem(result) {
    console.log(result)
    if (result == -1) {
        $.alert(msgItemNotFound, { type: 'info' });
        return;
    }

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
    }

    items = result.List;

    $.each(items, function (index, value) {

       // value.AuditTrailMessage = "";
        // AuditTrailGroup 
        value['AuditTrailGroup'] = createGroupColor(value.AuditTrailGroupID);

        value['HtmlMessageLog'] = formatMessageHtml(value.AuditTrailMessage);
    });


    debugger;
    if (typeof result == "undefined")
        updatePagingFilterTable(0, 0, items, onSelectionChanged, buildVmEval, nameUniqueTable);
    else {
        if (pagingPageNumber > result._TotalPages)
            pagingPageNumber--;

        
        updatePagingFilterTable(result._TotalCount, result._TotalPages, items, onSelectionChanged, buildVmEval, nameUniqueTable);
        $("[name='layout_paging']").addClass("orizontal");
    }

    // apri div message al click
    document.querySelectorAll('.json-table-wrapper').forEach(wrapper => {
        wrapper.addEventListener('click', function (e) {
            e.stopPropagation();
            document.querySelectorAll('.json-table-wrapper.expanded').forEach(el => {
                if (el !== this) {
                    el.classList.remove('expanded');
                }
            });
            this.classList.toggle('expanded');
        });
    });
 
}

const createColorGroup = (function () {
    // Tavolozza di 10 colori ben distinti
    const palette = [
        '#e6194b', '#3cb44b', '#ffe119', '#4363d8', '#f58231',
        '#911eb4', '#46f0f0', '#f032e6', '#bcf60c', '#fabebe'
    ];

    // Mappa per memorizzare i groupID già visti
    const groupMap = new Map();

    return function (groupID) {
        if (!groupID) return;

        // Se il gruppo è già stato visto, restituisci il colore associato
        if (groupMap.has(groupID)) {
            return palette[groupMap.get(groupID)];
        }

        // Altrimenti, assegna il prossimo colore disponibile
        const index = groupMap.size % palette.length;
        groupMap.set(groupID, index);
        return palette[index];
    };
})();



function getRowStyle(groupID) {

    if (!activeShadow || groupID == null || groupID == '')
        return;

    var color = createColorGroup(groupID)
    return {
        //filter: `drop-shadow(25px 0px 8px ${color})`,
        // boxShadow: `0px 0px 17px ${color}`
        boxShadow: `-20px 0px 7px ${color}`,
        //     box-shadow: -20px 0px 7px rgb(82 224 83);
        zIndex:4
    };
};

function createAuditTrailGroup(elem, groupID) {
    if (groupID == null || groupID == '')
        return;

    const color = createColorGroup(groupID);
    const icon = `
            <i  title="${groupID}"
            class="fa fa-object-ungroup"
            aria-hidden="true"
            style="color:${color}; cursor: pointer;" 
            ondblclick="handleGroupDoubleClick('${groupID}')"
        ></i>`;

    // activeTooltipByElement(elem, groupID)
    return icon;
}
function createGroupColor(groupID) {
    if (groupID == null || groupID == '')
        return;

    const color = createColorGroup(groupID);
    const icon = `
            <i  
            class="fa fa-object-ungroup"
            aria-hidden="true"
            style="color:${color}; cursor: pointer;" 
            ondblclick="handleGroupDoubleClick('${groupID}')"
        ></i>`;

    return icon;

    //  <i class="fa-solid fa-layer-group"></i>

    // Restituisce un'icona SVG colorata (puoi personalizzarla)
    /*
      const icon = `
          <svg width="25" height="25" style="top: 7px;position: relative;" viewBox="0 0 100 100" xmlns="http://www.w3.org/2000/svg">
              <circle cx="50" cy="50" r="40" fill="${color}" />
          </svg>
      `;
  
       const icon = `
       <i class="fa fa-object-ungroup" aria-hidden="true" style="color:${color};"></i>
      `;
    */
}

function formatMessageHtml(data) {
    let parsedData;

    // Se è una stringa, prova a fare il parse
    try {
        parsedData = typeof data === 'string' ? JSON.parse(data) : data;
    } catch (e) {
      //  console.log(data)
        return `<div style="color: #ff8383;"> ${data}</div>`;
    }


    // Costruzione dei blocchi div
    const rows = Object.entries(parsedData).map(([key, value]) => {
        return `
            <div class="json-row">
                <div class="json-key">${key}</div>
                <div class="json-value">${value}</div>
            </div>
        `;
    }).join('');
 
    return `<div class="json-table-wrapper"><table class="json-table">${rows}</table></div>`;
}
 


function formatMessageHtml_Simple(data) {
    const jsonString = JSON.stringify(data, null, 2); // Formatta il JSON con indentazione


    const style = `
        <style>
            .json-box-wrapper {
                position: relative;
                display: inline-block;
                max-width: 100%;
            }

            .json-box {
                background-color: #f5f5f5;
                border-left: 5px solid #4CAF50;
                padding: 8px;
                font-family: 'Courier New', monospace;
                font-size: 13px;
                color: #333;
                white-space: pre-wrap;
                word-wrap: break-word;
                max-width: 100%;
                height: 40px;
                overflow: hidden;
                border-radius: 6px;
                box-shadow: 0 2px 5px rgba(0,0,0,0.1);
                transition: all 0.3s ease;
                cursor: pointer;
            }

            .json-box-wrapper:hover .json-box {
                height: auto;
                max-height: 400px;
                overflow: auto;
                z-index: 10;
            }
        </style>
    `;


 


    return `${style}<div class="json-box-wrapper"><div class="json-box">${jsonString}</div></div>`;
}

function handleGroupDoubleClick(groupID) {
    let th = document.getElementById("log-group");
    stickyTable.managerValueFilter(groupID, th);
    searchTextLogGroup = groupID;
    pagingPageNumber = 0;
    getNextPage();
}

function activeTooltipByElement(element, tooltipText) {

    $(element)
        .attr('data-original-title', tooltipText)
        .tooltip({
            container: 'body',
            placement: 'top',
            html: true,
            trigger: 'manual'
        });

    $(element).on('mouseenter', function () {

        const currentTooltipId = $(element).attr('aria-describedby');

        $('.tooltip').each(function () {
            const tooltipId = $(this).attr('id');
            if (tooltipId !== currentTooltipId) {
                // Trova l'elemento che ha questo tooltip come aria-describedby
                const $trigger = $('[aria-describedby="' + tooltipId + '"]');
                $trigger.tooltip('hide');
            }
        });
        $(this).tooltip('show');
    });


    $(element).on('mouseout', function () {
        const tooltipId = $(element).attr('aria-describedby');
        const $tooltip = $('#' + tooltipId);

        // Funzione per verificare se il mouse è sopra il tooltip
        function onMouseMove(e) {
            const rect = $tooltip[0]?.getBoundingClientRect();
            if (!rect) return;

            const insideTooltip =
                e.clientX >= rect.left &&
                e.clientX <= rect.right &&
                e.clientY >= rect.top &&
                e.clientY <= rect.bottom;

            if (!insideTooltip) {
                // Se il mouse è fuori dal tooltip, rimuovilo dopo 2.5s
                document.removeEventListener('mousemove', onMouseMove);
                setTimeout(() => {
                    $tooltip.remove();
                }, 3500);
            }
        }

        // Aggiungi il listener per monitorare il movimento del mouse
        document.addEventListener('mousemove', onMouseMove);
    });



}

function getTypeStyleAudit(typeID) {
    var color = "";
    switch (typeID) {
        case 1:
            color = "#93e8ff";
            break;
        case 2:
            color = "#ecda38";
                break;
        case 3:
            color = "#f17575";
            break;
        case 4:
            color = "#cc81f7";
            break;
        default:
            break;
        }
    return {
        color: `${color}`
    };
}

/*  Apertura filtro  */
function openFilterTable() {

    const df = document.getElementById('filterTable_log');
    df.classList.toggle('show-filter');

}
/*  Funzione di inizializzazione del filtro  */ // tab
function initFilterPanel(config, idFilterPanel) {
    stickyTable.initFilterPanel(config, idFilterPanel);
}
/*  GESTISCE HIDDEN COLUMN CON CHECBOX NEI FILTRI */  // tab
function toogleColumn(e) {
    stickyTable.toogleColumn("log-", 'filterPanel', e);
    //SavePresetViewTable();
}

 
/*  TOOGLE ASC-DESC  */ // tab
function toggleDescAsc(event) {
    stickyTable.toggleDescAsc(event);
    var obj = mappingLogsForSearch()
    _api("GetObjObj", "AuditTrail", "AuditTrailFilterGet", obj, getItem);
}
// Rendering view column  funzione aspx
function SetPresetViewTable(elements, data) {

    if (!loadPresetScheduled) {
        loadPresetScheduled = true;
        // Usa ko.tasks.schedule per eseguire la funzione dopo che tutti i binding sono completati.
        ko.tasks.schedule(function () {
            usrCfgGet('AccessControlHistoryLog.aspx', function (result) {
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
// Load view column
function LoadPresetViewTable() {
    usrCfgGet('AccessControlHistoryLog.aspx', function (result) {
        this.presetFilter = result;
    });
}
function SavePresetViewTable() {

    const checkboxes = document.querySelectorAll('.filter-row-section-1 input[type="checkbox"]');
    const checkboxData = {};

    checkboxes.forEach(checkbox => {
        checkboxData[checkbox.id] = checkbox.checked;
    });

    const jsonString = JSON.stringify(checkboxData);

    
    usrCfgSetAllProps('AccessControlHistoryLog.aspx', nameFilterDB, jsonString, function (result) {
        // console.log(result); // Stampalo per verificare il risultato
        if (result < 0) {
            console.error('Error on save selection.')
        }
    });
}

function selectedID() {
    var item = pagingViewModel.selected();
    if (item == null) return null;
    return typeof item.AcsGateGroupID == "function" ? item.AuditTrailID() : item.AuditTrailID;
}

function onSelectionChanged() {
    if (selectedID() != null) {

        $(document).ajaxStop(function () {
            $(this).unbind("ajaxStop");
           
        });
    }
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
function newGetShadow() {
    let value = pagingPageSize;

    if (isNaN(value) || value < 1) {
        value = 1;
    } else if (value > 100) {
        $.alert(msgAlertElementsOnTable, { type: 'warning', closeTime: 3000 });

    }
     
    pagingPageNumber = 0;
    pagingPageSize = value;
    //LoadPresetViewTable();
    getNextPage();
}


/// IMPORTANTE PER IL PAGING
document.getElementById("paging-control").innerHTML = pagingControlStr;

function validateForm() {
    document.getElementById("paging-control");
}


$(document).ready(function () {
     getTenant();
     dataGet();
    
    stickyTable = new StickyTable('tblData', nameUniqueTable)

    $(document).ajaxStop(function () {
        $(this).unbind("ajaxStop");
        debugger;

        buildVmEval = "";

 
        pagingPageSize = pageSize;
        getNextPage();
        // Attiva zona-filtro
        initFilterPanel(filterConfig, 'filterPanel');
    });
});


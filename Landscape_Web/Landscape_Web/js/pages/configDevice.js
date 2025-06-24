var paramDeviceID = 0;
var items;
var pageSize = 8;
var imgOk = false;
var searchText = null;
var searchTypeText = null;
var locations, deviceModels, parentDevices, attribs, multiAttribStates, statusAttrib, tag, pmlDevice, sites, tenants, siteTenants;
var buildVmEval;
var attribObjects = [];
var currentDeviceID = 0;
var isDelete = false;

var stickyTable = null;
var loadPresetScheduled = false;
var presetFilter = null;
const nameFilterDB = 'TableColumns_AcsDevice';
const nameUniqueTable = 'ConfigDevice1';

var searchTextBadgeID, searchTextBadgeName, searchTextAcsBadgeSN, searchTextBadgeType,
    searchTextBadgeTenant, searchTextBadgeRegion, searchTextBadgeProvince,
    searchTextBadgeSiteID, searchTextBadgeSite, searchTextBadgeLocationID , searchTextBadgeLocation = null;

var allBadgeRegions, allBadgeRegions2, allBadgeProvinces, allBadgeProvinces2 = null;


// VARIABILE DI CONFIGUARZIONE
const filterConfig = [
    {
        field: "id",
        label: "§§TBL/ID",
        order: "DeviceID",
        get filter_value() { return searchTextBadgeID; },
        set filter_value(value) { return searchTextBadgeID = value; },
        type: "number",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro ID: ${value}`)
    },
    {
        field: "name",
        label: "§§TBL/NAME",
        order: "DeviceName",
        get filter_value() { return searchTextBadgeName; },
        set filter_value(value) { return searchTextBadgeName = value; },
        type: "text",
        include: true,
        filterOptions: null, //  { return reduceSelectGeneral(allAcsUserType2); },
        funzioneCallback: (value) => console.log(`Filtro Badge Name: ${value}`)
    },
    {
        field: "sn",
        label: "§§TBL/SN",
        order: "DeviceSerialNumb",
        get filter_value() { return searchTextAcsBadgeSN; },
        set filter_value(value) { return searchTextAcsBadgeSN = value; },
        type: "text",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro SN: ${value}`)
    },
    {
        field: "type",
        label: "§§TBL/TYPE",
        order: "DeviceDeviceModelID",
        get filter_value() { return searchTextBadgeType; },
        set filter_value(value) { return searchTextBadgeType = value; },
        type: "select",
        include: true,
        get filterOptions() { return reduceSelectType(deviceTypes); },
        funzioneCallback: (value) => console.log(`Filtro Tipologia utente: ${value}`)
    },
    {
        field: "tenant",
        label: "§§TBL/TENANT",
        order: "TenantName",
        get filter_value() { return searchTextBadgeTenant; },
        set filter_value(value) { return searchTextBadgeTenant = value; },

        type: "checkbox",

        include: true,
        get filterOptions() { return reduceSelect(tenants); },
        funzioneCallback: (value) => console.log(`Filtro Tipologia utente: ${value}`)
    },
    {
        field: "region",
        label: "§§TBL/REGION",
        order: "RegionID",
        get filter_value() { return searchTextBadgeRegion; },
        set filter_value(value) { return searchTextBadgeRegion = value; },
        type: "select",
        include: true,
        get filterOptions() { return reduceSelectGeneral(allSiteRegions); },

        funzioneCallback: (value) => console.log(`Filtro regione: ${value}`)
    },
    {
        field: "province",
        label: "§§TBL/PROVINCE",
        order: "ProvinceID",
        get filter_value() { return searchTextBadgeProvince; },
        set filter_value(value) { return searchTextBadgeProvince = value; },
        type: "select",
        include: true,
        get filterOptions() { return reduceSelectProvince(allSiteProvinces); },

        funzioneCallback: (value) => console.log(`Filtro provincia: ${value}`)
    },
    {
        field: "site",
        label: "§§TBL/SITE",
        order: "SiteName",
        get filter_value() { return searchTextBadgeSite; },
        set filter_value(value) { return searchTextBadgeSite = value; },
        type: "autocompleteselect",
        include: true,
        get filterOptions() { return reduceSelectSite(filteredSites()); },

        funzioneCallback: () => ["searchTextBadgeSite", "searchTextBadgeSiteID"]
    },
    {
        field: "location",
        label: "§§TBL/LOCATION",
        order: "DeviceLocationName",
        get filter_value() { return searchTextBadgeLocation; },
        set filter_value(value) { return searchTextBadgeLocation = value; },
        type: "autocompleteselect",
        include: true,
        get filterOptions() { return reduceSelectLocation(locations); },

        funzioneCallback: () => ["searchTextBadgeLocation", "searchTextBadgeLocationID"]
    },
];



//RDD search
var searchFilterDeafult = {
    "paramDeviceID": 0,
    "searchText": null,
    "searchTypeText":null
};
function searchFilterDeafultReset(elem,param) {
    eval(param + "=" + searchFilterDeafult[param]);
    $(elem).css("display", "none");
    pagingPageNumber = 0;
    getNextPage();
}

var attribObj = function () {
    this.attrib = null;
    this.tagID = "";
};

function itemUpd(result) {

    ret = result;

    if (ret > 0) {
        currentDeviceID = result;

        if (!isDelete)
            updateAttribData();
        else {
            pagingPageNumber--;
            getNextPage();
            setNewItemMode();
        }
    }
    else
        $.alert(msgDataUpdateError);

    pagingPageNumber--;
    getNextPage();
}

function selectedID() {
    var item = pagingViewModel.selected();
    if (item == null) return null;
    return typeof item.DeviceID == "function" ? item.DeviceID() : item.DeviceID;
}

function setDefaultFocus() {
    setTimeout(function () { $("#txtDeviceName")[0].focus() }, 100);
}

function setNewItemMode() {
    currentDeviceID = 0;
    $("#txtDeviceName")[0].value = "";
    $("#txtDeviceDescr")[0].value = "";
    $("#txtDeviceSerialNumb")[0].value = "";
    pagingViewModel.selectedDeviceTypeID(undefined);
    pagingViewModel.selectedTenantID(undefined);
    pagingViewModel.selectedSiteID(undefined);
    pagingViewModel.selectedDeviceModelID(undefined);
    pagingViewModel.selectedDeviceShowPlan(true);
    pagingViewModel.selectedDeviceShowTree(true);
    pagingViewModel.selectedDeviceSkipParentAttribs(false);
    $("#ddlDeviceParentID")[0].selectedIndex = 0;
    $("#ddlDevice2ParentID")[0].selectedIndex = 0;
    $("#ddlDeviceLocationID")[0].selectedIndex = 0;
    $("#btnNew")[0].className = "formButtonDisabled";
    $("#btnConfirm")[0].value = "§§BTN/CREATE";
    if (_vars.RoleID == adminRoleID)
        $("#btnConfirm")[0].style.visibility = "visible";
    else
        $("#btnConfirm")[0].style.visibility = "hidden";
    $("#btnDelete")[0].className = "formButtonDisabled";
    setDefaultFocus();
    resetAttrib();
    pagingViewModel.select(-1, null);
}

function onSelectionChanged() {

    if (selectedID() != null) {
        var selDevice = pagingViewModel.selected();
        $("#btnNew")[0].className = "formButton";
        $("#btnConfirm")[0].value = "§§BTN/SAVE";
        $("#btnDelete")[0].className = "formButton";
        $("#ddlDeviceParentID")[0].selectedIndex = 0;
        $("#ddlDevice2ParentID")[0].selectedIndex = 0;

        if (_vars.RoleID == adminRoleID || _vars.RoleID == operatorRoleID)
            $("#btnConfirm")[0].style.visibility = "visible";

        currentDeviceID = selDevice.DeviceID;
        pagingViewModel.selectedDeviceTypeID(selDevice.DeviceModelDeviceTypeID);
        
     


        pagingViewModel.selectedDeviceModelID(selDevice.DeviceDeviceModelID);

        pagingViewModel.selectedDeviceShowPlan(selDevice.DeviceShowPlan);
        pagingViewModel.selectedDeviceShowTree(selDevice.DeviceShowTree);
        pagingViewModel.selectedDeviceSkipParentAttribs(selDevice.DeviceSkipParentAttribs);

        if (pagingViewModel.pagingViewModel.selected().DeviceTagID > 0)
            pagingViewModel.selectedDeviceTagID(selDevice.DeviceTagID);
        else
            pagingViewModel.selectedDeviceTagID(undefined);

        if (selDevice.DevicePmlDeviceID > 0)
            pagingViewModel.selectedPmlDeviceID(selDevice.DevicePmlDeviceID);
        else
            pagingViewModel.selectedPmlDeviceID(undefined);

        pagingViewModel.selectedTenantID(selDevice.DeviceTenantID);
        pagingViewModel.selectedSiteID(selDevice.DeviceSiteID);

        pagingViewModel.selectedLocationID(undefined);
        pagingViewModel.selectedLocationID(selDevice.DeviceLocationID);

        updateDeviceParent();
        updateAttrib();
    }
}

function parentDeviceGet(result) {
    parentDevices = result;

    $('#ddlDeviceParentID option').remove();
    $('#ddlDevice2ParentID option').remove();

    $('#ddlDeviceParentID').append($('<option>', {
        value: 0,
        text: selCaptionOptional
    }));

    $.each(parentDevices, function (i, item) {
        $('#ddlDeviceParentID').append($('<option>', {
            value: item.DeviceID,
            text: item.DeviceName
        }));
    });

    $('#ddlDevice2ParentID').append($('<option>', {
        value: 0,
        text: selCaptionOptional
    }));

    $.each(parentDevices, function (i, item) {
        $('#ddlDevice2ParentID').append($('<option>', {
            value: item.DeviceID,
            text: item.DeviceName
        }));
    });

    if (pagingViewModel.selectedIndex() > -1) {
        $("#ddlDeviceParentID")[0].value = items[pagingViewModel.selectedIndex()].DeviceParentID | 0;
        $("#ddlDevice2ParentID")[0].value = items[pagingViewModel.selectedIndex()].Device2ParentID | 0;
    }
}

function validateAttribsForm() {
    var validate = true;

    $.each(attribObjects, function (i, item) {

        if (!item.attrib.AttribAssignValueMandatory)
            return;

        if (item.tagID.indexOf("ddl") > -1) {
            if ($("#" + item.tagID)[0].selectedIndex == 0) {
                bootbox.alert("§§MSG/SELECT_STATE " + item.attrib.AttribName,
                                function (result) { setTimeout(function () { $("#" + item.tagID)[0].focus() }, 100); });
                return validate = false;
            }
        }
        else {
            if ($("#" + item.tagID)[0].value == "") {
                bootbox.alert("§§MSG/SELECT_ATTRIB " + item.attrib.AttribName,
                                function (result) { setTimeout(function () { $("#" + item.tagID)[0].focus() }, 100); });
                validate = false;
                return validate = false;
            }
            else if (item.attrib.AttribValueTextMaxLength > 0 && $("#" + item.tagID)[0].value.length > item.attrib.AttribValueTextMaxLength) {
                bootbox.alert(item.attrib.AttribName + " §§MSG/TOO_LONG",
                                function (result) { setTimeout(function () { $("#" + item.tagID)[0].focus() }, 100); });
                validate = false;
                return validate = false;
            }
            else if (item.attrib.ValueTypeRegEx != "") {

                var reg = new RegExp(item.attrib.ValueTypeRegEx);

                if (reg.test($("#" + item.tagID)[0].value))
                    return validate = true;

                bootbox.alert(item.attrib.AttribName + " §§MSG/INVALID",
                                function (result) { setTimeout(function () { $("#" + item.tagID)[0].focus() }, 100); });
                validate = false;
                return validate = false;
            }
        }

    });

    return validate;
}

function resetAttrib() {
    attribObjects = [];
    $("#tblAttrib").find("tbody").empty();
}


var attribUpdated = 0;
var attribToUpdate = 0;

function statusUpdate(result) {
    if (result != -1)
        attribUpdated++;
}

function updateAttribData() {
    var params;
    attribToUpdate = 0;
    attribUpdated = 0;

    $.each(attribObjects, function (i, item) {

        params = {
            DeviceID: currentDeviceID,
            AttribID: item.attrib.AttribID
        };

        if (item.attrib.AttribMultiAttribID > 0) {
            if ($("#" + item.tagID)[0].selectedIndex > 0)
                params.MultiAttribStateID = $("#" + item.tagID)[0].value;
        }
        else {
            switch (item.attrib.ValueTypeDataTypeID) {
                case 1: params.ValueInteger = $("#" + item.tagID)[0].value; break;
                case 2: params.ValueDecimal = $("#" + item.tagID)[0].value; break;
                case 3: params.ValueVarchar = $("#" + item.tagID)[0].value; break;
                case 4: params.ValueDateTime = dateFormat($("#" + item.tagID)[0].value, item.attrib.ValueTypeFormat); break;
            }
        }
        _api("GetIntObj", "Status", "StatusUpd", params, statusUpdate);
        attribToUpdate++;

    });

    $(document).ajaxStop(function () {
        $(this).unbind("ajaxStop");

        if (attribUpdated == attribToUpdate) {
            $.alert(msgDataUpdated, { type: 'success' });
            setNewItemMode();
        }
        else
            $.alert(msgDataUpdateError);
    });
}

function statusAttribGet(result) {
    statusAttrib = result;
    var attribValue;
    var attrib;

    $.each(attribObjects, function (i, item) {

        attrib = statusAttrib.filter(function (x) {
            return x.AttribID == item.attrib.AttribID;
        })[0];

        if (typeof attrib == "undefined")
            return true;

        if (item.attrib.AttribMultiAttribID > 0) {
            attribValue = attrib.MultiAttribStateID;
        }
        else if (item.attrib.ValueTypeDataTypeID == 4) {
            attribValue = attrib.DisplayValue;
        }
        else {
            switch (item.attrib.ValueTypeDataTypeID) {
                case 1: attribValue = attrib.StatusValueInteger; break;
                case 2: attribValue = attrib.StatusValueDecimal; break;
                case 3: attribValue = attrib.StatusValueVarchar; break;
            }
        }

        $("#" + item.tagID)[0].value = attribValue;
    });

}

function attribGet(result) {
    attribs = result;
    resetAttrib();

    $.each(attribs, function (index, value) {
        var tag;
        var a = new attribObj();
        var isBool = false;
        var divID = "divAttrib" + value.AttribID;
        a.attrib = value;

        if (value.AttribMultiAttribID > 0) {
            a.tagID = "ddlAttrib" + value.AttribID;
            tag = "<select style='max-width:13vw'>";
        }
        else if (value.ValueTypeTrue != "" || value.ValueTypeFalse != "") {
            a.tagID = "ddlAttrib" + value.AttribID;
            tag = "<select style='max-width:13vw'>";
            isBool = true;
        }
        else {
            a.tagID = "txtAttrib" + value.AttribID;
            tag = "<input type='text' style='width:13vw'>";
        }

        attribObjects[attribObjects.length] = a;

        $("#tblAttrib").find("tbody")
            .append($("<tr>")
                .append($("<td>").addClass("formLabel").text(value.AttribName))
                .append($("<td>").append($("<div id='" + divID + "'>").append($(tag).attr("id", a.tagID).addClass("formInput")))
                )
            );

        if (value.AttribMultiAttribID > 0) {

            states = multiAttribStates.filter(function (x) {
                return x.MultiAttribStateMultiAttribID ==
                        value.AttribMultiAttribID
            });

            $("#" + a.tagID).append($('<option>', {
                value: 0,
                text: value.AttribAssignValueMandatory ? selCaption : selCaptionOptional
            }));

            $.each(states, function (i, item) {

                $("#" + a.tagID).append($('<option>', {
                    value: item.MultiAttribStateID,
                    text: item.MultiAttribStateName
                }));
            });
        }
        else if (isBool) {

            $("#" + a.tagID).append($('<option>', {
                value: -1,
                text: value.AttribAssignValueMandatory ? selCaption : selCaptionOptional
            }));

            $("#" + a.tagID).append($('<option>', {
                value: 1,
                text: value.ValueTypeTrue
            }));

            $("#" + a.tagID).append($('<option>', {
                value: 0,
                text: value.ValueTypeFalse
            }));
        }

        if (value.ValueTypeDataTypeID == 4 && isDateFormat(value.ValueTypeFormat)) {

            $("#" + divID).append($("<input type='button' id='btnDt" + value.AttribID + "' class='formButtonDate' value='>>'/>"));

            $("#btnDt" + value.AttribID).datepicker({
                format: value.ValueTypeFormat,
                language: datePickerLanguage,
                autoclose: true,
                todayHighlight: true,
                toggleActive: false
            }).on('hide', dateChanged);

            $("#btnDt" + value.AttribID).click(function () {
                $("#btnDt" + value.AttribID).datepicker('show');
            });

            $("#" + a.tagID).attr('format', value.ValueTypeFormat);
        }

    });

    if (currentDeviceID > 0)
        _api("getListObj", "Status", "StatusAttribGet", { DeviceID: currentDeviceID }, statusAttribGet);
}

function dateChanged(ev) {

    $(this).datepicker("hide");

    if (typeof ev.date == "undefined")
        return;

    var i = $(this)[0].id.match(/btnDt(\d+)/)[1];
    var f = $("#txtAttrib" + i)[0].attributes['format'].value;

    if (f != "") {
        $(this)[0].value = ">>";
        $("#txtAttrib" + i)[0].value = ev.date.format(f);
    }
}

function updateDeviceParent() {

    if ($("#ddlDeviceDeviceModelID")[0].selectedIndex > 0)
        _api("getList", "TreeNode", "TreeNodeGetParent", $("#ddlDeviceDeviceModelID")[0].value + "/" + pagingViewModel.selectedSiteID(), parentDeviceGet);
}

function updateAttrib() {
    if ($("#ddlDeviceDeviceModelID")[0].selectedIndex > 0)
        _api("getList", "AttribAssign", "AttribAssignDeviceModelGet", $("#ddlDeviceDeviceModelID")[0].value + "/0", attribGet);
}


$(document).on('change', "#ddlDeviceDeviceModelID", function (e) {
    if ($("#ddlDeviceDeviceModelID")[0].selectedIndex == 0)
     return;

    updateDeviceParent();
    updateAttrib();
});

function btnOnNew() {
    setNewItemMode();
}

function updateItem() {
    isDelete = false;

    _api("GetIntObj", "Device", "DeviceUpd",{
            DeviceID: selectedID(),
            DeviceName: $("#txtDeviceName")[0].value,
            DeviceDescr: $("#txtDeviceDescr")[0].value,
            DeviceSerialNumb: $("#txtDeviceSerialNumb")[0].value,
            DeviceParentID: $("#ddlDeviceParentID")[0].value,
            Device2ParentID: $("#ddlDevice2ParentID")[0].value,
            DeviceDeviceModelID: $("#ddlDeviceDeviceModelID")[0].value,
            DeviceLocationID: $("#ddlDeviceLocationID")[0].value,
            DeviceSubLocationID: $("#ddlDeviceSubLocationID")[0].value,
            DeviceTagID: $("#ddlDeviceTagID")[0].value,
            DevicePmlDeviceID: $("#ddlDevicePmlDeviceID")[0].value,
            DeviceShowPlan: $("#chkDeviceShowPlan")[0].checked,
            DeviceShowTree: $("#chkDeviceShowTree")[0].checked,
            DeviceSkipParentAttribs: $("#chkDeviceSkipParentAttribs")[0].checked,
        }, itemUpd);
}

function btnOnConfirm() {
    var msg = "", item;
    if ($("#txtDeviceName")[0].value == "") {
        msg = "§§MSG/SELECT_DEV_NAME";
        item = $("#txtDeviceName")[0];
    }
    else if ($("#ddlTenantID")[0].selectedIndex == 0) {
        msg = "§§MSG/SELECT_DEV_TENANT";
        item = $("#ddlTenantID")[0];
    }
    else if ($("#ddlSiteID")[0].selectedIndex == 0) {
        msg = "§§MSG/SELECT_DEV_SITE";
        item = $("#ddlSiteID")[0];
    }
    else if ($("#ddlDeviceLocationID")[0].selectedIndex == 0) {
        msg = "§§MSG/SELECT_DEV_LOC";
        item = $("#ddlDeviceLocationID")[0];
    }
    else if ($("#ddlDeviceModelDeviceTypeID")[0].selectedIndex == 0) {
        msg = "§§MSG/SELECT_DEV_TYPE";
        item = $("#ddlDeviceModelDeviceTypeID")[0];
    }
    else if ($("#ddlDeviceDeviceModelID")[0].selectedIndex == 0) {
        msg = "§§MSG/SELECT_DEV_MODEL";
        item = $("#ddlDeviceDeviceModelID")[0];
    }
   
    if (msg != "")
        bootbox.alert(msg, function (result) { setTimeout(function () { item.focus() }, 100); });
    else {
        if (validateAttribsForm())
            updateItem();
    }
}

function btnOnDelete() {
    bootbox.confirm(msgItemDeleteConfirm, function (result) {
        if (result) {
            isDelete = true;
            _api("GetInt", "Device", "DeviceDel", selectedID(), itemUpd);
        }
    });
}

function onIDSearch() {
    bootbox.prompt({
        title: msgItemFind,
        value: paramDeviceID == 0 ? "" : paramDeviceID,
        callback: function (result) {
            result != null? $("#paramDeviceID_Reset").css("display", "inline"):$("#paramDeviceID_Reset").css("display", "none");
            paramDeviceID = result != null ? result : 0;
            pagingPageNumber = 0;
            getNextPage();
        }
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

function onTypeSearch() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchTypeText,
        callback: function (result) {
            result != null ? $("#searchTypeText_Reset").css("display", "inline") : $("#searchTypeText_Reset").css("display", "none");
            searchTypeText = result;
            pagingPageNumber = 0;
            getNextPage();
        }
    });
}
/// FILTRI TAB
// filter ID  => number
function onSearchBadgeID(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="number" id="searchTextBadgeID_Input"
                    value="${searchTextBadgeID && searchTextBadgeID !== 0 ? searchTextBadgeID : ''}" 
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
                    searchTextBadgeID = selectedValue;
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
                    let selectedValue = Number(document.getElementById("searchTextBadgeID_Input").value);
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextBadgeID = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextBadgeID_Input");
    });
}

// filter Name   => string
function onSearchBadgeName(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="text" id="searchTextBadgeName_Input" value="${searchTextBadgeName || ''}" class="form-control"/>
            </div>
        `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    let selectedValue = null;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextBadgeName = selectedValue;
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
                    let selectedValue = document.getElementById("searchTextBadgeName_Input").value;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextBadgeName = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextBadgeName_Input");
    });
}

// filter Serial Number S/N   => string
function onSearchBadgeSN(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="text" id="searchTextAcsBadgeSN_Input" value="${searchTextAcsBadgeSN || ''}" class="form-control"/>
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
    });
}

// filter Tipo => select
function onSearchBadgeType(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase() + 'DA SISTEMARE TYPE - DA AGGIUNGERE alla query d ingresso ',
        message: `
        <div class="div-body-dialog-bootbox">
            <select id="searchTextBadgeType_Select" class="form-control">
                <option value="" ${!searchTextBadgeType ? "selected" : ""}></option>
                ${reduceSelectType(deviceTypes).map(x => `
                    <option value="${x.value}" ${searchTextBadgeType && parseInt(searchTextBadgeType) === x.value ? "selected" : ""}>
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
                    stickyTable.managerValueFilter(selectedValue, th, "select", reduceSelectType(deviceTypes));
                    searchTextBadgeType = selectedValue;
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
                    let selectedValue = document.getElementById("searchTextBadgeType_Select").value || null;
                    stickyTable.managerValueFilter(selectedValue, th, "select", reduceSelectType(deviceTypes));
                    searchTextBadgeType = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextBadgeType_Select");
    });
}


// filter Unità terr / Tenant  => checkBox
function onSearchBadgeTenant(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div>
                <div id="checkboxContainerS" class="div-body-dialog-bootbox">
                    ${reduceSelect(tenants).map(x => `
                        <div class="check-dialog-bootbox">
                            <input type="checkbox" id="${x.value}" value="${x.value}" 
                            ${(searchTextBadgeTenant && searchTextBadgeTenant.includes(x.value)) ? "checked" : ""}>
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
                    searchTextBadgeTenant = selectedValues;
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
                    searchTextBadgeTenant = selectedValues;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            },
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("checkboxContainerS");

        let selectedRegion = searchTextBadgeRegion; 
        let selectedProvince = searchTextBadgeProvince;
        let selectedSite = searchTextBadgeSite;
        let selectedLocation = searchTextBadgeLocation;


        // Percorriamo tutti i checkbox dei tenant.
        if (selectedRegion != null || selectedProvince != null || selectedSite != null || selectedLocation != null)
            $("#checkboxContainerS input[type='checkbox']").each(function () {
                let tenantId = parseInt($(this).val());

                // Verifica la validità in base ai filtri "region" e "province"
                let validForRegion = isTenantValid(tenantId, selectedRegion, 'region');
                let validForProvince = isTenantValid(tenantId, selectedProvince, 'province');
                let validForSite = isTenantValid(tenantId, selectedSite, 'site');
                let validForLocation = isTenantValid(tenantId, selectedLocation, 'location');


                if (validForRegion == true) {
                    console.log(8)
                }
                // Se un filtro non è definito, quel controllo è considerato "valido" (true) perché non vincola la ricerca.
                let isValid = validForRegion && validForProvince && validForSite && validForLocation;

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
        const region = allBadgeRegions.filter(r => r.Id == province[0].ProvinceRegion )
        return tenantId === region[0].TenantID;
    }

    if (filterType === 'location') {
        const location = locations.some(c => c.LocationName.toLowerCase().includes(selectedParam.toLowerCase()) && c.SiteTenantID == tenantId );        
        return location;
    }

    if (filterType === 'site') {
        const site = sites.some(c => c.SiteName.toLowerCase().includes(selectedParam.toLowerCase()) && c.SiteTenantID == tenantId);  
        return site;
    }

    return false; // Se filterType non corrisponde a quelli previsti.
}


// filter Regione =>  select
function onSearchBadgeRegion(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
        <div class="div-body-dialog-bootbox">
            <select id="searchTextBadgeRegion_Select" class="form-control">
                <option value="" ${!searchTextBadgeRegion ? "selected" : ""}></option>
                ${reduceSelectGeneral(allBadgeRegions).map(x => `
                    <option value="${x.value}" ${searchTextBadgeRegion && parseInt(searchTextBadgeRegion) === x.value ? "selected" : ""}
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
                    searchTextBadgeRegion = selectedValue;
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
                    let selectedValue = document.getElementById("searchTextBadgeRegion_Select").value || null;
                    stickyTable.managerValueFilter(selectedValue, th, "select", reduceSelectGeneral(allBadgeRegions));
                    searchTextBadgeRegion = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextBadgeRegion_Select");
        filterRegionsOnOpen();
    });
}
function filterRegionsOnOpen() {
    let selectedProvince = searchTextBadgeProvince;   
    let selectedSite = searchTextBadgeSite; 
    let selectedLocation = searchTextBadgeLocation; 
    // Per il Tenant, ci aspettiamo un array; se è non vuoto lo usiamo per filtrare
    let selectedTenant = (searchTextBadgeTenant && searchTextBadgeTenant.length > 0) ? searchTextBadgeTenant : null;

    let optionsArray = [];

    // Applichiamo il filtro solo se almeno un filtro (Provincia, Città o Tenant) è attivo
    if (selectedProvince || selectedLocation || selectedTenant || selectedSite) {
        $("#searchTextBadgeRegion_Select option").each(function () {
            let regionID = $(this).attr("value");

            let validFromTenant = !selectedTenant ||
                allBadgeRegions.some(c => c.Id == regionID && selectedTenant.includes(c.TenantID));

            let validFromProvince = !selectedProvince ||
                allBadgeProvinces.some(p => p.Id == parseInt(selectedProvince) && p.ProvinceRegion == regionID);

            let validFromSite = !selectedSite ||
                sites.some(p => p.SiteName.toLowerCase().includes(selectedSite.toLowerCase()) && p.RegionID == regionID);

            let validFromLocation = !selectedLocation || locations.some(c =>
                c.LocationName.toLowerCase().includes(selectedLocation.toLowerCase()) &&
                allBadgeRegions.some(r => r.TenantID == c.SiteTenantID && r.Id == regionID)
            );

            let isRegionValid = validFromProvince && validFromSite && validFromLocation && validFromTenant;

            // Applica lo stile per indicare che l'opzione non è selezionabile se non valida
            $(this).prop("disabled", !isRegionValid)
                .css("color", isRegionValid ? "" : "#aaa")
                .css("opacity", isRegionValid ? "" : "0.6");

            optionsArray.push({ element: this, isValid: isRegionValid });
        });
        // Ordiniamo: le opzioni valide (isValid true) vengono posizionate in cima
        optionsArray.sort((a, b) => b.isValid - a.isValid);
        optionsArray.forEach(opt => $("#searchTextBadgeRegion_Select").append(opt.element));
    }
}


// filter Provincia => select
function onSearchBadgeProvince(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
        <div class="div-body-dialog-bootbox">
            <select id="searchTextBadgeProvince_Select" class="form-control">
                <option value="" ${!searchTextBadgeProvince ? "selected" : ""}></option>
                ${reduceSelectProvince(allBadgeProvinces).map(x => `
                    <option value="${x.value}" ${searchTextBadgeProvince && parseInt(searchTextBadgeProvince) === x.value ? "selected" : ""}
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
                    searchTextBadgeProvince = selectedValue;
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
                    let selectedValue = document.getElementById("searchTextBadgeProvince_Select").value || null;
                    stickyTable.managerValueFilter(selectedValue, th, "select", reduceSelectProvince(allBadgeProvinces));
                    searchTextBadgeProvince = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextBadgeProvince_Select");
        filterProvincesOnOpen();
    });
}
function filterProvincesOnOpen() {
    let selectedRegion = searchTextBadgeRegion;
    let selectedSite = searchTextBadgeSite; 
    let selectedLocation = searchTextBadgeLocation;
    let selectedTenant = (searchTextBadgeTenant && searchTextBadgeTenant.length > 0) ? searchTextBadgeTenant : null;
    let optionsArray = [];

    $("#searchTextBadgeProvince_Select option").each(function () {
        let provinceRegionID = $(this).attr("data-region-id");
        let provinceValue = $(this).attr("value");
 
        // Condizione in base alla Regione: se una regione è selezionata, la provincia deve appartenere a quella Regione.
        let validFromRegion = !selectedRegion ||
            allBadgeRegions.some(r => r.Id == parseInt(selectedRegion) && r.Id == provinceRegionID);

        let validFromSite = !selectedSite ||
            sites.some(p => p.SiteName.toLowerCase().includes(selectedSite.toLowerCase()) && p.CityProvinceID == provinceValue);

        let validFromLocation = !selectedLocation || locations.some(c =>
            c.LocationName.toLowerCase().includes(selectedLocation.toLowerCase()) &&
            sites.some(r => r.SiteID == c.LocationSiteID && r.CityProvinceID == provinceValue)
        );

        let validFromTenant = !selectedTenant ||
            allBadgeRegions.some(c => c.Id == provinceRegionID && selectedTenant.includes(c.TenantID));

        let isProvinceValid = validFromRegion && validFromSite && validFromLocation && validFromTenant;

        $(this).prop("disabled", !isProvinceValid)
            .css("color", isProvinceValid ? "" : "#aaa")
            .css("opacity", isProvinceValid ? "" : "0.6");

        optionsArray.push({ element: this, isValid: isProvinceValid });
    });
    // Ordina le opzioni in modo che quelle valide risultino in cima
    optionsArray.sort((a, b) => b.isValid - a.isValid);
    optionsArray.forEach(opt => $("#searchTextBadgeProvince_Select").append(opt.element));
}


// filter Site  => select
function onSearchBadgeSite_OLD(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase()+' -SISTEMARE SITENAME - SITEID',
        message: `
        <div class="div-body-dialog-bootbox">
            <select id="searchTextBadgeSite_Select" class="form-control">
                <option value="" ${!searchTextBadgeSite ? "selected" : ""}></option>
                ${reduceSelectSite(filteredSites()).map(x => `
                    <option value="${x.value}" ${searchTextBadgeSite && parseInt(searchTextBadgeSite) === x.value ? "selected" : ""}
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
                    stickyTable.managerValueFilter(selectedValue, th, "select", reduceSelectSite(filteredSites()));
                    searchTextBadgeSite = selectedValue;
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
                    let selectedValue = document.getElementById("searchTextBadgeSite_Select").value || null;
                    stickyTable.managerValueFilter(selectedValue, th, "select", reduceSelectSite(filteredSites()));
                    searchTextBadgeSite = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextBadgeSite_Select");
        filterSitesOnOpen();
    });
}
function filterSitesOnOpen_OLD() {
    let selectedRegion = searchTextBadgeRegion;
    let selectedProvince = searchTextBadgeProvince;
    let selectedLocation = searchTextBadgeLocation;
    let selectedTenant = (searchTextBadgeTenant && searchTextBadgeTenant.length > 0) ? searchTextBadgeTenant : null;
    let optionsArray = [];


    $("#searchTextBadgeSite_Select option").each(function () {
        let siteRegionID = $(this).attr("data-region-id");
        let siteValue = $(this).attr("value");

        let filterList = sites.filter(s => s.SiteID == siteValue);
        let siteProvinceID = filterList.length != 0 ? filterList[0].CityProvinceID : null;  


        let validFromRegion = !selectedRegion ||
            allBadgeRegions.some(r => r.Id == parseInt(selectedRegion) && r.Id == siteRegionID);

        let validFromProvince = !selectedProvince ||
            siteProvinceID == selectedProvince;

        let validFromLocation = !selectedLocation || locations.some(c =>
            c.LocationID == selectedLocation &&
            allBadgeRegions.some(r => r.TenantID == c.SiteTenantID && r.Id == siteRegionID)
        );

        let validFromTenant = !selectedTenant ||
            allBadgeRegions.some(c => c.Id == siteRegionID && selectedTenant.includes(c.TenantID));

        let isSiteValid = validFromRegion && validFromProvince && validFromLocation && validFromTenant;

        $(this).prop("disabled", !isSiteValid)
            .css("color", isSiteValid ? "" : "#aaa")
            .css("opacity", isSiteValid ? "" : "0.6");

        optionsArray.push({ element: this, isValid: isSiteValid });
    });
    // Ordina le opzioni in modo che quelle valide risultino in cima
    optionsArray.sort((a, b) => b.isValid - a.isValid);
    optionsArray.forEach(opt => $("#searchTextBadgeSite_Select").append(opt.element));
}


function onSearchBadgeSite(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
        <div class="div-body-dialog-bootbox">
            <input type="text" id="searchSiteInput" value="${searchTextBadgeSite || ''}" class="form-control" placeholder="Cerca sito...">
            <input type="hidden" id="searchSiteIDInput" value="${searchTextBadgeSiteID || ''}">
        </div>
        `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    stickyTable.managerValueFilter(null, th, "autocompleteselect", reduceSelectSite(sites));
                    searchTextBadgeSite = null;
                    searchTextBadgeSiteID = null;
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

                    if (selectedID == null && (selectedName != null && selectedName!= '')) {
                        selectedID = sites.find(s => s.SiteName.toLowerCase() === selectedName.toLowerCase())?.SiteID;
                    }

                    if (selectedID != null) {
                        stickyTable.managerValueFilter(selectedName, th, "autocompleteselect", reduceSelectSite(sites));
                        searchTextBadgeSite = selectedName;
                        searchTextBadgeSiteID = selectedID;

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
            let selectedRegion = searchTextBadgeRegion;
            let selectedProvince = searchTextBadgeProvince;
            let selectedLocation = searchTextBadgeLocation;
            let selectedTenant = (searchTextBadgeTenant && searchTextBadgeTenant.length > 0) ? searchTextBadgeTenant : null;

            setTimeout(function () {
                let validSiteIDsFromLocation = [];

                if (selectedLocation) {
                    validSiteIDsFromLocation = locations
                        .filter(loc => loc.LocationName.toLowerCase().includes(selectedLocation.toLowerCase()))
                        .map(loc => loc.LocationSiteID);
                }

                let filteredSites = sites.filter(s =>
                    (!selectedRegion || s.RegionID == selectedRegion) &&
                    (!selectedProvince || s.CityProvinceID == selectedProvince) &&
                    (!selectedTenant || selectedTenant.includes(s.SiteTenantID)) &&
                    (!selectedLocation || validSiteIDsFromLocation.includes(s.SiteID)) &&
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
            searchTextBadgeSite = ui.item.value;
            searchTextBadgeSiteID = ui.item.siteID;

        }
    });

    $("#searchSiteInput").on("keypress", function (event) {
        if (event.key === "Enter") {
            let name = $(this).val().trim();

            let matchedSite = sites.find(s => s.SiteName.toLowerCase() === name.toLowerCase());
            if (matchedSite) {
                $("#searchSiteInput").val(matchedSite.SiteName);
                $("#searchSiteIDInput").val(matchedSite.SiteID);
                searchTextBadgeSite = matchedSite.SiteName;
                searchTextBadgeSiteID = matchedSite.SiteID;
            }
            $(".bootbox .btn-primary").click();
        }
    });

    // Stile z-index per rendere visibile il menu
    let style = document.createElement('style');
    style.innerHTML = '.ui-autocomplete { z-index: 999999 !important; position: absolute !important; }';
    document.head.appendChild(style);
}



// filter Ubicazione - Location => select
function onSearchBadgeLocation_OLD(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
        <div class="div-body-dialog-bootbox">
            <select id="searchTextBadgeLocation_Select" class="form-control">
                <option value="" ${!searchTextBadgeLocation ? "selected" : ""}></option>
                ${reduceSelectLocation(locations).map(x => `
                    <option value="${x.value}" ${searchTextBadgeLocation && parseInt(searchTextBadgeLocation) === x.value ? "selected" : ""}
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
                    stickyTable.managerValueFilter(selectedValue, th, "select", reduceSelectLocation(locations));
                    searchTextBadgeLocation = selectedValue;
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
                    let selectedValue = document.getElementById("searchTextBadgeLocation_Select").value || null;
                    stickyTable.managerValueFilter(selectedValue, th, "select", reduceSelectLocation(locations));
                    searchTextBadgeLocation = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextBadgeLocation_Select");
        filterLocationsOnOpen();
    });
}
function filterLocationsOnOpen_OLD() {
    let selectedRegion = searchTextBadgeRegion;
    let selectedProvince = searchTextBadgeProvince;
    let selectedSite = searchTextBadgeSite; 
    let selectedTenant = (searchTextBadgeTenant && searchTextBadgeTenant.length > 0) ? searchTextBadgeTenant : null;
    let optionsArray = [];


    $("#searchTextBadgeLocation_Select option").each(function () {
        let locationTenantID = $(this).attr("data-tenant-id");
        let locationSiteID = $(this).attr("data-site-id");
        let locationValue = $(this).attr("value");

        let filterList = sites.filter(s => s.SiteTenantID == locationTenantID && s.SiteID == locationSiteID);
        let locationRegionID = filterList.length != 0 ? filterList[0].RegionID : null;  
        let locationProvinceID = filterList.length  != 0 ? filterList[0].CityProvinceID:null;  


        let validFromRegion = !selectedRegion ||
            allBadgeRegions.some(r => r.Id == parseInt(selectedRegion) && r.Id == locationRegionID);

        let validFromProvince = !selectedProvince ||
            locationProvinceID == selectedProvince;

        let validFromSite = !selectedSite ||
            locations.some(p => p.LocationSiteID == parseInt(selectedSite) && p.SiteTenantID == locationTenantID);

     

        let validFromTenant = !selectedTenant ||
            allBadgeRegions.some(c => c.Id == locationRegionID && selectedTenant.includes(c.TenantID));

        let isSiteValid = validFromRegion && validFromProvince && validFromSite && validFromTenant;

        $(this).prop("disabled", !isSiteValid)
            .css("color", isSiteValid ? "" : "#aaa")
            .css("opacity", isSiteValid ? "" : "0.6");

        optionsArray.push({ element: this, isValid: isSiteValid });
    });
    // Ordina le opzioni in modo che quelle valide risultino in cima
    optionsArray.sort((a, b) => b.isValid - a.isValid);
    optionsArray.forEach(opt => $("#searchTextBadgeLocation_Select").append(opt.element));
}

function onSearchBadgeLocation(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
        <div class="div-body-dialog-bootbox">
            <input type="text" id="searchLocationInput" value="${searchTextBadgeLocation || ''}" class="form-control" placeholder="Cerca ubicazione...">
            <input type="hidden" id="searchLocationIDInput" value="${searchTextBadgeLocationID || ''}">
        </div>
        `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    stickyTable.managerValueFilter(null, th, "autocompleteselect", reduceSelectLocation(locations));
                    searchTextBadgeLocation = null;
                    searchTextBadgeLocationID = null;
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
                    const selectedName = document.getElementById("searchLocationInput").value || null;
                    let selectedID = document.getElementById("searchLocationIDInput").value || null;

                    if (selectedID == null && (selectedName != null && selectedName != '')) {
                        selectedID = locations.find(l => l.LocationName.toLowerCase() === selectedName.toLowerCase())?.LocationID;
                    }

                    if (selectedID != null) {
                        stickyTable.managerValueFilter(selectedName, th, "autocompleteselect", reduceSelectLocation(locations));
                        searchTextBadgeLocation = selectedName;
                        searchTextBadgeLocationID = selectedID;
                        pagingPageNumber = 0;
                        getNextPage();
                    }      
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchLocationInput");
        initializeLocationAutocomplete();
    });
}
function initializeLocationAutocomplete() {
    $("#searchLocationInput").autocomplete({
        source: function (request, response) {
            const selectedRegion = searchTextBadgeRegion;
            const selectedProvince = searchTextBadgeProvince;
            const selectedSite = searchTextBadgeSite;
            const selectedTenant = (searchTextBadgeTenant && searchTextBadgeTenant.length > 0) ? searchTextBadgeTenant : null;

            const filteredLocations = locations.filter(loc => {
                const site = sites.find(s => s.SiteID === loc.LocationSiteID);
                if (!site) return false;

                const validFromRegion = !selectedRegion || site.RegionID == selectedRegion;
                const validFromProvince = !selectedProvince || site.CityProvinceID == selectedProvince;
                const validFromSite = !selectedSite || loc.SiteName.toLowerCase().includes(selectedSite.toLowerCase());
                const validFromTenant = !selectedTenant || selectedTenant.includes(loc.SiteTenantID);

                return validFromRegion && validFromProvince && validFromSite && validFromTenant &&
                    loc.LocationName.toLowerCase().includes(request.term.toLowerCase());
            });

            filteredLocations.sort((a, b) => a.LocationName.localeCompare(b.LocationName));

            response(filteredLocations.slice(0, 50).map(loc => ({
                label: loc.LocationName,
                value: loc.LocationName,
                locationID: loc.LocationID
            })));
        },

        minLength: 1,
        delay: 300,
        select: function (event, ui) {
            $("#searchLocationInput").val(ui.item.value);
            $("#searchLocationIDInput").val(ui.item.locationID);
            searchTextBadgeLocation = ui.item.value;
            searchTextBadgeLocationID = ui.item.locationID;

        }
    });

    $("#searchLocationInput").on("keypress", function (event) {
        if (event.key === "Enter") {
            const name = $(this).val().trim();
            const matchedLoc = locations.find(l => l.LocationName.toLowerCase() === name.toLowerCase());

            if (matchedLoc) {
                $("#searchLocationInput").val(matchedLoc.LocationName);
                $("#searchLocationIDInput").val(matchedLoc.LocationID);
                searchTextBadgeLocation = matchedLoc.LocationName;
                searchTextBadgeLocationID = matchedLoc.LocationID;
            }
            $(".bootbox .btn-primary").click();
        }
    });

    const style = document.createElement('style');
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

    stickyTable.resetAllFilter(filterConfig, 'device')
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
        //        $("#numRecTotale").text(result.length + "/" + result[0].TotalCount);

        $("#numRecTotale").text("/" + result._TotalCount);
    }

    items = result.List;

    if (typeof result.List == "undefined")
        updatePagingCustom(0, 0, items, onSelectionChanged, buildVmEval);
    else {
        if (pagingPageNumber > result._TotalPages)
            pagingPageNumber--;

        updatePagingCustom(result._TotalCount, result._TotalPages, items, onSelectionChanged, buildVmEval);
    }

    if (paramDeviceID)
        setFirstItem();
}

function getNextPage() {
    pagingPageNumber++;

    var obj = mappingDeviceForSearch()
    _api("GetObjObj", "Device", "DeviceFilterGet", obj, getItem);
   // _api("GetList", "Device", "DeviceGet", paramDeviceID + "/0/0/0/0/0/0/" + searchText + "/" + searchTypeText + "/NULL/" + pagingPageNumber + "/" + pagingPageSize, getItem);
}

function getPrevPage() {
    pagingPageNumber--;
    var obj = mappingDeviceForSearch()
    _api("GetObjObj", "Device", "DeviceFilterGet", obj, getItem);
   // _api("GetList", "Device", "DeviceGet", paramDeviceID + "/0/0/0/0/0/0/" + searchText + "/" + searchTypeText + "/NULL/" + pagingPageNumber + "/" + pagingPageSize, getItem);
}

function getDeviceModel(result) {
    deviceModels = result;
}

function getLocation(result) {
    locations = result;
}

function getState(result) {
    multiAttribStates = result;
}

function getDeviceType(result) {
    deviceTypes = result;
}

function getTag(result) {
    tag = result;
}

function getPmlDevice(result) {
    pmlDevice = result;
}

function getSite(result) {
    sites = result;
}

function getTenant(result) {
    tenants = result;
}

function getSiteTenant(result) {
    siteTenants = result;
}
// Caricamento lookup Gender-type
function getLookup(res) {
   // console.log(res)
    allBadgeRegions = res.Regions;
    allBadgeRegions2 = res.Regions

    allBadgeProvinces = res.Provinces;
    allBadgeProvinces2 = res.Provinces;

}
function dataGet() {
    _api("getList", "Location", "LocationGet", "0/0/0/0/0/0/NULL", getLocation);
    _api("getList", "DeviceModel", "DeviceModelGet", "0/0/0/NULL", getDeviceModel);
    _api("GetList", "MultiAttribState", "MultiAttribStateGet", "0/0/0/0/0/NULL/NULL", getState);
    _api("GetList", "DeviceType", "DeviceTypeGet", "0/0/0/NULL", getDeviceType);
    _api("GetList", "Tag", "TagGet", "0/0/0/NULL", getTag);
    _api("GetList", "Device", "DeviceGet", "0/3/0/0/0/0/0/NULL/NULL/NULL/0/0", getPmlDevice);
    _api("getList", "Site", "SiteGet", "0/NULL/NULL/NULL/NULL/0/0", getSite);
    _api("getList", "Tenant", "TenantGet", "0/NULL/0/0", getTenant);
    _api("getList", "Site", "SiteTenantGet", "0", getSiteTenant);
    _api("getObj", "LookupService", "LookupServiceGet", "", getLookup);

}



function updatePagingCustom(totalCount, totalPages, data, selectionChanged, buildVmEval) {
    pagingTotalCount = totalCount;
    pagingTotalPages = totalPages;
    pagingOnselectionChanged = selectionChanged;

    saveHiddenColumnsCustom(nameUniqueTable);

    if (!pagingInitDone) {
        pagingData = data;
        pagingViewModel = buildPagingViewModel(data, buildVmEval);

        pagingViewModel.selectedDeviceTypeID = ko.observable();
        pagingViewModel.selectedDeviceModelID = ko.observable();
        pagingViewModel.selectedSubLocationID = ko.observable();
        pagingViewModel.selectedDeviceTagID = ko.observable();
        pagingViewModel.selectedPmlDeviceID = ko.observable();
        pagingViewModel.selectedDeviceShowPlan = ko.observable();
        pagingViewModel.selectedDeviceShowTree = ko.observable();
        pagingViewModel.selectedDeviceSkipParentAttribs = ko.observable();
        pagingViewModel.tagEnabled = ko.observable(false);
        pagingViewModel.selectedTenantID = ko.observable();
        pagingViewModel.selectedSiteID = ko.observable();
        pagingViewModel.selectedLocationID = ko.observable();

        pagingViewModel.SrcByDevice = ko.computed(function () {
            var modelIconID = 0, deviceTypeIconID = 0;

            if (!self.selected())
                return null;

            deviceTypeID = self.selectedDeviceTypeID();
            deviceModelID = self.selectedDeviceModelID();

            model = deviceModels.filter(function (x) {
                return x.DeviceModelID == deviceModelID;
            });

            if (model.length > 0)
                modelIconID = model[0].DeviceModelImgIconID;

            deviceType = deviceTypes.filter(function (x) {
                return x.DeviceTypeID == deviceTypeID;
            });

            if (deviceType.length > 0)
                deviceTypeIconID = deviceType[0].DeviceTypeImgIconID;

            iconID = modelIconID > 0 ? modelIconID : deviceTypeIconID;

            if (iconID == 0)
                return null;

            return "data:image;base64," + _icons[iconID].IconImg;

        }, this);


        pagingViewModel.filteredSites = ko.computed(function () {
            if (!self.tenants)
                return [];

            if (!self.selectedTenantID())
                return self.Site();

            return ko.utils.arrayFilter(self.Site(), function (x) {
                return (x.SiteTenantID === self.selectedTenantID());
            });
        }, this);

        pagingViewModel.filteredLocations = ko.computed(function () {
            if (!self.selectedSiteID())
                return [];

            var result = ko.utils.arrayFilter(self.Location(), function (x) {
                return (x.LocationSiteID === self.selectedSiteID());
            });

            return result;
        }, this);

        pagingViewModel.selectedSubLocationID = ko.computed(function () {
            if (!self.selected() || !self.selected().DeviceSubLocationID) {
                return null;
            }
            return self.selected().DeviceSubLocationID;
        }, this);

        pagingViewModel.TagByDeviceTypeID = ko.computed(function () {
            if (!self.selectedDeviceTypeID()) {
                self.tagEnabled(false);
                return null;
            }

            var tags = ko.utils.arrayFilter(self.Tag(), function (x) {
                return (x.TagDeviceTypeID === self.selectedDeviceTypeID());
            });

            if (tags.length > 0)
                self.tagEnabled(true);
            else
                self.tagEnabled(false);

            return tags;
        }, this);

        pagingViewModel.DeviceModelByDeviceTypeID = ko.computed(function () {
            if (!self.selectedDeviceTypeID()) {
                return null;
            }
            return ko.utils.arrayFilter(self.DeviceModel(), function (x) {
                return (x.DeviceModelDeviceTypeID === selectedDeviceTypeID());
            });
        }, this);

        ko.applyBindings({
            paging: pagingViewModel,
            onPagingAfterRender: restoreHiddenColumnsCustom(nameUniqueTable)
        }, $("#tblPaging")[0]);
        pagingInitDone = true;
    }
    else {
        pagingData = data;
        pagingViewModel.page(pagingData);

        if (pagingPageNumber == 1)
            pagingPageOffset = 0;

        pagingViewModel.pageIndex(pagingPageNumber - 1);
        pagingViewModel.update.valueHasMutated();
        // Evita sfarfallio in aggiornamento numero lista se ci sono colonne nascoste
        ko.tasks.schedule(function () {
            restoreHiddenColumnsCustom(nameUniqueTable)
        });
    }
}


function saveHiddenColumnsCustom(uniqueIdTable) {

    const hiddenColumns = [];
    document.querySelectorAll("th").forEach((th, index) => {
        if (th.style.display === "none") {
            hiddenColumns.push(index);
        }
    });
    h_Columns["hiddenColumns" + uniqueIdTable] = hiddenColumns;
}
function restoreHiddenColumnsCustom(uniqueIdTable) {
    //   h_Columns["hiddenColumns" + uniqueIdTable] = hiddenColumns;

    let hiddenColumns = h_Columns["hiddenColumns" + uniqueIdTable]; //[JSON.parse(localStorage.getItem("hiddenColumns" + uniqueIdTable) || "[]")];
    if (hiddenColumns != []) {
        saveHiddenColumnsCustom(uniqueIdTable);
        hiddenColumns = h_Columns["hiddenColumns" + uniqueIdTable]; //JSON.parse(localStorage.getItem("hiddenColumns" + uniqueIdTable) || "[]");
    }

    var tg = document.querySelector(".table-test");
    if (!tg) return;

    // Nascondi temporaneamente la tabella per evitare flicker
    // Usare "display: none" funziona bene, ma se vuoi mantenere lo spazio occupato
    // potresti usare "visibility: hidden".
    tg.style.display = "none";

    var stickyTable = new StickyTable(tg.id, uniqueIdTable);
    stickyTable.fixLeft(null)
    //  console.log(hiddenColumns);
    // Aggiorna le celle della tabella applicando le regole per colonne nascoste

    tg.querySelectorAll("tr").forEach(row => {
        row.querySelectorAll("td").forEach((td, index) => {
            if (hiddenColumns.includes(index + 1)) {
                td.style.display = "none";
                td.style.position = "relative";
            } else {
                td.style.display = "";
                td.style.position = "";
            }
        });
    });


    // Una volta applicate le modifiche, salva lo stato (qui lo resetti, ma potresti
    // decidere di salvarlo a seconda del tuo flusso)

    // Forza il reflow e poi mostra di nuovo la tabella
    // Usando requestAnimationFrame assicuriamo che il browser applichi gli aggiornamenti in un ciclo di rendering successivo
    requestAnimationFrame(() => {
        tg.style.display = "";
    });
}



function setFirstItem() {
    pagingViewModel.select(0, pagingViewModel.items[0]);
}

$(document).ready(function () {

    document.getElementById("paging-control").innerHTML = pagingControlStr;
    dataGet();

    stickyTable = new StickyTable('tblData', nameUniqueTable)


    $(document).ajaxStop(function () {
        $(this).unbind("ajaxStop");
        paramDeviceID = getParam("id") ? getParam("id") : 0;
        buildVmEval =   "self.Location = ko.observableArray(" + JSON.stringify(locations) + ");" +
                        "self.DeviceModel = ko.observableArray(" + JSON.stringify(deviceModels) + ");" +
                        "self.MultiAttribState = ko.observableArray(" + JSON.stringify(multiAttribStates) + ");" +
            "self.DeviceType = ko.observableArray(" + JSON.stringify(deviceTypes) + ");" +
          //  "self.selectedDeviceTypeID = ko.observable(); " +
          //  "self.selectedDeviceModelID = ko.observable(); " +

                        "self.Tag = ko.observableArray(" + JSON.stringify(tag) + ");" +
                        "self.Site = ko.observableArray(" + JSON.stringify(sites) + ");" +
                        "self.Tenant = ko.observableArray(" + JSON.stringify(tenants) + ");" +
            "self.PmlDevice = ko.observableArray(" + JSON.stringify(pmlDevice) + ");";

        pagingPageSize = pageSize;
        getNextPage();
        setDefaultFocus();
        initFilterPanel(filterConfig, 'filterPanel');

    });
});




function openFilterTable() {

    const df = document.getElementById('filterTable_device');
    df.classList.toggle('show-filter');

}
function initFilterPanel(config, idFilterPanel) {
    stickyTable.initFilterPanel(config, idFilterPanel);
}

function toogleColumn(e) {

    stickyTable.toogleColumn("device-", 'filterPanel', e);
    //SavePresetViewTable();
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

    var obj = mappingDeviceForSearch()
    _api("GetObjObj", "Device", "DeviceFilterGet", obj, getItem);

}



// Load view column
function LoadPresetViewTable() {
    //  console.log(9999)
    usrCfgGet('ConfigDevice.aspx', function (result) {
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

            usrCfgGet('ConfigDevice.aspx', function (result) {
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

    usrCfgSetAllProps('ConfigDevice.aspx', nameFilterDB, jsonString, function (result) {
        console.log(result); // Stampalo per verificare il risultato
        if (result < 0) {
            console.error('Error on save selection.')
        }
    });
}
 
function mappingDeviceForSearch() {

    // Array - Checkbox
    var searchTenant = searchTextBadgeTenant ? tenants
        .filter(element => searchTextBadgeTenant.includes(element.TenantID))
        .map(element => element.TenantID) : null;
    var searchTenantIds = [];
    if (searchTenant) {
        searchTenantIds = searchTenant;
    }

   
 
    // Aggiunta per evitare probelmi con la query nel db che torna 0 elem
    if (searchTextBadgeID == 0)
        searchTextBadgeID = null;

    // ORDER
    // console.log(stickyTable.orderTableX)
    let prop_order = order_prop = null;

    if (stickyTable.orderTableX != null) {
        prop_order = stickyTable.orderTableX.split('-');
        order_prop = filterConfig.filter(x => x.field == prop_order[1]);
    }

    // Select
    var searchType = searchTextBadgeType ? deviceTypes.find(element => String(element.DeviceTypeID) == searchTextBadgeType) : null;
    var searchTypeId = 0;
    if (searchType) {
        searchTypeId = searchType.DeviceTypeID;
    }

    // Select REGION
    var searchRegion = searchTextBadgeRegion ? allBadgeRegions.find(element => String(element.Id) == searchTextBadgeRegion) : null;
    var searchRegionId = 0;
    if (searchRegion) {
        searchRegionId = searchRegion.Id;
    }

    // Select Province
    var searchProvince = searchTextBadgeProvince ? allBadgeProvinces.find(element => String(element.Id) == searchTextBadgeProvince) : null;
    var searchProvinceId = 0;
    if (searchProvince) {
        searchProvinceId = searchProvince.Id;
    }

    // Select Location
    var searchLocation = searchTextBadgeLocationID ? locations.find(element => String(element.LocationID) == searchTextBadgeLocationID) : null;
    var searchLocationId = 0;
    if (searchLocation) {
        searchLocationId = searchLocation.LocationID;
    }

    // Select Site  => da sistemare con type
    var searchSite = searchTextBadgeSiteID ? sites.find(element => String(element.SiteID) == searchTextBadgeSiteID) : null;
    var siteName = '';
    var searchSiteId = 0;
    if (searchSite) {
        siteName = searchSite.SiteName;
        searchSiteId = searchSite.SiteID;
    }

    var item = {
        DeviceID: mapIdObj(searchTextBadgeID),     //ok
        DeviceName: searchTextBadgeName,   
        DeviceSerialNumb: searchTextAcsBadgeSN,
        DeviceDeviceModelID: mapIdObj(searchTypeId), 
        DeviceTenantIDs: searchTenantIds,
        RegionID: mapIdObj(searchRegionId),
        ProvinceID: mapIdObj(searchProvinceId),
        SiteName: siteName,  // in attesa di id
        DeviceLocationID: mapIdObj(searchLocationId),   
        DeviceOnMaintenance: null,  
        DeviceModelName: null, 

        OrderByField: order_prop ? order_prop[0].order : null,// "DeviceID", //ok
        OrderByDir: prop_order ? prop_order[2] : null, //"desc" //ok
        PageNumber: pagingPageNumber, //ok
        PageSize: pagingPageSize  //ok

    }
    return item;
}
function mapIdObj(obj) {
    return obj != 0 ? obj : null;
}

// funzione per la tabella front-end
function foundSite(idLocation) {
    return  locations.filter(l => l.LocationID == idLocation)[0].SiteName;
   // return sites.filter(s => s.SiteID == location.LocationSiteID)[0].SiteName;
   // return "";
    //sites.filter(x=>x.)
}
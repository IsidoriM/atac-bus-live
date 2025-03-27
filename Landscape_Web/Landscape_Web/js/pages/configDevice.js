var paramDeviceID = 0;
var items;
var pageSize = 14;
var imgOk = false;
var searchText = null;
var searchTypeText = null;
var locations, deviceModels, parentDevices, attribs, multiAttribStates, statusAttrib, tag, pmlDevice, sites, tenants, siteTenants;
var buildVmEval;
var attribObjects = [];
var currentDeviceID = 0;
var isDelete = false;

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
        var selDevice = pagingViewModel.pagingViewModel.selected();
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


        $("#numRecTotale").text(result.length + "/" + result[0].TotalCount);
    }

    items = result;

    if (typeof result[0] == "undefined")
        updatePagingCustom(0, 0, items, onSelectionChanged, buildVmEval);
    else {
        if (pagingPageNumber > result[0].TotalPages)
            pagingPageNumber--;

        updatePagingCustom(result[0].TotalCount, result[0].TotalPages, items, onSelectionChanged, buildVmEval);
    }

    if (paramDeviceID)
        setFirstItem();
}

function getNextPage() {
    pagingPageNumber++;
    _api("GetList", "Device", "DeviceGet", paramDeviceID + "/0/0/0/0/0/0/" + searchText + "/" + searchTypeText + "/NULL/" + pagingPageNumber + "/" + pagingPageSize, getItem);
}

function getPrevPage() {
    pagingPageNumber--;
    _api("GetList", "Device", "DeviceGet", paramDeviceID + "/0/0/0/0/0/0/" + searchText + "/" + searchTypeText + "/NULL/" + pagingPageNumber + "/" + pagingPageSize, getItem);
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
}

function updatePagingCustom(totalCount, totalPages, data, selectionChanged, buildVmEval) {
    pagingTotalCount = totalCount;
    pagingTotalPages = totalPages;
    pagingOnselectionChanged = selectionChanged;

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
            if (!self.selectedTenantID())
                return [];

            var result = sites.filter(s =>
                siteTenants.some(st =>
                    st.TenantID === self.selectedTenantID() && st.SiteID === s.SiteID
                )
            );

            return result;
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

        ko.applyBindings({ paging: pagingViewModel }, $("#tblPaging")[0]);
        pagingInitDone = true;
    }
    else {
        pagingData = data;
        pagingViewModel.page(pagingData);

        if (pagingPageNumber == 1)
            pagingPageOffset = 0;

        pagingViewModel.pageIndex(pagingPageNumber - 1);
        pagingViewModel.update.valueHasMutated();
    }
}

function setFirstItem() {
    pagingViewModel.select(0, pagingViewModel.items[0]);
}

$(document).ready(function () {

    document.getElementById("paging-control").innerHTML = pagingControlStr;
    dataGet();

    $(document).ajaxStop(function () {
        $(this).unbind("ajaxStop");
        paramDeviceID = getParam("id") ? getParam("id") : 0;
        buildVmEval =   "self.Location = ko.observableArray(" + JSON.stringify(locations) + ");" +
                        "self.DeviceModel = ko.observableArray(" + JSON.stringify(deviceModels) + ");" +
                        "self.MultiAttribState = ko.observableArray(" + JSON.stringify(multiAttribStates) + ");" +
                        "self.DeviceType = ko.observableArray(" + JSON.stringify(deviceTypes) + ");" +
                        "self.Tag = ko.observableArray(" + JSON.stringify(tag) + ");" +
                        "self.Site = ko.observableArray(" + JSON.stringify(sites) + ");" +
                        "self.Tenant = ko.observableArray(" + JSON.stringify(tenants) + ");" +
                        "self.PmlDevice = ko.observableArray(" + JSON.stringify(pmlDevice) + ");";

        pagingPageSize = pageSize;
        getNextPage();
        setDefaultFocus();
    });
});
var items;
var params = {};
var pageSize = 24;
var loadingDetails = true;
var lastChange = null;
var operationNameFriendly = [];
operationNameFriendly["LOGIN"] = '§§OPERATION/LOGIN';
operationNameFriendly["CREATE"] = '§§OPERATION/CREATE';
operationNameFriendly["UPDATE"] = '§§OPERATION/UPDATE';
operationNameFriendly["DELETE"] = '§§OPERATION/DELETE';
operationNameFriendly["LOGIN"] = '§§OPERATION/LOGIN';
operationNameFriendly["FEEDBACK"] = '§§OPERATION/FEEDBACK';
var entityNameFriendly = [];
entityNameFriendly["USER"] = '§§ENTITY/USER';
entityNameFriendly["TENANT"] = '§§ENTITY/TENANT';
entityNameFriendly["DEVICE"] = '§§ENTITY/DEVICE';
entityNameFriendly["SITE"] = '§§ENTITY/SITE';
entityNameFriendly["PLAN"] = '§§ENTITY/PLAN';
entityNameFriendly["LOCATION"] = '§§ENTITY/LOCATION';
entityNameFriendly["ACS_HOLIDAY"] = '§§ENTITY/ACS_HOLIDAY';
entityNameFriendly["ACS_TIME"] = '§§ENTITY/ACS_TIME';
entityNameFriendly["ACS_ZONE"] = '§§ENTITY/ACS_ZONE';
entityNameFriendly["ACS_CATEGORY"] = '§§ENTITY/ACS_CATEGORY';
entityNameFriendly["ACS_BADGE"] = '§§ENTITY/ACS_BADGE';
entityNameFriendly["ACS_USER"] = '§§ENTITY/ACS_USER';
entityNameFriendly["IMPORT_ACS_BADGE"] = '§§ENTITY/IMPORT_ACS_BADGE';
entityNameFriendly["IMPORT_ACS_USER"] = '§§ENTITY/IMPORT_ACS_USER';
entityNameFriendly["STATUS_HISTORY"] = '§§ENTITY/STATUS_HISTORY';
var tenants = null;

var attribObj = function () {
    this.attrib = null;
    this.tagID = "";
};

document.getElementById("paging-control").innerHTML = pagingControlStr;

$(document).on('change', "#txtDtStart", function (e) {
    if (dateFormat($("#txtDtStart")[0].value, dateFormatString)) { getLogOperator(); return; }
    bootbox.alert("§§MSG/WRONG_START_DATE",
        function (result) {
            setTimeout(function () { $("#txtDtStart")[0].focus() }, 100);
        });
});

$(document).on('change', "#txtDtEnd", function (e) {
    if (dateFormat($("#txtDtEnd")[0].value, dateFormatString)) { getLogOperator(); return; }
    bootbox.alert("§§MSG/WRONG_END_DATE",
        function (result) {
            setTimeout(function () { $("#txtDtEnd")[0].focus() }, 100);
        });
});


function dtStartChanged(ev) {
    $(this).datepicker("hide");
    if (typeof ev.date == "undefined") return;
    $(this)[0].value = ">>";
    $("#txtDtStart")[0].value = ev.date.formatDate(dateFormatString);
    getLogOperator();
}

function dtEndChanged(ev) {
    $(this).datepicker("hide");
    if (typeof ev.date == "undefined") return;
    $(this)[0].value = ">>";
    $("#txtDtEnd")[0].value = ev.date.formatDate(dateFormatString);
    getLogOperator();
}

//function selectedID() {
//    var item = pagingViewModel.selected();
//    if (item == null) return null;
//    return typeof item.DeviceID == "function" ? item.DeviceID() : item.DeviceID;
//}

//function onSelectionChanged() {
//    if (selectedID() != null)
//        currentDeviceID = pagingViewModel.pagingViewModel.selected().DeviceID;
//}

function getItem(result) {

    items = result;

    if (typeof result[0] == "undefined")
        updatePagingCustom(0, 0, items/*, onSelectionChanged*/);
    else {
        if (pagingPageNumber > result[0].TotalPages)
            pagingPageNumber--;

        updatePagingCustom(result[0].TotalCount, result[0].TotalPages, items/*, onSelectionChanged*/);
    }

    $('#spnItemsCount')[0].innerHTML = "<strong>" + (items.length ? items[0].TotalCount : 0) + "</strong> eventi trovati";

    if (loadingDetails)
        getData();

    pagingViewModel.isLoading(false);
}

function pdfExport() {

    if ($.cookie("defaultLocationID")) {
        bootbox.alert("La funzionalità è attivabile solo da pc desktop");
        return;
    }

    var names = {};
    if ($("#txtDtStart").length) names.DateFrom = $("#txtDtStart")[0].value;
    if ($("#txtDtEnd").length) names.DateTo = $("#txtDtEnd")[0].value;
    if ($("#ddlOperationID").length) names.OperationID = $("#ddlOperationID option:selected").text();
    if ($("#ddlUserID").length) names.UserID = $("#ddlUserID option:selected").text();
    if ($("#ddlRoleID").length) names.RoleID = $("#ddlRoleID option:selected").text();
    if ($("#ddlEntiyID").length) names.EntityID = $("#ddlEntiyID option:selected").text();

    window.open('LogOperator.aspx?par=' + JSON.stringify(params) + "&nms=" + JSON.stringify(names) + "&format=pdf", '_blank');
}

function csvExport() {

    if ($.cookie("defaultLocationID")) {
        bootbox.alert("La funzionalità è attivabile solo da pc desktop");
        return;
    }

    var names = {};
    if ($("#ddlSiteID").length) names.SiteName = $("#ddlSiteID option:selected").text();
    if ($("#ddlLocationID").length) names.LocationName = $("#ddlLocationID option:selected").text();
    if ($("#txtDeviceName").length) names.DeviceName = $("#txtDeviceName")[0].value;
    if ($("#ddlUserID").length) names.UserName = $("#ddlUserID option:selected").text();
    window.open('LogOperator.aspx?par=' + JSON.stringify(params) + "&nms=" + JSON.stringify(names) + "&format=csv", '_blank');
}

function xlsExport() {

    if ($.cookie("defaultLocationID")) {
        bootbox.alert("La funzionalità è attivabile solo da pc desktop");
        return;
    }

    var names = {};
    if ($("#ddlSiteID").length) names.SiteName = $("#ddlSiteID option:selected").text();
    if ($("#ddlLocationID").length) names.LocationName = $("#ddlLocationID option:selected").text();
    if ($("#txtDeviceName").length) names.DeviceName = $("#txtDeviceName")[0].value;
    if ($("#ddlUserID").length) names.UserName = $("#ddlUserID option:selected").text();
    window.open('LogOperator.aspx?par=' + JSON.stringify(params) + "&nms=" + JSON.stringify(names) + "&format=xls", '_blank');
}

function getLogOperator() {
    if (pagingViewModel) pagingViewModel.isLoading(true);
    params = { PageNumber: pagingPageNumber, PageSize: pageSize };

    if (pagingViewModel) {

        params.OperationID = pagingViewModel.selectedOperationID() ? pagingViewModel.selectedOperationID() : null;
        params.UserID = pagingViewModel.selectedUserID() ? pagingViewModel.selectedUserID() : 0;
        params.RoleID = pagingViewModel.selectedRoleID() ? pagingViewModel.selectedRoleID() : 0;
        params.EntityID = pagingViewModel.selectedEntityID() ? pagingViewModel.selectedEntityID() : null;
        params.Tenants = pagingViewModel.selectedTenants();
    }
    else {

        params.OperationID = null;
        params.UserID = 0;
        params.RoleID = 0;
        params.EntityID = null;
        params.Tenants = [_vars.TenantID];
    }

    if ($("#txtDtStart")[0].value) params.DateFrom = dateFormat($("#txtDtStart")[0].value, dateFormatString);
    if ($("#txtDtEnd")[0].value) params.DateTo = dateFormat($("#txtDtEnd")[0].value, dateFormatString);

    //params.DateFrom = "NULL";
    //params.DateTo = "NULL";

    _api("GetListObj",
        "LogOperator",
        "LogOperatorGet",
        params,
        getItem);
}

function getNextPage() {
    pagingPageNumber++;
    getLogOperator();
}

function getPrevPage() {
    pagingPageNumber--;
    getLogOperator();
}

function formChanged() {
    pagingPageNumber = 0;
    getNextPage();
    lastChange = new Date();
}

$(document).on('change', "#divLogOperatorForm", function (e) {
    if (!loadingDetails && (!lastChange || (new Date()) - lastChange > 600)) {

        if (e.target.id == "txtDtStart" || e.target.id == "txtDtEnd" ||
            e.target.id == "btnDtStart" || e.target.id == "btnDtEnd" ||
            e.target.id == "txtDeviceID")
            return;

        formChanged();
    }
});

//$(document).on('input', "#txtSerialNumb", function () {
//    if (serialNumbTimer) clearTimeout(serialNumbTimer);
//    serialNumbTimer = setTimeout(function () {
//        formChanged();
//    }, 700)
//});

//$(document).on('input', "#txtDeviceName", function () {
//    if (deviceNameTimer) clearTimeout(deviceNameTimer);
//    deviceNameTimer = setTimeout(function () {
//        formChanged();
//    }, 700)
//});

//function getOperation(result) { ko.mapping.fromJS(result, {}, pagingViewModel.operations); }
//function getEntity(result) { ko.mapping.fromJS(result, {}, pagingViewModel.entities); }
function getUser(result) { ko.mapping.fromJS(result, {}, pagingViewModel.users); }
function getRole(result) { ko.mapping.fromJS(result, {}, pagingViewModel.roles); }

function getAttrib(result) {
    ko.mapping.fromJS(result.filter(function (x) {
        return x.AttribMultiAttribID > 0
    }), {}, pagingViewModel.attribs);
}

function getData() {
    $(this).unbind("ajaxStop");
    //_api("GetList", "LogOperator", "LogOperatorOperationGet", "0/0/0/NULL", getOperation);
    //_api("GetList", "LogOperator", "LogOperatorEntityGet", "", getEntity);
    _api("getList", "User", "UserGet", "0/0/0/0/0/NULL/NULL/NULL", getUser);
    _api("getList", "Role", "RoleGet", "0", getRole);


    $(document).ajaxStop(function () {
        $(this).unbind("ajaxStop");
        loadingDetails = false;
        $("#divLogOperatorForm")[0].style.visibility = "visible";
        //setTimeout(function () { $('#txtDeviceID').val(selCaptionAll) }, 500);
    });
}

function updatePagingCustom(totalCount, totalPages, data/*, selectionChanged*/) {
    pagingTotalCount = totalCount;
    pagingTotalPages = totalPages;
    //pagingOnselectionChanged = selectionChanged;


    $.each(data, function (key, value) {
        value.LogOperatorOperation = operationNameFriendly[value.LogOperatorOperation];
        value.LogOperatorEntity = entityNameFriendly[value.LogOperatorEntity];
        var t = value.LogOperatorEntityName.split("§");
        var tt = t.map(function (item) {
            return item;
            //return "[" + item + "]";
        });
        value.LogOperatorEntityName = tt.join("/");
    });

    if (!pagingInitDone) {
        pagingData = data;
        pagingViewModel = buildPagingViewModel(data);
        pagingViewModel.isLoading = ko.observable(false);
        pagingViewModel.operations = ko.observableArray([
            { OperationID: "LOGIN", OperationName: operationNameFriendly["LOGIN"] },
            { OperationID: "CREATE", OperationName: operationNameFriendly["CREATE"] },
            //{ OperationID: "READ", OperationName: '§§OPERATION/READ' },
            { OperationID: "UPDATE", OperationName: operationNameFriendly["UPDATE"] },
            { OperationID: "DELETE", OperationName: operationNameFriendly["DELETE"] }]);
        pagingViewModel.entities = ko.observableArray([
            { EntityID: "USER", EntityName: entityNameFriendly["USER"] },
            //{ EntityID: "ATTRIBUTE", EntityName: '§§ENTITY/ATTRIBUTE' },
            { EntityID: "TENANT", EntityName: entityNameFriendly["TENANT"] },
            { EntityID: "DEVICE", EntityName: entityNameFriendly["DEVICE"] },
            { EntityID: "SITE", EntityName: entityNameFriendly["SITE"] },
            { EntityID: "PLAN", EntityName: entityNameFriendly["PLAN"] },
            { EntityID: "ACS_HOLIDAY", EntityName: entityNameFriendly["ACS_HOLIDAY"] },
            { EntityID: "ACS_TIME", EntityName: entityNameFriendly["ACS_TIME"] },
            { EntityID: "ACS_ZONE", EntityName: entityNameFriendly["ACS_ZONE"] },
            { EntityID: "ACS_CATEGORY", EntityName: entityNameFriendly["ACS_CATEGORY"] },
            { EntityID: "ACS_BADGE", EntityName: entityNameFriendly["ACS_BADGE"] },
            { EntityID: "ACS_USER", EntityName: entityNameFriendly["ACS_USER"] }]);

        pagingViewModel.users = ko.observableArray([]);
        pagingViewModel.roles = ko.observableArray([]);

        pagingViewModel.selectedOperationID = ko.observable();
        pagingViewModel.selectedEntityID = ko.observable();
        pagingViewModel.selectedUserID = ko.observable();
        pagingViewModel.selectedRoleID = ko.observable();
        pagingViewModel.menu = contextMenu();

        pagingViewModel.tenants = ko.observableArray([]);
        pagingViewModel.selectedTenants = ko.observableArray([_vars.TenantID]);

        tenants = _vars.Tenants;
        ko.mapping.fromJS(tenants, {}, pagingViewModel.tenants);



        //self.selectedOperationID = ko.computed(function () {
        //    var x = self.selectedOperationID();
        //    if (!loadingDetails) {
        //        pagingPageNumber = 0;
        //        getNextPage();
        //    }
        //}, this);

        //pagingViewModel.filteredAttribs = ko.computed(function () {
        //    var attribs = pagingViewModel.attribs();

        //    if (!self.selectedDeviceID())
        //        return arrayObjDistinct(attribs, function (x) { return x.AttribID(); });

        //    var modelID = self.devices().filter(function (x) { return x.DeviceID() == self.selectedDeviceID(); })[0].DeviceDeviceModelID();
        //    var attribs = self.attribs().filter(function (x) { return x.DeviceModelID() == modelID; })
        //    return arrayObjDistinct(attribs, function (x) { return x.AttribID(); });

        //}, this);

        //pagingViewModel.filteredDevices = ko.computed(function () {

        //    var devs = pagingViewModel.devices();

        //    if (!self.selectedSiteID() &&
        //        !self.selectedLocationID()) {
        //        devs.unshift({ DeviceID: 0, DeviceName: selCaptionAll });
        //        return devs;
        //    }

        //    if (pagingViewModel.selectedSiteID())
        //        devs = devs.filter(function (x) { return x.DeviceSiteID() == self.selectedSiteID(); })

        //    if (pagingViewModel.selectedLocationID())
        //        devs = devs.filter(function (x) { return x.DeviceLocationID() == self.selectedLocationID(); })

        //    devs.unshift({ DeviceID: 0, DeviceName: selCaptionAll });
        //    return devs;

        //}, this);

        //pagingViewModel.filteredLocations = ko.computed(function () {
        //    if (!self.selectedSiteID())
        //        return self.locations();

        //    return ko.utils.arrayFilter(self.locations(), function (x) {
        //        return (x.LocationSiteID() === self.selectedSiteID());
        //    });
        //}, this);

        //self.deviceImage = function (iconID) {
        //    if (iconID > 0)
        //        return "url(data:image;base64," + _icons[iconID].IconImg + ")";
        //    else
        //        return "";
        //};

        var _menu = function (index) {

            var menuList = [];

            menuList.push({
                text: '§§MENU/SHOW_ANAG',
                action: function () {
                    window.open("ConfigUser.aspx?id=" + items[index].LogOperatorUserID,
                        "_blank");
                }
            });

            menuList.push({
                text: '§§MENU/CANCEL',
                action: function () { }
            });

            if (menuList.length > 0)
                return menuList;
        };

        ko.applyBindings({ alarm: pagingViewModel }, $("#tblMenu")[0]);
        ko.applyBindings({ alarm: pagingViewModel, menu: _menu }, $("#divUser")[0]);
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

function contextMenu() {

    return function (index) {

        var menuList = [];

        menuList.push({
            text: '§§MENU/SHOW_PLAN',
            action: function () {
                window.open("ViewLocation.aspx?" +
                    "id=" + items[index].DeviceLocationID + "&" +
                    "devID=" + items[index].DeviceID,
                    "_blank");
            }
        });

        menuList.push({
            text: '§§MENU/CONFIG',
            action: function () {
                window.open('ConfigDevice.aspx?id=' + items[index].DeviceID, 'name');
            }
        });

        menuList.push({
            text: '§§MENU/CANCEL',
            action: function () { }
        });

        if (menuList.length > 0)
            return menuList;
    };
}

function onAlarmTableEnter(deviceID, locationID, siteID, deviceClassID) {
    if (deviceClassID != 3) {
        if (siteID != _currentSiteID()) {
            _setCurrentSiteID(siteID);
            ticketDataGet();
        }

        window.location = "ViewLocation.aspx?" + "id=" + locationID + "&" + "devID=" + deviceID;
    }
}

$(document).ready(function () {

    $("#txtDtStart")[0].value = getCurrentDate(-1);
    $("#txtDtEnd")[0].value = getCurrentDate();

    $("#btnDtStart").datepicker({
        format: dateFormatString,
        language: datePickerLanguage,
        autoclose: true,
        todayHighlight: true,
        toggleActive: false
    }).on('hide', dtStartChanged);

    $('#btnDtStart').click(function () {
        $('#btnDtStart').datepicker('show');
    });

    $("#btnDtEnd").datepicker({
        format: dateFormatString,
        language: datePickerLanguage,
        autoclose: true,
        todayHighlight: true,
        toggleActive: false
    }).on('hide', dtEndChanged);

    $('#btnDtEnd').click(function () {
        $('#btnDtEnd').datepicker('show');
    });

    $('#divLocationAlarms').append($('<div style="height:100%"/>').load('controls/alarmTable.html?' + $.cookie("Version"), function () {
        alarmTableInit(onAlarmTableEnter);
    }));

    pagingPageSize = pageSize;
    getNextPage();
});
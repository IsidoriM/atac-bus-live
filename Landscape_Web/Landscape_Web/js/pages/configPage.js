var items;
var lastCreatedID = 0;
var pageSize = 14;
var searchText = null;
var loadingDetails = false;
var scAlertStepDescr = null;
var alertStepDescr;
var deviceTypes, deviceModels, devices, locations;
var pagingViewModel;
var updMode = null;

document.getElementById("paging-control").innerHTML = pagingControlStr;

function itemUpd(result) {
    ret = result;
    selectedStepIndex = null;

    if (ret > 0) {
        $.alert(msgDataUpdated, { type: 'success' });

        if (updMode == "del")
            setNewItemMode();
        else {
            lastCreatedID = ret;
            $("#btnConfirm")[0].value = "Salva";
            $("#btnNew")[0].className = "formButton";
            $("#btnEdit")[0].className = "formButton";
        }
    }
    else if (ret == -2)
        bootbox.alert("§§MSG/PRESENT");
    else
        $.alert(msgDataUpdateError);

    pagingPageNumber--;
    getNextPage();
}

function selectedID() {
    if (lastCreatedID > 0) return lastCreatedID;
    var item = pagingViewModel.selected();
    if (item == null) return null;
    return typeof item.AlertID == "function" ? item.PageID() : item.PageID;
}

function setDefaultFocus() {
    setTimeout(function () { $("#txtPageName")[0].focus() }, 100);
}

function setNewItemMode() {
    lastCreatedID = 0;
    pagingViewModel.select(-1, null);
    $("#btnNew")[0].className = "formButtonDisabled";
    $("#btnConfirm")[0].value = "Crea";
    $("#btnDelete")[0].className = "formButtonDisabled";
    $("#btnEdit")[0].className = "formButtonDisabled";
    $("#txtPageName")[0].value = "";
    $("#txtPageDescr")[0].value = "";
    $("#ddlPageLocationID > option").attr("selected", false);
    $('#ddlPageLocationID').scrollTop(0);
    pagingViewModel.PageObjectType(undefined);
    pagingViewModel.selectedPageDeviceTypeID(undefined);
    pagingViewModel.selectedPageDeviceModelID(undefined);
    pagingViewModel.selectedPageDeviceID(undefined);
    
    setDefaultFocus();
}

function onSelectionChanged() {
    if (selectedID() != null) {
        lastCreatedID = 0;
        $("#btnNew")[0].className = "formButton";
        $("#btnConfirm")[0].value = "Salva";
        $("#btnDelete")[0].className = "formButton";
        $("#btnEdit")[0].className = "formButton";

        if (pagingViewModel.selected().PageDeviceTypeID)
            pagingViewModel.PageObjectType(1);
        else if (pagingViewModel.selected().PageDeviceModelID)
            pagingViewModel.PageObjectType(2);
        else if (pagingViewModel.selected().PageDeviceID)
            pagingViewModel.PageObjectType(3);
        else 
            pagingViewModel.PageObjectType(4);
        pagingViewModel.selectedPageDeviceTypeID(pagingViewModel.selected().PageDeviceTypeID);
        pagingViewModel.selectedPageDeviceModelID(pagingViewModel.selected().PageDeviceModelID);
        pagingViewModel.selectedPageDeviceID(pagingViewModel.selected().PageDeviceID);
        pageLocationGet();
    }
}

function getPageLocation(result) {
    pagingViewModel.selLocations(result);
}

function pageLocationGet() {
    _api("getList", "Page", "PageLocationGet", selectedID(), getPageLocation);
}

function btnOnNew() {
    setNewItemMode();
}

function btnOnEdit() {
    if (selectedID() != null)
        window.open('EditPage.aspx?id=' + selectedID(), '_blank');
}


function getSelLocations() {
    var str = "";
    $('#ddlPageLocationID > option:selected').each(function () {
        str += $(this)[0].value + ","
    });
    return str;
}

function updateItem() {
    updMode = "upd";
    _api("GetIntObj", "Page", "PageUpd", {
        PageID: selectedID(),
        PageName: $("#txtPageName")[0].value,
        PageDescr: $("#txtPageDescr")[0].value,
        PageDeviceID: $("#ddlPageDeviceID")[0] != undefined ? $("#ddlPageDeviceID")[0].value : 0,
        PageLocationID: getSelLocations(),
        PageDeviceTypeID: $("#ddlPageDeviceTypeID")[0] != undefined ? $("#ddlPageDeviceTypeID")[0].value : 0,
        PageDeviceModelID: $("#ddlPageDeviceModelID")[0] != undefined ? $("#ddlPageDeviceModelID")[0].value : 0
    }, itemUpd);
}

function btnOnConfirm() {
    var msg = "", item;

    if ($("#txtPageName")[0].value == "") {
        msg = "§§MSG/SELECT_NAME";
        item = $("#txtPageName")[0];
    }
    else if ($("#ddlPageObject")[0].selectedIndex == 0) {
        msg = "§§MSG/SELECT_OBJ"
        item = $("#ddlPageObject")[0];
    }
    else if ($("#ddlPageDeviceTypeID")[0] != undefined && $("#ddlPageDeviceTypeID")[0].selectedIndex == 0) {
        msg = "§§MSG/SELECT_DEV_TYPE"
        item = $("#ddlPageDeviceTypeID")[0];
    }
    else if ($("#ddlPageDeviceModelID")[0] != undefined && $("#ddlPageDeviceModelID")[0].selectedIndex == 0) {
        msg = "§§MSG/SELECT_DEV_MODEL"
        item = $("#ddlPageDeviceModelID")[0];
    }
    else if ($("#ddlPageDeviceID")[0] != undefined && $("#ddlPageDeviceID")[0].selectedIndex == 0) {
        msg = "§§MSG/SELECT_DEV"
        item = $("#ddlPageDeviceID")[0];
    }

    if (msg != "")
        bootbox.alert(msg, function (result) { setTimeout(function () { item.focus() }, 100); });
    else
        updateItem();
}

function btnOnDelete() {
    updMode = "del";
    bootbox.confirm(msgItemDeleteConfirm, function (result) {
        if (result)
            _api("GetInt", "Page", "PageDel", selectedID(), itemUpd);
    });
}

function onSearch() {
    bootbox.prompt(msgItemFind,
                    function (result) {
                        pagingPageNumber = searchText != result ? 1 : pagingPageNumber;
                        searchText = result;
                        pagingPageNumber = 0;
                        getNextPage();
                    });
}

function getItem(result) {

    if (result.length == 0) {
        if (searchText != null)
            $.alert(msgItemNotFound, { type: 'info' });
        else {
            $("#tblData")[0].style.visibility = "hidden";
            $("#tdPaging")[0].style.visibility = "hidden";
            $("#divEmpty")[0].style.visibility = "visible";
        }
    }
    else {
        $("#tblData")[0].style.visibility = "visible";
        $("#tdPaging")[0].style.visibility = "visible";
        $("#divEmpty")[0].style.visibility = "collapse";
    }

    items = result;

    if (typeof result[0] == "undefined")
        updatePagingCustom(0, 0, items, onSelectionChanged);
    else {
        if (pagingPageNumber > result[0].TotalPages)
            pagingPageNumber--;

        updatePagingCustom(result[0].TotalCount, result[0].TotalPages, items, onSelectionChanged);
    }
}

function getNextPage() {
    pagingPageNumber++;
    _api("GetList", "Page", "PageGet", "0/0/0/" + pagingPageNumber + "/" + pagingPageSize, getItem);
}

function getPrevPage() {
    pagingPageNumber--;
    _api("GetList", "Page", "PageGet", "0/0/0/" + pagingPageNumber + "/" + pagingPageSize, getItem);
}

function getDeviceType(result) {
    deviceTypes = result;
}

function getDeviceModel(result) {
    deviceModels = result;
}

function getDevice(result) {
    devices = result;
}

function getLocation(result) {
    locations = result;
}

function dataGet() {
    _api("GetList", "DeviceType", "DeviceTypeGet", "0/0/0/NULL", getDeviceType);
    _api("GetList", "DeviceModel", "DeviceModelGet", "0/0/0/NULL", getDeviceModel);
    _api("GetList", "Device", "DeviceGet", "0/0/0/0/0/0/0/NULL/NULL/NULL/0/0", getDevice);
    _api("getList", "Location", "LocationGet", "0/0/0/0/0/0/NULL", getLocation);
}

function updatePagingCustom(totalCount, totalPages, data, selectionChanged) {
    pagingTotalCount = totalCount;
    pagingTotalPages = totalPages;
    pagingOnselectionChanged = selectionChanged;

    if (!pagingInitDone) {
        pagingData = data;
        pagingViewModel = buildPagingViewModel(data);
        pagingViewModel.DeviceType = ko.observableArray(deviceTypes);
        pagingViewModel.DeviceModel = ko.observableArray(deviceModels);
        pagingViewModel.Device = ko.observableArray(devices);
        pagingViewModel.Location = ko.observableArray(locations);
        pagingViewModel.PageObjects = ko.observableArray([
                                            { PageObjectID: 1, PageObjectName: '§§OBJECT/DEV_TYPE' },
                                            { PageObjectID: 2, PageObjectName: '§§OBJECT/MODEL_TYPE' },
                                            { PageObjectID: 3, PageObjectName: '§§OBJECT/DEVICE' },
                                            { PageObjectID: 4, PageObjectName: '§§OBJECT/LOCATIONS' }]);

        pagingViewModel.PageObjectType = ko.observable();
        pagingViewModel.selectedPageDeviceTypeID = ko.observable();
        pagingViewModel.selectedPageDeviceModelID = ko.observable();
        pagingViewModel.selectedPageDeviceID = ko.observable();
        pagingViewModel.selLocations = ko.observableArray([]);

        var viewModel = {
            paging: pagingViewModel
        };

        ko.applyBindings(viewModel, $("#tblPaging")[0]);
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

$(document).ready(function () {

    //if (_currentSiteID() == -1)
    //    document.location = "Default.aspx";

    dataGet();

    $(document).ajaxStop(function () {
        $(this).unbind("ajaxStop");
        pagingPageSize = pageSize;
        getNextPage();
        setDefaultFocus();
    });
});
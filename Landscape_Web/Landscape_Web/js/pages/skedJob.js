var items;
var icons;
var devices;
var actions;
var commandTypes;
var pageSize = 15;
var imgOk = false;
var searchText = null;

//RDD search
var searchFilterDeafult = {
    "searchText": null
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
        // $.alert(msgDataUpdated, { type: 'success' });
    }
    else
        $.alert(msgDataUpdateError);

    pagingPageNumber--;
    getNextPage();
}

function actionUpd(result) {
    ret = result;

    if (ret > 0) {
        // $.alert(msgDataUpdated, { type: 'success' });
    }
    else if (ret == -2) {
        bootbox.alert("§§MSG/ALREDY_PRESENT");
    }
    else {
        $.alert(msgDataUpdateError);
    }

    onSelectionChanged();
}

function selectedID() {
    var item = pagingViewModel.selected();
    if (item == null) return null;
    return typeof item.SiteID == "function" ? item.SkedJobID() : item.SkedJobID;
}

function setNewItemMode() {
    pagingViewModel.select(-1, null);

    $("#txtSiteName")[0].value = "";
    $("#txtSiteDescr")[0].value = "";
    $("#btnNew")[0].style.visibility = "hidden";
    $("#btnConfirm")[0].value = "Crea";
    $("#btnDelete")[0].className = "formButtonDisabled";
    $("#btnSetPosition")[0].className = "formButtonDisabled";

    setDefaultFocus();
}

function getActions(result) {
    actions = result == -1 ? [] : result;
    pagingViewModel.jobActions(actions);
}

function onSelectionChanged() {
    _api("GetList", "SkedAction", "SkedActionGet", "0/" + selectedID() + "/0/0", getActions);
}

function btnOnNew() {
    setNewItemMode();
}

function emptyJob() {
    var self = this;
    self.SkedID = null;
    self.SkedDate = null;
    self.SkedJobID = null;
    self.SkedJobName = null;
    self.SkedJobDescr = null;
    return self;
}

function emptyAction() {
    var self = this;
    self.SkedActionID = null;
    self.SkedActionJobID = selectedID();
    self.SkedActionDeviceID = null;
    self.DeviceName = 'test';
    self.SkedActionCommandTypeID = null;
    self.CommandTypeName = null;
    self.SkedActionCommandParams = null;
    return self;
}

function addJob() {
    items.push(new emptyJob());
    pagingViewModel.page(items);
    pagingViewModel.selected(pagingViewModel.page()[pagingViewModel.page().length - 1]);
    setTimeout(function () { $("#txtSkedJobName")[0].focus() }, 200);
}

function addAction() {
    
    var actions = pagingViewModel.jobActions();
    actions.push(new emptyAction());
    pagingViewModel.jobActions(actions);
    pagingViewModel.selectedAction(pagingViewModel.jobActions()[actions.length - 1]);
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

function getItem(result) {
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
    _api("GetList", "SkedJob", "SkedJobGet", "0/" + _currentSiteID() + "/" + searchText + "/" + pagingPageNumber + "/" + pagingPageSize, getItem);
}

function getPrevPage() {
    pagingPageNumber--;
    _api("GetList", "SkedJob", "SkedJobGet", "0/" + _currentSiteID() + "/" + searchText + "/" + pagingPageNumber + "/" + pagingPageSize, getItem);
}

function getDevice(result) {
    devices = result;
}

function getCommandType(result) {
    commandTypes = result;
}

function dataGet() {
    _api("GetList", "CommandType", "CommandTypeGet", "0/0/0/NULL", getCommandType);
    _api("GetList", "Device", "DeviceGet", "0/0/" + _currentSiteID() + "/0/0/0/0/NULL/NULL/NULL/0/0", getDevice);
}

function updatePagingCustom(totalCount, totalPages, data, selectionChanged) {
    pagingTotalCount = totalCount;
    pagingTotalPages = totalPages;
    pagingOnselectionChanged = selectionChanged;

    if (!pagingInitDone) {
        pagingData = data;
        pagingViewModel = buildPagingViewModel(data);
        pagingViewModel.jobActions = ko.observableArray();
        pagingViewModel.devices = ko.observableArray(devices);
        pagingViewModel.commandTypes = ko.observableArray(commandTypes);
        pagingViewModel.selectedAction = ko.observable();
        pagingViewModel.selectedActionIndex = ko.observable();
        pagingViewModel.SelectedSkedActionDeviceID = ko.observable();

        pagingViewModel.selectAction = function (index, item) {
            pagingViewModel.selectedAction(item);
            pagingViewModel.selectedActionIndex(index);
            pagingViewModel.SelectedSkedActionDeviceID(item.SkedActionDeviceID);
            return true;
        };

        pagingViewModel.onDelActionClick = function (data, event) {
            if (self.selectedAction().SkedActionID)
                bootbox.confirm(msgItemDeleteConfirm, function (result) {
                    _api("GetInt", "SkedAction", "SkedActionDel", pagingViewModel.selectedAction().SkedActionID, actionUpd);
                });
            else
                self.jobActions.remove(data);
        }

        pagingViewModel.onConfirmActionClick = function (data, event) {
            var msg = "";
            var item;
            var action = pagingViewModel.selectedAction();
            if (!action.SkedActionCommandTypeID) {
                msg = "§§MSG/SELECT_COMMAND";
                item = $("#ddlSkedActionCommandTypeID")[0];
            }
            else if (!pagingViewModel.SelectedSkedActionDeviceID()) {
                msg = "§§MSG/SELECT_DEVICE";
                item = $("#ddlSkedActionDeviceID")[0];
            }

            if (msg != "") {
                bootbox.alert(msg, function (result) { setTimeout(function () { item.focus() }, 100); });
                return;
            }

            _api("GetIntObj", "SkedAction", "SkedActionUpd", {
                SkedActionID: action.SkedActionID,
                SkedActionJobID: action.SkedActionJobID,
                SkedActionCommandTypeID: action.SkedActionCommandTypeID,
                SkedActionDeviceID: pagingViewModel.SelectedSkedActionDeviceID()
            }, actionUpd);
        }

        pagingViewModel.onDelJobClick = function (data, event) {
            if (selectedID())
                bootbox.confirm(msgItemDeleteConfirm, function (result) {
                    _api("GetInt", "SkedJob", "SkedJobDel", selectedID(), itemUpd);
                });
            else
                self.page.remove(data);
        }

        pagingViewModel.onConfirmJobClick = function (data, event) {

            var msg = "";

            if ($("#txtSkedJobName")[0].value == "") {
                msg = "§§MSG/INSERT_PROGRAM_NAME"
                item = $("#txtSkedJobName")[0];
            }

            if (msg != "") {
                bootbox.alert(msg, function (result) { setTimeout(function () { item.focus() }, 100); });
                return;
            }

            _api("GetIntObj", "SkedJob", "SkedJobUpd", {
                SkedJobID: pagingViewModel.selected().SkedJobID,
                SkedJobSiteID: _currentSiteID(),
                SkedJobName: pagingViewModel.selected().SkedJobName,
                SkedJobDescr: pagingViewModel.selected().SkedJobDescr
            }, itemUpd);
        }

        pagingViewModel.onOpenActions = function (data, event) {
            showActions();
        }

        ko.applyBindings({ paging: pagingViewModel }, $("#tblPaging")[0]);
        ko.applyBindings({ paging: pagingViewModel }, $("#tblActions")[0]);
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
    $(document).ready(function () {

        if (_currentSiteID() == -1)
            document.location = "Default.aspx";

        dataGet();

        $(document).ajaxStop(function () {
            $(this).unbind("ajaxStop");
            pagingPageSize = pageSize;
            getNextPage();
        });
    });
});
var items;
var icons;
var devices;
var levels;
var locations;
var sites;
var multiAttribStates;
var levelsDeviceID = getParam("d") ? getParam("d") : 0;
var pageSize = levelsDeviceID > 0 ? 23 : 15;
var imgOk = false;
var searchText = null;
var searchTextAttrib = null;
var prevSelectedID = null;
var CMD_LEVEL_CHANGED = 2006;
var lastCommandID = null;
var lastCommandDate = null;
var commandTimeoutMs = 5000;
var cfgItemsUpdated;
var buildVmEval;
var levelInfo;

//RDD search
var searchFilterDeafult = {
    "searchText": null,
    "searchTextAttrib": null
};
function searchFilterDeafultReset(elem, param) {
    eval(param + "=" + searchFilterDeafult[param]);
    $(elem).css("display", "none");
    pagingPageNumber = 0;
    getNextPage();
}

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

function setNewItemMode() {
    pagingViewModel.select(-1, null);

    $("#txtSiteName")[0].value = "";
    $("#txtSiteDescr")[0].value = "";
    $("#btnNew")[0].style.visibility = "hidden";
    $("#btnConfirm")[0].value = "Crea";
    $("#btnDelete")[0].className = "formButtonDisabled";
    $("#btnSetPosition")[0].className = "formButtonDisabled";
}

function getActions(result) {
    actions = result == -1 ? [] : result;
    pagingViewModel.jobActions(actions);
}


var ddlClick = false;
$(document).on('mousedown mouseup', "#ddlDevice, #ddlMultiAttrib, #ddlMultiAttribState", function (e) {
    ddlClick = true;
    setTimeout(function () { ddlClick = false; }, 200);
});

function onSelectionChanged() {

    if (ddlClick || prevSelectedID == selectedID())
        return;

    if (pagingViewModel.addMode && selectedID()) {
        self.page.remove(newNotify);
        pagingViewModel.addMode(false);
    }

    prevSelectedID = selectedID();
    pagingViewModel.selDeviceID(undefined);
    pagingViewModel.selMultiAttribID(undefined);
    pagingViewModel.selMultiAttribStateID(undefined);
    pagingViewModel.selDeviceID(pagingViewModel.selected().NotifyLevelSetDeviceID);
    pagingViewModel.selMultiAttribID(pagingViewModel.selected().NotifyLevelSetMultiAttribID);
    pagingViewModel.selMultiAttribStateID(pagingViewModel.selected().NotifyLevelSetMultiAttribStateID);
    pagingViewModel.selNotifyLevelNumber(pagingViewModel.selected().NotifyLevelSetLevelID);
}

function btnOnNew() {
    setNewItemMode();
}

function emptyNotify() {
    var self = this;
    self.NotifyLevelID = null;
    self.NotifyLevelDeviceID = null;
    self.NotifyLevelMultiAttribID = null;
    self.NotifyLevelMultiAttribStateID = null;
    self.NotifyLevelNumber = null;
    self.MultiAttribName = null;
    self.NotifyLevelSetDelay = 0;
    return self;
}

var newNotify = null;

function addNotify() {
    pagingViewModel.addMode(true);
    newNotify = new emptyNotify()
    items.push(newNotify);
    pagingViewModel.page(items);
    pagingViewModel.selected(pagingViewModel.page()[pagingViewModel.page().length - 1]);
    onSelectionChanged();
    setTimeout(function () { $("#ddlDevice")[0].focus() }, 200);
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

function onSearchAttrib() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchTextAttrib,
        callback: function (result) {
            result != null ? $("#searchTextAttrib_Reset").css("display", "inline") : $("#searchTextAttrib_Reset").css("display", "none");
            searchTextAttrib = result;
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

function getPage() {
    var siteID = typeof pagingViewModel == "undefined" ? "0" : pagingViewModel.selSiteID();
    var locID = typeof pagingViewModel == "undefined" ? "0" : pagingViewModel.selLocationID();

    siteID = typeof siteID == "undefined" ? "0" : siteID;
    locID = typeof locID == "undefined" ? "0" : locID;

    _api("GetList", "NotifyLevelSet", "NotifyLevelSetGet", "0/" + levelsDeviceID + "/" + siteID + "/" + locID + "/" + pagingPageNumber + "/" + pagingPageSize + "/" + searchText + "/" + searchTextAttrib, getItem);
}

function getNextPage() {
    pagingPageNumber++;
    getPage();
}

function getPrevPage() {
    pagingPageNumber--;
    getPage();
}

function getDevice(result) {
    devices = result;
}

function getLevelAllow(result) {
    pagingViewModel.attribs(result);
}

function getMultiAttribState(result) {
    multiAttribStates = result;
}

function getSite(result) {
    sites = result;
}
function getLocation(result) {
    locations = result;
}
function getLevel(result) {
    levels = result;

    $.each(levels, function (index, item) {
        // trasformo la stringa dell'elenco delle ubicazioni associate al livello in un array
        if (item.LevelLocations == "")
            item.LocationIds = [];
        else
            item.LocationIds = item.LevelLocations.split(",").map(function (x) { return x.trim() | 0; });
    });
}
function getInfo(result) {
    levelInfo = result;

    $.each(levelInfo, function (index, item) {
        item.Actions = item.Actions.replaceAll("</Group>", "<br/>").replaceAll("<Group>", "<b>").replaceAll("(", "</b>(").replaceAll("</Group", "");
    });

  //  if (levelsDeviceID > 0) {


        var strHtml = "";

        if ($("#imgLevelInfo", parent.document).attr("data-trigger") != undefined)
            return;

        $.each(levelInfo, function (index, l) {
            strHtml += "<strong>" + l.NotifyLevelName + ":</strong>&nbsp;" + l.Actions + "<br/>"
        });

        strHtml = "<div style='font-size:0.55vw'>" + strHtml + "</div>";
        $('#imgLevelInfo', parent.document).popover({ html: true });
        $("#imgLevelInfo", parent.document)[0].setAttribute("data-content", strHtml);
        $("#imgLevelInfo", parent.document)[0].setAttribute("data-trigger", "hover");
        $(".col-md-9").removeClass("col-md-9");
   // }
}

function dataGet() {

    _api("GetList", "Device", "DeviceGet", "0/0/0/0/0/0/0/NULL/NULL/NULL/0/0", getDevice);
    _api("GetList", "MultiAttribState", "MultiAttribStateGet", "0/0/0/0/0/NULL/NULL", getMultiAttribState);
    _api("getList", "NotifyLevel", "NotifyLevelInfoGet", "", getInfo);

    _api("getList", "Location", "LocationGet", "0/0/0/0/0/0/NULL", getLocation);
    _api("GetList", "Site", "SiteInfoGet", "0", getSite);
    _api("GetList", "NotifyLevel", "NotifyLevelGet", "0/0", getLevel);
}

function selectedID() {
    var item = pagingViewModel.selected();
    return item.NotifyLevelSetID ? item.NotifyLevelSetID : 0;
}

function updatePagingCustom(totalCount, totalPages, data, selectionChanged) {
    pagingTotalCount = totalCount;
    pagingTotalPages = totalPages;
    pagingOnselectionChanged = selectionChanged;

    if (!pagingInitDone) {
        pagingData = data;
        pagingViewModel = buildPagingViewModel(data);
        pagingViewModel.allDevices = ko.observableArray(devices);
        pagingViewModel.sites = ko.observableArray(sites);
        pagingViewModel.locations = ko.observableArray(locations);
        pagingViewModel.multiAttribs = ko.observableArray([]);
        pagingViewModel.multiAttribStates = ko.observableArray(multiAttribStates);
        pagingViewModel.attribs = ko.observableArray([]);
        pagingViewModel.levels = ko.observableArray(levels);
        pagingViewModel.selDeviceID = ko.observable();
        pagingViewModel.selSiteID = ko.observable();
        pagingViewModel.selLocationID = ko.observable();
        pagingViewModel.selMultiAttribID = ko.observable();
        pagingViewModel.selMultiAttribStateID = ko.observable();
        pagingViewModel.selNotifyLevelNumber = ko.observable();
        pagingViewModel.notifyLevelInfo = ko.observableArray(levelInfo);
        pagingViewModel.siteID = ko.observable(0);
        pagingViewModel.locationID = ko.observable(0);
        pagingViewModel.addMode = ko.observable(false);
        pagingViewModel.devicePageMode = ko.observable(levelsDeviceID>0);

        pagingViewModel.multiAttribVisible = ko.computed(function () {
            if (self.selDeviceID())
                return true;
            else
                return false;
        }, this);

        pagingViewModel.filteredLocations = ko.computed(function () {
            if (self.selSiteID())
                return self.locations().filter(function (x) { return x.LocationSiteID == pagingViewModel.selSiteID() });
            else
                return self.locations();

        }, this);


        pagingViewModel.filteredDevices = ko.computed(function () {
            var devs = self.allDevices();

            if (self.selSiteID())
                devs = devs.filter(function (x) { return x.DeviceSiteID == self.selSiteID() });

            if (self.selLocationID())
                devs = devs.filter(function (x) { return x.DeviceLocationID == self.selLocationID() });

            getPage();

            return devs;

        }, this);

        pagingViewModel.filteredLevels = ko.computed(function () {

            if (!self.selDeviceID() || !self.selMultiAttribStateID())
                return null;

            var deviceLevels = [];
            var selDevice = self.allDevices().filter(function (x) { return x.DeviceID == pagingViewModel.selDeviceID() })[0];

            $.each(self.levels(), function (index, item) {
                if (item.LocationIds.length == 0 || item.LocationIds.indexOf(selDevice.DeviceLocationID) > -1 )
                    deviceLevels.push(item);
            });

            return deviceLevels;

        }, this);

        pagingViewModel.filteredAttribs = ko.computed(function () {
            if (!self.selDeviceID())
                return null;

            _api("GetList", "NotifyLevelAllow", "NotifyLevelAllowAttribGet", self.selDeviceID(), getLevelAllow, null, true);

            return self.attribs();

        }, this);

        pagingViewModel.filteredMultiAttribStates = ko.computed(function () {
            if (self.selMultiAttribID() > 0)
                return self.multiAttribStates().filter(function (x) { return x.MultiAttribStateMultiAttribID == self.selMultiAttribID(); });
            else
                return undefined;
        }, this);

        pagingViewModel.onDel = function (data, event) {
            if (!selectedID()) {
                self.page.remove(data);
                pagingViewModel.addMode(false);
                return;
            }
            bootbox.confirm(msgItemDeleteConfirm, function (result) {
                if (!result)
                    return;

                lastAction = "DEL";
                delItem();
            });
        }

        pagingViewModel.onDelayMinus = function (data, event) {
            var sel = pagingViewModel.selected();

            if (sel.NotifyLevelSetDelay == 0)
                return;

            sel.NotifyLevelSetDelay -= 5;
            pagingViewModel.selected(null);
            pagingViewModel.selected(sel);
        }

        pagingViewModel.onDelayPlus = function (data, event) {
            var sel = pagingViewModel.selected();

            if (sel.NotifyLevelSetDelay > 1000)
                return;

            sel.NotifyLevelSetDelay += 5;
            pagingViewModel.selected(null);
            pagingViewModel.selected(sel);
        }

        pagingViewModel.onConfirm = function (data, event) {

            var msg = "";
            if (!pagingViewModel.selDeviceID()) {
                msg = "§§MSG/SELECT_DEV";
                item = $("#ddlDevice")[0];
            }
            else if (!pagingViewModel.selMultiAttribID()) {
                msg = "§§MSG/SELECT_ATTR";
                item = $("#ddlMultiAttrib")[0];
            }
            else if (!pagingViewModel.selMultiAttribStateID()) {
                msg = "§§MSG/SELECT_STATE";
                item = $("#ddlMultiAttribState")[0];
            }
            else if (!pagingViewModel.selNotifyLevelNumber() && pagingViewModel.selNotifyLevelNumber() != 0) {
                msg = "§§MSG/SELECT_LEVEL";
                item = $("#ddlLevelNumber")[0];
            }
            else if (pagingViewModel.selected().NotifyLevelSetDelay.length > 0 && !isInt(pagingViewModel.selected().NotifyLevelSetDelay)) {
                msg = "§§MSG/WRONG_DELAY";
                item = $("#txtNotifyLevelSetDelay")[0];
            }
            else if ((pagingViewModel.selected().NotifyLevelSetDelay | 0) != 0 && (pagingViewModel.selected().NotifyLevelSetDelay | 0) < 5) {
                msg = "§§MSG/MIN_DELAY";
                item = $("#txtNotifyLevelSetDelay")[0];
            }

            if (msg != "") {
                bootbox.alert(msg, function (result) { setTimeout(function () { item.focus() }, 100); });
                return;
            }

            checkItem();
            if (checkItemResult != 0) {
                bootbox.alert("§§MSG/PRESENT");
                return;
            }

            pagingViewModel.addMode(false);

            lastAction = "ADD";
            addItem();
        }

        ko.applyBindings({ paging: pagingViewModel }, $("#tblPaging")[0]);
       // ko.applyBindings({ paging: pagingViewModel }, $("#tblLevelInfo")[0]);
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

function commandGet(result) {
    commandPresent = result.length > 0;
}

var lastAction = null;
var checkItemResult = null;

function itemCheck(result) {
    checkItemResult = result;
}

function checkItem() {
    _api("GetIntObj", "NotifyLevelSet", "NotifyLevelSetChk", {
        NotifyLevelSetID: selectedID(),
        NotifyLevelSetDeviceID: pagingViewModel.selDeviceID(),
        NotifyLevelSetMultiAttribID: pagingViewModel.selMultiAttribID(),
        NotifyLevelSetMultiAttribStateID: pagingViewModel.selMultiAttribStateID(),
        NotifyLevelSetLevelID: pagingViewModel.selNotifyLevelNumber()
    }, itemCheck, null, true);
}

function delItem() {
    _api("GetInt", "NotifyLevelSet", "NotifyLevelSetDel", selectedID(), itemUpd);
}

function addItem() {
    _api("GetIntObj", "NotifyLevelSet", "NotifyLevelSetUpd", {
        NotifyLevelSetID: selectedID(),
        NotifyLevelSetDeviceID: pagingViewModel.selDeviceID(),
        NotifyLevelSetMultiAttribID: pagingViewModel.selMultiAttribID(),
        NotifyLevelSetMultiAttribStateID: pagingViewModel.selMultiAttribStateID(),
        NotifyLevelSetLevelID: pagingViewModel.selNotifyLevelNumber(),
        NotifyLevelSetDelay: pagingViewModel.selected().NotifyLevelSetDelay
    }, itemUpd);
}

function validateEmail(emailList) {
    var valid = true;
    var regex = /^(([^<>()[\]\\.,;:\s@\"]+(\.[^<>()[\]\\.,;:\s@\"]+)*)|(\".+\"))@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\])|(([a-zA-Z\-0-9]+\.)+[a-zA-Z]{2,}))$/;
    var emails = emailList.split(" ");

    if (emailList.length == 0)
        return true;

    for (var i = 0; i < emails.length; i++) {
        if (emails[i] == "" || !regex.test(emails[i]))
            return false;
    }
    return true;
}

function validatePhone(phoneList) {
    var valid = true;
    var regex = /^\s*-?[0-9]{1,10}\s*$/;

    var phones = phoneList.split(" ");

    if (phoneList.length == 0)
        return true;

    for (var i = 0; i < phones.length; i++) {
        if (phones[i] == "" || !regex.test(phones[i]))
            return false;
    }
    return true;
}

function containsLineBrake(val) {
    var match = /\r|\n/.exec(val);
    if (match)
        return true;
    return false;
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
           // setInterval(waitCommand, 1000);
        });
    });
});
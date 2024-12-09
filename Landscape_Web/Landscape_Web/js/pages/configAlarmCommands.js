var items;
var icons;
var buildVmEval;
var pageSize = 12;
var imgOk = false;
var searchDeviceIDSelect = 0
var searchAttribIDSelect = 0;
var searchMultiAttribStateIDSelect = 0;
var searchSiteIDSelect = 0;
var devices;
var locations;
var sitesArr;
var multiAttribStates;
var commandsType;
var tempOption;
var lastdev
//RDD search
var searchFilterDeafult = {
    "searchDeviceIDSelect": 0,
    "searchAttribIDSelect": 0,
    "searchMultiAttribStateIDSelect": 0,
    "searchSiteIDSelect": 0,
};
function searchFilterDeafultReset(elem, param) {
    eval(param + "=" + searchFilterDeafult[param]);
    $(elem).css("display", "none");
    pagingPageNumber = 0;
    getNextPage();
}


document.getElementById("paging-control").innerHTML = pagingControlStr;

function validateForm() {
    document.getElementById("paging-control");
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
    return typeof item.AlarmCommandsID == "function" ? item.AlarmCommandsID() : item.AlarmCommandsID;
}

function setDefaultFocus() {
    setTimeout(function () { $("#txtAlarmCommandsCode")[0].focus() }, 100);
}

function setNewItemMode() {
    pagingViewModel.select(-1, null);
    
    pagingViewModel.selMultiAttribStateID(undefined);
    pagingViewModel.selDeviceID(undefined);
    pagingViewModel.selAttribID(undefined);
    pagingViewModel.selSiteID(null);
    disableSelects();
   // pagingViewModel.commandsType(null);
    $("#ddlAlarmCommandsType")[0].value = null;
    $("#ddlAlarmCommandDevice")[0].value = null;
    $("#btnNew")[0].style.visibility = "hidden";
    $("#btnConfirm")[0].value = "§§BTN/CREATE";
    $("#btnDelete")[0].className = "formButtonDisabled orizontal_button";
   
    //setDefaultFocus();
}

function disableSelects() {
    document.getElementById("ddlAlarmDevice").disabled = true;
    document.getElementById("ddlAlarmAttrib").disabled = true;
    document.getElementById("ddlAlarmMultiAttribState").disabled = true;
    document.getElementById("ddlAlarmCommandDevice").disabled = true;
}

function onSelectionChanged() {
    if (selectedID() != null) {
        $("#btnNew")[0].style.visibility = "visible";
        $("#btnConfirm")[0].value = "§§BTN/SAVE";
        $("#btnDelete")[0].className = "formButton orizontal_button";
        $("#ddlAlarmCommandsType")[0].value = pagingViewModel.selected().CommandTypeID;
        pagingViewModel.selMultiAttribStateID(pagingViewModel.selected().MultiAttribStateID);
        pagingViewModel.selSiteID(pagingViewModel.selected().SiteID)
        pagingViewModel.filteredDevices();
        pagingViewModel.selDeviceID(pagingViewModel.selected().DeviceID);
       
        pagingViewModel.selAttribID(pagingViewModel.selected().AttribID);
        $("#ddlAlarmCommandDevice")[0].value = pagingViewModel.selected().CommandDeviceID;

    }
}




function btnOnNew() {
    setNewItemMode();
}

function updateItem() {
    _api("GetIntObj", "AlarmCommands", "AlarmCommandsUpd", {
        AlarmCommandsID: selectedID(),
        CommandButtonText: $("#txtCommandButtonText")[0].value,
        CommandInfoText: $("#txtCommandInfoText")[0].value,
        CommandConfirmText: $("#txtCommandConfirmText")[0].value,
        CommandTypeID: $("#ddlAlarmCommandsType")[0].value,
        DeviceID: $("#ddlAlarmDevice")[0].value,
        AttribID: $("#ddlAlarmAttrib")[0].value,
        MultiAttribStateID: $("#ddlAlarmMultiAttribState")[0].value,
        CommandDeviceID: $("#ddlAlarmCommandDevice")[0].value,
    }, itemUpd);
}

function btnOnConfirm() {
    var msg = "", item;

    if(!self.selDeviceID()) {
        msg = "§§MSG/SELECT_DEVICE";
        item = $("#ddlAlarmAttrib")[0];
    }
    else if (!self.selAttribID()) {
        msg = "§§MSG/SELECT_ATTRIBUTE";
        item = $("#ddlAlarmSite")[0];
    }
    else if (!self.selMultiAttribStateID()) {
        msg = "§§MSG/SELECT_ATTRIB_STATE";
        item = $("#ddlAlarmMultiAttribState")[0];
    }
    else if (!$("#ddlAlarmCommandsType")[0].value) {
        msg = "§§MSG/SELECT_COMMAND";
        item = $("#ddlAlarmCommandsType")[0];
    }
    else if (!$("#ddlAlarmCommandDevice")[0].value) {
        msg = "§§MSG/SELECT_DEVICE_COM";
        item = $("#ddlAlarmCommandDevice")[0];
    }

    if (msg != "")
        bootbox.alert(msg, function (result) { setTimeout(function () { item.focus() }, 100); });
    else
        updateItem();
}



function btnOnDelete() {
    bootbox.confirm(msgItemDeleteConfirm, function (result) {
        if (result)
            _api("GetInt", "AlarmCommands", "AlarmCommandsDel", selectedID(), itemUpd);
    });
}

function onSearchDeviceIDSelect() {
    tempOption = [];
    
    var dev = []
    if (searchSiteIDSelect != 0) dev = devices.filter(function (x) { return x.DeviceSiteID == searchSiteIDSelect });
    else dev =devices
    dev.forEach(function (d) {
        tempOption.push({ text: d.DeviceName, value: d.DeviceID });
    })
    bootbox.prompt({
        title: 'This is a prompt with select!',
        inputType: 'select',
        inputOptions: tempOption,
        callback: function (result) {
            result != null ? $("#searchDeviceIDSelect_Reset").css("display", "inline") : $("#searchDeviceIDSelect_Reset").css("display", "none");
            if (result == null) result = 0;
            searchDeviceIDSelect = result;
            pagingPageNumber = 0;
            
            getNextPage();
        }
    });
}

function onSearchSiteIDSelect() {
    tempOption = [];
    sitesArr.forEach(function (s) {
        tempOption.push({ text: s.SiteName, value: s.SiteID });
    })
    bootbox.prompt({
        title: 'This is a prompt with select!',
        inputType: 'select',
        inputOptions: tempOption,
        callback: function (result) {
            result != null ? $("#searchSiteIDSelect_Reset").css("display", "inline") : $("#searchDeviceIDSelect_Reset").css("display", "none");
            if (result == null) result = 0;
            searchSiteIDSelect = result;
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

        updatePagingCustom(result[0].TotalCount, result[0].TotalPages, items, onSelectionChanged);
        $("[name='layout_paging']").addClass("orizontal");
    }
}

function getNextPage() {
   
    pagingPageNumber++;
    _api("GetList", "AlarmCommands", "AlarmCommandsGet", searchSiteIDSelect + "/" + searchDeviceIDSelect + "/" + searchAttribIDSelect + "/" + searchMultiAttribStateIDSelect + "/" + pagingPageNumber + "/" + pagingPageSize, getItem);
}

function getPrevPage() {
  
    pagingPageNumber--;
    _api("GetList", "AlarmCommands", "AlarmCommandsGet", searchSiteIDSelect + "/" + searchDeviceIDSelect + "/" + searchAttribIDSelect + "/" + searchMultiAttribStateIDSelect + "/" + pagingPageNumber + "/" + pagingPageSize, getItem);
}

function updatePagingCustom(totalCount, totalPages, data, selectionChanged) {
    pagingTotalCount = totalCount;
    pagingTotalPages = totalPages;
    pagingOnselectionChanged = selectionChanged;

    if (!pagingInitDone) {
        pagingData = data;
        pagingViewModel = buildPagingViewModel(data);
        pagingViewModel.allDevices = ko.observableArray(devices);
        pagingViewModel.sites = ko.observableArray(sitesArr);
        //pagingViewModel.locations = ko.observableArray(locations);
        pagingViewModel.multiAttribStates = ko.observableArray(multiAttribStates);
        pagingViewModel.attribs = ko.observableArray([]);
        pagingViewModel.selDeviceID = ko.observable();
        pagingViewModel.selSiteID = ko.observable();
        pagingViewModel.selLocationID = ko.observable();
        pagingViewModel.selAttribID = ko.observable();
        pagingViewModel.selMultiAttribStateID = ko.observable();
        pagingViewModel.commandsType = ko.observable(commandsType);
        //pagingViewModel.notifyLevelInfo = ko.observableArray(levelInfo);
        //pagingViewModel.addMode = ko.observable(false);
        //pagingViewModel.devicePageMode = ko.observable(levelsDeviceID > 0);

        pagingViewModel.multiAttribVisible = ko.computed(function () {
            if (self.selDeviceID())
                return true;
            else
                return false;
        }, this);

        pagingViewModel.filteredDevices = ko.computed(function () {
            var devs = self.allDevices();

            if (self.selSiteID()) {
                document.getElementById("ddlAlarmCommandDevice").disabled = false;
                document.getElementById("ddlAlarmDevice").disabled = false;
                devs = devs.filter(function (x) { return x.DeviceSiteID == self.selSiteID() });
            }
            //if (self.selLocationID())
            //    devs = devs.filter(function (x) { return x.DeviceLocationID == self.selLocationID() });

            //getPage();

            return devs;

        }, this);

        

        pagingViewModel.filteredAttribs = ko.computed(function () {
            if (!self.selDeviceID()) {
                
                lastdev=null
                return;
            }
            var dev = devices.find(function (d) { return d.DeviceID == self.selDeviceID() })
            if (dev.DeviceID == lastdev) {
                return self.attribs();
            }
            else {
                lastdev = dev.DeviceID;
                if (dev)
                    _api("getList", "AttribAssign", "AttribAssignDeviceModelGet", dev.DeviceDeviceModelID + "/0", getAttributes);


                document.getElementById("ddlAlarmAttrib").disabled = false;
                //return self.attribs();
            }

        }, this);

        pagingViewModel.filteredMultiAttribStates = ko.computed(function () {
            if (self.selAttribID() > 0) {
                document.getElementById("ddlAlarmMultiAttribState").disabled = false;
                return self.multiAttribStates().filter(function (x) { return x.AttribID == self.selAttribID(); });
            }
            else
                return undefined;
        }, this);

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



function getAttributes(result) {
    pagingViewModel.attribs(result.filter(function (x) { return x.AttribMultiAttribID != 0 }));
    pagingViewModel.attribs.valueHasMutated();
}


function dataGet() {

    _api("GetList", "Device", "DeviceGet", "0/0/0/0/0/0/0/NULL/NULL/NULL/0/0", getDevice);
    _api("GetList", "MultiAttribState", "MultiAttribStateGet", "0/0/0/0/0/NULL/NULL", getMultiAttribState);
    _api("GetList", "CommandType", "CommandTypeGet", "0/0/0/NULL", getCommandType);

    _api("getList", "Location", "LocationGet", "0/0/0/0/0/0/NULL", getLocation);
    _api("GetList", "Site", "SiteInfoGet", "0", getSite);
}


function getSite(result) {
    sitesArr = result;
}
function getLocation(result) {
    locations = result;
}
function getDevice(result) {
    devices = result;
}
function getCommandType(result) {
    commandsType = result;
}
function getMultiAttribState(result) {
    multiAttribStates = result;
}

$(document).ready(function () {
    dataGet();
    disableSelects();
    $(document).ajaxStop(function () {
        $(this).unbind("ajaxStop");
        
        pagingPageSize = pageSize;
        getNextPage();
    });

    

});

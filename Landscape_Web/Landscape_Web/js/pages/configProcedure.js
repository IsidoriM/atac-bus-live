var items;
var pageSize = 14;
var stepFiles = null;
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


var procedureStep;
var loadingDetails = false;
var scProcedureStepDescr = null;
var procedureStepDescr;
var selectedStepIndex = null;
var selectedFileData = null;
var fileOk = false;
var lastAddStepID = 0;
var roles, sites, deviceTypes, deviceModels, devices, deviceModelAttribs, deviceTypeAttribs, multiAttribStates;
var procedureViewModel, procedureStepViewModel, fileViewModel;
var updMode = null;
var lastCreatedID = 0;

document.getElementById("paging-control").innerHTML = pagingControlStr;

function btnOnActive() {
    if (($('#chkProcedureActive')[0].checked) && procedureStep.length == 0) {
        bootbox.alert("§§MSG/INSERT_ACTIONS");
        $('#chkProcedureActive')[0].checked = false;
    }
}

function itemUpd(result) {
    ret = result;
    selectedStepIndex = null;

    if (ret > 0) {
        $.alert(msgDataUpdated, { type: 'success' });

        if (updMode == "del")
            setNewItemMode();
        else {
            lastCreatedID = ret;
            $("#btnConfirm")[0].value = "§§BTN/SAVE";
            $("#btnStepAdd")[0].className = "formButton";
            $("#btnNew")[0].className = "formButton";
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
    return typeof item.ProcedureID == "function" ? item.ProcedureID() : item.ProcedureID;
}

function setDefaultFocus() {
    setTimeout(function () { $("#txtProcedureName")[0].focus() }, 100);
}

function setFileDefaultFocus() {
    setTimeout(function () { $("#txtFileDescr")[0].focus() }, 100);
}

function setNewItemMode() {
    lastAddStepID = 0;
    lastCreatedID = 0;
    pagingViewModel.select(-1, null);
    $("#txtProcedureName")[0].value = "";
    $("#txtProcedureDescr")[0].value = "";
    $("#ddlProcedureSiteID")[0].selectedIndex = 0;
    procedureViewModel.procedureObjectType(undefined);
    procedureViewModel.selectedProcedureDeviceTypeID(undefined);
    procedureViewModel.selectedProcedureDeviceModelID(undefined);
    procedureViewModel.selectedProcedureDeviceID(undefined);
    procedureViewModel.selectedProcedureAttribID(undefined);
    procedureViewModel.selectedProcedureMultiAttribStateID(undefined);

    procedureStep = [];
    ko.mapping.fromJS(procedureStep, {}, procedureStepViewModel.ProcedureStep);

    $("#btnNew")[0].className = "formButtonDisabled";
    $("#btnConfirm")[0].value = "§§BTN/CREATE";
    $("#btnDelete")[0].className = "formButtonDisabled";
    $("#btnStepAdd")[0].className = "formButtonDisabled";
    $("#btnStepEdit")[0].className = "formButtonDisabled";
    $("#btnStepDelete")[0].className = "formButtonDisabled";
    setDefaultFocus();
}

function onSelectionChanged() {
    if (selectedID() != null) {
        lastAddStepID = 0;
        lastCreatedID = 0;
        $("#btnNew")[0].className = "formButton";
        $("#btnConfirm")[0].value = "§§BTN/SAVE";
        $("#btnDelete")[0].className = "formButton";
        $("#btnStepEdit")[0].className = "formButtonDisabled";
        $("#btnStepDelete")[0].className = "formButtonDisabled";
        $("#ddlProcedureSiteID")[0].selectedIndex = 0;

        if (pagingViewModel.selected().ProcedureDeviceTypeID)
            procedureViewModel.procedureObjectType(1);
        else if (pagingViewModel.selected().ProcedureDeviceModelID)
            procedureViewModel.procedureObjectType(2);
        else if (pagingViewModel.selected().ProcedureDeviceID)
            procedureViewModel.procedureObjectType(3);

        selectedStepIndex = null;
        procedureViewModel.selectedProcedureDeviceTypeID(pagingViewModel.selected().ProcedureDeviceTypeID);
        procedureViewModel.selectedProcedureDeviceModelID(pagingViewModel.selected().ProcedureDeviceModelID);
        procedureViewModel.selectedProcedureDeviceID(pagingViewModel.selected().ProcedureDeviceID);
        procedureViewModel.selectedProcedureAttribID(pagingViewModel.selected().ProcedureAttribID);
        procedureViewModel.selectedProcedureMultiAttribStateID(pagingViewModel.selected().ProcedureMultiAttribStateID);
        procedureDetailsGet();
    }
}

function btnOnNew() {
    setNewItemMode();
}

function btnOnStepAdd() {
    procedureStepViewModel.select(-1, null);
    procedureStepDescr = "";
    showStepDescrWindow();
}

function btnOnStepDescrOnConfirm() {
    stepDescr = scProcedureStepDescr.getBody().html()

    if (stepDescr.length > 2048) {
        bootbox.alert("§§MSG/TOO_LONG");
        return;
    }

    procedureStepDescr = stepDescr;
    updateProcedureStep();
}

function btnOnStepDescrOnCancel() {
    hideStepDescrWindow();
}

function selectedStepID() {
    return procedureStepViewModel.selected() ? procedureStepViewModel.selected().ProcedureStepID() : lastAddStepID;
}

function selectedFileID() {
    return fileViewModel.selected() ? fileViewModel.selected().FileID() : 0;
}

function btnOnStepEdit() {
    showStepDescrWindow();
}

$(document).on('dblclick', ".trProcedureStep", function (e) {
    btnOnStepEdit();
});

function procedureStepUpdated(result) {
    ret = result;

    if (ret > 0) {
        $.alert(msgDataUpdated, { type: 'success' });
        $("#secAttach")[0].style.visibility = "visible";
        lastAddStepID = result;
        selectedStepIndex = null;
        procedureDetailsGet();
        //hideStepDescrWindow();
    }
    else
        $.alert(msgDataUpdateError);
}

function updateProcedureStep() {
    _api("GetIntObj", "ProcedureStep", "ProcedureStepUpd",{
        ProcedureStepID: selectedStepID(),
        ProcedureStepDescr: procedureStepDescr,
        ProcedureStepProcedureID: selectedID(),
        ProcedureStepRoleID: $("#ddlProcedureRoleID")[0].value

    }, procedureStepUpdated);
}

function updateItem() {

    updMode = "upd";
    var deviceID = 0, modelID = 0, deviceTypeID = 0;

    if (procedureViewModel.procedureObjectType() == 1)
        deviceTypeID = $("#ddlProcedureDeviceTypeID")[0].value;
    else if (procedureViewModel.procedureObjectType() == 2)
        modelID = $("#ddlProcedureDeviceModelID")[0].value;
    else if (procedureViewModel.procedureObjectType() == 3)
        deviceID = $("#ddlProcedureDeviceID")[0].value;

    _api("GetIntObj", "Procedure", "ProcedureUpd",
    {
        ProcedureID: selectedID(),
        ProcedureName: $("#txtProcedureName")[0].value,
        ProcedureDescr: $("#txtProcedureDescr")[0].value,
        ProcedureSiteID: $("#ddlProcedureSiteID")[0].value,
        ProcedureDeviceID: deviceID,
        ProcedureDeviceTypeID: deviceTypeID,
        ProcedureDeviceModelID: modelID,
        ProcedureAttribID: $("#ddlProcedureAttribID")[0].value,
        ProcedureMultiAttribStateID: $("#ddlProcedureMultiAttribStateID")[0].value,
        ProcedureActive: $("#chkProcedureActive")[0].checked,
        ProcedureMandatory: $("#chkProcedureMandatory")[0].checked
    }, itemUpd);
}

function btnOnConfirm() {
    var msg = "", item;

    if ($("#txtProcedureName")[0].value == "") {
        msg = "§§MSG/INSERT_NAME";
        item = $("#txtProcedureName")[0];
    }
    else if (procedureViewModel.procedureObjectType() == 1 && $("#ddlProcedureDeviceTypeID")[0].selectedIndex == 0) {
        msg = "§§MSG/SELECT_TYPE"
        item = $("#ddlProcedureDeviceTypeID")[0];
    }
    else if (procedureViewModel.procedureObjectType() == 2 && $("#ddlProcedureDeviceModelID")[0].selectedIndex == 0) {
        msg = "§§MSG/SELECT_MODEL"
        item = $("#ddlProcedureDeviceModelID")[0];
    }
    else if (procedureViewModel.procedureObjectType() == 3 && $("#ddlProcedureDeviceID")[0].selectedIndex == 0) {
        msg = "§§MSG/SELECT_DEVICE"
        item = $("#ddlProcedureDeviceID")[0];
    }
    else if ($("#ddlProcedureAttribID")[0].selectedIndex == 0) {
        msg = "§§MSG/SELECT_ATTRIB"
        item = $("#ddlProcedureAttribID")[0];
    }
    else if ($("#ddlProcedureMultiAttribStateID")[0].selectedIndex == 0) {
        msg = "§§MSG/SELECT_STATE"
        item = $("#ddlProcedureMultiAttribStateID")[0];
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
            _api("GetInt", "Procedure", "ProcedureDel", selectedID(), itemUpd);
    });
}

function stepDel(result) {
    ret = result;

    if (ret > 0) {
        $.alert(msgDataUpdated, { type: 'success' });
        procedureStepViewModel.selectedIndex(undefined);
        selectedStepIndex = null;
        procedureDetailsGet();
        $("#btnStepEdit")[0].className = "formButtonDisabled";
        $("#btnStepDelete")[0].className = "formButtonDisabled";
    }
    else
        $.alert(msgDataUpdateError);
}

function btnOnStepDelete() {
    bootbox.confirm(msgItemDeleteConfirm, function (result) {
        if (result) {
            _api("GetInt", "ProcedureStep", "ProcedureStepDel", selectedStepID(), stepDel);
        }
    });
}

function stepSwap(i, stepID1, stepID2, order1, order2) {

    _api("GetInt", "ProcedureStep", "ProcedureStepSwp",
        stepID1 + "/" + stepID2 + "/" + order1 + "/" + order2
        );

    $(document).ajaxStop(function () {
        $(this).unbind("ajaxStop");
        selectedStepIndex = i;
        procedureDetailsGet();
    });
}

$(document).on('click', ".imgUpStep", function () {
    i = procedureStepViewModel.selectedIndex();
    if (i == 0) return;
    stepSwap(i - 1,
                procedureStep[i].ProcedureStepID,
                procedureStep[i - 1].ProcedureStepID,
                procedureStep[i].ProcedureStepOrder,
                procedureStep[i - 1].ProcedureStepOrder);
});

$(document).on('click', ".imgDownStep", function () {
    i = procedureStepViewModel.selectedIndex();
    if (i == procedureStep.length - 1) return;
    stepSwap(i + 1,
                procedureStep[i].ProcedureStepID,
                procedureStep[i + 1].ProcedureStepID,
                procedureStep[i].ProcedureStepOrder,
                procedureStep[i + 1].ProcedureStepOrder);
});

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

function showStepDescrWindow() {

    if (procedureStepViewModel.selected()) {
        procedureStepFileGet(procedureStepViewModel.selected().ProcedureStepID());
        $("#secAttach")[0].style.visibility = "visible";
    }
    else {
        procedureStepFileGet(999999999);
        $("#secAttach")[0].style.visibility = "hidden";
    }

    fileNewMode();

    $("#divStepDescrWindow")[0].style.display = "block";
    $("#tabDescr")[0].checked = "checked";

    createEditor();
}

function hideStepDescrWindow() {
    $("#divStepDescrWindow")[0].style.display = "none";
}

function fileNewMode() {
    lastAddStepID = 0;
    selectedFileData = null;
    fileViewModel.select(-1, null);
    fileViewModel.chosenFileName("");
    $("#txtFileDescr")[0].value = "";
    $("#btnFileNew")[0].className = "formButtonDisabled";
    $("#btnFileDelete")[0].className = "formButtonDisabled";
    resetFile();
    setFileDefaultFocus();
}

function btnFileOnNew() {
    fileNewMode();
}

function fileUpdated(result) {
    ret = result;

    if (ret > 0) {
        procedureStepFileGet(selectedStepID());
        btnFileOnNew();
        $.alert(msgDataUpdated, { type: 'success' });
    }
    else
        $.alert(msgDataUpdateError);
}

function updateFile() {
    _api("GetIntObj", "File", "FileUpd",{
       FileID: selectedFileID(),
       FileName: fileViewModel.chosenFileName(),
       FileDescr: $("#txtFileDescr")[0].value,
       FileData: selectedFileData ? getBase64Data(selectedFileData) : null,
       ProcedureStepID: selectedStepID()
   }, fileUpdated);
}

function btnFileOnConfirm() {
    /*if (!selectedFileID() && stepFiles.length >= 10) {
        bootbox.alert("Non è possibile inserire più di 10 file per attività", function (result) { });
        return;
    }*/
    updateFile();
}

function btnFileOnDelete() {
    bootbox.confirm(msgItemDeleteConfirm, function (result) {
        if (result)
            _api("GetInt", "File", "FileDel", selectedFileID(), fileUpdated);
    });
}

function onFileSelect(evt) {

    var files = evt.target.files;

    for (var i = 0, f; f = files[i]; i++) {

        fileViewModel.chosenFileName(files[i].name);
        var reader = new FileReader();

        reader.onload = (function (theFile) {
            return function (e) {
                selectedFileData = e.target.result;
                fileOk = true;
            };
        })(f);

        reader.readAsDataURL(f);
    }
}

function createEditor() {

    var oldContent = "";

    if (scProcedureStepDescr) {
        //oldContent = scProcedureStepDescr.getBody().html();
        scProcedureStepDescr.destroy();
    }

    scProcedureStepDescr = $("#txtProcedureStepDescr").sceditor({
        plugins: "bbcode"
    }).sceditor('instance');

    scProcedureStepDescr.val(procedureStepDescr, false);

    setTimeout(function () {
        if (procedureStepDescr == "") scProcedureStepDescr.getBody().html("");
        if (scProcedureStepDescr) scProcedureStepDescr.focus();
    }, 200);
}

function getItem(result) {

    if (result.length == 0) 
            $.alert(msgItemNotFound, { type: 'info' });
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
    _api("GetList", "Procedure", "ProcedureGet", "0/0/0/0/0/" + pagingPageNumber + "/" + pagingPageSize + "/" + searchText + "/NULL", getItem);
}

function getPrevPage() {
    pagingPageNumber--;
    _api("GetList", "Procedure", "ProcedureGet", "0/0/0/0/0/" + pagingPageNumber + "/" + pagingPageSize + "/" + searchText + "/NULL", getItem);
}

function getProcedureStep(result) {
    procedureStep = result;
    ko.mapping.fromJS(procedureStep, {}, procedureStepViewModel.ProcedureStep);
    if (selectedStepIndex != null)
        procedureStepViewModel.select(selectedStepIndex, procedureStepViewModel.ProcedureStep()[selectedStepIndex]);

    if (procedureStep.length > 0)
        $("#divStepEmpty")[0].style.visibility = "collapse";
    else
        $("#divStepEmpty")[0].style.visibility = "visible";

    setTimeout(function () { $("#stepTable").tableHeadFixer(); }, 100);
}

function procedureDetailsGet() {

    loadingDetails = true;

    _api("GetList", "ProcedureStep", "ProcedureStepGet", "0/" + selectedID() + "/0/0/NULL", getProcedureStep);

    $(document).ajaxStop(function () {
        $(this).unbind("ajaxStop");
        loadingDetails = false;
    });
}

function getStepFile(result) {
    stepFiles = result;
    ko.mapping.fromJS(stepFiles, {}, fileViewModel.File);

    if (stepFiles.length > 0)
        $("#divFileEmpty")[0].style.visibility = "collapse";
    else
        $("#divFileEmpty")[0].style.visibility = "visible";

    setTimeout(function () { $("#tblFile").tableHeadFixer(); }, 100);
}

function procedureStepFileGet(stepID) {
    _api("GetList", "File", "ProcedureStepFileGet", "0/0/" + stepID, getStepFile);
}

function getSite(result) {
    sites = result;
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

function getDeviceModelAttrib(result) {
    deviceModelAttribs = result.filter(function (x) { return x.AttribMultiAttribID > 0 });
}

function getDeviceTypeAttrib(result) {
    deviceTypeAttribs = result.filter(function (x) { return x.AttribMultiAttribID > 0 });
}

function getMultiAttribState(result) {
    multiAttribStates = result;
}

function getRole(result) {
    roles = result;
}

function dataGet() {
    _api("getList", "Role", "RoleGet", "0", getRole);
    _api("getList", "Site", "SiteGet", "0/NULL/NULL/NULL/NULL/0/0", getSite);
    _api("GetList", "DeviceType", "DeviceTypeGet", "0/0/0/NULL", getDeviceType);
    _api("GetList", "DeviceModel", "DeviceModelGet", "0/0/0/NULL", getDeviceModel);
    _api("GetList", "Device", "DeviceGet", "0/0/" + _currentSiteID() + "/0/0/0/0/NULL/NULL/NULL/0/0", getDevice);
    _api("GetList", "MultiAttribState", "MultiAttribStateGet", "0/0/0/0/0/NULL/NULL", getMultiAttribState);
    _api("GetList", "AttribAssign", "AttribAssignDeviceModelGet", "0/0", getDeviceModelAttrib);
    _api("GetList", "AttribAssign", "AttribAssignDeviceTypeGet", "0/0", getDeviceTypeAttrib);
}

function resetFile() {
    $('#files').remove();
    $('#divFiles').append("<input class='formInput' type='file' id='files' name='files[]' style='margin-top:5px; width:18vw' />");
    addFileListener();
}

function FileViewModel() {
    var self = this;
    self.File = ko.observableArray([]);
    self.chosenFileName = ko.observable();
    self.selected = ko.observable();
    self.selectedIndex = ko.observable();
    self.select = function (index, item) {
        selectedFileData = null;
        self.selected(item);
        self.selectedIndex(index);
        if (self.selectedIndex() > -1)
            self.chosenFileName(item.FileName());
        $("#btnFileConfirm")[0].className = "formButton";
        $("#btnFileDelete")[0].className = "formButton";
        $("#btnFileNew")[0].className = "formButton";
        resetFile();
        //$("#files").attr('disabled', 'disabled');
    };
    return self;
}

function ProcedureStepViewModel() {
    var self = this;
    self.ProcedureStep = ko.observableArray([]);
    self.selected = ko.observable();
    self.selectedIndex = ko.observable();

    self.selectedProcedureStepDescr = function (stepDescr) {

        if (!stepDescr)
            return null;

        //plainText = $("<div>" + stepDescr + "</div>").text()
        plainText = textFromHTML(stepDescr)
        return truncText(plainText != "" ? plainText : stepDescr, 24);
    };

    self.select = function (index, item) {

        $("#ddlProcedureRoleID")[0].selectedIndex = 0;
        self.selected(item);
        self.selectedIndex(index);
        lastAddStepID = 0;

        if (index > -1)
            procedureStepDescr = item.ProcedureStepDescr();

        $("#btnStepEdit")[0].className = "formButton";
        $("#btnStepDelete")[0].className = "formButton";

    };
    return self;
}

function ProcedureViewModel() {
    var self = this;
    self.Role = ko.observableArray(roles);
    self.Site = ko.observableArray(sites);
    self.DeviceType = ko.observableArray(deviceTypes);
    self.DeviceModel = ko.observableArray(deviceModels);
    self.Device = ko.observableArray(devices);
    self.MultiAttribState = ko.observableArray(multiAttribStates);
    self.DeviceTypeAttribs = ko.observableArray(deviceTypeAttribs);
    self.DeviceModelAttribs = ko.observableArray(deviceModelAttribs);
    self.ProcedureObjects = ko.observableArray([
                            { ProcedureObjectID: 1, ProcedureObjectName: '§§MSG/DEV_TYPE' },
                            { ProcedureObjectID: 2, ProcedureObjectName: '§§MSG/DEV_MODEL' },
                            { ProcedureObjectID: 3, ProcedureObjectName: '§§MSG/DEV' }]);

    self.procedureObjectType = ko.observable();
    self.selectedProcedureDeviceTypeID = ko.observable();
    self.selectedProcedureDeviceModelID = ko.observable();
    self.selectedProcedureDeviceID = ko.observable();
    self.selectedProcedureAttribID = ko.observable();
    self.selectedMultiAttribID = ko.observable();
    self.selectedProcedureMultiAttribStateID = ko.observable();

    self.procedureMultiAttribState = ko.computed(function () {
        if (!self.selectedProcedureAttribID())
            return null;

        if (self.procedureObjectType() == 1)
            multiAttribID = self.DeviceTypeAttribs().filter(function (x) {
                return x.AttribID == self.selectedProcedureAttribID();
            })[0].AttribMultiAttribID;
        else
            multiAttribID = self.DeviceModelAttribs().filter(function (x) {
                return x.AttribID == self.selectedProcedureAttribID();
            })[0].AttribMultiAttribID;

        return ko.utils.arrayFilter(self.MultiAttribState(), function (x) {
            return (x.MultiAttribStateMultiAttribID === multiAttribID);
        });
    }, this);

    self.procedureAttrib = ko.computed(function () {
        if (!self.procedureObjectType())
            return null;

        var attribs;

        if (self.procedureObjectType() == 1) {
            if (self.selectedProcedureDeviceTypeID())
                return ko.utils.arrayFilter(self.DeviceTypeAttribs(), function (x) {
                    return (x.AttribAssignDeviceTypeID === self.selectedProcedureDeviceTypeID());
                });
            else
                return null;
        }
        if (self.procedureObjectType() == 2) {
            if (self.selectedProcedureDeviceModelID())
                return ko.utils.arrayFilter(self.DeviceModelAttribs(), function (x) {
                    return (x.DeviceModelID === self.selectedProcedureDeviceModelID());
                });
            else
                return null;
        }
        if (self.procedureObjectType() == 3) {
            if (self.selectedProcedureDeviceID()) {
                modelID = devices.filter(function (x) { return x.DeviceID == self.selectedProcedureDeviceID(); })[0].DeviceDeviceModelID;
                return ko.utils.arrayFilter(self.DeviceModelAttribs(), function (x) {
                    return (x.DeviceModelID === modelID);
                });
            }
            else
                return null;
        }

        return locationName;
    }, this);

    return self;
}

function updatePagingCustom(totalCount, totalPages, data, selectionChanged) {
    pagingTotalCount = totalCount;
    pagingTotalPages = totalPages;
    pagingOnselectionChanged = selectionChanged;

    if (!pagingInitDone) {
        pagingData = data;
        pagingViewModel = buildPagingViewModel(data);
        procedureViewModel = new ProcedureViewModel();
        procedureStepViewModel = new ProcedureStepViewModel();
        fileViewModel = new FileViewModel();

        var viewModel = {
            paging: pagingViewModel,
            procedure: procedureViewModel,
            procedureStep: procedureStepViewModel,
            file: fileViewModel
        };

        ko.applyBindings(viewModel, $("#tblPaging")[0]);
        ko.applyBindings(viewModel, $("#divStepDescrWindow")[0]);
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

function addFileListener() {
    $("#files")[0].addEventListener('change', onFileSelect, false);
}

$(document).ready(function () {

    if (_currentSiteID() == -1)
        document.location = "Default.aspx";

    dataGet();

    $(document).ajaxStop(function () {
        $(this).unbind("ajaxStop");
        pagingPageSize = pageSize;
        getNextPage();
        setDefaultFocus();
        addFileListener();
    });
});
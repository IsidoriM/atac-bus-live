var items;
var pageSize = 14;
var stepFiles = null;
var searchText = null;
var loadingDetails = false;
var selectedStepIndex = null;
var selectedFileData = null;
var fileOk = false;
var lastAddStepID = 0;
var cams, views;
var patrolViewModel;
var updMode = null;
var lastCreatedID = 0;
var camDevTypeID = $.cookie("streamingDeviceTypeID");
var paramPatrolID = getParam("id") ? getParam("id") : 0;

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
            $("#btnConfirm")[0].value = "§§BTN/SAVE";
            $("#btnStepAdd")[0].className = "formButton";
            $("#btnNew")[0].className = "formButton";
        }
    }
    else
        $.alert(msgDataUpdateError);

    pagingPageNumber--;
    getNextPage();
}

function selectedPatrolViewID() {
    return patrolViewModel.selectedPatrolView() ? patrolViewModel.selectedPatrolView().PatrolViewID : 0;
}

function selectedID() {
    if (lastCreatedID > 0) return lastCreatedID;
    var item = pagingViewModel.selected();
    if (item == null) return null;
    return typeof item.PatrolID == "function" ? item.PatrolID() : item.PatrolID;
}

function setDefaultFocus() {
    setTimeout(function () { $("#txtPatrolName")[0].focus() }, 100);
}

function setNewItemMode() {
    lastAddStepID = 0;
    lastCreatedID = 0;
    patrolViewModel.patrolView([]);
    pagingViewModel.select(-1, null);
    $("#txtPatrolName")[0].value = "";
    $("#txtPatrolTime")[0].selectedIndex = 0;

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
        $("#btnStepAdd")[0].className = "formButton";
        $("#btnDelete")[0].className = "formButton";
        $("#btnStepEdit")[0].className = "formButtonDisabled";
        $("#btnStepDelete")[0].className = "formButtonDisabled";

        if (pagingViewModel.selected().ProcedureDeviceTypeID)
            patrolViewModel.procedureObjectType(1);
        else if (pagingViewModel.selected().ProcedureDeviceModelID)
            patrolViewModel.procedureObjectType(2);
        else if (pagingViewModel.selected().ProcedureDeviceID)
            patrolViewModel.procedureObjectType(3);

        selectedStepIndex = null;
        patrolViewGet();
    }
}

function btnOnNew() {
    setNewItemMode();
}

function btnOnStepAdd() {
    patrolViewModel.selectedPatrolView(null);
    showPatrolViewWindow();
}

function btnOnStepDescrOnConfirm() {
    stepDescr = scProcedureStepDescr.getBody().html()

    if (stepDescr.length > 2048) {
        bootbox.alert("§§MSG/TEXT_MAX");
        return;
    }

    procedureStepDescr = stepDescr;
    updateProcedureStep();
}

function btnOnStepDescrOnCancel() {
    hideStepDescrWindow();
}

function btnOnStepEdit() {
    showPatrolViewWindow();
}

$(document).on('dblclick', ".trProcedureStep", function (e) {
    btnOnStepEdit();
});

function procedureStepUpdated(result) {
    ret = result;

    if (ret > 0) {
        $.alert(msgDataUpdated, { type: 'success' });
        lastAddStepID = result;
        selectedStepIndex = null;
        patrolViewGet();
        //hideStepDescrWindow();
    }
    else
        $.alert(msgDataUpdateError);
}

function updatePatrol() {

    updMode = "upd";

    _api("GetIntObj", "Patrol", "PatrolUpd", {
        PatrolID: selectedID(),
        PatrolName: $("#txtPatrolName")[0].value,
        PatrolTime: $("#txtPatrolTime")[0].value
    }, itemUpd);
}

function btnOnConfirm() {
    var msg = "", item;

    if ($("#txtPatrolName")[0].value == "") {
        msg = "§§MSG/SELECT_NAME";
        item = $("#txtPatrolName")[0];
    }
    else if ($("#txtPatrolTime")[0].value == "") {
        msg = "§§MSG/DURATION_ELEMENTS";
        item = $("#txtPatrolTime")[0];
    }
    else if (!isInt($("#txtPatrolTime")[0].value) || $("#txtPatrolTime")[0].value == "0") {
        msg = "§§MSG/DURATION_NOT_VALID";
        item = $("#txtPatrolTime")[0];
    }
    else if ($("#txtPatrolTime")[0].value < 4) {
        msg = "§§MSG/DURATION_MIN";
        item = $("#txtPatrolTime")[0];
    }

    if (msg != "")
        bootbox.alert(msg, function (result) { setTimeout(function () { item.focus() }, 100); });
    else
        updatePatrol();
}

function btnOnDelete() {
    updMode = "del";
    bootbox.confirm(msgItemDeleteConfirm, function (result) {
        if (result)
            _api("GetInt", "Patrol", "PatrolDel", selectedID(), itemUpd);
    });
}

function stepDel(result) {
    ret = result;

    if (ret > 0) {
        $.alert(msgDataUpdated, { type: 'success' });
        patrolViewModel.selectedPatrolView(undefined);
        selectedStepIndex = null;
        patrolViewGet();
        $("#btnStepEdit")[0].className = "formButtonDisabled";
        $("#btnStepDelete")[0].className = "formButtonDisabled";
    }
    else
        $.alert(msgDataUpdateError);
}

function btnOnPatrolViewDelete() {
    bootbox.confirm(msgItemDeleteConfirm, function (result) {
        if (result) {
            _api("GetInt", "PatrolView", "PatrolViewDel", selectedPatrolViewID(), stepDel);
        }
    });
}

function showPatrolViewWindow() {

    $("#divStepDescrWindow")[0].style.display = "block";

    if (patrolViewModel.selectedPatrolView()) {

        var sel = patrolViewModel.selectedPatrolView();

        if (sel.CamDeviceID > 0) {
            patrolViewModel.selObjTypeID(1);
            patrolViewModel.selCamID(sel.CamDeviceID);
        }
        else {
            patrolViewModel.selObjTypeID(2);
            patrolViewModel.selViewID(sel.ViewID);

        }
    }
    else {
        $("#ddlObjType")[0].selectedIndex = 0;
        $("#ddlCam")[0].selectedIndex = 0;
        $("#ddlView")[0].selectedIndex = 0;
        patrolViewModel.selObjTypeID(null);
        patrolViewModel.selViewID(null);
        patrolViewModel.selCamID(null);
    }
}

function hideStepDescrWindow() {
    $("#divStepDescrWindow")[0].style.display = "none";
}

function itemUpdated(result) {
    ret = result;

    if (ret > 0) {
        patrolViewGet();
        hideStepDescrWindow();
    }
    else
        $.alert(msgDataUpdateError);
}

function updatePatrolView() {
    _api("GetIntObj", "PatrolView", "PatrolViewUpd", {
        PatrolViewID: selectedPatrolViewID(),
        PatrolID: selectedID(),
        CamDeviceID: patrolViewModel.selObjTypeID() == 1 ? patrolViewModel.selCamID() : null,
        ViewID:  patrolViewModel.selObjTypeID() == 2 ? patrolViewModel.selViewID() : null
    }, itemUpdated);
}

function btnPatrolViewOnConfirm() {
    updatePatrolView();
}

function getItem(result) {

    if (paramPatrolID)
        result = result.filter(function (x) {
            return x.PatrolID == paramPatrolID;
        });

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

    if (paramPatrolID)
        setFirstItem();
}

function getNextPage() {
    pagingPageNumber++;
    _api("GetList", "Patrol", "PatrolGet", pagingPageNumber + "/" + pagingPageSize, getItem);
}

function getPrevPage() {
    pagingPageNumber--;
    _api("GetList", "Patrol", "PatrolGet", pagingPageNumber + "/" + pagingPageSize, getItem);
}

function getPatrolView(result) {
    patrolViewModel.patrolView(result);
    if (patrolViewModel.patrolView().length > 0)
        $("#divStepEmpty")[0].style.visibility = "collapse";
    else
        $("#divStepEmpty")[0].style.visibility = "visible";
}

function patrolViewGet() {

    loadingDetails = true;

    _api("GetList", "PatrolView", "PatrolViewGet", selectedID(), getPatrolView);

    $(document).ajaxStop(function () {
        $(this).unbind("ajaxStop");
        loadingDetails = false;
    });

    setTimeout(function () { $("#stepTable").tableHeadFixer(); }, 100);
}

function getDevice(result) {
    cams = result;
}

function viewSelGet(result) {
    views = result;
}

function dataGet() {
    _api("GetList", "View", "ViewGet", "0/0/0/NULL/0", viewSelGet);
    _api("GetList", "Device", "DeviceGet", "0/0/" + _currentSiteID() + "/0/0/" + camDevTypeID + "/0/NULL/NULL/NULL/0/0", getDevice);
}

function patrolViewModel() {
    var self = this;
    self.patrolView = ko.observableArray();
    self.cam = ko.observableArray(cams);
    self.view = ko.observableArray(views);
    self.selObjTypeID = ko.observable(0);
    self.selCamID = ko.observable(0);
    self.selViewID = ko.observable(0);
    self.objType = ko.observableArray([{ ObjTypeID: 1, ObjTypeName: '§§TBL/CAM' },
                                     { ObjTypeID: 2, ObjTypeName: '§§TBL/VIEW' }]);


    self.selectedPatrolView = ko.observable();
    self.selectedPatrolViewIndex = ko.observable();

    self.selectPatrolView = function (index, item) {
       // $("#ddlObjType")[0].selectedIndex = 0;
        self.selectedPatrolView(item);
        self.selectedPatrolViewIndex(index);
        lastAddStepID = 0;
        $("#btnStepEdit")[0].className = "formButton";
        $("#btnStepDelete")[0].className = "formButton";

    };
    return self;
}

function updatePagingCustom(totalCount, totalPages, data, selectionChanged) {
    pagingTotalCount = totalCount;
    pagingTotalPages = totalPages;
    pagingOnselectionChanged = selectionChanged;

    if (!pagingInitDone) {
        pagingData = data;
        pagingViewModel = buildPagingViewModel(data);
        patrolViewModel = new patrolViewModel();

        var viewModel = {
            paging: pagingViewModel,
            patrol: patrolViewModel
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

function stepSwap(i, stepID1, stepID2, order1, order2) {

    _api("GetInt", "PatrolView", "PatrolViewSwp",
        stepID1 + "/" + stepID2 + "/" + order1 + "/" + order2
        );

    $(document).ajaxStop(function () {
        $(this).unbind("ajaxStop");
        selectedStepIndex = i;
        patrolViewGet();
    });
}

$(document).on('click', ".imgUpStep", function () {
    var i = patrolViewModel.selectedPatrolViewIndex();
    var a = patrolViewModel.patrolView()[i];
    var b = patrolViewModel.patrolView()[i -1];

    stepSwap(i - 1,
            a.PatrolViewID,
            b.PatrolViewID,
            a.ViewOrder,
            b.ViewOrder);
});

$(document).on('click', ".imgDownStep", function () {
    var i = patrolViewModel.selectedPatrolViewIndex();
    var a = patrolViewModel.patrolView()[i];
    var b = patrolViewModel.patrolView()[i + 1];

    stepSwap(i + 1,
            a.PatrolViewID,
            b.PatrolViewID,
            a.ViewOrder,
            b.ViewOrder);
});

function setFirstItem() {
    pagingViewModel.select(0, pagingViewModel.items[0]);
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
    });
});
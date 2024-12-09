var items;
var pageSize = 14;
var searchText = null;
var searchSiteText = null;

//RDD search
var searchFilterDeafult = {
    "searchText": null,
    "searchSiteText": null
};
function searchFilterDeafultReset(elem, param) {
    eval(param + "=" + searchFilterDeafult[param]);
    $(elem).css("display", "none");
    pagingPageNumber = 0;
    getNextPage();
}

var buildVmEval;
var conditions = [], ruleactions = [], attribs, devices = [], conditionTypes, commandTypes, attribStates, sites;
var conditionsViewModel, actionsViewModel;
var lastCreatedID = 0;
var lastAction = "";
var pageInitDone = false;
var loadingDetails = false;

document.getElementById("paging-control").innerHTML = pagingControlStr;

function itemUpd(result) {
    ret = result;

    if (ret > 0) {
        $.alert(msgDataUpdated, { type: 'success' });

        if (lastAction == "add") {
            lastCreatedID = ret;
            conditions = [];
            conditions.push(emptyCondition());
            ko.mapping.fromJS(conditions, {}, conditionsViewModel.conditions);

            ruleactions = [];
            ruleactions.push(emptyAction());
            ko.mapping.fromJS(ruleactions, {}, actionsViewModel.actions);
            pagingViewModel.selectedSiteID($("#ddlSiteID")[0].value);
            ruleDetailsGet();
            editMode();

        }
        else if (lastAction == "del") {
            lastCreatedID = 0;
        }
    }
    else
        $.alert(msgDataUpdateError);

    pagingPageNumber--;
    getNextPage();
}

function conditionDel(result) {
    ret = result;

    if (ret > 0) {
        $.alert(msgDataUpdated, { type: 'success' });
        _api("GetList", "RuleCondition", "RuleConditionGet", "0/" + selectedID(), getCondition);
        conditionsViewModel.selectedIndex(undefined);
    }
    else
        $.alert(msgDataUpdateError);
}

$(document).on('click', ".imgDeleteCondition", function () {
    RuleConditionID = $(this)[0].id.match(/imgDeleteCondition(\d+)/)[1];

    bootbox.confirm(msgItemDeleteConfirm, function (result) {
        if (result) {
            _api("GetInt", "RuleCondition", "RuleConditionDel", RuleConditionID, conditionDel);
        }
    });
});

$(document).on('click', ".imgAddCondition", function () {
    RuleConditionID = $(this)[0].id.match(/imgAddCondition(\d+)/)[1];

    if ((validateCondition(RuleConditionID)))
        updateCondition(RuleConditionID);
});

function actionDel(result) {
    ret = result;

    if (ret > 0) {
        $.alert(msgDataUpdated, { type: 'success' });
        _api("GetList", "RuleAction", "RuleActionGet", "0/" + selectedID(), getAction);
        actionsViewModel.selectedIndex(undefined);
    }
    else
        $.alert(msgDataUpdateError);
}

$(document).on('click', ".imgDeleteAction", function () {
    RuleActionID = $(this)[0].id.match(/imgDeleteAction(\d+)/)[1];

    bootbox.confirm(msgItemDeleteConfirm, function (result) {
        if (result) {
            _api("GetInt", "RuleAction", "RuleActionDel", RuleActionID, actionDel);
        }
    });
});

$(document).on('click', ".imgAddAction", function () {
    RuleActionID = $(this)[0].id.match(/imgAddAction(\d+)/)[1];

    if ((validateAction(RuleActionID)))
        updateAction(RuleActionID);
});

$(document).on('change', "[name=optRuleIsOR]", function () {
    isOr = $('#chkRuleIsOR')[0].checked ? 1 : 0;
    lastAction = "edit";
    _api("GetInt", "Rule", "RuleIsOrUpd", selectedID() + "/" + isOr, itemUpd);
});

function selectedID() {
    if (lastCreatedID > 0) return lastCreatedID;
    var item = pagingViewModel.selected();
    if (item == null) return null;
    return typeof item.RuleID == "function" ? item.RuleID() : item.RuleID;
}

function setDefaultFocus() {
    setTimeout(function () { $("#txtRuleName")[0].focus() }, 100);
}

function setNewItemMode() {
    pagingViewModel.select(-1, null);
    lastCreatedID = 0;
    $("#ddlSiteID")[0].className = "formInput";
    $("#txtRuleName")[0].value = "";
    $("#btnNew")[0].className = "formButtonDisabled";
    $("#btnConfirm")[0].value = "§§BTN/CREATE";
    $("#btnDelete")[0].className = "formButtonDisabled";
    $("#ddlSiteID")[0].className = "formInput";
    conditions = [];
    ko.mapping.fromJS(conditions, {}, conditionsViewModel.conditions);

    ruleactions = [];
    ko.mapping.fromJS(ruleactions, {}, actionsViewModel.actions);
    
    setDefaultFocus();
}

function editMode() {

    $("#ddlSiteID")[0].className = "formInputDisabled";
    $("#btnNew")[0].className = "formButton";
    $("#btnConfirm")[0].value = "§§BTN/SAVE";
    $("#btnDelete")[0].className = "formButton";
}

function onSelectionChanged() {
    lastCreatedID = 0;
    if (selectedID() != null) {
        var selRule = pagingViewModel.pagingViewModel.selected();
        pagingViewModel.selectedSiteID(selRule.RuleSiteID);
        ruleDetailsGet();
        editMode();

    }
}

function btnOnNew() {
    setNewItemMode();
}


function updateItem() {

    if ($("#btnConfirm")[0].value == "Crea")
        lastAction = "add";
    else {
        lastAction = "edit";
        
    }


    var params = {
        RuleID: selectedID(),
        RuleSiteID: $("#ddlSiteID")[0].value,
        RuleName: $("#txtRuleName")[0].value,
        RuleEnabled: $("#chkRuleEnabled")[0].checked
    };

    if (typeof $("#chkRuleIsOR")[0] != "undefined")
        params.RuleIsOR = $("#chkRuleIsOR")[0].checked;

    _api("GetIntObj", "Rule", "RuleUpd",
        params, itemUpd);
}

function btnOnConfirm() {
    var msg = "", item;

    if ($("#txtRuleName")[0].value == "") {
        msg = "§§MSG/SELECT_NAME";
        item = $("#txtRuleName")[0];
    }

    if (msg != "")
        bootbox.alert(msg, function (result) { setTimeout(function () { item.focus() }, 100); });
    else
        updateItem();
}

function btnOnDelete() {
    var msg = "", item;
    if (conditions != null && conditions.length > 1) {
        msg = "§§MSG/EXIST_CONNECT";
        item = conditions[1];
    }
    if (ruleactions != null && ruleactions.length > 1) {
        msg = "§§MSG/EXIST_CONNECT";
        item = ruleactions[1];
    }
    if (msg != "")
        bootbox.alert(msg, function (result) { setTimeout(function () { item.focus() }, 100); });
    else {
        bootbox.confirm(msgItemDeleteConfirm, function (result) {

            if (result) {

                lastAction = "del";
                _api("GetInt", "Rule", "RuleDel", selectedID(), itemUpd);
                setNewItemMode();
            }
        });
    }
}

function validateCondition(SelectedConditionID) {
    var msg = "", item;
    var ddlRuleConditionDeviceID = $('#ddlRuleConditionDeviceID' + SelectedConditionID)[0];
    var ddlRuleConditionAttribID = $('#ddlRuleConditionAttribID' + SelectedConditionID)[0];
    var ddlRuleConditionRuleConditionTypeID = $('#ddlRuleConditionRuleConditionTypeID' + SelectedConditionID)[0];
    var ddlRuleConditionMultiAttribStateID = $('#ddlRuleConditionMultiAttribStateID' + SelectedConditionID)[0];
    var txtRuleConditionVarcharValue = $('#txtRuleConditionVarcharValue' + SelectedConditionID)[0];
    var txtRuleConditionIntValue = $('#txtRuleConditionIntValue' + SelectedConditionID)[0];
    var txtRuleConditionIntMin = $('#txtRuleConditionIntMin' + SelectedConditionID)[0];
    var txtRuleConditionIntMax = $('#txtRuleConditionIntMax' + SelectedConditionID)[0];
    var txtRuleConditionDecimalValue = $('#txtRuleConditionDecimalValue' + SelectedConditionID)[0];
    var txtRuleConditionDecimalMin = $('#txtRuleConditionDecimalMin' + SelectedConditionID)[0];
    var txtRuleConditionDecimalMax = $('#txtRuleConditionDecimalMax' + SelectedConditionID)[0];

    if (ddlRuleConditionDeviceID.selectedIndex == 0) {
        msg = "§§MSG/SELECT_DEV";
        item = ddlRuleConditionDeviceID;
    }
    else if (ddlRuleConditionAttribID.selectedIndex == 0) {
        msg = "§§MSG/SELECT_ATTR";
        item = ddlRuleConditionAttribID;
    }
    else if (ddlRuleConditionRuleConditionTypeID.selectedIndex == 0) {
        msg = "§§MSG/SELECT_CONDITION";
        item = ddlRuleConditionRuleConditionTypeID;
    }
    else if (typeof ddlRuleConditionMultiAttribStateID != 'undefined' &&
        ddlRuleConditionMultiAttribStateID.selectedIndex == 0) {
        msg = "§§MSG/SELECT_STATE";
        item = ddlRuleConditionMultiAttribStateID;
    }
    else if (typeof txtRuleConditionVarcharValue != 'undefined' &&
        txtRuleConditionVarcharValue.value.length == 0) {
        msg = "§§MSG/SELECT_TEXT";
        item = txtRuleConditionVarcharValue;
    }
    else if (typeof txtRuleConditionIntValue != 'undefined' &&
        !isInt(txtRuleConditionIntValue.value)) {
        msg = "§§MSG/SELECT_INT";
        item = txtRuleConditionIntValue;
    }
    else if (typeof txtRuleConditionIntMin != 'undefined' &&
        !isInt(txtRuleConditionIntMin.value)) {
        msg = "§§MSG/SELECT_INT";
        item = txtRuleConditionIntMin;
    }
    else if (typeof txtRuleConditionIntMax != 'undefined' &&
        !isInt(txtRuleConditionIntMax.value)) {
        msg = "§§MSG/SELECT_INT";
        item = txtRuleConditionIntMax;
    }
    else if (typeof txtRuleConditionDecimalValue != 'undefined' &&
        !isFloat(txtRuleConditionDecimalValue.value)) {
        msg = "§§MSG/SELECT_DECIMAL";
        item = txtRuleConditionDecimalValue;
    }
    else if (typeof txtRuleConditionDecimalMin != 'undefined' &&
        !isFloat(txtRuleConditionDecimalMin.value)) {
        msg = "§§MSG/SELECT_DECIMAL";
        item = txtRuleConditionDecimalMin;
    }
    else if (typeof txtRuleConditionDecimalMax != 'undefined' &&
        !isFloat(txtRuleConditionDecimalMax.value)) {
        msg = "§§MSG/SELECT_DECIMAL";
        item = txtRuleConditionDecimalMax;
    }

    if (msg != "") {
        bootbox.alert(msg, function (result) { setTimeout(function () { item.focus() }, 100); });
        return false;
    }

    return true;
}

function validateAction(SelectedActionID) {
    var msg = "", item;
    var ddlRuleActionDeviceID = $('#ddlRuleActionDeviceID' + SelectedActionID)[0];
    var ddlRuleActionRuleActionTypeID = $('#ddlRuleActionRuleActionTypeID' + SelectedActionID)[0];
    var ddlRuleActionAttribID = $('#ddlRuleActionAttribID' + SelectedActionID)[0];
    var ddlRuleActionMultiAttribStateID = $('#ddlRuleActionMultiAttribStateID' + SelectedActionID)[0];
    var ddlRuleActionCommandTypeID = $('#ddlRuleActionCommandTypeID' + SelectedActionID)[0];
    var txtRuleActionCommandParams = $('#txtRuleActionCommandParams' + SelectedActionID)[0];
    var ddlRuleActionValueInteger = $('#txtRuleActionValueInteger' + SelectedActionID)[0];
    var ddlRuleActionValueDecimal = $('#txtRuleActionValueDecimal' + SelectedActionID)[0];
    var ddlRuleActionValueVarchar = $('#txtRuleActionValueVarchar' + SelectedActionID)[0];

    if (ddlRuleActionRuleActionTypeID.selectedIndex == 0) {
        msg = "§§MSG/SELECT_ACTION";
        item = ddlRuleActionRuleActionTypeID;
    }
    else if (ddlRuleActionDeviceID.selectedIndex == 0) {
        msg = "§§MSG/SELECT_DEV";
        item = ddlRuleActionDeviceID;
    }
    else if (typeof ddlRuleActionAttribID != 'undefined' &&
        ddlRuleActionAttribID.selectedIndex == 0) {
        msg = "§§MSG/SELECT_ATTR";
        item = ddlRuleActionAttribID;
    }
    else if (typeof ddlRuleActionMultiAttribStateID != 'undefined' &&
        ddlRuleActionMultiAttribStateID.selectedIndex == 0) {
        msg = "§§MSG/SELECT_STATE";
        item = ddlRuleActionMultiAttribStateID;
    }
    else if (typeof ddlRuleActionCommandTypeID != 'undefined' &&
        ddlRuleActionCommandTypeID.selectedIndex == 0) {
        msg = "§§MSG/SELECT_COMMAND";
        item = ddlRuleActionCommandTypeID;
    }
    else if (typeof txtRuleActionVarcharValue != 'undefined' &&
        txtRuleActionVarcharValue.value.length == 0) {
        msg = "§§MSG/SELECT_TEXT";
        item = txtRuleActionVarcharValue;
    }
    else if (typeof txtRuleActionIntValue != 'undefined' &&
        !isInt(txtRuleActionIntValue.value)) {
        msg = "§§MSG/SELECT_INT";
        item = txtRuleActionIntValue;
    }
    else if (typeof txtRuleActionDecimalValue != 'undefined' &&
        !isFloat(txtRuleActionDecimalValue.value)) {
        msg = "§§MSG/SELECT_DECIMAL";
        item = txtRuleActionDecimalValue;
    }

    if (msg != "") {
        bootbox.alert(msg, function (result) { setTimeout(function () { item.focus() }, 100); });
        return false;
    }

    return true;
}

function actionUpdate(result) {

    if (result != -1) {
        ruleDetailsGet();
        $.alert(msgDataUpdated, { type: 'success' });
    }
    else
        $.alert(msgDataUpdateError);
}

function updateAction(SelectedActionID) {

    var params;
    var ddlRuleActionDeviceID = $('#ddlRuleActionDeviceID' + SelectedActionID)[0];
    var ddlRuleActionRuleActionTypeID = $('#ddlRuleActionRuleActionTypeID' + SelectedActionID)[0];
    var ddlRuleActionAttribID = $('#ddlRuleActionAttribID' + SelectedActionID)[0];
    var ddlRuleActionMultiAttribStateID = $('#ddlRuleActionMultiAttribStateID' + SelectedActionID)[0];
    var ddlRuleActionCommandTypeID = $('#ddlRuleActionCommandTypeID' + SelectedActionID)[0];
    var txtRuleActionCommandParams = $('#txtRuleActionCommandParams' + SelectedActionID)[0];
    var ddlRuleActionValueInteger = $('#txtRuleActionValueInteger' + SelectedActionID)[0];
    var ddlRuleActionValueDecimal = $('#txtRuleActionValueDecimal' + SelectedActionID)[0];
    var ddlRuleActionValueVarchar = $('#txtRuleActionValueVarchar' + SelectedActionID)[0];

    params = {
        RuleActionRuleID: selectedID(),
        RuleActionDeviceID: ddlRuleActionDeviceID.value,
        RuleActionID: SelectedActionID,
        RuleActionRuleActionTypeID: ddlRuleActionRuleActionTypeID
    };

    if (typeof ddlRuleActionDeviceID != 'undefined')
        params.RuleActionDeviceID = ddlRuleActionDeviceID.value;
    if (typeof ddlRuleActionRuleActionTypeID != 'undefined')
        params.RuleActionRuleActionTypeID = ddlRuleActionRuleActionTypeID.value;
    if (typeof ddlRuleActionAttribID != 'undefined')
        params.RuleActionAttribID = ddlRuleActionAttribID.value;
    if (typeof ddlRuleActionMultiAttribStateID != 'undefined')
        params.RuleActionMultiAttribStateID = ddlRuleActionMultiAttribStateID.value;
    if (typeof ddlRuleActionCommandTypeID != 'undefined')
        params.RuleActionCommandTypeID = ddlRuleActionCommandTypeID.value;
    if (typeof txtRuleActionCommandParams != 'undefined')
        params.RuleActionCommandParams = txtRuleActionCommandParams.value;
    if (typeof ddlRuleActionValueInteger != 'undefined')
        params.RuleActionValueInteger = ddlRuleActionValueInteger.value;
    if (typeof ddlRuleActionValueDecimal != 'undefined')
        params.RuleActionValueDecimal = ddlRuleActionValueDecimal.value;
    if (typeof ddlRuleActionValueVarchar != 'undefined')
        params.RuleActionValueVarchar = ddlRuleActionValueVarchar.value;

    _api("GetIntObj", "RuleAction", "RuleActionUpd", params, actionUpdate);
}

function conditionUpdate(result) {

    if (result != -1) {
        ruleDetailsGet();
        $.alert(msgDataUpdated, { type: 'success' });
    }
    else
        $.alert(msgDataUpdateError);
}

function updateCondition(SelectedConditionID) {

    var params;
    var ddlRuleConditionDeviceID = $('#ddlRuleConditionDeviceID' + SelectedConditionID)[0];
    var ddlRuleConditionAttribID = $('#ddlRuleConditionAttribID' + SelectedConditionID)[0];
    var ddlRuleConditionRuleConditionTypeID = $('#ddlRuleConditionRuleConditionTypeID' + SelectedConditionID)[0];
    var ddlRuleConditionMultiAttribStateID = $('#ddlRuleConditionMultiAttribStateID' + SelectedConditionID)[0];
    var txtRuleConditionVarcharValue = $('#txtRuleConditionVarcharValue' + SelectedConditionID)[0];
    var txtRuleConditionIntValue = $('#txtRuleConditionIntValue' + SelectedConditionID)[0];
    var txtRuleConditionIntMin = $('#txtRuleConditionIntMin' + SelectedConditionID)[0];
    var txtRuleConditionIntMax = $('#txtRuleConditionIntMax' + SelectedConditionID)[0];
    var txtRuleConditionDecimalValue = $('#txtRuleConditionDecimalValue' + SelectedConditionID)[0];
    var txtRuleConditionDecimalMin = $('#txtRuleConditionDecimalMin' + SelectedConditionID)[0];
    var txtRuleConditionDecimalMax = $('#txtRuleConditionDecimalMax' + SelectedConditionID)[0];

    params = {
        RuleConditionRuleID: selectedID(),
        RuleConditionDeviceID: ddlRuleConditionDeviceID.value,
        RuleConditionID: SelectedConditionID,
        RuleConditionAttribID: ddlRuleConditionAttribID.value,
        RuleConditionRuleConditionTypeID: ddlRuleConditionRuleConditionTypeID.value
    };

    if (typeof ddlRuleConditionMultiAttribStateID != 'undefined')
        params.RuleConditionMultiAttribStateID = ddlRuleConditionMultiAttribStateID.value;
    if (typeof txtRuleConditionVarcharValue != 'undefined')
        params.RuleConditionVarcharValue = txtRuleConditionVarcharValue.value;
    if (typeof txtRuleConditionIntValue != 'undefined')
        params.RuleConditionIntValue = txtRuleConditionIntValue.value;
    if (typeof txtRuleConditionIntMin != 'undefined')
        params.RuleConditionIntMin = txtRuleConditionIntMin.value;
    if (typeof txtRuleConditionIntMax != 'undefined')
        params.RuleConditionIntMax = txtRuleConditionIntMax.value;
    if (typeof txtRuleConditionDecimalValue != 'undefined')
        params.RuleConditionDecimalValue = txtRuleConditionDecimalValue.value;
    if (typeof txtRuleConditionDecimalMin != 'undefined')
        params.RuleConditionDecimalMin = txtRuleConditionDecimalMin.value;
    if (typeof txtRuleConditionDecimalMax != 'undefined')
        params.RuleConditionDecimalMax = txtRuleConditionDecimalMax.value;

    _api("GetIntObj", "RuleCondition", "RuleConditionUpd", params, conditionUpdate);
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

function onSiteSearch() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchText,
        callback: function (result) {
            result != null ? $("#searchSiteText_Reset").css("display", "inline") : $("#searchSiteText_Reset").css("display", "none");
            searchSiteText = result;
            pagingPageNumber = 0;
            getNextPage();
        }
    });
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
    $.each(items, function (index, value) {
        var currSite = sites.find(element => element.SiteID == value.RuleSiteID);
        value.SiteName = currSite.SiteName;
    });
    if (typeof result[0] == "undefined")
        updatePagingCustom(0, 0, items, onSelectionChanged, buildVmEval);
    else
        updatePagingCustom(result[0].TotalCount, result[0].TotalPages, items, onSelectionChanged, buildVmEval);
}

function getNextPage() {
    pagingPageNumber++;
    _api("GetList", "Rule", "RuleGet", "0/0" + "/" + pagingPageNumber + "/" + pagingPageSize + "/" + searchText, getItem);
}

function getPrevPage() {
    pagingPageNumber--;
    _api("GetList", "Rule", "RuleGet", "0/0" + "/" + pagingPageNumber + "/" + pagingPageSize + "/" + searchText, getItem);
}

function emptyCondition() {
    return {
        RuleConditionID: 0,
        RuleConditionDeviceID: 0,
        RuleConditionAttribID: 0,
        RuleConditionRuleConditionTypeID: 0,
        RuleConditionMultiAttribStateID: 0,
        RuleConditionVarcharValue: '',
        RuleConditionIntValue: '',
        RuleConditionIntMin: '',
        RuleConditionIntMax: '',
        RuleConditionDecimalValue: '',
        RuleConditionDecimalMin: '',
        RuleConditionDecimalMax: ''
    };
}

function emptyAction() {
    return {
        RuleActionID: 0,
        RuleActionRuleID: 0,
        RuleActionDeviceID: 0,
        RuleActionRuleActionTypeID: 0,
        RuleActionAttribID: 0,
        RuleActionMultiAttribStateID: 0,
        RuleActionCommandTypeID: 0,
        RuleActionCommandParams: '',
        RuleActionValueInteger: '',
        RuleActionValueDecimal: '',
        RuleActionValueVarchar: ''
    };
}

function getCondition(result) {

    conditions = result;
    conditions.push(emptyCondition());
    ko.mapping.fromJS(conditions, {}, conditionsViewModel.conditions);
    setTimeout(function () { $("#actionTable").tableHeadFixer(); }, 100);
   
}



function getAction(result) {
    ruleactions = result;
    ruleactions.push(emptyAction());

    // actionsViewModel.actions(ko.observableArray(actions));
    ko.mapping.fromJS(ruleactions, {}, actionsViewModel.actions);
    setTimeout(function () { $("#conditionTable").tableHeadFixer(); }, 100);
    
}

function ruleDetailsGet() {

    loadingDetails = true;
    _api("GetList", "Device", "DeviceGet", "0/0/" + pagingViewModel.selectedSiteID() + "/0/0/0/0/NULL/NULL/NULL/0/0", getDevice);

}

function ConditionsViewModel() {

    var self = this;
    self.MultiAttribState = ko.observableArray(attribStates);
    self.RuleConditionType = ko.observableArray(conditionTypes);
    self.Attrib = ko.observableArray(attribs);

    self.DataTypeID = function (attribID) {
        if (typeof attribID == "undefined")
            return null;

        return attribs.filter(function (x) { return x.AttribID == attribID; })[0].ValueTypeDataTypeID;
    };

    self.AttribByDeviceID = function (deviceID) {

        if (typeof deviceID == "undefined")
            return null;

        return ko.utils.arrayFilter(this.Attrib(), function (x) {
            modelID = devices.filter(function (x) { return x.DeviceID == deviceID; })[0].DeviceDeviceModelID;
            return (x.DeviceModelID === modelID);
        });
    };

    self.MultiAttribStateByAttribID = function (attribID) {

        if (typeof attribID == "undefined")
            return null;

        return ko.utils.arrayFilter(this.MultiAttribState(), function (x) {
            multiAttribID = attribs.filter(function (x) { return x.AttribID == attribID; })[0].AttribMultiAttribID;
            return (x.MultiAttribStateMultiAttribID === multiAttribID);
        });
    };

    self.RuleConditionTypeByAttribID = function (attribID) {
        if (typeof attribID == "undefined")
            return null;

        return ko.utils.arrayFilter(this.RuleConditionType(), function (x) {
            dataTypeID = attribs.filter(function (x) { return x.AttribID == attribID; })[0].ValueTypeDataTypeID;
            return (x.RuleConditionTypeDataTypeID === dataTypeID);
        });
    };

    self.conditions = ko.observableArray([]);

    self.selected = ko.observable();
    self.selectedIndex = ko.observable();
    self.select = function (index, item) {
        self.selected(item);
        self.selectedIndex(index);
    };

    return self;
}

$(document).on('change', "#conditionTable", function () {
    if (!loadingDetails && typeof conditionsViewModel.selectedIndex() != "undefined") {
        var RuleConditionID = conditionsViewModel.conditions()[conditionsViewModel.selectedIndex()].RuleConditionID();
        $('#imgAddCondition' + RuleConditionID)[0].style.visibility = "visible";
        $('#divRuleConditionID' + RuleConditionID)[0].innerHTML = "<span style='color:red'>" + (RuleConditionID > 0 ? RuleConditionID + '*' : '') + "</span>";
    }
});

$(document).on('change', "#actionTable", function () {
    if (!loadingDetails && typeof actionsViewModel.selectedIndex() != "undefined") {
        var RuleActionID = actionsViewModel.actions()[actionsViewModel.selectedIndex()].RuleActionID();
        $('#imgAddAction' + RuleActionID)[0].style.visibility = "visible";
        $('#divRuleActionID' + RuleActionID)[0].innerHTML = "<span style='color:red'>" + (RuleActionID > 0 ? RuleActionID + '*' : '+') + "</span>";
    }
});

function ActionsViewModel() {
    var self = this;
    self.actions = ko.observableArray([]);
    self.ruleActionType = ko.observableArray([
        { RuleActionTypeID: "1", RuleActionName: "Assegna attributo" },
        { RuleActionTypeID: "2", RuleActionName: "Esegui comando" }
    ]);
    self.selected = ko.observable();
    self.selectedIndex = ko.observable();
    self.select = function (index, item) {
        self.selected(item);
        self.selectedIndex(index);
    };
    return self;
}

function updatePagingCustom(totalCount, totalPages, data, selectionChanged, buildVmEval) {
    pagingTotalCount = totalCount;
    pagingTotalPages = totalPages;
    pagingOnselectionChanged = selectionChanged;

    if (!pagingInitDone) {
        pagingData = data;
        pagingViewModel = buildPagingViewModel(data, buildVmEval);
        conditionsViewModel = new ConditionsViewModel();
        actionsViewModel = new ActionsViewModel();
        pagingViewModel.selectedSiteID = ko.observable();
        var viewModel = {
            paging: pagingViewModel,
            condition: conditionsViewModel,
            action: actionsViewModel
        };

        ko.applyBindings(viewModel, $("#tblRule")[0]);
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

function getDevice(result) {
    devices = result;
    ko.mapping.fromJS(devices, {}, pagingViewModel.Device);
    _api("GetList", "RuleCondition", "RuleConditionGet", "0/" + selectedID(), getCondition);
    _api("GetList", "RuleAction", "RuleActionGet", "0/" + selectedID(), getAction);

    $(document).ajaxStop(function () {
        $(this).unbind("ajaxStop");
        loadingDetails = false;
    });
}

function getAttrib(result) {
    attribs = result.filter(function (x) { return x.ValueTypeDataTypeID != dateTimeDataTypeID; });
}

function getConditionType(result) {
    conditionTypes = result;
}

function getCommandType(result) {
    commandTypes = result;
}

function getState(result) {
    attribStates = result;
}

function getSite(result) {
    sites = arrayObjDistinct(result, function (x) { return x.SiteID; });
}

function dataGet() {

    _api("GetList", "AttribAssign", "AttribAssignDeviceModelGet", "0/0", getAttrib);
    _api("GetList", "RuleConditionType", "RuleConditionTypeGet", "0/0", getConditionType);
    _api("GetList", "CommandType", "CommandTypeGet", "0/0/0/NULL", getCommandType);
    _api("GetList", "MultiAttribState", "MultiAttribStateGet", "0/0/0/0/0/NULL/NULL", getState);
    _api("GetList", "Site", "SiteInfoGet", "0", getSite);
}

$(document).ready(function () {
    //if (_currentSiteID() == -1)
    //document.location = "Default.aspx";
    dataGet();

    $(document).ajaxStop(function () {
        $(this).unbind("ajaxStop");
        buildVmEval = "self.CommandType = ko.observableArray(" + JSON.stringify(commandTypes) + ");" +
            "self.Site = ko.observableArray(" + JSON.stringify(sites) + ");" +
            "self.Device = ko.observableArray(" + JSON.stringify(devices) + ");";

        pagingPageSize = pageSize;
        getNextPage();
        setDefaultFocus();

    });
});
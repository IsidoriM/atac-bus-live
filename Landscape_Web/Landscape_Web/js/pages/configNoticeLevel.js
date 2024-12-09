var items;
var pageSize = 14;
var notifyactions;
var buildVmEval;
var allLocations, notifyLevels, notifyGroups;

document.getElementById("paging-control").innerHTML = pagingControlStr;

function itemUpd(result) {

    if (result > 0)
        $.alert(msgDataUpdated, { type: 'success' });
    else
        $.alert(msgDataUpdateError);

    pagingPageNumber--;
    getNextPage();
}

function selectedID() {
    var item = pagingViewModel.selected();
    if (item == null) return null;
    return typeof item.UserID == "function" ? item.NotifyLevelID() : item.NotifyLevelID;
}

function setDefaultFocus() {
    setTimeout(function () { $("#txtNotifyLevelName")[0].focus() }, 100);
}

function setNewItemMode() {
    pagingViewModel.select(-1, null);
    pagingViewModel.groups([]);
    pagingViewModel.levelLocations([]);

    $("#txtNotifyLevelName")[0].value = "";
    $("#txtNotifyLevelDescr")[0].value = "";
    $("#btnNew")[0].style.visibility = "hidden";
    $("#btnConfirm")[0].value = "Crea";
    $("#btnDelete")[0].className = "formButtonDisabled";
    $("input[name='chkAction']:checkbox").prop('checked', false);
    setDefaultFocus();
}

function levelLocationsGet() {
    var levelLocationIds = [];
    var allLocationsArray = [];
    var levelLocations = [];

    // array con tutte le ubicazioni (del tenant corrente)
    allLocationsArray = JSON.parse(JSON.stringify(allLocations));

    // trasformo la stringa dell'elenco delle ubicazioni associate al livello in un array
    levelLocationIds = pagingViewModel.selected().LevelLocations.split(",").map(function (x) { return x.trim() | 0; });

    pagingViewModel.levelLocations(levelLocationIds);
}

function onSelectionChanged() {
    if (selectedID() != null) {
        $("#btnNew")[0].style.visibility = "visible";
        $("#btnConfirm")[0].value = "Salva";
        $("#btnDelete")[0].className = "formButton";
        actionLevelGet(selectedID());
        levelLocationsGet();
    }
}

function btnOnNew() {
    setNewItemMode();
}

function updateItem() {
    var levelGroups = pagingViewModel.groups().filter(function (x) { return x.NotifyGroupID > 0 });
    var levelLocations = pagingViewModel.levelLocations().filter(function (x) { return x > 0 })

    $.each(levelGroups, function (rindex, item) {
        item.ActionIds = item.GroupActions().filter(function (x) { return x.ActionChecked() }).map(function (x) { return x.NotifyActionID; });
    });

    _api("GetIntObj", "NotifyLevel", "NotifyLevelUpd", {
        NotifyLevelID: selectedID(),
        NotifyLevelName: $("#txtNotifyLevelName")[0].value,
        NotifyLevelDescr: $("#txtNotifyLevelDescr")[0].value,
        Groups: levelGroups,
        LocationsLevel: levelLocations
    }, itemUpd);
}

function btnOnConfirm() {
    var seen = {};
    var msg = "", item;
    var levelGroups = pagingViewModel.groups().filter(function (x) { return x.NotifyGroupID > 0 });
    var hasDuplicates = levelGroups.some(function (x) {
        return seen.hasOwnProperty(x.NotifyGroupID)
            || (seen[x.NotifyGroupID] = false);
    });

    if ($("#txtNotifyLevelName")[0].value == "") {
        msg = "§§MSG/SELECT_NAME";
        item = $("#txtNotifyLevelName")[0];
    }
    else if (hasDuplicates) {
        msg = "§§MSG/DUPL_GROUPS";
        item = $("#txtNotifyLevelName")[0];
    }

    if (msg != "")
        bootbox.alert(msg, function (result) { setTimeout(function () { item.focus() }, 100); });
    else
        updateItem();
}

function btnOnDelete() {
    bootbox.confirm(msgItemDeleteConfirm, function (result) {
        if (result)
            _api("GetInt", "NotifyLevel", "NotifyLevelDel", selectedID(), itemUpd);
    });
}

function getItem(result) {
    $("#tblData")[0].style.visibility = "visible";
    $("#tdPaging")[0].style.visibility = "visible";
    $("#divEmpty")[0].style.visibility = "collapse";

    items = result;

    if (typeof result[0] == "undefined")
        updatePagingCustom(0, 0, items, onSelectionChanged, buildVmEval);
    else {
        if (pagingPageNumber > result[0].TotalPages)
            pagingPageNumber--;

        updatePagingCustom(result[0].TotalCount, result[0].TotalPages, items, onSelectionChanged, buildVmEval);
    }
}

function setFirstItem() {
    pagingViewModel.select(0, pagingViewModel.items[0]);
}

function getNextPage() {
    pagingPageNumber++;
    _api("GetList", "NotifyLevel", "NotifyLevelGet", pagingPageNumber + "/" + pagingPageSize, getItem);
}

function getPrevPage() {
    pagingPageNumber--;
    _api("GetList", "NotifyLevel", "NotifyLevelGet", pagingPageNumber + "/" + pagingPageSize, getItem);
}

function getActions(result) {
    notifyactions = result;
}

function getLocation(result) {
    allLocations = result;
    allLocations.sort(function (a, b) {
        return a.SiteName.localeCompare(b.SiteName) ;
    });
}

function getGroup(result) {
    notifyGroups = result;
}

function getLevel(result) {
    notifyLevels = [];
    $.each(result, function (index, state) {
        notifyLevels.push({ text: state.NotifyLevelName, value: state.NotifyLevelID });
    });
}

function dataGet() {
    _api("getList", "NotifyLevel", "NotifyLevelGet", "0/0", getLevel);
    _api("getList", "NotifyAction", "NotifyActionGet", "", getActions);
    _api("getList", "Location", "LocationGet", "0/0/0/0/0/0/NULL", getLocation);
    _api("GetList", "NotifyGroup", "NotifyGroupGet", "0/0", getGroup);
}

function enabledActions(NotifyGroupID) {
    var groupActions = pagingViewModel.levelActions();
    var groupPresent = groupActions.filter(function (x) { return x.NotifyActionNotifyGroupID == NotifyGroupID }).length > 0;

    // nessun gruppo selezionato, nessuna azione
    if (!NotifyGroupID)
        return [];

    // se il gruppo selezionato è contenuto in almeno un'azione, allora mostro solo le azioni a lui associato
    // altrimenti mostro le azioni associate a nessun gruppo
    return JSON.parse(JSON.stringify(groupActions.filter(function (x) {
        return  (groupPresent && x.NotifyActionNotifyGroupID == NotifyGroupID) ||
                (!groupPresent  && x.NotifyActionNotifyGroupID == 0)
    })));
}

function getActionLevel(result) {
    var groupActionIds = [];
    
    var filteredGroupActions = [];

    if (result == -1)
        return;

    $.each(result, function (rindex, item) {

        // aggiungo GroupActions ad ogni gruppo clonandola dall'elenco di tutte le azioni
        item.GroupActions = enabledActions(item.NotifyGroupID);

        // trasformo la stringa dell'elenco delle azioni associate al gruppo in un array
        groupActionIds = item.Actions.split(",").map(function (x) { return x.trim() | 0; });

        // aggiungo ad ogni azione ActionChecked e la attivo se presente nelle azioni del gruppo
        item.GroupActions.map(function (x) {
            return x.ActionChecked = ko.observable(groupActionIds.indexOf(x.NotifyActionID) > -1);
        });

        item.GroupActions = ko.observableArray(item.GroupActions);
    });

    pagingViewModel.groups(result);
}

function actionLevelGet(userID) {
    _api("getList", "NotifylevelGroup", "NotifyLevelGroupGet", selectedID(), getActionLevel);
}

function emptyGroup() {
    var item = {};

    item.NotifyGroupID = 0;
    item.NotifyGroupName = "";
    item.GroupActions = ko.observableArray([]);
    return item;
}

var newGroup = null;

function addGroup() {
    var levelGroups = pagingViewModel.groups();
    newGroup = emptyGroup();
    levelGroups.push(newGroup);
    pagingViewModel.groups(levelGroups);
    setTimeout(function () { pagingViewModel.selectGroup(newGroup); $("#ddlNotifyGroup")[0].focus(); }, 100);
}

function updatePagingCustom(totalCount, totalPages, data, selectionChanged, buildVmEval) {
    pagingTotalCount = totalCount;
    pagingTotalPages = totalPages;
    pagingOnselectionChanged = selectionChanged;

    if (!pagingInitDone) {
        pagingData = data;
        pagingViewModel = buildPagingViewModel(data, buildVmEval);
        pagingViewModel.levelLocations = ko.observableArray([]);
        pagingViewModel.levelActions = ko.observableArray(notifyactions);
        pagingViewModel.notifyGroups = ko.observableArray(notifyGroups);
        pagingViewModel.groups = ko.observableArray([]);
        pagingViewModel.selectedGroup = ko.observable();
        pagingViewModel.selectGroup = function (item) {
            pagingViewModel.selectedGroup(item);
            pagingViewModel.selLevelActions(item.ActionIds);
            return true;
        };

        pagingViewModel.selLevelActions = ko.observableArray([]);
        pagingViewModel.locations = ko.observableArray(allLocations);
        pagingViewModel.groupName = function (item) {
            var grp = notifyGroups().filter(function (x) { return x.NotifyGroupID == item.NotifyGroupID });
            if (grp.length > 0)
                return grp[0].NotifyGroupName;
            else
                return "";
        };

        pagingViewModel.LocationFullName = function (item) {
            return item.SiteName + "\\" + item.LocationName;
        };

        pagingViewModel.actionNames = function (item) {
            return item.GroupActions().filter(function (x) { return x.ActionChecked() })
                   .map(function (x) { return x.NotifyActionName; }).join(", ");
        };

        pagingViewModel.actionChecked = function (item) {
            return self.selLevelActions().indexOf(item.NotifyActionID) > -1;;
        };

        pagingViewModel.onGroupConfirm = function (data, event) {
            return true;
        }

        pagingViewModel.onDelGroup = function (data, event) {
            var levelGroups = pagingViewModel.groups();
            levelGroups = levelGroups.filter(function (x) { return x != data });
            pagingViewModel.groups(levelGroups);
            return true;
        }

        var viewModel = {
            paging: pagingViewModel
        };

        ko.applyBindings(viewModel, $("#tblLevels")[0]);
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

$(document).on('change', "#ddlNotifyGroup", function (e) {
    var groups;
    var oldActions = [];
    var newGroupID = $(this).val();
    var groupActions;

    groups = pagingViewModel.groups();

    if (!newGroupID)
        return;

    // aggiorno le azioni assegnabili in base al nuovo gruppo selezionato

    $.each(groups, function (rindex, item) {

        if (pagingViewModel.selectedGroup() == item) {
            oldActions = item.GroupActions().filter(function (n) { return n.ActionChecked() });

            item.NotifyGroupID = newGroupID | 0;
            groupActions = enabledActions(item.NotifyGroupID);
            groupActions.map(function (x) {
                if (oldActions.filter(function (n) { return n.NotifyActionID == x.NotifyActionID }).length > 0)
                    return x.ActionChecked = ko.observable(true);
                else
                    return x.ActionChecked = ko.observable(false);
            });

            item.GroupActions(groupActions)
        }
    });

    pagingViewModel.groups(groups);

});

$(document).ready(function () {

    dataGet();

    // NOTA: il binding di chosen funziona grazie all'aggiungta di ko_chosen.js

    $(document).ajaxStop(function () {
        $(this).unbind("ajaxStop");
        pagingPageSize = pageSize;
        getNextPage();
        setDefaultFocus();

        $("#ddlLocations").chosen(
            {
                width: "100%",
                inherit_select_classes: true
            }
        ).change(function (e) {

        });

    });

});
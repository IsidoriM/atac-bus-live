var items;
var icons;
var buildVmEval;
var pageSize = 10;
var imgOk = false;
var searchTextNotifyGroupID = 0;
var searchTextNotifyGroupName = null;
var UserToUpdate = 0;
var UserUpdated = 0;
var NotifyTimeToUpdate = 0;
var NotifyTimeUpdated = 0;
var allNotifyTime = [];
var NotifyTimeUserGroups = [];
var strTime = "time";
var allUser = [];

//RDD search
var searchFilterDeafult = {
    "searchTextNotifyGroupID": 0,
    "searchTextNotifyGroupName": null,
};
function searchFilterDeafultReset(elem, param) {
    eval(param + "=" + searchFilterDeafult[param]);
    $(elem).css("display", "none");
    pagingPageNumber = 0;
    getNextPage();
}




function validateForm() {
    document.getElementById("paging-control");
}

function selectedID() {
    var item = pagingViewModel.selected();
    if (item == null) return null;
    return typeof item.NotifyGroupID == "function" ? item.NotifyGroupID() : item.NotifyGroupID;
}

function setDefaultFocus() {
    setTimeout(function () { $("#txtNotifyGroupName")[0].focus() }, 100);
}

function setNewItemMode() {
    pagingViewModel.select(-1, null);

    $("#txtNotifyGroupName")[0].value = "";
    $("#txtNotifyGroupDescr")[0].value = "";
    $("#td_ddlUser").html("");
    dataGetNotifyTime();
    getDataUser(allUser);
    $("#btnNew")[0].style.visibility = "hidden";
    $("#btnConfirm")[0].value = "§§BTN/CREATE";
    $("#btnDelete")[0].className = "formButtonDisabled orizontal_button";
    setDefaultFocus();
}
function btnOnNew() {
    setNewItemMode();
}



function itemDel(result) {
    ret = result;

    if (ret > 0) {
        $.alert(msgDataUpdated, { type: 'success' });
        setNewItemMode();
    }
    else
        bootbox.alert("§§MSG/DELETE") 
        //$.alert(msgDataUpdateError);

    pagingPageNumber--;
    getNextPage();
}

function itemUpd(result) {
    ret = result;

    if (ret > 0) {
        UserToUpdate = 0;
        UserUpdated = 0;
        NotifyTimeToUpdate = 0;
        NotifyTimeUpdated = 0;

        $.each(UserIDS, function (index, value) {
            var lCate = UserAll[value][strCategL];
            lCate.forEach(function (value2, index2) {
                if (value2[strCateg].checked)
                    NotifyCategoryToUpdate++;
            });
            var lGrou = NotifyBadge[value][strGroupL];
            lGrou.forEach(function (value2, index2) {
                if (value2[strGroup].checked) {
                    NotifyGroupToUpdate++;
                    var lTime = value2[strTimeL];
                    lTime.forEach(function (value3, index3) {
                        if (value3.checked)
                            NotifyTimeToUpdate++;
                    });
                }
            });
        });

        updateItemUser(ret);
    }
    else
        $.alert(msgDataUpdateError);

    $(document).ajaxStop(function () {
        $(this).unbind("ajaxStop");

        if ((UserUpdated == UserToUpdate) && (NotifyTimeUpdated == NotifyTimeToUpdate)) {
            $.alert(msgDataUpdated, { type: 'success' });
            setNewItemMode();
        }
        else
            $.alert(msgDataUpdateError);/* + "DEBUG" + UserUpdated+UserToUpdate+NotifyTimeUpdated+NotifyTimeToUpdate);*/

        setNewItemMode();
        pagingPageNumber--;
        getNextPage();
    });
}

function itemUpdUser(result) {
    ret = result;

    if (ret > 0) {
        UserUpdated++;
    }
}
function itemUpdNotifyTime(result) {
    ret = result;

    if (ret > 0) {
        NotifyTimeUpdated++;
    }
}

function onSelectionChanged() {
    if (selectedID() != null) {
        $("#btnNew")[0].style.visibility = "visible";
        $("#btnConfirm")[0].value = "§§BTN/SAVE";
        $("#btnDelete")[0].className = "formButton orizontal_button";
        getDataUser(allUser);
        dataGetUserGroup(selectedID());
        //dataGetNotifyTime();
    }
}

function updateItem_ALL() {
    var _NotifyUserGroups = [];
    var _NotifyUserGroups_NotifyTime = {}; 
    var users = $('#ddlUser option:selected');
    $("#btnConfirm")[0].className = "formButtonDisabled";
    $.each(users, function (index, value) {

        _NotifyUserGroups.push(value.value);
        var _notifyTime = [];
        var notifyTimeUser = NotifyTimeUserGroups[value.value];
        notifyTimeUser.forEach(function (value2, index2) {
            if (value2.checked) {
                _notifyTime.push(value2.NotifyTimeID);
            }
        });
        _NotifyUserGroups_NotifyTime[value.value] = _notifyTime;
    });

    _api("GetIntObj", "NotifyGroup", "NotifyGroupUpd", {
        NotifyGroupID: selectedID(),
        NotifyGroupName: $("#txtNotifyGroupName")[0].value,
        NotifyGroupDescr: $("#txtNotifyGroupDescr")[0].value,
      
        NotifyUserIDs: _NotifyUserGroups,
        NotifyUserGroups_NotifyTime: _NotifyUserGroups_NotifyTime,
    }, itemUpd_ALL);
}

function itemUpd_ALL(result) {
    ret = result;
    $("#btnConfirm")[0].className = "formButton";

    if (ret > 0) {
            $.alert(msgDataUpdated, { type: 'success' });
        
        //setNewItemMode();
        pagingPageNumber--;
        getNextPage();
    }
    else
        $.alert(msgDataUpdateError);
}

function btnOnConfirm() {
    var msg = "", item;

   
    //else if ($('#ddlNotifyTime_chosen .search-choice-close').length == 0) {
    //    msg = "§§MSG/SELECT_TIMESLOT";
    //    item = $("#ddlNotifyTime_chosen")[0];
    //}

    if (msg != "")
        bootbox.alert(msg, function (result) { setTimeout(function () { item.focus(); }, 100); });
    else
        updateItem_ALL();
}




function btnOnDelete() {
    bootbox.confirm(msgItemDeleteConfirm, function (result) {

        if (result)
            _api("GetInt", "NotifyGroup", "NotifyGroupDel", selectedID(), itemDel);
    });
}

function onSearchNotifyGroupID() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchTextNotifyGroupID == 0 ? "" : searchTextNotifyGroupID,
        callback: function (result) {
            result != null ? $("#searchTextNotifyGroupID_Reset").css("display", "inline") : $("#searchTextNotifyGroupID_Reset").css("display", "none");
            searchTextNotifyGroupID = result != null ? result : 0;
            pagingPageNumber = 0;
            getNextPage();
        }
    });
}

function onSearchNotifyGroupName() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchTextNotifyGroupName,
        callback: function (result) {
            result != null ? $("#searchTextNotifyGroupName_Reset").css("display", "inline") : $("#searchTextNotifyGroupName_Reset").css("display", "none");
            searchTextNotifyGroupName = result;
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
        updatePaging(0, 0, items, onSelectionChanged, buildVmEval);
    else {
        if (pagingPageNumber > result[0].TotalPages)
            pagingPageNumber--;

        updatePaging(result[0].TotalCount, result[0].TotalPages, items, onSelectionChanged, buildVmEval);
        $("[name='layout_paging']").addClass("orizontal");
    }
}

function getNextPage() {
    pagingPageNumber++;
    _api("GetList", "NotifyGroup", "NotifyGroupGet",pagingPageNumber + "/" + pagingPageSize, getItem);
}

function getPrevPage() {
    pagingPageNumber--;
    _api("GetList", "NotifyGroup", "NotifyGroupGet",  pagingPageNumber + "/" + pagingPageSize, getItem);
}

function getDataUserGroup(result) {
    if (result.length != 0) {
        var listUser = $('#ddlUser option');
        
        $.each(result, function (index, value) {
            $.each(listUser, function (index2, value2) {
                if (value2.value == value.NotifyUserID)
                    $(value2).prop({ defaultSelected: true });
                
            });
            _api("getList", "NotifyUserGroupTime", "NotifyUserGroupTimeGet", "0/" + value.NotifyUserGroupID + "/0/0", getDataGetNotifyTimeUserGroup(value.NotifyUserID));
        });
        $('#ddlUser').trigger("chosen:updated").change();;
    }
}

function dataGetUserGroup(GroupID) {

    _api("GetList", "NotifyUserGroup", "NotifyUserGroupGet", "0/0/" + GroupID + "/0/0", getDataUserGroup);

    //$("#td_ddlUser").html("");
    //var selectLocationID = $(sel).val();
    //if (selectLocationID != "") {
    //    _api("GetList", "User", "UserGet", "0/0/0/" + selectLocationID + "/0/1018/0/NULL/NULL/NULL/0/0", getDataGetUser);
    //    $("#btnMap").css("color", "lightgray");
    //}
    //else {
    //    $("#btnMap").css("color", "");
    //}
}



function getDataUser(result) {
    $("#td_ddlNotifyUserGroup").html('');
    $("#td_ddlNotifyUserGroup").append('<select class="\aawsz drop_up" multiple="true" style="display:none" id="ddlUser" data-placeholder="§§MSG/SELECT_USER"></select>');
    if (result.length == 0)
        $("#ddlUser").append('<option value="">§§MSG/NOT_USER</option>');
    else {
        allUser = result;
        var optGr = "";
        $.each(result, function (index, value) {
            
            optGr += '<option value="' + value.UserID + '">' + value.UserName + '</option>';
            var NotifyTimeGroupVal = [];

            $.each(allNotifyTime, function (index, value2) {
                var checkNotifyTime = { 'NotifyTimeID': value2.NotifyTimeID, 'NotifyTimeName': value2.NotifyTimeName, 'checked': false };
                NotifyTimeGroupVal.push(checkNotifyTime);
            });
            NotifyTimeUserGroups[value.UserID] = NotifyTimeGroupVal;
        });
        $("#ddlUser").append('<optGroup  >' + optGr + '</optGroup>');
        // $("#ddlNotifyAuthCategoryGroup").append('<optGroup label="' + locaName + '">' + optGr + '</optGroup>');
    }
        $("#ddlUser").chosen(
        {
                width: "100%",
                height: "100%",
            inherit_select_classes: true
            //include_group_label_in_selected: true,
            // width: "400px"
        }
    ).change(function (e) {
        //RDD Mi indica i value delle option selezionate
        //alert($(this).val());
        NotifyUserGroupIDs = $(this).val();
        $('#ddlUser_chosen .search-choice').tooltipster({
            animation: 'fade',
            //content: '<table><tr><td>Feriale</td><td><input name="chkNotifyTime" class="formCheckbox" type="checkbox" /></td></tr><tr><td>Feriale</td><td><input name="chkNotifyTime" class="formCheckbox" type="checkbox" /></td></tr></table>',
            contentAsHTML: true,
            delay: 200, interactive: true,
            theme: 'tooltipster-punk',
            functionBefore: tooltipNotifyTimeOpen($(this).val()),
            functionAfter: tooltipNotifyTimeClose,
            debug: false
        });
    });
    //RDD permette di selezionare tutte le option della option group cliccata
        $('#ddlUser_chosen').on('click', '.group-result', function () {
        // Get unselected items in this group
        var unselected = $(this).nextUntil('.group-result').not('.result-selected');
        if (unselected.length) {
            // Select all items in this group
            unselected.trigger('mouseup');
        } else {
            $(this).nextUntil('.group-result').each(function () {
                // Deselect all items in this group
                $('a.search-choice-close[data-option-array-index="' + $(this).data('option-array-index') + '"]').trigger('click');
            });
        }
        });
    
}


var getDataGetNotifyTimeUserGroup = function (UserGroupIDs) {
    return function (result) {
        $.each(result, function (index, value) {
            checkNotifyTime(UserGroupIDs, value.NotifyTimeID, true);
        });
    };
};


function getDataGetNotifyTime(result) {
    allNotifyTime = result;
}

function getDataGetNotifyUser(result) {
    allUser = result;
}


function dataGetNotifyTime() {
   // _api("getList", "NotifyTime", "NotifyTimeGet", "0/NULL/NULL/NULL/0/0", getDataGetNotifyTime);
    _api("getList", "NotifyTime", "NotifyTimeGet", "0/NULL/NULL/NULL/0/0", getDataGetNotifyTime);
}

function dataGetUser() {
    // _api("getList", "NotifyTime", "NotifyTimeGet", "0/NULL/NULL/NULL/0/0", getDataGetNotifyTime);
    _api("getList", "User", "UserGet", "0/0/1/0/0/NULL/NULL/NULL", getDataUser);
}


function checkNotifyTime(NotifyUserID, NotifyTimeID, checked) {
    //alert(NotifyGateGroupID + ' ' + NotifyTimeID);
    var t = NotifyTimeUserGroups[NotifyUserID];
    var NotifyTimes = $.grep(t, function (v) {
        return v.NotifyTimeID === NotifyTimeID;
    });
    NotifyTimes[0].checked = checked;
}
//var tooltipNotifyTimeOpen = function (NotifyGateGroupIDs) {
var tooltipNotifyTimeOpen = function (NotifyGroupUserIDs) {
   return function (instance, helper) {
        //alert(NotifyGateGroupID);
        var arrInd = $(instance.elementOrigin()).find('a').first().data("option-array-index");
        var NotifyUserGroupID = $('#ddlUser').find('optgroup, option').eq(arrInd).val();
        var tempInput = "";
        var NotifyTimeGroup = NotifyTimeUserGroups[NotifyUserGroupID];
        $.each(NotifyTimeGroup, function (index, value) {
            var checkInput = value.checked ? "checked" : "";
            tempInput += '<tr><td>' + value.NotifyTimeName + '</td><td><input name="chkNotifyTime_' + NotifyUserGroupID + '_' + value.NotifyTimeID + '" class="formCheckbox" type="checkbox" ' + checkInput + ' onclick="checkNotifyTime(' + NotifyUserGroupID + ',' + value.NotifyTimeID + ',this.checked)"/></td></tr>';
        });
        instance.content('<table id="tooltipNotifyUserGroup_' + NotifyUserGroupID + '">' + tempInput + '</table>');
    };
};

var tooltipNotifyTimeClose = function (NotifyGateGroupID) {
    return function (instance, helper) {
    };
};

$(document).ready(function () {

    dataGetNotifyTime();
    dataGetUser();
    $(document).ajaxStop(function () {
        $(this).unbind("ajaxStop");

        pagingPageSize = pageSize;
        getNextPage();
        setDefaultFocus();
    });
});
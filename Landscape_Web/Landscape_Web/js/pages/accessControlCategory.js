var items;
var icons;
var buildVmEval;
var pageSize = 8;
var imgOk = false;
var searchTextAcsCategoryID = 0;

var tenants = null;
var searchTextAcsCategoryName, searchTextCategoryTenant,
    searchTextAcsCategoryDateStart, searchTextAcsCategoryDateEnd,
    searchBoolAcsCategoryFreeAccess = null;


var stickyTable = null;
var loadPresetScheduled = false;
var presetFilter = null;

const nameFilterDB = 'TableColumns_AcsCategory';
const nameUniqueTable = 'AccessControlCategory1';

var allGateGroupList, allGateGroupList2 = [];
var allAcsTime = [];
var acsTimeGateGroup = [];
var acsGateGroupIDs = [];
var acsGroupToUpdate = 0;
var acsGroupUpdated = 0;
var acsTimeToUpdate = 0;
var acsTimeUpdated = 0;

//RDD search
var searchFilterDeafult = {
    "searchTextAcsCategoryID": 0,
    "searchTextAcsCategoryName": null,
    "searchTextAcsCategoryDateStart": null,
    "searchTextAcsCategoryDateEnd": null,
    "searchBoolAcsCategoryFreeAccess": null

};


// VARIABILE DI CONFIGUARZIONE
const filterConfig = [
    {
        field: "id",
        label: "§§TBL/ID",
        order: "AcsCategoryID",
        get filter_value() { return searchTextAcsCategoryID; },
        set filter_value(value) { return searchTextAcsCategoryID = value; },

        type: "number",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro ID: ${value}`)
    },
    {
        field: "name",
        label: "§§TBL/NAME",
        order: "AcsCategoryName",
        get filter_value() { return searchTextAcsCategoryName; },
        set filter_value(value) { return searchTextAcsCategoryName = value; },
        type: "text",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro Name: ${value}`)
    },

    {
        field: "tenant",
        label: "§§TBL/TENANT",
        order: "TenantName",
        get filter_value() { return searchTextCategoryTenant; },
        set filter_value(value) { return searchTextCategoryTenant = value; },

        type: "checkbox",

        include: true,
        get filterOptions() { return reduceSelect(tenants); },
        funzioneCallback: (value) => console.log(`Filtro TenantName: ${value}`)
    },

    {
        field: "access",
        label: "§§TBL/FREE_ACCESS",
        order: "AcsCategoryFreeAccess",
        get filter_value() { return searchBoolAcsCategoryFreeAccess; },
        set filter_value(value) { return searchBoolAcsCategoryFreeAccess = value; },
        type: "boolean",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro Free Access: ${value}`)
    },
    {
        field: "startDate",
        label: "§§TBL/DATE_START",
        order: "AcsCategoryDateStart",
        get filter_value() { return searchTextAcsCategoryDateStart; },
        set filter_value(value) { return searchTextAcsCategoryDateStart = value; },

        type: "date",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro StartDate: ${value}`)
    },
    {
        field: "endDate",
        label: "§§TBL/DATE_END",
        order: "AcsCategoryDateEnd",
        get filter_value() { return searchTextAcsCategoryDateEnd; },
        set filter_value(value) { return searchTextAcsCategoryDateEnd = value; },

        type: "date",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro EndDate: ${value}`)
    },
];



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

function getParamsKeys() {
    var param = {};
    param["TBL/ID"] = "_INT_" + searchTextAcsCategoryID;
    param["TBL/NAME"] = searchTextAcsCategoryName;
    param["TBL/DATE_START"] = searchTextAcsCategoryDateStart == null ? null : "_DATE_" + searchTextAcsCategoryDateStart;
    param["TBL/DATE_END"] = searchTextAcsCategoryDateEnd == null ? null : "_DATE_" + searchTextAcsCategoryDateEnd;
    param["TBL/FREE_ACCESS"] = searchBoolAcsCategoryFreeAccess;
    return param;
}

function pdfExport() {

    if ($.cookie("defaultLocationID")) {
        bootbox.alert("La funzionalità è attivabile solo da pc desktop");
        return;
    }
    var param = getParamsKeys();

    window.open('AccessControlCategory.aspx?par=' + JSON.stringify(param) + '&format=pdf', '_blank');
}

function csvExport() {

    if ($.cookie("defaultLocationID")) {
        bootbox.alert("La funzionalità è attivabile solo da pc desktop");
        return;
    }

    var param = getParamsKeys();

    window.open('AccessControlCategory.aspx?par=' + JSON.stringify(param) + '&format=csv', '_blank');
}

function xlsExport() {

    if ($.cookie("defaultLocationID")) {
        bootbox.alert("La funzionalità è attivabile solo da pc desktop");
        return;
    }

    var param = getParamsKeys();

    window.open('AccessControlCategory.aspx?par=' + JSON.stringify(param) + '&format=xls', '_blank');
}

function selectedID() {
    var item = pagingViewModel.selected();
    if (item == null) return null;
    return typeof item.AcsCategoryID == "function" ? item.AcsCategoryID() : item.AcsCategoryID;
}

function setDefaultFocus() {
    setTimeout(function () { $("#txtAcsCategoryName")[0].focus(); }, 100);
}

function setNewItemMode() {
    pagingViewModel.select(-1, null);
    pagingViewModel.selectedAcsTenantID(undefined);

    $("#txtAcsCategoryName")[0].value = "";
    $("#txtAcsCategoryDateStart_Date")[0].value = "";
    $("#txtAcsCategoryDateEnd_Date")[0].value = "";
    $('#txtAcsCategoryDateStart_Time')[0].value = "";
    $('#txtAcsCategoryDateEnd_Time')[0].value = "";
    $('#txtAcsCategoryColor')[0].value = "";
    $('#chkFreeAccess').prop("checked", false);
    $("#td_ddlAcsAuthCategoryGroup").html("");
    //dataGetAcsTime();
    getDataGetAcsGateGroup();

    $("#btnNew")[0].style.visibility = "hidden";
    $("#btnConfirm")[0].value = "§§BTN/CREATE";
    $("#btnDelete")[0].className = "formButtonDisabled orizontal_button";
    setDefaultFocus();

    $("#divKeyOverlay").hide();

}
function btnOnNew() {
    setNewItemMode();
}

function updateItem() {
    
    _api("GetIntObj", "AcsCategory", "AcsCategoryUpd", {
        AcsCategoryID: selectedID(),
        AcsCategoryName: $("#txtAcsCategoryName")[0].value,
        AcsCategoryDateStart: $("#txtAcsCategoryDateStart_Date")[0].value + " " + $("#txtAcsCategoryDateStart_Time")[0].value,
        AcsCategoryDateEnd: $("#txtAcsCategoryDateEnd_Date")[0].value + " " + $("#txtAcsCategoryDateEnd_Time")[0].value,
        AcsCategoryColor: $("#txtAcsCategoryColor")[0].value,
        AcsCategoryFreeAccess: $("#chkFreeAccess").prop("checked") ? 1 : 0,
        Groups: acsGateGroupIDs,
        Times: itemUpdAcsGateGroupGetArrayObj()(),
        TenantID: pagingViewModel.selectedAcsTenantID()
    }, itemUpd);
}
function updateItemAcsGroup(categoryID) {
    $.each(acsGateGroupIDs, function (index, value) {
        _api("GetIntObj", "AcsAuthCategoryGroup", "AcsAuthCategoryGroupUpd", {
            AcsGateGroupID: value,
            AcsCategoryID: categoryID
        }, itemUpdAcsGateGroup(value));
    });
}

function itemDel(result) {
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

function itemUpd(result) {
    ret = result;

    if (result == -1)
        $.alert(msgDataUpdateError);


    if (result != -1) {
        $.alert(msgDataUpdated, { type: 'success' });
        setNewItemMode();
    }
    else
        $.alert(msgDataUpdateError);/* + "DEBUG" + deviceUpdated+deviceToUpdate+acsTimeUpdated+acsTimeToUpdate);*/

    setNewItemMode();
    pagingPageNumber--;
    getNextPage();
}

// SPENTA
var itemUpdAcsGateGroup = function (acsGateGroupID) {
    return function (result) {
        var ret = result;     

        if (ret > 0) {
            acsGroupUpdated++;
            var acsTimeSelect = acsTimeGateGroup[acsGateGroupID];
            $.each(acsTimeSelect, function (index, value) {
                if (value.checked) {
                   // console.log(ret + " " + value.AcsTimeID + " " + new Date());
                    _api("GetIntObj", "AcsTimeCategoryGroup", "AcsTimeCategoryGroupUpd", {
                        AcsAuthCategoryGroupID: ret,
                        AcsTimeID: value.AcsTimeID
                    }, itemUpdAcsTime);
                }
            });
        }
    };
};

var itemUpdAcsGateGroupGetArrayObj = function () {
    return function () {

        var tmp = [];
        //acsGateGroupIDs
        for (var i = 0; i < acsGateGroupIDs.length; i++) {
            var acsTimeSelect = acsTimeGateGroup[acsGateGroupIDs[i]];
            $.each(acsTimeSelect, function (index, value) {
                if (value.checked) {
                    tmp.push({
                        AcsGateGroupID: acsGateGroupIDs[i],
                        AcsTimeID: value.AcsTimeID
                    })
                }
            });
        }
        return tmp;
    };
};

function itemUpdAcsTime(result) {
    ret = result;

    if (ret > 0) {
        acsTimeUpdated++;
    }
}

function onSelectionChanged() {
    if (selectedID() != null) {
        $("#btnNew")[0].style.visibility = "visible";
        $("#btnConfirm")[0].value = "§§BTN/SAVE";
        $("#btnDelete")[0].className = "formButton orizontal_button";

        toogleButtons(true)


        if (pagingViewModel.selected().TenantID == 0)
            pagingViewModel.selectedAcsTenantID(undefined);
        else
            pagingViewModel.selectedAcsTenantID(pagingViewModel.selected().TenantID);

       // dataGetAcsTime();
        getDataGetAcsGateGroup()

        var cat = _.findWhere(items, { AcsCategoryID: selectedID() });
        if (cat.AcsCategoryDateStart != null && cat.AcsCategoryDateStart !='' ) {
            var ds = cat.AcsCategoryDateStart.split(" ");
            $("#txtAcsCategoryDateStart_Date")[0].value = ds[0];
            $("#txtAcsCategoryDateStart_Time")[0].value = ds[1];
        } else {
            $("#txtAcsCategoryDateStart_Date")[0].value = "";
            $("#txtAcsCategoryDateStart_Time")[0].value = "";
        }
        if (cat.AcsCategoryDateEnd != null && cat.AcsCategoryDateEnd != '') {
            var de = cat.AcsCategoryDateEnd.split(" ");
            $("#txtAcsCategoryDateEnd_Date")[0].value = de[0];
            $("#txtAcsCategoryDateEnd_Time")[0].value = de[1];
        } else {
            $("#txtAcsCategoryDateEnd_Date")[0].value = "";
            $("#txtAcsCategoryDateEnd_Time")[0].value = "";
        }


        $("#chkFreeAccess").prop("checked", cat.AcsCategoryFreeAccess);

        $("#txtAcsCategoryColor").spectrum("set", cat.AcsCategoryColor);

        $(document).ajaxStop(function () {
            $(this).unbind("ajaxStop");
            _api("getList", "AcsAuthCategoryGroup", "AcsAuthCategoryGroupGet", "0/0/" + selectedID() + "/0/0", getDataGetAcsAuthCategoryGroup);
        });
    }
}

function toogleButtons(check) {
    $("#btnConfirm").prop("disabled", check).toggleClass("formButtonDisabled", check);
    $("#btnDelete").prop("disabled", check).toggleClass("formButtonDisabled", check);
    $("#btnNew").prop("disabled", check).toggleClass("formButtonDisabled", check);
   
    if (!check)
        $("#divKeyOverlay").hide();
    else
        $("#divKeyOverlay").show();
}
function btnOnConfirm() {
    var msg = "", item;
    var dtS_C = $('#txtAcsCategoryColor')[0].value
    var dtS_N = $("#txtAcsCategoryName")[0].value;
    var dtS_D = $("#txtAcsCategoryDateStart_Date")[0].value;
    var dtS_T = $("#txtAcsCategoryDateStart_Time")[0].value;
    var dtE_D = $("#txtAcsCategoryDateEnd_Date")[0].value;
    var dtE_T = $("#txtAcsCategoryDateEnd_Time")[0].value;

    if ($("#lblTenantName")[0].value == "") {
        msg = "§§MSG/SELECT_TENANT";
        item = $("#lblTenantName")[0];
    } 
    else if (dtS_N == "") {
        msg = "§§MSG/ENTER_NAME";
        item = $("#txtAcsCategoryName")[0];
    }
    else if (dtS_C == "") {
        msg = "§§MSG/ENTER_COLOR";
        item = $("#txtAcsCategoryColor")[0];
    }
    else if (dtS_D != "" || dtS_T != "" || dtE_D != "" || dtE_T != "") {
        var S_D_Ok = false;
        var S_T_Ok = false;
        var E_D_Ok = false;
        var E_T_Ok = false;
        var patternDate = /^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((19|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((19|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((19|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$/;
        //var patternDate = "^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((19|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((19|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((19|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$";
        var patternTime = /^(?:2[0-3]|[01][0-9]):[0-5][0-9]$/;

       
        if (dtE_T != "") {
            if (!(patternTime.test(dtE_T))) {
                msg = "§§MSG/END_TIME_ERROR";
                item = $("#txtAcsCategoryDateEnd_Time")[0];
            } else
                E_T_Ok = true;
        }
        if (dtE_D != "") {
            if (!(patternDate.test(dtE_D))) {
                msg = "§§MSG/END_DATE_ERROR";
                item = $("#txtAcsCategoryDateEnd_Date")[0];
            } else
                E_D_Ok = true;
        }
        if (dtS_T != "") {
            if (!(patternTime.test(dtS_T))) {
                msg = "§§MSG/START_TIME_ERROR";
                item = $("#txtAcsCategoryDateStart_Time")[0];
            } else
                S_T_Ok = true;
        }
        if (dtS_D != "") {
            if (!(patternDate.test(dtS_D))) {
                msg = "§§MSG/START_DATE_ERROR";
                item = $("#txtAcsCategoryDateStart_Date")[0];
            } else
                S_D_Ok = true;
        }
        //RDD XOR
        if (!E_T_Ok != !E_D_Ok) {
            msg = "§§MSG/END_DATE_COMPL_ERROR";
            item = $("#txtAcsCategoryDateEnd_Date")[0];
        }
        if (!S_T_Ok != !S_D_Ok) {
            msg = "§§MSG/START_DATE_COMPL_ERROR";
            item = $("#txtAcsCategoryDateStart_Date")[0];
        }

        if (E_T_Ok && E_D_Ok && S_T_Ok && S_D_Ok) {
            var l_dtE_D = dtE_D.split("/");
            var l_dtE_T = dtE_T.split(":");
            var dEnd = new Date(l_dtE_D[2], l_dtE_D[1] - 1, l_dtE_D[0], l_dtE_T[0], l_dtE_T[1], 0, 0);
            var l_dtS_D = dtS_D.split("/");
            var l_dtS_T = dtS_T.split(":");
            var dStart = new Date(l_dtS_D[2], l_dtS_D[1] - 1, l_dtS_D[0], l_dtS_T[0], l_dtS_T[1], 0, 0);
            if (dEnd.getTime() <= dStart.getTime()) {
                msg = "§§MSG/DATE_START_END_ERROR";
                item = $("#txtAcsCategoryDateEnd_Date")[0];
            }
        }
    }
    else if ($('#ddlAcsAuthCategoryGroup_chosen .search-choice-close').length == 0) {
        msg = "§§MSG/SELECT_ZONE";
        item = $("#ddlAcsAuthCategoryGroup_chosen")[0];
    }

    if (msg != "")
        bootbox.alert(msg, function (result) { setTimeout(function () { item.focus(); }, 100); });
    else
        updateItem();
}

function btnOnDelete() {
    bootbox.confirm(msgItemDeleteConfirm, function (result) {

        if (result)
            _api("GetInt", "AcsCategory", "AcsCategoryDel", selectedID(), itemDel);
    });
}

function onSearchAcsCategoryID() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchTextAcsCategoryID == 0 ? "" : searchTextAcsCategoryID,
        callback: function (result) {
            result != null ? $("#searchTextAcsCategoryID_Reset").css("display", "inline") : $("#searchTextAcsCategoryID_Reset").css("display", "none");
            searchTextAcsCategoryID = result != null ? result : 0;
            pagingPageNumber = 0;
            getNextPage();
        }
    });
}

function onSearchAcsCategoryName() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchTextAcsCategoryName,
        callback: function (result) {
            result != null ? $("#searchTextAcsCategoryName_Reset").css("display", "inline") : $("#searchTextAcsCategoryName_Reset").css("display", "none");
            searchTextAcsCategoryName = result;
            pagingPageNumber = 0;
            getNextPage();
        }
    });
}

//function onSearchAcsCategoryDateStart() {
//    var temp = searchTextAcsCategoryDateStart != null ? moment(searchTextAcsCategoryDateStart, "MMDDYYYYHHmmss"): null;
//    bootbox.prompt({
//        title: msgItemFind,
//        inputType: 'date',
//        value: temp,
//        callback: function (result) {
//            result != null ? $("#searchTextAcsCategoryDateStart_Reset").css("display", "inline") : $("#searchTextAcsCategoryDateStart_Reset").css("display", "none");
//            var date = moment(result);
//            searchTextAcsCategoryDateStart = date.format("MMDDYYYYHHmmss");
//            pagingPageNumber = 0;
//            getNextPage();
//        }
//    });
//}

//function BootboxContent() {
//    var frm_str = '<form id="some-form">'
//        + '<div class="form-group">'
//        + '<label for="date">Date</label>'
//        + '<input id="date" class="date span2 form-control input-sm" size="16" placeholder="dd-mm-yy" type="text">'
//        + '</div>'
//        + '</form>';

//    var object = $('<div/>').html(frm_str).contents();

//    object.find('.date').datepicker({
//        format: 'yyyy-mm-dd',
//        autoclose: true
//    }).on('changeDate', function (ev) {
//        $(this).blur();
//        $(this).datepicker('hide');
//    });

//    return object
//}

//function onSearchAcsCategoryDateEnd() {
//    bootbox.dialog({
//        title: msgItemFind,
//        message: BootboxContent,
//        //value: searchTextAcsCategoryDateEnd,
//        buttons: {
//            main: {
//                label: 'Save',
//                className: 'btn-primary',

//                callback: function () {
//                    searchTextAcsCategoryDateEnd != null ? $("#searchTextAcsCategoryDateEnd_Reset").css("display", "inline") : $("#searchTextAcsCategoryDateEnd_Reset").css("display", "none");
//                    //searchTextAcsCategoryDateEnd = result;
//                    pagingPageNumber = 0;
//                    getNextPage();
//                }
//            }
//        }
//    //}).find("#date").datepicker({
//    //    style: "left: 52% !important; top: 25% !important;",
//    //    format: dateFormatNumericString,
//    //    language: datePickerLanguage,
//    //    autoclose: true,
//    //    todayHighlight: true,
//    //    //toggleActive: false
//    //}).on("changeDate", function (e) {

//    //    var date = e.date.format("MMddyyyyHHmmss");
//    //    searchTextAcsCategoryDateEnd = date;
     
//    });
    
//}


function onSearchAcsCategoryFreeAccess() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchBoolAcsCategoryFreeAccess,
        inputType: 'select',
        inputOptions: [{
            text: 'SI',
            value: 'true'
        },
        {
            text: 'No',
            value: 'false'
        }],
        callback: function (result) {
            result != null ? $("#searchBoolAcsCategoryFreeAccess_Reset").css("display", "inline") : $("#searchBoolAcsCategoryFreeAccess_Reset").css("display", "none");
            searchBoolAcsCategoryFreeAccess = result;
            pagingPageNumber = 0;
            getNextPage();
        }
    });
}

function onSearchAcsCategoryDateStart() {
    if (searchTextAcsCategoryDateStart != null) {
        $("#searchTextAcsCategoryDateStart_Reset").css("display", "inline");
        //$("#searchAcsUserStartWorkDate").css("display", "none");
    }
    else {
        $("searchTextAcsCategoryDateStart_Reset").css("display", "none");
        /* $("#searchAcsUserStartWorkDate").css("display", "inline");*/
    }
    pagingPageNumber = 0;
    getNextPage();
}

function onSearchAcsCategoryDateEnd() {

    if (searchAcsCategoryDateEnd != null) {
        $("#searchTextAcsCategoryDateEnd_Reset").css("display", "inline");

    }
    else {
        $("#searchTextAcsCategoryDateEnd_Reset").css("display", "none");

    }
    pagingPageNumber = 0;
    getNextPage();

}


// filter ID  => number
function onSearchAcsCategoryID(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="number" id="searchTextAcsCategoryID_Input"
                    value="${searchTextAcsCategoryID && searchTextAcsCategoryID !== 0 ? searchTextAcsCategoryID : ''}" 
                    class="form-control"/>
            </div>
        `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    let selectedValue = null;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextAcsCategoryID = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            },
            clear: {
                label: bootBox_Remove_All,
                className: "btn-danger",
                callback: function () {
                    clearAllFilter();
                }
            },
            confirm: {
                label: bootBox_Apply_One,
                className: "btn-primary",
                callback: function () {
                    let selectedValue = Number(document.getElementById("searchTextAcsCategoryID_Input").value);
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextAcsCategoryID = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextAcsCategoryID_Input");
        activeDragBootbox();
    });
}

// filter Name   => string
function onSearchAcsCategoryName(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="text" id="searchTextAcsCategoryName_Input" value="${searchTextAcsCategoryName || ''}" class="form-control"/>
            </div>
        `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    let selectedValue = null;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextAcsCategoryName = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            },
            clear: {
                label: bootBox_Remove_All,
                className: "btn-danger",
                callback: function () {
                    clearAllFilter();
                }
            },
            confirm: {
                label: bootBox_Apply_One,
                className: "btn-primary",
                callback: function () {
                    let selectedValue = document.getElementById("searchTextAcsCategoryName_Input").value;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextAcsCategoryName = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextAcsCategoryName_Input");
        activeDragBootbox();
    });
}


// filter Unità terr / Tenant  => checkBox
function onSearchAcsCategoryTenant(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div>
                <div id="checkboxContainerT" class="div-body-dialog-bootbox">
                    ${reduceSelect(tenants).map(x => `
                        <div class="check-dialog-bootbox">
                            <input type="checkbox" id="${x.value}" value="${x.value}" 
                            ${(searchTextCategoryTenant && searchTextCategoryTenant.includes(x.value)) ? "checked" : ""}>
                            <label for="${x.value}">${x.text}</label>
                        </div>
                    `).join('')}
                </div>
            </div>
        `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    let selectedValues = null;

                    stickyTable.managerValueFilter(selectedValues, th, "checkbox", reduceSelect(tenants));
                    searchTextCategoryTenant = selectedValues;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            },
            clear: {
                label: bootBox_Remove_All,
                className: "btn-danger",
                callback: function () {
                    clearAllFilter();
                }
            },
            confirm: {
                label: bootBox_Apply_One,
                className: "btn-primary",
                callback: function () {
                    let selectedValues = Array.from(document.querySelectorAll('#checkboxContainerT input:checked'))
                        .map(input => Number(input.value));

                    stickyTable.managerValueFilter(selectedValues, th, "checkbox", reduceSelect(tenants));
                    searchTextCategoryTenant = selectedValues;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            },
            selectAll: {
                label: bootBox_Select_All,
                className: "btn-secondary",
                callback: function () {
                    updateChecboxSelectAll("checkboxContainerT");
                    return false;
                }
            },
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("checkboxContainerT");
        $('#checkboxContainerT').click(function (e) {
            updateButtonSelectAll("checkboxContainerT");
        });
        activeDragBootbox();
    });
}


// filter Badge Active  => boolean
function onSearchAcsCategoryFreeAccess(th, name_column) {

    let class_danger = "btn btn-danger";
    let class_success = "btn btn-success";
    if (searchBoolAcsCategoryFreeAccess != null) {
        if (searchBoolAcsCategoryFreeAccess === true) {
            class_success += " active";
        } else if (searchBoolAcsCategoryFreeAccess === false) {
            class_danger += " active";
        }
    }




    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox" style="text-align: center;">
                <p style="font-weight: bold;">Ingresso Libero</p>
                <div class="bootbox-boolean-sticky">
                    <button id="btnActiveFalse" class="${class_danger}">
                        <img src="img/dashboard/access_ko.png" style="width: 30px;">
                    </button>
                    <button id="btnActiveTrue" class="${class_success}">
                        <img src="img/dashboard/access_ok.png" style="width: 30px;">
                    </button>
                </div>
            </div>
        `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    searchBoolAcsCategoryFreeAccess = null;
                    stickyTable.managerValueFilter(null, th,'boolean');
                    pagingPageNumber = 0;
                    getNextPage();
                }
            },
            clear: {
                label: bootBox_Remove_All,
                className: "btn-danger",
                callback: function () {
                    clearAllFilter();
                }
            },
            confirm: {
                label: bootBox_Apply_One,
                className: "btn-primary",
                callback: function () {
                    stickyTable.managerValueFilter(searchBoolAcsCategoryFreeAccess, th, 'boolean');
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {


        document.getElementById("btnActiveFalse").addEventListener("click", function () {
            searchBoolAcsCategoryFreeAccess = false;
            this.classList.add("active");
            document.getElementById("btnActiveTrue").classList.remove("active");
        });

        document.getElementById("btnActiveTrue").addEventListener("click", function () {
            searchBoolAcsCategoryFreeAccess = true;
            this.classList.add("active");
            document.getElementById("btnActiveFalse").classList.remove("active");
        });
        activeDragBootbox();
    });
}

// filter START Rapp   => date   searchTextAcsCategoryDateStart, searchTextAcsCategoryDateEnd,
function onSearchAcsCategoryDateStart(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="text" id="searchTextAcsCategoryDateStart_Input"
                    value="${searchTextAcsCategoryDateStart || ''}"  
                    placeholder="gg/MM/yyyy"
                    class="form-control"/>
            </div>
        `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    let selectedValue = null;
                    stickyTable.managerValueFilter(selectedValue, th, "date");
                    searchTextAcsCategoryDateStart = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            },
            clear: {
                label: bootBox_Remove_All,
                className: "btn-danger",
                callback: function () {
                    clearAllFilter();
                }
            },
            confirm: {
                label: bootBox_Apply_One,
                className: "btn-primary",
                callback: function () {
                    let selectedValue = document.getElementById("searchTextAcsCategoryDateStart_Input").value || null;
                    stickyTable.managerValueFilter(selectedValue, th, "date");
                    searchTextAcsCategoryDateStart = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        $("#searchTextAcsCategoryDateStart_Input").datepicker({
            format: dateFormatNumericString,
            language: datePickerLanguage,
            autoclose: true,
            todayHighlight: true,
            toggleActive: false
        });

        // Mostra il datepicker quando si clicca sull'input
        $("#searchTextAcsCategoryDateStart_Input").click(function () {
            $(this).datepicker("show");
        });

        attachFocusAndEnter("searchTextAcsCategoryDateStart_Input");
        activeDragBootbox();
    });
}

// filter END Rapp   => date  
function onSearchAcsCategoryDateEnd(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="text" id="searchTextAcsCategoryDateEnd_Input"
                    value="${searchTextAcsCategoryDateEnd || ''}"  
                    placeholder="gg/MM/yyyy"
                    class="form-control"/>
            </div>
        `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    let selectedValue = null;
                    stickyTable.managerValueFilter(selectedValue, th, "date");
                    searchTextAcsCategoryDateEnd = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            },
            clear: {
                label: bootBox_Remove_All,
                className: "btn-danger",
                callback: function () {
                    clearAllFilter();
                }
            },
            confirm: {
                label: bootBox_Apply_One,
                className: "btn-primary",
                callback: function () {
                    let selectedValue = document.getElementById("searchTextAcsCategoryDateEnd_Input").value || null;
                    stickyTable.managerValueFilter(selectedValue, th, "date");
                    searchTextAcsCategoryDateEnd = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        $("#searchTextAcsCategoryDateEnd_Input").datepicker({
            format: dateFormatNumericString,
            language: datePickerLanguage,
            autoclose: true,
            todayHighlight: true,
            toggleActive: false
        });

        // Mostra il datepicker quando si clicca sull'input
        $("#searchTextAcsCategoryDateEnd_Input").click(function () {
            $(this).datepicker("show");
        });

        // Imposta subito il focus sull'input
        attachFocusAndEnter("searchTextAcsCategoryDateEnd_Input");
        activeDragBootbox();
    });
}



/*  Funzioni per attachFocus */
function attachFocusAndEnter(elementId) {
    const element = document.getElementById(elementId);
    if (!element) return;

    // Imposta il focus sull'elemento
    element.focus();

    // Aggiunge un listener per il keydown
    element.onkeydown = function (e) {
        if (e.key === 'Enter') { // Simula il click sul pulsante "Applica" 
            let confirmButton = document.querySelector(".bootbox .btn-primary"); // Trova il pulsante OK 
            if (confirmButton) {
                confirmButton.click();
            }
        }
    }
}



// Api lookup Tenant 
function dataGetAcsCategoryTenant() {
    tenants = _vars.Tenants;
}
 

/*  Funzioni che mappano le liste per select e checbox */
function reduceSelect(type) {
    return tenants.map(tenant => ({
        text: tenant.TenantName,
        value: tenant.TenantID
    }));
}


// Clear All filter
function clearAllFilter() {

    stickyTable.resetAllFilter(filterConfig, 'category')
    pagingPageNumber = 0;
    getNextPage();
}

function getItem(result) {

    if (result.List.length == 0) {
        if (searchTextAcsCategoryID != null || searchTextAcsCategoryName != null)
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
        $("#divTotale")[0].style.visibility = "visible";

        /*  AGGIUNGE INPUT NUMBER PER CONTATORE  */

        var targetElement = document.getElementById("numRecTotale");

        if (targetElement && !document.getElementById("inputNumRecTotale")) {
            // Crea l'input text
            var inputElement = document.createElement("input");
            inputElement.id = 'inputNumRecTotale'
            inputElement.type = "number";
            inputElement.className = "formInput";
            inputElement.style.width = '50px';
            inputElement.value = result.List.length; // Usa la variabile di ambiente
            inputElement.onchange = newGet;

            // Inserisci l'input PRIMA di numRecTotale
            targetElement.parentNode.insertBefore(inputElement, targetElement);
        }

        $("#numRecTotale").text("/" + result._TotalCount);
        //$("#numRecTotale").text(result.length + "/" + result[0]._TotalCount);
    }

    items = result.List;

    $.each(items, function (index, value) {
        value['AcsCategoryFreeAccessImg'] = formatBooleanImgSrc(value.AcsCategoryFreeAccess);      
    });


    if (typeof result.List == "undefined")
        updatePaging(0, 0, items, onSelectionChanged, buildVmEval);
    else {
        if (pagingPageNumber > result._TotalCount)
            pagingPageNumber--;

        updatePaging(result._TotalCount, result._TotalPages, items, onSelectionChanged, buildVmEval);
        $("[name='layout_paging']").addClass("orizontal");
    }
}

function getNextPage() {
    pagingPageNumber++;
    // AcsCategoryFilterGet

    var obj = mappingCategoryForSearch()
    _api("GetObjObj", "AcsCategory", "AcsCategoryFilterGet", obj, getItem);

   // _api("GetList", "AcsCategory", "AcsCategoryGet", searchTextAcsCategoryID + "/" + searchTextAcsCategoryName + "/" + searchTextAcsCategoryDateStart + "/" + searchTextAcsCategoryDateEnd + "/" + searchBoolAcsCategoryFreeAccess + "/"  + pagingPageNumber + "/" + pagingPageSize, getItem);
}

function getPrevPage() {
    pagingPageNumber--;
    var obj = mappingCategoryForSearch()
    _api("GetObjObj", "AcsCategory", "AcsCategoryFilterGet", obj, getItem);
}

function getDataGetAcsAuthCategoryGroup(result) {
    if (result.length != 0) {
        var listAcsAuthCategoryGroup = $('#ddlAcsAuthCategoryGroup option');
        $.each(result, function (index, value) {
            $.each(listAcsAuthCategoryGroup, function (index2, value2) {
                if ($(value2).val() == value.AcsGateGroupID)
                    $(value2).prop({ defaultSelected: true });
            });
            _api("getList", "AcsTimeCategoryGroup", "AcsTimeCategoryGroupGet", "0/" + value.AcsAuthCategoryGroupID + "/0/0/0/0/0", getDataGetAcsTimeCategoryGroup(value.AcsGateGroupID));
        });
        $('#ddlAcsAuthCategoryGroup').trigger("chosen:updated").change();

    }
    toogleButtons(false)

}

var getDataGetAcsTimeCategoryGroup = function (acsGateGroupID) {
    return function (result) {
        $.each(result, function (index, value) {
            checkAcsTime(acsGateGroupID, value.AcsTimeID, true);
        });
    };
};


function dataGetAcsTimeOnReady() {
    _api("getList", "AcsTime", "AcsTimeGet", "0/NULL/NULL/NULL/0/0", getDataGetAcsTime);
    _api("getList", "AcsGateGroup", "AcsGateGroupGet", "0/NULL/0/NULL/0/0", saveGateGroupData);
}
function getDataGetAcsTime(result) {
    allAcsTime = result;
}
function saveGateGroupData(result) {
    allGateGroupList = allGateGroupList2 = result;
    getDataGetAcsGateGroup();
}

function dataGetAcsTime() {
   
}


function checkAcsTime(acsGateGroupID, acsTimeID, checked) {
    //alert(acsGateGroupID + ' ' + acsTimeID);
    var t = acsTimeGateGroup[acsGateGroupID];
    var acsTimes = $.grep(t, function (v) {
        return v.AcsTimeID === acsTimeID;
    });
    acsTimes[0].checked = checked;
}
//var tooltipAcsTimeOpen = function (acsGateGroupIDs) {
var tooltipAcsTimeOpen = function (acsGateGroupIDs) {
    return function (instance, helper) {
        //alert(acsGateGroupID);
        var arrInd = $(instance.elementOrigin()).find('a').first().data("option-array-index");
        var acsGateGroupID = $('#ddlAcsAuthCategoryGroup').find('optgroup, option').eq(arrInd).val();
        var tempInput = "";
        var acsTimeGroup = acsTimeGateGroup[acsGateGroupID];
        $.each(acsTimeGroup, function (index, value) {
            var checkInput = value.checked ? "checked" : "";
            tempInput += '<tr><td>' + value.AcsTimeName + '</td><td><input name="chkAcsTime_' + acsGateGroupID + '_' + value.AcsTimeID + '" class="formCheckbox" type="checkbox" ' + checkInput + ' onclick="checkAcsTime(' + acsGateGroupID + ',' + value.AcsTimeID + ',this.checked)"/></td></tr>';
        });
        instance.content('<table id="tooltipAcsGateGroup_' + acsGateGroupID + '">' + tempInput + '</table>');

    };
};

var tooltipAcsTimeClose = function (acsGateGroupID) {
    return function (instance, helper) {
    };
};


function getDataGetAcsGateGroup_OLD(result) {


    $("#td_ddlAcsAuthCategoryGroup").html('');
    $("#td_ddlAcsAuthCategoryGroup").append('<select class="chosen drop_up" multiple="true" style="display:none" id="ddlAcsAuthCategoryGroup" data-placeholder="§§MSG/SELECT_ZONE"></select>');
    if (result.length == 0)
        $("#ddlAcsAuthCategoryGroup").append('<option value="">§§MSG/NOT_ZONE</option>');
    else {
        var ar = _.groupBy(result, "AcsGateGroupLocationID");
        $.each(ar, function (index, value) {
            var locaName = value[0].AcsGateGroupLocationName;
            var optGr = "";
            $.each(value, function (index2, value2) {
                optGr += '<option value="' + value2.AcsGateGroupID + '">' + locaName + ' - ' + value2.AcsGateGroupName + '</option>';
                var acsTimeGateGroupVal = [];
                $.each(allAcsTime, function (index, value) {
                    var checkAcsTime = { 'AcsTimeID': value.AcsTimeID, 'AcsTimeName': value.AcsTimeName, 'checked': false };
                    acsTimeGateGroupVal.push(checkAcsTime);
                });
                acsTimeGateGroup[value2.AcsGateGroupID] = acsTimeGateGroupVal;
            });
            $("#ddlAcsAuthCategoryGroup").append('<optGroup label="' + locaName + '">' + optGr + '</optGroup>');
        });
        $("#ddlAcsAuthCategoryGroup").chosen(
            {
                width: "100%",
                inherit_select_classes: true
                //include_group_label_in_selected: true,
               // width: "400px"
            }
        ).change(function (e) {
            //RDD Mi indica i value delle option selezionate
            //alert($(this).val());
            acsGateGroupIDs = $(this).val();
            $('#ddlAcsAuthCategoryGroup_chosen .search-choice').tooltipster({
                animation: 'fade',
                //content: '<table><tr><td>Feriale</td><td><input name="chkAcsTime" class="formCheckbox" type="checkbox" /></td></tr><tr><td>Feriale</td><td><input name="chkAcsTime" class="formCheckbox" type="checkbox" /></td></tr></table>',
                contentAsHTML: true,
                delay: 200, interactive: true,
                theme: 'tooltipster-punk',
                functionBefore: tooltipAcsTimeOpen($(this).val()),
                functionAfter: tooltipAcsTimeClose,
                debug: false
            });
        });
        //RDD permette di selezionare tutte le option della option group cliccata
        $('#ddlAcsAuthCategoryGroup_chosen').on('click', '.group-result', function () {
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
}

function getDataGetAcsGateGroup() {

    var tmp_list = allGateGroupList2;
    // allGateGroupList
    if (pagingViewModel) {
        let tenant_ID = $("#lblTenantName")[0].value;
        if (tenant_ID != null && tenant_ID != 0)
            tmp_list = tmp_list.filter(x => x.TenantID == tenant_ID)
    }

    $("#td_ddlAcsAuthCategoryGroup").html('');
    $("#td_ddlAcsAuthCategoryGroup").append('<select class="chosen drop_up" multiple="true" style="display:none" id="ddlAcsAuthCategoryGroup" data-placeholder="§§MSG/SELECT_ZONE"></select>');
    if (tmp_list.length == 0) {
        $("#ddlAcsAuthCategoryGroup").append('<option value="">§§MSG/NOT_ZONE</option>');
        $("#td_ddlAcsAuthCategoryGroup").append('<div class="zone-message">§§MSG/NOT_ZONE</div>');
    }
    else {
        var ar = _.groupBy(tmp_list, "AcsGateGroupLocationID");
        $.each(ar, function (index, value) {
            var locaName = value[0].AcsGateGroupLocationName;
            var optGr = "";
            $.each(value, function (index2, value2) {
                optGr += '<option value="' + value2.AcsGateGroupID + '">' + locaName + ' - ' + value2.AcsGateGroupName + '</option>';
                var acsTimeGateGroupVal = [];
                $.each(allAcsTime, function (index, value) {
                    var checkAcsTime = { 'AcsTimeID': value.AcsTimeID, 'AcsTimeName': value.AcsTimeName, 'checked': false };
                    acsTimeGateGroupVal.push(checkAcsTime);
                });
                acsTimeGateGroup[value2.AcsGateGroupID] = acsTimeGateGroupVal;
            });
            $("#ddlAcsAuthCategoryGroup").append('<optGroup label="' + locaName + '">' + optGr + '</optGroup>');
        });
        $("#ddlAcsAuthCategoryGroup").chosen(
            {
                width: "100%",
                inherit_select_classes: true
                //include_group_label_in_selected: true,
                // width: "400px"
            }
        ).change(function (e) {
            //RDD Mi indica i value delle option selezionate
            //alert($(this).val());
            acsGateGroupIDs = $(this).val();
            $('#ddlAcsAuthCategoryGroup_chosen .search-choice').tooltipster({
                animation: 'fade',
                //content: '<table><tr><td>Feriale</td><td><input name="chkAcsTime" class="formCheckbox" type="checkbox" /></td></tr><tr><td>Feriale</td><td><input name="chkAcsTime" class="formCheckbox" type="checkbox" /></td></tr></table>',
                contentAsHTML: true,
                delay: 200, interactive: true,
                theme: 'tooltipster-punk',
                functionBefore: tooltipAcsTimeOpen($(this).val()),
                functionAfter: tooltipAcsTimeClose,
                debug: false
            });
        });
        //RDD permette di selezionare tutte le option della option group cliccata
        $('#ddlAcsAuthCategoryGroup_chosen').on('click', '.group-result', function () {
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
}


$('#ddlAcsAuthCategoryGroup_chosen').on('mousedown', function () {
    setTimeout(getDataGetAcsGateGroup, 50);
});
$('#lblTenantName').on('change', function () {
    setTimeout(getDataGetAcsGateGroup, 50);
});

 
$(document).ready(function () {
    $(".colorInput").spectrum({
        showInput: true,
        preferredFormat: "hex"
    });
    //$("#txtAcsCategoryDateStart_Date")[0].value = getCurrentDate();
    //$("#txtAcsCategoryDateEnd_Date")[0].value = getCurrentDate();

    $("#txtAcsCategoryDateStart_Date").datepicker({
        format: dateFormatNumericString,
        language: datePickerLanguage,
        autoclose: true,
        todayHighlight: true,
        toggleActive: false
    });

    $('#txtAcsCategoryDateStart_Date').click(function () {
        $('#txtAcsCategoryDateStart_Date').datepicker('show');
    });

    $("#txtAcsCategoryDateEnd_Date").datepicker({
        format: dateFormatNumericString,
        language: datePickerLanguage,
        autoclose: true,
        todayHighlight: true,
        toggleActive: false
    });

    $('#txtAcsCategoryDateEnd_Date').click(function () {
        $('#txtAcsCategoryDateEnd_Date').datepicker('show');
    });

    $('#txtAcsCategoryDateStart_Time').clockpicker({
        placement: 'top',
        align: 'right',
        autoclose: true,
        'default': '00:00'
    });
    $('#txtAcsCategoryDateEnd_Time').clockpicker({
        placement: 'top',
        align: 'right',
        autoclose: true,
        'default': '23:59'
    });

    $("#searchAcsCategoryDateStart").datepicker({
        format: dateFormatNumericString,
        language: datePickerLanguage,
        autoclose: true,
        todayHighlight: true,
        toggleActive: false
    })
        .on("changeDate", function (e) {

        var date = e.date.format("MMddyyyyHHmmss");
        searchTextAcsCategoryDateStart = date;
        onSearchAcsCategoryDateStart();
    });

    $("#searchAcsCategoryDateEnd").datepicker({
        format: dateFormatNumericString,
        language: datePickerLanguage,
        autoclose: true,
        todayHighlight: true,
        toggleActive: false
    })
        .on("changeDate", function (e) {

        var date = e.date.format("MMddyyyyHHmmss");
        searchTextAcsCategoryDateEnd = date;
        onSearchAcsCategoryDateEnd();
    });

    dataGetAcsTimeOnReady();
    dataGetAcsCategoryTenant();

    stickyTable = new StickyTable('tblData', nameUniqueTable)

    $(document).ajaxStop(function () {
        $(this).unbind("ajaxStop");
        $("#divKeyOverlay").hide();

        buildVmEval ="self.selectedAcsTenantID = ko.observable(); ";

        pagingPageSize = pageSize;
        getNextPage();
        setDefaultFocus();
    });
});


// MAPPATURA PER filtro query
function mappingCategoryForSearch() {

 

    // Array - Checkbox
    var searchTenant = searchTextCategoryTenant ? tenants
        .filter(element => searchTextCategoryTenant.includes(element.TenantID))
        .map(element => element.TenantID) : null;
    var searchTenantIds = [];
    if (searchTenant) {
        searchTenantIds = searchTenant;
    }


    let prop_order = order_prop = null;

    if (stickyTable.orderTableX != null) {
        prop_order = stickyTable.orderTableX.split('-');
        order_prop = filterConfig.filter(x => x.field == prop_order[1]);
    }
 

    var item = {
        AcsCategoryID: mapIdObj(searchTextAcsCategoryID),
        AcsCategoryName: searchTextAcsCategoryName,
        TenantIDs: searchTenantIds,
        AcsCategoryDateStart: searchTextAcsCategoryDateStart,
        AcsCategoryDateEnd: searchTextAcsCategoryDateEnd,
        AcsCategoryFreeAccess: searchBoolAcsCategoryFreeAccess,
 
        OrderByField: order_prop ? order_prop[0].order : null,// "AcsUserID", //ok
        OrderByDir: prop_order ? prop_order[2] : null, //"desc" //ok
        PageNumber: pagingPageNumber, //ok
        PageSize: pagingPageSize  //ok

    }
    return item;
}

function mapIdObj(obj) {
    return obj != 0 ? obj : null;
}


/*  RICARICA LA PAGINA CON L'INPUT NUMBER  numRecTotale */  // tab contatore
function newGet(e) {
    let value = parseInt(e.target.value);

    if (isNaN(value) || value < 1) {
        e.target.value = 1;
        value = 1;
    } else if (value > 100) {
       // $.alert('ATTENZIONE: Per non appesantire l\'esperienza utente si consiglia di non superare le 100 righe', { type: 'warning', closeTime: 3000 });

    }
    e.target.blur();
    e.target.focus();
    pagingPageNumber = 0;
    pagingPageSize = value;
    getNextPage();
}
function formatBooleanImgSrc(value) {
    return value ? "img/dashboard/access_ok.png" : "img/dashboard/access_ko.png";
}

/*  TOOGLE ASC-DESC  */ // tab
function toggleDescAsc(event) {

    stickyTable.toggleDescAsc(event);

    var obj = mappingCategoryForSearch()
    _api("GetObjObj", "AcsCategory", "AcsCategoryFilterGet", obj, getItem);

}
var items;
var icons;
var buildVmEval;
var pageSize = 7;
var imgOk = false;
var searchTextAcsUserID = 0;
var searchTextAcsUserLastName = null;
var searchTextAcsUserName = null;
var searchTextBadge = null;
var searchTextAcsUserFiscalCode = null;
var searchTextAcsUserRole = null;


var stickyTable = null;
var loadPresetScheduled = false;
var presetFilter = null;

const nameFilterDB = 'TableColumns_AcsUsers';
const nameUniqueTable = 'AccessControlPerson1';

var searchTextAcsUserType, searchTextAcsTenant, searchAcsUserBirthPlace, searchAcsUserBirthDate,
    searchTxtAcsUserStartWorkDate, searchTxtAcsUserEndWorkDate,
    searchAcsUserGender, searchAcsUserNote, searchAcsUserEmail, searchTextAcsUserDocNum,
    searchAcsUserPhone, searchAcsUserIdentCode, searchTextAcsUserCompany,
    searchAcsUserOperUnit, searchAcsUserTerrCode = null; 

var searchTextAcsUserStartWorkDate = null;
var searchTextAcsUserEndWorkDate = null;
var allAcsTime = [];
var allAcsGateGroup = [];
var allAcsCategory = [];
var allAcsBadge = [];
var acsBadge = [];
var acsTimeGateGroup = [];
var acsTimeCategoryGroup = [];
var strBadge = "badge";
var strUserBadge = "userBadge";
var strCateg = "category";
var strGroup = "group";
var strTime = "time";
var strCategL = "categories";
var strGroupL = "groups";
var strTimeL = "times";
var tenants = [];
var curBadgeID = 0;
var curBadgeIDs = [];
var curCategoryIDs = [];
var curGroupIDs = [];
var curUserBadgeIDs = [];
//RDD gestione visibilità badge tenant corrente
var allAcsBadgeTenant = [];
var curBadgeTenantIDs = [];

var curUserBadgeIDsToSelectdID = [];
var curUserBadgeToSelectdID = [];

var acsBadgeToUpdate = 0;
var acsBadgeUpdated = 0;

var acsCategoryToUpdate = 0;
var acsCategoryUpdated = 0;

var acsGroupToUpdate = 0;
var acsGroupUpdated = 0;

var acsTimeToUpdate = 0;
var acsTimeUpdated = 0;

var cliqAcsBadgeTypeID = 4;
var iseoMobileAcsBadgeTypeID = 7;
var MobileAcsBadgeTypeID = 6;
var curCheckCf = false;

//FR
var allAcsCompany = [];
var allAcsRole = [];
var allAcsTenants = [];
var allAcsUserType = [];
var allAcsGender = [];

var enableTimeMessage = true;

//RDD search
var searchFilterDeafult = {
    "searchTextAcsUserID": 0,
    "searchTextAcsUserLastName": null,
    "searchTextAcsUserName": null,
    "searchTextBadge": null,
    "searchTextAcsUserFiscalCode":  null,
    "searchTextAcsUserRole": null,
    "searchTextAcsTenant":null,
    "searchTextAcsUserCompany": null,
    "searchTextAcsUserStartWorkDate":  null,
    "searchTextAcsUserEndWorkDate": null

};

var buttonBootbox_RIMUOVI = {
    confirm: {
        label: "Applica",
        className: "btn-success"
    },
    cancel: {
        label: bootBox_Remove_One,
        className: "btn-danger"
    }
};

function getParamsKeys() {
    var param = {};
    param["TBL/ID"] = "_INT_" + searchTextAcsUserID;
    param["TBL/NAME"] = searchTextAcsUserName;
    param["TBL/LASTNAME"] = searchTextAcsUserLastName;
    param["TBL/FISCAL_CODE"] = searchTextAcsUserFiscalCode;
    param["TBL/START_WORK_DATE"] = searchTextAcsUserStartWorkDate == null ? null : "_DATE_" + searchTextAcsUserStartWorkDate;
    param["TBL/END_WORK_DATE"] = searchTextAcsUserEndWorkDate == null ? null : "_DATE_" + searchTextAcsUserEndWorkDate;
    param["TBL/COMPANY"] = searchTextAcsUserCompany;
    param["TBL/ROLE"] = searchTextAcsUserRole;
    param["TBL/TENANT"] = searchTextAcsTenant;

    return param;
}

function pdfExport() {

    if ($.cookie("defaultLocationID")) {
        bootbox.alert("La funzionalità è attivabile solo da pc desktop");
        return;
    }
    var param = getParamsKeys();
  
    window.open('AccessControlPerson.aspx?par=' + JSON.stringify(param) + '&format=pdf', '_blank');
}

function csvExport() {

    if ($.cookie("defaultLocationID")) {
        bootbox.alert("La funzionalità è attivabile solo da pc desktop");
        return;
    }

    var param = getParamsKeys();

    window.open('AccessControlPerson.aspx?par=' + JSON.stringify(param) + '&format=csv', '_blank');
}

function xlsExport() {

    if ($.cookie("defaultLocationID")) {
        bootbox.alert("La funzionalità è attivabile solo da pc desktop");
        return;
    }

    var param = getParamsKeys();

    window.open('AccessControlPerson.aspx?par=' + JSON.stringify(param) + '&format=xls', '_blank');
}

 
document.getElementById("paging-control").innerHTML = pagingControlStr;

function validateForm() {
    document.getElementById("paging-control");
}

function selectedID() {
    var item = pagingViewModel.selected();
    if (item == null) return null;
    return typeof item.AcsUserID == "function" ? item.AcsUserID() : item.AcsUserID;
}

function setDefaultFocus() {
    setTimeout(function () { $("#txtAcsUserName")[0].focus(); }, 100);
}

function clearTab(deleteTabAna) {
    //tab 1
    if (deleteTabAna) {
        $("#txtAcsUserLastName")[0].value = "";
        $("#txtAcsUserName")[0].value = "";
        $("#txtAcsUserBirthDate")[0].value = "";
        $('#txtAcsUserBirthPlace')[0].value = "";
        $('#txtAcsUserFiscalCode')[0].value = "";
        $('#txtAcsUserDocumentNumber')[0].value = "";
        $("#txtAcsUserNote").html("");
        $("#txtAcsUserEmail").html("");
        $("#txtAcsUserPhone").html("");
        $("#txtAcsUserIdentCode").html("");
        $("#txtAcsUserStartWorkDate")[0].value = "";
        $("#txtAcsUserEndWorkDate")[0].value = "";
        $("#ddlAcsCompany")[0].selectedIndex = 0;
        $("#ddlAcsRole")[0].selectedIndex = 0;
    }

    //tab 2
    //$("#td_ddlAcsUserBadge").html(''); //RB: sostituito con hide per evitare la scomparsa dell'oggetto e la modifica del layout
    $(".search-choice").hide();

    $('#txtAcsBadgeTypeName').html('');
    $('#txtAcsBadgeClassificationName').html('');
    $('#txtAcsBadgeCode').html('');
    $('#txtAcsBadgeCode2').html('');
    $('#txtAcsBadgeSN').html('');
    $('#lblBadgeTenantName').html('');
    $('#txtAcsUserBadgeDateStart')[0].value = "";
    $('#txtAcsUserBadgeDateEnd')[0].value = "";
    $('#txtAcsUserBadgeDateStart_Time')[0].value = "";
    $('#txtAcsUserBadgeDateEnd_Time')[0].value = "";
    $('#txtAcsUserBadgeRevalDays')[0].value = "";
    $('#txtAcsUserBadgeRevalHours')[0].value = "";
    $('#txtAcsUserBadgeRevalMinutes')[0].value = "";
    $("#chkAcsUserBadgeActive")[0].checked = false;
    $("#chkAcsUserBadgeOffline")[0].checked = false;
    $("#td_ddlAcsBadgeCategory").html('');
   // $("#td_ddlAcsBadgeGroup").html('');

    //tab 3
    $("#tblAcsAccess_body").html('');
}

function setNewItemMode() {
    pagingViewModel.select(-1, null);
    pagingViewModel.selectedAcsCompanyID(undefined);
    pagingViewModel.selectedAcsRoleID(undefined);
    pagingViewModel.selectedAcsTenantID(undefined);

    clearTab(true);

    //rebuild
    dataGetAcsTime();
    dataGetAcsUserBadgeAssigned();
    curUserBadgeIDsToSelectdID = [];
    curUserBadgeToSelectdID = [];

    $(document).ajaxStop(function () {
        $(this).unbind("ajaxStop");
        dataGetAcsBadge();
    });

    $("#btnNew")[0].style.visibility = "hidden";
    $("#btnConfirm")[0].className = "formButton";
    $("#btnConfirm")[0].value = "§§BTN/CREATE";
    $("#btnDelete")[0].className = "formButtonDisabled";
    $("#divPendingUpdates").hide();
    //$("#lblTenantName").html(currentTenantName());
    lockAnag();
    setDefaultFocus();
}
function btnOnNew() {
    setNewItemMode();
}


function updateItem_ALL() {

    var _AcsUserBadges = [];
    var _AcsUserBadge_AcsCategory = {};
    var _AcsUserBadge_AcsGateGroup_AcsTime = {};
    $("#btnConfirm")[0].className = "formButtonDisabled";
    curBadgeIDs.forEach(function (item) {
        var acsBadgeID = parseInt(item);
        if (!(acsBadgeID in acsBadge)) {
            $("#ddlAcsUserBadge_chosen_span_" + acsBadgeID).click();
            //return;
        }
    })
    $.each(curBadgeIDs, function (index, value) {

        //se non c'è stato il click sul badge, potrei non trovarlo, quindi passo al succcessivo
        if (!(value in acsBadge))
            return true;

        var u_b = acsBadge[value][strUserBadge];
        var ub = {
            AcsBadgeID: value,
            AcsUserBadgeDateStart: u_b.AcsUserBadgeDateStart,
            AcsUserBadgeDateEnd: u_b.AcsUserBadgeDateEnd,
            AcsUserBadgeActive: u_b.AcsUserBadgeActive,
            AcsUserBadgeOffline: u_b.AcsUserBadgeOffline,
            AcsUserBadgeRevalHours: u_b.AcsUserBadgeRevalHours
        };
        _AcsUserBadges.push(ub);

        var _AcsCategory = [];
        var lCate = acsBadge[value][strCategL];
        lCate.forEach(function (value2, index2) {
            if (value2[strCateg].checked) {
                _AcsCategory.push(value2[strCateg].AcsCategoryID);
            }
        });
        _AcsUserBadge_AcsCategory[value] = _AcsCategory;

        var _AcsGateGroup_AcsTime = {};
        var lGrou = acsBadge[value][strGroupL];
        lGrou.forEach(function (value2, index2) {
            if (value2[strGroup].checked) {
                var lTime = value2[strTimeL];
                var _AcsTime = [];
                lTime.forEach(function (value3, index3) {
                    if (value3.checked) {
                        _AcsTime.push(value3.AcsTimeID);
                    }
                });
                _AcsGateGroup_AcsTime[value2[strGroup].AcsGateGroupID] = _AcsTime;
            }
        });
        _AcsUserBadge_AcsGateGroup_AcsTime[value] = _AcsGateGroup_AcsTime;
    });


    _api("GetIntObj", "AcsUser", "AcsUserUpd_ALL", {
        AcsUserID: selectedID(),
        AcsUserLastName: $("#txtAcsUserLastName")[0].value,
        AcsUserName: $("#txtAcsUserName")[0].value,
        AcsUserBirthDate: $("#txtAcsUserBirthDate")[0].value,
        AcsUserBirthPlace: $("#txtAcsUserBirthPlace")[0].value,
        AcsUserFiscalCode: $("#txtAcsUserFiscalCode")[0].value,
        AcsUserDocumentNumber: $("#txtAcsUserDocumentNumber")[0].value,
        AcsUserNote: $("#txtAcsUserNote")[0].value,
        AcsUserEmail: $("#txtAcsUserEmail")[0].value,
        AcsUserPhone: $("#txtAcsUserPhone")[0].value,
        AcsUserIdentCode: $("#txtAcsUserIdentCode")[0].value,
        AcsUserStartWorkDate: $("#txtAcsUserStartWorkDate")[0].value,
        AcsUserEndWorkDate: $("#txtAcsUserEndWorkDate")[0].value,
        AcsUserCompanyID: $("#ddlAcsCompany")[0].value,
        AcsUserRoleID: $("#ddlAcsRole")[0].value,
        AcsUserOperUnit: $("#txtAcsUserOperationUnit")[0].value,
        AcsUserTypeID: $("#ddlAcsUserType")[0].value,
        GenderID: $("#ddlAcsGender")[0].value,
        AcsUserTenantID:$('#ddlAcsTenant')[0].value,
        AcsUserBadges: _AcsUserBadges,
        AcsUserBadge_AcsCategory: _AcsUserBadge_AcsCategory,
        AcsUserBadge_AcsGateGroup_AcsTime: _AcsUserBadge_AcsGateGroup_AcsTime
    }, itemUpd_ALL);
}


function getParamsUserKeys() {
    var param = {};
    param["TBL/ID"] = selectedID();
    param["TBL/NAME"] = $("#txtAcsUserName")[0].value;
    param["TBL/LASTNAME"] = $("#txtAcsUserLastName")[0].value;
    param["TBL/FISCAL_CODE"] = $("#txtAcsUserFiscalCode")[0].value;
    param["TBL/BIRTH_DATE"] = $("#txtAcsUserBirthDate")[0].value;
    param["TBL/BIRTH_PLACE"] = $("#txtAcsUserBirthPlace")[0].value;
    param["TBL/NOTE"] = $("#txtAcsUserNote")[0].value;
    param["TBL/USERCODE"] = $("#txtAcsUserIdentCode")[0].value;
    param["TBL/DOCUMENT_NUMBER"] = $("#txtAcsUserDocumentNumber")[0].value;
    param["TBL/EMAIL"] = $("#txtAcsUserEmail")[0].value;
    param["TBL/PHONE"] = $("#txtAcsUserPhone")[0].value;
    param["TBL/COMPANY"] = $("#ddlAcsCompany")[0].value == 0 ? "": $("#ddlAcsCompany option:selected").text();
    param["TBL/ROLE"] = $("#ddlAcsRole")[0].value == 0 ? "": $("#ddlAcsRole option:selected").text();
    param["TBL/START_WORK_DATE"] = $("#txtAcsUserStartWorkDate")[0].value;
    param["TBL/END_WORK_DATE"] = $("#txtAcsUserEndWorkDate")[0].value;

    return param;
}

function pdfExportUser() {

    if ($.cookie("defaultLocationID")) {
        bootbox.alert("La funzionalità è attivabile solo da pc desktop");
        return;
    }

    var param = getParamsUserKeys();

    window.open('AccessControlPerson.aspx?par=' + JSON.stringify(param) + '&user=' + JSON.stringify(selectedID()) + '&format=pdf', '_blank');
}

function csvExportUser() {

    if ($.cookie("defaultLocationID")) {
        bootbox.alert("La funzionalità è attivabile solo da pc desktop");
        return;
    }

    var param = getParamsUserKeys();

    window.open('AccessControlPerson.aspx?par=' + JSON.stringify(param) + '&user=' + JSON.stringify(selectedID()) + '&format=csv', '_blank');
}

function xlsExportUser() {

    if ($.cookie("defaultLocationID")) {
        bootbox.alert("La funzionalità è attivabile solo da pc desktop");
        return;
    }

    var param = getParamsUserKeys();

    window.open('AccessControlPerson.aspx?par=' + JSON.stringify(param) + '&user=' + JSON.stringify(selectedID()) + '&format=xls', '_blank');
}

function itemUpd_ALL(result) {
    ret = result;
    $("#btnConfirm")[0].className = "formButton";

    if (ret > 0) {
        if (enableTimeMessage) {
            $.alert(msgDataUpdated + ": §§MSG/TIME_SUCESS", { type: 'success', closeTime: 5000 });
        }
        else {
            $.alert(msgDataUpdated, { type: 'success' });
        }
        //setNewItemMode();
        pagingPageNumber--;
        getNextPage();
    }
    else
        $.alert(msgDataUpdateError);
}

/* 


function updateItem() {
    _api("GetIntObj", "AcsUser", "AcsUserUpd", {
        AcsUserID: selectedID(),
        AcsUserLastName: $("#txtAcsUserLastName")[0].value,
        AcsUserName: $("#txtAcsUserName")[0].value,
        AcsUserBirthDate: $("#txtAcsUserBirthDate")[0].value,
        AcsUserBirthPlace: $("#txtAcsUserBirthPlace")[0].value,
        AcsUserFiscalCode: $("#txtAcsUserFiscalCode")[0].value,
        AcsUserDocumentNumber: $("#txtAcsUserDocumentNumber")[0].value,
        AcsUserNote: $("#txtAcsUserNote")[0].value,
        AcsUserEmail: $("#txtAcsUserEmail")[0].value,
        AcsUserPhone: $("#txtAcsUserPhone")[0].value,
        AcsUserIdentCode: $("#txtAcsUserIdentCode")[0].value,
        AcsUserStartWorkDate: $("#txtAcsUserStartWorkDate")[0].value,
        AcsUserEndWorkDate: $("#txtAcsUserEndWorkDate")[0].value,
    }, itemUpd);
}

*/

function itemUpd(result) {
    ret = result;

    if (ret > 0) {
        acsBadgeToUpdate = curBadgeIDs.length;
        acsCategoryToUpdate = 0;
        acsGroupToUpdate = 0;
        acsTimeToUpdate = 0;

        $.each(curBadgeIDs, function (index, value) {
            var lCate = acsBadge[value][strCategL];
            lCate.forEach(function (value2, index2) {
                if (value2[strCateg].checked)
                    acsCategoryToUpdate++;
            });
            var lGrou = acsBadge[value][strGroupL];
            lGrou.forEach(function (value2, index2) {
                if (value2[strGroup].checked) {
                    acsGroupToUpdate++;
                    var lTime = value2[strTimeL];
                    lTime.forEach(function (value3, index3) {
                        if (value3.checked)
                            acsTimeToUpdate++;
                    });
                }
            });
        });

        acsBadgeUpdated = 0;
        acsCategoryUpdated = 0;
        acsGroupUpdated = 0;
        acsTimeUpdated = 0;
        updateItemAcsUserBadge(ret);

        $(document).ajaxStop(function () {
            $(this).unbind("ajaxStop");

            if ((acsBadgeUpdated == acsBadgeToUpdate) && (acsCategoryUpdated == acsCategoryToUpdate) && (acsGroupUpdated == acsGroupToUpdate) && (acsTimeUpdated == acsTimeToUpdate)) {
                $.alert(msgDataUpdated , { type: 'success' });
                setNewItemMode();
               
            }
            else
                $.alert(msgDataUpdateError);/* + "DEBUG" + deviceUpdated+deviceToUpdate+acsTimeUpdated+acsTimeToUpdate);*/

            setNewItemMode();
            pagingPageNumber--;
            getNextPage();
        });
    }
    else
        $.alert(msgDataUpdateError);
}

function updateItemAcsUserBadge(userID) {
    
    $.each(curBadgeIDs, function (index, value) {
        var u_b = acsBadge[value][strUserBadge];
        _api("GetIntObj", "AcsUserBadge", "AcsUserBadgeUpd", {
            //AcsUserBadgeID: u_b.AcsUserBadgeID,
            AcsUserID: userID,
            AcsBadgeID: value,
            AcsUserBadgeDateStart: u_b.AcsUserBadgeDateStart,
            AcsUserBadgeDateEnd: u_b.AcsUserBadgeDateEnd,
            AcsUserBadgeActive: u_b.AcsUserBadgeActive,
            AcsUserBadgeOffline: u_b.AcsUserBadgeOffline,
            AcsUserBadgeRevalHours: u_b.AcsUserBadgeRevalHours
        }, itemUpdAcsUserBadge(value));
    });
}

var itemUpdAcsUserBadge = function (badgeID) {
    return function (result) {
        var ret = result;
        if (ret > 0) {
            acsBadgeUpdated++;
            var lCate = acsBadge[badgeID][strCategL];
            lCate.forEach(function (value2, index2) {
                if (value2[strCateg].checked) {
                    _api("GetIntObj", "AcsBadgeCategory", "AcsBadgeCategoryUpd", {
                        AcsCategoryID: value2[strCateg].AcsCategoryID,
                        AcsBadgeID: badgeID
                    }, itemUpdAcsBadgeCategory);
                }
            });

            var lGrou = acsBadge[badgeID][strGroupL];
            lGrou.forEach(function (value2, index2) {
                if (value2[strGroup].checked) {
                    _api("GetIntObj", "AcsAuthBadgeGroup", "AcsAuthBadgeGroupUpd", {
                        AcsGateGroupID: value2[strGroup].AcsGateGroupID,
                        AcsBadgeID: badgeID
                    }, itemUpdAcsTimeBadgeGroup(value2));
                }
            });
        }
    };
};
function itemUpdAcsBadgeCategory(result) {
    if (result > 0) {
        acsCategoryUpdated++;
    }
}


var itemUpdAcsTimeBadgeGroup = function (group) {
    return function (result) {
        var ret = result;
        if (ret > 0) {
            acsGroupUpdated++;
            var lTime = group[strTimeL];
            lTime.forEach(function (value3, index3) {
                if (value3.checked) {
                    _api("GetIntObj", "AcsTimeBadgeGroup", "AcsTimeBadgeGroupUpd", {
                        AcsAuthBadgeGroupID: ret,
                        AcsTimeID: value3.AcsTimeID
                    }, checkItemUpdAcsTimeBadgeGroup);
                }
            });
        }
    };
};
function checkItemUpdAcsTimeBadgeGroup(result) {
    if (result > 0) {
        acsTimeUpdated++;
    }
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

function lockAnag() {

    var lock = pagingViewModel.selected() && _vars.Tenants.includes(x => x.TenantID == pagingViewModel.selected().AcsUserTenantID);

    // var lock = pagingViewModel.selected() && pagingViewModel.selected().AcsUserTenantID != _vars.TenantID;
    // $("#imgTenantLock").show();

    if (lock) {
        $("#imgTenantLock").show();
        $(".form_acsPerson.formInput").removeClass('formInput').addClass('formInputDisabled');
        $(".form_acsPerson.formLabel").removeClass('formLabel').addClass('formLabelDisabled');
    }
    else {
        $("#imgTenantLock").hide();
        $(".form_acsPerson.formInputDisabled").removeClass('formInputDisabled').addClass('formInput');
        $(".form_acsPerson.formLabelDisabled").removeClass('formLabelDisabled').addClass('formLabel');
    }
}

function lockBadge(badgeTenantID, managedBadgeClass) {

    var managedTenant = _vars.Tenants.some(x => x.TenantID == badgeTenantID);
  //  var managedTenant = _vars.Tenants.includes(x=>  x.TenantID == badgeTenantID) ;
     $("#imgBadgeTenantLock,#imgBadgeClassLock").hide();

    if (!managedTenant)
        $("#imgBadgeTenantLock").show();

    if (!managedBadgeClass)
        $("#imgBadgeClassLock").show();

    if (!managedTenant || !managedBadgeClass) {
        $(".form_acsBadge.formInput").removeClass('formInput').addClass('formInputDisabled');
        $(".form_acsBadge.formLabel").removeClass('formLabel').addClass('formLabelDisabled');
        $(".form_acsBadge.formCheckbox").removeClass('formCheckbox').addClass('formCheckboxDisabled');

        // se la classe non è gestita devo bloccare anche le due combo
        if (!managedBadgeClass) {
           // $("#td_ddlAcsBadgeGroup").removeClass('formInputDisabled').addClass('formInputDisabled');
            $("#td_ddlAcsBadgeCategory").removeClass('formInputDisabled').addClass('formInputDisabled');
        }
    }
    else {
        $(".form_acsBadge.formInputDisabled").removeClass('formInputDisabled').addClass('formInput');
        $(".form_acsBadge.formLabelDisabled").removeClass('formLabelDisabled').addClass('formLabel');
        $(".form_acsBadge.formCheckboxDisabled").removeClass('formCheckboxDisabled').addClass('formCheckbox');
       // $("#td_ddlAcsBadgeGroup").removeClass('formInputDisabled');
        $("#td_ddlAcsBadgeCategory").removeClass('formInputDisabled');
    }
}

function onSelectionChanged() {
    clearTab(false);
    $("#divKeyOverlay").show();
    $('#divKeyOverlay #overlay_badge_acsPerson').remove();

    if (selectedID() != null) {
        $("#btnNew")[0].style.visibility = "visible";
        $("#btnConfirm")[0].className = "formButtonDisabled";
        $("#btnConfirm")[0].value = "§§BTN/SAVE";
        $("#btnDelete")[0].className = "formButton";
        $("#imgBadgeTenantLock").hide();
        $("#divPendingUpdates").hide();

        lockAnag();
        dataGetAcsTime();
        dataGetAcsUserBadgeAssigned();
        dataGetAcsUserBadgeAssignedToSelectdID(selectedID());

         if (pagingViewModel.selected().AcsUserCompanyID == 0)
            pagingViewModel.selectedAcsCompanyID(undefined);
        else
            pagingViewModel.selectedAcsCompanyID(pagingViewModel.selected().AcsUserCompanyID);

        if (pagingViewModel.selected().AcsUserRoleID == 0)
            pagingViewModel.selectedAcsRoleID(undefined);
        else
            pagingViewModel.selectedAcsRoleID(pagingViewModel.selected().AcsUserRoleID);

        if (pagingViewModel.selected().AcsUserTenantID == 0)
            pagingViewModel.selectedAcsTenantID(undefined);
        else
            pagingViewModel.selectedAcsTenantID(pagingViewModel.selected().AcsUserTenantID);

 
        if (pagingViewModel.selected().AcsUserTypeID == 0)
            pagingViewModel.selectedAcsUserTypeID(undefined);
        else
            pagingViewModel.selectedAcsUserTypeID(pagingViewModel.selected().AcsUserTypeID);


        if (pagingViewModel.selected().GenderID == 0)
            pagingViewModel.selectedAcsGenderID(undefined);
        else
            pagingViewModel.selectedAcsGenderID(pagingViewModel.selected().GenderID);

        $("#tblAcsAccess_body").html("");

        let newRow = $('<tr>', { id: 'overlay_access_acsPerson' }).append(
            $('<td>').append(
                $('<div>', { class: 'overlay', id: 'overlayAccess' }),
                $('<div>', { class: 'loading-spinner', id: 'loadingSpinnerAccess' })
            )
        );
        let newRow2 = $('<div>', { id: 'overlay_badge_acsPerson' }).append(
            
                $('<div>', { class: 'overlay', id: 'overlayAccess' }),
                $('<div>', { class: 'loading-spinner', id: 'loadingSpinnerAccess' })
            
        );

        // Aggiunta del nuovo `<tr>` dentro `#bodyAccess`
        $('#tblAcsAccess_body').append(newRow);

        if ($('#divKeyOverlay').find('#overlay_access_acsPerson').length === 0) {

            $('#divKeyOverlay').append(newRow2);
        }


        $(document).ajaxStop(function () {
            $(this).unbind("ajaxStop");
            dataGetAcsBadge();
            $(document).ajaxStop(function () {
                $(this).unbind("ajaxStop");
                let tenant_ids = _vars.Tenants.map(x => x.TenantID)
                _api("GetListObj", "AcsAccess", "AcsAccessGet", { AcsUserID: selectedID(), Tenants: tenant_ids }, getAcsAccess);  // chri  leviamo parametri tenant lato Client
            });
        });
    }
}
function refreshAcsAccess() {
    $("#tblAcsAccess_body").html("");

    if (selectedID() != null) {
        let tenant_ids = _vars.Tenants.map(x => x.TenantID)
        _api("GetListObj", "AcsAccess", "AcsAccessGet", { AcsUserID: selectedID(), Tenants: [tenant_ids] }, getAcsAccess);  // chri  leviamo parametri tenant lato Client

    }
}
function getAcsAccess(result) {
    $("#tblAcsAccess_body").html("");
    $("#tblAcsAccess_body").html('<tr style="line-height: 2vw"><td colspan="5">§§MSG/EMPTY</td></tr>');

    if (result.length > 0) {
        var tr = "";
        $.each(result, function (index, value) {
            var td = "";
            td += '<td style="text-align:center !important" class="tdAlarmTable">' + smallDate(value.AcsAccessDate) + '</div>';
            td += '<td style="text-align:center !important" class="tdAlarmTable">' + value.AcsEventName + '</div>';
            td += '<td style="text-align:center !important" class="tdAlarmTable">' + value.AcsBadgeCode + '</div>';
            td += '<td style="text-align:center !important" class="tdAlarmTable">' + value.LocationName + '</div>';
            td += '<td style="text-align:center !important" class="tdAlarmTable">' + value.DeviceName + '</div>';
            tr += '<tr style="line-height: 2vw">' + td + '</tr>';
        });
        $("#tblAcsAccess_body").html(tr);
    }
 
}

function getAcsBadgeCategory(result) {
    if (result.length > 0) {
        $.each(result, function (index, value) {
            var b_id = value.AcsBadgeID;
            var c_id = value.AcsCategoryID;
            var b_c = acsBadge[b_id][strCategL][c_id];
            b_c[strCateg].checked = true;
        });
    }
}

function getAcsAuthBadgeGroup(result) {  // collegata a zone ...
    if (result.length > 0) {
        $.each(result, function (index, value) {
            var b_id = value.AcsBadgeID;
            var g_id = value.AcsGateGroupID;
            var b_g = acsBadge[b_id][strGroupL][g_id];
            b_g[strGroup].checked = true;
            _api("getList", "AcsTimeBadgeGroup", "AcsTimeBadgeGroupGet", "0/" + value.AcsAuthBadgeGroupID + "/0/0/0", getAcsTimeBadgeGroup(b_id, g_id));
        });
    }
}

var getAcsTimeBadgeGroup = function (b_id, g_id) {
    return function (result) {
        if (result.length > 0) {
            $.each(result, function (index, value) {
                var t_id = value.AcsTimeID;
                var b_c = acsBadge[b_id][strGroupL][g_id];
                var b_c_t = b_c[strTimeL];
                b_c_t.forEach(function (value2, index2) {
                    if (value2.AcsTimeID == t_id)
                        value2.checked = true;
                });
            });
        }
    };
};

function checkTabKeyAndStore() {

    var msg = "", item;
    var dtS_D = $("#txtAcsUserBadgeDateStart")[0].value;
    var dtE_D = $("#txtAcsUserBadgeDateEnd")[0].value;
    var dtS_T = $("#txtAcsUserBadgeDateStart_Time")[0].value;
    var dtE_T = $("#txtAcsUserBadgeDateEnd_Time")[0].value;
    var cod_Fiscale = $("#txtAcsUserFiscalCode")[0].value;

    var revalDays = parseInt($("#txtAcsUserBadgeRevalDays")[0].value);
    var revalHours = parseInt($("#txtAcsUserBadgeRevalHours")[0].value);
    var revalMins = parseInt($("#txtAcsUserBadgeRevalMinutes")[0].value);

    if ($("#ddlAcsTenant")[0].value == "") {
        msg = "§§MSG/SELECT_TENANT";
        item = $("#ddlAcsTenant")[0];
    }
    else if ($("#ddlAcsUserType")[0].value == "") {
        msg = "§§MSG/SELECT_USERTYPE";
        item = $("#ddlAcsUserType")[0];
    }
    else if ($("#txtAcsUserLastName")[0].value == "") {
        msg = "§§MSG/SELECT_LASTNAME";
        item = $("#txtAcsUserLastName")[0];
    }
    else if ($("#txtAcsUserName")[0].value == "") {
        msg = "§§MSG/SELECT_NAME";
        item = $("#txtAcsUserName")[0];
    }
    else if ($("#txtAcsUserIdentCode")[0].value == "") {
        msg = "§§MSG/SELECT_IDENTCODE";
        item = $("#txtAcsUserIdentCode")[0];
    }
    else if ($("#ddlAcsGender")[0].value == "") {
        msg = "§§MSG/SELECT_GENDER";
        item = $("#ddlAcsGender")[0];
    }
    else if ($("#txtAcsUserFiscalCode")[0].value == "") {
        msg = "§§MSG/SELECT_FISCALCODE";
        item = $("#txtAcsUserFiscalCode")[0];
    }



    if (dtS_D != "" || dtE_D != "" || dtS_T != "" || dtE_T != "") {
        var S_D_Ok = false;
        var E_D_Ok = false;
        var S_T_Ok = false;
        var E_T_Ok = false;
        //var C_F_OK = false;
        var patternDate = /^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((19|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((19|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((19|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$/;
        var patternTime = /^(?:2[0-3]|[01][0-9]):[0-5][0-9]$/;
        var patternPI = /^[0-9]{11}$/;

        if (dtE_T != "") {
            if (!(patternTime.test(dtE_T))) {
                msg = "§§MSG/END_TIME_ERROR";
                item = $("#txtAcsUserBadgeDateEnd_Time")[0];
            } else
                E_T_Ok = true;
        }
        if (dtE_D != "") {
            if (!patternDate.test(dtE_D)) {
                msg = "§§MSG/END_DATE_ERROR";
                item = $("#txtAcsUserBadgeDateEnd")[0];
            } else
                E_D_Ok = true;
        }
        if (dtS_T != "") {
            if (!(patternTime.test(dtS_T))) {
                msg = "§§MSG/START_TIME_ERROR";
                item = $("#txtAcsUserBadgeDateStart_Time")[0];
            } else
                S_T_Ok = true;
        }
        if (dtS_D != "") {
            if (!patternDate.test(dtS_D)) {
                msg = "§§MSG/START_DATE_ERROR";
                item = $("#txtAcsUserBadgeDateStart")[0];
            } else
                S_D_Ok = true;
        }
        //RDD XOR
        if (!E_T_Ok != !E_D_Ok) {
            msg = "§§MSG/END_DATE_COMPL_ERROR";
            item = $("#txtAcsUserBadgeDateEnd")[0];
        }
        if (!S_T_Ok != !S_D_Ok) {
            msg = "§§MSG/START_DATE_COMPL_ERROR";
            item = $("#txtAcsUserBadgeDateStart")[0];
        }

        if (E_D_Ok && S_D_Ok && S_T_Ok && S_D_Ok/* && C_F_OK*/) {
            var l_dtE_D = dtE_D.split("/");
            var l_dtE_T = dtE_T.split(":");
            var dEnd = new Date(l_dtE_D[2], l_dtE_D[1] - 1, l_dtE_D[0], l_dtE_T[0], l_dtE_T[1], 0, 0);
            var l_dtS_D = dtS_D.split("/");
            var l_dtS_T = dtS_T.split(":");
            var dStart = new Date(l_dtS_D[2], l_dtS_D[1] - 1, l_dtS_D[0], l_dtS_T[0], l_dtS_T[1], 0, 0);
            if (dEnd.getTime() <= dStart.getTime()) {
                msg = "§§MSG/DATE_START_END_ERROR";
                item = $("#txtAcsUserBadgeDateEnd")[0];
            }
        }
    }

    if (cod_Fiscale != "") {
        var patternCF = /^[A-Za-z]{6}[0-9]{2}[A-Za-z]{1}[0-9]{2}[A-Za-z]{1}[0-9]{3}[A-Za-z]{1}$/;
        if (!patternCF.test(cod_Fiscale)) {
            msg = "§§MSG/COD_FISCALE_ERROR";
            item = $("#txtAcsUserFiscalCode")[0];
        } else {
            var C_F_OK = checkCodiceFiscale(cod_Fiscale);
            if (!C_F_OK) {
                msg = "§§MSG/COD_FISCALE_PRESENT";
                item = $("#txtAcsUserFiscalCode")[0];
            }
        }
    }

    if ($("#txtAcsUserBadgeRevalDays")[0].value != "" && (isNaN(revalDays) || revalDays < 0 || revalDays > 365)) {
        msg = "§§MSG/REVAL_DD_ERROR";
        item = $("#txtAcsUserBadgeRevalDays")[0];
    }
    else if ($("#txtAcsUserBadgeRevalHours")[0].value != "" && (isNaN(revalHours) || revalHours < 0 || revalHours > 23)) {
        msg = "§§MSG/REVAL_HH_ERROR";
        item = $("#txtAcsUserBadgeRevalHours")[0];
    }
    else if ($("#txtAcsUserBadgeRevalMinutes")[0].value != "" && (isNaN(revalMins) || revalMins < 0 || revalMins > 59)) {
        msg = "§§MSG/REVAL_MM_ERROR";
        item = $("#txtAcsUserBadgeRevalMinutes")[0];
    }
    else if (revalDays == 0 && revalHours == 0 && (revalMins > 0 && revalMins < 5) ) {
        msg = "§§MSG/REVAL_MM_MIN_ERROR";
        item = $("#txtAcsUserBadgeRevalMinutes")[0];
    }

    if (msg != "") {
        bootbox.alert(msg, function (result) { setTimeout(function () { item.focus(); }, 100); });
        return false;
    }
    else {
        if (curBadgeID != 0)
            storeTabKey();
        return true;
    }
}

function storeTabKey() {
    var b = acsBadge[curBadgeID];
    var b_u = b[strUserBadge];
    //b[strBadge].checked = true;
    b_u.AcsUserBadgeDateStart = $("#txtAcsUserBadgeDateStart")[0].value + " " + $("#txtAcsUserBadgeDateStart_Time")[0].value;
    b_u.AcsUserBadgeDateEnd = $("#txtAcsUserBadgeDateEnd")[0].value + " " + $("#txtAcsUserBadgeDateEnd_Time")[0].value;

    // b_u.AcsUserBadgeRevalHours = $("#txtAcsUserBadgeRevalHours")[0].value;
    b_u.AcsUserBadgeRevalHours = revalSum();
    b_u.AcsUserBadgeActive = $("#chkAcsUserBadgeActive")[0].checked;
    b_u.AcsUserBadgeOffline = $("#chkAcsUserBadgeOffline")[0].checked;
    b[strCategL].forEach(function (value, index) {
        var cat = b[strCategL][index][strCateg];
        cat.checked = false;
    });
    $.each(curCategoryIDs, function (index, value) {
        var cat = b[strCategL][value][strCateg];
        cat.checked = true;
    });
    b[strGroupL].forEach(function (value, index) {
        var gro = b[strGroupL][index][strGroup];
        gro.checked = false;
    });
    $.each(curGroupIDs, function (index, value) {
        var gro = b[strGroupL][value][strGroup];
        gro.checked = true;
    });
}


function btnOnConfirm() {
    var check = checkTabKeyAndStore();
    if (!check)
        return;

    //RDD versione transazionale con unica chiamata al server
    updateItem_ALL();
    if (selectedID() == null) setNewItemMode();
}

function btnOnDelete() {
    bootbox.confirm(msgItemDeleteConfirm, function (result) {

        if (result)
            _api("GetInt", "AcsUser", "AcsUserDel", selectedID(), itemDel);
    });
}



function getTenant(result) {
    tenants = _vars.Tenants;
    allAcsTenants = _vars.Tenants;
    allAcsTenants2 = _vars.Tenants;
}

 
function getParentThId(imgElement) {
    let parentTh = imgElement.closest('th'); // Trova il primo <th> ancestrale
    if (parentTh) {
        stickyTable.hideTooltipById(parentTh.id)
        return parentTh.id;
    } else {
        console.error("Nessun <th> trovato!");
        return null;
    }
}
///////////////////////////////////////////  Section FILTER
///////////////////////////////////////////////////////////

 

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


// filter ID  => number
function onSearchAcsUserID(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="number" id="searchTextAcsUserID_Input" 
                    value="${searchTextAcsUserID && searchTextAcsUserID !== 0 ? searchTextAcsUserID : ''}" 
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
                    searchTextAcsUserID = selectedValue;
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
                    let selectedValue = Number(document.getElementById("searchTextAcsUserID_Input").value);
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextAcsUserID = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextAcsUserID_Input");
        //$("#searchTextAcsUserID_Input").focus();
    });
}

// filter User Type  => select
function onSearchAcsUserType(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
        <div class="div-body-dialog-bootbox">
            <select id="searchTextAcsUserType_Select" class="form-control">
                <option value="" ${!searchTextAcsUserType ? "selected" : ""}></option>
                ${reduceSelectGeneral(allAcsUserType2).map(x => `
                    <option value="${x.value}" ${searchTextAcsUserType && parseInt(searchTextAcsUserType) === x.value ? "selected" : ""}>
                        ${x.text}
                    </option>
                `).join('')}
            </select>
        </div>
    `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    let selectedValue = null;
                    stickyTable.managerValueFilter(selectedValue, th, "select", reduceSelectGeneral(allAcsUserType2));
                    searchTextAcsUserType = selectedValue;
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
                    let selectedValue = document.getElementById("searchTextAcsUserType_Select").value || null;
                    stickyTable.managerValueFilter(selectedValue, th, "select", reduceSelectGeneral(allAcsUserType2));
                    searchTextAcsUserType = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextAcsUserType_Select");
        //$("#searchTextAcsUserType_Select").focus();
    });


    
}

// filter Unità terr / Tenant  => checkBox
function onSearchAcsUserTenant(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div>
                <div id="checkboxContainerT" class="div-body-dialog-bootbox">
                    ${reduceSelect(tenants).map(x => `
                        <div class="check-dialog-bootbox">
                            <input type="checkbox" id="${x.value}" value="${x.value}" 
                            ${(searchTextAcsTenant && searchTextAcsTenant.includes(x.value)) ? "checked" : ""}>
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
                    searchTextAcsTenant = selectedValues;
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
                        .map(input => Number( input.value));

                    stickyTable.managerValueFilter(selectedValues, th, "checkbox", reduceSelect(tenants));
                    searchTextAcsTenant = selectedValues;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }, selectAll: {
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
    });
}

// filter Lastname  => string 
function onSearchAcsUserLastName(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="text" id="searchTextAcsUserLastName_Input" 
                    value="${searchTextAcsUserLastName || ''}" 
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
                    searchTextAcsUserLastName = selectedValue;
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
                    let selectedValue = document.getElementById("searchTextAcsUserLastName_Input").value;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextAcsUserLastName = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextAcsUserLastName_Input");
        //$("#searchTextAcsUserLastName_Input").focus();
    });
}

// filter Name   => string
function onSearchAcsUserName(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="text" id="searchTextAcsUserName_Input" value="${searchTextAcsUserName || ''}" class="form-control"/>
            </div>
        `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    let selectedValue = null;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextAcsUserName = selectedValue;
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
                    let selectedValue = document.getElementById("searchTextAcsUserName_Input").value;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextAcsUserName = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextAcsUserName_Input");
        //$("#searchTextAcsUserName_Input").focus();
    });
}

// filter BirthPlace   => string 
function onSearchAcsUserBirthPlace(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="text" id="searchAcsUserBirthPlace_Input" 
                    value="${searchAcsUserBirthPlace || ''}" 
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
                    searchAcsUserBirthPlace = selectedValue;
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
                    let selectedValue = document.getElementById("searchAcsUserBirthPlace_Input").value;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchAcsUserBirthPlace = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchAcsUserBirthPlace_Input");
        //document.getElementById("searchAcsUserBirthPlace_Input").focus();
         
        
    });
}

// filter BirthDate   => date  
function onSearchAcsUserBirthDate(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
            <input type="text" id="searchAcsUserBirthDate_Input"
                value="${searchAcsUserBirthDate || ''}"  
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
                    searchAcsUserBirthDate = selectedValue;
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
                    let selectedValue = document.getElementById("searchAcsUserBirthDate_Input").value || null;
                    stickyTable.managerValueFilter(selectedValue, th, "date");
                    searchAcsUserBirthDate = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        $("#searchAcsUserBirthDate_Input").datepicker({
            format: dateFormatNumericString,
            language: datePickerLanguage,
            autoclose: true,
            todayHighlight: true,
            toggleActive: false
        });

        // Mostra il datepicker quando si clicca sull'input
        $("#searchAcsUserBirthDate_Input").click(function () {
            $(this).datepicker("show");
        });

        // Imposta subito il focus sull'input
        attachFocusAndEnter("searchAcsUserBirthDate_Input");

        // $("#searchAcsUserBirthDate_Input").focus();
    });
}

// filter START Rapp   => date  
function onSearchAcsUserStartDate(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="text" id="searchTxtAcsUserStartWorkDate_Input"
                    value="${searchTxtAcsUserStartWorkDate || ''}"  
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
                    searchTxtAcsUserStartWorkDate = selectedValue;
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
                    let selectedValue = document.getElementById("searchTxtAcsUserStartWorkDate_Input").value || null;
                    stickyTable.managerValueFilter(selectedValue, th, "date");
                    searchTxtAcsUserStartWorkDate = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        $("#searchTxtAcsUserStartWorkDate_Input").datepicker({
            format: dateFormatNumericString,
            language: datePickerLanguage,
            autoclose: true,
            todayHighlight: true,
            toggleActive: false
        });

        // Mostra il datepicker quando si clicca sull'input
        $("#searchTxtAcsUserStartWorkDate_Input").click(function () {
            $(this).datepicker("show");
        });

        // Imposta subito il focus sull'input
        attachFocusAndEnter("searchTxtAcsUserStartWorkDate_Input");
        //$("#searchTxtAcsUserStartWorkDate_Input").focus();
    });
}

// filter END Rapp   => date  
function onSearchAcsUserEndDate(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="text" id="searchTxtAcsUserEndWorkDate_Input"
                    value="${searchTxtAcsUserEndWorkDate || ''}"  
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
                    searchTxtAcsUserEndWorkDate = selectedValue;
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
                    let selectedValue = document.getElementById("searchTxtAcsUserEndWorkDate_Input").value || null;
                    stickyTable.managerValueFilter(selectedValue, th, "date");
                    searchTxtAcsUserEndWorkDate = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        $("#searchTxtAcsUserEndWorkDate_Input").datepicker({
            format: dateFormatNumericString,
            language: datePickerLanguage,
            autoclose: true,
            todayHighlight: true,
            toggleActive: false
        });

        // Mostra il datepicker quando si clicca sull'input
        $("#searchTxtAcsUserEndWorkDate_Input").click(function () {
            $(this).datepicker("show");
        });

        // Imposta subito il focus sull'input
        attachFocusAndEnter("searchTxtAcsUserEndWorkDate_Input");

        // $("#searchTxtAcsUserEndWorkDate_Input").focus();
    });
}

// filter Gender  => select
function onSearchAcsUserGender(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <select id="searchAcsUserGender_Select" class="form-control">
                    <option value="" ${!searchAcsUserGender ? "selected" : ""}></option>
                    ${reduceSelectGeneral(allAcsGender2).map(x => `
                        <option value="${x.value}" ${searchAcsUserGender && parseInt(searchAcsUserGender) === x.value ? "selected" : ""}>
                            ${x.text}
                        </option>
                    `).join('')}
                </select>
            </div>
        `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    let selectedValue = null;
                    stickyTable.managerValueFilter(selectedValue, th, "select", reduceSelectGeneral(allAcsGender2));
                    searchAcsUserGender = selectedValue;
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
                    let selectedValue = document.getElementById("searchAcsUserGender_Select").value || null;
                    stickyTable.managerValueFilter(selectedValue, th, "select", reduceSelectGeneral(allAcsGender2));
                    searchAcsUserGender = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchAcsUserGender_Select");

       // $("#searchAcsUserGender_Select").focus();
    });
}

// filter Fiscal Code  => string 
function onSearchAcsUserFiscalCode(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="text" id="searchTextAcsUserFiscalCode_Input" 
                    value="${searchTextAcsUserFiscalCode || ''}" 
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
                    searchTextAcsUserFiscalCode = selectedValue;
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
                    let selectedValue = document.getElementById("searchTextAcsUserFiscalCode_Input").value;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextAcsUserFiscalCode = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextAcsUserFiscalCode_Input");
        //$("#searchTextAcsUserFiscalCode_Input").focus();
    });
}

// filter Comapany   => select 
function onSearchAcsUserCompany(th, name_column) {
    let list_select = reduceSelectCompany(allAcsCompany2);

    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <select id="searchTextAcsUserCompany_Select" class="form-control">
                    <option value="" ${!searchTextAcsUserCompany ? "selected" : ""}></option>
                    ${list_select.map(x => `
                        <option value="${x.value}" ${searchTextAcsUserCompany && x.value === parseInt(searchTextAcsUserCompany) ? "selected" : ""}>
                            ${x.text}
                        </option>
                    `).join('')}
                </select>
            </div>
        `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    let selectedValue = null;
                    stickyTable.managerValueFilter(selectedValue, th, "select", list_select);
                    searchTextAcsUserCompany = selectedValue;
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
                    let selectedValue = document.getElementById("searchTextAcsUserCompany_Select").value || null;
                    stickyTable.managerValueFilter(selectedValue, th, "select", list_select);
                    searchTextAcsUserCompany = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextAcsUserCompany_Select");
        $("#searchTextAcsUserCompany_Select").focus();
    });
}

function onSearchAcsUserCompany2(th, name_column) {
    let list_select = reduceSelectCompany(allAcsCompany2);

    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div id="checkboxContainerC" class="div-body-dialog-bootbox">
            <div class="check-dialog-bootbox">
                    <input type="checkbox" id="nullValue" value="-1"
                    ${(searchTextAcsUserCompany && searchTextAcsUserCompany.includes(-1)) ? "checked" : ""}>
                    <label for="nullValue">${bootBox_EmptyField_Label}</label>
                </div>
                ${list_select.map(x => `
                    <div class="check-dialog-bootbox">
                        <input type="checkbox" id="${x.value}" value="${x.value}" 
                        ${(searchTextAcsUserCompany && searchTextAcsUserCompany.includes(x.value)) ? "checked" : ""}>
                        <label for="${x.value}">${x.text}</label>
                    </div>
                `).join('')}
            </div>
        `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    let selectedValues = null;
                    stickyTable.managerValueFilter(selectedValues, th, "checkbox", list_select);
                    searchTextAcsUserCompany = selectedValues;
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
                    debugger;
                    let selectedValues = Array.from(document.querySelectorAll('#checkboxContainerC input:checked'))
                        .map(input => Number(input.value));
                    stickyTable.managerValueFilter(selectedValues, th, "checkbox", list_select);
                    searchTextAcsUserCompany = selectedValues;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            },
            selectAll: {
                label: bootBox_Select_All,
                className: "btn-secondary",
                callback: function () {
                    updateChecboxSelectAll("checkboxContainerC");
                    return false;
                }
            }
        }
    }).on('shown.bs.modal', function () {
        updateButtonSelectAll("checkboxContainerC");
        attachFocusAndEnter("checkboxContainerC");
        $('#checkboxContainerC').click(function (e) {
            updateButtonSelectAll("checkboxContainerC");
        });
    });
}


// filter Matricola/Ident-Code => string
function onSearchAcsUserIdentCode(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="text" id="searchAcsUserIdentCode_Input" 
                    value="${searchAcsUserIdentCode || ''}" 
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
                    searchAcsUserIdentCode = selectedValue;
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
                    let selectedValue = document.getElementById("searchAcsUserIdentCode_Input").value;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchAcsUserIdentCode = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchAcsUserIdentCode_Input");
       // $("#searchAcsUserIdentCode_Input").focus();
    });
}

// filter TerrCode => string
function onSearchAcsUserTerritorialCode(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="text" id="searchAcsUserTerritorialCode_Input" 
                    value="${searchAcsUserTerrCode || ''}" 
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
                    searchAcsUserTerrCode = selectedValue;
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
                    let selectedValue = document.getElementById("searchAcsUserTerritorialCode_Input").value;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchAcsUserTerrCode = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchAcsUserTerritorialCode_Input");

        //$("#searchAcsUserTerritorialCode_Input").focus();
    });
}

// filter Opeation-Unit => string
function onSearchAcsUserOperationUnit(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="text" id="searchAcsUserOperationUnit_Input" 
                    value="${searchAcsUserOperUnit || ''}" 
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
                    searchAcsUserOperUnit = selectedValue;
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
                    let selectedValue = document.getElementById("searchAcsUserOperationUnit_Input").value;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchAcsUserOperUnit = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchAcsUserOperationUnit_Input");

        //$("#searchAcsUserOperationUnit_Input").focus();
    });
}

// filter Note => string
function onSearchAcsUserNote(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <textarea id="searchAcsUserNote_Input" class="form-control">${searchAcsUserNote || ''}</textarea>
            </div>
        `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    let selectedValue = null;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchAcsUserNote = selectedValue;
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
                    let selectedValue = document.getElementById("searchAcsUserNote_Input").value;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchAcsUserNote = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchAcsUserNote_Input");

        // $("#searchAcsUserNote_Input").focus();
    });
}

// filter Doc-Num => string
function onSearchAcsUserDocNum(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="text" id="searchTextAcsUserDocNum_Input" 
                    value="${searchTextAcsUserDocNum || ''}" 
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
                    searchTextAcsUserDocNum = selectedValue;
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
                    let selectedValue = document.getElementById("searchTextAcsUserDocNum_Input").value;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchTextAcsUserDocNum = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextAcsUserDocNum_Input");

        // $("#searchTextAcsUserDocNum_Input").focus();
    });
}

// filter Email => string
function onSearchAcsUserEmail(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="email" id="searchAcsUserEmail_Input" 
                    value="${searchAcsUserEmail || ''}" 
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
                    searchAcsUserEmail = selectedValue;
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
                    let selectedValue = document.getElementById("searchAcsUserEmail_Input").value;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchAcsUserEmail = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchAcsUserEmail_Input");

       // $("#searchAcsUserEmail_Input").focus();
    });
}

// filter Phone => string
function onSearchAcsUserPhone(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div class="div-body-dialog-bootbox">
                <input type="tel" id="searchAcsUserPhone_Input" 
                    value="${searchAcsUserPhone || ''}" 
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
                    searchAcsUserPhone = selectedValue;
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
                    let selectedValue = document.getElementById("searchAcsUserPhone_Input").value;
                    stickyTable.managerValueFilter(selectedValue, th);
                    searchAcsUserPhone = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchAcsUserPhone_Input");

        // $("#searchAcsUserPhone_Input").focus();
    });
}

// filter Role => select
function onSearchUserUserRole(th, name_column) {
    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
      
            <div class="div-body-dialog-bootbox">
                <select id="searchTextAcsUserRole_Select" class="form-control">
                    <option value="" ${!searchTextAcsUserRole ? "selected" : ""}></option>
                    ${reduceSelectRole(allAcsRole2).map(x => `
                        <option value="${x.value}" ${searchTextAcsUserRole && x.value === parseInt(searchTextAcsUserRole) ? "selected" : ""}>
                            ${x.text}
                        </option>
                    `).join('')}
                </select>
            </div>
        `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    let selectedValue = null;
                    stickyTable.managerValueFilter(selectedValue, th, "select", reduceSelectRole(allAcsRole2));
                    searchTextAcsUserRole = selectedValue;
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
                    let selectedValue = document.getElementById("searchTextAcsUserRole_Select").value || null;
                    stickyTable.managerValueFilter(selectedValue, th, "select", reduceSelectRole(allAcsRole2));
                    searchTextAcsUserRole = selectedValue;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            }
        }
    }).on('shown.bs.modal', function () {
        attachFocusAndEnter("searchTextAcsUserRole_Select");

        //$("#searchTextAcsUserRole_Select").focus();
    });
}
function onSearchUserUserRole2(th, name_column) {
    let list_select = reduceSelectRole(allAcsRole2);

    bootbox.dialog({
        title: msgItemFindColumn + name_column.toUpperCase(),
        message: `
            <div id="checkboxContainerR" class="div-body-dialog-bootbox">

                <div class="check-dialog-bootbox">
                    <input type="checkbox" id="nullValue" value="-1"
                    ${(searchTextAcsUserRole && searchTextAcsUserRole.includes(-1)) ? "checked" : ""}>
                    <label for="nullValue">${bootBox_EmptyField_Label}</label>
                </div>

                ${list_select.map(x => `
                    <div class="check-dialog-bootbox">
                        <input type="checkbox" id="${x.value}" value="${x.value}" 
                        ${(searchTextAcsUserRole && searchTextAcsUserRole.includes(x.value)) ? "checked" : ""}>
                        <label for="${x.value}">${x.text}</label>
                    </div>
                `).join('')}
            </div>
        `,
        buttons: {
            cancel: {
                label: bootBox_Remove_One,
                className: "btn-secondary",
                callback: function () {
                    let selectedValues = null;
                    stickyTable.managerValueFilter(selectedValues, th, "checkbox", list_select);
                    searchTextAcsUserRole = selectedValues;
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
                    let selectedValues = Array.from(document.querySelectorAll('#checkboxContainerR input:checked'))
                        .map(input => Number(input.value));
                    stickyTable.managerValueFilter(selectedValues, th, "checkbox", list_select);
                    searchTextAcsUserRole = selectedValues;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            },
            selectAll: {
                label: bootBox_Select_All,
                className: "btn-secondary",
                callback: function () {
                    updateChecboxSelectAll("checkboxContainerR");
                    return false;
                }
            }
        }
    }).on('shown.bs.modal', function () {
        updateButtonSelectAll("checkboxContainerR");
        attachFocusAndEnter("checkboxContainerR");
        $('#checkboxContainerR').click(function (e) {
            updateButtonSelectAll("checkboxContainerR");
        });
    });
}

 

// Clear All filter
function clearAllFilter() {

     stickyTable.resetAllFilter(filterConfig,'user')
   /*
    // ripulire filtri variabili + togliere tooltip e selezione filtri
    filterConfig.forEach(config => {

        config.filter_value = null;
        let thId = `user-${config.field}`;
        let thElement = document.getElementById(thId);

        if (thElement) {
            stickyTable.managerValueFilter(null, thElement, config.type) 
        }
    });
   */
    pagingPageNumber = 0;
    getNextPage();
}


// OFF
function onSearchUserStartWorkDate() {
    if (searchTextAcsUserStartWorkDate != null) {
        $("#searchTextAcsUserStartWorkDate_Reset").css("display", "inline");
        //$("#searchAcsUserStartWorkDate").css("display", "none");
    }
    else {
        $("#searchTextAcsUserStartWorkDate_Reset").css("display", "none");
       /* $("#searchAcsUserStartWorkDate").css("display", "inline");*/
    }
    pagingPageNumber = 0;
    getNextPage();
}
// OFF
function onSearchUserEndWorkDate() {
   
    if (searchTextAcsUserEndWorkDate != null) {
        $("#searchTextAcsUserEndWorkDate_Reset").css("display", "inline");
       
    }
    else {
        $("#searchTextAcsUserEndWorkDate_Reset").css("display", "none");
        
    }
    pagingPageNumber = 0;
    getNextPage();
        
}

// OLD
function onSearchUserUserRoleOLD() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchTextAcsUserRole,
        callback: function (result) {
            result != null ? $("#searchTextAcsUserRole_Reset").css("display", "inline") : $("#searchTextAcsUserRole_Reset").css("display", "none");
            searchTextAcsUserRole = result;
            pagingPageNumber = 0;
            getNextPage();
        }
    });
}



// Setta riga
function getItem(result) {
    if (result == -1) {
        $.alert(msgItemNotFound, { type: 'info' });
        return;
    }

    if (result.List.length == 0) {
        $.alert(msgItemNotFound, { type: 'info' });
        $("#numRecTotale").text("0/0");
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
        // $("#numRecTotale").text(result.length + "/" + result[0].TotalCount);

        $("#numRecTotale").text("/" + result._TotalCount);
    }

    items = result.List;

    $.each(items, function (index, value) {
        //value.AcsUserCompanyName = "";
        //value.AcsUserRoleName = "";
        if (value.AcsUserCompanyID == 0) {
            value.AcsUserCompanyName = "";
        }else {
            var acsUserCompany = allAcsCompany2.find(element => element.AcsCompanyID == value.AcsUserCompanyID);

            value.AcsUserCompanyName = acsUserCompany.AcsCompanyName;

        }
        if (value.AcsUserRoleID == 0) {
            value.AcsUserRoleName = "";
        }else {
            var acsUserRole = allAcsRole2.find(element => element.AcsRoleID == value.AcsUserRoleID);

            value.AcsUserRoleName = acsUserRole.AcsRoleName;

        }

        if (value.AcsUserTenantID == 0) {
            value.AcsUserTenantName = "";
        }else {
            var acsUserTenant = tenants.find(element => element.TenantID == value.AcsUserTenantID);
            value.TenantName = acsUserTenant.TenantName;
        }


        if (value.GenderID == 0) {
            value.Gender = "";
        }else {          
            var acsUserGender = allAcsGender2.find(element => element.Id == value.GenderID);
            value.Gender = acsUserGender.Gender;
        }


        if (value.AcsUserTypeID == 0) {
            value.AcsUserTypeName = "";
        }else {
            var acsUserType = allAcsUserType2.find(element => element.Id == value.AcsUserTypeID);
            value.AcsUserTypeName = acsUserType.Name;
        }
    });


    if (typeof result == "undefined")
        updatePagingFilterTable(0, 0, items, onSelectionChanged, buildVmEval, nameUniqueTable);
    else {
        if (pagingPageNumber > result._TotalPages)
            pagingPageNumber--;

        updatePagingFilterTable(result._TotalCount, result._TotalPages, items, onSelectionChanged, buildVmEval, nameUniqueTable);
        $("[name='layout_paging']").addClass("orizontal");
    }

    if (getParam("id")) {
        setFirstItem();
    }
}

function setFirstItem() {
    pagingViewModel.select(0, pagingViewModel.items[0]);
    if (searchTextAcsUserID != 0) $("#searchTextAcsUserID_Reset").css("display", "inline");
}

function getNextPage() {
    // Aggiunta per evitare probelmi con la query nel db che torna 0 elem
    if (searchTextAcsUserID==null)
        searchTextAcsUserID = 0

    pagingPageNumber++;
    var obj = mappingAcsPersonForSearch()

    _api("GetObjObj", "AcsUser", "AcsUserFilterGet", obj, getItem);
  //  _api("GetList", "AcsUser", "AcsUserGet", searchTextAcsUserID + "/" + searchTextAcsUserName + "/" + searchTextAcsUserLastName + "/NULL/NULL/" + searchTextAcsUserFiscalCode + "/NULL/NULL/NULL/NULL/" + safeParam(searchTextBadge) +
  //      "/NULL/" + searchTextAcsUserStartWorkDate + "/" + searchTextAcsUserEndWorkDate + "/" + searchusercompanyId + "/" + searchuserRoleId + "/" + pagingPageNumber + "/" + pagingPageSize, getItem);
}

// MAPPATURA PER filtro query
function mappingAcsPersonForSearch() {

    // Mapping liste ID
    var searchusercompany = searchTextAcsUserCompany ? allAcsCompany2.find(element => String(element.AcsCompanyID) == searchTextAcsUserCompany) : null;
    var searchuserCompanyId = 0;
    if (searchusercompany) {
        searchuserCompanyId = searchusercompany.AcsCompanyID;
    }
    var searchuserRole = searchTextAcsUserRole ? allAcsRole2.find(element => String(element.AcsRoleID) == searchTextAcsUserRole ) : null;
    var searchuserRoleId = 0;
    if (searchuserRole) {
        searchuserRoleId = searchuserRole.AcsRoleID;
    }
 

    // Array - Checkbox
    var searchTenant = searchTextAcsTenant ? tenants
        .filter(element => searchTextAcsTenant.includes(element.TenantID))  
        .map(element => element.TenantID): null;
    var searchTenantIds = [];
    if (searchTenant) {
        searchTenantIds = searchTenant;
    }

 

        var searchusercompany = searchTextAcsUserCompany ? allAcsCompany2
            .filter(element => searchTextAcsUserCompany.includes(element.AcsCompanyID))
        .map(element => element.AcsCompanyID) : null; 

        var searchuserCompanyIds = [];
            if (searchusercompany) {
                        searchuserCompanyIds = searchusercompany;
        }
    // Dovuto al fatto che il campo è opzionale
        if (searchTextAcsUserCompany && searchTextAcsUserCompany.includes(-1)) {
            searchuserCompanyIds.push(-1)
        }


        var searchuserRole = searchTextAcsUserRole ? allAcsRole2
            .filter(element => searchTextAcsUserRole.includes(element.AcsRoleID))
            .map(element => element.AcsRoleID) : null; 
        var searchuserRoleIds = [];
        if (searchuserRole) {
            searchuserRoleIds = searchuserRole;
    }
        // Dovuto al fatto che il campo è opzionale
        if (searchTextAcsUserRole && searchTextAcsUserRole.includes(-1)) {
            searchuserRoleIds.push(-1)
        }
 


    // Select
    var searchGender = searchAcsUserGender ? allAcsGender2.find(element => String(element.Id) == searchAcsUserGender) : null;
    var searchGenderId = 0;
    if (searchGender) {
        searchGenderId = searchGender.Id;
    }

    // Select
    var searchType = searchTextAcsUserType ? allAcsUserType2.find(element => String(element.Id) == searchTextAcsUserType) : null;
    var searchTypeId = 0;
    if (searchType) {
        searchTypeId = searchType.Id;
    }

    // Aggiunta per evitare probelmi con la query nel db che torna 0 elem
    if (searchTextAcsUserID == 0)
        searchTextAcsUserID = null;

    // ORDER
    // console.log(stickyTable.orderTableX)
    let prop_order = order_prop = null;

    if (stickyTable.orderTableX != null) {
        prop_order = stickyTable.orderTableX.split('-');
        order_prop = filterConfig.filter(x => x.field == prop_order[1]);
    }

    var item = {
        AcsUserID: mapIdObj(searchTextAcsUserID),     //ok
        AcsUserName: searchTextAcsUserName,          //ok
        AcsUserLastName: searchTextAcsUserLastName,  //ok
        AcsUserBirthDate: searchAcsUserBirthDate,   //  prop rimossa  //NO
        AcsUserStartWorkDate: searchTxtAcsUserStartWorkDate,
        AcsUserEndWorkDate: searchTxtAcsUserEndWorkDate,
        AcsUserBirthPlace: searchAcsUserBirthPlace,     // NO
        AcsUserFiscalCode: searchTextAcsUserFiscalCode, //ok 
        AcsUserNote: searchAcsUserNote, // NO
        AcsUserEmail: searchAcsUserEmail, // NO
        AcsUserPhone: searchAcsUserPhone,  // NO
        AcsUserTenantID: null,  //ok
        AcsUserTenantIDs: searchTenantIds, //ok
        AcsUserIdentCode: searchAcsUserIdentCode,  // NO
        AcsUserDocumentNumber: searchTextAcsUserDocNum,
        AcsUserCompanyIDs: searchuserCompanyIds,  // ok
        AcsUserRoleIDs: searchuserRoleIds , //ok
        AcsUserTypeID: mapIdObj(searchTypeId),//ok
        AcsUserOperUnit: searchAcsUserOperUnit, // NO
        GenderID: mapIdObj(searchGenderId), //ok
        TenantCodTerr: searchAcsUserTerrCode, //ok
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
  
function getPrevPage() {

    pagingPageNumber--;
    var obj = mappingAcsPersonForSearch()
    _api("GetObjObj", "AcsUser", "AcsUserFilterGet", obj, getItem);
}
 
function checkCodiceFiscale(cod_Fiscale) {
    dataGetCodiceFiscale(cod_Fiscale);
    return curCheckCf;
}

function dataGetCodiceFiscale(codiceFiscale) {
    _api("GetList", "AcsUser", "AcsUserGet", "0/NULL/NULL/NULL/NULL/" + codiceFiscale + "/NULL/NULL/NULL/NULL/NULL/NULL/NULL/NULL/0/0/0/" + pagingPageSize, getCodiceFiscale, null, true);
}

function getCodiceFiscale(result) {
    curCheckCf = false;
    if (!result || result.length == 0) {
        curCheckCf = true;
    }
    else {
        var selectId = selectedID();
        var foundId = result[0].AcsUserID;
        if (foundId == selectId) {
            curCheckCf = true;
        }
    }
}

function addAcsBadgeStruct(acsBadgeIDStr) {
    var acsBadgeID = parseInt(acsBadgeIDStr);
    if (!(acsBadgeID in acsBadge)) {
        var value2 = _.findWhere(allAcsBadge, { AcsBadgeID: acsBadgeID });
        var tmpAcsBadgeValue = [];
        value2["checked"] = false;
        tmpAcsBadgeValue[strBadge] = value2;
        tmpAcsBadgeValue[strUserBadge] = {
            AcsUserID: 0, AcsUserBadgeDateStart: "", AcsUserBadgeDateEnd: "",
            AcsUserBadgeActive: false, AcsUserBadgeOffline: false
        };
        //tmpAcsBadgeValue[strCategL] = $.extend(true, [], acsTimeCategoryGroup);//RDD deep copy
        //tmpAcsBadgeValue[strGroupL] = $.extend(true, [], acsTimeGateGroup);
        tmpAcsBadgeValue[strCategL] = (acsTimeCategoryGroup);//RDD deep copy
        tmpAcsBadgeValue[strGroupL] = (acsTimeGateGroup);
        acsBadge[value2.AcsBadgeID] = $.extend(true, [], tmpAcsBadgeValue);
        //acsBadge[value2.AcsBadgeID] = $.extend(true, [], tmpAcsBadgeValue);
    }

}

var setColorGetAcsBadgeClassification = function (b_id) {
    return function (result) {
        if (result && result != -1 && result.length == 1) {
            var b_g = acsBadge[b_id];
            b_g.AcsBadgeClassificationName = result[0].AcsBadgeClassificationName;
            b_g.AcsBadgeClassificationColor = result[0].AcsBadgeClassificationColor;
            b_g.managedBadgeClass = result[0].Managed;
        }
    }
}

function revalExtract(totMins) {
    var mins = totMins % 60;
    var hours = Math.floor(totMins / 60) % 24;
    var days = Math.floor(totMins / (60 * 24));

    mins = isNaN(mins) ? 0 : mins;
    hours = isNaN(hours) ? 0 : hours;
    days = isNaN(days) ? 0 : days;

    $('#txtAcsUserBadgeRevalDays').val(days);
    $('#txtAcsUserBadgeRevalHours').val(hours);
    $('#txtAcsUserBadgeRevalMinutes').val(mins);

    fmtReval('#txtAcsUserBadgeRevalDays');
    fmtReval('#txtAcsUserBadgeRevalHours');
    fmtReval('#txtAcsUserBadgeRevalMinutes');
}

function revalSum() {
    var days = parseInt($('#txtAcsUserBadgeRevalDays').val());
    var hours = parseInt($('#txtAcsUserBadgeRevalHours').val());
    var mins = parseInt($('#txtAcsUserBadgeRevalMinutes').val());

    return (days * 24 * 60) + (hours * 60) + mins;
}

//RDD fix performance
function getDataGetAcsBadge(result) {

    // Remove overlay
    $('#divKeyOverlay #overlay_badge_acsPerson').remove();
    allAcsBadge = result;
    $("#td_ddlAcsUserBadge").html('');
    $("#td_ddlAcsUserBadge").append('<select class="chosen form_acsPerson" multiple="true" style="display:none" id="ddlAcsUserBadge" data-placeholder="§§MSG/SELECT_BADGE"></select>');
    if (result.length == 0)
        $("#ddlAcsUserBadge").append('<option value="">§§MSG/NOT_BADGE</option>');
    else {
        var badgeByType = _.groupBy(result, "AcsBadgeTypeName");

        $.each(badgeByType, function (index, value) {
            var optGr = "";
            var optGrCurUserBadgeIDs = "";
            var optGrCurUserBadgeIDsToSelectdID = "";
            $.each(value, function (index2, value2) {
                var abid = value2.AcsBadgeID;
		//RDD gestione visibilità badge tenant corrente
                var display = curBadgeTenantIDs.includes(abid) ? 'display: block' : 'display: none';
                if (curUserBadgeIDs.includes(abid)) {
                    if (curUserBadgeIDsToSelectdID.includes(abid)) {
                        optGrCurUserBadgeIDsToSelectdID += '<option value="' + abid + '" selected style="' + display + '">' + value2.AcsBadgeTypeName + ' - ' + value2.AcsBadgeSN + '</option>';

                        addAcsBadgeStruct(abid);
                        var b = acsBadge[abid];
                        b[strUserBadge] = curUserBadgeToSelectdID[abid];
                        curBadgeIDs.push(abid);
                        _api("getList", "AcsBadgeCategory", "AcsBadgeCategoryGet", "0/" + abid + "/0/0/0", getAcsBadgeCategory);
                        
                        _api("getList", "AcsAuthBadgeGroup", "AcsAuthBadgeGroupGet", "0/" + abid + "/0/0/0", getAcsAuthBadgeGroup);
                        if (b.badge.AcsBadgeClassificationID) {
                            _api("getList", "AcsBadgeClassification", "AcsBadgeClassificationGet", (b.badge.AcsBadgeClassificationID ? b.badge.AcsBadgeClassificationID : -1) +
                                "/NULL/0/0", setColorGetAcsBadgeClassification(b.badge.AcsBadgeID));
                        }
                    } else
                        optGrCurUserBadgeIDs += '<option value="' + abid + '" disabled style="' + display + '">' + value2.AcsBadgeTypeName + ' - ' + value2.AcsBadgeSN + '</option>';
                } else {
                    optGr += '<option value="' + abid + '" style="' + display + '">' + value2.AcsBadgeTypeName + ' - ' + value2.AcsBadgeSN + '</option>';
                }

            });
            $("#ddlAcsUserBadge").append('<optGroup label="' + index + '">' + optGrCurUserBadgeIDsToSelectdID + optGr + optGrCurUserBadgeIDs + '</optGroup>');
        });

        $("#ddlAcsUserBadge").chosen(
            {
                //width: "40vw",
                inherit_select_classes: true
            }
        ).change(function (e) {
            //RDD Mi indica i value delle option selezionate
            //alert($(this).val());
            curBadgeIDs = $(this).val();

            //RDD gestione visibilità badge tenant corrente
            //RDD rimuovo l'icona di close se il badge assegnato all'utente non è presente tra quelli del tenant attuale
            $.each($('#ddlAcsUserBadge').find('optgroup, option'), function (index, value) {
                if (!curBadgeTenantIDs.includes(parseInt($(value).val()))) {
                    $("#ddlAcsUserBadge_chosen").find('[data-option-array-index="' + index + '"]').hide();
                }
            });

            $('#ddlAcsUserBadge_chosen').find('.search-choice span').mousedown(function (e) {
                e.stopPropagation();
            });
            $.each($('#ddlAcsUserBadge_chosen').find('.search-choice span'), function (index, value) {
                $(value).off("mousedown");
                $(value).mousedown(function (e) {
                    e.stopPropagation();
                });
                $(value).off("click");
                var arrIndSpan = $(value).parent().find('a').first().data("option-array-index");
                var acsBadgeIDSpan = $('#ddlAcsUserBadge').find('optgroup, option').eq(arrIndSpan).val();
                $(value).attr("id", "ddlAcsUserBadge_chosen_span_" + acsBadgeIDSpan);
                $(value).click(function (e) {
                    if (curBadgeID != 0)
                        storeTabKey();
                    e.stopPropagation();
                    $("#divPendingUpdates").hide();
                    $("#divKeyOverlay").hide();
                    var lLi = $(value).parent().parent().find('li');
                    $.each(lLi, function (i, v) {
                        $(v).removeClass("selected_chosen_choices");
                    });
                    $(value).parent().addClass("selected_chosen_choices");
                    var arrInd = $(value).parent().find('a').first().data("option-array-index");
                    var acsBadgeID = $('#ddlAcsUserBadge').find('optgroup, option').eq(arrInd).val();
                    curBadgeID = acsBadgeID;
                    addAcsBadgeStruct(acsBadgeID);
                    var b = acsBadge[acsBadgeID];
                    var b_b = b[strBadge];
                    var b_ub = b[strUserBadge];

                    $('#txtAcsBadgeTypeName').html(b_b.AcsBadgeTypeName);

                    // AcsBadgeClassificationID == -1 per sapere se posso gestire i badge senza classificazione
                    _api("getList", "AcsBadgeClassification", "AcsBadgeClassificationGet",
                        (b_b.AcsBadgeClassificationID ? b_b.AcsBadgeClassificationID : -1) + "/NULL/0/0",
                            setColorGetAcsBadgeClassification(b_b.AcsBadgeID), null, true);

                    var color = b.AcsBadgeClassificationColor;
                    if (color) {
                        $('#txtAcsBadgeClassificationName').html(b.AcsBadgeClassificationName);

                        $('#txtAcsBadgeClassificationName').css("background-color", color);
                        $('#txtAcsBadgeClassificationName').css("color", invertColor(color, true));
                    }
                    else {
                        $('#txtAcsBadgeClassificationName').html("");
                    }
                    $('#lblBadgeTenantName').html(b_b.TenantName);
                    $('#txtAcsBadgeCode').html(b_b.AcsBadgeCode);
                    $('#txtAcsBadgeCode2').html(b_b.AcsBadgeCode2);
                    $('#txtAcsBadgeSN').html(b_b.AcsBadgeSN);
                    var ds = b_ub.AcsUserBadgeDateStart == null ? ["", ""] : b_ub.AcsUserBadgeDateStart.split(" ");
                    var de = b_ub.AcsUserBadgeDateEnd == null ? ["", ""] : b_ub.AcsUserBadgeDateEnd.split(" ");
                    $('#txtAcsUserBadgeDateStart').val(ds[0]);
                    $('#txtAcsUserBadgeDateEnd').val(de[0]);
                    $('#txtAcsUserBadgeDateStart_Time').val(ds[1]);
                    $('#txtAcsUserBadgeDateEnd_Time').val(de[1]);

                    if (b_ub.AcsUserID == 0)
                        $("#chkAcsUserBadgeActive")[0].checked = true; // badge appena assegnato, imposto il valore di default
                    else
                        $("#chkAcsUserBadgeActive")[0].checked = b_ub.AcsUserBadgeActive;

                    $("#chkAcsUserBadgeOffline")[0].checked = b_ub.AcsUserBadgeOffline;


                    if (b.badge.AcsBadgeTypeID == cliqAcsBadgeTypeID || b.badge.AcsBadgeTypeID == iseoMobileAcsBadgeTypeID) {
                        $('.trAcsUserBadgeRevalHours').show();
                        $('.trAcsUserBadgeOffline').hide();

                        revalExtract(b_ub.AcsUserBadgeRevalHours);
                    }
                    else {
                        $('.trAcsUserBadgeRevalHours').hide();
                        $('.trAcsUserBadgeOffline').show();
                    }
                    if (b.badge.AcsBadgeTypeID == MobileAcsBadgeTypeID && EnableTokenMobile) {
                        $('#btnSendToken').show();

                    }
                    else {
                        $('#btnSendToken').hide();
                    }

                    //Categorie
                    $("#td_ddlAcsBadgeCategory").html('');
                    $("#td_ddlAcsBadgeCategory").append('<select class="chosen form_acsPerson" multiple="true" style="display:none" id="ddlAcsBadgeCategory" data-placeholder="§§MSG/SELECT_CATEGORY"></select>');
                    if (allAcsCategory.length == 0)
                        $("#ddlAcsBadgeCategory").append('<option value="">§§MSG/NOT_CATEGORY</option>');
                    else {
                        //var badgeByType = _.groupBy(allAcsCategory, "AcsBadgeTypeName");
                        var optGr = "";
                        $.each(allAcsCategory, function (index2, value2) {
                            var che = acsBadge[acsBadgeID][strCategL][value2.AcsCategoryID][strCateg].checked;
                            var strChe = che ? "selected" : "";
                            optGr += '<option value="' + value2.AcsCategoryID + '" ' + strChe + '>' + value2.AcsCategoryName + '</option>';
                        });
                        $("#ddlAcsBadgeCategory").append(optGr);
                        $("#ddlAcsBadgeCategory").chosen(
                            {
                                //width: "40vw",
                                inherit_select_classes: true
                            }
                        ).change(function (e) {
                            var scCat = $('#ddlAcsBadgeCategory_chosen .search-choice');
                            $.each(scCat, function (ii, vv) {
                                var arrIndCat = $(vv).find('a').first().data("option-array-index");
                                var acsCatID = $('#ddlAcsBadgeCategory').find('option').eq(arrIndCat).val();
                                var color = acsBadge[acsBadgeID][strCategL][acsCatID][strCateg].AcsCategoryColor;
                                $(vv).css("background-color", color);
                                $(vv).find("span").css("color", invertColor(color, true));
                            });
                            curCategoryIDs = $(this).val();
                            $('#ddlAcsBadgeCategory_chosen .search-choice').tooltipster({
                                animation: 'fade',
                                contentAsHTML: true,
                                delay: 200, interactive: true,
                                theme: 'tooltipster-punk',
                                functionBefore: tooltipAcsCategoryOpen($(this).val(), acsBadgeID),
                                functionAfter: tooltipAcsCategoryClose($(this).val(), acsBadgeID),
                                debug: false
                            });
                        });
                        $('#ddlAcsBadgeCategory').trigger("chosen:updated").change();
                    }

                    //Zone
              /*
                    $("#td_ddlAcsBadgeGroup").html('');
                    $("#td_ddlAcsBadgeGroup").append('<select class="chosen form_acsPerson" multiple="true" style="display:none" id="ddlAcsBadgeGroup" data-placeholder="§§MSG/SELECT_ZONE"></select>');
                    if (allAcsGateGroup.length == 0)
                        $("#ddlAcsBadgeGroup").append('<option value="">§§MSG/NOT_ZONE</option>');
                    else {
                        var ar = _.groupBy(allAcsGateGroup, "AcsGateGroupLocationID");
                        $.each(ar, function (index, value) {
                            var locaName = value[0].AcsGateGroupLocationName;
                            var optGr = "";
                            $.each(value, function (index2, value2) {
                                var che = acsBadge[acsBadgeID][strGroupL][value2.AcsGateGroupID][strGroup].checked;
                                var strChe = che ? "selected" : "";
                                optGr += '<option value="' + value2.AcsGateGroupID + '" ' + strChe + '>' + locaName + ' - ' + value2.AcsGateGroupName + '</option>';
                            });
                            $("#ddlAcsBadgeGroup").append('<optGroup label="' + locaName + '">' + optGr + '</optGroup>');
                        });
                        $("#ddlAcsBadgeGroup").chosen(
                            {
                                //width: "40vw",
                                inherit_select_classes: true
                            }
                        ).change(function (e) {
                            //RDD Mi indica i value delle option selezionate
                            //alert($(this).val());
                            curGroupIDs = $(this).val();
                            $('#ddlAcsBadgeGroup_chosen .search-choice').tooltipster({
                                animation: 'fade',
                                //content: '<table><tr><td>Feriale</td><td><input name="chkAcsTime" class="formCheckbox" type="checkbox" /></td></tr><tr><td>Feriale</td><td><input name="chkAcsTime" class="formCheckbox" type="checkbox" /></td></tr></table>',
                                contentAsHTML: true,
                                delay: 200, interactive: true,
                                theme: 'tooltipster-punk',
                                functionBefore: tooltipAcsTimeOpen($(this).val(), acsBadgeID),
                                functionAfter: tooltipAcsTimeClose($(this).val(), acsBadgeID),
                                debug: false
                            });
                        });
                        $('#ddlAcsBadgeGroup').trigger("chosen:updated").change();

                        //RDD permette di selezionare tutte le option della option group cliccata
                        $('#ddlAcsBadgeGroup_chosen').on('click', '.group-result', function () {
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
              */

                    lockBadge(b_b.AcsBadgeTenantID, b.managedBadgeClass);
                });
            });
            //curBadgeIDs.forEach(function (item){
            //    var acsBadgeID = parseInt(item);
            //    if (!(acsBadgeID in acsBadge)) {
            //        $("#ddlAcsUserBadge_chosen_span_" + acsBadgeID).click();
            //        return;
            //    }
            //})
            
        });
        $('#ddlAcsUserBadge').trigger("chosen:updated").change();

        $(document).ajaxStop(function () {
            $(this).unbind("ajaxStop");
            $("#btnConfirm")[0].className = "formButton";
        });

    }
}

var tooltipAcsCategoryOpen = function (acsCategoryIDs, acsBadgeID) {
    return function (instance, helper) {
        var arrInd = $(instance.elementOrigin()).find('a').first().data("option-array-index");
        var acsCategoryID = $('#ddlAcsBadgeCategory').find('option').eq(arrInd).val();
        var tempInput = "";
        var cat = acsBadge[acsBadgeID][strCategL][acsCategoryID][strCateg];
        var acsTimeGroup = acsBadge[acsBadgeID][strCategL][acsCategoryID][strGroupL];
        var validDa = '§§TBL/CAT_DATE_FROM ' + cat.AcsCategoryDateStart + ' §§TBL/CAT_DATE_TO ' + cat.AcsCategoryDateEnd;
        var ds = cat.AcsCategoryDateStart;
        var de = cat.AcsCategoryDateEnd;
        if (ds == null && de == null) {
            validDa = "§§TBL/CAT_VAL_ALWAYS";
        } else if (ds != null) {
            validDa = "§§TBL/CAT_DATE_FROM " + ds;
        } else if (de != null) {
            validDa = "§§TBL/CAT_DATE_TO " + de;
        }
        tempInput += '<tr><td colspan=2>' + validDa + '</td></tr>';
        acsTimeGroup.forEach(function (value, index) {
            var grName = value[strGroup].AcsGateGroupName;
            var listTimeNAme = [];
            value[strTimeL].forEach(function (value2, index2) {
                listTimeNAme.push(value2.AcsTimeName);
            });
            tempInput += '<tr><td style=" min-width:6vw">' + grName + '</td><td >' + listTimeNAme.join(";") + '</td></tr>';
        });
        instance.content('<table id="tooltipAcsCategory_' + acsCategoryID + '">' + tempInput + '</table>');

    };
};
var tooltipAcsCategoryClose = function (acsCategoryIDs) {
    return function (instance, helper) {
    };
};
var tooltipAcsTimeOpen = function (acsGateGroupIDs, acsBadgeID) {
    return function (instance, helper) {
        //alert(acsGateGroupID);
        var arrInd = $(instance.elementOrigin()).find('a').first().data("option-array-index");
        var acsGateGroupID = $('#ddlAcsBadgeGroup').find('optgroup, option').eq(arrInd).val();
        var tempInput = "";
        var acsTimeGroup = acsBadge[acsBadgeID][strGroupL][acsGateGroupID][strTimeL];
        acsTimeGroup.forEach(function (value, index) {
            var checkInput = value.checked ? "checked" : "";
            tempInput += '<tr><td style=" min-width:6vw">' + value.AcsTimeName + '</td><td><input name="chkAcsTime_' + acsGateGroupID + '_' + value.AcsTimeID + '" class="formCheckbox" type="checkbox" ' + checkInput + ' onclick="checkAcsTime(' + acsBadgeID + ',' + acsGateGroupID + ',' + value.AcsTimeID + ',this.checked)"/></td></tr>';
        });
        instance.content('<table id="tooltipAcsGateGroup_' + acsGateGroupID + '">' + tempInput + '</table>');

    };
};
var tooltipAcsTimeClose = function (acsGateGroupIDs, acsBadgeID) {
    return function (instance, helper) {
    };
};
function checkAcsTime(acsBadgeID, acsGateGroupID, acsTimeID, checked) {
    //alert(acsGateGroupID + ' ' + acsTimeID);
    var t = acsBadge[acsBadgeID][strGroupL][acsGateGroupID][strTimeL][acsTimeID];
    t.checked = checked;
}
//FG
function CreateTokenMobile() {
    _api("GetIntObj", "AcsUserBadgeDelivery", "AcsUserBadgeDeliveryUpd", {
        AcsUserBadgeDeliveryID: 0,
        AcsUserID: selectedID(),
        AcsBadgeID: curBadgeID,
        AcsUserLastName: $("#txtAcsUserLastName")[0].value,
        AcsUserName: $("#txtAcsUserName")[0].value,
        AcsUserEmail: $("#txtAcsUserEmail")[0].value,
        // AcsUserPhone: $("#txtAcsUserPhone")[0].value,
        AcsUserIdentCode: $("#txtAcsUserIdentCode")[0].value,
    }, itemUpdDelivery);
}
function itemUpdDelivery(result) {
    if (result > 0) {
        alert("Email con token inviata");
    } else {
        alert("Errore Email con token non inviata");
    }
}


function BtnSendToken() {
    CreateTokenMobile();

}
function dataGetAcsBadge() { // chri
    _api("getList", "AcsBadge", "AcsBadgeGet", "0/NULL/NULL/NULL/0/NULL/0/0/0", getDataGetAcsBadge);
}

function getDataGetAcsTime(result) {
    allAcsTime = result;
    dataGetAcsGateGroup();
}

function dataGetAcsTime() {
    curBadgeID = 0;
    curBadgeIDs = [];
    curCategoryIDs = [];
    curGroupIDs = [];
    _api("getList", "AcsTime", "AcsTimeGet", "0/NULL/NULL/NULL/0/0", getDataGetAcsTime);  // probailw solo zone dA togliere ...
}

function getAcsUserBadgeAssigned(result) {
    if (result.length > 0) {
        $('#ddlAcsUserBadge option').removeAttr('disabled');
        var listAcsBadgeToDisabled = $('#ddlAcsUserBadge option');
        $.each(result, function (index, value) {
            curUserBadgeIDs.push(value.AcsBadgeID);
        });
    }
}

function dataGetAcsUserBadgeAssigned() {
    curUserBadgeIDs = [];
    _api("getList", "AcsUserBadge", "AcsUserBadgeGet", "0/0/0/NULL/NULL/NULL/NULL/0/0", getAcsUserBadgeAssigned);
}

//RDD gestione visibilità badge tenant corrente
function dataGetAcsBadgeTenant() {
    _api("getList", "AcsBadge", "AcsBadgeGet", "0/NULL/NULL/NULL/0/NULL/0/0/0", getDataGetAcsBadgeTenant);
}
function getDataGetAcsBadgeTenant(result) {
    allAcsBadgeTenant = result;
    $.each(result, function (index, value) {
        curBadgeTenantIDs.push(value.AcsBadgeID);
    });
}
function getAcsUserBadgeAssignedToSelectdID(result) {
    if (result.length > 0) {
        $.each(result, function (index, value) {
            curUserBadgeToSelectdID[value.AcsBadgeID] = value;
            curUserBadgeIDsToSelectdID.push(value.AcsBadgeID);
        });
    }
}

function dataGetAcsUserBadgeAssignedToSelectdID(selID) {
    curUserBadgeIDsToSelectdID = [];
    curUserBadgeToSelectdID = [];
    _api("getList", "AcsUserBadge", "AcsUserBadgeGet", "0/" + selID + "/0/NULL/NULL/NULL/NULL/0/0", getAcsUserBadgeAssignedToSelectdID);
}

function getDataGetAcsGateGroup(result) {
    allAcsGateGroup = result;
    $.each(allAcsGateGroup, function (index2, value2) {
        var tim = [];
        $.each(allAcsTime, function (index3, value3) {
            var checkAcsTime = { 'AcsTimeID': value3.AcsTimeID, 'AcsTimeName': value3.AcsTimeName, 'checked': false };
            tim[value3.AcsTimeID] = checkAcsTime;
        });
        var tt = [];
        var ttt = _.findWhere(allAcsGateGroup, { AcsGateGroupID: value2.AcsGateGroupID });
        ttt["checked"] = false;
        tt[strGroup] = ttt;
        tt[strTimeL] = tim;
        acsTimeGateGroup[value2.AcsGateGroupID] = tt;
    });
    dataGetAcsCategory();
}

function dataGetAcsGateGroup() {
    _api("getList", "AcsGateGroup", "AcsGateGroupGet", "0/NULL/0/NULL/0/0", getDataGetAcsGateGroup);   // chri
}

function getDataGetAcsCategory(result) {
    allAcsCategory = result;
    _api("getList", "AcsTimeCategoryGroup", "AcsTimeCategoryGroupGet", "0/0/0/0/0/0/0", getDataGetAllAcsTimeCategoryGroup);   // chri
}

function getDataGetAllAcsTimeCategoryGroup(result) {
    var cat = [];
    $.each(allAcsCategory, function (index9, categ) {
        var gg = [];
        var cat_gro = _.where(result, { AcsCategoryID: categ.AcsCategoryID });
        var gro = [];
        var gro_tim = _.groupBy(cat_gro, "AcsGateGroupID");
        $.each(gro_tim, function (index2, listTimxGro) {
            var tim = [];
            $.each(listTimxGro, function (index3, listTime) {
                var acsTime = { 'AcsTimeID': listTime.AcsTimeID, 'AcsTimeName': listTime.AcsTimeName };
                tim[listTime.AcsTimeID] = acsTime;
            });
            var tt = [];
            tt[strGroup] = _.findWhere(allAcsGateGroup, { AcsGateGroupID: parseInt(index2) });
            tt[strTimeL] = tim;
            gro[index2] = tt;
        });
        var tgg = _.findWhere(allAcsCategory, { AcsCategoryID: categ.AcsCategoryID });
        tgg["checked"] = false;
        gg[strCateg] = tgg;
        gg[strGroupL] = gro;

        cat[categ.AcsCategoryID] = gg;
    });
    acsTimeCategoryGroup = cat;
}

function dataGetAcsCategory() {
    _api("GetList", "AcsCategory", "AcsCategoryGet", "0/NULL/NULL/NULL/NULL/0/0", getDataGetAcsCategory);  // chri
}

function RefreshBadgePendingUpdates() {

    if (!curBadgeID)
        return;

    _api("GetInt", "AcsBadge", "AcsBadgePendingUpdatesGet", curBadgeID, function (result) {
        if (result > 0)
            $("#divPendingUpdates").show();
        else
            $("#divPendingUpdates").hide();
    });
}

//FR
function DataGetAcsCompany() {
   
    _api("getList", "AcsCompany", "AcsCompanyGet", "0/NULL/NULL/0/0", getDataGetAcsCompany);
}
function getDataGetAcsCompany(result) {
    allAcsCompany = result;
    allAcsCompany2 = result;
}

function DataGetAcsRole() {

    _api("getList", "AcsRole", "AcsRoleGet", "0/NULL/NULL/0/0", getDataGetAcsRole);
}
function getDataGetAcsRole(result) {
    allAcsRole = result;
    allAcsRole2 = result;
}


function LOL(res) {
    console.log(res)
    debugger;
}
$(document).ready(function () {
    if (importEnable == "True") {
        $('#btnImport').show();

    }
    else {
        $('#btnImport').hide();
    }
    searchTextAcsUserID = getParam("id") ? getParam("id") : 0;
 

    //FR 
    DataGetAcsCompany();
    DataGetAcsRole();
   // EnableTokenMobile = <%=this.EnableTokenMobile %>;
    LoadPresetViewTable();

    $("#txtAcsUserBirthDate").datepicker({
        format: dateFormatNumericString,
        language: datePickerLanguage,
        autoclose: true,
        todayHighlight: true,
        toggleActive: false
    });

    $('#txtAcsUserBirthDate').click(function () {
        $('#txtAcsUserBirthDate').datepicker('show');
    });

    $("#txtAcsUserStartWorkDate").datepicker({
        format: dateFormatNumericString,
        language: datePickerLanguage,
        autoclose: true,
        todayHighlight: true,
        toggleActive: false
    });

    $('#txtAcsUserStartWorkDate').click(function () {
        $('#txtAcsUserStartWorkDate').datepicker('show');
    });

    $("#txtAcsUserEndWorkDate").datepicker({
        format: dateFormatNumericString,
        language: datePickerLanguage,
        autoclose: true,
        todayHighlight: true,
        toggleActive: false
    });

    $('#txtAcsUserEndWorkDate').click(function () {
        $('#txtAcsUserEndWorkDate').datepicker('show');
    });


    $("#txtAcsUserBadgeDateStart").datepicker({
        format: dateFormatNumericString,
        language: datePickerLanguage,
        autoclose: true,
        todayHighlight: true,
        toggleActive: false,
        orientation: "top"
    });

    $('#txtAcsUserBadgeDateStart').click(function () {
        $('#txtAcsUserBadgeDateStart').datepicker('show');
    });

    $("#txtAcsUserBadgeDateEnd").datepicker({
        format: dateFormatNumericString,
        language: datePickerLanguage,
        autoclose: true,
        todayHighlight: true,
        toggleActive: false,
        orientation: "top"
    });

    $('#txtAcsUserBadgeDateEnd').click(function () {
        $('#txtAcsUserBadgeDateEnd').datepicker('show');
    });

    $('#txtAcsUserBadgeDateStart_Time').clockpicker({
        placement: 'top',
        align: 'right',
        autoclose: true,
        'default': '00:00'
    });
    $('#txtAcsUserBadgeDateEnd_Time').clockpicker({
        placement: 'top',
        align: 'right',
        autoclose: true,
        'default': '23:59'
    });

    $("#searchAcsUserStartWorkDate").datepicker({
        format: dateFormatNumericString,
        language: datePickerLanguage,
        autoclose: true,
        todayHighlight: true,
        toggleActive: false,
      

    }).on("changeDate", function (e) {
      
        var date = e.date.format("MMddyyyyHHmmss");
        searchTextAcsUserStartWorkDate = date;
        onSearchUserStartWorkDate();
    });

    $('#searchAcsUserStartWorkDate').click(function () {
        $('#searchAcsUserStartWorkDate').datepicker('show');
    });

    $("#searchAcsUserEndWorkDate").datepicker({
        format: dateFormatNumericString,
        language: datePickerLanguage,
        autoclose: true,
        todayHighlight: true,
        toggleActive: false
    }).on("changeDate", function (e) {

        var date = e.date.format("MMddyyyyHHmmss");
        searchTextAcsUserEndWorkDate = date;
        onSearchUserEndWorkDate();
    });

    $('#searchAcsUserEndWorkDate').click(function () {
        $('#searchAcsUserEndWorkDate').datepicker('show');
    });
 
    // Inizializzazione // tab
    stickyTable = new StickyTable('tblData', nameUniqueTable)
    dataGetAcsUserTenant();
    dataGetAcsUserLookup();

    dataGetAcsTime();
    dataGetAcsUserBadgeAssigned();
    //RDD gestione visibilità badge tenant corrente
    dataGetAcsBadgeTenant();

   

    // Settaggio observable-List
    $(document).ajaxStop(function () {
        $(this).unbind("ajaxStop");

        setTimeout(function () { dataGetAcsBadge(); }, 500);
        setInterval(function () { RefreshBadgePendingUpdates(); }, 5000);
        // buildVmEval = "self.AcsGateGroupLocation = ko.observableArray(" + JSON.stringify(AcsGateGroupLocation) + ");";
        buildVmEval = "self.allAcsCompany = ko.observableArray(" + JSON.stringify(allAcsCompany) + "); " +
            "self.selectedAcsCompanyID = ko.observable(); " +
            "self.allAcsRole = ko.observableArray(" + JSON.stringify(allAcsRole) + "); " +
            "self.selectedAcsRoleID = ko.observable(); " +
            "self.allAcsTenants = ko.observableArray(" + JSON.stringify(allAcsTenants) + "); " +
            "self.selectedAcsTenantID = ko.observable(); " +
            "self.allAcsUserType = ko.observableArray(" + JSON.stringify(allAcsUserType) + "); " +
            "self.selectedAcsUserTypeID = ko.observable(); " +
            "self.allAcsGender = ko.observableArray(" + JSON.stringify(allAcsGender) + "); " +
            "self.selectedAcsGenderID = ko.observable();";

        pagingPageSize = pageSize;
        getNextPage();
        setDefaultFocus();

        // Attiva zona-filtro
        initFilterPanel(filterConfig,'filterPanel');

    });


});


function uploadDealcsv() { };
var csvdata;
/*------ Method for read uploded csv file ------*/
uploadDealcsv.prototype.getCsv = function (e) {

    let input = document.getElementById('dealCsv');
    input.addEventListener('change', function () {

        if (this.files && this.files[0]) {

            var myFile = this.files[0];

            var reader = new FileReader();

            reader.addEventListener('load', function (e) {

                csvdata = e.target.result;


            });
            reader.readAsDataURL(myFile);
            //reader.readAsBinaryString(myFile);
        }
    });



}

function successUpload(result) {
    if (result == -1) {
        bootbox.alert("§§MSG/TIMEOUT");
    }
    else if (result.Code == -1) {
        bootbox.alert("§§MSG/NUMBER_RANGE");
    }
    else if (result.Code == -2) {
        bootbox.alert("§§MSG/CSV_FORMAT");
    }
    else if (result.Code == 0) {
        bootbox.alert({
            message: "§§MSG/SUCCESS",
            callback: function () {
                location.reload(true);
            }
        });

    }
    else {
        // alert("Error at row " + result.Code + ", ColumnName " + result.Message + ", Value "+ result.Value)
        bootbox.alert("§§MSG/CSV_ERROR".format(result.Code, result.Message, result.Value));
    }
    // location.reload();

}

var parseCsv = new uploadDealcsv();
parseCsv.getCsv();

function btnImportClick() {
    $('#modalCsv').modal('show');
}

function setRevalInfo() {

    var rDays, rHours, rMins;

    rDays = $('#txtAcsUserBadgeRevalDays').val();
    rDays = rDays == '' ? 0 : rDays;
    rDays = parseInt(rDays, 10);

    rHours = $('#txtAcsUserBadgeRevalHours').val();
    rHours = rHours == '' ? 0 : rHours;
    rHours = parseInt(rHours, 10);

    rMins = $('#txtAcsUserBadgeRevalMinutes').val();
    rMins = rMins == '' ? 0 : rMins;
    rMins = parseInt(rMins, 10);

    if (rDays == 0 && rHours == 0 && rMins == 0)
        $('#revalInfo').text('§§MSG/BADGE_REVAL_OFF');
    else
        $('#revalInfo').text('§§MSG/BADGE_REVAL_INFO');
}

// formattazione a 2 cifre se intero
function fmtReval(objName) {
    var inputValue = $(objName).val().trim();
    var intValue;

    if (inputValue === '') {
        $(objName).val('00');
    } else {
        intValue = parseInt(inputValue, 10);

        if (!isNaN(intValue) && intValue >= 0)
            $(objName).val((intValue < 10) ? `0${intValue}` : `${intValue}`);
    }

    setRevalInfo();
}

$(document).on('blur', '#txtAcsUserBadgeRevalDays,#txtAcsUserBadgeRevalHours,#txtAcsUserBadgeRevalMinutes', function (e) {
    fmtReval('#' + e.currentTarget.id);
});

$(document).on('click', '#btnSendCsv', function () {
    if (importEnable == "True") {
        if (csvdata != null) _api("GetObjObj", "AcsUser", "AcsUserCSVUpload", getBase64Data(csvdata), successUpload);

        $('#modalCsv').modal('hide');
    }
});


// TABLE

// Api lookup Tenant active - Gender-type
function dataGetAcsUserTenant() {
    _api("getList", "Tenant", "TenantGet", "0/NULL/0/0", getTenant);
}
function dataGetAcsUserLookup() {
    _api("getObj", "LookupService", "LookupServiceGet","", getLookup);
}

// Caricamento lookup Gender-type
function getLookup(res) {
    allAcsGender = allAcsGender2 = res.Genders;
    allAcsUserType = allAcsUserType2 = res.AcsUserType;
}

/*  Funzioni che mappano le liste per select e checbox */
function reduceSelect(type) {

    return tenants.map(tenant => ({
        text: tenant.TenantName,
        value: tenant.TenantID
    }));
}
function reduceSelectRole(list) {
    return list.map(item => ({
        text: item.AcsRoleName,
        value: item.AcsRoleID,
    }));
}
function reduceSelectGeneral(list) {

    return list.map(item => ({
        text: item.Name,
        value: item.Id,
    }));
}
function reduceSelectCompany(list) {

    return list.map(item => ({
        text: item.AcsCompanyName,
        value: item.AcsCompanyID,
    }));
}

/*  Apertura filtro  */
function openFilterTable() {

    // initFilterPanel(filterConfig,'filterPanel');
    // filterTableTrDiv.show-filter
    const df = document.getElementById('filterTable_user');
    df.classList.toggle('show-filter');
  
}

// VARIABILE DI CONFIGUARZIONE
const filterConfig = [
    {
        field: "id",
        label: "§§TBL/ID",
        order: "AcsUserID",
        get filter_value() { return searchTextAcsUserID; },
        set filter_value(value) { return searchTextAcsUserID = value; },

        type: "number",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro ID: ${value}`)
    },
    {
        field: "tenant",
        label: "§§TBL/TENANT",
        order: "TenantName",
        get filter_value() { return searchTextAcsTenant; },
        set filter_value(value) { return searchTextAcsTenant = value; },
 
        type: "checkbox",

        include: true,
        get filterOptions() { return reduceSelect(tenants); },
        funzioneCallback: (value) => console.log(`Filtro Tipologia utente: ${value}`)
    },
    {
        field: "terrCode",
        label: "§§TBL/TERRITORIALCODE",
        order: "TenantCodTerr",
        get filter_value() { return searchAcsUserTerrCode; },
        set filter_value(value) { return searchAcsUserTerrCode = value; },
        type: "text",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro Badge: ${value}`)
    },
    {
        field: "operUnit",
        label: "§§TBL/OPERUNIT",
        order: "AcsUserOperUnit",
        get filter_value() { return searchAcsUserOperUnit; },
        set filter_value(value) { return searchAcsUserOperUnit = value; },
        type: "text",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro Codice territoriale: ${value}`)
    },
    {
        field: "type",
        label: "§§TBL/TYPE",
        order: "AcsUserTypeID",
        get filter_value() { return searchTextAcsUserType; },
        set filter_value(value) { return searchTextAcsUserType = value; },
        type: "select",
        include: true,
        get filterOptions() { return reduceSelectGeneral(allAcsUserType2); },
        funzioneCallback: (value) => console.log(`Filtro Tipologia utente: ${value}`)
    },
    {
        field: "lastname",
        label: "§§TBL/LASTNAME",
        order: "AcsUserLastName",
        get filter_value() { return searchTextAcsUserLastName; },
        set filter_value(value) { return searchTextAcsUserLastName = value; },
        type: "text",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro Cognome: ${value}`)
    },
    {
        field: "name",
        label: "§§TBL/NAME",
        order: "AcsUserName",
        get filter_value() { return searchTextAcsUserName; },
        set filter_value(value) { return searchTextAcsUserName = value; },
        type: "text",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro Nome: ${value}`)
    },
    {
        field: "gender",
        label: "§§TBL/GENDER",
        order: "GenderID",
        get filter_value() { return searchAcsUserGender; },
        set filter_value(value) { return searchAcsUserGender = value; },
        type: "select",
        include: true,
        get filterOptions() { return reduceSelectGeneral(allAcsGender2); },
        funzioneCallback: (value) => console.log(`Filtro Genere: ${value}`)
    },
    {
        field: "birthPlace",
        label: "§§TBL/BIRTH_PLACE",
        order: "AcsUserBirthPlace",
        get filter_value() { return searchAcsUserBirthPlace; },
        set filter_value(value) { return searchAcsUserBirthPlace = value; },
        type: "text",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro luogo di nascita: ${value}`)
    },
    {
        field: "birthDate",
        label: "§§TBL/BIRTH_DATE",
        order: "AcsUserBirthDate",
        get filter_value() { return searchAcsUserBirthDate; },
        set filter_value(value) { return searchAcsUserBirthDate = value; },
        type: "date",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro luogo di nascita: ${value}`)
    },
    {
        field: "startDate",
        label: "§§TBL/START_WORK_DATE",
        order: "AcsUserStartWorkDate",
        get filter_value() { return searchTxtAcsUserStartWorkDate; },
        set filter_value(value) { return searchTxtAcsUserStartWorkDate = value; },

        type: "date",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro luogo di nascita: ${value}`)
    },
    {
        field: "endDate",
        label: "§§TBL/END_WORK_DATE",
        order: "AcsUserEndWorkDate",
        get filter_value() { return searchTxtAcsUserEndWorkDate; },
        set filter_value(value) { return searchTxtAcsUserEndWorkDate = value; },

        type: "date",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro luogo di nascita: ${value}`)
    },
    {
        field: "codFIsc",
        label: "§§TBL/FISCAL_CODE",
        order: "AcsUserFiscalCode",
        get filter_value() { return searchTextAcsUserFiscalCode; },
        set filter_value(value) { return searchTextAcsUserFiscalCode = value; },

        type: "text",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro codice fiscale: ${value}`)
    },
   
    {
        field: "company",
        label: "§§TBL/COMPANY",
        order: "AcsUserCompanyID",
        get filter_value() { return searchTextAcsUserCompany; },
        set filter_value(value) { return searchTextAcsUserCompany = value; },
        type: "checkbox",// "select",
        include: true,
        get filterOptions() { return reduceSelectCompany(allAcsCompany2); },

        funzioneCallback: (value) => console.log(`Filtro Azienda: ${value}`)
    },
    {
        field: "identCode",
        label: "§§TBL/IDENTCODE",
        order: "AcsUserIdentCode",
        get filter_value() { return searchAcsUserIdentCode; },
        set filter_value(value) { return searchAcsUserIdentCode = value; },

        type: "text",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro Azienda: ${value}`)
    },
    {
        field: "note",
        label: "Note",
        order: "AcsUserNote",
        filter_value: null,

        get filter_value() { return searchAcsUserNote; },
        set filter_value(value) { return searchAcsUserNote = value; },
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro Indirizzo email: ${value}`)
    },
    {
        field: "docNum",
        label: "§§TBL/DOCUMENT_NUMBER",
        order: "AcsUserDocumentNumber",
        get filter_value() { return searchTextAcsUserDocNum; },
        set filter_value(value) { return searchTextAcsUserDocNum = value; },

        type: "text",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro Indirizzo email: ${value}`)
    },
    {
        field: "email",
        label: "§§TBL/EMAIL",
        order: "AcsUserEmail",
        get filter_value() { return searchAcsUserEmail; },
        set filter_value(value) { return searchAcsUserEmail = value; },

        type: "text",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro Indirizzo email: ${value}`)
    },
    {
        field: "phone",
        label: "§§TBL/PHONE",
        order: "AcsUserPhone",
        get filter_value() { return searchAcsUserPhone; },
        set filter_value(value) { return searchAcsUserPhone = value; },
        type: "text",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro Telefono: ${value}`)
    },

    {
        field: "role",
        label: "§§TBL/ROLE",
        order: "AcsUserRoleID",
        get filter_value() { return searchTextAcsUserRole; },
        set filter_value(value) { return searchTextAcsUserRole = value; },

        type: "checkbox",// "select",
        include: true,
        get filterOptions() { return reduceSelectRole(allAcsRole2); },
        funzioneCallback: (value) => console.log(`Filtro Ruolo ${value}`)
    }

    
];


/*  Funzione di inizializzazione del filtro  */ // tab
function initFilterPanel(config, idFilterPanel) {
    stickyTable.initFilterPanel(config, idFilterPanel);
}


/*  TOOGLE ASC-DESC  */ // tab
function toggleDescAsc(event) {
    stickyTable.toggleDescAsc(event);
    var obj = mappingAcsPersonForSearch()
    _api("GetObjObj", "AcsUser", "AcsUserFilterGet", obj, getItem);
}

/*  RICARICA LA PAGINA CON L'INPUT NUMBER  numRecTotale */  // tab contatore
function newGet(e) {
    let value = parseInt(e.target.value);

    if (isNaN(value) || value < 1) {
        e.target.value = 1;
        value = 1;
    } else if (value > 100) {
        $.alert('ATTENZIONE: Per non appesantire l\'esperienza utente si consiglia di non superare le 100 righe', { type: 'warning', closeTime: 3000 });

    }
    e.target.blur();
    e.target.focus();
    pagingPageNumber = 0;
    pagingPageSize = value;
    LoadPresetViewTable();
    getNextPage();
}

/*  GESTISCE HIDDEN COLUMN CON CHECBOX NEI FILTRI */  // tab
function toogleColumn(e) {
    stickyTable.toogleColumn("user-", 'filterPanel', e);   
    //SavePresetViewTable();
}

// Load view column
function LoadPresetViewTable() { 
    usrCfgGet('AccessControlPerson.aspx', function (result) {
        this.presetFilter = result;     
    });
}

// Rendering view column  funzione aspx
function SetPresetViewTable(elements, data) {

    if (!loadPresetScheduled) {
        loadPresetScheduled = true;
        // Usa ko.tasks.schedule per eseguire la funzione dopo che tutti i binding sono completati.
        ko.tasks.schedule(function () {
            usrCfgGet('AccessControlPerson.aspx', function (result) {
                this.presetFilter = result;
                if (presetFilter != null) {
                    // Supponiamo che l'intera area dell'aggiornamento (ad esempio, la tabella) sia contenuta in un elemento con id "tableContainer"
                    var container = document.querySelector(".table-test");

                    if (container) {
                        // Nascondi il container per evitare il flickering durante l'update
                        container.style.visibility = "hidden";
                    }
                    let val = presetFilter.filter(x => x.UserCfgKeyName == nameFilterDB);
                    let hide = false;
                    if (val != null && val.length > 0) {
                        var userConfig = val[0].UserCfgValue;
                        Object.keys(userConfig).forEach(key => {
                            // Se il valore è false, aggiornare il checkbox e generare l'evento change
                            if (!userConfig[key]) {
                                hide = true;
                                let checkbox = document.getElementById(key);
                                if (checkbox) {
                                    $("#" + key).prop("checked", false);
                                    checkbox.dispatchEvent(new Event('change'));
                                }
                            }
                        });
                    }
                    if (hide) {
                        document.querySelector(".fa-eye").classList.add("hide-icon-eye");
                    } else {
                        document.querySelector(".fa-eye").classList.remove("hide-icon-eye");
                    }

                    // Una volta terminato l'update, ripristina la visibilità (questo genera un unico reflow)
                    if (container) {
                        container.style.visibility = "visible";
                    }
                }
                // Resetta il flag in modo da permettere chiamate future se l'array cambia.
                loadPresetScheduled = false;
            });
            loadPresetScheduled = false;
        });
    }      
}

// Save view column
function SavePresetViewTable() {

    const checkboxes = document.querySelectorAll('.filter-row-section-1 input[type="checkbox"]');
    const checkboxData = {};

    checkboxes.forEach(checkbox => {
        checkboxData[checkbox.id] = checkbox.checked;
    });

    const jsonString = JSON.stringify(checkboxData);

    usrCfgSetAllProps('AccessControlPerson.aspx', nameFilterDB, jsonString, function (result) {
        //console.log(result); // Stampalo per verificare il risultato
        if (result < 0) {
            console.error('Error on save selection.')
        }
    });
}



//  CIMITERO 
    /*  
    CIMITERO 
    

/* FUNZIONI Salvataggio e caricamento SHOW_FILTER * /
function LoadPresetViewTable2() {
    // per quelli disattivati li cerca e li setta false, azionando l'evento onchange di riferimento

    usrCfgGet('AccessControlPerson.aspx', function (result) {
        let val = result.filter(x => x.UserCfgKeyName == nameFilterDB);
        let hide = false
        if (val != null && val.length > 0) {
            var userConfig = val[0].UserCfgValue;
            Object.keys(userConfig).forEach(key => {
                // Se il valore è false
                if (!userConfig[key]) {
                    hide = true;
                    let checkbox = document.getElementById(key);
                    if (checkbox) {
                        $("#" + key).prop("checked", false);
                        // checkbox.click()
                        checkbox.dispatchEvent(new Event('change'));
                    }
                }
            });
        }
        if (hide) {
            document.querySelector(".fa-eye").classList.add("hide-icon-eye");
        } else {
            document.querySelector(".fa-eye").classList.remove("hide-icon-eye");
        }
    });
}

/*  Crea SELECT per filtro  * /
function createSelectFilter(item) {
    const inputElement = document.createElement('select');
    //inputElement.style.width = '100%';
    inputElement.required = true;

    const options = typeof item.filterOptions === 'function' ? item.filterOptions() : [];

    const placeholderOption = document.createElement('option');
    placeholderOption.value = "";
    placeholderOption.textContent = "Seleziona un'opzione ...";
    placeholderOption.style.color = 'grey';
    placeholderOption.selected = true;
    inputElement.appendChild(placeholderOption);

    options.forEach(opt => {
        const option = document.createElement('option');
        option.value = opt.value;
        option.textContent = opt.text;
        inputElement.appendChild(option);
    });
    inputElement.classList.add('formInput');

    return inputElement;
}

/*  Crea MULTI-SELECT/CHECKBOX per filtro  * /
function createMultiSelectFilter(item) {
    const inputElement = document.createElement('div');
    const options = typeof item.filterOptions === 'function' ? item.filterOptions() : item.filterOptions;

    options.forEach(opt => {
        const checkboxOption = document.createElement('input');
        checkboxOption.type = "checkbox";
        checkboxOption.value = opt.value;
        checkboxOption.classList.add('multiCheckbox');

        const optionLabel = document.createElement('label');
        optionLabel.appendChild(checkboxOption);
        optionLabel.appendChild(document.createTextNode(opt.text));

        checkboxOption.onchange = () => {
            const selectedValues = Array.from(inputElement.querySelectorAll('input:checked'))
                .map(cb => cb.value);
            item.funzioneCallback(selectedValues);
        };

        inputElement.appendChild(optionLabel);
    });

    inputElement.classList.add('tenant-check');
    inputElement.classList.add('formInput');

    return inputElement;
}

/*  Crea DATE FILTER per filtro  * /
function createDateFilter(item) {
    const wrapper = document.createElement('div');
    wrapper.style.display = "flex";
    wrapper.style.gap = '5px';

    const inputElement = document.createElement('input');
    inputElement.type = "date";
    inputElement.style.width = '80%';
    inputElement.classList.add('formInput');

    const vs_options = typeof item.filterOptions === 'function' ? item.filterOptions() :
        typeof item.filterOptions === 'object' ? item.filterOptions : [];

    const vsElement = document.createElement('select');
    vsElement.style.width = '20%';
    vsElement.classList.add('formInput');

    vs_options.forEach(opt => {
        const option = document.createElement('option');
        option.value = opt.value;
        option.textContent = opt.value;
        vsElement.appendChild(option);
    });

    vsElement.style.minWidth = '25px'
    wrapper.appendChild(vsElement);
    wrapper.appendChild(inputElement);
    vsElement.classList.add('formInput');
    inputElement.classList.add('formInput');

    return wrapper;
}

/*  Crea NUMBER per filtro  * /
function createNumberFilter(item) {
    const wrapper = document.createElement('div');
    wrapper.style.display = "flex";
    wrapper.style.gap = '5px';

    const inputElement = document.createElement('input');
    inputElement.type = "number";
    inputElement.style.width = '80%';
    inputElement.classList.add('formInput');

    const vs_options = typeof item.filterOptions === 'function' ? item.filterOptions() :
        typeof item.filterOptions === 'object' ? item.filterOptions : [];

    const vsElement = document.createElement('select');
    vsElement.style.width = '20%';
    vsElement.classList.add('formInput');

    vs_options.forEach(opt => {
        const option = document.createElement('option');
        option.value = opt.value;
        option.textContent = opt.value;
        vsElement.appendChild(option);
    });
    vsElement.style.minWidth = '25px'

    wrapper.appendChild(vsElement);
    wrapper.appendChild(inputElement);
    vsElement.classList.add('formInput');
    inputElement.classList.add('formInput');
    return wrapper;
}
    */
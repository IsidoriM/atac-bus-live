
var items;
var pageSize = 14;
var searchText = null;
var searchGivenNameText = null;
var searchSurnameText = null;

//RDD search
var searchFilterDeafult = {
    "searchText": null,
    "searchGivenNameText": null,
    "searchSurnameText": null
};
function searchFilterDeafultReset(elem, param) {
    eval(param + "=" + searchFilterDeafult[param]);
    $(elem).css("display", "none");
    pagingPageNumber = 0;
    getNextPage();
}

var roles, tenants, userTenants, badgeClasses, userBadgeClasses;
var buildVmEval;
var userTenantsViewModel, userBadgeClassesViewModel;
var originalRoleID = 0;
var originalRoleName = 0;
var pwdText = "";
var paramUserID = null;

document.getElementById("paging-control").innerHTML = pagingControlStr;

function itemUpd(result) {
    if (result > 0) {
        $.alert(msgDataUpdated, { type: 'success' });
        setNewItemMode();
        pagingPageNumber--;
        getNextPage();
    }
    else
        $.alert(msgDataUpdateError);
}

function selectedID() {
    var item = pagingViewModel.selected();
    if (item == null) return null;
    return typeof item.UserID == "function" ? item.UserID() : item.UserID;
}

function selectedExpireDate() {
    var item = pagingViewModel.selected();
    if (item == null) return null;
    if (item.UserExpireDate == null) return null;
    return item.UserExpireDate.formatDate(dateFormatString)
}

function setDefaultFocus() {
    setTimeout(function () { $("#txtUserName")[0].focus() }, 100);
}

function setNewItemMode() {
    pagingViewModel.select(-1, null);
    $("#txtUserName").removeAttr('disabled');
    $("#ddlUserRoleID").removeAttr('disabled');
    $("#txtUserName")[0].value = "";
    $("#txtUserGivenName")[0].value = "";
    $("#txtUserSurname")[0].value = "";
    $("#txtUserFiscalCode")[0].value = "";
    $("#ddlUserRoleID")[0].selectedIndex = 0;
    $("#ddlUserTenantID")[0].selectedIndex = -1;
    $("#btnNew")[0].style.visibility = "hidden";
    $("#btnConfirm")[0].value = "§§BTN/CREATE";
    $("#btnDelete")[0].className = "formButtonDisabled";
    $("#btnChangePwd")[0].className = "formButtonDisabled";
    $("#txtUserEmail")[0].value = "";
    $("#txtUserPhone")[0].value = "";
    $("#txtUserEmail2")[0].value = "";
    $("#txtUserPhone2")[0].value = "";
    $("#txtUserCompany")[0].value = "";
    $("#txtUserNotes")[0].value = "";
    $('#chkUserMaskPrivacy').prop("checked", false);
    $('#chkUserVrReception').prop("checked", false);
    $('#chkUserPwdChangeRequired').prop("checked", true);
    $("#txtUserSmsNotify")[0].value = "";
    $("#txtUserEmailNotify")[0].value = "";
    $('#checkUserEmailNotify').prop("checked", false);
    $('#checkUserSmsNotify').prop("checked", false);
    $("#txtUserTelegramNotify")[0].value = "";
    $('#checkUserTelegramNotify').prop("checked", false);
    //$("#txtUserCode")[0].value = "";
    $("#txtDtExpire")[0].value = "";

    //se c'è un ruolo solo, lo seleziono
    if ($("#ddlUserRoleID")[0].length == 2) {
        $("#ddlUserRoleID")[0].selectedIndex = 1;
        pagingViewModel.selectedRoleID($("#ddlUserRoleID")[0].value)
    }
    setDefaultFocus();
}

function onSelectionChanged() {
    if (selectedID() != null) {
        originalRoleID = pagingViewModel.selected().UserRoleID;
        originalRoleName = pagingViewModel.selected().UserRoleName;

        $("#txtUserName").attr('disabled', 'disabled');
        $("#btnNew")[0].style.visibility = "visible";
        $("#btnConfirm")[0].value = "§§BTN/SAVE";
        $("#btnDelete")[0].className = "formButton";
        $("#btnChangePwd")[0].className = "formButton";
        $("#ddlUserTenantID")[0].selectedIndex = -1;
        $("#ddlUserRoleID")[0].selectedIndex = -1;

        if (pagingViewModel.selected().AuthType == 'AD') {
            $(".formInput").prop("disabled", true);
             
            $("#btnDelete").prop("disabled", true);
            $("#btnChangePwd").prop("disabled", true);

            $("#txtUserEmailNotify").prop("disabled", false);
            $("#txtUserSmsNotify").prop("disabled", false);
            $("#txtUserTelegramNotify").prop("disabled", false);
        } else {
            $(".formInput").prop("disabled", false);
            $("#btnDelete").prop("disabled", false);
            $("#btnChangePwd").prop("disabled", false);
        }

        if (pagingViewModel.selected().UserRoleID == adminRoleID) {
            $('#btnDtExpire').prop("disabled", true);
            $('#txtDtExpire').prop("disabled", true);
            $('#btnDtExpire').css('opacity', '0.3');
            $('#txtDtExpire').css('opacity', '0.3');
        } else {
            $('#btnDtExpire').prop("disabled", false);
            $('#txtDtExpire').prop("disabled", false);
            $('#btnDtExpire').css('opacity', '1');
            $('#txtDtExpire').css('opacity', '1');
        }

        pagingViewModel.selectedRoleID(0);
        pagingViewModel.selectedRoleID(pagingViewModel.selected().UserRoleID);
        userTenantGet(selectedID());
      //  userBadgeClassGet(selectedID());  DEACTIVATED
    }
    else {
        $(".formInput").prop("disabled", false);
        $("#btnDelete").prop("disabled", false);
        $("#btnChangePwd").prop("disabled", false);
    }
}

function btnOnNew() {
    setNewItemMode();
}

function onUserAdd(result) {
    if (result > 0) {
        $.alert(msgDataUpdated, { type: 'success' });
        setNewItemMode();
        pagingPageNumber--;
        getNextPage();
    }
    else
        $.alert(result);
}

function getSelectedTenants() {
    var tenants = [];

    $('#ddlUserTenantID > option:selected').each(function () {
        tenants.push($(this)[0].value);
    });

    return tenants;
}

function getSelectedBadgeClasses() {
    var classes = [1];
    return classes;

}

function roleChanged(result) {
    ret = result;


    if (ret < 1)
        $.alert(msgDataUpdateError);
    else {
        _api("GetIntObj", "User", "UserUpd", {
            UserID: selectedID(),
            UserName: $("#txtUserName")[0].value,
            UserGivenName: $("#txtUserGivenName")[0].value,
            UserSurname: $("#txtUserSurname")[0].value,
            UserFiscalCode: $("#txtUserFiscalCode")[0].value,
            UserRoleID: $("#ddlUserRoleID")[0].value,
            UserTenantID: 0, // rimuovere successivamente
            UserAspNetID: pagingViewModel.selected().UserAspNetID,
            UserEmail: $("#txtUserEmail")[0].value,
            UserPhone: $("#txtUserPhone")[0].value,
            UserEmail2: $("#txtUserEmail2")[0].value,
            UserPhone2: $("#txtUserPhone2")[0].value,
            UserCompany: $("#txtUserCompany")[0].value,
            UserNotes: $("#txtUserNotes")[0].value,
            UserMaskPrivacy: $("#chkUserMaskPrivacy")[0].checked,
            UserVirtualReception: $("#chkUserVrReception")[0].checked,
            UserPwdChangeRequired: $("#chkUserPwdChangeRequired")[0].checked,

            UserNotifyEmail: $("#txtUserEmailNotify")[0].value,
            UserNotifySms: $("#txtUserSmsNotify")[0].value,
            UserNotifyEmailOn: $("#checkUserEmailNotify")[0].checked,
            UserNotifySmsOn: $("#checkUserSmsNotify")[0].checked,
            UserNotifyTelegram: $("#txtUserTelegramNotify")[0].value,
            UserNotifyTelegramOn: $("#checkUserTelegramNotify")[0].checked,
            AuthType: pagingViewModel.selected().AuthType,
            UserExpireDate: dateFormat($("#txtDtExpire")[0].value, dateFormatString),
            UserAuthType: pagingViewModel.selected().AuthType,
            TenantsUpd: getSelectedTenants(),
            AcsBadgeClassificationUpd: [1] // getSelectedBadgeClasses() // DEACTIVATED
        }, itemUpd);
    }
}

function updateItem() {
    if ($("#btnConfirm")[0].value == "§§BTN/CREATE") {
        _userAdd($("#txtUserName")[0].value,
            $("#txtUserGivenName")[0].value,
            $("#txtUserSurname")[0].value,
            $("#txtUserFiscalCode")[0].value,
            $("#txtUserEmail")[0].value,
            $("#txtUserEmail2")[0].value,
            $("#txtUserPhone")[0].value,
            $("#txtUserPhone2")[0].value,
            $("#txtUserCompany")[0].value,
            $("#txtUserNotes")[0].value,
            $("#ddlUserRoleID")[0].value,
            -1,
            getSelectedTenants(),
            [1], // getSelectedBadgeClasses(), // DEACTIIVATED
            $("#chkUserMaskPrivacy")[0].checked,
            $("#chkUserPwdChangeRequired")[0].checked,

            //pagingViewModel.selected() ? pagingViewModel.selected().AuthType : '',
            pwdText,
            //$("#txtUserCode")[0].value,
            dateFormat($("#txtDtExpire")[0].value, dateFormatString),
            $("#txtUserEmailNotify")[0].value,
            $("#txtUserSmsNotify")[0].value,
            $("#checkUserEmailNotify")[0].checked,
            $("#checkUserSmsNotify")[0].checked,
            $("#txtUserTelegramNotify")[0].value,
            $("#checkUserTelegramNotify")[0].checked,
            $("#chkUserVrReception")[0].checked,
            onUserAdd);
    }
    else {
        debugger
        _userChangeRole($("#txtUserName")[0].value,
            originalRoleName,
            $("#ddlUserRoleID option:selected").text(),
            roleChanged);
    }
}

function btnOnConfirm() {
    var msg = "", item;
    var selTenants = getSelectedTenants();
   // var selClasses = getSelectedBadgeClasses(); DEACTIVATED

    if ($("#txtUserName")[0].value == "") {
        msg = "§§MSG/USERNAME";
        item = $("#txtUserName")[0];
    }
    else if ($("#txtUserFiscalCode")[0].value != "") {
        var patternCF = /^[A-Za-z]{6}[0-9]{2}[A-Za-z]{1}[0-9]{2}[A-Za-z]{1}[0-9]{3}[A-Za-z]{1}$/;
        if (!patternCF.test($("#txtUserFiscalCode")[0].value)) {
            msg = "§§MSG/WRONG_FISCALCODE";
            item = $("#txtUserFiscalCode")[0];
        }
    }
    else if ($("#ddlUserRoleID")[0].selectedIndex == 0) {
        msg = "§§MSG/ROLE";
        item = $("#ddlUserRoleID")[0];
    }
    else if (selTenants.length == 0) {
        msg = "§§MSG/NO_TENANTS";
        item = $("#ddlUserTenantID")[0];
    }
    

    if (msg != "")
        bootbox.alert(msg, function (result) { setTimeout(function () { item.focus() }, 100); });
    else {

        if (!selectedID())
            changePwd(false);
        else
            updateItem();
    }

}

function btnOnDelete() {
    bootbox.confirm(msgItemDeleteConfirm, function (result) {

        if (result)
            _api("GetInt", "User", "UserDel", selectedID(), itemUpd);
    });
}

function onPwdChanged(result) {
    if (result > 0) {
        $.alert("§§MSG/PWD_UPDATED", { type: 'success' });
        $('#chkUserPwdChangeRequired').prop("checked", false);
        pagingPageNumber--;
        getNextPage();
    }
    else
        $.alert(result);
}

function changePwd(sendPwd) {
    var done = false;
    bootbox.prompt({
        title: sendPwd ? "§§MSG/NEW_PWD" : "§§MSG/PWD",
        inputType: "password",
        callback: function (newPwd) {

            if (!newPwd) {
                $.alert("§§MSG/CANCEL");
                done = false
                return;
            }
            else if (!isValidPassword(newPwd) ){
                done = false;
                bootbox.alert("La password deve contenere almeno 8 caratteri, inclusi una lettera maiuscola, una lettera minuscola, un numero e un carattere speciale.");
                return;
            }

            bootbox.prompt({
                title: "§§MSG/PWD_CONFIRM",
                inputType: "password",
                callback: function (newPwdConf) {
                    
                    if (!newPwdConf) {
                        $.alert("§§MSG/CANCEL");
                        done = false
                        return;
                    }
                    else if (newPwdConf != newPwd) {
                        $.alert("§§MSG/PWD_NOT_MATCH");
                        done = false;
                        return;
                    }
                    
                    pwdText = newPwd;

                    if (sendPwd)
                        _userChangePwd(pagingViewModel.selected().UserAspNetID, newPwd, onPwdChanged)
                    else
                        updateItem();

                    return true;
                }
            });

        }
    });
}

function btnOnChangePwd() {
    changePwd(true);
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

function onGivenNameSearch() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchGivenNameText,
        callback: function (result) {
            result != null ? $("#searchGivenNameText_Reset").css("display", "inline") : $("#searchGivenNameText_Reset").css("display", "none");
            searchGivenNameText = result;
            pagingPageNumber = 0;
            getNextPage();
        }
    });
}

function onSurnameSearch() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchSurnameText,
        callback: function (result) {
            result != null ? $("#searchSurnameText_Reset").css("display", "inline") : $("#searchSurnameText_Reset").css("display", "none");
            searchSurnameText = result;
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

        //$("#numRecTotale").text(result.length + "/" + result[0].TotalCount);
        /*  AGGIUNGE INPUT NUMBER PER CONTATORE  */

        var targetElement = document.getElementById("numRecTotale");

        if (targetElement && !document.getElementById("inputNumRecTotale")) {
            // Crea l'input text
            var inputElement = document.createElement("input");
            inputElement.id = 'inputNumRecTotale'
            inputElement.type = "number";
            inputElement.className = "formInput";
            inputElement.style.width = '50px';
            inputElement.value = result.length; // Usa la variabile di ambiente
            inputElement.onchange = newGet;

            // Inserisci l'input PRIMA di numRecTotale
            targetElement.parentNode.insertBefore(inputElement, targetElement);
        }
        // $("#numRecTotale").text(result.length + "/" + result[0].TotalCount);

        $("#numRecTotale").text("/" + result[0].TotalCount);
    }

 
    items = result;

    if (typeof result[0] == "undefined")
        updatePagingCustom(0, 0, items, onSelectionChanged, buildVmEval);
    else {
        if (pagingPageNumber > result[0].TotalPages)
            pagingPageNumber--;
 
        updatePagingCustom(result[0].TotalCount, result[0].TotalPages, items, onSelectionChanged, buildVmEval);
    }

    if (paramUserID)
        setFirstItem();
}

function getRoleNamebyID(roleID) {
    return roles.find(function (x) { return x.RoleID == roleID }).RoleName;
}

function setFirstItem() {
    pagingViewModel.select(0, pagingViewModel.items[0]);
}

function getNextPage() {
    pagingPageNumber++;
    _api("GetList", "User", "UserGet", paramUserID + "/0/0/" + pagingPageNumber + "/" + pagingPageSize + "/" + searchText + "/" + searchGivenNameText + "/" + searchSurnameText, getItem);
}

function getPrevPage() {
    pagingPageNumber--;
    _api("GetList", "User", "UserGet", paramUserID + "/0/0/" + pagingPageNumber + "/" + pagingPageSize + "/" + searchText + "/" + searchGivenNameText + "/" + searchSurnameText, getItem);
}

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
    getNextPage();
}

function getRole(result) {
    roles = result;
}

function getTenant(result) {
    if (_vars.RoleID == adminRoleID)
        tenants = result; // visualizzo tutti i tenants
    else
        // visualizzo solo i tenants di mia competenza
        tenants = result.filter(function (t) {
            return _vars.Tenants.some(function (authorizedObj) {
                return authorizedObj.TenantID === t.TenantID;
            });
        })
}

// DEACTIVATED
function getBadgeClass(result) {
    result = result.filter(function (x) { return x.AcsBadgeClassificationID > 0 });
    badgeClasses = result;
}

function dataGet() {
    _api("getList", "Tenant", "TenantGet", "0/NULL/0/0", getTenant);
    // _api("getList", "AcsBadgeClassification", "AcsBadgeClassificationGet", "0/NULL/0/0", getBadgeClass); // DEACTIIVATED
    _api("getList", "Role", "RoleGet", _vars.RoleID == adminRoleID ? "0" : acsOperatorRoleID, getRole);
}

function getUserTenant(result) {
    if (result == -1)
        return;

    userTenants = result.map(function (s) { return s.TenantID; });
    ko.mapping.fromJS(userTenants, {}, userTenantsViewModel.userTenants);
}

function userTenantGet(userID) {
    _api("getList", "Tenant", "TenantUserGet", userID, getUserTenant);
}

// DEACTIVATED
function getUserBadgeClasses(result) {
    if (result == -1)
        return;

    userBadgeClasses = result.map(function (s) { return s.AcsBadgeClassificationID; });
    ko.mapping.fromJS(userBadgeClasses, {}, userBadgeClassesViewModel.userBadgeClasses);
}
// DEACTIVATED
function userBadgeClassGet(userID) {
    //_api("getList", "AcsBadgeClassification", "AcsUserBadgeClassificationGet", userID, getUserBadgeClasses);
}

function UserTenantsViewModel() {
    var self = this;
    self.userTenants = ko.observableArray([]);
    return self;
}

function UserBadgeClassViewModel() {
    var self = this;
    self.userBadgeClasses = ko.observableArray([]);
    return self;
}

function updatePagingCustom(totalCount, totalPages, data, selectionChanged, buildVmEval) {
    pagingTotalCount = totalCount;
    pagingTotalPages = totalPages;
    pagingOnselectionChanged = selectionChanged;

    if (!pagingInitDone) {
        pagingData = data;
        pagingViewModel = buildPagingViewModel(data, buildVmEval);
        userTenantsViewModel = new UserTenantsViewModel();
        userBadgeClassesViewModel = new UserBadgeClassViewModel();  

        var viewModel = {
            paging: pagingViewModel,
            userTenant: userTenantsViewModel,
            userBadgeClass: userBadgeClassesViewModel
        };

        ko.applyBindings(viewModel, $("#tblUser")[0]);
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

function onRoleSelectionChange() {

    var newRoleID = pagingViewModel.selectedRoleID();

    // imposto attivazione e visibilità dell'elenco dei tenant in base al ruolo corrente
    if (typeof (newRoleID) == 'undefined') {
        $("#ddlUserTenantID").attr("class", "formInputDisabled");
        $('#ddlUserTenantID').css('opacity', '0.3');
    }
    else if (newRoleID == adminRoleID) {
        $("#ddlUserTenantID").attr("class", "formInputDisabled");
        $('#ddlUserTenantID').css('opacity', '0.3');
    }
    else {
        $("#ddlUserTenantID").attr("class", "formInput");
        $('#ddlUserTenantID').css('opacity', '1');
    }

    if (newRoleID == adminRoleID) {
        $('#btnDtExpire').prop("disabled", true);
        $('#txtDtExpire').prop("disabled", true);
        $('#btnDtExpire').css('opacity', '0.3');
        $('#txtDtExpire').css('opacity', '0.3');
    } else {
        $('#btnDtExpire').prop("disabled", false);
        $('#txtDtExpire').prop("disabled", false);
        $('#btnDtExpire').css('opacity', '1');
        $('#txtDtExpire').css('opacity', '1');
    }


}

function onRoleManualChange() {
    // quando l'utente imposta manualmente il ruolo a SuperAdmin, seleziono tutti i tenant
    if ($("#ddlUserRoleID")[0].value == adminRoleID)
        $('#ddlUserTenantID option').prop('selected', true);
}

function dtStartChanged(ev) {
    $(this).datepicker("hide");
    if (typeof ev.date == "undefined")
        return;
    $(this)[0].value = ">>";
    $("#txtDtExpire")[0].value = ev.date.formatDate(dateFormatString);
    pagingPageNumber = 0;
    getNextPage();
}

$(document).click(function () {

    setTimeout(function () {
        if ($('#tabs_User_Registry').is(':visible')) {
            $(".formButton").css("opacity", "1");
            $(".formButtonDisabled").css("opacity", "1");
        } else { // nascondo i pulsanti se sono nel tab notifiche
            $(".formButton").css("opacity", "0");
            $(".formButtonDisabled").css("opacity", "0");
        }
    }, 150);
});

$(document).ready(function () {

    $("#btnDtExpire").datepicker({
        format: dateFormatString,
        language: datePickerLanguage,
        autoclose: true,
        todayHighlight: true,
        toggleActive: false,
        orientation: "right",
    }).on('hide', dtStartChanged);

    $('#btnDtExpire').click(function () {
        $('#btnDtExpire').datepicker('show');
    });

    dataGet();

    $(document).ajaxStop(function () {
        $(this).unbind("ajaxStop");

        paramUserID = getParam("id") ? getParam("id") : 0;

        buildVmEval = "self.Role = ko.observableArray(" + JSON.stringify(roles) + ");" +
            "self.selectedRoleID = ko.observable();" +
            "self.Tenants = ko.observableArray(" + JSON.stringify(tenants) + ");" +
            "self.BadgeClasses = ko.observableArray(" + JSON.stringify(badgeClasses) + ");" +
            "self.selectedRoleID.subscribe(function(newValue) { onRoleSelectionChange(); });";

        pagingPageSize = pageSize;
        getNextPage();
        setDefaultFocus();

        setTimeout(function () { setNewItemMode(); }, 500);

    });
});
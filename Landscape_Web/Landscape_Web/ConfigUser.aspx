<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="ConfigUser.aspx.cs" Inherits="Landscape.Web.ConfigUser" %>

<%@ Register Src="~/controls/NavMenu.ascx" TagPrefix="uc1" TagName="NavMenu" %>

<asp:Content ID="Content1" ContentPlaceHolderID="LeftPanel" runat="server">
    <section id="sidebar-menu" class="sidebar">
        <!-- Sidebar user panel -->
        <!-- Logo -->
        <a href="./" class="logo">
            <!-- mini logo for sidebar mini 50x50 pixels -->
            <span class="logo-mini"></span>
            <!-- logo for regular state and mobile devices -->
            <span class="logo-lg"></span>
            <img src="img/LandscapeLogo.png" />
        </a>

        <ul id="tblLeft" class="sidebar-menu" data-widget="tree">
        </ul>
    </section>>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="Content" runat="server">

    <style>
        .pagination {
            <%-- evita che il selettore della pagina vada troppo sotto --%> margin: 0 !important;
        }

        .content {
            display: grid;
            grid-template-areas: "content";
        }

        .tab-content {
            grid-area: content;
        }
    </style>

    <table id="tblUser" border="0" style="top: 0; position: relative; width: 100%; height: 100%; display: none;" data-bind="visible: true">

        <tr style="text-align: center; height: 5vw">
            <td class="LabelBig" colspan="2" style="text-align: center;">§§TBL/TITLE</td>
        </tr>

        <tr style="text-align: center">
            <td style="vertical-align: top; height: 32vw;">
                <div id="divEmpty" class="formLabel" style="visibility: collapse; position: absolute;">&nbsp;§§MSG/EMPTY</div>
                <%--                <a href="js/">js/</a>--%>
                <table id="tblData" class="dataTable" style="width: 98%; min-width: 20vw; margin: 0 auto; vertical-align: top;">
                    <thead>
                        <tr>
                            <th>§§TBL/ID</th>
                            <th onclick="onSearch()">§§TBL/USERNAME&nbsp;
                                <img src="img/search.png" style="height: 13px" />&nbsp;
                                <img id="searchText_Reset" style="display: none; height: 13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchText');" src="img/closeRed.png" />
                            </th>
                            <%--                            <th onclick="onGivenNameSearch()">§§TBL/NAME&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchGivenNameText_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchGivenNameText');" src="img/closeRed.png"/>
                            </th>
                            <th onclick="onSurnameSearch()">§§TBL/SURNAME&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchSurnameText_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchSurnameText');" src="img/closeRed.png"/>
                            </th>--%>
                            <th>§§TBL/TROLE</th>
                            <th>§§TBL/TENANTS</th>
                            <th>§§TBL/AUTHTYPE</th>
                        </tr>
                    </thead>
                    <tbody data-bind="foreach: page">
                        <tr style="line-height: 2vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">
                            <td style="width: 3vw" data-bind="text: UserID"></td>
                            <td style="width: 6vw" data-bind="text: UserName"></td>
                            <td style="width: 5vw" data-bind="text: getRoleNamebyID(UserRoleID)"></td>
                            <%--                            <td style="width:9vw" data-bind="text: UserGivenName"></td>
                            <td style="width:9vw" data-bind="text: UserSurname"></td>--%>
                            <td style="width: 14vw" data-bind="text: Tenants"></td>
                            <td style="width: 2vw" data-bind="text: AuthType"></td>
                        </tr>
                    </tbody>
                </table>
                <table class="dataTable" style="width: 98%; min-width: 20vw; margin: 0 auto; vertical-align: top;">
                    <thead>
                        <tr>
                            <th>
                                <div id="divTotale" style="visibility: collapse">&nbsp;§§MSG/TOTAL_GRID&nbsp;:&nbsp;
                                    <div id="numRecTotale" style="display: inline; margin-bottom: 5px"></div>
                                </div>
                            </th>
                        </tr>
                    </thead>
                </table>
                <div id="tdPaging">
                <!--ko paging-control: { pageIndex: pageIndex, itemCount: itemCount, perPage: perPage }-->
                <!--/ko-->
            </div>
            </td>
            <td style="vertical-align: top; display: inline-block; margin-top: -3vw;width: 23vw;">
                <ul class="nav nav-tabs nav-justified" style="width: 98%; margin: 0 auto; vertical-align: top;">
                    <li class="active"><a data-toggle="tab" href="#tabs_User_Registry" style="text-transform: uppercase;">§§TBL/REGISTRY</a></li>
                    <li><a data-toggle="tab" href="#tabs_User_Notify" style="text-transform: uppercase;">§§TBL/NOTIFY</a></li>
                </ul>
                <div class="tab-content " style="width: 98%; margin: 0 auto; vertical-align: top;">
                    <div id="tabs_User_Registry" class="tab-pane fade in active" style=" max-width: 100%">
                        <table border="0" class="formTable" style=" line-height: normal; width: 100%; height: 70vh">
                            <tr>
                                <td class="formLabel">§§TBL/USERNAME</td>
                                <td>
                                    <input id="txtUserName" class="formInput" style="width: 100%" type="text" data-bind="value: selected() ? selected().UserName : ''" /></td>
                            </tr>
                            <tr>
                                <td class="formLabel">§§TBL/NAME</td>
                                <td>
                                    <input id="txtUserGivenName" class="formInput" style="width: 100%" type="text" data-bind="value: selected() ? selected().UserGivenName : ''" /></td>
                            </tr>
                            <tr>
                                <td class="formLabel">§§TBL/SURNAME</td>
                                <td>
                                    <input id="txtUserSurname" class="formInput" style="width: 100%" type="text" data-bind="value: selected() ? selected().UserSurname : ''" /></td>
                            </tr>
                            <tr>
                                <td class="formLabel">§§TBL/FISCALCODE</td>
                                <td>
                                    <input id="txtUserFiscalCode" class="formInput" style="width: 100%" type="text" data-bind="value: selected() ? selected().UserFiscalCode : ''" /></td>
                            </tr>
                            <tr>
                                <td class="formLabel">§§TBL/EMAIL</td>
                                <td>
                                    <input id="txtUserEmail" class="formInput" style="width: 100%" type="text" data-bind="value: selected() ? selected().UserEmail : ''" /></td>
                            </tr>
                            <tr>
                                <td class="formLabel">§§TBL/EMAIL2</td>
                                <td>
                                    <input id="txtUserEmail2" class="formInput" style="width: 100%" type="text" data-bind="value: selected() ? selected().UserEmail2 : ''" /></td>
                            </tr>
                            <tr>
                                <td class="formLabel">§§TBL/PHONE</td>
                                <td>
                                    <input id="txtUserPhone" class="formInput" style="width: 100%" type="text" data-bind="value: selected() ? selected().UserPhone : ''" /></td>
                            </tr>
                            <tr>
                                <td class="formLabel">§§TBL/PHONE2</td>
                                <td>
                                    <input id="txtUserPhone2" class="formInput" style="width: 100%" type="text" data-bind="value: selected() ? selected().UserPhone2 : ''" /></td>
                            </tr>
                            <tr>
                                <td class="formLabel">§§TBL/COMPANY</td>
                                <td>
                                    <input id="txtUserCompany" class="formInput" style="width: 100%" type="text" data-bind="value: selected() ? selected().UserCompany : ''" /></td>
                            </tr>
                            <tr>
                                <td class="formLabel">§§TBL/NOTES</td>
                                <td>
                                    <textarea id="txtUserNotes" class="formInput" style="width: 100%" rows="2" data-bind="value: selected() ? selected().UserNotes : ''"> </textarea></td>
                            </tr>
                            <tr>
                                <td class="formLabel">§§TBL/ROLE</td>
                                <td>
                                    <select onchange="onRoleManualChange()" id="ddlUserRoleID" class="formInput" data-bind="options: Role, optionsText: 'RoleName', optionsValue: 'RoleID', value: selectedRoleID, optionsCaption: selCaption"></select></td>
                            </tr>
                            <tr>
                                <td class="formLabel">§§TBL/VR_RECEPTION</td>
                                <td>
                                    <input id="chkUserVrReception" class="formCheckbox" type="checkbox" data-bind="checked: selected() ? selected().UserVirtualReception : false" />
                                </td>
                            </tr>
                            <tr>
                                <td class="formLabel">§§TBL/PRIVACY</td>
                                <td>
                                    <input id="chkUserMaskPrivacy" class="formCheckbox" type="checkbox" data-bind="checked: selected() ? selected().UserMaskPrivacy : false" />
                                </td>
                            </tr>
                            <tr>
                                <td class="formLabel">§§TBL/CHANGE_PWD</td>
                                <td>
                                    <input id="chkUserPwdChangeRequired" class="formCheckbox" type="checkbox" data-bind="checked: selected() ? selected().UserPwdChangeRequired : false" />
                                </td>
                            </tr>
                            <tr>
                                <td class="formLabel">§§TBL/TENANT_ID</td>
                                <td>
                                    <select multiple="multiple" id="ddlUserTenantID" size="3" class="formInputDisabled" style="width: 100%; opacity: 0.3" data-bind="options: Tenants, optionsText: 'TenantName', optionsValue: 'TenantID'/*, css: selected() && selected().UserRoleID == adminRoleID ? 'formInputDisabled' : 'formInput'*/, selectedOptions: $root.userTenant.userTenants"></select>
                                </td>
                            </tr>
                            <tr>
                                <td class="formLabel">§§TBL/BADGE_CLASS_ID</td>
                                <td>
                                    <select multiple="multiple" id="ddlAcsBadgeClassificationID" size="3" class="formInputDisabled" style="width: 100%; opacity: 0.3" data-bind="options: BadgeClasses, optionsText: 'AcsBadgeClassificationName', optionsValue: 'AcsBadgeClassificationID', selectedOptions: $root.userBadgeClass.userBadgeClasses"></select>
                                </td>
                            </tr>
                            <tr>
                                <td class="formLabel">§§TBL/DEFAULT_TENANT_ID</td>
                                <td>
                                    <select id="ddlUserDefaultTenantID" class="formInput" data-bind="options: Tenants, optionsText: 'TenantName', optionsValue: 'TenantID', value: selected() ? selected().UserTenantID : null, optionsCaption: selCaptionOptional"></select>
                                </td>
                            </tr>
                            <tr>
                                <td class="formLabel">§§TBL/EXPIRE_ACCESS</td>
                                <td>
                                    <input type="text" id="txtDtExpire" class="formInput" style="width: 6.5vw" data-bind="value: selected() ? dateDay(selected().UserExpireDate) : ''" />
                                    <input type="button" id="btnDtExpire" class="formButtonDate" value=">>" />
                                </td>
                            </tr>
                            <%-- <tr data-bind="visible: _vars.RoleID == adminRoleID || _vars.RoleID == operatorRoleID">
                        <td colspan="2" style="text-align:center; ">
                            <input type="button" class="formButton" id="btnConfirm" value="§§BTN/CREATE" onclick="btnOnConfirm();"/>
                            &nbsp;
                            <input type="button" class="formButtonDisabled" id="btnChangePwd" value="§§BTN/PWD" onclick="btnOnChangePwd();"/>
                            &nbsp;
                            <input type="button" class="formButtonDisabled" id="btnDelete" value="§§BTN/DEL" onclick="btnOnDelete();"/>
                        </td>
                    </tr>--%>
                        </table>
                    </div>

                    <div id="tabs_User_Notify" class="tab-pane fade" style="height: 72vh; max-width: 100%">
                        <table border="0" class="formTable" style="width: 100%; height: 70vh">
                              <thead style="color: white">
                        <tr>
                            <th>§§TBL/CANAL</th>
                            <th>§§TBL/LINK</th>
                            <th>§§TBL/ENABLE</th>
                        </tr>
                    </thead>
                            <tbody>
                            <tr style="height: 3vh">
                                <td class="formLabel">§§TBL/EMAILNOTIFY</td>
                                <td>
                                    <input id="txtUserEmailNotify" class="formInput" style="width: 100%" type="text" data-bind="value: selected() ? selected().UserNotifyEmail : ''" /></td>
                                <td>
                                    <input id="checkUserEmailNotify" style="width: 100%" class="formCheckbox" type="checkbox" data-bind="checked: selected() ? selected().UserNotifyEmailOn : false" /></td>
                            </tr>
                            
                            <tr style="height: 3vh">
                                <td class="formLabel">§§TBL/SMS</td>
                                <td>
                                    <input id="txtUserSmsNotify" class="formInput" style="width: 100%" type="text" data-bind="value: selected() ? selected().UserNotifySms : ''" /></td>
                                <td><input id="checkUserSmsNotify" class="formCheckbox" type="checkbox" style="width: 100%" data-bind="checked: selected() ? selected().UserNotifySmsOn : false" /></td>
                            </tr>
                                 <tr style="height: 3vh">
                                <td class="formLabel">§§TBL/TELEGRAM</td>
                                <td>
                                    <input id="txtUserTelegramNotify" class="formInput" style="width: 100%" type="text" data-bind="value: selected() ? selected().UserNotifyTelegram : ''" /></td>
                                <td><input id="checkUserTelegramNotify" class="formCheckbox" type="checkbox" style="width: 100%" data-bind="checked: selected() ? selected().UserNotifyTelegramOn : false" /></td>
                            </tr>
                            <tr></tr>
                                </tbody>
                        </table>

                    </div>
                </div>
                <div style="width: 100%; display: flex; justify-content: space-around;">
                    <%--     <input type="button" class="formButton" id="btnConfirm" value="§§BTN/CREATE" onclick="btnOnConfirm();"/>
                            &nbsp;
                            <input type="button" class="formButtonDisabled" id="btnChangePwd" value="§§BTN/PWD" onclick="btnOnChangePwd();"/>--%>
                            
                            <input type="button" style="width: 100%;margin: 4px;" class="formButtonDisabled" id="btnDelete" value="§§BTN/DEL" onclick="btnOnDelete();" />
                    &nbsp;
                    <input  style="width: 100% ;margin: 4px;visibility: hidden" data-bind="visible: _vars.RoleID == adminRoleID || _vars.RoleID == operatorRoleID" type="button" class="formButton" id="btnNew" value="§§BTN/NEW"  onclick="btnOnNew();" />
                    </div><div style="width: 100%; display: flex; justify-content: space-around; margin-top:5px">
                    <input style="width: 100%;margin: 0px 4px 4px 4px " type="button" class="formButton" id="btnConfirm" value="§§BTN/CREATE" onclick="btnOnConfirm();" />
                    &nbsp;
                            <input type="button"  style="width: 100%;margin: 0px 4px 4px 4px" class="formButtonDisabled" id="btnChangePwd" value="§§BTN/PWD" onclick="btnOnChangePwd();" />
                    
                
                </div>
            </td>
        </tr>
        <%--<tr style="vertical-align: bottom; text-align: center">
            <td id="tdPaging">
                <!--ko paging-control: { pageIndex: pageIndex, itemCount: itemCount, perPage: perPage }-->
                <!--/ko-->
            </td>
        </tr>--%>
    </table>

    <script id="paging-control" type="text/html"></script>

    <script id="jsbin-javascript">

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
            $("#ddlAcsBadgeClassificationID")[0].selectedIndex = -1;
            $("#ddlUserDefaultTenantID")[0].selectedIndex = 0;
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

                $("#txtUserName").attr('disabled', 'disabled');
                $("#btnNew")[0].style.visibility = "visible";
                $("#btnConfirm")[0].value = "§§BTN/SAVE";
                $("#btnDelete")[0].className = "formButton";
                $("#btnChangePwd")[0].className = "formButton";
                $("#ddlUserTenantID")[0].selectedIndex = -1;
                $("#ddlUserRoleID")[0].selectedIndex = -1;

                if (pagingViewModel.selected().AuthType == 'AD') {
                    $(".formInput").prop("disabled", true);
                    $("#ddlUserDefaultTenantID").prop("disabled", false);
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
                userBadgeClassGet(selectedID());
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
            var classes = [];

            $('#ddlAcsBadgeClassificationID > option:selected').each(function () {
                classes.push($(this)[0].value);
            });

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
                    UserTenantID: $("#ddlUserDefaultTenantID")[0].value,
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
                    AcsBadgeClassificationUpd: getSelectedBadgeClasses()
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
                    $("#ddlUserDefaultTenantID")[0].value,
                    getSelectedTenants(),
                    getSelectedBadgeClasses(),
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
                _userChangeRole($("#txtUserName")[0].value,
                    originalRoleID,
                    $("#ddlUserRoleID")[0].value,
                    roleChanged);
            }
        }

        function btnOnConfirm() {
            var msg = "", item;
            var selTenants = getSelectedTenants();
            var selClasses = getSelectedBadgeClasses();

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
            else if (selTenants.length > 0 && $("#ddlUserDefaultTenantID")[0].selectedIndex == 0) {
                msg = "§§MSG/NO_DEFAULT_TENANT";
                item = $("#ddlUserDefaultTenantID")[0];
            }
            else if ($("#ddlUserDefaultTenantID")[0].selectedIndex > 0 && selTenants.indexOf($("#ddlUserDefaultTenantID")[0].value) == -1) {
                msg = "§§MSG/WRONG_DEFAULT_TENANT";
                item = $("#ddlUserDefaultTenantID")[0];
            }
            else if ($("#ddlUserRoleID")[0].value == acsOperatorRoleID && selClasses.length == 0) {
                msg = "§§MSG/BADGE_CLASS";
                item = $("#ddlAcsBadgeClassificationID")[0];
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

                $("#numRecTotale").text(result.length + "/" + result[0].TotalCount);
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

        function getBadgeClass(result) {
            result = result.filter(function (x) { return x.AcsBadgeClassificationID > 0 });
            badgeClasses = result;
        }

        function dataGet() {
            _api("getList", "Tenant", "TenantGet", "0/NULL/0/0", getTenant);
            _api("getList", "AcsBadgeClassification", "AcsBadgeClassificationGet", "0/NULL/0/0", getBadgeClass);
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

        function getUserBadgeClasses(result) {
            if (result == -1)
                return;

            userBadgeClasses = result.map(function (s) { return s.AcsBadgeClassificationID; });
            ko.mapping.fromJS(userBadgeClasses, {}, userBadgeClassesViewModel.userBadgeClasses);
        }

        function userBadgeClassGet(userID) {
            _api("getList", "AcsBadgeClassification", "AcsUserBadgeClassificationGet", userID, getUserBadgeClasses);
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

            // imposto attivazione e visibilità dell'elenco delle classi badge in base al ruolo corrente
            if (newRoleID == acsOperatorRoleID) {
                $("#ddlAcsBadgeClassificationID").attr("class", "formInput");
                $('#ddlAcsBadgeClassificationID').css('opacity', '1');
            }
            else {
                $("#ddlAcsBadgeClassificationID")[0].selectedIndex = -1;
                $("#ddlAcsBadgeClassificationID").attr("class", "formInputDisabled");
                $('#ddlAcsBadgeClassificationID').css('opacity', '0.3');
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

    </script>

</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentInfo" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="ContentAlarms" runat="server">
    <uc1:NavMenu runat="server" ID="NavMenu" />

    <script type="text/javascript">
        $(document).ready(function () {
            initAnagConfigMenu();
        });
    </script>
</asp:Content>

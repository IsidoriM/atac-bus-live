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
            /*
                display: grid;
                grid-template-areas: "content";
           */
             
        }

        .tab-content {
            grid-area: content;
        }

        .formDataUser {
            column-count: 4;
            border: 2px solid white;
            border-radius: 5px;
            padding-top: 10px;
            padding-bottom: 10px;
        }

        td .formLabel{
            width:30%;
        }

        .noteFormLabel {
            width: 200px;
            max-width: 192px;
            max-height: 150px;
            min-height: 110px;
            height: 95px;
            min-width: 130px;
        }
    </style>

    <table id="tblUser" border="0"  class="tblPaging-table-test">

        <tr style="text-align: center;">
             <td class="LabelBig" colspan="2" style="top: 0px; position: relative; width: 95%; height: 100px; max-height: 150px;">§§TBL/TITLE  </td>
        </tr>

        <tr style="text-align: center">
            <td class="tdParent-tblData-table-test">
                <div id="divEmpty" class="formLabel" style="visibility: collapse; position: absolute;">&nbsp;§§MSG/EMPTY</div>
                <%--                <a href="js/">js/</a>--%>

                <table id="tblData" class="table-test table-tblData-table-test" style="display:flow;">
                    <thead class="tabel-test-thead">
                        <tr>
                            <th id="usr-id" class="scrollable-col usr-id" style="width:15%;">
                            <span class="rounded"></span>
                                §§TBL/ID&ensp;
                            </th>
                            <th  style="width:25%;">
                                 <span class="rounded"></span>
                                §§TBL/USERNAME&ensp;
                            </th>
                           
                            <th  id="usr-role" class="scrollable-col usr-role" style="width:25%;">
                                <span class="rounded"></span>
                                §§TBL/TROLE&ensp;</th>
                            <th  id="usr-tenants" class="scrollable-col usr-tenants"  style="width:25%;">
                                <span class="rounded"></span>
                                §§TBL/TENANTS&ensp;</th>
                            <th  id="usr-auth" class="scrollable-col usr-auth"  style="width:25%;">
                                <span class="rounded"></span>
                                §§TBL/AUTHTYPE&ensp;</th>
                        </tr>
                    </thead>
                    <tbody data-bind="foreach: page" style="top: 3px; position: relative;">
                        <tr style="line-height: 2vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">
                            <td class="scrollable-col usr-id" style="width: 3vw" data-bind="text: UserID"></td>
                            <td class="scrollable-col usr-name" style="width: 6vw" data-bind="text: UserName"></td>
                            <td class="scrollable-col usr-role" style="width: 5vw" data-bind="text: getRoleNamebyID(UserRoleID)"></td>
                            <td class="scrollable-col usr-tenants"style="width: 14vw" data-bind="text: Tenants"></td>
                            <td class="scrollable-col usr-auth"style="width: 2vw" data-bind="text: AuthType"></td>
                        </tr>
                    </tbody>
                </table>

                <table class="dataTable counter-table-block">
                    <thead>
                        <tr>
                            <th>
                                <div id="divTotale" style="visibility: collapse; display: flex; flex-direction: column;">
                                    <div style="position: relative">
                                        <div style="position: absolute; margin: 0; top: 50%; transform: translateY(-50%);">
                                            §§MSG/TOTAL_GRID&ensp;
                            <div id="numRecTotale" style="display: inline; margin-bottom: 5px; margin-right: 5px;"></div>
                                        </div>

                                        <div id="tdPaging" class="counter-table">
                                            <!--ko paging-control: { pageIndex: pageIndex, itemCount: itemCount, perPage: perPage }-->
                                            <!--/ko-->
                                        </div>

                                    </div>
                                </div>
                            </th>
                        </tr>
                    </thead>
                </table>
                
                 <br /><br />
           
            </td>
           
        </tr>
        <tr>
             <td style="vertical-align: top; display: inline-block;">

                 <ul class="nav nav-tabs nav-justified" style="width: 98%; margin: 0 auto; vertical-align: top;">
                     <li class="active"><a data-toggle="tab" href="#tabs_User_Registry" style="text-transform: uppercase;">§§TBL/REGISTRY</a></li>
                     <li><a data-toggle="tab" href="#tabs_User_Notify" style="text-transform: uppercase;">§§TBL/NOTIFY</a></li>
                 </ul>

     <div class="tab-content " style="width: 98%; margin: 0 auto; vertical-align: top;">
         <div id="tabs_User_Registry" class="tab-pane fade in active formDataUser" style="max-width: 100%">
             <table border="0" class="formTable" style=" line-height: normal; width: 100%; height: 70vh;border:none;">
                 <tr>
                     <td class="formLabel">§§TBL/USERNAME *</td>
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
                         <textarea id="txtUserNotes" class="formInput noteFormLabel" 
                             rows="2" data-bind="value: selected() ? selected().UserNotes : ''"> </textarea></td>
                 </tr>
                 <tr>
                     <td class="formLabel">§§TBL/ROLE *</td>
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
                     <td class="formLabel">§§TBL/TENANT_ID *</td>
                     <td>
                         <select multiple="multiple" id="ddlUserTenantID" size="3" class="formInputDisabled" style="width: 100%;    min-height: 100px; opacity: 0.3" data-bind="options: Tenants, optionsText: 'TenantName', optionsValue: 'TenantID'/*, css: selected() && selected().UserRoleID == adminRoleID ? 'formInputDisabled' : 'formInput'*/, selectedOptions: $root.userTenant.userTenants"></select>
                     </td>
                 </tr>
                 <tr>
                     <td class="formLabel" style="white-space: nowrap;">§§TBL/BADGE_CLASS_ID *</td>
                     <td>
                         <select multiple="multiple" id="ddlAcsBadgeClassificationID" size="3" class="formInputDisabled" style="width: 100%;    min-height: 100px; opacity: 0.3" data-bind="options: BadgeClasses, optionsText: 'AcsBadgeClassificationName', optionsValue: 'AcsBadgeClassificationID', selectedOptions: $root.userBadgeClass.userBadgeClasses"></select>
                     </td>
                 </tr>
                 <tr>
                     <td class="formLabel">§§TBL/DEFAULT_TENANT_ID *</td>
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

         <div id="tabs_User_Notify" class="tab-pane fade formDataUser" style="max-width: 100%">
             <table border="0" class="formTable" style="width: 100%; height: 70vh;border:none;">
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
     <div>
         <%--     <input type="button" class="formButton" id="btnConfirm" value="§§BTN/CREATE" onclick="btnOnConfirm();"/>
                 &nbsp;
                 <input type="button" class="formButtonDisabled" id="btnChangePwd" value="§§BTN/PWD" onclick="btnOnChangePwd();"/>--%>
          <div>
              <p style="position: relative; margin: 0px 20px; color: white">
                  §§TBL/OBLIG
              </p>
          </div>

         <div style="width: 100%; display: flex; justify-content: space-around;padding: 5px 12px 0px 12px;">
               <input type="button" style="width: 100%;margin: 4px;" class="formButtonDisabled" id="btnDelete" value="§§BTN/DEL" onclick="btnOnDelete();" />
              &nbsp;
              <input  style="width: 100% ;margin: 4px;visibility: hidden" data-bind="visible: _vars.RoleID == adminRoleID || _vars.RoleID == operatorRoleID" type="button" class="formButton" id="btnNew" value="§§BTN/NEW"  onclick="btnOnNew();" />
         </div>


        
         
       
      </div>

      <div style="width: 100%; display: flex; justify-content: space-around; margin-top:5px;padding: 0px 12px 5px 12px;">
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
         <% #if DEBUG %>
    <script type="text/javascript" src="js/pages/configUser.js?v=<%=Application["Version"].ToString()%>">
      
        
    </script>
    <% #else %>
    <script type="text/javascript" src="dist/pages/configUser.min.js?v=<%=Application["Version"].ToString()%>">
      
    </script>
    <% #endif %>


    <script id="jsbin-javascript">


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

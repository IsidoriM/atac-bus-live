<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="AccessControlPerson.aspx.cs" Inherits="Landscape.Web.AccessControlPerson" %>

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
    </section>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="Content" runat="server">
    <style>
        .form_acsPerson {
            width: 100% !important;
        }

        .cell {
            width: 8vw !important;
            padding-right: 1vw;
        }

        .cellLast {
            width: 20vw !important;
            padding-right: 1vw;
            vertical-align: middle
        }

        .cell_label {
            width: 5vw !important;
            padding-left: 1vw;
        }

        .chosen-choices:focus {
            outline: none
        }

        #td_ddlAcsBadgeCategory ul.chosen-choices {
            max-height: 7.5vh;
            overflow: auto;
        }

        #td_ddlAcsBadgeGroup ul.chosen-choices {
            max-height: 7.5vh;
            overflow: auto;
        }

        #td_ddlAcsBadgeGroup .chosen-choices {
            width: 100%;
            height: 7.5vh !important;
            vertical-align: top;
            top: auto
        }

        #td_ddlAcsBadgeCategory .chosen-choices {
            width: 100%;
            height: 7.5vh !important;
            vertical-align: top;
        }

        .chosen-search-input {
            background: transparent
        }

        #td_ddlAcsUserBadge .chosen-choices {
            width: 100%
        }

        /* usato prima della selezione di una chiave, per non stravolgere il layout della tabella */
        .fakeChosen {
            height: 7.5vh !important;
            vertical-align: top;
            background-color: #333333;
        }

        /* apertura lista sopra all'oggetto */
        #td_ddlAcsUserBadge .chosen-drop {
            top: auto;
            position: absolute;
            display: flow-root;
            max-height: 130px;
            overflow-y: auto;
            z-index: 999999999;
            clip-path: margin-box;
        }

        /* apertura lista sopra all'oggetto */
        #td_ddlAcsBadgeGroup .chosen-drop {
            top: auto;
            bottom: 8vh;
        }

        /* apertura lista sopra all'oggetto */
        #td_ddlAcsBadgeCategory .chosen-drop {
            top: auto;
           /*  bottom: 8vh;*/
            overflow-y: auto;
            height: 120px;
        }

        .loading-spinner {
            width: 130px;
            height: 130px;
            border: 30px solid transparent;
            border-top: 30px solid #ccc;
            border-radius: 50%;
            animation: spin 1.8s linear infinite;
            position: absolute;
            top: 25%;
            left: 45%;
            transform: translate(-44%, -47%);
            z-index: 2;
        }
        .chosen-container-multi .chosen-results {
            margin: 0;
            padding: 0;
            display: contents;
        }

        #divKeyOverlay {
            opacity: 1;
            padding-left: 20px;
            background-color: #3b424a;
            width: 100%;
            height: 30%;
            position: absolute;
            z-index: 10000;
            color: #909090;
        }

        .footer-table-add-person {
            display: flex;
            flex-wrap: wrap;
            justify-content: center;
            padding: 15px
        }
    </style>


    <table id="tblPaging" border="0" style="top: 0; position: relative; width: 95%; height: 100%; display: none;" data-bind="visible: true">

        <tr style="text-align: center">
            <td class="LabelBig" colspan="2" style="top: 0px; position: relative; width: 95%; height: 100px; max-height: 150px;">§§TBL/TITLE
                <i class="fa fa-eye" aria-hidden="true" style="cursor: pointer;" onclick="openFilterTable()"></i>
            </td>


        </tr>

        <tr id="filterTable_user" class="filterTableTrDiv">

            <td class="td-filter">

                <div id="filterPanel">
                    SEZIONE FILTRI
                </div>

            </td>
        </tr>

        <tr style="text-align: center">
            <td style="vertical-align: top; height: 55%">

                <div id="divEmpty" class="formLabel" style="visibility: collapse; position: absolute;">&nbsp;§§MSG/EMPTY</div>


                <!-- Tabella -->

                <!-- Tabella filtrabile -->
         

                <table id="tblData" class="table-test" style="width: 98%; min-width: 98%; margin: 0 auto;">
                    <thead class="tabel-test-thead">
                        <tr>
                            <th id="user-id" onclick="onSearchAcsUserID(this,'§§TBL/ID')" class="fixed-col-left user-id">
                                <span class="rounded"></span>
                                §§TBL/ID&nbsp;
                                &nbsp;
                                <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                    <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                    <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                </div>
                            </th>

                            <th id="user-type" onclick="onSearchAcsUserType(this,'§§TBL/TYPE')" class="fixed-col-left fixed-col-left-2 user-type">
                                <span class="rounded"></span>
                                §§TBL/TYPE&nbsp;
                                 &nbsp;
                                 <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                     <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                     <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                 </div>
                            </th>

                              <th id="user-tenant" onclick="onSearchAcsUserTenant(this,'§§TBL/TENANT')" class="fixed-col-left fixed-col-left-3 user-tenant">
                                  <span class="rounded"></span>
                                  §§TBL/TENANT&nbsp;
                                   &nbsp;
                                   <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                       <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                       <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                   </div>
                              </th>

                            <th id="user-lastname" onclick="onSearchAcsUserLastName(this,'§§TBL/LASTNAME')" class="scrollable-col user-lastname">
                                <span class="rounded"></span>
                                §§TBL/LASTNAME&nbsp;
                                &nbsp;
                                <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                    <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                    <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                </div>
                            </th>

                            <th id="user-name" onclick="onSearchAcsUserName(this,'§§TBL/NAME')" class="scrollable-col user-name">
                                <span class="rounded"></span>
                                §§TBL/NAME&nbsp;
                                &nbsp;
                                <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                    <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                    <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                </div>
                            </th>


                            <th id="user-birthPlace" onclick="onSearchAcsUserBirthPlace(this,'§§TBL/BIRTH_PLACE')" class="scrollable-col user-birthPlace">
                                <span class="rounded"></span>
                                §§TBL/BIRTH_PLACE&nbsp;
                                &nbsp;
                                <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                    <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                    <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                </div>
                            </th>
                            <th id="user-birthDate" onclick="onSearchAcsUserBirthDate(this,'§§TBL/BIRTH_DATE')" class="scrollable-col user-birthDate">
                                <span class="rounded"></span>
                                §§TBL/BIRTH_DATE&nbsp;
                                &nbsp;
                                <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                    <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                    <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                </div>
                            </th>
                            <th id="user-startDate" onclick="onSearchAcsUserStartDate(this,'§§TBL/START_WORK_DATE')" class="scrollable-col user-startDate">
                                <span class="rounded"></span>
                                §§TBL/START_WORK_DATE&nbsp;
                                    &nbsp;
                             
                            </th>
                            <th id="user-endDate" onclick="onSearchAcsUserEndDate(this,'§§TBL/END_WORK_DATE')" class="scrollable-col user-endDate">
                                <span class="rounded"></span>
                                §§TBL/END_WORK_DATE&nbsp;
                                    &nbsp;
                               
                            </th>

                            <th id="user-gender" onclick="onSearchAcsUserGender(this,'§§TBL/GENDER')" class="scrollable-col user-gender">
                                <span class="rounded"></span>
                                §§TBL/GENDER&nbsp;
                                &nbsp;
                                
                            </th>

                            <th id="user-codFIsc" onclick="onSearchAcsUserFiscalCode(this,'§§TBL/FISCAL_CODE')" class="scrollable-col user-codFIsc">
                                <span class="rounded"></span>
                                §§TBL/FISCAL_CODE&nbsp;
                                &nbsp;
                               
                            </th>

                            <th id="user-company" onclick="onSearchAcsUserCompany(this,'§§TBL/COMPANY')" class="scrollable-col user-company">
                                <span class="rounded"></span>
                                §§TBL/COMPANY&nbsp;
                                &nbsp;
                                <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                    <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                    <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                </div>
                            </th>

                            <th id="user-identCode" onclick="onSearchAcsUserIdentCode(this,'§§TBL/IDENTCODE')" class="scrollable-col user-identCode">
                                <span class="rounded"></span>
                                §§TBL/IDENTCODE&nbsp;
                                &nbsp;
                            <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                <img class="thead-arrow-asc" src="img/sortDesc.png" />
                            </div>
                            </th>

                            <th id="user-terrCode" onclick="onSearchAcsUserTerritorialCode(this,'§§TBL/TERRITORIALCODE')" class="scrollable-col user-terrCode">
                                <span class="rounded"></span>
                                §§TBL/TERRITORIALCODE&nbsp;
                              &nbsp;
                              <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                  <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                  <img class="thead-arrow-asc" src="img/sortDesc.png" />
                              </div>
                            </th>

                            <th id="user-operUnit" onclick="onSearchAcsUserOperationUnit(this,'§§TBL/OPERUNIT')" class="scrollable-col user-operUnit">
                                <span class="rounded"></span>
                                §§TBL/OPERUNIT&nbsp;
                              &nbsp;
                      
                            </th>

                            <th id="user-note" onclick="onSearchAcsUserNote(this,'§§TBL/NOTE')" class="scrollable-col user-note">
                                <span class="rounded"></span>
                                §§TBL/NOTE&nbsp;
                             &nbsp;
                         
                            </th>
                                  <th id="user-docNum" onclick="onSearchAcsUserDocNum(this,'§§TBL/DOCUMENT_NUMBER')" class="scrollable-col user-docNum">
                                  <span class="rounded"></span>
                                  §§TBL/DOCUMENT_NUMBER&nbsp;
                               &nbsp;
                               
                              </th>

                            <th id="user-email" onclick="onSearchAcsUserEmail(this,'§§TBL/EMAIL')" class="scrollable-col user-email">
                                <span class="rounded"></span>
                                §§TBL/EMAIL&nbsp;
                                &nbsp;
                                
                            </th>

                            <th id="user-phone" onclick="onSearchAcsUserPhone(this,'§§TBL/PHONE')" class="scrollable-col user-phone">
                                <span class="rounded"></span>
                                §§TBL/PHONE&nbsp;
                                &nbsp;
                               
                            </th>

                            <th id="user-role" onclick="onSearchUserUserRole(this,'§§TBL/ROLE')" class="scrollable-col user-role">
                                <span class="rounded"></span>
                                §§TBL/ROLE&nbsp;                       
                            <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                <img class="thead-arrow-asc" src="img/sortDesc.png" />
                            </div>
                            </th>
                            
                        </tr>
                    </thead>
                <tbody data-bind="fastForEach: { data: page, afterRender: SetPresetViewTable }" style="top: 2px; position: relative;"> 
                  

                    <!--
 <tr style="line-height: 2vw" class="dataTableSelectedRow" data-bind="click: $root.paging.select.bind($data, $index()) ">
 <tr style="line-height: 2vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">  
                            -->
                        <tr style="height:2.1vw;" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">
                            <td data-bind="text: AcsUserID" class="fixed-col-left user-id"></td>
                            <td data-bind="text: AcsUserTypeName" class="fixed-col-left fixed-col-left-2 user-type"></td>  
                            <td data-bind="text: TenantName" class="fixed-col-left fixed-col-left-3 user-tenant"></td>    
                            <td data-bind="text: AcsUserLastName" class="scrollable-col user-lastname"></td>
                            <td data-bind="text: AcsUserName" class="scrollable-col user-name"></td>
                            <td data-bind="text: AcsUserBirthPlace" class="scrollable-col user-birthPlace"></td>
                            <td data-bind="text: AcsUserBirthDate" class="scrollable-col user-birthDate"></td>

                            <td data-bind="text: AcsUserStartWorkDate"   class="scrollable-col user-startDate"></td>
                            <td data-bind="text: AcsUserEndWorkDate"   class="scrollable-col user-endDate"></td>

                            <td data-bind="text: GenderName" class="scrollable-col user-gender"></td>    
                            <td data-bind="text: AcsUserFiscalCode" class="scrollable-col user-codFIsc"></td>
                            <td data-bind="text: AcsUserCompanyName" class="scrollable-col user-company"></td>
                            <td data-bind="text: AcsUserIdentCode" class="scrollable-col user-identCode"></td>
                            <td data-bind="text: TenantCodTerr" class="scrollable-col user-terrCode"></td>
                            <td data-bind="text: AcsUserOperUnit" class="scrollable-col user-operUnit"></td>
                            <td data-bind="text: AcsUserNote" class="scrollable-col user-note"></td>
                            <td data-bind="text: AcsUserDocumentNumber" class="scrollable-col user-docNum"></td>

                            <td data-bind="text: AcsUserEmail" class="scrollable-col user-email"></td>
                            <td data-bind="text: AcsUserPhone" class="scrollable-col user-phone"></td>
                            <td data-bind="text: AcsUserRoleName" class="scrollable-col user-role"></td>

                        </tr>
                    </tbody>
                </table>



                <!-- CONTATORE -->
                <table class="dataTable" style="width: 98%; min-width: 20vw; margin: 0 auto; vertical-align: top;">
                    <thead>
                        <tr>
                            <th>
                                <div id="divTotale" style="visibility: collapse; display: flex; flex-direction: column;">
                                    <div style="position: relative">
                                        <div style="position: absolute; margin: 0; top: 50%; transform: translateY(-50%);">
                                            §§MSG/TOTAL_GRID&nbsp;:&nbsp;
                                            <div id="numRecTotale" style="display: inline; margin-bottom: 5px; margin-right: 5px;"></div>
                                        </div>
                                         
                                        <div id="tdPaging" style="float: right">
                                            <img src="img/fileType/pdf.png" title="§§MSG/EXPORT_PDF" onclick="pdfExport();" style="width: 2vw; vertical-align: unset; padding-bottom: 5px" />
                                            <img src="img/fileType/csv.png" title="§§MSG/EXPORT_CSV" onclick="csvExport();" style="width: 2vw; vertical-align: unset; padding-bottom: 5px" />
                                            <img src="img/fileType/xls.png" title="§§MSG/EXPORT_XLS" onclick="xlsExport();" style="width: 2vw; vertical-align: unset; padding-bottom: 5px" />
                                            <!--ko paging-control: { pageIndex: pageIndex, itemCount: itemCount, perPage: perPage }-->
                                            <!--/ko-->
                                        </div>

                                    </div>
                                </div>
                            </th>
                        </tr>
                    </thead>
                </table>
            </td>
        </tr>
        <tr style="text-align: center">
            <td style="vertical-align: top">

                <div style="padding-top: 15px;">
                    <table style="width: 100%; height: 100%">
                        <tr>
                            <td>

                                <ul class="nav nav-tabs nav-justified" style="width: 98%; min-width: 24vw; margin: 0 auto; vertical-align: top;">
                                    <li class="active"><a data-toggle="tab" href="#tabs_AcsUser-Registry" style="text-transform: uppercase;">§§TBL/REGISTRY</a></li>
                                    <li><a data-toggle="tab" href="#tabs_AcsUser-Key" style="text-transform: uppercase;">§§TBL/KEY</a></li>
                                    <li><a data-toggle="tab" href="#tabs_AcsUser-Access" style="text-transform: uppercase;">§§TBL/ACCESS</a></li>
                                </ul>
                                <!-- -->
                                <div class="tab-content tab_acsPerson" style="width: 98%; min-width: 24vw; margin: 0 auto; vertical-align: top;">

                                    <div id="tabs_AcsUser-Registry" class="tab-pane fade in active" style="max-width: 100%">
                                        <table border="0" class="formTable tab_acsPerson" style="width: 100%; height: 100%; border-spacing: 0px; border-spacing: 12px; border-collapse: separate;">

                                            <tr>

                                                <td class="formLabel cell_label">§§TBL/TENANT</td>
                                                <td class="formLabel cell">
                                                    <div style="display: inline-flex; white-space: nowrap;width: 100%;">             
                                                    <select id="ddlAcsTenant" class="formInput form_acsPerson" data-bind="options: allAcsTenants, optionsText: 'TenantName', optionsValue: 'TenantID',value: selectedAcsTenantID,optionsCaption: selCaption ,
                                                        disable: selected() ? true:false"></select>
                    
                                                        &nbsp;&nbsp;&nbsp;&nbsp;
         <div style="float: left; display: none" id="imgTenantLock" title="§§TBL/TENANT_LOCK_PERSON"><i class="fa fa-lock" style="color: white; font-size: 1vw"></i></div>
                                                    </div>
                                                </td>

                                                <td class="formLabel form_acsPerson cell_label">§§TBL/BIRTH_DATE</td>
                                                <td class="cell">
                                                    <input id="txtAcsUserBirthDate" class="formInput form_acsPerson" type="text" data-bind="value: selected() ? selected().AcsUserBirthDate : ''" />
                                                </td>

                                                <td class="formLabel form_acsPerson cell_label">§§TBL/PHONE</td>
                                                <td class="cell">
                                                    <input id="txtAcsUserPhone" class="formInput form_acsPerson" type="text" data-bind="value: selected() ? selected().AcsUserPhone : ''" />
                                                </td>

                                            </tr>

                                            <tr>

                                                <td class="formLabel form_acsPerson cell_label">§§TBL/TYPE</td>
                                                <td class="cell">
                                                    <select id="ddlAcsUserType" class="formInput form_acsPerson" data-bind="options: allAcsUserType, optionsText: 'Name', optionsValue: 'Id',value: selectedAcsUserTypeID, optionsCaption: selCaption"></select>

                                                </td>

                                                <td class="formLabel form_acsPerson cell_label">§§TBL/GENDER</td>
                                                <td class="cell">

                                                    <select id="ddlAcsGender" class="formInput form_acsPerson" data-bind="options: allAcsGender, optionsText: 'Name', optionsValue: 'Id',value: selectedAcsGenderID, optionsCaption: selCaption"></select>

                                                </td>

                                                <td class="formLabel form_acsPerson cell_label">§§TBL/TERRITORIALCODE</td>
                                                <td class="cell">
                                                    <input id="txtAcsUserTerritorialCode" class="formInput form_acsPerson" style="opacity:0.7;" type="text" data-bind="value: selected() ? selected().TenantCodTerr : ''" disabled="disabled" />
                                                </td>

                                            </tr>

                                            <tr>
                                                <td class="formLabel form_acsPerson cell_label">§§TBL/LASTNAME</td>
                                                <td class="cell">
                                                    <input id="txtAcsUserLastName" class="formInput form_acsPerson" type="text" data-bind="value: selected() ? selected().AcsUserLastName : ''" />
                                                </td>

                                                <td class="formLabel form_acsPerson cell_label">§§TBL/BIRTH_PLACE</td>
                                                <td class="cell">
                                                    <input id="txtAcsUserBirthPlace" class="formInput form_acsPerson" type="text" data-bind="value: selected() ? selected().AcsUserBirthPlace : ''" />
                                                </td>

                                                <td class="formLabel form_acsPerson cell_label">§§TBL/EMAIL</td>
                                                <td class="cell">
                                                    <input id="txtAcsUserEmail" class="formInput form_acsPerson" type="text" data-bind="value: selected() ? selected().AcsUserEmail : ''" />
                                                </td>
                                            </tr>

                                            <tr>

                                                <td class="formLabel form_acsPerson cell_label">§§TBL/NAME</td>
                                                <td class="cell">
                                                    <input id="txtAcsUserName" class="formInput form_acsPerson" type="text" data-bind="value: selected() ? selected().AcsUserName : ''" />
                                                </td>

                                                <td class="formLabel form_acsPerson cell_label">§§TBL/FISCAL_CODE</td>
                                                <td class="cell">
                                                    <input id="txtAcsUserFiscalCode" class="formInput form_acsPerson" type="text" data-bind="value: selected() ? selected().AcsUserFiscalCode : ''" />
                                                </td>

                                                <td class="formLabel form_acsPerson cell_label">§§TBL/NOTE</td>
                                                <td class="cell" rowspan="1">
                                                    <textarea id="txtAcsUserNote" class="formInput form_acsPerson" style="max-height: 80px; min-height: 20px" rows="1" data-bind="value: selected() ? selected().AcsUserNote : ''"></textarea>
                                                </td>

                                            </tr>

                                            <tr>
                                                <td class="formLabel form_acsPerson cell_label">§§TBL/USERCODE</td>
                                                <td class="cell">
                                                    <input id="txtAcsUserIdentCode" class="formInput form_acsPerson" type="text" data-bind="value: selected() ? selected().AcsUserIdentCode : ''" />
                                                </td>

                                                <td class="formLabel form_acsPerson cell_label">§§TBL/DOCUMENT_NUMBER</td>
                                                <td class="cell">
                                                    <input id="txtAcsUserDocumentNumber" class="formInput form_acsPerson" type="text" data-bind="value: selected() ? selected().AcsUserDocumentNumber : ''" />
                                                </td>

                                                <td class="formLabel form_acsPerson cell_label">§§TBL/COMPANY</td>
                                                <td>
                                                    <select id="ddlAcsCompany" class="formInput form_acsPerson" data-bind="options: allAcsCompany, optionsText: 'AcsCompanyName', optionsValue: 'AcsCompanyID',value: selectedAcsCompanyID,optionsCaption: selCaption"></select>
                                                </td>


                                            </tr>

                                            <tr>
                                                <td class="formLabel form_acsPerson cell_label">§§TBL/START_WORK_DATE</td>
                                                <td class="cell">
                                                    <input id="txtAcsUserStartWorkDate" class="formInput form_acsPerson" type="text" data-bind="value: selected() ? selected().AcsUserStartWorkDate : ''" />
                                                </td>
                                                <td class="formLabel form_acsPerson cell_label">§§TBL/END_WORK_DATE</td>
                                                <td class="cell">
                                                    <input id="txtAcsUserEndWorkDate" class="formInput form_acsPerson" type="text" data-bind="value: selected() ? selected().AcsUserEndWorkDate : ''" />
                                                </td>
                                                <td class="formLabel form_acsPerson cell_label">§§TBL/ROLE</td>
                                                <td>
                                                    <select id="ddlAcsRole" class="formInput form_acsPerson" data-bind="options: allAcsRole, optionsText: 'AcsRoleName', optionsValue: 'AcsRoleID',value: selectedAcsRoleID, optionsCaption: selCaption"></select>
                                                </td>
                                            </tr>

                                            <tr>

                                                <td class="formLabel form_acsPerson cell_label">§§TBL/OPERUNIT</td>
                                                <td class="cell">
                                                    <input id="txtAcsUserOperationUnit" class="formInput form_acsPerson" type="text" data-bind="value: selected() ? selected().AcsUserOperUnit : ''" />

                                                </td>


                                            </tr>

                                        </table>
                                    </div>

                                    <div id="tabs_AcsUser-Key" class="tab-pane fade" style="height: 26vh; overflow: auto; border: 1px solid white;">
                                        <table border="0" id="tblKey" class="formTable tab_acsPerson tab_acsPerson_keys" style="">
                                            <thead>
                                                <tr style="height: 2vw;">
                                                    <td class="formLabel cell_label">§§TBL/BADGE_ASSIGNED</td>
                                                    <td id="td_ddlAcsUserBadge" class="cell" colspan="7"></td>
                                                </tr>
                                            </thead>

                                            <tbody>
                                                <tr>
                                                    <td>
                                                        <div id="divKeyOverlay">
                                                            <br />
                                                            §§TBL/SELECT_BADGE
                                                        </div>
                                                    </td>
                                                </tr>

                                                <tr>
                                                    <td class="formLabel cell_label">§§TBL/TENANT</td>
                                                    <td class="formLabel cell">
                                                        <div style="display: inline-flex; white-space: nowrap;">
                                                            <div class="formLabel" style="float: left; font-weight: bold" id="lblBadgeTenantName"></div>
                                                            &nbsp;&nbsp;&nbsp;&nbsp;
                                                            <div style="float: left; display: none" id="imgBadgeTenantLock" title="§§TBL/TENANT_LOCK_BADGE"><i class="fa fa-lock" style="color: white; font-size: 1vw"></i></div>
                                                        </div>
                                                    </td>

                                                    <td class="formLabel cell_label">§§TBL/BADGE_CLASS </td>
                                                    <td id="tdAcsBadgeClassificationName" class="cell">
                                                        <div style="display: inline-flex;">
                                                            <div id="txtAcsBadgeClassificationName" class="formLabel" style="float: left;"></div>
                                                            &nbsp;&nbsp;&nbsp;&nbsp;
                                                            <div style="float: left;" id="imgBadgeClassLock" title="§§TBL/CLASS_LOCK_BADGE"><i class="fa fa-lock" style="color: white; font-size: 1vw"></i></div>
                                                        </div>
                                                    </td>

                                                    <td class="formLabel form_acsBadge cell_label">§§TBL/BADGE_DATE_START</td>
                                                    <td style="white-space: nowrap" class="cell">
                                                        <input id="txtAcsUserBadgeDateStart" style="width: 5vw !important;" class="formInput form_acsBadge" type="text" />
                                                        <span class="formLabel form_acsBadge" style="text-align: right">§§TBL/BADGE_DATE_TIME_START</span>
                                                        &nbsp;&nbsp;
                                                        <input id="txtAcsUserBadgeDateStart_Time" style="width: 2.5vw !important;" class="formInput form_acsBadge" type="text" />
                                                    </td>
                                                      <td class="formLabel cell_label">§§TBL/BADGE_CATEGORY</td>
                                                        <td rowspan="2" class="cellLast">
                                                            <div id="td_ddlAcsBadgeCategory" class="fakeChosen">
                                                            </div>
                                                        </td>
                                                <!-- 
                                                        <td class="formLabel cell_label">§§TBL/BADGE_GROUP</td>
                                                            <td class="cellLast" rowspan="2">
                                                            <div id="td_ddlAcsBadgeGroup" class="fakeChosen"></div>
                                                            </td>
                                                    -->

                                                </tr>

                                                <tr>
                                                    <td class="formLabel cell_label">§§TBL/BADGE_TYPE</td>
                                                    <td class="cell">
                                                        <div style="display: inline-flex;">
                                                            <div id="txtAcsBadgeTypeName" class="formLabel" style="float: left;"></div>
                                                            &nbsp;&nbsp;&nbsp;&nbsp;
                                                            <div id="divPendingUpdates" class="markerBlink" title="§§TBL/PENDINGS_TITLE" style="display: none; float: left;"><i class="fa fa-cog" style="color: white; font-size: 1vw"></i></div>
                                                        </div>
                                                    </td>
                                                    <td class="formLabel cell_label">§§TBL/BADGE_SN</td>
                                                    <td id="txtAcsBadgeSN" class="formLabel cell"></td>

                                                    <td class="formLabel form_acsBadge cell_label">§§TBL/BADGE_DATE_END</td>
                                                    <td class="cell" style="white-space: nowrap">
                                                        <input id="txtAcsUserBadgeDateEnd" style="width: 5vw !important;" class="formInput form_acsBadge" type="text" />
                                                        <span class="formLabel form_acsBadge" style="text-align: right">§§TBL/BADGE_DATE_TIME_END</span>
                                                        &nbsp;&nbsp;
                                                        <input id="txtAcsUserBadgeDateEnd_Time" style="width: 2.5vw !important;" class="formInput form_acsBadge" type="text" />
                                                    </td>
                                                    <td colspan="2">&nbsp;
                                                    </td>
                                                </tr>

                                                <tr>
                                                    <td class="formLabel cell_label">§§TBL/BADGE_CODE</td>
                                                    <td id="txtAcsBadgeCode" class="formLabel cell"></td>

                                                    <td class="formLabel cell_label">§§TBL/BADGE_CODE_LF</td>
                                                    <td id="txtAcsBadgeCode2" class="formLabel cell"></td>

                                                    <td class="formLabel form_acsBadge cell_label">§§TBL/BADGE_OFFLINE</td>
                                                    <td class="cell" style="text-align: left">
                                                        <input id="chkAcsUserBadgeOffline" class="formCheckbox form_acsBadge" type="checkbox" />
                                                    </td>

                                                  
                                                </tr>

                                                <tr>
                                                    <td class="formLabel form_acsBadge cell_label">§§TBL/BADGE_ACTIVE</td>
                                                    <td class="cell" style="text-align: left">
                                                        <input id="chkAcsUserBadgeActive" class="formCheckbox form_acsBadge" type="checkbox" />
                                                    </td>

                                                    <td class="formLabel form_acsBadge cell_label">
                                                        <span class="trAcsUserBadgeRevalHours" style="display: none">§§TBL/BADGE_REVAL</span>
                                                        <span class="trAcsUserBadgeRevalHours" style="font-size: 0.7vw !important" id="revalInfo"></span>
                                                    </td>
                                                    <td class="cell">
                                                        <input id="txtAcsUserBadgeRevalDays" class="formInput form_acsBadge trAcsUserBadgeRevalHours" style="width: 1.7vw !important; display: none" type="text" />
                                                        <input id="txtAcsUserBadgeRevalHours" class="formInput form_acsBadge trAcsUserBadgeRevalHours" style="width: 1.7vw !important; display: none" type="text" />
                                                        <input id="txtAcsUserBadgeRevalMinutes" class="formInput form_acsBadge trAcsUserBadgeRevalHours" style="width: 1.7vw !important; display: none" type="text" />
                                                    </td>
                                                    <td>
                                                        <input type="button" class="formButton" id="btnSendToken" style="display: none" value="§§BTN/TOKEN" onclick="BtnSendToken();" />
                                                    </td>
                                                    <td colspan="2">&nbsp;
                                                    </td>
                                                </tr>
                                            </tbody>



                                        </table>
                                    </div>

                                    <div id="tabs_AcsUser-Access" class="tab-pane fade" style="height: 22vh; overflow: auto;">
                                        <%--<div id="tblAcsAccess_Refresh" style="color: #f6f6f6"><i class="fa fa-refresh fa-2x" aria-hidden="true" onclick="refreshAcsAccess()"></i></div>--%>
                                        <div class="fixed-table-container zupa formTable" style="width: 100%; height: 100%; overflow: hidden">
                                            <div class="header-background"></div>
                                            <div class="fixed-table-container-inner" style="width: 100%; height: 18vh;">
                                                <table id="tblAcsAccess" class="dataTable tab_acsPerson fixedHeaderTable" style="width: 100%">
                                                    <thead style="text-transform: uppercase">
                                                        <tr>
                                                            <th style="height: auto !important; width: 10%">
                                                                <div class="th-center">
                                                                    <div class="th-inner">
                                                                        <span>
                                                                            <span id="tblAcsAccess_Refresh" style="color: #f6f6f6; position: static; left: 33vw; z-index: 10000">
                                                                                <i class="fa fa-refresh fa-2x" style="font-size: 1.2em" aria-hidden="true" onclick="refreshAcsAccess()"></i>
                                                                            </span>&nbsp;§§TBL/ACCESS_DATA
                                                                        </span>
                                                                    </div>
                                                                </div>
                                                            </th>
                                                            <th style="height: auto !important">
                                                                <div class="th-center">
                                                                    <div class="th-inner"><span>§§TBL/ACCESS_TYPE</span></div>
                                                                </div>
                                                            </th>
                                                            <th style="height: auto !important">
                                                                <div class="th-center">
                                                                    <div class="th-inner"><span>§§TBL/ACCESS_CODE</span></div>
                                                                </div>
                                                            </th>
                                                            <th style="height: auto !important">
                                                                <div class="th-center">
                                                                    <div class="th-inner"><span>§§TBL/ACCESS_LOCATION</span></div>
                                                                </div>
                                                            </th>
                                                            <th style="height: auto !important">
                                                                <div class="th-center">
                                                                    <div class="th-inner"><span>§§TBL/ACCESS_GATE</span></div>
                                                                </div>
                                                            </th>
                                                        </tr>
                                                    </thead>
                                                    <tbody id="tblAcsAccess_body">
                                                   
                                                        
                                                    </tbody>
                                                </table>
                                            </div>
                                        </div>

                                    </div>
                                </div>

                            </td>
                        </tr>

                        <tr>
                            <td>
                                <div class="footer-table-add-person">
                                    <input type="button" class="formButtonDisabled" id="btnConfirm" value="§§BTN/CREATE" onclick="btnOnConfirm();" style="margin-right: 25px; width: 150px" />
                                    <input type="button" class="formButtonDisabled" id="btnDelete" value="§§BTN/DEL" onclick="btnOnDelete();" style="margin-right: 25px; width: 150px" />
                                    <input type="button" class="formButton" id="btnNew" value="§§BTN/NEW" style="width: 10vw; visibility: hidden; margin-right: 25px; width: 150px" onclick="btnOnNew();" />
                                    <img src="img/fileType/pdf.png" title="§§MSG/EXPORT_PDF" onclick="pdfExportUser();" style="width: 2vw; vertical-align: unset; padding-bottom: 5px" />
                                    <img src="img/fileType/csv.png" title="§§MSG/EXPORT_CSV" onclick="csvExportUser();" style="width: 2vw; vertical-align: unset; padding-bottom: 5px" />
                                    <img src="img/fileType/xls.png" title="§§MSG/EXPORT_XLS" onclick="xlsExportUser();" style="width: 2vw; vertical-align: unset; padding-bottom: 5px" />
                                </div>
                            </td>
                        </tr>

                    </table>
                </div>


            </td>

        </tr>
    </table>

    <div class="modal fade" id="modalCsv" role="dialog">
        <div class="modal-dialog">

            <!-- Modal content-->
            <div class="modal-content">
                <div class="modal-body">
                    <h3 style="color: white">§§MSG/CSV</h3>
                    <input type="file" style="color: white;" id="dealCsv" accept=".csv" />
                </div>
                <div class="modal-footer">
                    <button type="button" id="btnSendCsv" class="btn btn-default">§§BTN/CSV_SEND</button>
                </div>
            </div>

        </div>
    </div>

    <script type="text/javascript">var EnableTokenMobile ="<%=EnableTokenMobile%>";</script>
    <script type="text/javascript">var importEnable ="<%=ImportEnable%>";</script>
    <script id="paging-control" type="text/html">
            
    </script>
    <% #if DEBUG %>
    <script type="text/javascript" src="js/pages/accessControlPerson.js?v=<%=Application["Version"].ToString()%>">


    </script>
    <% #else %>
    <script type="text/javascript" src="dist/pages/accessControlPerson.min.js?v=<%=Application["Version"].ToString()%>">

    </script>
    <% #endif %>

</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentInfo" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="ContentAlarms" runat="server">
    <uc1:NavMenu runat="server" ID="NavMenu" />

    <script type="text/javascript">
        $(document).ready(function () {
            initAccessControlMenu();
            
        });
    </script>
             
  
</asp:Content>


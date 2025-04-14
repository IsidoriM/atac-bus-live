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
            padding-right:1vw;
        }

        .cellLast {
            width: 20vw !important;
            padding-right:1vw;
            vertical-align:middle
        }

        .cell_label {
            width: 5vw !important;
            padding-left:1vw;
        }
         .chosen-choices:focus {
            outline:none
        }   

        #td_ddlAcsBadgeCategory ul.chosen-choices{
            max-height:7.5vh;
            overflow: auto;
        }

        #td_ddlAcsBadgeGroup ul.chosen-choices{
            max-height:7.5vh;
            overflow: auto;
        }

        #td_ddlAcsBadgeGroup .chosen-choices {
            width: 100%;
            height: 7.5vh !important;
            vertical-align:top;
            top: auto
        }

        #td_ddlAcsBadgeCategory .chosen-choices {
            width: 100%;
            height: 7.5vh !important;
            vertical-align:top;
        }

        .chosen-search-input {
            background:transparent
        }

        #td_ddlAcsUserBadge .chosen-choices {
            width: 100%
        }

        /* usato prima della selezione di una chiave, per non stravolgere il layout della tabella */
        .fakeChosen {
            height: 7.5vh !important;
            vertical-align:top;
            background-color:#333333;
        }

        /* apertura lista sopra all'oggetto */
        #td_ddlAcsUserBadge .chosen-drop {
            top: auto;
            bottom: 3vh;
        }

        /* apertura lista sopra all'oggetto */
        #td_ddlAcsBadgeGroup .chosen-drop {
            top: auto;
            bottom: 8vh;
        }

        /* apertura lista sopra all'oggetto */
        #td_ddlAcsBadgeCategory .chosen-drop {
            top: auto;
            bottom: 8vh;
        }

        #divKeyOverlay {
            opacity:1;
            margin-top: -10px;
            background-color: #3b424a;
            width:95.1%;
            height:18.2%;
            position:absolute;
            z-index:10000;
            color: #909090;
        }

    </style>


    <table id="tblPaging" border="0" style="top: 0; position: relative; width: 95%; height: 100%; display: none;" data-bind="visible: true">

        <tr style="text-align: center">
            <td class="LabelBig" colspan="2" style="top: 0px; position: relative; width: 95%; height: 100%;">§§TBL/TITLE</td>
        </tr>
        <tr style="text-align: center">
            <td style="vertical-align: top; height:55%">
                <div id="divEmpty" class="formLabel" style="visibility: collapse; position: absolute;">&nbsp;§§MSG/EMPTY</div>
                <table id="tblData" class="dataTable" style="width: 98%; min-width: 20vw; margin: 0 auto;">
                    <thead>
                        <tr>
                            <th onclick="onSearchAcsUserID()">§§TBL/ID&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchTextAcsUserID_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTextAcsUserID');" src="img/closeRed.png"/>
                            </th>
                            <th onclick="onSearchAcsUserLastName()">§§TBL/LASTNAME&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchTextAcsUserLastName_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTextAcsUserLastName');" src="img/closeRed.png"/>
                            </th>
                            <th>
                                §§TBL/NAME&nbsp;
                                <img onclick="onSearchAcsUserName()" src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchTextAcsUserName_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTextAcsUserName');" src="img/closeRed.png"/>
                            </th>
                            <th>
                                §§TBL/FISCAL_CODE&nbsp;
                                <img onclick="onSearchUserFiscalCode()" src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchTextAcsUserFiscalCode_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTextAcsUserFiscalCode');" src="img/closeRed.png"/>
                            </th>
                            <th>
                                §§TBL/ROLE&nbsp;
                                <img onclick="onSearchUserUserRole()" src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchTextAcsUserRole_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTextAcsUserRole');" src="img/closeRed.png"/>
                            </th>
                            <th>
                                §§TBL/COMPANY&nbsp;
                                <img onclick="onSearchUserComapany()" src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchTextAcsUserComapany_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTextAcsUserComapany');" src="img/closeRed.png"/>
                            </th>
                            <th>
                                §§TBL/START_DATE&nbsp;
                                <img id="searchAcsUserStartWorkDate" src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchTextAcsUserStartWorkDate_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTextAcsUserStartWorkDate');" src="img/closeRed.png"/>
                            </th>
                            <th>
                                §§TBL/END_DATE&nbsp;
                                <img id="searchAcsUserEndWorkDate" src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchTextAcsUserEndWorkDate_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTextAcsUserEndWorkDate');" src="img/closeRed.png"/>
                            
                                <div style="float:right" onclick="onSearchAcsBadge()" title="§§TBL/FIND_BADGE"><i class="fa fa-id-card">&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchTextBadge_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTextBadge');" src="img/closeRed.png"/>
                            </i></div>
                            </th>
                        </tr>
                    </thead>
                    <tbody data-bind="foreach: page">
                        <tr style="line-height: 2vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data  }">
                            <td style="width: 6vw" data-bind="text: AcsUserID"></td>
                            <td style="width: 8vw" data-bind="text: AcsUserLastName"></td>
                            <td data-bind="text: AcsUserName"></td>
                            <td data-bind="text: AcsUserFiscalCode"></td>
                            <td data-bind="text: AcsUserRoleName"></td>
                            <td data-bind="text: AcsUserCompanyName"></td>
                            <td data-bind="text: AcsUserStartWorkDate"></td>
                            <td data-bind="text: AcsUserEndWorkDate"></td>
                        </tr>
                    </tbody>
                </table>
                <table class="dataTable" style="width: 98%; min-width: 20vw; margin: 0 auto; vertical-align: top;">
                    <thead>
                        <tr>
                            <th>
                                <div id="divTotale" style="visibility: collapse;display:flex; flex-direction:column;">
                                    <div style="position:relative">
                                        <div style="position: absolute;margin: 0;top: 50%;transform: translateY(-50%);">
                                            §§MSG/TOTAL_GRID&nbsp;:&nbsp;
                                            <div id="numRecTotale" style="display:inline; margin-bottom: 5px; margin-right: 5px; "></div>
                                        </div>
                                         <div style="position: absolute;margin: 0 0 0 10vw; visibility:visible; top: 25%;">
                                        <input type="button" class="formButton" id="btnImport" value="§§BTN/CSV_IMPORT" onclick="btnImportClick();" />     
                                            </div>
                                        <div id="tdPaging" style="float:right">
                                             <img src="img/fileType/pdf.png" title="§§MSG/EXPORT_PDF" onclick="pdfExport();" style="width:2vw;vertical-align: unset;padding-bottom:5px"/>
                                            <img src="img/fileType/csv.png" title="§§MSG/EXPORT_CSV" onclick="csvExport();" style="width:2vw;vertical-align: unset;padding-bottom:5px"/>
                                            <img src="img/fileType/xls.png" title="§§MSG/EXPORT_XLS" onclick="xlsExport();" style="width:2vw;vertical-align: unset;padding-bottom:5px"/>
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

                <table style="width:100%; height:100%">
                    <tr>
                        <td>

                            <ul class="nav nav-tabs nav-justified" style="width: 98%; min-width: 24vw; margin: 0 auto; vertical-align: top;">
                                <li class="active"><a data-toggle="tab" href="#tabs_AcsUser-Registry" style="text-transform: uppercase;">§§TBL/REGISTRY</a></li>
                                <li><a data-toggle="tab" href="#tabs_AcsUser-Key" style="text-transform: uppercase;">§§TBL/KEY</a></li>
                                <li><a data-toggle="tab" href="#tabs_AcsUser-Access" style="text-transform: uppercase;">§§TBL/ACCESS</a></li>
                            </ul>

                            <div class="tab-content tab_acsPerson" style="width: 98%; min-width: 24vw; margin: 0 auto; vertical-align: top;">
                                <div id="tabs_AcsUser-Registry" class="tab-pane fade in active" style="height:22vh; max-width:100%">
                                    <table border="0" class="formTable tab_acsPerson" style="width:100%; height:100%; border-spacing:0px; border-collapse:collapse;">
                                        <tr>
                                            <td class="formLabel cell_label">§§TBL/TENANT</td>
                                            <td class="formLabel cell" >
                                                <div style="display: inline-flex; white-space:nowrap;" >
                                                    <div class="formLabel" style="float: left;font-weight: bold" id="lblTenantName" data-bind="text: selected() ? selected().TenantName : currentTenantName()"></div>
                                                    &nbsp;&nbsp;&nbsp;&nbsp;
                                                    <div style="float: left; display:none" id="imgTenantLock" title="§§TBL/TENANT_LOCK_PERSON"><i class="fa fa-lock" style="color:white; font-size:1vw"></i></div>
                                                </div>
                                            </td>

                                            <td class="formLabel form_acsPerson cell_label" >§§TBL/BIRTH_DATE</td>
                                            <td class="cell">
                                                <input id="txtAcsUserBirthDate" class="formInput form_acsPerson" type="text" data-bind="value: selected() ? selected().AcsUserBirthDate : ''" />
                                            </td>

                                            <td class="formLabel form_acsPerson cell_label">§§TBL/PHONE</td>
                                            <td class="cell">
                                                <input id="txtAcsUserPhone" class="formInput form_acsPerson" type="text" data-bind="value: selected() ? selected().AcsUserPhone : ''" />
                                            </td>

                                        </tr>

                                        <tr>
                                            <td class="formLabel form_acsPerson cell_label" >§§TBL/LASTNAME</td>
                                            <td class="cell">
                                                <input id="txtAcsUserLastName" class="formInput form_acsPerson" type="text" data-bind="value: selected() ? selected().AcsUserLastName : ''" />
                                            </td >

                                            <td class="formLabel form_acsPerson cell_label">§§TBL/BIRTH_PLACE</td>
                                            <td class="cell">
                                                <input id="txtAcsUserBirthPlace" class="formInput form_acsPerson" type="text" data-bind="value: selected() ? selected().AcsUserBirthPlace : ''" />
                                            </td>

                                            <td class="formLabel form_acsPerson cell_label">§§TBL/EMAIL</td>
                                            <td class="cell">
                                                <input id="txtAcsUserEmail" class="formInput form_acsPerson" type="text" data-bind="value: selected() ? selected().AcsUserEmail : ''" />
                                            </td >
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
                                                <textarea id="txtAcsUserNote" class="formInput form_acsPerson" rows="1" data-bind="value: selected() ? selected().AcsUserNote : ''"></textarea>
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
                                            <td class="formLabel form_acsPerson cell_label" >§§TBL/START_WORK_DATE</td>
                                            <td class="cell">
                                                <input id="txtAcsUserStartWorkDate" class="formInput form_acsPerson" type="text" data-bind="value: selected() ? selected().AcsUserStartWorkDate : ''" />
                                            </td>
                                            <td class="formLabel form_acsPerson cell_label" >§§TBL/END_WORK_DATE</td>
                                            <td class="cell">
                                                <input id="txtAcsUserEndWorkDate" class="formInput form_acsPerson" type="text" data-bind="value: selected() ? selected().AcsUserEndWorkDate : ''" />
                                            </td>
                                            <td class="formLabel form_acsPerson cell_label">§§TBL/ROLE</td>
                                            <td>
                                                <select id="ddlAcsRole" class="formInput form_acsPerson" data-bind="options: allAcsRole, optionsText: 'AcsRoleName', optionsValue: 'AcsRoleID',value: selectedAcsRoleID, optionsCaption: selCaption"></select>
                                            </td>
                                        </tr>
                                        
                                    </table>
                                </div>
                                <div id="tabs_AcsUser-Key" class="tab-pane fade" style="height:22vh">
                                    <table border="0" id="tblKey" class="formTable tab_acsPerson" style="width:100%; height:100%; border-spacing:0px; border-collapse:collapse">
                                        <tr>
                                            <td class="formLabel cell_label">§§TBL/BADGE_ASSIGNED</td>
                                            <td id="td_ddlAcsUserBadge" class="cell" colspan="7"></td>
                                        </tr>

                                        <tr>
                                            <td class="formLabel cell_label"><div id="divKeyOverlay"><br/>§§TBL/SELECT_BADGE</div>§§TBL/TENANT</td>
                                            <td class="formLabel cell">
                                                <div style="display: inline-flex; white-space:nowrap;" >
                                                    <div class="formLabel" style="float: left;font-weight: bold" id="lblBadgeTenantName"></div>
                                                    &nbsp;&nbsp;&nbsp;&nbsp;
                                                    <div style="float: left; display:none" id="imgBadgeTenantLock" title="§§TBL/TENANT_LOCK_BADGE"><i class="fa fa-lock" style="color:white; font-size:1vw"></i></div>
                                                </div>
                                            </td>
                                              
                                            <td class="formLabel cell_label">§§TBL/BADGE_CLASS </td>
                                               <td id:"tdAcsBadgeClassificationName" class="cell">
                                                <div style="display: inline-flex;" >
                                                    <div id="txtAcsBadgeClassificationName" class="formLabel" style="float: left;"></div>
                                                    &nbsp;&nbsp;&nbsp;&nbsp;
                                                    <div style="float: left;" id="imgBadgeClassLock" title="§§TBL/CLASS_LOCK_BADGE"><i class="fa fa-lock" style="color:white; font-size:1vw"></i></div>
                                                </div>
                                            </td>
                                         
                                            <td class="formLabel form_acsBadge cell_label">§§TBL/BADGE_DATE_START</td>
                                            <td  style="white-space: nowrap" class="cell">
                                                <input id="txtAcsUserBadgeDateStart" style="width: 5vw !important;" class="formInput form_acsBadge" type="text" />
                                                <span class="formLabel form_acsBadge" style="text-align:right">§§TBL/BADGE_DATE_TIME_START</span>
                                                 &nbsp;&nbsp;
                                                <input id="txtAcsUserBadgeDateStart_Time" style="width: 2.5vw !important;" class="formInput form_acsBadge" type="text" />
                                            </td>

                                            <td class="formLabel cell_label">§§TBL/BADGE_GROUP</td>
                                            <td class="cellLast" rowspan="2">
                                                <div id="td_ddlAcsBadgeGroup" class="fakeChosen"></div>
                                            </td>

                                        </tr>

                                         <tr>
                                            <td class="formLabel cell_label">§§TBL/BADGE_TYPE</td>
                                            <td class="cell">
                                                <div style="display: inline-flex;" >
                                                    <div id="txtAcsBadgeTypeName" class="formLabel" style="float: left;"></div>
                                                    &nbsp;&nbsp;&nbsp;&nbsp;
                                                    <div id="divPendingUpdates" class="markerBlink" title="§§TBL/PENDINGS_TITLE" style="display:none; float: left;"><i class="fa fa-cog" style="color:white; font-size:1vw"></i></div>
                                                </div>
                                            </td>
                                              <td class="formLabel cell_label">§§TBL/BADGE_SN</td>
                                            <td id="txtAcsBadgeSN" class="formLabel cell"></td>

                                            <td class="formLabel form_acsBadge cell_label">§§TBL/BADGE_DATE_END</td>
                                            <td class="cell" style="white-space: nowrap">
                                                <input id="txtAcsUserBadgeDateEnd" style="width: 5vw !important;" class="formInput form_acsBadge" type="text" />
                                                <span class="formLabel form_acsBadge" style="text-align:right">§§TBL/BADGE_DATE_TIME_END</span>
                                                &nbsp;&nbsp;
                                                <input id="txtAcsUserBadgeDateEnd_Time" style="width: 2.5vw !important;" class="formInput form_acsBadge" type="text" />
                                            </td>
                                            <td colspan="2">
                                                &nbsp;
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

                                            <td class="formLabel cell_label">§§TBL/BADGE_CATEGORY</td>
                                            <td rowspan="2" class="cellLast">
                                                <div id="td_ddlAcsBadgeCategory" class="fakeChosen">
                                                </div>
                                            </td>
                                        </tr>

                                        <tr>
                                            <td class="formLabel form_acsBadge cell_label">§§TBL/BADGE_ACTIVE</td>
                                            <td class="cell" style="text-align: left">
                                                <input id="chkAcsUserBadgeActive" class="formCheckbox form_acsBadge" type="checkbox" />
                                            </td>

                                            <td class="formLabel form_acsBadge cell_label">
                                                <span class="trAcsUserBadgeRevalHours" style="display:none">§§TBL/BADGE_REVAL</span>
                                                <span class="trAcsUserBadgeRevalHours" style="font-size:0.7vw !important" id="revalInfo"></span>
                                            </td>
                                            <td class="cell">
                                                <input id="txtAcsUserBadgeRevalDays" class="formInput form_acsBadge trAcsUserBadgeRevalHours" style="width: 1.7vw !important;display:none" type="text" />
                                                <input id="txtAcsUserBadgeRevalHours" class="formInput form_acsBadge trAcsUserBadgeRevalHours" style="width: 1.7vw !important;display:none" type="text" />
                                                <input id="txtAcsUserBadgeRevalMinutes" class="formInput form_acsBadge trAcsUserBadgeRevalHours" style="width: 1.7vw !important;display:none" type="text" />
                                            </td>
                                             <td>
                                             <input type="button" class="formButton" id="btnSendToken" style="display:none" value="§§BTN/TOKEN" onclick="BtnSendToken();"/>
                                            </td>
                                            <td colspan="2">
                                                &nbsp;
                                            </td>
                                        </tr>
                                    
                                    </table>
                                </div>
                               <div id="tabs_AcsUser-Access" class="tab-pane fade" style="height:22vh; overflow: auto;">
                                  <%--<div id="tblAcsAccess_Refresh" style="color: #f6f6f6"><i class="fa fa-refresh fa-2x" aria-hidden="true" onclick="refreshAcsAccess()"></i></div>--%>
                                  <div class="fixed-table-container zupa formTable" style="width:100%; height:100%; overflow:hidden">
                                    <div class="header-background"></div>
                                    <div class="fixed-table-container-inner" style="width:100%; height:18vh;">
                                        <table id="tblAcsAccess" class="dataTable tab_acsPerson fixedHeaderTable" style="width: 100%">
                                            <thead style="text-transform: uppercase">
                                                <tr>
                                                    <th style="height:auto !important; width:10%">
                                                        <div class="th-center"><div class="th-inner"><span><span id="tblAcsAccess_Refresh" style="color: #f6f6f6; position:absolute; left:33vw; z-index:10000"><i class="fa fa-refresh fa-2x" style="font-size:1.2em" aria-hidden="true" onclick="refreshAcsAccess()"></i></span>&nbsp;§§TBL/ACCESS_DATA</span></div></div>
                                                    </th>
                                                    <th style="height:auto !important">
                                                        <div class="th-center"><div class="th-inner"><span>§§TBL/ACCESS_TYPE</span></div></div>
                                                    </th>
                                                    <th style="height:auto !important">
                                                        <div class="th-center"><div class="th-inner"><span>§§TBL/ACCESS_CODE</span></div></div>
                                                    </th>
                                                    <th style="height:auto !important">
                                                        <div class="th-center"><div class="th-inner"><span>§§TBL/ACCESS_LOCATION</span></div></div>
                                                    </th>
                                                    <th style="height:auto !important">
                                                        <div class="th-center"><div class="th-inner"><span>§§TBL/ACCESS_GATE</span></div></div>
                                                    </th>
                                                </tr>
                                            </thead>
                                            <tbody id="tblAcsAccess_body">
                                            </tbody>
                                        </table>
                                    </div>
                                  </div>

                                </div>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <input type="button" class="formButtonDisabled" id="btnConfirm" value="§§BTN/CREATE" onclick="btnOnConfirm();" style="margin-right:25px; width: 150px"/>
                            <input type="button" class="formButtonDisabled" id="btnDelete" value="§§BTN/DEL" onclick="btnOnDelete();" style="margin-right:25px; width: 150px"/>
                            <input type="button" class="formButton" id="btnNew" value="§§BTN/NEW" style="width: 10vw; visibility: hidden; margin-right:25px; width: 150px" onclick="btnOnNew();"/>
                              <img src="img/fileType/pdf.png" title="§§MSG/EXPORT_PDF" onclick="pdfExportUser();" style="width:2vw;vertical-align: unset;padding-bottom:5px"/>
                              <img src="img/fileType/csv.png" title="§§MSG/EXPORT_CSV" onclick="csvExportUser();" style="width:2vw;vertical-align: unset;padding-bottom:5px"/>
                               <img src="img/fileType/xls.png" title="§§MSG/EXPORT_XLS" onclick="xlsExportUser();" style="width:2vw;vertical-align: unset;padding-bottom:5px"/>
                        </td>
                    </tr>

                </table>

            </td>

        </tr>
    </table>
       <div class="modal fade" id="modalCsv" role="dialog">
        <div class="modal-dialog">
        
          <!-- Modal content-->
          <div class="modal-content">
            <div class="modal-body" >
              <h3  style="color: white" >§§MSG/CSV</h3>
                 <input type="file" style="color: white;" id="dealCsv" accept=".csv"/>
            </div>
            <div class="modal-footer">
              <button type="button" id="btnSendCsv" class="btn btn-default">§§BTN/CSV_SEND</button>
            </div>
          </div>
      
        </div>
    </div>

    <script type="text/javascript"> var EnableTokenMobile ="<%=EnableTokenMobile%>"; </script>
    <script type="text/javascript"> var importEnable ="<%=ImportEnable%>"; </script>
    <script id="paging-control" type="text/html"></script>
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


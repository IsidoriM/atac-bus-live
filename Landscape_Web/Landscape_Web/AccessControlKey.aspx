<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="AccessControlKey.aspx.cs" Inherits="Landscape.Web.AccessControlKey" %>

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
        td.badge-revalHours {
            text-align: right !important;
            padding-right: 3.1vw !important;
            font-family: "Roboto Mono", "Courier New", monospace !important;
        }

        .tableForm-control-key {
            width: 98%;
            min-width: 98%;
            margin: 0px auto;
            visibility: visible;
            margin-top: 20px;
            border: 3px solid white;
            border-radius: 6px;
        }
    </style>
        <table id="tblPaging" border="0" class="tblPaging-table-test">

        <tr style="text-align: center">
            <td class="LabelBig" colspan="2" style="top: 0px; position: relative; width: 95%; height: 100px; max-height: 150px;">§§TBL/TITLE
                            <i class="fa fa-eye" aria-hidden="true" style="cursor: pointer;" onclick="openFilterTable()"></i>
                </td>
        </tr>
        
        <tr id="filterTable_badge" class="filterTableTrDiv">

            <td class="td-filter" style="height: 90px; min-height: 110px;">

                <div id="filterPanel" style="column-count: 5;">
                    SEZIONE FILTRI
                </div>

            </td>
        </tr>

        <tr style="text-align: center">
            <td class="tdParent-tblData-table-test">
                <div id="divEmpty" class="formLabel" style="visibility: collapse; position: absolute;">&nbsp;§§MSG/EMPTY</div>
                  
                         <!-- Tabella -->

                <table id="tblData" class="table-test table-tblData-table-test">
                    <thead class="tabel-test-thead">
                        <tr>
                            <th id="badge-id" onclick="onSearchAcsBadgeID(this,'§§TBL/ID')" class="fixed-col-left badge-id">
                                <span class="rounded"></span>
                                §§TBL/ID&ensp;
                             <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                 <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                 <img class="thead-arrow-asc" src="img/sortDesc.png" />
                             </div>
                            </th>
                            <th  id="badge-code" onclick="onSearchAcsBadgeCode(this,'§§TBL/CODE')" class="fixed-col-left fixed-col-left-2 badge-code">
                                <span class="rounded"></span>
                                §§TBL/CODE&ensp;
                             <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                 <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                 <img class="thead-arrow-asc" src="img/sortDesc.png" />
                             </div>
                            </th>

                            <th  id="badge-sn"  onclick="onSearchAcsBadgeSN(this,'§§TBL/SN')" class="fixed-col-left fixed-col-left-3 badge-sn">
                                <span class="rounded"></span>
                                §§TBL/SN&ensp;
                             <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                 <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                 <img class="thead-arrow-asc" src="img/sortDesc.png" />
                             </div>
                            </th>
                                 <th id="badge-tenant" onclick="onSearchAcsBadgeTenant(this,'§§TBL/TENANT')" class="scrollable-col badge-tenant">
                                 <span class="rounded"></span>
                                 §§TBL/TENANT&ensp;
                                  <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                      <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                      <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                  </div>
                             </th>
                             <th  id="badge-assigned" onclick="onSearchAcsBadgeAssigned(this,'§§TBL/ASSIGNED')" class="scrollable-col badge-assigned" style="text-align: center">
                                <span class="rounded"></span>
                                §§TBL/ASSIGNED&ensp;
                             <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                 <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                 <img class="thead-arrow-asc" src="img/sortDesc.png" />
                             </div>
                            </th>
                            <th  id="badge-active" onclick="onSearchAcsUserBadgeActive(this,'§§TBL/ACTIVE')" class="scrollable-col badge-active" style="text-align: center">
                                <span class="rounded"></span>
                                §§TBL/ACTIVE&ensp;
                             <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                 <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                 <img class="thead-arrow-asc" src="img/sortDesc.png" />
                             </div>
                            </th>
                            <th  id="badge-revalHours" onclick="onSearchTimeAdjustment(this,'§§TBL/REVAL_HOURS')" class="scrollable-col badge-revalHours">
                                <span class="rounded"></span>
                                §§TBL/REVAL_HOURS&ensp;
                             <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                 <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                 <img class="thead-arrow-asc" src="img/sortDesc.png" />
                             </div>
                            </th>
                             <th  id="badge-startDate" onclick="onSearchAcsBadgeStartDate(this,'§§TBL/START_DATE')" class="scrollable-col badge-startDate">
                                 <span class="rounded"></span>
                                 §§TBL/START_DATE&ensp;
                              <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                  <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                  <img class="thead-arrow-asc" src="img/sortDesc.png" />
                              </div>
                             </th>
                             <th  id="badge-endDate" onclick="onSearchAcsBadgeEndDate(this,'§§TBL/END_DATE')"  class="scrollable-col badge-endDate">
                                 <span class="rounded"></span>
                                 §§TBL/END_DATE&ensp;
                              <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                  <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                  <img class="thead-arrow-asc" src="img/sortDesc.png" />
                              </div>
                             </th>
                        </tr>
                    </thead>
                    <tbody data-bind="fastForEach: { data: page, afterRender: SetPresetViewTable }" style="top: 3px; position: relative;">
                        <tr style="line-height: 2vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">
                            <td style="width: 6vw" data-bind="text: AcsBadgeID"  class="fixed-col-left badge-id"></td>
                            <td style="width: 12vw" data-bind="text: AcsBadgeCode"  class="fixed-col-left fixed-col-left-2 badge-code"></td>
                            <td style="width: 6vw" data-bind="text: AcsBadgeSN"  class="fixed-col-left fixed-col-left-3 badge-sn"></td>
                            <td data-bind="text: TenantName" class="scrollable-col badge-tenant"></td>    

                            <td    style="width: 5vw; text-align: center;filter: none !important;"  class="scrollable-col  badge-assigned">
                                 <img data-bind="attr: { src: AcsBadgeAssignedImg }" style="width: 20px;"/>
                            </td>
                            <td   style="width: 5vw; text-align: center;filter: none !important;" class="scrollable-col  badge-active">
                                 <img data-bind="attr: { src: AcsUserBadgeActiveImg }" style="width: 20px;"/>
                            </td>
                            <td data-bind="html: HtmlAcsUserBadgeRevalHours"  style="width: 5vw; text-align: center;" class="scrollable-col  badge-revalHours"></td>
                            <td data-bind="text: AcsUserBadgeDateStart"  style="width: 5vw" class="scrollable-col badge-startDate"></td>
                            <td data-bind="text: AcsUserBadgeDateEnd"    style="width: 9vw" class="scrollable-col badge-endDate"></td>
                        </tr>
                    </tbody>
                </table>
           <!-- CONTATORE -->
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
                                               <!--  HIDDEN TMP    
                        <img src="img/fileType/pdf.png" title="§§MSG/EXPORT_PDF" onclick="pdfExport();" style="width: 2vw; vertical-align: unset; padding-bottom: 5px" />
                        <img src="img/fileType/csv.png" title="§§MSG/EXPORT_CSV" onclick="csvExport();" style="width: 2vw; vertical-align: unset; padding-bottom: 5px" />
                        <img src="img/fileType/xls.png" title="§§MSG/EXPORT_XLS" onclick="xlsExport();" style="width: 2vw; vertical-align: unset; padding-bottom: 5px" />
                                                   
                                                   -->
                                            
                                          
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
        <tr>
            <td style="height:30%;">
                <table border="0" class="formTable table_orizontal tableForm-control-key">

                    <tbody style="height:120px;">
                        <tr>
                            <td class="formLabel cell_label">§§TBL/TENANT</td>
                            <td class="formLabel">
                                <!-- <div class="cell" style="float: left; font-weight: bold" id="lblTenantName" data-bind="text: selected() ? selected().TenantName : currentTenantName()"></div> -->
                                <select id="lblTenantName" class="formInput form_acsPerson" 
                                    data-bind="options: tenants, optionsText: 'TenantName', optionsValue: 'TenantID',value: selectedAcsTenantID,optionsCaption: selCaption,
                                    disable: (_vars.RoleID != adminRoleID && _vars.RoleID != operatorRoleID)"></select>
                            </td>
 

                            <td class="formLabel cell_label" name="trAcsBadgeClassification">§§TBL/CLASS</td>
                            <td class="cell">
                                <select id="ddlAcsBadgeClassification" name="trAcsBadgeClassification" style="width: 100%" class="formInput form_acsPerson" disabled="disabled"
                                    data-bind="options: allAcsBadgeClassification, optionsText: 'AcsBadgeClassificationName', optionsValue: 'AcsBadgeClassificationID', value: selectedAcsBadgeClassificationID, optionsCaption: selCaption"></select>
                            </td>
                                  
                            <td id="labelCode" class="formLabel cell_label" data-bind="style: { visibility: selectedAcsBadgeTypeID() == plateBadgeTypeID ? 'hidden' : 'visible'}">§§TBL/CODE</td>
                            <td class="formLabel cell" style="white-space: nowrap">
                                <input id="txtAcsBadgeCode" class="formInput" style="width: 100%" type="text" 
                                    data-bind="value: selected() ? selected().AcsBadgeCode : '',
                                    css: { formInputDisabled: selected() && selectedAcsTenantID() != 35, formInput: !selected() || selectedAcsTenantID() == 35 },
                                    disable: selected() ? selectedAcsTenantID() != 35:false" />
                            </td>
 
                        </tr>

                        <tr>

                              <td class="formLabel cell_label" style="display:none;">§§TBL/TYPE</td>
                             <td class="cell"  style="display:none;">
                                 <select id="ddlAcsBadgeType" class="formInput form_acsPerson" 
                                     data-bind="options: AcsBadgeType, optionsText: 'AcsBadgeTypeName', optionsValue: 'AcsBadgeTypeID', value: selectedAcsBadgeTypeID, optionsCaption: selCaption" disabled="disabled"></select>
                             </td>
 
                            <td class="formLabel cell_label">§§TBL/SN</td>
                            <td class="cell">
                                <input id="txtAcsBadgeSN" class="formInput form_acsPerson"
                                    data-bind="value: selected() ? selected().AcsBadgeSN : '',
                                                    css: { formInputDisabled: selected() && selectedAcsTenantID() != 35, formInput: !selected() || selectedAcsTenantID() == 35 },
                                    disable: selected() ? selectedAcsTenantID() != 35:false" />
                            </td>


                                <%--<td  style="display:flex; padding-top: 14px; width: fit-content;">--%>
                                <td class="formLabel cell_label" name="trBadgeCode2">§§TBL/CODE_LF</td>
                                <td class="cell">
                                    <input id="txtAcsBadgeCode2" name="trBadgeCode2" class="formInput form_acsPerson" style="width: 100%;" type="text" data-bind="value: selected() ? selected().AcsBadgeCode2 : ''" />
                                </td>
                                <%--</td>--%>

                            <%--<td id="trAcsBadgeClassification" style="display:flex; padding-top: 14px; width: fit-content; " >--%>

                            <%--</td>--%>
                        </tr>

                        <tr></tr>
                    </tbody>
                  

            </table>
                <p style="margin: 0 15px 10px;color:white">§§TBL/OBLIG</p>
                    <%--<input type="button" class="formButton" id="btnNew" value="§§BTN/NEW" style="width: 10vw; visibility: hidden" onclick="btnOnNew();" />--%>
            </td>
        </tr>
         <tr>
                       <td class="orizontal_tdButton" style="margin:-30px;"  >
                            <input type="button" class="formButton orizontal_button" id="btnConfirm" value="§§BTN/CREATE" onclick="btnOnConfirm();" style="visibility: hidden"/>
                          
                           <!-- 
<input type="button" class="formButtonDisabled orizontal_button" id="btnDelete" value="§§BTN/DEL" onclick="btnOnDelete();" />
<input type="button" class="formButton orizontal_button orizontal_button" id="btnNew" value="§§BTN/NEW" style=" visibility: hidden; " onclick="btnOnNew();"/>
                     
                               -->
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

        <div class="modal fade" id="loading" role="dialog">
        <div class="modal-dialog">
        
          <!-- Modal content-->
          <div class="modal-content">
            <div class="modal-body" >
              <h3  style="color: white; text-align:center">CARICAMENTO IN CORSO</h3>
                <div id="circularG" style="margin: auto;">
                  <div id="circularG_1" class="circularG"></div>
                  <div id="circularG_2" class="circularG"></div>
                  <div id="circularG_3" class="circularG"></div>
                  <div id="circularG_4" class="circularG"></div>
                  <div id="circularG_5" class="circularG"></div>
                  <div id="circularG_6" class="circularG"></div>
                  <div id="circularG_7" class="circularG"></div>
                  <div id="circularG_8" class="circularG"></div>
                </div>
            </div>
            
          </div>
      
        </div>
    </div>
    <script type="text/javascript"> var importEnable ="<%=ImportEnable%>"; </script>
    <script id="paging-control" type="text/html"></script>

    <% #if DEBUG %>
    <script type="text/javascript" src="js/pages/accessControlKey.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
    <script type="text/javascript" src="dist/pages/accessControlKey.min.js?v=<%=Application["Version"].ToString()%>"></script>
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
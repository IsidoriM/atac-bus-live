<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true"  CodeBehind="AccessControlHistoryLog.aspx.cs" Inherits="Landscape.Web.AccessControlHistoryLog" %>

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
        .inline_row {
            overflow-wrap: break-word !important;
            white-space: nowrap;
        }
              .json-table-wrapper {
          max-width: 100%;
          overflow: hidden;
          height: 40px;
          transition: height 0.3s ease;
          border-radius: 6px;
          box-shadow: 0 2px 5px rgba(0,0,0,0.1);
          cursor: pointer;
          margin: 2px;
          max-height: 230px !important;
          overflow-y: scroll;
              border: 1px solid white;
      }

      .expanded  {
          height: auto;
          max-height: 230px;
          overflow: auto;
          z-index: 10;
      }

      .json-table {
          width: 100%;
          border-collapse: collapse;
          font-size: 13px;
      }

      .json-table td {
          padding: 6px 10px;
          border-bottom: 1px solid #ddd !important;
          vertical-align: top;
      }
      

            .json-row {
                display: flex;
                 
                border-radius: 4px;
                margin: 4px 0;
                padding: 6px;             
            }

      .json-key {
          font-weight: bold !important;
          width: 150px  !important;
          max-width:150px   !important;
          min-width:150px   !important;
          white-space: nowrap;
      }

      .json-value {
          word-break: break-word;
          text-wrap-mode: nowrap;
          padding-right: 10px !important;

      }
    </style>

    <div class="overlay" id="overlay" hidden="hidden"></div>


    <table id="tblPaging" border="0" class="tblPaging-table-test" style="height: auto;">


        <tr style="text-align: center;">
            <td class="LabelBig" colspan="2" style="top: 0px; position: relative; width: 95%; height: 100px; max-height: 150px;">§§TBL/TITLE
                <i class="fa fa-eye" aria-hidden="true" style="cursor: pointer;" onclick="openFilterTable()"></i>
            <i class="fa fa-cogs" aria-hidden="true"></i>
                <i class="fa fa-object-ungroup" aria-hidden="true"  style="color: blue;" ></i>

            </td>

        </tr>
        <tr id="filterTable_log" class="filterTableTrDiv">

            <td class="td-filter" style="height: 100px; min-height: 100px;">

                <div id="filterPanel" style="column-count: 7;">
                    SEZIONE FILTRI
                </div>

            </td>
        </tr>
      

        <tr style="text-align: center">

            <td class="tdParent-tblData-table-test">
                <div id="divEmpty" class="formLabel" style="visibility: collapse; position: absolute;">&nbsp;§§MSG/EMPTY</div>
 

             
                    <!-- Tabella -->
                <table id="tblData" class="table-test table-tblData-table-test" style="max-height: 750px;display:flow;">
                        <thead class="tabel-test-thead">
                            <tr>
                                <th id="log-id"  onclick="onSearchLogId(this,'§§TBL/ID')"  class="fixed-col-left log-id">
                                    <span class="rounded"></span>
                                    §§TBL/ID&nbsp;
                                        &nbsp;
                                        <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                             <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                             <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                         </div>
                                </th>
                                  <th id="log-type"  onclick="onSearchLogType(this,'§§TBL/TYPE')"  
                                      class="fixed-col-left fixed-col-left-2 log-type">
                                      <span class="rounded"></span>
                                      §§TBL/TYPE&nbsp;
                                          &nbsp;
                                  <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                      <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                      <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                  </div>
                                  </th>

                                <th id="log-action"  onclick="onSearchLogAction(this,'§§TBL/ACTION')" 
                                    class="fixed-col-left fixed-col-left-3 log-action">
                                    <span class="rounded"></span>
                                    §§TBL/ACTION&nbsp;
                                        &nbsp;
                                    <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                        <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                        <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                    </div>
                                </th>
                                 <th  id="log-date" onclick="onSearchLogDate(this,'§§TBL/DATE')" class="scrollable-col log-date">
                                      <span class="rounded"></span>
                                      §§TBL/DATE&ensp;
                                   <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                       <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                       <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                   </div>
                                  </th>
                                <th id="log-message" onclick="onSearchLogMessage(this,'§§TBL/MESSAGE')"  class="scrollable-col log-message">
                                    <span class="rounded"></span>
                                    §§TBL/MESSAGE&nbsp;
                                        &nbsp;
                                <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                    <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                    <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                </div>
                                </th>
                              
                                <th id="log-entity" onclick="onSearchLogMacro(this,'§§TBL/ENTITY')"  class="scrollable-col log-entity">
                                    <span class="rounded"></span>
                                    §§TBL/ENTITY&nbsp;
                                        &nbsp;
                                <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                    <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                    <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                </div>
                                   </th>
                                <th id="log-group"  onclick="onSearchLogGroup(this,'§§TBL/GROUP')"  class="scrollable-col log-group">
                                    <span class="rounded"></span>
                                    §§TBL/GROUP&nbsp;
                                       &nbsp;
                                <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                    <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                    <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                </div>
                               
                                </th>
                                 <th id="log-tenant"  onclick="onSearchLogTenant(this,'§§TBL/TENANT')"  class="scrollable-col log-tenant">
                                 <span class="rounded"></span>
                                 §§TBL/TENANT&nbsp;
                                    &nbsp;
                             <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                 <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                 <img class="thead-arrow-asc" src="img/sortDesc.png" />
                             </div>
                             </th>
                                  
                                    <th id="log-username"  onclick="onSearchLogUsername(this,'§§TBL/USERNAME')"  class="scrollable-col log-username">
                                    <span class="rounded"></span>
                                    §§TBL/USERNAME&nbsp;
                                       &nbsp;
                                <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                    <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                    <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                </div>
                                </th>

                                <th id="log-givenname" onclick="onSearchLogName(this,'§§TBL/NAME')"  class="scrollable-col log-givenname">
                                    <span class="rounded"></span>
                                    §§TBL/NAME&nbsp;
                                      &nbsp;
                                <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                    <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                    <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                </div>

                                </th>
                                <th  id="log-lastname" onclick="onSearchLogLastName(this,'§§TBL/LASTNAME')" class="scrollable-col log-lastname">
                                    <span class="rounded"></span>
                                    §§TBL/LASTNAME&ensp;
                                 <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                     <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                     <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                 </div>
                                </th>

                                  <th  id="log-ip" onclick="onSearchLogIp(this,'§§TBL/IP')"  class="scrollable-col log-ip">
                                      <span class="rounded"></span>
                                      §§TBL/IP&ensp;
                                   <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                       <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                       <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                   </div>
                                  </th>
                                 <th  id="log-section" onclick="onSearchLogController(this,'§§TBL/IP')"  class="scrollable-col log-section">
                                     <span class="rounded"></span>
                                     §§TBL/SECTION&ensp;
                                  <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                      <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                      <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                  </div>
                                 </th>
                                  <th  id="log-function" onclick="onSearchLogFunction(this,'§§TBL/FUNCTION')"  class="scrollable-col log-function">
                                      <span class="rounded"></span>
                                      §§TBL/FUNCTION&ensp;
                                   <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                       <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                       <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                   </div>
                                  </th>
                            </tr>
                        </thead>

                    <tbody data-bind="fastForEach: { data: page, afterRender: SetPresetViewTable }" style="top: 3px; position: relative;">
                        <tr style="line-height: 2vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">
                            <td class="fixed-col-left log-id" style="width: 9vw;" data-bind="text: AuditTrailID"></td>
                            <td class="fixed-col-left fixed-col-left-2 log-type" style="width: 10vw;" data-bind="text: AuditTrailTypeName"></td>
                            <td class="fixed-col-left fixed-col-left-3 log-action" style="width: 9vw;" data-bind="text: AuditTrailActionTypeName"></td>
                            <td class="scrollable-col inline_row log-date" style="width: 7vw" data-bind="text: AuditTrailDate"></td>
                            <td class="scrollable-col log-message" style="width: 5vw; text-align: center; display: contents;" data-bind="html: HtmlMessageLog"></td>

                            <td class="scrollable-col log-entity" style="width: 8vw;" data-bind="text: AuditTrailEntityName"></td>
                            <td class="scrollable-col log-group"  style="text-align: center; filter: none !important;" data-bind="html: AuditTrailGroup"></td>
                            <td class="scrollable-col log-tenant" style="width: 8vw;" data-bind="text: AuditTrailTenantName"></td>

                            <!--  <td class="scrollable-col inline_row log-group" style="width: 7vw" data-bind="text: AuditTrailGroupID"> </td>   <img data-bind="attr: { src: AuditTrailGroup }" style="width: 20px;"/>-->

                            <td class="scrollable-col inline_row log-username" style="overflow-wrap: break-word;" data-bind="text: AuditTrailUserName"></td>
                            <td class="scrollable-col inline_row log-givenname" style="overflow-wrap: break-word;" data-bind="text: AuditTrailUserGivenName"></td>

                            <td class="scrollable-col inline_row log-lastname" style="overflow-wrap: break-word;" data-bind="text: AuditTrailUserSurname"></td>
                            <td class="scrollable-col inline_row log-ip" style="width: 7vw" data-bind="text: AuditTrailIPAddress"></td>
                            <td class="scrollable-col inline_row log-section" style="width: 7vw" data-bind="text: AuditTrailController"></td>
                            <td class="scrollable-col inline_row log-function" style="width: 7vw" data-bind="text: AuditTrailFunction"></td>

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

        </tr>
    </table>
        <script>

            document.querySelectorAll('.json-table-wrapper').forEach(wrapper => {
                wrapper.addEventListener('click', function () {
                    this.classList.toggle('expanded');
                });
            });

        </script>
    <script id="paging-control" type="text/html"></script>

    <% #if DEBUG %>
    <script type="text/javascript" src="js/pages/accessControlHistoryLog.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
    <script type="text/javascript" src="dist/pages/accessControlHistoryLog.min.js?v=<%=Application["Version"].ToString()%>"></script>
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

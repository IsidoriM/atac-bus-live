<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="AccessControlAssignment.aspx.cs" Inherits="Landscape.Web.AccessControlAssignment" %>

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
        .aAcsImp {
            color: lightgray;
            cursor: pointer;
            text-decoration: underline;
        }

        .aAcsImp:visited {
            color: lightgray !important;
            text-decoration: underline;
        }

        .aAcsImp:hover {
            color: white;
            text-decoration: underline;
        }

        .aAcsImp:active {
            color: lightgray !important;
            text-decoration: underline;
        }

        .aAcsImp:focus {
            color: lightgray !important;
            text-decoration: underline;
        }
    </style>

    <div class="overlay" id="overlay" hidden="hidden"></div>


    <table id="tblPaging" border="0" class="tblPaging-table-test" style="height: auto;">


        <tr style="text-align: center;">
            <td class="LabelBig" colspan="2" style="top: 0px; position: relative; width: 95%; height: 100px; max-height: 150px;">§§TBL/TITLE
                <i class="fa fa-eye" aria-hidden="true" style="cursor: pointer;" onclick="openFilterTable()"></i>
            </td>

        </tr>
        <tr id="filterTable_assigment" class="filterTableTrDiv">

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
                <table id="tblData" class="table-test table-tblData-table-test" style="max-height: 750px;">
                        <thead class="tabel-test-thead">
                            <tr>
                                <th id="ass-lastname"  onclick="onSearchAssignmentLastName(this,'§§TBL/LASTNAME')"  class="fixed-col-left ass-lastname">
                                    <span class="rounded"></span>
                                    §§TBL/LASTNAME&nbsp;
                                        &nbsp;
                                        <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                             <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                             <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                         </div>
                                </th>

                                <th id="ass-name"  onclick="onSearchAssignmentName(this,'§§TBL/NAME')"  class="fixed-col-left fixed-col-left-2 ass-name">
                                    <span class="rounded"></span>
                                    §§TBL/NAME&nbsp;
                                        &nbsp;
                                    <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                        <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                        <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                    </div>
                                </th>

                                <th id="ass-codFIsc"  onclick="onSearchAssignmentFiscalCode(this,'§§TBL/FISCAL_CODE')"  class="fixed-col-left fixed-col-left-3 ass-codFIsc">
                                    <span class="rounded"></span>
                                    §§TBL/FISCAL_CODE&nbsp;
                                        &nbsp;
                                <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                    <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                    <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                </div>
                                </th>

                                <th id="ass-tenant" onclick="onSearchAssignmentTenant(this,'§§TBL/TENANT')"  class="scrollable-col ass-tenant">
                                    <span class="rounded"></span>
                                    §§TBL/TENANT&nbsp;
                                        &nbsp;
                                <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                    <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                    <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                </div>

                                </th>

                                <th id="ass-badge"  onclick="onSearchAssignmentSN(this,'§§TBL/BADGE_SN')"  class="scrollable-col ass-badge">
                                    <span class="rounded"></span>
                                    §§TBL/BADGE_SN&nbsp;
                                       &nbsp;
                                <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                    <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                    <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                </div>
                                </th>

                                <th id="ass-badgeCode" onclick="onSearchAssignmentBadgeCode(this,'§§TBL/BADGE_CODE')"  class="scrollable-col ass-badgeCode">
                                    <span class="rounded"></span>
                                    §§TBL/BADGE_CODE&nbsp;
                                      &nbsp;
                                <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                    <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                    <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                </div>

                                </th>
                                <th  id="ass-active" onclick="onSearchAssignmentActive(this,'§§TBL/ACTIVE')" class="scrollable-col ass-active">
                                    <span class="rounded"></span>
                                    §§TBL/ACTIVE&ensp;
                                 <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                     <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                     <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                 </div>
                                </th>
                                  <th  id="ass-startDate" onclick="onSearchAssignmentStartDate(this,'§§TBL/START_DATE')" class="scrollable-col ass-startDate">
                                      <span class="rounded"></span>
                                      §§TBL/START_DATE&ensp;
                                   <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                       <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                       <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                   </div>
                                  </th>
                                  <th  id="ass-endDate" onclick="onSearchAssignmentEndDate(this,'§§TBL/END_DATE')"  class="scrollable-col ass-endDate">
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
                                <td ondblclick="ondblclickUser()" class="fixed-col-left ass-lastname" style="width: 9vw;" data-bind="text: AcsUserLastName"></td>
                                <td ondblclick="ondblclickUser()" class="fixed-col-left fixed-col-left-2 ass-name" style="width: 9vw;" data-bind="text: AcsUserName"></td>
                                <td ondblclick="ondblclickUser()" class="fixed-col-left fixed-col-left-3 ass-codFIsc" style="width: 10vw;" data-bind="text: AcsUserFiscalCode"></td>
                                <td ondblclick="ondblclickUser()" class="scrollable-col ass-tenant" style="width: 8vw;" data-bind="text: TenantName"></td>
                                <td ondblclick="ondblclickKey()" class="scrollable-col ass-badge" style="width: 8vw;" data-bind="text: AcsBadgeSN"></td>
                                <td ondblclick="ondblclickKey()" class="scrollable-col ass-badgeCode" style="width: 9vw;" data-bind="text: AcsBadgeCode"></td>
                                <td ondblclick="ondblclickKey()" class="scrollable-col  ass-active" style="width: 5vw; text-align: center; filter: none !important;">
                                    <img data-bind="attr: { src: AcsUserBadgeActiveImg }" style="width: 20px;" />
                                </td>
                                <td ondblclick="ondblclickKey()" class="scrollable-col ass-startDate" style="width: 7vw" data-bind="text: AcsUserBadgeDateStart"></td>
                                <td ondblclick="ondblclickKey()" class="scrollable-col ass-endDate" style="width: 7vw" data-bind="text: AcsUserBadgeDateEnd"></td>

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
 
    <script id="paging-control" type="text/html"></script>

    <% #if DEBUG %>
    <script type="text/javascript" src="js/pages/accessControlAssignment.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
    <script type="text/javascript" src="dist/pages/accessControlAssignment.min.js?v=<%=Application["Version"].ToString()%>"></script>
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


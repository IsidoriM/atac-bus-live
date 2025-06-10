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


    <table id="tblPaging" border="0" style="top: 0; position: relative; width: 95%; display: none; overflow-x: auto; box-sizing: border-box;"
        data-bind="visible: true">

        <tr style="text-align: center; height: 10%;">
            <td class="LabelBig" colspan="2" style="top: 0px;position: relative;width: 95%;height: 100px;max-height: 150px;">§§TBL/TITLE   
                <i class="fa fa-eye" aria-hidden="true" style="cursor: pointer;" onclick="openFilterTable()"></i>
            </td>

        </tr>

        <tr id="filterTable_assigment" class="filterTableTrDiv">

            <td class="td-filter" style="height: 55px; min-height: 70px;">
                <div id="filterPanel" style="display: flex; justify-content: space-between;">
                    SEZIONE FILTRI
 
                </div>

                <!-- 
            <div class="button-container" style="top: 0%; right: 3%; bottom: unset; border-radius: 20px; cursor: pointer; z-index: 2;">
                <span class="formButton icon table-test-filter-button">
                <i class="fa fa-floppy-o"></i>
                </span>
            </div>

             <div class="button-container" style="top: 4%; right: 3%; bottom: unset;">
                <span class="formButton icon table-test-filter-button">Filtra
                <i class="fa fa-search"></i>
                </span>
            </div>
-->

            </td>

        </tr>

        <tr style="text-align: center">
            <td style="vertical-align: top;">
                <div id="divEmpty" class="formLabel" style="visibility: collapse; position: absolute;">&nbsp;§§MSG/EMPTY</div>


                <div class="assignment-page" hidden="hidden">
<!--  
    <table id="tblData" class="dataTable table-container-res" style="width: 98%; min-width: 20vw; margin: 0 auto; vertical-align: top;">
         <thead>
             <tr>
                 <th onclick="onSearchAcsUserLastName()" class="fixed-col-left">§§TBL/LASTNAME&nbsp;
         <img src="img/search.png" style="height: 13px" />&nbsp;
         <img id="searchTextAcsUserLastName_Reset" style="display: none; height: 13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTextAcsUserLastName');" src="img/closeRed.png" />
                 </th>
                 <th onclick="onSearchAcsUserName()" class="scrollable-col">§§TBL/NAME&nbsp;
         <img src="img/search.png" style="height: 13px" />&nbsp;
         <img id="searchTextAcsUserName_Reset" style="display: none; height: 13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTextAcsUserName');" src="img/closeRed.png" />
                 </th>

                 <th onclick="onSearchUserFiscalCode()" class="scrollable-col">§§TBL/FISCAL_CODE&nbsp;
         <img src="img/search.png" style="height: 13px" />&nbsp;
         <img id="searchTextAcsUserFiscalCode_Reset" style="display: none; height: 13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTextAcsUserFiscalCode');" src="img/closeRed.png" />
                 </th>
                 <th onclick="onSearchAcsUserTenantID()" class="scrollable-col">§§TBL/TENANT_USER&nbsp;
         <img src="img/search.png" style="height: 13px" />&nbsp;
         <img id="searchAcsUserTenant_Reset" style="display: none; height: 13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchAcsUserTenantID');" src="img/closeRed.png" />

                 </th>
                 <th onclick="onSearchAcsBadgeSN()" class="scrollable-col">§§TBL/BADGE_SN&nbsp;
         <img src="img/search.png" style="height: 13px" />&nbsp;
         <img id="searchTextAcsBadgeSN_Reset" style="display: none; height: 13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTextAcsBadgeSN');" src="img/closeRed.png" />
                 </th>
                 <th onclick="onSearchAcsBadgeCode()" class="scrollable-col">§§TBL/BADGE_CODE&nbsp;
         <img src="img/search.png" style="height: 13px" />&nbsp;
         <img id="searchTextAcsBadgeCode_Reset" style="display: none; height: 13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTextAcsBadgeCode');" src="img/closeRed.png" />

                 </th>
                 <th onclick="onSearchAcsBadgeTenantID()" class="fixed-col-right">§§TBL/TENANT_BADGE&nbsp;
         <img src="img/search.png" style="height: 13px" />&nbsp;
         <img id="searchAcsBadgeTenant_Reset" style="display: none; height: 13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchAcsBadgeTenantID');" src="img/closeRed.png" />

                 </th>
             </tr>
         </thead>
         <tbody data-bind="foreach: page">
             <tr style="line-height: 2vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">
                 <td class="fixed-col-left" ondblclick="ondblclickUser()" style="width: 9vw;" data-bind="text: AcsUserLastName"></td>
                 <td ondblclick="ondblclickUser()" class="scrollable-col" style="width: 9vw;" data-bind="text: AcsUserName"></td>
                 <td ondblclick="ondblclickUser()" class="scrollable-col" style="width: 10vw;" data-bind="text: AcsUserFiscalCode"></td>
                 <td ondblclick="ondblclickUser()" class="scrollable-col" style="width: 8vw;" data-bind="text: AcsUserTenantName"></td>
                 <td ondblclick="ondblclickKey()" class="scrollable-col" style="width: 8vw;" data-bind="text: AcsBadgeSN"></td>
                 <td ondblclick="ondblclickKey()" class="scrollable-col" style="width: 9vw;" data-bind="text: AcsBadgeCode"></td>
                 <td class="fixed-col-right" ondblclick="ondblclickKey()" style="width: 7vw" data-bind="text: AcsBadgeTenantName"></td>
             </tr>
         </tbody>

     </table>
                       

-->

                </div>

                <div class="assignment-page">
                    <!-- Tabella -->
                    <table id="tblData" class="table-test">
                        <thead class="tabel-test-thead">
                            <tr>
                                <th id="ass-lastname" onclick="toggleDescAsc(this)" class="fixed-col-left ass-lastname">§§TBL/LASTNAME&nbsp;
                                        &nbsp;
                                        <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                             <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                             <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                         </div>

                                    <img id="searchTextAcsUserLastName_Reset" style="display: none; height: 13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTextAcsUserLastName');" src="img/closeRed.png" />
                                </th>

                                <th id="ass-name" onclick="toggleDescAsc(this)" class="fixed-col-left fixed-col-left-2 ass-name">§§TBL/NAME&nbsp;
                                        &nbsp;
                                    <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                        <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                        <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                    </div>
                                    <img id="searchTextAcsUserName_Reset" style="display: none; height: 13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTextAcsUserName');" src="img/closeRed.png" />
                                </th>

                                <th id="ass-codFIsc" onclick="toggleDescAsc(this)" class="fixed-col-left fixed-col-left-3 ass-codFIsc">§§TBL/FISCAL_CODE&nbsp;
                                        &nbsp;
                                <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                    <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                    <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                </div>
                                    <img id="searchTextAcsUserFiscalCode_Reset" style="display: none; height: 13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTextAcsUserFiscalCode');" src="img/closeRed.png" />
                                </th>

                                <th id="ass-ut" onclick="toggleDescAsc(this)" class="scrollable-col ass-ut">§§TBL/TENANT_USER&nbsp;
                                        &nbsp;
                                <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                    <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                    <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                </div>
                                    <img id="searchAcsUserTenant_Reset" style="display: none; height: 13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchAcsUserTenantID');" src="img/closeRed.png" />

                                </th>

                                <th id="ass-badge" onclick="toggleDescAsc(this)" class="scrollable-col ass-badge">§§TBL/BADGE_SN&nbsp;
                                       &nbsp;
                                <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                    <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                    <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                </div>
                                    <img id="searchTextAcsBadgeSN_Reset" style="display: none; height: 13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTextAcsBadgeSN');" src="img/closeRed.png" />
                                </th>

                                <th id="ass-badge-code" onclick="toggleDescAsc(this)" class="scrollable-col ass-badge-code">§§TBL/BADGE_CODE&nbsp;
                                      &nbsp;
                                <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                    <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                    <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                </div>
                                    <img id="searchTextAcsBadgeCode_Reset" style="display: none; height: 13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTextAcsBadgeCode');" src="img/closeRed.png" />

                                </th>

                                <th id="ass-ut-keys" onclick="toggleDescAsc(this)" class="scrollable-col ass-ut-keys">§§TBL/TENANT_BADGE&nbsp;
                                      &nbsp;
                                <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                    <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                    <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                </div>
                                    <img id="searchAcsBadgeTenant_Reset" style="display: none; height: 13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchAcsBadgeTenantID');" src="img/closeRed.png" />

                                </th>
                            </tr>
                        </thead>

                        <tbody data-bind="fastForEach: { data: page, afterRender: SetPresetViewTable }">
                            <tr style="line-height: 2vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">
                                <td class="fixed-col-left ass-lastname" ondblclick="ondblclickUser()" style="width: 9vw;" data-bind="text: AcsUserLastName"></td>
                                <td ondblclick="ondblclickUser()" class="fixed-col-left fixed-col-left-2 ass-name" style="width: 9vw;" data-bind="text: AcsUserName"></td>
                                <td ondblclick="ondblclickUser()" class="fixed-col-left fixed-col-left-3 ass-codFIsc" style="width: 10vw;" data-bind="text: AcsUserFiscalCode"></td>
                                <td ondblclick="ondblclickUser()" class="scrollable-col ass-ut" style="width: 8vw;" data-bind="text: AcsUserTenantName"></td>
                                <td ondblclick="ondblclickKey()" class="scrollable-col ass-badge" style="width: 8vw;" data-bind="text: AcsBadgeSN"></td>
                                <td ondblclick="ondblclickKey()" class="scrollable-col  ass-badge-code" style="width: 9vw;" data-bind="text: AcsBadgeCode"></td>
                                <td class="scrollable-col ass-ut-keys" ondblclick="ondblclickKey()" style="width: 7vw" data-bind="text: AcsBadgeTenantName"></td>
                            </tr>
                        </tbody>

                    </table>
                    <!-- CONATORE -->
                    <table class="dataTable" style="width: 100%; min-width: 20vw; vertical-align: top;">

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

                </div>

            </td>
        </tr>

    </table>
    <br />
    <br />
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


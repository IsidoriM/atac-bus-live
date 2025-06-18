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


    <table id="tblPaging" border="0" class="tblPaging-table-test">


        <tr style="text-align: center;">
            <td class="LabelBig" colspan="2" style="top: 0px; position: relative; width: 95%; height: 100px; max-height: 150px;">§§TBL/TITLE
               
            </td>

        </tr>

      

        <tr style="text-align: center">

            <td class="tdParent-tblData-table-test">
                <div id="divEmpty" class="formLabel" style="visibility: collapse; position: absolute;">&nbsp;§§MSG/EMPTY</div>
 

             
                    <!-- Tabella -->
                <table id="tblData" class="table-test table-tblData-table-test" style="display:flow;">
                        <thead class="tabel-test-thead">
                            <tr>
                                <th id="ass-lastname" onclick="toggleDescAsc(this)" class="scrollable-col ass-lastname" style="width:15%;">§§TBL/LASTNAME&nbsp;
                                        &nbsp;
                                        <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                             <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                             <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                         </div>
                                </th>

                                <th id="ass-name" onclick="toggleDescAsc(this)" class="scrollable-col ass-name" style="width:15%;">§§TBL/NAME&nbsp;
                                        &nbsp;
                                    <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                        <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                        <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                    </div>
                                </th>

                                <th id="ass-codFIsc" onclick="toggleDescAsc(this)" class="scrollable-col ass-codFIsc" style="width:15%;">§§TBL/FISCAL_CODE&nbsp;
                                        &nbsp;
                                <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                    <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                    <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                </div>
                                </th>

                                <th id="ass-ut" onclick="toggleDescAsc(this)" class="scrollable-col ass-ut" style="width:15%;">§§TBL/TENANT_USER&nbsp;
                                        &nbsp;
                                <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                    <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                    <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                </div>

                                </th>

                                <th id="ass-badge" onclick="toggleDescAsc(this)" class="scrollable-col ass-badge" style="width:15%;">§§TBL/BADGE_SN&nbsp;
                                       &nbsp;
                                <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                    <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                    <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                </div>
                                </th>

                                <th id="ass-badgeCode" onclick="toggleDescAsc(this)" class="scrollable-col ass-badgeCode" style="width:15%;">§§TBL/BADGE_CODE&nbsp;
                                      &nbsp;
                                <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                    <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                    <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                </div>

                                </th>

                                <th id="ass-utKeys" onclick="toggleDescAsc(this)" class="scrollable-col ass-utKeys" style="width:15%;">§§TBL/TENANT_BADGE&nbsp;
                                      &nbsp;
                                <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                    <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                    <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                </div>

                                </th>
                            </tr>
                        </thead>

                        <tbody data-bind="foreach: page" style="top: 3px; position: relative;">
                            <tr style="line-height: 2vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">
                                <td class="scrollable-col ass-lastname" ondblclick="ondblclickUser()" style="width: 9vw;" data-bind="text: AcsUserLastName"></td>
                                <td ondblclick="ondblclickUser()" class="scrollable-col ass-name" style="width: 9vw;" data-bind="text: AcsUserName"></td>
                                <td ondblclick="ondblclickUser()" class="scrollable-col ass-codFIsc" style="width: 10vw;" data-bind="text: AcsUserFiscalCode"></td>
                                <td ondblclick="ondblclickUser()" class="scrollable-col ass-ut" style="width: 8vw;" data-bind="text: AcsUserTenantName"></td>
                                <td ondblclick="ondblclickKey()" class="scrollable-col ass-badge" style="width: 8vw;" data-bind="text: AcsBadgeSN"></td>
                                <td ondblclick="ondblclickKey()" class="scrollable-col  ass-badgeCode" style="width: 9vw;" data-bind="text: AcsBadgeCode"></td>
                                <td class="scrollable-col ass-utKeys" ondblclick="ondblclickKey()" style="width: 7vw" data-bind="text: AcsBadgeTenantName"></td>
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
        <tr>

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


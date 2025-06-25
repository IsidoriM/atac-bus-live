<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="ConfigRolePermission.aspx.cs" Inherits="Landscape.Web.ConfigRolePermission" %>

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
        
    </style>

        <table id="tblPaging" border="0" class="tblPaging-table-test">

        <tr style="text-align: center">
            <td class="LabelBig" colspan="2" style="top: 0px; position: relative; width: 95%; height: 100px; max-height: 150px;">§§TBL/TITLE
     <i class="fa fa-eye" aria-hidden="true" style="cursor: pointer;" onclick="openFilterTable()"></i>
            </td>

        </tr>

        <tr id="filterTable_rolepermission" class="filterTableTrDiv">

            <td class="td-filter" style="height: 90px;min-height: 100px;">

                <div id="filterPanel" style="column-count: 5;">
                    SEZIONE FILTRI
                </div>

            </td>
        </tr>
        <tr style="text-align: center">

            <td class="tdParent-tblData-table-test">
                <div id="divEmpty" class="formLabel" style="visibility: collapse; position: absolute;">&nbsp;§§MSG/EMPTY</div>

                <!-- TABELLA -->

                <table id="tblData" class="table-test table-tblData-table-test">
                    <thead class="tabel-test-thead">
                        <tr>
                            <th id="rolepermission-id" onclick="onSearchSiteID(this,'§§TBL/ID')" class="fixed-col-left rolepermission-id">
                                <span class="rounded"></span>
                                §§TBL/ID&ensp;
                             <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                 <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                 <img class="thead-arrow-asc" src="img/sortDesc.png" />
                             </div>
                            </th>

                         <th id="rolepermission-siteName" onclick="onSearchSiteName(this,'§§TBL/NAME')" class="fixed-col-left fixed-col-left-2 rolepermission-siteName">
                                <span class="rounded"></span>
                                §§TBL/NAME&ensp;
                                <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                    <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                    <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                </div>
                            </th>

                         <th id="rolepermission-siteType" onclick="onSearchSiteType(this,'§§TBL/SITE_TYPE')" class="fixed-col-left fixed-col-left-3 rolepermission-siteType">
                                <span class="rounded"></span>
                                §§TBL/SITE_TYPE&ensp;
                            </th>

                            <th id="rolepermission-siteSubType" onclick="onSearchSiteSubType(this,'§§TBL/SITE_SUBTYPE')" class="scrollable-col rolepermission-siteSubType">
                                <span class="rounded"></span>
                             §§TBL/SITE_SUBTYPE&ensp;
                            <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                <img class="thead-arrow-asc" src="img/sortDesc.png" />
                            </div>
                            </th>
        
                            
                        <th id="rolepermission-tenant" onclick="onSearchSiteTenant(this,'§§TBL/TENANT')" class="scrollable-col rolepermission-tenant">
                             <span class="rounded"></span>
                             §§TBL/TENANT&ensp;
                              <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                  <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                  <img class="thead-arrow-asc" src="img/sortDesc.png" />
                              </div>

                         </th>
                  
               
                        </tr>
                    </thead>
                    <tbody data-bind="fastForEach: { data: page, afterRender: SetPresetViewTable }"  style="top: 3px; position: relative;">  
                        <tr style="line-height: 2vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">
                            <td data-bind="text: SiteID" class="fixed-col-left rolepermission-id" style="width: 4vw" ></td>
                            <td data-bind="text: SiteName" class="fixed-col-left fixed-col-left-2 rolepermission-siteName"  style="width: 13vw" ></td>
                            <td data-bind="text: SiteTypeName" class="fixed-col-left fixed-col-left-3 rolepermission-siteType"  style="width: 13vw" ></td>
                            <td data-bind="text: SiteSubtypeName" class="scrollable-col rolepermission-siteSubType"></td>
                           
                            <td data-bind="text: TenantName" class="scrollable-col  rolepermission-tenant"></td>
                        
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
             <td style="vertical-align: top; display: inline-block; padding-top: 25px; margin: 10px;">
                
                 <p style="color: white">§§TBL/OBLIG</p>

                 <br />
                 <br />
             </td>
        </tr>
        <tr style="vertical-align: bottom; text-align: center">
 
        </tr>
    </table>

    <script id="paging-control" type="text/html"></script>

    <% #if DEBUG %>
    <script type="text/javascript" src="js/pages/configRolePermission.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
    <script type="text/javascript" src="dist/pages/configRolePermission.min.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #endif %>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentInfo" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="ContentAlarms" runat="server">
    <uc1:NavMenu runat="server" ID="NavMenu1" />

    <script type="text/javascript">
        $(document).ready(function () {
            initAnagConfigMenu();
        });
    </script>
</asp:Content>

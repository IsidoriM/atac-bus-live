<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="ConfigSite.aspx.cs" Inherits="Landscape.Web.ConfigSite" %>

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
        .ui-autocomplete {
            max-height: 50vh;
            overflow-y: auto;
            overflow-x: hidden;
        }

        .siteFormTD {
            vertical-align: top;
            display: inline-block;
            padding-top: 25px;
            margin: 10px;
            overflow-wrap: anywhere;
        }

        .textFormSite {
            white-space: nowrap;
            overflow: hidden;
            text-overflow: ellipsis;
        }
    </style>

    <table id="tblPaging" border="0" class="tblPaging-table-test">

        <tr style="text-align: center">
            <td class="LabelBig" colspan="2" style="top: 0px; position: relative; width: 95%; height: 100px; max-height: 150px;">§§TBL/TITLE
     <i class="fa fa-eye" aria-hidden="true" style="cursor: pointer;" onclick="openFilterTable()"></i>
            </td>

        </tr>

        <tr id="filterTable_site" class="filterTableTrDiv">

            <td class="td-filter" style="height: 90px; min-height: 100px;">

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
                            <th id="site-id" onclick="onSearchSiteID(this,'§§TBL/ID')" class="fixed-col-left site-id">
                                <span class="rounded"></span>
                                §§TBL/ID&ensp;
                             <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                 <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                 <img class="thead-arrow-asc" src="img/sortDesc.png" />
                             </div>
                            </th>

                            <th id="site-siteName" onclick="onSearchSiteName(this,'§§TBL/NAME')" class="fixed-col-left fixed-col-left-2 site-siteName">
                                <span class="rounded"></span>
                                §§TBL/NAME&ensp;
                                <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                    <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                    <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                </div>
                            </th>

                            <th id="site-siteType" onclick="onSearchSiteType(this,'§§TBL/SITE_TYPE')" class="fixed-col-left fixed-col-left-3 site-siteType">
                                <span class="rounded"></span>
                                §§TBL/SITE_TYPE&ensp;
                                 <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                 <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                 <img class="thead-arrow-asc" src="img/sortDesc.png" />
                             </div>
                            </th>

                            <th id="site-siteSubType" onclick="onSearchSiteSubType(this,'§§TBL/SITE_SUBTYPE')" class="scrollable-col site-siteSubType">
                                <span class="rounded"></span>
                                §§TBL/SITE_SUBTYPE&ensp;
                            <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                <img class="thead-arrow-asc" src="img/sortDesc.png" />
                            </div>
                            </th>

                            <th id="site-enelSiteID" onclick="onSearchSiteEnelSAIT(this,'§§TBL/ENELSAIT')" class="scrollable-col site-enelSiteID">
                                <span class="rounded"></span>
                                §§TBL/ENELSAIT&ensp;
                            <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                <img class="thead-arrow-asc" src="img/sortDesc.png" />
                            </div>
                            </th>
                            <th id="site-enelSourceID" onclick="onSearchSiteEnelSOURCE(this,'§§TBL/ENELSOURCE')" class="scrollable-col site-enelSourceID">

                                <span class="rounded"></span>
                                §§TBL/ENELSOURCE&ensp;
                                 <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                     <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                     <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                 </div>

                            </th>
                            <th id="site-tenant" onclick="onSearchSiteTenant(this,'§§TBL/TENANT')" class="scrollable-col site-tenant">
                                <span class="rounded"></span>
                                §§TBL/TENANT&ensp;
                              <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                  <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                  <img class="thead-arrow-asc" src="img/sortDesc.png" />
                              </div>

                            </th>
                            <th id="site-region" onclick="onSearchSiteRegion(this,'§§TBL/REGION')" class="scrollable-col site-region">

                                <span class="rounded"></span>
                                §§TBL/REGION&ensp;
                                 <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                     <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                     <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                 </div>

                            </th>

                            <th id="site-province" onclick="onSearchSiteProvince(this,'§§TBL/PROVINCE')" class="scrollable-col site-province">
                                <span class="rounded"></span>
                                §§TBL/PROVINCE&ensp;
                                 <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                     <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                     <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                 </div>

                            </th>

                            <th id="site-city" onclick="onSearchSiteCity(this,'§§TBL/CITY')" class="scrollable-col site-city">
                                <span class="rounded"></span>
                                §§TBL/CITY&ensp;
                                 <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                     <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                     <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                 </div>
                            </th>

                        </tr>
                    </thead>
                    <tbody data-bind="fastForEach: { data: page, afterRender: SetPresetViewTable }" style="top: 3px; position: relative;">
                        <tr style="line-height: 2vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">
                            <td data-bind="text: SiteID" class="fixed-col-left site-id" style="width: 4vw"></td>
                            <td data-bind="text: SiteName" class="fixed-col-left fixed-col-left-2 site-siteName" style="width: 13vw"></td>
                            <td data-bind="text: SiteTypeName" class="fixed-col-left fixed-col-left-3 site-siteType" style="width: 13vw"></td>
                            <td data-bind="text: SiteSubtypeName" class="scrollable-col site-siteSubType"></td>
                            <td data-bind="text: EnelSaitID" class="scrollable-col site-enelSiteID"></td>
                            <td data-bind="text: EnelSourceID" class="scrollable-col site-enelSourceID"></td>
                            <td data-bind="text: TenantName" class="scrollable-col  site-tenant"></td>
                            <td data-bind="text: RegionName" class="scrollable-col site-region"></td>
                            <td data-bind="text: ProvinceName" class="scrollable-col  site-province"></td>
                            <td data-bind="text: CityName" class="scrollable-col  site-city"></td>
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
                <!-- CONTATORE -->
                <!-- 
                    <table class="dataTable" style="width: 98%; min-width: 20vw; margin: 0 auto; vertical-align: top;">
       <thead>
           <tr>
               <th>
                   <div id="divTotale" style="visibility: collapse">
                       &nbsp;§§MSG/TOTAL_GRID&nbsp;:&nbsp;
                       <div id="numRecTotale" style="display: inline; margin-bottom: 5px"></div>
                   </div>
               </th>
           </tr>
       </thead>
   </table>
                 -->

            </td>


        </tr>

        <tr>
            <td class="siteFormTD">
                <table id="siteFormTable" border="0" class="formTable" style="border: 3px solid white; border-radius: 6px;">
                    <tbody style="column-count: 3; display: table-cell; height: 210px;">
                        <tr>
                            <td class="formLabel textFormSite">§§TBL/NAME *</td>
                            <td>
                                <input id="txtSiteName" class="formInput" style="width: 100%" type="text" data-bind="value: selected() ? selected().SiteName : '', css: { formInputDisabled: !checkPermitted_page('btnConfirm') }" />
                            </td>
                        </tr>
                        <tr>
                            <td class="formLabel textFormSite">§§TBL/DESCR</td>
                            <td>
                                <input id="txtSiteDescr" class="formInput" style="width: 100%" type="text" data-bind="value: selected() ? selected().SiteDescr : '', css: { formInputDisabled: !checkPermitted_page('btnConfirm') }" />
                            </td>
                        </tr>


                        <tr>
                            <td class="formLabel textFormSite">§§TBL/SITE_TYPE *</td>
                            <td>
                                <select id="ddlSiteTypeID" class="formInput"
                                    data-bind="options: Type, optionsText: 'SiteTypeName', optionsValue: 'SiteTypeID', value: selectedTypeID, optionsCaption: selCaption"
                                    style="width: 100%;">
                                </select>


                            </td>
                        </tr>
                        <tr>
                            <td class="formLabel textFormSite">§§TBL/SITE_SUBTYPE *</td>
                            <td>
                                <select id="ddlSiteSubtypeID" class="formInput" data-bind="options: filteredSubType, optionsText: 'SiteSubtypeName', optionsValue: 'SiteSubtypeID', value: selectedSubtypeID, optionsCaption: selCaption" style="width: 100%;"></select>
                            </td>
                        </tr>

                        <tr>
                            <td class="formLabel textFormSite">§§TBL/ENELSAIT *</td>
                            <td>
                                <input id="txtSiteEnelSaitID" class="formInput" style="width: 100%" type="text" data-bind="value: selected() ? selected().EnelSaitID : '', css: { formInputDisabled: !checkPermitted_page('btnConfirm') }" />
                            </td>
                        </tr>


                        <tr>
                            <td class="formLabel textFormSite">§§TBL/ENELSOURCE *</td>
                            <td>
                                <input id="txtSiteEnelSourceID" class="formInput" style="width: 100%" type="text" data-bind="value: selected() ? selected().EnelSourceID : '', css: { formInputDisabled: !checkPermitted_page('btnConfirm') }" />
                            </td>
                        </tr>
                        <tr>
                            <td class="formLabel textFormSite">§§TBL/SITE_ADDRESS </td>
                            <td>
                                  <div style="width: 300px; display: inline-flex; white-space: nowrap;">
                                  <div class="formLabel" style="float: left;" id="txtSiteAddress" data-bind="text: selected() ? selected().SiteAddress : ''"></div>
                              </div>
                         <!--
     <input id="txtSiteAddress" class="formInput" style="width: 100%" type="text" data-bind="value: selected() ? selected().SiteAddress : '', css: { formInputDisabled: _vars.RoleID != adminRoleID }" />
                         -->
                            </td>
                        </tr>
                        <tr>
                            <td class="formLabel textFormSite">§§TBL/CITY *</td>
                            <td>
                                <input type="text" id="ddlSiteCity" style="width: 100%" class="formInput" disabled="disabled"
                                    data-bind="jqAuto: { autoFocus: false }, jqAutoSource: City, jqAutoValue: selectedSiteCityID, jqAutoSourceLabel: 'displayName', jqAutoSourceInputValue: 'CityName', jqAutoSourceValue: 'CityID',
                                     css: { formInputDisabled: selected() }, disable: selected() ? true:false" />
                            </td>
                        </tr>
                        <tr>
                            <td class="formLabel textFormSite">§§TBL/REGION</td>
                            <td>
                                <div style="width: 300px; display: inline-flex; white-space: nowrap;">
                                    <div class="formLabel" style="float: left;" id="lblRegionName" data-bind="text: City().find(city => city.CityID === selectedSiteCityID()) ? City().find(city => city.CityID === selectedSiteCityID()).RegionName : ''"></div>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td class="formLabel textFormSite">§§TBL/TENANT</td>
                            <td>
                                <div style="width: 300px; display: inline-flex; white-space: nowrap;">
                                    <div class="formLabel" style="float: left; font-weight: bold" id="lblTenantName"
                                        data-bind="text: City().find(city => city.CityID === selectedSiteCityID()) ? City().find(city => city.CityID === selectedSiteCityID()).TenantName : ''">
                                    </div>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td class="formLabel textFormSite"></td>
                            <td></td>
                        </tr>
                        <tr style="display: table-row;">
                            <td class="formLabel textFormSite">§§TBL/LATI</td>
                            <td>
                                <input id="txtSiteLatitude" class="formInput" style="width: 100%" type="text" data-bind="value: selected() ? selected().SiteLatitude : '', css: { formInputDisabled: !checkPermitted_page('btnConfirm') }" />
                            </td>
                        </tr>
                        <tr>
                            <td class="formLabel textFormSite">§§TBL/LONGI</td>
                            <td>
                                <input id="txtSiteLongitude" class="formInput" style="width: 100%" type="text" data-bind="value: selected() ? selected().SiteLongitude : '', css: { formInputDisabled:!checkPermitted_page('btnConfirm')}" />
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" style="text-align: center; padding-top: 15px; padding-bottom: 5px;">
                                <input type="button" class="formButton" id="btnConfirm" value="§§BTN/CREATE" onclick="btnOnConfirm();" />
                                &nbsp;
                      <input type="button" class="formButtonDisabled" id="btnDelete" value="§§BTN/DEL" onclick="btnOnDelete();" />
                                &nbsp;
                       <input type="button" class="formButtonDisabled" id="btnSetPosition" value="§§BTN/POS" onclick="openMapSelectLatLong();" />
                                &nbsp;
                        <input type="button"   class="formButton" id="btnNew" value="§§BTN/NEW" style="margin: 10px; width: 10vw; visibility: hidden" onclick="btnOnNew();" />

                            </td>

                        </tr>

                    </tbody>

                </table>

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
    <script type="text/javascript" src="js/pages/configSite.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
    <script type="text/javascript" src="dist/pages/configSite.min.js?v=<%=Application["Version"].ToString()%>"></script>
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

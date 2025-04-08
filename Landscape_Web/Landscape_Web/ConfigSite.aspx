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
    </style>
    
    <table id="tblPaging" border="0" style="top: 0; position: relative; width: 100%; height: 100%; display: none;" data-bind="visible: true">

        <tr style="text-align: center">
            <td class="LabelBig" colspan="2" style="text-align: center;">§§TBL/TITLE</td>
        </tr>

        <tr style="text-align: center">
            <td style="vertical-align: top; height: 32vw;">
                <div id="divEmpty" class="formLabel" style="visibility: collapse; position: absolute;">&nbsp;§§MSG/EMPTY</div>
                <table id="tblData" class="dataTable" style="width: 98%; min-width: 20vw; margin: 0 auto; vertical-align: top;">
                    <thead>
                        <tr>
                            <th>§§TBL/ID</th>

                            <th>
                                <span data-bind="click: function() { ChangeOrder('SiteName') }, event: { mouseover: thLine, mouseout: thLine }">§§TBL/NAME&nbsp;</span>
                                <img src="img/search.png" onclick="onSearch()" style="height: 13px" />&nbsp;
                                <img id="searchText_Reset" style="display: none; height: 13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchText');" src="img/closeRed.png" />
                                <img style="height: 8px;" data-bind="attr: { src: $root.paging.OrderBySrc('SiteName') }" />
                            </th>

                            <th>
                                <span data-bind="click: function() { ChangeOrder('RegionName') }, event: { mouseover: thLine, mouseout: thLine }">§§TBL/REGION&nbsp;</span>
                                <img src="img/search.png" onclick="onRegionSearch()" style="height: 13px" />&nbsp;
                                <img id="searchRegionText_Reset" style="display: none; height: 13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchRegionText');" src="img/closeRed.png" />
                                <img style="height: 8px;" data-bind="attr: { src: $root.paging.OrderBySrc('RegionName') }" />
                            </th>

                             <th>
                                 <span data-bind="click: function() { ChangeOrder('ProvinceName') }, event: { mouseover: thLine, mouseout: thLine }">§§TBL/PROVINCE&nbsp;</span>
                                 <img src="img/search.png" onclick="onProvinceSearch()" style="height: 13px" />&nbsp;
                                 <img id="searchProvinceText_Reset" style="display: none; height: 13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchProvinceText');" src="img/closeRed.png" />
                                 <img style="height: 8px;" data-bind="attr: { src: $root.paging.OrderBySrc('ProvinceName') }" />
                             </th>

                            <th>§§TBL/CITY</th>
                            <th>§§TBL/TENANT</th>
                        </tr>
                    </thead>
                    <tbody data-bind="foreach: page">
                        <tr style="line-height: 2vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">
                            <td style="width: 4vw" data-bind="text: SiteID"></td>
                            <td style="width: 13vw" data-bind="text: SiteName"></td>
                            <td data-bind="text: RegionName"></td>
                            <td data-bind="text: ProvinceName"></td>
                            <td data-bind="text: CityName"></td>
                            <td data-bind="text: SiteTenantName"></td>
                        </tr>
                    </tbody>
                </table>
                <table class="dataTable" style="width: 98%; min-width: 20vw; margin: 0 auto; vertical-align: top;">
                    <thead>
                        <tr>
                            <th>
                                <div id="divTotale" style="visibility: collapse">&nbsp;§§MSG/TOTAL_GRID&nbsp;:&nbsp; <div id="numRecTotale" style="display:inline; margin-bottom: 5px"></div> </div>
                            </th>
                        </tr>
                    </thead>
                </table>

            </td>
            <td style="vertical-align: top; display: inline-block;">
                <table border="0" class="formTable">
                    <tr>
                        <td class="formLabel">§§TBL/NAME</td>
                        <td>
                            <input id="txtSiteName" class="formInput" style="width: 100%" type="text" data-bind="value: selected() ? selected().SiteName : '', css: { formInputDisabled: _vars.RoleID != adminRoleID }" />
                        </td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/DESCR</td>
                        <td>
                            <input id="txtSiteDescr" class="formInput" style="width: 100%" type="text" data-bind="value: selected() ? selected().SiteDescr : '', css: { formInputDisabled: _vars.RoleID != adminRoleID }" />
                        </td>
                    </tr>

                     <tr>
                         <td class="formLabel">§§TBL/SITE_SUBTYPE</td>
                          <td>
                              <select id="ddlSiteSubtypeID" class="formInput" data-bind="options: Subtype, optionsText: 'SiteSubtypeName', optionsValue: 'SiteSubtypeID', value: selectedSubtypeID, optionsCaption: selCaption"></select>
                          </td>
                     </tr>

                    <tr>
                        <td class="formLabel">§§TBL/SITE_TYPE</td>
                        <td>
                            <div style="width:300px; display: inline-flex; white-space:nowrap;" >
                                <div class="formLabel" style="float: left" id="lblSiteType" data-bind="text: Subtype().find(s => s.SiteSubtypeID === selectedSubtypeID()) ? Subtype().find(s => s.SiteSubtypeID === selectedSubtypeID()).SiteTypeName : ''"></div>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/CITY</td>
                        <td>
                             <input type="text" id="ddlSiteCity" style="width:100%" class="formInput" data-bind="jqAuto: { autoFocus: false }, jqAutoSource: City, jqAutoValue: selectedSiteCityID, jqAutoSourceLabel: 'displayName', jqAutoSourceInputValue: 'CityName', jqAutoSourceValue: 'CityID', css: { formInputDisabled: selected() }" />
                        </td>
                    </tr>
                    <tr>
                    <td class="formLabel">§§TBL/REGION</td>
                        <td>
                            <div style="width:300px; display: inline-flex; white-space:nowrap;" >
                                <div class="formLabel" style="float: left;" id="lblRegionName" data-bind="text: City().find(city => city.CityID === selectedSiteCityID()) ? City().find(city => city.CityID === selectedSiteCityID()).RegionName : ''"></div>
                            </div>
                        </td>
                    </tr>
                     <tr>
                         <td class="formLabel">§§TBL/TENANT</td>
                         <td>
                             <div style="width:300px; display: inline-flex; white-space:nowrap;" >
                                 <div class="formLabel" style="float: left;font-weight: bold" id="lblTenantName" data-bind="text: City().find(city => city.CityID === selectedSiteCityID()) ? City().find(city => city.CityID === selectedSiteCityID()).TenantName : ''"></div>
                             </div>
                         </td>
                     </tr>
                    <tr>
                        <td class="formLabel">§§TBL/LATI</td>
                        <td>
                            <input id="txtSiteLatitude" class="formInput" style="width: 100%" type="text" data-bind="value: selected() ? selected().SiteLatitude : '', css: { formInputDisabled: _vars.RoleID != adminRoleID }" />
                        </td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/LONGI</td>
                        <td>
                            <input id="txtSiteLongitude" class="formInput" style="width: 100%" type="text" data-bind="value: selected() ? selected().SiteLongitude : '', css: { formInputDisabled: _vars.RoleID != adminRoleID }" />
                        </td>
                    </tr>
                    <tr data-bind="visible: _vars.RoleID == adminRoleID">
                        <td colspan="2" style="text-align: center;">
                            <input type="button" class="formButton" id="btnConfirm" value="§§BTN/CREATE" onclick="btnOnConfirm();" />
                            &nbsp;
                            <input type="button" class="formButtonDisabled" id="btnDelete" value="§§BTN/DEL" onclick="btnOnDelete();" />
                            &nbsp;
                            <input type="button" class="formButtonDisabled" id="btnSetPosition" value="§§BTN/POS" onclick="openMapSelectLatLong();" />
                        </td>
                    </tr>
                </table>
                <br />
                <br />
                <input type="button" data-bind="visible: _vars.RoleID == adminRoleID" class="formButton" id="btnNew" value="§§BTN/NEW" style="width: 10vw; visibility: hidden" onclick="btnOnNew();" />
            </td>
        </tr>
        <tr style="vertical-align: bottom; text-align: center">
            <td id="tdPaging">
                <!--ko paging-control: { pageIndex: pageIndex, itemCount: itemCount, perPage: perPage }-->
                <!--/ko-->
            </td>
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

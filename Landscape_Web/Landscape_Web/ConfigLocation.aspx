<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="ConfigLocation.aspx.cs" Inherits="Landscape.Web.ConfigLocation" %>

<%@ Register Src="~/controls/NavMenu.ascx" TagPrefix="uc1" TagName="NavMenu" %>

<asp:Content ID="Content1" ContentPlaceHolderID="LeftPanel" runat="server">

    <% #if DEBUG %>
    <script type="text/javascript" src="js/pages/configLocation.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
    <script type="text/javascript" src="dist/pages/configLocation.min.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #endif %>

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
        .formTableLocation {
            border-radius: 6px;
            column-count: 2;
            display: block;
            padding: 20px;
            border: 3px solid white;
        }

        .inputFileLocation {
            margin: 10px 10px 20px 5px;
        }

        .imgPlanLocation {
            height: 10vw;
            position: relative;
            display: flex;
            place-self: center;
        }
    </style>

    <table id="tblPaging" border="0" class="tblPaging-table-test">

        <tr style="text-align: center">
             <td class="LabelBig" colspan="2" style="top: 0px; position: relative; width: 95%; height: 100px; max-height: 150px;">§§TBL/TITLE  </td>
        </tr>

        <tr style="text-align: center;">
            <td class="tdParent-tblData-table-test">
                <div id="divEmpty" class="formLabel" style="visibility: collapse; position: absolute;">&nbsp;§§MSG/EMPTY</div>



                <table id="tblData" class="table-test table-tblData-table-test">
                    <thead class="tabel-test-thead">
                        <tr>
                            <th id="location-id" onclick="onSearchLocationID(this,'§§TBL/ID')" class="scrollable-col  location-id" style="width: 150px !important;">
                                <span class="rounded"></span>
                                §§TBL/ID&ensp;
                        <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                            <img class="thead-arrow-desc" src="img/sortDesc.png" />
                            <img class="thead-arrow-asc" src="img/sortDesc.png" />
                        </div>
                            </th>
                            <th id="location-name" onclick="onSearchLocationName(this,'§§TBL/NAME')" class="scrollable-col  location-name" style="width: 400px !important;">
                                <span class="rounded"></span>
                                §§TBL/NAME&ensp;
                            <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                <img class="thead-arrow-asc" src="img/sortDesc.png" />
                            </div>
                            </th>
                            <th id="location-site" onclick="onSearchLocationSite(this,'§§TBL/SITE')" class="scrollable-col  location-site" style="width: 400px !important;">
                                <span class="rounded"></span>
                                §§TBL/SITE&ensp;
                            <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                <img class="thead-arrow-asc" src="img/sortDesc.png" />
                            </div>
                            </th>
                            <th id="location-tenant" onclick="onSearchLocationTenant(this,'§§TBL/TENANT')" class="scrollable-col location-tenant" style="width: 400px !important;">
                                <span class="rounded"></span>

                                §§TBL/TENANT&ensp;
                    <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                        <img class="thead-arrow-desc" src="img/sortDesc.png" />
                        <img class="thead-arrow-asc" src="img/sortDesc.png" />
                    </div>
                            </th>
                            <th id="location-region" onclick="onSearchLocationRegion(this,'§§TBL/REGION')" class="scrollable-col location-region">

                                <span class="rounded"></span>
                                §§TBL/REGION&ensp;
                    <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                        <img class="thead-arrow-desc" src="img/sortDesc.png" />
                        <img class="thead-arrow-asc" src="img/sortDesc.png" />
                    </div>

                            </th>
                            <th id="location-province" onclick="onSearchLocationProvince(this,'§§TBL/PROVINCE')" class="scrollable-col location-province">
                                <span class="rounded"></span>
                                §§TBL/PROVINCE&ensp;
                        <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                            <img class="thead-arrow-desc" src="img/sortDesc.png" />
                            <img class="thead-arrow-asc" src="img/sortDesc.png" />
                        </div>

                            </th>
                            <th id="location-city" onclick="onSearchLocationCity(this,'§§TBL/CITY')" class="scrollable-col location-city">
                                <span class="rounded"></span>
                                §§TBL/CITY&ensp;
                        <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                            <img class="thead-arrow-desc" src="img/sortDesc.png" />
                            <img class="thead-arrow-asc" src="img/sortDesc.png" />
                        </div>

                            </th>
                        </tr>
                    </thead>
                    <tbody data-bind="foreach: page" style="top: 3px; position: relative;">
                        <tr style="line-height: 2vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">
                            <td style="width: 4vw" class="scrollable-col location-name" data-bind="text: LocationID"></td>
                            <td style="width: 8vw" class="scrollable-col location-name" data-bind="text: LocationName"></td>
                            <td style="width: 8vw" class="scrollable-col location-site" data-bind="text: SiteName"></td>
                            <td style="width: 6vw" class="scrollable-col  location-tenant" data-bind="text: TenantName"></td>
                            <td style="width: 8vw" class="scrollable-col  location-region" data-bind="text: RegionName"></td>
                            <td style="width: 8vw" class="scrollable-col  location-province" data-bind="text: ProvinceName"></td>
                            <td style="width: 8vw" class="scrollable-col  location-city" data-bind="text: CityName"></td>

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
        <tr style="vertical-align: bottom; text-align: center">
            <td style="vertical-align: top; display: inline-block;">
                <table border="0" class="formTable formTableLocation">
                    <tr>
                        <td class="formLabel">§§TBL/NAME</td>
                        <td>
                            <input id="txtLocationName" class="formInput" style="width: 100%" type="text" data-bind="value: selected() ? selected().LocationName : '', css: { formInputDisabled: _vars.RoleID != adminRoleID }" /></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/DESCR</td>
                        <td>
                            <input id="txtLocationDescr" class="formInput" style="width: 100%" type="text" data-bind="value: selected() ? selected().LocationDescr : '', css: { formInputDisabled: _vars.RoleID != adminRoleID }" /></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/TENANT_ID</td>
                        <td>
                            <select id="ddlLocationTenantID" class="formInput" data-bind="options: Tenants, optionsText: 'TenantName', optionsValue: 'TenantID', value: selectedTenantID, optionsCaption: selCaption, css: { formInputDisabled: _vars.RoleID != adminRoleID }"></select>
                        </td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/SITE</td>
                        <td>
                            <select id="ddlLocationSiteID" class="formInput" data-bind="options: filteredSites, optionsText: 'SiteName', optionsValue: 'SiteID', value: selectedSiteID, optionsCaption: selCaption, css: { formInputDisabled: _vars.RoleID != adminRoleID }"></select></td>
                    </tr>
                    <tr data-bind="visible: filteredLocations().length>0">
                        <td class="formLabel">§§TBL/PARENT</td>
                        <td>
                            <select id="ddlParentLocationID" class="formInput" data-bind="options: filteredLocations, optionsText: 'LocationName', optionsValue: 'LocationID', value: selectedParentLocationID, optionsCaption: selCaptionOptional, css: { formInputDisabled: _vars.RoleID != adminRoleID }"></select>
                        </td>
                    </tr>


                    <tr>
                        <td class="formLabel">§§TBL/REGION</td>
                        <td>
                            <input id="txtLocationRegion" class="formInput formInputDisabled" style="width: 100%" type="text" data-bind="value: selected() ? selected().RegionName : setRegionForm()" disabled="disabled" /></td>
                    </tr>

                    <tr>
                        <td class="formLabel">§§TBL/PROVINCE</td>
                        <td>
                            <input id="txtLocationProvince" class="formInput formInputDisabled" style="width: 100%" type="text" data-bind="value: selected() ? selected().ProvinceName : setProvinceForm()" disabled="disabled" /></td>
                    </tr>

                    <tr>
                        <td class="formLabel">§§TBL/CITY</td>
                        <td>
                            <input id="txtLocationCity" class="formInput formInputDisabled" style="width: 100%" type="text" data-bind="value: selected() ? selected().CityName : setCityForm()" disabled="disabled" /></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/PLAN</td>
                        <%--                         <td><select id="ddlLocationPlanID" class="formInput" data-bind="options: filteredPlans, optionsText: 'PlanName', optionsValue: 'PlanID', value: selected() ? selected().LocationPlanID : 0, optionsCaption: selCaptionOptional, css: { formInputDisabled: _vars.RoleID != adminRoleID }"></select></td>--%>
                        <td>
                            <input class="formInput inputFileLocation" type="file" id="files" name="files[]" />
                            <img id="imgPlanImage" class="imgPlanLocation" />
                        </td>
                    </tr>


                    <tr style="visibility: collapse">
                        <%--<td class="formLabel">§§TBL/VIEW</td>
                        <td>
                            <select id="ddlLocationViewID" class="formInput" data-bind="options: View, optionsText: 'ViewName', optionsValue: 'ViewID', value: selectedViewID, optionsCaption: selCaptionOptional, css: { formInputDisabled: _vars.RoleID != adminRoleID }"></select>
                        </td>--%>
                    </tr>
                    <tr data-bind="visible: _vars.RoleID == adminRoleID">
                        <td colspan="2" style="text-align: center;"></td>
                    </tr>
                </table>
                <br />

                <input type="button" class="formButton" id="btnConfirm" value="§§BTN/CREATE" onclick="btnOnConfirm();" />
                &nbsp;
                <input type="button" class="formButtonDisabled" id="btnDelete" value="§§BTN/DEL" onclick="btnOnDelete();" />
                <br />
                <br />
                <input type="button" data-bind="visible: _vars.RoleID == adminRoleID" class="formButton" id="btnNew" value="§§BTN/NEW" style="width: 10vw; visibility: hidden" onclick="btnOnNew();" />
            </td>
        </tr>
    </table>

    <script id="paging-control" type="text/html"></script>


</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentInfo" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="ContentAlarms" runat="server">
    <uc1:NavMenu runat="server" ID="NavMenu" />

    <script type="text/javascript">
        $(document).ready(function () {
            initAnagConfigMenu();
        });
    </script>
</asp:Content>

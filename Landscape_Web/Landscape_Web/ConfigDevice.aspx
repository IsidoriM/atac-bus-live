<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="ConfigDevice.aspx.cs" Inherits="Landscape.Web.ConfigDevice" %>

<%@ Register Src="~/controls/NavMenu.ascx" TagPrefix="uc1" TagName="NavMenu" %>

<asp:Content ID="Content1" ContentPlaceHolderID="LeftPanel" runat="server">

    <% #if DEBUG %>
    <script type="text/javascript" src="js/pages/configDevice.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
    <script type="text/javascript" src="dist/pages/configDevice.min.js?v=<%=Application["Version"].ToString()%>"></script>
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
        #tabConfig_form_table .formInput {
            width: 100%;
        }

        #tabConfig_form_table .img_form_td {
            min-width: 8vw !important;
            max-width: 8vw !important;
            padding: 10px;
            text-align: center;
        }

        #tblAttrib .formInput {
            width: 100%;
        }

        #tblAttrib tbody tr td div {
            display: flex;
        }

        #tblAttrib .formButtonDate {
            height: 1.3vw;
        }
    </style>
    <!-- 
            <table id="tblPaging" border="0" style="top:0; position:relative; width:95%; height:100%; display:none;" data-bind="visible: true">

        -->
    <table id="tblPaging" border="0" class="tblPaging-table-test">

        <tr style="text-align: center">
            <td class="LabelBig" colspan="2" style="top: 0px; position: relative; width: 95%; height: 100px; max-height: 150px;">§§TBL/TITLE
                    <i class="fa fa-eye" aria-hidden="true" style="cursor: pointer;" onclick="openFilterTable()"></i>
            </td>
        </tr>
        <tr id="filterTable_device" class="filterTableTrDiv">

            <td class="td-filter" style="height: 90px; min-height: 100px;">

                <div id="filterPanel" style="column-count: 5;">
                    SEZIONE FILTRI
                </div>

            </td>
        </tr>

        <tr style="text-align: center;">
            <td class="tdParent-tblData-table-test">
                <div id="divEmpty" class="formLabel" style="visibility: collapse; position: absolute;">&nbsp;§§MSG/EMPTY</div>


                <!-- TABELLA 
                                    <table id="tblData" class="table-test" style="margin: 0px auto; vertical-align: top; visibility: visible;">

                    -->
                <table id="tblData" class="table-test table-tblData-table-test">
                    <thead class="tabel-test-thead">
                        <tr>
                            <th id="device-id" onclick="onSearchBadgeID(this,'§§TBL/ID')" class="fixed-col-left device-id" style="width: 150px !important;">
                                <span class="rounded"></span>
                                §§TBL/ID &ensp;
                                     <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                         <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                         <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                     </div>
                            </th>
                            <th id="device-name" onclick="onSearchBadgeName(this,'§§TBL/NAME')" class="fixed-col-left fixed-col-left-2 device-name" style="width: 400px !important;">
                                <span class="rounded"></span>
                                §§TBL/NAME&ensp;
                                       <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                           <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                           <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                       </div>
                            </th>
                            <th id="device-sn" onclick="onSearchBadgeSN(this,'§§TBL/SN')" class="fixed-col-left fixed-col-left-3 device-sn" style="width: 500px !important;">
                                <span class="rounded"></span>
                                §§TBL/SN&ensp;
                                        <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                            <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                            <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                        </div>
                            </th>
                            <th id="device-model" onclick="onSearchBadgeModel(this,'§§TBL/MODEL')" class="scrollable-col  device-model" style="width: 400px !important;">
                                <span class="rounded"></span>
                                §§TBL/MODEL&ensp;
                                        <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                            <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                            <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                        </div>
                            </th>
                            <th id="device-type" onclick="onSearchBadgeType(this,'§§TBL/TYPE')" class="scrollable-col  device-type" style="width: 400px !important;">
                                <span class="rounded"></span>
                                §§TBL/TYPE&ensp;
                                        <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                            <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                            <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                        </div>
                            </th>
                            <th id="device-tenant" onclick="onSearchBadgeTenant(this,'§§TBL/TENANT')" class="scrollable-col device-tenant" style="width: 400px !important;">
                                <span class="rounded"></span>

                                §§TBL/TENANT&ensp;
                                       <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                           <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                           <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                       </div>
                            </th>
                            <th id="device-region" onclick="onSearchBadgeRegion(this,'§§TBL/REGION')" class="scrollable-col device-region">

                                <span class="rounded"></span>
                                §§TBL/REGION&ensp;
                                       <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                           <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                           <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                       </div>

                            </th>
                            <th id="device-province" onclick="onSearchBadgeProvince(this,'§§TBL/PROVINCE')" class="scrollable-col device-province">
                                <span class="rounded"></span>
                                §§TBL/PROVINCE&ensp;
                                           <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                               <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                               <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                           </div>

                            </th>
                            <th id="device-site" onclick="onSearchBadgeSite(this,'§§TBL/SITE')" class="scrollable-col device-site" style="width: 400px !important;">
                                <span class="rounded"></span>
                                §§TBL/SITE&ensp;
                                             <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                                 <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                                 <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                             </div>
                            </th>
                            <th id="device-location" onclick="onSearchBadgeLocation(this,'§§TBL/LOCATION')" class="scrollable-col device-location" style="width: 400px !important;">
                                <span class="rounded"></span>
                                §§TBL/LOCATION&ensp;
                                  <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                      <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                      <img class="thead-arrow-asc" src="img/sortDesc.png" />
                                  </div>
                            </th>
                        </tr>
                    </thead>
                    <tbody data-bind="fastForEach: { data: page, afterRender: SetPresetViewTable }" style="top: 3px; position: relative;">
                        <tr style="height: 2vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">
                            <td style="width: 3vw" class="fixed-col-left device-id" data-bind="text: DeviceID"></td>
                            <td style="width: 8vw" class="fixed-col-left fixed-col-left-2 device-name" data-bind="text: DeviceName"></td>
                            <td style="width: 8vw" class="fixed-col-left fixed-col-left-3 device-sn" data-bind="text: DeviceSerialNumb"></td>
                            <td style="width: 8vw" class="scrollable-col  device-model" data-bind="text: DeviceModelName"></td>
                            <td style="width: 8vw" class="scrollable-col  device-type" data-bind="text: DeviceTypeName"></td>
                            <td style="width: 6vw" class="scrollable-col  device-tenant" data-bind="text: TenantName"></td>
                            <td style="width: 8vw" class="scrollable-col  device-region" data-bind="text: RegionName"></td>
                            <td style="width: 8vw" class="scrollable-col  device-province" data-bind="text: ProvinceName"></td>
                            <td style="width: 8vw" class="scrollable-col  device-site" data-bind="text: foundSite(DeviceLocationID)"></td>
                            <td style="width: 8vw" class="scrollable-col  device-location" data-bind="text: DeviceLocationName"></td>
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

        <tr style="text-align: center; height: 20vw">
            <td style="vertical-align: top; display: inline-block;">
                <table border="0" class="formTable" style="border-width: 0; margin-top: -3vh; left: 0; position: absolute; width: 100%;">
                    <tr>
                        <td>
                            <div id="divConfig" class="tabbed" style="margin-top: 15px">
                                <input name="tabbed" id="tabConfig" type="radio" checked="checked" />
                                <section id="secConfig">
                                    <h1>
                                        <label for="tabConfig" style="border-radius: 6px 6px 0px 0px;">§§TBL/TAB_PARAMS</label>
                                    </h1>
                                    <div style="min-height: 260px; border: 3px solid white; border-radius: 6px;">
                                        <table id="tabConfig_form_table" border="0" class="formTable" style="border: 0; box-shadow: 0px 0px 0px #999; border-collapse: separate; border-spacing: 0 0.7vh;">
                                            <tbody style="column-count: 3; display: block;">

                                                <tr style="height: 2vw">
                                                    <td style="width: 7.5vw; text-align: left" class="formLabel">§§TBL/NAME *</td>
                                                    <td style="text-align: left">
                                                        <input id="txtDeviceName" class="formInput" style="width: 9vw" type="text" data-bind="value: selected() ? selected().DeviceName : ''" /></td>
                                                    <td rowspan="3" class="img_form_td">
                                                        <img style="height: 6vw; max-width: 8vw" src="#" data-bind="attr: { src: SrcByDevice }, visible: SrcByDevice" />
                                                    </td>

                                                </tr>


                                                <tr style="height: 2vw">
                                                    <td class="formLabel" style="text-align: left">§§TBL/DESCR</td>
                                                    <td colspan="2" style="text-align: left">
                                                        <input id="txtDeviceDescr" class="formInput" style="width: 9vw" type="text" data-bind="value: selected() ? selected().DeviceDescr : ''" /></td>
                                                </tr>
                                                <tr style="height: 2vw">
                                                    <td class="formLabel" style="text-align: left">§§TBL/TENANT *</td>
                                                    <td colspan="2" style="text-align: left">
                                                        <select id="ddlTenantID" class="formInput" style="width: 9vw" data-bind="options: Tenant, optionsText: 'TenantName', optionsValue: 'TenantID', value: selectedTenantID, optionsCaption: selCaption"></select></td>
                                                </tr>
                                                <tr style="height: 2vw">
                                                    <td class="formLabel" style="text-align: left">§§TBL/SN</td>
                                                    <td colspan="2" style="text-align: left">
                                                        <input id="txtDeviceSerialNumb" class="formInput" type="text" data-bind="value: selected() ? selected().DeviceSerialNumb : ''" /></td>
                                                </tr>

                                                <tr style="height: 2vw">
                                                    <td class="formLabel" style="text-align: left">§§TBL/SITE *</td>
                                                    <td colspan="2" style="text-align: left">
                                                        <select id="ddlSiteID" class="formInput" data-bind="options: filteredSites, optionsText: 'SiteName', optionsValue: 'SiteID', value: selectedSiteID, optionsCaption: selCaption"></select></td>
                                                </tr>
                                                <tr style="height: 2vw">
                                                    <td class="formLabel" style="text-align: left">§§TBL/LOC *</td>
                                                    <td colspan="2" style="text-align: left">
                                                        <select id="ddlDeviceLocationID" class="formInput" data-bind="options: filteredLocations, optionsText: 'LocationName', optionsValue: 'LocationID', value: selectedLocationID, optionsCaption: selCaption"></select></td>
                                                </tr>
                                                <tr style="height: 2vw">
                                                    <td class="formLabel" style="text-align: left">§§TBL/LOC_SUB</td>
                                                    <td colspan="2" style="text-align: left">
                                                        <select id="ddlDeviceSubLocationID" class="formInput" data-bind="options: filteredLocations, optionsText: 'LocationName', optionsValue: 'LocationID', value: selectedSubLocationID, optionsCaption: selCaptionOptional"></select></td>
                                                </tr>
                                                <tr style="height: 2vw">
                                                    <td class="formLabel" style="text-align: left">§§TBL/TYPE *</td>
                                                    <td colspan="2" style="text-align: left">
                                                        <select id="ddlDeviceModelDeviceTypeID" class="formInput" data-bind="options: DeviceType, optionsText: 'DeviceTypeName', optionsValue: 'DeviceTypeID', value: selectedDeviceTypeID, optionsCaption: selCaption"></select></td>
                                                </tr>
                                                <tr style="height: 2vw">
                                                    <td class="formLabel" style="text-align: left">
                                                        <div data-bind="visible: DeviceModelByDeviceTypeID">§§TBL/MODEL *</div>
                                                    </td>
                                                    <td colspan="2" style="text-align: left">
                                                        <select id="ddlDeviceDeviceModelID" class="formInput" data-bind="visible: DeviceModelByDeviceTypeID, options: DeviceModelByDeviceTypeID, optionsText: 'DeviceModelName', optionsValue: 'DeviceModelID', value: selectedDeviceModelID, optionsCaption: selCaption"></select></td>
                                                </tr>
                                                <tr style="height: 2vw">
                                                    <td class="formLabel" style="text-align: left">
                                                        <div data-bind="visible: selectedDeviceModelID">§§TBL/PARENT</div>
                                                    </td>
                                                    <td colspan="2" style="text-align: left">
                                                        <select id="ddlDeviceParentID" class="formInput" data-bind="visible: selectedDeviceModelID"></select></td>
                                                </tr>
                                                <tr style="height: 2vw">
                                                    <td class="formLabel" style="text-align: left">
                                                        <div data-bind="visible: selectedDeviceModelID">§§TBL/PARENT_II</div>
                                                    </td>
                                                    <td colspan="2" style="text-align: left">
                                                        <select id="ddlDevice2ParentID" class="formInput" data-bind="visible: selectedDeviceModelID"></select></td>
                                                </tr>
                                                <tr style="height: 2vw">
                                                    <td class="formLabel" style="text-align: left">
                                                        <div data-bind="visible: selectedDeviceModelID">§§TBL/SKIP_ATTR</div>
                                                    </td>
                                                    <td colspan="2" style="text-align: left">
                                                        <input id="chkDeviceSkipParentAttribs" class="formCheckbox" type="checkbox" data-bind="checked: selectedDeviceSkipParentAttribs, visible: selectedDeviceModelID" />
                                                    </td>
                                                </tr>
                                                <tr style="height: 2vw">
                                                    <td class="formLabel" style="text-align: left">
                                                        <div data-bind="visible: selectedDeviceModelID">§§TBL/PML</div>
                                                    </td>
                                                    <td colspan="2" style="text-align: left">
                                                        <select id="ddlDevicePmlDeviceID" class="formInput" data-bind="visible: selectedDeviceModelID, options: PmlDevice, optionsText: 'DeviceName', optionsValue: 'DeviceID', value: selectedPmlDeviceID, optionsCaption: selCaptionOptional"></select></td>
                                                </tr>
                                                <tr style="height: 2vw">
                                                    <td class="formLabel" style="text-align: left">
                                                        <div data-bind="visible: selectedDeviceModelID">§§TBL/SHOW_MARKER</div>
                                                    </td>
                                                    <td colspan="2" style="text-align: left">
                                                        <div data-bind="visible: selectedDeviceModelID" class="formLabel">
                                                            §§TBL/SHOW_MARKER_PLAN&nbsp;<input id="chkDeviceShowPlan" class="formCheckbox" type="checkbox" data-bind="checked: selectedDeviceShowPlan" />
                                                            &nbsp;&nbsp;
                                         §§TBL/SHOW_MARKER_TREE&nbsp;<input id="chkDeviceShowTree" class="formCheckbox" type="checkbox" data-bind="checked: selectedDeviceShowTree" />
                                                        </div>
                                                    </td>
                                                </tr>
                                                <tr style="height: 2vw">
                                                    <td class="formLabel" style="text-align: left">
                                                        <div data-bind="visible: selectedDeviceModelID() && tagEnabled()">§§TBL/TAG</div>
                                                    </td>
                                                    <td colspan="2" style="text-align: left">
                                                        <select id="ddlDeviceTagID" class="formInput" data-bind="visible: selectedDeviceModelID() && tagEnabled(), options: TagByDeviceTypeID, optionsText: 'TagName', optionsValue: 'TagID', value: selectedDeviceTagID, optionsCaption: selCaptionOptional"></select></td>
                                                </tr>
                                            </tbody>

                                        </table>
                                        <p style="position: absolute; margin: 10px 0; color: white">
                                            §§TBL/OBLIG
                                        </p>

                                    </div>
                                </section>

                                <input name="tabbed" id="tabAttribs" type="radio" />
                                <section id="secAttribs">
                                    <h1>
                                        <label for="tabAttribs" style="border-radius: 6px 6px 0px 0px;">§§TBL/TAB_ATTRIBS</label>
                                    </h1>
                                    <div style="border: 3px solid white; min-height: 162px; border-radius: 6px">
                                        <div style="overflow-y: auto; overflow-x: hidden;">
                                            <table id="tblAttrib" border="0" class="formTableAttribs" style="width: 100%;">
                                                <tbody style="display: block; column-count: 3;">
                                                </tbody>
                                            </table>
                                        </div>
                                    </div>
                                </section>

                            </div>
                        </td>
                    </tr>
                    <tr style="text-align: center">
                        <td>
                            <input type="button" class="formButton" id="btnConfirm" value="§§BTN/CREATE" onclick="btnOnConfirm();" />
                            &nbsp;
                 <input type="button" class="formButtonDisabled" id="btnDelete" value="§§BTN/DEL" onclick="btnOnDelete();" />
                            &nbsp;
                 <input type="button" class="formButtonDisabled" id="btnNew" value="§§BTN/NEW" style="margin-top: 0.6vw" onclick="btnOnNew(); " />
                        </td>
                    </tr>
                </table>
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

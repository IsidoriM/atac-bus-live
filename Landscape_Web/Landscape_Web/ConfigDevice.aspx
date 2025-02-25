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
            <img src="img/LandscapeLogo.png"  />
        </a>

        <ul id="tblLeft" class="sidebar-menu" data-widget="tree">
                
        </ul>
    </section>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="Content" runat="server">

    <table id="tblPaging" border="0" style="top:0; position:relative; width:95%; height:100%; display:none;" data-bind="visible: true">

        <tr style="text-align:center">
            <td class="LabelBig" colspan="2" style="text-align:center;">§§TBL/TITLE</td>
        </tr>
        
        <tr style="text-align:center; height:30vw">
            <td style="vertical-align:top;height:32vw;">
                 <div id="divEmpty" class="formLabel" style="visibility:collapse; position:absolute;">&nbsp;§§MSG/EMPTY</div>
                 <table id="tblData" class="dataTable" style="width:98%; min-width:30vw; margin: 0 auto;vertical-align:top;">
                    <thead>
                        <tr>
                            <th onclick="onIDSearch()">
                                §§TBL/ID&nbsp; 
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="paramDeviceID_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'paramDeviceID');" src="img/closeRed.png"/>
                            </th>
                            <th onclick="onSearch()">§§TBL/NAME&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchText_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchText');" src="img/closeRed.png"/>
                            </th>
                            <th onclick="onTypeSearch()">§§TBL/TYPE&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchTypeText_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTypeText');" src="img/closeRed.png"/>
                            </th>
<%--                            <th onclick="onTypeSearch()">§§TBL/SITE
                            </th>--%>
<%--                            <th onclick="onTypeSearch()">§§TBL/TENANT--%>
<%--                            </th>--%>
                            <th onclick="onTypeSearch()">§§TBL/LOCATION
                            </th>

                        </tr>
                    </thead>
                    <tbody data-bind="foreach: page">          
                        <tr style="line-height:2vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">
                            <td style="width:6vw" data-bind="text: DeviceID"></td>
                            <td style="width:15vw" data-bind="text: DeviceName"></td>
                            
                            <td style="width:8vw" data-bind="text: DeviceTypeName"></td>
<%--                            <td style="width:8vw" data-bind="text: SiteName"></td>
                            <td style="width:6vw" data-bind="text: TenantName"></td>--%>
                            <td style="width:8vw" data-bind="text: LocationName"></td>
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
                <table border="0" class="formTable" style="border-width:0; margin-top:-3vh">
                    <tr>
                        <td>
                            <div id="divConfig" class="tabbed" style="width:60vh; margin-top:0vw">
                            <input name="tabbed" id="tabConfig" type="radio" checked="checked" />
                            <section id="secConfig">
                                <h1>
                                    <label for="tabConfig">§§TBL/TAB_PARAMS</label>
                                </h1>
                                <div style="height:72vh; text-align:center">
                                    <table border="0" class="formTable" style="border:0;box-shadow:0px 0px 0px #999; border-collapse:separate; border-spacing: 0 0.7vh;">
                                         <tr>
                                            <td class="formLabel" style="width:6vw;">§§TBL/TENANT</td>
                                            <td colspan="2">
                                                <div style="width:300px; display: inline-flex; white-space:nowrap;" >
                                                    <div class="formLabel" style="float: left;font-weight: bold" id="lblTenantName" data-bind="text: selected() ? selected().TenantName : currentTenantName()"></div>
                                                </div>
                                            </td>
                                        </tr>
                                        <tr style="height:2vw">
                                            <td style="width:7.5vw; text-align:left" class="formLabel">§§TBL/NAME</td>
                                            <td style="text-align:left"><input id="txtDeviceName" class="formInput" style="width:9vw" type="text" data-bind="value: selected() ? selected().DeviceName : ''" /></td>
                                            <td rowspan="3">
                                                <img style="height:6vw; max-width:8vw" src="#" data-bind="attr: { src: SrcByDevice }, visible: SrcByDevice"/>
                                             </td>
                                        </tr>
                                        <tr style="height:2vw">
                                            <td class="formLabel" style="text-align:left">§§TBL/DESCR</td>
                                            <td colspan="2" style="text-align:left"><input id="txtDeviceDescr" class="formInput" style="width:9vw" type="text" data-bind="value: selected() ? selected().DeviceDescr : ''"/></td>
                                        </tr>
                                        <tr style="height:2vw">
                                            <td class="formLabel" style="text-align:left">§§TBL/SN</td>
                                            <td colspan="2" style="text-align:left"><input id="txtDeviceSerialNumb"  class="formInput" style="width:9vw" type="text" data-bind="value: selected() ? selected().DeviceSerialNumb : ''" /></td>
                                        </tr>
                                        <tr style="height:2vw">
                                             <td class="formLabel" style="text-align:left">§§TBL/SITE</td>
                                             <td colspan="2" style="text-align:left"><select id="ddlSiteID" class="formInput" data-bind="options: Site, optionsText: 'SiteName', optionsValue: 'SiteID', value: selectedSiteID, optionsCaption: selCaption"></select></td>
                                        </tr>
                                        <tr style="height:2vw">
                                             <td class="formLabel" style="text-align:left">§§TBL/LOC</td>
                                             <td colspan="2" style="text-align:left"><select id="ddlDeviceLocationID" class="formInput" data-bind="options: filteredLocations, optionsText: 'LocationName', optionsValue: 'LocationID', value: selectedLocationID, optionsCaption: selCaption"></select></td>
                                        </tr>
                                        <tr style="height:2vw">
                                             <td class="formLabel" style="text-align:left">§§TBL/LOC_SUB</td>
                                             <td colspan="2" style="text-align:left"><select id="ddlDeviceSubLocationID" class="formInput" data-bind="options: filteredLocations, optionsText: 'LocationName', optionsValue: 'LocationID', value: selectedSubLocationID, optionsCaption: selCaptionOptional"></select></td>
                                        </tr>
                                        <tr style="height:2vw">
                                            <td class="formLabel" style="text-align:left">§§TBL/TYPE</td>
                                            <td colspan="2" style="text-align:left"><select id="ddlDeviceModelDeviceTypeID" class="formInput" data-bind="options: DeviceType, optionsText: 'DeviceTypeName', optionsValue: 'DeviceTypeID', value: selectedDeviceTypeID, optionsCaption: selCaption"></select></td>
                                        </tr>
                                        <tr style="height:2vw">
                                            <td class="formLabel" style="text-align:left"><div data-bind="visible: DeviceModelByDeviceTypeID">§§TBL/MODEL</div></td>
                                            <td colspan="2" style="text-align:left"><select id="ddlDeviceDeviceModelID" class="formInput" data-bind="visible: DeviceModelByDeviceTypeID, options: DeviceModelByDeviceTypeID, optionsText: 'DeviceModelName', optionsValue: 'DeviceModelID', value: selectedDeviceModelID, optionsCaption: selCaption"></select></td>
                                        </tr>
                                        <tr style="height:2vw">
                                            <td class="formLabel" style="text-align:left"><div data-bind="visible: selectedDeviceModelID">§§TBL/PARENT</div></td>
                                            <td colspan="2" style="text-align:left"><select id="ddlDeviceParentID" class="formInput" data-bind="visible: selectedDeviceModelID"></select></td>
                                        </tr>
                                       <tr style="height:2vw">
                                            <td class="formLabel" style="text-align:left"><div data-bind="visible: selectedDeviceModelID">§§TBL/PARENT_II</div></td>
                                            <td colspan="2" style="text-align:left"><select id="ddlDevice2ParentID" class="formInput" data-bind="visible: selectedDeviceModelID"></select></td>
                                        </tr>
                                        <tr style="height:2vw">
                                            <td class="formLabel" style="text-align:left"><div data-bind="visible: selectedDeviceModelID">§§TBL/SKIP_ATTR</div></td>
                                            <td colspan="2" style="text-align:left">
                                                <input id="chkDeviceSkipParentAttribs" class="formCheckbox" type="checkbox" data-bind="checked: selectedDeviceSkipParentAttribs, visible: selectedDeviceModelID"/>
                                            </td>
                                        </tr>
                                        <tr style="height:2vw">
                                            <td class="formLabel" style="text-align:left"><div data-bind="visible: selectedDeviceModelID">§§TBL/PML</div></td>
                                            <td colspan="2" style="text-align:left"><select id="ddlDevicePmlDeviceID" class="formInput" data-bind="visible: selectedDeviceModelID, options: PmlDevice, optionsText: 'DeviceName', optionsValue: 'DeviceID', value: selectedPmlDeviceID, optionsCaption: selCaptionOptional"></select></td>
                                        </tr>
                                        <tr style="height:2vw">
                                            <td class="formLabel" style="text-align:left"><div data-bind="visible: selectedDeviceModelID">§§TBL/SHOW_MARKER</div></td>
                                            <td colspan="2" style="text-align:left">
                                                <div data-bind="visible: selectedDeviceModelID" class="formLabel">
                                                    §§TBL/SHOW_MARKER_PLAN&nbsp;<input id="chkDeviceShowPlan" class="formCheckbox" type="checkbox" data-bind="checked: selectedDeviceShowPlan"/>
                                                    &nbsp;&nbsp;
                                                    §§TBL/SHOW_MARKER_TREE&nbsp;<input id="chkDeviceShowTree" class="formCheckbox" type="checkbox" data-bind="checked: selectedDeviceShowTree"/>
                                                </div>        
                                            </td>
                                        </tr>
                                         <tr style="height:2vw">
                                            <td class="formLabel" style="text-align:left"><div data-bind="visible: selectedDeviceModelID() && tagEnabled()">§§TBL/TAG</div></td>
                                            <td colspan="2" style="text-align:left"><select id="ddlDeviceTagID" class="formInput" data-bind="visible: selectedDeviceModelID() && tagEnabled(), options: TagByDeviceTypeID, optionsText: 'TagName', optionsValue: 'TagID', value: selectedDeviceTagID, optionsCaption: selCaptionOptional"></select></td>
                                        </tr>
                                    </table>
                                </div>
                            </section>

                            <input name="tabbed" id="tabAttribs" type="radio"/>
                            <section id="secAttribs">
                                <h1>
                                    <label for="tabAttribs">§§TBL/TAB_ATTRIBS</label>
                                </h1>
                                <div style="height:72vh">
                                    <div style="overflow-y:auto; overflow-x:hidden; height:73vh">
                                        <table id="tblAttrib" border="0" class="formTableAttribs" style="width:100%;">
                                            <tbody></tbody>
                                        </table>
                                    </div>
                                </div>
                            </section>
                    
                        </div>
                        </td>
                    </tr>
                    <tr style="text-align:center">
                        <td>
                            <input type="button" class="formButton" id="btnConfirm" value="§§BTN/CREATE" onclick="btnOnConfirm();"/>
                            &nbsp;
                            <input type="button"  class="formButtonDisabled" id="btnDelete" value="§§BTN/DEL" onclick="btnOnDelete();"/>
                            &nbsp;
                            <input type="button"  class="formButtonDisabled" id="btnNew" value="§§BTN/NEW" style="margin-top:0.6vw" onclick="btnOnNew(); "/>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr style="vertical-align:bottom; text-align:center;">
            <td id="tdPaging">
                <!--ko paging-control: { pageIndex: pageIndex, itemCount: itemCount, perPage: perPage }--><!--/ko-->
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

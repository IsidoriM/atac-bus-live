<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="Asset.aspx.cs" Inherits="Landscape.Web.Asset" %>


<asp:Content ID="Content1" ContentPlaceHolderID="LeftPanel" runat="server">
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
    <div style="margin:25px;">
    <table id="tblPaging" border="0" style="top:0; position:relative; width:100%; height:100%; display:none;" data-bind="visible: true">

        <tr style="text-align:center; height:30vw">
            <td style="vertical-align:top;height:32vw;">
                 <div id="divEmpty" class="formLabel" style="visibility:collapse; position:absolute;">&nbsp;Nessun elemento presente</div>
                 <table id="tblData" class="dataTable" style="width:100%; margin: 0 auto;vertical-align:top;">
                    <thead style="text-transform: uppercase">
                        <tr>
                            <th>&nbsp;</th>
                            <th style="height:3.9vh">§§TBL/NAME</th>
                            <th>§§TBL/TYPE</th>
                            <th>§§TBL/BRAND</th>
                            <th>§§TBL/MODEL</th>
                            <th>§§TBL/SERIAL_NUMBER</th>
                            <th>§§TBL/LOCATION</th>
                            <th>§§TBL/SITE</th>
                        </tr>
                    </thead>
                    <tbody data-bind="foreach: page">          
                        <tr class="trAlarmTable" ondblclick="goToDevicePage()" style="border:0;line-height:1.5vw;" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }, contextMenu: $root.paging.menu($index()), attr: { oncontextmenu: 'return false' }">
                            <td class="tdAlarmTableIcon" style="width:6%;" data-bind="style: { backgroundImage: deviceImage(IconImgId) }"></td>
                            <td style="font-size:0.95vw; width:10%" data-bind="text: DeviceName"></td>
                            <td style="font-size:0.95vw; width:10%" data-bind="text: DeviceTypeName"></td>
                            <td style="font-size:0.95vw; width:10%" data-bind="text: DeviceBrandName"></td>
                            <td style="font-size:0.95vw; width:10%" data-bind="text: DeviceModelName"></td>
                            <td style="font-size:0.95vw; width:10%" data-bind="text: DeviceSerialNumb"></td>
                            <td style="font-size:0.7vw; width:10%" data-bind="text: LocationName"></td>
                            <td style="font-size:0.7vw; width:10%" data-bind="text: SiteName"></td>
                        </tr>
                    </tbody>
                </table>
            </td>
        </tr>
        <tr style="vertical-align:bottom; text-align:center;">
            <td id="tdPaging" data-bind="visible: page().length">
                <!--ko paging-control: { pageIndex: pageIndex, itemCount: itemCount, perPage: perPage }--><!--/ko-->
            </td>
        </tr>
    </table>
</div>
    <script id="paging-control" type="text/html"></script>
  
     <% #if DEBUG %>
        <script type="text/javascript" src="js/pages/asset.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
        <script type="text/javascript" src="dist/pages/asset.min.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #endif %>
    
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentInfo" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="ContentAlarms" runat="server">
     <table style="height:100%; width:100%; display:none;">
        <tr>
            <td id="alarmTitle" class='menuTitle'>ALLARMI SITO</td>
        </tr>
        <tr>
            <td>
                <div id="divLocationAlarms" style="height:100%;overflow:hidden;" ></div>
            </td>
        </tr>
    </table>
<table border="0" id="tblMenu" style="width:100%;height:100%;border-collapse:collapse" data-bind="visible: true">
        <tr>
            <td class='menuTitle'>§§FILTER/TITLE</td>
        </tr>
        <tr>
            <td>
                <div id="divAssetForm" style="vertical-align:top; height:100%; visibility:hidden; ">
                    <table border="0" style="border-collapse:separate; border-spacing:0.5vw; margin-top:1vw; width: 100%;">
                        <tr>
                            <td class="formLabel" data-bind="visible: sites().length > 1">§§FILTER/SITE<br/>
                                <div>
                                    <select id="ddlSiteID" style="width:100%" class="formInput" data-bind="options: sites, optionsText: 'SiteName', optionsValue: 'SiteID', optionsCaption: selCaptionAll, value: selectedSiteID"></select>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td class="formLabel">§§FILTER/LOCATION<br/>
                                <div data-bind="if: filteredLocations().length > 0">
                                    <select id="ddlLocationID" style="width:100%" class="formInput" data-bind="options: filteredLocations, optionsText: 'LocationName', optionsValue: 'LocationID', optionsCaption: selCaptionAll, value: selectedLocationID"></select>
                                </div>
                                <div data-bind="if: filteredLocations().length < 1">
                                    <strong>§§FILTER/EMPTY</strong>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td class="formLabel">§§FILTER/CLASS<br/>
                                <div>
                                    <select id="ddlClassID" style="width:100%" class="formInput" data-bind="options: deviceClass, optionsText: 'DeviceClassName', optionsValue: 'DeviceClassID', optionsCaption: selCaptionAll, value: selectedClassID"></select>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td class="formLabel">§§FILTER/DEVICE_TYPE<br/>
                                <div data-bind="if: deviceTypes().length > 0">
                                    <select id="ddlDeviceTypeID" style="width:100%" class="formInput" data-bind="options: filteredDeviceTypes, optionsText: 'DeviceTypeName', optionsValue: 'DeviceTypeID', optionsCaption: selCaptionAll, value: selectedDeviceTypeID"></select>
                                </div>
                                <div data-bind="if: deviceTypes().length < 1">
                                    <strong>§§FILTER/EMPTY</strong>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td class="formLabel">§§FILTER/BRAND<br/>
                                <div data-bind="if: deviceBrands().length > 0">
                                    <select id="ddlDeviceBrandID" style="width:100%" class="formInput" data-bind="options: deviceBrands, optionsText: 'DeviceBrandName', optionsValue: 'DeviceBrandID', optionsCaption: selCaptionAll, value: selectedDeviceBrandID"></select>
                                </div>
                                <div data-bind="if: deviceBrands().length < 1">
                                    <strong>§§FILTER/EMPTY</strong>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td class="formLabel">§§FILTER/DEVICE_MODEL<br/>
                                <div data-bind="if: filteredModels().length > 0">
                                    <select id="ddlDeviceModelID" style="width:100%" class="formInput" data-bind="options: filteredModels, optionsText: 'DeviceModelName', optionsValue: 'DeviceModelID', optionsCaption: selCaptionAll, value: selectedDeviceModelID"></select>
                                </div>
                                <div data-bind="if: filteredModels().length < 1">
                                    <strong>§§FILTER/EMPTY</strong>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td class="formLabel">§§FILTER/SERIAL_NUMBER<br/>
                                <input type="text" id="txtSerialNumb" style="width:100%" class="formInput" style="width:9vw" data-bind="textInput: selectedDeviceSerialNumb"/>
                            </td>
                        </tr>
                        <tr>
                            <td class="formLabel">§§FILTER/DEVICE_NAME<br/>
                                <input type="text" id="txtDeviceName" style="width:100%" class="formInput" style="width:9vw" data-bind="textInput: selectedDeviceName"/>
                            </td>
                        </tr>
                        <tr style="height:6vh">
                            <td class="formLabel" style="text-align:center">
                                <span id="spnItemsCount"></span>
                            </td>
                        </tr>
                        <tr>
                            <td class="formLabel" style="text-align:center;">
                                <img src="img/fileType/pdf.png" title="§§FILTER/EXPORT_PDF" onclick="pdfExport();" style="width:2vw"/>
                                <img src="img/fileType/csv.png" title="§§FILTER/EXPORT_CSV" onclick="csvExport();" style="width:2vw"/>
                                <img src="img/fileType/xls.png" title="§§FILTER/EXPORT_XLS" onclick="xlsExport();" style="width:2vw"/>
                            </td>
                        </tr>
                    </table>
                </div>
            </td>
        </tr>
    </table>
</asp:Content>

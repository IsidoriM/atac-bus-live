<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="AccessControlZone.aspx.cs" Inherits="Landscape.Web.AccessControlZone" %>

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
        #divKeyOverlay {
            background-color: #262627ba;
            width: 150%;
            height: 100%;
            position: absolute;
            z-index: 10000;
            color: #909090;
            margin-left: -30%;
            margin-top: -12px;
        }

        .loading-spinner {
            width: 130px;
            height: 130px;
            border: 30px solid transparent;
            border-top: 30px solid #ccc;
            border-radius: 50%;
            animation: spin 1.8s linear infinite;
            position: absolute;
            top: 10%;
            left: 50%;
            transform: translate(-44%, -47%);
            z-index: 2;
        }

        .chosen-container-multi .chosen-choices {
            max-height: 350px;
            overflow-y: auto;
        }

            .chosen-container-multi .chosen-choices li.search-field input[type="text"] {
                color: white !important;
            }

        .diff-container {
            display: flex;
            flex-direction: column;
            justify-content: center;
            align-items: center;
            height: 120px;
            width: 40px;
            gap: 80%;
            padding-bottom: 30px;
        }

        .icon {
            font-size: 24px;
            font-weight: bold;
            width: 100%;
            text-align: center;
            cursor: default;
            padding: 5px 0;
        }

        .chosen-container.chosen-with-drop .chosen-drop {
            bottom: 100%;
        }

        .tooltipster-default-customized {
            max-height: 200px;
            overflow-y: auto;
            white-space: normal;
        }
    </style>
    <table id="tblPaging" border="0" class="tblPaging-table-test">

        <tr style="text-align: center">
            <td class="LabelBig" colspan="2" style="top: 0px; position: relative; width: 95%; height: 100px; max-height: 150px;">§§TBL/TITLE
            </td>
        </tr>

        <tr style="text-align: center">
            <td class="tdParent-tblData-table-test">
                <div id="divEmpty" class="formLabel" style="visibility: collapse; position: absolute;">&nbsp;§§MSG/EMPTY</div>

                <table id="tblData" class="table-test table-tblData-table-test" style="display: inline-table;">
                    <thead class="tabel-test-thead">
                        <tr>
                            <th id="gateGroup-id" class="scrollable-col gateGroup-id" onclick="onSearchAcsGateGroupID(this,'§§TBL/ID')">
                                <span class="rounded"></span>
                                §§TBL/ID&ensp;	
                             <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                 <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                 <img class="thead-arrow-asc" src="img/sortDesc.png" />
                             </div>
                            </th>
                            <th id="gateGroup-name" class="scrollable-col gateGroup-name" onclick="onSearchAcsGateGroupName(this,'§§TBL/NAME')">
                                <span class="rounded"></span>
                                §§TBL/NAME&ensp;	
                             <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                 <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                 <img class="thead-arrow-asc" src="img/sortDesc.png" />
                             </div>
                            </th>
                            <th id="gateGroup-location" class="scrollable-col gateGroup-location" onclick="onSearchAcsGateGroupLocation(this,'§§TBL/LOCATION')">
                                <span class="rounded"></span>
                                §§TBL/LOCATION&ensp;	
                             <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                 <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                 <img class="thead-arrow-asc" src="img/sortDesc.png" />
                             </div>
                            </th>
                            <th id="gateGroup-tenant" class="scrollable-col gateGroup-tenant" onclick="onSearchAcsGateGroupTenant(this,'§§TBL/TENANT')">
                                <span class="rounded"></span>
                                §§TBL/TENANT&ensp;	
                             <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                 <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                 <img class="thead-arrow-asc" src="img/sortDesc.png" />
                             </div>
                            </th>
                            <th id="gateGroup-region" class="scrollable-col gateGroup-region" onclick="onSearchAcsGateGroupRegion(this,'§§TBL/REGION')">
                                <span class="rounded"></span>
                                §§TBL/REGION&ensp;	
                             <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                 <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                 <img class="thead-arrow-asc" src="img/sortDesc.png" />
                             </div>
                            </th>
                            <th id="gateGroup-province" class="scrollable-col gateGroup-province" onclick="onSearchAcsGateGroupProvince(this,'§§TBL/PROVINCE')">
                                <span class="rounded"></span>
                                §§TBL/PROVINCE&ensp;	
                             <div class="thead-img-arrow" onclick="event.stopPropagation();toggleDescAsc(this)">
                                 <img class="thead-arrow-desc" src="img/sortDesc.png" />
                                 <img class="thead-arrow-asc" src="img/sortDesc.png" />
                             </div>
                            </th>

                        </tr>
                    </thead>
                    <tbody data-bind="foreach: page" style="top: 3px; position: relative;">
                        <tr style="line-height: 2vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">
                            <td style="width: 6vw" data-bind="text: AcsGateGroupID"></td>
                            <td style="width: 12vw" data-bind="text: AcsGateGroupName"></td>
                            <td data-bind="text: LocationName"></td>
                            <td style="width: 12vw" data-bind="text: TenantName"></td>
                            <td style="width: 12vw" data-bind="text: RegionName"></td>
                            <td style="width: 12vw" data-bind="text: ProvinceName"></td>

                        </tr>
                    </tbody>
                </table>
                <%--<table class="dataTable" style="width: 98%; min-width: 20vw; margin: 0 auto; vertical-align: top;">
                    <thead>
                        <tr>
                            <th>
                                <div id="divTotale" style="visibility: collapse">&nbsp;§§MSG/TOTAL_GRID&nbsp;:&nbsp; <div id="numRecTotale" style="display:inline; margin-bottom: 5px"></div> </div>
                            </th>
                        </tr>
                    </thead>
                </table>-- %>
                  <table class="dataTable" style="width: 98%; min-width: 20vw; margin: 0 auto; vertical-align: top;">
                    <thead>
                        <tr>

                            <th>
                                <%--<div id="divTotale" style="visibility: collapse">&nbsp;§§MSG/TOTAL_GRID&nbsp;:&nbsp; <div id="numRecTotale" style="display:inline; margin-bottom: 5px"></div> </div>
                                             <div id="tdPaging" style="float:right">
                                            <!--ko paging-control: { pageIndex: pageIndex, itemCount: itemCount, perPage: perPage }-->
                                            <!--/ko-->  
                                        </div>
                                  <div id="divTotale" style="visibility: collapse;display:flex; flex-direction:column;">
                                    <div style="position:relative">
                                        <div style="position: absolute;margin: 0;top: 50%;transform: translateY(-50%);">
                                            §§MSG/TOTAL_GRID&nbsp;:&nbsp;
                                            <div id="numRecTotale" style="display:inline; margin-bottom: 5px; margin-right: 5px; "></div>
                                        </div>
                                          <div id="tdPaging" class="counter-table">
                                               <img src="img/fileType/pdf.png" title="§§MSG/EXPORT_PDF" onclick="pdfExport();" style="width:2vw;vertical-align: unset;padding-bottom:5px"/>
                                            <img src="img/fileType/csv.png" title="§§MSG/EXPORT_CSV" onclick="csvExport();" style="width:2vw;vertical-align: unset;padding-bottom:5px"/>
                                            <img src="img/fileType/xls.png" title="§§MSG/EXPORT_XLS" onclick="xlsExport();" style="width:2vw;vertical-align: unset;padding-bottom:5px"/>
                                          
                                            <!--ko paging-control: { pageIndex: pageIndex, itemCount: itemCount, perPage: perPage }-->
                                            <!--/ko-->
                                        </div>

                                    </div>
                                </div>
                            </th>
                        </tr>
                    </thead>
                </table>--%>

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
            <td>
                <table border="0" class="formTable table_orizontal" style="border: 3px solid white; border-radius: 6px;">
                    <tr id="overlay_gateGroup">
                        <td>
                            <div id="divKeyOverlay">
                                <div class="loading-spinner" id="loadingSpinner"></div>

                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td class="formLabel cell_label" style="width: 6vw;">§§TBL/TENANT *</td>
                        <td class="cell">
                            <div style="display: inline-flex; white-space: nowrap;">
                                <select id="lblTenantName" class="formInput form_acsPerson" style="width: 260px;"
                                    data-bind="options: tenants, optionsText: 'TenantName', optionsValue: 'TenantID',value: selectedAcsTenantID,optionsCaption: selCaption , disable: selected() ? true:false">
                                </select>
                                <!-- 
                                    <div class="formLabel " style="float: left; font-weight: bold" id="lblTenantName" data-bind="text: selected() ? selected().TenantName : currentTenantName()"></div>
                                  -->
                            </div>
                        </td>
                        <td class="formLabel cell_label">§§TBL/NAME</td>
                        <td class="cell">
                            <input id="txtAcsGateGroupName" class="formInput" style="width: 100%" type="text" data-bind="value: selected() ? selected().AcsGateGroupName : ''" /></td>


                        <td class="formLabel cell_label">§§TBL/SITE *</td>
                        <td class="cell">
                            <select id="ddlAcsGateGroupSite" class="formInput" style="width: 90%"
                                data-bind="options: filteredSites,  optionsText: 'SiteName', optionsValue: 'SiteID', value:selectedSiteID, optionsCaption: selCaption">
                            </select>

                        </td>

                        <td class="formLabel cell_label" style="white-space: nowrap;">§§TBL/LOCATION *</td>
                        <td class="cell">
                            <select id="ddlAcsGateGroupLocation" class="formInput" style="width: 90%" onchange="LoadGate()"
                                data-bind="options: filteredLocations, optionsText: 'LocationName',
                                optionsValue: 'LocationID', value: selectedAcsGateGroupLocationID, optionsCaption: selCaption">
                            </select>

                        </td>
                    </tr>
                    <tr>
                        <td class="formLabel cell_label">§§TBL/GATE *
                              <i class="fa fa-info-circle" id="tooltip-message-gate"></i>
                        </td>
                        <td id="td_ddlDevice" colspan="7" class="cell" style="padding-right: 2.2vw;">
                            <%--<input id="ddlDevice" class="formInput" style="width:80%" />--%>
                            <%--                            <select multiple="multiple" id="ddlDevice" class="formInput" style="width:80%"><option value="">§§MSG/SELECT_LOCATION</option></select>--%>
                            <%--<input type="button" class="formButton" id="btnAddDevice" value="+" onclick="btnAddDevice(this);" />--%>
                            <%--<select class="chosen" multiple="true" style="width:400px; display:none" id="ddlDevice">

                            </select>--%>
                            
                        </td>

                        <td colspan="1" class="cell" style="width: 50px">
                            <div id="diffIndicator" class="diff-container" data-bind="visible:selectedID()?true:false">
                                <div id="deltaIcon" style="visibility: hidden;">
                                    <img src="img/delta.png" style="height: 150px;" />
                                </div>
                            </div>
                        </td>


                    </tr>
                    <%--  <tr>
                        <td colspan="2" style="text-align: center;">
                            <input type="button" class="formButton" id="btnConfirm" value="§§BTN/CREATE" onclick="btnOnConfirm();" />
                            &nbsp;
                            <input type="button" class="formButtonDisabled" id="btnDelete" value="§§BTN/DEL" onclick="btnOnDelete();" />
                        </td>
                    </tr>--%>
                </table>
                <p style="color: white">§§TBL/OBLIG</p>
            </td>
        </tr>
        <tr>
            <td class="orizontal_tdButton" style="position: relative; top: -30px;">
                <input type="button" class="formButton orizontal_button" id="btnConfirm" value="§§BTN/CREATE" onclick="btnOnConfirm();" />
                <input type="button" class="formButtonDisabled orizontal_button" id="btnDelete" value="§§BTN/DEL" onclick="btnOnDelete();" />
                <input type="button" class="formButton orizontal_button orizontal_button" id="btnNew" value="§§BTN/NEW" style="visibility: hidden;" onclick="btnOnNew();" />
            </td>
        </tr>
        <%--<tr style="vertical-align: bottom; text-align: center">
            <td id="tdPaging">
                <!--ko paging-control: { pageIndex: pageIndex, itemCount: itemCount, perPage: perPage }-->
                <!--/ko-->
            </td>
        </tr>--%>
    </table>

    <script id="paging-control" type="text/html"></script>
    <% #if DEBUG %>
    <script type="text/javascript" src="js/pages/accessControlZone.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
    <script type="text/javascript" src="dist/pages/accessControlZone.min.js?v=<%=Application["Version"].ToString()%>"></script>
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



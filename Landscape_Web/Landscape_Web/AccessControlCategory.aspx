<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="AccessControlCategory.aspx.cs" Inherits="Landscape.Web.AccessControlCategory" %>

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

    <table id="tblPaging" border="0" style="top: 0; position: relative; width: 95%; height: 100%; display: none;" data-bind="visible: true">

        <tr style="text-align: center">
            <td class="LabelBig" colspan="2" style="top: 0px; position: relative; width: 95%; height: 100%;">§§TBL/TITLE</td>
        </tr>

        <tr style="text-align: center">
            <td style="vertical-align: top; height: 32vw;">
                <div id="divEmpty" class="formLabel" style="visibility: collapse; position: absolute;">&nbsp;§§MSG/EMPTY</div>
                <table id="tblData" class="dataTable" style="width: 98%; min-width: 20vw; margin: 0 auto; vertical-align: top;">
                    <thead>
                        <tr>
                            <th onclick="onSearchAcsCategoryID()">§§TBL/ID&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchTextAcsCategoryID_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTextAcsCategoryID');" src="img/closeRed.png"/>
                            </th>
                            <th onclick="onSearchAcsCategoryName()">§§TBL/NAME&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchTextAcsCategoryName_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTextAcsCategoryName');" src="img/closeRed.png"/>
                            </th>
                              <th >§§TBL/DATE_START&nbsp;
                                <img id="searchAcsCategoryDateStart" src="img/search.png" style="height:13px"/>&nbsp; 
                                <img id="searchTextAcsCategoryDateStart_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTextAcsCategoryDateStart');" src="img/closeRed.png"/>
                            </th>
                              <th >§§TBL/DATE_END&nbsp;
                                <img id="searchAcsCategoryDateEnd"src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchTextAcsCategoryDateEnd_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTextAcsCategoryDateEnd');" src="img/closeRed.png"/>
                            </th>
                         
                              <th onclick="onSearchAcsCategoryFreeAccess()">§§TBL/FREE_ACCESS&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchBoolAcsCategoryFreeAccess_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchBoolAcsCategoryFreeAccess');" src="img/closeRed.png"/>
                            </th>
                        </tr>
                    </thead>
                    <tbody data-bind="foreach: page">
                        <tr style="line-height: 2vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">
                            <td style="width: 6vw" data-bind="text: AcsCategoryID"></td>
                            <td data-bind="text: AcsCategoryName"></td>
                            <td data-bind="text: AcsCategoryDateStart"></td>
                            <td data-bind="text: AcsCategoryDateEnd"></td>
                            <td data-bind="text: AcsCategoryFreeAccess? '§§BOOL/TRUE' : '§§BOOL/FALSE' "></td>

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
                </table>--%>
               <table class="dataTable" style="width: 98%; min-width: 20vw; margin: 0 auto; vertical-align: top;">
                    <thead>
                        <tr>

                            <th>
                                <%--<div id="divTotale" style="visibility: collapse">&nbsp;§§MSG/TOTAL_GRID&nbsp;:&nbsp; <div id="numRecTotale" style="display:inline; margin-bottom: 5px"></div> </div>
                                             <div id="tdPaging" style="float:right">
                                            <!--ko paging-control: { pageIndex: pageIndex, itemCount: itemCount, perPage: perPage }-->
                                            <!--/ko-->  
                                        </div>--%>
                                  <div id="divTotale" style="visibility: collapse;display:flex; flex-direction:column;">
                                    <div style="position:relative">
                                        <div style="position: absolute;margin: 0;top: 50%;transform: translateY(-50%);">
                                            §§MSG/TOTAL_GRID&nbsp;:&nbsp;
                                            <div id="numRecTotale" style="display:inline; margin-bottom: 5px; margin-right: 5px; "></div>
                                        </div>
                                        <div id="tdPaging"  style="float:right">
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
                </table>
            </td>
            </tr>
            <tr >
                <td>
                    <table border="0" class="formTable table_orizontal" style:"width:100%; height:100%; border-spacing:0px; border-collapse:collapse;">
                    <tr>
                        <td class="formLabel cell_label" style="font-weight: bold">§§TBL/TENANT</td>
                        <td class="formLabel cell">
                            <div style=" display: inline-flex; white-space:nowrap;" >
                                <div class="formLabel" style="float: left;font-weight: bold" id="lblTenantName" data-bind="text: selected() ? selected().TenantName : currentTenantName()"></div>
                            </div>
                        </td>
                   
                        <td class="formLabel cell_label">§§TBL/NAME*</td>
                        <td class="cell">
                            <input id="txtAcsCategoryName" class="formInput" style="width: 100%" type="text" data-bind="value: selected() ? selected().AcsCategoryName : ''" /></td>
                         <td class="formLabel cell_label">§§TBL/ZONE*</td>
                        <td colspan="3" id="td_ddlAcsAuthCategoryGroup" class="cell"></td>
                       
                    </tr>
                    <tr>
                        <td class="formLabel cell_label">§§TBL/DATE_START</td>
                        <td class="cell">
                            <input id="txtAcsCategoryDateStart_Date" class="formInput" style="width:100%"  type="text" />
                        </td>
                        <td class="formLabel cell_label">§§TBL/DATE_START_TIME</td>
                        <td class="cell">
                            <input id="txtAcsCategoryDateStart_Time" class="formInput" style="width: 100%" type="text" />
                        </td>
                         <td class="formLabel cell_label">§§TBL/COLOR*</td>
                        <td class="cell">
                            <input id="txtAcsCategoryColor" class="colorInput" style="width: 40%" type="text" data-bind="value: selected() ? selected().AcsCategoryColor : ''" /></td>
                    </tr>
                    <tr>
                        <td class="formLabel cell_label">§§TBL/DATE_END</td>
                        <td class="cell">
                            <input id="txtAcsCategoryDateEnd_Date" class="formInput" style="width:100%"  type="text" />
                        </td>
                        <td class="formLabel cell_label">§§TBL/DATE_END_TIME</td>
                        <td class="cell">
                            <input id="txtAcsCategoryDateEnd_Time" class="formInput" style="width: 100%" type="text" />
                        </td>
                        <td class="formLabel cell_label">§§TBL/FREE_ACCESS</td>
                        <td colspan="3" id="td_chkFreeAccess" class="cell"><input type="checkbox" id="chkFreeAccess" /> </td>
                    </tr>
                   
                </table>
                  <p style="color:white">§§TBL/OBLIG</p>
            </td>
        </tr>
        <tr>
          <td class="orizontal_tdButton">
                <input type="button" class="formButton orizontal_button" id="btnConfirm" value="§§BTN/CREATE" onclick="btnOnConfirm();" />
                <input type="button" class="formButtonDisabled orizontal_button" id="btnDelete" value="§§BTN/DEL" onclick="btnOnDelete();" />
                <input type="button" class="formButton orizontal_button orizontal_button" id="btnNew" value="§§BTN/NEW" style=" visibility: hidden; " onclick="btnOnNew();"/>
            </td>
        </tr>
    </table>

    <script id="paging-control" type="text/html"></script>
    <% #if DEBUG %>
    <script type="text/javascript" src="js/pages/accessControlCategory.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
    <script type="text/javascript" src="dist/pages/accessControlCategory.min.js?v=<%=Application["Version"].ToString()%>"></script>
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



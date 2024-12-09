<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="AccessControlKey.aspx.cs" Inherits="Landscape.Web.AccessControlKey" %>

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
    <table id="tblPaging" border="0" style="top: 0; position: relative; width: 95%; height: 100%; display: none;" data-bind="visible: true">

        <tr style="text-align: center">
            <td class="LabelBig" colspan="2" style="text-align: center;">§§TBL/TITLE</td>
        </tr>

        <tr style="text-align: center">
            <td style="vertical-align: top; height:55%">
                <div id="divEmpty" class="formLabel" style="visibility: collapse; position: absolute;">&nbsp;§§MSG/EMPTY</div>
                <table id="tblData" class="dataTable" style="width: 98%; min-width: 20vw; margin: 0 auto;">
                    <thead>
                        <tr>
                            <th onclick="onSearchAcsBadgeID()">§§TBL/ID&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchTextAcsBadgeID_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTextAcsBadgeID');" src="img/closeRed.png"/>
                            </th>
                            <th onclick="onSearchAcsBadgeCode()">§§TBL/CODE&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchTextAcsBadgeCode_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTextAcsBadgeCode');" src="img/closeRed.png"/>
                            </th>
                            <th onclick="onSearchAcsBadgeCode2()">§§TBL/CODE_LF&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchTextAcsBadgeCode2_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTextAcsBadgeCode2');" src="img/closeRed.png"/>
                            </th>
                            <th onclick="onSearchAcsBadgeSN()">§§TBL/SN&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchTextAcsBadgeSN_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTextAcsBadgeSN');" src="img/closeRed.png"/>
                            </th>
                            <th onclick="onSearchAcsBadgeTypeName()">§§TBL/TYPE&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchTextAcsBadgeTypeName_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTextAcsBadgeTypeName');" src="img/closeRed.png"/>
                            </th>
                            <th onclick="onSearchAcsBadgeClassification()">§§TBL/CLASS&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchTextAcsBadgeClassification_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTextAcsBadgeClassification');" src="img/closeRed.png"/>
                            </th>
                        </tr>
                    </thead>
                    <tbody data-bind="foreach: page">
                        <tr style="line-height: 2vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">
                            <td style="width: 6vw" data-bind="text: AcsBadgeID"></td>
                            <td style="width: 12vw" data-bind="text: AcsBadgeCode"></td>
                            <td style="width: 12vw" data-bind="text: AcsBadgeCode2"></td>
                            <td style="width: 6vw" data-bind="text: AcsBadgeSN"></td>
                            <td style="width: 5vw"data-bind="text: AcsBadgeTypeName"></td>
                            <td style="width: 9vw" data-bind="text: AcsBadgeClassificationName"></td>
                        </tr>
                    </tbody>
                </table>
                <table class="dataTable" style="width: 98%; min-width: 20vw; margin: 0 auto; vertical-align: top;">
                    <thead>
                        <tr>

                            <th>

                                  <div id="divTotale" style="visibility: collapse;display:flex; flex-direction:column; ">
                                    <div style="position:relative">
                                        <div style="position: absolute;margin: 0;top: 50%;transform: translateY(-50%);">
                                            §§MSG/TOTAL_GRID&nbsp;:&nbsp;
                                            <div id="numRecTotale" style="display:inline; margin-bottom: 5px; margin-right: 5px; "></div>
                                        </div>
                                        <div id="divImport" style="position: absolute;margin: 0 0 0 10vw;display:none;  top: 25%;" >
                                        <input type="button" class="formButton" id="btnImport" value="§§BTN/CSV_IMPORT" onclick="btnImportClick(); "  />     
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
            <tr>
                <td>
                    <table border="0" class="formTable table_orizontal" style:"width:100%; height:100%; border-spacing:0px; border-collapse:collapse;">

                    <tr>
                        <td class="formLabel cell_label" >§§TBL/TENANT</td>
                        <td class="formLabel">
                            <div class="cell" style="float: left;font-weight: bold" id="lblTenantName" data-bind="text: selected() ? selected().TenantName : currentTenantName()"></div>
                        </td>
                   
                        <td id="labelCode" class="formLabel cell_label" data-bind="style: { visibility: selectedAcsBadgeTypeID() == plateBadgeTypeID ? 'hidden' : 'visible'}">§§TBL/CODE*</td>
                        <td class="formLabel cell" style="white-space: nowrap">
                            <input id="txtAcsBadgeCode" class="formInput" style="width: 88%" type="text" data-bind="value: selected() ? selected().AcsBadgeCode : '', css: selectedAcsBadgeTypeID() == plateBadgeTypeID ? 'formInputDisabled' : 'formInput'" />
                            <img src="img/swipe-card.png" id="imgReadCard" style="width:9%; margin-left:1%; vertical-align:middle" />
                        </td>
                    
                    <%--<td  style="display:flex; padding-top: 14px; width: fit-content;">--%>
                        <td class="formLabel cell_label" name="trBadgeCode2">§§TBL/CODE_LF</td>
                        <td class="cell" >
                            <input id="txtAcsBadgeCode2" name="trBadgeCode2" class="formInput form_acsPerson"  style="width: 100%;" type="text" data-bind="value: selected() ? selected().AcsBadgeCode2 : ''" />
                        </td>
                    <%--</td>--%>
                    
                    </tr>
                  
                     <tr>
                         
                        <td class="formLabel cell_label">§§TBL/TYPE*</td>
                        <td class="cell">
                            <select id="ddlAcsBadgeType" class="formInput form_acsPerson" data-bind="options: AcsBadgeType, optionsText: 'AcsBadgeTypeName', optionsValue: 'AcsBadgeTypeID', value: selectedAcsBadgeTypeID, optionsCaption: selCaption"></select>
                        </td>
                        <td class="formLabel cell_label">§§TBL/SN *</td>
                        <td class="cell" >
                            <input id="txtAcsBadgeSN" class="formInput form_acsPerson" data-bind="value: selected() ? selected().AcsBadgeSN : ''"/>
                        </td>
                  
                    <%--<td id="trAcsBadgeClassification" style="display:flex; padding-top: 14px; width: fit-content; " >--%>
                        <td class="formLabel cell_label" name="trAcsBadgeClassification"  >§§TBL/CLASS</td>
                        <td class="cell" >
                            <select id="ddlAcsBadgeClassification" name="trAcsBadgeClassification" style="width: 100%" class="formInput form_acsPerson" data-bind="options: allAcsBadgeClassification, optionsText: 'AcsBadgeClassificationName', optionsValue: 'AcsBadgeClassificationID', value: selectedAcsBadgeClassificationID, optionsCaption: selCaption"></select>
                        </td>
                    <%--</td>--%>
                    </tr>
                  
                        <tr></tr>
                </table>
               <p style="color:white">§§TBL/OBLIG</p>
                <%--<input type="button" class="formButton" id="btnNew" value="§§BTN/NEW" style="width: 10vw; visibility: hidden" onclick="btnOnNew();" />--%>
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
    <div class="modal fade" id="modalCsv" role="dialog">
        <div class="modal-dialog">
        
          <!-- Modal content-->
          <div class="modal-content">
            <div class="modal-body" >
              <h3  style="color: white" >§§MSG/CSV</h3>
                 <input type="file" style="color: white;" id="dealCsv" accept=".csv"/>
            </div>
            <div class="modal-footer">
              <button type="button" id="btnSendCsv" class="btn btn-default">§§BTN/CSV_SEND</button>
            </div>
          </div>
      
        </div>
    </div>

        <div class="modal fade" id="loading" role="dialog">
        <div class="modal-dialog">
        
          <!-- Modal content-->
          <div class="modal-content">
            <div class="modal-body" >
              <h3  style="color: white; text-align:center">CARICAMENTO IN CORSO</h3>
                <div id="circularG" style="margin: auto;">
                  <div id="circularG_1" class="circularG"></div>
                  <div id="circularG_2" class="circularG"></div>
                  <div id="circularG_3" class="circularG"></div>
                  <div id="circularG_4" class="circularG"></div>
                  <div id="circularG_5" class="circularG"></div>
                  <div id="circularG_6" class="circularG"></div>
                  <div id="circularG_7" class="circularG"></div>
                  <div id="circularG_8" class="circularG"></div>
                </div>
            </div>
            
          </div>
      
        </div>
    </div>
    <script type="text/javascript"> var importEnable ="<%=ImportEnable%>"; </script>
    <script id="paging-control" type="text/html"></script>

    <% #if DEBUG %>
    <script type="text/javascript" src="js/pages/accessControlKey.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
    <script type="text/javascript" src="dist/pages/accessControlKey.min.js?v=<%=Application["Version"].ToString()%>"></script>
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
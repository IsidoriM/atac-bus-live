<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="AccessControlArea.aspx.cs" Inherits="Landscape.Web.AccessControlArea" %>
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
            <td class="LabelBig" colspan="2" style="text-align: center;">§§TBL/TITLE</td>
        </tr>

        <tr style="text-align: center">
            <td style="vertical-align: top; height: 55%;">
                <div id="divEmpty" class="formLabel" style="visibility: collapse; position: absolute;">&nbsp;§§MSG/EMPTY</div>
                <table id="tblData" class="dataTable" style="width: 98%; min-width: 20vw; margin: 0 auto; vertical-align: top;">
                    <thead>
                        <tr>
                            <th onclick="onSearchAcsAreaID()">§§TBL/ID&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchTextAcsAreaID_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTextAcsAreaID');" src="img/closeRed.png"/>
                            </th>
                            <th onclick="onSearchAcsAreaName()">§§TBL/NAME&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchTextAcsAreaName_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTextAcsAreaName');" src="img/closeRed.png"/>
                            </th>
                            <th onclick="onSearchAcsAreaLocationName()">§§TBL/LOCATION&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchTextAcsAreaLocationName_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTextAcsAreaLocationName');" src="img/closeRed.png"/>
                            </th>
                            <th onclick="onSearchAcsAreaIsOutside()">§§TBL/OUTSIDE&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchBoolAcsAreaIsOutside_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchBoolAcsAreaIsOutside');" src="img/closeRed.png"/>
                            </th>
                        </tr>
                    </thead>
                    <tbody data-bind="foreach: page">
                        <tr style="line-height: 2vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">
                            <td style="width: 6vw" data-bind="text: AcsAreaID"></td>
                            <td style="width: 12vw" data-bind="text: AcsAreaName"></td>
                            <td data-bind="text: AcsAreaLocationName"></td>
                            <td data-bind="text: AcsAreaIsOutside? '§§BOOL/TRUE' : '§§BOOL/FALSE' "></td>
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
                </table>
            </td>
            </tr>
            <tr>
            <td >
                <table border="0" class="formTable table_orizontal">
                    <tr>
                     
                            <td class="formLabel cell_label">§§TBL/NAME</td>
                        <td class="cell">
                            <input id="txtAcsAreaName" class="formInput" style="width: 100%" type="text" data-bind="value: selected() ? selected().AcsAreaName : ''" /></td>
                 
                   
                            <td class="formLabel cell_label">§§TBL/DESCR</td>
                        <td class="cell">
                            <input id="txtAcsAreaDescription" class="formInput" style="width: 100%" type="text" data-bind="value: selected() ? selected().AcsAreaDescription : ''" /></td>
                 
                   
                    
                
                      
                    </tr>
                    <tr>
                         <td class="formLabel cell_label">§§TBL/LOCATION*</td>
                        <td class="cell">
                            <select id="ddlAcsAreaLocation" class="formInput" style="width:90%" data-bind="options: AcsLocation, optionsText: 'LocationName', optionsValue: 'LocationID', value: selected() ? selected().AcsLocationID : 0, optionsCaption: selCaption"></select>
                            <%--<input type="button" class="formButton" style="width:10%" value=">>" />--%>
                            
                        </td>
                        <td class="formLabel cell_label">§§TBL/OUTSIDE</td>
                        <td colspan="3" id="td_chkIsOutside" class="cell"><input type="checkbox" id="chkIsOutside" /> </td>
                   
                    </tr>
                  <%--  <tr>
                        <td colspan="2" style="text-align: center;">
                            <input type="button" class="formButton" id="btnConfirm" value="§§BTN/CREATE" onclick="btnOnConfirm();" />
                            &nbsp;
                            <input type="button" class="formButtonDisabled" id="btnDelete" value="§§BTN/DEL" onclick="btnOnDelete();" />
                        </td>
                    </tr>--%>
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
        <%--<tr style="vertical-align: bottom; text-align: center">
            <td id="tdPaging">
                <!--ko paging-control: { pageIndex: pageIndex, itemCount: itemCount, perPage: perPage }-->
                <!--/ko-->
            </td>
        </tr>--%>
    </table>
<script id="paging-control" type="text/html"></script>

     <% #if DEBUG %>
    <script type="text/javascript" src="js/pages/accessControlArea.js?v=<%=Application["Version"].ToString()%>">
      
        
    </script>
    <% #else %>
    <script type="text/javascript" src="dist/pages/accessControlArea.min.js?v=<%=Application["Version"].ToString()%>">
      
    </script>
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

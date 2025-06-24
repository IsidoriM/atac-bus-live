<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="AccessControlCompany.aspx.cs" Inherits="Landscape.Web.AccessControlCompany" %>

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

    <table id="tblPaging" border="0" class="tblPaging-table-test">

        <tr style="text-align: center">
             <td class="LabelBig" colspan="2" style="top: 0px; position: relative; width: 95%; height: 100px; max-height: 150px;">§§TBL/TITLE
             </td>
        </tr>

        <tr style="text-align: center">
            <td class="tdParent-tblData-table-test">
                <div id="divEmpty" class="formLabel" style="visibility: collapse; position: absolute;">&nbsp;§§MSG/EMPTY</div>
               
                <table id="tblData" class="table-test table-tblData-table-test" style="display:flow;">
                    <thead class="tabel-test-thead">
                        <tr>
                            <th  id="company-id"  onclick="onSearchAcsCompanyID(this,'§§TBL/ID')"  class="scrollable-col company-id"  style="width:30%;">
                                <span class="rounded"></span>
                                §§TBL/ID&ensp;                            
                            </th>
                            <th  id="company-name"  onclick="onSearchAcsCompanyName(this,'§§TBL/NAME')"  class="scrollable-col company-name"  style="width:50%;">
                                <span class="rounded"></span>
                                §§TBL/NAME&ensp;
                            </th>
                            <th  id="company-desc"  onclick="onSearchAcsCompanyDescription(this,'§§TBL/DESC')" class="scrollable-col company-desc" style="width:60%;">
                                <span class="rounded"></span>
                                §§TBL/DESC&ensp;
                            </th>
                            
                        </tr>
                    </thead>
                    <tbody data-bind="foreach: page"  style="top: 3px; position: relative;"> 
                        <tr style="line-height: 2vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">
                            <td class="scrollable-col company-id" style="width: 6vw" data-bind="text: AcsCompanyID"></td>
                            <td class="scrollable-col company-name" style="width: 15vw" data-bind="text: AcsCompanyName"></td>
                            <td class="scrollable-col company-desc" style="width: 15vw" data-bind="text: AcsCompanyDescription"></td>
                            
                        </tr>
                    </tbody>
                </table>
                
                <%--  <table class="dataTable" style="width: 98%; min-width: 20vw; margin: 0 auto; vertical-align: top;margin-top: 3px;">
              <table class="dataTable" style="width: 98%; min-width: 20vw; margin: 0 auto; vertical-align: top;">
                    <thead>
                        <tr>
                            <th>
                                <div id="divTotale" style="visibility: collapse">&nbsp;§§MSG/TOTAL_GRID&nbsp;:&nbsp; <div id="numRecTotale" style="display:inline; margin-bottom: 5px"></div> </div>
                            </th>
                        </tr>
                    </thead>
                </table>-- %>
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
                </table>
                    --%>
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
            <tr style="text-align: center; display: table-cell; vertical-align: bottom; padding: 30px;">
            <td style="vertical-align: top; display: inline-block;">
                <table border="0" class="formTable table_orizontal" style="padding: 10px; border: 3px solid white; border-radius: 6px;">
                    <tr >

                        <td class="formLabel cell_label" data-bind="  ">§§TBL/NAME *</td>
                        <td class="cell">
                            <input id="txtAcsCompanyName" class="formInput" style="width: 100%; " type="text" data-bind="value: selected() ? selected().AcsCompanyName : ''" /></td>
                 
                        <td class="formLabel cell_label">§§TBL/DESC</td>
                        <td class="cell">
                            <input id="txtAcsCompanyDescription" class="formInput" style="width: 100%" type="text" data-bind="value: selected() ? selected().AcsCompanyDescription : ''" /></td>
                    </tr>
                    
                    
<%--                    <tr>
                        <td colspan="2" style="text-align: center;">
                            <input type="button" class="formButton" id="btnConfirm" value="§§BTN/CREATE" onclick="btnOnConfirm();" />
                            &nbsp;
                            <input type="button" class="formButtonDisabled" id="btnDelete" value="§§BTN/DEL" onclick="btnOnDelete();" />
                        </td>
                    </tr>
                </table>
                <br />
                <br />
                <input type="button" class="formButton" id="btnNew" value="§§BTN/NEW" style="width: 10vw; visibility: hidden" onclick="btnOnNew();" />--%>
                     </table>
                    <p style="margin: 3px 5px;position: absolute;color: white">§§TBL/OBLIG</p>

            </td>
        </tr>
      
         <tr>
          <td class="orizontal_tdButton">
                <input type="button" class="formButton orizontal_button" id="btnConfirm" value="§§BTN/CREATE" onclick="btnOnConfirm();" />
                <input type="button" class="formButtonDisabled orizontal_button" id="btnDelete" value="§§BTN/DEL" onclick="btnOnDelete();" />
                <input type="button" class="formButton  orizontal_button" id="btnNew" value="§§BTN/NEW" style=" visibility: hidden; " onclick="btnOnNew();"/>
            </td>
        </tr>
    </table>

    <script id="paging-control" type="text/html"></script>

    <% #if DEBUG %>
    <script type="text/javascript" src="js/pages/accessControlCompany.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
    <script type="text/javascript" src="dist/pages/accessControlCompany.min.js?v=<%=Application["Version"].ToString()%>"></script>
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


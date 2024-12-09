<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="AccessControlAssignment.aspx.cs" Inherits="Landscape.Web.AccessControlAssignment" %>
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
        .aAcsImp {
            color: lightgray;
            cursor: pointer;
            text-decoration: underline;
        }

        .aAcsImp:visited {
            color: lightgray !important;
            text-decoration: underline;
        }

        .aAcsImp:hover {
            color: white;
            text-decoration: underline;
        }

        .aAcsImp:active {
            color: lightgray !important;
            text-decoration: underline;
        }

         .aAcsImp:focus {
            color: lightgray !important;
            text-decoration: underline;
        }
    </style>

    <table id="tblPaging" border="0" style="top: 0; position: relative; width: 95%; height: 100%; display: none;" data-bind="visible: true">

        <tr style="text-align: center;height: 10%;">
            <td class="LabelBig" colspan="2" style="text-align: center;">§§TBL/TITLE</td>
        </tr>

        <tr style="text-align: center">
            <td style="vertical-align: top; height: 32vw;">
                <div id="divEmpty" class="formLabel" style="visibility: collapse; position: absolute;">&nbsp;§§MSG/EMPTY</div>
                <table id="tblData" class="dataTable" style="width: 98%; min-width: 20vw; margin: 0 auto; vertical-align: top;">
                    <thead>
                        <tr>     <th onclick="onSearchAcsUserLastName()">§§TBL/LASTNAME&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchTextAcsUserLastName_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTextAcsUserLastName');" src="img/closeRed.png"/>
                            </th>
                            <th onclick="onSearchAcsUserName()">§§TBL/NAME&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchTextAcsUserName_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTextAcsUserName');" src="img/closeRed.png"/>
                            </th>
                       
                            <th onclick="onSearchUserFiscalCode()">§§TBL/FISCAL_CODE&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchTextAcsUserFiscalCode_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTextAcsUserFiscalCode');" src="img/closeRed.png"/>
                            </th>
                             <th onclick="onSearchAcsUserTenantID()"  >§§TBL/TENANT_USER&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchAcsUserTenant_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchAcsUserTenantID');" src="img/closeRed.png"/>
                            
                             </th>
                            <th onclick="onSearchAcsBadgeSN()"  >§§TBL/BADGE_SN&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchTextAcsBadgeSN_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTextAcsBadgeSN');" src="img/closeRed.png"/>
                            </th>
                             <th onclick="onSearchAcsBadgeCode()"  >§§TBL/BADGE_CODE&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchTextAcsBadgeCode_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTextAcsBadgeCode');" src="img/closeRed.png"/>
                            
                             </th>
                              <th onclick="onSearchAcsBadgeTenantID()"  >§§TBL/TENANT_BADGE&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchAcsBadgeTenant_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchAcsBadgeTenantID');" src="img/closeRed.png"/>
                            
                             </th>
                            
                            
                        </tr>
                    </thead>
                     <tbody data-bind="foreach: page">
                        <tr style="line-height: 2vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">
                            <td ondblclick="ondblclickUser()" style="width: 9vw" data-bind="text: AcsUserLastName"></td>
                            <td ondblclick="ondblclickUser()" style="width: 9vw" data-bind="text: AcsUserName"></td>
                            <td ondblclick="ondblclickUser()" style="width: 10vw" data-bind="text: AcsUserFiscalCode"></td>
                            <td ondblclick="ondblclickUser()" style="width: 8vw" data-bind="text: AcsUserTenantName"></td>
                            <td ondblclick="ondblclickKey()" style="width: 8vw" data-bind="text: AcsBadgeSN"></td>
                            <td ondblclick="ondblclickKey()" style="width: 9vw" data-bind="text: AcsBadgeCode"></td>
                            <td ondblclick="ondblclickKey()" style="width: 7vw" data-bind="text: AcsBadgeTenantName"></td>
                        </tr>
                    </tbody>
                </table>
               <table class="dataTable" style="width: 98%; min-width: 20vw; margin: 0 auto; vertical-align: top;">
           
                      <thead>
                        <tr>

                            <th>
                               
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

    </table>

    <div style="position:absolute; bottom: 0.5vh; width: 94%; left: 50%; transform: translateX(-50%);">
        <ul class="nav nav-tabs nav-justified" style="width: 100%; min-width: 24vw; margin: 0 auto; vertical-align: top;">
            <li class="active" style="width: 50%; border-left: -5px"><a data-toggle="tab" href="#tabs_AcsUser-Registry" style="text-transform: uppercase;">§§IMPORT/TITLE</a></li>
        </ul>
        <div class="tab-content tab_acsPerson" style="width: 100%; margin: 0 auto; vertical-align: top;">
            <div id="tabs_AcsUser-Registry" class="tab-pane fade in active" style="height:100%; max-width:100%">
                <table border="0" class="formTable tab_acsPerson" style="width:100%; height:8vh; border-spacing:0px; border-collapse:collapse;">
                    <tr>
                        <td class="formLabel" style="text-align:center">
                            §§IMPORT/INFO<br/>§§IMPORT/LINKS
                            <input type="file" id="files" name = "files[]" style="display:none" accept=".xlsx" />
                        </td>
                    </tr>
                </table>
            </div>
        </div>
    </div>

    <script id="paging-control" type="text/html"></script>

    <% #if DEBUG %>
    <script type="text/javascript" src="js/pages/accessControlAssignment.js?v=<%=Application["Version"].ToString()%>"></script>
    <script type="text/javascript" src="js/pages/accessControlAssignmentFileImport.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
    <script type="text/javascript" src="dist/pages/accessControlAssignment.min.js?v=<%=Application["Version"].ToString()%>"></script>
    <script type="text/javascript" src="dist/pages/accessControlAssignmentFileImport.min.js?v=<%=Application["Version"].ToString()%>"></script>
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


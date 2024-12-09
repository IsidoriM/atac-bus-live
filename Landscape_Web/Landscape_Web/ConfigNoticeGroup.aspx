<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="ConfigNoticeGroup.aspx.cs" Inherits="Landscape.Web.ConfigNoticeGroup" %>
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
</asp:Content><asp:Content ID="Content2" ContentPlaceHolderID="Content" runat="server">
      <style>
          
      </style>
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
                            <th onclick="onSearchNotifyGroupID()">§§TBL/ID&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchTextNotifyGroupID_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTextNotifyGroupID');" src="img/closeRed.png"/>
                            </th>
                            <th onclick="onSearchNotifyGroupName()">§§TBL/NAME&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchTextNotifyGroupName_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchTextNotifyGroupName');" src="img/closeRed.png"/>
                            </th>
                         
                        </tr>
                    </thead>
                    <tbody data-bind="foreach: page">
                        <tr style="line-height: 2vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">
                            <td style="width: 6vw" data-bind="text: NotifyGroupID"></td>
                            <td style="width: 12vw" data-bind="text: NotifyGroupName"></td>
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
                <table border="0" style="height:20vh" class="formTable table_orizontal">
                    <tr>
                        <td class="formLabel cell_label" style="width:6vw;">§§TBL/TENANT</td>
                        <td style="max-width: 5vw;" class="cell">
                            <div style=" display: inline-flex; white-space:nowrap;" >
                                <div class="formLabel " style="float: left;font-weight: bold" id="lblTenantName" data-bind="text: currentTenantName()"></div>
                            </div>
                        </td>
                            <td class="formLabel cell_label">§§TBL/NAME</td>
                        <td class="cell">
                            <input id="txtNotifyGroupName" class="formInput" style="width: 100%" type="text" data-bind="value: selected() ? selected().NotifyGroupName : ''" /></td>
                     
                    </tr>
                    <tr rowspan="2">
                        <td style="max-width: 5vw;" class="formLabel cell_label">§§TBL/DESCR</td>
                        <td rowspan="2" class="cell">
                            <input id="txtNotifyGroupDescr" class="formInput" style="width: 100%; height: 50%;" type="text" data-bind="value: selected() ? selected().NotifyGroupDescr : ''" /></td>
                 
                         <td class="formLabel cell_label">§§TBL/USER</td>
                        <td  rowspan="2" colspan="3" id="td_ddlNotifyUserGroup" style="height: 100%" class="cell"></td>
                            <%--<input id="ddlDevice" class="formInput" style="width:80%" />--%>
<%--                            <select multiple="multiple" id="ddlDevice" class="formInput" style="width:80%"><option value="">§§MSG/SELECT_LOCATION</option></select>--%>
                            <%--<input type="button" class="formButton" id="btnAddDevice" value="+" onclick="btnAddDevice(this);" />--%>
                            <%--<select class="chosen" multiple="true" style="width:400px; display:none" id="ddlDevice">

                            </select>--%>
                            
                    </tr>
                  <%--  <tr>
                        <td colspan="2" style="text-align: center;">
                            <input type="button" class="formButton" id="btnConfirm" value="§§BTN/CREATE" onclick="btnOnConfirm();" />
                            &nbsp;
                            <input type="button" class="formButtonDisabled" id="btnDelete" value="§§BTN/DEL" onclick="btnOnDelete();" />
                        </td>
                    </tr>--%>
                </table>
<%--             <p style="color:white">§§TBL/OBLIG</p>--%>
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
    <script type="text/javascript" src="js/pages/configNoticeGroup.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
    <script type="text/javascript" src="dist/pages/configNoticeGroup.min.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #endif %>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentInfo" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="ContentAlarms" runat="server">
      <uc1:NavMenu runat="server" ID="NavMenu" />
      <script type="text/javascript">
        $(document).ready(function () {
            initNotifyMenu();
        });
      </script>
   
</asp:Content>


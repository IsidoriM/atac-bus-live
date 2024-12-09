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
                            <th>§§TBL/ID&nbsp;
                                  </th>
                            <th onclick="onSearchSiteIDSelect()">§§TBL/SITE&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchSelectedSite_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchSiteIDSelect');" src="img/closeRed.png"/>
                            </th>
                         
                            <th onclick="onSearchDeviceIDSelect()">§§TBL/DEVICE&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchDeviceIDSelect_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchDeviceIDSelect');" src="img/closeRed.png"/>
                            </th>
                            <th >§§TBL/ATTRIBUTE&nbsp;
                        
                            </th>
                            <th >§§TBL/ATTRIBUTE_STATE&nbsp;
                            
                            </th>
                            <th >§§TBL/COMMAND&nbsp;
                                </th>
                            <th >§§TBL/DEVICE_COMMAND&nbsp;
                            </th>
                            
                        </tr>
                    </thead>
                    <tbody data-bind="foreach: page">
                        <tr style="line-height: 2vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">
                            <td style="width: 6vw" data-bind="text: AlarmCommandsID"></td>
                            <td style="width: 8vw" data-bind="text: SiteName"></td>
                            <td style="width: 12vw" data-bind="text: DeviceName"></td>
                            <td style="width: 8vw"data-bind="text: AttribName"></td>
                            <td style="width: 8vw" data-bind="text: MultiAttribStateName"></td>
                            <td style="width: 8vw"data-bind="text: CommandTypeName"></td>
                            <td style="width: 8vw" data-bind="text: CommandDeviceName"></td>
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
                                      

                                    
                                </div>
                                      </div>
                                        <div id="tdPaging"  style="float:right">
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
                         <td class="formLabel cell_label" >§§TBL/SITE</td>
                          <td class="cell">
                            <select id="ddlAlarmSite" class="formInput form_acsPerson" data-bind="options: sites , optionsText: 'SiteName', optionsValue: 'SiteID', value: selSiteID, optionsCaption: selCaption,valueAllowUnset: true"></select>
                          </td>
                            
                   <td class="formLabel cell_label" >§§TBL/ATTRIBUTE_STATE</td>
                          <td class="cell">
                            <select id="ddlAlarmMultiAttribState" class="formInput form_acsPerson" data-bind="options: filteredMultiAttribStates , optionsText: 'MultiAttribStateName', optionsValue: 'MultiAttribStateID', value: selMultiAttribStateID ,optionsCaption: selCaption,valueAllowUnset: true,"></select>
                          </td>
             
                          <td class="formLabel cell_label">§§TBL/TEXT_BUTTON</td>
                        <td class="cell"  colspan="4">
                            <input id="txtCommandButtonText" class="formInput form_acsPerson" data-bind="value: selected() ? selected().CommandButtonText : ''"/>
                        </td>
                    
                    </tr>
                  
                     <tr>
                         <td class="formLabel cell_label" >§§TBL/DEVICE</td>
                          <td class="cell">
                            <select id="ddlAlarmDevice" class="formInput form_acsPerson" data-bind="options: filteredDevices , optionsText: 'DeviceName', optionsValue: 'DeviceID', value: selDeviceID, optionsCaption: selCaption, valueAllowUnset: true,"></select>
                          </td>
                            
                                     
                        <td class="formLabel cell_label">§§TBL/COMMAND</td>
                        <td class="cell">
                            <select id="ddlAlarmCommandsType" class="formInput form_acsPerson" data-bind="options: commandsType, optionsText: 'CommandTypeName', optionsValue: 'CommandTypeID',  optionsCaption: selCaption"></select>
                        </td>
                         
                             <td class="formLabel cell_label">§§TBL/TEXT_INFO</td>
                        <td class="cell" style="width:20%">
                            <input id="txtCommandInfoText" class="formInput form_acsPerson" data-bind="value: selected() ? selected().CommandInfoText : ''"/>
                        </td>
                    </tr >
                        <tr >
                        <td class="formLabel cell_label" >§§TBL/ATTRIBUTE</td>
                          <td class="cell">
                            <select id="ddlAlarmAttrib" class="formInput form_acsPerson" data-bind="options: attribs , optionsText: 'AttribName', optionsValue: 'AttribID', value: selAttribID, optionsCaption: selCaption, valueAllowUnset: true,"></select>
                          </td>
                        <td class="formLabel cell_label" >§§TBL/DEVICE_COMMAND</td>
                          <td class="cell">
                            <select id="ddlAlarmCommandDevice" class="formInput form_acsPerson" data-bind="options: filteredDevices , optionsText: 'DeviceName', optionsValue: 'DeviceID',  optionsCaption: selCaption, valueAllowUnset: true,"></select>
                          </td>
                   
                        <td class="formLabel cell_label">§§TBL/TEXT_CONFIRM</td>
                        <td class="cell"  colspan="4">
                            <input id="txtCommandConfirmText" class="formInput form_acsPerson" data-bind="value: selected() ? selected().CommandConfirmText : ''"/>
                        </td>
                     </tr>
                    <tr>
                         
            
                    <%--</td>--%>
                    </tr>
                  
                </table>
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
   
    <script id="paging-control" type="text/html"></script>

    <% #if DEBUG %>
    <script type="text/javascript" src="js/pages/configAlarmCommands.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
    <script type="text/javascript" src="dist/pages/configAlarmCommands.min.js?v=<%=Application["Version"].ToString()%>"></script>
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
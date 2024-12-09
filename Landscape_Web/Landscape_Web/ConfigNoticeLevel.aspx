<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="ConfigNoticeLevel.aspx.cs" Inherits="Landscape.Web.ConfigNoticeLevel" %>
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
            <img src="img/LandscapeLogo.png"  />
        </a>

        <ul id="tblLeft" class="sidebar-menu" data-widget="tree">
                
        </ul>
    </section>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="Content" runat="server">

    <style>
        
    .actionlabel{
        font-size: 12px;
        border-radius: 3px;
        padding: 3px 6px;
        margin: auto;
        float: left;
/*        line-height: initial !important*/
    }

    .actionInput {
        position: relative;
        top: 3px;
    }

    .chosen-container-multi .chosen-choices {
            height: 7vh;
     }

    /*.chosen-container-multi .chosen-choices*/
    </style>

    <table id="tblLevels" border="0" style="top:0; position:relative; width:100%; height:100%; display:none;" data-bind="visible: true, click: $root.paging.selectGroup">

        <tr style="text-align:center">
            <td class="LabelBig" colspan="2" style="text-align:center;">§§TBL/TITLE</td>
        </tr>
        
        <tr style="text-align:center">
            <td style="vertical-align:top;height:32vw;">
                 <div id="divEmpty" class="formLabel" style="visibility:collapse; position:absolute;">&nbsp;§§MSG/EMPTY</div>
                 <table id="tblData" class="dataTable" style="width:50%; min-width:18vw; margin: 0 auto;vertical-align:top;">
                    <thead>
                        <tr>
                            <th>ID</th>
                            <th>Nome&nbsp;</th>
                        </tr>
                    </thead>
                    <tbody data-bind="foreach: page">          
                        <tr style="line-height:2vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">
                            <td style="width:3vw" data-bind="text: NotifyLevelID"></td>
                            <td style="width:8vw" data-bind="text: NotifyLevelName"></td>
                        </tr>
                    </tbody>
                </table>
            </td>
            <td style="vertical-align: top; display: inline-block;">
                <div id="divConfig" class="tabbed" style="width:53vw;">
                    <input name="tabbed" id="tabConfig" type="radio" checked="checked" />
                    <section id="secConfig">
                        <h1>
                            <label for="tabConfig" data-bind="text: selected() ? selected().NotifyLevelName : '§§TBL/NEW_LEVEL'"></label>
                        </h1>
                        <div style="height:70vh; text-align:center">
                            <table border="0" style="height:100%; width:100%">
                                <tr>
                                    <td class="formLabel" style="text-align:center">Tenant:<b> <!-- ko text: selected() ? selected().TenantName : currentTenantName() --><!-- /ko --></b></td>
                                </tr>
                                <tr>
                                    <td class="formLabel" style="text-align:left">§§TBL/NAME<br />
                                        <input id="txtNotifyLevelName"  class="formInput"  style="width:100%; text-align:left" type="text" data-bind="value: selected() ? selected().NotifyLevelName : ''" />
                                    </td>
                                </tr>
                                <tr>
                                    <td class="formLabel" style="text-align:left">§§TBL/DESCR<br />
                                        <textarea  id="txtNotifyLevelDescr" rows="1" style="width:100%; text-align:left" class="formInput"  data-bind="value: selected() ? selected().NotifyLevelDescr : ''"></textarea>
                                    </td>
                                </tr>
                                  <tr>
                                    <td class="formLabel" style="text-align:left">§§TBL/LOCATIONS<br />
                                        <select data-bind="chosen: $root.paging.locations, optionsText: $root.paging.LocationFullName, optionsValue: 'LocationID', chosenSelectedOptions: $root.paging.levelLocations"  class="chosen drop_down" multiple="true" id="ddlLocations" data-placeholder="§§MSG/NO_GROUPS"></select>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="formLabel" style="text-align:left; vertical-align:top">§§TBL/NOTIFY<br/>
                                        <div style="overflow-y:auto; overflow-x:hidden; height:30vh">
                                            <div id="divGroupEmpty" class="formLabel" style="width:100%; text-align:center; opacity:0.5" data-bind="visible: !groups().length">&nbsp;§§MSG/EMPTY</div>
                                            <table id="tblGroups" class="dataTable" style="margin: 0 auto; vertical-align: bottom;" data-bind="visible: groups().length">
                                            <thead>
                                                <tr>
                                                    <th>§§GROUP/GROUP_NAME</th>
                                                    <th>&nbsp;§§GROUP/ACTIONS</th>
                                                    <th></th>
                                                </tr>
                                            </thead>
                                            <tbody data-bind="foreach: groups">
                                                <tr style="font-size: 10vw; line-height: 3vh !important" data-bind="click: $root.paging.selectGroup, clickBubble: false, css: { dataTableSelectedRow: $root.paging.selectedGroup() === $data }">
                                                    <!-- ko if: $root.paging.selectedGroup() != $data -->
                                                    <td data-bind="text: $root.paging.groupName($data)" style="width:18vw"></td>
                                                    <td data-bind="text: $root.paging.actionNames($data)"></td>
                                                    <td></td>
                                                    <!-- /ko -->
                                                    <!-- ko if: $root.paging.selectedGroup() == $data -->
                                                    <td style="width:18vw">
                                                        <select id="ddlNotifyGroup" class="formInput" style="text-align-last:left" data-bind="options: $root.paging.notifyGroups, optionsText: 'NotifyGroupName', optionsValue: 'NotifyGroupID', value: $data.NotifyGroupID, optionsCaption: selCaption"></select>
                                                    </td>
                                                    <td>
                                                         <div data-bind="foreach: GroupActions">
                                                            <label class="actionlabel">
                                                                <input class="actionInput" name="chkAction" type="checkbox" data-bind="checked: ActionChecked, attr: { id: 'chkAction' + NotifyActionID }" />
                                                                <!-- ko text: NotifyActionName --><!-- /ko -->
                                                            </label>
                                                          </div>
                                                    </td>
                                                    <td style="text-align: right">
                                                        <img src="img/delete.png" data-bind="click: $root.paging.onDelGroup, clickBubble: false"  title="§§BTN/DEL" class="imgDeleteAction" />
                                                        <%--<img src="img/confirm.png" data-bind="click: $root.paging.onGroupConfirm, clickBubble: false"  title="§§BTN/CONFIRM" class="imgConfirmAction" />--%>
                                                    </td>
                                                    <!-- /ko -->
                                                </tr>
                                            </tbody>
                                                    </table>
                                        </div>
                                        <span style="cursor: default; font-size: 1.5vw; float: right; color:white" title="§§BTN/ADD" onclick="addGroup();">+&nbsp</span>
                                    </td>
                                </tr>
                                
                                <tr>
                                    <td>
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr data-bind="visible: _vars.RoleID == adminRoleID">
                                    <td colspan="2" style="text-align:center;">
                                        <input type="button" class="formButton" id="btnConfirm" value="Crea" onclick="btnOnConfirm();"/>
                                        <input type="button" class="formButtonDisabled" id="btnDelete" value="§§BTN/DEL" onclick="btnOnDelete();"/>
                                        <input data-bind="visible: _vars.RoleID == adminRoleID" type="button" class="formButton" id="btnNew" value="§§BTN/NEW" style="visibility:hidden" onclick="btnOnNew();"/>
                                    </td>
                                </tr>
                            </table>
                        </div>
                        
                    </section>
                </div>
            </td>
        </tr>
        <tr style="vertical-align:bottom; text-align:center">
            <td id="tdPaging">
                <!--ko paging-control: { pageIndex: pageIndex, itemCount: itemCount, perPage: perPage }--><!--/ko-->
            </td>
        </tr>
    </table>

    <script id="paging-control" type="text/html"></script>
  
     <% #if DEBUG %>
        <script type="text/javascript" src="js/pages/configNoticeLevel.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
        <script type="text/javascript" src="dist/pages/configNoticeLevel.min.js?v=<%=Application["Version"].ToString()%>"></script>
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

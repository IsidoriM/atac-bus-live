<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="ConfigRule.aspx.cs" Inherits="Landscape.Web.ConfigRule" %>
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

    <table id="tblRule" border="0" style="top:0; position:relative; width:100%; height:100%; display:none" data-bind="visible: true">

        <tr style="text-align:center">
            <td class="LabelBig" colspan="2" style="text-align:center;">§§TBL/TITLE</td>
        </tr>
        
        <tr style="text-align:center;" >
            <td data-bind="with: paging" style="vertical-align:top;height:32vw;">
                 <div id="divEmpty" class="formLabel" style="visibility:collapse; position:absolute;">&nbsp;§§MSG/EMPTY</div>
                 <table id="tblData" class="dataTable" style="width:98%; min-width:20vw; margin: 0 auto;vertical-align:top;">
                    <thead>
                        <tr>
                            <th>§§TBL/ID</th>
                            <th onclick="onSearch()">§§TBL/NAME&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchText_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchText');" src="img/closeRed.png"/>
                            </th>
                             <th onclick="onSiteSearch()">§§TBL/SITE&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchSiteText_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchSiteText');" src="img/closeRed.png"/>
                            </th>
                        </tr>
                    </thead>
                    <tbody data-bind="foreach: page">          
                        <tr style="line-height:2vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">
                            <td style="width:3vw" data-bind="text: RuleID"></td>
                            <td style="width:15vw" data-bind="text: RuleName"></td>
                            <td style="width:8vw" data-bind="text: SiteName"></td>
                        </tr>
                    </tbody>
                </table>
            </td>
            <td style="vertical-align: top; display: inline-block;">
                <table border="0" class="formTable">
                    <tr>
                        <td style="text-align:center;vertical-align:top;height:1%">
                            <table border="0" class="formTable" style="margin-top:1vw;">
                                <tr>
                                    <td class="formLabel" style="vertical-align:bottom">§§TBL/NAME&nbsp;
                                        <input id="txtRuleName"  class="formInput" style="width:12vw" type="text" data-bind="value: selected() ? selected().RuleName : ''" />
                                        &nbsp;&nbsp;§§TBL/SITE
                                        <select id="ddlSiteID" class="formInput " data-bind="options: Site, optionsText: 'SiteName', optionsValue: 'SiteID', value: selectedSiteID, optionsCaption: selCaption"></select>
                                        &nbsp;&nbsp;§§TBL/ENABLE
                                        <input id="chkRuleEnabled" style="bottom:-5px;position:relative" class="formCheckbox" type="checkbox" data-bind="checked: selected() ? selected().RuleEnabled : 0"/>
                                        &nbsp;&nbsp;
                                        <input type="button" class="formButton" id="btnConfirm" value="§§BTN/CREATE" onclick="btnOnConfirm();"/>
                                        &nbsp;
                                        <input type="button" class="formButtonDisabled" id="btnDelete" value="§§BTN/DEL" onclick="btnOnDelete();"/>
                                        &nbsp;
                                        <input type="button" class="formButtonDisabled" id="btnNew" value="§§BTN/NEW" onclick="btnOnNew();"/>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr style="height:1.5vw;">
                        <td></td>
                    </tr>
                    <tr> 
                        <td style="vertical-align:top">
                            <div style="height:17vw;" data-bind="if: $root.condition.conditions().length > 0">
                                <table id="conditionTable" border="0" class="dataTable" style="width:99%; margin: 0 auto;">
                                    <thead>
                                    <tr style="background-color:#092f56">
                                        <td colspan="2">
                                            <span class="LabelTableHeader">§§TBL/CONDITIONS</span>
                                        </td>
                                        <td class="formLabel" colspan="4" style="text-align:right;vertical-align:bottom; color:white">
                                            <div style="position:relative; bottom:2px; display:inline">§§TBL/OR</div>
                                            <input id="chkRuleIsOR"  name="optRuleIsOR" type="radio" data-bind="checked: selected() ? selected().RuleIsOR : false, checkedValue: true"/> 
                                            &nbsp;&nbsp;&nbsp;
                                            <div style="position:relative; bottom:2px; display:inline">§§TBL/AND</div>
                                            <input id="chkRuleIsAND" name="optRuleIsOR" type="radio"  data-bind="checked: selected() ? selected().RuleIsOR : false, checkedValue: false"/>
                                            &nbsp;
                                        </td>
                                    </tr>  
                                    <tr>
                                        <th>§§TBL/ID</th>
                                        <th>§§TBL/DEV</th>
                                        <th>§§TBL/ATTR</th>
                                        <th>§§TBL/CONDITION</th>
                                        <th>§§TBL/VALUE</th>
                                        <th>§§TBL/EDIT</th>
                                    </tr>
                                </thead>
                                    <tbody data-bind="with: condition">
                                    <!-- ko foreach: conditions -->
                                    <tr style="line-height:1.5vw" data-bind="click: $root.condition.select.bind($data, $index()), attr: { id: 'trCondition' + RuleConditionID() }">
                                        <td style="width:3vw"><span  data-bind="text: RuleConditionID() > 0 ? RuleConditionID : '+', attr: { id: 'divRuleConditionID' + RuleConditionID() }"/></td>
                                        <td style="width:9vw">
                                            <select name="ddlRuleConditionDeviceID" class="formInput selectLimit" data-bind="attr: { id: 'ddlRuleConditionDeviceID' + RuleConditionID() }, options: $root.paging.Device, optionsText: 'DeviceName', optionsValue: 'DeviceID', value: RuleConditionDeviceID, optionsCaption: selCaption"></select>
                                        </td>
                                        <td style="width:8vw" data-bind="if: RuleConditionDeviceID()">
                                            <select name="ddlRuleConditionAttribID"  class="formInput selectLimit" data-bind="attr: { id: 'ddlRuleConditionAttribID' + RuleConditionID() }, options: $root.condition.AttribByDeviceID(RuleConditionDeviceID()), optionsText: 'AttribName', optionsValue: 'AttribID', value: RuleConditionAttribID, optionsCaption: selCaption"></select>
                                        </td>
                                        <td style="width:8vw" data-bind="if: (RuleConditionDeviceID() && RuleConditionAttribID())">
                                            <select name="ddlRuleConditionRuleConditionTypeID" class="formInput selectLimit" data-bind="attr: { id: 'ddlRuleConditionRuleConditionTypeID' + RuleConditionID() }, options: $root.condition.RuleConditionTypeByAttribID(RuleConditionAttribID()), optionsText: 'RuleConditionTypeName', optionsValue: 'RuleConditionTypeID', value: RuleConditionRuleConditionTypeID, optionsCaption: selCaption"></select>
                                        </td>
                                        <td style="width:7vw" data-bind="if: (RuleConditionDeviceID() && RuleConditionAttribID() && RuleConditionRuleConditionTypeID())">
                                            <div data-bind="if: $root.condition.DataTypeID(RuleConditionAttribID()) == 5">
                                                <select name="ddlRuleConditionMultiAttribStateID" class="formInput selectLimit" data-bind="attr: { id: 'ddlRuleConditionMultiAttribStateID' + RuleConditionID() }, options: $root.condition.MultiAttribStateByAttribID(RuleConditionAttribID()), optionsText: 'MultiAttribStateName', optionsValue: 'MultiAttribStateID', value: RuleConditionMultiAttribStateID, optionsCaption: selCaption"></select>
                                            </div>
                                            <div data-bind="if: $root.condition.DataTypeID(RuleConditionAttribID()) == 3">
                                                <input type="text" name="txtRuleConditionVarcharValue" style="width:5vw"  class="formInput" data-bind="attr: { id: 'txtRuleConditionVarcharValue' + RuleConditionID() }, value: RuleConditionVarcharValue"/>
                                            </div>
                                            <div data-bind="if: RuleConditionRuleConditionTypeID() == 3 || RuleConditionRuleConditionTypeID() == 4">
                                                <input type="text" name="txtRuleConditionIntValue" style="width:5vw"  class="formInput" data-bind="attr: { id: 'txtRuleConditionIntValue' + RuleConditionID() }, value: RuleConditionIntValue"/>
                                            </div>
                                            <div data-bind="if: RuleConditionRuleConditionTypeID() == 5 || RuleConditionRuleConditionTypeID() == 6">
                                                <input type="text" name="txtRuleConditionIntMin" style="width:3vw" title="minimo" class="formInput" data-bind="attr: { id: 'txtRuleConditionIntMin' + RuleConditionID() }, value: RuleConditionIntMin"/>
                                                &nbsp;
                                                <input type="text" name="txtRuleConditionIntMax" style="width:3vw" title="massimo" class="formInput" data-bind="attr: { id: 'txtRuleConditionIntMax' + RuleConditionID() }, value: RuleConditionIntMax"/>
                                            </div>
                                            <div data-bind="if: RuleConditionRuleConditionTypeID() == 7 || RuleConditionRuleConditionTypeID() == 8">
                                                <input type="text" name="txtRuleConditionDecimalValue" style="width:5vw"  class="formInput" data-bind="attr: { id: 'txtRuleConditionDecimalValue' + RuleConditionID() }, value: RuleConditionDecimalValue"/>
                                            </div>
                                            <div data-bind="if: RuleConditionRuleConditionTypeID() == 9 || RuleConditionRuleConditionTypeID() == 10">
                                                <input type="text" name="txtRuleConditionDecimalMin" style="width:3vw" title="minimo" class="formInput" data-bind="attr: { id: 'txtRuleConditionDecimalMin' + RuleConditionID() }, value: RuleConditionDecimalMin"/>
                                                &nbsp;
                                                <input type="text" name="txtRuleConditionDecimalMax" style="width:3vw"  title="massimo" class="formInput" data-bind="attr: { id: 'txtRuleConditionDecimalMax' + RuleConditionID() }, value: RuleConditionDecimalMax"/>
                                            </div>
                                        </td>
                                        <td>
                                            <img src="img/confirm.png" style="display: inline-block; visibility:collapse" data-bind="attr: { id: 'imgAddCondition' + RuleConditionID() }" title="§§BTN/CONFIRM" class="imgAddCondition"  />
                                            <div data-bind="if: RuleConditionID() > 0" style="display: inline-block">
                                                <img src="img/delete.png" data-bind="attr: { id: 'imgDeleteCondition' + RuleConditionID() }" title="Elimina" class="imgDeleteCondition"  />
                                            </div>
                                        </td>
                                    </tr>
                                    <!-- /ko -->
                                </tbody>
                                </table>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td data-bind="with: action" style="vertical-align:top">
                            <div style="height:17vw" data-bind="if: $root.action.actions().length > 0">
                            <table id="actionTable" class="dataTable" style="width:99%; margin: 0 auto;">
                                <thead>
                                    <tr style="background-color:#092f56">
                                        <td colspan="6">
                                            <span class="LabelTableHeader">Azioni</span>
                                        </td>
                                    </tr>
                                    <tr>
                                        <th>§§TBL/ID</th>
                                        <th>§§TBL/ACTION</th>
                                        <th>§§TBL/DEV</th>
                                        <th>§§TBL/SUBJECT</th>
                                        <th>§§TBL/VALUE</th>
                                        <th>§§TBL/EDIT</th>
                                    </tr>
                                </thead>
                                <tbody data-bind="foreach: actions">          
                                    <tr style="line-height:1.5vw" data-bind="click: $root.action.select.bind($data, $index())">
                                        <td style="width:3vw"><span id="divRuleActionID" data-bind="text: RuleActionID() > 0 ? RuleActionID() : '+', attr: { id: 'divRuleActionID' + RuleActionID() }"/></td>
                                        <td style="width:8vw">
                                            <select name="ddlRuleActionRuleActionTypeID" class="formInput selectLimit" data-bind="attr: { id: 'ddlRuleActionRuleActionTypeID' + RuleActionID() }, options: $root.action.ruleActionType, optionsText: 'RuleActionName', optionsValue: 'RuleActionTypeID', value: RuleActionRuleActionTypeID, optionsCaption: selCaption"></select>
                                        </td>
                                        <td style="width:9vw" data-bind="if: RuleActionRuleActionTypeID()">
                                            <select name="ddlRuleActionDeviceID" class="formInput selectLimit" data-bind="attr: { id: 'ddlRuleActionDeviceID' + RuleActionID() }, options: $root.paging.Device, optionsText: 'DeviceName', optionsValue: 'DeviceID', value: RuleActionDeviceID, optionsCaption: selCaption"></select>
                                        </td>
                                        <td style="width:6vw" data-bind="if: (RuleActionRuleActionTypeID() && RuleActionDeviceID)">
                                            <div data-bind="if: RuleActionRuleActionTypeID() == 1">
                                                <select name="ddlRuleActionAttribID"  class="formInput selectLimit" data-bind="attr: { id: 'ddlRuleActionAttribID' + RuleActionID() }, options: $root.condition.AttribByDeviceID(RuleActionDeviceID()), optionsText: 'AttribName', optionsValue: 'AttribID', value: RuleActionAttribID, optionsCaption: selCaption"></select>
                                            </div>

                                            <div data-bind="if: RuleActionRuleActionTypeID() == 2">
                                                <select style="width:8vw" name="ddlRuleActionCommandTypeID" class="formInput selectLimit" data-bind="attr: { id: 'ddlRuleActionCommandTypeID' + RuleActionID() }, options: $root.paging.CommandType, optionsText: 'CommandTypeName', optionsValue: 'CommandTypeID', value: RuleActionCommandTypeID, optionsCaption: selCaption"></select>
                                            </div>
                                        </td>
                                        <td style="width:6vw">
                                            <div data-bind="if: (RuleActionCommandTypeID() && RuleActionRuleActionTypeID() == 2)">
                                                <input type="text" name="txtRuleActionCommandParams" style="width:5vw" title="§§BTN/PARAMS" class="formInput" data-bind="attr: { id: 'txtRuleActionCommandParams' + RuleActionID() }, value: RuleActionCommandParams"/>
                                            </div>
                                            <div data-bind="if: (RuleActionAttribID() && RuleActionRuleActionTypeID() == 1)">
                                                <div data-bind="if: $root.condition.DataTypeID(RuleActionAttribID()) == 5">
                                                    <select name="ddlRuleActionMultiAttribStateID" class="formInput selectLimit" data-bind="attr: { id: 'ddlRuleActionMultiAttribStateID' + RuleActionID() }, options: $root.condition.MultiAttribStateByAttribID(RuleActionAttribID()), optionsText: 'MultiAttribStateName', optionsValue: 'MultiAttribStateID', value: RuleActionMultiAttribStateID, optionsCaption: selCaption"></select>
                                                </div>
                                                <div data-bind="if: $root.condition.DataTypeID(RuleActionAttribID()) == 1">
                                                    <input type="text" name="txtRuleActionValueInteger" style="width:5vw" class="formInput" data-bind="attr: { id: 'txtRuleActionValueInteger' + RuleActionID() }, value: RuleActionValueInteger"/>
                                                </div>
                                                <div data-bind="if: $root.condition.DataTypeID(RuleActionAttribID()) == 2">
                                                    <input type="text" name="txtRuleActionValueDecimal" style="width:5vw" class="formInput" data-bind="attr: { id: 'txtRuleActionValueDecimal' + RuleActionID() }, value: RuleActionValueDecimal"/>
                                                </div>
                                                <div data-bind="if: $root.condition.DataTypeID(RuleActionAttribID()) == 3">
                                                    <input type="text" name="txtRuleActionValueVarchar" style="width:5vw" class="formInput" data-bind="attr: { id: 'txtRuleActionValueVarchar' + RuleActionID() }, value: RuleActionValueVarchar"/>
                                                </div>
                                            </div>
                                        </td>
                                        <td>
                                            <img src="img/confirm.png" style="display: inline-block; visibility:collapse" data-bind="attr: { id: 'imgAddAction' + RuleActionID() }" title="§§BTN/CONFIRM" class="imgAddAction"  />
                                            <div data-bind="if: RuleActionID() > 0" style="display: inline-block">
                                                <img src="img/delete.png" data-bind="attr: { id: 'imgDeleteAction' + RuleActionID() }" title="Elimina" class="imgDeleteAction"  />
                                            </div>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </div>
                    </td>
                    </tr>
                </table>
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
        <script type="text/javascript" src="js/pages/configRule.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
        <script type="text/javascript" src="dist/pages/configRule.min.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #endif %>
    
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentInfo" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="ContentAlarms" runat="server">
    <uc1:NavMenu runat="server" ID="NavMenu" />

    <script type="text/javascript">
        $(document).ready(function () {
            initAnagConfigMenu();
        });
    </script>
</asp:Content>

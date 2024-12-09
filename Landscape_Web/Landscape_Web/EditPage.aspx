<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="EditPage.aspx.cs" Inherits="Landscape.Web.Alarms" %>
<%@ Register Src="~/controls/NavMenu.ascx" TagPrefix="uc1" TagName="NavMenu" %>

<asp:Content ID="Content1" ContentPlaceHolderID="LeftPanel" runat="server">
    <style>
        #tdMainRight, .control-sidebar-bg {
            display:none;
        }
        #tdContent{
           overflow: visible !important;
        }
    </style>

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

    <% #if DEBUG %>
        <script type="text/javascript" src="js/pages/editPage.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
        <script type="text/javascript" src="dist/pages/editPage.min.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #endif %>

    <div id="menuWindow" style="left:60px; top:4.8%; width:12vw; -moz-user-select: none; -webkit-user-select: none;
            -ms-user-select: none; user-select: none; -o-user-select: none; cursor:default; background-color:#677280" class="Window">

        <div class="LabelWindowTitle" style="width:100%;font-size:1.3vw;" onmouseup="pinMenuWindow();">
            §§TOOLS/TITLE
            <img id="imgMenuPin" src="img/pinOn.png" style="float:right;margin-top:0.3vw" />
        </div>
        
        <div id="divMenu" style="margin-top:-1.3vw; visibility:visible">
            <table border="0" id="tblMenu" style="width:100%; border-collapse: separate;" data-bind="visible: true">
                <tr style="height:2vh">
                    <td colspan="3"></td>
                </tr>
                <tr style="text-align:center">
                    <td>
                    </td>
                    <td style="padding-bottom:0.5vw">
                        <img class="toolboxButton" id="tbxSelect" src="img/devicePage/select.png" title="§§TOOLS/SELECT"/>
                    </td>
                    <td>
                    </td>
                </tr>
                <tr style="text-align:center">
                    <td>
                        <img class="toolboxButton" id="tbxCommand" src="img/devicePage/command.png" title="§§TOOLS/COMMAND"/>
                    </td>
                    <td>
                        <img class="toolboxButton" id="tbxImage" src="img/devicePage/image.png" title="§§TOOLS/IMAGE"/>
                    </td>
                    <td>
                        <img class="toolboxButton" id="tbxMarker" src="img/devicePage/marker.png" title="§§TOOLS/MARKER"/>
                    </td>
                </tr>
                <tr style="text-align:center">
                    <td style="padding-top:0.5vw">
                        <img class="toolboxButton" id="tbxLabel" src="img/devicePage/label.png" title="§§TOOLS/LABEL"/>
                    </td>
                    <td style="padding-top:0.5vw">
                        <img class="toolboxButton" id="tbxPanel" src="img/devicePage/panel.png" title="§§TOOLS/PANEL"/>
                    </td>
                    <td style="padding-top:0.5vw">
                        <img class="toolboxButton" id="tbxEvents" src="img/devicePage/events.png" title="§§TOOLS/EVENTS"/>
                    </td>
                </tr>
                <tr style="text-align:center">
                    <td style="padding-top:0.5vw">
                        <img class="toolboxButton" id="tbxGauge" src="img/devicePage/gauge.png" title="§§TOOLS/GAUGE"/>
                    </td>
                    <td style="padding-top:0.5vw">
                        <img class="toolboxButton" id="tbxGauge2" src="img/devicePage/gauge2.png" title="§§TOOLS/GAUGE_FLAT"/>
                    </td>
                    <td style="padding-top:0.5vw">
                        <img class="toolboxButton" id="tbxStats" src="img/devicePage/stats.png" title="§§TOOLS/STATS"/>
                    </td>
                </tr>
                <tr>
                    <td colspan="3">
                        <div id="divAlarmsForm" style="vertical-align:top; height:100%">
                            <table border="0" style="border-collapse:separate; border-spacing:0.5vw; margin-top:1vw">
                            </table>
                        </div>
                    </td>
                </tr>
                 <tr>
                    <td class="formLabel" colspan="3" style="text-align:center">
                        <!-- ko if: $root.page.currentPage() && !$root.page.currentPage().PageLocationID -->
                            <br/>§§TOOLS/TEST<br/>
                            <select class="formInput" id="ddlTestDeviceID" data-bind="options: page.device, optionsText: 'DeviceName', optionsValue: 'DeviceID', optionsCaption: selCaptionOptional"></select>
                        <!-- /ko -->
                         <!-- ko if: $root.page.currentPage() && $root.page.currentPage().PageLocationID -->
                            <br/><div style="font-size:0.8vw" id="divLocationName"></div><br/>
                        <!-- /ko -->
                    </td>
                </tr>
                 <tr>
                    <td class="formLabel" colspan="3" style="text-align:center">
                        <!-- ko if: $root.page.currentPage() && !$root.page.currentPage().PageLocationID -->
                            <br/>
                            <table style="margin:auto;">
                                <tr>
                                    <td>§§TOOLS/PARENT</td>
                                    <td>&nbsp;&nbsp;<input id="chkGetParent" class="formCheckbox" type="checkbox" /></td>
                                </tr>
                            </table>
                        <!-- /ko -->
                    </td>
                </tr>
                <tr>
                    <td class="formLabel" colspan="3" style="text-align:center">
                        <!-- ko if: $root.page.currentPage() && !$root.page.currentPage().PageLocationID -->
                            <br />Layout<br />
                            <select id="ddlLayout" class="formInput">
                                <option value="1">§§LAYOUT/TREE_AND_ALARMS</option>
                                <option value="2">§§LAYOUT/TREE</option>
                                <option value="3">§§LAYOUT/ALARMS</option>
                                <option value="4">§§LAYOUT/NONE</option>
                            </select>
                        <!-- /ko -->
                    </td>
                </tr>
                <tr>
                    <td class="formLabel" colspan="3" style="text-align:center">
                        <!-- ko if: $root.page.currentPage() && !$root.page.currentPage().PageLocationID -->
                            <br />Scrollbar X<br />
                            <select id="ddlScrollX" class="formInput">
                                <option value="1">§§SCROLL/ENABLED</option>
                                <option value="0">§§SCROLL/DISABLED</option>
                                <option value="2">§§SCROLL/AUTO</option>
                            </select>
                        <!-- /ko -->
                    </td>
                </tr>
                <tr>
                    <td class="formLabel" colspan="3" style="text-align:center">
                        <!-- ko if: $root.page.currentPage() && !$root.page.currentPage().PageLocationID -->
                            <br />Scrollbar Y<br />
                            <select id="ddlScrollY" class="formInput">
                                <option value="1">§§SCROLL/ENABLED</option>
                                <option value="0">§§SCROLL/DISABLED</option>
                                <option value="2">§§SCROLL/AUTO</option>
                            </select>
                        <!-- /ko -->
                    </td>
                </tr>
                <tr>
                    <td class="formLabel" colspan="3" style="text-align:center">
                        <br />
                        <img src="img/devicePage/play.png" style="cursor:pointer" title="§§TOOLS/PREVIEW" onclick="showPreview();"/>
                    </td>
                </tr>
            </table>
        </div>
    </div> 

    <div id="propWindow" style="visibility:visible; right: 0.5%; top:4.8%; width:23vw; height: 2.5vw; -moz-user-select: none; -webkit-user-select: none;
            -ms-user-select: none; user-select: none; -o-user-select: none; cursor:default; background-color:#677280" class="Window">

        <div class="LabelWindowTitle" style="width:100%;font-size:1.3vw" onmouseup="pinPropWindow();">
            Proprietà
            <img id="imgPropPin" src="img/pinOff.png" style="float:right;margin-top:0.3vw" />
        </div>
        
        <div id="divProperty" style="visibility:collapse; cursor:default; height:75vh">
            <table border="0" id="tblProperty" style="width:100%; border-collapse: separate;" data-bind="visible: page.selectedItem">
                <tr style="height:2vh">
                    <td>
                        <div style="height:50vh; width:95%; overflow-y: auto; overflow-x: hidden; position:absolute;" >
                            <table id="tblData" border="0" class="dataTable" style="width:98%; margin: 0 auto;vertical-align:top;">
                                <tr style="line-height:2vw;" >
                                    <td style="font-size:0.8vw; width:7vw; text-align:left">§§OBJ/SUBJECT</td>
                                    <td style="text-align:left; width:8vw;" >
                                        <select id="ddlPageItem" class="formInput" style="font-size:0.65vw;" data-bind="options: page.items, optionsText: 'PageItemName', optionsValue: 'PageItemID', value: page.selectedItemID, optionsCaption: selCaptionOptional"></select>
                                    </td>
                                </tr>
                                <tr style="line-height:2vw;" >
                                    <td style="font-size:0.8vw; text-align:left">§§OBJ/NAME</td>
                                    <td style="text-align:left;">
                                       <input type="text" id="txtItemName" class="formInputPageProp" style="font-size:0.8vw" data-bind="value: page.selectedItem() ? page.selectedItem().PageItemName : ''" />
                                    </td>
                                </tr>
                                <tr style="line-height:2vw;" >
                                    <td style="font-size:0.8vw; text-align:left">§§OBJ/TYPE</td>
                                    <td style="font-size:0.8vw;text-align:left;">
                                        <strong><span data-bind="text: page.selectedItem() ? page.selectedItem().PageItemTypeName : ''"></span></strong>
                                    </td>
                                </tr>
                                <tr style="line-height:2vw;" >
                                    <td style="font-size:0.8vw; text-align:left">§§OBJ/PARENT</td>
                                    <td style="font-size:0.8vw;text-align:left;">
                                        <select id="ddlPageItemParent" class="formInput" style="font-size:0.65vw;" data-bind="options: page.parentItems, optionsText: 'PageItemName', optionsValue: 'PageItemID', value: page.selectedItem() ? page.selectedItem().PageItemParentID : undefined, optionsCaption: selCaptionOptional"></select>
                                    </td>
                                </tr>
                                <tbody data-bind="foreach: $root.page.itemProperty"> 
                                    <tr style="line-height:2vw" data-bind="click: $root.page.selectProp.bind($data, $index()), css: { dataTableSelectedRow: $root.page.selectedProp() === $data }, visible: propID != PROP_DEV_PARENT_TYPEID">
                                        <td data-bind="text: propName" style="font-size:0.8vw;text-align:left"></td>
                                        <td style="text-align:left">
                                            <!-- ko if: (!proprExprList || proprExprList.length == 0) -->
                                                <!-- ko if: propID == PROP_DEV_TYPEID && !$root.page.showTag() && (propValue>0 || (propValue<1 && $data.propValueTag<1))-->
                                                    <select class="formInput" style="font-size:0.65vw;" name="ddlDevOrTag" data-bind="options: $root.page.deviceTypeWithTagOption, optionsText: 'DeviceTypeName', optionsValue: 'DeviceTypeID', value: propValue, optionsCaption: selCaptionOptional"></select>
                                                <!-- /ko -->
                                                <!-- ko if: propID == PROP_DEV_TYPEID && ($root.page.showTag() || $data.propValueTag>0) -->
                                                    <select class="formInput" style="font-size:0.65vw;" name="ddlDevOrTag" data-bind="options: $root.page.tagWithDeviceTypeOption, optionsText: 'TagName', optionsValue: 'TagID', value: propValueTag, optionsCaption: selCaptionOptional"></select>
                                                <!-- /ko -->
                                                <!-- ko if: propType == PROP_TYPE_DEVID && !$root.page.showTag() && (propValue>0 || (propValue<1 && propValueTag<1)) -->
                                                    <select class="formInput" style="font-size:0.65vw;" name="ddlDevOrTag" data-bind="options: $root.page.deviceWithTagOption, optionsText: 'DeviceName', optionsValue: 'DeviceID', value: propValue, optionsCaption: selCaptionOptional"></select>
                                                <!-- /ko -->
                                                <!-- ko if: propType == PROP_TYPE_DEVID && ($root.page.showTag() || propValueTag>0)  -->
                                                    <select class="formInput" style="font-size:0.65vw;" name="ddlDevOrTag" data-bind="options: $root.page.tagWithDeviceOption, optionsText: 'TagName', optionsValue: 'TagID', value: propValueTag, optionsCaption: selCaptionOptional"></select>
                                                <!-- /ko -->
                                                <!-- ko if: propType == PROP_TYPE_ATTRID -->
                                                    <select class="formInput" style="font-size:0.65vw;" data-bind="options: $root.page.attribByDevice, optionsText: 'AttribName', optionsValue: 'AttribID', value: propValue, optionsCaption: selCaptionOptional"></select>
                                                <!-- /ko -->
                                                <!-- ko if: propType == PROP_TYPE_CMD_TYPEID -->
                                                    <select class="formInput" style="font-size:0.65vw;" data-bind="options: $root.page.commandType, optionsText: 'CommandTypeName', optionsValue: 'CommandTypeID', value: propValue, optionsCaption: selCaptionOptional"></select>
                                                <!-- /ko -->
                                                <!-- ko if: (!proprExprList || proprExprList.length == 0) && $root.page.isPropText(propType) -->
                                                    <input type="text" data-bind="attr: { id: propID == PROP_X ? 'ddlPropX' : (propID == PROP_Y ? 'ddlPropY' : undefined) }, value: propValue, css: propType == PROP_TYPE_COLOR ? 'colorInput' : 'formInputPageProp'" />
                                                <!-- /ko -->
                                                <!-- ko if: propType == PROP_TYPE_IMG -->
                                                    <select class="formInput" style="font-size:0.65vw;" data-bind="options: $root.page.icon, optionsText: 'IconName', optionsValue: 'IconID', value: propValue, optionsCaption: selCaptionOptional"></select>
                                                <!-- /ko -->
                                                <!-- ko if: propID == PROP_HALIGN -->
                                                    <select class="formInput" style="font-size:0.65vw;" data-bind="options: $root.page.xAlign, optionsText: 'alignName', optionsValue: 'alignID', value: propValue, optionsCaption: selCaptionOptional"></select>
                                                <!-- /ko -->
                                                <!-- ko if: propID == PROP_VALIGN -->
                                                    <select class="formInput" style="font-size:0.65vw;" data-bind="options: $root.page.yAlign, optionsText: 'alignName', optionsValue: 'alignID', value: propValue, optionsCaption: selCaptionOptional"></select>
                                                <!-- /ko -->
                                                <!-- ko if: propID == PROP_ZINDEX -->
                                                    <select class="formInput" style="font-size:0.65vw;" data-bind="options: $root.page.zIndex, optionsText: 'zIndexName', optionsValue: 'zIndexID', value: propValue, optionsCaption: selCaptionOptional"></select>
                                                <!-- /ko -->
                                                <!-- ko if: propID == PROP_BORDERS -->
                                                    <input class="formCheckbox" type="checkbox" data-bind="checked: propValueUp"/>
                                                    <input class="formCheckbox" type="checkbox" data-bind="checked: propValueDown"/>
                                                    <input class="formCheckbox" type="checkbox" data-bind="checked: propValueLeft"/>
                                                    <input class="formCheckbox" type="checkbox" data-bind="checked: propValueRight"/>
                                                <!-- /ko -->
                                                <!-- ko if: propType == PROP_TYPE_BOOL -->
                                                    <input class="formCheckbox" type="checkbox" data-bind="checked: propValue"/>
                                                <!-- /ko -->
                                                <!-- ko if: propID == PROP_X -->
                                                    <img src="img/devicePage/mouse.png" id="imgPos" title="§§OBJ/MOUSE_POS" data-bind="event: { click: $root.page.onPosClick }" />
                                                <!-- /ko -->
                                                <!-- ko if: propID == PROP_EVT_ATTRIBS -->
                                                    <a href="#"  style="font-size:0.7vw;" data-bind="event: { click: $root.page.onAttribsClick }">§§OBJ/EDIT</a>    
                                                <!-- /ko -->
                                            <!-- /ko -->
                                            <!-- ko if: propExpr -->
                                                <!-- ko if: (!proprExprList || proprExprList.length == 0) -->
                                                    <img src="img/devicePage/exprOff.png" title="§§OBJ/CONTENT" data-bind="event: { click: $root.page.onExprClick }" />
                                                <!-- /ko -->
                                                <!-- ko if: (proprExprList && proprExprList.length > 0) -->
                                                    <img src="img/devicePage/expr.png" title="§§OBJ/CONTENT" data-bind="event: { click: $root.page.onExprClick }" />
                                                <!-- /ko -->
                                            <!-- /ko -->
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </div>
                    </td>
                </tr>
            </table>
            <div style="position:relative; width:auto; top:51vh; text-align:center" data-bind="visible: page.selectedItem">
                <img src="img/devicePage/clone.png" title="§§OBJ/DUPLICATE" onclick="btnOnClonePageItem();"/>
                &nbsp;&nbsp;&nbsp;
                <img src="img/devicePage/delete.png" title="§§OBJ/DELETE" onclick="btnOnRemovePageItem();"/>
            </div>
            <div style="background-color:#808080; height:8vw; width:95%; bottom:0; position:absolute" data-bind="visible: page.selectedProp" >
                <img src="img/info.png" style="float:right; opacity:0.5; margin-right:0.3vw; margin-top:0.3vw" />
                <div data-bind="html: page.selectedPropDescr"></div>
            </div>
            <div style="width:100%;height:100%" data-bind="visible: !page.selectedItem()" >
                <br />&nbsp;§§MSG/EMPTY
            </div>
        </div>
    </div>

    <div id="divExpr" style="visibility:collapse; position:absolute; width:60vw; top:50%; left:50%; transform:translate(-50%,-50%); background-color:white;
        border: 3px solid #092f56; cursor:default; box-shadow:10px 10px 10px rgba(0,0,0,0.2); z-index:9999; -moz-user-select: none; -webkit-user-select: none;
            -ms-user-select: none; user-select: none; -o-user-select: none;">
        <table border="0" style="width:100%; border-collapse: separate" data-bind="visible: true">
            <tr>
                <td class='popMenuTitle' >
                    <span data-bind="text: page.selectedProp() ? '§§OBJ/CONTENT ' + page.selectedProp().propName : undefined"></span>
                    <img src="img/closeWhite.png" style="width:1vw;float:right;margin-top:0.5vw; margin-right:1vw" onclick="hideExpr();" />
                </td>
            </tr>
            <tr style="height:2vh">
                <td>
                    <div style="height:10vw;">
                        <table border="0" id="tblExpr" class="dataTable" style="width:100%; margin: 0 auto;vertical-align:top;">
                            <thead>
                                <tr>
                                    <th style="text-align:center;width:20%">§§OBJ/TYPE</th>
                                    <th style="text-align:center;width:20%">§§OBJ/SUBJECT</th>
                                    <th style="text-align:center;width:20%">§§OBJ/ATTRIB</th>
                                    <th style="text-align:center;width:20%">§§OBJ/STATE</th>
                                    <th style="text-align:center;width:20%" data-bind="text: page.selectedProp() ? page.selectedProp().propName : undefined"></th>
                                    <th></th>
                                </tr>
                            </thead>
                            <tbody data-bind="foreach: $root.page.selectedExpr"> 
                                <tr>
                                    <td>
                                        <select class="formInput" data-bind="options: $root.page.exprType, optionsText: 'typeName', optionsValue: 'typeID', value: typeID, optionsCaption: selCaption"></select>
                                    </td>
                                    <td>
                                        <!-- ko if: typeID()==1 -->
                                            <select class="formInput" data-bind="options: $root.page.deviceStatusDevice, optionsText: 'DeviceName', optionsValue: 'DeviceID', value: deviceID, optionsCaption: selCaption "></select>
                                        <!-- /ko -->
                                        <!-- ko if: typeID()==2 -->
                                            <select class="formInput" data-bind="options: $root.page.deviceStatusTag, optionsText: 'TagName', optionsValue: 'TagID', value: tagID, optionsCaption: selCaption "></select>
                                        <!-- /ko -->
                                    </td>
                                    <td>
                                        <!-- ko if: typeID()==1 && deviceID() -->
                                            <select class="formInput" data-bind="options: $root.page.attribByDeviceID(deviceID(), false, true), optionsText: 'AttribName', optionsValue: 'AttribID', value: attribID, optionsCaption: selCaption"></select>
                                        <!-- /ko -->
                                        <!-- ko if: typeID()==2 && tagID() -->
                                            <select class="formInput" data-bind="options: $root.page.attribByTagID(tagID(), false, true), optionsText: 'AttribName', optionsValue: 'AttribID', value: attribID, optionsCaption: selCaption"></select>
                                        <!-- /ko -->
                                    </td>
                                    <td>
                                        <%--<select class="formInput" data-bind="options: $root.page.multiAttribStateByAttribID(attribID()), optionsText: 'MultiAttribStateName', optionsValue: 'MultiAttribStateID', value: stateID, optionsCaption: selCaption, visible: attribID"></select>--%>
                                        
                                        <div data-bind="visible: attribID() > 0 && $root.page.attribDataTypeID(attribID()) == 2" >
                                            §§OBJ/BETWEEN
                                            <input type="text" style="width:3vw" data-bind="value: $data.valMin, visible: attribID" />
                                            §§OBJ/AND
                                            <input type="text" style="width:3vw" data-bind="value: $data.valMax, visible: attribID" />
                                        </div>
                                        <div data-bind="visible: attribID() > 0 && $root.page.multiAttribStateByAttribID(attribID()).length > 0" >
                                            <select class="formInput" data-bind="options: $root.page.multiAttribStateByAttribID(attribID()), optionsText: 'MultiAttribStateName', optionsValue: 'MultiAttribStateID', value: stateID, optionsCaption: selCaption, visible: attribID"></select>
                                        </div>

                                    </td>
                                    <td>
                                        <!-- ko if: $root.page.selectedProp() && $root.page.selectedProp().propType == PROP_TYPE_CMD_TYPEID -->
                                            <select class="formInput" style="font-size:0.65vw;" data-bind="options: $root.page.commandType, optionsText: 'CommandTypeName', optionsValue: 'CommandTypeID', value: propValue, optionsCaption: selCaption"></select>
                                        <!-- /ko -->
                                        <!-- ko if: $root.page.selectedProp() && $root.page.isPropText($root.page.selectedProp().propType) && attribID -->
                                            <input type="text" style="width:7vw" data-bind="value: propValue, css: $root.page.selectedProp().propType == PROP_TYPE_COLOR ? 'colorInput' : 'formInputPageProp'" />
                                        <!-- /ko -->
                                         <!-- ko if: $root.page.selectedProp() && $root.page.selectedProp().propType == PROP_TYPE_IMG -->
                                            <select class="formInput" style="font-size:0.65vw;" data-bind="options: $root.page.icon, optionsText: 'IconName', optionsValue: 'IconID', value: propValue, optionsCaption: selCaption, visible: attribID"></select>
                                        <!-- /ko -->
                                    </td>
                                    <td style="text-align:right">
                                        <img src="img/delete.png" data-bind="event: { click: $root.page.onDelExprClick }" style="margin-right:0.5vw" title="Elimina riga" class="imgDeleteAction"  />
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                    </div>

                </td>
            </tr>
            <tr>
                <td>
                    <span style="font-size:2vw; float:right" title="§§BTN/ADD" onclick="addExpr();">+&nbsp</span>
                </td>
            </tr>
            <tr>
                <td style="text-align:center; padding-bottom:1vw">
                    <input type="button" class="formButton" value="§§BTN/CONFIRM" onclick="confirmExpr();"/>
                    &nbsp;
                    <input type="button" class="formButton" value="§§BTN/CANCEL" onclick="hideExpr();"/>
                </td>
            </tr>
        </table>
    </div>

    <div id="divAttribs" style="visibility:collapse; position:absolute; width:15vw; top:50%; left:50%; transform:translate(-50%,-50%); background-color:white;
        border: 3px solid #092f56; cursor:default; box-shadow:10px 10px 10px rgba(0,0,0,0.2); z-index:9999; -moz-user-select: none; -webkit-user-select: none;
            -ms-user-select: none; user-select: none; -o-user-select: none;">
        <table border="0" style="width:100%; border-collapse: separate" data-bind="visible: true">
            <tr>
                <td class='popMenuTitle' >
                    &nbsp;§§OBJ/ATTRIBUTES
                    <img src="img/closeWhite.png" style="width:1vw;float:right;margin-top:0.5vw; margin-right:1vw" onclick="hideAttribs();" />
                </td>
            </tr>
            <tr style="height:2vh">
                <td>
                    <div style="height:13vw;">
                        <table border="0" id="tblAttribs" class="dataTable" style="width:100%; margin: 0 auto;vertical-align:top;">
                            <tbody data-bind="foreach: $root.page.selectedAttribs"> 
                                <tr>
                                    <td>
                                        <select class="formInput" data-bind="options: $root.page.attribs, optionsText: 'AttribName', optionsValue: 'AttribID', value: attribID, optionsCaption: selCaption"></select>
                                    </td>
                                    <td style="text-align:right">
                                        <img src="img/delete.png" data-bind="event: { click: $root.page.onDelAttribClick }" style="margin-right:0.5vw" title="§§BTN/DELETE" class="imgDeleteAction"  />
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                    </div>
                </td>
            </tr>
            <tr>
                <td>
                    <span style="font-size:2vw; float:right" title="§§BTN/ADD" onclick="addAttrib();">+&nbsp</span>
                </td>
            </tr>
            <tr>
                <td style="text-align:center; padding-bottom:1vw">
                    <input type="button" class="formButton" value="§§BTN/CONFIRM" onclick="confirmAttrib();"/>
                    &nbsp;
                    <input type="button" class="formButton" value="§§BTN/CANCEL" onclick="hideAttribs();"/>
                </td>
            </tr>
        </table>
    </div>

    <div class="background_gray_434A54" style="left: 14vw; height:60vh; width:100%; height:100%; overflow-x: hidden; overflow-y: hidden; position:relative;" >
      <%--  <div id="divPageRoot" class="pageRoot" style="position:relative; width:100%; height:100%;-moz-user-select: none; -webkit-user-select: none;
            -ms-user-select: none; user-select: none; -o-user-select: none; background-repeat: no-repeat;">
        </div>--%>

        <div id="divPlan"
            style="width: 94%; height: 94%; background-size: 100% auto; background-repeat: no-repeat; border-collapse: collapse; -moz-user-select: none;
            -webkit-user-select: none; -ms-user-select: none; user-select: none; -o-user-select: none; position: relative"
            data-bind="attr: { oncontextmenu: 'return false' }, contextMenu: menu.menu(0, 0)"> 

             <div id="divPageRoot" class="pageRoot" style="position:relative; width:100%; height:100%;-moz-user-select: none; -webkit-user-select: none;
                -ms-user-select: none; user-select: none; -o-user-select: none; background-repeat: no-repeat;">
            </div>
        </div>
    </div>

    <img id="imgTmp" src="#" style="display:none" />
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentInfo" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="ContentAlarms" runat="server">
</asp:Content>

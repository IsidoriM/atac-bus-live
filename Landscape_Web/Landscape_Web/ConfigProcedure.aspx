<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="ConfigProcedure.aspx.cs" Inherits="Landscape.Web.ConfigProcedure" %>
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

    <table id="tblPaging" border="0" style="top:0; position:relative; width:100%; height:100%; display:none;" data-bind="visible: true">

        <tr style="text-align:center">
            <td class="LabelBig" colspan="2" style="text-align:center;">§§TBL/TITLE</td>
        </tr>
        <tr style="text-align:center">
            <td style="vertical-align:top;height:32vw;">
                 <div id="divEmpty" class="formLabel" style="visibility:collapse; position:absolute;">&nbsp;§§MSG/EMPTY</div>
                 <table id="tblData" class="dataTable" style="width:98%; margin: 0 auto;vertical-align:top;">
                    <thead>
                        <tr>
                            <th>§§TBL/ID</th>
                            <th onclick="onSearch()">Nome&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchText_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchText');" src="img/closeRed.png"/>
                            </th>
                            <th>§§TBL/SUBJECT</th>
                            <th>§§TBL/STATE</th>
                        </tr>
                    </thead>
                    <tbody data-bind="foreach: page">          
                        <tr style="line-height:2vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">
                            <td style="width:3vw" data-bind="text: ProcedureID"></td>
                            <td style="width:11vw" data-bind="text: ProcedureName"></td>
                            <td style="width:12vw" data-bind="text: ObjectName"></td>
                            <td style="width:12vw" data-bind="text: MultiAttribStateName"></td>
                        </tr>
                    </tbody>
                </table>
            </td>
            <td style="vertical-align: top; display: inline-block;">
                <table border="0" class="formTable">
                    <tr style="height:20vw">
                        <td style="vertical-align:top;">
                            <table border="0" class="formTable">
                                <tr>
                                    <td class="formLabel" style="width:10vw">§§TBL/NAME</td>
                                    <td><input id="txtProcedureName"  class="formInput" style="width:100%" type="text" data-bind="value: selected() ? selected().ProcedureName : ''" /></td>
                                </tr>
                                <tr>
                                    <td class="formLabel">§§TBL/DESCR</td>
                                    <td><input id="txtProcedureDescr" class="formInput" style="width:100%" type="text" data-bind="value: selected() ? selected().ProcedureDescr : ''"/></td>
                                </tr>
                                <tr>
                                    <td class="formLabel">§§TBL/SITE</td>
                                    <td>
                                        <select id="ddlProcedureSiteID" class="formInput" data-bind="options: procedure.Site, optionsText: 'SiteName', optionsValue: 'SiteID', value: selected() ? selected().ProcedureSiteID : undefined, optionsCaption: selCaptionAll" />
                                    </td>
                                </tr>
                                <tr>
                                    <td class="formLabel">§§TBL/SUBJECT</td>
                                    <td>
                                        <select id="ddlProcedureObject" class="formInput" data-bind="options: procedure.ProcedureObjects, optionsText: 'ProcedureObjectName', optionsValue: 'ProcedureObjectID', value: procedure.procedureObjectType, optionsCaption: selCaption" />
                                    </td>
                                </tr>
                                <tr>
                                    <td class="formLabel">
                                        <div data-bind="if: procedure.procedureObjectType() == 1">
                                            §§TBL/DEVICE_TYPE
                                        </div>
                                        <div data-bind="if: procedure.procedureObjectType() == 2">
                                            §§TBL/DEVICE_MODEL
                                        </div>
                                        <div data-bind="if: procedure.procedureObjectType() == 3">
                                            §§TBL/DEVICE
                                        </div>
                                        <div data-bind="if: procedure.procedureObjectType() == null">
                                            §§TBL/TYPE
                                        </div>
                                    </td>
                                    <td>
                                        <div data-bind="if: procedure.procedureObjectType() == 1">
                                            <select id="ddlProcedureDeviceTypeID" class="formInput" data-bind="options: procedure.DeviceType, optionsText: 'DeviceTypeName', optionsValue: 'DeviceTypeID', value: procedure.selectedProcedureDeviceTypeID, optionsCaption: selCaption"></select>
                                        </div>
                                        <div data-bind="if: procedure.procedureObjectType() == 2">
                                            <select id="ddlProcedureDeviceModelID" class="formInput" data-bind="options: procedure.DeviceModel, optionsText: 'DeviceModelName', optionsValue: 'DeviceModelID', value: procedure.selectedProcedureDeviceModelID, optionsCaption: selCaption"></select>
                                        </div>
                                        <div data-bind="if: procedure.procedureObjectType() == 3">
                                            <select id="ddlProcedureDeviceID" class="formInput" data-bind="options: procedure.Device, optionsText: 'DeviceName', optionsValue: 'DeviceID', value: procedure.selectedProcedureDeviceID, optionsCaption: selCaption"></select>
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="formLabel">§§TBL/ATTRIBUTE</td>
                                    <td>
                                        <div data-bind="if: (procedure.procedureObjectType() == 1 && procedure.selectedProcedureDeviceTypeID()) || (procedure.procedureObjectType() == 2 && procedure.selectedProcedureDeviceModelID() > 0) || (procedure.procedureObjectType() == 3 && procedure.selectedProcedureDeviceID() > 0)">
                                            <select id="ddlProcedureAttribID" class="formInput" data-bind="options: procedure.procedureAttrib, optionsText: 'AttribName', optionsValue: 'AttribID', value: procedure.selectedProcedureAttribID, optionsCaption: selCaption" />
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="formLabel">§§TBL/STATE</td>
                                    <td>
                                        <select id="ddlProcedureMultiAttribStateID" class="formInput" data-bind="visible: procedure.selectedProcedureAttribID, options: procedure.procedureMultiAttribState, optionsText: 'MultiAttribStateName', optionsValue: 'MultiAttribStateID', value: procedure.selectedProcedureMultiAttribStateID, optionsCaption: selCaption" />
                                    </td>
                                </tr>
                                <tr>
                                    <td class="formLabel">§§TBL/ENABLED</td>
                                    <td>
                                        <input id="chkProcedureActive" style="position:relative" class="formCheckbox" type="checkbox" data-bind="checked: selected() ? selected().ProcedureActive : 0" onclick="btnOnActive()"/>
                                    </td>
                                </tr>
                                 <tr>
                                    <td class="formLabel">§§TBL/MANDATORY</td>
                                    <td>
                                        <input id="chkProcedureMandatory" style="position:relative" class="formCheckbox" type="checkbox" data-bind="checked: selected() ? selected().ProcedureMandatory : 0"/>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2" style="text-align:center;">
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
                    <tr>
                        <td data-bind="with: procedureStep" style="vertical-align:top">
                            <div id="divStepEmpty" class="formLabel" style="visibility:collapse; position:absolute;"><br/><br/>Nessuna azione associata</div>
                            <div style="height:17vw; width:100%; margin-top:0.5vw" data-bind="if: $root.procedureStep.ProcedureStep().length > 0">
                                <table id="stepTable" class="dataTable" style="margin: 0 auto; width:99%; min-width:20vw" border="0">
                                    <thead>
                                        <tr style="background-color:#092f56">
                                            <td colspan="6">
                                                <span class="LabelTableHeader">§§EVENTS/TITLE</span>
                                            </td>
                                        </tr>
                                        <tr>
                                            <th>§§EVENTS/ID</th>
                                            <th>§§EVENTS/DESCR</th> 
                                            <th>§§EVENTS/POS</th>
                                        </tr>
                                    </thead>
                                    <tbody data-bind="foreach: ProcedureStep">          
                                        <tr class="trProcedureStep" style="line-height:1.5vw" data-bind="click: $root.procedureStep.select.bind($data, $index()), css: { dataTableSelectedRow: $root.procedureStep.selected() === $data }">
                                            <td style="width:1vw"><span id="divProcedureStepID" data-bind="text: ProcedureStepID() > 0 ? ProcedureStepID : '+', attr: { id: 'divProcedureStep' + ProcedureStepID() }"/></td>
                                            <td style="width:5vw" data-bind="text: $root.procedureStep.selectedProcedureStepDescr(ProcedureStepDescr())"></td>
                                            <td style="width:1vw">
                                                <img src="img/confirm.png" style="display: inline-block; visibility:collapse" data-bind="attr: { id: 'imgAddAction' + ProcedureStepID() }" title="§§EVENTS/CONFIRM" class="imgAddAction"  />
                                                <div data-bind="if: ProcedureStepID() > 0" style="display: inline-block">
                                                    <img src="img/arrowUp.png" style="width:1vw" data-bind="attr: { id: 'imgUpStep' + ProcedureStepID() }" title="§§EVENTS/MOVE_UP" class="imgUpStep"  />
                                                    &nbsp;
                                                    <img src="img/arrowDown.png" style="width:1vw" data-bind="attr: { id: 'imgDownStep' + ProcedureStepID() }" title="§§EVENTS/MOVE_DOWN" class="imgDownStep"  />
                                                </div>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" style="text-align:center;height:2.5vw; vertical-align:bottom">
                            <input type="button" class="formButtonDisabled" id="btnStepEdit" value="§§BTN/EDIT" onclick="btnOnStepEdit();"/>
                            &nbsp;
                            <input type="button" class="formButtonDisabled" id="btnStepDelete" value="§§BTN/DEL" onclick="btnOnStepDelete();"/>
                            &nbsp;
                            <input type="button" class="formButtonDisabled" id="btnStepAdd" value="§§BTN/NEW" onclick="btnOnStepAdd();"/>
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
     
    <div id="divStepDescrWindow" style="display:none; left:24%; top:10%" class="Window">
        <div class="LabelWindowTitle" style="height:3vw;width:100%">
            Azione
            <img src="img/close.png" style="width:1vw;float:right;margin-top:0.5vw" onclick="hideStepDescrWindow();" />
        </div>
        <div id="divProcedureStepDescr" style="width:50vw; margin-top:-1.2vw" class="tabbed">
            <input name="tabbed" type="radio" id="tabDescr" checked="checked" />
            <section>
                <h1>
                    <label for="tabDescr">§§ACTION/DESCR</label>
                </h1>
                <div style="text-align:center;height:33.2vw" >

                    <table border="0" style="width:100%; height:100%">
                        <tr>
                            <td style="text-align:right">
                                §§ACTION/ROLE
                                <select id="ddlProcedureRoleID" class="formInput" style="margin-right:0.5vw" data-bind="options: procedure.Role, optionsText: 'RoleName', optionsValue: 'RoleID', optionsCaption: selCaptionAll, value: $root.procedureStep.selected() ? $root.procedureStep.selected().ProcedureStepRoleID : null" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <textarea id="txtProcedureStepDescr" class="formInput" style="width:48vw;height:27vw"></textarea>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <input type="button" class="formButton" id="btnStepDescrConfirm" value="§§BTN/SAVE" onclick="btnOnStepDescrOnConfirm();"/>
                            </td>
                        </tr>
                    </table>
                    
                    <%--&nbsp;
                    <input type="button" class="formButton" id="btnStepDescrCancel" value="Chiudi" onclick="btnOnStepDescrOnCancel();"/>--%>
                </div>
            </section>
            <input name="tabbed" id="tabAttach" type="radio"/>
            <section id="secAttach">
                <h1>
                    <label for="tabAttach">§§ATTACH/TITLE</label>
                </h1>
                <div style="height:33.2vw">
                    <table style="width:100%; height:100%" border="0">
                        <tr style="vertical-align:top">
                            <td data-bind="with: file" style="width:30vw">
                                <div id="divFileEmpty" class="formLabel" style="visibility:collapse; position:absolute;">&nbsp;Nessun allegato presente</div>
                                <div style="height:31vw; width:100%" data-bind="if: File().length > 0">
                                    <table id="tblFile" class="dataTable" style="width:99%;margin: 0 auto;">
                                        <thead>
                                            <tr>
                                                <th>§§ATTACH/ID</th>
                                                <th>§§ATTACH/FILE</th>
                                            </tr>
                                        </thead>
                                        <tbody data-bind="foreach: File">          
                                            <tr style="line-height:2vw" data-bind="click: $root.file.select.bind($data, $index()), css: { dataTableSelectedRow: $root.file.selected() === $data }">
                                                <td style="width:3vw" data-bind="text: FileID"></td>
                                                <td data-bind="text: FileName"></td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                            </td>
                            <td>
                                <table border="0" class="formTable" style="margin-left:1vw">
                                    <tr>
                                        <td class="formLabel" style="width:5vw">§§ATTACH/FILE</td>
                                        <td>
                                            <div class="formLabel" id="txtFileName" data-bind="text: file.chosenFileName"></div>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="formLabel" style="width:5vw">§§ATTACH/DESCR</td>
                                        <td>
                                            <input id="txtFileDescr" class="formInput" style="width:18vw" type="text" data-bind="value: file.selected() ? file.selected().FileDescr() : ''" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="formLabel">§§ATTACH/PATH</td>
                                        <td>
                                            <div id="divFiles">
                                                <input class="formInput" type="file" id="files" name="files[]" style="margin-top:5px; width:18vw" />
                                            </div>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" style="text-align:center;">
                                            <input type="button" class="formButton" id="btnFileConfirm" value="§§BTN/SAVE" onclick="btnFileOnConfirm();"/>
                                            &nbsp;
                                            <input type="button" class="formButtonDisabled" id="btnFileDelete" value="§§BTN/DEL" onclick="btnFileOnDelete();"/>
                                            &nbsp;
                                            <input type="button" class="formButtonDisabled" id="btnFileNew" value="§§BTN/NEW" onclick="btnFileOnNew();"/>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>

                    
                </div>
            </section>
        </div>
    </div> 

    <script id="paging-control" type="text/html"></script>
  
    <% #if DEBUG %>
        <script type="text/javascript" src="js/pages/configProcedure.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
        <script type="text/javascript" src="dist/pages/configProcedure.min.js?v=<%=Application["Version"].ToString()%>"></script>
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

<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="ConfigAlert.aspx.cs" Inherits="Landscape.Web.ConfigAlert" %>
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
                 <table id="tblData" class="dataTable" style="width:98%; min-width:20vw; margin: 0 auto;vertical-align:top;">
                    <thead>
                        <tr>
                            <th>§§ALERTS/ID</th>
                            <th onclick="onSearch()">§§ALERTS/NAME&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchText_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchText');" src="img/closeRed.png"/>
                            </th>
                            <th>§§ALERTS/STATE</th>
                        </tr>
                    </thead>
                    <tbody data-bind="foreach: page">          
                        <tr style="line-height:2vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">
                            <td style="width:3vw" data-bind="text: AlertID"></td>
                            <td style="width:11vw" data-bind="text: AlertName"></td>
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
                                    <td><input id="txtAlertName"  class="formInput" style="width:18vw" type="text" data-bind="value: selected() ? selected().AlertName : ''" /></td>
                                </tr>
                                <tr>
                                    <td class="formLabel" style="width:10vw">§§TBL/DESCR</td>
                                    <td><input id="txtAlertDescr"  class="formInput" style="width:18vw" type="text" data-bind="value: selected() ? selected().AlertDescr : ''" /></td>
                                </tr>
                                <tr>
                                    <td class="formLabel" style="width:10vw">§§TBL/MESSAGE</td>
                                    <td><input id="txtAlertMessage"  class="formInput" style="width:18vw" type="text" data-bind="value: selected() ? selected().AlertMessage : ''" /></td>
                                </tr>
                                <tr>
                                    <td class="formLabel">§§TBL/SUBJECT</td>
                                    <td>
                                        <select id="ddlAlertObject" class="formInput" data-bind="options: AlertObjects, optionsText: 'AlertObjectName', optionsValue: 'AlertObjectID', value: alertObjectType, optionsCaption: selCaption" />
                                    </td>
                                </tr>
                                <tr>
                                    <td class="formLabel">
                                        <div data-bind="if: alertObjectType() == 1">
                                            §§TBL/DEVICE_TYPE
                                        </div>
                                        <div data-bind="if: alertObjectType() == 2">
                                            §§TBL/DEVICE_MODEL
                                        </div>
                                        <div data-bind="if: alertObjectType() == 3">
                                            §§TBL/DEVICE
                                        </div>
                                        <div data-bind="if: alertObjectType() == null">
                                            §§TBL/TYPE
                                        </div>
                                    </td>
                                    <td>
                                        <div data-bind="if: alertObjectType() == 1">
                                            <select id="ddlAlertDeviceTypeID" class="formInput" data-bind="options: DeviceType, optionsText: 'DeviceTypeName', optionsValue: 'DeviceTypeID', value: selectedAlertDeviceTypeID, optionsCaption: selCaption"></select>
                                        </div>
                                        <div data-bind="if: alertObjectType() == 2">
                                            <select id="ddlAlertDeviceModelID" class="formInput" data-bind="options: DeviceModel, optionsText: 'DeviceModelName', optionsValue: 'DeviceModelID', value: selectedAlertDeviceModelID, optionsCaption: selCaption"></select>
                                        </div>
                                        <div data-bind="if: alertObjectType() == 3">
                                            <select id="ddlAlertDeviceID" class="formInput" data-bind="options: Device, optionsText: 'DeviceName', optionsValue: 'DeviceID', value: selectedAlertDeviceID, optionsCaption: selCaption"></select>
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="formLabel">§§TBL/ATTRIB</td>
                                    <td>
                                        <div data-bind="if: (alertObjectType() == 1 && selectedAlertDeviceTypeID()) || (alertObjectType() == 2 && selectedAlertDeviceModelID() > 0) || (alertObjectType() == 3 && selectedAlertDeviceID() > 0)">
                                            <select id="ddlAlertAttribID" class="formInput" data-bind="options: alertAttrib, optionsText: 'AttribName', optionsValue: 'AttribID', value: selectedAttribID, optionsCaption: selCaption" />
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="formLabel">§§TBL/ACTIVE</td>
                                    <td>
                                        <select id="ddlAlertMultiAttribStateID" class="formInput" data-bind="visible: selectedAttribID, options: alertMultiAttribState, optionsText: 'MultiAttribStateName', optionsValue: 'MultiAttribStateID', value: selectedMultiAttribStateID, optionsCaption: selCaption" />
                                    </td>
                                </tr>
                                <tr>
                                    <td class="formLabel">§§TBL/INACTIVE</td>
                                    <td>
                                        <select id="ddlAlertCloseMultiAttribStateID" class="formInput" data-bind="visible: selectedAttribID, options: alertMultiAttribState, optionsText: 'MultiAttribStateName', optionsValue: 'MultiAttribStateID', value: selectedCloseMultiAttribStateID, optionsCaption: selCaption" />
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
                        <td data-bind="with: action" style="vertical-align:top">
                            <div id="divStepEmpty" class="formLabel" style="visibility:collapse; position:absolute;"><br/><br/>Nessuna azione associata</div>
                            <div style="height:17vw; width:100%; margin-top:0.5vw" data-bind="if: $root.action.alertAction().length > 0">

                                <table id="stepTable" class="dataTable" style="margin: 0 auto; width:99%" border="0">
                                    <thead>
                                        <tr style="background-color:#092f56">
                                            <td colspan="6">
                                                <span class="LabelTableHeader">§§ACTIONS/TITLE</span>
                                            </td>
                                        </tr>
                                        <tr>
                                            <th>§§ACTIONS/ID</th>
                                            <th>§§ACTIONS/DESCR</th> 
                                        </tr>
                                    </thead>
                                    <tbody data-bind="foreach: alertAction">          
                                        <tr class="trAlertStep" style="line-height:1.5vw" data-bind="click: $root.action.select.bind($data, $index()), css: { dataTableSelectedRow: $root.action.selected() === $data }">
                                            <td style="width:1vw"><span id="divAlertStepID" data-bind="text: AlertActionID() > 0 ? AlertActionID : '+', attr: { id: 'divAlertStep' + AlertActionID() }"/></td>
                                            <td style="width:5vw" data-bind="text: AlertActionText"></td>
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
                            <input type="button" class="formButton" id="btnStepAdd" value="§§BTN/NEW" onclick="btnOnStepAdd();"/>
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
     
    <div id="divStepDescrWindow" style="display:none; left:35%; top:35%" class="Window">
        <div class="LabelWindowTitle" style="height:4vw;width:100%">
            Azione
            <img src="img/close.png" style="width:1vw;float:right;margin-top:0.5vw" onclick="hideStepDescrWindow();" />
        </div>
        <div id="divAlertStepDescr" style="margin-top:-1.2vw" class="tabbed">
            <div style="text-align:center;height:6.5vw" >
                <table border="0" style="width:100%; height:75%">
                    <tr>
                        <td class="formLabel">§§CMD/TITLE</td>
                        <td>
                            <select id="ddlAlertActionCommandTypeID" class="formInput" style="float:left" data-bind="options: commandType, optionsText: 'CommandTypeName', optionsValue: 'CommandTypeID', value: $root.action.selected() ? $root.action.selected().AlertActionCommandTypeID() : undefined, optionsCaption: selCaption" />
                        </td>
                    </tr>
                    <tr>
                        <td class="formLabel" style="width:10vw">§§CMD/TEXT</td>
                        <td><input id="txtAlertActionText"  class="formInput" style="width:15vw; float:left" type="text" data-bind="value: $root.action.selected() ? $root.action.selected().AlertActionText() : ''" /></td>
                    </tr>
                </table>
                &nbsp;
                <input type="button" class="formButton" id="btnStepDescrConfirm" value="§§BTN/SAVE" onclick="btnOnStepDescrOnConfirm();"/>
                <input type="button" class="formButton" id="btnStepDescrCancel" value="§§BTN/CANCEL" onclick="btnOnStepDescrOnCancel();"/>
            </div>
        </div>
    </div> 

    <script id="paging-control" type="text/html"></script>
  
    <script id="jsbin-javascript">

        var items;
        var lastCreatedID = 0;
        var pageSize = 14;
        var stepFiles = null;
        var searchText = null;
        //RDD search
        var searchFilterDeafult = {
            "searchText": null
        };
        function searchFilterDeafultReset(elem, param) {
            eval(param + "=" + searchFilterDeafult[param]);
            $(elem).css("display", "none");
            pagingPageNumber = 0;
            getNextPage();
        }

        var alertStep;
        var loadingDetails = false;
        var scAlertStepDescr = null;
        var alertStepDescr;
        var selectedStepIndex = null;
        var selectedFileData = null;
        var fileOk = false;
        var lastAddStepID = 0;
        var multiAttribs, multiAttribStates, deviceTypeAttribs, commandTypes, deviceTypes, deviceModels, devices, deviceModelAttribs;
        var pagingViewModel, actionViewModel;
        var updMode = null;

        document.getElementById("paging-control").innerHTML = pagingControlStr;

        function itemUpd(result) {
            ret = result;
            selectedStepIndex = null;

            if (ret > 0) {
                $.alert(msgDataUpdated, { type: 'success' });

                if (updMode == "del")
                    setNewItemMode();
                else
                    lastCreatedID = ret;
            }
            else if (ret == -2)
                bootbox.alert("§§MSG/PRESENT");
            else
                $.alert(msgDataUpdateError);

            pagingPageNumber--;
            getNextPage();
        }

        function selectedID() {
            if (lastCreatedID > 0) return lastCreatedID;
            var item = pagingViewModel.selected();
            if (item == null) return null;
            return typeof item.AlertID == "function" ? item.AlertID() : item.AlertID;
        }

        function setDefaultFocus() {
            setTimeout(function () { $("#txtAlertName")[0].focus() }, 100);
        }

        function setNewItemMode() {
            lastAddStepID = 0;
            lastCreatedID = 0;
            pagingViewModel.select(-1, null);
            $("#txtAlertName")[0].value = "";
            $("#txtAlertDescr")[0].value = "";
            $("#txtAlertMessage")[0].value = "";
            $("#btnStepEdit")[0].className = "formButtonDisabled";
            $("#btnStepDelete")[0].className = "formButtonDisabled";
            pagingViewModel.alertObjectType(undefined);
            pagingViewModel.selectedAttribID(undefined);
            pagingViewModel.selectedAlertDeviceTypeID(undefined);
            pagingViewModel.selectedAlertDeviceModelID(undefined);
            pagingViewModel.selectedAlertDeviceID(undefined);
            pagingViewModel.selectedMultiAttribStateID(undefined);
            pagingViewModel.selectedCloseMultiAttribStateID(undefined);
            ko.mapping.fromJS([], {}, actionViewModel.alertAction);
        }

        function onSelectionChanged() {
            if (selectedID() != null) {
                lastAddStepID = 0;
                lastCreatedID = 0;
                $("#btnNew")[0].className = "formButton";
                $("#btnConfirm")[0].value = "§§BTN/SAVE";
                $("#btnDelete")[0].className = "formButton";

                if (pagingViewModel.selected().AlertDeviceTypeID)
                    pagingViewModel.alertObjectType(1);
                else if (pagingViewModel.selected().AlertDeviceModelID)
                    pagingViewModel.alertObjectType(2);
                else if (pagingViewModel.selected().AlertDeviceID)
                    pagingViewModel.alertObjectType(3);

                pagingViewModel.selectedAlertDeviceTypeID(pagingViewModel.selected().AlertDeviceTypeID);
                pagingViewModel.selectedAlertDeviceModelID(pagingViewModel.selected().AlertDeviceModelID);
                pagingViewModel.selectedAlertDeviceID(pagingViewModel.selected().AlertDeviceID);
                pagingViewModel.selectedAttribID(pagingViewModel.selected().AlertAttribID);
                pagingViewModel.selectedMultiAttribStateID(pagingViewModel.selected().AlertMultiAttribStateID);
                pagingViewModel.selectedCloseMultiAttribStateID(pagingViewModel.selected().AlertCloseMultiAttribStateID);

                alertActionGet();
            }
        }

        function btnOnNew() {
            setNewItemMode();
        }

        function btnOnStepAdd() {
            actionViewModel.select(-1, null);
            alertStepDescr = "";
            showStepDescrWindow(1);
        }

        function btnOnStepDescrOnConfirm() {
            if ($('#txtAlertActionText')[0].value.length > 64) {
                bootbox.alert("§§MSG/TOO_LONG");
                return;
            }
            updateAlertStep();
        }

        function btnOnStepDescrOnCancel() {
            hideStepDescrWindow();
        }

        function selectedStepID() {
            return actionViewModel.selected() ? actionViewModel.selected().AlertActionID() : lastAddStepID;
        }

        function selectedFileID() {
            return fileViewModel.selected() ? fileViewModel.selected().FileID() : 0;
        }

        function btnOnStepEdit() {
            showStepDescrWindow();
        }

        $(document).on('dblclick', ".trAlertStep", function (e) {
            btnOnStepEdit();
        });

        function alertStepUpdated(result) {
            ret = result;

            if (ret > 0) {
                $.alert(msgDataUpdated, { type: 'success' });
                lastAddStepID = result;
                selectedStepIndex = null;
                alertActionGet();
                hideStepDescrWindow();
                pagingPageNumber--;
                getNextPage();
            }
            else
                $.alert(msgDataUpdateError);
        }

        function updateAlertStep() {
            _api("GetIntObj", "AlertAction", "AlertActionUpd", {
                AlertActionID: selectedStepID(),
                AlertActionText: $("#txtAlertActionText")[0].value,
                AlertActionCommandTypeID: $("#ddlAlertActionCommandTypeID")[0].value,
                AlertActionAlertID: selectedID()
            }, alertStepUpdated);
        }

        function updateItem() {

            updMode = "upd";

            _api("GetIntObj", "Alert", "AlertUpd",{
                AlertID: selectedID(),
                AlertName: $("#txtAlertName")[0].value,
                AlertDescr: $("#txtAlertDescr")[0].value,
                AlertMessage: $("#txtAlertMessage")[0].value,
                AlertAttribID: $("#ddlAlertAttribID")[0].value,
                AlertDeviceID: $("#ddlAlertDeviceID")[0] != undefined ? $("#ddlAlertDeviceID")[0].value : 0,
                AlertDeviceTypeID: $("#ddlAlertDeviceTypeID")[0] != undefined ? $("#ddlAlertDeviceTypeID")[0].value : 0,
                AlertDeviceModelID: $("#ddlAlertDeviceModelID")[0] != undefined ? $("#ddlAlertDeviceModelID")[0].value : 0,
                AlertMultiAttribStateID: $("#ddlAlertMultiAttribStateID")[0].value,
                AlertCloseMultiAttribStateID: $("#ddlAlertCloseMultiAttribStateID")[0].value,
                AlertSiteID: _currentSiteID()
            }, itemUpd);
        }

        function btnOnConfirm() {
            var msg = "", item;

            if ($("#txtAlertName")[0].value == "") {
                msg = "§§MSG/NAME";
                item = $("#txtAlertName")[0];
            }
            else if ($("#txtAlertMessage")[0].value == "") {
                msg = "§§MSG/MSG"
                item = $("#txtAlertMessage")[0];
            }
            else if ($("#ddlAlertObject")[0].selectedIndex == 0) {
                msg = "§§MSG/SUBJECT"
                item = $("#ddlAlertObject")[0];
            }
            else if ($("#ddlAlertDeviceTypeID")[0] != undefined && $("#ddlAlertDeviceTypeID")[0].selectedIndex == 0) {
                msg = "§§MSG/DEV_TYPE"
                item = $("#ddlAlertDeviceTypeID")[0];
            }
            else if ($("#ddlAlertDeviceModelID")[0] != undefined && $("#ddlAlertDeviceModelID")[0].selectedIndex == 0) {
                msg = "§§MSG/DEV_MODEL"
                item = $("#ddlAlertDeviceModelID")[0];
            }
            else if ($("#ddlAlertDeviceID")[0] != undefined && $("#ddlAlertDeviceID")[0].selectedIndex == 0) {
                msg = "§§MSG/DEV"
                item = $("#ddlAlertDeviceID")[0];
            }
            else if ($("#ddlAlertAttribID")[0] != undefined && $("#ddlAlertAttribID")[0].selectedIndex == 0) {
                msg = "§§MSG/ATTRIB"
                item = $("#ddlAlertAttribID")[0];
            }
            else if ($("#ddlAlertMultiAttribStateID")[0].selectedIndex == 0) {
                msg = "§§MSG/ACTIVE"
                item = $("#ddlAlertMultiAttribStateID")[0];
            }
            else if ($("#ddlAlertCloseMultiAttribStateID")[0].selectedIndex == 0) {
                msg = "§§MSG/INACTIVE"
                item = $("#ddlAlertCloseMultiAttribStateID")[0];
            }

            if (msg != "")
                bootbox.alert(msg, function (result) { setTimeout(function () { item.focus() }, 100); });
            else
                updateItem();
        }

        function btnOnDelete() {
            updMode = "del";
            bootbox.confirm(msgItemDeleteConfirm, function (result) {
                if (result)
                    _api("GetInt", "Alert", "AlertDel", selectedID(), itemUpd);
            });
        }

        function stepDel(result) {
            ret = result;

            if (ret > 0) {
                $.alert(msgDataUpdated, { type: 'success' });
                actionViewModel.selectedIndex(undefined);
                selectedStepIndex = null;
                alertActionGet();
                $("#btnStepEdit")[0].className = "formButtonDisabled";
                $("#btnStepDelete")[0].className = "formButtonDisabled";
            }
            else
                $.alert(msgDataUpdateError);
        }

        function btnOnStepDelete() {
            bootbox.confirm(msgItemDeleteConfirm, function (result) {
                if (result) {
                    _api("GetInt", "AlertAction", "AlertActionDel", selectedStepID(), stepDel);
                }
            });
        }

        function onSearch() {
            bootbox.prompt({
                title: msgItemFind,
                value: searchText,
                callback: function (result) {
                    result != null ? $("#searchText_Reset").css("display", "inline") : $("#searchText_Reset").css("display", "none");
                    searchText = result;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            });
        }

        function showStepDescrWindow(reset) {

            if(reset){
                $("#txtAlertActionText")[0].value = "";
                $("#ddlAlertActionCommandTypeID")[0].selectedIndex = 0;
            }

            $("#divStepDescrWindow")[0].style.display = "block";
        }

        function hideStepDescrWindow() {
            $("#divStepDescrWindow")[0].style.display = "none";
        }

        function getItem(result) {

            if (result.length == 0)
                    $.alert(msgItemNotFound, { type: 'info' });
            else {
                $("#tblData")[0].style.visibility = "visible";
                $("#tdPaging")[0].style.visibility = "visible";
                $("#divEmpty")[0].style.visibility = "collapse";
            }

            items = result;

            if (typeof result[0] == "undefined")
                updatePagingCustom(0, 0, items, onSelectionChanged);
            else {
                if (pagingPageNumber > result[0].TotalPages)
                    pagingPageNumber--;

                updatePagingCustom(result[0].TotalCount, result[0].TotalPages, items, onSelectionChanged);
            }
        }

        function getNextPage() {
            pagingPageNumber++;
            _api("GetList", "Alert", "AlertGet", "0/" + _currentSiteID() + "/" + pagingPageNumber + "/" + pagingPageSize, getItem);
        }

        function getPrevPage() {
            pagingPageNumber--;
            _api("GetList", "Alert", "AlertGet", "0/" + _currentSiteID() + "/" + pagingPageNumber + "/" + pagingPageSize, getItem);
        }

        function getAlertAction(result) {
            ko.mapping.fromJS(result, {}, actionViewModel.alertAction);

            if (result.length > 0)
                $("#divStepEmpty")[0].style.visibility = "collapse";
            else
                $("#divStepEmpty")[0].style.visibility = "visible";
        }

        function alertActionGet() {

            loadingDetails = true;

            _api("GetList", "AlertAction", "AlertActionGet", "0/" + selectedID(), getAlertAction);

            $(document).ajaxStop(function () {
                $(this).unbind("ajaxStop");
                loadingDetails = false;
            });
        }

        function getStepFile(result) {
            stepFiles = result;
            ko.mapping.fromJS(stepFiles, {}, fileViewModel.File);

            if (stepFiles.length>0)
                $("#divFileEmpty")[0].style.visibility = "collapse";
            else
                $("#divFileEmpty")[0].style.visibility = "visible";

            setTimeout(function () { $("#tblFile").tableHeadFixer(); }, 100);
        }

        function alertStepFileGet(stepID) {
            _api("GetList", "File", "AlertStepFileGet", "0/0/" + stepID, getStepFile);
        }
        
        function getMultiAttribState(result) {
            multiAttribStates = result;
        }

        function getMultiAttrib(result) {
            multiAttribs = result;
        }

        function getCommandType(result) {
            commandTypes = result;
        }

        function getDeviceType(result) {
            deviceTypes = result;
        }

        function getDeviceModel(result) {
            deviceModels = result;
        }

        function getDevice(result) {
            devices = result;
        }

        function getDeviceTypeAttrib(result) {
            deviceTypeAttribs = result.filter(function (x) { return x.AttribMultiAttribID > 0 });
        }

        function getDeviceModelAttrib(result) {
            deviceModelAttribs = result.filter(function (x) { return x.AttribMultiAttribID > 0 });
        }

        function dataGet() {
            _api("GetList", "MultiAttrib", "MultiAttribGet", "0/0/0/NULL", getMultiAttrib);
            _api("GetList", "MultiAttribState", "MultiAttribStateGet", "0/0/0/0/0/NULL/NULL", getMultiAttribState);
            _api("GetList", "CommandType", "CommandTypeGet", "0/0/0/NULL", getCommandType);
            _api("GetList", "DeviceType", "DeviceTypeGet", "0/0/0/NULL", getDeviceType);
            _api("GetList", "DeviceModel", "DeviceModelGet", "0/0/0/NULL", getDeviceModel);
            _api("GetList", "Device", "DeviceGet", "0/0/" + _currentSiteID() + "/0/0/0/0/NULL/NULL/NULL/0/0", getDevice);
            _api("GetList", "AttribAssign", "AttribAssignDeviceTypeGet", "0/0", getDeviceTypeAttrib);
            _api("GetList", "AttribAssign", "AttribAssignDeviceModelGet", "0/0", getDeviceModelAttrib);
        }

        function ActionViewModel() {
            var self = this;
            self.alertAction = ko.observableArray([]);
            self.selected = ko.observable();
            self.selectedIndex = ko.observable();
            self.select = function (index, item) {
                self.selected(item);
                self.selectedIndex(index);
                lastAddStepID = 0;
                $("#btnStepEdit")[0].className = "formButton";
                $("#btnStepDelete")[0].className = "formButton";
            };
            return self;
        }

        function updatePagingCustom(totalCount, totalPages, data, selectionChanged) {
            pagingTotalCount = totalCount;
            pagingTotalPages = totalPages;
            pagingOnselectionChanged = selectionChanged;

            if (!pagingInitDone) {
                pagingData = data;
                pagingViewModel = buildPagingViewModel(data);
                pagingViewModel.multiAttrib = ko.observableArray(multiAttribs);
                pagingViewModel.multiAttribState = ko.observableArray(multiAttribStates);
                pagingViewModel.commandType = ko.observableArray(commandTypes);
                pagingViewModel.MultiAttribState = ko.observableArray(multiAttribStates);
                pagingViewModel.DeviceType = ko.observableArray(deviceTypes);
                pagingViewModel.DeviceModel = ko.observableArray(deviceModels);
                pagingViewModel.Device = ko.observableArray(devices);
                pagingViewModel.DeviceTypeAttribs = ko.observableArray(deviceTypeAttribs);
                pagingViewModel.DeviceModelAttribs = ko.observableArray(deviceModelAttribs);
                pagingViewModel.AlertObjects = ko.observableArray([
                                                    { AlertObjectID: 1, AlertObjectName: '§§OBJ/TYPE' },
                                                    { AlertObjectID: 2, AlertObjectName: '§§OBJ/MODEL' },
                                                    { AlertObjectID: 3, AlertObjectName: '§§OBJ/DEVICE' }]);

                pagingViewModel.alertObjectType = ko.observable();
                pagingViewModel.selectedAttribID = ko.observable();
                pagingViewModel.selectedMultiAttribStateID = ko.observable();
                pagingViewModel.selectedCloseMultiAttribStateID = ko.observable();
                pagingViewModel.selectedAlertDeviceTypeID = ko.observable();
                pagingViewModel.selectedAlertDeviceModelID = ko.observable();
                pagingViewModel.selectedAlertDeviceID = ko.observable();
                
                pagingViewModel.alertMultiAttribState = ko.computed(function () {
                    if (!self.selectedAttribID())
                        return null;

                    if (self.alertObjectType() == 1)
                        multiAttribID = self.DeviceTypeAttribs().filter(function (x) {
                            return x.AttribID == self.selectedAttribID();
                        })[0].AttribMultiAttribID;
                    else
                        multiAttribID = self.DeviceModelAttribs().filter(function (x) {
                            return x.AttribID == self.selectedAttribID();
                        })[0].AttribMultiAttribID;

                    return ko.utils.arrayFilter(self.MultiAttribState(), function (x) {
                        return (x.MultiAttribStateMultiAttribID === multiAttribID);
                    });
                }, this);

                pagingViewModel.alertAttrib = ko.computed(function () {
                    if (!self.alertObjectType())
                        return null;

                    var attribs;

                    if (self.alertObjectType() == 1) {
                        if (self.selectedAlertDeviceTypeID())
                            return ko.utils.arrayFilter(self.DeviceTypeAttribs(), function (x) {
                                return (x.AttribAssignDeviceTypeID === self.selectedAlertDeviceTypeID());
                            });
                        else
                            return null;
                    }
                    if (self.alertObjectType() == 2) {
                        if (self.selectedAlertDeviceModelID())
                            return ko.utils.arrayFilter(self.DeviceModelAttribs(), function (x) {
                                return (x.DeviceModelID === self.selectedAlertDeviceModelID());
                            });
                        else
                            return null;
                    }
                    if (self.alertObjectType() == 3) {
                        if (self.selectedAlertDeviceID()) {
                            modelID = devices.filter(function (x) { return x.DeviceID == self.selectedAlertDeviceID(); })[0].DeviceDeviceModelID;
                            return ko.utils.arrayFilter(self.DeviceModelAttribs(), function (x) {
                                return (x.DeviceModelID === modelID);
                            });
                        }
                        else
                            return null;
                    }

                }, this);

                //pagingViewModel.filteredMultiAttribState = ko.computed(function () {
                //    if (!self.selectedMultiAttribID())
                //        return self.multiAttribState();

                //    return ko.utils.arrayFilter(self.multiAttribState(), function (x) {
                //        return (x.MultiAttribStateMultiAttribID === self.selectedMultiAttribID());
                //    });
                //}, this);

                actionViewModel = new ActionViewModel();

                var viewModel = {
                    paging: pagingViewModel,
                    action: actionViewModel
                };

                ko.applyBindings(viewModel, $("#tblPaging")[0]);
                ko.applyBindings(viewModel, $("#divStepDescrWindow")[0]);
                pagingInitDone = true;
            }
            else {
                pagingData = data;
                pagingViewModel.page(pagingData);

                if (pagingPageNumber == 1)
                    pagingPageOffset = 0;

                pagingViewModel.pageIndex(pagingPageNumber - 1);
                pagingViewModel.update.valueHasMutated();
            }
        }

        $(document).ready(function () {

            if (_currentSiteID() == -1)
                document.location = "Default.aspx";

            dataGet();

            $(document).ajaxStop(function () {
                $(this).unbind("ajaxStop");
                pagingPageSize = pageSize;
                getNextPage();
                setDefaultFocus();
            });
        });

    </script>
    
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

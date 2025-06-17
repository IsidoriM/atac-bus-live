<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="ConfigAttrib.aspx.cs" Inherits="Landscape.Web.ConfigAttrib" %>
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
                            <th onclick="onIDSearch()">§§TBL/ID&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchIDText_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchIDText');" src="img/closeRed.png"/>
                            </th>
                            <th onclick="onSearch()">§§TBL/NAME&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchText_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchText');" src="img/closeRed.png"/>
                            </th>
                            <th>Tipo</th>
                        </tr>
                    </thead>
                    <tbody data-bind="foreach: page">          
                        <tr style="line-height:2vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">
                            <td style="width:6vw" data-bind="text: AttribID"></td>
                            <td style="width:20vw" data-bind="text: AttribName"></td>
                            <td data-bind="text: ValueTypeName"></td>
                        </tr>
                    </tbody>
                </table>
            </td>
            <td style="vertical-align: top; display: inline-block;">
                <table border="0" class="formTable">
                    <tr>
                        <td class="formLabel">§§TBL/NAME</td>
                        <td><input id="txtAttribName"  class="formInput" style="width:100%" type="text" data-bind="value: selected() ? selected().AttribName : ''" /></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/DESCR</td>
                        <td><input id="txtAttribDescr" class="formInput" style="width:100%" type="text" data-bind="value: selected() ? selected().AttribDescr : ''"/></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/DATA_TYPE</td>
                         <td><select id="ddlAttribValueTypeID" class="formInput" data-bind="options: ValueType, optionsText: 'ValueTypeName', optionsValue: 'ValueTypeID', value: selected() ? selected().AttribValueTypeID : 0, optionsCaption: selCaption"></select></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/MULTIATTR</td>
                         <td><select id="ddlAttribMultiAttribID" class="formInput" data-bind="options: MultiAttrib, optionsText: 'MultiAttribName', optionsValue: 'MultiAttribID', value: selected() ? selected().AttribMultiAttribID : 0, optionsCaption: selCaptionOptional"></select></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/MAX_LEN</td>
                        <td><input id="txtAttribValueTextMaxLength" class="formInput" style="width:100%" type="text" data-bind="value: selected() ? selected().AttribValueTextMaxLength : ''" /></td>
                    </tr>
                     <tr>
                        <td class="formLabel">§§TBL/PML_MANAG</td>
                        <td style="text-align:left"><input id="chkAttribFromPML" class="formCheckbox" type="checkbox" data-bind="checked: selected() ? selected().AttribFromPML : 0"/></td>
                    </tr>
                     <tr>
                        <td class="formLabel">§§TBL/STATS</td>
                        <td style="text-align:left"><input id="chkAttribValueStat" class="formCheckbox" type="checkbox" data-bind="checked: selected() ? selected().AttribValueStat : 0"/></td>
                    </tr>
                    <tr>
                        <td colspan="2" style="text-align:center;">
                            <input type="button" class="formButton" id="btnConfirm" value="§§BTN/CREATE" onclick="btnOnConfirm();"/>
                            &nbsp;
                            <input type="button" class="formButtonDisabled" id="btnDelete" value="§§BTN/DEL" onclick="btnOnDelete();"/>
                        </td>
                    </tr>
                </table>
                <br/><br/>
                <input type="button" class="formButton" id="btnNew" value="§§BTN/NEW" style="width:10vw; visibility:hidden" onclick="btnOnNew();"/>
            </td>
        </tr>
        <tr style="vertical-align:bottom; text-align:center">
            <td id="tdPaging" class="counter-table">
                <!--ko paging-control: { pageIndex: pageIndex, itemCount: itemCount, perPage: perPage }--><!--/ko-->
            </td>
        </tr>
    </table>

    <script id="paging-control" type="text/html"></script>
  
    <script id="jsbin-javascript">

        var items;
        var pageSize = 14;
        var imgOk = false;
        var searchText = null;
        var searchIDText = 0;

        //RDD search
        var searchFilterDeafult = {
            "searchText": null,
            "searchIDText": 0
        };
        function searchFilterDeafultReset(elem, param) {
            eval(param + "=" + searchFilterDeafult[param]);
            $(elem).css("display", "none");
            pagingPageNumber = 0;
            getNextPage();
        }
        
        var ValueTypes;
        var MultiAttribs;
        var buildVmEval = "";

        document.getElementById("paging-control").innerHTML = pagingControlStr;

        function itemUpd(result) {
            ret = result;

            if (ret > 0) {
                $.alert(msgDataUpdated, { type: 'success' });
                setNewItemMode();
            }
            else
                $.alert(msgDataUpdateError);

            pagingPageNumber--;
            getNextPage();
        }

        function selectedID() {
            var item = pagingViewModel.selected();
            if (item == null) return null;
            return typeof item.AttribID == "function" ? item.AttribID() : item.AttribID;
        }

        function setDefaultFocus() {
            setTimeout(function () { $("#txtAttribName")[0].focus() }, 100);
        }

        function setNewItemMode() {
            pagingViewModel.select(-1, null);

            $("#txtAttribName")[0].value = "";
            $("#txtAttribDescr")[0].value = "";
            $("#ddlAttribValueTypeID")[0].selectedIndex = 0;
            $("#ddlAttribMultiAttribID")[0].selectedIndex = 0;
            $("#txtAttribValueTextMaxLength")[0].value = "";
            $("#chkAttribFromPML")[0].checked = 0;
            $("#chkAttribValueStat")[0].checked = 0;

            $("#btnNew")[0].style.visibility = "hidden";
            $("#btnConfirm")[0].value = "§§BTN/CREATE";
            $("#btnDelete")[0].className = "formButtonDisabled";
            setDefaultFocus();
        }

        function onSelectionChanged() {
            if (selectedID() != null) {
                $("#btnNew")[0].style.visibility = "visible";
                $("#btnConfirm")[0].value = "§§BTN/SAVE";
                $("#btnDelete")[0].className = "formButton";
                $("#ddlAttribMultiAttribID")[0].selectedIndex = 0;
            }
            enableMultiAttribToggle();

        }

        function btnOnNew() {
            setNewItemMode();
        }

        function updateItem() {
            _api("GetIntObj", "Attrib", "AttribUpd",{
                    AttribID: selectedID(),
                    AttribName: $("#txtAttribName")[0].value,
                    AttribDescr: $("#txtAttribDescr")[0].value,
                    AttribValueTypeID: $("#ddlAttribValueTypeID")[0].value,
                    AttribMultiAttribID: $("#ddlAttribMultiAttribID")[0].value,
                    AttribValueTextMaxLength: $("#txtAttribValueTextMaxLength")[0].value,
                    AttribFromPML: $("#chkAttribFromPML")[0].checked,
                    AttribValueStat: $("#chkAttribValueStat")[0].checked
                }, itemUpd);
        }

        function multiAttribChkAdd(result)
        {
            if(result==0)
                updateItem();
            else
                bootbox.alert("§§MSG/ASSIGNED",
                                function (result) { setTimeout(function () { $("#ddlAttribMultiAttribID")[0].focus() }, 100); });
        }

        function btnOnConfirm() {
            var msg = "", item;

            if ($("#txtAttribName")[0].value == "") {
                msg = "§§MSG/SELECT_ATTRIB";
                item = $("#txtAttribName")[0];
            }
            else if ($("#ddlAttribValueTypeID")[0].selectedIndex == 0) {
                msg = "§§MSG/SELECT_TYPE";
                item = $("#ddlAttribValueTypeID")[0];
            }
            else if ($("#ddlAttribValueTypeID")[0].value == multiAttribValueTypeID &&
                       $("#ddlAttribMultiAttribID")[0].selectedIndex == 0) {
                msg = "§§MSG/SELECT_MATTRIB";
                item = $("#ddlAttribMultiAttribID")[0];
            }
            else if ($("#txtAttribValueTextMaxLength")[0].value != "" && !isInt($("#txtAttribValueTextMaxLength")[0].value)) {
                msg = "§§MSG/SELECT_MAXLEN";
                item = $("#txtAttribValueTextMaxLength")[0];
            }

            if (msg != "")
                bootbox.alert(msg, function (result) { setTimeout(function () { item.focus() }, 100); });
            else
                if ($("#ddlAttribMultiAttribID")[0].selectedIndex == 0)
                    updateItem();
                else {
                    var id = selectedID();
                    if (id == null) id = "0";
                    _api("GetInt", "MultiAttrib", "MultiAttribChkAdd", $("#ddlAttribMultiAttribID")[0].value + "/" + id, multiAttribChkAdd);
                }
        }

        function btnOnDelete() {
            bootbox.confirm(msgItemDeleteConfirm, function (result) {
                if (result)
                    _api("GetInt", "Attrib", "AttribDel", selectedID(), itemUpd);
            });
        }

        function onIDSearch() {
            bootbox.prompt({
                title: msgItemFind,
                value: searchIDText == 0 ? "" : searchIDText,
                callback: function (result) {
                    result != null ? $("#searchIDText_Reset").css("display", "inline") : $("#searchIDText_Reset").css("display", "none");
                    searchIDText = result;
                    pagingPageNumber = 0;
                    getNextPage();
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

        function enableMultiAttribToggle()
        {
            if ($("#ddlAttribValueTypeID")[0].value == multiAttribValueTypeID)
                $("#ddlAttribMultiAttribID")[0].className = "formInput";
            else
                $("#ddlAttribMultiAttribID")[0].className = "formInputDisabled";
        }

        $("#ddlAttribValueTypeID").change(function () {
            enableMultiAttribToggle();
        });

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
                updatePaging(0, 0, items, onSelectionChanged, buildVmEval);
            else {
                if (pagingPageNumber > result[0].TotalPages)
                    pagingPageNumber--;

                updatePaging(result[0].TotalCount, result[0].TotalPages, items, onSelectionChanged, buildVmEval);
            }
        }

        function getNextPage() {
            pagingPageNumber++;
            _api("GetList", "Attrib", "AttribGet", searchIDText + "/0/" + pagingPageNumber + "/" + pagingPageSize + "/" + searchText, getItem);
        }

        function getPrevPage() {
            pagingPageNumber--;
            _api("GetList", "Attrib", "AttribGet", searchIDText + "/0/" + pagingPageNumber + "/" + pagingPageSize + "/" + searchText, getItem);
        }

        function getMultiAttrib(result){
            MultiAttribs = result;
            buildVmEval =   "self.ValueType = ko.observableArray(" + JSON.stringify(ValueTypes) + ");" +
                            "self.MultiAttrib = ko.observableArray(" + JSON.stringify(MultiAttribs) + ");";

            pagingPageSize = pageSize;
            getNextPage();
            setDefaultFocus();
        }

        function getValueType(result)
        {
            ValueTypes = result;
            _api("GetList", "MultiAttrib", "MultiAttribGet", "0/0/0/NULL", getMultiAttrib);
        }

        function getData()
        {
            _api("GetList", "ValueType", "ValueTypeGet", "0/0/0/NULL", getValueType);
        }

        $(document).ready(function () {
            getData();
        });

    </script>
    
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentInfo" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="ContentAlarms" runat="server">
    <uc1:NavMenu runat="server" ID="NavMenu" />

    <script type="text/javascript">
        $(document).ready(function () {
            //RDD bugfix
            initSysConfigMenu();
            //initAnagConfigMenu();
        });
    </script>
</asp:Content>

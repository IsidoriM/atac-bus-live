<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="ConfigPlan.aspx.cs" Inherits="Landscape.Web.ConfigPlan" %>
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
                            <th onclick="onSearch()">§§TBL/NAME&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchText_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchText');" src="img/closeRed.png"/>
                            </th>
                            <th onclick="onSearchSite()">§§TBL/SITE&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchSiteText_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchSiteText');" src="img/closeRed.png"/>
                            </th>
                        </tr>
                    </thead>
                    <tbody data-bind="foreach: page">          
                        <tr style="line-height:2vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">
                            <td style="width:4vw" data-bind="text: PlanID"></td>
                            <td style="width:13vw" data-bind="text: PlanName"></td>
                            <td style="width:13vw" data-bind="text: SiteName"></td>
                        </tr>
                    </tbody>
                </table>
            </td>
            <td style="vertical-align: top; display: inline-block;">
                <table border="0" class="formTable">
                    <tr>
                        <td class="formLabel">§§TBL/NAME</td>
                        <td><input id="txtPlanName"  class="formInput" style="width:100%" type="text" data-bind="value: selected() ? selected().PlanName : ''" /></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/DESCR</td>
                        <td><input id="txtPlanDescr" class="formInput" style="width:100%" type="text" data-bind="value: selected() ? selected().PlanDescr : ''"/></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/SITE</td>
                         <td><select id="ddlPlanSiteID" class="formInput" data-bind="options: Site, optionsText: 'SiteName', optionsValue: 'SiteID', value: selected() ? selected().PlanSiteID : 0, optionsCaption: selCaption"></select></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/IMG</td>
                        <td>
                            <input class="formInput" type="file" id="files" name="files[]" style="margin-top:5px" />
                            <img id="imgPlanImage" style="height:10vw"/>
                        </td>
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
            <td id="tdPaging">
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
        var searchSiteText = null;
        var maxImageWidth = 8000;
        var maxImageSize = 3;

        //RDD search
        var searchFilterDeafult = {
            "searchText": null,
            "searchSiteText": null
        };
        function searchFilterDeafultReset(elem, param) {
            eval(param + "=" + searchFilterDeafult[param]);
            $(elem).css("display", "none");
            pagingPageNumber = 0;
            getNextPage();
        }

        var buildVmEval;

        document.getElementById("paging-control").innerHTML = pagingControlStr;

        function validateForm(){
            document.getElementById("paging-control")
        }

        function itemUpd(result) {
            ret = result;

            if (ret > 0) {
                $.alert(msgDataUpdated, { type: 'success' });
                setNewItemMode();
            }
            else if (ret==-2)
                bootbox.alert("File non valido o risoluzione troppo alta");
            else
                $.alert(msgDataUpdateError);

            pagingPageNumber--;
            getNextPage();
        }

        function selectedID(){
            var item = pagingViewModel.selected();
            if (item == null) return null;
            return typeof item.PlanID == "function" ? item.PlanID() : item.PlanID;
        }

        function setDefaultFocus(){
            setTimeout(function () { $("#txtPlanName")[0].focus() }, 100);
        }

        function setNewItemMode(){
            pagingViewModel.select(-1, null);

            $("#txtPlanName")[0].value = "";
            $("#txtPlanDescr")[0].value = "";
            $("#ddlPlanSiteID")[0].selectedIndex = 0;
            $("#files")[0].value = "";
            $("#imgPlanImage")[0].src = emptyImageSrc;
            $("#btnNew")[0].style.visibility = "hidden";
            $("#btnConfirm")[0].value = "§§BTN/CREATE";
            $("#btnDelete")[0].className = "formButtonDisabled";
            setDefaultFocus();
        }

        function getPlanImg(result){
            if (result == -1)
                return;

            imgData = result[0].PlanImage;
            $("#imgPlanImage")[0].src = 'data:image;base64,' + imgData;
        }

        function onSelectionChanged(){
            if (selectedID() != null) {
                $("#btnNew")[0].style.visibility = "visible";
                $("#btnConfirm")[0].value = "§§BTN/SAVE";
                $("#btnDelete")[0].className = "formButton";

                _api("getList", "Plan", "PlanImgGet", selectedID()+"/0", getPlanImg);
            }
        }

        function btnOnNew(){
            setNewItemMode();
        }

        function updateItem(){
            _api("GetIntObj", "Plan", "PlanUpd",{
                    PlanID: selectedID(),
                    PlanName: $("#txtPlanName")[0].value,
                    PlanDescr: $("#txtPlanDescr")[0].value,
                    PlanSiteID: $("#ddlPlanSiteID")[0].value,
                    PlanImage: getBase64Data($("#imgPlanImage")[0].src)
                }, itemUpd);
        }

        function btnOnConfirm(){
            var msg = "", item;

            if ($("#txtPlanName")[0].value == "") {
                msg = "§§MSG/SELECT_PLAN";
                item = $("#txtPlanName")[0];
            }
            else if ($("#ddlPlanSiteID")[0].selectedIndex == 0) {
                msg = "§§MSG/SELECT_SITE";
                item = $("#ddlPlanSiteID")[0];
            }
            else if ($("#imgPlanImage")[0].src.length < 128) {
                msg = "§§MSG/SELECT_IMG";
                item = $("#files")[0];
            }
            else if ($("#files")[0].value != "" && !imgOk) {
                msg = "§§MSG/IMG_ERROR";
                item = $("#files")[0];
            }

            if (msg != "")
                bootbox.alert(msg, function (result) { setTimeout(function () { item.focus() }, 100); });
            else
                updateItem();
        }

        function btnOnDelete()
        {
            bootbox.confirm(msgItemDeleteConfirm, function (result) {

                if (result)
                    _api("GetInt", "Plan", "PlanDel", selectedID(), itemUpd);
            });
        }

        function onSearch()
        {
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

        function onSearchSite() {
            bootbox.prompt({
                title: msgItemFind,
                value: searchSiteText,
                callback: function (result) {
                    result != null ? $("#searchSiteText_Reset").css("display", "inline") : $("#searchSiteText_Reset").css("display", "none");
                    searchSiteText = result;
                    pagingPageNumber = 0;
                    getNextPage();
                }
            });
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
                updatePaging(0, 0, items, onSelectionChanged, buildVmEval);
            else {
                if (pagingPageNumber > result[0].TotalPages)
                    pagingPageNumber--;

                updatePaging(result[0].TotalCount, result[0].TotalPages, items, onSelectionChanged, buildVmEval);
            }
        }

        function getNextPage()
        {
            pagingPageNumber++;
            _api("GetList", "Plan", "PlanGet", "0/0/" + pagingPageNumber + "/" + pagingPageSize + "/" + searchText + "/" + searchSiteText, getItem);
        }

        function getPrevPage() {
            pagingPageNumber--;
            _api("GetList", "Plan", "PlanGet", "0/0/" + pagingPageNumber + "/" + pagingPageSize + "/" + searchText+ "/" + searchSiteText, getItem);
        }

        function getSite(result) {
            sites = result;
        }

        function dataGet() {
            _api("getList", "Site", "SiteGet", "0/0/0/NULL", getSite);
        }

        function onFileSelect(evt) {
            var files = evt.target.files;

            for (var i = 0, f; f = files[i]; i++) {

                if (!f.type.match('image.*')) {

                    imgOk = false;
                    continue;
                }

                var reader = new FileReader();

                reader.onload = (function (theFile) {
                    return function (e) {

                        var image = new Image();
                        image.src = e.target.result;

                        if (image.width > maxImageWidth || image.height > maxImageWidth) {
                            bootbox.alert("§§MSG/IMG_WIDTH " + maxImageWidth + " pixels.");
                            return;
                        }
                        if (e.loaded/1000000 > maxImageSize) {
                            bootbox.alert("§§MSG/IMG_SIZE " + maxImageSize + "MB.");
                            return;
                        }

                        $("#imgPlanImage")[0].src = e.target.result;
                        imgOk = true;
                    };
                })(f);

                reader.readAsDataURL(f);
            }
        }

        $(document).ready(function () {

            dataGet();

            $(document).ajaxStop(function () {
                $(this).unbind("ajaxStop");
                buildVmEval = "self.Site = ko.observableArray(" + JSON.stringify(sites) + ");";
                pagingPageSize = pageSize;
                getNextPage();
                setDefaultFocus();
                $("#files")[0].addEventListener('change', onFileSelect, false);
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

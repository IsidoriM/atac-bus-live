<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="ConfigIcon.aspx.cs" Inherits="Landscape.Web.ConfigIcon" %>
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
                        <tr><th>§§TBL/ID</th>
                            <th onclick="onSearch()">§§TBL/NAME&nbsp;
                                <img src="img/search.png" style="height:13px"/>&nbsp;
                                <img id="searchText_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchText');" src="img/closeRed.png"/>
                            </th>
                            <th>§§TBL/ICON</th
                        </tr>
                    </thead>
                    <tbody data-bind="foreach: page">          
                        <tr style="line-height:3vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">
                            <td style="width:4vw" data-bind="text: IconID"></td>
                            <td style="width:15vw" data-bind="text: IconName"></td>
                            <td><img style="width:2vw" data-bind="attr: { src: 'data:image;base64,' + iconImg($index()) }"/></td>     
                        </tr>
                    </tbody>
                </table>
            </td>
            <td style="vertical-align: top; display: inline-block;">
                <table border="0" class="formTable">
                    <tr>
                        <td class="formLabel">§§TBL/NAME</td>
                        <td><input id="txtIconName"  class="formInput" style="width:100%" type="text" data-bind="value: selected() ? selected().IconName : ''" /></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/DESCR</td>
                        <td><input id="txtIconDescr" class="formInput" style="width:100%" type="text" data-bind="value: selected() ? selected().IconDescr : ''"/></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/ICON</td>
                        <td>
                            <input class="formInput" type="file" id="files" name="files[]" style="margin-top:5px" />
                            <img id="imgIcon" style="height:6vw" data-bind="attr: { src: selectedIndex() > -1 ? 'data:image;base64,' + iconImg(selectedIndex()) : emptyImageSrc }"/>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" style="text-align:center">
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
        
        var icons;
        var pageSize = 9;
        var imgOk = false;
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

        document.getElementById("paging-control").innerHTML = pagingControlStr;

        function validateForm()
        {
            document.getElementById("paging-control")
        }

        function iconUpd(result) {
            ret = result;

            if (ret > 0) {
                $.alert(msgDataUpdated, { type: 'success' });
                _getIcons();
                setNewItemMode();
            }
            else
                $.alert(msgDataUpdateError);

            pagingPageNumber--;
            getNextPage();
        }

        function selectedID()
        {
            var item = pagingViewModel.selected();
            if (item == null) return null;
            return typeof item.IconID == "function" ? item.IconID() : item.IconID;
        }

        function setDefaultFocus()
        {
            setTimeout(function () { $("#txtIconName")[0].focus() }, 100);
        }

        function setNewItemMode()
        {
            pagingViewModel.select(-1, null);

            $("#txtIconName")[0].value = "";
            $("#txtIconDescr")[0].value = "";
            $("#files")[0].value = "";
            $("#btnNew")[0].style.visibility = "hidden";
            $("#btnConfirm")[0].value = "§§BTN/CREATE";
            $("#btnDelete")[0].className = "formButtonDisabled";
            setDefaultFocus();
        }

        function onSelectionChanged()
        {
            if (selectedID() != null) {
                $("#btnNew")[0].style.visibility = "visible";
                $("#btnConfirm")[0].value = "§§BTN/SAVE";
                $("#btnDelete")[0].className = "formButton";
            }
        }

        function btnOnNew()
        {
            setNewItemMode();
        }

        function updateItem()
        {
            _api("GetIntObj", "Icon", "IconUpd",
                {
                    IconID: selectedID(),
                    IconName: $("#txtIconName")[0].value,
                    IconDescr: $("#txtIconDescr")[0].value,
                    IconImg: getBase64Data($("#imgIcon")[0].src)
                }, iconUpd);
        }

        function btnOnConfirm()
        {
            var msg = "", item;

            if ($("#txtIconName")[0].value == "") {
                msg = "§§MSG/SELECT_NAME";
                item = $("#txtIconName")[0];
            }
            else if ($("#imgIcon")[0].src.length<128) {
                msg = "§§MSG/SELECT_IMG";
                item = $("#files")[0];
            }
            else if ($("#files")[0].value != "" && !imgOk) {
                msg = "§§MSG/IMG_ERR";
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
                    _api("GetInt", "Icon", "IconDel", selectedID(), iconUpd);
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

        function getIcon(result) {

            if (result.length == 0) 
                    $.alert(msgItemNotFound, { type: 'info' });
            else {
                $("#tblData")[0].style.visibility = "visible";
                $("#tdPaging")[0].style.visibility = "visible";
                $("#divEmpty")[0].style.visibility = "collapse";
            }
                
            icons = result;

            if (typeof result[0] == "undefined")
                updatePaging(0, 0, icons, onSelectionChanged);
            else {
                if (pagingPageNumber > result[0].TotalPages)
                    pagingPageNumber--;

                updatePaging(result[0].TotalCount, result[0].TotalPages, icons, onSelectionChanged);
            }
        }

        function getNextPage()
        {
            pagingPageNumber++;
            _api("GetList", "Icon", "IconGet", "0/1/" + pagingPageNumber + "/" + pagingPageSize + "/" + searchText, getIcon);
        }

        function getPrevPage() {
            pagingPageNumber--;
            _api("GetList", "Icon", "IconGet", "0/1/" + pagingPageNumber + "/" + pagingPageSize + "/" + searchText, getIcon);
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
                        $("#imgIcon")[0].src = e.target.result;
                        imgOk = true;
                    };
                })(f);

                reader.readAsDataURL(f);
            }
        }

        $(document).ready(function () {
            pagingPageSize = pageSize;
            getNextPage();
            $("#files")[0].addEventListener('change', onFileSelect, false);
            setDefaultFocus();
        });
   
    </script>
    
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentInfo" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="ContentAlarms" runat="server">
    <uc1:NavMenu runat="server" ID="NavMenu" />

    <script type="text/javascript">
        $(document).ready(function () {
            initSysConfigMenu();
        });
    </script>
</asp:Content>

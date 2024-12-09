<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="ConfigView.aspx.cs" Inherits="Landscape.Web.ConfigView" %>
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
            <td class="LabelBig" colspan="1" style="text-align:center;">§§TBL/TITLE</td>
            <td rowspan="3" style="text-align:center;">
                <table border="0" class="formTable" style="margin-top:-15vw; margin-left:10vw; z-index:1">
                    <tr>
                        <td class="formLabel">§§TBL/NAME</td>
                        <td><input id="txtViewName"  class="formInput" style="width:100%" type="text" data-bind="value: selected() ? selected().ViewName : ''" /></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/DESCR</td>
                        <td><input id="txtViewDescr" class="formInput" style="width:100%" type="text" data-bind="value: selected() ? selected().ViewDescr : ''"/></td>
                    </tr>
                    <tr>
                        <td class="formLabel">
                            Layout
                        </td>
                        <td>
                            <fieldset id="ddlLayoutDisable">
                                <div id="ddlLayout" class="btn-group bootstrap-select" style="width:100%">
                                    <button type="button" style="width:100%" class="btn btn-default" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">
                                        <span id="ddlLayoutName">...</span>
                                    </button>
    
                                    <ul class="dropdown-menu scrollable-menu" data-bind="foreach: ViewLayouts" style="height: auto;max-height: 30vh;overflow-x: hidden;">
                                        <li >
                                            <a href="#" class="aSelLayout" data-bind="attr: {name: ViewLayoutID}" style="padding: 3px 5px;">
                                                <img style="width: 3vw" data-bind="attr: { src: ViewLayoutThumb ? 'data:image;base64,' + ViewLayoutThumb : emptyImageSrc }">
                                                <span data-bind="html: ViewLayoutName"></span>
                                            </a>
                                        </li>
                                 
                                    </ul>
                                </div>
                            </fieldset>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" style="text-align:center;">
                            <input type="button" class="formButton" id="btnConfirm" value="§§BTN/CREATE" onclick="btnOnConfirm();"/>
                            &nbsp;
                            <input type="button" class="formButton" id="btnEdit" value="§§BTN/CONFIG" onclick="btnOnEdit();"/>
                            &nbsp;
                            <input type="button" class="formButtonDisabled" id="btnDelete" value="§§BTN/DEL" onclick="btnOnDelete();"/>
                        </td>
                    </tr>
                </table>
                <br/><br/>
                <input type="button" class="formButton" id="btnNew" value="§§BTN/NEW" style="width:10vw; visibility:hidden" onclick="btnOnNew();"/>
            </td>
        </tr>
        
        <tr style="text-align:center">
            <td colspan="1" style="vertical-align:top;height:32vw;">
                 <div id="divEmpty" class="formLabel" style="visibility:collapse; position:absolute;">&nbsp;§§MSG/EMPTY</div>
                 <table id="tblData" class="dataTable" style="width:98%; min-width:20vw; margin: 0 auto;vertical-align:top;">
                    <thead>
                        <tr>
                            <th>§§TBL/ID</th>
                            <th onclick="onSearch()">§§TBL/NAME&nbsp;<img src="img/search.png" style="height:13px"/></th>
                            <th>§§TBL/DESCR</th>
                        </tr>
                    </thead>
                    <tbody data-bind="foreach: page">          
                        <tr style="line-height:2vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">
                            <td style="width:4vw" data-bind="text: ViewID"></td>
                            <td style="width:15vw" data-bind="text: ViewName"></td>
                            <td data-bind="text: ViewDescr"></td>
                        </tr>
                    </tbody>
                </table>
            </td>
        </tr>
        <tr style="vertical-align:bottom; text-align:center">
            <td id="tdPaging">
                <!--ko paging-control: { pageIndex: pageIndex, itemCount: itemCount, perPage: perPage }--><!--/ko-->
            </td>
        </tr>
    </table>

    <div id="selectCam" style="display:none; position:absolute; left:50%; top:50%; z-index: 99999">
        <table>
            <tr>
                <td style="display:table-row;">
                     <select id="ddlDeviceID" data-bind="selectize: camDevs, value: selDevID" placeholder="<§§MSG/SELECT_CAM>" style="position:relative; width: 25vw;"></select>
                </td>
                <td>
                    &nbsp;<img src="img/close.png" title="Chiudi" style="left:-17px; top:-28px; width:0.6vw; vertical-align:middle;position:relative;box-shadow: 8px 8px 8px #999; opacity:0.5" onclick="onSelectCamClose();" />
                </td>
            </tr>
        </table>
       
    </div>

    <div id="divViewWindow" style="display:none;left:3%;top:5%;z-index:9999" class="WindowDark">

        <table style="width:100%; height:100%" border="0">
            <tr style="height:1%; cursor:default" id="divCamWindowTitle">
                <td id="tdViewTitle" class="formLabel" style="font-size:1.2vw;"></td>
                <td style="text-align:right">
                    <img id="viewWindow" src="img/closeWhite.png" title="§§BTN/CLOSE" style="width:1vw;vertical-align:middle;position:relative" />
                </td>
            </tr>
            <tr>
                <td colspan="3" style="text-align:center">
                    <div id="divViewContainer" style="background-color:black; position: relative">&nbsp;</div>
                </td>
            </tr>
        </table>
    </div>

    <script id="paging-control" type="text/html"></script>
  
     <% #if DEBUG %>
        <script type="text/javascript" src="js/pages/configView.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
        <script type="text/javascript" src="dist/pages/configView.min.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #endif %>
    
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentInfo" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="ContentAlarms" runat="server">
    <uc1:NavMenu runat="server" ID="NavMenu1" />

    <script type="text/javascript">
        $(document).ready(function () {
            initAnagConfigMenu();
        });
    </script>
</asp:Content>

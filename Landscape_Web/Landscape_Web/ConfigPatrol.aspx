<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="ConfigPatrol.aspx.cs" Inherits="Landscape.Web.ConfigPatrol" %>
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
                <table style="margin-top:-11vh;margin-left:8vw" border="0">
                    <tr style="height:10vh">
                        <td style="vertical-align:top;">
                            <table border="0" class="formTable" style="margin-left:0vw; margin-top:-0.7vw"> 
                                <tr>
                                    <td class="formLabel" style="width:10vw">§§TBL/NAME</td>
                                    <td><input id="txtPatrolName"  class="formInput" style="width:100%" type="text" data-bind="value: selected() ? selected().PatrolName : ''" /></td>
                                </tr>
                                <tr>
                                    <td class="formLabel">§§TBL/DURATION</td>
                                    <td><input id="txtPatrolTime" class="formInput" style="width:100%" type="text" data-bind="value: selected() ? selected().PatrolTime : ''"/></td>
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
                        <td data-bind="with: patrol" style="vertical-align:top">
                            <div id="divStepEmpty" class="formLabel"  style="margin-left:6vw; visibility:collapse; position:absolute"><br/><br/>§§MSG/ASS</div>
                            <div style="height:17vw; width:100%; margin-top:2vh" data-bind="if: $root.patrol.patrolView().length > 0">
                                <table id="stepTable" class="dataTable" style="margin: 0 auto; width:99%; min-width:20vw" border="0">
                                    <thead>
                                        <tr style="background-color:#092f56">
                                            <th colspan="6">
                                                <span class="">§§TBL/ELEMENTS</span>
                                            </th>
                                        </tr>
                                    </thead>
                                    <tbody data-bind="foreach: patrolView">          
                                        <tr class="trProcedureStep" style="line-height:1.5vw" data-bind="click: $root.patrol.selectPatrolView.bind($data, $index()), css: { dataTableSelectedRow: $root.patrol.selectedPatrolView() === $data }">
                                            <td data-bind="text: ObjName"></td>
                                            <td>
                                                <div style="display: inline-block">
                                                    <img src="img/arrowUp.png" style="width:1vw" data-bind="attr: { id: 'imgUpStep' + PatrolViewID }" title="§§TBL/MOVE_UP" class="imgUpStep"  />
                                                    &nbsp;
                                                    <img src="img/arrowDown.png" style="width:1vw" data-bind="attr: { id: 'imgDownStep' + PatrolViewID }" title="§§TBL/MOVE_DOWN" class="imgDownStep"  />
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
                            <input type="button" class="formButtonDisabled" id="btnStepDelete" value="§§BTN/DEL" onclick="btnOnPatrolViewDelete();"/>
                            &nbsp;
                            <input type="button" class="formButtonDisabled" id="btnStepAdd" value="§§BTN/NEW" onclick="btnOnStepAdd();"/>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr style="text-align:center">
            <td colspan="1" style="vertical-align:top;height:32vw;">
                 <div id="divEmpty" class="formLabel" style="visibility:collapse; position:absolute;">&nbsp;§§MSG/EMPTY</div>
                 <table id="tblData" class="dataTable" style="width:98%; margin: 0 auto;vertical-align:top;">
                    <thead>
                        <tr>
                            <th>§§TBL/ID</th>
                            <th>§§TBL/NAME</th>
                        </tr>
                    </thead>
                    <tbody data-bind="foreach: page">          
                        <tr style="line-height:2vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">
                            <td style="width:3vw" data-bind="text: PatrolID"></td>
                            <td style="width:11vw" data-bind="text: PatrolName"></td>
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
     
    <div id="divStepDescrWindow" style="display:none; left:40%; top:40%" class="Window">
        <div class="LabelWindowTitle" style="height:3vw;width:100%">
            §§TBL/ELEMENT
            <img src="img/close.png" style="width:1vw;float:right;margin-top:0.5vw" onclick="hideStepDescrWindow();" />
        </div>
        <div id="divProcedureStepDescr" style="width:20vw; margin-top:-1vh" class="tabbed">
            <div style="text-align:center;height:12vh" >

                <table border="0" style="width:100%; height:100%">
                    <tr>
                        <td style="width:5vw;text-align:left">
                            §§TBL/TYPE
                        </td>
                        <td style="text-align:left">
                            <select id="ddlObjType" style="width:100%" class="formInput" data-bind="options: patrol.objType, optionsText: 'ObjTypeName', optionsValue: 'ObjTypeID', optionsCaption: selCaption, value: patrol.selObjTypeID" />
                        </td>
                    </tr>
                    <tr data-bind="visible: patrol.selObjTypeID() == 1">
                        <td style="width:5vw;text-align:left">
                            §§TBL/CAM
                        </td>
                        <td style="text-align:left">
                            <select id="ddlCam" style="width:100%" class="formInput"  data-bind="options: patrol.cam, optionsText: 'DeviceName', optionsValue: 'DeviceID', optionsCaption: selCaption, value: patrol.selCamID" />
                        </td>
                    </tr>
                    <tr data-bind="visible: patrol.selObjTypeID() == 2">
                        <td style="width:5vw;text-align:left">
                            §§TBL/VIEW
                        </td>
                        <td style="text-align:left">
                            <select id="ddlView" style="width:100%" class="formInput" data-bind="options: patrol.view, optionsText: 'ViewName', optionsValue: 'ViewID', optionsCaption: selCaption, value: patrol.selViewID" />
                        </td>
                    </tr>
                     <tr>
                        <td colspan="2" style="text-align:center;">
                            <input type="button" class="formButton" id="btnFileConfirm" value="§§BTN/SAVE" onclick="btnPatrolViewOnConfirm();"/>
                            &nbsp;
                            <input type="button" class="formButtonDisabled" id="btnFileDelete" value="§§BTN/DEL" onclick="btnFileOnDelete();"/>
                            &nbsp;
                            <input type="button" class="formButtonDisabled" id="btnFileNew" value="§§BTN/NEW" onclick="btnFileOnNew();"/>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
    </div> 

    <script id="paging-control" type="text/html"></script>
  
    <% #if DEBUG %>
        <script type="text/javascript" src="js/pages/configPatrol.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
        <script type="text/javascript" src="dist/pages/configPatrol.min.js?v=<%=Application["Version"].ToString()%>"></script>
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

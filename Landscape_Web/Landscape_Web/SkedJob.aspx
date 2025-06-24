<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="True" CodeBehind="SkedJob.aspx.cs" Inherits="Landscape.Web.SkedJob" %>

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

    <%--<uc1:NavMenu runat="server" ID="NavMenu" />

    <script type="text/javascript">
        $(document).ready(function () {
            initSkedMenu();
        });
    </script>--%>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="Content" runat="server">

    <style type="text/css">
        .pagination { margin: 0px !important; }
    </style>

    <table id="tblPaging" border="0" style="top:0; position:relative; width:100%; height:100%; display:none;" data-bind="visible: true">

        <tr style="text-align:center;height:8%">
            <td class="LabelBig" style="text-align:center;">§§TBL/TITLE</td>
        </tr>
        
        <tr style="text-align:center;vertical-align:top">
            <td>
                <table style="margin: 0 auto;min-width:50vw">
                    <tr>
                        <td>
                            <div id="divEmpty" class="formLabel" style="visibility:collapse; position:absolute;">&nbsp;Nessun elemento presente</div>
                             <table id="tblData" class="dataTable" style="margin: 0 auto;vertical-align:top;">
                                <thead>
                                    <tr>
                                        <th>§§TBL/ID</th>
                                        <th onclick="onSearch()">§§TBL/NAME&nbsp;
                                            <img src="img/search.png" style="height:13px"/>&nbsp;
                                            <img id="searchText_Reset" style="display:none;height:13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchText');" src="img/closeRed.png"/>
                                        </th>
                                        <th>§§TBL/DESCR</th>
                                        <th></th>
                                    </tr>
                                </thead>
                                <tbody data-bind="foreach: page">          
                                    <tr style="line-height:2vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">
                                        <td style="width:4vw" data-bind="text: SkedJobID ? SkedJobID : '*'"></td>
                                        <!-- ko if: $root.paging.selected() != $data -->
                                            <td style="width:16vw" data-bind="text: SkedJobName"></td>
                                            <td data-bind="text: SkedJobDescr" style="width:20vw"></td>
                                        <!-- /ko -->
                                        <!-- ko if: $root.paging.selected() == $data -->
                                            <td style="width:16vw">
                                                <input id="txtSkedJobName" onclick="this.select();"  class="formInput" style="height:1.5vw;width:90%;text-align:center" type="text" data-bind="value: SkedJobName" />
                                            </td>
                                            <td>
                                                <input id="txtSkedJobDescr" class="formInput" style="height:1.5vw; width:90%;text-align:center" type="text" data-bind="value: SkedJobDescr" />
                                            </td>
                                        <!-- /ko -->
                                        <td style="text-align:right">
                                            <img src="img/confirm.png" data-bind="visible: $root.paging.selected() === $data, event: { click: onConfirmJobClick }" style="margin-right:0.5vw" title="Conferma" class="imgConfirmAction"  />
                                            <img src="img/delete.png" data-bind="visible: $root.paging.selected() === $data, event: { click: onDelJobClick }" style="margin-right:0.5vw" title="Elimina riga" class="imgDeleteAction"  />
                                            <%--<img src="img/list.png" data-bind="visible: $root.paging.selected() === $data, event: { click: onOpenActions }" style="margin-right:0.5vw" title="Gestisci azioni" />--%>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <span style="cursor:default; font-size:1.5vw; float:right; color: white;" title="Aggiungi programma" onclick="addJob();">+&nbsp</span>
                        </td>
                    </tr>
                    
                </table>
            </td>
        </tr>

        <tr style="vertical-align:top; text-align:center;height:10vh">
            <td id="tdPaging" style="">
                <!--ko paging-control: { pageIndex: pageIndex, itemCount: itemCount, perPage: perPage }--><!--/ko-->
            </td>
        </tr>
        
    </table>

    <script id="paging-control" type="text/html"></script>
  
      <% #if DEBUG %>
        <script type="text/javascript" src="js/pages/skedJob.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
        <script type="text/javascript" src="dist/pages/skedJob.min.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #endif %>
    
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentInfo" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="ContentAlarms" runat="server">

    <table id="tblViewMode" border="0" style="width:100%;border-collapse:collapse;">
        <tr>
            <td class='menuTitle'>§§TBL/TITLE</td>
        </tr>
        <tr>
            <td>
                <div style="height:95%; width:100%; overflow-y: auto; overflow-x: hidden; position:absolute;" >
                    <table id="tblActions" class="dataTable" style="margin: 0 auto;vertical-align:top;">
                        <tbody data-bind="foreach: jobActions">          
                            <tr style="line-height:2vw" data-bind="click: selectAction.bind($data, $index()), css: { dataTableSelectedRow: selectedAction() === $data }">
                                <!-- ko if: selectedAction() != $data -->
                                    <td style="font-size:0.8vw; line-height:1.3vw; display: block;">
                                        <div data-bind="html: CommandTypeName + '<br/>' + DeviceName"></div>
                                    </td>
                                <!-- /ko -->
                                <!-- ko if: selectedAction() == $data -->
                                    <td style="font-size:0.8vw; line-height:1.5vw; display: block;">
                                        <select id="ddlSkedActionCommandTypeID" style="text-align-last:center; height:1.2vw" class="formInput" data-bind="options: commandTypes, optionsText: 'CommandTypeName', optionsValue: 'CommandTypeID', value: SkedActionCommandTypeID, optionsCaption: selCaption"></select>
                                        <br/>
                                        <input type="text" id="ddlSkedActionDeviceID" style="text-align:center; height:1.2vw" class="formInput" data-bind="attr: { name: SkedActionDeviceID }, jqAuto: { autoFocus: false }, jqAutoSource: devices, jqAutoValue: SelectedSkedActionDeviceID, jqAutoSourceLabel: 'displayName', jqAutoSourceInputValue: 'DeviceName', jqAutoSourceValue: 'DeviceID'" />
                                        <br/>
                                        <img src="img/confirm.png" data-bind="event: { click: onConfirmActionClick }" style="margin-right:0.5vw" title="§§TBL/CONFIRM" class="imgConfirmAction"  />
                                        <img src="img/delete.png" data-bind="event: { click: onDelActionClick }" style="margin-right:0.5vw" title="§§TBL/DEL_ROW" class="imgDeleteAction"  />
                                    </td>
                                <!-- /ko -->
                            </tr>
                        </tbody>
                        <tbody>
                             <tr style="background-color:transparent">
                                <td data-bind="visible: $root.paging.selected">
                                    <span style="cursor:default; font-size:1.5vw; float:right" title="§§TBL/ADD_ACTION" onclick="addAction();">+&nbsp</span>
                                </td>
                            </tr>
                        </tbody>
                    </table>
                </div>
            </td>
        </tr>
       
    </table>
</asp:Content>

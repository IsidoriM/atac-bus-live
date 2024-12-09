<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="True" CodeBehind="Sked.aspx.cs" Inherits="Landscape.Web.Sked" %>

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
        .datepicker,
        .table-condensed {
          width: 100%;
          height:70vh;
        }
        .day {
            font-size: 2vw;
            padding: 10px;
        }
        .dow {
            font-size: 2vw;
            color: darkgray
        }
        .datepicker-switch {
            font-size: 2vw;
            color: darkgray
        }
        .highlighted {
            background-color:#b6ff00 !important
        }
        .highlighted.active {
            background-color:#092f56 !important
        }
        .datepicker-switch {
            background-color: #f5f5f5;
        }
        th.picker-switch[title="Select Decade"] {
            pointer-events: none;
        }
    </style>

    <table id="tblPaging" border="0" style="top:0; position:relative; width:100%; height:100%;" >
        <tr style="text-align:center;height:8%">
            <td class="LabelBig" style="text-align:center;">§§TBL/TITLE</td>
        </tr>
        <tr style="text-align:center;vertical-align:top;">
            <td>
                <input type="text" id="txtCalendar" class="formInput" style="width:6.5vw; visibility:collapse"/>
                <div id="my-datepicker"></div>
            </td>
        </tr>
    </table>

    <% #if DEBUG %>
        <script type="text/javascript" src="js/pages/sked.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
        <script type="text/javascript" src="dist/pages/sked.min.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #endif %>

</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentInfo" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="ContentAlarms" runat="server">

    <table id="tblViewDayJobs" border="0" style="width:100%;border-collapse:collapse;">
        <tr>
            <td class='menuTitle'>§§TBL/PROGRAMS</td>
        </tr>
        <tr>
            <td data-bind="visible: $root.selectedDayTitle">
                <span data-bind="html: '&nbsp;&nbsp;&nbsp;' + $root.selectedDayTitle()" style="height:2vw; vertical-align:top; font-weight:600; font-size:1.8vw; color:darkgray; left:3vw;"></span>
                <img src="img/devicePage/delete.png" onclick="onDelDay()" title="§§TBL/DEL_ALL" style="position:absolute; width:1.3vw; right:1vw; margin-top:0.7vw" />
                <img src="img/devicePage/clone.png" onclick="onCloneDay()" title="§§TBL/CLONE" style="position:absolute; width:1.3vw; right:3vw; margin-top:0.7vw" />
            </td>
        </tr>
        <tr>
            <td>
                <div style="height:88%; width:100%; overflow-y: auto; overflow-x: hidden; position:absolute;" >
                    <table id="tblDayJobs" class="dataTable" style="margin: 0 auto;vertical-align:top;">
                        <tbody data-bind="foreach: dayJobs">          
                            <tr data-bind="click: $root.selectJob.bind($data, $index()), css: { dataTableSelectedRow: $root.selectedJob() === $data }">
                                <!-- ko if: $root.selectedJob() != $data -->
                                    <td style="font-size:1vw;line-height:1.5vw">
                                        <div data-bind="html: hourMinuteDate(SkedDate) + '&nbsp;&nbsp;' + SkedJobName, style: { color: SkedExecuted  ? 'green' : null, fontWeight: SkedExecuted  ? 800 : 300}"></div>
                                    </td>
                                <!-- /ko -->
                                <!-- ko if: $root.selectedJob() == $data -->
                                    <td style="font-size:0.8vw;line-height:1vw;">
                                        <table border="0" style="width:1%; height:1%; margin: 0 auto;">
                                            <tr style="height:2vw">
                                                <td style="font-size:0.8vw;background-color:#d7e9ff">§§PRG/HOURS</td>
                                                <td style="font-size:0.8vw;background-color:#d7e9ff">§§PRG/MINUTES</td>
                                                <td style="font-size:0.8vw;background-color:#d7e9ff">§§PRG/PROGRAM</td>
                                            </tr>
                                            <tr>
                                                <td><select id="ddlSkedHour" style="text-align:center; width:3vw" class="formInput" data-bind="options: $root.hours, optionsText: 'hourText', optionsValue: 'hour', value: $root.getHourVal($data), optionsCaption: ''"></select></td>
                                                <td><select id="ddlSkedMinute" style="text-align:center; width:3vw" class="formInput" data-bind="options: $root.minutes, optionsText: 'minuteText', optionsValue: 'minute', value: $root.getMinuteVal($data), optionsCaption: ''"></select></td>
                                                <td><select id="ddlSkedJobID" style="text-align:center" class="formInput" data-bind="options: $root.jobs, optionsText: 'SkedJobName', optionsValue: 'SkedJobID', value: SkedJobID, optionsCaption: selCaption"></select></td>
                                            </tr>
                                            <tr>
                                                <td colspan="3" style="height:2vw;background-color:#d7e9ff">
                                                    <img src="img/confirm.png" data-bind="event: { click: $root.onConfirmJobClick }" style="margin-right:0.5vw" title="Conferma" class="imgConfirmAction"  />
                                                    <img src="img/delete.png" data-bind="event: { click: $root.onDelJobClick }" style="margin-right:0.5vw" title="Elimina riga" class="imgDeleteAction"  />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                <!-- /ko -->
                            </tr>
                        </tbody>
                        <tbody>
                             <tr style="background-color:transparent">
                                <td data-bind="visible: $root.selectedDayTitle">
                                    <span style="cursor:default; font-size:1.5vw; float:right" title="§§PRG/ADD" onclick="addJob();">+&nbsp</span>
                                </td>
                            </tr>
                        </tbody>
                    </table>
                </div>
            </td>
        </tr>
    </table>
</asp:Content>

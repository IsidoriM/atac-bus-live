<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="AlarmsPanel.aspx.cs" Inherits="Landscape.Web.AlarmsPanel" %>
<%@ Register Src="~/controls/NavMenu.ascx" TagPrefix="uc1" TagName="NavMenu" %>

<asp:Content ID="Content1" ContentPlaceHolderID="LeftPanel" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="Content" runat="server">

<style>
body {
  background-color: #5a5a5a;
}
</style>

    <div id="divAlarmsPanelMain" style="display:none; padding-left:2vw; padding-right: 5vw" data-bind="visible: !alarm.isLoading()">

        <div id="divSpeaker">
            <img src="#" data-bind = "attr: {src: soundImg}, click: soundClick" style="width:3.5vw; float:right; margin-top: 2vh; margin-right:1vw" />
        </div>


        <div style="height:16vh; text-align:center" id="divHeader">
            <div style="font-size:1vw; letter-spacing:5px; text-align:center; color:#989898; width:30%; position:absolute;">BIOBANCA HI-BAD</div>
            <img src="img/bioRepLogo.png" style="position:absolute; margin-left:10vw; margin-right:auto; display:block; width:9vw; margin-top:9vh; border-radius:10vw; filter: drop-shadow(2px 4px 4px #6b6b6b);"/>
            <img src="img/semaphoreBig_Off.gif" data-bind="attr: {src: semaphoreImg}" style="margin-left:auto; margin-right:auto; display:block; width:20vw; margin-top:3vh; border-radius:10vw;"/>
        </div>

         <div id="divSensors" style="text-align:center; background-color:transparent">
            <table style="height:100%; width:100%" border="0">  
                <tbody>
                    <tr data-bind="foreach: $root.alarm.sensors">
                        <td style="">
                            <span style="color:gray;font-size:1.2vw" data-bind="text: DeviceName + ':&nbsp;'"></span>
                            <span style="color:lightgray;font-size:2vw" data-bind="text: DisplayValue"></span> &nbsp;
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>

        <div id="divEmpty" style="height:100%; display:none" data-bind="visible: $root.alarm.alarms().length < 1 && !alarm.isLoading()">
            <img src="img/checkmarkBig.png" style="width:10vw; margin-left:auto; margin-right:auto; display:block; margin-top: 20vh; opacity:0.8" />
            <div style="font-size:2vw; color:#36d400; text-align:center; letter-spacing:2px;">NESSUN ALLARME PRESENTE</div> 
        </div>

        <div id="divAlarms" style="height:100%;" data-bind="visible: $root.alarm.alarms().length > 0">
            <div id='loading' style="width:100%; height:100%" data-bind="visible: alarm.isLoading() ">
                <div class="spinner" style="top:40%; left:48%;transform:translate(-52%,-60%); position:absolute" >
                    <div class="bounce1"></div>
                    <div class="bounce2"></div>
                    <div class="bounce3"></div>
                </div>
            </div>
            <div class="fixed-table-container zupa" style="width:100%; height:100%; background-color:#3c3c3c;" >
              <div class="header-background"></div>
              <div class="fixed-table-container-inner" style="width:100%; height:68vh">
                <table class="fixedHeaderTable" style="width:100%;" data-bind="visible: true">
                  <thead style="text-transform: uppercase">
                    <tr>
                        <th>
                            <div class="th-center"><div class="th-inner" style="font-size:1vw"><span>§§TBL/DATE</span></div></div>
                        </th>
                        <th>
                            <div class="th-center"><div class="th-inner" style="font-size:1vw"><span>&nbsp;</span></div></div>
                        </th>
                        <th>
                            <div class="th-center"><div class="th-inner" style="font-size:1vw"><span>§§TBL/DEVICE</span></div></div>
                        </th>
                        <th>
                            <div class="th-center"><div class="th-inner" style="font-size:1vw"><span>§§TBL/ALARM</span></div></div>
                        </th>
                        <th>
                            <div class="th-center"><div class="th-inner" style="font-size:1vw"><span>§§TBL/LOCATION</span></div></div>
                        </th>
                    </tr>
                  </thead>
                  <tbody data-bind="foreach: $root.alarm.alarms">
                    <tr class="trAlarmTable" style="height:4vh; border-bottom: 1px solid #585858" data-bind="attr: { oncontextmenu: 'return false', id: 'trAlarm' + $index() }, style: { color: IsArea ? 'black' : TextBgColor, backgroundColor: '#3c3c3c' }">
                        <td class="tdAlarmTable" style="font-size:1vw; width:8vw; user-select: none"  data-bind="attr: { id: 'tdAlarmDate' + $index() }, text: fullDate(StatusUpdate) + '&nbsp;'"></td>
                        <td class="tdAlarmTableIcon" style="width:5vw;" data-bind="style: { backgroundImage: deviceImage(IconId) }">
                            <img src="img/procedureAlarm.png" data-bind="visible: StatusProcedureID" style="float:right; margin-right:0.2vw; margin-top:0vw; height:1vw; opacity:0.5" />
                        </td>
                        <td class="tdAlarmTable" style="font-size:1.5vw" data-bind="text: DeviceName"></td>
                        <td class="tdAlarmTable" style="font-size:1.5vw;" data-bind="text: MultiAttribName + ':&nbsp' + StatusDescr"></td>
                        <td class="tdAlarmTable" style="font-size:1.5vw" data-bind="text: LocationName"></td>
                    </tr>
                  </tbody>
                </table>
              </div>
            </div>
        </div>
    </div>


    <% #if DEBUG %>
        <script type="text/javascript" src="js/pages/alarmsPanel.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
        <script type="text/javascript" src="dist/pages/alarmsPanel.min.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #endif %>
    
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="ContentAlarms" runat="server">
</asp:Content>

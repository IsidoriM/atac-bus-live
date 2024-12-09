<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="Playback.aspx.cs" Inherits="Landscape.Web.Playback" %>

<asp:Content ID="Content1" ContentPlaceHolderID="LeftPanel" runat="server">
    
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="Content" runat="server">


    <script id="paging-control" type="text/html"></script>
  
    <script>

        var historyStatusID = null;
        var playbackViewModel;

        function PlaybackViewModel() {
            var self = this;
            self.info = ko.observable();
            self.files = ko.observableArray();
            return self;
        }

        function playbackInit() {
            playbackViewModel = PlaybackViewModel();
            ko.applyBindings({
                playback: playbackViewModel
            }, $("#tblPlayback")[0]);
            updatePlayback();
        }

        function playbackInfoGet(result) {
            playbackViewModel.info(result);
            playbackViewModel.files(result.Files);
        }

        function updatePlayback() {
            _api("GetObj", "Playback", "PlaybackInfoGet", historyStatusID, playbackInfoGet);
        }

        $(document).ready(function () {
            historyStatusID = getParam("h");
            playbackInit();
        });

    </script>

    <table>
        <tr>
            <td colspan="3" style="text-align:center">PLAYBACK</td>
        </tr>
        <tr>
            <td style="width:15vw;vertical-align:top">
                <table id="tblPlayback" class="dataTable" style="width:100%;" border="1">
                    <thead style="text-transform: uppercase">
                        <tr>
                            <th>REGISTRAZIONI</th>
                        </tr>
                    </thead>
                    <tbody data-bind="foreach: $root.playback.files">
                        <tr class="trAlarm" style="height:2vw">
                            <td data-bind="text: DeviceName"></td>
                        </tr>
                    </tbody>
                </table>
            </td>
            <td>
                <div style="background-color:cyan;width:300px; height:300px">
                   <video width="320" height="240" controls>
                        <source src="video/258/655.mp4" type="video/mp4"/>
                        Your browser does not support the video tag.
                    </video>
                </div>
            </td>
        </tr>
    </table>
    
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentInfo" runat="server">

</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="ContentAlarms" runat="server">
</asp:Content>

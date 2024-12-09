<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="PlaybackExt.aspx.cs" Inherits="Landscape.Web.HistoryEventExt" %>
<asp:Content ID="Content1" ContentPlaceHolderID="LeftPanel" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" runat="server">
    <script type="text/javascript">
    
        var statusHistoryID = getParam("statusHistoryID");


        function showPlaybackExt() {
            showPlayback(statusHistoryID);
        }
    </script>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentInfo" runat="server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="ContentAlarms" runat="server">
</asp:Content>

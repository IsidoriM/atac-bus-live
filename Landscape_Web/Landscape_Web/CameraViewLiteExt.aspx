<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="CameraViewLiteExt.aspx.cs" Inherits="Landscape.Web.CameraViewLiteExt" %>
<asp:Content ID="Content1" ContentPlaceHolderID="LeftPanel" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" runat="server" >

      <% #if DEBUG %>
        <script type="text/javascript" src="js/pages/cameraViewLiteExt.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
        <script type="text/javascript" src="dist/pages/cameraViewLiteExt.min.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #endif %>

  </asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentInfo" runat="server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="ContentAlarms" runat="server">
</asp:Content>
    
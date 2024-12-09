<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="ConfigNotice.aspx.cs" Inherits="Landscape.Web.ConfigNotice" %>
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

    <table border="0" style="top:0; position:relative; width:100%; height:100%;">
        <tr style="text-align:center">
            <td class="LabelBig"  style="text-align:center;">§§TBL/TITLE</td>
        </tr>
        <tr>
            <td>
                <table id="tblConfigNoticeTempl" border="0" style="border-collapse:separate; margin-left:auto; margin-right:auto; border-spacing:6px">
                    <tr>
                        <td class="formLabel" style="width:5vw">
                            §§TBL/NOTIFY
                        </td>
                        <td class="formLabel" colspan="2">
                            <select id="ddlConfigTemplType" class="formInput" data-bind="options: TemplateTypes, optionsText: 'TemplTypeName', optionsValue: 'TemplTypeID', value: selectedTemplateType, optionsCaption: selCaption"></select>
                        </td>
                    </tr>
                    <tr>
                        <td class="formLabel">
                            §§TBL/ACTION
                        </td>
                        <td class="formLabel" colspan="2">
                            <select id="ddlConfigTempl" class="formInput" data-bind="options: Templates, optionsText: 'ConfigName', optionsValue: 'ConfigID', value: selectedTemplate, optionsCaption: selCaption"></select>
                        </td>
                    </tr>
                    <tr>
                        <td class="formLabel">
                            §§TBL/MESSAGE
                        </td>
                        <td style="vertical-align:top">
                            <textarea id="txtTemplate" class="formInput" style="width:32vw;height:28vw"></textarea>
                        </td>
                        <td id="tdHelp" rowspan="2" class="formLabel" data-bind="html: templateHelp" style="font-size:0.7vw; width:13vw;vertical-align:top;background-color:#333333">
                        </td>
                    </tr>
                    <tr style="height:2vw">
                        <td class="formLabel">
                            <div data-bind="visible: selectedTemplateType() == 1">§§TBL/SUBJECT</div>
                        </td>
                        <td colspan="2">
                            <input id="txtSubject"  class="formInput" style="width:31.9vw" type="text" data-bind="value: templateSubject, visible: selectedTemplateType() == 1" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td style="text-align:center">
                <input type="button" class="formButton" id="btnSave" value="§§BTN/SAVE" onclick="btnOnSave();" style="width:10vw"/>
            </td>
        </tr>
    </table>

    <script id="paging-control" type="text/html"></script>
  
    <% #if DEBUG %>
        <script type="text/javascript" src="js/pages/configNoticeTempl.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
        <script type="text/javascript" src="dist/pages/configNoticeTempl.min.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #endif %>
    
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentInfo" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="ContentAlarms" runat="server">
    <uc1:NavMenu runat="server" ID="NavMenu" />

    <script type="text/javascript">
        $(document).ready(function () {
            initNotifyMenu();
        });
    </script>
</asp:Content>

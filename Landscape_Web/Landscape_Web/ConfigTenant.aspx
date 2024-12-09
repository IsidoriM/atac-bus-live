<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="ConfigTenant.aspx.cs" Inherits="Landscape.Web.ConfigTenant" %>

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
            <img src="img/LandscapeLogo.png" />
        </a>

        <ul id="tblLeft" class="sidebar-menu" data-widget="tree">
        </ul>
    </section>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="Content" runat="server">
<div id="name_help_content" class="help-content" > 
    <div class="help-content-title">
        <button type="button" class=" help-content-title close" onclick="Custombox.modal.close();">&times;</button>
        <h3> §§TBL/TITLE_HELP_TENANT</h3>
    </div>
    <div>
        <p> §§TBL/TENANT_DESCRIPTION </p>
    </div>
</div>
<div id="theme_help_content" class="help-content" > 
    <div>
        <p> §§TBL/HELP_THEME </p>
    </div>
</div>
<div id="image_help_content" class="help-content" > 
    <div>
        <p> §§TBL/HELP_IMG </p>
    </div>
</div>
<div id="grid_help_content" class="help-content" > 
    <div>
        <p> §§TBL/HELP_GRID </p>
    </div>
</div>

    <table id="tblPaging" border="0" style="top: 0; position: relative; width: 100%; height: 100%; display: none;" data-bind="visible: true">

        <tr style="text-align: center">
            <td class="LabelBig" colspan="2" style="text-align: center;">§§TBL/TITLE
                                            <i id="name_help" class="fa fa-question-circle fa-fw help-icon" aria-hidden="true"></i>
            </td>
        </tr>
        <tr style="text-align: center">
            <td style="vertical-align: top; height: 32vw;">
                <div id="divEmpty" class="formLabel" style="visibility: collapse; position: absolute;">&nbsp;§§MSG/EMPTY</div>
                <table id="tblData" class="dataTable" style="width: 98%; min-width: 20vw; margin: 0 auto; vertical-align: top;">
                    <thead>
                        <tr>
                            <th>§§TBL/ID</th>
                            <th onclick="onSearch()">§§TBL/NAME&nbsp;
                                <img src="img/search.png" style="height: 13px" />&nbsp;
                                <img id="searchText_Reset" style="display: none; height: 13px;" onclick="event.stopPropagation();searchFilterDeafultReset(this,'searchText');" src="img/closeRed.png" />
                            </th>


                            <th>§§TBL/DESCR
                            <i id="grid_help" class="fa fa-question-circle fa-fw help-icon" aria-hidden="true"></i>

                            </th>
                        </tr>
                    </thead>
                    <tbody data-bind="foreach: page">
                        <tr style="line-height: 2vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }" onclick="changeTenantThemeOnSelection($(this));">
                            <td style="width: 4vw" data-bind="text: TenantID"></td>
                            <td style="width: 13vw" class="tenantName" data-bind="text: TenantName"></td>
                            <td data-bind="text: TenantDescr"></td>
                        </tr>
                    </tbody>
                </table>
                <table class="dataTable" style="width: 98%; min-width: 20vw; margin: 0 auto; vertical-align: top;">
                    <thead>
                        <tr>
                            <th>
                                <div id="divTotale" style="visibility: collapse">&nbsp;§§MSG/TOTAL_GRID&nbsp;:&nbsp; <div id="numRecTotale" style="display:inline; margin-bottom: 5px"></div> </div>
                            </th>
                        </tr>
                    </thead>
                </table>

            </td>
            <td style="vertical-align: top; display: inline-block;">
                <table border="0" class="formTable responsive">
                    <tr>
                        <td class="formLabel">§§TBL/NAME</td>
                        <td>
                            <input id="txtTenantName" class="formInput" style="width: 100%" type="text" data-bind="value: selected() ? selected().TenantName : '', css: { formInputDisabled: _vars.RoleID != adminRoleID }" /></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/DESCR</td>
                        <td>
                            <input id="txtTenantDescr" class="formInput" style="width: 100%" type="text" data-bind="value: selected() ? selected().TenantDescr : '', css: { formInputDisabled: _vars.RoleID != adminRoleID }" /></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/THEME</td>
                        <td>
                            <select id="ddlThemeID" class="formInput" data-bind="options: Theme, optionsText: 'ThemeName', optionsValue: 'ThemeID', value: selected() ? selected().TenantThemeID : 1, css: { formInputDisabled: _vars.RoleID != adminRoleID }" onclick="enableButtonPreview(true);"></select>
                            <input type="button" class="formButton" id="changeThemeTenant" value="§§BTN/PREVIEW" onclick="applyPreviewTenantTheme()" disabled="disabled" data-bind="css: { formButtonDisabled: _vars.RoleID != adminRoleID }" />
                            <i id="theme_help" class="fa fa-question-circle help-icon" aria-hidden="true"></i>

                        </td>
                        <td>

                        </td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/IMG</td>
                        <td>
                            <div style="display:flex; flex-direction:row">
                                <input class="formInput" type="file" id="files" name="files[]" style="margin-top: 5px" data-bind="css: { formButtonDisabled: _vars.RoleID != adminRoleID }"/>
                                <i id="image_help" class="fa fa-question-circle help-icon" aria-hidden="true"></i>

                            </div>
                            <div style="width: 500px; color: white; margin-top: 10px" >

                            </div>

                            <img id="imgTenantImage" style="height: 10vw; max-width:500px" />
                        </td>
                    </tr>
                    <tr data-bind="visible: _vars.RoleID == adminRoleID">
                        <td colspan="2" style="text-align: center;">
                            <input type="button" class="formButton" id="btnConfirm" value="§§BTN/CREATE" onclick="btnOnConfirm();" />
                            &nbsp;
                            <input type="button" class="formButtonDisabled" id="btnDelete" value="§§BTN/DEL" onclick="btnOnDelete();" />
                        </td>
                    </tr>
                </table>

                <br />
                <br />
                <input type="button" data-bind="visible: _vars.RoleID == adminRoleID" class="formButton" id="btnNew" value="Nuovo" style="width: 10vw; visibility: hidden" onclick="btnOnNew();" />
            </td>
        </tr>
        <tr style="vertical-align: bottom; text-align: center">
            <td id="tdPaging">
                <!--ko paging-control: { pageIndex: pageIndex, itemCount: itemCount, perPage: perPage }-->
                <!--/ko-->
            </td>
        </tr>
    </table>

    <script id="paging-control" type="text/html"></script>
    <% #if DEBUG %>
    <script type="text/javascript" src="js/pages/configTenant.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
    <script type="text/javascript" src="dist/pages/configTenant.min.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #endif %>

</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentInfo" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="ContentAlarms" runat="server">
    <uc1:NavMenu runat="server" ID="NavMenu" />

    <script type="text/javascript">
        $(document).ready(function () {
            initAnagConfigMenu();

            $('#name_help').on('click', function (e) {
                new Custombox.modal({
                    content: {
                        effect: 'fadein',
                        target: '#name_help_content',
                        width: '300px'
                    }
                }).open();

                e.preventDefault();
                return false;
            });

            $('#theme_help').on('click', function (e) {
                new Custombox.modal({
                    content: {
                        effect: 'fadein',
                        target: '#theme_help_content',
                        width: '300px'
                    }
                }).open();

                e.preventDefault();
                return false;
            });

            $('#image_help').on('click', function (e) {
                new Custombox.modal({
                    content: {
                        effect: 'fadein',
                        target: '#image_help_content',
                        width: '300px'
                    }
                }).open();

                e.preventDefault();
                return false;
            });

            $('#grid_help').on('click', function (e) {
                new Custombox.modal({
                    content: {
                        effect: 'fadein',
                        target: '#grid_help_content',
                        width: '300px'
                    }
                }).open();

                e.preventDefault();
                return false;
            });

        });

    </script>
</asp:Content>

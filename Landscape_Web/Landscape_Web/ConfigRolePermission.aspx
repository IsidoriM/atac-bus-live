<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="ConfigRolePermission.aspx.cs" Inherits="Landscape.Web.ConfigRolePermission" %>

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
    <style>
        .formTableRolePermission {
            border-radius: 6px;
            column-count: 3;
            display: block;
            padding: 20px;
            border: 3px solid white;
        }

        .search-field {
            top: 15px;
            position: relative;
            justify-self: center;
        }

        li.search-choice {
            margin: 4px 2px 4px 5px !important;
            align-content: space-evenly;
            max-height: max-content;
            padding: 6px 20px 7px 10px !important;
        }

        ul.chosen-choices {
            height: 100% !important;
            min-height: 70px;
            height: 170px !important;
            gap: 1px;
            overflow: auto !important;
            font-size: medium;
            display: grid;
            padding: 10px !important;
        }

        .chosen-drop {
            margin-bottom: 40px;
            bottom: 80% !important;
        }

            .chosen-drop span {
                display: none
            }

        .even-group-parent {
            background-color: rgb(255 255 255 / 15%) !important;
        }
    

        #checkboxRoleTags_chosen {
            align-self: normal;
            top: 2px;
            width: 800px !important;
        }

        .tooltip-inner {
            max-width: 300px; /* Limita la larghezza del tooltip */
            max-height: 200px; /* Limita l'altezza del tooltip */
            white-space: normal; /* Permette il wrapping del testo */
            word-wrap: break-word;
            overflow-y: auto;
        }
           .chosen-container-multi .chosen-choices li.search-field input[type="text"] {
                color:white !important;
            }
    </style>
       

    <table id="tblPaging" border="0" class="tblPaging-table-test">

        <tr style="text-align: center">
            <td class="LabelBig" colspan="2" style="top: 0px; position: relative; width: 95%; height: 100px; max-height: 150px;">§§TBL/TITLE </td>
        </tr>

        <tr style="text-align: center">

            <td class="tdParent-tblData-table-test">
                <div id="divEmpty" class="formLabel" style="visibility: collapse; position: absolute;">&nbsp;§§MSG/EMPTY</div>

                <!-- TABELLA -->
                <table id="tblData" class="table-test table-tblData-table-test">
                    <thead class="tabel-test-thead">
                        <tr>
                            <th id="rolepermission-id" class="scrollable-col  rolepermission-id" style="width: 25%;">
                                <span class="rounded"></span>
                                §§TBL/ID&ensp;                            
                            </th>

                            <th id="rolepermission-role" class="scrollable-col  rolepermission-role" style="width: 30%;">
                                <span class="rounded"></span>
                                §§TBL/ROLE&ensp;
                            </th>

                            <th id="rolepermission-tags" class="scrollable-col  rolepermission-tags" style="width: 800px;">
                                <span class="rounded"></span>
                                §§TBL/TAG_PERMISSION&ensp;
                            </th>


                        </tr>
                    </thead>
                    <tbody data-bind="foreach: page" style="top: 3px; position: relative;">
                        <tr style="line-height: 2vw" data-bind="click: $root.paging.select.bind($data, $index()), css: { dataTableSelectedRow: $root.paging.selected() === $data }">
                            <td data-bind="text: RoleID" class="scrollable-col rolepermission-id" style="width: 4vw"></td>
                            <td data-bind="text: RoleName" class="scrollable-col rolepermission-role" style="width: 13vw"></td>
                            <td data-bind="html: setTagsFE(this,RoleID,AuthTagID)" class="scrollable-col rolepermission-tags" style="width: 13vw"></td>


                        </tr>
                    </tbody>
                </table>

                <!-- CONTATORE -->
                <table class="dataTable counter-table-block">
                    <thead>
                        <tr>
                            <th>
                                <div id="divTotale" style="visibility: collapse; display: flex; flex-direction: column;">
                                    <div style="position: relative">
                                        <div style="position: absolute; margin: 0; top: 50%; transform: translateY(-50%);">
                                            §§MSG/TOTAL_GRID&ensp;
                             <div id="numRecTotale" style="display: inline; margin-bottom: 5px; margin-right: 5px;"></div>
                                        </div>

                                        <div id="tdPaging" class="counter-table">
                                            <!--ko paging-control: { pageIndex: pageIndex, itemCount: itemCount, perPage: perPage }-->
                                            <!--/ko-->
                                        </div>

                                    </div>
                                </div>
                            </th>
                        </tr>
                    </thead>
                </table>


            </td>


        </tr>

        <tr>
            <td style="vertical-align: top; padding: 15px; margin: 10px;">

                <div class="formTable formTableRolePermission" style="display: flex; align-items: center;gap: 15px;">
                    <div style="display: flex; flex: 1;gap: 15px;justify-content:space-around; margin-right: 20px;">
                        <label for="txtRoleName" style="align-content: center; white-space: nowrap;">
                            §§TBL/ROLE *</label>
                        <input id="txtRoleName" class="formInput" style="width: 100%" type="text" data-bind="value: selected() ? selected().RoleName : '', css: { formInputDisabled:  !checkPermitted_page('btnConfirm') }" />
                    </div>
                    <div style="display: flex; flex: 1;gap: 15px;justify-content:space-around;">
                        <label for="checkboxRoleTags" style="align-content: center; white-space: nowrap;">§§TBL/TAG_PERMISSION</label>


                        <div id="td_checkboxRoleTags">
                        </div>




                    </div>
                </div>
                <p style="color: white">§§TBL/OBLIG</p>

                <div style="place-self: center;">
                    <input type="button" class="formButton" id="btnConfirm" value="§§BTN/CREATE" onclick="btnOnConfirm();" />
                    &nbsp;
                     <input type="button" class="formButtonDisabled" id="btnDelete" value="§§BTN/DEL" onclick="btnOnDelete();" />
                    &nbsp;
                     <input type="button" data-bind="visible: checkPermitted_page('btnNew')" class="formButton" id="btnNew" value="§§BTN/NEW" style="width: 10vw; visibility: hidden" onclick="btnOnNew();" />

                </div>


            </td>
        </tr>

    </table>

    <script id="paging-control" type="text/html"></script>

    <% #if DEBUG %>
    <script type="text/javascript" src="js/pages/configRolePermission.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
    <script type="text/javascript" src="dist/pages/configRolePermission.min.js?v=<%=Application["Version"].ToString()%>"></script>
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

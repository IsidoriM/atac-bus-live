<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="AccessControlImport.aspx.cs" Inherits="Landscape.Web.AccessControlImport" %>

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

    <div id="pageCentralImport">
        <br />


        <div id="blockHeaderImport">
            <h3 class="blockHeaderImport-title">§§LBL/DLG_TITLE</h3>
            <div id="containerIMPORT">
            </div>

        </div>

        <!--   SEZIONE A SCOMPARSA  -->
        <div id="block-import-area">

            <!-- Sezione immagini png/gif -->
            <div id="table-img-log" class="card-log-import">

                <div class="image-file-type-import">
                    <img src="img/fileType/xls.png" title="File xls" />
                    <i class="fa fa-info-circle" id="tooltip-xls" data-bs-toggle="tooltip" title="Scarica il modello xls, o carica il dataset completato."></i>
                </div>

                <br />
                <br />

                <div id="div-gif" style="display: flex; gap: 50px;">
                    <a class="aAcsImp" href="Template_ACS_Import.xlsx">
                        <img src="img/download_import.png" title="Scarica modello xls" class="image-import" />

                        Scarica modello
                    </a>


                        <a class="aAcsImp">Carica dataset
                     <img src="img/import_file.png" title="Carica il file xls" class="image-import" />
                        </a>

                </div>
            </div>
            <br />
            <!-- Sezione tabella in attesa...della chimaata.. -->
            <div>
                <div class="details-import">
                    <!-- Div per la tabella -->
                    <div class="dataTable" style="width: 70%;">
                        <table>
                            <thead>
                                <tr>
                                    <th>§§TBL/RESULT </th>
                                    <th>§§TBL/DATE </th>
                                    <th>§§TBL/TYPE </th>
                                    <th>§§TBL/PERSON </th>
                                    <th>§§TBL/FILE </th>
                                </tr>
                            </thead>
                            <tbody>
                                <!-- Esempio di riga; questa sarà riempita dinamicamente -->
                                <tr>
                                    <td style="width: 10%">
                                        <img src="img/dashboard/access_ok.png" alt="Icona Accessi Negati" class="image-tab-import" />
                                    </td>
                                    <td>13/02/2025</td>
                                    <td>Chiavi persone</td>
                                    <td>Mario Girolamo</td>
                                    <td class="tdDownload">
                                        <img src="img/download_import.png" title="Scarica modello inserito" class="image-import" /></td>
                                </tr>
                                <tr>
                                    <td style="width: 10%">
                                        <img src="img/dashboard/access_ko.png" alt="Icona Accessi Negati" class="image-tab-import" />
                                    </td>
                                    <td>13/02/2025</td>
                                    <td>Chiavi persone</td>
                                    <td>Anna Rossi</td>

                                    <td class="tdDownload">
                                        <img src="img/download_import.png" title="Scarica modello inserito" class="image-import" /></td>

                                </tr>
                            </tbody>
                        </table>
                    </div>

                    <!-- Div per il messaggio di errore -->
                    <div class="box">
                        <div class="details-import-header">
                            <i class="fa fa-info-circle" id="tooltip-message-import" data-bs-toggle="tooltip" title="Clicca sulla riga desiderata per visualizzare i dettagli"></i>
                            <h4>§§LBL/TAB_DETAILS</h4>
                        </div>
                        <div class="card-new">
                            <ul class="graph-site-list">
                            </ul>
                        </div>
                    </div>

                </div>

            </div>


        </div>


        <%--  
                    <input type="file" id="files" style="display: none;" accept=".xlsx" />
            <label for="files" class="formButton" style="cursor: pointer;">
                 §§BTN/IMPORT
             </label>  
            <label for="files">  
             <span class="formButton">§§BTN/IMPORT</span>
            </label>

        --%>





        <%--<button class="formButton orizontal_button" onclick="$('#files').click();">§§BTN/IMPORT</button>--%>
    </div>


    <script id="paging-control" type="text/html"></script>

    <% #if DEBUG %>
    <script type="text/javascript" src="js/pages/accessControlImport.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
    <script type="text/javascript" src="dist/pages/accessControlImport.min.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #endif %>

    <script>
        $(document).ready(function () {
            console.log("READY OK");

            $("#files").on("change", function (e) {
                console.log("CAMBIATO IL FILE");
            });

            $("#files").on("click", function () {
                console.log("CLICK SUL FILE");
            });
        });
    </script>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentInfo" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="ContentAlarms" runat="server">
    <uc1:NavMenu runat="server" ID="NavMenu" />

    <script type="text/javascript">
        $(document).ready(function () {
            initAccessControlMenu();
            initAccessControlImport();
        });
    </script>
</asp:Content>



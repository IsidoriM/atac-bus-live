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

    <style>
        .card-new-import {
                margin-bottom: 5%;
                margin-top: 0%;
        }
    </style>
    <div id="pageCentralImport">
        <br />


        <div id="blockHeaderImport">
            <h3 class="blockHeaderImport-title title-section-font">§§LBL/DLG_TITLE</h3>
            <div id="containerIMPORT">
            </div>

        </div>

        <!--   SEZIONE A SCOMPARSA  -->
        <div id="block-import-area">

            <!-- Sezione immagini png/gif -->
            <div id="table-img-log" class="card-log-import">



                <div id="div-gif" style="display: flex; gap: 50px;">


                    <div class="interactive-layout">
                        <div style="display: inline-flex;">
                            <!-- Cerchio opzione 1 -->
                            <div class="circle-container">
                                <div class="circle-import active" data-id="action-import-1" data-label="Scarica modello" data-bs-toggle="tooltip" title="Scarica il modello xls.">
                                    1
                                </div>
                                <div class="connector-line"></div>
                            </div>

                            <!-- Cerchio opzione 2 -->
                            <div class="circle-container">
                                <div class="circle-import" data-id="action-import-2" data-label="Carica dataset" data-bs-toggle="tooltip" title="Carica il dataset completato.">
                                    2
                                </div>

                            </div>

                            <!-- cerchio cancella
                             <div class="circle-container">
                                 <div class="connector-line"></div>
                                 <div class="circle-import" data-id="action-import-0" data-label="Scarica modello" data-bs-toggle="tooltip" title="Svuota lista log">
                                    <i class="fa fa-trash" style="color: darkred"  aria-hidden="true"></i>

                                 </div>
     
                             </div>
                                 -->
                        </div>

                        <!-- Contenuto dinamico centrale -->
                        <div class="dynamic-content">
                            <label class="dynamic-label">
                                <a class="aAcsImp action-link" href="">
                                    <img src="img/download_import.png" alt="Scarica modello" class="dynamic-icon" />
                                    <span class="dynamic-span">Scarica modello </span>
                                </a>
                            </label>
                        </div>
                    </div>



                </div>
            </div>
            <br />
            <!-- Sezione tabella in attesa...della chimaata.. -->
            <div>
                <div class="details-import">
                    <div class="overlay" id="overlay-import" hidden="hidden"></div>

                    <!-- Div per la tabella -->
                    <div class="dataTable datatable-import-max">
                        <table id="fix-tabel-import">
                            <thead style="display: table; width: 100%;">
                                <tr>
                                    <th style="width: 10%">§§TBL/RESULT </th>
                                    <th style="width: 15%">§§TBL/DATE </th>
                                    <th style="width: 10%">§§TBL/TIME </th>
                                    <th style="width: 20%">§§TBL/TYPE </th>
                                    <th style="width: 20%">§§TBL/USERS </th>
                                    <th style="width: 10%">§§TBL/FILE </th>
                                     <th style="width: 10%">§§TBL/FILE_ERROR </th>
                                </tr>
                            </thead>
                            <tbody id="import-tbody-details" class="fixed-table">
                                <!-- Esempio di riga; questa sarà riempita dinamicamente -->

                            </tbody>
                        </table>
                    </div>

                    <!-- Div per il messaggio di errore -->
                    <div class="box">
                        <div class="details-import-header">
                            <i class="fa fa-info-circle" id="tooltip-message-import" data-bs-toggle="tooltip" title="Clicca sulla riga desiderata per visualizzare i dettagli"></i>
                            <h4 class="title-section-detail">§§LBL/TAB_DETAILS</h4>
                        </div>
                        <div id="detail-card-log" class="card-new card-new-import">
                            <ul class="graph-import-list">
                            </ul>
                        </div>
                    </div>

                </div>

            </div>


        </div>

    </div>


    <script id="paging-control" type="text/html"></script>

    <% #if DEBUG %>
    <script type="text/javascript" src="js/pages/accessControlImport.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
    <script type="text/javascript" src="dist/pages/accessControlImport.min.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #endif %>


    <script type="text/javascript">
        $(document).ready(function () {
            initAccessControlMenu();
            initAccessControlImport();
        });
    </script>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentInfo" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="ContentAlarms" runat="server">
    <uc1:NavMenu runat="server" ID="NavMenu" />

</asp:Content>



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

                    

<!-- 
     <div class="circle-container">
    
<div class="circle-background">
    <span class="circle-number">1</span>
</div>
<a class="aAcsImp" href="Template_ACS_Import.xlsx">
    <img src="img/download_import.png" title="Scarica modello xls" class="image-import" />

    Scarica modello
</a>

</div>
 <div class="circle-container">
      <div class="circle-background">
        <span class="circle-number">2</span>
    </div>
     
    <a class="aAcsImp">Carica dataset
 <img src="img/import_file.png" title="Carica il file xls" class="image-import" />
    </a>

</div>
    -->
                  <div class="interactive-layout">
                      <div style="display: inline-flex;">
                           <!-- Cerchio opzione 1 -->
                             <div class="circle-container">
                                 <div class="circle-import active" data-id="action-import-1" data-label="Scarica modello">
                                     1
                                 </div>
                                 <div class="connector-line"></div>
                             </div>

                             <!-- Cerchio opzione 2 -->
                             <div class="circle-container">
                                 <div class="circle-import" data-id="action-import-2" data-label="Carica dataset">
                                     2
                                 </div>
                                  
                             </div>

                      </div>
                   
                    <!-- Contenuto dinamico centrale -->
                    <div class="dynamic-content">
                        <label class="dynamic-label">
                            <a class="aAcsImp action-link" href="Template_UserBadgeImport.xlsx">
                                <img src="img/download_import.png" alt="Scarica modello" class="dynamic-icon"/>
                                    <span class="dynamic-span"> Scarica modello </span>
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
                    <!-- Div per la tabella -->
                    <div  class="dataTable" style="width: 70%;">
                        <table id="fix-tabel-import">
                            <thead style="display: table;width: 100%;">
                                <tr>
                                    <th style="width:15%">§§TBL/RESULT </th>
                                    <th style="width:30%">§§TBL/DATE </th>
                                    <th style="width:20%">§§TBL/TYPE </th>
                                    <th style="width:20%">§§TBL/PERSON </th>
                                    <th style="width:15%">§§TBL/FILE </th>
                                </tr>
                            </thead>
                            <tbody id ="import-tbody-details" class="fixed-table" >
                                <!-- Esempio di riga; questa sarà riempita dinamicamente -->
                            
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



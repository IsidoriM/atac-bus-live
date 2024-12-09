<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="AcsCsvTest.aspx.cs" Inherits="Landscape.Web.AcsCsvTest" %>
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

    <style>
    .aAcsImp {
        color: lightgray;
        cursor: pointer;
        text-decoration: underline;
    }

    .aAcsImp:visited {
        color: lightgray !important;
        text-decoration: underline;
    }

    .aAcsImp:hover {
        color: white;
        text-decoration: underline;
    }

    .aAcsImp:active {
        color: lightgray !important;
        text-decoration: underline;
    }

     .aAcsImp:focus {
        color: lightgray !important;
        text-decoration: underline;
    }
    </style>

    <table id="tblPaging" border="0" style="top:0; position:relative; width:100%; height:100%; " data-bind="visible: true">

        <tr style="text-align:center">
            <td style="vertical-align: top; display: inline-block;">
                <table border="0" class="formTable">
                    <tr>
                        <td colspan="2" style="text-align:center">
                            <input type="button" class="formButton" id="btnConfirm" value="Importa" onclick="showImportDialog();"/>
                        </td>
                    </tr>
                    
                </table>
                <br/><br/>
                <input type="button" class="formButton" id="btnNew" value="§§BTN/NEW" style="width:10vw; visibility:hidden" onclick="btnOnNew();"/>
            </td>
        </tr>
        <tr style="vertical-align:bottom; text-align:center">
            <td id="tdPaging">
                <!--ko paging-control: { pageIndex: pageIndex, itemCount: itemCount, perPage: perPage }--><!--/ko-->
            </td>
        </tr>
    </table>

    <script id="paging-control" type="text/html"></script>
  
    <script id="jsbin-javascript">
        
        var icons;
        var pageSize = 9;
        var imgOk = false;
        var searchText = null;
        var importDialog = null;
        var lastSelectedFileName = "";
        var lastSelectedFileData = [];
        var lastReceivedFileName = "";
        var lastReceivedFileData = [];
        var lastRequestID = null;
        var responseTimer;

        const msgType = {
            Message: 1,
            Completed: 2,
            Error: 3
        };

        // equivalente di AcsFileStatus
        const fileStatus = {
            PARSING: 1,
            PARSED: 2,
            PROCESSING: 3,
            PROCESSED: 4
        };

        function downloadBase64File() {
            const link = document.createElement("a");
            link.href = "data:application/octet-stream;base64," + lastReceivedFileData;
            link.download = lastReceivedFileName;
            link.click();
        }

        var importLinks = '<a class="aAcsImp" href="Template_ACS_Import.xlsx">Scarica</a>&nbsp;il modello, inserisci i dati richiesti e&nbsp;<label for="files" style="margin-bottom:0 !important"><a class="aAcsImp">importalo</a>&nbsp;nel sistema.</label>';

        function showImportDialog() {

            $('#imgCompleted').hide();
            $('#imgFailed').hide();
            $('#loading').hide();

            var dialog = '<table border="0" class="" style="width:100%">' +
                            '<tr>' +
                                '<td style="text-align:center">' +
                                    '<div style="position: relative; display: inline-block">' +
                                        '<img src="img/ok.png" id="imgCompleted" style="height:30%; display:none; position: absolute; top: 0; left: 70%; opacity: 0.9"></img>' +
                                        '<img src="img/ko.png" id="imgFailed" style="height:30%; display:none; position: absolute; top: 0; left: 70%; opacity: 0.9"></img>' +
                                        '<img src="img/acs-import.png" id="imgReadCard" style="width:50%;" />' +
                                    '</div>' +
                                '</td>' +
                            '</tr>' +
                            '<tr style="line-height:400%" >' +
                                '<td id="lblReaderInfo" style="text-align:center">' +
                                    '<input type="file" id="files" name = "files[]" style="display:none" accept=".xlsx" />' +
                                    '<div style="display: table; height: 13vh; width: 100%;">' +
                                        '<div id="loading" style="display:none; width:100%; height:100%">' +
                                            '<div class="spinner" style="top:68%; left:48%;transform:translate(-52%,-60%); position:absolute;" >' +
                                                '<div class="bounce1" style="opacity:0.6; !important; background-color: white"></div>' +
                                                '<div class="bounce2" style="opacity:0.6; !important; background-color: white"></div>' +
                                                '<div class="bounce3" style="opacity:0.6; !important; background-color: white"></div>' +
                                            '</div>' +
                                        '</div>' +
                                        '<div id="divImport" style="display: table-cell; vertical-align: middle; text-align: center; line-height: 130%">' +
                                            importLinks +
                                        '</div>' +
                                    '</div>' +
                                '</td>' +
                            '</tr>' +
                        '</table>';

            importDialog = bootbox.dialog({
                title: 'IMPORTAZIONE DA FILE EXCEL',
                message: dialog,
                //size: 'small',
                buttons: {
                    cancel: {
                        label: 'CHIUDI',
                        className: 'btn-default',
                        callback: function () {
                        }
                    }
                },
                onEscape: function () {
                }
            });
        }

        function startImportDialog() {
            showImportDialog();
        }

        function importMsg(text, type) {

            var div = $('#divImport');

            switch (type) {
                case msgType.Message:
                    break;
                case msgType.Error:
                    $('#imgFailed').fadeIn();
                    break;
                case msgType.Completed:
                    $('#imgCompleted').fadeIn();
                    break;
                default:
                    break;
            }

            div.html(text);
        }

        function manageParsed(result) {
            if (result.RowsWithErrors > 0) { // presenti righe con errori

                if (!result.ProcessedData) {
                    importMsg("Errore durante l'acquisizione del file. Download non disponibile.", msgType.Error);
                    return;
                }

                importMsg(  'Importazione fallita.</br><a class="aAcsImp" href="#" onclick="downloadBase64File();">Scarica</a> il report per visualizzare i dettagli,</br>' +
                            'correggi le incongruenze e riprova ad importare il file.', msgType.Error);

                lastReceivedFileData = result.ProcessedData;
                lastReceivedFileName = result.FileName;
            }
            else { // nessuna riga con errori

                if (result.RowsToImport == 0) {
                    importMsg("Il file non contiene nessuna riga da importare.", msgType.Error);
                    return;
                }
                else {

                    importMsg("Nessun problema riscontrato nel file.</br>Vuoi confermare l'acquisizione di " +
                        result.RowsToImport + " righe</b>?", msgType.Message);

                    var button = $('<button>')
                        .text('ACQUISISCI')
                        .addClass('btn btn-default')
                        .on('click', function () {
                            $(this).hide();
                            $('#loading').show();
                            importMsg("IMPORTAZIONE IN CORSO...", msgType.Message);
                            processFile();
                            return false; // previene la chiusura
                        });

                    importDialog.find('.modal-footer').append(button);
                }
            }
        }

        function manageProcessed(result) {
            if (result.RowsWithErrors > 0) {
                importMsg(  "Non è stato possibile importare il file.</br>E' possibile che altri utenti abbiano interferito con il processo.</br>" +
                            "Riprovare ad importare il file per ottenere un errore più dettagliato.", msgType.Error);
            }
            else {
                importMsg("File importato con successo.", msgType.Completed);
            }
        }

        function processFile() {
            _api("GetObj", "AcsFileImport", "ProcessFile", lastRequestID, function (result) {
                responseTimer = setInterval(function () { waitResponse(fileStatus.PROCESSED); }, 2000);
            });
        }

        function waitResponse(waitStatus) {
            _api("GetObj", "AcsFileImport", "GetResponse", lastRequestID, function (result) {
                if (result.Status == waitStatus) {
                    clearInterval(responseTimer);
                    $('#loading').hide();

                    if (waitStatus == fileStatus.PARSED)
                        manageParsed(result);
                    else if (waitStatus == fileStatus.PROCESSED)
                        manageProcessed(result);
                }
            });
        }

        function sendFile(fileName, data, startImport) {

            lastRequestID = getRandomID();

            _api("GetObjObj", "AcsFileImport", "ImportFile", {
                RequestID: lastRequestID,
                FileName: fileName,
                Data: data,
                StartImport: startImport
            }, function (result) {

                if (!result || result == -1) {
                    importMsg("Il server non ha risposto correttamente.", msgType.Message);
                }
                else { 
                    if (result.ErrorMessage)
                        importMsg(result.ErrorMessage, msgType.Error);
                    else {
                        importMsg("VERIFICA DEI DATI IN CORSO...", msgType.Message);
                        responseTimer = setInterval(function () { waitResponse(fileStatus.PARSED); }, 2000);
                    }
                }
            });
        }

        function onFileSelect(evt) {
            var file = evt.files[0];
            lastSelectedFileName = file.name;
            var reader = new FileReader();
            importMsg("UPLOAD DEL FILE...", msgType.Message);
            $('#loading').show();

            reader.onload = function (e) {
                lastSelectedFileData = Array.from(new Uint8Array(e.target.result));
                sendFile(lastSelectedFileName, lastSelectedFileData, false);
            };
            reader.readAsArrayBuffer(file);
        }

        $(document).ready(function () {
            pagingPageSize = pageSize;
        });

        $(document).on("change", "#files", function (e) {
            onFileSelect(e.target);
        });


    </script>
    
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentInfo" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="ContentAlarms" runat="server">
    <uc1:NavMenu runat="server" ID="NavMenu" />

    <script type="text/javascript">
        $(document).ready(function () {
            initSysConfigMenu();
        });
    </script>
</asp:Content>

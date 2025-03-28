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

var responseTimer;
var importDialog = null;
var lastSelectedFileName = "";
var lastSelectedFileData = [];
var lastReceivedFileName = "";
var lastReceivedFileData = [];
var lastRequestID = null;


function downloadBase64File() {
    const link = document.createElement("a");
    link.href = "data:application/octet-stream;base64," + lastReceivedFileData;
    link.download = lastReceivedFileName;
    link.click();
}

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
                            '<div style="display: table; height: 13vh; width: 100%;">' +
                                '<div id="loading" style="display:none; width:100%; height:100%">' +
                                    '<div class="spinner" style="top:68%; left:48%;transform:translate(-52%,-60%); position:absolute;" >' +
                                        '<div class="bounce1" style="opacity:0.6; !important; background-color: white"></div>' +
                                        '<div class="bounce2" style="opacity:0.6; !important; background-color: white"></div>' +
                                        '<div class="bounce3" style="opacity:0.6; !important; background-color: white"></div>' +
                                    '</div>' +
                                '</div>' +
                                '<div id="divImport" style="display: table-cell; vertical-align: middle; text-align: center; line-height: 130%">' +
                                '</div>' +
                               
                            '</div>' +
                        '</td>' +
                    '</tr>' +

                    '<tr>' +
                        '<td>' +
                            '<table id="tblFileErrors" class="dataTable" border="0" style="width:100%; display: block; max-height: 25vh; overflow-y: auto;">' +
                            '</table>'
                        '</td>' +
                    '</tr>' +

                '</table>';

    importDialog = bootbox.dialog({
        title: '§§LBL/DLG_TITLE',
        message: dialog,
        //size: 'small',
        buttons: {
            cancel: {
                label: '§§LBL/DLG_CANCEL',
                className: 'btn-default',
                callback: function () {
                }
            }
        },
        onEscape: function () {
        }
    });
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

        importMsg('§§MSG/FAILED_IMPORT_REPORT ' + result.RowsWithErrors + '. §§MSG/FAILED_IMPORT_RETRY', msgType.Error);
        $('#tblFileErrors').html('');

        var thead = $('<thead style="position: sticky; top: 0; z-index: 1;">');
        var row = $('<tr>');
        row.append($('<th style="padding-left:0; font-size: 0.6vw; background-color:darkred; width: 100%; white-space: nowrap; line-height: 3.5; display: inline-block;">').text('N. riga'));
        row.append($('<th style="padding-left:0; font-size: 0.6vw; background-color:darkred; width: 100%; white-space: nowrap; line-height: 3.5">').text('Errore'));
        thead.append(row);
        $('#tblFileErrors').append(thead);

        $.each(result.RowsErrors, function (index, obj) {
            //for (i = 0; i < 100; i++) {

                row = $('<tr>');
                row.append($('<td style="padding-left:0">').text(obj.RowIndex));
                row.append($('<td style="padding-left:0">').text(obj.ErrMessage));
                $('#tblFileErrors').append(row);
            //}
        });

        lastReceivedFileData = result.ProcessedData;
        lastReceivedFileName = result.FileName;
    }
    else { // nessuna riga con errori

        if (result.ErrorMessage) {
            importMsg(result.ErrorMessage, msgType.Error);
            return;
        }
        else if (result.RowsToImport == 0) {
            importMsg("§§MSG/EMPTY", msgType.Error);
            return;
        }
        else {

            importMsg(  "§§MSG/PARSED_OK</br>§§MSG/PARSED_CONFIRM " +
                        result.RowsToImport + " §§MSG/PARSED_ROWS</b>?", msgType.Message);

            var button = $('<button>')
                .text('§§LBL/CONFIRM')
                .addClass('btn btn-default')
                .on('click', function () {
                    $(this).hide();
                    $('#loading').show();
                    $('.btn-default').text("§§LBL/DLG_CLOSE");
                    importMsg("§§LBL/IMPORTING", msgType.Message);
                    processFile();
                    return false; // previene la chiusura
                });

            importDialog.find('.modal-footer').append(button);
        }
    }
}

function manageProcessed(result) {

    if (result.RowsWithErrors > 0) {
        importMsg("§§MSG/UNKNOWN_ERROR", msgType.Error);
    }
    else {
        importMsg("§§MSG/SUCCESS", msgType.Completed);
        getUserBadgeData();// ricarico l'elenco per aggiornarlo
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
            importMsg("§§MSG/WRONG_RESPONSE", msgType.Message);
        }
        else { 
            if (result.ErrorMessage)
                importMsg(result.ErrorMessage, msgType.Error);
            else {
                importMsg("§§LBL/VERIFYNG", msgType.Message);
                responseTimer = setInterval(function () { waitResponse(fileStatus.PARSED); }, 2000);
            }
        }
    });
}

function onFileSelect(evt) {
    var file = evt.files[0];
    lastSelectedFileName = file.name;
    var reader = new FileReader();
    importMsg("§§LBL/UPLOADING", msgType.Message);
    $('#loading').show();

    reader.onload = function (e) {
        lastSelectedFileData = Array.from(new Uint8Array(e.target.result));
        sendFile(lastSelectedFileName, lastSelectedFileData, false);
    };
    reader.readAsArrayBuffer(file);
}

$(document).on("change", "#files", function (e) {
    showImportDialog();
    onFileSelect(e.target);
});

// senza questo il change non scattara la seconda volta che viene selezionato un file
$(document).on("click", "#files", function (e) {
    this.value = null;
});
const msgType = { Message: 1, Completed: 2, Error: 3 };

var importDialog;
var lastRequestID;
var lastSelectedFileName;
var lastSelectedFileData = [];

// Mostra dialog importazione
function showImportDialog() {
    let dialog = `
        <div style="text-align:center;">
            <img id="imgCompleted" src="img/ok.png" style="display:none;width:40px;" />
            <img id="imgFailed" src="img/ko.png" style="display:none;width:40px;" />
            <div id="divImport" style="margin-top: 10px;"></div>
            <table id="tblFileErrors" class="dataTable" style="width:100%;display:none;margin-top:20px;"></table>
        </div>`;

    importDialog = bootbox.dialog({
        title: '§§LBL/DLG_TITLE',
        message: dialog,
        buttons: {
            cancel: {
                label: '§§LBL/DLG_CANCEL',
                className: 'btn-default'
            }
        }
    });
}

// Scrive messaggi nella dialog
function importMsg(msg, type) {
    $("#divImport").html(msg);
    if (type === msgType.Completed) $("#imgCompleted").show();
    if (type === msgType.Error) $("#imgFailed").show();
}

// Invia il file letto al controller API
function sendFile(fileName, data) {
    lastRequestID = getRandomID();

    console.log("Invio file:", fileName);

    _api("GetObjObj", "AcsUserBadgeImport", "ImportFile", {
        RequestID: lastRequestID,
        FileName: fileName,
        Data: data
    }, function (result) {
        console.log("Risposta ricevuta:", result);

        if (!result || result === -1) {
            importMsg("§§MSG/WRONG_RESPONSE", msgType.Error);
            return;
        }

        if (result.ErrorMessage) {
            importMsg(result.ErrorMessage, msgType.Error);
            return;
        }

        if (result.RowsWithErrors > 0) {
            importMsg("§§MSG/FAILED_IMPORT_REPORT " + result.RowsWithErrors, msgType.Error);
            renderErrors(result.RowsErrors);
        } else {
            importMsg("§§MSG/SUCCESS", msgType.Completed);
        }
    });
}

// Mostra errori nella tabella
function renderErrors(errors) {
    $('#tblFileErrors').show().empty();
    let thead = $('<thead><tr><th>N. riga</th><th>Errore</th></tr></thead>');
    $('#tblFileErrors').append(thead);

    errors.forEach(err => {
        let row = $('<tr>');
        row.append($('<td>').text(err.RowIndex));
        row.append($('<td>').text(err.ErrMessage));
        $('#tblFileErrors').append(row);
    });
}

// Quando selezioni il file
function onFileSelect(evt) {
    console.log("File selezionato");
    var file = evt.files[0];
    //if (!file) return;

    lastSelectedFileName = file.name;
    var reader = new FileReader();
    importMsg("§§LBL/UPLOADING", msgType.Message);
    $('#loading').show();
        
    reader.onload = function (e) {
        lastSelectedFileData = Array.from(new Uint8Array(e.target.result));
        console.log("File letto:", lastSelectedFileData);
        sendFile(lastSelectedFileName, lastSelectedFileData);
    };
    reader.readAsArrayBuffer(file);
}

// Eventi DOM
$(document).on("change", "#files", function (e) {
    console.log("CHANGE TRIGGERED");
    showImportDialog();
    onFileSelect(e.target);
});

$(document).on("click", "#files", function () {
    this.value = null;
    console.log("CLICK SU FILE INPUT (RESET)");
});

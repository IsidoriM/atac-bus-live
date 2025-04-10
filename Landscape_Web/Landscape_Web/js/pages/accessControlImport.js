const msgType = { Message: 1, Completed: 2, Error: 3 };

const type_IMPORT = ['CHIAVI-CATEGORIE', 'CHIAVI-PERSONE', 'PERSONE', 'SITI'];

var blockSelected = null;
var importDialog;
var lastRequestID;
var lastSelectedFileName;
var lastSelectedFileData = [];

// esito (Ko/Ok) - data azione -  tipologia - persona (nome-cognome) - message (ID-messaggio) - File (ID-File)
const listaAzioni = [
    {
        esito: "Ok",
        dataAzione: "13/02/2025",
        tipologia: "Chiavi persone",
        persona: "Mario Girolamo",
        message: "Import andato bene"
    },
    {
        esito: "Ko",
        dataAzione: "13/02/2025",
        tipologia: "Chiavi persone",
        persona: "Anna Rossi",
        message: {
            "1": "Codice fiscale errato",
            "2": "Dati mancanti nella colonna Nome"
        }
    },
    {
        esito: "Ok",
        dataAzione: "13/02/2025",
        tipologia: "Chiavi persone",
        persona: "Luca Bianchi",
        message: "Import andato bene"
    },
    {
        esito: "Ko",
        dataAzione: "13/02/2025",
        tipologia: "Chiavi persone",
        persona: "Sara Verdi",
        message: {
            "3": "Errore nel formato della data",
            "4": "Chiave duplicata"
        }
    },
    {
        esito: "Ok",
        dataAzione: "13/02/2025",
        tipologia: "Chiavi persone",
        persona: "Claudio Neri",
        message: "Import andato bene"
    },
    {
        esito: "Ko",
        dataAzione: "13/02/2025",
        tipologia: "Chiavi persone",
        persona: "Giulia Ferri",
        message: {
            "5": "Errore di connessione",
            "6": "Dati non validi"
        }
    },
    {
        esito: "Ok",
        dataAzione: "13/02/2025",
        tipologia: "Chiavi persone",
        persona: "Marco De Luca",
        message: "Import andato bene"
    },
    {
        esito: "Ko",
        dataAzione: "13/02/2025",
        tipologia: "Chiavi persone",
        persona: "Federica Morelli",
        message: {
            "7": "Nome troppo lungo",
            "8": "Codice fiscale duplicato"
        }
    },
    {
        esito: "Ok",
        dataAzione: "13/02/2025",
        tipologia: "Chiavi persone",
        persona: "Roberto Parisi",
        message: "Import andato bene"
    },
    {
        esito: "Ko",
        dataAzione: "13/02/2025",
        tipologia: "Chiavi persone",
        persona: "Alessandra Monti",
        message: {
            "9": "Errore nella chiave primaria",
            "10": "Valore mancante nella colonna Cognome"
        }
    }
];




/*  INIT PAGE */
function initAccessControlImport() {
    debugger;
    activeTooltip()
    generateBlockImport();

    // mettere nel click quando compaiono
    showGifAnimate();
}

function activeTooltip() {
    $('[data-bs-toggle="tooltip"]').tooltip({
        container: 'body', // Posiziona il tooltip nel body
        placement: 'top' // Fissa la posizione del tooltip
    });
}


/* Crea blocchi tipologie Import massivo */

function generateBlockImport() {

    const container = document.getElementById("containerIMPORT"); // Contenitore principale

    const group = document.createElement("div");
    group.classList.add("group-container");


    for (let j = 0; j < type_IMPORT.length; j++) {

        // Blocco
        const block = document.createElement("div");
        block.classList.add("block-container-import");
        block.setAttribute("data-id", `${type_IMPORT[j]}-${j}`);

        // Titolo
        const title = document.createElement("div");
        title.classList.add("block-title-import");
        title.textContent = type_IMPORT[j];

        block.classList.add("block-area-import");
        block.appendChild(title);  

        // aggancio nel div
        group.appendChild(block);
        container.appendChild(group)
        attachBlockEventListener(block);
    }


}

let isTransitioning = false;
function attachBlockEventListener(block) {
    const allBlocks = document.querySelectorAll(".block-container");


    block.addEventListener("click", () => {
        const importArea = document.getElementById('block-import-area');

        // Se è in corso una transizione, blocca ulteriori azioni
        if (isTransitioning) return;
        isTransitioning = true;

        // Disabilita temporaneamente i clic su tutti i blocchi
        allBlocks.forEach(otherBlock => {
            otherBlock.style.pointerEvents = "none";
        });

        // Click sullo stesso block gia selezionato / seleziono un'altro , selezione libera
        if (blockSelected == block) {
            importArea.classList.toggle('active'); 
            blockSelected.classList.remove("active");
            blockSelected = null;



        } else if (blockSelected != block && blockSelected != null) {
            blockSelected.classList.remove("active");
            block.classList.add("active");
            blockSelected = block;


        } else if (blockSelected == null) {
            blockSelected = block;
            importArea.classList.toggle('active'); 
            block.classList.add("active");

        }





        /*  GESTIRE ricarica tab LOG */
        // Riabilita i click su tutti i blocchi
        allBlocks.forEach(otherBlock => {
            otherBlock.style.pointerEvents = "auto";
        });


        isTransitioning = false;
    });
}

// attiva le gif
function showGifAnimate() {
    const aAcsImpElements = document.querySelectorAll('.aAcsImp');
    // Aggiungi l'evento 'mouseenter' a ogni elemento con classe 'aAcsImp'
    aAcsImpElements.forEach(element => {
    
        eventImages(element);
    });

    const tdImgElements = document.querySelectorAll('.tdDownload');
    tdImgElements.forEach(element => {

        eventImages(element);
    });
}

function eventImages(element) {
    element.addEventListener('mouseenter', (event) => {
        const related = event.relatedTarget;
        if (related && element.contains(related)) {
            return; // Non fare nulla se il cursore è già nell'elemento
        }

        const images = element.querySelectorAll('img');
        images.forEach(img => {
            // Modifica .png in .gif
            if (img.src.endsWith('.png')) {
                img.src = img.src.replace('.png', '.gif');
            }
        });
    });

    // Aggiungi l'evento 'mouseleave' per ripristinare il .png
    element.addEventListener('mouseleave', (event) => {
        const related = event.relatedTarget;
        // Verifica se il cursore sta andando verso un elemento interno
        if (related && element.contains(related)) {
            return; // Non fare nulla se il cursore si sposta verso l'interno
        }
        const images = element.querySelectorAll('img');
        images.forEach(img => {
            // Modifica .gif in .png
            if (img.src.endsWith('.gif')) {
                img.src = img.src.replace('.gif', '.png');
            }
        });
    });

}

// Mostra dialog importazione
function showImportDialog() {
    let dialog = `
        <div style="text-align:center;max-height: 600px;overflow: auto;">
            <img id="imgCompleted" src="img/ok.png" style="display:none;width:40px;" />
            <img id="imgFailed" src="img/ko.png" style="display:none;width:40px;" />
            <div id="divImport" style="margin-top: 10px;"></div>'
            <table id="tblFileErrors" class="dataTable" style="width:100%;display:none;margin-top:20px;">
             
                                <div id="loading" style="display:none; width:100%; height:100%">
                                    <div class="spinner" style="top:8%; left:48%;transform:translate(-52%,-60%); position:absolute;" >
                                        <div class="bounce1" style="opacity:0.6; !important; background-color: white"></div>
                                        <div class="bounce2" style="opacity:0.6; !important; background-color: white"></div>
                                        <div class="bounce3" style="opacity:0.6; !important; background-color: white"></div>
                                    </div>
                                </div>
            </table>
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
        $('#loading').hide(); 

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

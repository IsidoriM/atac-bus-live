const msgType = { Message: 1, Completed: 2, Error: 3 };

let _selection = { pointer: null, import: null };

const type_IMPORT = [
    {
        id: 1, status: '1', name: 'SITI', call: 'LogAcsFileImport', param: 'SiteImport',
        file: 'Template_SiteImport.xlsx', del: '',
        img: 'img/dashboard/site_white.png', img_style: 'width: 15%;'
    },
    {
        id: 2, status: '1', name: 'PERSONE', call: 'LogAcsFileImport', param: 'AcsUserImport',
        file: 'Template_AcsUserImport.xlsx', del: '',
        img: 'img/dashboard/persons_white.png', img_style: 'width: 15%;'
    },
    {
        id: 3, status: '1', name: 'CHIAVI-CATEGORIE', call: 'LogAcsFileImport', param: 'AcsBadgeCategoryImport',
        file: 'Template_BadgeCategoryImport.xlsx', del: '', 
        img: 'img/chiave_categoria.png', img_style: 'width: 20%;'
    },
    {
        id: 4, status: '1', name: 'CHIAVI-PERSONE', call: 'LogAcsFileImport', param: 'AcsUserBadgeImport',
        file: 'Template_UserBadgeImport.xlsx', del: '', 
        img: 'img/chiave_persone.png', img_style: 'width: 15%;'
    },


];

let isAnimating = false; // Flag per impedire animazioni multiple
let isTransitioning = false;


var blockSelected = null;
var importDialog;
var lastRequestID;
var lastSelectedFileName;
var lastSelectedFileData = [];
 


/*  INIT PAGE */
function initAccessControlImport() {

    activeSelector();
    activeTooltip()
    generateBlockImport();

    // mettere nel click quando compaiono
    showGifAnimate();
    setStartSelection();
}

// Attiva tooltip
function activeTooltip() {
    $('[data-bs-toggle="tooltip"]').tooltip({
        container: 'body', // Posiziona il tooltip nel body
        placement: 'top' // Fissa la posizione del tooltip
    });
}


// Gestisce click botton i circolari ( 1-2-0 )
function activeSelector() {

    const line = document.querySelector(".connector-line");
    const line_1 = document.querySelectorAll(".connector-line")[1];

    const circles = document.querySelectorAll(".circle-import");

    circles.forEach(circle => {
        circle.addEventListener("click", () => {
            if (isAnimating || _selection.import == null) return; // Blocca ulteriori clic durante l'animazione
            isAnimating = true;

            const id = circle.getAttribute("data-id");
            _selection.pointer = id ? id.split('-')[2] : '1';

          /*
            const dynamicContent = document.querySelector(".dynamic-content");
            const actionLink = dynamicContent.querySelector(".action-link");
            const dynamicIcon = dynamicContent.querySelector(".dynamic-icon");
            const dynamicSpan = dynamicContent.querySelector(".dynamic-span");
            const dynamicLabel = dynamicContent.querySelector('.dynamic-label');

            // create file input
            const input_file = document.createElement("input");
            input_file.type = 'file';
            input_file.id = 'files';
            input_file.accept = '.xlsx';
            input_file.style.display = 'none'

            // Crea il bottone
            const button = document.createElement("button");
            button.id = "deleteButton";
            button.type = "button"; // Non vogliamo un submit accidentale in caso di form
            button.style.border = "none"; // Stile base per il bottone
            button.style.backgroundColor = "transparent"; // Sfondo trasparente per evidenziare solo l'icona
          */

            // Disabilita temporaneamente tutti i cerchi
            circles.forEach(c => c.classList.add("disable-pointer"));

            // Rimuovi lo stato "active" da tutti i cerchi
            circles.forEach(opt => {
                opt.classList.remove("active");
                opt.style.opacity = "0.5";
            });

            // Aggiungi lo stato "active" e ripristina opacità al cerchio cliccato
            circle.classList.add("active");
            circle.style.opacity = "1";

            // Determina la direzione del flusso
            const previousActive = line.dataset.active || "action-import-1"; // Default partendo dall'1


            if (id === "action-import-1") {

                if (previousActive === "action-import-2") {
                    line.classList.remove("flowing-to-1-2");
                    line_1?.classList.remove("flowing-to-0-2");

                    line.classList.add("flowing-to-2-1");
                }
                else if (previousActive === "action-import-0") {
                    line.classList.remove("flowing-to-1-2");
                    line_1?.classList.remove("flowing-to-2-0", "flowing-to-1-0");

                    line_1?.classList.add("flowing-to-0-1");
                     setTimeout(() => {              
                         line.classList.add("flowing-to-2-1");
                     }, 350);
                }
            } else if (id === "action-import-2") {
                if (previousActive === "action-import-1") {
                    line.classList.remove("flowing-to-1-2", "flowing-to-2-1");
                    line_1?.classList.remove("flowing-to-1-0", "flowing-to-2-0", "flowing-to-0-1");

                    line.classList.add("flowing-to-1-2");
                }
                else if (previousActive === "action-import-0") {
                    line.classList.remove("flowing-to-1-2", "flowing-to-2-1");
                    line_1?.classList.remove("flowing-to-1-0", "flowing-to-2-0", "flowing-to-0-1");

                    line_1?.classList.add("flowing-to-0-2");
                }
            } else if (id === "action-import-0") {

                if (previousActive === "action-import-1") {
                    line.classList.remove("flowing-to-2-1", "flowing-to-1-2");
                    line_1?.classList.remove("flowing-to-0-1");

                    line.classList.add("flowing-to-1-2");
                    setTimeout(() => {
                        line_1?.classList.add("flowing-to-1-0");
                    }, 350);
     
                }
                else if (previousActive === "action-import-2") {
                    line.classList.remove("flowing-to-1-2");
                    line_1?.classList.remove("flowing-to-0-2");

                    line_1?.classList.add("flowing-to-2-0");
                }
            }

            line.dataset.active = id; // Aggiorna il punto attivo nella linea

            // Aggiorna il contenuto dinamico centrale

            setStartSelection();
          
            
            // Rimuove la classe "flowing" e ripristina interazioni
            setTimeout(() => {
                line.classList.remove("flowing-to-1-2", "flowing-to-2-1", "flowing-to-2-0", "flowing-to-0-2", "flowing-to-0-1", "flowing-to-1-0" );
                line_1?.classList.remove("flowing-to-1-2", "flowing-to-2-1", "flowing-to-2-0", "flowing-to-0-2", "flowing-to-0-1", "flowing-to-1-0");
                isAnimating = false; // Permette nuove animazioni

                // Riabilita tutti i cerchi
                circles.forEach(c => c.classList.remove("disable-pointer"));
            }, 700); // Tempo della transizione
        });
    });
}

/* Setta link download */
function setStartSelection() {

    if (_selection.import != null) {

        const dynamicContent = document.querySelector(".dynamic-content");
        const dynamicLabel = dynamicContent.querySelector('.dynamic-label');
        const actionLink = dynamicContent.querySelector(".action-link");
        const dynamicIcon = dynamicContent.querySelector(".dynamic-icon");
        const dynamicSpan = dynamicContent.querySelector(".dynamic-span");

        // create file input
        const input_file = document.createElement("input");
        input_file.type = 'file';
        input_file.id = 'files';
        input_file.accept = '.xlsx';
        input_file.style.display = 'none'

        // Crea il bottone
        const button = document.createElement("button");
        button.id = "deleteButton";
        button.type = "button"; // Non vogliamo un submit accidentale in caso di form
        button.style.border = "none"; // Stile base per il bottone
        button.style.backgroundColor = "transparent"; // Sfondo trasparente per evidenziare solo l'icona

        const import_file = document.getElementById('files');
        if (import_file)
            actionLink.removeChild(import_file);

        const del_button = document.getElementById('deleteButton');
        if (del_button)
            actionLink.removeChild(del_button);

        if (_selection.pointer == null || _selection.pointer == '1') {
            
            actionLink.href = _selection.import.file;
            dynamicIcon.src = "img/download_import.png";
            dynamicIcon.alt = "Scarica modello";

            dynamicLabel.setAttribute('for', '')
            dynamicSpan.textContent = "Scarica modello";
        }
        else if (_selection.pointer == '2') {
            //  <input type="file" id="files" style="display:none;" accept=".xlsx" />

            actionLink.appendChild(input_file);
            actionLink.removeAttribute('href')
            dynamicIcon.src = "img/import_file.png";
            dynamicIcon.alt = "Carica dataset";

            dynamicLabel.setAttribute('for', 'files')
            dynamicSpan.textContent = "Carica dataset";
        }
        else if (_selection.pointer == '0') {
            // onclick = "OpenPromptDelete()"
            //  <input type="file" id="files" style="display:none;" accept=".xlsx" />
            actionLink.removeAttribute('href')

            actionLink.addEventListener("click", OpenPromptDelete)

            dynamicIcon.src = "img/trash.png";
            dynamicIcon.alt = "Cancella storico log.";

            dynamicLabel.setAttribute('for', '')
            dynamicSpan.textContent = "Cancella storico log";

            actionLink.appendChild(button);

        }
    }
}

/* Crea blocchi tipologie Import massivo */
function generateBlockImport() {

    const container = document.getElementById("containerIMPORT"); // Contenitore principale
    const group = document.createElement("div");
    group.classList.add("group-container");

    for (let j = 0; j < type_IMPORT.length; j++) {

        const id_name = type_IMPORT[j].id + '_' + type_IMPORT[j].name;
        // Blocco
        const block = document.createElement("div");
        block.classList.add("block-container-import");
        block.setAttribute("data-id", `${type_IMPORT[j].name}_${j}`);

        // Titolo
        const title = document.createElement("div");
        title.classList.add("block-title-import");
        title.textContent = type_IMPORT[j].name;

        // Crea l'immagine
        const img = document.createElement("img");
        img.src = type_IMPORT[j].img;
        img.id = 'img_' + j + '_' + type_IMPORT[j].name;
        img.style = type_IMPORT[j].img_style;

        block.classList.add("block-area-import");
        block.appendChild(title);  
        block.appendChild(img);  

        // aggancio nel div
        group.appendChild(block);
        container.appendChild(group)

        if (type_IMPORT[j].status == '1')
            attachBlockEventListenerImport(block, id_name);
        else {
            block.style.opacity = '0.7';
            block.style.cursor = 'no-drop'       
        }
    }
}

// Funzione CLICK blocchi 
function attachBlockEventListenerImport(block, id_name) {
    const allBlocks = document.querySelectorAll(".block-container");

    block.addEventListener("click", () => {

        const importArea = document.getElementById('block-import-area'); 
        _selection.import = type_IMPORT.find(x => x.id == id_name.split('_')[0]);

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
            _selection.import = null;

        } else if (blockSelected != block && blockSelected != null) {
            blockSelected.classList.remove("active");
            block.classList.add("active");
            blockSelected = block;

        } else if (blockSelected == null) {
            blockSelected = block;
            importArea.classList.toggle('active'); 
            block.classList.add("active");
        }

        getLogImport()
        setStartSelection()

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
            <div id="divImport" style="margin-top: 10px;"></div>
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

    _apiFile("GetObjObj", _selection.import.param, "ImportFile", {
        RequestID: lastRequestID,
        FileName: fileName,
        Data: data
    }, function (result) {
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
    }).then((result) => {
        // ricarica tab....
        getLogImport()
    });
}

/* Valorizza tabella Log */
function getLogImport() {

    if (blockSelected != null) {
 
        let name_id = blockSelected.getAttribute("data-id").split('_')[0];
        let obj = type_IMPORT.filter(x => x.name == name_id)[0];
        const body = document.getElementById('import-tbody-details');
        let overlay = document.getElementById('overlay-import');

        while (body.firstChild) {
            body.removeChild(body.firstChild); // Rimuove ogni elemento figlio
        }

        if (obj && obj.call != '') {
       
            overlay.removeAttribute("hidden");

            _api("getList", obj.call, "LogAcsFileImportGet", obj.param, function (result) {
                // console.log("Risposta ricevuta:", result);
               
                for (let i = 0; i < result.length; i++) {
                   
                    // Crea la riga (<tr>)
                    const tr = document.createElement("tr");
                    
                    // Immagine (<td>)
                    const tdImage = document.createElement("td");
                    const img = document.createElement("img");
                    img.src = result[i].ImportStatus === "COMPLETED" ? "img/dashboard/access_ok.png" : result[i].ImportStatus === "WARNING" ? "img/dashboard/caution_y.png" : "img/dashboard/access_ko.png";
                    img.alt = result[i].ImportStatus === "COMPLETED" ? "Ok" : result[i].ImportStatus === "WARNING" ? "Warning":  "Error";
                    img.classList.add("image-tab-import");
                    if (result[i].ImportStatus === "WARNING")
                        img.style.transform = "scale(1.5)"
                    tdImage.appendChild(img);

                    if (result[i].ImportStatus == "COMPLETED")
                        this.activeTooltipByElement(tdImage, 'Importazione avvenuta con successo!')
                    else if (result[i].ImportStatus == "WARNING")
                        this.activeTooltipByElement(tdImage, 'Importazione parziale')
                    else 
                        this.activeTooltipByElement(tdImage, 'Importazione fallita')




                    // datetime (<td>)
                    const tdDate = document.createElement("td");
                    const date = new Date(result[i].DateLog);
                    const formattedDate = `${date.toLocaleDateString()}`;
                    const formattedTime = `${date.toLocaleTimeString()}`;
                    tdDate.innerHTML = `${formattedDate}`;


                    // Time (<td>)
                    const tdTime = document.createElement("td");
                    tdTime.innerHTML = `<span style="font-size: smaller; display: block;">${formattedTime}</span>`;

                    // type (<td>)
                    const tdType = document.createElement("td");
                    tdType.textContent = obj.name;

                    // name (<td>)
                    const tdFullName = document.createElement("td");
                    tdFullName.textContent = result[i].FullName;

                    // download file (<td>)
                    
                    const tdDownload = document.createElement("td");
                    tdDownload.classList.add("tdDownload");
                    const imgDownload = document.createElement("img");
                    imgDownload.src = "img/download_import.png";
                    imgDownload.title = "Scarica modello inserito";
                    imgDownload.classList.add("image-import");
                    imgDownload.onclick = function () { getFile(1,result[i].Id) };
                    imgDownload.setAttribute("data-id", `idFileImport-${result[i].Id}`);
                    tdDownload.appendChild(imgDownload);

                     
                    // download file ERROR(<td>)

                    const tdDownload_Error = document.createElement("td");
                    tdDownload_Error.classList.add("tdDownload");
                    const imgDownload_Error = document.createElement("img");
                    imgDownload_Error.src = "img/download_import.png";
                    imgDownload_Error.title = "Scarica modello righe errate";
                    imgDownload_Error.classList.add("image-import");
                    imgDownload_Error.onclick = function () { getFile(2,result[i].Id) };
                    imgDownload_Error.setAttribute("data-id", `idFileError-${result[i].Id}`);
                    tdDownload_Error.appendChild(imgDownload_Error);

                    if (result[i].HasAttachment == false) {
                        tdDownload_Error.style.opacity = "0";
                        tdDownload_Error.style.pointerEvents = "none"
                    }

                    // Aggiungi le colonne alla riga
                    tr.appendChild(tdImage);
                    tr.appendChild(tdDate);
                    tr.appendChild(tdTime);
                    tr.appendChild(tdType);
                    tr.appendChild(tdFullName);
                    tr.appendChild(tdDownload);
                    tr.appendChild(tdDownload_Error);

                    tr.onclick = function () {
                        getDetailsImport(result[i].Id); // La funzione viene chiamata solo al click
                    };                    // Aggiungi la riga al tbody
                    body.appendChild(tr);

                }

                syncTableColumnWidths()
                adjustTableHeadAlignment()
                showGifAnimate() 

                overlay.setAttribute('hidden', true)
            });
        }
    }
      
}

// Download file
function getFile(num,id) {

    var func_name = num == 1 ? "LogAcsFileImportDownloadFile" :"LogAcsFileImportDownloadFileError";
    _api("getObj", "LogAcsFileImport", func_name, id, function (result) {

        if (result == -1) {
            console.error('Error on file')
            return;
        }
        const binaryString = atob(result.FileData); 
        const binaryData = new Uint8Array(binaryString.length);
        for (let i = 0; i < binaryString.length; i++) {
            binaryData[i] = binaryString.charCodeAt(i);
        }
        const blob = new Blob([binaryData]);
        const url = window.URL.createObjectURL(blob);
        var a = document.createElement("a"); 
        a.href = url;
        a.download = result.FileName;
        a.click(); 
    });
 
}


/* VALORIZZA dettaglio riga */

async function getDetailsImport(id) {

    let overlay = document.getElementById('overlay-import');
    overlay.removeAttribute("hidden");
    overlay.classList.toggle('active');

    await _api("getList", "LogAcsFileImport", "LogAcsFileImportDetailGet", id, function (result) {

        renderImportDetails(result, '.graph-import-list');
        // Scrool in caso di successo ??

        setTimeout(() => {
            const targetDiv = document.getElementById('detail-card-log'); // Seleziona il div con l'ID 'card-new'
             
            if (targetDiv) {
                targetDiv.scrollIntoView({
                    behavior: 'smooth', // Scrolla in modo fluido
                    block: 'center',    // Centra l'elemento nella pagina
                    inline: 'nearest'   // Posiziona orizzontalmente vicino
                });
              
            } else {
                console.error("Elemento con ID 'card-new' non trovato!");
            }
            
            overlay.classList.toggle('active');

            overlay.setAttribute('hidden', true)

        }, 800);

    });
}

// Visualizza dettagli RIGA  cliccata
function renderImportDetails(importData, listSelector) {
    try {

        const listElement = document.querySelector(listSelector); // Seleziona la lista tramite il selettore
        if (!listElement) throw new Error(`Elemento con selettore "${listSelector}" non trovato.`);

        // Pulisce la lista prima di aggiungere i dati
        listElement.innerHTML = '';

        // Itera sui dati per creare gli elementi della lista
        importData.forEach(item => {
            // Crea un elemento <li> per ciascuna riga
            const listItem = document.createElement('li');
            listItem.classList.add('li-import-details');
            listItem.style.justifyContent = 'center';


            // Aggiungi il contenuto della riga con dettagli
            const rowDetails = document.createElement('span');
            rowDetails.classList.add('span-import-details');
            let message_err = item.RowErrMessage.length > 0 ?
                `<br />` +
                `<span class="import-details-message">  ${item.RowErrMessage}</span> ` :
                `<span class="import-details-message">  ${item.RowErrMessage}</span> `;

            rowDetails.innerHTML = ` 
                <strong class="strong-import-title">${item.RowIndex} </strong>` +
                message_err +
                `<br />` +
                `<span class="import-details-data"> - ${item.OriginalData}</span>`
            ;

            // Componi l'elemento della lista
            listItem.appendChild(rowDetails); // Aggiungi i dettagli della riga

            // Aggiungi l'elemento <li> alla lista
            listElement.appendChild(listItem);
        });

        if (importData.length == 0) {
            const noItem = document.createElement('h3');

            noItem.textContent = "Dati non disponibili";
            listElement.appendChild(noItem);
        }

    } catch (error) {
        console.error("Errore durante il rendering della lista:", error);
        alert("Si è verificato un problema durante il caricamento della lista. Controlla la console per maggiori dettagli.");
    }
}

// Funzioni  grafiche per renderizzazione dettaglio log
function adjustTableHeadAlignment() {
    const table = document.querySelector("#fix-tabel-import");
    const thead = table.querySelector("thead");
    const tbody = table.querySelector("tbody");

    // Calcola la larghezza della scrollbar
    const scrollbarWidth = tbody.clientWidth * 100 / tbody.offsetWidth;
    
    // Applica margine o padding al thead per compensare la scrollbar
    if (scrollbarWidth > 0) {
        thead.style.width = `${scrollbarWidth}%`;
    } else {
        thead.style.width = '100%'
    }
}
function syncTableColumnWidths() {
    // Seleziona le celle del thead
    const table = document.querySelector("#fix-tabel-import");
    const thead = table.querySelector("thead");
    const tbody = table.querySelector("tbody");

    // Ottieni larghezze delle colonne del thead
    const headerCells = thead.querySelectorAll("th");
    const bodyRows = tbody.querySelectorAll("tr");

    // Applica larghezze corrispondenti ai td nel tbody
    bodyRows.forEach(row => {
        const bodyCells = row.querySelectorAll("td");
        headerCells.forEach((headerCell, index) => {

            // Applica larghezza della cella del thead alla cella corrispondente nel tbody
            if (bodyCells[index]) {
                bodyCells[index].style.width = `${headerCell.offsetWidth}px`;
            }
        });
    });
}



// Mostra errori nella tabella dell'input file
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
    var file = evt.files[0];
    //if (!file) return;
    if (file.type != 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'
        && file.type != 'application/vnd.ms-excel'
        && file.type != 'text/csv') {
        importMsg("§§MSG/WRONG_FILE_TYPE", '');
        return;
    }

    lastSelectedFileName = file.name;
    var reader = new FileReader();
    importMsg("§§LBL/UPLOADING", msgType.Message);
    $('#loading').show();

    reader.onload = function (e) {
        lastSelectedFileData = Array.from(new Uint8Array(e.target.result));
        sendFile(lastSelectedFileName, lastSelectedFileData);
    };
    reader.readAsArrayBuffer(file);
}

// Eventi DOM FIle
$(document).on("change", "#files", function (e) {
    showImportDialog();
    onFileSelect(e.target);
});

$(document).on("click", "#files", function () {
    this.value = null;
});

// Funzione apertura form eliminazione
function OpenPromptDelete() {
    if (_selection.pointer == '0') {
        
        bootbox.confirm({
            message: "§§MSG/TEXT_DEL",
            buttons: {
                confirm: {
                    label: "§§MSG/DELETE_LOG",
                    value: true,
                    className: 'btn-success'
                },
                cancel: {
                    label: "§§MSG/NULL_OPERATION",
                    value: false,
                    className: 'btn-danger'
                }
            },
            callback: function (result) {
                if (result) {
                 //   console.log(result)
                 //   console.log(_selection);
                }
            }
        });
    }
    
}


function activeTooltipByElement(element, tooltipText) {

$(element)
    .attr('data-original-title', tooltipText)
    .tooltip({
        container: 'body',
        placement: 'top',
        html: true,
        trigger: 'hover focus'
    });

}


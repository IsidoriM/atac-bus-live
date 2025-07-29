let activeBlock = null; // Tieni traccia del blocco attivo
let isTransitioning = false; // Variabile globale per controllare lo stato delle transizioni
let workers_areas = null;  // oggetto che contiene conattori zone
let idIconDevicePath = []; // salva le icone
const action = "VIEW_LINK";

// grafici 
let pieChart = null;
let barChart = null;
let doughnutChart = null;
let linearSeriesChart = null;

let timelineLogChart = null;
let pieLogChart = null;

//Oggetti per info grafici
const legendIndexToSiteID = {};
const legendIndexToDeviceID = {};


// Default chart 
let default_tooltip_chart = {
    clip: false,
    backgroundColor: 'rgba(0, 0, 0, 0.7)',
    titleColor: '#fff',
    bodyColor: '#ddd',
    borderColor: '#fff',
    borderWidth: 0,
    padding: 10,
    titleFont: { size: 22, weight: 'bold' },
    bodyFont: { size: 18 }
};
let default_legend_chart = {
    labels: {
        usePointStyle: true,
        color: 'white',
        font: {
            size: 17,
        },
        pointStyle: 'rectRounded',
        strokeStyle: 'white'
    },
    position: 'top',
};
let default_data_labels_chart = {
    color: '#000',
    font: {
        size: 28,       // Dimensione del testo
        weight: "bold", // Evita di forzare "bold", usa "normal" per una resa più uniforme
        family: 'Arial, sans-serif' // Specifica un font chiaro e leggibile
    },
    clip: false,
};

// contatori 
const contatoriData = [
    {
        src: "img/dashboard/site_white.png",
        id: "imgCabina",
        style: "width: 30px;height:30px;",
    },
    {
        src: "img/dashboard/device_white.png",
        id: "imgDevice",
        style: "width: 30px;height:30px; transform: scale(1.4);",
    },
    {
        src: "img/dashboard/persons_white.png",
        id: "imgPersons",
        style: "width: 30px;height:30px;",
    }
];

// Recupero info dal file traduzione
//    "§§MSG/WRONG_START_DATE"    ==>  §§ + Name of LangGroup + Name LangLabel

//                                                                                    "§§MSG/WRONG_END_DATE_GT_START"

/*  FUNZIONI PAGINA */

// Gestisce altezza dinamica dovuta all'hidden
window.addEventListener("resize", () => {
    const details = document.getElementById("pageCentral");

    if (details && details.classList.contains("show")) {
        setTimeout(() => {
            updateMaxHeight(details);  
            setHeightofDetailsTU()

        }, 250); // Ritardo breve per sincronizzare il layout
    }
});

// Rimuove tooltip grafico barre con foto
// Listener globale per lo scroll
const scrollableElement = document.querySelector('#pageCentral') || window;
scrollableElement.addEventListener('scroll', () => {

    const tooltipEl = document.getElementById('x-axis-tooltip');
    if (tooltipEl && tooltipEl.style.opacity === '1') {
        // Memorizza la posizione iniziale dello scroll se non esiste
        if (!tooltipEl._scrollStart) {
            tooltipEl._scrollStart = { x: scrollableElement.scrollLeft || window.scrollX, y: scrollableElement.scrollTop || window.scrollY };
        }

        // Calcola la differenza di scroll
        const deltaScrollX = Math.abs((scrollableElement.scrollLeft || window.scrollX) - tooltipEl._scrollStart.x);
        const deltaScrollY = Math.abs((scrollableElement.scrollTop || window.scrollY) - tooltipEl._scrollStart.y);

        // Se lo scroll supera 10px, nascondi il tooltip
        if (deltaScrollX > 10 || deltaScrollY > 10) {
            tooltipEl.style.opacity = '0'; // Nascondi il tooltip
            tooltipEl._scrollStart = null;
        }
    }
});
// Evento per nascondere il tooltip quando il mouse lascia il grafico DEVICE (bar)
document.querySelector('#barDeviceChart').addEventListener('mouseleave', () => {
    const tooltipEl = document.querySelector('x-axis-tooltip');

    if (tooltipEl) {
        tooltipEl.style.opacity = '0'; // Nascondi il tooltip
        setTimeout(() => {
            if (tooltipEl) {
                tooltipEl.remove(); // Rimuovi il tooltip dal DOM
                tooltipEl = null; // Reset della variabile
            }
        }, 300); // Ritardo opzionale per un effetto più fluido
    }
});
// Gestione altezza pagina
function updateMaxHeight(details) {
    if (details.classList.contains("show")) {
        details.style.maxHeight = 'max-content';// details.scrollHeight + 100 + "px";
    }
}



/* COLORI */
//Gestione Colori Chart(Siti)/DEVICE
function getColorMapping() {
    return {
        1: 'rgba(54, 162, 235, 0.5)',  // Blu vivace
        2: 'rgba(255, 159, 64, 0.5)',  // Arancio morbido
        3: 'rgba(75, 192, 192, 0.5)', // Verde pastello
        4: 'rgba(153, 102, 255, 0.5)', // Viola tenue
        5: 'rgba(255, 206, 86, 0.5)'  // Giallo luminoso
    };
}
function getDeviceColorMapping() {
    return   [
        'rgba(255, 26, 104, TRANSPARENCY)',
        'rgba(54, 162, 235, TRANSPARENCY)',
        'rgba(255, 206, 86, TRANSPARENCY)',
        'rgba(175, 80, 12, TRANSPARENCY)',
        'rgba(153, 102, 255, TRANSPARENCY)',
        'rgba(255, 159, 64, TRANSPARENCY)',
        'rgba(75, 192, 192, TRANSPARENCY)',
        'rgba(128, 0, 128, TRANSPARENCY)', // Un viola intenso
        'rgba(0, 128, 128, TRANSPARENCY)', // Un bel turchese
        'rgba(0, 0, 0, TRANSPARENCY)' // Nero (già presente)
    ];
}
// COLORI - Funzioni
function generateVariantColor(baseColor, variationIndex) {
    const opacities = ['0.5', '0.6', '0.7', '0.8', '0.9', '1.0']; // Opacità diverse
    return baseColor.replace('0.5', opacities[variationIndex % opacities.length]);
}
function generateVariantColorHSL(baseColor, variationIndex) {
    // Converti colore base (es. rgba) in HSL - puoi usare una libreria come chroma.js
    const hslColors = [
        'hsl(210, 70%, 60%)', // Blu vivace
        'hsl(30, 80%, 55%)',  // Arancio
        'hsl(180, 60%, 50%)', // Verde acqua
        'hsl(260, 60%, 70%)', // Lilla
        'hsl(50, 90%, 65%)'   // Giallo
    ];
    const baseHSL = hslColors[variationIndex % hslColors.length];

    // Cambia leggermente la luminosità per creare varianti
    const lightnessAdjustment = (variationIndex % 5) * 5; // Cambia la luminosità di +/-5%
    return baseHSL.replace(/(\d+%)\)/, (lightness) => {
        const newLightness = parseInt(lightness) + lightnessAdjustment;
        return `${Math.min(100, newLightness)}%)`; // Limita a un massimo del 100%
    });
}
// Colori in base all'Ip
function generateColorFromIP(ip) {
    let hash = 0;
    for (let i = 0; i < ip.length; i++) {
        hash = ip.charCodeAt(i) + ((hash << 5) - hash);
    }

    const h = Math.abs(hash % 360); // Tonalità (0-360 gradi)
    const s = 80 + (hash % 20); // Saturazione vivace (80%-100%)
    const l = 50; // Luminosità vivace

    return `hsl(${h}, ${s}%, ${l}%)`;
}


/* TIME BUTTON*/
// // 
$(document).on("change", "#filterTime-start, #filterTime-end", function (e) {
   // console.log("CHANGE TRIGGERED");
    checkTimeInterval(this.id);

});

function checkTimeInterval(id) {
    const startTimer = document.getElementById('filterTime-start').value;
    const endTimer = document.getElementById('filterTime-end').value;

    if (endTimer < startTimer) {
        bootbox.alert("§§MSG/WRONG_END_TIME_MINUS",
            function (result) {
                setTimeout(function () { $("#" + id)[0].focus() }, 100);
            });

    }
}

/* DATE buttons */

$(document).on('input', "#txtDtStart, #txtDtStartLog, #txtDtSelectedLog, #txtDtEnd, #txtDtEndLog", function () {
    let currentValue = $(this).val();
    currentValue = currentValue.replace(/[-_.\\]/g, '/'); // Sostituisce "-", "_", ".", e "\\" con "/"
    $(this).val(currentValue);
    if (currentValue.length > 10)
        $(this).val(currentValue.substring(0,10));
});


$(document).on('change', "#txtDtStart, #txtDtStartLog, #txtDtSelectedLog", function (e) {
    if (dateFormat(this.value, dateFormatString))
    {
        syncronizeDateFromText(this.id);
        if (checkSelectedDayPicker(this.id, this.value) == false) {

            const id_text = 'txtDtSelectedLog';
            $('#' + id_text)[0].value = '';
            syncronizeDateFromText(id_text);
            GetMyLogs();
            let mess = "§§MSG/WRONG_DATE";
            bootbox.alert(mess,
                function (result) {
                    setTimeout(function () { $(e.target).focus(); }, 100);
                });
            return "";

        }
        return;
    }
    let mess = this.id != 'txtDtSelectedLog' ? "§§MSG/WRONG_START_DATE" : "§§MSG/WRONG_DATE";
    bootbox.alert(mess,
        function (result) {
            setTimeout(function () { $(e.target).focus(); }, 100);
        });
});


function checkSelectedDayPicker(id, value) {
    if (id == 'txtDtSelectedLog') {

        const startPicker = document.getElementById('txtDtStartLog').value;
        const endPicker = document.getElementById('txtDtEndLog').value;
        const startDate = startPicker ? parseDate(startPicker) : null;
        const endDate = endPicker ? parseDate(endPicker) : null;
        function isDateValid(value) {
            const parsedDate = tryParseDate(value);  
            if (!parsedDate) return false;  

            const testDate = parseDate(parsedDate);  
            if (startDate && testDate < startDate) return false;  
            if (endDate && testDate > endDate) return false;  

            return true; // La data è valida
        }

         
        if (!isDateValid(value)) {
//            console.log("La data non è valida.");
            return "";
        }
    
        return true;
    }
    return true;
}

 

function syncronizeDateFromText(id_text) {

    let id_button = id_text?.replace('txt', 'btn');

    const dateValue = $("#" + id_text)[0].value; // Valore del testo nel campo di input
    const datePickerInstance = $("#" + id_button).data('datepicker'); // Recupera l'istanza del datepicker

    if (datePickerInstance) {
        const parts = dateValue.split(/[-/]/); // Il regex intercetta sia "-" che "/" // Supponendo il formato dd/mm/yyyy
        const newDate = new Date(parts[2], parts[1] - 1, parts[0]);
        $("#" + id_button).datepicker('setDate', newDate);
        $("#" + id_button).val('>>')
    }
    return;
}


function initFilterDateInput() {
    // Gestione filtri date
    $('#txtDtStart, #txtDtEnd').change(function () {
        checkHasValues();
    });


    $("#btnDtStart").datepicker({
        format: dateFormatString,
        language: datePickerLanguage,
        autoclose: true,
        todayHighlight: true,
        forceParse: false,
        toggleActive: false
    }).on('hide', dtStartChanged);

    $('#btnDtStart').click(function () {
        $('#btnDtStart').datepicker('show');
    });

    $("#btnDtEnd").datepicker({
        format: dateFormatString,
        language: datePickerLanguage,
        autoclose: true,
        todayHighlight: true,
        forceParse: false,
        toggleActive: false
    }).on('hide', dtEndChanged);

    $('#btnDtEnd').click(function () {
        $('#btnDtEnd').datepicker('show');
    });
}
function dtStartChanged(ev) {
    $(this).datepicker("hide");
    if (typeof ev.date == "undefined")
        return;
    $(this)[0].value = ">>";
    $("#txtDtStart")[0].value = ev.date.formatDate(dateFormatString);
    checkHasValues();
    updateTooltipDate();
}
function dtEndChanged(ev) {
    $(this).datepicker("hide");
    if (typeof ev.date == "undefined")
        return;
    $(this)[0].value = ">>";
    $("#txtDtEnd")[0].value = ev.date.formatDate(dateFormatString);
    checkHasValues();
    updateTooltipDate();
}
function checkHasValues(){

    if ($("#txtDtStart")[0].value != null && $("#txtDtEnd")[0].value != null &&
        $("#txtDtStart")[0].value != '' && $("#txtDtEnd")[0].value != '') {

            const startDate = parseDate($("#txtDtStart")[0].value);
            const endDate = parseDate($("#txtDtEnd")[0].value);

            // Verifica se la data di start è maggiore della data di endw
            if (startDate > endDate)
                bootbox.alert("§§MSG/WRONG_END_DATE_GT_START",
                    function (result) {
                        setTimeout(function () { $("#txtDtStart")[0].focus() }, 100);
                    });
         

            const activeBlock = document.querySelector('.block-container.active');
            // Recupera il valore di data-id, se l'elemento esiste
            if (activeBlock) {
                const dataId = activeBlock.getAttribute('data-id')?.split("-")[0];
                getAccessHistoryOfTenants(dataId);
            } else {
                console.error('Nessun block-container attivo trovato.');
            }
        }
}

// LOG AREA
function initFilterDateInputLog() {
    // Gestione filtri date
    $('#txtDtStartLog, #txtDtEndLog').change(function () {
        checkHasValuesLog();
        GetMyLogs();
    });

    // start day
    $("#btnDtStartLog").datepicker({
        format: dateFormatString,
        language: datePickerLanguage,
        autoclose: true,
        todayHighlight: true,
        toggleActive: false
    }).on('hide', dtStartChangedLog);

    // end day
    $('#btnDtStartLog').click(function () {
        $('#btnDtStartLog').datepicker('show');
    });

    $("#btnDtEndLog").datepicker({
        format: dateFormatString,
        language: datePickerLanguage,
        autoclose: true,
        todayHighlight: true,
        toggleActive: false
    }).on('hide', dtEndChangedLog);

    $('#btnDtEndLog').click(function () {
        $('#btnDtEndLog').datepicker('show');
    });

    // selected day  // txtDtSelectedLog
    $("#btnDtSelectedLog").datepicker({
        format: dateFormatString,
        language: datePickerLanguage,
        autoclose: true,
        todayHighlight: true,
        toggleActive: false
    }).on('hide', dtSelectedChangedLog);

    $('#btnDtSelectedLog').click(function () {
        $('#btnDtSelectedLog').datepicker('show');
    });

}
function dtStartChangedLog(ev) {
    $(this).datepicker("hide");
    if (typeof ev.date == "undefined")
        return;
    $(this)[0].value = ">>";
    $("#txtDtStartLog")[0].value = ev.date.formatDate(dateFormatString);
    checkHasValuesLog();
    GetMyLogs();

}
function dtEndChangedLog(ev) {
    $(this).datepicker("hide");
    if (typeof ev.date == "undefined")
        return;
    $(this)[0].value = ">>";
    $("#txtDtEndLog")[0].value = ev.date.formatDate(dateFormatString);
    checkHasValuesLog();
    GetMyLogs();

}
function dtSelectedChangedLog(ev) {
    $(this).datepicker("hide");
    if (typeof ev.date == "undefined")
        return;
    $(this)[0].value = ">>";
    $("#txtDtSelectedLog")[0].value = ev.date.formatDate(dateFormatString);
    searchLogs() 
}
function checkHasValuesLog() {

    if ($("#txtDtStartLog")[0].value != null && $("#txtDtEndLog")[0].value != null &&
        $("#txtDtStartLog")[0].value != '' && $("#txtDtEndLog")[0].value != '') {

        const startDate = parseDate($("#txtDtStartLog")[0].value);
        const endDate = parseDate($("#txtDtEndLog")[0].value);

        // Verifica se la data di start è maggiore della data di endw
        if (startDate > endDate)
            bootbox.alert("§§MSG/WRONG_END_DATE_GT_START",
                function (result) {
                    setTimeout(function () { $("#txtDtStartLog")[0].focus() }, 100);
                });


    }
}
function parseDate(dateString) {
    const [day, month, year] = dateString.split('/').map(Number); 
    return new Date(year, month - 1, day);  
}
function tryParseDate(value) {
    const parts = value.split('/');
    const date = new Date(`${parts[2]}-${parts[1]}-${parts[0]}`);
    const parsedDate = new Date(date);
    if (isNaN(parsedDate)) {
        return false;
    }
    return new Date(parsedDate).toLocaleDateString('it-IT');
}

// COUNT AREA
// Gestione Dinamica testo tooltip Cont MAX Access
function updateTooltipDate() {
    //'tooltip-date';
    var testo = "§§TOOLTIP/MSG_ACCESS_TIME";

    var start = $("#txtDtStart")[0].value;
    var end = $("#txtDtEnd")[0].value;
 
    if (tryParseDate(start) == false)
        start = 'NaN';
    if (tryParseDate(end) == false)
        end = 'NaN';
         
 

    testo = testo.replace('§§TOOLTIP/REPLACE_ACCESS_MSG_FIRST', start).replace('§§TOOLTIP/REPLACE_ACCESS_MSG_SECOND', end)

    const tooltipElement = document.getElementById('tooltip-date');
    tooltipElement.setAttribute('data-original-title', testo);
}


/* Visualizzatori pagina */

// Gestisce modali Dati non disp
function changeView_NoData(data, name) {

    if (name != 'access' && name != 'site' && name != 'device' && name != 'persons')
        return false;

    const GraphCard = document.getElementById(`${name}-graph-card`);
    const dataUnavailableDiv = document.getElementById(`data-${name}-unavailable`);
    const graph_msg = document.getElementById(`${name}-unavailable`);

    // Controlla se ci sono dati
    if (data === -1 || data.length == 0 || (name == 'access') && data[0].AcsAccessID == 0) {
        GraphCard.classList.remove('in-flex');

        GraphCard.classList.add('hide');

        GraphCard.style.display = "none !important";
        dataUnavailableDiv.style.display = "block";
        graph_msg.textContent = "§§MSG/NO_DATA";
        return false;
    } else {
        GraphCard.classList.remove('hide');
        GraphCard.classList.add('in-flex');

        // in-flex
        GraphCard.style.display = "inline-flex";
        dataUnavailableDiv.style.display = "none";
        graph_msg.textContent = ""
        return true;
    }
}




/*   INIT PAGE */

function initPage() {
    const overlay_log = document.getElementById("overlayLog");
    overlay_log.hidden = false;

    setTimeHistory('txtDtStartLog', 'txtDtEndLog');
    initFilterDateInputLog(); 
    filterLog();

    // Attivazione tooltip pagina
    activeTooltip();
    initFilterDateInput();// init button-date  //     updateTooltipDate();  messo nell api

    UsersTenantStatsGet().then((value) => {

        GetUsersTenants_Active();  // Genera i blocchi attivi
        getAllCountsOfMyUt();  // Recupera i contatori tot
        GetMyLogs();  // Recupera i log
    });// Recupera contatori tenants

   
}
//Active Tooltip on Page
function activeTooltip() {
    $('[data-bs-toggle="tooltip"]').tooltip({
        container: 'body', // Posiziona il tooltip nel body
        placement: 'top' // Fissa la posizione del tooltip
    });
}



/*  UNITA' /TENANT */

//API - recupero UT valide
// genera blocchi UT validi e non
function GetUsersTenants_Active() {
    _api("getList", "Dashboard", "DashAcsUserCountByTenantGet", "", GenerateBlockTerritorialUnit);
}
function GenerateBlockTerritorialUnit(result) {
    
    const numeroGU = result.length; // Numero totale di blocchi
    const guXRiga = 13; // Numero di blocchi per riga  modificare anche nel css  .block-container-disabled flex:
    const container = document.getElementById("containerTU"); // Contenitore principale

    let count = 0;
    // Controlla se ci sono dati
    if (numeroGU == 0) {

        const dataUnavailableDiv = document.getElementById("data-ut-unavailable");
        const ut_msg = document.getElementById("ut-unavailable");

        dataUnavailableDiv.style.display = "block";
        ut_msg.textContent = "§§MSG/NO_DATA";
        return; // Esci dalla funzione
    }  

    
    const group = document.createElement("div");
 
    for (let i = 0; i < numeroGU; i += guXRiga) {
        group.classList.add("group-container");

        for (let j = 0; j < guXRiga && i + j < numeroGU; j++) {
             
            const block = document.createElement("div");
            block.classList.add("block-container");
            block.setAttribute("data-id", `${result[count].TenantID}-${j}`);

            // Aggiungi titolo al blocco
            const title = document.createElement("div");
            title.classList.add("block-title");
            title.textContent = result[count].TenantName;
            block.appendChild(title);

           // / Crea il contenitore per i contatori
            const countersContainer = document.createElement("div");
            countersContainer.classList.add("counters-container");

            const countUnit = workers_areas.filter(x => x.TenantID == result[count].TenantID)[0];
            // Crea i contatori
            // Aggiungi ogni immagine e numero come contatore

            
               contatoriData.forEach(contatore => {
                const counter = document.createElement("div"); // Contenitore per il contatore
                counter.classList.add("counter");
                counter.style.display = "flex"; // Dispone l'immagine e il numero in riga
                counter.style.alignItems = "center"; // Centra verticalmente i contenuti
                counter.style.justifyContent = "space-between";
                // Crea l'immagine
                const img = document.createElement("img");
                img.src = contatore.src;
                img.id = contatore.id;
                img.style = contatore.style;

                // Crea il numero
                   const c = countUnit? contatore.id == "imgDevice" ? countUnit.DeviceCount : contatore.id == "imgCabina" ? countUnit.SiteCount : contatore.id == "imgPersons" ? countUnit.AcsUserCount :0 :0;
                const numeroSpan = document.createElement("span");
                numeroSpan.textContent = c; //  ` ${contatore.numero}`; // Spazio e numero
                numeroSpan.style.marginLeft = "10px"; // Spazio tra immagine e numero

                // Aggiungi l'immagine e il numero al contatore
                counter.appendChild(img);
                counter.appendChild(numeroSpan);

                // Aggiungi il contatore al contenitore principale
                countersContainer.appendChild(counter);
            });
            block.appendChild(countersContainer);
            
            

            // Disabilita blocchi specifici
            if (!result[count].IsCurrentUser) {
                block.classList.remove("block-container");
                block.classList.add("block-container-disabled");
                block.classList.add("block-area");

            } else {
                block.classList.add("block-area");
                attachBlockEventListener(block, result[count]);
            }

            group.appendChild(block);
            count++;
        }

        // Aggiungi il gruppo al contenitore principale
        container.appendChild(group);
    }

    // Allineamento per ultima riga
    if (count % guXRiga !== 0) {
        const lastGroup = container.lastElementChild;
        lastGroup.classList.add("group-container-last"); // Classe per l'ultima riga
    }
    const blocks = document.querySelectorAll('.block-container');
    let maxHeight = 0;

    // Trova il blocco più alto
    blocks.forEach(block => {      
        maxHeight = Math.max(maxHeight, block.height);
    });
   

    // Imposta tutti i blocchi alla stessa altezza
    blocks.forEach(block => {
        block.style.height = `${maxHeight}px`;
    });

    const block_link = document.getElementById('block-all');
    if (block_link)
        addLinksToBlocks(block_link);
}

async function addLinksToBlocks(obj) {
    //console.log(obj)
    obj.setAttribute("data-id", `0`);
    attachBlockEventListener(obj, { TenantName: '0' })
 }

// evento click blocchi UT
function attachBlockEventListener(block, detail_tenant) {
    block.addEventListener("click", () => {
        // Se è in corso una transizione, blocca ulteriori azioni
        if (isTransitioning) return;
        isTransitioning = true;

        const details = document.getElementById("detailsTU");
        const spinner = document.getElementById("loadingSpinner");
        const overlay = document.getElementById("overlay");
        const allBlocks = document.querySelectorAll(".block-container");

 
        if (activeBlock === block) {
            // Chiudi il dettaglio
            // Importante per la fluidità
            details.style.maxHeight = "0px"
            details.classList.add("details-closed");
            details.classList.remove("details-open");


            details.classList.remove("show");
            setTimeout(() => {
                details.setAttribute("hidden", true);
                overlay.setAttribute("hidden", true);

                if (activeBlock) activeBlock.classList.remove("active");
                activeBlock = null;

                // Riabilita i click su tutti i blocchi
                allBlocks.forEach(otherBlock => {
                    otherBlock.style.pointerEvents = "auto";
                });

                isTransitioning = false; // Transizione completata
            }, 500);
        } else {
            // Apertura di un nuovo blocco
            if (activeBlock) {
                activeBlock.classList.remove("active");
            }

            // Disabilita temporaneamente i clic su tutti i blocchi
            allBlocks.forEach(otherBlock => {
                otherBlock.style.pointerEvents = "none";
            });


            overlay.removeAttribute("hidden");
            spinner.removeAttribute("hidden");
            details.removeAttribute("hidden");

            // Forza il ricalcolo del layout
            details.classList.add("details-open");
            details.classList.remove("details-closed");

            details.classList.add("show");

            block.classList.add("active");
            activeBlock = block;

            setHeightofDetailsTU();
            details.offsetHeight; // Forza ricalcolo del layout
            // Attenzione c'è anche funzione
            // Importante per una corretta renderizzazione
            // details.style.maxHeight = (details.scrollHeight + 100) + "px";

            

            const idUT = block.getAttribute("data-id")?.split("-")[0];

            setTimeout(() => {
                try {
                    UpdateDetails(details, idUT, detail_tenant.TenantName); // Aggiorna i dettagli
                } catch (error) {
                    console.error("Errore durante l'aggiornamento:", error);
                } finally {
                    spinner.setAttribute("hidden", true);
                    overlay.setAttribute("hidden", true);

                    // Riabilita i clic su tutti i blocchi
                    allBlocks.forEach(otherBlock => {
                        otherBlock.style.pointerEvents = "auto";
                    });

                    isTransitioning = false; // Transizione completata
                }
            }, 1000); 
        }
    });
}
// ricarcica i dettagli dei grafici .... 
function UpdateDetails(details, guID, name) {

    //Prima di recuperare l'history verifica presenza End - Start
    setTimeHistory('txtDtStart','txtDtEnd');
 
    // Avvia tutte le chiamate asincrone e aspetta che finiscano tutte per sistemare il layout
     startProcess(guID)

    // Aggiorna i contenuti della sezione dettagli già presente nell'HTML
    // ATTENZIONE RECAP ALL
    if (guID == 0)
        name = "§§PAGE_LABELS/ALL_TENANT_NAME"

    details.querySelector("#chartNameGU1").textContent = `${name}`;

}
// Chiamate per dettaglio + sistema layout
const startProcess = async (guID) => {

    await Promise.all([
        getDetailsSitesOfTenants(guID), // Torta
        GenerateDoughnutDiagram(guID), // Ciambella
        getDevicesOfTenant(guID),   // Barre
        getAccessHistoryOfTenants(guID) //Line
    ]);

    setHeightofDetailsTU()
};

function setHeightofDetailsTU() {
    const details = document.getElementById("detailsTU");

    let raw1 = document.getElementsByClassName('row-detail')[0].offsetHeight
    let raw2 = document.getElementsByClassName('row-detail')[1].offsetHeight

    details.style.maxHeight = 'max-content';// details.scrollHeight + 100 + "px";// (raw1 + raw2 + 150) + "px";
    details.offsetHeight; // Forza ricalcolo del layout

}


/*  CONTATORI  */

// API contatori head pagina
function getAllCountsOfMyUt() {
    _api("getObj", "Dashboard", "DashCountInfoForDashboardGet","", function (result) {

        document.getElementById('tot-ut').textContent = result.TenantCount;
        document.getElementById('tot-site').textContent = result.SiteCount;
        document.getElementById('tot-device').textContent = result.DeviceCount;
        document.getElementById('tot-users').textContent = result.AcsUserCount;
        document.getElementById('tot-access').textContent = result.AccessCount;

    });
}



/*  LOG-LOGIN  */

// API    LOG-LOGIN  Footer pagina
let logs_mem = [];
let logs_original = [];
let filter_log = false;
function GetMyLogs() {

    var tgStart = document.getElementById("txtDtStartLog").value;
    var tgEnd = document.getElementById("txtDtEndLog").value;
 

    var obj = {
        StartDate: tgStart + " 00:00:00",
        EndDate: tgEnd+" 23:59:59"
    }
    console.log(obj)
    _api("GetListObj", "Dashboard", "DashUserLoginHistoryGet", obj, setCopyLogs);
} 
function setCopyLogs(logs) {
    //console.log(logs)
    /*
     // Array con alcuni indirizzi IP di test
    const testIPs = ["192.168.1.100", "10.0.0.50"];
    console.log(logs)

  //  console.log('LOG IN ARRIVO: ')
  //  console.log(logs)

    if (logs != -1) {
        // Ciclo che aggiunge una proprietà "ip" a ciascun log
        logs.forEach((log, index) => {
            log.ip = testIPs[index % testIPs.length];
        });
    //    console.log('LOG MODIFICATI TEMP: ')
    //    console.log(logs)
    //    console.log(logs.length)

    ...
    */
   
    if (logs != -1) {
        logs_mem = logs;
        logs_original = logs.slice();  // Salva una copia completa
        populateLogs(logs);
        initTimelineChart(logs);
        initCakeChart(logs);
    }
   
    // filterIP
   /*
    const selectElement = document.getElementById('filterIP');
    const clearButton = document.querySelector('.clear-btn[data-target="filterIP"]');
    selectElement.innerHTML = '';

    // Popola la select con IP univoci
    const uniqueIPs = new Set(logs.map(log => log.ip)); // Filtra IP duplicati
    uniqueIPs.forEach(ip => {
        const option = document.createElement('option');
        option.value = ip;
        option.textContent = ip;
        selectElement.appendChild(option);
    });

    // Gestione del comportamento della selezione
    selectElement.addEventListener('change', () => {
        const selectedOptions = Array.from(selectElement.selectedOptions).map(option => option.value);
        console.log("Selected IPs:", selectedOptions); // Visualizza gli IP selezionati
    });

    // Pulsante per ripristinare la selezione
    clearButton.addEventListener('click', () => {
        Array.from(selectElement.options).forEach(option => option.selected = false);
        console.log("Selection cleared."); // Ripristina la selezione
    });

   */
   

    const overlay_log = document.getElementById("overlayLog");
    overlay_log.hidden = true;
}

 

function populateLogs(logs) {
    const logList = document.querySelector('.log-access');
    logList.innerHTML = '';  
     
    logs.forEach(log => {
        // Separa la data e l'ora  & Mantiene solo fino ai secondi
        const [date, time] = log.AuditTrailDate.split('T'); 
        const timeWithoutMilliseconds = time.split('.')[0]; 
        let ip = log.AuditTrailIPAddress ?? "Unknown";
        const formatted_logDate = new Date(date).toLocaleDateString("it-IT");

        let src_img = log.Status == 1 ? "img/dashboard/access_ok.png" : "img/dashboard/access_ko.png";
        /*
        <img style="width: 20px;" src="${src_img}"" />
        */
        const listItem = document.createElement('li');
        listItem.classList.add('row-access-details')
        listItem.innerHTML = `
            <span class="icon"></span>
            <span class="date">${formatted_logDate}</span> 
            <span class="time">${timeWithoutMilliseconds}</span>
            <span class="divider">-</span>
            <span class="iconImg"> <img style="width: 20px;" src="${src_img}"" /></span>
            <span class="divider">-</span>
            <span class="ip-address">${ip}</span>
        `;
        logList.appendChild(listItem);
    });
}

 
// Funzione che filtra i log in base ai valori degli input e aggiorna lista e grafici
function searchLogs() {
    // Day selected
    const dateFilter = document.getElementById('txtDtSelectedLog').value; // formato: YYYY-MM-DD

    // Time start
    const timeFilter_start = document.getElementById('filterTime-start').value || "00:00"; // HH:MM    
    // Time end
    const timeFilter_end = document.getElementById('filterTime-end').value || "23:59"; // HH:MM


    // Filtra partendo sempre dall'array completo logs_original
    let filteredLogs = logs_original.filter(log => {
        const [logDate, logTimeFull] = log.AuditTrailDate.split('T');
        const logTime = logTimeFull.split('.')[0]; // es.: "14:35:22"

        const formatted_logDate = new Date(logDate).toLocaleDateString("it-IT");

        // Converti gli orari in oggetti Date fittizi per il confronto
        const timeStart = new Date(`1970-01-01T${timeFilter_start}:00`);
        const timeEnd = new Date(`1970-01-01T${timeFilter_end}:00`);
        const logTimeDate = new Date(`1970-01-01T${logTime}`);

        let match = true;
        if (dateFilter && formatted_logDate !== dateFilter) {
            match = false;
        }
        if (logTimeDate < timeStart || logTimeDate > timeEnd) {
            match = false;
        }
        
        return match;
    });


    logs_mem = filteredLogs;  // Aggiorna anche la variabile logs_mem con la selezione filtrata
    populateLogs(filteredLogs);
    // Aggiorna ciascun grafico con i log filtrati
    updateTimelineChart(filteredLogs);
    updateCakeChart(filteredLogs);
}

/*  GRAFICI LOG */
//GRAFICO LINEA (line)
// Inizializza il grafico a linea sul canvas con id 'logTimeLine'
function initTimelineChart(logs) {
    const ctxTimeline = document.getElementById('logTimeLine').getContext('2d');

    if (typeof timelineChart !== "undefined" && timelineChart !== null) {
        timelineChart.destroy();
    }


    timelineChart = new Chart(ctxTimeline, {
        type: 'line',
        data: {
            labels: [], // verranno impostate in updateTimelineChart()
            datasets: [{
                label: "Accessi giornalieri dell'utente loggato",
                data: [], // verrà riempito in updateTimelineChart()
                borderColor: 'blue',
                backgroundColor: 'rgba(0, 0, 255, 0.1)',
                borderWidth: 4,
                spanGaps: true,
                pointRadius: 6,
                pointHoverRadius: 11,
                tension: 0.2,
                pointHoverBorderWidth: 6, 
            }]
        },
        options: {
            devicePixelRatio: 2,
            responsive: true,
            maintainAspectRatio: false,
            interaction: {
                mode: 'nearest',       // Il tooltip segue il punto più vicino
                axis: 'x',             // Considera solo l'asse X
                intersect: true        // È richiesto l'intersezione con il punto
            },
            plugins: {
                tooltip: {
                    ...default_tooltip_chart,
                    sticky: true,
                    usePointStyle: true,       
                    pointStyle: true,
                    callbacks: {
                        labelColor: function (context) {
                            return {
                                //borderColor: context.dataset.borderColor, // Usa lo stesso colore del borderColor
                                backgroundColor: context.dataset.borderColor,
                                borderWidth: 0 // Nessun bordo
                            };
                        },
                        title: function (tooltipItems) {
                            // Converte la label (che si suppone sia una data) nel formato "DD/MM/YYYY"
                            const date = new Date(tooltipItems[0].label);
                            return date.toLocaleDateString('it-IT', { day: '2-digit', month: '2-digit', year: 'numeric' });
                        },
                        label: function (context) {
                            const label = context.dataset.label || '';
                            const value = context.raw;
                            return `${label}: ${value}`;
                        }
                        // Puoi aggiungere ulteriore logica qui se vuoi un callback 'external'
                    }
                },
                legend: {
                    ...default_legend_chart,

                    position: 'top',
                    onClick: function (event, legendItem, chart) {
                        let chart_effective = chart.chart;
                        chart_effective.update();
                        if (typeof updateLogListBasedOnDatasets === 'function') {
                            updateLogListBasedOnDatasets();
                        }
                    }
                }
            },
            scales: {
                x: {
                    type: 'time',
                    time: {
                        unit: 'day',
                        displayFormats: {
                            day: 'DD/MM' // Mostra solo giorno/mese/anno
                        }
                    },
                    title: {
                        display: true,
                        text: ' ',
                        color: 'white',
                        font: {
                            size: 25
                        }
                    },
                    ticks: {
                        color: '#b8c7ce',
                        font: { size: 23 }
                    }
                },
                y: {
                    beginAtZero: true,
                    title: {
                        display: true,
                        text: "§§LEGEND/ACCESS_GRAPH_LABEL",
                        color: 'white',
                        font: {
                            size: 25
                        }
                    },
                    ticks: {
                        precision:0,
                        color: '#b8c7ce',
                        font: { size: 23 },
                        callback: function (value) {
                            return Math.floor(value); // Mostra solo interi
                        }

                    }
                }
            
            },
            onClick: function (event, elements) {
                // Se viene cliccato almeno un punto...
                if (elements && elements.length > 0) {
                    const index = elements[0].index;
                    const clickedDate = this.data.labels[index];
                    const formatted_clickedDate = new Date(clickedDate).toLocaleDateString("it-IT")
                     
                    // Se esiste, chiama una funzione per aggiornare la lista dei log in base alla data cliccata.
                    // Recupera il valore dall'input (assicurati che l'ID sia corretto)

                    const inputField = document.getElementById("txtDtSelectedLog");
                    const selectedDate = inputField ? inputField.value : "";

                    if (formatted_clickedDate === selectedDate) {
                        // Se la data cliccata è la stessa dell'input, resetta il campo
                        inputField.value = "";
                        // Qui puoi eventualmente richiamare una funzione per aggiornare la lista dei log
                        // a partire dalla rimozione del filtro sulla data, ad esempio:
                        if (typeof updateLogListForDate === "function") {
                            updateLogListForDate(null);
                        }
                    }else 
                    if (typeof updateLogListForDate === 'function') {
                        updateLogListForDate(formatted_clickedDate);
                    }
                    searchLogs() 

                }
            }
        }
    });

    // Dopo l'inizializzazione, aggiorna il grafico a linea con i dati dei log
    updateTimelineChart(logs);
}
// Aggiorna il grafico a linea in base ai dati dei log
function updateTimelineChart(logs) {
    let dateCounts = {};
    logs.forEach(log => {
        const date = log.AuditTrailDate.split('T')[0];
        dateCounts[date] = (dateCounts[date] || 0) + 1;
    });
    const timelineLabels = Object.keys(dateCounts).sort();
    const timelineData = timelineLabels.map(date => dateCounts[date]);

    timelineChart.data.labels = timelineLabels;
    timelineChart.data.datasets[0].data = timelineData;
    timelineChart.update();
}
// Aggiorna la lista dei log
function updateLogListForDate(date) {
    //  $('#txtDtSelectedLog').val()
    const temp = document.getElementById('txtDtSelectedLog'); 

    temp.value = date;
     

    searchLogs()
}
 
//GRAFICO A TORTA (CAKE)
// Inizializza il grafico a torta sul canvas con id 'logCake'
function initCakeChart(logs) {
    const ctxCake = document.getElementById('logCake').getContext('2d');

    if (typeof cakeChart !== "undefined" && cakeChart !== null) {
        cakeChart.destroy();
    }

    cakeChart = new Chart(ctxCake, {
        type: "pie",
        data: {
            labels: [],
            datasets: [{
                label: 'Distribuzione IP',
                data: [],
                backgroundColor: [] // ['#FF6384', '#36A2EB', '#FFCE56', '#8AFF33', '#FF33EC']
            }]
        },
        options: {
            devicePixelRatio: 2,
            responsive: true,
            maintainAspectRatio: false,
            plugins: {
                tooltip: {
                    ...default_tooltip_chart,
                    usePointStyle: true,
                    callbacks: {
                        labelColor: function (context) {
                            const bgColor = Array.isArray(context.dataset.backgroundColor)
                                ? context.dataset.backgroundColor[context.dataIndex]
                                : context.dataset.backgroundColor;
                            const brColor = Array.isArray(context.dataset.borderColor)
                                ? context.dataset.borderColor[context.dataIndex]
                                : context.dataset.borderColor;

                            return {
                                borderColor: brColor,
                                backgroundColor: bgColor,
                                borderWidth: 0
                            };
                        },

                        labelTextColor: () => '#ccc',

                        label: function (context) {
                            const label = context.dataset.label || '';
                            const value = context.raw;
                            const datasetData = context.chart.data.datasets[context.datasetIndex].data;
                            const total = datasetData.reduce((sum, val) => sum + val, 0);
                            const percentage = total > 0 ? ((value / total) * 100).toFixed(1) : 0;
                            return `${label}: ${value} (${percentage}%)`;
                            //return [` - N° ${value}`, ` - ${percentage}%`];
                        }
                    }
                },
                legend: {

                    position: "right", // Legenda a destra

                    labels: {
                        ...default_legend_chart.labels, // Mantieni le impostazioni predefinite come usePointStyle, font, ecc.

                    }



                },

                datalabels: {
                    ...default_data_labels_chart,
                    formatter: (value, ctx) => {
                        const meta = ctx.chart.getDatasetMeta(ctx.datasetIndex); // Ottieni il metadato del dataset
                        const dataPoint = meta.data[ctx.dataIndex]; // Ottieni il punto dati
                        if (dataPoint.hidden) {
                            return null; // Non mostrare DataLabel per punti nascosti
                        }

                        const total = ctx.chart.data.datasets[0].data.reduce((a, b) => a + b, 0);
                        const percentage = ((value / total) * 100).toFixed(1);
                        return `${percentage}%`;
                    }
                }
             
            },
            onResize: (chart, size) => {
                const fontSize = size.width < 400 ? 12 : 18;
                chart.options.plugins.datalabels.font.size = fontSize;
                chart.update();
            }
        },
        plugins: [ChartDataLabels]

    });
    updateCakeChart(logs);
}

// Aggiorna il grafico a torta in base ai dati dei log
function updateCakeChart(logs) {
    let ipCounts = {};
    let backgroundColors = []

    logs.forEach(log => {
        const ip = log.AuditTrailIPAddress ?? "Unknown";
        ipCounts[ip] = (ipCounts[ip] || 0) + 1;
    });

    const cakeLabels = Object.keys(ipCounts);
    const cakeData = cakeLabels.map(ip => ipCounts[ip]);
    cakeLabels.forEach(ip => {
        backgroundColors.push(generateColorFromIP(ip));
    });

    cakeChart.data.labels = cakeLabels;
    cakeChart.data.datasets[0].data = cakeData;
    cakeChart.data.datasets[0].backgroundColor = backgroundColors;

    cakeChart.update();
}

/* 
   Eventi per i filtri:
   Questi eventi sono associati agli input (ad esempio, in un pannello dei filtri) e ai pulsanti “clear”.
*/

function monitorTransition(filterSection, tabSection) {
    const filterHeight = filterSection.offsetHeight; // Altezza del filtro
    const tabHeight = tabSection.offsetHeight; // Altezza della tabella
   // tabSection.style.transition = "height 1.3s ease"; // Assicura una transizione fluida

    tabSection.style.height = `${tabHeight - filterHeight}px`;

   // console.log('Monitoraggio altezza durante la transizione...');
   // console.log('Altezza filtro: ' + filterHeight);
   // console.log('Nuova altezza tabella: ' + tabSection.style.height);

    if (filterHeight > 70) {
        //console.log('Transizione completata!');
        return; // Interrompi quando la transizione è completa
    }

    requestAnimationFrame(() => monitorTransition(filterSection, tabSection));
}

function filterLog() {

   
    // Associa gli eventi "input" per aggiornare il filtraggio dinamico
    document.getElementById('txtDtSelectedLog').addEventListener('input', searchLogs);
    document.getElementById('filterTime-start').addEventListener('input', searchLogs);
    document.getElementById('filterTime-end').addEventListener('input', searchLogs);

    // Associa gli eventi "click" per i pulsanti "clear"
    document.querySelectorAll('.clear-btn').forEach(button => {
        button.addEventListener('click', function () {
            const targetId = this.getAttribute('data-target');
            document.getElementById(targetId).value = '';
            searchLogs();
        });
    });
}
 


/*  SITI  */

// API per il recupero dei SITI
async function getDetailsSitesOfTenants(id_tenant) {
    await _api("getList", "Dashboard", "DashSiteAndSubByTenantGet", id_tenant, function (result) {
        generateSiteGraph_new(result);
    });
}

// Genera dati grafico Torta -(colori,labels,...)
function generateSiteGraph(result) {
    const colorMapping = getColorMapping(); // Funzione per ottenere i colori base
    const siteDictionary = {}; // Dizionario finale

    if (changeView_NoData(result, "site") != false) {
        result.forEach(site => {
            // Genera il colore base per il SiteTypeID
            const baseColor = colorMapping[site.SiteTypeID] || 'rgba(128, 128, 128, 0.5)'; // Grigio se non mappato
            // Genera una variante di colore basata sul SiteSubtypeID
            const variantColor = generateVariantColorHSL(baseColor, site.SiteSubtypeID);

            siteDictionary[site.SiteID] = {
                siteName: site.SiteName,
                siteType: site.SiteTypeName,
                siteSubtype: site.SiteSubtypeName,
                color: variantColor
            };
        });
    }

    GeneratePieDiagram(siteDictionary);
}

// Genera il grafico a TORTA x SITI
function GeneratePieDiagram(siteDictionary) {
    const labels = [];
    const data = [];
    const backgroundColors = [];
    const keys = Object.keys(siteDictionary);

    document.getElementById("partial-site").textContent = keys.length;

    // Estrai i dati dal dizionario
    keys.forEach(siteID => {
        const site = siteDictionary[siteID];
        labels.push(site.siteName); // Nome del sito
        data.push(1); // Puoi sostituirlo con un valore più significativo, se necessario
        backgroundColors.push(site.color); // Colore associato al sito
    });

    const ctx_pie = document.getElementById("sitesCake");
    const ControlloGrafico = ctx_pie.getContext("2d");

    // Se esiste un grafico precedente, lo distrugge
    if (typeof pieChart !== "undefined" && pieChart !== null) {
        pieChart.destroy();
    }

   
 
    // Crea il grafico
    pieChart = new Chart(ControlloGrafico, {
        type: "pie",
        data: {
            labels: labels,
            datasets: [{
                label: "§§PAGE_LABELS/GRAPH_SITES_LABELS",
                data: data,
                backgroundColor: backgroundColors,
                borderColor: "grey",// borderColor: backgroundColors.map(color => color.replace("0.5", "1")), // Contorni più opachi
               // borderWidth: 1
            }]
        },
        options: {
            devicePixelRatio: 2,
            responsive: true,
            maintainAspectRatio: false,
            plugins: {
                tooltip: {
                    ...default_tooltip_chart,
                    usePointStyle: true,
                    callbacks: {
                        labelColor: function (context) {
                            const bgColor = Array.isArray(context.dataset.backgroundColor)
                                ? context.dataset.backgroundColor[context.dataIndex]
                                : context.dataset.backgroundColor;
                            const brColor = Array.isArray(context.dataset.borderColor)
                                ? context.dataset.borderColor[context.dataIndex]
                                : context.dataset.borderColor;

                            return {
                                borderColor: brColor,
                                backgroundColor: bgColor,
                                borderWidth: 0  
                            };
                        },
                        labelTextColor: () => '#ccc',
                        label: function (context) {
                            const siteIndex = context.dataIndex;
                            const site = siteDictionary[Object.keys(siteDictionary)[siteIndex]];
                            return ["","- " + site.siteType, "- " + site.siteSubtype];
                        }
                    }
                },
                legend: {
        
                    position: "right", // Legenda a destra

                    labels: {
                        ...default_legend_chart.labels, // Mantieni le impostazioni predefinite come usePointStyle, font, ecc.
                        generateLabels: (chart) => {
                            const labels = chart.data.labels.map((label, index) => {
                                const meta = chart.getDatasetMeta(0);
                                const hidden = meta.data[index].hidden;

                                // Recupera il siteID corrispondente
                                const siteID = legendIndexToSiteID[index];

                                return {
                                    text: label,
                                    fillStyle: chart.data.datasets[0].backgroundColor[index],
                                    hidden: hidden,
                                    lineWidth: 1,
                                    fontColor: default_legend_chart.labels.color,
                                    pointStyle: default_legend_chart.labels.pointStyle,
                                    strokeStyle: hidden ? "transparent" : default_legend_chart.labels.strokeStyle,
                                    textDecoration: hidden ? "line-through" : "none", // Aggiungi la logica per barratura
                                    index: index,
                                    siteID: siteID // Aggiungi il siteID qui

                                };
                            });

                            return labels;
                        }
                    }

,
                    
                    onClick: (event, legendItem) => {
                        const siteID = legendIndexToSiteID[legendItem.index];
                        const siteIndex = Object.keys(siteDictionary).indexOf(siteID);

                        const meta = pieChart.getDatasetMeta(0);
                        meta.data[siteIndex].hidden = !meta.data[siteIndex].hidden;
                        legendItem.lineWidth =2;

                        pieChart.update();
                        renderSiteList(siteDictionary, ".graph-site-list");
                    }
                   

                },
                datalabels: {
                    ...default_data_labels_chart,
                    formatter: (value, ctx) => {
                        const meta = ctx.chart.getDatasetMeta(ctx.datasetIndex); // Ottieni il metadato del dataset
                        const dataPoint = meta.data[ctx.dataIndex]; // Ottieni il punto dati
                        if (dataPoint.hidden) {
                            return null; // Non mostrare DataLabel per punti nascosti
                        }

                        const total = ctx.chart.data.datasets[0].data.reduce((a, b) => a + b, 0);
                        const percentage = ((value / total) * 100).toFixed(1);
                        return `${percentage}%`;
                    },
            
                   
                }
            },
            onResize: (chart, size) => {
                const fontSize = size.width < 400 ? 12 : 18;
                chart.options.plugins.datalabels.font.size = fontSize;
                chart.update();
            }
        },
        plugins: [ChartDataLabels]
    });

    pieChart.data.labels.forEach((label, index) => {
        const siteID = Object.keys(siteDictionary)[index]; // Recupera il siteID dal dizionario
        legendIndexToSiteID[index] = siteID; // Associa l'indice al siteID
    });

    renderSiteList(siteDictionary, ".graph-site-list");
}

// Popola grafico delle info x Site 
function renderSiteList(siteDictionary, listSelector) {
    try {
        const listElement = document.querySelector(listSelector); // Seleziona la lista tramite il selettore
        if (!listElement) throw new Error(`Elemento con selettore "${listSelector}" non trovato.`);

        // Pulisce la lista prima di aggiungere i dati
        listElement.innerHTML = ''; 

        // Itera sul dizionario per creare gli elementi della lista
        Object.keys(siteDictionary).forEach((siteID, index) => {
            const site = siteDictionary[siteID];
            const meta = pieChart.getDatasetMeta(0);  

            if (!meta.data[index].hidden) { 
            // Crea un elemento <li> per ciascun sito
                const listItem = document.createElement('li');
                listItem.classList.add('li-graph-details');
 

            // Aggiungi il pallino colorato
            const colorDot = document.createElement('span');
            colorDot.classList.add('round-details')
            colorDot.style.backgroundColor = site.color; // Imposta il colore del pallino

            // Contenuto del sito
                const siteDetails = document.createElement('span');
                siteDetails.classList.add('span-graph-details')

            siteDetails.innerHTML = `
                <strong class='strong-graph-title'>${site.siteName}</strong>  
                <span class="site-details-graph"> -${site.siteType}</span>  
                <span class="site-details-graph"> -${site.siteSubtype}</span>
            `;
            
            // Componi l'elemento della lista
            listItem.appendChild(colorDot); // Aggiungi il pallino colorato
            listItem.appendChild(siteDetails); // Aggiungi i dettagli del sito

            // Aggiungi l'elemento <li> alla lista
                listElement.appendChild(listItem);
            }
        });
    } catch (error) {
        console.error("Errore durante il rendering della lista:", error);
        alert("Si è verificato un problema durante il caricamento della lista. Controlla la console per maggiori dettagli.");
    }
}


/* NEW SITI */

function generateSiteGraph_new(result) {
    const colorMapping = getColorMapping(); // Mappa dei colori base per tipo
    const groupedSites = {}; // Dizionarioi Tipo + Sottotipo

    if (changeView_NoData(result, "site") !== false) {
        result.forEach(site => {
            const groupKey = `${site.SiteTypeID}_${site.SiteSubtypeID}`;

            // Colore base per il tipo
            const baseColor = colorMapping[site.SiteTypeID] || 'rgba(128, 128, 128, 0.5)';
            // Variante colore per il sottotipo
            const variantColor = generateVariantColorHSL(baseColor, site.SiteSubtypeID);

            // Se il gruppo non esiste, lo inizializza
            if (!groupedSites[groupKey]) {
                groupedSites[groupKey] = {
                    siteType: site.SiteTypeName,
                    siteSubtype: site.SiteSubtypeName,
                    color: variantColor,
                    sites: []
                };
            }

            // Aggiunge il sito al gruppo
            groupedSites[groupKey].sites.push({
                siteID: site.SiteID,
                siteName: site.SiteName
            });
        });
    }

    // Passa i gruppi al grafico
    GeneratePieDiagram_new(groupedSites);
}

function GeneratePieDiagram_new(groupedSites) {
    const labels = [];
    const data = [];
    const backgroundColors = [];
    debugger;
    const groupKeys = Object.keys(groupedSites);

    let totalSites = 0;

    Object.values(groupedSites).forEach(group => {
        totalSites += group.sites.length;
    });

    document.getElementById("partial-site").textContent = totalSites;

    groupKeys.forEach(key => {
        const group = groupedSites[key];
        labels.push(`${group.siteType} — ${group.siteSubtype}`);
        data.push(group.sites.length);
        backgroundColors.push(group.color);
    });

    const ctx_pie = document.getElementById("sitesCake");
    const ControlloGrafico = ctx_pie.getContext("2d");

    if (typeof pieChart !== "undefined" && pieChart !== null) {
        pieChart.destroy();
    }

    pieChart = new Chart(ControlloGrafico, {
        type: "pie",
        data: {
            labels: labels,
            datasets: [{
                label: "§§PAGE_LABELS/GRAPH_SITES_LABELS",
                data: data,
                backgroundColor: backgroundColors,
                borderColor: "grey"
            }]
        },
        options: {
            devicePixelRatio: 2,
            responsive: true,
            maintainAspectRatio: false,
            plugins: {
                tooltip: {
                    ...default_tooltip_chart,
                    usePointStyle: true,
                    callbacks: {
                        title: function (tooltipItems) {
                            var title = tooltipItems[0].label.split('—')[0]
                            return title
                        },
                        label: function (context) {

                            var splitTitle = context.label.split('—').map(part => part.trim());
                            var newArr = splitTitle.slice(1);
                            newArr.push(`${context.raw} siti`);
                            return newArr;
                        },
                        labelPointStyle: function (context) {
                            return {
                                pointStyle: 'rectRounded',
                                rotation: 0
                            };
                        }
                    }
                    
                },
                legend: {
                    position: "bottom",
                    align:"start",
                    

                    labels: {
                        ...default_legend_chart.labels,
 
                        usePointStyle: true,
                        font: {
                            size:15
                        },
                        generateLabels: (chart) => {
                            const labels = chart.data.labels.map((label, index) => {
                                const meta = chart.getDatasetMeta(0);
                                const hidden = meta.data[index].hidden;

                                // Recupera il siteID corrispondente
                                const siteID = legendIndexToSiteID[index];
                                debugger;
                                return {
                                    text: label,
                                    fillStyle: chart.data.datasets[0].backgroundColor[index],
                                    hidden: hidden,
                                    lineWidth: 1,
                                    fontColor: default_legend_chart.labels.color,
                                    pointStyle: default_legend_chart.labels.pointStyle,
                                    strokeStyle: hidden ? "transparent" : default_legend_chart.labels.strokeStyle,
                                    textDecoration: hidden ? "line-through" : "none", // Aggiungi la logica per barratura
                                    index: index,
                                    siteID: siteID // Aggiungi il siteID qui

                                };
                            });

                            return labels;
                        }
                    },
                    onClick: (event, legendItem) => {
                        const siteID = legendIndexToSiteID[legendItem.index];
                        const siteIndex = Object.keys(groupedSites).indexOf(siteID);

                        const meta = pieChart.getDatasetMeta(0);
                        meta.data[siteIndex].hidden = !meta.data[siteIndex].hidden;
                        legendItem.lineWidth = 2;

                        pieChart.update();
                        renderSiteList_new(pieChart,groupedSites, ".graph-site-list");
                    }

                },
                datalabels: {
                    ...default_data_labels_chart,
                    formatter: (value, ctx) => {
                        const meta = ctx.chart.getDatasetMeta(ctx.datasetIndex); // Ottieni il metadato del dataset
                        const dataPoint = meta.data[ctx.dataIndex]; // Ottieni il punto dati
                        if (dataPoint.hidden) {
                            return null; // Non mostrare DataLabel per punti nascosti
                        }

                        const total = ctx.chart.data.datasets[0].data.reduce((a, b) => a + b, 0);
                        const percentage = ((value / total) * 100).toFixed(1);
                        return `${percentage}%`;
                    }
                }
            }
        },
        plugins: [ChartDataLabels]
    });

    pieChart.data.labels.forEach((label, index) => {
        const siteID = Object.keys(groupedSites)[index]; // Recupera il siteID dal dizionario
        legendIndexToSiteID[index] = siteID; // Associa l'indice al siteID
    });

    renderSiteList_new(pieChart,groupedSites, ".graph-site-list");
}

function renderSiteList_new(chart, groupedSites, listSelector) {
    try {
        const listElement = document.querySelector(listSelector);
        if (!listElement) throw new Error(`Elemento con selettore "${listSelector}" non trovato.`);

        listElement.innerHTML = '';

        // Filtra dispositivi in base alla visibilità
        const visibleSites = Object.keys(groupedSites).filter(siteID => {
            const meta = chart.getDatasetMeta(0); // Meta per il dataset "Attivi"
            const index = Object.keys(groupedSites).indexOf(siteID);
            return chart.getDataVisibility(index) && !meta.data[index].hidden;
        });

        visibleSites.forEach(groupKey => {
            const group = groupedSites[groupKey];

            // Titolo del gruppo
            const groupTitle = document.createElement('li');
            groupTitle.classList.add('li-graph-group-title');
            groupTitle.innerHTML = `<strong>- ${group.siteType} -   <br>${group.siteSubtype}</strong>`;
            listElement.appendChild(groupTitle);

            // Lista dei siti nel gruppo
            group.sites.forEach(site => {
                const listItem = document.createElement('li');
                listItem.classList.add('li-graph-details');

                const colorDot = document.createElement('span');
                colorDot.classList.add('round-details');
                colorDot.style.backgroundColor = group.color;

                const siteDetails = document.createElement('span');
                siteDetails.classList.add('span-graph-details');
                siteDetails.innerHTML = `<strong class='strong-graph-title'>${site.siteName}</strong>`;

                listItem.appendChild(colorDot);
                listItem.appendChild(siteDetails);
                listElement.appendChild(listItem);
            });
        });
    } catch (error) {
        console.error("Errore durante il rendering della lista:", error);
        alert("Si è verificato un problema durante il caricamento della lista.");
    }
}

/*  PERSONE */

// API recupero utenti
async function UsersTenantStatsGet() {
   await  _api("getList", "Dashboard", "DashAcsUsersTenantStatsGet", "", setCountersPersonal);
}
//Setta var d'ambiente 
function setCountersPersonal(result) {

    if (result.length > 0) {
        workers_areas = result;
    }
    else
        workers_areas = null;
}

// Grafico Ciambella - Persone/dipendenti
async function GenerateDoughnutDiagram(tenant_id) {

    const personsGraphCard = document.getElementById("persons-graph-card");
    const dataUnavailableDiv = document.getElementById("data-persons-unavailable");
    const persons_msg = document.getElementById("persons-unavailable");

    if (document.getElementById('tot-users').textContent == 0 | workers_areas == null) {
       
        personsGraphCard.style.display = "none";
        dataUnavailableDiv.style.display = "block";
        persons_msg.textContent = "§§MSG/NO_DATA";
        return; // Esci  
         
    } else {
        personsGraphCard.style.display = "block";
        dataUnavailableDiv.style.display = "none";
        persons_msg.textContent = ""

    }

    var totalUserCount = parseInt(document.getElementById('tot-users').textContent);
    var partialUserCount = 0;

    if (typeof doughnutChart !== "undefined" && doughnutChart !== null) {
        doughnutChart.destroy();
    }

    if (workers_areas == null) {

    } else {

        var tenant = workers_areas.find(x => x.TenantID == tenant_id);
        var sum_persons = parseInt(workers_areas.reduce((sum, current) => sum + current.AcsUserCount, 0));
        var partial_persons = tenant?.AcsUserCount ?? 0;
        if (tenant == undefined && tenant_id == 0) {
            partial_persons = sum_persons;
        } else {
            sum_persons =  100
        }
        document.getElementById("partial-persons").textContent = partial_persons;
        partialUserCount = parseInt(partial_persons);

        totalUserCount = parseInt(workers_areas.reduce((sum, current) => sum + current.AcsUserCount, 0));
    }

    const ctx_pie = $("#doughnutPersons")[0];
    const ControlloGrafico = ctx_pie.getContext('2d');

    doughnutChart = new Chart(ControlloGrafico, {
        type: 'doughnut', // Cambiato il tipo in 'doughnut' per ottenere un grafico a ciambella
        data: {
            labels: ["§§LEGEND/OTHERS", "§§LEGEND/PERSONS_ASSIGNED"],
            datasets: [{
                label: "§§LEGEND/PERSONS_ASSIGNED",
                data: [(totalUserCount - partialUserCount), partialUserCount],
                backgroundColor: [
                    'rgba(220, 220, 228, 0.7)',
                    'rgba(4, 156, 52, 0.7)',
                ],
                borderColor: [
                    'rgba(220, 220, 228, 1)',
                    'rgba(4, 156, 52, 1)',
                ],
                borderColor:'#4d535d',
                borderWidth: 5, // Bordo leggermente più sottile per un aspetto elegante
                hoverOffset: 10 // Aggiunge un effetto di spostamento al passaggio del mouse
            }]
        },
        options: {
            devicePixelRatio: 2,
            responsive: true,
            maintainAspectRatio: false,
            cutout: '60%', // Foro centrale,
            plugins: {
                tooltip: {
                    ...default_tooltip_chart,
                },
                legend: {
                    ...default_legend_chart,
                    position: 'right', // Legenda posizionata a destra per un layout pulito
                    pointStyle: 'rectRounded',
                },
                datalabels: {
                    ...default_data_labels_chart,
                    formatter: (value, ctx) => {
                        const total = ctx.chart.data.datasets[0].data.reduce((a, b) => a + b, 0);
                        const percentage = ((value / total) * 100).toFixed(1) + "%";
                        return percentage;
                    },
                    align: 'right', // Allinea le etichette alla fine del segmento
                    offset: 15,
                }
            },
             onResize: (chart, size) => {
                const fontSize = size.width < 400 ? 12 : 18; // Adatta il font in base alla dimensione
                chart.options.plugins.datalabels.font.size = fontSize;
                chart.update();
            }
        },
        plugins: [ChartDataLabels]
    });
}




/* ACCESSI */

// API recupero accessi TEMPORALI
async function getAccessHistoryOfTenants(id_tenant) {

    // txtDtStart
    // txtDtEnd
    var tgStart = document.getElementById("txtDtStart").value;
    var tgEnd = document.getElementById("txtDtEnd").value;

    var obj = {
        TenantID: id_tenant,
        StartDate: tgStart,
        EndDate: tgEnd
    }
    await _api("GetListObj", "Dashboard", "DashTenantAccessHistoryGet", obj, function (result) {
        
        var res = prepareDataForChart(result);

        var count_period = result.length > 0 ? result[0].TotalAccessCount : 0;

        let div_access_partial = document.getElementById('period-count-access');
        let time_access_partial = document.getElementById('period-tot-access');   
        time_access_partial.textContent = count_period + '/'
        div_access_partial.classList.remove('hidden-element');
       

        GenerateTimeLineDoubleDiagram(res);
    });
    updateTooltipDate();

}
// Funzione per controllare periodo hisotry
function setTimeHistory(startInput,endInput){

    const today = new Date(); 
    const endDate = new Date(today);
    const startDate = new Date(today);

    // Imposta il range di 30 giorni
    startDate.setDate(today.getDate() - 29);

    // Formatta le date come dd/mm/yyyy
    const formatDate = (date) => {
        const day = String(date.getDate()).padStart(2, '0');
        const month = String(date.getMonth() + 1).padStart(2, '0'); 
        const year = date.getFullYear();
        return `${day}/${month}/${year}`;
    };

    const tgStart = document.getElementById(startInput);
    const tgEnd = document.getElementById(endInput);

    if (!tgStart.value) {
        tgStart.value = formatDate(startDate);
    }

    if (!tgEnd.value) {
        tgEnd.value = formatDate(endDate);
    }

}
// Funzione x MAPPARE i dati di access
function prepareDataForChart(data) {

    const result = {
        access_ok: {},
        access_ko: {},
        detailed_ok: {}, // Salva i dettagli con orari
        detailed_ko: {}
    };
     
    if (changeView_NoData(data, 'access')== false) {
        return result;
    }


    data.forEach(entry => {
        const cleanedDate = entry.AcsAccessDate.split('T')[0]; // Rimuovi solo la data per il grafico
        const fullDateTime = entry.AcsAccessDate; // Mantieni la data completa con orario

        if (entry.AcsEventAuthorized === "Yes") {
            result.access_ok[cleanedDate] = (result.access_ok[cleanedDate] || 0) + 1;
            result.detailed_ok[cleanedDate] = result.detailed_ok[cleanedDate] || [];
            result.detailed_ok[cleanedDate].push({ time: fullDateTime, name: entry.AcsUserName + ' ' +entry.AcsUserLastName });
        } else if (entry.AcsEventAuthorized === "No") {
            result.access_ko[cleanedDate] = (result.access_ko[cleanedDate] || 0) + 1;
            result.detailed_ko[cleanedDate] = result.detailed_ko[cleanedDate] || [];
            result.detailed_ko[cleanedDate].push({ time: fullDateTime, name: entry.AcsUserName + ' ' + entry.AcsUserLastName });
        }
    });

    const sortByDate = obj => Object.fromEntries(Object.entries(obj).sort(([date1], [date2]) => new Date(date1) - new Date(date2)));

    return {
        access_ok: sortByDate(result.access_ok),
        access_ko: sortByDate(result.access_ko),
        detailed_ok: sortByDate(result.detailed_ok),  
        detailed_ko: sortByDate(result.detailed_ko)   
    };
}
// Genera grafico per due serie di punti (Accessi)
function GenerateTimeLineDoubleDiagram(result) {

    const ctx_series = $("#seriesAccess")[0].getContext('2d');

    if (typeof linearSeriesChart !== "undefined" && linearSeriesChart !== null) {
        linearSeriesChart.destroy();
    }

    var partial_ok = Object.values(result.access_ok).reduce((sum, value) => sum + value, 0);
    var partial_ko = Object.values(result.access_ko).reduce((sum, value) => sum + value, 0);

    // partial-ok-access partial-ko-access partial-access
    document.getElementById('partial-access').textContent = partial_ok + partial_ko;
    document.getElementById('partial-ok-access').textContent = partial_ok;
    document.getElementById('partial-ko-access').textContent = partial_ko;



    // Combina tutte le date in modo univoco + // Ordina le date
    const all_labels = Array.from(
        new Set([...Object.keys(result.access_ok), ...Object.keys(result.access_ko)])
    ).sort(); 

    // Ottieni i valori per ogni serie, aggiungendo `null` dove mancano i dati
    const access_ok_values = all_labels.map(date => result.access_ok[date] || null);
    const access_ko_values = all_labels.map(date => result.access_ko[date] || null);

    // Configurazione del grafico con tutte le date e due dataset
    const series_data = {
        labels: all_labels,
        datasets: [
            {
                label: "§§LEGEND/ACCESS_OK",
                data: access_ok_values,
                borderColor: '#5ef06a', //'rgba(54, 162, 235, 1)',
                borderWidth: 4,
                spanGaps: true,
                pointRadius: 6,
                pointHoverRadius: 11,
                tension: 0.2,
                pointHoverBorderWidth: 6, // Larghezza bordo punti in hover
            },
            {
                label: "§§LEGEND/ACCESS_KO",
                data: access_ko_values,
                borderColor: '#f54343', //rgba(255, 99, 132, 1)',
                borderWidth: 4,
                borderDash: [5, 5],
                spanGaps: true,
                pointRadius: 6,
                tension: 0.2,
                pointHoverRadius: 11,
            }
        ]
    };

    const series_config = {
        type: 'line',
        data: series_data,
        options: {
            devicePixelRatio: 2,
            responsive: true,
            maintainAspectRatio: false,
            interaction: {
                mode: 'nearest', // Il tooltip segue il punto più vicino
                axis: 'x', // Considera solo l'asse X per il tooltip
                intersect: true // Rimane anche se il mouse non è perfettamente sopra il punto
            },
            plugins: {
                // per andare a capo nel tooltip bisogna dargli un array

                tooltip: {
                    ...default_tooltip_chart,
                    usePointStyle: true,       
                    sticky: true, 
                    callbacks: {
                        labelColor: function (context) {
                            return {
                                //borderColor: context.dataset.borderColor, // Usa lo stesso colore del borderColor
                                backgroundColor: context.dataset.borderColor,
                                borderWidth: 0 // Nessun bordo
                            };
                        },
                        title: function (tooltipItems) {
                            // Usa il primo elemento del tooltip
                            const date = new Date(tooltipItems[0].label);
                            return date.toLocaleDateString('it-IT', { day: '2-digit', month: '2-digit', year: 'numeric' }); // "10/02/2025"
                        },
                        label: function (context) {
                            
                            const label = context.dataset.label || '';
                            const value = context.raw;
                            const rawDate = new Date(context.label);

                            const dateKey = rawDate ? `${rawDate.getFullYear()}-${String(rawDate.getMonth() + 1).padStart(2, '0')}-${String(rawDate.getDate()).padStart(2, '0')}` : '';
                            const dataset = context.datasetIndex === 0 ? result.detailed_ok : result.detailed_ko;

                            // Prendi i dettagli temporali dal dataset
                            const detailedTimes = dataset[dateKey] || [];
                            const timeList = detailedTimes.map(value => {
                                const time = new Date(value.time).toLocaleTimeString('it-IT', {
                                    hour: '2-digit',
                                    minute: '2-digit'
                                });
                                return time;
                            });
                            // Mostra gli orari nel tooltip
                            const maxDisplayTimes = 4; // Numero massimo di gruppi di orari da mostrare
                            const groupSize = 3; // Numero di orari da mostrare per riga
                            const groupedTimes = []; // Array dei gruppi di orari

                            // Raggruppa gli orari in gruppi di 3
                            for (let i = 0; i < Math.min(timeList.length, maxDisplayTimes * groupSize); i += groupSize) {
                                groupedTimes.push(timeList.slice(i, i + groupSize).join(', '));
                            }

                            const additionalTimes =
                                detailedTimes.length > maxDisplayTimes * groupSize
                                    ? `... e altri ${detailedTimes.length - maxDisplayTimes * groupSize}`
                                    : '';

                            // Ritorna un array di stringhe per il tooltip
                            return [
                                `${label}: ${value}`, // Prima riga
                                `Orari:`, // Seconda riga
                                ...groupedTimes, // Raggruppi di orari (righe separate)
                                additionalTimes // Righe extra se ci sono troppi orari
                            ];
                        },
                        external: function (context) {
                            const tooltipModel = context.tooltip;
                            const chartArea = context.chart.chartArea;

                            if (tooltipModel.opacity === 0) {
                                return; // Tooltip nascosto, niente da fare
                            }

                            // Controlla e correggi la posizione del tooltip
                            let positionX = tooltipModel.caretX;
                            let positionY = tooltipModel.caretY;

                            if (positionX + tooltipModel.width > chartArea.right) {
                                positionX = chartArea.right - tooltipModel.width; // Evita overflow a destra
                            }
                            if (positionY + tooltipModel.height > chartArea.bottom) {
                                positionY = chartArea.bottom - tooltipModel.height; // Evita overflow in basso
                            }

                            // Applica le correzioni al tooltip
                            const tooltipEl = document.getElementById('custom-tooltip');
                            tooltipEl.style.left = `${positionX}px`;
                            tooltipEl.style.top = `${positionY}px`;
                        }
                     }
                },
                legend: {
                    ...default_legend_chart,
                    position: 'top',
                    onClick: (event, legendItem, chart) => {

                        const datasetIndex = legendItem.datasetIndex;
                        const meta = linearSeriesChart.getDatasetMeta(datasetIndex);

                        // Alterna la visibilità del dataset
                        meta.hidden = meta.hidden === null ? !linearSeriesChart.data.datasets[datasetIndex].hidden : null;
                        // Aggiorna la lista con i dataset visibili
                        const visibleOk = !linearSeriesChart.getDatasetMeta(0).hidden;
                        const visibleKo = !linearSeriesChart.getDatasetMeta(1).hidden;
                        // Chiamata alla funzione renderAccessList
                        renderAccessList(
                            result.detailed_ok,
                            result.detailed_ko,
                            ".graph-access-list",
                            visibleOk,
                            visibleKo
                        );
                        // Aggiorna il grafico
                        linearSeriesChart.update();
                    }
                },
            },
            scales: {
                x: {
                    type: 'time',
                    time: {
                        unit: 'day',
                        displayFormats: {
                            day: 'DD/MM' // Mostra solo giorno/mese/anno
                        }
                    },
                    title: {
                        display: true,
                        text: ' ',
                        color: 'white',
                        font: {
                            size: 25
                        }
                    },
                    ticks: {
                        color: '#b8c7ce',
                        font: { size: 23 }
                    }
                },
                y: {
                    beginAtZero: true,
                    title: {
                        display: true,
                        text: "§§LEGEND/ACCESS_GRAPH_LABEL", 
                        color: 'white',
                        font: {
                            size: 25
                        }
                    },
                    ticks: {
                        color: '#b8c7ce',
                        font: { size: 23 }
                    }
                }
            },
            onClick: function (event, elements) {
                if (elements.length > 0) {
                    const index = elements[0].index; // Ottieni l'indice del punto cliccato
                    const clickedDate = series_data.labels[index]; // Data del punto cliccato

                    // Verifica visibilità dei dataset
                    const visibleOk = !this.getDatasetMeta(0).hidden; // "Accessi riusciti" visibili?
                    const visibleKo = !this.getDatasetMeta(1).hidden; // "Accessi falliti" visibili?

                    // Recupera solo i dati visibili
                    const detailedOkEvents = visibleOk ? (result.detailed_ok[clickedDate] || []) : [];
                    const detailedKoEvents = visibleKo ? (result.detailed_ko[clickedDate] || []) : [];

                    // Aggiorna la lista con i dati visibili
                    renderAccessList(
                        { [clickedDate]: detailedOkEvents },
                        { [clickedDate]: detailedKoEvents },
                        ".graph-access-list",
                        visibleOk, // Includi "ok" se visibili
                        visibleKo  // Includi "ko" se visibili
                    );
                }
            }
        }
    };
 
    // Creazione del grafico
    linearSeriesChart = new Chart(ctx_series, series_config);

    renderAccessList(result.detailed_ok, result.detailed_ko , ".graph-access-list")
}
// Popola grafico delle info x Accessi 
function renderAccessList(detailedOk, detailedKo, listSelector, includeOk = true, includeKo = true) {
    try {
        const listElement = document.querySelector(listSelector); // Seleziona la lista tramite il selettore
        if (!listElement) throw new Error(`Elemento con selettore "${listSelector}" non trovato.`);

        listElement.innerHTML = ''; // Pulisce la lista prima di aggiungere i dati

        // Unisci e ordina le date con la più alta per prima
        const allDates = Array.from(new Set([...Object.keys(detailedOk), ...Object.keys(detailedKo)]))
            .sort((a, b) => new Date(b) - new Date(a)); // Ordinamento decrescente

         
        // Itera su tutte le date
        allDates.forEach(dateKey => {
            const okEvents = includeOk ? (detailedOk[dateKey] || []) : []; // Recupera eventi "ok" se inclusi
            const koEvents = includeKo ? (detailedKo[dateKey] || []) : []; // Recupera eventi "ko" se inclusi

            const formatted_dateKey = new Date(dateKey).toLocaleDateString("it-IT");
            // Se non ci sono eventi per questa data, salta
            if (okEvents.length === 0 && koEvents.length === 0) return;

            // Crea un contenitore per la data
            const dateContainer = document.createElement('div');
            dateContainer.classList.add('ul-div-access-graph');

            const dateTitle = document.createElement('span');
            dateTitle.classList.add('span-access-title')
            dateTitle.textContent = `${formatted_dateKey}`;
            dateContainer.appendChild(dateTitle);

            // Combina gli eventi "ok" e "ko" in un unico array
            const combinedEvents = [...okEvents.map(event => ({ type: 'ok', date: new Date(event.time),name: event.name })),
                ...koEvents.map(event => ({ type: 'ko', date: new Date(event.time), name: event.name }))];

            // Ordina gli eventi per data
            combinedEvents.sort((a, b) => b.date - a.date);
            // Crea il rendering degli eventi ordinati

            combinedEvents.forEach(event => {
                const time = event.date.toLocaleTimeString('it-IT', { hour: '2-digit', minute: '2-digit', second: '2-digit' });
                const item = document.createElement('div');
                item.classList.add('row-access-details');

                const dot = document.createElement('span');
                dot.classList.add('round-details');
                dot.style.backgroundColor = event.type === 'ok' ? "#5ef06a" : "#f54343"; // Verde per "ok", rosso per "ko"

                const text_time = document.createElement('span');

                // Dividi l'orario nei suoi componenti (ora:minute e secondi)
                const [hourMinute, seconds] = time.split(':').reduce((acc, part, index) => {
                    if (index < 2) acc[0].push(part); // Ore e minuti
                    else acc[1] = part; // Secondi
                    return acc;
                }, [[], ""]);

                // Unisci ore e minuti, e crea uno span per i secondi
                text_time.innerHTML = `${hourMinute.join(':')}<span class="access-details-time-sec">:${seconds}</span>`;
                text_time.classList.add("access-details-time-hour")


                const text_name = document.createElement('span');
                text_name.textContent = event.name.trim();
                text_name.style.fontSize = "large";
                text_name.style.textAlign = "start";

                item.appendChild(dot);
                item.appendChild(text_time);
                item.appendChild(text_name);

                dateContainer.appendChild(item);
            });

   
            const countItem = document.createElement('li');
            var txt = '( <img src="img/dashboard/access_ok.png" style="width:20px;"/>:' + okEvents.length + '  <img src="img/dashboard/access_ko.png" style="width:20px;"/>:' + koEvents.length + ' )';
            countItem.innerHTML = `<div class="div-count-icon-access"> ${txt} </div>`
            dateTitle.appendChild(countItem)

            // Aggiungi il contenitore della data alla lista
            listElement.appendChild(dateContainer);
        });

    } catch (error) {
        console.error("Errore durante il rendering della lista degli accessi:", error);
        alert("Si è verificato un problema durante il caricamento della lista degli accessi. Controlla la console per maggiori dettagli.");
    }
}




/*  TEST LOG ACCES */

// Funzione per popolare la lista
function renderLogAssignments(logs) {

    const logList = document.querySelector('.log-join'); // Seleziona la lista
    logList.innerHTML = ''; // Pulisce la lista prima di aggiungere i dati

    logs.slice(0, 10).forEach(log => { // Considera solo i primi 10 elementi
        const listItem = document.createElement('li');
        listItem.innerHTML = `
                    <span class="icon"></span>
            <span class="date">${log.date}</span> - 
            <span class="name">${log.name}</span> - 
            <span class="guid">${log.guid}</span>
        `;
        logList.appendChild(listItem);
    });
}





/* DEVICE */

// API per il recupero dei DEVICE
async function  getDevicesOfTenant(id_tenant) {
    await _api("getList", "Dashboard", "DashDeviceCountByTenantGet", id_tenant, function (result) {
        GenerateBarDiagramX(result);
    });
}
// conta gli attivi/disattivi
function ProcessDataDevice(result) {
    const groupedData = {};
    const modelColorMapping = {};
    const colorMapping = getDeviceColorMapping();
    var count = 0;

    if (changeView_NoData(result, 'device') == false) {
        
    }

    result.forEach(item => {
       
        const model = item.DeviceModelName;

        // Inizializza il gruppo se non esiste
        if (!groupedData[model]) {
            
             const baseColor = colorMapping[count]|| 'rgba(128, 128, 128, 0.5)'; // Grigio se non mappato
            // Genera una variante di colore basata sul SiteSubtypeID
            modelColorMapping[model] = baseColor; 
            groupedData[model] = {
                activeCount: 0,
                inactiveCount: 0,
                acsUsersCount: item.AcsUsersCount ?? 0,
                color: baseColor,
                deviceID: item.DeviceID,
                tenant: item.TenantName, // Per mantenere il contesto del tenant
            };
            count++;
        }

        // Incrementa il conteggio manualmente
        if (item.DeviceStatus === "Active") {
            groupedData[model].activeCount++;
        } else if (item.DeviceStatus === "Inactive") {
            groupedData[model].inactiveCount++;
        }
    });

    return { groupedData, modelColorMapping };
}
// GRAFICO A BARRE MULTIPLE 
function GenerateBarDiagramX(result) {
    const ctx_bar = $("#barDeviceChart")[0].getContext('2d');

    const { groupedData, modelColorMapping } = ProcessDataDevice(result); // Processa i dati e genera colori

    // memorizza path images
    result.forEach((x) => {
        idIconDevicePath.push(x.IconID);

    })

    document.getElementById("partial-device").textContent = getTotalCount(groupedData);
    if (typeof barChart !== "undefined" && barChart !== null) {
        barChart.destroy();
    }

    // Prepara i dati per il grafico
    const labels_bar = Object.keys(groupedData); // Etichette basate sui nomi dei modelli
    const activeData = labels_bar.map(label => groupedData[label].activeCount);
    const inactiveData = labels_bar.map(label => groupedData[label].inactiveCount);
    // Recupera i colori dai dati processati
    const modelColors = labels_bar.map(label => modelColorMapping[label]);

    // Dataset con trasparenze
    const data_bar = {
        labels: labels_bar,
        datasets: [
            {
                label: "§§LEGEND/ACTIVE",
                data: activeData,
                backgroundColor: modelColors.map(color => color.replace('TRANSPARENCY', '0.9')),
                borderColor: modelColors.map(color => color.replace('TRANSPARENCY', '1')),
                borderWidth: 1,
                position: 'bottom'
            },
            {
                label: "§§LEGEND/DEACTIVE",
                data: inactiveData,
                backgroundColor: modelColors.map(color => color.replace('TRANSPARENCY', '0.4')),
                borderColor: modelColors.map(color => color.replace('TRANSPARENCY', '0.8')),
                borderWidth: 1,
                position:'top'
            }
        ]
    };

    // Configurazione grafico
    const config_bar = {
        type: 'bar',
        data: data_bar,
        options: {
            devicePixelRatio: 2,
            responsive: true,
            maintainAspectRatio: false,
            interaction: {
                mode: 'nearest', // Interazione vicina al mouse
                axis: 'x'        // Focalizzata sull'asse X
            },
            layout: {
                padding: {
                    top: 50 // Aggiunge 50px di margine sopra il grafico
                }
            },
            scales: {
                x: {
                    stacked: true,
     
                    ticks: {
                       // color: '#b8c7ce',      
                       color: 'white',
                        callback: function (value, index, ticks) {
                            // Puoi opzionalmente manipolare l'etichetta da visualizzare qui
                            return this.getLabelForValue(value);
                        }
                    }
                },
                y: {
                    stacked: true,
                    precision: 0,
                    beginAtZero: true,
                    ticks: {
                        color: '#fff', font: { size: 18 },
                        callback: function (value) {
                             
                            return Number.isInteger(value) ?Math.floor(value):null; // Mostra solo interi
                        },
                   
                        
                    }
                }
            },
            plugins: {
                tooltip: {
                    ...default_tooltip_chart,
                    usePointStyle: true,           
                    sticky: true,
                    callbacks: {
                        title: () => '',
                        label: function (context) {                          
                            var content = [];
                            /// Ver 1
                            content.push([`${context.chart.data.labels[context.dataIndex]}`]);
                            content.push([` - ${context.dataset.label}: ${context.raw}`]);

                            // Ver 1.2


                            return content;//`${context.chart.data.labels[context.dataIndex]} - ${context.dataset.label}: ${context.raw}`;
                        }
                    }
                },
                legend: {
                    position: 'top',
                    labels: {
                        usePointStyle: true,
                        generateLabels: (chart) => {
                            /* Legenda - Attivi/Disattivi */
                            const datasets = chart.data.datasets.map((dataset, datasetIndex) => ({

                                text: dataset.label +"                    ",
                                fontColor: '#fff', // Colore del testo
                                fillStyle: datasetIndex === 0
                                    ? 'rgba(255, 255, 255, 0.9)' // Bianco quasi pieno per "Attivi"  // star nasconde queste impos
                                    : 'rgba(255, 255, 255, 0.2)', // Bianco trasparente per "Disattivi"
                                hidden: chart.getDatasetMeta(datasetIndex).hidden,
                                datasetIndex,
                                deviceID: dataset.label,
                                pointStyle: 'star', // Forma cerchio o rettangolo arrotondato

                            }));
                            /* Legenda - MODELLI */
                            const models = chart.data.labels.map((label, index) => ({
                                text: label,
                                fontColor: '#fff',
                                fillStyle: modelColors[index]?.replace('TRANSPARENCY', '0.9'),
                                strokeStyle: modelColors[index]?.replace('TRANSPARENCY', '1'),
                                hidden: !chart.getDataVisibility(index),
                                index,
                                deviceID: legendIndexToDeviceID[index], 
                                pointStyle: 'rectRounded',
                            }));


                            return [
                                ...datasets,
                                ...models
                            ];
                        },
                        color: '#fff',
                        font: {
                            size: 17
                        }
                    },

                    onClick: (e, legendItem, legend) => {
                        const chart = legend.chart;

                        if (legendItem.index !== undefined) {
                            // Categoria: Toggle visibilità sull'asse X
                            const index = legendItem.index;
                            chart.toggleDataVisibility(index);

                            // Calcola il massimo visibile per attivi/disattivi combinati
                            const visibleData = chart.data.labels.map((label, i) => {
                                let activeSum = 0, inactiveSum = 0;
                                chart.data.datasets.forEach((dataset, datasetIndex) => {
                                    if (!chart.getDatasetMeta(datasetIndex).hidden && chart.getDataVisibility(i)) {
                                        if (datasetIndex === 0) {
                                            activeSum += dataset.data[i]; // Somma valori attivi
                                        } else if (datasetIndex === 1) {
                                            inactiveSum += dataset.data[i]; // Somma valori inattivi
                                        }
                                    }
                                });
                                return activeSum + inactiveSum; // Restituisce la somma totale
                            });

                            // Aggiorna scala Y
                            const maxVisibleValue = Math.max(...visibleData);
                            chart.options.scales.y.max = maxVisibleValue > 0 ? maxVisibleValue : undefined;
                        } else if (legendItem.datasetIndex !== undefined) {
                            // Dataset: Alterna visibilità per attivi/disattivi
                            const meta = chart.getDatasetMeta(legendItem.datasetIndex);
                            meta.hidden = !meta.hidden;

                            // Calcola di nuovo i dati visibili per il grafico e la lista
                            const visibleData = chart.data.labels.map((label, i) => {
                                let activeSum = 0, inactiveSum = 0;
                                chart.data.datasets.forEach((dataset, datasetIndex) => {
                                    if (!chart.getDatasetMeta(datasetIndex).hidden && chart.getDataVisibility(i)) {
                                        if (datasetIndex === 0) {
                                            activeSum += dataset.data[i];
                                        } else if (datasetIndex === 1) {
                                            inactiveSum += dataset.data[i];
                                        }
                                    }
                                });
                                return activeSum + inactiveSum;
                            });

                            const maxVisibleValue = Math.max(...visibleData);
                            chart.options.scales.y.max = maxVisibleValue > 0 ? maxVisibleValue : undefined;
                        }

                        // Aggiorna lista
                        renderDeviceListFiltered(chart, groupedData, ".graph-device-list");
                        chart.update();
                    }                 
                   
                }
            }
        },
        plugins: [xAxisLabelTooltipPlugin]
    };

    barChart = new Chart(ctx_bar, config_bar);

    barChart.data.labels.forEach((label, index) => {
        const deviceID = Object.keys(groupedData)[index]; // Recupera il siteID dal dizionario
        legendIndexToDeviceID[index] = deviceID; // Associa l'indice al siteID
    });

    renderDeviceListFiltered(barChart, groupedData, ".graph-device-list");
   // renderDeviceList(groupedData, ".graph-device-list");
}

// PLUGINS add  TOOLTIP IMAGE
const xAxisLabelTooltipPlugin = {
    id: 'xAxisLabelTooltip',
    afterEvent(chart, args) {
        const event = args.event; // Evento del mouse
        const xScale = chart.scales.x; // Scala X
        const tooltipEl = document.getElementById('x-axis-tooltip') || createXAxisTooltip();

        if (!tooltipEl._eventListenersAdded) {
            addTooltipEventListeners(chart,tooltipEl);
            tooltipEl._eventListenersAdded = true; // Evita di aggiungere i listener più volte
        }

        // Memorizza la posizione iniziale dello scroll
        if (!tooltipEl._scrollStart) {
            tooltipEl._scrollStart = { x: window.scrollX, y: window.scrollY };
        }

        // Calcola la differenza dello scroll
        const deltaScrollX = Math.abs(window.scrollX - tooltipEl._scrollStart.x);
        const deltaScrollY = Math.abs(window.scrollY - tooltipEl._scrollStart.y);

        // Nascondi il tooltip se lo scroll supera 10px
        if (deltaScrollX > 10 || deltaScrollY > 10) {
            tooltipEl.style.opacity = '0';
            return;
        }

        // Nasconde il tooltip se il mouse esce dal canvas
        if (!event.native || event.native.target !== chart.canvas) {
            tooltipEl.style.opacity = '0';
            return;
        }

        // Larghezza di ogni label
        const tickWidth = xScale.width / xScale.ticks.length;

        // Calcola l'indice della label su cui è il mouse
        const labelIndex = Math.floor((event.x - xScale.left) / tickWidth);
        const label = xScale.ticks[labelIndex]?.label; // Etichetta corrente

        // Calcola il centro della label e l'area sensibile
        const labelCenterX = xScale.left + labelIndex * tickWidth + tickWidth / 2;
        const areaSensitive =
            Math.abs(event.x - labelCenterX) <= tickWidth / 2 + 10 && // Aumenta tolleranza
            event.y >= xScale.bottom - 50 && // Espandi area sopra l'asse X
            event.y <= xScale.bottom + 25;  // Espandi area sotto l'asse X

        if (label && areaSensitive) {
            tooltipEl.style.opacity = '1';
        } else {
            tooltipEl.style.opacity = '0';
        }

        // Mostra o nascondi il tooltip in base all'area sensibile
        if (label && areaSensitive) {
            const IconId = idIconDevicePath[labelIndex] || 'img/placeholder.png'; // Immagine di fallback

            // Recupera dinamicamente il colore dal dataset
            let color = 'rgba(200, 200, 200, 1)';
            chart.data.datasets.forEach(dataset => {
                const datasetColor = dataset.backgroundColor;
                if (Array.isArray(datasetColor)) {
                    color = datasetColor[labelIndex % datasetColor.length] || color;
                } else {
                    color = datasetColor || color;
                }
            });

            // Popola il contenuto del tooltip
            tooltipEl.innerHTML = `
                <div style="text-align: left;">
                    <div style="display: flex; align-items: center;">
                        <span style="width: 12px; height: 12px; background-color: ${color}; margin-right: 5px; border-radius: 50%;"></span>
                        <span style="font-size: 16px; font-weight: bold; margin-bottom: 5px;"> ${label}</span>
                    </div>
                    <div style="margin-top: 10px; text-align: center;">
                        <img src="${deviceImg_src(IconId)}" style="max-width:100px; max-height:100px;">
                    </div>
                </div>
            `;
            tooltipEl.style.opacity = '1';

            // Posiziona il tooltip sopra la label usando il contenitore visibile
            const canvasPosition = chart.canvas.getBoundingClientRect();
            tooltipEl.style.left = `${labelCenterX - tooltipEl.offsetWidth / 2 + canvasPosition.left + window.scrollX}px`;
            tooltipEl.style.top = `${canvasPosition.top + xScale.bottom - 40 + window.scrollY}px`; // Tooltip 40px sopra la label
        } else {
            tooltipEl.style.opacity = '0'; // Nascondi il tooltip fuori dall'area sensibile
        }
    }
};
// Event Tooltip Foto
function addTooltipEventListeners(chart,tooltipEl) {
    // Listener per quando il mouse entra nel tooltip
    tooltipEl.addEventListener('mouseenter', () => {
    });

    // Listener per quando il mouse esce dal tooltip
    tooltipEl.addEventListener('mouseleave', () => {
        tooltipEl.style.opacity = '0'; // Nascondi il tooltip
    });

    // Listener per quando il mouse entra nel canvas (associato al grafico)
    chart.canvas.addEventListener('mouseenter', () => {
    });

    // Listener per quando il mouse esce dal canvas
    chart.canvas.addEventListener('mouseleave', () => {
        tooltipEl.style.opacity = '0'; // Nascondi il tooltip
    });
}
// Funzione per creare il tooltip con foto modelli
function createXAxisTooltip() {
    const tooltipEl = document.createElement('div');
    tooltipEl.id = 'x-axis-tooltip';
    tooltipEl.style.position = 'absolute';
    tooltipEl.style.background = 'rgba(0, 0, 0, 0.7)';
    tooltipEl.style.color = '#fff';
    tooltipEl.style.borderRadius = '5px';
    tooltipEl.style.padding = '10px';
    tooltipEl.style.pointerEvents = 'auto';
    tooltipEl.style.whiteSpace = 'nowrap';
    tooltipEl.style.zIndex = 10000;
    tooltipEl.classList.add('zoom')
    document.body.appendChild(tooltipEl);
    return tooltipEl;
}
// funzione sec render 
function renderDeviceListFiltered(chart, deviceDictionary, listSelector) {
    const listElement = document.querySelector(listSelector);
    if (!listElement) throw new Error("Lista dei dispositivi non trovata.");

    listElement.innerHTML = ''; // Pulizia lista

    // Filtra dispositivi in base alla visibilità
    const visibleDevices = Object.keys(deviceDictionary).filter(deviceID => {
        const meta = chart.getDatasetMeta(0); // Meta per il dataset "Attivi"
        const index = Object.keys(deviceDictionary).indexOf(deviceID);
        return chart.getDataVisibility(index) && !meta.data[index].hidden;
    });

    // Renderizza ogni dispositivo visibile
    visibleDevices.forEach((deviceID) => {
        const device = deviceDictionary[deviceID];

        // Crea elemento lista
        const listItem = document.createElement('li');
        listItem.classList.add('li-graph-details');


        // Pallino colorato
        const colorDot = document.createElement('span');
        colorDot.classList.add('round-details')
        colorDot.style.backgroundColor = device.color.replace('TRANSPARENCY', '0.9');

        // Dettagli dispositivo
        const deviceDetails = document.createElement('span');
        deviceDetails.classList.add('span-graph-details')

        deviceDetails.innerHTML = `
            <strong class='strong-graph-title'>${deviceID}</strong>
            <div style='display: list-item'>
          
            <div class="device-details-graph-ac full-width">
            <span class="align-left">§§LEGEND/ACTIVE :</span>
            <span class="align-right">${device.activeCount ?? 0}</span>
            </div>


            <div class="device-details-graph-ac full-width">
            <span class="align-left">§§LEGEND/DEACTIVE :</span>
            <span class="align-right">${device.inactiveCount ?? 0}</span>
            </div>


            <div class="device-details-graph-ac full-width">
            <span class="align-left">§§LEGEND/JOIN_PERSON :</span>
            <span class="align-right">${device.acsUsersCount ?? 0}</span>
            </div>


             </div> 
        `;

        listItem.appendChild(colorDot);
        listItem.appendChild(deviceDetails);
        listElement.appendChild(listItem);
    });
}

// somma per dispositivi parziali
function getTotalCount(data) {
    let total = 0;
    for (const key in data) {
        if (data.hasOwnProperty(key)) {
            const element = data[key];
            total += (element.activeCount || 0) + (element.inactiveCount || 0);
        }
    }
    return total;
}
// Recupera immagine da icona
function deviceImg_src(iconID) {
    if (iconID > 0)
        return "data:image;base64," + _icons[iconID].IconImg;
    else
        return "";
};

function activeLink() {
    var log = document.getElementById('log_link_a')
    if(log)
        log.style.visibility = checkPermissionLink("LOG");

    var site = document.getElementById('site_link_a')
    if(site)
        site.style.visibility = checkPermissionLink("SITE");

    var dev = document.getElementById('device_link_a')
    if (dev)
        dev.style.visibility = checkPermissionLink("DEVICE");

    var pers = document.getElementById('person_link_a')
    if(pers)
        pers.style.visibility = checkPermissionLink("PERSON");

    var acc = document.getElementById('access_y_link_a')
    if (acc)
        acc.style.visibility = checkPermissionLink("ACCESS_Y");


}
function checkPermissionLink(a_link) {
    var isAuthorized = false;
    
    if (a_link == "SITE")
        isAuthorized = checkPermitted("ConfigSite.aspx", action) 
    else if (a_link == "DEVICE")
        isAuthorized = checkPermitted("ConfigDevice.aspx", action)
    else if (a_link == "PERSON")
        isAuthorized = checkPermitted("ConfigUser.aspx", action)
    else if (a_link == "ACCESS_Y")
        isAuthorized = checkPermitted("AccessControlLog.aspx", action)
    else if (a_link == "LOG")
        isAuthorized = checkPermitted("AccessControlHistoryLog.aspx", action)

    return isAuthorized ? "visible":"hidden";
}

 
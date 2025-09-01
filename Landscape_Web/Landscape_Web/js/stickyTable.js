
/* Struttura filterConfig
 [
 {
        field: "desinenza_nome_campo_th",
        label: "Valore Label FE",
        order: "Campo Ordinabile DB",
        get filter_value() { return variabile_amb_collegata; },
        set filter_value(value) { return variabile_amb_collegata = value; },
        type: "tipo_input",
        include: true,// checkato di default
        filterOptions: null, // liste x select checkbox
        funzioneCallback: (value) => console.log(`Filtro ID: ${value}`) // eventuali funzioni personalizzate
    },...
 ]

*/


/*  GESTISCE requestAnimationFrame a seconda del broswer */
window.requestAnimationFrame = window.requestAnimationFrame ||
    window.webkitRequestAnimationFrame ||
    window.mozRequestAnimationFrame ||
    function (callback) {
        return setTimeout(callback, 1000 / 60);
    };



function StickyTable(tableId, uniqueIdTable) {

    this.table = document.getElementById(tableId);
    this.uniqueIdTable = uniqueIdTable;

    this.buttonBootbox_prompt = {
        confirm: {
            label: "Applica",
            className: "btn-success"
        },
        cancel: {
            label: "Rimuovi",
            className: "btn-danger"
        }
    };

    this.orderTableX = null;
    this.lastSortedColumn = null;

    this.toggleDescAsc = function (event) {

        const div_img = event;
        let parentTable = this.table; 
        let parentTh = div_img.closest('th'); // Trova il primo <th> ancestrale

        const suffix = '-' + parentTh.id.split('-').pop();

        if (this.lastSortedColumn !== suffix) {
            this.orderTableX = suffix + '-desc'; // Primo clic sulla nuova colonna -> DESC
        } else {
            if (this.orderTableX === suffix + '-desc') {
                this.orderTableX = suffix + '-asc'; // Secondo clic -> ASC
            } else if (this.orderTableX === suffix + '-asc') {
                this.orderTableX = null; // Terzo clic -> RESET
            } else {
                this.orderTableX = suffix + '-desc'; // Primo clic -> DESC
            }
        }

        this.lastSortedColumn = suffix;

        // Rimuove le icone di ordinamento
        document.querySelectorAll(
            '#' + parentTable.id + ' thead th .thead-arrow-desc,' +
            '#' + parentTable.id + ' thead th .thead-arrow-asc').forEach((img) => {
                img.style.opacity = '0.3';
                img.style.height = '9px';
                img.style.filter = 'invert(4%) sepia(100%) saturate(600%) hue-rotate(380deg)';
            });

        // Evidenzia le icone nel TH cliccato
        const descIcon = div_img.querySelector('.thead-arrow-desc');
        const ascIcon = div_img.querySelector('.thead-arrow-asc');

        if (this.orderTableX?.includes('desc')) {
            descIcon.style.opacity = '1';
            ascIcon.style.opacity = '0.3';
            ascIcon.style.height = descIcon.style.height = "10px";
        } else if (this.orderTableX?.includes('asc')) {
            ascIcon.style.opacity = '1';
            descIcon.style.opacity = '0.3';
            ascIcon.style.height = descIcon.style.height = "10px";
        } else {
            ascIcon.style.opacity = descIcon.style.opacity = '0.2';
            ascIcon.style.height = descIcon.style.height = "8px";
            document.querySelectorAll(
                '#' + parentTable.id + ' thead th .thead-arrow-desc,' +
                '#' + parentTable.id + ' thead th .thead-arrow-asc').forEach((img) => {
                    img.style.opacity = '0.2';
                    img.style.height = '8px';
                    img.style.filter = '';
                });
        }

//        console.log(`Ordine impostato su: ${this.orderTableX}`);
    };

  /*
    this.toogleColumn = function (table_target,filterPanelId, e) {

     
        this.haveHideProperty(filterPanelId)
        
        const columnCells = this.table.querySelectorAll(`.${table_target}${e.target.id.split('_')[1]}`);
        // Nascondi o mostra la colonna in base allo stato della checkbox
        columnCells.forEach(cell => {
            cell.style.display = e.target.checked ? "" : "none";
            cell.style.position = e.target.checked ? "" : "relative";
        });

        // Gestisci la sostituzione delle classi fixed-col-left-3 e fixed-col-left-2
        const elements_2 = this.table.querySelectorAll(".fixed-col-left-2");
        const elements_3 = this.table.querySelectorAll(".fixed-col-left-3");
        
        console.log(e.target.id)
        if (e.target.checked) {
            if (columnCells[0].classList.contains("fixed-col-left-2")) {
                this.fixLeft(elements_3, '+');

            } else if (columnCells[0].classList.contains("fixed-col-left-3")) {
                

            } else if (columnCells[0].classList.contains("fixed-col-left") && !columnCells[0].classList.contains("fixed-col-left-2") && !columnCells[0].classList.contains("fixed-col-left-3")) {
                this.fixLeft(elements_2, '+');
                this.fixLeft(elements_3, '+');
            }
        } else {
            if (columnCells[0].classList.contains("fixed-col-left-2")) {
                this.fixLeft(elements_3, '-');
            } else if (columnCells[0].classList.contains("fixed-col-left") && !columnCells[0].classList.contains("fixed-col-left-2") && !columnCells[0].classList.contains("fixed-col-left-3")) {
                this.fixLeft(elements_2, '-');
                this.fixLeft(elements_3, '-');
            }
        }
        $(e.target).blur();
    };

    this.fixLeft = function (elements, operation) {

        elements.forEach(elem => {
            let computedLeft = parseInt(getComputedStyle(elem).left, 10) || 0;
            
            elem.style.left = operation === '+'
                ? (computedLeft + 190) + "px"
                : (computedLeft - 190) + "px";
            
        });

    };
  */

    this.toogleColumn = function (table_target, filterPanelId, e) {
        // Avvia il timer totale per l'intera funzione
       // console.time('toogleColumn-total');

        // Esegui eventuali controlli di proprietà
        this.haveHideProperty(filterPanelId);

        // Recupera il token (ad es. il numero o l'indicatore) dalla checkbox
        const columnToken = e.target.id.split('_')[1];

        // Seleziona le celle della colonna da nascondere/mostrare
        const columnCells = this.table.querySelectorAll(`.${table_target}${columnToken}`);

        // Avvia il timer per la parte hide/show
      //  console.time('toggleColumn-hide-show');

        // Nascondi o mostra la colonna in base allo stato della checkbox
        columnCells.forEach(cell => {
            cell.style.display = e.target.checked ? "" : "none";
            cell.style.position = e.target.checked ? "" : "relative";
        });
      //  console.timeEnd('toggleColumn-hide-show');

        // Avvia il timer per la parte che regola le celle sticky
     //   console.time('toggleColumn-fixLeft');

        // Ricalcola dinamicamente le posizioni left delle celle "sticky"
       // const stickyCells = this.table.querySelectorAll(
       //     ".fixed-col-left, .fixed-col-left-2, .fixed-col-left-3"
       // );
        // this.fixLeft(stickyCells);
        restoreHiddenColumns(this.uniqueIdTable);

        this.fixLeft(this.table);
       // console.timeEnd('toggleColumn-fixLeft');

        // Rimuove il focus dalla checkbox
        $(e.target).blur();

        // Termina il timer totale
       // console.timeEnd('toogleColumn-total');
    };


    this.fixLeft_OLD = function (elements) {
        elements.forEach(elem => {
            let leftOffset = 0;
            // Qui, iteriamo sui fratelli (td) antecedenti nella stessa riga,
            // sommando le larghezze di quelli visibili.
            const siblings = elem.parentNode.children;
            for (let i = 0; i < siblings.length; i++) {
                if (siblings[i] === elem) break;
                if (window.getComputedStyle(siblings[i]).display !== 'none') {
                    leftOffset += siblings[i].offsetWidth;
                }
            }
            // Assegna il left calcolato al td sticky
            elem.style.left = leftOffset + "px";
        });
    };
    this.fixLeft_2 = function () {
        console.time("fixLeft-optimized");

        // Usa la prima riga della tabella come riferimento per calcolare gli offset
        var firstRow = this.table.getElementsByTagName("tr")[0];
        if (!firstRow) {
            console.timeEnd("fixLeft-optimized");
            return;
        }

        var headerCells = firstRow.children;
        var cumulativeOffsets = [];
        var sum = 0;
        // Calcola l'offset cumulativo di ciascuna colonna basandosi sul primo row.
        for (let i = 0, len = headerCells.length; i < len; i++) {
            cumulativeOffsets[i] = sum;
            sum += headerCells[i].offsetWidth;  // offsetWidth restituisce 0 se l'elemento è nascosto, il che va bene.
        }

        // Seleziona tutte le celle sticky dalla tabella.
        var stickyCells = this.table.querySelectorAll(
            ".fixed-col-left, .fixed-col-left-2, .fixed-col-left-3"
        );

        // Applica il left pre-calcolato in base all'indice della cella nella riga.
        stickyCells.forEach(function (cell) {
            // Ottieni l'indice della cella all'interno della riga.
            var row = cell.parentNode;
            var cellIndex = Array.prototype.indexOf.call(row.children, cell);
            cell.style.left = cumulativeOffsets[cellIndex] + "px";
        });

        console.timeEnd("fixLeft-optimized");
    };

    this.fixLeft_pausa = function (table) {
        console.time("fixLeft-optimized");

        // Se non viene passato un parametro, usa this.table
        var tbl = table || this.table;

        if (!tbl) {
            console.timeEnd("fixLeft-optimized");
            return;
        }

        // Usa la prima riga della tabella come riferimento per calcolare gli offset
        var firstRow = tbl.getElementsByTagName("tr")[0];
        if (!firstRow) {
            console.timeEnd("fixLeft-optimized");
            return;
        }

        // Calcola gli offset cumulativi della prima riga
        var headerCells = firstRow.children;
        var cumulativeOffsets = [];
        var sum = 0;
        for (let i = 0, len = headerCells.length; i < len; i++) {
            cumulativeOffsets[i] = sum;
            sum += headerCells[i].offsetWidth;
        }

        // Seleziona tutte le celle sticky della tabella specificata
        var stickyCells = tbl.querySelectorAll(
            ".fixed-col-left, .fixed-col-left-2, .fixed-col-left-3"
        );

        // Applica il left pre-calcolato basandoti sull'indice di ciascuna cella nella riga
        stickyCells.forEach(function (cell) {
            var row = cell.parentNode;
            var cellIndex = Array.prototype.indexOf.call(row.children, cell);
            cell.style.left = cumulativeOffsets[cellIndex] + "px";
        });

        console.timeEnd("fixLeft-optimized");
    };

    this.fixLeft = function (table) {
       // console.time("fixLeft-optimized");
       // console.log(localStorage.getItem("hiddenColumns"))
        let hiddenColumns = retriveHiddenColumns(this.uniqueIdTable);

        // Usa il parametro "table" se passato, altrimenti this.table
        var tbl = table || this.table;
        if (!tbl) {
            console.warn("Nessuna tabella disponibile");
           // console.timeEnd("fixLeft-optimized");
            return;
        }

        // Itera su tutte le righe della tabella
        var rows = tbl.getElementsByTagName("tr");
        Array.prototype.forEach.call(rows, function (row, rowIndex) {
            var visibleStickyCells = [];

            // Esamina ogni cella della riga per individuare quelle sticky
            Array.prototype.forEach.call(row.children, function (cell, cellIndex) {
                // Se la cella possiede almeno la classe "fixed-col-left"
                // (le altre classi identificano il ruolo: 2° o 3° sticky)
                if (cell.classList.contains("fixed-col-left")) {
                    if (!hiddenColumns.includes(cellIndex + 1)) {
                        // Considera la cella solo se visibile (display diverso da 'none')
                        if (window.getComputedStyle(cell).display !== 'none') {
                            visibleStickyCells.push(cell);
                        }
                    }
                   
                }
            });

            // Assegna il valore di left ad ogni cella sticky visibile in questa riga.
            // I multipli sono fissi: 0, 190, 380 px
            visibleStickyCells.forEach(function (cell, index) {
               
                var leftVal = index * 190; // 0 per il primo, 190 per il secondo, 380 per il terzo
                cell.style.left = leftVal + "px";

                // Logga i dettagli per il debug
               // console.log("Row", rowIndex, "Sticky cell order", index, "-> assigned left:", leftVal, "px; cell text (truncated):", cell.textContent.trim().substring(0, 20));
            });
        });

        //console.timeEnd("fixLeft-optimized");
    };



    this.haveHideProperty = function (filterPanelId) {
        let checkboxes = document.querySelectorAll(`#${filterPanelId} input[type="checkbox"]`);
        let eye_hidden_values = false;

        checkboxes.forEach(checkbox => {
            if (!checkbox.checked) {
                eye_hidden_values = true; // Se almeno una checkbox è false, hide diventa false
            }
        });

        let panel = document.getElementById(filterPanelId);
        const eyeIcon = panel.closest("tbody").querySelector(".fa-eye");
        if (eyeIcon) {
            if (eye_hidden_values) {
                eyeIcon.classList.add("hide-icon-eye");
            } else {
                eyeIcon.classList.remove("hide-icon-eye");
            }
        }

    };

    this.eyeOnPreviousTr = function () { };

    this.initFilterPanel = function (config, idFilterPanel) {
        const container = document.getElementById(idFilterPanel);
        container.innerHTML = "";

        let hide = false;

        config.forEach(item => {
            const row = document.createElement('div');
            row.className = "filter-row";

            // Checkbox per includere/escludere la colonna (rimane invariato)
            const checkbox = document.createElement('input');
            checkbox.type = 'checkbox';
            checkbox.id = `chk_${item.field}`;
            checkbox.classList.add('chk-marker')
            checkbox.checked = item.include;
            checkbox.onchange = toogleColumn;
            checkbox.onclick = SavePresetViewTable;

            if (item.field.includes('-')) {
                console.error('REMOVE  -  from your id on th field ')
            }

            if (!item.include)
                hide = false;

            // <span class="rounded"></span>
           // const filter_span = document.createElement('span');
           // filter_span.classList.add('rounded');
            if (item.filter_value != null) {

                   
                if ((item.type == 'select' || item.type == 'checkbox') && item.filterOptions != null && item.filter_value != '') {

                    //filter_span.style.backgroundColor = "#ff3030";
                    //filter_span.style.width = "10px";
                    checkbox.classList.add('filter-activated');
                    let rresult = this.setResultOfTooltip(item.filter_value, item.type, item.filterOptions)

                    // VALUTARE SE DA PROBELMI

                    //this.activeTooltipByElement(checkbox, 'value:' + rresult)
                    let id_th = this.foundThByItemField(item.field)
                    let th_elem = document.getElementById(id_th)
                    if (th_elem != null) {
                        this.managerValueFilter(rresult, th_elem);

                    }


                }
                if (item.type == 'text' || item.type == 'number') {
                    // filter_span.style.backgroundColor = "#ff3030";
                    // filter_span.style.width = "10px";
                    checkbox.classList.add('filter-activated');

                    // VALUTARE SE DA PROBELMI
                   // this.activeTooltipByElement(checkbox, 'value:' + item.filter_value)
                    let id_th = this.foundThByItemField(item.field)
                    let th_elem = document.getElementById(id_th)
                    if (th_elem != null) {
                        this.managerValueFilter(item.filter_value, th_elem);

                    }
                }
                
            }

            const label = document.createElement('label');
            label.setAttribute('for', `chk_${item.field}`);
            label.textContent = item.label;
            label.style.minWidth = '150px';
            label.style.maxWidth = '150px';

            const column_1 = document.createElement('div');
            column_1.className = "filter-row-section-1";

            column_1.appendChild(checkbox);
            //column_1.appendChild(filter_span)
            column_1.appendChild(label);
            row.appendChild(column_1);

            container.appendChild(row);
        });
        if (hide) { 
            document.querySelector(".fa-eye").classList.add("hide-icon-eye");
        } else {
            document.querySelector(".fa-eye").classList.remove("hide-icon-eye");
        }
    };
 
    this.foundThByItemField = function (itemField) {
        
        // Seleziona la tabella
        let tab = this.table;
        if (!tab) {
            console.error("Tabella non trovata");
            return null;
        }

        // Seleziona tutti i <th> nella tabella
        let thElements = tab.querySelectorAll("th");

        for (let th of thElements) {
            let thIdParts = th.id.split("-"); // Split dell'ID del <th>

            // Controlla se il secondo elemento dopo il split è uguale a itemField
            if (thIdParts[1] === itemField) {
                return th.id; // Restituisce l'ID del <th> corrispondente
            }
        }

        console.warn("Nessun <th> trovato con itemField corrispondente");
        return null;
    }

    this.activeTooltipById = function (elementId, tooltipText) {
        let element = $('#' + elementId);

 
        // Crea un nuovo tooltip con HTML abilitato
        element.attr('data-original-title', tooltipText).tooltip({
            container: 'body',
            placement: 'top',
            html: true,          
            trigger: 'hover focus'
        });

        element.on('mouseenter', function () {
            $(this).tooltip('show');
        }).on('mouseleave', function () {
            setTimeout(() => {
                if (!$(':hover').filter(this).length) {
                    $(this).tooltip('hide');
                }
            }, 50);  
        });

    };

    this.activeTooltipByElement = function (element, tooltipText) {
        $(element)
            .attr('data-original-title', tooltipText)
            .tooltip({
                container: 'body',
                placement: 'top',
                html: true,
                trigger: 'hover focus'
            });
    };

    this.hideTooltipById = function (elementId) {
        let $element = $('#' + elementId);

        if ($element.data('bs.tooltip')) {
            $element.removeAttr('data-original-title');
        }
        if ($element.data('badge-revalHours')) {
            $("#badge-revalHours").tooltip("destroy"); 
            SearchHideTooltip = false
        }
    };

    this.hideTooltipByElement= function (element) {
        if ($(element).data('bs.tooltip')) {
            $(element).removeAttr('data-original-title');
        }
    };

    this.toggleSpanThColor = function (thId, isActive, result) {
        let thElement = document.getElementById(thId);
        if (!thElement) return;

        let spanElement = thElement.querySelector("span.rounded");
        if (!spanElement) return;

        if (isActive) {
 
            spanElement.style.width =   "10px"  ;
            spanElement.style.height =  "10px" ;
            spanElement.style.setProperty("background-color", "#ff3030");

        } else {
            spanElement.style.setProperty("background-color", "trasparent", "important");
            spanElement.style.height = "0px";
            spanElement.style.width = "0px";
     
        }
        spanElement.offsetHeight; 

        this.toggleSpanFilter(thId, isActive, result)

    };

    this.toggleSpanFilter = function (thId, isActive, result) {

        let id_split = thId.split('-')

        // Costruisci l'ID del checkbox basandoti sulla desinenza
        let checkboxId = "chk_" + id_split.slice(1).join("-");
        // Trova il checkbox
        let checkboxElement = document.getElementById(checkboxId);
 
 
        if (checkboxElement) {
           // span_Element.style.backgroundColor = isActive ? "#ff3030" : "transparent";
           // span_Element.style.width = isActive ? "10px" : "0px";
            if (isActive)
                checkboxElement.classList.add('filter-activated')
            else
                checkboxElement.classList.remove('filter-activated')


            if (isActive) {
                this.activeTooltipByElement(checkboxElement, 'value: ' + result)
            } else
                this.hideTooltipById(checkboxElement.id);

        }

       /*
        // Recupera lo span con classe "rounded" vicino al checkbox
        let span_Element = checkboxElement ? checkboxElement.closest("div").querySelector("span.rounded") : null;

        console.log(span_Element); // Controlla se lo span è stato trovato
        if (span_Element) {
            span_Element.style.backgroundColor = isActive ? "#ff3030" : "transparent";
            span_Element.style.width = isActive ? "10px" : "0px";

            if (isActive) {
                this.activeTooltipByElement(span_Element, 'value: ' + result)
            }
        }
       
       */

    };

    this.managerValueFilter = function (result,resulta, th, type = "string", list = []) {
        debugger;
        if (th != undefined && th.id != '') {

            let r1 = result;
            let r2 = resulta;

           


            if (result != null  && result !== '' && (type !== "checkbox" || (Array.isArray(result) && result.length > 0))) {
                               
                result = this.setResultOfTooltip(result, type, list)
                resulta = this.setResultOfTooltip(resulta, type, list)
                
                if (typeof r2 === 'number' && r2 > 0) {
                    this.activeTooltipById(th.id, 'value: ' + result + '-' + resulta)
                }
                else
                {
                    this.activeTooltipById(th.id, 'value: ' + result)
                }
                
                this.toggleSpanThColor(th.id, true, result)
                
            } else {
                if (th == 'day_hour_min') {
                    this.hideTooltipById('badge-revalHours');
                    searchTextAcsUserBadgeRevalStartHours = 0;
                    searchTextAcsUserBadgeRevalEndHours = 0;
                    searchTextAcsUserBadgeRevalHours = 0;
                    }
                this.toggleSpanThColor(th.id, false, result);
                
                
                
                
                
            }
        }
        else
            console.error('th not found')
        
        return result;
    };

    this.setResultOfTooltip = function (result, type = 'string', list = []) {
        if (result == null || result === '') {
            return '';
        }
        debugger;
        
        switch (type) {
            case 'select':
                result = list.filter((x) => x.value == result)[0].text;
                break;
            case 'autocompleteselect':
                result = list.filter((x) => x.text.toLowerCase() == result.toLowerCase())[0]?.text;
                break;
            case 'checkbox':
                debugger;
                let nanIncluded = result.includes(-1);
                let filteredList = list.filter((x) => result.map(String).includes(String(x.value)))
                if (nanIncluded) {
                    filteredList.unshift({ value: -1, text: bootBox_EmptyField_Label });
                }
                result = filteredList.map(item => item.text).join(", ");
                break;
            case 'boolean':
                var img = this.formatBooleanImgSrc(result);
                result = `<img src="${img}" alt="Tooltip Image" style="max-width: 20px">`;
                break;
            case 'date':
                
                const [day, month, year] = result.split("/");
                const date_format = new Date(`${year}-${month}-${day}`);
                result = new Date(date_format).toLocaleDateString("it-IT", { day: "2-digit", month: "2-digit", year: "numeric" });
                break;
            case 'dateRange':
                let formattedStart = '';
                let formattedEnd = '';

                if (result.start) {
                    const [dayStart, monthStart, yearStart] = result.start.split("/");
                    const dateStart = new Date(`${yearStart}-${monthStart}-${dayStart}`);
                    formattedStart = new Date(dateStart).toLocaleDateString("it-IT", { day: "2-digit", month: "2-digit", year: "numeric" });
                }
                if (result.end) {
                    const [dayEnd, monthEnd, yearEnd] = result.end.split("/");
                    const dateEnd = new Date(`${yearEnd}-${monthEnd}-${dayEnd}`);
                    formattedEnd = new Date(dateEnd).toLocaleDateString("it-IT", { day: "2-digit", month: "2-digit", year: "numeric" });
                }
                result = `${formattedStart} - ${formattedEnd}`;
                break;

            case 'day_hour_min':
                debugger;
                result = this.splitTimeFromMinutes(result);
                break;
            default:
                break;
        }
        return result;
    };

    this.resetAllFilter = function (filterConfig, th_identify) {

        filterConfig.forEach(config => {
            config.filter_value = null;

            // Pulizia per autocomplete - dateRange
            if ((config.type === "autocompleteselect" || config.type === "dateRange")
                && typeof config.funzioneCallback === "function") {

                let variableNames = config.funzioneCallback(); 

                if (Array.isArray(variableNames)) {
                    variableNames.forEach(variableName => {
                        if (window.hasOwnProperty(variableName)) {
                            window[variableName] = null;  
                        }
                    });
                }
            }

            let thId = `${th_identify}-${config.field}`;
            let thElement = document.getElementById(thId);

            if (thElement) {
                stickyTable.managerValueFilter(null, thElement, config.type)
            }
        });
        return filterConfig;
    };

    this.splitTimeFromMinutes = function (totMins) {
        var mins = totMins % 60;
        var hours = Math.floor(totMins / 60) % 24;
        var days = Math.floor(totMins / (60 * 24));

        mins = isNaN(mins) ? 0 : mins;
        hours = isNaN(hours) ? 0 : hours;
        days = isNaN(days) ? 0 : days;

        var formattedDays = days.toString().padStart(2, "0");
        var formattedHours = hours.toString().padStart(2, "0");
        var formattedMins = mins.toString().padStart(2, "0");
        return `${formattedDays}/${formattedHours}:${formattedMins}`;

        //return { formattedDays, formattedHours, formattedMins };
    }

    this.formatBooleanImgSrc = function (value) {
        return value ? "img/dashboard/access_ok.png" : "img/dashboard/access_ko.png";
    }

   
};

 
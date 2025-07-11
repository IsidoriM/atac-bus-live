var items;
var pageSize = 10;
var tenants = null;
var buildVmEval;

var stickyTable = null;
//var loadPresetScheduled = false;
//var presetFilter = null;
//const nameFilterDB = 'TableColumns_RolePermission';
const nameUniqueTable = 'ConfigRolePermission1';

var searchTextRoleID, searchTextRoleName, searchTagsPermission, searchPermissionPage = null;

var allTags = [];


// VARIABILE DI CONFIGUARZIONE
const filterConfig = [
    {
        field: "id",
        label: "§§TBL/ID",
        order: "RoleGrantID",
        get filter_value() { return searchTextRoleID; },
        set filter_value(value) { return searchTextRoleID = value; },
        type: "number",
        include: true,
        filterOptions: null,
        funzioneCallback: (value) => console.log(`Filtro ID: ${value}`)
    },
    {
        field: "name",
        label: "§§TBL/NAME",
        order: "RoleName",
        get filter_value() { return searchTextRoleName; },
        set filter_value(value) { return searchTextRoleName = value; },
        type: "text",
        include: true,
        filterOptions: null, 
        funzioneCallback: (value) => console.log(`Filtro Role Name: ${value}`)
    },
    {
        field: "tags",
        label: "§§TBL/TAG_PERMISSION",
        order: "TagPermission",
        get filter_value() { return searchTagPermission; },
        set filter_value(value) { return searchTagPermission = value; },
        type: "checkbox",
        include: true,
        get filterOptions() { return reduceSelectTags(allTags); },

        funzioneCallback: (value) => console.log(`Filtro Tags: ${value}`)
    }
];

function itemUpd(result) {
    ret = result;

    if (ret > 0) {
        $.alert(msgDataUpdated, { type: 'success' });
        setNewItemMode();
    }
    else if (ret == -4) {
        $.alert("§§MSG/ROLE_EXISTING");
    } else if (ret == -5) {
        $.alert("§§MSG/ROLE_BLOCKED");
    }
    else if (ret == -6) {
        $.alert("§§MSG/ROLE_CONNECTED");
    }
    else
        $.alert(msgDataUpdateError);

    pagingPageNumber--;
    getNextPage();
}


function selectedID() {

    if (!pagingViewModel)
        return null;

    var item = pagingViewModel.selected();
    if (item == null) return null;
    return typeof item.RoleID == "function" ? item.RoleID() : item.RoleID;
}

function setDefaultFocus() {
    setTimeout(function () { $("#txtRoleName")[0].focus() }, 100);
}


function btnOnNew() {
    setNewItemMode();
}

function btnOnDelete() {
    bootbox.confirm(msgItemDeleteConfirm, function (result) {
        if (result) {
            if (pagingPageNumber!=1)
                pagingPageNumber = 1;
            _api("GetInt", "Role", "RoleDel", selectedID(), itemUpd);

        }
    });
}


function setNewItemMode() {
    pagingViewModel.select(-1, null);
    popolateTags()
    $("#txtRoleName")[0].value = "";
    $("#checkboxRoleTags")[0].value = "";
    //$("#ddlLocationPlanID")[0].selectedIndex = 0;
  
    $("#btnNew")[0].style.visibility = "hidden";
    $("#btnConfirm")[0].value = "§§BTN/CREATE";
    $("#btnDelete")[0].className = "formButtonDisabled";

    setDefaultFocus();
}
function onSelectionChanged() {
    if (selectedID() != null) {
        $("#btnNew")[0].style.visibility = "visible";
        $("#btnConfirm")[0].value = "§§BTN/SAVE";
        $("#btnDelete")[0].className = "formButton";

        popolateTags();
        
    }
}

function updateItem() {

    if (selectedID() != null)
        if (selectedID() >=1 && selectedID() <= 7) {
            msg = "§§MSG/ROLE_BLOCKED"
            bootbox.alert(msg, function (result) { });
            setNewItemMode();
            return;
        }

    _api("GetIntObj", "Role", "RoleUpd", {
        RoleID: selectedID(),
        RoleName: $("#txtRoleName")[0].value,
        AuthTagIDs: $("#checkboxRoleTags").val()
      
    }, itemUpd);
}

function btnOnConfirm() {

    var msg = "", item;

    if ($("#txtRoleName")[0].value == "") {
        msg = "§§MSG/SELECT_ROLE";
        item = $("#txtRoleName")[0];
    }
     
     
    if (msg != "")
        bootbox.alert(msg, function (result) { setTimeout(function () { item.focus() }, 100); });
    else
        updateItem();
    
}

/*  Funzioni che mappano le liste per select e checbox */
function reduceSelectTags(tags) {
    return tags.map(t => ({
        text: t.AuthTagName,
        value: t.AuthTagID
    }));
}



function getItem(result) {

    //result.sort((a, b) => a.RoleID - b.RoleID)

    if (result.length == 0)
        $.alert(msgItemNotFound, { type: 'info' });
    else {
        $("#tblData")[0].style.visibility = "visible";
        $("#tdPaging")[0].style.visibility = "visible";
        $("#divEmpty")[0].style.visibility = "collapse";
        $("#divTotale")[0].style.visibility = "visible";
        /*  AGGIUNGE INPUT NUMBER PER CONTATORE  */

        var targetElement = document.getElementById("numRecTotale");

        if (targetElement && !document.getElementById("inputNumRecTotale")) {
            // Crea l'input text
            var inputElement = document.createElement("input");
            inputElement.id = 'inputNumRecTotale'
            inputElement.type = "number";
            inputElement.className = "formInput";
            inputElement.style.width = '50px';
            inputElement.value = result.length; // Usa la variabile di ambiente
            inputElement.onchange = newGet;

            // Inserisci l'input PRIMA di numRecTotale
            targetElement.parentNode.insertBefore(inputElement, targetElement);
        }
        //        $("#numRecTotale").text(result.length + "/" + result[0].TotalCount);

        $("#numRecTotale").text("/" + result[0].TotalCount);
    }

    items = result;



    if (typeof result == "undefined")
        updatePaging(0, 0, items, onSelectionChanged, buildVmEval);
    else {
        if (pagingPageNumber > result[0].TotalPages)
            pagingPageNumber--;

        updatePaging(result[0].TotalCount, result[0].TotalPages, items, onSelectionChanged, buildVmEval);
    }
    setNewItemMode();

}

function getNextPage() {
    pagingPageNumber++;
    _api("GetList", "Role", "RoleGrantGet", pagingPageNumber + '/' + pagingPageSize, getItem);

    // _api("GetList", "Location", "LocationAdminGet", "0/0/0/0/" + pagingPageNumber + "/" + pagingPageSize + "/" + searchText, getItem);
}

function getPrevPage() {

    pagingPageNumber--;
    _api("GetList", "Role", "RoleGrantGet", pagingPageNumber + '/' + pagingPageSize, getItem);
   // _api("GetObjObj", "Role", "RoleGrantGet", pagingPageNumber + '/' + pagingPageSize, getItem);
}
function getTags(result) {
    allTags = result;

    allTags = allTags.map(enrichAuthTag);

}

function dataGet() {
 
    _api("getList", "Role", "RoleGetTags", '', getTags);
}

$(document).ready(function () {
    document.getElementById("paging-control").innerHTML = pagingControlStr;

    // Inizializzazione // tab
    stickyTable = new StickyTable('tblData', nameUniqueTable)

    dataGet();

    $(document).ajaxStop(function () {
        $(this).unbind("ajaxStop");
        popolateTags()
        buildVmEval = "self.Tags = ko.observableArray(" + JSON.stringify(allTags) + ");";

        pagingPageSize = pageSize;
        getNextPage();
        //setDefaultFocus();
    });
});


/*  RICARICA LA PAGINA CON L'INPUT NUMBER  numRecTotale */  // tab contatore
function newGet(e) {
    let value = parseInt(e.target.value);

    if (isNaN(value) || value < 1) {
        e.target.value = 1;
        value = 1;
    }  
    e.target.blur();
    e.target.focus();
    pagingPageNumber = 0;
    pagingPageSize = value;
    //LoadPresetViewTable();
    getNextPage();

}


var tagIndexMap = {}; 
var groupClassMap = {};
var currentClass = '';
function popolateTags() {

    $("#td_checkboxRoleTags").html('');
    $("#td_checkboxRoleTags").append('<select class="chosen drop_up" multiple="true" style="display:none;" id="checkboxRoleTags" data-placeholder="§§MSG/SELECT_TAGS"></select>');

    if (allTags.length == 0) {
        $("#checkboxRoleTags").append('<option value="">§§MSG/NOT_TAGS</option>');
        $("#td_checkboxRoleTags").append('<div class="zone-message">§§MSG/NOT_TAGS</div>');
    }
    else {
        var ar = allTags;
        tagIndexMap = {};
        const groupedTags = {};

        allTags.forEach((tag, index) => {
            const parts = splitCamelCase(tag.AuthTagName);
            tag.AuthTagGroup = parts.slice(0, -1).join(' ');
            tag.AuthTagAction = parts.slice(-1)[0];

            if (!groupedTags[tag.AuthTagGroup]) {
                groupedTags[tag.AuthTagGroup] = [];
            }
            groupedTags[tag.AuthTagGroup].push(tag);
            tagIndexMap[tag.AuthTagID] = index;
        });
        // Costruisci gli optgroup
        var count = 1;
        for (const group in groupedTags) {
            let optGroupHtml = `<optgroup label="${group}">`;

            groupedTags[group].forEach(tag => {
                let selected = "";
                if (self?.selected?.()) {
                    const selectedIds = self.selected().AuthTagID.split(',').map(id => parseInt(id.trim()));
                    if (selectedIds.includes(tag.AuthTagID)) {
                        selected = 'selected';
                    }
                }
                const groupClass = count % 2 === 0 ? 'even-group' : 'odd-group';

                optGroupHtml += `<option value="${tag.AuthTagID}"  ${selected}> <span><b class="${groupClass}">${tag.AuthTagGroup} - </b></span> ${tag.AuthTagAction}  </option>`;
            });

            optGroupHtml += `</optgroup>`;
            $("#checkboxRoleTags").append(optGroupHtml);
            count++;           
        }
 
        // Inizializza Chosen
        $("#checkboxRoleTags").chosen({
            width: "100%",
            inherit_select_classes: true,
            dropUp: false
        }).change(function () {
            searchTagsPermission = $(this).val();
            groupClassMap = {};
            currentClass = 'even-group-parent';

            $("li.search-choice").each(function () {
                var nomignolo = $(this).find("b").text().trim();
                if (nomignolo) {
                    if (!groupClassMap[nomignolo]) {
                        // Da la classe a͏ttuale al gruppo
                        groupClassMap[nomignolo] = currentClass;
                        // cambia la classe per il successivo gr͏up͏po
                        currentClass = (currentClass == 'even-group-parent') ? 'odd-group-parent' : 'even-group-parent';
                    }

                    this.classList.add(currentClass)
                }
            });
        });

        // Gestione click su gruppi
        $('#checkboxRoleTags_chosen').on('click', function () {
            const self = this;
            $(self).find('.group-result').css('pointer-events', 'none');
            setTimeout(() => {
                $(self).find('.group-result').css('pointer-events', 'auto');
            }, 300);
        });

        $('#checkboxRoleTags_chosen').on('mousedown', '.group-result', function (event) {
            event.preventDefault();
        });

        $('#checkboxRoleTags_chosen').on('click', '.group-result', function () {
            const unselected = $(this).nextUntil('.group-result').not('.result-selected');
            if (unselected.length) {
                unselected.trigger('mouseup');
            } else {
                $(this).nextUntil('.group-result').each(function () {
                    $('a.search-choice-close[data-option-array-index="' + $(this).data('option-array-index') + '"]').trigger('click');
                });
            }
        });
        

        $("li.search-choice").each(function () {
            currentCl͏ass = 'even-group-parent';
            const nomignolo = $(this).find("b").text().trim();
            if (nomignolo) {
                if (!groupClassMap[nomignolo]) {
                    // Da la classe a͏ttuale al gruppo
                    groupClassMap[nomignolo] = currentClass;
                    // cambia la classe per il successivo gr͏up͏po
                    currentClass = (currentClass == 'even-group-parent') ? 'odd-group-parent' : 'even-group-parent';
                }
                this.classList.add(currentClass)
            }
        });
    }
}


function setTagsFE(elem,tags) {
    const ids = tags.split(',').map(id => parseInt(id.trim()));
    const names = ids.map(id => {
        const tag = allTags.find(tag => tag.AuthTagID === id);
        return tag ? tag.AuthTagName : null;
    }).filter(name => name !== null); 

    const names_tooltip = ids.map(id => {
        const tag = allTags.find(tag => tag.AuthTagID === id);
        return tag ? '<b>(' + tag.AuthTagGroup + ')</b> ' + tag.AuthTagAction  : null;
    }).filter(name => name !== null); 

    //console.log(names_tooltip)

    const namesString = names.join(', ');
    const truncatedNames = names.length > 5 ? names.slice(0, 5).join(', ') + '...' : namesString;
    const cells = document.querySelectorAll('.rolepermission-tags');
    const cell = cells[cells.length - 1];

    if (cell) {
        var bg = names_tooltip.join('<br>')
        activeTooltipByElement(cell, bg)
        elem.textContent = truncatedNames;
    }

    return truncatedNames;
}

function activeTooltipByElement(element, tooltipText) {
   
    $(element)
        .attr('data-original-title', tooltipText)
        .tooltip({
            container: 'body',
            placement: 'right',
            html: true,
            trigger: 'manual'
        });

    $(element).on('mouseenter', function () {

        const currentTooltipId = $(element).attr('aria-describedby');

        $('.tooltip').each(function () {
            const tooltipId = $(this).attr('id');
            if (tooltipId !== currentTooltipId) {
                // Trova l'elemento che ha questo tooltip come aria-describedby
                const $trigger = $('[aria-describedby="' + tooltipId + '"]');
                $trigger.tooltip('hide');
            }
        });
        $(this).tooltip('show');
    });
 

    $(element).on('mouseout', function () {
        const tooltipId = $(element).attr('aria-describedby');
        const $tooltip = $('#' + tooltipId);

        // Funzione per verificare se il mouse è sopra il tooltip
        function onMouseMove(e) {
            const rect = $tooltip[0]?.getBoundingClientRect();
            if (!rect) return;

            const insideTooltip =
                e.clientX >= rect.left &&
                e.clientX <= rect.right &&
                e.clientY >= rect.top &&
                e.clientY <= rect.bottom;

            if (!insideTooltip) {
                // Se il mouse è fuori dal tooltip, rimuovilo dopo 2.5s
                document.removeEventListener('mousemove', onMouseMove);
                setTimeout(() => {
                    $tooltip.remove();
                }, 3500);
            }
        }

        // Aggiungi il listener per monitorare il movimento del mouse
        document.addEventListener('mousemove', onMouseMove);
    });

  

}

 

 

function getKeyIDByIndex(list,value) {
    for (var key in list) {
        if (tagIndexMap[key] === value) {
            return key;
        }
    }
    return null;
}


function splitCamelCase(str) {
    return str.match(/([A-Z][a-z]*)/g) || [];
}

function enrichAuthTag(tag) {
    const parts = splitCamelCase(tag.AuthTagName);

    return {
        ...tag,
        AuthTagGroup: parts.slice(0, -1).join(' '), // separa con spazi
        AuthTagAction: parts.slice(-1)[0]
    };
}


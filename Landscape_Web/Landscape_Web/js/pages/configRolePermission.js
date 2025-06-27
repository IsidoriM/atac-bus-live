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
        //setNewItemMode();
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
   // setTimeout(function () { $("#txtRoleName")[0].focus() }, 100);
}


function btnOnNew() {
    setNewItemMode();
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
    _api("GetIntObj", "Role", "RoleGrantUpd", {
        RoleID: selectedID(),
        RoleName: $("#txtRoleName")[0].value,
        AuthTagIDs: getSelectedIndexes(),
      
    }, itemUpd);
}

function btnOnConfirm() {

    var msg = "", item;

    if ($("#txtRoleName")[0].value == "") {
        msg = "§§MSG/SELECT_ROLE";
        item = $("#txtRoleName")[0];
    }
    else if ($("#checkboxRoleTags")[0].value == "") {
        msg = "§§MSG/SELECT_TAGS";
        item = $("#checkboxRoleTags")[0];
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

    result.sort((a, b) => a.RoleID - b.RoleID)

    debugger;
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
        if (pagingPageNumber > 1)
            pagingPageNumber--;

        updatePaging(result[0].TotalCount, result[0].TotalPages, items, onSelectionChanged, buildVmEval);
    }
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
    debugger;
    allTags = result;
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
        setDefaultFocus();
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

function popolateTags2() {

    var $select = $('#checkboxRoleTags');
    $select.className = 'permission-message';
    if (allTags.length == 0) {
        $select.append('<option value="">§§MSG/NOT_TAGS</option>');
        $select.after('<div class="permission-message">§§MSG/NOT_TAGS</div>');
    } else {
        $.each(allTags, function (index, tag) {
            $select.append('<option value="' + tag.AuthTagID + '" selected="selected">' + tag.AuthTagName + '</option>');
        });
    }
    $select.chosen({
        width: "100%",
        inherit_select_classes: true
    }).change(function (e) {
        searchTagsPermission = $(this).val();
    });

    $('#checkboxRoleTags_chosen').on('click', '.group-result', function () {

        var unselected = $(this).nextUntil('.group-result').not('.result-selected');
        if (unselected.length) {
            unselected.trigger('mouseup');
        } else {
            $(this).nextUntil('.group-result').each(function () {
                $('.search-choice-close[data-option-array-index="' + $(this).data('option-array-index') + '"]').trigger('click');
            });
        }
    });

}
var tagIndexMap = {}; 

function popolateTags() {
 
    $("#td_checkboxRoleTags").html('');
    $("#td_checkboxRoleTags").append('<select class="chosen drop_up" multiple="true" style="display:none" id="checkboxRoleTags" data-placeholder="§§MSG/SELECT_TAGS"></select>');
    if (allTags.length == 0) {
        $("#checkboxRoleTags").append('<option value="">§§MSG/NOT_TAGS</option>');
        $("#td_checkboxRoleTags").append('<div class="zone-message">§§MSG/NOT_TAGS</div>');
    }
    else {
        var ar = allTags;
         tagIndexMap = {}; 

        $.each(ar, function (index, value) {
            var locaName = value.AuthTagName;
            var selected = "";
            if(self)
            if (self.selected && self.selected()?.Tags.hasOwnProperty(value.AuthTagID)) {
                selected = 'selected'
                }

            var optGr = '<option value="' + value.AuthTagID + '" ' + selected + '>' + locaName + '</option>';
            
            //$("#checkboxRoleTags").append('<optGroup label="' + locaName + '">' + optGr + '</optGroup>');  // con gruppi
            $("#checkboxRoleTags").append(optGr);
            tagIndexMap[value.AuthTagID] = index;
        });
        $("#checkboxRoleTags").chosen(
            {
                width: "100%",
                inherit_select_classes: true,
                dropUp:false
                //include_group_label_in_selected: true,
                // width: "400px"
            }
        ).change(function (e) {
            //RDD Mi indica i value delle option selezionate
            //alert($(this).val());
            searchTagsPermission = $(this).val();
           
        });

        $('#checkboxRoleTags_chosen').on('click', function () {
            var self = this;
            $(self).find('.group-result').css('pointer-events', 'none');
            setTimeout(function () {
                $(self).find('.group-result').css('pointer-events', 'auto');
            }, 300); // Ritardo di 300 millisecondi
        });


        $('#checkboxRoleTags_chosen').on('mousedown', '.group-result', function (event) {
            event.preventDefault();
        });

        //RDD permette di selezionare tutte le option della option group cliccata
        $('#checkboxRoleTags_chosen').on('click', '.group-result', function () {
            // Get unselected items in this group
            var unselected = $(this).nextUntil('.group-result').not('.result-selected');
            if (unselected.length) {
                // Select all items in this group
                unselected.trigger('mouseup');
            } else {
                $(this).nextUntil('.group-result').each(function () {
                    // Deselect all items in this group
                    $('a.search-choice-close[data-option-array-index="' + $(this).data('option-array-index') + '"]').trigger('click');
                });
            }
        });

    }
}

function setTagsFE(tags) {
    var text = Object.values(tags);
    return text.join(", ");
}



function getSelectedIndexes() {
    var selectedIndexes = [];
    $('#checkboxRoleTags_chosen .chosen-choices .search-choice').each(function () {
        var optionIndex = $(this).find('.search-choice-close').data('option-array-index');
        var authTagID = Object.keys(tagIndexMap).find(key => tagIndexMap[key] == optionIndex);
        selectedIndexes.push(authTagID);
    });
    return selectedIndexes;
}

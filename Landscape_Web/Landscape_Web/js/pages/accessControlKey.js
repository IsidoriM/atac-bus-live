var items;
var icons;
var buildVmEval;
var pageSize = 12;
var imgOk = false;
var searchTextAcsBadgeID = 0;
var searchTextAcsBadgeCode = null
var searchTextAcsBadgeCode2 = null;
var searchTextAcsBadgeSN = null;
var searchTextAcsBadgeTypeName = null;
var searchTextAcsBadgeClassification = null;
var plateBadgeTypeID = 5;
var typeBadgeCode2 = "Badge";
var typeBadgeCliq = "CLIQ";
var allAcsBadgeClassification2 = [];

//RDD search
var searchFilterDeafult = {
    "searchTextAcsBadgeID": 0,
    "searchTextAcsBadgeCode": null,
    "searchTextAcsBadgeCode2": null,
    "searchTextAcsBadgeSN": null,
    "searchTextAcsBadgeTypeName": null,
    "searchTextAcsBadgeClassification": null,
};
function searchFilterDeafultReset(elem, param) {
    eval(param + "=" + searchFilterDeafult[param]);
    $(elem).css("display", "none");
    pagingPageNumber = 0;
    getNextPage();
}


document.getElementById("paging-control").innerHTML = pagingControlStr;

function validateForm() {
    document.getElementById("paging-control");
}

function itemUpd(result) {
    ret = result;

    if (ret > 0) {
        $.alert(msgDataUpdated, { type: 'success' });
        setNewItemMode();
    }
    else
        $.alert(msgDataUpdateError);

    pagingPageNumber--;
    getNextPage();
}

function selectedID() {
    var item = pagingViewModel.selected();
    if (item == null) return null;
    return typeof item.AcsBadgeID == "function" ? item.AcsBadgeID() : item.AcsBadgeID;
}

function setDefaultFocus() {
    setTimeout(function () { $("#txtAcsBadgeCode")[0].focus() }, 100);
}

function setNewItemMode() {
    pagingViewModel.select(-1, null);
    pagingViewModel.selectedAcsBadgeTypeID(undefined);

    $("#txtAcsBadgeCode")[0].value = "";
    $("#txtAcsBadgeCode2")[0].value = "";
    $("#txtAcsBadgeSN")[0].value = "";
    $("#ddlAcsBadgeType")[0].selectedIndex = 0;
    
    $("#btnNew")[0].style.visibility = "hidden";
    $("#btnConfirm")[0].value = "§§BTN/CREATE";
    $("#btnDelete")[0].className = "formButtonDisabled orizontal_button";
    EnableBadgeOption("");
    setDefaultFocus();
}

function onSelectionChanged() {
    if (selectedID() != null) {
        $("#btnNew")[0].style.visibility = "visible";
        $("#btnConfirm")[0].value = "§§BTN/SAVE";
        $("#btnDelete")[0].className = "formButton orizontal_button";
        pagingViewModel.selectedAcsBadgeTypeID(pagingViewModel.selected().AcsBadgeTypeID);
        var a = pagingViewModel.selected().AcsBadgeTypeName;
        EnableBadgeOption(a);

    }
}



function EnableBadgeOption(type) {
    let badge1 = "§§TBL/MIFARE";
    let badge2 = "§§TBL/LF";
    if (type == typeBadgeCode2) {
        //RDD BUG possibile bug di non caricamento della classificazione di una chiave appena creata e riselezionata
        //$("#trAcsBadgeClassification").show();
      
        if (! $("#labelCode")[0].innerHTML.includes(badge1)) {
            $("#labelCode")[0].innerHTML += badge1;
            $("[name='trBadgeCode2']")[0].innerHTML += badge2;
        }
        $("[name='trAcsBadgeClassification']")[0].style.visibility = "visible";
        $("[name='trAcsBadgeClassification']")[1].style.visibility = "visible";
        $("[name='trBadgeCode2']")[0].style.visibility = "visible";
        $("[name='trBadgeCode2']")[1].style.visibility = "visible";
        if (!pagingViewModel.selected() || pagingViewModel.selected().AcsBadgeClassificationID == 0)
            pagingViewModel.selectedAcsBadgeClassificationID(undefined);
        else {
            pagingViewModel.selectedAcsBadgeClassificationID(pagingViewModel.selected().AcsBadgeClassificationID);
        }
    }
    else {
        if ($("#labelCode")[0].innerHTML.includes(badge1)) {
            $("#labelCode")[0].innerHTML = $("#labelCode")[0].innerHTML.replace(badge1, '');
            $("[name='trBadgeCode2']")[0].innerHTML = $("[name='trBadgeCode2']")[0].innerHTML.replace(badge2, '');
        }
       // $("#trAcsBadgeClassification").hide();
        $("[name='trAcsBadgeClassification']")[0].style.visibility = "visible";
        $("[name='trAcsBadgeClassification']")[1].style.visibility = "visible";
      //  $("#trBadgeCode2")[0].style.visibility = "hidden";
        $("[name='trBadgeCode2']")[0].style.visibility = "hidden";
        $("[name='trBadgeCode2']")[1].style.visibility = "hidden";
        $("#txtAcsBadgeCode2")[0].value = "";

        if (!pagingViewModel.selected() || pagingViewModel.selected().AcsBadgeClassificationID == 0)
            pagingViewModel.selectedAcsBadgeClassificationID(undefined);
        else {
            pagingViewModel.selectedAcsBadgeClassificationID(pagingViewModel.selected().AcsBadgeClassificationID);
        }
    }
}


$(document).on('change', '#ddlAcsBadgeType', function () {
    var a = $(this).find(":selected").text();
    EnableBadgeOption(a);
});

$(document).on('keyup', "#txtAcsBadgeSN", function (e) {

    if (pagingViewModel.selectedAcsBadgeTypeID() != plateBadgeTypeID)
        return;

    var licensePlate = $("#txtAcsBadgeSN")[0].value;

    if (!licensePlate) {

        $("#txtAcsBadgeCode")[0].value = "";
        return;
    }
    _api("GetString", "EncodingSelea", "Hash", licensePlate, function (hash) {
        $("#txtAcsBadgeCode")[0].value = hash;
    });

    //_api("GetString", "Wiegand24", "Hash", licensePlate, function (hash) {
    //    $("#txtAcsBadgeCode")[0].value = hash;
    //});
});

function btnOnNew() {
    setNewItemMode();
}

function updateItem() {
    _api("GetIntObj", "AcsBadge", "AcsBadgeUpd", {
        AcsBadgeID: selectedID(),
        AcsBadgeCode: $("#txtAcsBadgeCode")[0].value,
        AcsBadgeCode2: $("#txtAcsBadgeCode2")[0].value,
        AcsBadgeSN: $("#txtAcsBadgeSN")[0].value,
        AcsBadgeTypeID: $("#ddlAcsBadgeType")[0].value,
        AcsBadgeClassificationID: $("#ddlAcsBadgeClassification")[0].value
    }, itemUpd);
}

function btnOnConfirm() {
    var msgerror = "";
    if (hasWhiteSpace($("#txtAcsBadgeCode")[0].value)) {
        msgerror = '§§MSG/CODE'
    }
    if (hasWhiteSpace($("#txtAcsBadgeSN")[0].value)) { 
        msgerror ='§§MSG/NIC'
    }
    if (hasWhiteSpace($("#txtAcsBadgeCode2")[0].value)) {
        msgerror = '§§MSG/CODE_LF'
    }
    if (msgerror != "") {
        bootbox.confirm({
            message: msgerror + '§§MSG/WHITE_SPACE',
            buttons: {
                confirm: {
                    label: '§§MSG/CONTINUE',
                    className: 'btn-success'
                },
                cancel: {
                    label: '§§MSG/CANCEL',
                    className: 'btn-danger'
                }
            },
            callback: function (result) {
                if (result) {
                    debugger
                    var cod_badge = $("#txtAcsBadgeCode")[0].value;
                    var sn_badge = $("#txtAcsBadgeSN")[0].value;
                    checkBadge(cod_badge, sn_badge, continue_btnOnConfirm)
                }
            }
        });
    }
    else {
        debugger
        var cod_badge = $("#txtAcsBadgeCode")[0].value;
        var sn_badge = $("#txtAcsBadgeSN")[0].value;
        checkBadge(cod_badge, sn_badge, continue_btnOnConfirm)

    }
    
}

function hasWhiteSpace(s) {
    return s.indexOf(' ') >= 0;
}

function getParamsKeys() {
    var param = {};
    param["TBL/ID"] = "_INT_" + searchTextAcsBadgeID;
    param["TBL/CODE"] = searchTextAcsBadgeCode;
    param["TBL/CODE_LF"] = searchTextAcsBadgeCode2;
    param["TBL/SN"] = searchTextAcsBadgeSN;
    param["TBL/TYPE"] = searchTextAcsBadgeTypeName;
    param["TBL/CLASS"] = searchTextAcsBadgeClassification;
    return param;
}

function pdfExport() {

    if ($.cookie("defaultLocationID")) {
        bootbox.alert("La funzionalità è attivabile solo da pc desktop");
        return;
    }
    var param = getParamsKeys();
  
    window.open('AccessControlKey.aspx?par=' + JSON.stringify(param) + '&format=pdf', '_blank');
}

function csvExport() {

    if ($.cookie("defaultLocationID")) {
        bootbox.alert("La funzionalità è attivabile solo da pc desktop");
        return;
    }

    var param = getParamsKeys();

    window.open('AccessControlKey.aspx?par=' + JSON.stringify(param) + '&format=csv', '_blank');
}

function xlsExport() {

    if ($.cookie("defaultLocationID")) {
        bootbox.alert("La funzionalità è attivabile solo da pc desktop");
        return;
    }

    var param = getParamsKeys();

    window.open('AccessControlKey.aspx?par=' + JSON.stringify(param) + '&format=xls', '_blank');
}


function continue_btnOnConfirm(result) {
    var msg = "", item;

    if ($("#ddlAcsBadgeType")[0].value == "") {
        msg = "§§MSG/SELECT_ACSBADGE_TYPE";
        item = $("#ddlAcsBadgeType")[0];
    }
    else if ($("#txtAcsBadgeCode")[0].value == "") {
        msg = "§§MSG/ENTER_CODE";
        item = $("#txtAcsBadgeCode")[0];
    }
    else if ($("#txtAcsBadgeSN")[0].value == "") {
        msg = "§§MSG/ENTER_SN";
        item = $("#txtAcsBadgeSN")[0];
    }
    else if ($("#ddlAcsBadgeClassification")[0].selectedIndex == 0) {
        msg = "§§MSG/ENTER_CLASS";
        item = $("#ddlAcsBadgeClassification")[0];
    }
    else if (result != 0) {

        if (result == -2) {
            msg = "§§MSG/BADGE_PRESENT_CODE";
            item = $("#txtAcsBadgeCode")[0];
        }
        else {
            msg = "§§MSG/BADGE_PRESENT_SN";
            item = $("#txtAcsBadgeSN")[0];
        }
    }

    if (msg != "")
        bootbox.alert(msg, function (result) { setTimeout(function () { item.focus() }, 100); });
    else
        updateItem();
}

function btnOnDelete() {
    bootbox.confirm(msgItemDeleteConfirm, function (result) {
        if (result)
            _api("GetInt", "AcsBadge", "AcsBadgeDel", selectedID(), itemUpd);
    });
}

function onSearchAcsBadgeID() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchTextAcsBadgeID == 0 ? "" : searchTextAcsBadgeID,
        callback: function (result) {
            result != null ? $("#searchTextAcsBadgeID_Reset").css("display", "inline") : $("#searchTextAcsBadgeID_Reset").css("display", "none");
            searchTextAcsBadgeID = result;
            pagingPageNumber = 0;
            getNextPage();
        }
    });
}

function onSearchAcsBadgeCode() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchTextAcsBadgeCode,
        callback: function (result) {
            result != null ? $("#searchTextAcsBadgeCode_Reset").css("display", "inline") : $("#searchTextAcsBadgeCode_Reset").css("display", "none");
            searchTextAcsBadgeCode = result;
            pagingPageNumber = 0;
            getNextPage();
        }
    });
}

function onSearchAcsBadgeCode2() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchTextAcsBadgeCode2,
        callback: function (result) {
            result != null ? $("#searchTextAcsBadgeCode2_Reset").css("display", "inline") : $("#searchTextAcsBadgeCode2_Reset").css("display", "none");
            searchTextAcsBadgeCode2 = result;
            pagingPageNumber = 0;
            getNextPage();
        }
    });
}


function onSearchAcsBadgeSN() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchTextAcsBadgeSN,
        callback: function (result) {
            result != null ? $("#searchTextAcsBadgeSN_Reset").css("display", "inline") : $("#searchTextAcsBadgeSN_Reset").css("display", "none");
            searchTextAcsBadgeSN = result;
            pagingPageNumber = 0;
            getNextPage();
        }
    });
}

function onSearchAcsBadgeTypeName() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchTextAcsBadgeTypeName,
        callback: function (result) {
            result != null ? $("#searchTextAcsBadgeTypeName_Reset").css("display", "inline") : $("#searchTextAcsBadgeTypeName_Reset").css("display", "none");
            searchTextAcsBadgeTypeName = result;
            pagingPageNumber = 0;
            getNextPage();
        }
    });
}

function onSearchAcsBadgeClassification() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchTextAcsBadgeClassification,
        callback: function (result) {
            result != null ? $("#searchTextAcsBadgeClassification_Reset").css("display", "inline") : $("#searchTextAcsBadgeClassification_Reset").css("display", "none");
            searchTextAcsBadgeClassification = result;
            pagingPageNumber = 0;
            getNextPage();
        }
    });
}

function getItem(result) {

    if (result.length == 0) {
        $.alert(msgItemNotFound, { type: 'info' });
        $("#numRecTotale").text("0/0");
    }
    else {
        $("#tblData")[0].style.visibility = "visible";
        $("#tdPaging")[0].style.visibility = "visible";
        $("#divEmpty")[0].style.visibility = "collapse";
        $("#divTotale")[0].style.visibility = "visible";

        $("#numRecTotale").text(result.length + "/" + result[0].TotalCount);
    }

    items = result;
    $.each(items, function (index, value) {
        if (value.AcsBadgeClassificationID == 0) {
            value.AcsBadgeClassificationName = "";
        }
        else {
            var badgeclass = allAcsBadgeClassification2.find(element => element.AcsBadgeClassificationID==value.AcsBadgeClassificationID);

            value.AcsBadgeClassificationName = badgeclass.AcsBadgeClassificationName;
            
        }
    });

    if (typeof result[0] == "undefined")
        updatePaging(0, 0, items, onSelectionChanged, buildVmEval);
    else {
        if (pagingPageNumber > result[0].TotalPages)
            pagingPageNumber--;

        updatePaging(result[0].TotalCount, result[0].TotalPages, items, onSelectionChanged, buildVmEval);
        $("[name='layout_paging']").addClass("orizontal");
    }

    if (getParam("id")) {
        setFirstItem();
    }
}

function getNextPage() {
    var badgeclass = searchTextAcsBadgeClassification ? allAcsBadgeClassification2.find(element => element.AcsBadgeClassificationName.includes(searchTextAcsBadgeClassification.toUpperCase())) : null;
    var classid = 0;
    if (badgeclass) {
        classid = badgeclass.AcsBadgeClassificationID;
    }
    pagingPageNumber++;
    _api("GetList", "AcsBadge", "AcsBadgeGet", _vars.TenantID + "/" + searchTextAcsBadgeID + "/" + safeParam(searchTextAcsBadgeCode) + "/" + safeParam(searchTextAcsBadgeCode2) + "/" + searchTextAcsBadgeSN + "/0/" + searchTextAcsBadgeTypeName + "/" + classid+"/" + pagingPageNumber + "/" + pagingPageSize, getItem);
}

function getPrevPage() {
    var badgeclass = searchTextAcsBadgeClassification ? allAcsBadgeClassification2.find(element => element.AcsBadgeClassificationName.includes(searchTextAcsBadgeClassification)) : null;
    var classid = 0;
    if (badgeclass) {
        classid = badgeclass.AcsBadgeClassificationID;
    }
    pagingPageNumber--;
    _api("GetList", "AcsBadge", "AcsBadgeGet", _vars.TenantID + "/" + searchTextAcsBadgeID + "/" + searchTextAcsBadgeCode + "/" + searchTextAcsBadgeCode2 + "/" + searchTextAcsBadgeSN + "/0/" + searchTextAcsBadgeTypeName + "/" + classid + "/" + pagingPageNumber + "/" + pagingPageSize, getItem);
}

function checkBadge(acsBadgeCode, acsBadgeSN, continueCheck) {
    var currID = selectedID() == null ? 0 : selectedID();
    _api("GetInt", "AcsBadge", "AcsBadgeExists", currID + '/' + safeParam(acsBadgeCode) + "/" + safeParam(acsBadgeSN), continueCheck);
}

function getAcsBadgeType(result) {
    AcsBadgeType = result;

}

function dataGetAcsBadgeType() {
    _api("GetList", "AcsBadgeType", "AcsBadgeTypeGet", "0//0/0", getAcsBadgeType);
}

//FG
function DataGetAcsBadgeClassification() {
    _api("getList", "AcsBadgeClassification", "AcsBadgeClassificationGet", "0/NULL/0/0", getDataGetAcsBadgeClassification);
}
function getDataGetAcsBadgeClassification(result) {
    result = result.filter(function (x) { return x.Managed && x.AcsBadgeClassificationID > 0 });
    allAcsBadgeClassification = result;
    allAcsBadgeClassification2 = result;
}

function setFirstItem() {
    pagingViewModel.select(0, pagingViewModel.items[0]);
    if (searchTextAcsBadgeID!=0)$("#searchTextAcsBadgeID_Reset").css("display", "inline");
}

$(document).ready(function () {

    if (importEnable=="True")
        $('#divImport').show();
    else 
        $('#divImport').hide();
    
    dataGetAcsBadgeType();
    DataGetAcsBadgeClassification();

    $(document).ajaxStop(function () {
        searchTextAcsBadgeID = getParam("id") ? getParam("id") : 0;
        $(this).unbind("ajaxStop");

        buildVmEval =   "self.AcsBadgeType = ko.observableArray(" + JSON.stringify(AcsBadgeType) + "); " +
                        "self.selectedAcsBadgeTypeID = ko.observable();" + "self.BadgeCode2Enabled = ko.observable(false);" +
                        "self.allAcsBadgeClassification = ko.observableArray(" + JSON.stringify(allAcsBadgeClassification) + "); " +
                        "self.selectedAcsBadgeClassificationID = ko.observable();";

        pagingPageSize = pageSize;
        getNextPage();
        setDefaultFocus();
    });
        
    if (!String.prototype.format) {
        String.prototype.format = function () {
            var args = arguments;
            return this.replace(/{(\d+)}/g, function (match, number) {
                return typeof args[number] != 'undefined'
                    ? args[number]
                    : match
                    ;
            });
        };
    }

    // temporaneo: nascondo i pulsanti se non si è amministratore.
    // dopo l'importazione automatica delle chiavi con la PML,
    // questo pulsanti verranno completamente rimossi
    if (!_vars.RoleID == adminRoleID) {
        $("#btnConfirm").css("display", "none");;
        $("#btnDelete").css("display", "none");;
        $("#btnNew").css("display", "none");;
    }
});
function uploadDealcsv() { };
var csvdata;
/*------ Method for read uploded csv file ------*/
uploadDealcsv.prototype.getCsv = function (e) {

    let input = document.getElementById('dealCsv');
    input.addEventListener('change', function () {

        if (this.files && this.files[0]) {

            var myFile = this.files[0];
         
            var reader = new FileReader();

            reader.addEventListener('load', function (e) {

               csvdata = e.target.result;
               
               
            });
            reader.readAsDataURL(myFile);
            //reader.readAsBinaryString(myFile);
        }
    });



}

function successUpload(result) {
    $('#loading').modal('hide');
    if (result == -1) {
        bootbox.alert("§§MSG/TIMEOUT");
    }
    else if (result.Code == -1) {
        bootbox.alert("§§MSG/NUMBER_RANGE");
    }
    else if (result.Code == -2) {
        bootbox.alert("§§MSG/CSV_FORMAT");
    }
    else if (result.Code == 0) {
        bootbox.alert({
            message: "§§MSG/SUCCESS", 
            callback: function () {
                location.reload(true);
            }
        });
   
    }
    else {
       // alert("Error at row " + result.Code + ", ColumnName " + result.Message + ", Value "+ result.Value)
        bootbox.alert( "§§MSG/CSV_ERROR".format(result.Code, result.Message, result.Value) );
    }
   // location.reload();
   
}

var parseCsv = new uploadDealcsv();
parseCsv.getCsv();

function btnImportClick() {
    $('#modalCsv').modal('show');
}

var readBadgeInProgress = false;
var typedKeys = "";
var readingCardText = "§§MSG/READER_WAIT";
var checkmarkHtml = '<img src="img/checkmarkBig.png" class="fadeIn" style="height:50px"></img>';

$(document).on('click', '#imgReadCard', function () {

    if (readBadgeInProgress)
        return;

    startCardReading();

    var dialog = '<table border="0" class="" style="width:100%">' +
                    '<tr>' +
                        '<td style="text-align:center">' +
                            '<img src="img/card-reader.png" id="imgReadCard" style="width:70%;vertical-align:middle" />' +
                        '</td>' +
                    '</tr>' +
                    '<tr style="line-height:400%" >' +
                        '<td id="lblReaderInfo" style="text-align:center">' +
                            readingCardText +
                        '</td>' +
                    '</tr>' +
                  '</table>';

    var dialog = bootbox.dialog({
        title: '§§MSG/READER_TITLE',
        message: dialog,
        //size: 'small',
        buttons: {
            cancel: {
                label: '§§BTN/CANCEL',
                className: 'btn-default',
                callback: function () {
                    stopCardReading();
                }
            }
        },
        onEscape: function () {
            stopCardReading();
        }
    });
});


$(document).on('input', '#txtAcsBadgeCode', function () {
    // se nella textbox viene scritto un numero che sembra generato dal lettore lo cancello
    // perché va convertito in esadecimale e non preso così com'è
    var badgeCode = $("#txtAcsBadgeCode")[0].value;

    if (badgeCode.length == 10 && /^[0-9]+$/.test(badgeCode) && badgeCode.substring(0, 2) == "00") {
        $("#txtAcsBadgeCode")[0].value = "";
        $.alert("§§MSG/READER_INVALID_CODE");
    }
});

function startCardReading() {
    typedKeys = "";
    readBadgeInProgress = true;
    $("#lblReaderInfo").text(readingCardText);
}

function stopCardReading() {
    readBadgeInProgress = false;
}


window.onblur = function () {
    if (readBadgeInProgress)
        $("#lblReaderInfo").html('<div style="color:red">§§MSG/READER_BLUR</div>');
};

window.onfocus = function () {
    if (readBadgeInProgress)
        $("#lblReaderInfo").text(readingCardText);
};


$(document).keypress(function (e) {
    //esempio codice: 0011658943

    var badgeCode = "";

    if (!readBadgeInProgress)
        return;

    typedKeys += String.fromCharCode(e.which);

    if (typedKeys.length != 10)
        return;

    stopCardReading();
    
    if (!/^[0-9]+$/.test(typedKeys) ) {
        $("#lblReaderInfo").html('<div style="color:red">§§MSG/READER_WRONG_CHARS</div>');
        setTimeout(function () { startCardReading() }, 4000);
    }
    else {
        var intVal = parseInt(typedKeys);

        if (intVal > 16777215) { //verifico che sia a 24 bit
            $("#lblReaderInfo").html('<div style="color:red">§§MSG/READER_WRONG_FORMAT</div>');
            setTimeout(function () { startCardReading() }, 4000);
            return;
        }

        $("#lblReaderInfo").html(checkmarkHtml);
        setTimeout(function () { bootbox.hideAll() }, 1000);
        badgeCode = intVal.toString(16).padStart(8, '0').toUpperCase();
        $("#txtAcsBadgeCode")[0].value = badgeCode;
        setDefaultFocus();
    }
});

$(document).on('click', '#btnSendCsv', function () {
    if (importEnable == "True") {
        if (csvdata != null) _api("GetObjObj", "AcsBadge", "AcsBadgeCSVUpload", getBase64Data(csvdata), successUpload);
        $('#modalCsv').modal('hide');
        $('#loading').modal('show');
    }
   
});
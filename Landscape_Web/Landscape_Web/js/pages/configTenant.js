var items;
var themes;
var pageSize = 14;
var imgOk = false;
var searchText = null;
var maxImageWidth = 8000;
var maxImageSize = 3;
var self = this;

//RDD search
var searchFilterDeafult = {
    "searchText": null
};
function searchFilterDeafultReset(elem, param) {
    eval(param + "=" + searchFilterDeafult[param]);
    $(elem).css("display", "none");
    pagingPageNumber = 0;
    getNextPage();
}

var buildVmEval;

document.getElementById("paging-control").innerHTML = pagingControlStr;

function btnOnSetPosition() {
    _apiSetCurrentSiteInfo(null);
    _setCurrentSiteID(-1);
    window.open("Default.aspx?" + "id=" + selectedID(), "_blank");
}

function validateForm() {
    document.getElementById("paging-control")
}

function itemUpd(result) {
    ret = result;

    if (ret > 0) {

        $.alert(msgDataUpdated, { type: 'success' });
        setNewItemMode();

        // aggiorno l'elenco dei Tenant assegnati all'utente corrente
        // e ricarico la pagina per visualizzarli
        _apiUpdateUserInfo();
        setTimeout(function () { window.location.href = "ConfigTenant.aspx"; }, 1000);
        return;
    }
    else
        $.alert(msgDataUpdateError);

    pagingPageNumber--;
    getNextPage();
}

function selectedID() {
    var item = pagingViewModel.selected();
    if (item == null) return null;
    return typeof item.TenantID == "function" ? item.TenantID() : item.TenantID;
}

function setDefaultFocus() {
    setTimeout(function () { $("#txtTenantName")[0].focus() }, 100);
}


function setNewItemMode() {
    pagingViewModel.select(-1, null);

    $("#txtTenantName")[0].value = "";
    $("#txtTenantDescr")[0].value = "";
    $("#ddlThemeID")[0].selectedIndex = 0;
    $("#files")[0].value = "";
    $("#imgTenantImage")[0].src = emptyImageSrc;
    $("#btnNew")[0].style.visibility = "hidden";
    $("#btnConfirm")[0].value = "§§BTN/CREATE";
    /* Aggiunto da Alessio Chiocchetti 26-10-20 */
    $("#changeThemeTenant")[0].value = "§§BTN/PREVIEW";
    $("#btnDelete")[0].className = "formButtonDisabled";
    setDefaultFocus();
}



function getTenantImg(result) {
    if (result == -1)
        return;

    imgData = result[0].TenantImage;
    $("#imgTenantImage")[0].src = 'data:image;base64,' + imgData;
}

function onSelectionChanged() {
    if (selectedID() != null) {
        $("#btnNew")[0].style.visibility = "visible";
        $("#btnConfirm")[0].value = "§§BTN/SAVE";
        $("#btnDelete")[0].className = "formButton";
        $("#files")[0].value = "";

        _api("getList", "Tenant", "TenantImgGet", selectedID(), getTenantImg);
    }
}

function btnOnNew() {
    setNewItemMode();
}

function updateItem() {
    _api("GetIntObj", "Tenant", "TenantUpd", {
        TenantID: selectedID(),
        TenantName: $("#txtTenantName")[0].value,
        TenantDescr: $("#txtTenantDescr")[0].value,
        TenantThemeID: $("#ddlThemeID")[0].value,
        TenantImage: getBase64Data($("#imgTenantImage")[0].src)
    }, itemUpd);
}

function btnOnConfirm() {
    var msg = "", item;

    if ($("#txtTenantName")[0].value == "") {
        msg = "§§MSG/SELECT_NAME";
        item = $("#txtTenantName")[0];
    }
    else if ($("#imgTenantImage")[0].src.length < 128) {
        msg = "§§MSG/SELECT_IMG";
        item = $("#files")[0];
    }
    else if ($("#files")[0].value != "" && !imgOk) {
        msg = "§§MSG/IMG_ERROR";
        item = $("#files")[0];
    }

    if (msg != "")
        bootbox.alert(msg, function (result) { setTimeout(function () { item.focus() }, 100); });
    else
        updateItem();
}

function btnOnDelete() {
    bootbox.confirm(msgItemDeleteConfirm, function (result) {
        if (result)
            _api("GetInt", "Tenant", "TenantDel", selectedID(), itemUpd);
    });
}

function onSearch() {
    bootbox.prompt({
        title: msgItemFind,
        value: searchText,
        callback: function (result) {
            result != null ? $("#searchText_Reset").css("display", "inline") : $("#searchText_Reset").css("display", "none");
            searchText = result;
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

        $("#numRecTotale").text(result.length + "/" + result.length);
    }

    items = result;

    if (typeof result[0] == "undefined")
        updatePaging(0, 0, items, onSelectionChanged, buildVmEval);
    else {
        if (pagingPageNumber > result[0].TotalPages)
            pagingPageNumber--;

        updatePaging(result[0].TotalCount, result[0].TotalPages, items, onSelectionChanged, buildVmEval);
    }
}

function getNextPage() {
    pagingPageNumber++;
    _api("GetList", "Tenant", "TenantGet", "0/" + searchText + "/" + pagingPageNumber + "/" + pagingPageSize, getItem);
}

function getPrevPage() {
    pagingPageNumber--;
    _api("GetList", "Tenant", "TenantGet", "0/" + searchText + "/" + pagingPageNumber + "/" + pagingPageSize, getItem);
}

function getTheme(result) {
    themes = result;
}

function dataGet() {
    _api("GetList", "Theme", "ThemeGet", "", getTheme);
}

function onFileSelect(evt) {
    var files = evt.target.files;

    for (var i = 0, f; f = files[i]; i++) {

        if (!f.type.match('image.*')) {

            imgOk = false;
            continue;
        }

        var reader = new FileReader();

        reader.onload = (function (theFile) {
            return function (e) {

                var image = new Image();
                image.src = e.target.result;

                if (image.width > maxImageWidth || image.height > maxImageWidth) {
                    bootbox.alert("§§MSG/IMG_WIDTH " + maxImageWidth + " pixels.");
                    return;
                }
                if (e.loaded / 1000000 > maxImageSize) {
                    bootbox.alert("§§MSG/IMG_SIZE " + maxImageSize + "MB.");
                    return;
                }

                $("#imgTenantImage")[0].src = e.target.result;
                imgOk = true;
            };
        })(f);

        reader.readAsDataURL(f);
    }
}

/* Aggiunto da Alessio Chiocchetti 28-10-20 */
function applyPreviewTenantTheme(themeName) {
    var themeSelected = "";
    if (themeName !== undefined) {
        themeSelected = themeName;
    }
    else {
        var selectList = document.getElementById('ddlThemeID');
        if (selectList !== null) {
            themeSelected = selectList.options[selectList.selectedIndex].label;
        }
    }
    var head = document.getElementsByTagName('HEAD')[0];
    if (document.getElementById("linkCssMain") !== null || document.getElementById("linkCssSkin") !== null) {
        document.getElementById("linkCssMain").remove();
        document.getElementById("linkCssSkin").remove();
    }
    var linkMain = document.createElement('link');
    var linkSkin = document.createElement('link');
    linkMain.rel = 'stylesheet';
    linkMain.type = 'text/css';
    linkSkin.rel = 'stylesheet';
    linkSkin.type = 'text/css';
    linkMain.setAttribute("id", "linkCssMain");
    linkSkin.setAttribute("id", "linkCssSkin");
    if (themeSelected !== "Default") {
        linkMain.href = 'css/main-beta80-' + themeSelected + '.css';
        linkSkin.href = 'css/skin-beta80-' + themeSelected + '.css';
    }
    else {
        linkMain.href = 'css/main-beta80.css';
        linkSkin.href = 'css/skin-beta80.css';
    }
    head.appendChild(linkMain);
    head.appendChild(linkSkin);
}

/* Aggiunto da Alessio Chiocchetti 28-10-20 */
function changeTenantThemeOnSelection(data) {
    var themeTenantID = 0;
    var themeName = "";
    var nameTenant = "";
    for (var k = 0; k < data[0].children.length; k++) {
        if (data[0].children[k].className === "tenantName") {
            nameTenant = data[0].children[k].innerText;

        }
    }
    for (var i = 0; i < items.length; i++) {
        if (items[i].TenantName === nameTenant) {
            themeTenantID = items[i].TenantThemeID;
        }
    }
    for (var j = 0; j < themes.length; j++) {
        if (themes[j].ThemeID == themeTenantID) {
            themeName = themes[j].ThemeName;
        }
    }
    applyPreviewTenantTheme(themeName);
    enableButtonPreview(false);
}

function enableButtonPreview(active) {
    if (active) {
        $('#changeThemeTenant').removeAttr('disabled');
    }
    else {
        $('#changeThemeTenant').attr('disabled', 'disabled');
    }
}

$(document).ready(function () {
    $(document).ready(function () {

        dataGet();

        $(document).ajaxStop(function () {
            $(this).unbind("ajaxStop");
            buildVmEval = "self.Theme = ko.observableArray(" + JSON.stringify(themes) + ");";
            pagingPageSize = pageSize;
            getNextPage();
            setDefaultFocus();
            $("#files")[0].addEventListener('change', onFileSelect, false);
        });
    });
});
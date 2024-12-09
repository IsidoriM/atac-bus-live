var items;
var layouts;
var rects;
var cams;
var selRect = null;
var selecting = false;
var deleting = false;
var pageSize = 14;
var searchText = null;
var camDevTypeID = $.cookie("streamingDeviceTypeID");
var paramViewID = getParam("id") ? getParam("id") : 0;
var prevSelectedID = null;
var lastCreatedID = 0;
var selectedLayoutID = null;
var updMode = null;

function validateForm() {
    document.getElementById("paging-control")
}

function itemUpd(result) {
    ret = result;

    if (ret > 0) {
        $.alert(msgDataUpdated, { type: 'success' });
        if (updMode == "add") {
            lastCreatedID = ret;
            onSelectionChanged();
        }
        else
            setNewItemMode();
    }
    else
        $.alert(msgDataUpdateError);

    pagingPageNumber--;
    getNextPage();
}

function selectedID() {
    if (lastCreatedID > 0) return lastCreatedID;
    var item = pagingViewModel.selected();
    if (item == null) return null;
    return typeof item.DeviceBrandID == "function" ? item.ViewID() : item.ViewID;
}

function setDefaultFocus() {
    setTimeout(function () { $("#txtViewName")[0].focus() }, 100);
}

function setNewItemMode() {
    updMode = "add";
    lastCreatedID = 0;
    if (pagingViewModel)
        pagingViewModel.select(-1, null);
    selectedLayoutID = null;
    $("#ddlLayoutName").html(selCaption);
    $("#txtViewName")[0].value = "";
    $("#txtViewDescr")[0].value = "";
    $("#btnNew")[0].style.visibility = "hidden";
    $("#btnConfirm")[0].value = "§§BTN/CREATE";
    $("#btnEdit")[0].className = "formButtonDisabled";
    $("#btnDelete")[0].className = "formButtonDisabled";
    $('#ddlLayoutDisable').prop("disabled", false);
    setDefaultFocus();
}

function onSelectionChanged() {
    if (selectedID() != null) {
        updMode = "edit";
        $("#btnEdit")[0].className = "formButton";
        $("#btnNew")[0].style.visibility = "visible";
        $("#btnConfirm")[0].value = "§§BTN/SAVE";
        $("#btnDelete")[0].className = "formButton";
        $('#ddlLayoutDisable').prop("disabled", true);

        if (pagingViewModel.selected()) {
            selectedLayoutID = pagingViewModel.selected().ViewViewLayoutID;
            $("#ddlLayoutName").html(pagingViewModel.selected().ViewLayoutName);
        }
    }
}

function btnOnNew() {
    prevSelectedID = null;
    setNewItemMode();
}

function updateItem() {
    _api("GetIntObj", "View", "ViewUpd",{
            ViewID: selectedID(),
            ViewName: $("#txtViewName")[0].value,
            ViewDescr: $("#txtViewDescr")[0].value,
            ViewViewLayoutID: selectedLayoutID
        }, itemUpd);
}

function btnOnConfirm() {
    var msg = "", item;

    if ($("#txtViewName")[0].value == "") {
        msg = "§§MSG/SELECT_NAME";
        item = $("#txtViewName")[0];
    }
    else if (selectedLayoutID == null) {
        msg = "§§MSG/SELECT_LAYOUT";
        item = $("#ddlLayoutName")[0];
    }

    if (msg != "")
        bootbox.alert(msg, function (result) { setTimeout(function () { item.focus() }, 100); });
    else
        updateItem();
}

function randomColor() {
    safeColors = ['AA', 'BB', 'CC', 'DD', 'EE', 'FF'];
    var r = safeColors[Math.floor(Math.random() * 6)];
    var g = safeColors[Math.floor(Math.random() * 6)];
    var b = safeColors[Math.floor(Math.random() * 6)];
    return "#" + r + g + b;
};

function updateLayout() {
    $(rects).each(function (i) {
        rect = this;
        $('#camRect' + rect.ViewCamViewLayoutRectID).html(rect.DeviceName);
    });
}

function drawLayout(width, height) {
    var rect;
    var x, y, w, h;
    var cnt = $('#divViewContainer');

    width = cnt.width();
    height = cnt.height();

    cnt.empty();

    $(rects).each(function (i) { 
        rect = this;
        w = (width / 100) * rect.ViewLayoutRectWidth;
        h = (height / 100) * rect.ViewLayoutRectHeight;
        x = (width / 100) * rect.ViewLayoutRectX;
        y = (height / 100) * rect.ViewLayoutRectY;
        cnt.append($(   '<div class="camRect" name=' + rect.ViewCamViewLayoutRectID + ' style=\"width:100%; border-collapse: separate; border-spacing: 5px; display:table; position:absolute; background-color:' +
                            randomColor() + '; border: 1px solid black; \">' +
                            '<div class="camRectIn" id=camRect' + rect.ViewCamViewLayoutRectID + ' style=\"display:table-cell; vertical-align:middle;' +
                                'border: 0.5vw solid transparent; font-size: 0.8vw; color: black\">' +
                                rect.DeviceName +
                            '</div>' +
                        '</div>').
                        width(w).
                        height(h).
                        offset({ top: y, left: x }));
    });
}

$(document).on('click', ".camRect", function (e) {
    var rectIn = $('.camRectIn');
    var camRect = $('#camRect' + rectID);
    var ddl = $('#ddlDeviceID');
    var devID;
    var viewCamID;
    var rectID = $(this).attr('name');
    var selCamWnd = $("#selectCam");
    var rect = rects.filter(function (x) { return x.ViewCamViewLayoutRectID == rectID })[0];

    if (deleting) {
        deleting = false;
        return;
    }

    if (rect) {
        devID = rect.ViewCamCamDeviceID;
        viewCamID = rect.ViewCamID;
    }
            
    if (devID) {
        selecting = true;
        pagingViewModel.selDevID(devID);
        selecting = false;
    }
    else {
        selecting = true;
        pagingViewModel.selDevID(null);
        var $select = $("#ddlDeviceID").selectize();
        var selectize = $select[0].selectize;
        selectize.clear();
        selecting = false;
        //setTimeout(function () {
        //    $(".option").removeClass("active");
        //}, 10);
    }

    $('.imgRectDel').remove();

    if (viewCamID)
        $('#camRect' + rectID).
            append($('<img src="img/close.png" name="' + viewCamID +
            '" style="width:1vw;position:absolute; top:1vw; right:1vw; opacity:0.6" class="imgRectDel" title="§§BTN/DEL"/>'));

   // ddl[0].selectedIndex = 0;
    rectIn.css('border-color', 'transparent');
    $(selCamWnd).css('left', (e.pageX-5) + 'px');
    $(selCamWnd).css('top', (e.pageY-17) + 'px');
    $(selCamWnd).show();
    $('#camRect' + rectID).css('border-color', 'cyan');
    ddl[0].selectize.open();
    selRect = rect;
});

function rectUpdated(result) {
    if (!(result > 0))
        $.alert(msgDataUpdateError); 
    else {
        rectGet(selectedID());
        $(document).ajaxStop(function () {
            $(this).unbind("ajaxStop");
            updateLayout();
        });
    }
}

function updRect(newDeviceID) {
    if (!selRect)
        return;

    selRect.ViewCamCamDeviceID = newDeviceID;
    _api("GetIntObj", "ViewCam", "ViewCamUpd", selRect, rectUpdated);
}

$(document).on('click', ".imgRectDel", function (e) {
    deleting = true;
    onSelectCamClose();
    var viewCamID = $(this).attr('name');
    _api("GetInt", "ViewCam", "ViewCamDel", viewCamID, rectUpdated);
});

$(document).on('change', "#ddlDeviceID", function (e) {
    var devID = $(this).val();

    if (!devID || selecting)
        return;

    var found = rects.filter(function (x) { return x.ViewCamCamDeviceID == devID });

    if (found.length > 0) {
        onSelectCamClose();
        bootbox.alert("§§MSG/SELECT_EXIST_CAM");
        return;
    }

    updRect(devID);
    onSelectCamClose();
});


$(document).on('click', ".aSelLayout", function (e) {
    var layoutID = $(this).attr('name');
    selectedLayoutID = layoutID;
    var layout = layouts.filter(function (x) { return x.ViewLayoutID == selectedLayoutID })[0];
    $("#ddlLayoutName").html(layout.ViewLayoutName);
});

function onSelectCamClose() {
    $("#selectCam").hide();
    $('.camRectIn').css('border-color', 'transparent');
    $('.imgRectDel').remove();
}

function updatePagingCustom(totalCount, totalPages, data, selectionChanged, buildVmEval) {
    pagingTotalCount = totalCount;
    pagingTotalPages = totalPages;
    pagingOnselectionChanged = selectionChanged;

    if (!pagingInitDone) {
        pagingData = data;
        pagingViewModel = buildPagingViewModel(data, buildVmEval);

        var viewModel = {
            paging: pagingViewModel
        };

        ko.applyBindings(viewModel, $("#tblPaging")[0]);
        ko.applyBindings(viewModel, $("#selectCam")[0]);
                
        pagingInitDone = true;
    }
    else {
        pagingData = data;
        pagingViewModel.page(pagingData);

        if (pagingPageNumber == 1)
            pagingPageOffset = 0;

        pagingViewModel.pageIndex(pagingPageNumber - 1);
        pagingViewModel.update.valueHasMutated();
    }
}

function btnOnEdit() {

    var cnt = $('#divViewContainer');
    var viewWindow = $('#divViewWindow');
    var windowHeight = ($(window).height() * 0.8) | 0;
    var windowWidth;

    var layoutID = selectedLayoutID;
    if (prevSelectedID == selectedID()) {
        viewWindow.show();
        return;
    }

    prevSelectedID = selectedID();

    rectGet(selectedID());

    $(document).ajaxStop(function () {
        $(this).unbind("ajaxStop");
        layout = layouts.filter(function (x) { return x.ViewLayoutID == layoutID })[0];
        windowWidth = (layout.ViewLayoutWidth / (layout.ViewLayoutHeight / windowHeight)) | 0;
                
        cnt.width(windowWidth).height(windowHeight);
        drawLayout(windowWidth, windowHeight);

        // center window
        viewWindow.css("position", "absolute");
        //viewWindow.css("top", ($(window).height() - viewWindow.height()) / 2 + $(window).scrollTop() + "px");
        //viewWindow.css("left", ($(window).width() - viewWindow.width()) / 2 + $(window).scrollLeft() + "px");

        viewWindow.draggable();
        $('#tdViewTitle').text($("#txtViewName")[0].value);
        viewWindow.show();
    });

}

$(document).on('click', '#viewWindow', function () {
    onSelectCamClose();
    $('#divViewWindow').hide();
});

function btnOnDelete() {
    bootbox.confirm(msgItemDeleteConfirm, function (result) {
        if (result)
            _api("GetInt", "View", "ViewDel", selectedID(), itemUpd);
    });
}

function onSearch() {
    bootbox.prompt(msgItemFind,
                    function (result) {
                        pagingPageNumber = searchText != result ? 1 : pagingPageNumber;
                        searchText = result;
                        pagingPageNumber = 0;
                        getNextPage();
                    });
}

function getItem(result) {
    if (result.length == 0) {
        if (searchText != null)
            $.alert(msgItemNotFound, { type: 'info' });
        else {
            $("#tblData")[0].style.visibility = "hidden";
            $("#tdPaging")[0].style.visibility = "hidden";
            $("#divEmpty")[0].style.visibility = "visible";
        }
    }
    else {
        $("#tblData")[0].style.visibility = "visible";
        $("#tdPaging")[0].style.visibility = "visible";
        $("#divEmpty")[0].style.visibility = "collapse";
    }

    items = result;

    if (typeof result[0] == "undefined")
        updatePagingCustom(0, 0, items, onSelectionChanged, buildVmEval);
    else {
        if (pagingPageNumber > result[0].TotalPages)
            pagingPageNumber--;

        updatePagingCustom(result[0].TotalCount, result[0].TotalPages, items, onSelectionChanged, buildVmEval);
    }

    if (paramViewID)
        setFirstItem();
}

function getNextPage() {
    pagingPageNumber++;
    _api("GetList", "View", "ViewGet", paramViewID + "/" + pagingPageNumber + "/" + pagingPageSize + "/" + searchText + "/0", getItem);
}

function getPrevPage() {
    pagingPageNumber--;
    _api("GetList", "View", "ViewGet", paramViewID + "/" + pagingPageNumber + "/" + pagingPageSize + "/" + searchText + "/0", getItem);
}

function getLayout(result) {
    layouts = result;
}

function getRect(result) {
    rects = result;
}

function getDevice(result) {

    result.forEach(function (data) {
        data['id'] = data['DeviceID'];
        delete data['DeviceID'];
        data['name'] = data['DeviceName'];
        delete data['DeviceName'];
    });

    cams = result;
}

function dataGet() {
    _api("GetList", "ViewLayout", "ViewLayoutGet", "0/NULL/0/0", getLayout);
    _api("GetList", "Device", "DeviceGet", "0/0/" + _currentSiteID() + "/0/0/" + camDevTypeID + "/0/NULL/NULL/NULL/0/0", getDevice);
}

function rectGet(viewID) {
    _api("GetList", "ViewCam", "ViewCamGet", viewID, getRect);
}

function State(id, text, children, disabled) {
    this.id = id;
    this.text = text;
    this.disabled = disabled || false;
    this.children = children;
}

function format(state) {
    var originalOption = state.element;
    return state.text.toUpperCase();
}

function setFirstItem() {
    pagingViewModel.select(0, pagingViewModel.items[0]);
}

$(document).ready(function () {

    
    document.getElementById("paging-control").innerHTML = pagingControlStr;
    dataGet();

    $(document).ajaxStop(function () {
        $(this).unbind("ajaxStop");
        pagingPageSize = pageSize;

        buildVmEval =   "self.ViewLayouts = ko.observableArray(" + JSON.stringify(layouts) + ");" +
                        "self.camDevs = ko.observableArray(" + JSON.stringify(cams) + ");" +
                        "self.viewLayoutThumb  = ko.observable();" +
                        "self.selDevID  = ko.observable();";

        getNextPage();
        setDefaultFocus();
        setNewItemMode();
    });
});
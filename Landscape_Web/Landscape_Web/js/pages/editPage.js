var pageID = null;
var lastAddItemID = null;
var lastChange = null;
var pageViewModel = null;
var loadingDetails = true;
var currentTool = null;
var pageItems = null;
var commandTypes = null;
var selectColor = "#b3ffff";
var lastAction = "";
var itemPropertyStr = null;
var dragInProgress = false;
var _device = null;
var _deviceParentID = null;
var _parentAttribs = new Array();
var _status, _deviceStatus, _deviceStatusDevice, _deviceStatusDeviceType, _attribs;
var prevTestDeviceIndex = -1;
var gauge;
var setPos = false;
var setPosMode = 0;
var setPosParent = "";
var setPosItem = null;
var setPosXPerc, setPosYPerc;
var setPosX, setPosY;
var divPlanBgHeight = 100;
var divPlanBgWidth = 100;
var divPlanBgPositionX = 0;
var divPlanBgPositionY = 0;
var divPlanZoom = 0;
var planImgWidth = 0;
var planImgHeight = 0;

function centerPlan() {
    var divCenter, planCenter;
    var divPlan = document.getElementById("divPlan");

    if (scaleMode()) {
        divCenter = divPlan.clientHeight * 0.5;
        planCenter = planImgHeight * (divPlan.clientWidth / planImgWidth) * 0.5;
        divPlanBgPositionY = divCenter - planCenter;
        divPlan.style.backgroundPositionY = divPlanBgPositionY + "px";
    }
    else {
        divCenter = divPlan.clientWidth * 0.5;
        planCenter = planImgWidth * (divPlan.clientHeight / planImgHeight) * 0.5;
        divPlanBgPositionX = (divCenter - planCenter);
        divPlan.style.backgroundPositionX = divPlanBgPositionX + "px";
    }
    setPagePosition();
}

function scaleMode() {
    //true: adapt width, false: adapt height
    var divPlan = document.getElementById("divPlan");
    return (divPlan.clientWidth / planImgWidth) < (divPlan.clientHeight / planImgHeight);
}

function setPagePosition() {
    var planWidth, planHeight, planHeightPx, planWidthPx;
    var divPlan = document.getElementById("divPlan");
    var divPageRoot = document.getElementById("divPageRoot");

    divPageRoot.style.left = divPlan.style.backgroundPositionX;
    divPageRoot.style.top = divPlan.style.backgroundPositionY;

    if (scaleMode()) {
        planWidth = divPlanBgWidth;
        planHeightPx = divPlan.clientWidth * (planImgHeight / planImgWidth);
        planHeight = (planWidth * planHeightPx) / divPlan.clientHeight;
    }
    else {
        planHeight = divPlanBgHeight;
        planWidthPx = divPlan.clientHeight * (planImgWidth / planImgHeight);
        planWidth = (planHeight * planWidthPx) / divPlan.clientWidth;
    }

    divPageRoot.style.width = planWidth + "%";
    divPageRoot.style.height = planHeight + "%";
}

function fitPlan() {
    divPlanBgHeight = 100;
    divPlanBgWidth = 100;
    divPlanBgPositionX = 0;
    divPlanBgPositionY = 0;
    divPlanZoom = 0;
    divPlanDrag = false;
    var divPlan = document.getElementById("divPlan");
    if (scaleMode()) {
        divPlan.style.backgroundSize = "100% auto";
    }
    else {
        divPlan.style.backgroundSize = "auto 100%";
    }

    divPlan.style.backgroundPositionX = divPlanBgPositionX + "px";
    divPlan.style.backgroundPositionY = divPlanBgPositionY + "px";
    centerPlan();
    //updateZoomLabel();
    // setPagePosition();
}

function showPreview() {
    if ($('#ddlTestDeviceID').is(":visible"))
        window.open('DevicePage.aspx?id=' + $('#ddlTestDeviceID').val(), 'name');
    else
        window.open('ViewLocation.aspx?id=' + pageViewModel.currentPage().PageLocationID);
}

function itemUpd(result) {
    ret = result;
    if (ret > 0) {
        if (lastAction == "add") {
            pageItemID = result;
        }
        else if (pageViewModel.selectedItem() != undefined) {
            var selProp = pageViewModel.selectedProp();
            var selIndex = pageViewModel.selectedPropIndex();
            pageItemID = pageViewModel.selectedItem().PageItemID;
        }

        //non funziona più
        //setTimeout(function () {
        //    pageViewModel.selectProp(selIndex, selProp);
        //}, 2000);

    }
    else {
        $.alert(msgDataUpdateError);
    }
}

function makeid() {
    var text = "";
    var possible = "0123456789";
    for (var i = 0; i < 4; i++)
        text += possible.charAt(Math.floor(Math.random() * possible.length));
    return text;
}

function addItem() {
    lastAction = "add";
    var itemProps = cloneJSObj(pageViewModel.getProperty(currentTool));

    if (currentTool == TOOL_IMG || TOOL_STS) {
        itemProps.filter(function (x) { return x.propID == PROP_WIDTH })[0].propValue = "50%";
    }
    else if (currentTool == TOOL_LBL) {
        itemProps.filter(function (x) { return x.propID == PROP_WIDTH })[0].propValue = "8vw";
    }
    else if (currentTool == TOOL_MRK) {
        itemProps.filter(function (x) { return x.propID == PROP_WIDTH })[0].propValue = "2vw";
    }
    else if (currentTool == TOOL_GAU) {
        itemProps.filter(function (x) { return x.propID == PROP_WIDTH })[0].propValue = "30%";
        itemProps.filter(function (x) { return x.propID == PROP_BGCOLOR })[0].propValue = "white";
        itemProps.filter(function (x) { return x.propID == PROP_TEXT_SIZE })[0].propValue = "30";
    }
    else if (currentTool == TOOL_GAU2) {
        itemProps.filter(function (x) { return x.propID == PROP_COLOR })[0].propValue = "black";
        itemProps.filter(function (x) { return x.propID == PROP_TEXT_SIZE })[0].propValue = "32";
        itemProps.filter(function (x) { return x.propID == PROP_WIDTH })[0].propValue = "100%";
    }
    else if (currentTool == TOOL_EVT) {

        exists = pageItems.filter(function (x) { return x.PageItemPageItemTypeID == TOOL_EVT });

        if (exists.length > 0) {
            bootbox.alert("La pagina può contenere una sola lista eventi");
            return;
        }

        itemProps.filter(function (x) { return x.propID == PROP_WIDTH })[0].propValue = "40%";
        itemProps.filter(function (x) { return x.propID == PROP_HEIGHT })[0].propValue = "20vw";
    }
    else if (currentTool == TOOL_PNL) {
        itemProps.filter(function (x) { return x.propID == PROP_WIDTH })[0].propValue = "100%";
        itemProps.filter(function (x) { return x.propID == PROP_HEIGHT })[0].propValue = "100%";
        itemProps.filter(function (x) { return x.propID == PROP_X })[0].propValue = "0%";
        itemProps.filter(function (x) { return x.propID == PROP_Y })[0].propValue = "0%";
    }
    if (pageItemID != "divPageRoot") {
        var parentItem = pageItems.filter(function (x) { return x.PageItemID == pageItemID })[0];

        if (parentItem) {
            parentProps = JSON.parse(parentItem.PageItemAttribs);

            parentDevType = ko.utils.arrayFilter(parentProps, function (x) {
                return (x.propID === PROP_DEV_TYPEID);
            })[0].propValue;

            parentDevTag = ko.utils.arrayFilter(parentProps, function (x) {
                return (x.propID === PROP_DEV_TYPEID);
            })[0].propValueTag;

            if (parentDevTag > 0) {
                ko.utils.arrayFilter(itemProps, function (x) {
                    return (x.propID === PROP_DEV_PARENT_TYPEID);
                })[0].propValueTag = parentDevTag;
                ko.utils.arrayFilter(itemProps, function (x) {
                    return (x.propID === PROP_DEV_PARENT_TYPEID);
                })[0].propValue = null;
            }
            else if (parentDevType > 0) {
                ko.utils.arrayFilter(itemProps, function (x) {
                    return (x.propID === PROP_DEV_PARENT_TYPEID);
                })[0].propValue = parentDevType;
                ko.utils.arrayFilter(itemProps, function (x) {
                    return (x.propID === PROP_DEV_PARENT_TYPEID);
                })[0].propValueTag = null;
            }
        }
    }
    _api("GetIntObj", "PageItem", "PageItemUpd", {
        PageItemID: 0,
        PageItemName: toolName[currentTool] + "_" + makeid(),
        PageItemPageID: pageID,
        PageItemPageItemTypeID: currentTool,
        PageItemParentID: pageItemID == "divPageRoot" ? 0 : pageItemID,
        PageItemAttribs: jsonBindingStringify(itemProps)
    }, itemUpd, null, true);

    renderPage(false, pageViewModel.currentPage().PageTestDeviceID);
    selectItem(false, pageViewModel.currentPage().PageTestDeviceID);
}

function btnOnRemovePageItem() {
    lastAction = "del";
    _api("GetInt", "PageItem", "PageItemDel",
        pageViewModel.selectedItem().PageItemID,
        itemUpd, null, true);
    renderPage(false, pageViewModel.currentPage().PageTestDeviceID);
}

function btnOnClonePageItem() {
    lastAction = "add";
    var itemProps = cloneJSObj(pageViewModel.itemProperty);

    var xPos = itemProps.filter(function (x) { return x.propID == PROP_X })[0];
    if (xPos && xPos.propValue)
        xPos.propValue = (parseFloat(xPos.propValue) + 15) + "%";
    else
        xPos.propValue = "15%";

    _api("GetIntObj", "PageItem", "PageItemUpd", {
        PageItemID: 0,
        PageItemName: toolName[pageViewModel.selectedItem().PageItemPageItemTypeID] + "_" + makeid(),
        PageItemPageID: pageID,
        PageItemPageItemTypeID: pageViewModel.selectedItem().PageItemPageItemTypeID,
        PageItemParentID: pageViewModel.selectedItem().PageItemParentID,
        PageItemAttribs: jsonBindingStringify(itemProps)
    }, itemUpd, null, true);

    renderPage(false, pageViewModel.currentPage().PageTestDeviceID);
}

$(document).on('click', ".toolboxButton, .toolboxButtonSelected", function (e) {
    switch ($(this)[0].id) {
        case "tbxSelect": currentTool = TOOL_SEL; break;
        case "tbxCommand": currentTool = TOOL_CMD; break;
        case "tbxImage": currentTool = TOOL_IMG; break;
        case "tbxMarker": currentTool = TOOL_MRK; break;
        case "tbxLabel": currentTool = TOOL_LBL; break;
        case "tbxPanel": currentTool = TOOL_PNL; break;
        case "tbxEvents": currentTool = TOOL_EVT; break;
        case "tbxGauge": currentTool = TOOL_GAU; break;
        case "tbxGauge2": currentTool = TOOL_GAU2; break;
        case "tbxStats": currentTool = TOOL_STS; break;
    }
    $(".toolboxButtonSelected").attr("class", "toolboxButton");
    $(this).attr("class", "toolboxButtonSelected");
});

function selectItem() {
    if (!pageItemID) return;
    pageItemID = pageItemID.toString();

    if (currentTool != TOOL_SEL && !$("#tbxSelect").hasClass("toolboxButtonSelected"))
        $("#tbxSelect").click();

    $("#divPageRoot").mouseenter();
    $("#divPageRoot").removeClass("pageItemSelected");
    $(".formButtonEditPage").removeClass("pageItemSelected");
    $(".imgPage").removeClass("pageItemSelected");
    $(".stsPage").removeClass("pageItemSelected");
    $(".lblPage").removeClass("pageItemSelected");
    $(".pnlPage").removeClass("pageItemSelected");
    $(".markerPage").removeClass("pageItemSelected");
    $(".gaugePage").removeClass("pageItemSelected");
    $(".gauge2Page").removeClass("pageItemSelected");

    if (pageItemID != "divPageRoot")
        $("#" + pageItemID).addClass("pageItemSelected");

    pageViewModel.selectedProp(undefined);
    var item = pageItems.filter(function (x) { return x.PageItemID == pageItemID })[0];
    pageViewModel.selectedItem(item);
    if (!item) return;

    if (item) {
        $("#ddlPageItemParent")[0].selectedIndex = 0;
        setTimeout(function () {
            //workaround for parent selection
            if (item.PageItemParentID > 0)
                $("#ddlPageItemParent")[0].value = item.PageItemParentID;
            else
                $("#ddlPageItemParent")[0].selectedIndex = 0;
        }, 100);
        pageViewModel.selectedItemID(item.PageItemID);
        pageViewModel.itemProperty(JSON.parse(item.PageItemAttribs));
    }
    setTimeout(function () {
        $(".colorInput").spectrum({
            showInput: true,
            preferredFormat: "hex",
            change: function (color) {
                setTimeout(function () {
                    updateAttribs();
                }, 50);
            }
        });
    }, 100);

    if ($("#divProperty")[0].style.visibility == "collapse")
        pinPropWindow();
}

$(document).on('click', "#divPageRoot", function (e) {
    if (setPos) {
        var itemProps = pageViewModel.itemProperty();

        ko.utils.arrayFilter(itemProps, function (x) {
            return (x.propID === PROP_X);
        })[0].propValue = setPosMode == 1 ? setPosXPerc + "%" : setPosX + "px";

        ko.utils.arrayFilter(itemProps, function (x) {
            return (x.propID === PROP_Y);
        })[0].propValue = setPosMode == 1 ? setPosYPerc + "%" : setPosY + "px";

        itemPropertyStr = jsonBindingStringify(itemProps);
        updateAttribs();
        lastChange = new Date();
        $('#imgPos').click();
        return;
    }
    pageItemID = e.target.id.indexOf("gaugePage") > -1 ? e.target.id.match(/gaugePage(\d+)/)[1] : e.target.id;
    pageItemID = e.target.className.toString().indexOf("evtTd") > -1 ? e.target.className.match(/evtTd(\d+)/)[1] : pageItemID;
    pageItemID = e.target.className.toString().indexOf("evtTd") > -1 ? e.target.className.match(/evtTd(\d+)/)[1] : pageItemID;
    pageItemID = e.target.id.indexOf("pnlImg") > -1 ? e.target.id.match(/pnlImg(\d+)/)[1] : pageItemID;
    pageItemID = e.target.id.indexOf("pnlSts") > -1 ? e.target.id.match(/pnlSts(\d+)/)[1] : pageItemID;
    pageItemID = e.target.parentNode.className.toString().indexOf("evtTd") > -1 ? e.target.parentNode.className.match(/evtTd(\d+)/)[1] : pageItemID;
    pageItemID = e.target.parentNode.className.toString().indexOf("lblPage") > -1 ? e.target.parentNode.id : pageItemID;
    pageItemID = pageItemID.indexOf("marker") > -1 ? pageItemID.match(/marker(\d+)/)[1] : pageItemID;
    pageItemID = pageItemID.indexOf("evtTbl") > -1 ? pageItemID.match(/evtTbl(\d+)/)[1] : pageItemID;
    pageItemID = pageItemID.indexOf("_") > -1 ? pageItemID.split("_")[0] : pageItemID;
    pageItemID = e.target.nodeName.indexOf("tspan") > -1 ? e.target.parentNode.parentNode.parentNode.parentNode.id.match(/div(\d+)/)[1] : pageItemID;
    pageItemID = e.target.nodeName.indexOf("path") > -1 ? e.target.parentNode.parentNode.parentNode.id.match(/div(\d+)/)[1] : pageItemID;

    if (currentTool == TOOL_SEL) {
        selectItem();
    }
    else if (currentTool > TOOL_SEL) {
        if (e.target.className.indexOf("pnlPage") == -1 &&
             e.target.className.indexOf("pageRoot") == -1 &&
            e.target.className.indexOf("pnlImgPage") == -1 &&
            e.target.className.indexOf("pnlStsPage") == -1)
            return;
        addItem();
    }
});

$(document).on('mouseover', "#divPageRoot, .formButtonEditPage, .lblPage, .imgPage, .pnlPage, .markerPage, .gaugePage, .gauge2Page, .stsPage", function (e) {

    e.stopPropagation();
    if (currentTool == null || pageViewModel.selectedItem() != undefined)
        return;

    if (currentTool == TOOL_SEL) {
        $('html,body').css('cursor', 'crosshair');
        if ($(this)[0].id != "divPageRoot") {
            $(this).addClass("pageItemSelected");
        }
    }
    else if (currentTool > TOOL_SEL) {

        if ($(this)[0].className.indexOf("pnlPage") == -1 &&
            $(this)[0].className.indexOf("pageRoot") == -1 &&
            $(this)[0].className.indexOf("imgPage") == -1 &&
            $(this)[0].className.indexOf("stsPage") == -1) {
            $('html,body').css('cursor', 'not-allowed');
            return;
        }

        $('html,body').css('cursor', 'copy');
        $(this).addClass("pageItemSelected");
    }
});

$(document).on('mouseout', "#divPageRoot, .formButtonEditPage, .lblPage, .imgPage, .pnlPage, .markerPage, .gaugePage, .gauge2Page, .stsPage", function (e) {

    e.stopPropagation();

    if (!pageViewModel || pageViewModel.selectedItem() != undefined)
        return;

    $(this).removeClass("pageItemSelected");
});

function getIcon(result) { pageViewModel.icon(result); }
function getPage(result) { pageViewModel.currentPage(result[0]); }
function getPageItem(result) { pageItems = result; /*ko.mapping.fromJS(result, {}, pageViewModel.pageItem);*/ }
function getCommandType(result) { commandTypes = result; pageViewModel.commandType(result); }
function getDevice(result) {
    _device = result.filter(function (x) {
        return x.DeviceID == pageViewModel.currentPage().PageTestDeviceID
    })[0];
    pageViewModel.device(result);
}

function getDeviceModelAttrib(result) { pageViewModel.deviceModelAttrib(result); }
function getMultiAttribState(result) { pageViewModel.multiAttribState(result); }
function getMultiAttrib(result) { pageViewModel.multiAttrib(result); }

function getLocation(result) {
    var format = "data:image";
    var divPlan = document.getElementById("divPlan");
    var loc = result;
    // get real size of plan image
    var imgTmp = document.getElementById('imgTmp');

    if (loc[0].PlanFileName.indexOf('.svg') > -1) {
        format = "data:image/svg+xml";
    }

    imgTmp.src = format + ";base64," + loc[0].PlanImage;
    imgTmp.onload = function () {
        planImgWidth = imgTmp.naturalWidth;
        planImgHeight = imgTmp.naturalHeight;
        imgTmp.src = "";
        divPlan.style.backgroundImage = "url(" + format + ";base64," + loc[0].PlanImage + ")";
        fitPlan();
        //addWheelHandler();
    }
    $("#divLocationName").html(result[0].LocationName);
    pageViewModel.selLocation(result);
}

$("#ddlTestDeviceID").on('focus', function () {
    prevTestDeviceIndex = this.selectedIndex;
}).change(function () {
    if (prevTestDeviceIndex == 0 && this.selectedIndex > 0) {
        $('html,body').css('cursor', 'wait !important');
        window.location.reload();
    }
    prevTestDeviceIndex = this.selectedIndex;
});

var pageLocationID = null;

function getPageLocation(result) {
    if (result.length > 0) {
        pageViewModel.currentPage().PageLocationID = result[0];
        pageViewModel.currentPage.valueHasMutated();
    }
}

function getData() {
    _api("GetList", "Page", "PageGet", pageID + "/0/0/0/0", getPage, null, true);
    _api("getList", "Page", "PageLocationGet", pageID, getPageLocation, null, true);

    var devID = 0, devTypeID = 0, devModelID = 0, locationID = 0;
    if (pageViewModel.currentPage().PageDeviceID > 0)
        devID = pageViewModel.currentPage().PageDeviceID;
    else if (pageViewModel.currentPage().PageDeviceModelID > 0)
        devModelID = pageViewModel.currentPage().PageDeviceModelID;
    else if (pageViewModel.currentPage().PageDeviceTypeID > 0)
        devTypeID = pageViewModel.currentPage().PageDeviceTypeID;
    else
        locationID = pageViewModel.currentPage().PageLocationID;

    $('#ddlScrollX').val(pageViewModel.currentPage().PageScrollX);
    $('#ddlScrollY').val(pageViewModel.currentPage().PageScrollY);
    $('#ddlLayout').val(pageViewModel.currentPage().PageLayout);
    $('#chkGetParent').prop("checked", pageViewModel.currentPage().PageGetParent);

    updateScrolls();
    updateLayout();

    _api("GetList", "Icon", "IconGet", "0/0/0/0/NULL", getIcon, null, false);
    _api("GetList", "AttribAssign", "AttribAssignDeviceModelGet", "0/0", getDeviceModelAttrib, null, false);
    _api("GetList", "MultiAttrib", "MultiAttribGet", "0/0/0/NULL", getMultiAttrib, null, false);
    _api("GetList", "MultiAttribState", "MultiAttribStateGet", "0/0/0/0/0/NULL/NULL", getMultiAttribState, null, false);
    _api("GetList", "CommandType", "CommandTypeGet", "0/0/0/NULL", getCommandType, null, false);
    _api("GetList", "Device", "DeviceGet", devID + "/0/0/" + locationID + "/0/" + devTypeID + "/" + devModelID + "/NULL/NULL/NULL/0/0", getDevice, null, false);

    if (locationID)
        _api("GetList", "Location", "LocationPlanImageGet", locationID + "/0/0", getLocation);

    $(document).ajaxStop(function () {
        $(this).unbind("ajaxStop");

        setTimeout(function () {
            if (pageViewModel.currentPage().PageLocationID > 0) {
                $('#ddlTestLocationID').val(pageViewModel.currentPage().PageLocationID); //workaround: binding not working
            }
            else {
                if (pageViewModel.currentPage().PageTestDeviceID > 0)
                    $('#ddlTestDeviceID').val(pageViewModel.currentPage().PageTestDeviceID); //workaround: binding not working
                else
                    $('#ddlTestDeviceID')[0].selectedIndex = 0;
            }

            $("#tbxSelect").click();

            loadingDetails = false;
            updateStatus();

            $(document).ajaxStop(function () {
                $(this).unbind("ajaxStop");
                renderPage(false, pageViewModel.currentPage().PageTestDeviceID);
            });
        }, 0);

    })
}

var itemsChild;

function childGet(result) { itemsChild = result; }

function getChild(parentItemID) {
    _api("GetList", "PageItem", "PageItemGet", pageID + "/" + parentItemID, childGet, null, true);
}

function updateAttribs() {

    var attribs;
    var attribs = itemPropertyStr ? itemPropertyStr : jsonBindingStringify(pageViewModel.itemProperty());
    var parentID = $('#ddlPageItemParent')[0].value;
    var itemName = $('#txtItemName')[0].value;
    var itemType = pageViewModel.selectedItem().PageItemPageItemTypeID;
    var currItemID = pageViewModel.selectedItem().PageItemID;

    if (itemType == TOOL_PNL || itemType == TOOL_IMG) {

        parentDevType = ko.utils.arrayFilter(JSON.parse(attribs), function (x) {
            return (x.propID === PROP_DEV_TYPEID);
        })[0].propValue;

        parentDevTag = ko.utils.arrayFilter(JSON.parse(attribs), function (x) {
            return (x.propID === PROP_DEV_TYPEID);
        })[0].propValueTag;

        getChild(currItemID);

        //assign to children the device type
        $.each(itemsChild, function (index, child) {
            var childProps = JSON.parse(child.PageItemAttribs);
            if (parentDevTag > 0) {
                ko.utils.arrayFilter(childProps, function (x) {
                    return (x.propID === PROP_DEV_PARENT_TYPEID);
                })[0].propValueTag = parentDevTag;
                ko.utils.arrayFilter(childProps, function (x) {
                    return (x.propID === PROP_DEV_PARENT_TYPEID);
                })[0].propValue = null;
            }
            else if (parentDevType > 0) {
                ko.utils.arrayFilter(childProps, function (x) {
                    return (x.propID === PROP_DEV_PARENT_TYPEID);
                })[0].propValue = parentDevType;
                ko.utils.arrayFilter(childProps, function (x) {
                    return (x.propID === PROP_DEV_PARENT_TYPEID);
                })[0].propValueTag = null;
            }

            _api("GetIntObj", "PageItem", "PageItemUpd", {
                PageItemID: child.PageItemID,
                PageItemName: child.PageItemName,
                PageItemPageID: pageID,
                PageItemPageItemTypeID: child.PageItemPageItemTypeID,
                PageItemParentID: child.PageItemParentID,
                PageItemAttribs: jsonBindingStringify(childProps)
            }, itemUpd, null, true);
        });
    }

    _api("GetIntObj", "PageItem", "PageItemUpd", {
        PageItemID: currItemID,
        PageItemName: itemName,
        PageItemPageID: pageID,
        PageItemPageItemTypeID: itemType,
        PageItemParentID: parentID,
        PageItemAttribs: attribs
    }, itemUpd, null, true);

    renderPage(false, pageViewModel.currentPage().PageTestDeviceID);
    itemPropertyStr = null;
}

function updatePage() {
    lastAction = "updPage";
    _api("GetIntObj", "Page", "PageUpd", {
        PageID: pageViewModel.currentPage().PageID,
        PageName: pageViewModel.currentPage().PageName,
        PageDescr: pageViewModel.currentPage().PageDescr,
        PageDeviceModelID: pageViewModel.currentPage().PageDeviceModelID,
        PageDeviceTypeID: pageViewModel.currentPage().PageDeviceTypeID,
        PageDeviceID: pageViewModel.currentPage().PageDeviceID,
        PageTestDeviceID: $('#ddlTestDeviceID')[0].value,
        PageScrollX: $('#ddlScrollX')[0].value,
        PageScrollY: $('#ddlScrollY')[0].value,
        PageLayout: $('#ddlLayout')[0].value,
        PageGetParent: $('#chkGetParent').prop("checked")
    }, itemUpd, null, true);
    renderPage(false, pageViewModel.currentPage().PageTestDeviceID);
}

function updateScrolls() {
    if (pageViewModel.currentPage().PageLocationID > 0)
        return;

    scrollX = $('#ddlScrollX')[0].value;
    scrollY = $('#ddlScrollY')[0].value;
    scrollX = scrollX == 1 ? 'Scroll' : (scrollX == 2 ? 'auto' : 'hidden');
    scrollY = scrollY == 1 ? 'Scroll' : (scrollY == 2 ? 'auto' : 'hidden');
    $('#divPageRoot').css('overflowX', scrollX);
    $('#divPageRoot').css('overflowY', scrollY);
}

function pinPropWindow() {
    if (dragInProgress) return;
    if ($("#divProperty")[0].style.visibility == "visible") {
        $("#divProperty")[0].style.visibility = "collapse";
        $("#propWindow")[0].style.height = "2.5vw";
        $("#imgPropPin").attr('src', 'img/pinOff.png');
    }
    else {
        $("#divProperty")[0].style.visibility = "visible";
        $("#propWindow")[0].style.height = "";
        $("#imgPropPin").attr('src', 'img/pinOn.png');
    }
}

function pinMenuWindow() {
    if (dragInProgress) return;
    if ($("#divMenu")[0].style.visibility == "visible") {
        $("#divMenu")[0].style.visibility = "collapse";
        $("#menuWindow")[0].style.height = "2.5vw";
        $("#imgMenuPin").attr('src', 'img/pinOff.png');
    }
    else {
        $("#divMenu")[0].style.visibility = "visible";
        $("#menuWindow")[0].style.height = "";
        $("#imgMenuPin").attr('src', 'img/pinOn.png');
    }
}

function updateLayout() {

    if (pageViewModel.currentPage().PageLocationID > 0)
        return;

    $('#tdMainLeft')[0].style.backgroundColor = "#1b1b1b";
    $('#tdMainRight')[0].style.backgroundColor = "#1b1b1b";

    if ($('#ddlLayout')[0].value == 1) {
        $('#tdMainContent').attr("colspan", 1);
        $('#tdMainLeft')[0].style.display = "block";
        $('#tdMainRight')[0].style.display = "block";
    }
    else if ($('#ddlLayout')[0].value == 2) {
        $('#tdMainContent').attr("colspan", 2);
        $('#tdMainLeft')[0].style.display = "block";
        $('#tdMainRight')[0].style.display = "none";
    }
    else if ($('#ddlLayout')[0].value == 3) {
        $('#tdMainContent').attr("colspan", 2);
        $('#tdMainLeft')[0].style.display = "none";
        $('#tdMainRight')[0].style.display = "block";
    }
    else if ($('#ddlLayout')[0].value == 4) {
        $('#tdMainContent').attr("colspan", 3);
        $('#tdMainLeft')[0].style.display = "none";
        $('#tdMainRight')[0].style.display = "none";
    }
}

$(document).on('change', "#ddlTestDeviceID, #ddlScrollX, #ddlScrollY, #ddlLayout, #chkGetParent", function (e) {
    if (!e.originalEvent)
        return; // not changed by user
    updatePage();
    updateScrolls();
    updateLayout();
});

$(document).on('change', "#ddlPageItem", function (e) {
    if (!e.originalEvent)
        return; // not changed by user
    pageItemID = pageViewModel.selectedItemID()
    selectItem();
});

$(document).on('change', "[name=ddlDevOrTag]", function (e) {
    if (!e.originalEvent)
        return; // not changed by user

    if ($(this)[0].value == -1) {
        pageViewModel.showTag(true);
        loadingDetails = true;
    }
    else if ($(this)[0].value == -2) {
        pageViewModel.showTag(false);
        loadingDetails = true;
    }
    setTimeout(function () { loadingDetails = false; }, 1000);
});

$(document).on('change', "#tblProperty", function (e) {

    if (!e.originalEvent || e.originalEvent.target.id == "ddlPageItem")
        return; // not changed by user

    if (!loadingDetails && (!lastChange || (new Date()) - lastChange > 600)) {
        updateAttribs();
        lastChange = new Date();
    }
});

function hideExpr() {
    $('#divExpr')[0].style.visibility = "collapse";
}

function hideAttribs() {
    $('#divAttribs')[0].style.visibility = "collapse";
}

function confirmExpr() {
    var itemProperty = JSON.parse(jsonBindingStringify(pageViewModel.itemProperty()));
    itemProperty[pageViewModel.selectedPropIndex()].proprExprList = JSON.parse(jsonBindingStringify(pageViewModel.selectedExpr()));
    itemPropertyStr = jsonBindingStringify(itemProperty);

    updateAttribs();
    $('#divExpr')[0].style.visibility = "collapse";
}

function emptyExpr() {
    var self = this;
    self.typeID = ko.observable(null);
    self.deviceID = ko.observable(null);
    self.tagID = ko.observable(null);
    self.attribID = ko.observable(null);
    self.stateID = ko.observable(null);
    self.propValue = ko.observable(null);
    self.valMin = ko.observable(null);
    self.valMax = ko.observable(null);
    return self;
}

function addExpr() {
    if (pageViewModel.selectedExpr() == null)
        pageViewModel.selectedExpr([]);

    pageViewModel.selectedExpr.push(new emptyExpr());
    setTimeout(function () {
        $(".colorInput").spectrum({ showInput: true, preferredFormat: "hex" });
    }, 100);
}

function emptyAttrib() {
    var self = this;
    self.attribID = ko.observable(null);
    return self;
}

function confirmAttrib() {
    var itemProperty = JSON.parse(jsonBindingStringify(pageViewModel.itemProperty()));
    itemProperty[pageViewModel.selectedAttribsIndex()].propValue = JSON.parse(jsonBindingStringify(pageViewModel.selectedAttribs()));
    itemPropertyStr = jsonBindingStringify(itemProperty);

    updateAttribs();
    $('#divAttribs')[0].style.visibility = "collapse";
}

$(document).on('change', "#tblExpr", function (e) {
    if (!e.originalEvent)
        return; // not changed by user

    setTimeout(function () {
        $(".colorInput").spectrum({ showInput: true, preferredFormat: "hex" });
    }, 100);
});

function addAttrib() {
    if (pageViewModel.selectedAttribs() == null)
        pageViewModel.selectedAttribs([]);
    pageViewModel.selectedAttribs.push(new emptyAttrib());
}

function onMousePos(e) {
    offset = $(this).offset();
    setPosX = e.pageX - offset.left | 0;
    setPosY = e.pageY - offset.top | 0;
    parentWidth = $(this)[0].clientWidth;
    parentHeight = $(this)[0].clientHeight;
    setPosXPerc = ((100 / parentWidth) * setPosX).toFixed(2);
    setPosYPerc = ((100 / parentHeight) * setPosY).toFixed(2);
    itemID = setPosItem;

    if ($("#" + setPosItem)[0].className.indexOf("mrkPage") > -1)
        itemID = "marker" + setPosItem;

    if (setPosMode == 1) {
        $("#" + itemID).css({ top: setPosYPerc + "%", left: setPosXPerc + "%", transform: "translate(-" + setPosXPerc + "%, -" + setPosYPerc + "%)" });
        $("#ddlPropX")[0].value = setPosXPerc + "%";
        $("#ddlPropY")[0].value = setPosYPerc + "%";
    }
    else {
        $("#" + itemID).css({ top: setPosY + "px", left: setPosX + "px", transform: "translate(-" + setPosX + ", -" + setPosY + ")" });
        $("#ddlPropX")[0].value = setPosX + "px";
        $("#ddlPropY")[0].value = setPosY + "px";
    }
}

function getStatusAttrib(result) {
    result.push.apply(result, _parentAttribs);
    result.sort(function (a, b) {
        var A = a.DeviceName.toLowerCase(), B = b.DeviceName.toLowerCase();
        if (A < B) return -1
        if (A > B) return 1
        return 0;
    });
    _deviceStatus = result;
    _deviceStatusDevice = arrayObjDistinct(result, function (x) { return x.DeviceID; })
    _deviceStatusDeviceType = arrayObjDistinct(result, function (x) { return x.DeviceTypeID; })
    _deviceStatusDevice.unshift({ DeviceID: -3, DeviceName: '<CORRENTE>' })
    _attribs = arrayObjDistinct(result.filter(function (x) { return x.MultiAttribID > 0 }), function (x) { return x.AttribID; });
    pageViewModel.deviceStatusDevice(_deviceStatusDevice);
    pageViewModel.deviceStatus(_deviceStatus);
    pageViewModel.deviceStatusDeviceType(_deviceStatusDeviceType);
    pageViewModel.attribs(_attribs);
    updateGauges();
}

function getParentStatusAttrib(result) {
    var sameTypeDevs = result.filter(function (x) {
        return x.DeviceTypeID == _device.DeviceModelDeviceTypeID
    });

    sameTypeDevs = arrayObjDistinct(sameTypeDevs, function (x) { return x.DeviceID; });
    sameTypeDevs = sameTypeDevs.map(function (s) { return s.DeviceID; });

    // exclude attribs of same kind of device and first level children (should be all children)
    _parentAttribs = result.filter(function (attrib) {
        return sameTypeDevs.indexOf(attrib.DeviceID) == -1 &&
                sameTypeDevs.indexOf(attrib.DeviceParentID) == -1;
    });
}

function getStatus(result) {
    result.push.apply(result, _parentStatus);
    _status = result;
    pageViewModel.statusMarkers(_status);
    updateStatusMarkers();
    redrawPagePopover();
}
var _parentStatus = null;
function getParentStatus(result) {
    var status = result.filter(function (x) {
        return x.DeviceTypeID != _device.DeviceModelDeviceTypeID
    });
    _parentStatus = status;
}

function getStatusHistory(result) {
    pageViewModel.statusHistory(result);
}

function updateStatus() {
    if ((!pageViewModel.currentPage().PageTestDeviceID &&
          !pageViewModel.currentPage().PageLocationID)
        || pageViewModel.device().length == 0)
        return;

    if (pageViewModel.currentPage().PageGetParent) {
        _deviceParentID = pageViewModel.device().filter(function (x) {
            return x.DeviceID === pageViewModel.currentPage().PageTestDeviceID
        })[0].DeviceParentID;

        _api("GetListObj", "Status", "StatusAttribGet", {
            DeviceID: _deviceParentID,
            GetChildren: true,
            HideArea: true,
            HidePML: true
        }, getParentStatusAttrib, null, true);

        _api("GetListObj", "Status", "StatusDeviceGet", {
            DeviceID: _deviceParentID,
            GetChildren: true,
            HideArea: true,
            HidePML: true
        }, getParentStatus, null, true);
    }
    _api("GetListObj", "Status", "StatusAttribGet", {
        DeviceID: pageViewModel.currentPage().PageTestDeviceID,
        LocationID: pageViewModel.currentPage().PageLocationID,
        GetChildren: true,
        HideArea: true,
        HidePML: true
    }, getStatusAttrib);

    _api("GetListObj", "Status", "StatusDeviceGet", {
        DeviceID: pageViewModel.currentPage().PageTestDeviceID,
        GetChildren: true,
        HideArea: true,
        HidePML: true
    }, getStatus);

    $(document).ajaxStop(function () {
        $(this).unbind("ajaxStop");
        updateStatusHistory();
        resizeImgPanels();
        resizeLabelFonts();
    });
}

function updateStatusHistory() {
    var devID;

    if ((evtDeviceID > 0 || evtTagID > 0) && evtAttribs && evtAttribs.length > 0) {
        if (evtTagID > 0)
            devID = pageViewModel.deviceStatusTag().filter(function (x) { return x.TagID === evtTagID })[0].DeviceID;
        else
            devID = evtDeviceID;

        _api("GetListObj", "Status", "StatusHistoryGet", {
            DeviceID: devID,
            GetChildren: evtChild,
            HideArea: true,
            HidePML: true,
            MaxPriorityID: statePriorityInfo,
            MaxRows: evtMaxRows,
            AttribList: evtAttribs.map(function (s) { return s.attribID; }).toString(),
            Tenants: [_vars.TenantID]
        }, getStatusHistory);
    }
}

function initPage() {
    pageViewModel = new PageViewModel(false);
    ko.applyBindings({ page: pageViewModel }, $("#divProperty")[0]);
    ko.applyBindings({ page: pageViewModel }, $("#tblMenu")[0]);
    ko.applyBindings({ page: pageViewModel }, $("#divExpr")[0]);
    ko.applyBindings({ page: pageViewModel }, $("#divAttribs")[0]);
    ko.applyBindings({ page: pageViewModel }, $("#divPageRoot")[0]);
    getData();
    // _addSiteStatusChangedListener(updateStatus);
}

$(document).ready(function () {
    pageID = getParam("id");
    initPage();
    //RDD
    $('#tdMainRight').hide();
});
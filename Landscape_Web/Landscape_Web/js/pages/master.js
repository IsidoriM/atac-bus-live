var _menuInitDone = 0;
var _siteFullScreenClick = false;
var _siteViews;
var _tenantImg;
var _viewServerTime = true;
var _zoomable = null;
var _page_Security_Special = ["EditPage.aspx", "DevicePage.aspx"];

if (document.location.href.indexOf("Login.aspx") == -1)
    $.holdReady(true);

window.onerror = function (error, url, line) {
    // !!!!! attivare per debug su dispositivi mobile !!!!!!
    //alert("Err: " + error + "\n\nurl: " + url + "   line:" + line);
};

(function (global) {

    if (typeof (global) === "undefined") {
        throw new Error("window is undefined");
    }

    var _hash = "!";
    var noBackPlease = function () {
        global.location.href += "#";

        // making sure we have the fruit available for juice....
        // 50 milliseconds for just once do not cost much (^__^)
        global.setTimeout(function () {
            global.location.href += "!";
        }, 50);
    };

    // Earlier we had setInerval here....
    global.onhashchange = function () {
        if (global.location.hash !== _hash) {
            global.location.hash = _hash;
        }
    };

    global.onload = function () {

        //disattivo il back del browser se la pagina precedente è quella di logout
        if (document.referrer.indexOf('Login.aspx') == -1)
            return;

        noBackPlease();

        // disables backspace on page except on input fields and textarea..
        document.body.onkeydown = function (e) {
            var elm = e.target.nodeName.toLowerCase();
            if (e.which === 8 && (elm !== 'input' && elm !== 'textarea')) {
                e.preventDefault();
            }
            // stopping event bubbling up the DOM tree..
            e.stopPropagation();
        };

    };

})(window);

//RDD
function hideContentInfo() { }
function showContentInfo() { }

//function hideContentInfo() {
//    $('#trMainContentInfo')[0].style.height = "0";
//    $('#trMainContentInfo')[0].style.borderTop = "0";
//    $('#trMainContentInfo')[0].style.visibility = "collapse"; // for IE only
//}

//function showContentInfo() {
//    $('#trMainContentInfo')[0].style.height = "auto";
//    $('#trMainContentInfo')[0].style.borderTop = "1px solid #454545";
//    $('#trMainContentInfo')[0].style.visibility = "visible"; // for IE only
//}

function goHome() {
    _apiSetCurrentSiteInfo(null);
    _setCurrentSiteID(-1);
    window.location.href = "./";
}

//6 Feb 2019 - Add Load left Menu
function loadSidebarMenu() {

    const detail = 'VIEW_LINK';

    var lAlarms = checkPermitted('Alarms.aspx', detail); //  menuAuth(menuLinkAlarms);
    var lAlarmsLog = checkPermitted('AlarmsLog.aspx', detail); //   menuAuth(menuLinkAlarmsLog);
    var lTiket = checkPermitted('Ticket.aspx', detail); // menuAuth(menuLinkTiket);
    var lStats =  checkPermitted('Stats.aspx', detail); // menuAuth(menuLinkStats);
    var lStatsVal =  checkPermitted('StatsValue.aspx', detail); // menuAuth(menuLinkStatsValue);
    //var lUserLog = checkPermitted('LogOperator.aspx', detail); // menuAuth(menuLinkUserLog); 
    var lLog = checkPermitted('AccessControlHistoryLog.aspx', detail); // menuAuth(menuLinkUserLog); 
    var lAsset = checkPermitted('Asset.aspx', detail); // menuAuth(menuLinkAsset);
    var lDash = checkPermitted('Dashboard.aspx', detail); 
    var lStatsCount = checkPermitted('StatsCount.aspx', detail); // menuAuth(menuLinkStatsCount);
    var lSked = checkPermitted('Sked.aspx', detail) || checkPermitted('SkedJob.aspx', detail); // menuAuth(menuLinkSked);

    var lCfSys = checkPermittedSystemMenu(); // menuAuth(menuLinkConfSys);
    var lCfAnag = checkPermittedAnagraphicMenu(); // menuAuth(menuLinkConfAnag);
    var lAccessControl = checkPermittedAccessControlMenu(); // menuAuth(menuLinkAccessControl) && !psimMode;
    var lNotify = checkPermittedNotifyMenu(); // (menuLinkNotify);


    strMenuConfig = (lDash ? "<li><a href='Dashboard.aspx'><i class='fa fa-dashboard'></i> <span>§§MENU/DASH</span></a></li>" : "") +
                    (lAlarms || lAlarmsLog ? "<li class='treeview'><a href='#'><i class='fa fa-bullhorn'></i><span>§§MENU/ALARMS</span></a>" +
                        "<ul class='treeview-menu'>" +
                            (lAlarms ? "<li><a href='Alarms.aspx'><i class='fa fa-archive'></i>§§MENU/CURRENT</a></li>" : "") +
                            (lAlarmsLog ? "<li><a href='AlarmsLog.aspx'><i class='fa fa-archive'></i>§§MENU/ARCHIVE</a></li>" : "") +
                        "</ul>" +
                    "</li>" : "") +
                    //(lTiket ? "<li><a href='Ticket.aspx?status=open'><i class='fa fa-ticket'></i> <span>§§MENU/TICKET</span></a></li>" : "") +
        (lStats || lStatsVal || lLog ? "<li class='treeview'><a href='#'><i class='fa fa-th'></i> <span>§§MENU/REPORT</span></a>" +
                        "<ul class='treeview-menu'>" +
                            //(lStatsCount ? "<li><a href='StatsCount.aspx'><i class='fa fa-industry'></i> <span>§§MENU/STATS_COUNT</span></a></li>" : "") +
                            (lStats ? "<li><a href='Stats.aspx'><i class='fa fa-table'></i> <span>§§MENU/STATS</span></a></li>" : "") +
                            (lStatsVal ? "<li><a href='StatsValue.aspx'><i class='fa fa-thermometer-quarter'></i><span>§§MENU/STATS_SENS</span></a></li>" : "") +
                           // (lUserLog ? "<li><a href='LogOperator.aspx'><i class='fa fa-users'></i><span>§§MENU/STATS_USER</span></a></li>" : "") +
        (lLog ? "<li><a href='AccessControlHistoryLog.aspx'><i class='fa fa-list-alt'></i><span>§§MENU/LOG_PAGE</span></a></li>" : "") +

                            //(lUserLog ? "<li><a href='UserLog.aspx'><i class='fa fa-users'></i><span>§§MENU/STATS_USER</span></a></li>" : "") +
                        "</ul>" +
                        "</li>" : "") +
                    (lCfSys || lCfAnag || lAsset  ? "<li class='treeview'><a href='#'><i class='fa fa-briefcase'></i> <span>§§MENU/MANAG</span></a>" +
                        "<ul class='treeview-menu'>" +
                            (lCfSys ? "<li><a href='ConfigMainSystem.aspx'><i class='fa fa-desktop'></i> <span>§§MENU/SYS</span></a></li>" : "") +
                            (lCfAnag ? "<li><a href='ConfigMainAnag.aspx'><i class='fa fa-archive'></i> <span>§§MENU/REG</span></a></li>" : "") +
                            (lAsset ? "<li><a href='Asset.aspx'><i class='fa fa-plug'></i> <span>§§MENU/ASSET</span></a></li>" : "") +
                        "</ul>" +
                    "</li>" : "") +
                    (lNotify ? "<li><a href='ConfigNotifyMenu.aspx'><i class='fa fa-envelope-o'></i> <span>§§MENU/NOTIFY</span></a></li>" : "") +
                    (lAccessControl ? "<li><a href='AccessControl.aspx'><i class='fa fa-id-badge'></i> <span>§§MENU/AC</span></a></li>" : "");

    $('#sidebar-menu .sidebar-menu').prepend(strMenuConfig);

    if($.cookie("multicastStreaming") == "True")
        $('#sidebar-menu .sidebar-menu').append(
            "<li class='treeview'><a href='#'><i class='fa fa-video-camera'></i><span>STREAMING</span></a>" +
                "<ul class='treeview-menu' style='z-index:99999'>" +
                    "<li><a href='#' id='link-show-views'><i class='fa fa-th'></i> <span>Viste</span></a></li>" +
                    "<li><a href='#' id='link-show-patrol'><i class='fa fa-play'></i> <span>Ronde</span></a></li>" +
                "</ul>" +
            "</li>");

    $('#sidebar-menu .sidebar-menu').append(
        '<li>' +
            '<a href="#" id="link-embedded-technological-tree">' +
                '<i class="fa fa-sitemap fa-rotate-270"></i>' +
                '<span>§§MENU/TREE</span>'+
            '</a>' +
        '</li>');
}

function updateSiteInfo() {
    var siteInfo;
    const detail = 'VIEW_LINK';

    if (!_vars || !_siteInfo)
        return;

    var lAlarms = checkPermitted('Alarms.aspx', detail); // menuAuth(menuLinkAlarms);
    var lAlarmsLog = checkPermitted('AlarmsLog.aspx', detail); //menuAuth(menuLinkAlarmsLog);
    var lTiket = checkPermitted('Ticket.aspx', detail); //menuAuth(menuLinkTiket);
    var lStats = checkPermitted('Stats.aspx', detail); //menuAuth(menuLinkStats);
    var lStatsVal = checkPermitted('StatsValue.aspx', detail); //menuAuth(menuLinkStatsValue);
    var lUserLog = checkPermitted('LogOperator.aspx', detail); //menuAuth(menuLinkUserLog);
    var lCfSys = checkPermitted('ConfigMainSystem.aspx', detail); //menuAuth(menuLinkConfSys);
    var lCfAnag = checkPermitted('ConfigMainAnag.aspx', detail); //menuAuth(menuLinkConfAnag);
    var lAsset = checkPermitted('Asset.aspx', detail); // menuAuth(menuLinkAsset);
    var lSked = checkPermitted('Sked.aspx', detail); //menuAuth(menuLinkSked);
    var lAccessControl = checkPermitted('AccessControl.aspx', detail); //menuAuth(menuLinkAccessControl) && !psimMode;
    var lStatsCount = checkPermitted('StatsCount.aspx', detail); //menuAuth(menuLinkStatsCount);
    updateHeader();
    if (_siteInfo != undefined) {
        if (_menuInitDone != (_siteInfo ? 1 : 2)) {
            strMenuConfig =
                (lAlarms || lAlarmsLog ? "<li class='has-sub'><a href='#'><span>§§MENU/ALARMS</span></a>" +
                    "<ul>" +
                        (lAlarms ? "<li><a href='Alarms.aspx'><span>§§MENU/CURRENT</span></a></li>" : "") +
                        (lAlarmsLog ? "<li><a href='AlarmsLog.aspx'><span>§§MENU/ARCHIVE</span></a></li>" : "") +
                    "</ul>" +
                "</li>" : "") +
                (lTiket ? "<li><a href='Ticket.aspx'><span>§§MENU/TICKET</span></a></li>" : "") +
                (lStats || lUserLog ? "<li class='has-sub'><a href='#'><span>§§MENU/REPORT</span></a>" +
                    "<ul>" +
                        (lStatsCount ? "<li><a href='StatsCount.aspx'><span>§§MENU/STATS_COUNT</span></a></li>" : "") +
                        (lStats ? "<li><a href='Stats.aspx'><span>§§MENU/STATS</span></a></li>" : "") +
                        (lStatsVal ? "<li><a href='StatsValue.aspx'><span>§§MENU/STATS_SENS</span></a></li>" : "") +
                        (lUserLog ? "<li><a href='LogOperator.aspx'><span>§§MENU/STATS_USER</span></a></li>" : "") +
                        //(lUserLog ? "<li><a href='UserLog.aspx'><span>§§MENU/STATS_USER</span></a></li>" : "") +
                    "</ul>" +
                "</li>" : "") +
                (lCfSys || lCfAnag || lAsset  ? "<li class='has-sub'><a href='#'><span>§§MENU/MANAG</span></a>" +
                    "<ul>" +
                        (lCfSys ? "<li><a href='ConfigMainSystem.aspx'><span>§§MENU/SYS</span></a></li>" : "") +
                        (lCfAnag ? "<li><a href='ConfigMainAnag.aspx'><span>§§MENU/REG</span></a></li>" : "") +
                        (lAsset ? "<li><a href='Asset.aspx'><span>§§MENU/ASSET</span></a></li>" : "") +
                    "</ul>" +
                "</li>" : "")+
                (lAccessControl ? "<li class='treeview'><a href='AccessControl.aspx'><span>§§MENU/AC</span></a></li>" : "");


            strMenu = "<div class='imgHome' onclick='goHome();'>&nbsp;</div>" +
                        "<div id='cssmenu'>" +
                            "<ul>" +
                                "<li class='active'><a href='./'><span>" + _siteInfo.SiteName + "</span></a></li>" +
                                strMenuConfig +
                            "</ul>" +
                        "</div>";

            //RDD
            //if (typeof setInfoBar != undefined)
            //    setInfoBar(0, strMenu, siteInfo.Devices,
            //               siteInfo.Sensors, siteInfo.Areas,
            //               siteInfo.Alarms, 0, false, siteInfo.MaxStatePriorityColorBg);

            _menuInitDone = _siteInfo ? 1 : 2;
        }
        else {
            //RDD
            //   if (typeof setInfoBar != undefined)
            //      setInfoBar(0, strMenu, siteInfo.Devices,
            //                siteInfo.Sensors, siteInfo.Areas,
            //                siteInfo.Alarms, 0, true, siteInfo.MaxStatePriorityColorBg);
        }
    }
    else {
        strMenuConfig = (lCfSys || lCfAnag ? "<li class='has-sub'><a href='#'><span>§§MENU/MANAG</span></a>" +
                                                "<ul>" +
                                                    (lCfSys ? "<li><a href='ConfigMainSystem.aspx'><span>§§MENU/SYS</span></a></li>" : "") +
                                                    (lCfAnag ? "<li><a href='ConfigMainAnag.aspx'><span>§§MENU/REG</span></a></li>" : "") +
                                                "</ul>" +
                                            "</li>" : "");

        strMenu = "<div class='imgHome' onclick='goHome();'>&nbsp;</div>" +
                        "<div id='cssmenu'>" +
                        "<ul>" +
                            "<li class='active'><a href='/'><span></span></a></li>" +
                            strMenuConfig
                        "</ul>" +
                    "</div>"
        //RDD
        //setInfoBar(0, strMenu, siteInfo.Devices,
        //                   siteInfo.Sensors, siteInfo.Areas,
        //                   siteInfo.Alarms, 0, false, siteInfo.MaxStatePriorityColorBg);
    }

    if ($("#divMap")[0] == null)
        return;

    //if (_siteInfo != undefined && _icons && _icons[siteInfo.SiteImgIconID] != undefined) {
    //    iconImg = "data:image;base64," + _icons[siteInfo.SiteImgIconID].IconImg;

    //    //$("#divMap").remove();

    //    $("#divSiteSplash")[0].innerHTML = "<table border='0' style='height:100%;width:100%;'>" +
    //        "<tr>" +
    //        "<td class='LabelBig' style='text-align:center'><div class='fadeIn' style='height:35%; background-size: auto 100%; background-image:url(\"" + iconImg + "\"')></div>" + _siteInfo.SiteDescr + "</td>" +
    //        "</tr>" +
    //        "</table>";
    //    $("#divSiteSplash")[0].style.display = "block";
    //}
}

function siteFullScreen() {
    _siteFullScreenClick = true;
    screenfull.toggle();
}

function pageBack() {
    if (window.location.href.indexOf(".aspx") == -1)
        goHome();
    else
        window.history.back();
}

function addBackButton() {

    setTimeout(function () {
        if (_currentSiteID() == -1)
            return;

        if (history.length > 1 &&
            document.referrer.indexOf('Login.aspx') == -1 &&
            document.location.href.indexOf('.aspx') > -1) {
            var item = $('#tdMainLogo');
            var back = "<div id='btnHistoryBack' style='left:60px;top:0px;position:absolute;'>" +
                "<a title='§§MENU/BACK' href='javascript:pageBack();' style='color:white;'><i class='fa fa-angle-left fa-2x'></i></a> " +
                "</div>";
            $(item).prepend(back);
        }
    }, 1000);
}

function addBlobIcons() {
    var url;
    for (var key in _icons) {
        if (_icons[key].IconImg != null) {
            url = b64ToBlobUrl(_icons[key].IconImg);
            _icons[key].blobUrl = url;
        }
    }
}

function iconsGet(result) {
    if (result != -1) {
        sessionStorage.icons = JSON.stringify(result);
        _icons = result;
        $.holdReady(false);
    }
}

function selectViewClose() {
    $("#selectView").hide();
    try { $('.tooltipstered').tooltipster('close'); } catch (e) { }
}

function viewSelGet(result) {
    _siteViews = result;
}

function selViewGet() {
    _api("GetList", "View", "ViewGet", "0/0/0/NULL/1", viewSelGet);
}

function onBtnViewClick(viewID, isPatrol, patrolTime) {
    selectViewClose();

    if (isPatrol) {
        startStreaming(0, 0, viewID - 100000, patrolTime, true);
    }
    else {
        startStreaming(0, viewID);
    }
}

function startLiteStreaming(deviceID, title = "") {
    _camViewCount++;
    _camViewActiveCount++;
    _selectedCamDeviceID = deviceID;
    _camAlarmTitle = title;
    $('#divCamWindowContainer').
        append($("<div id='divContainerCamView" + _camViewCount + "'/>").
            load("controls/cameraViewMini.html?" + $.cookie("Version")));
}

function onBtnViewConfigClick(viewID, isPatrol) {
    selectViewClose();

    if (isPatrol)
        window.open("ConfigPatrol.aspx?" + "id=" + (viewID - 100000), "_blank");
    else
        window.open("ConfigView.aspx?" + "id=" + viewID, "_blank");
}

function tooltipViewContent(viewID, patrolTime) {
    var content = ""; 
    var isPatrol = viewID > 100000;

    content =   '<table style="position: relative;"><tr>' +
                    '<td class="tlt_btn_td" style="cursor:pointer"><a class="btn btn-default" onclick="onBtnViewClick(' + viewID + ',' + isPatrol + ', ' + patrolTime + '); "><i class="fa fa-video-camera fa-lg"></i></a></td>' +
                    '<td class="tlt_btn_td" style="cursor:pointer"><a class="btn btn-default" onclick="onBtnViewConfigClick(' + viewID + ',' + isPatrol + '); "><i class="fa fa-cog"></i></a></td>' +
                '</tr></table>';

    return content;
}

function addTooltipView() {
    try { $("div.viewItem.tooltipstered").tooltipster('destroy'); }
    catch (e) { }

    $('.viewItem').tooltipster({
        trigger: 'click',
        position: 'bottom',
        contentAsHTML: true,
        interactive: true,
        theme: ['tooltipster-default', 'tooltipster-default-customized']
    });

    $('.viewItem').each(function () {
        $(this).tooltipster('content', tooltipViewContent($(this).data("viewid"), $(this).data("patroltime")));
    });
}

function selViewInit() {

    var viewModel = function () {
        this.views = ko.observableArray();
        this.selViewID = ko.observable();
        this.isPatrol = null;
    };

    _selViewViewModel = new viewModel();

    var $select2 = $('#ddlSelectView').selectize({
        closeAfterSelect: false,
        valueField: 'ViewID',
        labelField: 'ViewName',
        searchField: 'ViewName',
        options: [],
        render: {
            option: function (item, escape) {
                return "<div class='viewItem' data-patroltime='" + item.PatrolTime + "' data-viewid='" + item.ViewID + "' style='display:inline-block'>" +
                            "<div class='viewItemChild' style='/*background-color:cyan;*/ text-align:center'>" +
                            (
                                !item.IsPatrol ?
                                    "<img style='width: 2.3vw' class='viewItemImg' src='data:image;base64," + item.ViewLayoutThumb + "' />" :
                                    "<img style='width: 2.3vw' class='viewItemImg' src='img/patrol.png' />"
                            ) +
                            "<div class='viewItemName' style='font-size:0.6vw; color:lightgray'>" + item.ViewName + "</div>" +
                            "</div>" +
                        "</div>";
            }
        }
    });
    var selectize = $select2[0].selectize;

    selectize.on('blur', function (value, item) {
        selectViewClose();
    });
    
    selectize.on('dropdown_open', function (value, item) {
        addTooltipView();
    });

    selectize.on('type', function (value, item) {
        addTooltipView();
    });

    selectize.on('change', function (value, item) {
        addTooltipView();
    });

    selectize.on('item_add', function (value, item) {
        setTimeout(function () {
            $(item).parent().parent().find(".selected.active").tooltipster('show'); 
        }, 100);

        try { $('.tooltipstered').tooltipster('close'); } catch (e) { }
    });

    ko.applyBindings(_selViewViewModel, $("#selectView")[0]);
    selViewGet();
}

function selectViewShow(x, y, isPatrol) {
    var filterViews;
    var selView = $("#selectView");
    _selViewSelecting = true;
    _selViewViewModel.selViewID(null);
    _selViewViewModel.isPatrol = isPatrol;
    _selViewSelecting = false;

    if (typeof (isPatrol) == "undefined")
        filterViews = _siteViews;
    else
        filterViews = _siteViews.filter(function (x) {
            return x.IsPatrol == isPatrol
        });

    var $select = $("#ddlSelectView").selectize();
    var selectize = $select[0].selectize;   
    selectize.clearOptions();
    selectize.focus();

    $(selView).css('left', ((x | 0) + 100) + 'px');
    $(selView).css('top', ((y | 0) - 4) + 'px');
    $(selView).show();

    _selViewViewModel.views(null);
    _selViewViewModel.views(filterViews);
}

$(document).on('click', "#link-show-views", function (e) {
    if ($('#selectView').is(":visible")) {
        selectViewClose();
        return;
    }
    var lnk = $(this).offset();
    selectViewShow(lnk.left, lnk.top, false);
});

$(document).on('click', "#link-show-patrol", function (e) {
    if ($('#selectView').is(":visible")) {
        selectViewClose();
        return;
    }
    var lnk = $(this).offset();
    selectViewShow(lnk.left, lnk.top, true);
});
 

$(document).on('click', "#link-about", function (e) {

    $.get('Version.xml', function (data) {
        var parser = new DOMParser();
        xmlDoc = parser.parseFromString(data, "text/xml");

        var date, number, info;
        var name = $(xmlDoc).find("name")[0].textContent;
        var version = $(xmlDoc).find("version")[0].textContent;
        var implementation = $(xmlDoc).find("implementation")[0].textContent;
        var customer = $(xmlDoc).find("customer")[0].textContent;
        var currentRelease = $(xmlDoc).find("current-release")[0].textContent;
        var year = $(xmlDoc).find("year")[0].textContent;
        var developer = $(xmlDoc).find("developer")[0].textContent;
        var changelog = $(xmlDoc).find("release");

        var htmlDlg =   '<img style="margin-left:auto; margin-right:auto; display:block; width:20%" src="img/landscapeLogo.png"/><br/>' +
                        '<table style="width:100%" cellspacing="0" border="0">' +
                            '<tr><td style="text-align:center;font-weight:bold">' + name + ' ' + version + '</td></tr>' +
                            '<tr><td style="text-align:center"><i>' + implementation + '</i></td></tr>' +
                            '<tr><td style="text-align:center">' + customer + '</td></tr>' +
                            '<tr><td style="text-align:center">Version ' + currentRelease + '</td></tr>' +
                            '<tr><td style="text-align:center">&copy; ' + year + ' ' + developer + '</td></tr>' +
                        '</table>';

        var tbllog =   '';

        $.each(changelog, function (index, release) {
            date = $(release).find("release-date")[0].textContent.trim();
            number = $(release).find("release-number")[0].textContent.trim();
            info = $(release).find("release-info")[0].textContent.trim();

            tbllog +=   '<tr><td style="width:10%;text-align:center;vertical-align: top">' + number + '</td>' +
                        '<td style="width:20%;text-align:center;vertical-align: top">' + date + '</td>' +
                        '<td style="vertical-align: top">' + info + '</td></tr>';
        });

        tbllog = '<div style="overflow-y:auto; height:20vh; font-size:0.7vw">' +
                  '<table style="width:100%;border-spacing:1vw;border-collapse:unset" border="0">' +
                    tbllog +
                '</table></div>';

        htmlDlg = htmlDlg + '<br/><p style="text-align:center">Changelog<br/></p>' + tbllog;

        var dialog = bootbox.dialog({
            title: 'ABOUT',
            message: htmlDlg,
            //size: 'large',
            buttons: {
                ok: {
                    className: 'btn-primary',
                    callback: function () {
                    }
                }
            }
        });
      

    }, 'text');

});




function initMasterPage() {
    if (!sessionStorage.icons)
        _getIcons(iconsGet);
    else {
        _icons = JSON.parse(sessionStorage.icons);
        addBlobIcons();
        $.holdReady(false);
    }
  
}


//RDD cambio tenant
function changeTenant(tenantID) {
    $.cookie("activeTenantID", tenantID);

    // mod temporanea
    let rf = document.getElementById('liTenants_' + tenantID);
    rf.style.backgroundColor = 'black';

    _apiSetCurrentTenant(tenantID, changeTenantSuccess);
}

function changeTenantSuccess(result) {
    return;
   /*
    if (result == -1)
        return;
    tenantChangedRedirect();

   */
}

function tenantChangedRedirect() {
    var url = window.location.href;
     //se mi trovo su un'ubicazione o su una pagina dispositivo torno alla home
    if (url.indexOf("ViewLocation.aspx") != -1 || url.indexOf("DevicePage.aspx") != -1)
        window.location.href = "./";
    else
        location.reload(); // altrimenti aggiorno la pagina
}


$(document).ready(function () {

   // if (window.location.href.indexOf("Login.aspx")  == -1)
   //     $("#imgPsimAcs").attr("src", psimMode ? "img/X_PSIM.png" : "img/X_ACS.png");

    if ($.cookie("defaultLocationID") > 0 || getParam("locId") > 0)
        $('#liMenuLock').show();

    $('#divSiteInfo').append($('<div/>').load('controls/infoBar.html?' + $.cookie("Version"), function () {
        _addSiteStatusChangedListener(updateSiteInfo);
        //console.log(_vars);
        if (_vars) {
            let initial_letter = (_vars.UserGivenName[0] ?? '') + (_vars.UserSurname[0] ?? '');
            if (initial_letter == '' && _vars.Username.length > 0)
                initial_letter = _vars.Username[0].toUpperCase();

            const role_item = roleList_array.filter(x => x.id == _vars.RoleID)[0] ?? null;

            const globeName = document.getElementById('initialUser')
            if (globeName) {
                if (role_item)
                    globeName.style.backgroundColor = role_item.color;
                else
                    globeName.style.backgroundColor = intColor(_vars.RoleID)

                globeName.innerHTML = initial_letter;
            }

            const userName = document.getElementById('userNameActual') // userNameActual
            if (userName)
                userName.innerHTML = _vars.Username;

            const fullName = document.getElementById('fullNameActual') // fullNameActual
            if (fullName)
                fullName.innerHTML = _vars.UserGivenName + ' ' + _vars.UserSurname;

            const roleUser = document.getElementById('roleActual') // userNameActual
            if (roleUser)
                roleUser.innerHTML = _vars?.RoleName ? _vars.RoleName: "- ERROR -";

            //RDD
            if ($('#divUserName').length != 0) {
                $('#divUserName')[0].innerHTML = _vars.Username;
                $('#divUserMenu')[0].style.visibility = "visible";
 
            }
        }
    }));

    //debugger
    //if (window.location.href.indexOf("ViewLocation.aspx") == -1)
    //    _getInfo();

    //6 Feb 2019 - update sidebar menu
    if (!(window.location.href.indexOf("Login.aspx") > -1)) {
        loadSidebarMenu();
    }

    $('#divAlertsContainer').append($('<div/>').load('controls/alertWindow.html?' + $.cookie("Version"), function () {
        //RDD
        if (typeof _alertWindowInit === "function") {
            _alertWindowInit(_siteAlert);
        }

    }));

    $('#divPlaybackContainer').append($('<div/>').load('controls/playback.html?' + $.cookie("Version"), function () {
        //FG pagina esterna per il playback 
        if ((window.location.href.indexOf("PlaybackExt.aspx") > -1)) {

            if (typeof showPlaybackExt === "function") {
                showPlaybackExt();
            }
        }
    }));

    setInterval(function () {
        //RDD page EXT
        if ($('#divCurrentTime')[0] != null) {
            if (_viewServerTime)
                _api("GetServerTime", "Status", "GetServerTime", "", _getServerTime, _getServerTimeOnError);
            else
                $('#divCurrentTime')[0].innerHTML = getCurrentTime() + "&nbsp";
        }
    }, 1000);

    function _getServerTime(result) {
        if (result == -1) {
            $('#divOffline').show();
            $('#divOnline').hide();
        } else {
            $('#divCurrentTime')[0].innerHTML = getCurrentTimeServer(result) + "&nbsp";
            $('#divOnline').show();
            $('#divOffline').hide();
        }
    }
	
	function _getServerTimeOnError(result) {
		$('#divOffline').show();
		$('#divOnline').hide();
	}

    addBackButton();

    // selezione automatica del testo negli input text
    $(document).on('click', 'input[type=text]', function () { this.select(); });

    //RDD
    if (!(window.location.href.indexOf("ViewLocation.aspx") > -1)) {
        $("#button_mapBar").hide();
    }

    selViewInit();

    setInterval(function () {
        selViewGet();//aggiorno eventuali modifiche alle viste
    }, 6000);

     setInterval(function () {

        var activeTenantID = $.cookie("activeTenantID");

        //aggiorno tutti i tab con il TenantID vecchio
        if (activeTenantID && activeTenantID != _vars.TenantID)
            tenantChangedRedirect();

    }, 3000);

    //RDD active openlayer
    if (activeOL)
        initDivMap();
    //FG auto-logout after inactivity
    if(autoLogoutTimer.autoLogoutEnable)
        setupTimers();

    initializeZoomable();
    activeTooltip_main();
});


// Zoomable

//function initializeZoomable() {

//    const styleSheet = document.styleSheets[0];
//    const zoomRuleIndex = Array.from(styleSheet.cssRules).findIndex(rule => rule.selectorText === '.zoomable');
//    const zoomHoverRuleIndex = Array.from(styleSheet.cssRules).findIndex(rule => rule.selectorText === '.zoomable:hover');

//    var condition = $.cookie("zoomable") !== "False";
//    _zoomable = condition;
 
//    $('#zoomSwitch').prop('checked', condition); 
 

//    // Verifica lo stato iniziale dello switch
//    if ($('#zoomSwitch').is(':checked')) {
//        // Abilita lo zoom all'avvio
//        if (zoomRuleIndex !== -1) styleSheet.deleteRule(zoomRuleIndex);
//        styleSheet.insertRule('.zoomable { transition: transform 0.3s ease !important; overflow: visible; }', styleSheet.cssRules.length);

//        if (zoomHoverRuleIndex !== -1) styleSheet.deleteRule(zoomHoverRuleIndex);
//        styleSheet.insertRule('.zoomable:hover { transform: scale(1.4) !important; overflow: visible; }', styleSheet.cssRules.length);

//        console.log('Zoom abilitato all\'avvio.');
//    } else {
//        // Disabilita lo zoom all'avvio
//        if (zoomRuleIndex !== -1) styleSheet.deleteRule(zoomRuleIndex);
//        styleSheet.insertRule('.zoomable { transition: none !important; overflow: visible; }', styleSheet.cssRules.length);

//        if (zoomHoverRuleIndex !== -1) styleSheet.deleteRule(zoomHoverRuleIndex);
//        styleSheet.insertRule('.zoomable:hover { transform: none !important; overflow: visible; }', styleSheet.cssRules.length);

//        console.log('Zoom disabilitato all\'avvio.');
//    }

//    // Aggiungi l'evento change per gestire i clic dello switch
//    $(document).on('change', '#zoomSwitch', function () {
//        let res = this.checked ? "True" : "False";
//        _zoomable = res;
//        $.cookie("zoomable", res);

//        _zoomable = this.checked;
//        if (this.checked) {
//            // Abilita lo zoom
//            if (zoomRuleIndex !== -1) styleSheet.deleteRule(zoomRuleIndex);
//            styleSheet.insertRule('.zoomable { transition: transform 0.3s ease !important; overflow: visible; }', styleSheet.cssRules.length);

//            if (zoomHoverRuleIndex !== -1) styleSheet.deleteRule(zoomHoverRuleIndex);
//            styleSheet.insertRule('.zoomable:hover { transform: scale(1.4) !important; overflow: visible; }', styleSheet.cssRules.length);

//            console.log('Zoom abilitato.');
//        } else {
//            // Disabilita lo zoom
//            if (zoomRuleIndex !== -1) styleSheet.deleteRule(zoomRuleIndex);
//            styleSheet.insertRule('.zoomable { transition: none !important; overflow: visible; }', styleSheet.cssRules.length);

//            if (zoomHoverRuleIndex !== -1) styleSheet.deleteRule(zoomHoverRuleIndex);
//            styleSheet.insertRule('.zoomable:hover { transform: none !important; overflow: visible; }', styleSheet.cssRules.length);

//            console.log('Zoom disabilitato.');
//        }
//    });
//}

function activeTooltip_main() {
    $('[data-bs-toggle="tooltip"]').tooltip({
        container: 'body', // Posiziona il tooltip nel body
        placement: 'bottom' // Fissa la posizione del tooltip
    });
}

 

function initializeZoomable() {
   // console.log("master.js     initializeZoomable");
    // Leggi lo stato iniziale dallo switch o dal cookie
    const condition = $.cookie("zoomable") !== "False";
    _zoomable = condition;

    // Imposta lo stato iniziale del widget (aggiunge la classe 'zoomWidgetSELECT' se abilitato)
    toggleZoomableClass(condition);
    toggleWidgetClass(condition);

 
}


// Funzione per aggiungere o rimuovere la classe 'zoomable'
function toggleZoomableClass(isZoomable) {
   // console.log("master.js    toggleZoomableClass");
    const elements = document.querySelectorAll('.zoom');
    elements.forEach(el => {
        if (isZoomable) {
            el.classList.add('zoomable');
        } else {
            el.classList.remove('zoomable');
        }
    });
   // console.log(`Zoom ${isZoomable ? 'abilitato' : 'disabilitato'}.`);
}
// Funzione per aggiungere o rimuovere la classe 'zoomWidgetSELECT' dal widget
function toggleWidgetClass(isZoomable) {

    const widget = document.getElementById('zoomWidget');
    if (isZoomable) {
        widget.classList.add('zoomWidgetSELECT');
    } else {
        widget.classList.remove('zoomWidgetSELECT');
    }
}


window.addEventListener('resize', function () {
    const widget = document.querySelector('.zoomWidget'); // Usa querySelector con il selettore della classe

    if (widget) { // Controlla se il widget esiste
        const rect = widget.getBoundingClientRect();

        // Controlla se il widget supera il lato destro
        if (rect.right > window.innerWidth) {
            widget.style.right = '0px'; // Posiziona al bordo destro
        }

        // Controlla se il widget supera il lato inferiore
        if (rect.bottom > window.innerHeight) {
            widget.style.bottom = '0px'; // Posiziona al bordo inferiore
        }

        // Controlla se il widget supera il lato sinistro (opzionale, se trascinabile)
        if (rect.left < 0) {
            widget.style.left = '0px'; // Posiziona al bordo sinistro
        }

        // Controlla se il widget supera la parte superiore (opzionale, se trascinabile)
        if (rect.top < 0) {
            widget.style.top = '0px'; // Posiziona al bordo superiore
        }

        setTimeout(() => {
            widget.style.inset = 'auto 25px 40px auto';
        }, 50);          
      

    } else {
        console.error('Elemento con classe "zoomWidget" non trovato!');
    }
});


document.addEventListener("DOMContentLoaded", function () {
    if (!_vars || !Array.isArray(_vars.SecurityView))
        return false

    const authBotton = _vars.SecurityView.map(x => ({ key: x.AuthEntityName, value: x.AuthFunctionName }))

    var currentPageUrl = window.location.href;
    var aspxPage = currentPageUrl.match(/[^\/]+\.aspx/);
    if (aspxPage == null)
        return;
    var list_page = authBotton.filter(x => x.key == aspxPage[0])


    checkPermittedWithRedirect(aspxPage[0], "VIEW_LINK")

    if (!_page_Security_Special.includes(aspxPage[0])) {

        var allNumberInputs = $('input[type="button"]');

        allNumberInputs.each(function () {
            var inputId = $(this).attr('id')
            var isPresent = list_page.some(function (item) {
                return item.value === inputId;
            });

            if (!isPresent) {
                this.style.setProperty('opacity', '0', 'important');
                this.style.setProperty('pointer-events', 'none', 'important');
            }


        })


        // Seleziona il nodo da osservare (ad esempio, il body)
        const targetNode = document.body;
        // Opzioni per l'osservatore (quali mutazioni osservare)
        const config = { childList: true, subtree: true };

        const callback = (mutationList, observer) => {

            for (const mutation of mutationList) {
                if (mutation.type === "childList") {
                    // Controlla se il pulsante è stato aggiunto

                    var tg = list_page.filter(x => x.value == "btnNew")[0];
                    if (tg == null && document.getElementById('btnConfirm')) {
                        $("#btnConfirm")[0].style.visibility = "hidden";
                        if (self?.selectedID() != null) {
                            $("#btnConfirm")[0].style.visibility = "visible";

                        }
                    }
                }
            }
        };
        const observer = new MutationObserver(callback);
        observer.observe(targetNode, config);
    } else if (_page_Security_Special.includes(aspxPage[0])) {
        debugger;
        // se per queste pagine non si ha il permesso commands non puoi spingere nessun pulsante, li vedi disabilitati ma saranno bloccati
        var allNumberInputs = $('input[type="button"]');

        var allImages = $('img');

        _vars.CommandsEnabled = list_page.filter(x => x.value == 'commands') ? true : false;


        allNumberInputs.each(function () {
            var inputId = $(this).attr('id')
            var isPresent = list_page.includes('commands')

            if (!isPresent) {
                this.style.setProperty('opacity', '0.5', 'important');
                this.style.setProperty('pointer-events', 'none', 'important');
            }


        })


        // Seleziona il nodo da osservare (ad esempio, il body)
        const targetNode = document.body;
        // Opzioni per l'osservatore (quali mutazioni osservare)
        const config = { childList: true, subtree: true };

        const callback = (mutationList, observer) => {

            for (const mutation of mutationList) {
                if (mutation.type === "childList") {
                    // Controlla se il pulsante è stato aggiunto

                    var tg = list_page.filter(x => x.value == "btnNew")[0];
                    if (tg == null && document.getElementById('btnConfirm')) {
                        $("#btnConfirm")[0].style.visibility = "hidden";
                        if (self?.selectedID() != null) {
                            $("#btnConfirm")[0].style.visibility = "visible";

                        }
                    }
                }
            }
        };
        const observer2 = new MutationObserver(callback);
        observer2.observe(targetNode, config);
    }


})


function intColor(num) {

    let hash = num * 2654435761 % 2 ** 32

    const r = (hash & 0xFF0000) >> 16;
    const g = (hash & 0x00FF00) >> 8;
    const b = (hash & 0x0000FF);
    const darken = (value) => Math.floor((value / 255) * 100);

    const dr = darken(r)
    const dg = darken(g)
    const db = darken(b)



    return `#${dr.toString(16).padStart(2, '0')}${dg.toString(16).padStart(2, '0')}${db.toString(16).padStart(2, '0')}`;
}
function stringColor(text) {
    let hash = 0;

    for (let i = 0; i < text.length; i++) {
        hash = text.charCodeAt(i) + ((hash << 5) - hash);
    }
    const r = (hash & 0xFF0000) >> 16;
    const g = (hash & 0x00FF00) >> 8;
    const b = (hash & 0x0000FF);

    return `#${r.toString(16).padStart(2, '0')}${g.toString(16).padStart(2, '0')}${b.toString(16).padStart(2, '0')}`;
}

function checkElement(elem){
    if (elem) {
        console.log('Ci siamo')
    } else {
        console.log('NON Ci siamo')

    }
}

//FG auto-logout after inactivity

//var warningTimeout = 30000;
//var timoutNow = 30000;
var warningTimerID, timeoutTimerID;

function startTimer() {
    // window.setTimeout returns an Id that can be used to start and stop a timer
    warningTimerID = window.setTimeout(warningInactive, autoLogoutTimer.warningTimeout);

}

function warningInactive() {
    window.clearTimeout(warningTimerID);
    timeoutTimerID = window.setTimeout(IdleTimeout, autoLogoutTimer.timoutNow);
    
    var sec = autoLogoutTimer.timoutNow/1000
    var timeoutinterval =setInterval(function () {
        document.getElementById("textlogout").innerHTML = "you will logout in "+ sec +" seconds";
        sec--;
        if (sec == 0) {
            clearInterval(timeoutinterval);
        }
    }, 1000);
    $('#modalAutoLogout').modal('show');
}


function resetTimer() {
   // window.clearTimeout(timeoutTimerID);
    window.clearTimeout(warningTimerID);
    startTimer();
}

// Logout the user.
function IdleTimeout() {
 
    window.location.href = "Login.aspx?logout=1";
}

function setupTimers() {
    document.addEventListener("mousemove", resetTimer, false);
    document.addEventListener("mousedown", resetTimer, false);
    document.addEventListener("keypress", resetTimer, false);
    document.addEventListener("touchmove", resetTimer, false);
    document.addEventListener("onscroll", resetTimer, false);
    startTimer();
}

function resetTimeoutTimer(){
    window.clearTimeout(timeoutTimerID);
}

$(document).on('click', '#btnStayLoggedIn', function () {
    resetTimeoutTimer();
    $('#modalAutoLogout').modal('hide');
});

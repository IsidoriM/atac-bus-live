var menuItemList = [];
var menuItems = "";
var menuTitle = "";
var menuItemI = 0;
var menuPageSize = 8;
var menuPage = 1;
var menuFixedPagesize = false;
var currentPage = document.location.href.substring(document.location.href.lastIndexOf('/') + 1);
var menuStrTempl = "<div class='menuTitle'>" +
    "{0}" +
    "</div>" +
    "<ul class='page-menu'>" +
    "{1}" +
    "</ul>" +
    "<div>" +
    "<table style='width:100%;height:97%;visibility:{2}' border='0'>" +
    "<tr>" +
    "<td style='text-align: left;vertical-align:bottom'><img style='visibility:{3}' src='img/BtnBack.png' onclick='menuBackPage();' /></td>" +
    "<td class='menuPages'>{4}&#47;{5}</td>" +
    "<td style='text-align: right;vertical-align:bottom'><img style='visibility:{6}' src='img/BtnNext.png' onclick='menuNextPage();' /></td>" +
    "</tr>" +
    "<table>"
"</div>";

function pageBack() {

}

function onResize() {
    if (menuFixedPagesize)
        return;

    /*  setPageSize();
      drawMenu();
      if (typeof (addBackButton) != "undefined")
          addBackButton();*/
}

$(window).on("window:resize", function (e) {
    onResize();
});

function initMenu(title, fixedPageSize, pageSize) {
    setPageSize();
    menuItems = "";
    menuTitle = title;
    menuItemI = 0;
    menuItemList = [];
    if (fixedPageSize) {
        menuFixedPagesize = fixedPageSize;
        menuPageSize = pageSize;
    }
}

function setPageSize() {
    if (!document.getElementById('menuDiv'))
        return;
    menuPageSize = (document.getElementById('menuDiv').offsetHeight / 70) - 1;
}

function menuPageCount() {
    return totalPage = Math.ceil(menuItemList.length / menuPageSize);
}

function menuNextPage() {
    if (menuPage >= menuPageCount())
        return;

    menuPage++;
    drawMenu();
}

function menuBackPage() {
    if (menuPage <= 1)
        return;

    menuPage--;
    drawMenu();
}

function menuZoomImg(id, zoomIn) {
    document.getElementById('menuImg' + id).style.transition = 'width 0.25s';

    if (zoomIn == 1) {
        document.getElementById('menuImg' + id).style.visibility = "visible";
        document.getElementById('menuImg' + id).style.width = '100%';
    }
    else {
        document.getElementById('menuImg' + id).style.visibility = "hidden";
        document.getElementById('menuImg' + id).style.width = '0px';
    }

}

function setMenuImgText(text, name) {
    $('[name="menuImgTxt' + name + '"]').html(text);
}

function addMenuItem(text, invoke, name) {
    var selectItemHtml = "";
    var classCss = "";
    if (currentPage != "" && invoke.indexOf(currentPage) > 0) {
        selectItemHtml = "<i class='fa fa-caret-right fa-lg'></i>";
        classCss = "menu-item-selected";
    }

    menuItemList[menuItemI] = "<li class='menu-item " + classCss + "' name='menuImg" + name + "' id='menuImg" + menuItemI + "'>"
        + "<a href='#' onclick='javascript:" + invoke + ";' ><span> " + selectItemHtml + " " + text + "</span></a></li>";
    menuItemI++;
}

function addMenuItemNew(text, invoke, name) {
    var selectItemHtml = "";
    var classCss = "";
    if (currentPage != "" && invoke.indexOf(currentPage) > -1) {
        selectItemHtml = "<i class='fa fa-caret-right fa-lg'></i>";
        classCss = "menu-item-selected";
    }

    menuItemList[menuItemI] = "<li class='menu-item " + classCss + "' name='menuImg" + name + "' id='menuImg" + menuItemI + "'>"
        + "<a href='#' onclick='" + invoke + "' ><span> " + selectItemHtml + " " + text + "</span></a></li>";
    menuItemI++;
}

function addMenuItemRedirect(text, invoke, name) {
    var selectItemHtml = "";
    var classCss = "";
    
    if (currentPage != "" && invoke.indexOf(currentPage) > -1) {
        selectItemHtml = "<i class='fa fa-caret-right fa-lg'></i>";
        classCss = "menu-item-selected";
    }

    var script = "(function() { document.location.href=\"" + invoke + "\"; })(); return false;"

    menuItemList[menuItemI] = "<li class='menu-item " + classCss + "' name='menuImg" + name + "' id='menuImg" + menuItemI + "'>"
        + "<a href='" + invoke +"' onclick='" + script + "' ><span> " + selectItemHtml + " " + text + "</span></a></li>";
    menuItemI++;
    
}


function addMenuImgItem(text, imgSrc, invoke, name) {

    menuItemList[menuItemI] = "<li class='treeview' oncontextmenu='return false;'>" +
        "<a onclick='" + invoke + ";' onmouseover='menuZoomImg(" + menuItemI + ",1);' onmouseout='menuZoomImg(" + menuItemI + ",0);'>" +
        "<span name='menuImgTxt" + name + "'>&nbsp;&nbsp;" + text + "</span>" +
        "<img class='menu-img' id='menuImg" + menuItemI + "' name='menuImg" + name + "' src='" + imgSrc + "'/>" +
        "</a>" +
        "</li>";
    menuItemI++;
}

function drawMenu() {

    if (!document.getElementById('menuDiv'))
        return;

    pageCount = menuPageCount();
    pageVisibility = pageCount > 1 ? "visible" : "hidden";
    pageBackVisibility = menuPage > 1 ? "visible" : "hidden";
    pageNextVisibility = menuPage < pageCount ? "visible" : "hidden";

    menuItems = menuItemList.slice((menuPage - 1) * menuPageSize, menuPage * menuPageSize).join("");
    menuStr = menuStrTempl.format(menuTitle, menuItems, pageVisibility, pageBackVisibility, menuPage, pageCount, pageNextVisibility);
    document.getElementById("divMenuItems").innerHTML = menuStr;
}

var sites, locations, siteName;

function onLocationClick(id) {
    document.location = "ViewLocation.aspx?id=" + id;
}

function getLocation(result) {

    var locName;
    locations = result;
    initMenu(siteName);

    for (i = 0; i < locations.length; i++) {

        if (!locations[i].ParentLocationID == 0)
            continue;

        locName = locations[i].AlarmCount > 0 ?
            locations[i].LocationName + '&nbsp<span style="opacity:0.8;font-size:0.8vw;color:red;font-weight:800;top:-1.2vw"><sup>(' + locations[i].AlarmCount + ')</sup></span>' :
            locations[i].LocationName;

        if (locations[i].PlanThumb == null) // unassigned plan
            addMenuImgItem(locName,
                emptyImageSrc,
                "onLocationClick(" + locations[i].LocationID + ")",
                locations[i].LocationID);
        else
            addMenuImgItem(locName,
                "data:image;base64," + locations[i].PlanThumb,
                "onLocationClick(" + locations[i].LocationID + ")",
                locations[i].LocationID);
    }

    drawMenu();
}

function onSiteClick(id, i, SiteName) {
    siteName = i != -1 ? sites[i].SiteName : SiteName;
    selectSite(id);
}

function selectSite(siteID) {
    siteID = siteID > 0 ? siteID : $.cookie("currentSiteID");
    if (siteID > 0) {
        _api("GetList", "Location", "LocationPlanThumbGet", "0/0/" + siteID + "/0", getLocation);
        _setCurrentSiteID(siteID);
        addBackButton();
        // $('#alarmTitle').html("ALLARMI");
    }
}

function getLocationUpdate(result) {

    locations = result;

    for (i = 0; i < locations.length; i++) {

        if (!locations[i].ParentLocationID == 0)
            continue;

        locName = locations[i].AlarmCount > 0 ?
            locations[i].LocationName + '&nbsp<span style="font-size:1vw;color:red;font-weight:800;">[' + locations[i].AlarmCount + ']</span>' :
            locations[i].LocationName;

        setMenuImgText(locName, locations[i].LocationID);
    }
}

function updateMenuText() {
    _api("GetList", "Location", "LocationPlanThumbGet", "0/0/" + _currentSiteID() + "/0", getLocationUpdate);
}

function initNavMenu() {
    if (typeof initMenu == "undefined")
        return;

    initMenu("§§INIT/SITES");

    if (_currentSiteID() == -1)
        for (i = 0; i < sites.length; i++) {
            addMenuItem(sites[i].SiteName, "onSiteClick(" + sites[i].SiteID + "," + i + ")");
        }

    drawMenu();

    //if (_currentSiteID() != -1)
    //    onSiteClick(_currentSiteID(), -1, sites.filter(function (x) { return x.SiteID == _currentSiteID() })[0].SiteName);

    setTimeout(function () { _addSiteStatusChangedListener(updateMenuText); }, 50);
}

function initSkedMenu() {
    initMenu("§§INIT/CAL", true, 100);
    addMenuItem("§§INIT/SCHED", "document.location=\"Sked.aspx\"");
    addMenuItem("§§INIT/PROGRAMS", "document.location=\"SkedJob.aspx\"");
    drawMenu();
}

function initSysConfigMenu() {

    initMenu("§§SYS_MENU/TITLE", true, 100);
    addMenuItemRedirect("§§SYS_MENU/ICONS", "ConfigIcon.aspx");
    addMenuItemRedirect("§§SYS_MENU/DT", "ConfigValueType.aspx");
    addMenuItemRedirect("§§SYS_MENU/MA", "ConfigMultiAttrib.aspx");
    addMenuItemRedirect("§§SYS_MENU/STS", "ConfigMultiAttribState.aspx");
    addMenuItemRedirect("§§SYS_MENU/ST_ICONS", "ConfigDeviceStatusIcon.aspx");
    addMenuItemRedirect("§§SYS_MENU/ATTRS", "ConfigAttrib.aspx");
    addMenuItemRedirect("§§SYS_MENU/CMP", "ConfigDeviceBrand.aspx");
    addMenuItemRedirect("§§SYS_MENU/DEV_TYPE", "ConfigDeviceType.aspx");
    addMenuItemRedirect("§§SYS_MENU/MOD_TYPE", "ConfigDeviceModel.aspx");
    addMenuItemRedirect("§§SYS_MENU/TREE", "ConfigTree.aspx");
    addMenuItemRedirect("§§SYS_MENU/ATTR_ASS", "ConfigAttribAssign.aspx");
    addMenuItemRedirect("§§SYS_MENU/PRI", "ConfigStatePriorityColor.aspx");
    addMenuItemRedirect("§§SYS_MENU/CMD ", "ConfigCommandType.aspx");
    addMenuItemRedirect("§§SYS_MENU/NOT_TK", "ConfigNotice.aspx");
    addMenuItemRedirect("§§SYS_MENU/TAG", "ConfigTag.aspx");
    addMenuItemRedirect("§§SYS_MENU/PG", "ConfigPage.aspx");

    drawMenu();
}



function initAnagConfigMenu() {

    initMenu("§§REG_MENU/TITLE", true, 100);
    if (_vars.RoleID == adminRoleID || _vars.RoleID == operatorRoleID) addMenuItemRedirect("§§REG_MENU/TENANT", "ConfigTenant.aspx");
    if (_vars.RoleID == adminRoleID || _vars.RoleID == operatorRoleID) addMenuItemRedirect("§§REG_MENU/SITE", "ConfigSite.aspx");
    //if (_vars.RoleID == adminRoleID) addMenuItemRedirect("§§REG_MENU/PLAN", "ConfigPlan.aspx");
    if (_vars.RoleID == adminRoleID || _vars.RoleID == operatorRoleID) addMenuItemRedirect("§§REG_MENU/LOC", "ConfigLocation.aspx");
    //if (_vars.RoleID == adminRoleID) addMenuItem("§§REG_MENU/AREA", "document.location=\"ConfigArea.aspx\"");
    //if (_currentSiteID() != -1 && _vars.RoleID == adminRoleID) addMenuItem("§§REG_MENU/DEV_AREA", "document.location=\"ConfigAreaDevice.aspx\"");
    //if (_vars.RoleID == adminRoleID /*&& psimMode*/) addMenuItemRedirect("§§REG_MENU/RULES", "ConfigRule.aspx");
    //if (_currentSiteID() != -1 && _vars.RoleID == adminRoleID) addMenuItem("§§REG_MENU/PROC", "document.location=\"ConfigProcedure.aspx\"");
    //if (_currentSiteID() != -1 && _vars.RoleID == adminRoleID) addMenuItem("§§REG_MENU/ALERT", "document.location=\"ConfigAlert.aspx\"");

    //if (_vars.RoleID == adminRoleID || _vars.RoleID == operatorRoleID) addMenuItemRedirect("§§REG_MENU/ROLE_PERMISSION", "ConfigRolePermission.aspx");
    addMenuItemRedirect("§§REG_MENU/DEV", "ConfigDevice.aspx");
    if (_vars.RoleID == adminRoleID || _vars.RoleID == operatorRoleID) addMenuItemRedirect("§§REG_MENU/USERS", "ConfigUser.aspx");
    if ($.cookie("multicastStreaming") == "True") {
        if (_vars.RoleID == adminRoleID || _vars.RoleID == operatorRoleID) addMenuItemRedirect("§§REG_MENU/VIEW", "ConfigView.aspx");
        if (_vars.RoleID == adminRoleID || _vars.RoleID == operatorRoleID) addMenuItemRedirect("§§REG_MENU/PATROL", "ConfigPatrol.aspx");
    }

    drawMenu();
}


function initNotifyMenu() {
    initMenu("§§NOT_MENU/TITLE", true, 100);
    addMenuItemRedirect("§§NOT_MENU/HOLIDAY", "AccessControlHoliday.aspx?m=sys");
    addMenuItemRedirect("§§NOT_MENU/TIMESLOT", "ConfigNoticeTime.aspx");
    addMenuItemRedirect("§§NOT_MENU/GROUP", "ConfigNoticeGroup.aspx");
    addMenuItemRedirect("§§NOT_MENU/LEVELS", "ConfigNoticeLevel.aspx");
    addMenuItemRedirect("§§NOT_MENU/ALARMS", "ConfigNoticeState.aspx");
    addMenuItemRedirect("§§NOT_MENU/TEMPL", "ConfigNoticeTempl.aspx");
    addMenuItemRedirect("§§NOT_MENU/COMMAND", "ConfigAlarmCommands.aspx");
    drawMenu();
}


function initAccessControlMenu() {
    initMenu("§§AC_MENU/TITLE", true, 100);

    if (_vars.RoleID == adminRoleID || _vars.RoleID == operatorRoleID || _vars.RoleID == acsOperatorRoleID) {
        addMenuItemRedirect("§§AC_MENU/PERSON", "AccessControlPerson.aspx");
        addMenuItemRedirect("§§AC_MENU/KEY", "AccessControlKey.aspx");
        addMenuItemRedirect("§§AC_MENU/ASSIGNMENT", "AccessControlAssignment.aspx");
        addMenuItemRedirect("§§AC_MENU/ZONE", "AccessControlZone.aspx");
        addMenuItemRedirect("§§AC_MENU/CATEGORY", "AccessControlCategory.aspx");
        //addMenuItemRedirect("§§AC_MENU/TIMESLOT", "AccessControlTimeSlot.aspx");
        //addMenuItemRedirect("§§AC_MENU/HOLIDAY", "AccessControlHoliday.aspx");

        addMenuItemRedirect("§§AC_MENU/ACCESS_LOG", "AccessControlLog.aspx");
        addMenuItemRedirect("§§AC_MENU/COMPANY", "AccessControlCompany.aspx");
        addMenuItemRedirect("§§AC_MENU/ROLE", "AccessControlRole.aspx");

        if (_vars.RoleID == adminRoleID)
            addMenuItemRedirect("§§AC_MENU/IMPORT", "AccessControlImport.aspx");

    }
    if ($.cookie("AreaEnable") == "True") {
        //  if (_vars.RoleID == adminRoleID || _vars.RoleID == operatorRoleID ) addMenuItemRedirect("§§AC_MENU/AREA", "AccessControlArea.aspx");
        if (_vars.RoleID == adminRoleID || _vars.RoleID == operatorRoleID || _vars.RoleID == acsOperatorRoleID ) addMenuItemRedirect("§§AC_MENU/AREALOG", "AccessControlAreaLog.aspx");
    }
    drawMenu();
}

function initTicketMenu() {
    initMenu("TICKET", true, 100);

    if (_vars.RoleID == adminRoleID || _vars.RoleID == operatorRoleID)
        addMenuItemRedirect("§§TICKET_MENU/OPEN ", "Ticket.aspx?status=open");

    addMenuItemRedirect("§§TICKET_MENU/CLOSED", "Ticket.aspx?status=closed");
    drawMenu();
}

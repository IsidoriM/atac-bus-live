const mode = {
    SITE: 0,
    LOCATION: 1,
    GATE: 2,
    COMMAND: 3
};

var commands = [
    { id: 2014, name: 'APERTURA', enabled: 1 },
    { id: 2017, name: 'BLOCCO', enabled: 0 },
    { id: 1004, name: 'RESET', enabled: 0 },
    { id: 1, name: 'SOFTPHONE', enabled: 0 },
    { id: 2, name: 'ALLARME', enabled: 0 },
];

var vm;
var cols = 10;
var rows = 6;
var commandsSent = [];
var gateDeviceType = 1018;
var offlineStatusID = 2;
var updateStatusIntervalMs = 3000;
var lastStatusUpdate = null;
var sites, locations, gates, devicesStatus, deviceAttribs;

// elenco di siti abilitati (al momento cablato)
var enabledSites = [1008, 1011];

// aggiornamento del contenuto del popover
function updatePopoverContent(element, content) {
    if ($(element).data('bs.popover') && $(element).data('bs.popover').tip().hasClass('in')) {
        // Aggiornamento del popover attivo
        $(element).data('bs.popover').tip().find(".popover-content").html(content);
    }
}

// gestione binding knockout dei popover bootstrap
// viene gestito l'aggiornamento anche del popover mostrato (se presente)
ko.bindingHandlers.bootstrapPopover = {
    init: function (element, valueAccessor, allBindingsAccessor, viewModel) {
        var options = ko.utils.unwrapObservable(valueAccessor());
        var defaultOptions = {};
        options = $.extend(true, {}, defaultOptions, options);

        $(element).popover(options);

        // aggiorna il contenuto del popover quando il binding viene inizializzato
        updatePopoverContent(element, viewModel.popOverHtml());

        ko.computed(function () {
            var content = viewModel.popOverHtml();
            updatePopoverContent(element, content);
        }, null, { disposeWhenNodeIsRemoved: element });
    }
};

function getSiteItems() {
    return sites.map(function (item) {
        return new Item(item.SiteName, item.SiteID, mode.SITE, item, true, null, null);
    });
}

function getLocationItems(siteID) {
    return locations.map(function (item) {
        return new Item(item.LocationName, item.LocationID, mode.LOCATION, item, true, null, null);
    }).filter(function (obj) {
        return obj.data.LocationSiteID === siteID;
    });
}

function getGateStatus(deviceID) {

    var devStatus = devicesStatus.filter(function (obj) {
        return obj.DeviceID === deviceID;
    });

    if (!devStatus || devStatus.length < 1)
        return '';

    return devStatus[0];
}

function getGateAttribs(deviceID) {
    var devAttribs = deviceAttribs.filter(function (obj) {
        return obj.DeviceID === deviceID && obj.ToolTip == true;
    });

    return devAttribs;
}

function getGateItems(locationID) {

    var devStatus, devAttribs;

    return gates.map(function (item) {
        devStatus = getGateStatus(item.DeviceID);
        devAttribs = getGateAttribs(item.DeviceID);
        return new Item(item.DeviceName, item.DeviceID, mode.GATE, item, true, devStatus, devAttribs);
    }).filter(function (obj) {
        return obj.data.DeviceLocationID === locationID;
    });
}

function updateGatesStatus() {

    var devStatus, devAttribs;

    vm.grid().forEach(function (row) {
        row.forEach(function (item) {

            if (item.itemType != mode.GATE)
                return;

            devStatus = getGateStatus(item.data.DeviceID);
            devAttribs = getGateAttribs(item.data.DeviceID);

            item.status(devStatus);
            item.attribs(devAttribs);
        });
    });
}

function getCommandsItems() {
    return commands.map(function (item) {
        return new Item(item.name, item.id, mode.COMMAND, null, item.enabled, null, null);
    });
}

function updateStatus(locationID) {
    return new Promise(function (resolve, reject) {
        _api("GetListObj", "Status", "StatusDeviceGet", {
            LocationID: locationID,
            HideArea: false,
            HidePML: true
        }, function (result) {
            devicesStatus = result;
            vm.deviceStatus(devicesStatus);

            _api("GetListObj", "Status", "StatusAttribGet", {
                LocationID: locationID,
                ToolTipOnly: true
            }, function (result) {
                deviceAttribs = result;
                vm.deviceAttrib(deviceAttribs);
                resolve(); // risolve la promessa una volta che sono state eseguite le due chiamate _api
            });
        });
    });
}

function getData() {

    _api("GetList", "Site", "SiteGet", "0/NULL/NULL/NULL/NULL/0/0", function (result) {
        sites = result;

        if (enabledSites.length > 0)
            sites = sites.filter(site => enabledSites.includes(site.SiteID));

        _api("GetList", "Location", "LocationGet", "0/0/0/0/0/0/NULL", function (result) {
            locations = result;

            _api("GetList", "Device", "DeviceGet", "0/0/0/0/0/" + gateDeviceType + "/0/NULL/NULL/NULL/0/0", function (result) {
                gates = result;

                vm = new ViewModel();
                updateData(getSiteItems());
                ko.cleanNode($("#matrix")[0]);
                ko.applyBindings(vm, $("#matrix")[0]);
            });
        });
    });
}

function createPopOver(deviceAttribs, deviceStatus) {

    var iconImg = "";
    var attribString = "";
    var attrTbl = "<table border='0'>{0}</table>";
    var devRowImg = "<tr><td class='popoverDeviceName'>{1}<br/><img src='{0}' style='height:4vw'/></td></tr><tr><td style='height:2vh'></td></tr>";
    var devRow = "<tr><td class='popoverDeviceName' colspan='2'>{0}</td></tr>";
    var attrRow = "<tr><td class='popoverAttribName'>{0}&nbsp;<strong>{1}</strong></td></tr>";
    var alrmRow = "<tr><td class='popoverAttribName'>{0}&nbsp;<span style='background-color:{3}'>&nbsp;<strong>{1}</strong></span></td></tr>"
    var parentRow = "<tr><td class='popoverAttribName'>§§POPOVER/SOURCE&nbsp;<strong>{0}</strong></td></tr>";

    if (deviceStatus.IconImgId > 0) {
        iconImg = "data:image;base64," + _icons[deviceStatus.IconImgId].IconImg;
        attribString = devRowImg.format(iconImg, deviceStatus.DeviceName);
    }
    else {
        attribString = devRow.format(deviceStatus.DeviceName);
    }

    attribString += attrRow.format("§§POPOVER/TYPE", deviceStatus.DeviceTypeName) +
                    attrRow.format("§§POPOVER/MODEL", deviceStatus.DeviceModelName);

    attribString += deviceStatus.DeviceSerialNumb != "" ?
                    attrRow.format("S/N:", deviceStatus.DeviceSerialNumb) :
                    "";

    $(deviceAttribs).each(function () {
        if (deviceStatus.StatusAttribID != $(this)[0].AttribID)
            attribString += attrRow.format($(this)[0].AttribName + ": ", $(this)[0].DisplayValue);
    });

    attribString += deviceStatus.StatusDescr != "" ?
                    alrmRow.format("", deviceStatus.StatusDescr, deviceStatus.TextColor, deviceStatus.TextBgColor) :
                    alrmRow.format("", "Stato: <strong>§§POPOVER/UNASSIGNED</strong>", "white", "darkgray");

    if (deviceStatus.FromParent && deviceStatus.StatusDeviceParentID > 0) 

        attribString += parentRow.format(deviceStatus.StatusDeviceParentName);
    if (deviceStatus.FromChildren && deviceStatus.StatusDeviceChildID > 0) 
        attribString += parentRow.format(deviceStatus.StatusDeviceChildName);

    attribString = attrTbl.format(attribString);

    return attribString;
}

function Item(name, id, itemType, data, enabled, status, attribs) {
    this.name = name;
    this.id = id;
    this.data = data;
    this.isSelected = ko.observable(false);
    this.itemType = itemType;
    this.enabled = enabled
    this.status = ko.observable(status);
    this.attribs = ko.observable(attribs);

    this.popOverHtml = ko.computed(function () {

        var popOver;
        var attribs;
        var devStatus;

        devStatus = this.status();
        attribs = this.attribs();

        if (!devStatus || !attribs || this.itemType != mode.GATE)
            return '';

        popOver = createPopOver(attribs, devStatus);


        return popOver;

    }, this);

    this.deviceImage = ko.computed(function () {

        var marker;
        var devStatus;

        devStatus = this.status();

        if (!devStatus || this.itemType != mode.GATE)
            return '';

        if (devStatus.IconId > 0 && _icons[devStatus.IconId])
            return "url(data:image;base64," + _icons[devStatus.IconId].IconImg + ")";

    }, this);

    this.statusBgColor = ko.computed(function () {

        if (this.itemType != mode.GATE)
            return '';

        return this.status().MarkerColor;

    }, this);

    this.cssClass = ko.computed(function () {

        if (this.isSelected())
            return 'itemSelected';
        else if  (!enabled)
            return 'itemPresentDisabled';
        else if (this.id > 0)
            return 'itemPresent';
        else if (this.id == 0)
            return 'itemEmpty';
        else
            return 'itemNull';

    }, this);

    this.displayName = ko.computed(function () {

        if (this.id > 0)
            return this.name;
        else if (this.id == 0)
            return '...';
        else
            return '';

    }, this);
}

function updateData(objects) {
    var item;
    var data = [];
    var index = 0;
    var currRow;
    var rowWithSelection;

    for (var row = 0; row < rows; row++) {
        currRow = [];
        rowWithSelection = false;

        for (var col = 0; col < cols; col++) {

            if (rowWithSelection) {
                item = new Item("", -1, null, null, true);
            }
            else {
                item = objects[index] || new Item("", 0, null, null, true);
                index++;
            }

            currRow.push(item);
            
            if (item.isSelected()) 
                rowWithSelection = true;
        }

        data.push(currRow);
    }

    vm.grid(data);
    itemsFadeIn();
}

function ViewModel() {

    self.grid = ko.observableArray([]);
    self.deviceStatus = ko.observableArray([]);
    self.deviceAttrib = ko.observableArray([]);

    self.selectedSiteItem = ko.observable(0);
    self.selectedLocationItem = ko.observable(0);
    self.selectedGateItem = ko.observable(0);

    self.onItemClick = function (item, event) {

        if (!item.id || event.target.className == "markerDiv")
            return;

        var div = event.target.parentElement; 

        if (item.itemType != mode.COMMAND)
            $(div).css("background-color", "white");

        setTimeout(function () { // attendo la transizione del background bianco 

            var items = [];

            if (item.itemType == mode.SITE) {

                // click su un elemento già selezionato, quindi l'utente vuole cambiare il sito selezionato
                if (item.isSelected()) {
                    items = getSiteItems();
                }
                else {
                    item.isSelected(true);
                    items = getLocationItems(item.data.SiteID);

                    // aggiungo il sito selezionato in cima
                    items.unshift(item);
                    vm.selectedSiteItem(item);
                }

                if (items.length > 0)
                    updateData(items);
            }
            else if (item.itemType == mode.LOCATION) {

                // click su un elemento già selezionato, quindi l'utente vuole cambiare l'ubicazione selezionata
                if (item.isSelected()) {

                    items = getLocationItems(vm.selectedSiteItem().data.SiteID);

                    // aggiungo il sito selezionato in cima
                    items.unshift(vm.selectedSiteItem());

                    if (items.length > 0)
                        updateData(items);
                }
                else {

                    item.isSelected(true);

                    updateStatus(item.data.LocationID).then(function () { 

                        // eseguo solo dopo aver ottenuto i dati dalle chiamate asincrone alle api
                        items = getGateItems(item.data.LocationID);

                        // aggiungo l'ubicazione selezionata in cima
                        items.unshift(item);

                        // sopra ancora aggiungo il sito selezionato
                        items.unshift(vm.selectedSiteItem());
                        vm.selectedLocationItem(item);

                        if (items.length > 0)
                            updateData(items);

                        return;
                    })
                    .catch(function (error) {

                    });
                }
            }
            else if (item.itemType == mode.GATE) {

                // click su un elemento già selezionato, quindi l'utente vuole cambiare il gate selezionato
                if (item.isSelected()) {
                    items = getGateItems(vm.selectedLocationItem().data.LocationID);

                    // aggiungo la location selezionata in cima
                    items.unshift(vm.selectedLocationItem());

                    // aggiungo sopra ancora la location selezionata
                    items.unshift(vm.selectedSiteItem());
                }
                else {

                    item.isSelected(true);
                    items = getCommandsItems();

                    // aggiungo il gate selezionato in cima
                    items.unshift(item);

                    // sopra ancora aggiungo l'ubicazione selezionata
                    items.unshift(vm.selectedLocationItem());

                    // sopra ancora aggiungo il sito selezionato
                    items.unshift(vm.selectedSiteItem());
                    vm.selectedGateItem(item);
                }

                if (items.length > 0)
                    updateData(items);
            }
            else if (item.itemType == mode.COMMAND) {

                if (!item.enabled)
                    return;

                if (selectedGateItem().status().StatusMultiAttribStateID == offlineStatusID) {

                    bootbox.confirm("§§MSG/DEV_OFFLINE", function (result) {

                        if (!result)
                            return;

                        sendCommand(div, selectedGateItem().data.DeviceID, item.id,);
                    });

                }
                else {
                    sendCommand(div, selectedGateItem().data.DeviceID, item.id,);
                }

                
            }
           
        }, 100);
    };

    return self;
}

// avvio con progressivo ritardo del fade-in in modo tale da far apparire gli oggetti in successione
function itemsFadeIn() {
    setTimeout(function () {
        $('.itemPresent, .itemEmpty, .itemPresentDisabled, .itemSelected').each(function (index) {
            if ($(this).hasClass('itemPresentDisabled'))
                $(this).css('animation', 'fade-in-disabled 0.1s ' + (index * 0.06) + 's forwards');
            else
                $(this).css('animation', 'fade-in 0.1s ' + (index * 0.06) + 's forwards');
        });
    }, 100);
}

function sendCommand(caller, deviceID, commandTypeID) {
    var result = _sendCommand(deviceID, commandTypeID, "");
    commandsSent.push({ button: caller, commandID: result, date: performance.now() });
    caller.className = "itemPresentCommandSent";
}

function commandClosed(command) {

    var imgWidth;
    var btnLeft;
    var btnTop;

    $.each(commandsSent, function (i, cmd) {

        imgWidth = $(cmd.button).outerHeight() * 0.2 | 0;
        btnLeft = $(cmd.button)[0].getBoundingClientRect().left + $(window)['scrollLeft']() + $(cmd.button).outerWidth() - imgWidth - 3 | 0;
        btnTop = $(cmd.button)[0].getBoundingClientRect().top + $(window)['scrollTop']() - 5 | 0;

        if (cmd.commandID != command.CommandID)
            return true;

        if (command.CommandTypeID == -1) {

            cmd.button.className = cmd.button.className == "itemPresentCommandSent" ? "itemPresent" : cmd.button.className;
            var imgDiv = $( "<div style='z-index:999;position:absolute;" + "top:" + btnTop + "px; left:" + btnLeft + "px'>" +
                            "<img src='img/closeRed.png' style='width:" + imgWidth + "px'/>" +
                            "</div>").appendTo("body").hide().fadeTo(null, 0.85);

            setTimeout(function (element) { $(element).fadeOut(null, function () { $(this).remove(); }); }, commandIconMs, imgDiv);
        }
        else {

            cmd.button.className = cmd.button.className == "itemPresentCommandSent" ? "itemPresent" : cmd.button.className;
            var imgDiv = $( "<div style='z-index:999;position:absolute;" + "top:" + btnTop + "px; left:" + btnLeft + "px'>" +
                            "<img src='img/confirm.png' style='width:" + imgWidth + "px'/>" +
                            "</div>").appendTo("body").hide().fadeTo(null, 0.85);

            setTimeout(function (element) { $(element).fadeOut(null, function () { $(this).remove(); }); }, commandIconMs, imgDiv);
        }
    });

}

function statusChanged() {

    // aggiornamento di stato e attributi dei dispositivi mostrati 
    // ogni volta c'è una variazione, ma solo se è selezionata una ubicazione

    if (!vm.selectedLocationItem())
        return;

    updateStatus(vm.selectedLocationItem().data.LocationID).then(function () {
        updateGatesStatus();
    })
    .catch(function (error) {
    });
}

function chechStatus() {
    _api("GetDateTime", "Status", "GetLastUpdate", "", function (result) {

        if (lastStatusUpdate && lastStatusUpdate != result) {
            lastStatusUpdate = result;
            statusChanged();
        }

        lastStatusUpdate = result;
     });
}

$(document).ready(function () {
    $(document).ready(function () {

        buildVmEval = "";

        $(document).ajaxStop(function () {
            $(this).unbind("ajaxStop");

            _addCommandClosedListener(commandClosed);
            setInterval(function () { chechStatus(); }, updateStatusIntervalMs);
            getData();
        });

    });
});
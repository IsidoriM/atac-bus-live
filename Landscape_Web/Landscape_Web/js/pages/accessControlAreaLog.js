var areas = [];
var self = this;
//togliere il commento con db statici per fare i test
//var dateEnd = "2022-04-05T15:00:00.000Z";
ko.applyBindings(new AppViewModel(), document.getElementById("Content2"));


function alarmsAreaGet(result) {
    if (result == -1 || result.length < 1) return;

    areas[result[0].AcsAreaID]['AcsUserInArea'] = result;
    areas[result[0].AcsAreaID].TotalPresent = result.length;
    self.acsAreas.remove(function (area) {
        return area.AcsAreaID == result[0].AcsAreaID;
    });
    self.acsAreas.push(areas[result[0].AcsAreaID]);
    self.acsAreas.sort(function (l, r) { return l.AcsAreaID > r.AcsAreaID ? 1 : -1 })
}
function onSelectionChanged() { }
function getAcsArea(result) {
    if (result == -1) return;
    if (result.length == 0) {
        $.alert(msgItemNotFound, { type: 'info' });
        return
    }
    self.acsAreas([]);
    $.each(result, function (index, value) {
        areas[value.AcsAreaID] = value
        areas[value.AcsAreaID]['AcsUserInArea'] = [];
        areas[value.AcsAreaID].TotalPresent = 0;
        self.acsAreas.push(areas[value.AcsAreaID]);
        getDataAccessInArea(value.AcsAreaID)
    });

}
function getDataAccessInArea(acsAreaID) {
    var params = { TopPriorityOnly: true };

    params.DateFrom = new Date(new Date().getTime() - (24 * 60 * 60 * 1000)).toISOString();
    //togliere il commento con db statici per fare i test
    // params.DateFrom = "2022-04-05T00:00:00.000Z";
    //params.DateTo = dateEnd;
    params.AcsAreaID = acsAreaID;
    _api("GetListObj", "AcsAccess", "AcsAreaAccessGet", params, alarmsAreaGet);
}

function dataGetAcsAreaType() {
    _api("GetList", "AcsArea", "AcsAreaGet", "0/NULL/0/false/0/0", getAcsArea);
}

function clickOrderDate() {

    self.AcsUserInArea.sort(function (x, y) {
        return x.AcsAccessDate < y.AcsAccessDate
    })
}

$(document).ready(function () {

    reloadData();
    $(document).ajaxStop(function () {






    });

});

function AppViewModel() {
    self.acsAreas = ko.observableArray();
    self.AcsUserInArea = ko.observableArray();

    self.btnShowListClick = function (data) {

        self.AcsUserInArea(data.AcsUserInArea);
        $('#modalAccess').modal('show');
        self.headers[0].asc(false);
        self.headers[0].arrowDown(false);
        self.headers[0].arrowUp(true);
        self.sort(self.headers[0], null);
    };
    self.headers = [{
        title: "§§TBL/DATE",
        sortPropertyName: 'AcsAccessDate',
        asc: ko.observable(true),
        arrowDown: ko.observable(true),
        arrowUp: ko.observable(false)
    },
    {
        title: "§§TBL/LASTNAME",
        sortPropertyName: 'AcsUserLastName',
        asc: ko.observable(true),
        arrowDown: ko.observable(false),
        arrowUp: ko.observable(false)
    }, {
        title: "§§TBL/NAME",
        sortPropertyName: 'AcsUserName',
        asc: ko.observable(true),
        arrowDown: ko.observable(false),
        arrowUp: ko.observable(false)
    }, {
        title: "§§TBL/CODE",
        sortPropertyName: 'AcsBadgeCode',
        asc: ko.observable(true),
        arrowDown: ko.observable(false),
        arrowUp: ko.observable(false)
    },

    ];
    self.activeSort = self.headers[0];

    self.sort = function (header, event) {
        if (self.activeSort === header) {
            header.asc(!header.asc());
            header.arrowDown(!header.arrowDown());
            header.arrowUp(!header.arrowUp());
        } else {
            self.activeSort.arrowDown(false);
            self.activeSort.arrowUp(false);
            self.activeSort.asc(true);
            self.activeSort = header;
            header.arrowDown(true);
            header.arrowUp(false);
            header.asc(true);
            //self.activeSort.arrowDown(true);
        }
        var prop = header.sortPropertyName;
        var ascSort = function (a, b) { return a[prop] < b[prop] ? -1 : a[prop] > b[prop] ? 1 : a[prop] == b[prop] ? 0 : 0; };
        var descSort = function (a, b) { return a[prop] > b[prop] ? -1 : a[prop] < b[prop] ? 1 : a[prop] == b[prop] ? 0 : 0; };
        var sortFunc = header.asc() ? ascSort : descSort;
        self.AcsUserInArea.sort(sortFunc);
    };
}

function clickBtnClose() {
    $('#modalAccess').modal('hide');
}

const TimerRefresh = 100000;
function reloadData() {
    //self.acsAreas([]);
    dataGetAcsAreaType();
    setTimeout(reloadData, TimerRefresh);
}


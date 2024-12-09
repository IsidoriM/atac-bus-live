//RDD
function updateHeader() {
    if (_vars != undefined) {
        var headerDevices_Local = "";
        var headerSensors_Local = "";
        var headerAreas_Local = "";
        var headerAlarms_Local = "";
        //Se mi trovo in una ubicazione prendo anche i valori locali
        if (window.location.href.indexOf("ViewLocation.aspx") > -1) {
            if (_locationInfo != undefined) {
                headerDevices_Local = '<a href="Asset.aspx?c=1&l=' + _locationID + '" target="_blank" class="header-pad-float-center">' +
                    _locationInfo.Devices + ' /' + '</a>';
                headerSensors_Local = '<a href="Asset.aspx?c=2&l=' + _locationID + '" target="_blank" class="header-pad-float-center">' +
                    _locationInfo.Sensors + ' /' + '</a>';
                headerAreas_Local = '<a class="header-pad-float-center">' + _locationInfo.Areas +' /' + '</a>';
                headerAlarms_Local = '<a href="Alarms.aspx?&l=' + _locationID + '" target="_blank" class="header-pad-float-center">' + _locationInfo.Alarms +' /' + '</a>';
            }
        }
        var headerDevices = '<i class="fa fa-plug header-pad-float-left" ></i>'+ headerDevices_Local+
            '<a class="header-pad-float-right" href="Asset.aspx?c=1" target="_blank"> ' + _siteInfo.Devices + '</a>';

        var headerSensors = '<i class="fa fa-share-alt header-pad-float-left" ></i>' + headerSensors_Local +
            '<a class="header-pad-float-right" href="Asset.aspx?c=2" target="_blank"> ' + _siteInfo.Sensors + '</a>';

        var headerAreas = '<i class="fa fa-window-restore header-pad-float-left" ></i>'+ headerAreas_Local +
            '<a class="header-pad-float-right" > ' + _siteInfo.Areas + '</a>';

        var headerAlarms ='<i class="fa fa-bullhorn header-pad-float-left" ></i>' + headerAlarms_Local +
            '<a class="header-pad-float-right" href="Alarms.aspx" target="_blank"> ' + _siteInfo.Alarms + '</a>';

        document.getElementById("infoBarDevicesLink").innerHTML = headerDevices;
        document.getElementById("infoBarSensorsLink").innerHTML = headerSensors;
        document.getElementById("infoBarAreasLink").innerHTML = headerAreas;
        document.getElementById("infoBarAlarmsLink").innerHTML = headerAlarms;
    }
}

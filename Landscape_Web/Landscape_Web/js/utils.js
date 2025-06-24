
var emptyImageSrc = "data:image;base64,R0lGODlhAQABAIAAAP///wAAACwAAAAAAQABAAACAkQBADs=";

// string format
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

// get parameter from query string
function getParam(name) {
    var match = RegExp('[?&]' + name + '=([^&]*)').exec(window.location.search);
    return match && decodeURIComponent(match[1].replace(/\+/g, ' '));
}

function getCurrentTime() {
    var currentTime = new Date();

    hour = String("0" + currentTime.getHours()).slice(-2);
    min = String("0" + currentTime.getMinutes()).slice(-2);
    sec = String("0" + currentTime.getSeconds()).slice(-2);

    day = currentTime.getDate();
    weekDay = weekDayList[currentTime.getDay()];
    month = monthList[currentTime.getMonth()];

    year = currentTime.getFullYear();
    return weekDay + " " + day + " " + month + " " + year + " " + hour + ":" + min + ":" + sec;
}

function getCurrentTimeServer(t){
    var currentTime = new Date(t);

    hour = String("0" + currentTime.getHours()).slice(-2);
    min = String("0" + currentTime.getMinutes()).slice(-2);
    sec = String("0" + currentTime.getSeconds()).slice(-2);

    day = currentTime.getDate();
    weekDay = weekDayList[currentTime.getDay()];
    month = monthList[currentTime.getMonth()];

    year = currentTime.getFullYear();
    return weekDay + " " + day + " " + month + " " + year + " " + hour + ":" + min + ":" + sec;
}

function getCurrentDate(addDays) {
    var date = new Date();

    if (addDays)
        date.setDate(date.getDate() + addDays);

    return date.formatDate(dateFormatString);
}

function dateDay(jsonDateString) {
    if (!jsonDateString)
        return "";

    if (jsonDateString.indexOf("Z") > -1)
        jsonDateString = jsonDateString.slice(0, -1);

    var str = jsonDateString.split("T");
    var date = str[0].split("-");
    var time = str[1].split(":");
    var date = new Date(date[0], date[1] - 1, date[2], time[0], time[1], time[2], 0);

    return date.formatDate(dateFormatString);
}

function httpGetDate(jsonDateString) {
    // "MMddyyyyHHmmss"
    if (!jsonDateString)
        return "";

    if (jsonDateString.indexOf("Z") > -1)
        jsonDateString = jsonDateString.slice(0, -1);

    var str = jsonDateString.split("T");
    var date = str[0].split("-");
    var time = str[1].split(":");
    var d = new Date(date[0], date[1] - 1, date[2], time[0], time[1], time[2], 0);

    return ("0" + (d.getMonth() + 1)).slice(-2) +
        ("0" + d.getDate()).slice(-2) +
        d.getFullYear() +
        ("0" + d.getHours()).slice(-2) +
        ("0" + d.getMinutes()).slice(-2) +
        ("0" + d.getSeconds()).slice(-2);
}

function httpGetDateFromDate(d) {
    // "MMddyyyyHHmmss"
    if (!d)
        return "";

    return ("0" + (d.getMonth() + 1)).slice(-2) +
        ("0" + d.getDate()).slice(-2) +
        d.getFullYear() +
        ("0" + d.getHours()).slice(-2) +
        ("0" + d.getMinutes()).slice(-2) +
        ("0" + d.getSeconds()).slice(-2);
}

function fullDate(jsonDateString) {
    if (!jsonDateString)
        return "";

    if (jsonDateString.indexOf("Z") > -1)
        jsonDateString = jsonDateString.slice(0, -1);
    if (jsonDateString.indexOf("+") > -1)
        jsonDateString = jsonDateString.split("+")[0];

    var str = jsonDateString.split("T");
    var date = str[0].split("-");
    var time = str[1].split(":");
    var date = new Date(date[0], date[1] - 1, date[2], time[0], time[1], time[2], 0);

    return date.formatDate(dateTimeFormatString)
}

function smallDate(jsonDateString) {
    if (!jsonDateString)
        return "";

    if (jsonDateString.indexOf("Z") > -1)
        jsonDateString = jsonDateString.slice(0, -1);

    var str = jsonDateString.split("T");
    var date = str[0].split("-");
    var time = str[1].split(":");
    var date = new Date(date[0], date[1] - 1, date[2], time[0], time[1], time[2], 0);

    return date.formatDate(smallDateTimeFormatString)
}

function hourMinuteDate(jsonDateString) {
    if (!jsonDateString)
        return "";

    if (jsonDateString.indexOf("Z") > -1)
        jsonDateString = jsonDateString.slice(0, -1);

    var str = jsonDateString.split("T");
    var date = str[0].split("-");
    var time = str[1].split(":");
    var date = new Date(date[0], date[1] - 1, date[2], time[0], time[1], time[2], 0);
    return date.formatDate(timeFormatString)
}

function isDateFormat(format) {
    upper = format.toUpperCase();

    if (upper.indexOf("D") > -1 && format.indexOf("M") > -1 && upper.indexOf("Y") > -1)
        return true;

    return false;
}

function dateParse(jsonDateString) {

    if (!jsonDateString)
        return null;

    str = jsonDateString.split("T");
    var date = str[0].split("-");
    var time = str[1].split(":");
    return new Date(date[0], date[1] - 1, date[2], time[0], time[1], time[2], 0);
}

function dateFormat(dateString, format) {
    if (!dateString || dateString == "")
        return "";

    try {
        var templ = "{0}-{1}-{2}T{3}:{4}:{5}.000"; // "2016-01-01T23:28:56.782Z"
        var d = new Date.parseString(dateString, format);
        day = ("0" + d.getDate()).slice(-2);
        month = ("0" + (d.getMonth() + 1)).slice(-2);
        year = d.getFullYear();
        hour = ("0" + d.getHours()).slice(-2);
        minute = ("0" + d.getMinutes()).slice(-2);
        second = ("0" + d.getSeconds()).slice(-2);
    }
    catch (e) {
        return "";
    }

    return templ.format(year, month, day, hour, minute, second);
}

function jsDateToJSON(date) {
    return new Date(date.getTime() - (date.getTimezoneOffset() * 60000)).toJSON();
}

function colorLum(hex, lum) {
    hex = String(hex).replace(/[^0-9a-f]/gi, '');
    if (hex.length < 6) {
        hex = hex[0] + hex[0] + hex[1] + hex[1] + hex[2] + hex[2];
    }
    lum = lum || 0;

    var rgb = "#", c, i;
    for (i = 0; i < 3; i++) {
        c = parseInt(hex.substr(i * 2, 2), 16);
        c = Math.round(Math.min(Math.max(0, c + (c * lum)), 255)).toString(16);
        rgb += ("00" + c).substr(c.length);
    }

    return rgb;
}

function getBase64Data(dataURI) {
    var BASE64_MARKER = ';base64,';
    var base64Index = dataURI.indexOf(BASE64_MARKER) + BASE64_MARKER.length;
    var base64 = dataURI.substring(base64Index);
    return base64;
}

function isInt(value) {
    if (isNaN(value)) {
        return false;
    }
    var x = parseFloat(value);
    return (x | 0) === x;
}

function isFloat(n) {
    return !isNaN(parseFloat(n)) && isFinite(n);
}

function isHexColor(value) {
    var r = /^#(?:[0-9a-f]{3}){1,2}$/i;
    return r.test(value);
}

function isHour(value) {
    //hh:mm:ss
    var r = /^([01]?[0-9]|2[0-3]):[0-5][0-9]:[0-5][0-9]$/;
    return r.test(value);
}

function isHourShort(value) {
    //hh:mm
    var r = /^([01]?[0-9]|2[0-3]):[0-5][0-9]$/;
    return r.test(value);
}

function isMinuteShort(value) {
    //hh:mm
    var r = /^([01]?[0-9][0-9]):[0-5][0-9]$/;
    return r.test(value);
}

function isDate(value) {
    var r = /^((0[1-9]|[12][0-9]|3[01])[/](0[1-9]|1[012])[/](19|20)[0-9]{2})$/;
    return r.test(value);
}

function truncText(text, max) {
    return text.substr(0, max) + (text.length > max ? "(...)" : "");
}

function textFromHTML(html) {
    return $("<div>" + html + "</div>").text()
}

function fileIcon(fileName) {
    var found = false;
    var ext = fileName.split('.').pop();;

    if (ext == "ai" || ext == "avi" || ext == "css" || ext == "csv" || ext == "dbf" || ext == "doc" ||
        ext == "dwg" || ext == "exe" || ext == "fla" || ext == "html" || ext == "iso" || ext == "jpg" ||
        ext == "mp3" || ext == "mp4" || ext == "pdf" || ext == "png" || ext == "ppt" || ext == "psd" ||
        ext == "rtf" || ext == "svg" || ext == "txt" || ext == "xls" || ext == "xml" || ext == "zip" ||
        ext == "bmp") {
        return "img/fileType/" + ext + ".png";
    }
    else {
        return "img/fileType/file.png";
    }
}

function arrayObjDistinct(arr, fn) {
    var unique = {};
    var distinct = [];
    arr.forEach(function (x) {
        var key = fn(x);
        if (!unique[key]) {
            distinct.push(x);
            unique[key] = true;
        }
    });
    return distinct;
}

function replaceAll(str, cerca, sostituisci) {
    return str.split(cerca).join(sostituisci);
}

function replaceEmpty(json, defaultStr) {
    return json.map(function (el) {
        Object.keys(el).forEach(function (key) {
            //el[key] = el[key] || defaultStr;

            el[key] = el[key] == undefined ? null : el[key];
        });
        return el;
    });
}

//convert JSON object to string without skipping items with 'undefined' values (usefull with binded objects)
function jsonBindingStringify(obj) {
    return JSON.stringify(ko.toJS(obj),
        function (k, v) {
            if (v === undefined)
                return null;
            return v;
        });
}

function cloneJSObj(obj) {
    return JSON.parse(jsonBindingStringify(obj))
}

$(window).resize(function () {
    $(window).trigger("window:resize")
})

Array.prototype.sumGroupBy = function (name, sumName) {
    var returnArr = [];
    var obj = this;
    for (var x = 0; x < obj.length; x++) {
        if ((function (source) {
            if (returnArr.length == 0) {
                return true;
            } else {
                for (var y = 0; y < returnArr.length; y++) {
                    var isThere = [];
                    if (!name || returnArr[y][name] == source[name]) {
                        returnArr[y][sumName] = parseInt(returnArr[y][sumName]) + parseInt(source[sumName]);
                        return false;
                    } else {
                        isThere.push(source);
                    }
                }
                if (isThere.length > 0) returnArr.push(source);
                return false;
            }
        })(obj[x])) {
            returnArr.push(obj[x]);
        }
    }
    return returnArr;
}

function zingTouchAllowEvents(r) {
    r.preventDefault = false;
    document.body.addEventListener('touchmove', function (e) {
        e = e || window.event;
        var target = e.target || e.srcElement;
        e.returnValue = false;
        e.cancelBubble = true;
        if (e.preventDefault) {
            e.stopPropagation();
        }
        return false;
    }, false);
};

function goToDevicePage(device, newTab) {
    var openNewTab = newTab;
    _api("GetList", "Page", "PageGet", "0/" + device.DeviceID + "/0/0/0",
        function getPage(result) {
            if (result.length > 0) {
                if (openNewTab)
                    window.open("DevicePage.aspx?id=" + device.DeviceID, "_blank");
                else
                    document.location = "DevicePage.aspx?id=" + device.DeviceID;
            }
            else if (streamingDeviceTypeID.indexOf(device.DeviceTypeID) > -1) {
                if (device.MultiAttribStatePriorityID == 1 || device.MultiAttribStatePriorityID == 3)
                    $.alert(msgNoStreaming, { type: 'error', closeTime: 4000 });
                else {
                    if ($.cookie("multicastStreaming") == "True")
                        startStreaming(device.DeviceID);
                    else
                        startLiteStreaming(device.DeviceID);
                }
            }
            else if (device.DeviceSubLocationID > 0 && device.DeviceSubLocationID != locationID)
                document.location = "ViewLocation.aspx?id=" + device.DeviceSubLocationID + "&pageDevID=" + device.DeviceID;
            else if (device.DeviceSubLocationID == 0 && device.DevicePageUrl.indexOf(".aspx") != -1)
                document.location = device.DevicePageUrl;
            else
                $.alert(msgNoDevicePage, { type: 'info', closeTime: 4000 });
        }, null, true);
}

function goToDeviceLocation(device) {
    if (device.DeviceSubLocationID > 0 && device.DeviceSubLocationID != locationID)
        document.location = "ViewLocation.aspx?id=" + device.DeviceSubLocationID;
    else
        document.location = "ViewLocation.aspx?id=" + device.LocationID;
}

function isTouchDevice() {
    var prefixes = ' -webkit- -moz- -o- -ms- '.split(' ');
    var mq = function (query) {
        return window.matchMedia(query).matches;
    }

    if (('ontouchstart' in window) || window.DocumentTouch && document instanceof DocumentTouch) {
        return true;
    }

    var query = ['(', prefixes.join('touch-enabled),('), 'heartz', ')'].join('');
    return mq(query);
}

function mapItemCopy(oldItem, newItem) {
    for (var p in oldItem)
        if (typeof oldItem[p] === "function")
            eval("oldItem." + p + "(newItem." + p + ")");
}

var throttle = function (func, limit) {
    var wait = false;
    return function () {
        if (wait)
            return;
        var context = this, args = arguments;
        func.apply(context, args);
        wait = true;
        setTimeout(function () {
            wait = false;
        }, limit);
    }
};

function b64toBlob(b64Data, contentType, sliceSize) {
    contentType = contentType || '';
    sliceSize = sliceSize || 512;

    var byteCharacters = atob(b64Data);
    var byteArrays = [];

    for (var offset = 0; offset < byteCharacters.length; offset += sliceSize) {
        var slice = byteCharacters.slice(offset, offset + sliceSize);

        var byteNumbers = new Array(slice.length);
        for (var i = 0; i < slice.length; i++) {
            byteNumbers[i] = slice.charCodeAt(i);
        }

        var byteArray = new Uint8Array(byteNumbers);

        byteArrays.push(byteArray);
    }

    var blob = new Blob(byteArrays, { type: contentType });
    return blob;
}

function b64ToBlobUrl(b64Data) {

    var b64 = b64Data;
    var i = b64Data.indexOf("base64,");

    if (i > -1)
        b64 = b64Data.substring(i + 7, b64Data.length - 1);

    var blob = b64toBlob(b64, 'image');
    var urlCreator = window.URL || window.webkitURL;
    var imageUrl = urlCreator.createObjectURL(blob);

    return imageUrl;
}

function padZero(str, len) {
    len = len || 2;
    var zeros = new Array(len).join('0');
    return (zeros + str).slice(-len);
}

//RDD
function invertColor(hex, bw) {
    if (hex.indexOf('#') === 0) {
        hex = hex.slice(1);
    }
    // convert 3-digit hex to 6-digits.
    if (hex.length === 3) {
        hex = hex[0] + hex[0] + hex[1] + hex[1] + hex[2] + hex[2];
    }
    if (hex.length !== 6) {
        throw new Error('Invalid HEX color.');
    }
    var r = parseInt(hex.slice(0, 2), 16),
        g = parseInt(hex.slice(2, 4), 16),
        b = parseInt(hex.slice(4, 6), 16);
    if (bw) {
        // http://stackoverflow.com/a/3943023/112731
        return (r * 0.299 + g * 0.587 + b * 0.114) > 150//186
            ? '#000000'
            : '#FFFFFF';
    }
    // invert color components
    r = (255 - r).toString(16);
    g = (255 - g).toString(16);
    b = (255 - b).toString(16);
    // pad each with zeros and return
    return "#" + padZero(r) + padZero(g) + padZero(b);
}

function getRandomID() {
    var text = "";
    var possible = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

    for (var i = 0; i < 16; i++)
        text += possible.charAt(Math.floor(Math.random() * possible.length));

    return text;
}

function currentTenantName() {
    var i = _vars.Tenants.map(function (e) { return e.TenantID; }).indexOf(_vars.TenantID);

    if (i != -1)
        return _vars.Tenants[i].TenantName;
    else
        return "?";
}

// sostituisce caratteri speciali per non interrompere la url durante le GET

function safeParam(inputString) {
    if (inputString)
        return inputString.replace(/\//g, '~');
    else
        return inputString;
}

function controlCloseOfBootbox(result) {
    let clickedButton = $(".bootbox.modal button[data-bb-handler='cancel']:focus");
    if (result === null && clickedButton.length == 0) {
        //console.log("Il pulsante 'X' è stato cliccato!");
        return true;
    }
    return false;
}

function isValidPassword(password) {
    return /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).{8,}$/.test(password);
}
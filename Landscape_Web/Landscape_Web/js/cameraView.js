
var _camViewCount = 0;
var _camViewActiveCount = 0;
var _selectedCamDeviceID = null;
var _selectedViewID = null;
var _selectedPatrolID = null;
var _selectedPatrolTime = null;
var _selectedFullScreen = false;
var _camViewWaiting = null;
var _ptzCommandTypeID = 1;
var _snapCommandTypeID = 2;
var _playCommandTypeID = 3;
var _clipCommandTypeID = 5;
var _camViewFullScreen = false;

function startStreaming(deviceID, viewID, patrolID, patrolTime, fullScreenMode) {
    _camViewCount++;
    _camViewActiveCount++;
    _selectedCamDeviceID = deviceID;
    _selectedPatrolID = typeof (patrolID) == "undefined" ? 0 : patrolID;
    _selectedPatrolTime = typeof (patrolTime) == "undefined" ? 0 : patrolTime;
    _selectedViewID = typeof (viewID) == "undefined" ? 0 : viewID;
    _selectedFullScreen = fullScreenMode && !screenfull.isFullscreen;

    if (_selectedFullScreen)
        screenfull.toggle();
        
    $('body').append($("<div id='divContainerCamView" + _camViewCount + "'/>").
        load('controls/cameraView.html?' + $.cookie("Version"), function () {
            var camView = new cameraView();
        }));
}

function cameraView() {
    var cv = this;
    cv.test = getRandomID();
    cv.camUrl = null;
    cv.snapshotTime = null;
    cv.frameResult = null;
    cv.offlineSrc = null;
    cv.playTimer = null;
    cv.snapshotTimer = null;
    cv.checkStreamTimer = null;
    cv.mouseMoveTimer = null;
    cv.frameTimer = null;
    cv.patrolBarTimer = null;
    cv.playClientID = "";
    cv.aliveTimer = null;
    cv.streamName = "";
    cv.streamQuality = 80;
    cv.camViewIndex = -1;
    cv.selectedCamDeviceID = 0;
    cv.selectedViewID = 0;
    cv.selectedPatrolID = 0;
    cv.selectedPatrolTime = 0;
    cv.oldSelectedViewID = 0;
    cv.selectedPlayTime = null;
    cv.camViewFullScreen = null;
    cv.patrolList = null;
    cv.patrolIndex = 0;
    cv.patrolTimer = 0;
    cv.lastFrameRequestTime = 0;
    cv.lastFrameReceivedTime = 0;
    cv.lastFrameLatency = 0;
    cv.frameMaxLatency = 400;
    cv.camAutoCurrentMode = 2;
    cv.camGetFrameEnabled = true;
    cv.enableAdaptive = true;
    cv.camFullScreenEnabled = false;
    cv.camWindowWidth = null;
    cv.camWindowHeight = null;
    cv.camWindowLeft = 5;
    cv.camWindowTop = 5;
    cv.verticalOffset = 3;
    cv.horizontalOffset = 10;
    cv.camPrevLeft = null;
    cv.camPrevTop = null;
    cv.camPrevHeight = null;
    cv.camPrevWidth = null;
    cv.imgWidth = null;
    cv.imgHeight = null;
    cv.camRects = [];
    cv.camPtz = false;
    cv.ptzClicking = false;
    cv.ptzMouseDown = false;
    cv.ptzCommandPresent = null;
    cv.playDateShown = false;
    cv.startPlayback = false;
    cv.ptzLastCmd = null;
    cv.ptzLastCmdDevID = null;
    cv.clipMode = false;
    cv.patrolEnabled = false;
    cv.patrolElapsed = 0;
    //cv.prevPatrolIndex = 0;
    cv.playbackStreamName = null;
    cv.redraw = false;
    cv.checkStreamTimeout = null;

    _addCommandClosedListener(commandClosed);

    function getPatrolView(result) {
        cv.patrolList = result;
        nextPatrol();
    }

    function patrolBar() {

        if (!cv || !cv.patrolEnabled)
            return;

        var total = cv.patrolList.length * cv.selectedPatrolTime * 1000;
        var percent = ((100 / total) * cv.patrolElapsed);

        $(".progress").show();
        $("[name=camViewBar][data-index=" + cv.camViewIndex + "]").css("width", percent + "%");
        cv.patrolElapsed += 1000;
    }

    function nextPatrol() {

        var nextItem;
        var nextPatrolIndex;

        if (!cv || !cv.patrolEnabled || !cv.patrolList)
            return;

        if (cv.patrolIndex > cv.patrolList.length - 1)
            cv.patrolIndex = 0;

        if (cv.patrolIndex + 1 > cv.patrolList.length - 1)
            nextPatrolIndex = 0;
        else
            nextPatrolIndex = cv.patrolIndex + 1;

        if (cv.patrolIndex == 0) {
            clearInterval(cv.patrolBarTimer);
            clearInterval(cv.patrolTimer);
            cv.patrolElapsed = 1000;
            patrolBar();
            cv.patrolBarTimer = setInterval(patrolBar, 1000);
            cv.patrolTimer = setInterval(function () {
                nextPatrol();
            }, cv.selectedPatrolTime * 1000);
        }

        var item = cv.patrolList[cv.patrolIndex];
        nextItem = cv.patrolList[nextPatrolIndex];

        if (item.ViewID) {
            cv.selectedViewID = item.ViewID;
            cv.oldSelectedViewID = item.ViewID;
            cv.selectedCamDeviceID = 0;
        }
        else if (item.CamDeviceID > 0) {
            cv.selectedViewID = 0;
            cv.selectedCamDeviceID = item.CamDeviceID;
        }

        cv.patrolIndex++;
        cv.camWindowWidth = 0;
        getCameraFrame();

        if (!cv.patrolEnabled)
            return;

        setTimeout(function () {
            if (cv)
                _api("GetObjObj", "Stream", "StreamAlive", {
                    CamDeviceID: nextItem.CamDeviceID,
                    ViewID: nextItem.ViewID,
                    Playback: false,
                    ClientID: cv.playClientID
               });
        }, (cv.selectedPatrolTime - 4) * 1000);

    }

    function startPatrol(patrolID) {
        removeOthersCamWindows();//nel caso della ronda chiudo se presenti altre finestre
        _api("GetList", "PatrolView", "PatrolViewGet", patrolID, getPatrolView);
    }

    function downloadVideo(filename, url) {
        var element = document.createElement('a');
        element.setAttribute('href', url);
        element.setAttribute('download', filename);
        element.style.display = 'none';
        document.body.appendChild(element);
        element.click();
        document.body.removeChild(element);
    }

    function commandClosed(command) {
        if (command.CommandTypeID == _ptzCommandTypeID &&
            command.CommandParams.indexOf("S") > -1 /*&&
            command.CommandDeviceID == cv.selectedCamDeviceID*/) {
            cv.ptzClicking = false;
            $("[name = 'divCamPtz'][data-index=" + cv.camViewIndex + "]").attr("src", "img/ptz/PTZ.png");
        }
        else if (command.CommandTypeID == _clipCommandTypeID) {
            var params = JSON.parse(command.CommandParams);
            var btn = $(".divCamClip[data-file='" + params.DownloadFileName + "']");
            if (btn.length) {
                if (params.ReturnError)
                    $.alert("DOWLOAD FALLITO: " + params.ReturnError);
                else
                    downloadVideo(params.FileName, "GetFile.aspx?v=" + params.FileName + "&n=" + params.DownloadFileName);

                btn.removeClass("playBlink");
                btn.attr("data-file", "");
                btn.attr("title", "Scarica filmato");
            }
        }
    }

    function camFrameGet(result) {
        var playbackMode = false;

        if (!cv)
            return;

        if (!result || result.Url == null || result.Url == "") {
            document.body.style.cursor = "default";
            clearTimeout(cv.aliveTimer);
            clearTimeout(cv.frameTimer);
            _camViewWaiting = false;
            $.alert("ERRORE: VERIFICARE CHE CI SIA ALMENO UN DISPATCHER ATTIVO");
            return;
        }

        if (cv.selectedPlayTime && cv.startPlayback) {
            cv.startPlayback = false;
            playbackMode = true;

            var params = {
                ClientID: cv.playClientID,
                StartDate: cv.selectedPlayTime
            };

            var cmdResult = _sendCommand(cv.selectedCamDeviceID, _playCommandTypeID, JSON.stringify(params), true);
            if (cmdResult < 0)
                $.alert(msgSendCommandError);

        }

        cv.streamName = result.StreamName;
        var img = $("[name = 'divCamView'][data-index=" + cv.camViewIndex + "]");
        cv.camUrl = result.Url + "/?q=" + cv.streamQuality + "&i=" + cv.playClientID + "&d=" + new Date().getTime();
        cv.frameResult = result;

        var fsTitle = $("[name = 'divFullScreenTitle'][data-index=" + cv.camViewIndex + "]");
        var wTitle = $("[name = 'tdCamViewTitle'][data-index=" + cv.camViewIndex + "]");

        if ($(fsTitle).html() != cv.streamName)
            $(fsTitle).html(cv.streamName);

        if ($(wTitle).html() != cv.streamName)
            $(wTitle).html(cv.streamName);

        img.attr('src', cv.camUrl).one('load', function () {

            if (cv.clipMode)
                return;

            console.log("IMAGE LOADED");

            $("[name = 'divCamViewEmpty'][data-index=" + cv.camViewIndex + "]").hide();
            img.show();

            if (!cv.camWindowWidth || playbackMode || cv.redraw) {

                cv.camPtz = cv.frameResult.Ptz;
                clearTimeout(cv.aliveTimer);
                cv.imgWidth = ($(window).width() * (cv.selectedViewID ? 0.3 : 0.25)) | 0;
                cv.imgHeight = cv.frameResult.Height / (cv.frameResult.Width / cv.imgWidth);

                if (!cv.camWindowWidth || cv.redraw) {

                    $("[name = 'divCamViewEmpty'][data-index=" + cv.camViewIndex + "]").attr("src", "img/camOffline.jpg");
                    $("[name = 'divCamWindow'][data-index=" + cv.camViewIndex + "]").fadeIn(200);

                    if (!cv.camFullScreenEnabled) {
                        $("[name = 'divCamView'][data-index=" + cv.camViewIndex + "]")[0].style.width = cv.imgWidth + "px";
                        $("[name = 'divCamView'][data-index=" + cv.camViewIndex + "]")[0].style.height = cv.imgHeight + "px";
                        $("[name = 'divCamViewEmpty'][data-index=" + cv.camViewIndex + "]")[0].style.width = cv.imgWidth + "px";
                        $("[name = 'divCamViewEmpty'][data-index=" + cv.camViewIndex + "]")[0].style.height = cv.imgHeight + "px";

                        camSavePrevPosition();
                    }

                    if (!cv.redraw) {
                        cv.camWindowWidth = $("[name = 'divCamWindow'][data-index=" + cv.camViewIndex + "]").outerWidth();
                        cv.camWindowHeight = $("[name = 'divCamWindow'][data-index=" + cv.camViewIndex + "]").outerHeight();
                    }
                    else {
                        cv.redraw = false;
                    }
                  
                    if (!cv.camFullScreenEnabled)
                        $("[name = 'divCamWindow'][data-index=" + cv.camViewIndex + "]").each(function () {
                            $(this).resizable({
                                alsoResize: $(this).find('[name = "divCamView"], [name = "divCamViewEmpty"]'),
                                aspectRatio: (cv.camWindowWidth) / cv.camWindowHeight,
                                minWidth: cv.camWindowWidth,
                                maxWidth: $(window).width() * 0.65,
                                stop: function () {
                                    camSavePrevPosition();
                                }
                            });
                        });
                }

                document.body.style.cursor = "default";
                _camViewWaiting = false;
                clearTimeout(cv.playTimer);

                if (cv.selectedViewID) {
                    getViewCam();
                    $("[name = 'divCamViewLayout'][data-index=" + cv.camViewIndex + "]").show();
                }
                else {
                    $("[name = 'divCamViewLayout'][data-index=" + cv.camViewIndex + "]").hide();
                }
                
                camFullScreen(cv.camFullScreenEnabled);
            }
        });

        cv.camGetFrameEnabled = true;
    }

    function getCameraFrame() {
        if ((!cv.selectedCamDeviceID && !cv.selectedViewID) || !cv.camGetFrameEnabled)
            return;

        cv.camGetFrameEnabled = false;

        if (!cv.aliveTimer)
            cv.aliveTimer = setTimeout(function () {

                if (!cv.camWindowWidth) {
                    clearInterval(cv.frameTimer);
                    clearTimeout(cv.aliveTimer);
                    clearInterval(cv.checkStreamTimer);
                    //   document.body.style.cursor = "default";
                    $.alert("Videocamera non disponibile");
                }

            }, 20000);

        _api("GetObjObj",
            "Stream", "StreamAlive", {
                CamDeviceID: cv.selectedCamDeviceID,
                ViewID: cv.selectedViewID,
                Playback: cv.selectedPlayTime ? true : false,
                ClientID: cv.playClientID
            },
            camFrameGet);
    }

    function checkStream() {

        var img = $(".divCamView[data-index=" + cv.camViewIndex + "]")[0];
        var empty = $(".divCamViewEmpty[data-index=" + cv.camViewIndex + "]")[0];

        if (!img) {
            //finestra rimossa (es. dalla ronda) quindi faccio il dispose di tutto
            closeCamWindow();
            return;
        }

        if (img.naturalWidth == 0) {
          
            if (!cv.checkStreamTimeout)
                cv.checkStreamTimeout = setTimeout(function () {
                    $(img).hide();
                    $(empty).show();
                }, 100);
        }
        else {
            clearTimeout(cv.checkStreamTimeout);
            cv.checkStreamTimeout = null;
            $(img).show();
            $(empty).hide();
        }
    }

    function drawLayout() {
        var rect;
        var x, y, w, h;
        var cls = cv.camFullScreenEnabled ? "LabelFullScreenCam" : "LabelViewCam";
        var cnt = $("[name = 'divCamViewLayout'][data-index=" + cv.camViewIndex + "]");
        var ptz = "<img name='divCamPtz' class='camPtz' src='img/ptz/PTZ.png' data-index='" + cv.camViewIndex + "' style='display:none; position:absolute; width:80px; top:95%; left:50%; opacity:0.7; transform: translate(-50%, -90%)' draggable='false' />";
        var frame = "<img name='divCamFrame' class='camPtzFrame' src='img/ptz/frame.png' style='display:none; position:absolute; width:3vw; top:50%; left:50%; opacity:0.6; transform: translate(-50%, -50%)' draggable='false' />";
        var snap = "<img name='divCamSnap' class='divCamSnap' data-index='" + cv.camViewIndex + "' src='img/ptz/snapshot.png' title='Snapshot' style='display:none; height:1.2vw; bottom:2%; right:0.5vw; position:absolute; opacity:0.6' />";
        var clip = "<img name='divCamClip' class='divCamClip' data-index='" + cv.camViewIndex + "' src='img/ptz/download.png' title='Scarica filmato' style='display:none; height:1.2vw; bottom:2%; right:2.5vw; position:absolute; opacity:0.6' />";
        cnt.empty();

        $(cv.camRects).each(function (i) {
            rect = this;
            w = rect.ViewLayoutRectWidth + "%";
            h = rect.ViewLayoutRectHeight + "%";
            x = rect.ViewLayoutRectX + "%";
            y = rect.ViewLayoutRectY + "%";
            cnt.append($("<div data-devid='" + rect.ViewCamCamDeviceID + "' data-index='" + cv.camViewIndex + "' style='position:absolute; border: 2px solid black' class='rectCamView' name='" + rect.ViewCamViewLayoutRectID + "'>" +
                            (rect.Ptz ? ptz : "") +
                            (rect.Ptz ? frame : "") +
                            snap +
                            clip +
                            "<div data-deviceName='" + rect.DeviceName + "' class='" + cls + "'>" + rect.DeviceName + "</div>" +
                        "</div>").
                        css({ top: y, left: x, width: w, height: h }));
        });
    }

    function inRange(x, min, size) {
        size = size ? size : 25;
        return x >= min && x <= min + size;
    }

    function commandGet(result) {
        cv.ptzCommandPresent = result.length > 0;
    }

    function ptzMouse(deviceID, obj, clickMode, direction) {

        if (clickMode == "D") {
            $(obj).attr("src", "img/ptz/PTZ_" + direction + "c.png");
            cmdResult = _sendCommand(deviceID, _ptzCommandTypeID, direction, true);
            if (cmdResult < 0) {
                $.alert(msgSendCommandError);
            }
            else {
                cv.ptzLastCmd = direction;
                cv.ptzLastCmdDevID = deviceID;
            }

        }
        else {
            $(obj).attr("src", "img/ptz/PTZ_" + direction + ".png");
        }
    }

    function ptzIcon(deviceID, obj, x, y, clickMode) {

        var s = 0.8; //se divCamPtz width = 100px allora s=1

        if (inRange(x, 4 * s) && inRange(y, 7 * s))
            ptzMouse(deviceID, obj, clickMode, "TL");
        else if (inRange(x, 65 * s) && inRange(y, 7 * s))
            ptzMouse(deviceID, obj, clickMode, "TR");
        else if (inRange(x, 4 * s) && inRange(y, 64 * s))
            ptzMouse(deviceID, obj, clickMode, "BL");
        else if (inRange(x, 65 * s) && inRange(y, 64 * s))
            ptzMouse(deviceID, obj, clickMode, "BR");
        else if (inRange(x, 29 * s, 40 * s) && inRange(y, 0, 20 * s))
            ptzMouse(deviceID, obj, clickMode, "T");
        else if (inRange(x, 29 * s, 40 * s) && inRange(y, 76 * s))
            ptzMouse(deviceID, obj, clickMode, "B");
        else if (inRange(x, 0, 20 * s) && inRange(y, 29 * s, 40 * s))
            ptzMouse(deviceID, obj, clickMode, "L");
        else if (inRange(x, 78 * s) && inRange(y, 29 * s, 40 * s))
            ptzMouse(deviceID, obj, clickMode, "R");
        else if (inRange(x, 26 * s, 20 * s) && inRange(y, 40 * s, 20 * s))
            ptzMouse(deviceID, obj, clickMode, "P");
        else if (inRange(x, 52 * s, 20 * s) && inRange(y, 40 * s, 20 * s))
            ptzMouse(deviceID, obj, clickMode, "M");
        else
            $(obj).attr("src", "img/ptz/PTZ.png");
    }

    function download(filename, data) {
        var element = document.createElement('a');
        element.setAttribute('href', 'data:image/jpeg;base64,' + encodeURIComponent(data));
        element.setAttribute('download', filename);
        element.style.display = 'none';
        document.body.appendChild(element);
        element.click();
        document.body.removeChild(element);
    }

    function snapshotGet(result) {

        if (result == -1)
            return;

        _camViewWaiting = false;
        document.body.style.cursor = "default";
        clearInterval(cv.snapshotTimer);
        download("Snapshot.jpeg", result.Image);
    }

    function getSnapshot(CommandID) {
        var now = new Date();
        if (now - cv.snapshotTime > 20000) {
            document.body.style.cursor = "default";
            clearInterval(cv.snapshotTimer);
            _camViewWaiting = false;
        }

        _api("GetObj", "Stream", "GetSnapshot", CommandID, snapshotGet);
    }

    function dtStartChanged(ev) {
        $(this).datepicker("hide");
        if (typeof ev.date == "undefined")
            return;
        $(this)[0].value = ev.date.format("dd/MM/yyyy");
    }

    function PlaybackDialog() {

        var now = new Date();
        var date = ("0" + now.getDate()).slice(-2) + "/" +
                    ("0" + (now.getMonth() + 1)).slice(-2) + "/" +
                    now.getFullYear();

        var frm_str = '<form id="some-form">'
                        + '<div class="form-group">'
                        + '<label for="date">Data inizio</label>'
                        + '<input class="playbackDate span2 form-control input-sm" size="16" type="text" value="' + date + '">'
                        + '<label for="date" style="margin-top:15px">Ora inizio (hh:mm:ss)</label>'
                        + '<input class="playbackTime span2 form-control input-sm" size="16" type="text" value="00:00:00">'
                        + '</div>'
                    + '</form>';

        var object = $('<div/>').html(frm_str).contents();

        object.find('.playbackDate').datepicker({
            format: dateFormatString,
            language: "it",
            autoclose: true,
            todayHighlight: true,
            toggleActive: false
        }).on('hide', dtStartChanged);

        object.find('.playbackDate').inputmask("99/99/9999");
        object.find('.playbackTime').inputmask("99:99:99");
        return object
    }

    function ClipDialog() {

        var now = new Date();
        var date = ("0" + now.getDate()).slice(-2) + "/" +
                    ("0" + (now.getMonth() + 1)).slice(-2) + "/" +
                    now.getFullYear();

        var frm_str = '<form id="some-form">'
                        + '<div class="form-group">'
                        + '<label for="date" style="margin-bottom:0;">Data inizio</label>'
                        + '<input class="clipDate span2 form-control input-sm" size="16" type="text" value="' + date + '">'
                        + '<label style="margin-top:15px; margin-bottom:0;">Ora inizio (hh:mm:ss)</label>'
                        + '<input class="clipTime span2 form-control input-sm" size="16" type="text" value="00:00:00">'
                        + '<label style="margin-top:15px; margin-bottom:0;">Durata (mm:ss)</label>'
                        + '<input class="clipTimeEnd span2 form-control input-sm" size="16" type="text" value="01:00">'
                        + '<label for="date" style="margin-top:15px">Nome del file</label>'
                        + '<input class="clipFile span2 form-control input-sm" size="16" type="text" value="">'
                        + '</div>'
                    + '</form>';

        var object = $('<div/>').html(frm_str).contents();

        object.find('.clipDate').datepicker({
            format: dateFormatString,
            language: "it",
            autoclose: true,
            todayHighlight: true,
            toggleActive: false
        }).on('hide', dtStartChanged);

        object.find('.clipDate').inputmask("99/99/9999");
        object.find('.clipTime').inputmask("99:99:99");
        object.find('.clipTimeEnd').inputmask("99:99");

        setTimeout(function () {
            object.find(".clipTimeEnd").keyup();
        }, 600);

        return object
    }

    function closePlayback() {
        $("[name = 'divCamPlayBlink'][data-index=" + cv.camViewIndex + "]").hide();
        document.body.style.cursor = "default";
        cv.selectedPlayTime = null;
        _camViewWaiting = false;
    }

    function hideCamControls() {
        $('.camViewPausePatrol').fadeOut(200);
        $('.divCamSnap').fadeOut(200);
        $('.divCamClip:not(.playBlink)').fadeOut(200);
        $('.divCamPlay').fadeOut(200);
        $('.camPtz').fadeOut(200);
        $('.camPtzFrame').fadeOut(200);
    }

    function startMouseMoveTimeout() {
        clearTimeout(cv.mouseMoveTimer);
        cv.mouseMoveTimer = setTimeout(function () {
            if (cv && !cv.ptzMouseDown)
                hideCamControls();
        }, 4000);
    }

    function startListeners() {
        $('body').keydown(function (e) {
            // l'utente ha premuto ESC e si è in fullscreen ma senza aver utilizzato screenfull
            // es. la pagina è stata caricata automaticamente e non con un click dall'utente
            // quindi non scatterebbe l'evento fullScreenChange

            if (!cv || e.keyCode != 27 || !screenfull)
                return;

            var cam = $("[name = 'divCamWindow'][data-index=" + cv.camViewIndex + "]");

            screenfull.isFullscreen = false;
            fullScreenChange();
        });

        $(document).on('dblclick', ".divCamView[data-index=" + cv.camViewIndex + "]", function () {

            if (cv.camFullScreenEnabled || cv.selectedViewID)
                return;

            camSavePrevPosition();
            camFullScreen(true);
            if (screenfull && screenfull.enabled)
                screenfull.toggle();
        });

        $(document).on('click', ".camViewPausePatrol[data-index=" + cv.camViewIndex + "]", function () {

            if (cv.patrolEnabled) {
                $(this).attr('src', 'img/ptz/play.png');
                $(this).attr('title', 'Riprendi la ronda');
                cv.patrolEnabled = false;
            }
            else {
                $(this).attr('src', 'img/ptz/pause.png');
                $(this).attr('title', 'Interrompi la ronda');
               // $(".divCamView[data-index=" + cv.camViewIndex + "]").trigger("mousemove");
                hideCamControls();
                cv.patrolIndex = 0;
                cv.patrolEnabled = true;
                nextPatrol();
            }
        });

        $(document).on('change', ".ddlCamViewQuality[data-index=" + cv.camViewIndex + "]", function (e) {
            updateAutoMode();
        });

        $(document).on('click', "[name = 'imgCamFullScreen'][data-index=" + cv.camViewIndex + "]", function () {
            camSavePrevPosition();
            camFullScreen(!cv.camFullScreenEnabled);
            if (screenfull && screenfull.enabled)
                screenfull.toggle();
        });

        $(document).on('mousedown', "[name = 'divCamPlayBlink'][data-index=" + cv.camViewIndex + "]", function () {
            closePlayback();
        });

        $(document).on('mousedown', "[name = 'btnBackView'][data-index=" + cv.camViewIndex + "]", function () {
            $("[name = 'divFullScreenTitle'][data-index=" + cv.camViewIndex + "]").html("ATTENDERE...");
            $("[name = 'divFullScreenTitle'][data-index=" + cv.camViewIndex + "]").css('text-decoration', 'underline');
            $("[name = 'divCamViewLayout'][data-index=" + cv.camViewIndex + "]").hide();
            $("[name = 'divCamView'][data-index=" + cv.camViewIndex + "]").hide();

            $(".camPtzFrame").hide();
            $(".camPtz").hide();
            $(".divCamPlay").hide();
            $(".divCamSnap").hide();
            $(".divCamClip:not(.playBlink)").hide();

            //document.body.style.cursor = "wait";
            $("[name = 'divCamPlayBlink'][data-index=" + cv.camViewIndex + "]").hide();
            cv.selectedPlayTime = null;
            cv.selectedCamDeviceID = 0;
            cv.selectedViewID = cv.oldSelectedViewID;
            //cv.camWindowWidth = 0;
            cv.redraw = true;
            getCameraFrame();

            //causa la minimizzazione (è necessario?)
            //setTimeout(function () {
            //    var camView = $("[name = 'divCamView'][data-index=" + cv.camViewIndex + "]");
            //    $(camView)[0].style.width = "100%";
            //    $(camView)[0].style.height = "";
            //}, 2000);

            $("[name = 'btnBackView'][data-index=" + cv.camViewIndex + "]").hide();

        });

        $(document).on('click', "[name = 'imgCamClose'][data-index=" + cv.camViewIndex + "]", function () {
            closeCamWindow();
        });

        $(document).on('mouseleave', ".divCamView[data-index=" + cv.camViewIndex + "]", function (e) {

            if (e.relatedTarget != null && e.relatedTarget &&
                (e.relatedTarget.className == "camPtz" ||
                e.relatedTarget.className == "divCamClip" ||
                e.relatedTarget.className == "divCamSnap" ||
                e.relatedTarget.className == "divCamPlay" ||
                e.relatedTarget.className == "camPtzFrame" ||
                e.relatedTarget.className == "divCamContainer"))
                return;

            $(this).parent().find('.camPtz').fadeOut(200);
            $(this).parent().find('.camPtzFrame').fadeOut(200);
            $(this).parent().find('.divCamSnap').fadeOut(200);
            $(this).parent().find('.divCamClip:not(.playBlink)').fadeOut(200);
            $(this).parent().find('.divCamPlay').fadeOut(200);
        });

        $(document).on('mousemove', ".rectCamView[data-index=" + cv.camViewIndex + "]", function (e) {

            startMouseMoveTimeout();

            if (cv.selectedPatrolID > 0) {
                if ($("[name = 'btnBackView'][data-index=" + cv.camViewIndex + "]").is(":visible"))
                    $(".camViewPausePatrol[data-index=" + cv.camViewIndex + "]").fadeOut(300);
                else
                    $(".camViewPausePatrol[data-index=" + cv.camViewIndex + "]").fadeIn(300);
            }

            if (cv.patrolEnabled)
                return;

            cv.ptzClicking = false;
            $(this).find('.divCamClip').fadeIn(300);
            $(this).find('.divCamSnap').fadeIn(300);
            $(this).find('.divCamPlay').fadeIn(300);
            $(this).css('border-color', "#AAAAAA");

            if (cv.selectedPlayTime)
                return;

            if ($(this).outerHeight() > 150) {
                $(this).find('.camPtz').fadeIn(300);
                $(this).find('.camPtzFrame').fadeIn(300);
            }

        });

        $(document).on('mousemove', ".divCamView[data-index=" + cv.camViewIndex + "]", function (e) {

            startMouseMoveTimeout();
            if (cv.selectedViewID > 0)
                return;

            if (cv.selectedPatrolID > 0) {

                if($("[name = 'btnBackView'][data-index=" + cv.camViewIndex + "]").is(":visible"))
                    $(".camViewPausePatrol[data-index=" + cv.camViewIndex + "]").fadeOut(300);
                else
                    $(".camViewPausePatrol[data-index=" + cv.camViewIndex + "]").fadeIn(300);
            }

            if (cv.patrolEnabled)
                return;

            $(this).parent().find('.divCamClip').fadeIn(300);
            $(this).parent().find('.divCamSnap').fadeIn(300);
            $(this).parent().find('.divCamPlay').fadeIn(300);
            

            if (!cv.camPtz || cv.selectedPlayTime)
                return;

            cv.ptzClicking = false;
            $(this).parent().find('.camPtz').attr("src", "img/ptz/PTZ.png");
            $(this).parent().find('.camPtz').fadeIn(300);
            $(this).parent().find('.camPtzFrame').fadeIn(300);
        });

        $(document).on('keyup', ".clipTimeEnd, .clipTime, .clipDate", function (e) {
            if (!cv || !cv.playbackStreamName)
                return;

            var btn = $(this).parent().parent().parent().parent().parent().find("button");
            //var camClip = $(btn).parent().parent().parent().parent().parent().find(".divCamClip");
            var date = $(this).parent().find('.clipDate')[0].value;
            var time = $(this).parent().find('.clipTime')[0].value;
            var timeEnd = $(this).parent().find('.clipTimeEnd')[0].value;
            var clipFile = $(this).parent().find('.clipFile')[0];
            var streamName = cv.playbackStreamName;
            streamName = replaceAll(streamName, "/", "_");
            streamName = replaceAll(streamName, "\\", "_");
            streamName = replaceAll(streamName, " ", "_");
            streamName = replaceAll(streamName, ".", "_");
            streamName = replaceAll(streamName, ",", "_");

            if (!isDate(date) || !isHour(time) || !isMinuteShort(timeEnd))
                return;
            
            var dateTime = dateFormat(date + " " + time, dateTimeFormatString);
            var duration = ((timeEnd.substring(0, 2) * 60) | 0) + (timeEnd.substring(3) | 0);
            var fileName = replaceAll(dateTime, ":", "_");

            fileName = replaceAll(fileName, "-", "_");
            fileName = fileName.replace("T", "_").replace(".000Z", "");
            fileName = streamName + "_" + fileName + ".mp4";

            clipFile.value = fileName;
        });

        $(document).on('mousedown', ".divCamClip[data-index=" + cv.camViewIndex + "]", function (e) {
            if (_camViewWaiting)
                return;

            if ($(this).attr('data-index') != cv.camViewIndex)
                return

            var btn = $(this);
            if (btn.attr("data-file"))
                return;

            var devName = btn.parent().find("div[data-deviceName]");
            var camClip = btn.parent().find(".divCamClip");
            var streamName = cv.selectedViewID && devName.length ? devName.attr("data-deviceName") : cv.streamName;
            var devID = $(this).parent()[0].className == "rectCamView" ?
                        $(this).parent().attr('data-devid') : cv.selectedCamDeviceID;

            cv.playbackStreamName = streamName;

            bootbox.dialog({
                message: ClipDialog,
                title: "<img src='img/ptz/download.png' style='height:2vh; margin-top:-3px'/>&nbsp;DOWNLOAD VIDEO&nbsp;" + streamName,
                onEscape: true,
                buttons: {
                    main: {
                        label: "OK",
                        className: "btn-primary",
                        callback: function () {
                            var date = $(this).find('.clipDate')[0].value;
                            var time = $(this).find('.clipTime')[0].value;
                            var timeEnd = $(this).find('.clipTimeEnd')[0].value;
                            var txtFile = $(this).find('.clipFile')[0].value;

                            if (!isDate(date)) {
                                bootbox.alert("Data inizio non valida");
                                return;
                            }

                            if (!isHour(time)) {
                                bootbox.alert("Ora inizio non valida");
                                return;
                            }

                            if (!isMinuteShort(timeEnd) || timeEnd == "00:00") {
                                bootbox.alert("Durata non valida");
                                return;
                            }

                            if (txtFile == "") {
                                bootbox.alert("Nome file non valido");
                                return;
                            }

                            var clipClientID = getRandomID();
                            var dateTime = dateFormat(date + " " + time, dateTimeFormatString);
                            var duration = ((timeEnd.substring(0, 2) * 60) | 0) + (timeEnd.substring(3) | 0);

                            var params = {
                                StartDate: dateTime,
                                DurationSec: duration,
                                FileName: clipClientID + ".mp4",
                                DownloadFilename: txtFile,
                                ClientID: clipClientID
                            };

                            var cmdResult = _sendCommand(devID, _clipCommandTypeID, JSON.stringify(params), true, true);

                            if (cmdResult < 0) {
                                $.alert(msgSendCommandError);
                            }
                            else {
                                camClip.attr("data-file", params.DownloadFilename);
                                btn.addClass("playBlink");
                                btn.attr("title", "Esportazione in corso... Attendere...");
                                setTimeout(function () { btn.show(); }, 2000);
                            }

                        }
                    }
                }
            });
        });

        $(document).on('mousedown', ".camPtz[data-index=" + cv.camViewIndex + "]", function (e) {

            if (cv.ptzClicking)
                return;

            var devID = $(this).parent()[0].className == "rectCamView" ?
                        $(this).parent().attr('data-devid') : cv.selectedCamDeviceID;

            cv.ptzMouseDown = true;
            cv.ptzClicking = true;
            var offset = $(this).offset();
            var x = (e.pageX - offset.left) | 0;
            var y = (e.pageY - offset.top) | 0;
            ptzIcon(devID, this, x, y, "D");
        });

        $(document).on('mouseup', "body", mouseUp);

        $(document).on('mouseup', ".camPtz[data-index=" + cv.camViewIndex + "]", function (e) {
            var devID = $(this).parent()[0].className == "rectCamView" ?
                        $(this).parent().attr('data-devid') : cv.selectedCamDeviceID;

            var offset = $(this).offset();
            var x = (e.pageX - offset.left) | 0;
            var y = (e.pageY - offset.top) | 0;
            ptzIcon(devID, this, x, y, "U");
        });

        $(document).on('dblclick', ".camPtz[data-index=" + cv.camViewIndex + "]", function (e) {
            e.stopPropagation();
        });

        $(document).on('mouseleave', ".rectCamView[data-index=" + cv.camViewIndex + "]", function (e) {
            if (e.relatedTarget && e.relatedTarget.className &&
                (e.relatedTarget.className == "camPtz" /*||
                e.relatedTarget.className.indexOf("modal") > -1*/))
                return;

            $(this).find('.camPtz').fadeOut(200);
            $(this).find('.camPtzFrame').fadeOut(200);
            $(this).find('.divCamSnap').fadeOut(200);
            $(this).find('.divCamClip:not(.playBlink)').fadeOut(200);
            $(this).find('.divCamPlay').fadeOut(200);
            $(this).css('border-color', "black");
            $(this).find('.camPtz').attr("src", "img/ptz/PTZ.png");
        });

        $(document).on('mousedown', ".divCamSnap[data-index=" + cv.camViewIndex + "]", function (e) {

            if (_camViewWaiting)
                return;

            var devID = $(this).parent()[0].className == "rectCamView" ?
                        $(this).parent().attr('data-devid') : cv.selectedCamDeviceID;

            var snapResult = _sendCommand(devID,
                                            _snapCommandTypeID,
                                            cv.selectedPlayTime ? cv.playClientID : "",
                                            true);

            if (snapResult < 0)
                $.alert(msgSendCommandError);

            cv.snapshotTime = new Date();
            _camViewWaiting = true;
            //document.body.style.cursor = "wait";

            cv.snapshotTimer = setInterval(getSnapshot, 500, snapResult);
        });

        $(document).on("keyup", ".playbackDate[data-index=" + cv.camViewIndex + "], .playbackTime[data-index=" + cv.camViewIndex + "]", function (e) {
            if (e.which == 13)
                $(".bootbox .btn-primary").click();
        });

        $(document).on('mousedown', ".divCamPlay[data-index=" + cv.camViewIndex + "]", function (e) {
            if (_camViewWaiting)
                return;

            var devID = $(this).parent()[0].className == "rectCamView" ?
                        $(this).parent().attr('data-devid') : cv.selectedCamDeviceID;

            bootbox.dialog({
                message: PlaybackDialog,
                title: "<img src='img/ptz/playback.png' style='height:1.5vh; margin-top:-3px'/>&nbsp;PLAYBACK&nbsp;" + cv.streamName,
                onEscape: true,
                buttons: {
                    main: {
                        label: "OK",
                        className: "btn-primary",
                        callback: function () {
                            var date = $(this).find('.playbackDate')[0].value;
                            var time = $(this).find('.playbackTime')[0].value;

                            if (!isDate(date)) {
                                bootbox.alert("Data non valida");
                                return;
                            }

                            if (!isHour(time)) {
                                bootbox.alert("Ora non valida");
                                return;
                            }

                            var dateTime = dateFormat(date + " " + time, dateTimeFormatString);
                            $("[name = 'divCamView'][data-index=" + cv.camViewIndex + "]").attr("src", cv.offlineSrc);
                            _camViewWaiting = true;
                            cv.playClientID = getRandomID();
                            cv.selectedViewID = 0;
                            cv.selectedCamDeviceID = devID;
                            cv.selectedPlayTime = dateTime;
                            cv.startPlayback = true;
                            getCameraFrame();
                            document.body.style.cursor = "wait";
                            $("[name = 'divCamPlayBlink'][data-index=" + cv.camViewIndex + "]").delay(4000).fadeIn(4000);
                            $("[name = 'divFullScreenTitle'][data-index=" + cv.camViewIndex + "]").html("ATTENDERE...");
                            $(".camPtzFrame").hide();
                            $(".camPtz").hide();

                            cv.playTimer = setTimeout(function () {
                                if (_camViewWaiting) {
                                    closePlayback();
                                    $.alert("REGISTRAZIONE NON DISPONIBILE");
                                }
                            }, 10000);
                        }
                    }
                }
            });
        });

        $(document).on('dblclick', ".rectCamView[data-index=" + cv.camViewIndex + "]", function () {
            var rectID = $(this).attr('name');

            if (!cv.camRects)
                return;

            var rect = cv.camRects.filter(function (x) {
                return x.ViewCamViewLayoutRectID == rectID;
            })[0];

            if (cv.camFullScreenEnabled) {
                //document.body.style.cursor = "wait";
                cv.selectedViewID = 0;
                cv.selectedCamDeviceID = rect.ViewCamCamDeviceID;
                cv.redraw = true;
                getCameraFrame();
                var camView = $("[name = 'divCamView'][data-index=" + cv.camViewIndex + "]");
                $("[name = 'btnBackView'][data-index=" + cv.camViewIndex + "]").show();
                $("[name = 'divFullScreenTitle'][data-index=" + cv.camViewIndex + "]").css('text-decoration', 'none');
                $(".camViewPausePatrol[data-index=" + cv.camViewIndex + "]").fadeOut(300);
            }
            else {
                startStreaming(rect.ViewCamCamDeviceID);
            }

        });

        $(document).on('click', "[name = 'divFullScreenTitle'][data-index=" + cv.camViewIndex + "]", function () {

            if ($("[name = 'btnBackView'][data-index=" + cv.camViewIndex + "]").is(":visible"))
                return;

            pos = $(this).offset();

            if ($('#selectView').is(":visible"))
                selectViewClose();
            else
                selectViewShow(pos.left + 5, pos.top + 20);
        });

        $(document).on('mousedown', ".playbackDate[data-index=" + cv.camViewIndex + "]", function (e) {
            if (cv.playDateShown) {
                $(this).datepicker('hide');
                cv.playDateShown = false;
            }
            else {
                $(this).datepicker('show');
                cv.playDateShown = true;
            }
        });

        $(document).on('mousemove', ".camPtz[data-index=" + cv.camViewIndex + "]", function (e) {
            if (cv.ptzClicking)
                return;

            var devID = $(this).parent()[0].className == "rectCamView" ?
                       $(this).parent().attr('data-devid') : cv.selectedCamDeviceID;

            var offset = $(this).offset();
            var x = (e.pageX - offset.left) | 0;
            var y = (e.pageY - offset.top) | 0;
            ptzIcon(devID, this, x, y, "");
        });

        $(document).on('change', "#ddlSelectView", ddlSelectViewChange);
    }

    function ddlSelectViewChange() {

        if (window.innerHeight != screen.height ||
            !_selViewViewModel.selViewID() ||
            _selViewSelecting ||
            !cv ||
            !_camViewFullScreen)
            return;

        $('#ddlSelectView').hide();
        selectViewClose();
        $("[name = 'divCamViewLayout'][data-index=" + cv.camViewIndex + "]").hide();
        $("[name = 'divCamView'][data-index=" + cv.camViewIndex + "]").hide();
        //document.body.style.cursor = "wait";

        var view = _selViewViewModel.views().filter(function (x) { return x.ViewID == _selViewViewModel.selViewID() })[0];

        if (view.ViewID < 100000) {
            cv.patrolEnabled = false;
            cv.selectedViewID = view.ViewID;
            cv.oldSelectedViewID = cv.selectedViewID;
            cv.selectedPatrolID = 0;
            $(".camViewPausePatrol[data-index=" + cv.camViewIndex + "]").fadeOut(300);
            $(".camViewPausePatrol[data-index=" + cv.camViewIndex + "]").attr('src', 'img/ptz/pause.png');
            $(".progress").hide();
        }
        else {
            
            cv.selectedViewID = 0;
            cv.selectedPatrolID = view.ViewID - 100000;
            cv.patrolEnabled = true;
            cv.selectedPatrolTime = view.PatrolTime;
            startPatrol(cv.selectedPatrolID);
        }

        cv.selectedCamDeviceID = 0;
        cv.camWindowWidth = 0;
        getCameraFrame();
        $("[name = 'divFullScreenTitle'][data-index=" + cv.camViewIndex + "]").html("ATTENDERE...");
    }

    function mouseUp() {

        if (cv && cv.ptzLastCmd) {
            cv.ptzMouseDown = false;
            var cmdResult = _sendCommand(cv.ptzLastCmdDevID, _ptzCommandTypeID, cv.ptzLastCmd + "S", true);
            if (cmdResult < 0)
                $.alert(msgSendCommandError);
        }
    }

    function viewCamget(result) {
        cv.camRects = result;
        drawLayout();
    }

    function getViewCam() {
        _api("GetList", "ViewCam", "ViewCamGet", cv.selectedViewID, viewCamget);
    }

    function cameraViewStart() {
        cv.camViewIndex = _camViewCount;
        if (!_selectedCamDeviceID && !_selectedViewID && !_selectedPatrolID)
            return;

        $("[name = 'divCamWindow'][data-index='new']").attr("data-index", cv.camViewIndex);
        $("[name = 'divCamWindow'][data-index=" + cv.camViewIndex + "] *").attr("data-index", cv.camViewIndex);

        cv.frameTimer = setInterval(function () { getCameraFrame(); }, 500);
        cv.checkStreamTimer = setInterval(function () { checkStream(); }, 500);
        cv.selectedCamDeviceID = _selectedCamDeviceID;
        cv.selectedViewID = _selectedViewID;
        cv.oldSelectedViewID = _selectedViewID;
        cv.selectedPatrolID = _selectedPatrolID;
        cv.selectedPatrolTime = _selectedPatrolTime;
        cv.camWindowTop += cv.verticalOffset * _camViewActiveCount;
        cv.camWindowLeft += cv.horizontalOffset * _camViewActiveCount;
        cv.selectedFullScreen = _selectedFullScreen;
        getCameraFrame();
        showCamWindow();

        if (cv.selectedPatrolID) {
            cv.patrolEnabled = true;
            $.alert("PREMERE (ESC) PER CHIUDERE", { type: 'success' });
            startPatrol(cv.selectedPatrolID);
        }
    };

    function showCamWindow() {
        //document.body.style.cursor = "wait";
        _camViewWaiting = true;

        if (typeof hideAllPopOver != "undefined")
            hideAllPopOver();

        $("[name = 'ddlCamViewQuality'][data-index=" + cv.camViewIndex + "]").selectedIndex = 0;
        updateAutoMode();

        $("[name = 'divCamWindow'][data-index=" + cv.camViewIndex + "]").draggable({
            cancel: '.camPtz, .formInput',
            stop: function () {
                camSavePrevPosition();
            }
        });

        camFullScreen(false);
        startListeners(cv);
    };

    function unbindAll() {
        $(document).off('dblclick', ".divCamView[data-index=" + cv.camViewIndex + "]");
        $(document).off('change', ".ddlCamViewQuality[data-index=" + cv.camViewIndex + "]");
        $(document).off('click', "[name = 'imgCamFullScreen'][data-index=" + cv.camViewIndex + "]");
        $(document).off('mousedown', "[name = 'divCamPlayBlink'][data-index=" + cv.camViewIndex + "]");
        $(document).off('mousedown', "[name = 'btnBackView'][data-index=" + cv.camViewIndex + "]");
        $(document).off('click', "[name = 'imgCamClose'][data-index=" + cv.camViewIndex + "]");
        $(document).off('mouseleave', ".divCamView[data-index=" + cv.camViewIndex + "]");
        $(document).off('mouseleave', ".rectCamView[data-index=" + cv.camViewIndex + "]");
        $(document).off('mousemove', ".rectCamView[data-index=" + cv.camViewIndex + "]");
        $(document).off('mousemove', ".divCamView[data-index=" + cv.camViewIndex + "]");
        $(document).off('mousedown', ".divCamClip[data-index=" + cv.camViewIndex + "]");
        $(document).off('mousedown', ".camPtz[data-index=" + cv.camViewIndex + "]");
        $(document).off('mouseup', "body", mouseUp);
        $(document).off('mouseup', ".camPtz[data-index=" + cv.camViewIndex + "]");
        $(document).off('dblclick', ".camPtz[data-index=" + cv.camViewIndex + "]");
        $(document).off('mousedown', ".divCamSnap[data-index=" + cv.camViewIndex + "]");
        $(document).off("keyup", ".playbackDate[data-index=" + cv.camViewIndex + "], .playbackTime[data-index=" + cv.camViewIndex + "]");
        $(document).off('mousedown', ".divCamPlay[data-index=" + cv.camViewIndex + "]");
        $(document).off('dblclick', ".rectCamView[data-index=" + cv.camViewIndex + "]");
        $(document).off('click', "[name = 'divFullScreenTitle'][data-index=" + cv.camViewIndex + "]");
        $(document).off('mousedown', ".playbackDate[data-index=" + cv.camViewIndex + "]");
        $(document).off('mousemove', ".camPtz[data-index=" + cv.camViewIndex + "]");
        $(document).off('change', "#ddlSelectView", ddlSelectViewChange);
        $(document).off('click', ".camViewPausePatrol[data-index=" + cv.camViewIndex + "]");

        if (screenfull)
            document.removeEventListener(screenfull.raw.fullscreenchange, fullScreenChange);

        _delCommandClosedListener(commandClosed);
    }

    function removeOthersCamWindows() {
        $("[name=divCamWindow][data-index!=" + cv.camViewIndex + "]").remove();
    }

    function closeCamWindow() {

        if (cv.selectedPlayTime) {
            var params = {
                ClientID: cv.playClientID,
                StartDate: cv.selectedPlayTime
            };
        }

        if (screenfull && cv.camFullScreenEnabled)
            screenfull.toggle();

        clearInterval(cv.frameTimer);
        clearInterval(cv.checkStreamTimer);
        clearTimeout(cv.aliveTimer);
        clearInterval(cv.patrolBarTimer);
        clearTimeout(cv.patrolBarTimer);
        clearTimeout(cv.patrolTimer);

        _camViewActiveCount--;
        cv.patrolIndex = 0;
        //_camViewCount--;
        unbindAll();
        $("[name = 'divCamView'][data-index=" + cv.camViewIndex + "]").attr("src", "img/camOffline.jpg");
        $("[name=divCamWindow][data-index=" + cv.camViewIndex + "]").remove();
        cv = null;
    }

    function updateAutoMode() {
        var sel = $(".ddlCamViewQuality[data-index=" + cv.camViewIndex + "]")[0];
        cv.streamQuality = sel.value | 0;
    }

    function camSavePrevPosition() {

        if (cv.camFullScreenEnabled)
            return;

        var w = $("[name = 'divCamWindow'][data-index=" + cv.camViewIndex + "]");
        cv.camPrevLeft = w[0].style.left;
        cv.camPrevTop = w[0].style.top;
        cv.camPrevWidth = w.outerWidth();
        cv.camPrevHeight = w.outerHeight();
        var i = $("[name = 'divCamView'][data-index=" + cv.camViewIndex + "]");
        cv.imgPrevWidth = i.outerWidth();
        cv.imgPrevHeight = i.outerHeight();
    }

    function camFullScreen(enable) {
        var camLabel = $(".LabelViewCam");
        var fsLabel = $(".LabelFullScreenCam");
        var divWindow = $("[name = 'divCamWindow'][data-index=" + cv.camViewIndex + "]");
        var trQuality = $(divWindow).find('#trQuality');
        var trTitle = $(divWindow).find('#divCamWindowTitle');
        var camView = $("[name = 'divCamView'][data-index=" + cv.camViewIndex + "]");
        var camEmpty = $("[name = 'divCamViewEmpty'][data-index=" + cv.camViewIndex + "]");
        var fsTitle = $("[name = 'divFullScreenTitle'][data-index=" + cv.camViewIndex + "]");
        var camCont = $("[name = 'divCamContainer'][data-index=" + cv.camViewIndex + "]")[0];
        var btnBack = $("[name = 'btnBackView'][data-index=" + cv.camViewIndex + "]");

        _camViewFullScreen = enable;
        
        if (enable) {
            $(divWindow)[0].style.left = 0;
            $(divWindow)[0].style.top = 0;
            $(divWindow)[0].style.backgroundColor = "black";
            $("[name=divCamWindow][data-index!=" + cv.camViewIndex + "]").css("z-index", "");

            if ($(divWindow).data('uiDraggable'))
                $(divWindow).draggable('disable');

            camLabel.removeClass('LabelViewCam').addClass('LabelFullScreenCam');

            // NOTA: in fullscreen per ora si assume che le telecamere siano 16:9
            if ((screen.width / cv.imgWidth) < (screen.height / cv.imgHeight)) {
                $(camView)[0].style.width = screen.width + "px";
                var height = cv.imgHeight * (screen.width / cv.imgWidth);
                $(camView)[0].style.height = height + "px";
            }
            else {
                $(camView)[0].style.width = screen.width + "px";
                $(camView)[0].style.height = screen.height + "px";
            }

            $(camEmpty)[0].style.width = screen.width + "px";
            $(camEmpty)[0].style.height = screen.height + "px";

            $(divWindow)[0].className = "WindowFullScreen";

            $(trTitle).hide();
            $(trQuality).hide();

            $(fsTitle)[0].style.top = "2%"; //posizionamento al disotto del nome della telecamera
            $(fsTitle).html(cv.streamName);
            $(fsTitle).show();
        }
        else {
            
            if (cv.camPrevLeft) {
                $(divWindow)[0].style.left = cv.camPrevLeft;
                $(divWindow)[0].style.top = cv.camPrevTop;
            }
            else {
                $(divWindow)[0].style.left = cv.camWindowLeft + "%";
                $(divWindow)[0].style.top = cv.camWindowTop + "%";
            }

            if (cv.camPrevWidth) {
                $(divWindow)[0].style.width = cv.camPrevWidth;
                $(divWindow)[0].style.height = cv.camPrevHeight;
               // $(divWindow)[0].style.height = "";
                $(camView)[0].style.width = cv.imgPrevWidth + "px";
                $(camView)[0].style.height = cv.imgPrevHeight + "px";

                $(camEmpty)[0].style.width = cv.imgPrevWidth + "px";
                $(camEmpty)[0].style.height = cv.imgPrevHeight + "px";
            }

            $(trTitle).show();
            $(divWindow)[0].className = "WindowDark";
            $(divWindow)[0].style.backgroundColor = "";
            $("[name=divCamWindow]").css("z-index", "9999");

            camCont.style.height = "";
            btnBack.hide();
            fsTitle.css('text-decoration', 'underline');
            fsLabel.removeClass('LabelFullScreenCam').addClass('LabelViewCam');

            if ($(divWindow).data('uiDraggable')) {
                $(divWindow).draggable('enable');
            }

            $(fsTitle).hide();
            $(trQuality).show();
        }
        
        cv.camFullScreenEnabled = enable;
    }

    function fullScreenChange() {
        if (!screenfull)
            return;

        if (!screenfull.isFullscreen) {
            camFullScreen(false);
            if (cv.selectedFullScreen || cv.selectedPatrolID > 0)
                closeCamWindow();
        }
    }

    if (screenfull)
        document.addEventListener(screenfull.raw.fullscreenchange, fullScreenChange, false);

    cameraViewStart();

    if (cv.selectedFullScreen)
        camFullScreen(true);
}

function resizeImg(img, width, height) {
    var c = document.createElement('canvas');
    var ctx = c.getContext('2d');
    c.width = width;
    c.height = height;
    ctx.drawImage(img, 0, 0, width, height);
    var scaledImg = new Image();
    scaledImg.onload = function () {
        document.body.appendChild(scaledImg);
    }
    return c.toDataURL();
}



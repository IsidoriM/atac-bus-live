
var calendarLanguage = "§§TEXT/calendarLanguage";
var datePickerLanguage = "§§TEXT/datePickerLanguage";
var dateFormatString = "§§TEXT/dateFormatString";
var dateFormatNumericString = "§§TEXT/dateFormatNumericString";
var timeFormatString = "§§TEXT/timeFormatString";
var dateTimeFormatString = "§§TEXT/dateTimeFormatString";
var smallDateTimeFormatString = "§§TEXT/smallDateTimeFormatString";
var selCaption = "§§TEXT/selCaption";
var selCaptionOptional = "§§TEXT/selCaptionOptional";
var selCaptionAll = "§§TEXT/selCaptionAll";
var msgDataUpdated = "§§TEXT/msgDataUpdated";
var msgDataUpdateError = "§§TEXT/msgDataUpdateError";
var msgItemDeleteConfirm = "§§TEXT/msgItemDeleteConfirm";
var msgItemFind = "§§TEXT/msgItemFind";
var msgItemFindColumn = "§§TEXT/msgItemFindColumn";
var msgAlertElementsOnTable = "§§TEXT/msgAlertElementsOnTable";
var msgLoginAD = "§§TEXT/msgLoginAD";


var bootBox_Remove_One = "§§TEXT/bootboxRemoveOne";
var bootBox_Remove_All = "§§TEXT/bootboxRemoveAll";
var bootBox_Apply_One = "§§TEXT/bootboxApplyOne";
var bootBox_Apply_Selected = "§§TEXT/bootboxApplySelected";

var bootBox_Select_All = "§§TEXT/bootboxSelectAll";
var bootBox_Deselect_All = "§§TEXT/bootboxDeselectAll";
var bootBox_EmptyField_Label = "§§TEXT/bootboxCheckboxEmpty"
 

var tree_Selected_Tenant = "§§TEXT/SELECT_TENANT";


var msgItemNotFound = "§§TEXT/msgItemNotFound";
var msgSendCommandError = "§§TEXT/msgSendCommandError";
var msgCommandFails = "§§TEXT/msgCommandFails";
var msgCommandUnsent = "§§TEXT/msgCommandUnsent";
var msgNoDevicePage = "§§TEXT/msgNoDevicePage";
var msgSignalRFailed = "§§TEXT/msgSignalRFailed";
var msgNoStreaming = "§§TEXT/msgNoStreaming";

var msgUnlockButton = "§§TEXT/msgUnlockButton";
var msgUnlockLogin = "§§TEXT/msgUnlockLogin";
var msgUnlockUsername = "§§TEXT/msgUnlockUsername";
var msgUnlockPassword = "§§TEXT/msgUnlockPassword";
var msgUnlockDone = "§§TEXT/msgUnlockDone";
var msgUnlockFailed = "§§TEXT/msgUnlockFailed";


var statePriorityList = ko.observableArray([{ StatePriorityID: 1, StatePriorityName: '§§PRIORITY/PRIORITY_1' },
                                            { StatePriorityID: 2, StatePriorityName: '§§PRIORITY/PRIORITY_2' },
                                            { StatePriorityID: 3, StatePriorityName: '§§PRIORITY/PRIORITY_3' },
                                            { StatePriorityID: 4, StatePriorityName: '§§PRIORITY/PRIORITY_4' },
                                            { StatePriorityID: 5, StatePriorityName: '§§PRIORITY/PRIORITY_5' },
                                            { StatePriorityID: 6, StatePriorityName: '§§PRIORITY/PRIORITY_6' },
                                            { StatePriorityID: 7, StatePriorityName: '§§PRIORITY/PRIORITY_7' }]);

var monthList = [   '§§MONTH/MONTH_1',  '§§MONTH/MONTH_2', '§§MONTH/MONTH_3',
                    '§§MONTH/MONTH_4',  '§§MONTH/MONTH_5', '§§MONTH/MONTH_6',
                    '§§MONTH/MONTH_7',  '§§MONTH/MONTH_8', '§§MONTH/MONTH_9',
                    '§§MONTH/MONTH_10', '§§MONTH/MONTH_11', '§§MONTH/MONTH_12'];

var weekDayList = ['§§WEEK/DAY_0', '§§WEEK/DAY_1', '§§WEEK/DAY_2',
                    '§§WEEK/DAY_3', '§§WEEK/DAY_4', '§§WEEK/DAY_5',
                    '§§WEEK/DAY_6'];

var roleList = ['§§ROLE/SUPER_ADMIN','§§ROLE/ADMIN', '§§ROLE/OPERATOR', '§§ROLE/READ_ONLY', '§§ROLE/SYSTEM', '§§ROLE/TECH'];

var roleList_array = [
    { id: 1, role: '§§ROLE/SUPER_ADMIN', color: '#a42318' },      // Rosso
    { id: 2, role: '§§ROLE/ADMIN', color: '#0c54cc' },      // Blu
    { id: 3, role: '§§ROLE/READ_ONLY', color: '#d19c01' }, // Giallo
    { id: 4, role: '§§ROLE/SYSTEM', color: '#000000' },    // Rosso
    { id: 5, role: '§§ROLE/TECH', color: '#A142F4' },       // Viola
    { id: 6, role: '§§ROLE/ACS_OPERATOR', color: '#34A853' },  // Verde
];

var adminRoleID                 = 1;
var operatorRoleID              = 2;
var readOnlyRoleID              = 3;
var systemRoleID                = 4;
var technicianRoleID            = 5;
var acsOperatorRoleID           = 6;


var menuLinkAlarms              = 1;
var menuLinkAlarmsLog           = 2;
var menuLinkTiket               = 3;
var menuLinkStats               = 4;
var menuLinkUserLog             = 5;
var menuLinkConfSys             = 6;
var menuLinkConfAnag            = 7;
var menuLinkAsset               = 8;
var menuLinkSked                = 9;
var menuLinkStatsValue          = 10;
var menuLinkAccessControl       = 11;
var menuLinkStatsCount          = 12;
var menuLinkNotify              = 13;

var menuAdmin = [menuLinkAlarms, menuLinkAlarmsLog, menuLinkTiket, /*menuLinkStats,*/ /*menuLinkStatsValue*/, menuLinkUserLog, menuLinkConfSys, menuLinkConfAnag, menuLinkAsset, menuLinkSked, menuLinkAccessControl, menuLinkStatsCount, menuLinkNotify];
var menuoperator = [/*menuLinkAlarms, menuLinkAlarmsLog, menuLinkTiket, menuLinkStats, /*menuLinkStatsValue*/, menuLinkAccessControl, menuLinkStatsCount, menuLinkConfAnag, menuLinkNotify];
var menuAcsOperator = [/*menuLinkAlarms, menuLinkAlarmsLog, menuLinkTiket, menuLinkStats, menuLinkStatsValue*/, menuLinkAccessControl, menuLinkStatsCount];
var menuReadOnly = [menuLinkAlarms, menuLinkAlarmsLog];
var menuSystemRoleID = [];
var menuTechnician = [menuLinkAlarms, menuLinkAlarmsLog];

var networkAttribID = 7;
var multiAttribValueTypeID      = 13;
var multiAttribDataTypeID       = 5;
var dateTimeDataTypeID          = 4;

var statePriorityMaintenance    = 1;
var statePriorityAlarm          = 2;
var statePriorityOffline        = 3;
var statePriorityFailure        = 4;
var statePriorityExcluded       = 5;
var statePriorityConnected      = 6;
var statePriorityInfo           = 7;

var ticketPriorityLow           = 1;
var ticketPriorityNormal        = 2;
var ticketPriorityMid           = 3;
var ticketPriorityHigh          = 4;

var ticketOpenStatusID          = 1;
var ticketAssignedStatusID      = 2;
var ticketWorkingStatusID       = 3;
var ticketRejectedStatusID      = 4;
var ticketClosedStatusID        = 5;

var alarmActiveStateID          = 1;
var alarmTakenStateID           = 2;
var alarmAssignedStateID        = 3;
var alarmClosedStateID          = 4;

var streamingDeviceTypeID  =    $.cookie("streamingDeviceTypeID") ?
                                [$.cookie("streamingDeviceTypeID").split(",").map(Number)][0] :
                                [];

var streamingCommandTypeID =    $.cookie("streamingCommandTypeID") ? 
                                parseInt($.cookie("streamingCommandTypeID")) :
                                0;

var browserDeviceID        =    $.cookie("browserDeviceID") ? 
                                parseInt($.cookie("browserDeviceID")) :
                                0;

var psimMode               =    $.cookie("psimMode") == "True";

var CamViewErrOffline           = 1;
var CamViewErrInvalidUrl        = 2;
var CamViewErrDenied            = 3;
var CamViewErrGeneric           = 4;
var CamViewErrParams            = 5;
var CamViewErrOutdated          = 6;

var msgCamViewConnecting        = "§§CAM_MSG/msgCamViewConnecting";
var msgCamViewErrOffline        = "§§CAM_MSG/msgCamViewErrOffline";
var msgCamViewErrInvalidUrl     = "§§CAM_MSG/msgCamViewErrInvalidUrl";
var msgCamViewErrDenied         = "§§CAM_MSG/msgCamViewErrDenied";
var msgCamViewErrGeneric        = "§§CAM_MSG/msgCamViewErrGeneric";
var msgCamViewErrParams         = "§§CAM_MSG/msgCamViewErrParams";
var msgCamViewErrOutdated       = "§§CAM_MSG/msgCamViewErrOutdated";

var SMTPServerConfigID          = 1;
var SMTPUsernameConfigID        = 2;
var SMTPPasswordConfigID        = 3;
var SMTPAddressConfigID         = 4;
var SMTPPortConfigID            = 5;
var SMTPSSLConfigID             = 6;
var smsNumberConfigID           = 7;
var smsPwdConfigID              = 8;

var ownerTicketOpenConfigID     = 11;
var ownerTicketAssignConfigID   = 12;
var ownerTicketWorkConfigID     = 13;
var ownerTicketRejectConfigID   = 14;
var ownerTicketCloseConfigID    = 15;
var ownerProcEditConfigID       = 16;
var ownerProcDoneConfigID       = 17;

var assignTicketOpenConfigID    = 18;
var assignTicketAssignConfigID  = 19;
var assignTicketWorkConfigID    = 20;
var assignTicketRejectConfigID  = 21;
var assignTicketCloseConfigID   = 22;
var assignProcEditConfigID      = 23;
var assignProcDoneConfigID      = 24;

var operTicketOpenConfigID      = 25;
var operTicketAssignConfigID    = 26;
var operTicketWorkConfigID      = 27;
var operTicketRejectConfigID    = 28;
var operTicketCloseConfigID     = 29;
var operProcEditConfigID        = 30;
var operProcDoneConfigID        = 31;

var ticketOpenTemplConfigID     = 32;
var ticketAssignTemplConfigID   = 33;
var ticketWorkTemplConfigID     = 34;
var ticketRejectTemplConfigID   = 35;
var ticketCloseTemplConfigID    = 36;
var procEditTemplConfigID       = 37;
var procDoneTemplConfigID       = 38;
var procAlarmTemplConfigID      = 40;
var userChangePwdRequired       = 66;
var badgeAssignedConfigID       = 76;

var ticketTemplLabels =         "§§TEMPL/ticketLabelsTitle<br/><br/>" +
                                "#NumeroTicket<br/>" +
                                "#DataAperturaTicket<br/>" +
                                "#DescrizioneTicket<br/>" +
                                "#PrioritàTicket<br/>" +
                                "#StatoTicket<br/>" +
                                "#NomeDispositivo<br/>" +
                                "#TipoDispositivo<br/>" +
                                "#ModelloDispositivo<br/>" +
                                "#Sito<br/>" +
                                "#Ubicazione<br/>" +
                                "#Attributo<br/>" +
                                "#Allarme<br/>" +
                                "#UsernameMittente<br/>" +
                                "#NomeMittente<br/>" +
                                "#EmailMittente<br/>" +
                                "#TelefonoMittente<br/>" +
                                "#SocietàMittente<br/>" +
                                "#UsernameDestinatario<br/>" +
                                "#NomeDestinatario<br/>" +
                                "#EmailDestinatario<br/>" +
                                "#TelefonoDestinatario<br/>" +
                                "#SocietàDestinatario<br/>";


var procedureTemplLabels        = "§§TEMPL/procLabelsTitle<br/><br/>" +
                                "#NumeroTicket<br/>" +
                                "#NomeProcedura<br/>" +
                                "#DescrizioneProcedura<br/>" +
                                "#StatoProcedura<br/>" +
                                "#NomeDispositivo<br/>" +
                                "#TipoDispositivo<br/>" +
                                "#ModelloDispositivo<br/>" +
                                "#Sito<br/>" +
                                "#Ubicazione<br/>" +
                                "#Attributo<br/>" +
                                "#Allarme<br/>" +
                                "#UsernameUtente<br/>" +
                                "#NomeUtente<br/>" +
                                "#EmailUtente<br/>" +
                                "#TelefonoUtente<br/>" +
                                "#SocietàUtente<br/>";


var userChangePwdLabels =       "§§TEMPL/procLabelsTitle<br/><br/>" +
                                "#UserName<br/>" +
                                "#Nome<br/>" +
                                "#Cognome<br/>" +
                                "#Email<br/>";
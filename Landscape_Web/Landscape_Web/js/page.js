var TOOL_SEL = 0,
    TOOL_CMD = 1,
    TOOL_IMG = 2,
    TOOL_MRK = 3,
    TOOL_LBL = 4,
    TOOL_PNL = 5,
    TOOL_EVT = 6,
    TOOL_GAU = 7,
    TOOL_GAU2 = 8,
    TOOL_STS = 9,
    TOOL_STAFF = 10;

var PROP_TYPE_LENGTH = 1,
    PROP_TYPE_ALIGN = 2,
    PROP_TYPE_COLOR = 3,
    PROP_TYPE_IMG = 4
    PROP_TYPE_TEXT = 5,
    PROP_TYPE_CMD_TYPEID = 6,
    PROP_TYPE_DEVID = 7,
    PROP_TYPE_ATTRID = 8,
    PROP_TYPE_ZINDEX = 9,
    PROP_TYPE_BORDERS = 10,
    PROP_TYPE_DEV_TYPEID = 11,
    PROP_TYPE_BOOL = 12,
    PROP_TYPE_MAX_ROWS = 13,
    PROP_TYPE_ATTRIBS = 14,
    PROP_TYPE_NULL = 15;

var PROP_HALIGN = 1,
    PROP_VALIGN = 2,
    PROP_WIDTH = 3,
    PROP_HEIGHT = 4,
    PROP_X = 5,
    PROP_Y = 6,
    PROP_TEXT = 7
PROP_CMD_TYPEID = 8,
    PROP_DEVID = 9,
    PROP_CMD_PARAMS = 10,
    PROP_COLOR = 11,
    PROP_BGCOLOR = 12,
    PROP_TEXT_SIZE = 13,
    PROP_IMG_SRC = 14,
    PROP_BORD_SIZE = 15,
    PROP_BORD_COLOR = 16,
    PROP_ATTRID = 18,
    PROP_ZINDEX = 19,
    PROP_BORDERS = 20,
    PROP_BORD_RADIO = 21,
    PROP_PADDING = 22,
    PROP_DEV_TYPEID = 23,
    PROP_DEV_PARENT_TYPEID = 24,
    PROP_CLONE_POS_X = 25,
    PROP_CLONE_POS_Y = 26,
    PROP_BKG_IMG_SRC = 27,
    PROP_WRAP_TEXT = 28,
    PROP_MRK_DEVID = 29,
    PROP_MRK_POPOVER = 30,
    PROP_EVT_MAX_ROWS = 31,
    PROP_EVT_CHILD = 33,
    PROP_EVT_ATTRIBS = 34,
    PROP_EVT_LINE_HEIGHT = 35,
    PROP_EVT_IMG_SIZE = 36,
    PROP_EVT_LINE_SPACE = 37,
    PROP_GAU_MIN = 38,
    PROP_GAU_MAX = 39,
    PROP_GAU_LABELS = 40,
    PROP_GAU_COLORS = 41,
    PROP_GAU_TKCOLOR = 42,
    PROP_GAU_VALCOLOR = 43,
    PROP_GAU2_COLORS = 44,
    PROP_GAU2_THICK = 45,
    PROP_GAU2_DECIMALS = 46,
    PROP_GAU2_POINTER = 47,
    PROP_GAU2_DONUT = 48,
    PROP_GAU2_SYMBOL = 49,
    PROP_CMD_CONFIRM = 50,
    PROP_CMD_HIDE = 51,
    PROP_UPD_CMD_TYPEID = 52,
    PROP_CMD_RELOAD_PAGE = 53,
    PROP_STS_CHILD = 54,
    PROP_STS_TIME = 55,
    PROP_STS_LEGEND = 56,
    PROP_MRK_CLICK = 57,
    PROP_TITLE = 58,
    PROP_GO_NEXT = 59,
    PROP_GO_PREV = 60,
    PROP_GO_SAME_MODEL = 61,
    PROP_MRK_PLAN = 62,
    PROP_LEVELS = 63,
    PROP_STF_MAX_TIME = 64,
    PROP_STF_UPD_TIME = 65,
    PROP_LOC = 66,
    PROP_VERT_TEXT = 67;

var pageMarkers = [];
var gauges = [];
var gauges2 = [];
var zIndexNorm = 2;
var zIndexUp = 3;
var zIndexDown = 0;
var markersPopOver = null;
var commandsSent = [];
var commandPresent = null;
var commandIconMs = 2000;
var commandTimeoutMs = 7000;
var updateDisabled = false;
var rendering = false;
var pageViewMode = null;
var _pageDeviceID = null;

var markerObj = function () {
    this.id = -1;
    this.deviceID = -1;
    this.div = null;
    this.left = -1;
    this.top = -1;
    this.nodeLevel = -1;
    this.pageItemID = -1;
};

var toolName = ["?", "§§TOOL/COMMAND", "§§TOOL/IMAGE", "§§TOOL/MARKER", "§§TOOL/LABEL", "§§TOOL/PANEL", "§§TOOL/EVENTS", "§§TOOL/GAUGE_1", "§§TOOL/GAUGE_2", "§§TOOL/STAT", "§§TOOL/STAFF"];

var propsDescr =   [{ propID: PROP_X, propDescr: '§§PROP_DESCR/PROP_X' },
                    { propID: PROP_Y, propDescr: '§§PROP_DESCR/PROP_Y' },
                    { propID: PROP_WIDTH, propDescr: '§§PROP_DESCR/PROP_WIDTH' },
                    { propID: PROP_HEIGHT, propDescr: '§§PROP_DESCR/PROP_HEIGHT' },
                    { propID: PROP_TEXT, propDescr: '§§PROP_DESCR/PROP_TEXT' },
                    { propID: PROP_CMD_TYPEID, propDescr: '§§PROP_DESCR/PROP_CMD_TYPEID' },
                    { propID: PROP_DEVID, propDescr: '§§PROP_DESCR/PROP_DEVID' },
                    { propID: PROP_CMD_PARAMS, propDescr: '§§PROP_DESCR/PROP_CMD_PARAMS' },
                    { propID: PROP_COLOR, propDescr: '§§PROP_DESCR/PROP_COLOR' },
                    { propID: PROP_BGCOLOR, propDescr: '§§PROP_DESCR/PROP_BGCOLOR' },
                    { propID: PROP_TEXT_SIZE, propDescr: '§§PROP_DESCR/PROP_TEXT_SIZE' },
                    { propID: PROP_IMG_SRC, propDescr: '§§PROP_DESCR/PROP_IMG_SRC' },
                    { propID: PROP_HALIGN, propDescr: '§§PROP_DESCR/PROP_HALIGN' },
                    { propID: PROP_VALIGN, propDescr: '§§PROP_DESCR/PROP_VALIGN' },
                    { propID: PROP_BORD_SIZE, propDescr: '§§PROP_DESCR/PROP_BORD_SIZE' },
                    { propID: PROP_BORD_COLOR, propDescr: '§§PROP_DESCR/PROP_BORD_COLOR' },
                    { propID: PROP_ATTRID, propDescr: '§§PROP_DESCR/PROP_ATTRID' },
                    { propID: PROP_ZINDEX, propDescr: '§§PROP_DESCR/PROP_ZINDEX' },
                    { propID: PROP_BORDERS, propDescr: '§§PROP_DESCR/PROP_BORDERS' },
                    { propID: PROP_BORD_RADIO, propDescr: '§§PROP_DESCR/PROP_BORD_RADIO' },
                    { propID: PROP_PADDING, propDescr: '§§PROP_DESCR/PROP_PADDING' },
                    { propID: PROP_DEV_TYPEID, propDescr: '§§PROP_DESCR/PROP_DEV_TYPEID' },
                    { propID: PROP_CLONE_POS_X, propDescr: '§§PROP_DESCR/PROP_CLONE_POS_X' },
                    { propID: PROP_CLONE_POS_Y, propDescr: '§§PROP_DESCR/PROP_CLONE_POS_Y' },
                    { propID: PROP_BKG_IMG_SRC, propDescr: '§§PROP_DESCR/PROP_BKG_IMG_SRC' },
                    { propID: PROP_WRAP_TEXT, propDescr: '§§PROP_DESCR/PROP_WRAP_TEXT' },
                    { propID: PROP_MRK_DEVID, propDescr: '§§PROP_DESCR/PROP_MRK_DEVID' },
                    { propID: PROP_MRK_POPOVER, propDescr: '§§PROP_DESCR/PROP_MRK_POPOVER' },
                    { propID: PROP_EVT_MAX_ROWS, propDescr: '§§PROP_DESCR/PROP_EVT_MAX_ROWS' },
                    { propID: PROP_EVT_CHILD, propDescr: '§§PROP_DESCR/PROP_EVT_CHILD' },
                    { propID: PROP_EVT_ATTRIBS, propDescr: '§§PROP_DESCR/PROP_EVT_ATTRIBS' },
                    { propID: PROP_EVT_LINE_HEIGHT, propDescr: '§§PROP_DESCR/PROP_EVT_LINE_HEIGHT' },
                    { propID: PROP_EVT_IMG_SIZE, propDescr: '§§PROP_DESCR/PROP_EVT_IMG_SIZE' },
                    { propID: PROP_EVT_LINE_SPACE, propDescr: '§§PROP_DESCR/PROP_EVT_LINE_SPACE' },
                    { propID: PROP_GAU_MIN, propDescr: '§§PROP_DESCR/PROP_GAU_MIN' },
                    { propID: PROP_GAU_MAX, propDescr: '§§PROP_DESCR/PROP_GAU_MAX' },
                    { propID: PROP_GAU_LABELS, propDescr: '§§PROP_DESCR/PROP_GAU_LABELS' },
                    { propID: PROP_GAU_COLORS, propDescr: '§§PROP_DESCR/PROP_GAU_COLORS' },
                    { propID: PROP_GAU_TKCOLOR, propDescr: '§§PROP_DESCR/PROP_GAU_TKCOLOR' },
                    { propID: PROP_GAU_VALCOLOR, propDescr: '§§PROP_DESCR/PROP_GAU_VALCOLOR' },
                    { propID: PROP_GAU2_COLORS, propDescr: '§§PROP_DESCR/PROP_GAU2_COLORS' },
                    { propID: PROP_GAU2_THICK, propDescr: '§§PROP_DESCR/PROP_GAU2_THICK' },
                    { propID: PROP_GAU2_DECIMALS, propDescr: '§§PROP_DESCR/PROP_GAU2_DECIMALS' },
                    { propID: PROP_GAU2_POINTER, propDescr: '§§PROP_DESCR/PROP_GAU2_POINTER' },
                    { propID: PROP_GAU2_DONUT, propDescr: '§§PROP_DESCR/PROP_GAU2_DONUT' },
                    { propID: PROP_GAU2_SYMBOL, propDescr: '§§PROP_DESCR/PROP_GAU2_SYMBOL' },
                    { propID: PROP_CMD_CONFIRM, propDescr: '§§PROP_DESCR/PROP_CMD_CONFIRM' },
                    { propID: PROP_CMD_HIDE, propDescr: '§§PROP_DESCR/PROP_CMD_HIDE' },
                    { propID: PROP_UPD_CMD_TYPEID, propDescr: '§§PROP_DESCR/PROP_UPD_CMD_TYPEID' },
                    { propID: PROP_CMD_RELOAD_PAGE, propDescr: '§§PROP_DESCR/PROP_CMD_RELOAD_PAGE' },
                    { propID: PROP_STS_CHILD, propDescr: '§§PROP_DESCR/PROP_STS_CHILD' },
                    { propID: PROP_STS_TIME, propDescr: '§§PROP_DESCR/PROP_STS_TIME' },
                    { propID: PROP_STS_LEGEND, propDescr: '§§PROP_DESCR/PROP_STS_LEGEND' },
                    { propID: PROP_MRK_CLICK, propDescr: '§§PROP_DESCR/PROP_MRK_CLICK' },
                    { propID: PROP_TITLE, propDescr: '§§PROP_DESCR/PROP_TITLE' },
                    { propID: PROP_GO_NEXT, propDescr: '§§PROP_DESCR/PROP_GO_NEXT' },
                    { propID: PROP_GO_PREV, propDescr: '§§PROP_DESCR/PROP_GO_PREV' },
                    { propID: PROP_GO_SAME_MODEL, propDescr: '§§PROP_DESCR/PROP_GO_SAME_MODEL' },
                    { propID: PROP_MRK_PLAN, propDescr: '§§PROP_DESCR/PROP_MRK_PLAN' },
                    { propID: PROP_LEVELS, propDescr: '§§PROP_DESCR/PROP_LEVELS' },
                    { propID: PROP_STF_MAX_TIME, propDescr: '§§PROP_DESCR/PROP_STF_MAX_TIME' },
                    { propID: PROP_STF_UPD_TIME, propDescr: '§§PROP_DESCR/PROP_STF_UPD_TIME' },
                    { propID: PROP_LOC, propDescr: '§§PROP_DESCR/PROP_LOC' },
                    { propID: PROP_VERT_TEXT, propDescr: '§§PROP_DESCR/PROP_VERT_TEXT' }
];

var propsItemType =    [{ propID: PROP_DEV_TYPEID, itemTypeID: [TOOL_CMD, TOOL_IMG, TOOL_LBL, TOOL_PNL] },
                        { propID: PROP_DEV_PARENT_TYPEID, itemTypeID: [TOOL_CMD, TOOL_IMG, TOOL_MRK, TOOL_LBL, TOOL_PNL, TOOL_EVT, TOOL_GAU, TOOL_GAU2, TOOL_STS, TOOL_STAFF] },
                        { propID: PROP_X, itemTypeID: [TOOL_CMD, TOOL_IMG, TOOL_MRK, TOOL_LBL, TOOL_PNL, TOOL_EVT, TOOL_GAU, TOOL_GAU2, TOOL_STS, TOOL_STAFF] },
                        { propID: PROP_Y, itemTypeID: [TOOL_CMD, TOOL_IMG, TOOL_MRK, TOOL_LBL, TOOL_PNL, TOOL_EVT, TOOL_GAU, TOOL_GAU2, TOOL_STS, TOOL_STAFF] },
                        { propID: PROP_WIDTH, itemTypeID: [TOOL_CMD, TOOL_IMG, TOOL_MRK, TOOL_LBL, TOOL_PNL, TOOL_EVT, TOOL_GAU, TOOL_GAU2, TOOL_STS, TOOL_STAFF] },
                        { propID: PROP_HEIGHT, itemTypeID: [TOOL_CMD, TOOL_IMG, TOOL_LBL, TOOL_PNL, TOOL_EVT, TOOL_GAU, TOOL_STS, TOOL_STAFF] },
                        { propID: PROP_TEXT, itemTypeID: [TOOL_CMD, TOOL_LBL, TOOL_GAU, TOOL_GAU2] },
                        { propID: PROP_CMD_TYPEID, itemTypeID: [TOOL_CMD, TOOL_IMG] },
                        { propID: PROP_DEVID, itemTypeID: [TOOL_CMD, TOOL_IMG, TOOL_LBL, TOOL_EVT, TOOL_GAU, TOOL_GAU2, TOOL_STS, TOOL_STAFF] },
                        { propID: PROP_CLONE_POS_X, itemTypeID: [TOOL_CMD, TOOL_IMG, TOOL_LBL, TOOL_PNL] },
                        { propID: PROP_CLONE_POS_Y, itemTypeID: [TOOL_CMD, TOOL_IMG, TOOL_LBL, TOOL_PNL] },
                        { propID: PROP_CMD_PARAMS, itemTypeID: [TOOL_CMD, TOOL_IMG] },
                        { propID: PROP_COLOR, itemTypeID: [TOOL_CMD, TOOL_LBL, TOOL_GAU, TOOL_GAU2] },
                        { propID: PROP_BGCOLOR, itemTypeID: [TOOL_CMD, TOOL_LBL, TOOL_PNL, TOOL_GAU, TOOL_STS] },
                        { propID: PROP_TEXT_SIZE, itemTypeID: [TOOL_CMD, TOOL_LBL, TOOL_EVT, TOOL_GAU, TOOL_GAU2, TOOL_STAFF] },
                        { propID: PROP_IMG_SRC, itemTypeID: [TOOL_IMG] },
                        { propID: PROP_HALIGN, itemTypeID: [TOOL_LBL] },
                        { propID: PROP_VALIGN, itemTypeID: [TOOL_LBL] },
                        { propID: PROP_BORD_SIZE, itemTypeID: [TOOL_CMD, TOOL_LBL, TOOL_IMG, TOOL_PNL] },
                        { propID: PROP_BORD_COLOR, itemTypeID: [TOOL_CMD, TOOL_LBL, TOOL_IMG, TOOL_PNL] },
                        { propID: PROP_BORDERS, itemTypeID: [TOOL_IMG, TOOL_LBL, TOOL_PNL] },
                        { propID: PROP_BORD_RADIO, itemTypeID: [TOOL_CMD, TOOL_IMG, TOOL_LBL, TOOL_PNL] },
                        { propID: PROP_ATTRID, itemTypeID: [TOOL_LBL, TOOL_GAU, TOOL_GAU2] },
                        { propID: PROP_ZINDEX, itemTypeID: [TOOL_IMG] },
                        { propID: PROP_PADDING, itemTypeID: [TOOL_CMD, TOOL_IMG, TOOL_LBL, TOOL_PNL] },
                        { propID: PROP_BKG_IMG_SRC, itemTypeID: [TOOL_CMD, TOOL_LBL, TOOL_PNL] },
                        { propID: PROP_WRAP_TEXT, itemTypeID: [TOOL_LBL] },
                        { propID: PROP_MRK_DEVID, itemTypeID: [TOOL_MRK] },
                        { propID: PROP_MRK_POPOVER, itemTypeID: [TOOL_MRK] },
                        { propID: PROP_EVT_MAX_ROWS, itemTypeID: [TOOL_EVT, TOOL_STAFF] },
                        { propID: PROP_EVT_CHILD, itemTypeID: [TOOL_EVT] },
                        { propID: PROP_EVT_ATTRIBS, itemTypeID: [TOOL_EVT] },
                        { propID: PROP_EVT_LINE_HEIGHT, itemTypeID: [TOOL_EVT, TOOL_STAFF] },
                        { propID: PROP_EVT_IMG_SIZE, itemTypeID: [TOOL_EVT] },
                        { propID: PROP_EVT_LINE_SPACE, itemTypeID: [TOOL_EVT] },
                        { propID: PROP_GAU_MIN, itemTypeID: [TOOL_GAU, TOOL_GAU2] },
                        { propID: PROP_GAU_MAX, itemTypeID: [TOOL_GAU, TOOL_GAU2] },
                        { propID: PROP_GAU_LABELS, itemTypeID: [TOOL_GAU] },
                        { propID: PROP_GAU_COLORS, itemTypeID: [TOOL_GAU] },
                        { propID: PROP_GAU_TKCOLOR, itemTypeID: [TOOL_GAU] },
                        { propID: PROP_GAU_VALCOLOR, itemTypeID: [TOOL_GAU, TOOL_GAU2] },
                        { propID: PROP_GAU2_COLORS, itemTypeID: [TOOL_GAU, TOOL_GAU2] },
                        { propID: PROP_GAU2_THICK, itemTypeID: [TOOL_GAU2] },
                        { propID: PROP_GAU2_DECIMALS, itemTypeID: [TOOL_GAU2] },
                        { propID: PROP_GAU2_POINTER, itemTypeID: [TOOL_GAU2] },
                        { propID: PROP_GAU2_DONUT, itemTypeID: [TOOL_GAU2] },
                        { propID: PROP_GAU2_SYMBOL, itemTypeID: [TOOL_GAU2] },
                        { propID: PROP_CMD_CONFIRM, itemTypeID: [TOOL_CMD, TOOL_IMG] },
                        { propID: PROP_CMD_HIDE, itemTypeID: [TOOL_CMD, TOOL_IMG] },
                        { propID: PROP_UPD_CMD_TYPEID, itemTypeID: [TOOL_LBL] },
                        { propID: PROP_CMD_RELOAD_PAGE, itemTypeID: [TOOL_LBL] },
                        { propID: PROP_STS_CHILD, itemTypeID: [TOOL_STS] },
                        { propID: PROP_STS_TIME, itemTypeID: [TOOL_STS] },
                        { propID: PROP_STS_LEGEND, itemTypeID: [TOOL_STS] },
                        { propID: PROP_MRK_CLICK, itemTypeID: [TOOL_MRK] },
                        { propID: PROP_TITLE, itemTypeID: [TOOL_IMG] },
                        { propID: PROP_GO_NEXT, itemTypeID: [TOOL_IMG] },
                        { propID: PROP_GO_PREV, itemTypeID: [TOOL_IMG] },
                        { propID: PROP_GO_SAME_MODEL, itemTypeID: [TOOL_IMG] },
                        { propID: PROP_MRK_PLAN, itemTypeID: [TOOL_MRK] },
                        { propID: PROP_LEVELS, itemTypeID: [TOOL_CMD, TOOL_IMG] },
                        { propID: PROP_STF_MAX_TIME, itemTypeID: [TOOL_STAFF] },
                        { propID: PROP_STF_UPD_TIME, itemTypeID: [TOOL_STAFF] },
                        { propID: PROP_LOC, itemTypeID: [TOOL_LBL, TOOL_IMG] },
                        { propID: PROP_VERT_TEXT, itemTypeID: [TOOL_LBL] }
];

var props =    [{ propID: PROP_X, propName: '§§PROP/PROP_X', propType: PROP_TYPE_LENGTH, propExpr: false, propValue: '50%', proprExprList: null },
                { propID: PROP_Y, propName: '§§PROP/PROP_Y', propType: PROP_TYPE_LENGTH, propExpr: false, propValue: '50%', proprExprList: null },
                { propID: PROP_WIDTH, propName: '§§PROP/PROP_WIDTH', propType: PROP_TYPE_LENGTH, propExpr: false, propValue: null, proprExprList: null },
                { propID: PROP_HEIGHT, propName: '§§PROP/PROP_HEIGHT', propType: PROP_TYPE_LENGTH, propExpr: false, propValue: null, proprExprList: null },
                { propID: PROP_TEXT, propName: '§§PROP/PROP_TEXT', propType: PROP_TYPE_TEXT, propExpr: true, propValue: 'Testo', proprExprList: null },
                { propID: PROP_PADDING, propName: '§§PROP/PROP_PADDING', propType: PROP_TYPE_LENGTH, propExpr: false, propValue: null, proprExprList: null },
                { propID: PROP_TEXT_SIZE, propName: '§§PROP/PROP_TEXT_SIZE', propType: PROP_TYPE_LENGTH, propExpr: false, propValue: '1vw', proprExprList: null },
                { propID: PROP_CMD_TYPEID, propName: '§§PROP/PROP_CMD_TYPEID', propType: PROP_TYPE_CMD_TYPEID, propExpr: true, propValue: null, proprExprList: null },
                { propID: PROP_DEVID, propName: '§§PROP/PROP_DEVID', propType: PROP_TYPE_DEVID, propTagDev: true, propExpr: false, propValue: -3, propValueTag: '', proprExprList: null },
                { propID: PROP_CMD_PARAMS, propName: '§§PROP/PROP_CMD_PARAMS', propType: PROP_TYPE_TEXT, propExpr: false, propValue: '', proprExprList: null },
                { propID: PROP_COLOR, propName: '§§PROP/PROP_COLOR', propType: PROP_TYPE_COLOR, propExpr: true, propValue: null, proprExprList: null },
                { propID: PROP_BGCOLOR, propName: '§§PROP/PROP_BGCOLOR', propType: PROP_TYPE_COLOR, propExpr: true, propValue: null, proprExprList: null },
                { propID: PROP_IMG_SRC, propName: '§§PROP/PROP_IMG_SRC', propType: PROP_TYPE_IMG, propExpr: true, propValue: null, proprExprList: null },
                { propID: PROP_HALIGN, propName: '§§PROP/PROP_HALIGN', propType: PROP_TYPE_ALIGN, propExpr: false, propValue: null, proprExprList: null },
                { propID: PROP_VALIGN, propName: '§§PROP/PROP_VALIGN', propType: PROP_TYPE_ALIGN, propExpr: false, propValue: null, proprExprList: null },
                { propID: PROP_BORD_SIZE, propName: '§§PROP/PROP_BORD_SIZE', propType: PROP_TYPE_LENGTH, propExpr: false, propValue: null, proprExprList: null },
                { propID: PROP_BORD_COLOR, propName: '§§PROP/PROP_BORD_COLOR', propType: PROP_TYPE_COLOR, propExpr: true, propValue: null, proprExprList: null },
                { propID: PROP_BORDERS, propName: '§§PROP/PROP_BORDERS', propType: PROP_TYPE_BORDERS, propExpr: false, propValue: 1, propValueUp: true, propValueDown: true, propValueLeft: true, propValueRight: true, proprExprList: null },
                { propID: PROP_BORD_RADIO, propName: '§§PROP/PROP_BORD_RADIO', propType: PROP_TYPE_LENGTH, propExpr: false, propValue: null, proprExprList: null },
                { propID: PROP_ATTRID, propName: '§§PROP/PROP_ATTRID', propType: PROP_TYPE_ATTRID, propExpr: false, propValue: null, proprExprList: null },
                { propID: PROP_ZINDEX, propName: '§§PROP/PROP_ZINDEX', propType: PROP_TYPE_ZINDEX, propExpr: false, propValue: null, proprExprList: null },
                { propID: PROP_DEV_TYPEID, propName: '§§PROP/PROP_DEV_TYPEID', propType: PROP_TYPE_DEV_TYPEID, propExpr: false, propValue: null, propValueTag: '', proprExprList: null },
                { propID: PROP_DEV_PARENT_TYPEID, propName: '§§PROP/PROP_DEV_PARENT_TYPEID', propType: PROP_TYPE_DEV_TYPEID, propExpr: false, propValue: null, propValueTag: '', proprExprList: null },
                { propID: PROP_CLONE_POS_X, propName: '§§PROP/PROP_CLONE_POS_X', propType: PROP_TYPE_LENGTH, propExpr: false, propValue: null, proprExprList: null },
                { propID: PROP_CLONE_POS_Y, propName: '§§PROP/PROP_CLONE_POS_Y', propType: PROP_TYPE_LENGTH, propExpr: false, propValue: null, proprExprList: null },
                { propID: PROP_BKG_IMG_SRC, propName: '§§PROP/PROP_BKG_IMG_SRC', propType: PROP_TYPE_IMG, propExpr: true, propValue: null, proprExprList: null },
                { propID: PROP_WRAP_TEXT, propName: '§§PROP/PROP_WRAP_TEXT', propType: PROP_TYPE_BOOL, propExpr: false, propValue: null, proprExprList: null },
                { propID: PROP_VERT_TEXT, propName: '§§PROP/PROP_VERT_TEXT', propType: PROP_TYPE_BOOL, propExpr: false, propValue: null, proprExprList: null },
                { propID: PROP_MRK_DEVID, propName: '§§PROP/PROP_MRK_DEVID', propType: PROP_TYPE_DEVID, propExpr: false, propValue: -3, propValueTag: '', proprExprList: null },
                { propID: PROP_MRK_POPOVER, propName: '§§PROP/PROP_MRK_POPOVER', propType: PROP_TYPE_BOOL, propExpr: false, propValue: true, propValueTag: '', proprExprList: null },
                { propID: PROP_EVT_MAX_ROWS, propName: '§§PROP/PROP_EVT_MAX_ROWS', propType: PROP_TYPE_TEXT, propExpr: false, propValue: 100, propValueTag: '', proprExprList: null },
                { propID: PROP_EVT_CHILD, propName: '§§PROP/PROP_EVT_CHILD', propType: PROP_TYPE_BOOL, propExpr: false, propValue: true, propValueTag: '', proprExprList: null },
                { propID: PROP_EVT_ATTRIBS, propName: '§§PROP/PROP_EVT_ATTRIBS', propType: PROP_TYPE_ATTRIBS, propExpr: false, propValue: null, proprExprList: null },
                { propID: PROP_EVT_LINE_HEIGHT, propName: '§§PROP/PROP_EVT_LINE_HEIGHT', propType: PROP_TYPE_LENGTH, propExpr: false, propValue: null, proprExprList: null },
                { propID: PROP_EVT_IMG_SIZE, propName: '§§PROP/PROP_EVT_IMG_SIZE', propType: PROP_TYPE_LENGTH, propExpr: false, propValue: null, proprExprList: null },
                { propID: PROP_EVT_LINE_SPACE, propName: '§§PROP/PROP_EVT_LINE_SPACE', propType: PROP_TYPE_LENGTH, propExpr: false, propValue: '1px', proprExprList: null },
                { propID: PROP_GAU_MIN, propName: '§§PROP/PROP_GAU_MIN', propType: PROP_TYPE_LENGTH, propExpr: false, propValue: 0, proprExprList: null },
                { propID: PROP_GAU_MAX, propName: '§§PROP/PROP_GAU_MAX', propType: PROP_TYPE_LENGTH, propExpr: false, propValue: 100, proprExprList: null },
                { propID: PROP_GAU_LABELS, propName: '§§PROP/PROP_GAU_LABELS', propType: PROP_TYPE_TEXT, propExpr: false, propValue: '0,50,100', proprExprList: null },
                { propID: PROP_GAU_COLORS, propName: '§§PROP/PROP_GAU_COLORS', propType: PROP_TYPE_TEXT, propExpr: false, propValue: "[{ from: 0, to: 50, color: 'green' },{ from: 50, to: 100, color: 'red' }]", proprExprList: null },
                { propID: PROP_GAU_TKCOLOR, propName: '§§PROP/PROP_GAU_TKCOLOR', propType: PROP_TYPE_COLOR, propExpr: false, propValue: 'darkgray', proprExprList: null },
                { propID: PROP_GAU_VALCOLOR, propName: '§§PROP/PROP_GAU_VALCOLOR', propType: PROP_TYPE_COLOR, propExpr: false, propValue: 'black', proprExprList: null },
                { propID: PROP_GAU2_COLORS, propName: '§§PROP/PROP_GAU2_COLORS', propType: PROP_TYPE_TEXT, propExpr: false, propValue: "[\"#00FF00\", \"#FFA500\",  \"#FF0000\"]", proprExprList: null },
                { propID: PROP_GAU2_THICK, propName: '§§PROP/PROP_GAU2_THICK', propType: PROP_TYPE_LENGTH, propExpr: false, propValue: 0.6, proprExprList: null },
                { propID: PROP_GAU2_DECIMALS, propName: '§§PROP/PROP_GAU2_DECIMALS', propType: PROP_TYPE_LENGTH, propExpr: false, propValue: 0, proprExprList: null },
                { propID: PROP_GAU2_POINTER, propName: '§§PROP/PROP_GAU2_POINTER', propType: PROP_TYPE_BOOL, propExpr: false, propValue: true, proprExprList: null },
                { propID: PROP_GAU2_DONUT, propName: '§§PROP/PROP_GAU2_DONUT', propType: PROP_TYPE_BOOL, propExpr: false, propValue: false, proprExprList: null },
                { propID: PROP_GAU2_SYMBOL, propName: '§§PROP/PROP_GAU2_SYMBOL', propType: PROP_TYPE_TEXT, propExpr: false, propValue: '', proprExprList: null },
                { propID: PROP_CMD_CONFIRM, propName: '§§PROP/PROP_CMD_CONFIRM', propType: PROP_TYPE_TEXT, propExpr: true, propValue: null, proprExprList: null },
                { propID: PROP_CMD_HIDE, propName: '§§PROP/PROP_CMD_HIDE', propType: PROP_TYPE_NULL, propExpr: true, propValue: null, proprExprList: null },
                { propID: PROP_UPD_CMD_TYPEID, propName: '§§PROP/PROP_UPD_CMD_TYPEID', propType: PROP_TYPE_CMD_TYPEID, propExpr: false, propValue: null, proprExprList: null },
                { propID: PROP_CMD_RELOAD_PAGE, propName: '§§PROP/PROP_CMD_RELOAD_PAGE', propType: PROP_TYPE_BOOL, propExpr: false, propValue: null, proprExprList: null },
                { propID: PROP_STS_CHILD, propName: '§§PROP/PROP_STS_CHILD', propType: PROP_TYPE_BOOL, propExpr: false, propValue: false, propValueTag: '', proprExprList: null },
                { propID: PROP_STS_TIME, propName: '§§PROP/PROP_STS_TIME', propType: PROP_TYPE_LENGTH, propExpr: false, propValue: 60, proprExprList: null },
                { propID: PROP_STS_LEGEND, propName: '§§PROP/PROP_STS_LEGEND', propType: PROP_TYPE_BOOL, propExpr: false, propValue: false, propValueTag: '', proprExprList: null },
                { propID: PROP_MRK_CLICK, propName: '§§PROP/PROP_MRK_CLICK', propType: PROP_TYPE_BOOL, propExpr: false, propValue: false, propValueTag: '', proprExprList: null },
                { propID: PROP_TITLE, propName: '§§PROP/PROP_TITLE', propType: PROP_TYPE_TEXT, propExpr: false, propValue: '', proprExprList: null },
                { propID: PROP_GO_NEXT, propName: '§§PROP/PROP_GO_NEXT', propType: PROP_TYPE_BOOL, propExpr: false, propValue: false, propValueTag: '', proprExprList: null },
                { propID: PROP_GO_PREV, propName: '§§PROP/PROP_GO_PREV', propType: PROP_TYPE_BOOL, propExpr: false, propValue: false, propValueTag: '', proprExprList: null },
                { propID: PROP_GO_SAME_MODEL, propName: '§§PROP/PROP_GO_SAME_MODEL', propType: PROP_TYPE_BOOL, propExpr: false, propValue: false, propValueTag: '', proprExprList: null },
                { propID: PROP_MRK_PLAN, propName: '§§PROP/PROP_MRK_PLAN', propType: PROP_TYPE_BOOL, propExpr: false, propValue: false, propValueTag: '', proprExprList: null },
                { propID: PROP_LEVELS, propName: '§§PROP/PROP_LEVELS', propType: PROP_TYPE_BOOL, propExpr: false, propValue: false, propValueTag: '', proprExprList: null },
                { propID: PROP_STF_MAX_TIME, propName: '§§PROP/PROP_STF_MAX_TIME', propType: PROP_TYPE_LENGTH, propExpr: false, propValue: 15, proprExprList: null },
                { propID: PROP_STF_UPD_TIME, propName: '§§PROP/PROP_STF_UPD_TIME', propType: PROP_TYPE_LENGTH, propExpr: false, propValue: 3, proprExprList: null },
                { propID: PROP_LOC, propName: '§§PROP/PROP_LOC', propType: PROP_TYPE_TEXT, propExpr: false, propValue: '', proprExprList: null }
                
];

var mrkPglastTap;
var navDevice = [];

function showLevels() {

    if (!pageViewMode)
        return;

    /*
    if (_vars.RoleID != adminRoleID) {
        bootbox.alert("Utente non autorizzato");
        return;
    }
    */

    $("#frLevels")[0].src = "ConfigNoticeState.aspx?d=" + _pageDeviceID;
    $("#divLevels").draggable({});
    $("#tblLevels").hide();
    $("#divLevelsLoading").show();
    $("#divLevels").show();
    $("#imgLevelInfo").hide();
    
    setTimeout(function () {
        $("#divLevelsLoading").hide();
        $("#tblLevels").show();
        $("#imgLevelInfo").show();
    }, 1300);
}

function getNavDevice(result) {
    navDevice = result;
}

function loadNavDevice(sameModel) {
    _api("GetList", "Page", "PageDeviceNavGet", _pageDeviceID + "/" + sameModel, getNavDevice);
}

function onMarkerPageClick(e) {
    if (e.pointers[0].which == 1) {
        var id = $(e.target).attr('id');
        var deviceID = $(e.target).attr('name').match(/devID(\d+)/)[1];
        var device = pageViewModel.statusMarkers().filter(function (x) { return x.DeviceID == deviceID })[0];
        var mrk = pageMarkers.filter(function (x) { return x.deviceID == deviceID })[0];
        if (mrk.enableClick)
            goToDevicePage(device);
        else if (mrk.enablePlan)
            goToDeviceLocation(device);
    }
}

function addPageMarkerListeners() {
    
    if (!pageViewMode)
        return;

    $('.markerPage').each(function () {
        var $this = $(this);
        var mc = new Hammer(this);
        mc.get('doubletap').set({ interval: 2000 });

        mc.on("tap", function (e) {

            if (e.pointerType == "touch")
                return;

            // workaround for multiple tap trigger
            if ((!mrkPglastTap || (new Date()) - mrkPglastTap > 600)) {
                onMarkerPageClick(e);
                mrkPglastTap = new Date();
            }
        });
        mc.on("doubletap", function (e) {
            onMarkerPageClick(e);
        });
    });
   // $('.markerPage').popover({ html: false });
}

function parseTags(str, deviceID) {
    if (str.indexOf("[") > -1) {
        var tags = pageViewModel.deviceStatusTag();
        $.each(tags, function (index, tag) {
            str = str.replace("[" + tag.TagName + "]", tag.DeviceName);
        });
    }
    if (str.indexOf("@DevName") > -1 && deviceID > 0) {
        var devs = pageViewModel.deviceStatusDevice();
        dev = devs.filter(function (x) { return x.DeviceID == deviceID })[0];
        str = str.replace("@DevName", dev.DeviceName);
    }
    if (str.indexOf("@Loc") > -1) {
        var locName = pageViewModel.currentLocationName()
        str = str.replace("@Loc", locName);
    }
    if (str.indexOf("@ParentLoc") > -1) {
        var locName = pageViewModel.parentLocationName()
        str = str.replace("@ParentLoc", locName);
    }
    if (str.indexOf("@PrevLoc") > -1) {
        var locName = pageViewModel.prevLocationName()
        str = str.replace("@PrevLoc", locName);
    }
    if (str.indexOf("@NextLoc") > -1) {
        var locName = pageViewModel.nextLocationName()
        str = str.replace("@NextLoc", locName);
    }
    if (str.indexOf("@IDLoc") > -1) {

        if (!pageViewMode) {
            return "[LOCATION]";
        }

        try {
            var locID = str.match(/\d+/)[0];
            var loc = pageViewModel.locationTree().find(function (x) { return x.LocationID === parseInt(locID) });
            return str.replace("@IDLoc" + locID, loc.LocationName);
        }
        catch {
        }

    }
    return str;
}

function getImageFromIconID(iconID) {
    var img = _icons[iconID];
    return iconID > 0 && typeof (img) != "undefined" ? 'data:image;base64,' + img.IconImg : 'img/devicePage/emptyImg.png';
}

function getAlign(alignID) {
    switch (alignID) {
        case 1: return "flex-start";
        case 2: return "center";
        case 3: return "flex-end";
        default: return undefined;
    }
}

function getItemStyle(item, cloneDeviceID, viewMode) {
    var navDeviceLoaded = false;
    var itemStyle = item.PageItemPageItemTypeID != TOOL_EVT ? "position:absolute;" : "";
    var itemValue = "";
    var itemLeft = "";
    var itemTop = "";
    var itemBind = "";
    var itemBindStyle = item.PageItemPageItemTypeID == TOOL_CMD ? "visibility: _vars.CommandsEnabled ? 'visible' : 'hidden'" : "";
    var itemBindAttr = "";
    var itemCmdBind = "page.cmd(TagID, DeviceID, CommandTypeID, 'Params', ConfirmMessage, ConfirmExpr, event)";
    var itemUpdCmdBind = "page.cmdUpd(TagID, DeviceID, AttribID, CommandTypeID, event, Reload)";
    var itemRoot = "";
    var itemProps = JSON.parse(item.PageItemAttribs);
    var cmdConfirm = itemProps.filter(function (x) { return x.propID == PROP_CMD_CONFIRM })[0];
    var cmdConfirmExpr = null;

    if (cmdConfirm) {
        if (cmdConfirm.proprExprList) {
            $.each(cmdConfirm.proprExprList, function (i, expr) {
                cmdConfirm.proprExprList[i].propValue = expr.propValue.replace(/'/g, "&#96;");
            });
            var exprStr = jsonBindingStringify(cmdConfirm.proprExprList);
            cmdConfirmExpr = exprStr.replace(/"/g, "'");
        }
        cmdConfirm = cmdConfirm.propValue ? "'" + cmdConfirm.propValue.replace(/'/g, "&#96;") + "'" : null;
    }
    var cmdDev = itemProps.filter(function (x) { return x.propID == PROP_DEVID })[0];
    if (cmdDev) {
        var cmdDevID = cmdDev.propValue ? cmdDev.propValue : -1;
        var cmdTagID = cmdDev.propValueTag ? cmdDev.propValueTag : -1;
    }
    var cmdParams = itemProps.filter(function (x) { return x.propID == PROP_CMD_PARAMS })[0];
    var cmdTypeID = itemProps.filter(function (x) { return x.propID == PROP_CMD_TYPEID })[0];
    cmdParams = cmdParams ? cmdParams.propValue : undefined;
    cmdTypeID = cmdTypeID ? cmdTypeID.propValue : undefined;

    var updCmdTypeID = itemProps.filter(function (x) { return x.propID == PROP_UPD_CMD_TYPEID })[0];
    updCmdTypeID = updCmdTypeID ? updCmdTypeID.propValue : undefined;

    var lblAttrID = itemProps.filter(function (x) { return x.propID == PROP_ATTRID })[0];
    lblAttrID = lblAttrID ? lblAttrID.propValue : undefined;

    var lblDev = itemProps.filter(function (x) { return x.propID == PROP_DEVID })[0];
    if (lblDev) {
        lblDevID = lblDev.propValue ? lblDev.propValue : -1;
        lblTagID = lblDev.propValueTag ? lblDev.propValueTag : -1;
        lblDevID = lblDevID == -3 ? cloneDeviceID : lblDevID;
    }
    var setCmdReload = itemProps.filter(function (x) { return x.propID == PROP_CMD_RELOAD_PAGE })[0];
    setCmdReload = setCmdReload ? setCmdReload.propValue : undefined;

    var borders = itemProps.filter(function (x) { return x.propID == PROP_BORDERS })[0];
    var brdSize = itemProps.filter(function (x) { return x.propID == PROP_BORD_SIZE })[0];
    brdSize = brdSize ? brdSize.propValue : undefined;
    if (borders) {
        var brdUp = borders.propValueUp;
        var brdDown = borders.propValueDown;
        var brdLeft = borders.propValueLeft;
        var brdRight = borders.propValueRight;
    }

    $.each(itemProps, function (index, prop) {
        if (prop.proprExprList && prop.proprExprList.length > 0) {

            if (prop.propID == PROP_TEXT) {
                if (itemBind.length > 0) itemBind += ", ";
                itemBind += item.PageItemPageItemTypeID == TOOL_LBL ? "html: " : "value: ";
                $.each(prop.proprExprList, function (index, expr) {
                    if (item.PageItemPageItemTypeID == TOOL_LBL)
                        parseFunc = "page.parseValue('" + expr.propValue + "', " + lblDevID + ", " + lblTagID + ", " + lblAttrID + ")";
                    else
                        parseFunc = "'" + parseTags(expr.propValue, (expr.deviceID == -3 ? cloneDeviceID : expr.deviceID)) + "'";
                    itemBind += "page.expr(" + expr.tagID + "," + (expr.deviceID == -3 ? cloneDeviceID : expr.deviceID) + "," + expr.attribID + "," + expr.stateID + "," + parseFunc + "," + expr.valMin + "," + expr.valMax + ")";
                    itemBind = index < prop.proprExprList.length - 1 ? itemBind + " + " : itemBind;
                });
            }
            else if (prop.propID == PROP_BGCOLOR) {
                if (itemBindStyle.length > 0) itemBindStyle += ", ";
                tmpStr = "";
                $.each(prop.proprExprList, function (index, expr) {
                    tmpStr += "page.expr(" + expr.tagID + "," + (expr.deviceID == -3 ? cloneDeviceID : expr.deviceID) + "," + expr.attribID + "," + expr.stateID + ",'" + expr.propValue + "'," + expr.valMin + "," + expr.valMax + ")";
                    tmpStr = index < prop.proprExprList.length - 1 ? tmpStr + " + " : tmpStr;
                });
                itemBindStyle += "'background-color' :  " + tmpStr;
            }
            else if (prop.propID == PROP_COLOR) {
                if (itemBindStyle.length > 0) itemBindStyle += ", ";
                tmpStr = "";
                $.each(prop.proprExprList, function (index, expr) {
                    tmpStr += "page.expr(" + expr.tagID + "," + (expr.deviceID == -3 ? cloneDeviceID : expr.deviceID) + "," + expr.attribID + "," + expr.stateID + ",'" + expr.propValue + "'," + expr.valMin + "," + expr.valMax + ")";
                    tmpStr = index < prop.proprExprList.length - 1 ? tmpStr + " + " : tmpStr;
                });
                itemBindStyle += "'color' :  " + tmpStr;
            }
            else if (prop.propID == PROP_CMD_TYPEID) {
                if (itemBind.length > 0) itemBind += ", ";
                tmpStr = "";
                $.each(prop.proprExprList, function (index, expr) {
                    tmpStr += "page.exprCmd(" + expr.tagID + "," + (expr.deviceID == -3 ? cloneDeviceID : expr.deviceID) + "," + expr.attribID + "," + expr.stateID + "," + expr.propValue + ","
                                         + cmdTagID + "," + cmdDevID + ",'" + cmdParams + "'," + cmdConfirm + "," + cmdConfirmExpr + ",event)";
                    tmpStr = index < prop.proprExprList.length - 1 ? tmpStr + " + " : tmpStr;
                });
                itemBind += "click: function(data, event) { " + tmpStr + " } ";
            }
            else if (prop.propID == PROP_CMD_HIDE) {
                if (itemBind.length > 0) itemBind += ", ";
                tmpStr = "";
                $.each(prop.proprExprList, function (index, expr) {
                    tmpStr += "page.expr(" + expr.tagID + "," + (expr.deviceID == -3 ? cloneDeviceID : expr.deviceID) + "," + expr.attribID + "," + expr.stateID + ",'" + expr.propValue + "'," + expr.valMin + "," + expr.valMax + ")";
                    tmpStr = index < prop.proprExprList.length - 1 ? tmpStr + " + " : tmpStr;
                });
                itemBind += "visible: " + tmpStr + " ";
            }
            else if (prop.propID == PROP_IMG_SRC) {
                if (itemBindStyle.length > 0) itemBindStyle += ", ";
                tmpStr = "";

                itemBindStyle += "backgroundImage:";
                itemStyle += "transform: translate3d(0, 0, 0);background-repeat:no-repeat;background-size: 100%;";
                $.each(prop.proprExprList, function (index, expr) {
                    imgSrc = "url(" + getImageFromIconID(expr.propValue) + ")";
                    tmpStr += "page.expr(" + expr.tagID + "," + (expr.deviceID == -3 ? cloneDeviceID : expr.deviceID) + "," + expr.attribID + "," + expr.stateID + ",'" + imgSrc + "'," + expr.valMin + "," + expr.valMax + ")";
                    tmpStr = index < prop.proprExprList.length - 1 ? tmpStr + " + " : tmpStr;
                });
                itemBindStyle += tmpStr;
            }
            else if (prop.propID == PROP_BKG_IMG_SRC) {
                
                if (itemBindStyle.length > 0) itemBindStyle += ", ";
                tmpStr = "";
                itemBindStyle += "background: ";
                $.each(prop.proprExprList, function (index, expr) {
                    imgSrc = "url(" + getImageFromIconID(expr.propValue) + ")";
                    tmpStr += "page.expr(" + expr.tagID + "," + (expr.deviceID == -3 ? cloneDeviceID : expr.deviceID) + "," + expr.attribID + "," + expr.stateID + ",'" + imgSrc + "'," + expr.valMin + "," + expr.valMax + ")";
                    tmpStr = index < prop.proprExprList.length - 1 ? tmpStr + " + " : tmpStr;
                });
                itemBindStyle += tmpStr;
            }
            else if (prop.propID == PROP_BORD_COLOR) {
                if (itemBindStyle.length > 0) itemBindStyle += ", ";
                tmpStr = "";
                $.each(prop.proprExprList, function (index, expr) {
                    tmpStr += "page.expr(" + expr.tagID + "," + (expr.deviceID == -3 ? cloneDeviceID : expr.deviceID) + "," + expr.attribID + "," + expr.stateID + ",'" + expr.propValue + "'," + expr.valMin + "," + expr.valMax + ")";
                    tmpStr = index < prop.proprExprList.length - 1 ? tmpStr + " + " : tmpStr;
                });
                itemBindStyle += "'border-color' :  " + tmpStr;
            }
        }
        else {
            switch (prop.propID) {
                case PROP_X:
                    if (!prop.propValue) break;
                    itemStyle += "left:" + prop.propValue + ";";
                    itemLeft = prop.propValue;
                    break;
                case PROP_Y:
                    if (!prop.propValue) break;
                    itemStyle += "top:" + prop.propValue + ";";
                    itemTop = prop.propValue;
                    break;
                case PROP_WIDTH:
                    if (!prop.propValue) break;
                    itemStyle += "width:" + prop.propValue + ";";
                    break;
                case PROP_HEIGHT:
                    if (!prop.propValue || item.PageItemPageItemTypeID == TOOL_EVT) break;
                    itemStyle += "height:" + prop.propValue + ";";
                    break;
                case PROP_TEXT:
                    if (item.PageItemPageItemTypeID == TOOL_LBL)
                        itemBind += "html: page.parseValue('" + prop.propValue + "', " + lblDevID + ", " + lblTagID + ", " + lblAttrID + ")";
                    else
                        itemBind += "value: page.parseValue('" + prop.propValue + "', " + cloneDeviceID + ")";
                    break;
                case PROP_TITLE:
                    if (!prop.propValue) break;
                    if (itemBindAttr.length > 0) itemBindAttr += ", ";
                    itemBindAttr += "title:'" + prop.propValue + "'";
                    break;
                case PROP_GO_NEXT:
                    if (!prop.propValue) break;
                    if (itemBind.length > 0) itemBind += ", ";
                    itemBind += "event: { click: page.onNextDevice }";
                    break;
                case PROP_GO_PREV:
                    if (!prop.propValue) break;
                    if (itemBind.length > 0) itemBind += ", ";
                    itemBind += "event: { click: page.onPrevDevice }";
                    break;
                case PROP_GO_SAME_MODEL:
                    if (!navDeviceLoaded) { loadNavDevice(prop.propValue); navDeviceLoaded = true; }
                    break;
                case PROP_COLOR:
                    if (!prop.propValue) break;
                    itemStyle += "color:" + prop.propValue + ";";
                    break;
                case PROP_BGCOLOR:
                    if (!prop.propValue) break;
                    itemStyle += "background-color:" + prop.propValue + ";";
                    break;
                case PROP_TEXT_SIZE:
                    if (!prop.propValue) break;
                    itemStyle += "font-size:" + prop.propValue + ";";
                    break;
                case PROP_IMG_SRC:
                    if (!prop.propValue) break;
                    itemStyle += "background-repeat:no-repeat;background-size:100%;background-image:url(" + getImageFromIconID(prop.propValue) + ");";
                    break;
                case PROP_BKG_IMG_SRC:
                    if (!prop.propValue) break;
                    itemStyle += "background-image:url(" + getImageFromIconID(prop.propValue) + ");";
                    break;
                case PROP_HALIGN:
                    if (!prop.propValue) break;
                    itemStyle += "justify-content:" + getAlign(prop.propValue) + ";";
                    break;
                case PROP_VALIGN:
                    itemStyle += "align-items:" + getAlign(prop.propValue) + ";";
                    break;
                case PROP_BORD_SIZE:
                    if (!prop.propValue) break;
                    if (!borders) itemStyle += "border-style: solid; border-width:" + prop.propValue + ";";
                    break;
                case PROP_BORD_COLOR:
                    if (!prop.propValue) break;
                    itemStyle += "border-color:" + prop.propValue + ";";
                    break;
                case PROP_ZINDEX:
                    if (!prop.propValue) break;
                    itemStyle += "z-index:" + (prop.propValue == 1 ? zIndexUp : zIndexDown) + ";";
                    break;
                case PROP_BORDERS:
                    if (!prop.propValue) break;
                    if (brdSize)
                        itemStyle += "border-style: solid; border-width: " + (brdUp ? brdSize : "0") + " " +
                                                                             (brdRight ? brdSize : "0") + " " +
                                                                             (brdDown ? brdSize : "0") + " " +
                                                                             (brdLeft ? brdSize : "0") + ";";
                    break;
                case PROP_BORD_RADIO:
                    if (!prop.propValue) break;
                    itemStyle += "border-radius:" + prop.propValue + ";";
                    break;
                case PROP_PADDING:
                    if (!prop.propValue) break;
                    itemStyle += "padding:" + prop.propValue + ";";
                    break;
                case PROP_WRAP_TEXT:
                    if (!prop.propValue)
                        itemStyle += "white-space: nowrap;";
                    break;
                case PROP_UPD_CMD_TYPEID:
                    if (!prop.propValue) break;
                    itemStyle += "cursor: pointer;";
                    break;
                case PROP_LEVELS:
                    if (!prop.propValue) break;
                    if (itemBind.length > 0) itemBind += ", ";
                    itemBind += "click: function(data, event) { showLevels(); }";
                    break;
                case PROP_LOC:
                    if (!prop.propValue) break;
                    if (itemBind.length > 0) itemBind += ", ";
                    itemBind += "click: function(data, event) { page.onLocation ('" + prop.propValue + "') }";
                    break;
            }
        }
    });
    if (item.PageItemPageItemTypeID == TOOL_IMG &&
        itemStyle.indexOf("background-size") == -1 &&
        itemBindStyle.indexOf("background-size") == -1) {
        itemStyle += "background-repeat:no-repeat;background-size: 100%; background-image: url(img/devicePage/emptyImg.png);";
    }
    else if (item.PageItemPageItemTypeID == TOOL_STS &&
            itemStyle.indexOf("background-size") == -1 &&
            itemBindStyle.indexOf("background-size") == -1) {
            itemStyle += "background-repeat:no-repeat;background-size: 100%;";
    }

    if (itemBind.indexOf("exprCmd") == -1 && cmdTypeID > 0) {
        itemCmdBind = itemCmdBind.replace("TagID", cmdTagID);
        itemCmdBind = itemCmdBind.replace("DeviceID", (cmdDevID == -3 ? cloneDeviceID : cmdDevID));
        itemCmdBind = itemCmdBind.replace("CommandTypeID", cmdTypeID);
        itemCmdBind = itemCmdBind.replace("Params", cmdParams);
        itemCmdBind = itemCmdBind.replace("ConfirmMessage", cmdConfirm);
        itemCmdBind = itemCmdBind.replace("ConfirmExpr", cmdConfirmExpr);
        if (itemBind.length > 0) itemBind += ", ";
        itemBind += "click: function(data, event) { " + itemCmdBind + " } ";
    }

    if (viewMode && updCmdTypeID > 0) {
        itemUpdCmdBind = itemUpdCmdBind.replace("TagID", lblTagID);
        itemUpdCmdBind = itemUpdCmdBind.replace("DeviceID", lblDevID);
        itemUpdCmdBind = itemUpdCmdBind.replace("AttribID", lblAttrID);
        itemUpdCmdBind = itemUpdCmdBind.replace("CommandTypeID", updCmdTypeID);
        itemUpdCmdBind = itemUpdCmdBind.replace("Reload", setCmdReload);
        if (itemBind.length > 0) itemBind += ", ";
        itemBind += "click: function(data, event) { " + itemUpdCmdBind + " } ";
    }

    if (item.PageItemPageItemTypeID != TOOL_PNL) {
        if (itemLeft.indexOf("%") > -1 && itemTop.indexOf("%") > -1) {
            itemStyle += "transform: translate(-" + itemLeft + ", -" + itemTop + ");"
        }
        else if (itemLeft.indexOf("%") > -1 && itemTop.indexOf("%") == -1) {
            itemStyle += "transform: translate(-" + itemLeft + ", 0);"
        }
        else if (itemLeft.indexOf("%") == -1 && itemTop.indexOf("%") > -1) {
            itemStyle += "transform: translate(0, -" + itemTop + ");"
        }
    }

    return { style: itemStyle, value: itemValue, bind: itemBind, bindStyle: itemBindStyle, bindAttr: itemBindAttr, root: itemRoot };
}

function buildMarker(id, deviceID, name, statusDescr, iconId, left, top, width, color, nodeLevel, deviceTypeID, enableClick, enablePlan) {
    var marker = new markerObj();
    markerDiv = createMarker("marker" + id, "devID" + deviceID, statusDescr, iconId, color, id, deviceTypeID, true);
    marker.left = left;
    marker.top = top;
    markerDiv.style.left = left;
    markerDiv.style.top = top;
    markerDiv.style.width = width;
    markerDiv.style.height = width;
    markerDiv.style.position = "absolute";
    markerDiv.className = "markerPage";
    marker.id = "marker" + id;
    marker.deviceID = deviceID;
    marker.div = markerDiv;
    marker.nodeLevel = nodeLevel;
    marker.enableClick = enableClick;
    marker.enablePlan = enablePlan;

    if (left.indexOf("%") > -1 && top.indexOf("%") > -1) {
        markerDiv.style.transform = "translate(-" + left + ", -" + top + ")"
    }
    else if (left.indexOf("%") > -1 && top.indexOf("%") == -1) {
        markerDiv.style.transform = "translate(-" + left + ", 0)"
    }
    else if (left.indexOf("%") == -1 && top.indexOf("%") > -1) {
        markerDiv.style.transform = "translate(0, -" + top + ")"
    }

    pageMarkers[pageMarkers.length] = marker;
    return markerDiv;
}

function updateStatusMarkers() {
    var statusMarkers = pageViewModel.statusMarkers();
    for (i = 0; i < statusMarkers.length; i++) {
        devMrk = pageMarkers.filter(function (x) { return x.deviceID == statusMarkers[i].DeviceID });
        $.each(devMrk, function (index, marker) {

            updateMarker(marker.id,
                        statusMarkers[i].DeviceName,
                        statusMarkers[i].StatusDescr,
                        statusMarkers[i].IconId,
                        statusMarkers[i].MarkerColor);

            if ($('#' + marker.id).length > 0)
                $('#' + marker.id)[0].className = "markerPage";
        });
    }
}

function buildGauge2(id, deviceID, tagID, attribID, minVal, maxVal, text, textSize,
                        colors, textColor, valueColor, thickness, decimals, pointer, donut, symbol) {

    var gauge = new JustGage({
        id: id,
        value: 0,
        min: minVal,
        max: maxVal,
        title: text,
        relativeGaugeSize: true,
        labelFontColor: textColor,
        valueFontColor: valueColor,
        titleFontColor: textColor,
        valueMinFontSize: textSize,
        titleMinFontSize: textSize * 0.7,
        labelMinFontSize: textSize,
        gaugeWidthScale: thickness,
        decimals: decimals,
        hideMinMax: true,
        levelColors: eval(colors),
        pointer: pointer,
        donut: donut,
        titlePosition: 'below',
        symbol: symbol
    });

    gauge.divID = id;
    gauge.deviceID = deviceID;
    gauge.tagID = tagID;
    gauge.attribID = attribID;
    gauges2.push(gauge);
}

function buildGauge(id, deviceID, tagID, attribID, minVal, maxVal, text, textSize, majTicks,
                    bgColor, colors, textColor, ticksColor, valueColor) {

    var majTicksSplit = majTicks.split(",");
    majTicks = [];
    $(majTicksSplit).each(function (index, val) { majTicks.push(val) });

    var gauge = new RadialGauge({
        renderTo: id,
        width: 200,
        height: 200,
        units: text,
        minValue: minVal,
        maxValue: maxVal,
        majorTicks: majTicks,
        minorTicks: 2,
        ticksAngle: 270,
        startAngle: 45,
        strokeTicks: true,
        highlights: colors ? eval(colors) : "",
        valueInt: 1,
        valueDec: 0,
        colorPlate: bgColor,
        colorMajorTicks: ticksColor,
        colorMinorTicks: ticksColor,
        colorTitle: textColor,
        colorUnits: textColor,
        colorNumbers: textColor,
        valueBox: true,
        colorValueText: valueColor,
        colorValueBoxRect: bgColor,
        colorValueBoxRectEnd: bgColor,
        colorValueBoxBackground: bgColor,
        colorValueBoxShadow: false,
        colorValueTextShadow: false,
        colorNeedleShadowUp: true,
        colorNeedleShadowDown: false,
        borderShadowWidth: 0,
        borders: true,
        borderInnerWidth: 0,
        borderMiddleWidth: 0,
        borderOuterWidth: 5,
        colorBorderOuter: "#fafafa",
        colorBorderOuterEnd: "#cdcdcd",
        needleType: "arrow",
        needleWidth: 2,
        needleCircleSize: 7,
        needleCircleOuter: true,
        needleCircleInner: false,
        animationDuration: 1500,
        animationRule: "dequint",
        fontNumbersSize: textSize,
        fontTitleSize: textSize,
        fontUnitsSize: textSize,
        fontValueSize: textSize,
        animatedValue: true
    });

    gauge.canvasID = id;
    gauge.deviceID = deviceID;
    gauge.tagID = tagID;
    gauge.attribID = attribID;
    gauge.draw();
    gauges.push(gauge);
}

function statsGet(result) {
    $("#" + result.RequestID).css("background-image", "url(" + result.LineChart + ")");
    resizeImgPanels();
}

function updateStats(PageItemID) {
    var params = {}, props, deviceID, child, time, tagID, legend;
    $(pageItems).each(function (index,item) {
        if ((!PageItemID && item.PageItemPageItemTypeID == TOOL_STS) || PageItemID == item.PageItemID) {
            props = JSON.parse(item.PageItemAttribs);
            deviceID = props.filter(function (x) { return x.propID == PROP_DEVID })[0].propValue;
            tagID = props.filter(function (x) { return x.propID == PROP_DEVID })[0].propValueTag;
            if (tagID > 0)
                deviceID = pageViewModel.deviceStatus().filter(function (x) { return x.TagID == tagID; })[0].DeviceID;
            else if (deviceID == -3)
                deviceID = _pageDeviceID;

            child = props.filter(function (x) { return x.propID == PROP_STS_CHILD })[0].propValue;
            time = props.filter(function (x) { return x.propID == PROP_STS_TIME })[0].propValue;
            legend = props.filter(function (x) { return x.propID == PROP_STS_LEGEND })[0].propValue;
            params.SiteID = 0;
            params.ForDevicePage = 1;
            params.DeviceID = child ? 0 : deviceID;
            params.DeviceParentID = child ? deviceID : 0;
            params.RequestID = item.PageItemID;
            params.NoLegend = !legend;
            _api("GetObjObj", "StatValue", "StatValueGet", params, statsGet);
            if (pageViewMode)
                setTimeout(updateStats, time*1000, item.PageItemID);
        }
    });
}

function updateGauges() {
    if (pageViewModel.deviceStatus().length < 1)
        return;

    $(gauges).each(function (index, gauge) {
        var attr = ko.utils.arrayFilter(pageViewModel.deviceStatus(), function (x) {
            return ((gauge.tagID > 0 && gauge.tagID == x.TagID) ||
                    x.DeviceID == gauge.deviceID)
                    && x.AttribID == gauge.attribID;
        })[0];

        if (attr) gauge.value = attr.ValueTypeDataTypeID == 1 ? attr.StatusValueInteger : attr.StatusValueDecimal;

        setTimeout(function () {
            $('#' + gauge.canvasID)[0].style.width = "100%";
            $('#' + gauge.canvasID)[0].style.height = "100%";
            $('#' + gauge.canvasID)[0].style.visibility = "visible";
        }, 50);
    });

    $(gauges2).each(function (index, gauge) {
        var attr = ko.utils.arrayFilter(pageViewModel.deviceStatus(), function (x) {
            return ((gauge.tagID > 0 && gauge.tagID == x.TagID) ||
                    x.DeviceID == gauge.deviceID)
                    && x.AttribID == gauge.attribID;
        })[0];

        if (attr) gauge.refresh(attr.ValueTypeDataTypeID == 1 ? attr.StatusValueInteger : attr.StatusValueDecimal);
    });
}

function buildItem(item, viewMode, cloneDeviceID, isCloneChild) {

    try {
        cloneDeviceID = !cloneDeviceID ? _pageDeviceID : cloneDeviceID;
        var style = getItemStyle(item, cloneDeviceID, viewMode);
        var lblStyle = "";
        var value = style.value != "" ? "value=\"" + style.value + "\"" : "";
        var bindStyle = style.bindStyle != "" ? "style : {" + style.bindStyle + "}" : "";
        var bindAttr = style.bindAttr != "" ? "attr : {" + style.bindAttr + "}" : "";
        style.style = item.PageItemPageItemTypeID == TOOL_IMG && style.style.indexOf("z-index") == -1 ? style.style += "z-index:" + zIndexNorm : style.style;
        var op = isCloneChild && !viewMode ? "opacity:0.7;" : "";

        var imgStyle = "";

        if (style.bind != "" || bindStyle != "" || bindAttr != "")
            bind = "data-bind=\"" + [style.bind, bindStyle, bindAttr].filter(function (val) { return val; }).join(', ') + "\"";
        else
            bind = "";

        cmdClass = viewMode ? "formButton" : "formButtonEditPage";
        pnlBorder = viewMode ? "" : "border-style: solid;border-width: 1px;border-color:gray;";

        switch (item.PageItemPageItemTypeID) {
            case TOOL_CMD:
                return "<input type=\"button\" style=\"z-index:" + zIndexNorm + ";" + op + style.style + "\" " + value + " " + bind + " class=\"" + cmdClass + "\" id=\"" + item.PageItemID + "\"/>";
            case TOOL_IMG:
                
                imgStyle += style.bind.indexOf("onLocation") > -1 ? "cursor: pointer !important; " : "";

                return "<div style=\"" + lblStyle + op + style.style + "\" " + value + " " + bind + " " + style.root + " class=\"imgPage\" id=\"" + item.PageItemID + "\">" +
                    "<div class=\"pnlImgPage\" id=\"pnlImg" + item.PageItemID + "\" style='position: relative;'>" +
                    "</div>";
            case TOOL_LBL:
                
                itemProps = JSON.parse(item.PageItemAttribs);
                var vertText = itemProps.filter(function (x) { return x.propID == PROP_VERT_TEXT })[0];
                lblStyle += style.bind.indexOf("onLocation") > -1 ? "cursor: pointer !important; " : "";
                lblStyle += style.bind.indexOf("cmdUpd") > -1 ? "text-decoration: underline;text-decoration-color: lightblue; cursor: pointer !important;" : "";
                lblStyle += typeof (vertText) != "undefined" && vertText.propValue > 0 ? "writing-mode: vertical-rl;" : "";

                var hover = ""

                if (style.bind.indexOf("onLocation") > -1)
                    hover = "onmouseover =\"this.style.textDecoration = 'underline';\" onmouseout=\"this.style.textDecoration = 'none';\"";
                else
                    hover = "";

                return "<span " + hover + " style=\"" + lblStyle + "display:flex;cursor:default;z-index:" + zIndexNorm + ";" + op + style.style + "\" " + bind + " class=\"lblPage" + (style.style.indexOf("font-size") == -1 ? " autosize" : "") + "\" id=\"" + item.PageItemID + "\">" + style.value + "</span>";
            case TOOL_PNL:
                return "<span style=\"display:flex;" + pnlBorder + op + style.style + "\" " + bind + " class=\"pnlPage\" id=\"" + item.PageItemID + "\"></span>";
            case TOOL_STS:
                return "<div style=\"" + op + style.style + "\" " + value + " " + bind + " " + style.root + " class=\"stsPage\" id=\"" + item.PageItemID + "\">" +
                    "<div class=\"pnlStsPage\" id=\"pnlSts" + item.PageItemID + "\" style='position: relative;'>" +
                    "</div>";
            case TOOL_MRK:
                itemProps = JSON.parse(item.PageItemAttribs);
                var mrkDevID = itemProps.filter(function (x) { return x.propID == PROP_MRK_DEVID })[0];
                var mrkPosX = itemProps.filter(function (x) { return x.propID == PROP_X })[0].propValue;
                var mrkPosY = itemProps.filter(function (x) { return x.propID == PROP_Y })[0].propValue;
                var mrkWidth = itemProps.filter(function (x) { return x.propID == PROP_WIDTH })[0].propValue;
                var mrkPopOvr = itemProps.filter(function (x) { return x.propID == PROP_MRK_POPOVER })[0].propValue;
                var mrkClick = itemProps.filter(function (x) { return x.propID == PROP_MRK_CLICK })[0];
                var mrkPlan = itemProps.filter(function (x) { return x.propID == PROP_MRK_PLAN })[0];
                mrkClick = mrkClick ? mrkClick.propValue : false;
                mrkPlan = mrkPlan ? mrkPlan.propValue : false;

                if (mrkDevID.propValue > 0 || mrkDevID.propValueTag > 0 || cloneDeviceID) {
                    if (mrkDevID.propValueTag > 0)
                        devID = pageViewModel.statusMarkers().filter(function (x) { return x.TagID == mrkDevID.propValueTag })[0].DeviceID;
                    else if (mrkDevID.propValue > 0)
                        devID = mrkDevID.propValue;
                    else
                        devID = cloneDeviceID;

                    devStatus = pageViewModel.statusMarkers().filter(function (x) { return x.DeviceID == devID })[0];
                    mrk = buildMarker(item.PageItemID,
                        devStatus.DeviceID,
                        devStatus.DeviceName,
                        devStatus.StatusDescr,
                        devStatus.IconId,
                        mrkPosX,
                        mrkPosY,
                        mrkWidth,
                        devStatus.MarkerColor,
                        devStatus.NodeLevel,
                        devStatus.DeviceTypeID,
                        mrkClick,
                        mrkPlan).outerHTML;

                    if (mrkPopOvr) markersPopOver.push(item.PageItemID.toString());
                }
                else {
                    mrk = buildMarker(item.PageItemID, -1, "", "", null, mrkPosX, mrkPosY, mrkWidth, "white", -1, -1, mrkClick, mrkPlan).outerHTML;
                }
                return "<div class=\"mrkPage\" id=\"" + item.PageItemID + "\">" + mrk + "</div>"

            case TOOL_EVT:
                var menuTree = $("#divTree");
                var menuDevs = $("#btnTree").show();
                var itemProps = JSON.parse(item.PageItemAttribs);
                evtMaxRows = itemProps.filter(function (x) { return x.propID == PROP_EVT_MAX_ROWS })[0].propValue;
                evtDeviceID = itemProps.filter(function (x) { return x.propID == PROP_DEVID })[0].propValue;
                evtTagID = itemProps.filter(function (x) { return x.propID == PROP_DEVID })[0].propValueTag;
                evtChild = itemProps.filter(function (x) { return x.propID == PROP_EVT_CHILD })[0].propValue;
                evtAttribs = itemProps.filter(function (x) { return x.propID == PROP_EVT_ATTRIBS })[0].propValue;
                evtHeight = itemProps.filter(function (x) { return x.propID == PROP_HEIGHT })[0].propValue;
                evtFontSize = itemProps.filter(function (x) { return x.propID == PROP_TEXT_SIZE })[0].propValue;
                evtLineSize = itemProps.filter(function (x) { return x.propID == PROP_EVT_LINE_HEIGHT })[0].propValue;
                evtImgSize = itemProps.filter(function (x) { return x.propID == PROP_EVT_IMG_SIZE })[0].propValue;
                evtLineSpace = itemProps.filter(function (x) { return x.propID == PROP_EVT_LINE_SPACE })[0].propValue;
                evtHeight = evtHeight ? "height:" + evtHeight + ";" : "";
                evtFontSize = evtFontSize ? "font-size:" + evtFontSize + ";" : "";
                evtLineSize = evtLineSize ? "height:" + evtLineSize + ";" : "height:2vw;";
                evtImgSize = evtImgSize ? "width:" + evtImgSize + ";height:" + evtImgSize : "width:2vw;height:2vw;";
                evtLineSpace = evtLineSpace ? "background-color: #acacac; height:" + evtLineSpace + ";" : "";

                var frameInfoStr = "<div id='divFrameInfo' style='display:none; width:30vw; height:16vw; left:-3vw; top: -17.5vw; position:absolute; box-shadow: -5px 5px 10px rgb(26, 26, 26); z-index:9999; color:cyan'></div>";

                var tableStr = "<table border=\"0\" class=\"dataTable evtTblPage\" id=\"evtTbl" + item.PageItemID + "\">" +
                                    "<tbody data-bind=\"foreach: $root.page.statusHistory\">" +
                                        "<tr class=\"trAlarm\" style=\"border-color:darkgray !important\" data-bind=\"style: { color: StatePriorityColorText, backgroundColor: StatePriorityColorBg }, event: { click: $root.page.onEventClick }, attr: { id: 'evtTr' + $index(), 'data-info': StatusHistoryInfo  }\">" +
                                            "<td>" +
                                                "<table style=\"border-collapse:collapse;\">" +
                                                    "<tr>" +
                                                        "<td rowspan=\"3\" style=\"height:6vh; color:black; font-size:0.7vw; width:2.3vw; user-select: none\" data-bind=\"attr: { id: 'tdAlarmDate' + $index(), 'data-elapsed': Elapsed, 'data-blinked': 'false', 'data-devid': DeviceID, 'data-priorityid' : StatePriorityID, 'data-txtbgcolor': StatePriorityColorBg  }, style:{backgroundColor:colorLum(StatePriorityColorBg, -0.1)}, text: smallDate(StatusHistoryDate)\"></td>" +
                                                    "</tr>" +
                                                    "<tr>" +
                                                        "<td style=\"text-align:center;font-size:0.8vw;\" data-bind=\"style: { color: StatePriorityColorText, backgroundColor: StatePriorityColorBg }\">" +
                                                            "<div data-bind=\"html: '&nbsp;' + DeviceName\" style=\"vertical-align: middle;display:inline-block; margin-top:1vh\"></div>" +
                                                            "<div data-bind=\"style: { backgroundImage: $root.page.deviceImg(IconId) }\" style=\"vertical-align: middle;display:inline-block;background-repeat:no-repeat;background-position:50%;background-size:100%; width:1vw; height: 1.1vw; margin-top:0.7vh\"></div>" +
                                                        "</td>" +
                                                    "</tr>" +
                                                    "<tr>" +
                                                        "<td style=\"text-align:center;font-size:0.8vw\" data-bind=\"style: { color: StatePriorityColorText, backgroundColor: StatePriorityColorBg }\">" +
                                                            "<div data-bind=\"html: MultiAttribName + ': <strong>' + MultiAttribStateName + '<strong>'\" style=\"vertical-align: middle; display:inline-block; margin-top:-2vh\"></div>" +
                                                        "</td>" +
                                                    "</tr>" +
                                                "</table>" +
                                            "</td>" +
                                        "</tr>" +
                                    "</tbody>" +
                                "</table>" +
                                frameInfoStr;

                updateStatusHistory();

                setTimeout(function () {
                    $("#evtTbl" + item.PageItemID).tableHeadFixer();
                }, 50);

                return "<div class=\"evtPage\" style=\"position:absolute;z-index:" + zIndexNorm + ";" + op + style.style + "\" id=\"" + item.PageItemID + "\">" +
                    "<div style=\"width:100%;" + evtHeight + "\">" +
                    tableStr +
                    "</div>" +
                    "</div>";

            case TOOL_STAFF:
                var itemProps = JSON.parse(item.PageItemAttribs);
                evtMaxRows = itemProps.filter(function (x) { return x.propID == PROP_EVT_MAX_ROWS })[0].propValue;
                staffDeviceID = itemProps.filter(function (x) { return x.propID == PROP_DEVID })[0].propValue;
                staffTagID = itemProps.filter(function (x) { return x.propID == PROP_DEVID })[0].propValueTag;
                evtHeight = itemProps.filter(function (x) { return x.propID == PROP_HEIGHT })[0].propValue;
                evtFontSize = itemProps.filter(function (x) { return x.propID == PROP_TEXT_SIZE })[0].propValue;
                evtLineSize = itemProps.filter(function (x) { return x.propID == PROP_EVT_LINE_HEIGHT })[0].propValue;
                evtFontSize = evtFontSize ? evtFontSize : null;
                evtMaxTime = itemProps.filter(function (x) { return x.propID == PROP_STF_MAX_TIME })[0].propValue;
                evtTime = itemProps.filter(function (x) { return x.propID == PROP_STF_UPD_TIME })[0].propValue;

                /*{ propID: PROP_STF_MAX_TIME, itemTypeID: [TOOL_STAFF] },
                            { propID: PROP_STF_UPD_TIME, itemTypeID: [TOOL_STAFF] }*/

                setTimeout(function () {
                    $('#divRFTagHistory').append($('<div/>').load('controls/rFTagHistory.html?' + $.cookie("Version"), function () {
                        initRFTagHistory(evtLineSize, evtHeight, evtMaxRows, evtFontSize, evtMaxTime, evtTime, true);
                        updateStaffHistory();
                    }));
                }, 50);

                return "<div style=\"position:absolute;z-index:" + zIndexNorm + ";" + style.style + "\" class=\"staffPage\" id=\"" + item.PageItemID + "\"><div id=\"divRFTagHistory\" style=\"width:100%;height:100%\"data-bind=\"noBinding: true\"></div></div>";

            case TOOL_GAU: case TOOL_GAU2:

                var itemProps = JSON.parse(item.PageItemAttribs);
                var deviceID = itemProps.filter(function (x) { return x.propID == PROP_DEVID })[0].propValue;
                var tagID = itemProps.filter(function (x) { return x.propID == PROP_DEVID })[0].propValueTag;
                var attribID = itemProps.filter(function (x) { return x.propID == PROP_ATTRID })[0].propValue;
                var width = itemProps.filter(function (x) { return x.propID == PROP_WIDTH })[0].propValue;
                var minVal = itemProps.filter(function (x) { return x.propID == PROP_GAU_MIN })[0].propValue;
                var maxVal = itemProps.filter(function (x) { return x.propID == PROP_GAU_MAX })[0].propValue;
                var text = itemProps.filter(function (x) { return x.propID == PROP_TEXT })[0].propValue;
                var textSize = itemProps.filter(function (x) { return x.propID == PROP_TEXT_SIZE })[0].propValue;
                var txtColor = itemProps.filter(function (x) { return x.propID == PROP_COLOR })[0].propValue;
                var valColor = itemProps.filter(function (x) { return x.propID == PROP_GAU_VALCOLOR })[0].propValue;
                var x = itemProps.filter(function (x) { return x.propID == PROP_X })[0].propValue;
                var y = itemProps.filter(function (x) { return x.propID == PROP_Y })[0].propValue;

                width = width ? "width:" + width + ";" : "";
                transf = "";

                if (x.indexOf("%") > -1 && y.indexOf("%") > -1)
                    transf = "transform: translate(-" + x + ", -" + y + ");"
                else if (x.indexOf("%") > -1 && y.indexOf("%") == -1)
                    transf = "transform: translate(-" + x + ", 0);"
                else if (x.indexOf("%") == -1 && y.indexOf("%") > -1)
                    transf = "transform: translate(0, -" + y + ");"

                x = x ? "left:" + x + ";" : "";
                y = y ? "top:" + y + ";" : "";

                if (item.PageItemPageItemTypeID == TOOL_GAU) {
                    var tkColor = itemProps.filter(function (x) { return x.propID == PROP_GAU_TKCOLOR })[0].propValue;
                    var bgColor = itemProps.filter(function (x) { return x.propID == PROP_BGCOLOR })[0].propValue;
                    var labels = itemProps.filter(function (x) { return x.propID == PROP_GAU_LABELS })[0].propValue;
                    var colors = itemProps.filter(function (x) { return x.propID == PROP_GAU_COLORS })[0].propValue;
                    var height = itemProps.filter(function (x) { return x.propID == PROP_HEIGHT })[0].propValue;
                    height = height ? "height:" + height + ";" : "";

                    setTimeout(buildGauge, 100, item.PageItemID, deviceID == -3 ? cloneDeviceID : deviceID, tagID,
                        attribID, minVal, maxVal, text, textSize, labels, bgColor, colors, txtColor, tkColor, valColor);

                    return "<div id=\"div" + item.PageItemID + "\" style=\"position:absolute;z-index:" + zIndexNorm + ";" + width + height + x + y + transf + "\">" +
                        "<canvas style=\"visibility:collapse\" class=\"gaugePage\" id=\"" + item.PageItemID + "\"></canvas>" +
                        "</div>";
                }
                else {

                    var colors = itemProps.filter(function (x) { return x.propID == PROP_GAU2_COLORS })[0].propValue;
                    var thickness = itemProps.filter(function (x) { return x.propID == PROP_GAU2_THICK })[0].propValue;
                    var decimals = itemProps.filter(function (x) { return x.propID == PROP_GAU2_DECIMALS })[0].propValue;
                    var pointer = itemProps.filter(function (x) { return x.propID == PROP_GAU2_POINTER })[0].propValue;
                    var donut = itemProps.filter(function (x) { return x.propID == PROP_GAU2_DONUT })[0].propValue;
                    var symbol = itemProps.filter(function (x) { return x.propID == PROP_GAU2_SYMBOL })[0].propValue;

                    setTimeout(buildGauge2, 100, item.PageItemID, deviceID == -3 ? cloneDeviceID : deviceID, tagID,
                        attribID, minVal, maxVal, text, textSize, colors, txtColor, valColor, thickness,
                        decimals, pointer, donut, symbol);

                    return "<div id=\"div" + item.PageItemID + "\" style=\"background-color:transparent;position:absolute;z-index:" + zIndexNorm + ";" + width + x + y + transf + "\">" +
                        "<div style=\"\" class=\"gauge2Page\" id=\"" + item.PageItemID + "\" >" +
                        "</div>";
                }
        }
    }
    catch (e) {
        return "<div style=\"color:red\">[" + item.PageItemName + "]</div>";
    }
}

var evtMaxRows, evtDeviceID, evtChild, evtAttribs, evtTagID;
var childItems = null;
function getChildPageItem(result) { childItems = result; }

function getChildren(pageID, parentItemID) {
    _api("GetList", "PageItem", "PageItemGet", pageID + "/" + parentItemID, getChildPageItem, null, true);
}
function getItemVal(item) {

    var itemProps = JSON.parse(item.PageItemAttribs);
    itemDevType = ko.utils.arrayFilter(itemProps, function (x) { return (x.propID === PROP_DEV_TYPEID); })[0];
    itemDevTypeChild = ko.utils.arrayFilter(itemProps, function (x) { return (x.propID === PROP_DEV_PARENT_TYPEID); })[0];

    itemBasePosX = ko.utils.arrayFilter(itemProps, function (x) { return (x.propID === PROP_X); })[0];
    itemBasePosY = ko.utils.arrayFilter(itemProps, function (x) { return (x.propID === PROP_Y); })[0];

    if (itemBasePosX.propValue) {
        itemUnitPosX = itemBasePosX.propValue.split(parseFloat(itemBasePosX.propValue))[1];
        itemBasePosX = parseFloat(itemBasePosX.propValue);
    }

    if (itemBasePosY.propValue) {
        itemUnitPosY = itemBasePosY.propValue.split(parseFloat(itemBasePosY.propValue))[1];
        itemBasePosY = parseFloat(itemBasePosY.propValue);
    }

    itemClonePosX = ko.utils.arrayFilter(itemProps, function (x) { return (x.propID === PROP_CLONE_POS_X); })[0];
    itemClonePosY = ko.utils.arrayFilter(itemProps, function (x) { return (x.propID === PROP_CLONE_POS_Y); })[0];
    itemClonePosX = itemClonePosX ? itemClonePosX.propValue : null;
    itemClonePosY = itemClonePosY ? itemClonePosY.propValue : null;

    return {
        props: itemProps,
        devType: itemDevType,
        childDevType: itemDevTypeChild,
        basePosX: itemBasePosX,
        basePosY: itemBasePosY,
        unitPosX: itemUnitPosX,
        unitPosY: itemUnitPosY,
        clonePosX: itemClonePosX,
        clonePosY: itemClonePosY
    };
}

function bgSize($el, $elPnl, cb) {
    try {
        $('<img />')
           .on('load', function () { cb($el, $elPnl, this.width, this.height); })
           .attr('src', $el.css('background-image').match(/^url\("?(.+?)"?\)$/)[1]);
    }
    catch (e) {
    }
}

function resizeImgPanels() {

    $("div[id^='pnlImg'], div[id^='pnlSts']").each(function (index) {
        var itemID;
        var img = $('#' + itemID)[0];

        if ($(this)[0].id.match(/pnlImg(\d+)/))
            itemID = $(this)[0].id.match(/pnlImg(\d+)/)[1];
        else
            itemID = $(this)[0].id.match(/pnlSts(\d+)/)[1];

        bgSize($('#' + itemID), $(this), function (el, elPnl, width, height) {

            e = document.getElementById(el[0].id);

            if (e.style.height && !e.style.width) {
                r = height / el.height();
                newHeight = el.height();
                newWidth = width / r;
                elPnl.width(newWidth + "px");
                elPnl.height(newHeight + "px");
            }
            else if (!e.style.height && e.style.width) {
                r = width / el.width();
                newHeight = height / r;
                newWidth = el.width();
                elPnl.width(newWidth + "px");
                elPnl.height(newHeight + "px");
            }
        });
    });
}

function redrawPagePopover() {
    $('.markerPage').each(function () {

        var iconImg = "";
        var attribString = "";
        var attrTbl = "<table border='0'>{0}</table>";
        var devRowImg = "<tr><td class='popoverDeviceName'>{1}<br/><img src='{0}' style='height:4vw'/></td></tr><tr><td style='height:2vh'></td></tr>";
        var devRow = "<tr><td class='popoverDeviceName' colspan='2'>{0}</td></tr>";
        var attrRow = "<tr><td class='popoverAttribName'>{0}&nbsp;<strong>{1}</strong></td></tr>";
        var alrmRow = "<tr><td class='popoverAttribName'>{0}&nbsp;<span style='background-color:{3}'>&nbsp;<strong>{1}</strong></span></td></tr>"
        var parentRow = "<tr><td class='popoverAttribName'>§§TEXT/SOURCE&nbsp;<strong>{0}</strong></td></tr>";
        var atTag = "<div class='PopoverAttribName'>";
        var atTagE = "</div>";
        var mrkID = $(this)[0].id;
        var pageItemID = mrkID.match(/marker(\d+)/)[1];

        if ($.inArray(pageItemID, markersPopOver) == -1)
            return true;

        var deviceID = pageMarkers.filter(function (x) { return x.id == mrkID })[0].deviceID;
        var deviceAttribs = pageViewModel.deviceStatus().filter(function (x) { return x.DeviceID == deviceID && x.ToolTip });
        var deviceStatus = pageViewModel.statusMarkers().filter(function (x) { return x.DeviceID == deviceID })[0];

        if(deviceStatus.StatusAttribID)

        if (deviceStatus.IconImgId > 0) {
            iconImg = "data:image;base64," + _icons[deviceStatus.IconImgId].IconImg;
            attribString = devRowImg.format(iconImg, deviceStatus.DeviceName);
        }
        else {
            attribString = devRow.format(deviceStatus.DeviceName);
        }

        attribString += attrRow.format("§§TEXT/TYPE", deviceStatus.DeviceTypeName) +
                        attrRow.format("§§TEXT/MODEL", deviceStatus.DeviceModelName);

        attribString += deviceStatus.DeviceSerialNumb != "" ?
                        attrRow.format("§§TEXT/SERIAL", deviceStatus.DeviceSerialNumb) :
                        "";

        $(deviceAttribs).each(function () {
            if (deviceStatus.StatusAttribID != $(this)[0].AttribID)
                attribString += attrRow.format($(this)[0].AttribName + ": ", $(this)[0].DisplayValue);
        });

        attribString += deviceStatus.StatusDescr != "" ?
                       alrmRow.format("", deviceStatus.StatusDescr, deviceStatus.TextColor, deviceStatus.TextBgColor) :
                       alrmRow.format("", "§§TEXT/UNASSIGNED", "white", "darkgray");

        if (deviceStatus.FromParent && deviceStatus.StatusDeviceParentID > 0) {
            attribString += parentRow.format(deviceStatus.StatusDeviceParentName);
        }
        if (deviceStatus.FromChildren && deviceStatus.StatusDeviceChildID > 0) {
            attribString += parentRow.format(deviceStatus.StatusDeviceChildName);
        }

        $(this)[0].setAttribute("data-content", attrTbl.format(attribString));
        
        if ($(this).data()['bs.popover'] && $(this).data()['bs.popover'].tip().hasClass('in')) {
            //aggiornamento popover attivo
            $(this).data()['bs.popover'].tip().find(".popover-content").html(attribString)
        }
    });
}

function renderPage(viewMode, pageDeviceID) {
    var itemsDone = "";
    var itemsClone = [];
    var item, devs, childDevs;
    var itemVal;

    pageViewMode = viewMode;

    if (!pageViewModel.currentPage() || rendering)
        return;

    _pageDeviceID = pageDeviceID;

    if (window.location.href.indexOf("DevicePage.aspx") > -1)
        $('#trMainContentInfo').empty();

    $("#divPageRoot").empty();
    _api("GetList", "PageItem", "PageItemGet", pageID + "/0", getPageItem, null, true);
    pageViewModel.items(pageItems);

    if (pageItems == -1 || pageItems.length == 0) return;

    rendering = true;

    gauges = [];
    gauges2 = [];
    pageMarkers = [];
    markersPopOver = [];

    $.each(pageItems, function (index, value) {
        itemVal = getItemVal(value);
        
        if (itemVal.devType && (itemVal.devType.propValue > 0 || itemVal.devType.propValueTag > 0)) { // clonable element
            value = cloneJSObj(value);

            if (itemVal.devType.propValueTag > 0)
                devs = pageViewModel.deviceByTag(itemVal.devType.propValueTag, itemVal.childDevType.propValue);
            else
                devs = pageViewModel.deviceByType(itemVal.devType.propValue, itemVal.childDevType.propValue);

            var itemID = value.PageItemID;

            $.each(devs, function (devIndex, dev) { // make a clone for each device

                ko.utils.arrayFilter(itemVal.props, function (x) {
                    return (x.propID === PROP_X);
                })[0].propValue = ((devIndex * itemVal.clonePosX) + itemVal.basePosX) + itemVal.unitPosX;

                ko.utils.arrayFilter(itemVal.props, function (x) {
                    return (x.propID === PROP_Y);
                })[0].propValue = ((devIndex * itemVal.clonePosY) + itemVal.basePosY) + itemVal.unitPosY;

                value.PageItemID = devIndex == 0 ? itemID : itemID + "_" + devIndex;
                value.PageItemAttribs = jsonBindingStringify(itemVal.props);
                item = buildItem(value, viewMode, dev.DeviceID, devIndex != 0);

                if (value.NodeLevel == 1)
                    $("#divPageRoot").append(item);
                else if ($('#pnlImg' + value.PageItemParentID)[0])
                    $('#pnlImg' + value.PageItemParentID).append(item);
                else
                    $("#" + value.PageItemParentID).append(item);

                itemsClone.push({ deviceID: dev.DeviceID, pageItemID: value.PageItemID });
            });

            itemsDone += "|" + itemID + "|";

            // element may have children
            if (value.PageItemPageItemTypeID == TOOL_PNL || value.PageItemPageItemTypeID == TOOL_IMG) {
                childItems = [];
                getChildDone = null;
                getChildren(value.PageItemPageID, itemID);

                // make a clone for each child
                $.each(childItems, function (childIndex, child) {
                    var childItemID = child.PageItemID;
                    child = cloneJSObj(child);
                    var childVal = getItemVal(child);

                    if (childVal.devType && (childVal.devType.propValue > 0 || childVal.devType.propValueTag > 0)) { // child clone is related to another device type
                        $.each(itemsClone, function (parentCloneIndex, parentClone) {

                            if (childVal.devType.propValueTag > 0)
                                childDevs = pageViewModel.deviceByTag(childVal.devType.propValueTag, parentClone.deviceID);
                            else
                                childDevs = pageViewModel.deviceByType(childVal.devType.propValue, parentClone.deviceID);

                            $.each(childDevs, function (devIndex, dev) {

                                ko.utils.arrayFilter(childVal.props, function (x) {
                                    return (x.propID === PROP_X);
                                })[0].propValue = ((devIndex * childVal.clonePosX) + childVal.basePosX) + childVal.unitPosX;

                                ko.utils.arrayFilter(childVal.props, function (x) {
                                    return (x.propID === PROP_Y);
                                })[0].propValue = ((devIndex * childVal.clonePosY) + childVal.basePosY) + childVal.unitPosY;

                                child.PageItemID = devIndex == 0 ? child.PageItemID : child.PageItemID + "_" + devIndex;
                                child.PageItemAttribs = jsonBindingStringify(childVal.props);
                                item = buildItem(child, viewMode, dev.DeviceID, devIndex != 0);

                                $("#" + (parentCloneIndex == 0 ? child.PageItemParentID : child.PageItemParentID + "_" + parentCloneIndex)).append(item);

                            });

                            itemsDone += "|" + childItemID + "|";
                        });
                    }
                    else { // child clone is related to the parent device type

                        $.each(devs, function (devIndex, dev) {
                                child.PageItemID = devIndex == 0 ? childItemID : childItemID + "_" + devIndex;
                                item = buildItem(child, viewMode, dev.DeviceID, devIndex != 0);
                                var cID = (devIndex == 0 ? child.PageItemParentID : child.PageItemParentID + "_" + devIndex);
                                if (child.NodeLevel == 1)
                                    $("#divPageRoot").append(item);
                                else if ($('#pnlImg' + cID)[0])
                                    $('#pnlImg' + cID).append(item);
                                else
                                    $("#" + cID).append(item);
                        });

                        itemsDone += "|" + childItemID + "|";
                    }
                });
            }
        }
        else if (itemsDone.indexOf("|" + value.PageItemID + "|") == -1) { // not clonable element
            item = buildItem(value, viewMode);
            if (value.NodeLevel == 1)
                $("#divPageRoot").append(item);
            else if ($('#pnlImg' + value.PageItemParentID)[0])
                $('#pnlImg' + value.PageItemParentID).append(item);
            else
                $("#" + value.PageItemParentID).append(item);
        }
    });

    ko.cleanNode($("#divPageRoot")[0]);
    ko.applyBindings({ page: pageViewModel }, $("#divPageRoot")[0]);

    redrawPagePopover();
    setTimeout(function () {
        resizeImgPanels();
        updateGauges();
        resizeLabelFonts();
        updateStats();
        addPageMarkerListeners();
        rendering = false;
        if (typeof setPagePosition == 'function')
            setPagePosition();

        if (pageViewMode)
            $('#divPageRoot').fadeIn();

        if ($("#loading").length > 0)
            $("#loading").remove();
    }, 0);
    $('.markerPage').popover({ html: true, container: 'body'  });

    if (viewMode)
        return;

    if (lastAction == "add") {
        selectItem();
    }
    else if (pageViewModel.selectedItem() != undefined) {
        var selProp = pageViewModel.selectedProp();
        var selIndex = pageViewModel.selectedPropIndex();
        pageItemID = pageViewModel.selectedItem().PageItemID;
        selectItem();
        pageViewModel.selectProp(selIndex, selProp);
    }
}

function _imgClickPush(target) {
    if (target.className == "imgPage") {
        $(target).css({ filter: "invert(100%)" });

        setTimeout(function () {
            $(target).css({ filter: "" });
        }, 400);
    }
}

var PageViewModel = function (viewMode) {
    var self = this;
    self.viewMode = ko.observable(viewMode);
    self.items = ko.observableArray();
    self.property = ko.observableArray(props); //
    self.selectedItemID = ko.observable();
    self.selectedItem = ko.observable();
    self.selectedProp = ko.observable();
    self.selectedPropIndex = ko.observable();
    self.commandType = ko.observableArray(); //
    self.device = ko.observableArray(); //
    self.selLocation = ko.observableArray();
    self.deviceModelAttrib = ko.observableArray(); //
    self.multiAttribState = ko.observableArray(); //
    self.multiAttrib = ko.observableArray();
    self.statusMarkers = ko.observableArray(); //
    self.deviceStatusDeviceType = ko.observableArray();
    self.deviceStatusDevice = ko.observableArray(); //
    self.deviceStatus = ko.observableArray(); //
    self.statusHistory = ko.observableArray(); //
    self.selectedCommandTypeID = ko.observableArray();
    self.itemProperty = ko.observableArray(); //
    self.currentPage = ko.observable(); //
    self.showExpr = ko.observable(false);
    self.selectedExpr = ko.observableArray();
    self.selectedAttribs = ko.observableArray();
    self.selectedAttribsIndex = ko.observableArray();
    self.attribs = ko.observableArray();
    self.exprType = ko.observableArray([{ typeID: 1, typeName: '§§TEXT/DEVICE' }, { typeID: 2, typeName: 'Tag' }]);
    self.showTag = ko.observable(undefined);
    self.icon = ko.observableArray();
    self.xAlign = ko.observableArray([{ alignID: 1, alignName: '§§ALIGN/LEFT' }, { alignID: 2, alignName: '§§ALIGN/MIDDLE' }, { alignID: 3, alignName: '§§ALIGN/RIGHT' }]);
    self.yAlign = ko.observableArray([{ alignID: 1, alignName: '§§ALIGN/TOP' }, { alignID: 2, alignName: '§§ALIGN/MIDDLE' }, { alignID: 3, alignName: '§§ALIGN/BOTTOM' }]);
    self.zIndex = ko.observableArray([{ zIndexID: 1, zIndexName: '§§ALIGN/TOP' }, { zIndexID: 2, zIndexName: '§§ALIGN/BOTTOM' }]);

    self.currentLocationName = ko.observable('[CURR_LOC]');
    self.currentLocationID = ko.observable();

    self.parentLocationName = ko.observable('[PARENT_LOC]');
    self.parentLocationID = ko.observable();

    self.prevLocationName = ko.observable('[PREV_LOC]');
    self.prevLocationID = ko.observable();

    self.nextLocationName = ko.observable('[NEXT_LOC]');
    self.nextLocationID = ko.observable();

    self.locationTree = ko.observableArray();

    self.exprCmd = function (exprTagID, exprDeviceID, AttribID, MultiAttribStateID, CommandTypeID, TagID, DeviceID, Params, ConfirmMessage, ConfirmExpr, Event) { // *
        if (!self.viewMode())
            return;

        _imgClickPush(Event.target);

        var exprOk = ko.utils.arrayFilter(self.deviceStatus(), function (x) {
            return (((exprDeviceID != null && x.DeviceID == exprDeviceID) || (exprTagID != null && x.TagID == exprTagID)) &&
                    x.AttribID == AttribID && x.MultiAttribStateID == MultiAttribStateID);
        });

        var dev = ko.utils.arrayFilter(self.deviceStatusDevice(), function (x) {
            return (TagID != null && x.TagID == TagID) || (DeviceID != null && x.DeviceID == DeviceID)
        });

        if (exprOk.length < 1) return;

        $.each(ConfirmExpr, function (index, expr) {
            var confirmExprOk = ko.utils.arrayFilter(self.deviceStatus(), function (x) {
                return (((expr.deviceID != null && x.DeviceID == expr.deviceID) || (expr.tagID != null && x.TagID == expr.tagID)) &&
                        x.AttribID == expr.attribID && x.MultiAttribStateID == expr.stateID);
            }).length > 0;
            if (confirmExprOk) {
                ConfirmMessage = expr.propValue;
                return false;
            }
        });

        if (ConfirmMessage) {
            bootbox.confirm(ConfirmMessage, function (result) {
                if (!result) return
                if (dev.length > 0)
                    execCommand(this, dev[0].DeviceID, CommandTypeID, Params, ConfirmMessage, Event);
                else
                    execCommand(this, exprDeviceID, CommandTypeID, Params, ConfirmMessage, Event);
            });
            return;
        }

        if (dev.length > 0)
            execCommand(this, dev[0].DeviceID, CommandTypeID, Params, ConfirmMessage, Event);
        else
            execCommand(this, exprDeviceID, CommandTypeID, Params, ConfirmMessage, Event);
    }

    self.expr = function (TagID, DeviceID, AttribID, MultiAttribStateID, Value, ValMin, ValMax) { //
        if (DeviceID > 0)
            TagID = null;

      // page.expr(38, null, 21, 27, 'null', null, null)

        if (!MultiAttribStateID) {
            return ko.utils.arrayFilter(self.deviceStatus(), function (x) {
                return (((DeviceID != null && x.DeviceID == DeviceID) || (TagID != null && x.TagID == TagID)) &&
                        x.AttribID == AttribID && x.StatusValueDecimal >= ValMin && x.StatusValueDecimal <= ValMax);
            }).length > 0 ? Value : "";
        }
        else {

            var x = ko.utils.arrayFilter(self.deviceStatus(), function (x) {
                return (((DeviceID != null && x.DeviceID == DeviceID) || (TagID != null && x.TagID == TagID)) &&
                        x.AttribID == AttribID && x.MultiAttribStateID == MultiAttribStateID);
            });

            return ko.utils.arrayFilter(self.deviceStatus(), function (x) {
                return (((DeviceID != null && x.DeviceID == DeviceID) || (TagID != null && x.TagID == TagID)) &&
                        x.AttribID == AttribID && x.MultiAttribStateID == MultiAttribStateID);
            }).length > 0 ? Value : "";
        }
    };

    self.parseValue = function (str, deviceID, tagID, attribID) { //

        attrib = ko.utils.arrayFilter(self.deviceStatus(), function (x) {
            return (((deviceID != null && x.DeviceID == deviceID) || (tagID != null && x.TagID == tagID)) &&
                    (!attribID || x.AttribID == attribID));
        })[0];

        if (!attrib && str.indexOf('@') == -1)
            return str;

        if (typeof (attrib) != "undefined")
            str = parseTags(str, attrib.DeviceID);
        else
            str = parseTags(str, 0);

        if (!attribID) {
            return str;
        }
        else {
            attribVal = attrib ? "<strong>" + attrib.DisplayValue + "</strong>" : "";

            if (str.indexOf("%a") > -1)
                return str.replace("%a", attribVal);
            else if (str.length > 0 && attrib && attrib.DisplayValue.length > 0)
                return str + "&nbsp;" + attribVal;
            else if (attrib && attrib.DisplayValue.length > 0)
                return attribVal;
            else
                return str;
        }
    }

    self.deviceByType = function (deviceTypeID, parentDeviceID) { //
        if (deviceTypeID == undefined)
            return null;

        var devs = ko.utils.arrayFilter(self.deviceStatus(), function (x) {
            return (x.DeviceTypeID == deviceTypeID) &&
                    (!parentDeviceID || x.DeviceParentID == parentDeviceID);
        });

        return arrayObjDistinct(devs, function (x) { return x.DeviceID; });
    };

    self.deviceByTag = function (tagID, parentDeviceID) { //
        if (tagID == undefined)
            return null;

        var devs = ko.utils.arrayFilter(self.deviceStatus(), function (x) {
            return (x.TagID == tagID) &&
                    (!parentDeviceID || x.DeviceParentID == parentDeviceID);
        });

        return arrayObjDistinct(devs, function (x) { return x.DeviceID; });
    };

    self.cmd = function (TagID, DeviceID, CommandTypeID, Params, ConfirmMessage, ConfirmExpr, Event) { // !

        if (!self.viewMode())
            return;

        _imgClickPush(Event.target);

        var dev = ko.utils.arrayFilter(self.deviceStatusDevice(), function (x) {
            return (((DeviceID != null && x.DeviceID == DeviceID) || (TagID != null && x.TagID == TagID)));
        });

        $.each(ConfirmExpr, function (index, expr) {
            var confirmExprOk = ko.utils.arrayFilter(self.deviceStatus(), function (x) {
                return (((expr.deviceID != null && x.DeviceID == expr.deviceID) || (expr.tagID != null && x.TagID == expr.tagID)) &&
                        x.AttribID == expr.attribID && x.MultiAttribStateID == expr.stateID);
            }).length > 0;
            if (confirmExprOk) {
                ConfirmMessage = expr.propValue;
                return false;
            }
        });

        if (ConfirmMessage) {
            bootbox.confirm(ConfirmMessage, function (result) {
                if (!result) return
                if (dev.length > 0)
                    execCommand(this, dev[0].DeviceID, CommandTypeID, Params, ConfirmMessage, Event);
            });
            return;
        }

        if (dev.length > 0)
            execCommand(this, dev[0].DeviceID, CommandTypeID, Params, ConfirmMessage, Event);
    }

    self.cmdUpd = function (TagID, DeviceID, AttribID, CommandTypeID, Event, Reload) {

        var dev = ko.utils.arrayFilter(self.deviceStatusDevice(), function (x) {
            return (((DeviceID != null && x.DeviceID == DeviceID) || (TagID != null && x.TagID == TagID)));
        });

        var attrib = ko.utils.arrayFilter(pageViewModel.deviceStatus(), function (x) {
            return (((DeviceID != null && x.DeviceID == DeviceID) || (TagID != null && x.TagID == TagID)) &&
                    (!AttribID || x.AttribID == AttribID));
        })[0];

        if (attrib.MultiAttribID > 0) { // MultiAttrib

            updateDisabled = true;
            var options = [];
            var states = self.multiAttribStateByAttribID(attrib.AttribID);
            $.each(states, function (index, state) {
                options.push({ text: state.MultiAttribStateName, value: state.MultiAttribStateID });
            });

            bootbox.prompt({
                title: "§§MSG/SELECT_NEW_VALUE",
                inputType: 'select',
                inputOptions: options,
                callback: function (value) {
                    if (!value) {
                        updateDisabled = false;
                        return;
                    }
                    var Params = "{'AttribID': " + AttribID + ", 'DataTypeID': " + attrib.ValueTypeDataTypeID + ", 'Value' : " + value + "}";
                    execCommand(this, dev[0].DeviceID, CommandTypeID, Params, null, Event, Reload);
                }
            });
        }
        else {
            updateDisabled = true;

            var defValue = "";

            bootbox.prompt({
                title: "§§MSG/INSERT_NEW_VALUE",
                value: attrib.ValueTypeDataTypeID == 3 ? attrib.StatusValueVarchar : "",
                inputType: attrib.ValueTypeDataTypeID == 3 ? "textarea" : "text",
                callback: function (value) {
                    if (!value) {
                        updateDisabled = false;
                        return;
                    }
                    var reg = new RegExp(attrib.ValueTypeRegEx);
                    if (!reg.test(value)) {
                        bootbox.alert("§§MSG/VALUE_INVALID");
                        return;
                    }

                    if (attrib.ValueTypeDataTypeID == 2)
                        value = value.replace(",", ".");

                    var Params = "{'AttribID': " + AttribID + ", 'DataTypeID': " + attrib.ValueTypeDataTypeID + ", 'Value' : '" + value + "'}";
                    execCommand(this, dev[0].DeviceID, CommandTypeID, Params, null, Event, Reload);
                }
            });
        }
    }

    self.attribByTagID = function (tagID, multiAttribOnly, forExpr) {
        if (tagID == undefined || tagID < 0)
            return null;

        return ko.utils.arrayFilter(self.deviceModelAttrib(), function (x) {
            modelID = self.deviceStatus().filter(function (x) { return x.TagID == tagID; })[0].DeviceModelID;
            return (
                       x.DeviceModelID == modelID &&
                       (
                           (forExpr && (x.AttribMultiAttribID > 0 || x.ValueTypeDataTypeID == 2)) ||
                           (!forExpr && (!multiAttribOnly || x.AttribMultiAttribID > 0))
                       )
                   );
        });
    };

    self.attribByDevice = ko.computed(function () {
        var dev = ko.utils.arrayFilter(self.itemProperty(), function (x) { return (x.propType === PROP_TYPE_DEVID); })[0];
        var devType = ko.utils.arrayFilter(self.itemProperty(), function (x) { return (x.propID === PROP_DEV_TYPEID); })[0];
        var devTypeChild = ko.utils.arrayFilter(self.itemProperty(), function (x) { return (x.propID === PROP_DEV_PARENT_TYPEID); })[0];

        if (!dev) return undefined;

        dev = cloneJSObj(dev);
        if (devTypeChild.propValueTag) {
            return self.attribByTagID(devTypeChild.propValueTag);
        }
        else if (dev.propValue == -3 && devType && devType.propValue > 0) {
            devType = devType.propValue;
            dev = null;
        }
        else if (dev.propValue == -3 && devTypeChild && devTypeChild.propValue > 0) {
            devType = devTypeChild.propValue;
            dev = null;
        }
        else if (dev.propValue == -3) {//!!!
            dev.propValue = _pageDeviceID;
        }

        typeFilter = self.selectedItem() && (self.selectedItem().PageItemPageItemTypeID == TOOL_GAU ||
                                            self.selectedItem().PageItemPageItemTypeID == TOOL_GAU2) ?
                                            true : false;

        return ko.utils.arrayFilter(this.deviceModelAttrib(), function (x) {

            model = self.deviceStatus().filter(function (x) {
                return (dev && dev.propValueTag > 0 && x.TagID == dev.propValueTag) ||
                        (dev && dev.propValue > 0 && x.DeviceID == dev.propValue) ||
                        (devType > 0 && x.DeviceTypeID == devType);
            });

            if (model.length > 0)
                return x.DeviceModelID == model[0].DeviceModelID &&
                        (!typeFilter ||
                        (typeFilter && (x.ValueTypeDataTypeID == 1 ||
                                        x.ValueTypeDataTypeID == 2)));
            else
                return undefined;
        });
    }, this);

    self.attribByDeviceID = function (deviceID, multiAttribOnly, forExpr) {
        deviceID = deviceID == -3 ? _pageDeviceID : deviceID;

        if (deviceID == undefined)
            return null;

        devType = ko.utils.arrayFilter(self.itemProperty(), function (x) { return (x.propID === PROP_DEV_TYPEID); })[0];
        devTypeChild = ko.utils.arrayFilter(self.itemProperty(), function (x) { return (x.propID === PROP_DEV_PARENT_TYPEID); })[0];

        if (devTypeChild.propValueTag) {
            return self.attribByTagID(devTypeChild.propValueTag, multiAttribOnly, forExpr);
        }
        else if (devType && devType.propValue > 0) {
            devType = devType.propValue;
            deviceID = null;
        }
        else if (devTypeChild && devTypeChild.propValue > 0) {
            devType = devTypeChild.propValue;
            deviceID = null;
        }

        return ko.utils.arrayFilter(self.deviceModelAttrib(), function (x) {
            var model = self.deviceStatus().filter(function (x) {
                return (deviceID && x.DeviceID == deviceID) ||
                        (devType && x.DeviceTypeID == devType)
            });
            if (model.length > 0)
                return (
                        x.DeviceModelID == model[0].DeviceModelID &&
                        (
                            (forExpr && (x.AttribMultiAttribID > 0 || x.ValueTypeDataTypeID == 2)) ||
                            (!forExpr && (!multiAttribOnly || x.AttribMultiAttribID > 0))
                        )
                    );
            else
                return undefined;
        });
    };

    self.multiAttribStateByAttribID = function (attribID) { //
        if (attribID == undefined)
            return null;

        return ko.utils.arrayFilter(self.multiAttribState(), function (x) {
            multiAttribID = self.deviceModelAttrib().filter(function (x) { return x.AttribAssignAttribID == attribID; })[0].AttribMultiAttribID;
            return (x.MultiAttribStateMultiAttribID === multiAttribID);
        });
    };

    self.attribDataTypeID = function (attribID) { //
        if (attribID == undefined)
            return null;

        var attr = ko.utils.arrayFilter(pageViewModel.deviceStatus(), function (x) {
            return x.AttribID == attribID;
        })[0];

        if (attr)
            return attr.ValueTypeDataTypeID;
        else
            return null;
    };

    self.selectProp = function (index, item) {
        self.selectedProp(item);
        self.selectedPropIndex(index);
        if (!item) return true;

        if (self.showExpr()) {
            ko.mapping.fromJS(item.proprExprList, {}, pageViewModel.selectedExpr);
            setTimeout(function () {
                $(".colorInput").spectrum({ showInput: true, preferredFormat: "hex" });
                $("#tblExpr").tableHeadFixer();
            }, 100);
            $('#divExpr')[0].style.visibility = "visible";
        }
        else if (item.propID == PROP_EVT_ATTRIBS) {
            self.selectedAttribsIndex(index);
            pageViewModel.selectedAttribs(item.propValue);
            $("#tblAttribs").tableHeadFixer();
        }
        self.showExpr(false);
        return true;
    };

    self.getProperty = function (itemTypeID) { //
        var propsTypes = propsItemType.filter(function (x) { return x.itemTypeID.indexOf(itemTypeID) !== -1 });

        return props.filter(function (p) {
            return propsTypes.some(function (t) {
                return t.propID === p.propID;
            });
        })
    };

    self.isPropText = function (propType) { // *

        if (self.selectedItem() == undefined)
            return undefined;

        if (propType == PROP_TYPE_LENGTH ||
            propType == PROP_TYPE_TEXT ||
            propType == PROP_TYPE_COLOR)
            return true
        else
            return false;
    };

    self.onExprClick = function (data, event) {
        self.showExpr(true);
    }

    self.onDelExprClick = function (data, event) {
        self.selectedExpr.remove(data);
    }

    self.onPosClick = function (data, e) {

        if (setPos) {
            setPos = false;
            $(document).off('mousemove', "#" + setPosParent, onMousePos);
            $('#imgPos').attr("src", "img/devicePage/mouse.png");
        }
        else {

            if ($("#ddlPropX")[0].value.indexOf("%") > -1 || $("#ddlPropY")[0].value.indexOf("%") > -1) {
                setPosMode = 1;
            }
            else if ($("#ddlPropX")[0].value.indexOf("px") > -1 || $("#ddlPropY")[0].value.indexOf("px") > -1) {
                setPosMode = 2;
            }
            else {
                bootbox.alert("§§MSG/PERCENT_PX");
                return;
            }

            setPosItem = pageViewModel.selectedItem().PageItemID;
            parentID = pageViewModel.selectedItem().PageItemParentID;
            parentID = parentID > 0 ? ($("#" + parentID)[0].className.toString().indexOf("imgPage") > -1 ? "pnlImg" + parentID : parentID) : "divPageRoot";
            setPosItem = pageViewModel.selectedItem().PageItemPageItemTypeID == TOOL_GAU2 ? "div" + pageViewModel.selectedItem().PageItemID : setPosItem;
            setPosItem = $("#" + setPosItem).length > 0 && $("#" + setPosItem)[0].className.toString().indexOf("gaugePage") > -1 ? "div" + setPosItem : setPosItem;

            $('#imgPos').attr("src", "img/devicePage/mouseOn.png");
            setPosParent = parentID;
            $(document).on('mousemove', "#" + parentID, onMousePos);
            $.alert("§§MSG/SELECT_PARENT", { type: 'info', closeTime: 3000 });
            setPos = true;
        }
    }

    self.onAttribsClick = function (data, event) {
        $('#divAttribs')[0].style.visibility = "visible";
    }

    self.onDelAttribClick = function (data, event) {
        self.selectedAttribs.remove(data);
    }

    self.deviceImg = function (iconID) { //
        if (iconID > 0)
            return "url(data:image;base64," + _icons[iconID].IconImg + ")";
        else
            return "url(img/nullDevice.png)";
    };

    self.deviceStatusTag = ko.computed(function () {
        if (self.deviceStatus().length == 0)
            return undefined;

        return arrayObjDistinct(self.deviceStatus().filter(function (x) { return x.TagID > 0; }), function (x) { return x.TagID; });
    }, this);

    self.onNextDevice = function (data, event) {
        if (!pageViewMode)
            return;
        
        var devIndex = -1;

        for (var i = 0; i < navDevice.length; i++) {
            if (navDevice[i].DeviceID != _pageDeviceID | 0)
                continue;
            devIndex = i == navDevice.length - 1 ? -1 : i;
            goToDevicePage(navDevice[devIndex + 1]);
        }
    }

    self.onPrevDevice = function (data, event) {
        if (!pageViewMode)
            return;

        var devIndex = -1;

        for (var i = 0; i < navDevice.length; i++) {
            if (navDevice[i].DeviceID != _pageDeviceID | 0)
                continue;
            devIndex = i == 0 ? navDevice.length : i;
            goToDevicePage(navDevice[devIndex - 1]);
        }
    }

    self.onEventClick = function (data, event) {
        if (!pageViewMode || !onDeviceNodeEnter)
            return;

        onDeviceNodeEnter(data.DeviceID, data.LocationID, data.DeviceClassID, data.DeviceParentID);
    }

    self.onLocation = function (data, event) {
        var locID = 0;

        if (!pageViewMode)
            return;

        if (data == '@ParentLoc')
            locID = self.parentLocationID();
        else if (data.indexOf('@IDLoc') > -1)
            locID = data.match(/\d+/)[0];
        else if (data == '@PrevLoc')
            locID = self.prevLocationID();
        else if (data == '@NextLoc')
            locID = self.nextLocationID();

        if (locID > 0)
            window.location.href = "ViewLocation.aspx?id=" + locID;
    }

    self.setNextPrevLocations = function (brothersLocations, currentLocationIndex) {

        var prevIndex = currentLocationIndex > 0 ? currentLocationIndex - 1 : brothersLocations.length - 1;
        var nextIndex = currentLocationIndex < brothersLocations.length - 1 ? currentLocationIndex + 1 : 0;

        self.nextLocationID(brothersLocations[nextIndex].LocationID);
        self.nextLocationName(brothersLocations[nextIndex].LocationName);

        self.prevLocationID(brothersLocations[prevIndex].LocationID);
        self.prevLocationName(brothersLocations[prevIndex].LocationName);
    }

    if (!self.viewMode()) { // computed functions for edit mode

        self.tagWithDeviceOption = ko.computed(function () {
            if (self.deviceStatus().length == 0 || self.viewMode())
                return undefined;
            var devs = arrayObjDistinct(_deviceStatus.filter(function (x) { return x.TagID > 0; }), function (x) { return x.TagID; });
            devs.unshift({ TagID: -2, TagName: '§§TEXT/SHOW_DEVICES' });
            return devs;
        }, this); 

        self.deviceWithTagOption = ko.computed(function () {
            if (self.deviceStatusDevice().length == 0 || self.viewMode())
                return undefined;
            var devs = _deviceStatusDevice;
            devs.unshift({ DeviceID: -1, DeviceName: '§§TEXT/SHOW_TAGS' })
            return devs;
        }, this);

        self.deviceTypeWithTagOption = ko.computed(function () {
            if (self.deviceStatusDeviceType().length == 0 || self.viewMode())
                return undefined;
            var devs = self.deviceStatusDeviceType();
            devs.unshift({ DeviceTypeID: -1, DeviceTypeName: '§§TEXT/SHOW_TAGS' })
            return devs;
        }, this);

        self.tagWithDeviceTypeOption = ko.computed(function () {
            if (self.deviceStatus().length == 0 || self.viewMode())
                return undefined;
            var devs = arrayObjDistinct(_deviceStatus.filter(function (x) { return x.TagID > 0; }), function (x) { return x.TagID; });
            devs.unshift({ TagID: -2, TagName: '§§TEXT/SHOW_DEVICE_TYPES' });
            return devs;
        }, this);

        self.attribByDevice = ko.computed(function () {
            var dev = ko.utils.arrayFilter(self.itemProperty(), function (x) { return (x.propType === PROP_TYPE_DEVID); })[0];
            var devType = ko.utils.arrayFilter(self.itemProperty(), function (x) { return (x.propID === PROP_DEV_TYPEID); })[0];
            var devTypeChild = ko.utils.arrayFilter(self.itemProperty(), function (x) { return (x.propID === PROP_DEV_PARENT_TYPEID); })[0];

            if (!dev) return undefined;

            dev = cloneJSObj(dev);
            if (devTypeChild.propValueTag) {
                return self.attribByTagID(devTypeChild.propValueTag);
            }
            else if (dev.propValue == -3 && devType && devType.propValue > 0) {
                devType = devType.propValue;
                dev = null;
            }
            else if (dev.propValue == -3 && devTypeChild && devTypeChild.propValue > 0) {
                devType = devTypeChild.propValue;
                dev = null;
            }
            else if (dev.propValue == -3) {//!!!
                dev.propValue = _pageDeviceID;
            }

            typeFilter = self.selectedItem() && (self.selectedItem().PageItemPageItemTypeID == TOOL_GAU ||
                                                self.selectedItem().PageItemPageItemTypeID == TOOL_GAU2) ?
                                                true : false;

            return ko.utils.arrayFilter(this.deviceModelAttrib(), function (x) {

                model = self.deviceStatus().filter(function (x) {
                    return (dev && dev.propValueTag > 0 && x.TagID == dev.propValueTag) ||
                            (dev && dev.propValue > 0 && x.DeviceID == dev.propValue) ||
                            (devType > 0 && x.DeviceTypeID == devType);
                });

                if (model.length > 0)
                    return x.DeviceModelID == model[0].DeviceModelID &&
                            (!typeFilter ||
                            (typeFilter && (x.ValueTypeDataTypeID == 1 ||
                                            x.ValueTypeDataTypeID == 2)));
                else
                    return undefined;
            });
        }, this);

        self.selectedPropDescr = ko.computed(function () {
            if (self.selectedItem() == undefined || self.selectedProp() == undefined)
                return undefined;

            return propsDescr.filter(function (x) { return x.propID == self.selectedProp().propID })[0].propDescr;
        }, this);

        self.parentItems = ko.computed(function () {
            return ko.utils.arrayFilter(self.items(), function (x) {
                return (x.PageItemPageItemTypeID == TOOL_PNL ||
                        x.PageItemPageItemTypeID == TOOL_IMG) &&
                        x.PageItemID != self.selectedItemID();
            });

        }, this);
    }

    return self;
}

$(document).on('mousemove', ".evtTr", function (e) {
    var url = $(e.currentTarget).data('info');

    if (url == "") {
        $("#divFrameInfo").hide();
        return;
    }

    $("#divFrameInfo").css("background-image", "url(" + url + ")");
    $("#divFrameInfo").show();
    
});

$(document).on('mouseout', ".evtTr", function (e) {
    $("#divFrameInfo").hide();
});

function commandGet(result) {
    commandPresent = result.length > 0;
}
function execCommand(element, deviceID, commandTypeID, params, confirmMessage, event, reloadPage) {

    var caller = event.target;

    if (caller.className == "lblPage")
        caller = $(caller).find("strong")[0];

    if (!caller)
        return;

    result = _sendCommand(deviceID, commandTypeID, params);
    commandsSent.push({ button: caller, commandID: result, date: performance.now(), reload: reloadPage });

    if (caller.className == "imgPage")
        return;

    if (caller.className == "formButton") {
        caller.className = "formButtonDisabled";
    }
    else if(caller.localName == "strong") {
        // caller.style.backgroundColor = "lightGray";
        caller.className = "lblPageDisabled";
        caller.innerHTML = "";
    }
}

function resizeLabelFonts() {

    var r = 1.2;
    var fontSize = 1.0;

    $(".autosize").each(function (index) {
        if (divPlanZoom == 0) fontSize = 0.8 * r;
        else if (divPlanZoom == 1) fontSize = 0.9 * r;
        else if (divPlanZoom == 2) fontSize = 1.1 * r;
        else if (divPlanZoom == 3) fontSize = 1.3 * r;
        else if (divPlanZoom == 4) fontSize = 1.6 * r;
        else if (divPlanZoom == 5) fontSize = 1.9 * r;
        else if (divPlanZoom == 6) fontSize = 2.3 * r;
        else if (divPlanZoom == 7) fontSize = 2.8 * r;

        else if (divPlanZoom == 8) fontSize = 3.45 * r;
        else if (divPlanZoom == 9) fontSize = 4 * r;
        else if (divPlanZoom == 10) fontSize = 4.8 * r;

        else if (divPlanZoom == 11) fontSize = 5.6 * r;
        else if (divPlanZoom == 12) fontSize = 6.7 * r;
        else if (divPlanZoom == 13) fontSize = 8 * r;

        else if (divPlanZoom > 13) fontSize = 9 * r;

        $(this)[0].style.fontSize = fontSize + "vw";
    });
}

$(window).on("window:resize", function (e) {
    if (!$("#divPageRoot").length)
        return;

    resizeImgPanels();
    resizeLabelFonts();
});

function commandClosed(command) {

    var imgWidth;
    var btnLeft;
    var btnTop;

    $.each(commandsSent, function (i, cmd) {

        imgWidth = $(cmd.button).outerHeight() * 0.5 | 0;
        btnLeft = $(cmd.button)[0].getBoundingClientRect().left + $(window)['scrollLeft']() + $(cmd.button).outerWidth() - imgWidth - 3 | 0;
        btnTop = $(cmd.button)[0].getBoundingClientRect().top + $(window)['scrollTop']() - 5 | 0;
        
        if (cmd.commandID != command.CommandID)
            return true;

        if (command.CommandTypeID == -1) {

            cmd.button.className = cmd.button.className == "formButtonDisabled" ? "formButton" : cmd.button.className;
            cmd.button.className = cmd.button.className == "lblPageDisabled" ? "lblPage" : cmd.button.className;
            var imgDiv = $("<div style='z-index:999;position:absolute;" + "top:" + btnTop + "px; left:" + btnLeft + "px'>" +
                            "<img src='img/closeRed.png' style='width:" + imgWidth + "px'/>" +
                            "</div>").appendTo("body").hide().fadeTo(null, 0.85);
            setTimeout(function (element) { $(element).fadeOut(null, function () { $(this).remove(); }); }, commandIconMs, imgDiv);
            commandsSent = commandsSent.filter(function (obj) { return obj.commandID !== cmd.commandID; });
            updateDisabled = false;
        }
        else {

            cmd.button.className = cmd.button.className == "formButtonDisabled" ? "formButton" : cmd.button.className;
            cmd.button.className = cmd.button.className == "lblPageDisabled" ? "lblPage" : cmd.button.className;
            var imgDiv = $("<div style='z-index:999;position:absolute;" + "top:" + btnTop + "px; left:" + btnLeft + "px'>" +
                            "<img src='img/confirm.png' style='width:" + imgWidth + "px'/>" +
                            "</div>").appendTo("body").hide().fadeTo(null, 0.85);
            setTimeout(function (element) { $(element).fadeOut(null, function () { $(this).remove(); }); }, commandIconMs, imgDiv);
            commandsSent = commandsSent.filter(function (obj) { return obj.commandID !== cmd.commandID; });
            updateDisabled = false;

            if (cmd.reload)
                location.reload();
            else
                setTimeout(function () { _runSiteStatusChangedListeners(); _runLocationStatusChangedListeners(); }, 700);
        }
    });

}

$(document).ready(function () {
    _addCommandClosedListener(commandClosed);
});

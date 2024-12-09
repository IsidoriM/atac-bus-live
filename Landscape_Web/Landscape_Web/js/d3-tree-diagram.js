

var attrs_d3_diag = {
    EXPAND_SYMBOL: '\uf067',
    COLLAPSE_SYMBOL: '\uf068',
    MARKER_SYMBOL: '\uf041',
    INFO_SYMBOL: '\uf05a',
    CONFIG_SYMBOL: '\uf013',
    ALARMS_SYMBOL: '\uf0a1',
    RED_COLOR: '#DE142D',
    GREEN_COLOR: '#5ef06a',
    LIGHT_GRAY: '#d4d4d4',
    BACKGROUND_COLOR: '#434A54',
    BORDER_COLOR: '#BDCEE2',
    BTN_POSITION_COLOR: '#FFB722',
    BTN_INFO_COLOR: '#7AAEEA',
    MARGIN: { top: 20, right: 20, bottom: 20, left: 50 },
    WIDTH: window.innerWidth - 150,
    HEIGHT: window.innerHeight - 70,
    LOC_NODE_GROUP_SIZE: 100,
    OPEN_NODE_DELAY: 0,
    i: 0,
    duration: 500,
    root: {},
    TREE_DATA: [],
    TREE: {},
    SVG: {},
    DIAGONAL: {},
    DRAG: undefined,
    treeCreated: false,
    siteStatusAttribs: [],
    siteStatus: [],
    currentOpenLocationLev: [0, 0],
    currentOpenLocationLev_1: 0,
    currentOpenLocationLev_2: 0,
    currentOpenLocationLev_3: 0,
    START_SITE: 0,

    currentOpenBranch: 0,
    UPDATE_FROM_EVENT: [],
    LOADING_LOCS: [],
    locations: undefined,
    LOCATE: false,
    MODAL_VIEW: false,
    FOLDER_IMG: "data:image/svg+xml;utf8;base64,PD94bWwgdmVyc2lvbj0iMS4wIiBlbmNvZGluZz0iaXNvLTg4NTktMSI/Pgo8c3ZnIHhtbG5zPSJodHRwOi8vd3d3LnczLm9yZy8yMDAwL3N2ZyIgeG1sbnM6eGxpbms9Imh0dHA6Ly93d3cudzMub3JnLzE5OTkveGxpbmsiIHZlcnNpb249IjEuMSIgdmlld0JveD0iMCAwIDQ2MyA0NjMiIGVuYWJsZS1iYWNrZ3JvdW5kPSJuZXcgMCAwIDQ2MyA0NjMiIHdpZHRoPSIyNHB4IiBoZWlnaHQ9IjI0cHgiPgogIDxnPgogICAgPGc+CiAgICAgIDxwYXRoIGQ9Ik00MzEuNSw4MEgzMTQuNzg0bC0zMC4yMDItMzIuNzE4QzI3NS42MTgsMzcuNTcsMjYyLjg5NiwzMiwyNDkuNjc5LDMySDMxLjVDMTQuMTMxLDMyLDAsNDYuMTMxLDAsNjMuNXY0OHYyODggICAgQzAsNDE2Ljg2OSwxNC4xMzEsNDMxLDMxLjUsNDMxaDQwMGMxNy4zNjksMCwzMS41LTE0LjEzMSwzMS41LTMxLjV2LTI4OEM0NjMsOTQuMTMxLDQ0OC44NjksODAsNDMxLjUsODB6IE0yNzMuNTYsNTcuNDU2ICAgIEwyOTQuMzcsODBoLTI3LjU4NmwtMzAuMjAyLTMyLjcxOGMtMC4wODktMC4wOTYtMC4xODQtMC4xODYtMC4yNzQtMC4yODJoMTMuMzcxQzI1OC43MjIsNDcsMjY3LjQyNyw1MC44MTEsMjczLjU2LDU3LjQ1NnogICAgIE0yMDEuNjc5LDQ3YzkuMDQzLDAsMTcuNzQ4LDMuODExLDIzLjg4MSwxMC40NTZMMjQ2LjM3LDgwaC0zMS4yNzlMMTg0Ljg5LDQ3LjI4MmMtMC4wODktMC4wOTYtMC4xODQtMC4xODYtMC4yNzQtMC4yODJIMjAxLjY3OXogICAgIE0zMS41LDQ3aDExOC40ODdjOS4wNDMsMCwxNy43NDcsMy44MTEsMjMuODgxLDEwLjQ1NkwxOTQuNjc4LDgwSDMxLjVjLTYuMDQ2LDAtMTEuNjk4LDEuNzE2LTE2LjUsNC42ODFWNjMuNSAgICBDMTUsNTQuNDAyLDIyLjQwMiw0NywzMS41LDQ3eiBNNDQ4LDM5OS41YzAsOS4wOTgtNy40MDIsMTYuNS0xNi41LDE2LjVoLTQwMGMtOS4wOTgsMC0xNi41LTcuNDAyLTE2LjUtMTYuNXYtMjg4ICAgIGMwLTkuMDk4LDcuNDAyLTE2LjUsMTYuNS0xNi41aDQwMGM5LjA5OCwwLDE2LjUsNy40MDIsMTYuNSwxNi41VjM5OS41eiIgZmlsbD0iIzAwMDAwMCIvPgogICAgICA8cGF0aCBkPSJtMzk5LjUsMTI4aC0xMTJjLTguNTQ3LDAtMTUuNSw2Ljk1My0xNS41LDE1LjV2ODBjMCw4LjU0NyA2Ljk1MywxNS41IDE1LjUsMTUuNWgxMTJjOC41NDcsMCAxNS41LTYuOTUzIDE1LjUtMTUuNXYtODBjMC04LjU0Ny02Ljk1My0xNS41LTE1LjUtMTUuNXptLjUsOTUuNWMwLDAuMjc2LTAuMjI0LDAuNS0wLjUsMC41aC0xMTJjLTAuMjc2LDAtMC41LTAuMjI0LTAuNS0wLjV2LTgwYzAtMC4yNzYgMC4yMjQtMC41IDAuNS0wLjVoMTEyYzAuMjc2LDAgMC41LDAuMjI0IDAuNSwwLjV2ODB6IiBmaWxsPSIjMDAwMDAwIi8+CiAgICAgIDxwYXRoIGQ9Im0zNzUuNSwxNjBoLTY0Yy00LjE0MiwwLTcuNSwzLjM1OC03LjUsNy41czMuMzU4LDcuNSA3LjUsNy41aDY0YzQuMTQyLDAgNy41LTMuMzU4IDcuNS03LjVzLTMuMzU4LTcuNS03LjUtNy41eiIgZmlsbD0iIzAwMDAwMCIvPgogICAgICA8cGF0aCBkPSJtMzc1LjUsMTkyaC02NGMtNC4xNDIsMC03LjUsMy4zNTgtNy41LDcuNXMzLjM1OCw3LjUgNy41LDcuNWg2NGM0LjE0MiwwIDcuNS0zLjM1OCA3LjUtNy41cy0zLjM1OC03LjUtNy41LTcuNXoiIGZpbGw9IiMwMDAwMDAiLz4KICAgIDwvZz4KICA8L2c+Cjwvc3ZnPgo=",
    LOCATION_IMG: "data:image/svg+xml;utf8;base64,PD94bWwgdmVyc2lvbj0iMS4wIiBlbmNvZGluZz0iaXNvLTg4NTktMSI/Pgo8IS0tIEdlbmVyYXRvcjogQWRvYmUgSWxsdXN0cmF0b3IgMTkuMC4wLCBTVkcgRXhwb3J0IFBsdWctSW4gLiBTVkcgVmVyc2lvbjogNi4wMCBCdWlsZCAwKSAgLS0+CjxzdmcgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIiB4bWxuczp4bGluaz0iaHR0cDovL3d3dy53My5vcmcvMTk5OS94bGluayIgdmVyc2lvbj0iMS4xIiBpZD0iQ2FwYV8xIiB4PSIwcHgiIHk9IjBweCIgdmlld0JveD0iMCAwIDU0IDU0IiBzdHlsZT0iZW5hYmxlLWJhY2tncm91bmQ6bmV3IDAgMCA1NCA1NDsiIHhtbDpzcGFjZT0icHJlc2VydmUiIHdpZHRoPSIyNHB4IiBoZWlnaHQ9IjI0cHgiPgo8Zz4KCTxwYXRoIGQ9Ik01My41MTYsMS4xNDNjLTAuMy0wLjE4Mi0wLjY3NC0wLjE5LTAuOTgzLTAuMDI3TDM2LDkuODY5TDE5LjQ2OCwxLjExNmMtMC4wMTMtMC4wMDctMC4wMjgtMC4wMDktMC4wNDEtMC4wMTUgICBjLTAuMDQ4LTAuMDIzLTAuMDk3LTAuMDQtMC4xNDctMC4wNTVjLTAuMDI4LTAuMDA4LTAuMDU1LTAuMDE3LTAuMDgzLTAuMDIzYy0wLjA1NS0wLjAxMS0wLjExMS0wLjAxNS0wLjE2OC0wLjAxNyAgIGMtMC4wMjUtMC4wMDEtMC4wNS0wLjAwNC0wLjA3Ni0wLjAwM2MtMC4wNTQsMC4wMDMtMC4xMDcsMC4wMTMtMC4xNiwwLjAyNWMtMC4wMywwLjAwNi0wLjA2LDAuMDEtMC4wODksMC4wMTkgICBjLTAuMDA3LDAuMDAyLTAuMDE0LDAuMDAyLTAuMDIsMC4wMDRsLTE4LDZDMC4yNzUsNy4xODcsMCw3LjU2OSwwLDh2NDNjMCwwLjMyMSwwLjE1NCwwLjYyMywwLjQxNiwwLjgxMiAgIEMwLjU4OCw1MS45MzUsMC43OTMsNTIsMSw1MmMwLjEwNiwwLDAuMjEzLTAuMDE3LDAuMzE2LTAuMDUybDE3LjY0Ni01Ljg4MmwxNi42NTcsNi44NTljMC4wMTQsMC4wMDYsMC4wMywwLjAwNCwwLjA0NCwwLjAwOSAgIEMzNS43NzMsNTIuOTczLDM1Ljg4NSw1MywzNiw1M2MwLjA5LDAsMC4xNzktMC4wMTUsMC4yNjYtMC4wMzljMC4wMjgtMC4wMDgsMC4wNTQtMC4wMjEsMC4wODItMC4wMzEgICBjMC4wNC0wLjAxNSwwLjA4Mi0wLjAyNiwwLjEyLTAuMDQ2bDE3LTlDNTMuNzk1LDQzLjcxMSw1NCw0My4zNyw1NCw0M1YyQzU0LDEuNjQ5LDUzLjgxNiwxLjMyNCw1My41MTYsMS4xNDN6IE0yLDguNzIxbDE2LTUuMzMzICAgdjI2Ljk5MmMtMC40MywwLjA3OC0wLjg1NCwwLjE2Ni0xLjI2NCwwLjI3NGMtMC41MzQsMC4xNDItMC44NTIsMC42ODktMC43MSwxLjIyM2MwLjExOSwwLjQ0OCwwLjUyMywwLjc0NCwwLjk2NiwwLjc0NCAgIGMwLjA4NCwwLDAuMTcxLTAuMDExLDAuMjU3LTAuMDMzYzAuMjQtMC4wNjQsMC41MDItMC4wOTYsMC43NTEtMC4xNDh2MTEuODRMMiw0OS42MTJWOC43MjF6IE0yMCwzMi4xNiAgIGMwLjMyMS0wLjAyNSwwLjYzMi0wLjA2NiwwLjk2MS0wLjA3M2MwLjU1Mi0wLjAxMiwwLjk5LTAuNDY5LDAuOTc5LTEuMDIxYy0wLjAxMi0wLjU0NS0wLjQ1Ny0wLjk3OS0xLTAuOTc5ICAgYy0wLjAwNywwLTAuMDE1LDAtMC4wMjIsMGMtMC4zMSwwLjAwNy0wLjYxNSwwLjAyNC0wLjkxOCwwLjA0NVYzLjY2MWwxNSw3Ljk0MXYyMS4xOTRjLTAuNzE0LTAuMDMxLTEuNDQtMC4xMTUtMi4yMDEtMC4yNjIgICBjLTAuNTQ0LTAuMTA3LTEuMDY3LDAuMjQ5LTEuMTcyLDAuNzkxczAuMjUsMS4wNjcsMC43OTIsMS4xNzJjMC44ODYsMC4xNzIsMS43NDYsMC4yNTYsMi41ODIsMC4yODl2MTUuNzIxTDIwLDQ0LjMzVjMyLjE2eiAgICBNNTIsNDIuMzk3bC0xNSw3Ljk0MXYtMTUuNjZjMC4zNzItMC4xNjksMC42Mi0wLjU0OSwwLjU4Ny0wLjk4Yy0wLjAyOS0wLjM3NC0wLjI2OS0wLjY3NC0wLjU4Ny0wLjgyMVYxMS42MDJsMTUtNy45NDFWNDIuMzk3eiIgZmlsbD0iIzAwMDAwMCIvPgoJPHBhdGggZD0iTTExLDljLTIuNzU3LDAtNSwyLjI0My01LDVjMCwyLjQxNSwxLjcyMSw0LjQzNCw0LDQuODk5VjIxYzAsMC41NTMsMC40NDgsMSwxLDFzMS0wLjQ0NywxLTF2LTIuMTAxICAgYzIuMjc5LTAuNDY1LDQtMi40ODQsNC00Ljg5OUMxNiwxMS4yNDMsMTMuNzU3LDksMTEsOXogTTExLDE3Yy0xLjY1NCwwLTMtMS4zNDYtMy0zczEuMzQ2LTMsMy0zczMsMS4zNDYsMywzUzEyLjY1NCwxNywxMSwxN3oiIGZpbGw9IiMwMDAwMDAiLz4KCTxwYXRoIGQ9Ik00NS4wNywyNy42NzNjMC4xMiwwLjA0NywwLjI0MywwLjA2OCwwLjM2NCwwLjA2OGMwLjQsMCwwLjc3Ny0wLjI0MSwwLjkzMi0wLjYzNmMwLjQ3LTEuMTk5LDAuODQ3LTIuNTUzLDEuMTIzLTQuMDI0ICAgYzAuMTAyLTAuNTQyLTAuMjU2LTEuMDY0LTAuNzk5LTEuMTY3Yy0wLjU0Ni0wLjA5LTEuMDY1LDAuMjU3LTEuMTY3LDAuOGMtMC4yNTIsMS4zNDgtMC41OTUsMi41OC0xLjAxOSwzLjY2MyAgIEM0NC4zMDMsMjYuODksNDQuNTU2LDI3LjQ3MSw0NS4wNywyNy42NzN6IiBmaWxsPSIjMDAwMDAwIi8+Cgk8cGF0aCBkPSJNMTIuODA1LDMyLjM0MmMtMS4yMDcsMC43NTctMi4yOTUsMS43MDUtMy4yMzUsMi44MmMtMC4zNTYsMC40MjItMC4zMDIsMS4wNTMsMC4xMiwxLjQwOSAgIGMwLjE4OCwwLjE1OCwwLjQxNywwLjIzNSwwLjY0NCwwLjIzNWMwLjI4NSwwLDAuNTY3LTAuMTIxLDAuNzY1LTAuMzU1YzAuODA2LTAuOTU2LDEuNzM3LTEuNzY5LDIuNzY4LTIuNDE0ICAgYzAuNDY4LTAuMjk0LDAuNjA5LTAuOTExLDAuMzE2LTEuMzc5QzEzLjg5LDMyLjE5LDEzLjI3MiwzMi4wNDgsMTIuODA1LDMyLjM0MnoiIGZpbGw9IiMwMDAwMDAiLz4KCTxwYXRoIGQ9Ik04LjYyNywzOC4yNzZjLTAuNTAyLTAuMjMtMS4wOTYtMC4wMTMtMS4zMjcsMC40ODljLTEuMDI2LDIuMjI2LTEuMjgsNC4wMjMtMS4yOTEsNC4wOTkgICBjLTAuMDc1LDAuNTQ3LDAuMzA3LDEuMDUsMC44NTQsMS4xMjVjMC4wNDYsMC4wMDcsMC4wOTMsMC4wMSwwLjEzOCwwLjAxYzAuNDkxLDAsMC45MTktMC4zNjIsMC45OS0wLjg2MSAgIGMwLjAwMi0wLjAxNiwwLjIzMS0xLjU5NywxLjEyNS0zLjUzNEM5LjM0NywzOS4xMDEsOS4xMjgsMzguNTA4LDguNjI3LDM4LjI3NnoiIGZpbGw9IiMwMDAwMDAiLz4KCTxwYXRoIGQ9Ik00MC40MjMsMzMuNzI5YzAuMTUzLDAsMC4zMDktMC4wMzUsMC40NTQtMC4xMDljMS4yOTItMC42NjEsMi40MzEtMS41OTksMy4zODQtMi43ODZjMC4zNDYtMC40MzEsMC4yNzctMS4wNjEtMC4xNTQtMS40MDYgICBjLTAuNDMtMC4zNDMtMS4wNi0wLjI3Ni0xLjQwNiwwLjE1NGMtMC43NzYsMC45NjctMS42OTYsMS43MjYtMi43MzUsMi4yNTdjLTAuNDkyLDAuMjUyLTAuNjg3LDAuODU0LTAuNDM1LDEuMzQ2ICAgQzM5LjcwOSwzMy41Myw0MC4wNiwzMy43MjksNDAuNDIzLDMzLjcyOXoiIGZpbGw9IiMwMDAwMDAiLz4KCTxwYXRoIGQ9Ik0yOS4xNywzMS40MzJjLTAuNDQxLTAuMTg1LTAuNjk5LTAuMzEzLTAuNzE2LTAuMzIyYy0wLjA2NS0wLjAzMy0wLjEzNC0wLjA2LTAuMjA1LTAuMDc4ICAgYy0xLjA4My0wLjI3OC0yLjE1LTAuNDk4LTMuMTczLTAuNjU0Yy0wLjU0NS0wLjA4Ni0xLjA1NiwwLjI5MS0xLjE0LDAuODM3Yy0wLjA4MywwLjU0NiwwLjI5MiwxLjA1NywwLjgzOCwxLjE0ICAgYzAuOTI2LDAuMTQyLDEuODkzLDAuMzQsMi44NzcsMC41OWMwLjEzNCwwLjA2NCwwLjM5LDAuMTg1LDAuNzQ4LDAuMzM0YzAuMTI2LDAuMDUzLDAuMjU3LDAuMDc3LDAuMzg1LDAuMDc3ICAgYzAuMzkxLDAsMC43NjMtMC4yMywwLjkyMy0wLjYxNEMyOS45MiwzMi4yMywyOS42OCwzMS42NDQsMjkuMTcsMzEuNDMyeiIgZmlsbD0iIzAwMDAwMCIvPgoJPHBhdGggZD0iTTQ2LjkyMywxOS45MzFjMC4wMjIsMC4wMDEsMC4wNDMsMC4wMDIsMC4wNjUsMC4wMDJjMC41MjMsMCwwLjk2My0wLjQwNiwwLjk5Ny0wLjkzN2MwLjA2Mi0wLjk2MSwwLjA5My0xLjk3OCwwLjA5My0zLjAyICAgYzAtMC4zNDctMC4wMDMtMC42OTktMC4wMS0xLjA1OGMtMC4wMS0wLjU1My0wLjQ5LTAuOTczLTEuMDE4LTAuOTgyYy0wLjU1MiwwLjAxLTAuOTkyLDAuNDY2LTAuOTgyLDEuMDE4ICAgYzAuMDA2LDAuMzQ3LDAuMDEsMC42ODgsMC4wMSwxLjAyMmMwLDEtMC4wMywxLjk3My0wLjA4OSwyLjg5M0M0NS45NTQsMTkuNDIsNDYuMzcyLDE5Ljg5NSw0Ni45MjMsMTkuOTMxeiIgZmlsbD0iIzAwMDAwMCIvPgoJPHBhdGggZD0iTTguMjkzLDI4LjcwN0M4LjQ4OCwyOC45MDIsOC43NDQsMjksOSwyOXMwLjUxMi0wLjA5OCwwLjcwNy0wLjI5M0wxMSwyNy40MTRsMS4yOTMsMS4yOTNDMTIuNDg4LDI4LjkwMiwxMi43NDQsMjksMTMsMjkgICBzMC41MTItMC4wOTgsMC43MDctMC4yOTNjMC4zOTEtMC4zOTEsMC4zOTEtMS4wMjMsMC0xLjQxNEwxMi40MTQsMjZsMS4yOTMtMS4yOTNjMC4zOTEtMC4zOTEsMC4zOTEtMS4wMjMsMC0xLjQxNCAgIHMtMS4wMjMtMC4zOTEtMS40MTQsMEwxMSwyNC41ODZsLTEuMjkzLTEuMjkzYy0wLjM5MS0wLjM5MS0xLjAyMy0wLjM5MS0xLjQxNCwwcy0wLjM5MSwxLjAyMywwLDEuNDE0TDkuNTg2LDI2bC0xLjI5MywxLjI5MyAgIEM3LjkwMiwyNy42ODMsNy45MDIsMjguMzE2LDguMjkzLDI4LjcwN3oiIGZpbGw9IiMwMDAwMDAiLz4KPC9nPgo8Zz4KPC9nPgo8Zz4KPC9nPgo8Zz4KPC9nPgo8Zz4KPC9nPgo8Zz4KPC9nPgo8Zz4KPC9nPgo8Zz4KPC9nPgo8Zz4KPC9nPgo8Zz4KPC9nPgo8Zz4KPC9nPgo8Zz4KPC9nPgo8Zz4KPC9nPgo8Zz4KPC9nPgo8Zz4KPC9nPgo8Zz4KPC9nPgo8L3N2Zz4K",
    SITE_IMG: "data:image/png;base64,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",
    fullSites: undefined,
    fullLocations: undefined,
};

var allSites;
var allLocations;
var ADMIN_ROOT_IMAGE = "iVBORw0KGgoAAAANSUhEUgAAAGQAAABLCAYAAACGGCK3AAAAGXRFWHRTb2Z0d2FyZQBBZG9iZSBJbWFnZVJlYWR5ccllPAAAA39pVFh0WE1MOmNvbS5hZG9iZS54bXAAAAAAADw/eHBhY2tldCBiZWdpbj0i77u/IiBpZD0iVzVNME1wQ2VoaUh6cmVTek5UY3prYzlkIj8+IDx4OnhtcG1ldGEgeG1sbnM6eD0iYWRvYmU6bnM6bWV0YS8iIHg6eG1wdGs9IkFkb2JlIFhNUCBDb3JlIDUuNi1jMTQyIDc5LjE2MDkyNCwgMjAxNy8wNy8xMy0wMTowNjozOSAgICAgICAgIj4gPHJkZjpSREYgeG1sbnM6cmRmPSJodHRwOi8vd3d3LnczLm9yZy8xOTk5LzAyLzIyLXJkZi1zeW50YXgtbnMjIj4gPHJkZjpEZXNjcmlwdGlvbiByZGY6YWJvdXQ9IiIgeG1sbnM6eG1wTU09Imh0dHA6Ly9ucy5hZG9iZS5jb20veGFwLzEuMC9tbS8iIHhtbG5zOnN0UmVmPSJodHRwOi8vbnMuYWRvYmUuY29tL3hhcC8xLjAvc1R5cGUvUmVzb3VyY2VSZWYjIiB4bWxuczp4bXA9Imh0dHA6Ly9ucy5hZG9iZS5jb20veGFwLzEuMC8iIHhtcE1NOk9yaWdpbmFsRG9jdW1lbnRJRD0ieG1wLmRpZDoxZDg5ZjM2ZS03MDJlLWE1NDctODVhNi0wNmY1MzBlMGE5MWQiIHhtcE1NOkRvY3VtZW50SUQ9InhtcC5kaWQ6QTJBQTg3RTBGNjY4MTFFQTgzOEE5ODgzNUM0MDlBRUUiIHhtcE1NOkluc3RhbmNlSUQ9InhtcC5paWQ6QTJBQTg3REZGNjY4MTFFQTgzOEE5ODgzNUM0MDlBRUUiIHhtcDpDcmVhdG9yVG9vbD0iQWRvYmUgUGhvdG9zaG9wIENDIChXaW5kb3dzKSI+IDx4bXBNTTpEZXJpdmVkRnJvbSBzdFJlZjppbnN0YW5jZUlEPSJ4bXAuaWlkOjkxNjhlM2EyLTQ0Y2UtNjQ0Zi05NjM3LWY3NjA5ZGMyYTU1ZSIgc3RSZWY6ZG9jdW1lbnRJRD0iYWRvYmU6ZG9jaWQ6cGhvdG9zaG9wOjU2ZmEyNjdlLTYyYzQtNTg0Yi04ZWMyLTE3OGE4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";
var ADMIN_ROOT_TEXT = "";

function getAllSites(f) {
    _api("GetList", "Site", "SiteInfoGet", "0", f);
}

var d3tree = {
    generateTechDiagram: function () {
        // ************** Generate the tree diagram	 *****************
        attrs_d3_diag.TREE = d3.layout.tree()
            .size([attrs_d3_diag.HEIGHT - (attrs_d3_diag.MARGIN.top + attrs_d3_diag.MARGIN.bottom),
            attrs_d3_diag.WIDTH - (attrs_d3_diag.MARGIN.left + attrs_d3_diag.MARGIN.right)]);

        attrs_d3_diag.DIAGONAL = d3.svg.diagonal()
            .projection(function (d) { return [d.y, d.x]; });

        attrs_d3_diag.DRAG = d3.behavior.drag()
            .on("drag", function (d, i) {
                d.x += d3.event.dx
                d.y += d3.event.dy
                d3.select(this).attr("transform", function (d, i) {
                    return "translate(" + [d.x, d.y] + ")"
                })
            });

        attrs_d3_diag.SVG = d3.select("#tech-tree").append("svg")
            .data([{ "x": 0, "y": 0 }])
            .attr("width", attrs_d3_diag.WIDTH)
            .attr("height", attrs_d3_diag.HEIGHT)
            .attr("style", 'background-color: ' + attrs_d3_diag.BACKGROUND_COLOR)
            .append("g")
            .attr("transform", "translate(" + attrs_d3_diag.MARGIN.left + "," + attrs_d3_diag.MARGIN.top + ")");

        attrs_d3_diag.root = attrs_d3_diag.TREE_DATA[0];
        attrs_d3_diag.root.x0 = attrs_d3_diag.HEIGHT / 2;
        attrs_d3_diag.root.y0 = 0;

        //collapse all children of attrs_d3_diag.root
        if (attrs_d3_diag.root.children) {
            attrs_d3_diag.root.children.forEach(this.collapse);
        }

        this.update(attrs_d3_diag.root);

        d3.select(self.frameElement).style("height", "500px");

        document.getElementById("tech-tree").style.display = "block";

    },

    update: function (source) {
        // Compute the new tree layout.
        var nodes = attrs_d3_diag.TREE.nodes(attrs_d3_diag.root).reverse(),
            links = attrs_d3_diag.TREE.links(nodes);

        // Normalize for fixed-depth.
        nodes.forEach(function (d) { d.y = d.depth * 180; });

        // Update the nodesâ¦
        var node = attrs_d3_diag.SVG.selectAll("g.node")
            .data(nodes, function (d) { return d.id || (d.id = ++attrs_d3_diag.i); });

        // Enter any new nodes at the parent's previous position.
        var nodeEnter = node.enter().append("g")
            .attr("class", "node")
            .attr("transform", function (d) { return "translate(" + source.y0 + "," + source.x0 + ")"; })
            .attr('data-id', function (d) { return d.id; });

        // Node image background - intende immagine del sito
        nodeEnter.append("rect")
            .attr("x", function (d) { return d.site ? '-38px' : "-9px" })
            .attr("y", function (d) { return d.site ? '-14px' : "-9px" })
            .attr("width", function (d) { return d.site ? '70px' : "18px" })
            .attr("height", function (d) { return d.site ? '28px' : "18px" })
            .attr("class", "node-btn")
            .attr("fill", function (d) { return d.color != undefined ? d.color : attrs_d3_diag.LIGHT_GRAY; })
            .attr("stroke", function (d) { return d.color != undefined ? d.color : attrs_d3_diag.LIGHT_GRAY; })
            .attr("rx", "3");

        // Node image
        nodeEnter.append("image")
            .attr("xlink:href", function (d) { return d.img != undefined ? d.img : '' })
            .attr("x", function (d) { return d.site ? "-37px" : "-8px" })
            .attr("y", function (d) { return d.site ? "-17px" : "-8px" })
            .attr("width", function (d) { return d.site ? "68px" : "16px" })
            .attr("height", function (d) { return d.site ? "32px" : "16px" })
            .attr("class", "node-btn")
            .attr("fill", "black")
            .attr("style", 'mask-size:18px')
            .on('click', this.search);

        // Node text
        nodeEnter.append("text")
            .attr("x", function (d) { return d.site ? "35px" : "13px" })
            .attr("dy", ".35em")
            .attr("text-anchor", "start")
            .text(function (d) { return d.name; })
            .style("fill-opacity", 1e-6)
            .attr("class", "text-node")
            .on('click', this.search);

        var nodeInfo = null;
        if (modeTouch) {
            nodeInfo = nodeEnter.append("g")
                .attr("class", function (d) { return d.device ? "node-btn node-info" : "node-btn" })
                .attr("data-location-id", function (d) { return d.device ? d.locationId : "" })
                .attr("data-device-id", function (d) { return d.device ? d.id : "" })
                .style("display", 'none');
        } else {
            nodeInfo = nodeEnter.append("g")
                .attr("class", function (d) { return d.device ? "node-btn node-info" : "node-btn" })
                .attr("data-location-id", function (d) { return d.device ? d.locationId : "" })
                .attr("data-device-id", function (d) { return d.device ? d.id : "" });
        }


        nodeInfo.append("text")
            .attr("x", "-24px")
            .attr("dy", "-4px")
            .style('font-family', 'FontAwesome')
            .style('display', function (d) { return d.device ? 'block' : 'none'; })
            .style('fill', attrs_d3_diag.BTN_INFO_COLOR)
            .text(attrs_d3_diag.INFO_SYMBOL);

        if (_vars.RoleID == adminRoleID) {
            var nodeConfig = null;
            if (modeTouch) {
                nodeConfig = nodeEnter.append("g")
                    .attr("class", function (d) { return d.device ? "node-btn node-config" : "node-btn" })
                    .attr("data-location-id", function (d) { return d.device ? d.locationId : "" })
                    .attr("data-device-id", function (d) { return d.device ? d.id : "" })
                    .style("display", 'none');
            } else {
                nodeConfig = nodeEnter.append("g")
                    .attr("class", function (d) { return d.device ? "node-btn node-config" : "node-btn" })
                    .attr("data-location-id", function (d) { return d.device ? d.locationId : "" })
                    .attr("data-device-id", function (d) { return d.device ? d.id : "" });
            }

            nodeConfig.append("text")
                .attr("x", "-24px")
                .attr("dy", "14px")
                .style('font-family', 'FontAwesome')
                .style('display', function (d) { return d.device ? 'block' : 'none'; })
                .style('fill', attrs_d3_diag.BTN_INFO_COLOR)
                .text(attrs_d3_diag.CONFIG_SYMBOL);

            nodeConfig.on('click', this.info, true);
        }

        // Expand and collapse icon
        var nodeExpand = nodeEnter.append("g").attr("class", "node-btn")

        nodeExpand.append("text")
            .attr("x", function (d) { return d.device ? '-39px' : '-24px'; })
            .attr("dy", "-4px")
            .style('font-family', 'FontAwesome')
            .text(function (d) { return d.children != null ? attrs_d3_diag.COLLAPSE_SYMBOL : (d._children != null ? attrs_d3_diag.EXPAND_SYMBOL : "") })
            .attr("class", "node-expand")
            .style('fill', function (d) { return d.children != null ? attrs_d3_diag.RED_COLOR : (d._children != null ? attrs_d3_diag.GREEN_COLOR : "") })
            .style('display', function (d) { return d.site ? 'none' : 'block' })
            .attr("id", function (d) { return 'expand_' + d.id })
            .on("click", this.click);

        var baseAlarms = nodeEnter.append("g").attr("data-alarm-id", function (d) { return d.id })

        // Alarms count
        var nodeAlarms = baseAlarms.append("text");
        nodeAlarms.attr("x", "10px")
            .attr("data-alarm-id", function (d) { return d.id })
            .attr("data-alarm-itm", "1")
            .attr("dy", "-8px")
            .style('display', function (d) { return d.alarms ? 'block' : 'none'; })
            .style('font-family', 'FontAwesome')
            //.style('fill', attrs_d3_diag.RED_COLOR)
            .style('fill', function (d) { return d.alarmsColor })
            .text(function (d) { return d.alarms + ' ' + attrs_d3_diag.ALARMS_SYMBOL });

        // Alarms count second item
        var nodeAlarms = baseAlarms.append("text");
        nodeAlarms.attr("x", "40px")
            .attr("data-alarm-id", function (d) { return d.id })
            .attr("data-alarm-itm", "2")
            .attr("dy", "-8px")
            .style('display', function (d) { return d.alarms2 ? 'block' : 'none'; })
            .style('font-family', 'FontAwesome')
            .style('fill', function (d) { return d.alarmsColor2 })
            .text(function (d) { return d.alarms2 + ' ' + attrs_d3_diag.ALARMS_SYMBOL });

        // Alarms count third item
        var nodeAlarms = baseAlarms.append("text");
        nodeAlarms.attr("x", "70px")
            .attr("data-alarm-id", function (d) { return d.id })
            .attr("data-alarm-itm", "3")
            .attr("dy", "-8px")
            .style('display', function (d) { return d.alarms3 ? 'block' : 'none'; })
            .style('font-family', 'FontAwesome')
            .style('fill', function (d) { return d.alarmsColor3 })
            .text(function (d) { return d.alarms3 + ' ' + attrs_d3_diag.ALARMS_SYMBOL });

        // Alarms count forth item
        var nodeAlarms = baseAlarms.append("text");
        nodeAlarms.attr("x", "100px")
            .attr("data-alarm-id", function (d) { return d.id })
            .attr("data-alarm-itm", "4")
            .attr("dy", "-8px")
            .style('display', function (d) { return d.alarms4 ? 'block' : 'none'; })
            .style('font-family', 'FontAwesome')
            .style('fill', function (d) { return d.alarmsColor4 })
            .text(function (d) { return d.alarms4 + ' ' + attrs_d3_diag.ALARMS_SYMBOL });

        // Alarms count forth item
        var nodeAlarms = baseAlarms.append("text");
        nodeAlarms.attr("x", "130px")
            .attr("data-alarm-id", function (d) { return d.id })
            .attr("data-alarm-itm", "5")
            .attr("dy", "-8px")
            .style('display', function (d) { return d.alarms5 ? 'block' : 'none'; })
            .style('font-family', 'FontAwesome')
            .style('fill', function (d) { return d.alarmsColor5 })
            .text(function (d) { return d.alarms5 + ' ' + attrs_d3_diag.ALARMS_SYMBOL });

        // Transition nodes to their new position.
        var nodeUpdate = node.transition()
            .duration(attrs_d3_diag.duration)
            .attr("transform", function (d) { return "translate(" + d.y + "," + d.x + ")"; });

        nodeUpdate.select("text")
            .style("fill-opacity", 1);

        // Transition exiting nodes to the parent's new position.
        var nodeExit = node.exit().transition()
            .duration(attrs_d3_diag.duration)
            .attr("transform", function (d) {
                if (d.parent)
                    return "translate(" + d.parent.y + "," + d.parent.x + ")";
                else
                    return "";
            })
            .remove();

        nodeExit.select("text")
            .style("fill-opacity", 1e-6);

        // Update the linksâ¦
        var link = attrs_d3_diag.SVG.selectAll("path.link")
            .data(links, function (d) { return d.target.id; });

        // Enter any new links at the parent's previous position.
        link.enter().insert("path", "g")
            .attr("class", "link")
            .attr("d", function (d) {
                var o = { x: source.x0, y: source.y0 };
                return attrs_d3_diag.DIAGONAL({ source: o, target: o });
            });

        // Transition links to their new position.
        link.transition()
            .duration(attrs_d3_diag.duration)
            .attr("d", attrs_d3_diag.DIAGONAL);

        // Transition exiting nodes to the parent's new position.
        link.exit().transition()
            .duration(attrs_d3_diag.duration)
            .attr("d", function (d) {
                var oS = { x: d.source.x, y: d.source.y };
                var oT = { x: d.target.x, y: d.target.y };
                return attrs_d3_diag.DIAGONAL({ source: oS, target: oS });
            })
            .remove();

        // Stash the old positions for transition.
        nodes.forEach(function (d) {
            d.x0 = d.x;
            d.y0 = d.y;
        });

        nodeInfo.on('click', this.info, false);

    },

    // Zoom the position of device
    search: function (n) {
        if (modeTouch) {
            if (n.device) {
                nodeTooltipInfoDestroy();
                $("g.node.tooltipstered").tooltipster('destroy');
                $("[data-id=" + n.id + "]").tooltipster({
                    trigger: 'custom',
                    triggerOpen: {
                        //click: true
                    },
                    triggerClose: {
                        click: true,
                        scroll: true
                    },
                    animation: 'fade',
                    side: 'bottom',
                    //content:'',
                    contentAsHTML: true,
                    delay: 50, interactive: true,
                    theme: ['tooltipster-default', 'tooltipster-default-customized'],
                    //theme: 'tooltipster-punk',
                    functionBefore: tooltipNode(n),
                    functionInit: null,
                    debug: false
                });
                var instance = $("[data-id=" + n.id + "]").tooltipster({}).tooltipster('instance');
                instance.on('close', function (event) {
                    nodeTooltipInfoDestroy();
                });
                $("[data-id=" + n.id + "]").tooltipster('open');
                redrawPopoverTechTree();
            } else if (n.location) {
                if (n.id.indexOf("location_") > -1)
                    document.location = "ViewLocation.aspx?id=" + n.id.replace('location_', '');
            }
        } else {
            if (n.device) {

                //hide technological tree
                if ($('#tdMainContent').is(":visible")) {
                    $('#techTreeModal').modal('hide');
                }
                else {
                    switchTechTreeDisplay(false);
                }

                var deviceID = n.id.split('-')[0];
                var locationId = 0;
                var parentNode = n.parent;

                while (!parentNode.location) {
                    parentNode = parentNode.parent;
                }
                locationId = parentNode.id.replace('location_', '');

                onDeviceNodeTreeEnter(deviceID, locationId, 0, 0);
            }
            else if (n.location) {
                if (n.id.indexOf("location_") > -1)
                    document.location = "ViewLocation.aspx?id=" + n.id.replace('location_', '');
            }
        }
    },

    // Go to device page if exist
    info: function (n) {
        if (n.device) {
            var deviceID = n.id.split('-')[0];
            //RDD touch
            var locID = n.locationId;
            //var locID = $(this).attr('data-location-id');
            var deviceStatus = attrs_d3_diag.siteStatus[locID].filter(function (x) { return x.DeviceID == deviceID })[0];
            //RDD touch
            if (!(d3.select("*[data-id='" + n.id + "']")[0][0].classList.value.includes("node-config")))
                //if (!this.classList.value.includes("node-config"))
                goToDevicePage(deviceStatus, true);
            else
                window.open('ConfigDevice.aspx?id=' + deviceID, 'name');
        }
    },

    // Toggle children on click.
    click: function (d) {
        attrs_d3_diag.currentOpenBranch = d.id;
        if (d.location) {
            var i = 0;
            for (i = attrs_d3_diag.currentOpenLocationLev.length - 1; i >= d.depth; i--) {
                attrs_d3_diag.currentOpenLocationLev[i] = 0;

            }
            if (attrs_d3_diag.currentOpenLocationLev.length >= d.depth) {
                attrs_d3_diag.currentOpenLocationLev[d.depth - 1] =
                    attrs_d3_diag.currentOpenLocationLev[d.depth - 1] != d.id ? d.id : 0;
            }
            else attrs_d3_diag.currentOpenLocationLev.push(d.id ? d.id : 0);

           
        }

        //load async device of another location
        if (d.async && !d.load) {
            loadLocationData(d.id, false);
        }
        else {
            if (d.children) {
                d._children = d.children;
                d.children = null;
            } else {
                //close other tree
                if (d.parent != undefined && d.parent.children != undefined)
                    d.parent.children.forEach(d3tree.collapse);

                d.children = d._children;
                d._children = null;
            }

            d3tree.update(d);
            d3tree.updateExpandBtn(d);
        }
        $.each(d.children, function (key, v1) {

            if (v1.hasOwnProperty('id') && v1.id.toString().indexOf('location_') == 0) {
                UpColorLocation(v1);
            }

        });
        destroyAllPopOverTechTree();
        setTimeout(function () { redrawPopoverTechTree(); }, 500);
    },

    //Collapse tree node and children
    collapse: function (d) {
        if (d._children) {
            d._children.forEach(d3tree.collapse);
        }
        if (d.children) {
            d._children = d.children;
            d._children.forEach(d3tree.collapse);
            d.children = null;
        }

        d3tree.updateExpandBtn(d);
    },

    updateExpandBtn: function (d) {
        //update symbol and color of button expand
        var nodeP = d3.select("*[data-id='" + d.id + "']");
        var nodeB = nodeP.select(".node-expand");

        nodeB.text(d.children != null ? attrs_d3_diag.COLLAPSE_SYMBOL : (d._children != null ? attrs_d3_diag.EXPAND_SYMBOL : ""));
        nodeB.style('fill', d.children != null ? attrs_d3_diag.RED_COLOR : (d._children != null ? attrs_d3_diag.GREEN_COLOR : ""));
    },

    initTechnologicalTree: function () {
        updateTechnologicalTree(false);

        _addSiteStatusChangedListener(updateTechnologicalTreeListener);

        attachDragMoveToTree(attrs_d3_diag.MODAL_VIEW);
        if (attrs_d3_diag.LOCATE) openCurrentLocation();

        if (attrs_d3_diag.START_SITE)
            setTimeout(function () { openCurrentSite(); }, 500);
    }
};

//RDD touch
var tooltipNode = function (n) {
    return function (instance, helper) {
        var nodeID = n.id;
        var deviceID = n.id.split('-')[0];
        var locationId = 0;
        var parentNode = n.parent;

        while (!parentNode.location) {
            parentNode = parentNode.parent;
        }
        locationId = parentNode.id.replace('location_', '');

        nodeTooltipInfoDestroy();
        //alert(acsGateGroupID);
        //var arrInd = $(instance.elementOrigin()).find('a').first().data("option-array-index");
        //var acsGateGroupID = $('#ddlAcsAuthCategoryGroup').find('optgroup, option').eq(arrInd).val();
        var tempInput = "";
        tempInput += '<td class="tlt_btn_td"><a id="touch_info_' + nodeID + '" onchange="redrawPopoverTechTree()" onclick="" class="btn btn-default touch_info" ><i class="fa fa-info fa-lg"></i></a></td>';
        tempInput += '<td class="tlt_btn_td"><a class="btn btn-default" onclick="window.open(\'ConfigDevice.aspx?id=' + deviceID + '\',\'_blank\')"><i class="fa fa-cog fa-lg"></i></a></td>';
        tempInput += '<td class="tlt_btn_td"><a class="btn btn-default" onclick="onDeviceNodeTreeEnter(' + deviceID + ',' + locationId + ' , 0, 0);"><i class="fa fa-map fa-lg"></i></a></td>';
        tempInput += '<td class="tlt_btn_td"><a class="btn btn-default" onclick="touchBtnDevice(\'' + nodeID + '\'); "><i class="fa fa-microchip fa-lg"></i></a></td>';

        instance.content('<table id="tooltipNode_' + nodeID + '"><tr>' + tempInput + '</tr></table>');
    };
};

function getObjectsInListByKey(list, key, val) {
    var objects = [];
    $.each(list, function (ii, obj) {
        if (obj[key] == val) {
            objects.push(obj);
        } else {
            objects = objects.concat(getObjectsInListByKey(obj.children, key, val));
        }
    });
    return objects;
}

function touchBtnDevice(nodeID) {
    var results = getObjectsInListByKey(attrs_d3_diag.TREE_DATA[0].children, 'id', nodeID);
    d3tree.info(results[0]);
    $("g.node.tooltipstered").tooltipster('destroy');
}

// create json of node item
function createJsonItem(id_, name, statusDescr, iconId, color, locationId, isDevice, imgData) {
    var imgSrc;

    if (imgData)
        imgSrc = imgData;
    else
        imgSrc = iconId > 0 && _icons[iconId] ? _icons[iconId].IconImg : null;

    statusDescr = statusDescr != "" ? statusDescr : "?";
    color = color != "" ? color : attrs_d3_diag.LIGHT_GRAY;

    var jsonItem = {
        id: id_ + (isDevice ? '-' + locationId : ''),
        name: name,
        color: color,
        img: 'data:image;base64,' + (imgSrc ? imgSrc : 'R0lGODlhAQABAIAAAAAAAP///yH5BAEAAAAALAAAAAABAAEAQAIBRAA7'),
        descr: statusDescr,
        locationId: locationId,
        device: isDevice
    }

    return jsonItem;
}

// Build Json Tree from items of location
var buildJsonTree = function (parent, items, locationId) {
    var i = 1;
    var jsonGroup = [];
    var lastStartNum = 1;
    var listSize = Object.keys(items).length;

    $.each(items, function (index) {

        if (this.label) {
            if (this.item.AreaID || !this.item.DeviceShowTree) return true;

            var jsonItem = createJsonItem(this.item.ElementID,
                this.item.DeviceName,
                this.item.StatusDescr,
                this.item.IconId,
                this.item.MarkerColor,
                locationId,
                true);

            if (this.items && this.items.length > 0) {
                buildJsonTree(jsonItem, this.items, locationId);
            }

            //Split device in group of LOC_NODE_GROUP_SIZE
            if (listSize > attrs_d3_diag.LOC_NODE_GROUP_SIZE) {

                jsonGroup.push(jsonItem);

                if (i % attrs_d3_diag.LOC_NODE_GROUP_SIZE == 0) {
                    var letterEnd = jsonGroup[jsonGroup.length - 1].name.substring(0, 1).toUpperCase();
                    var letterStart = jsonGroup[0].name.substring(0, 1).toUpperCase();

                    var child = { name: getJsonGroupName(jsonGroup), children: jsonGroup, img: attrs_d3_diag.FOLDER_IMG };
                    if (parent['children'] == undefined && parent['_children'] == undefined)
                        parent['children'] = [child];
                    else
                        parent['children'] == undefined ? parent['_children'].push(child) : parent['children'].push(child);


                    lastStartNum = i + 1;
                    jsonGroup = [];
                }

                i++;
            }
            else {
                if (parent['children'] == undefined && parent['_children'] == undefined)
                    parent['children'] = [jsonItem];
                else
                    parent['children'] == undefined ? parent['_children'].push(jsonItem) : parent['children'].push(jsonItem);
            }
        }

        //Add last group
        if (index == (items.length - 1) && jsonGroup != [] && jsonGroup.length > 0) {

            var child = { name: getJsonGroupName(jsonGroup), children: jsonGroup, img: attrs_d3_diag.FOLDER_IMG };
            if (parent['children'] == undefined && parent['_children'] == undefined)
                parent['children'] = [child];
            else
                parent['children'] == undefined ? parent['_children'].push(child) : parent['children'].push(child);
        }
    });
}

// Generate group name with initial of devices for alphabetical groups
function getJsonGroupName(jsonGroup) {
    var name = '';
    var lastLetter = '';
    $.each(jsonGroup, function () {
        var letter = this.name.substring(0, 1).toUpperCase();

        name += name == '' ? letter : (letter != lastLetter ? '-' + letter : '');
        lastLetter = letter;
    });
    return name;

}

// Load async location device
function loadAsyncLocationDevice(locationID) {

    if (attrs_d3_diag.siteStatus[locationID] && attrs_d3_diag.siteStatusAttribs[locationID]) {
        var id = +locationID.replace('siteInfo_', '');
        var site = allSites.find(site => site.SiteID === id);
        if (site) {

            //d3.select("[data-id='" + locationID + "']").select("text").style("display", 'none');
            d3.select("[data-id='" + locationID + "']").select("rect")
                .attr("fill", function (d) { return (site.siteColor != undefined && site.siteColor != "") ? site.siteColor : attrs_d3_diag.GREEN_COLOR })
                .attr("stroke", function (d) { return (site.siteColor != undefined && site.siteColor != "") ? site.siteColor : attrs_d3_diag.GREEN_COLOR })
            d3.select("[data-alarm-id='" + locationID + "'] [data-alarm-itm='1']").style("display", 'none');
            d3.select("[data-alarm-id='" + locationID + "'] [data-alarm-itm='2']").style("display", 'none');
            d3.select("[data-alarm-id='" + locationID + "'] [data-alarm-itm='3']").style("display", 'none');
            d3.select("[data-alarm-id='" + locationID + "'] [data-alarm-itm='4']").style("display", 'none');
            d3.select("[data-alarm-id='" + locationID + "'] [data-alarm-itm='5']").style("display", 'none');

            if (site.Alarms > 0) {

                d3.select("[data-alarm-id='" + locationID + "'] [data-alarm-itm='1']")
                    .style("display", 'block')
                    .text(site.Alarms + ' ' + attrs_d3_diag.ALARMS_SYMBOL)
                    .style('fill', site.StatePriorityColorBg)

            }

            if (site.alarms2 > 0) {
                d3.select("[data-alarm-id='" + locationID + "'] [data-alarm-itm='2']")
                    .style("display", 'block')
                    .text(site.alarms2 + ' ' + attrs_d3_diag.ALARMS_SYMBOL)
                    .style('fill', site.alarmsColor2)
            }

            if (site.alarms3 > 0) {
                d3.select("[data-alarm-id='" + locationID + "'] [data-alarm-itm='3']")
                    .style("display", 'block')
                    .text(site.alarms3 + ' ' + attrs_d3_diag.ALARMS_SYMBOL)
                    .style('fill', site.alarmsColor3)
            }

            if (site.alarms4 > 0) {
                d3.select("[data-alarm-id='" + locationID + "'] [data-alarm-itm='4']")
                    .style("display", 'block')
                    .text(site.alarms4 + ' ' + attrs_d3_diag.ALARMS_SYMBOL)
                    .style('fill', site.alarmsColor4)
            }

            if (site.alarms5 > 0) {
                d3.select("[data-alarm-id='" + locationID + "'] [data-alarm-itm='5']")
                    .style("display", 'block')
                    .text(site.alarms5 + ' ' + attrs_d3_diag.ALARMS_SYMBOL)
                    .style('fill', site.alarmsColor5)
            }
            if (attrs_d3_diag.UPDATE_FROM_EVENT.length == 0)
                return;
        }
    }

    if (attrs_d3_diag.siteStatusAttribs[locationID] == undefined ||
        attrs_d3_diag.siteStatus[locationID] == undefined) return;

    var index = attrs_d3_diag.LOADING_LOCS.indexOf(locationID);
    if (index > -1) {
        attrs_d3_diag.LOADING_LOCS.splice(index, 1);
    }

    if (attrs_d3_diag.UPDATE_FROM_EVENT.length > 0) {

        var complete = false;
        //find parent node and attach data
        $.each(attrs_d3_diag.TREE_DATA[0].children, function (key, v1) {
            //search in first level
            if (v1.id == locationID) {
                //call recursive function
                if (v1.children != undefined || v1._children != undefined)
                    updateLocationColorNodes(v1.children != undefined ? v1.children : v1._children, attrs_d3_diag.siteStatus[locationID]);
                complete = true;
                return false;
            }
            // creato metodo ricorsivo per tutti gli altri livelli
            else complete = !updateLocationChildren(v1, locationID);

         
        });
    }
    else {

        var source = buildTreeData(attrs_d3_diag.siteStatus[locationID], "DeviceName", "DeviceID", "DeviceParentID");
        var complete = false;
        //find parent node and attach data
        $.each(attrs_d3_diag.TREE_DATA[0].children, function (key, v1) {

            //search in first level
            if (v1.id == locationID) {
                buildJsonTree(v1, source, locationID);
                v1['load'] = true;

                //close other tree location
                v1.parent.children.forEach(d3tree.collapse);

                if (v1._children != null) {
                    v1.children = v1._children;
                    v1._children = null;
                }

                // updateLocationColorNodes(v1.children != undefined ? v1.children : v1._children, attrs_d3_diag.siteStatus[locationID]);
                d3tree.updateExpandBtn(v1);
                d3tree.update(v1);
                complete = true;
                return false;
            }
            if (complete) return false;
            //creato metodo ricorsivo per tutti gli altri livelli di location
            loadLocationChildren(v1, locationID, source);


         

        });
    }

    //destroyAllPopOverTechTree();
    redrawPopoverTechTree();

    //remove list item if it is an event update
    if (attrs_d3_diag.UPDATE_FROM_EVENT.length > 0) {
        var index = attrs_d3_diag.UPDATE_FROM_EVENT.indexOf(locationID);
        if (index > -1) {
            attrs_d3_diag.UPDATE_FROM_EVENT.splice(index, 1);
        }
    }
}
//FG create versioni ricorsive per non avere limitazioni nella struttura dell albero
function updateLocationChildren(v1, locationID) {
    var complete = false;
    $.each(v1.children != undefined ? v1.children : v1._children, function (k2, v2) {

        if (v2.id == locationID) {
            if (v2.children != undefined || v2._children != undefined)
                updateLocationColorNodes(v2.children != undefined ? v2.children : v2._children, attrs_d3_diag.siteStatus[locationID]);
            complete = true;
            return false;
        }
        if (complete) return false;

        updateLocationChildren(v2, locationID);

    });
}

function loadLocationChildren(v1, locationID, source) {
    var complete = false;
    $.each(v1.children, function (k2, v2) {
        if (v2.id == locationID) {
            buildJsonTree(v2, source, locationID);
            v2['load'] = true;
            var id = +v2.id.replace('location_', '');

            //close other tree location
            v2.parent.children.forEach(d3tree.collapse);

            if (v2._children != null) {
                v2.children = v2._children;
                v2._children = null;
            }
            complete = true;
            d3tree.updateExpandBtn(v2);
            d3tree.update(v2);
            return false;
        }
        if (complete) return false;

        loadLocationChildren(v2, locationID, source);

    });
}


// Load async device - Click from tree diagram or call from update listener
// carica i dati della location e imposta le struture dati
function loadLocationData(locationId, update) {
    //avoid concurrency loading
    //FG ripristrinato per risolvere bug doppie chiamate
    if (attrs_d3_diag.LOADING_LOCS.indexOf(locationId) == -1 || update) {
        attrs_d3_diag.LOADING_LOCS.push(locationId);

        var locID = (locationId + '').replace('location_', '');

        _api("GetListObj", "Status", "StatusDeviceGet", {
            LocationID: locID,
            HideArea: false,
            HidePML: true
        },
            setSiteStatus(locationId));

        _api("GetListObj", "Status", "StatusAttribGet", {
            LocationID: locID,
            PageID: 0,
            ToolTipOnly: true
        },
            setSiteStatusAttrib(locationId)); // updateTooltips     
    }
}

// Callback function of StatusAttribGet
var setSiteStatusAttrib = function (locationId) {
    return function (data, textStatus, jqXHR) {
        //   if (data != undefined && data.length > 0) {
        attrs_d3_diag.siteStatusAttribs[locationId] = data;
        loadAsyncLocationDevice(locationId);
        //  }
    }
}
// Callback function of StatusDeviceGet
var setSiteStatus = function (locationId) {
    return function (data, textStatus, jqXHR) {
        // if (data != undefined && data.length > 0) {
        attrs_d3_diag.siteStatus[locationId] = data;
        loadAsyncLocationDevice(locationId);
        //  }
    }
}

// Redraw Popover of node show on the tree
function redrawPopoverTechTree() {
    $('.node-info').each(function () {

        var iconImg = "";
        var deviceStatus;
        var deviceAttribs;
        var attribString = "";
        var attrTbl = "<table border='0'>{0}</table>";
        var devRowImg = "<tr><td class='popoverDeviceName'>{1}<br/><img src='{0}' style='height:4vw'/></td></tr><tr><td style='height:2vh'></td></tr>";
        var devRow = "<tr><td class='popoverDeviceName' colspan='2'>{0}</td></tr>";
        var attrRow = "<tr><td class='popoverAttribName'>{0}&nbsp;<strong>{1}</strong></td></tr>";
        var alrmRow = "<tr><td class='popoverAttribName'>{0}&nbsp;<span style='background-color:{3}'>&nbsp;<strong>{1}</strong></span></td></tr>";
        var parentRow = "<tr><td class='popoverAttribName'>§§TEXT/SOURCE&nbsp;<strong>{0}</strong></td></tr>";
        var atTag = "<div class='PopoverAttribName'>";
        var atTagE = "</div>";
        var children = $(this).children()[0];
        var deviceID = $(this).attr('data-device-id').split('-')[0];
        var locID = $(this).attr('data-location-id');

        if (attrs_d3_diag.siteStatusAttribs[locID] != undefined)
            deviceAttribs = attrs_d3_diag.siteStatusAttribs[locID].filter(function (x) { return x.DeviceID == deviceID && x.ToolTip == true });
        if (attrs_d3_diag.siteStatus[locID] != undefined)
            deviceStatus = attrs_d3_diag.siteStatus[locID].filter(function (x) { return x.DeviceID == deviceID })[0];

        if (!deviceStatus)
            return false;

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
            attrRow.format("S/N:", deviceStatus.DeviceSerialNumb) :
            "";

        $(deviceAttribs).each(function () {
            if (deviceStatus.StatusAttribID != $(this)[0].AttribID)
                attribString += attrRow.format($(this)[0].AttribName + ": ", $(this)[0].DisplayValue);
        });

        attribString += deviceStatus.StatusDescr != "" ?
            alrmRow.format("", deviceStatus.StatusDescr, deviceStatus.TextColor, deviceStatus.TextBgColor) :
            alrmRow.format("", "Stato: <strong>§§TEXT/UNASSIGNED</strong>", "white", "darkgray");

        if (deviceStatus.FromParent && deviceStatus.StatusDeviceParentID > 0) {
            attribString += parentRow.format(deviceStatus.StatusDeviceParentName);
        }
        if (deviceStatus.FromChildren && deviceStatus.StatusDeviceChildID > 0) {
            attribString += parentRow.format(deviceStatus.StatusDeviceChildName);
        }

        if (modeTouch) {
            var obj = $("#touch_info_" + $(this).attr('data-device-id'));

            if (obj.data() && $(obj).data()['bs.popover']) //popover esistente: aggiorno il contenuto
                $(obj).data()['bs.popover'].tip().find(".popover-content").html(attribString);
            else
                $(obj).popover({
                    content: attribString, container: '#tech-tree',
                    container: 'body',
                    placement: 'auto', html: true, trigger: 'click'
                });
        } else {
            $(this).popover({
                content: attribString, container: '#tech-tree',
                placement: 'left', html: true, trigger: 'hover'
            });
        }
    });
}

function nodeTooltipInfoDestroy() {
    $('.touch_info').each(function () {
        $(this).popover('destroy');
    });
    destroyAllPopOverTechTree();
}

// Destroy Popover of node show on the tree
function destroyAllPopOverTechTree() {

    $('.node-info').each(function () {
        $(this).popover('destroy');
    });

    //bug - remove zombie popover
    $('[id^=popover]').remove();
}

//Call on event update from signalR
function updateTechnologicalTreeListener() {
    updateTechnologicalTree(true);
}

function addOtherLocationAttrs(locationJson, loc) {

    locationJson['alarms'] = loc.Alarms;
    locationJson['img'] = attrs_d3_diag.LOCATION_IMG;
    locationJson['location'] = true;
    locationJson['async'] = true;
    locationJson['children'] = [];

    locationJson['alarmsColor'] = loc.StatePriorityColorBg;
    locationJson['color'] = loc.color;

    locationJson['alarms2'] = loc.alarms2;
    locationJson['alarmsColor2'] = loc.alarmsColor2;
    locationJson['alarms3'] = loc.alarms3;
    locationJson['alarmsColor3'] = loc.alarmsColor3;
    locationJson['alarms4'] = loc.alarms4;
    locationJson['alarmsColor4'] = loc.alarmsColor4;
    locationJson['alarms5'] = loc.alarms5;
    locationJson['alarmsColor5'] = loc.alarmsColor5;

    return locationJson;
}

function updateTechnologicalTreefromEvent() {


    loadAllLocationsAndUpdate();
    var oneDone = false;
    var i = 0;
    //if (attrs_d3_diag.currentOpenLocationLev[0] != 0) {
    //    attrs_d3_diag.TREE_DATA[0].children =
    //        cleanLocationsChildren(attrs_d3_diag.TREE_DATA[0].children,
    //            attrs_d3_diag.currentOpenLocationLev[0], attrs_d3_diag.currentOpenLocationLev[1]);
    //}
    for (i = 0; i < attrs_d3_diag.currentOpenLocationLev.length; i++) {
        if (attrs_d3_diag.currentOpenLocationLev[i] != 0) {
            oneDone = true;
            if (i < attrs_d3_diag.currentOpenLocationLev.length - 1) {
                attrs_d3_diag.TREE_DATA[0].children =
                    cleanLocationsChildren(attrs_d3_diag.TREE_DATA[0].children, attrs_d3_diag.currentOpenLocationLev);
            }
            attrs_d3_diag.siteStatusAttribs[attrs_d3_diag.currentOpenLocationLev[i]] = undefined;
            attrs_d3_diag.siteStatus[attrs_d3_diag.currentOpenLocationLev[i]] = undefined;
            attrs_d3_diag.UPDATE_FROM_EVENT.push(attrs_d3_diag.currentOpenLocationLev[i]);
            loadLocationData(attrs_d3_diag.currentOpenLocationLev[i], true);
        }
    }

    if (!oneDone) {
        // provo la scansione di tutti i siti
        allSites.forEach(site => {
            loadLocationData('siteInfo_' + site.SiteID, true);
        })
    }

}

// raggruppa i dati relativi ai site per i vari stati
function mergeSites(allSites) {
    var fullSites = [];

    allSites.forEach(site => {
        var existing = fullSites.filter(item => item.SiteID == site.SiteID);
        if (!existing || existing.length == 0) {
            site['priority1'] = site.MultiAttribStatePriorityID;
            site['alarmsColor1'] = site.StatePriorityColorBg;
            fullSites.push(site)
        } else {
            if (!existing.alarms2) {
                existing[0]['alarms2'] = site.Alarms;
                existing[0]['alarmsColor2'] = site.StatePriorityColorBg;
                existing[0]['priority2'] = site.MultiAttribStatePriorityID;
            } else if (!existing.alarms3) {
                existing[0]['alarms3'] = site.Alarms;
                existing[0]['alarmsColor3'] = site.StatePriorityColorBg;
                existing[0]['priority3'] = site.MultiAttribStatePriorityID;
            } else if (!existing.alarms4) {
                existing[0]['alarms4'] = site.Alarms;
                existing[0]['alarmsColor4'] = site.StatePriorityColorBg;
                existing[0]['priority4'] = site.MultiAttribStatePriorityID;
            } else if (!existing.alarms5) {
                existing[0]['alarms5'] = site.Alarms;
                existing[0]['alarmsColor5'] = site.StatePriorityColorBg;
                existing[0]['priority5'] = site.MultiAttribStatePriorityID;
            }
        }
        // calcolo del colore sito
        var topPriority = site.priority1;
        var topColor = site.alarmsColor1;
        if (site.priority2 && site.priority2 < topPriority) {
            topPriority = site.priority2;
            topColor = site.alarmsColor2;
        }
        if (site.priority3 && site.priority3 < topPriority) {
            topPriority = site.priority3;
            topColor = site.alarmsColor3;
        }
        if (site.priority4 && site.priority4 < topPriority) {
            topPriority = site.priority4;
            topColor = site.alarmsColor4;
        }
        if (site.priority5 && site.priority5 < topPriority) {
            topPriority = site.priority5;
            topColor = site.alarmsColor5;
        }
        site['siteColor'] = topColor;

        //var imgSrc = iconId > 0 && _icons[iconId] ? _icons[iconId].IconImg : null;

    });
    return fullSites;
}

// crea gli item in json per il rendering, determinand quale sia il più importante
function createSitesItems(fullSites) {
    var sites = [];

    $.each(fullSites, function () {

        var singleSiteJson = createJsonItem('siteInfo_' + this.SiteID, this.SiteName,
            this.SiteDescr, '', this.StatePriorityColorBg, 0, false);
        singleSiteJson["location"] = true;
        singleSiteJson["children"] = [];
        singleSiteJson['img'] = attrs_d3_diag.SITE_IMG;
        singleSiteJson['alarms'] = this.Alarms;
        singleSiteJson['alarmsColor'] = this.StatePriorityColorBg;

        singleSiteJson['alarms2'] = this.alarms2;
        singleSiteJson['alarmsColor2'] = this.alarmsColor2;
        singleSiteJson['alarms3'] = this.alarms3;
        singleSiteJson['alarmsColor3'] = this.alarmsColor3;
        singleSiteJson['alarms4'] = this.alarms4;
        singleSiteJson['alarmsColor4'] = this.alarmsColor4;
        singleSiteJson['alarms5'] = this.alarms5;
        singleSiteJson['alarmsColor5'] = this.alarmsColor5;

        if (this.Alarms == 0)
            singleSiteJson['color'] = attrs_d3_diag.GREEN_COLOR;
        else {
            singleSiteJson['color'] = attrs_d3_diag.LIGHT_GRAY;
            // calcolo del colore sito
            var topPriority = this.priority1;
            var topColor = this.alarmsColor1;
            if (this.priority2 && this.priority2 < topPriority) {
                topPriority = this.priority2;
                topColor = this.alarmsColor2;
            }
            if (this.priority3 && this.priority3 < topPriority) {
                topPriority = this.priority3;
                topColor = this.alarmsColor3;
            }
            if (this.priority4 && this.priority4 < topPriority) {
                topPriority = this.priority4;
                topColor = this.alarmsColor4;
            }
            if (this.priority5 && this.priority5 < topPriority) {
                topPriority = this.priority5;
                topColor = this.alarmsColor5;
            }
            singleSiteJson['color'] = topColor;

        }

        sites.push(singleSiteJson);
    });
    return sites;
}

function mergeLocations(locationsData) {
    var fullLocations = [];

    locationsData.forEach(location => {
        var existing = fullLocations.filter(item => item.LocationID == location.LocationID);
        if (!existing || existing.length == 0) {
            location.priority1 = location.MultiAttribStatePriorityID;
            location.alarmsColor1 = location.StatePriorityColorBg;
            fullLocations.push(location)
        } else if (!existing[0].alarms2) {
            existing[0]['priority2'] = location.MultiAttribStatePriorityID;
            existing[0]['alarms2'] = location.Alarms;
            existing[0]['alarmsColor2'] = location.StatePriorityColorBg;
        } else if (!existing[0].alarms3) {
            existing[0]['priority3'] = location.MultiAttribStatePriorityID;
            existing[0]['alarms3'] = location.Alarms;
            existing[0]['alarmsColor3'] = location.StatePriorityColorBg;
        } else if (!existing[0].alarms4) {
            existing[0]['priority4'] = location.MultiAttribStatePriorityID;
            existing[0]['alarms4'] = location.Alarms;
            existing[0]['alarmsColor4'] = location.StatePriorityColorBg;
        } else if (!existing[0].alarms5) {
            existing[0]['priority5'] = location.MultiAttribStatePriorityID;
            existing[0]['alarms5'] = location.Alarms;
            existing[0]['alarmsColor5'] = location.StatePriorityColorBg;
        }
        var priority = location.priority1;
        var color = location.alarmsColor1;
        if (location.priority2 && location.priority2 < priority) {
            priority = location.priority2;
            color = location.alarmsColor2;
        } else if (location.priority3 && location.priority3 < priority) {
            priority = location.priority3;
            color = location.alarmsColor3;
        } else if (location.priority4 && location.priority4 < priority) {
            priority = location.priority4;
            color = location.alarmsColor4;
        } else if (location.priority5 && location.priority5 < priority) {
            priority = location.priority5;
            color = location.alarmsColor5;
        }
        if (color)
            location.color = color;
    });
    return fullLocations;
}

function updateTechnologicalTree(fromEvent) {
    if (fromEvent) {
        if (attrs_d3_diag.UPDATE_FROM_EVENT.length == 0) {

            getAllSites(function (result) {
                allSites = result;
                updateTechnologicalTreefromEvent();
            });
        }
    }
    else {

        var nodeText = _vars.RoleID == adminRoleID ? ADMIN_ROOT_TEXT : currentTenantName();
        var rootImg = /*_vars.RoleID == adminRoleID ? ADMIN_ROOT_IMAGE :*/ _tenantImg;

        nodeText = ""; //disattivo il nome del tenant sulla root (basta il logo)

        // add site info to tree
        var siteJson = createJsonItem('f' + _siteInfo.siteID, nodeText,
            _siteInfo.SiteDescr, -1, _siteInfo.StatePriorityColorBg, 0, false, rootImg);

        siteJson["site"] = true;

        var sites = createSitesItems(attrs_d3_diag.fullSites);
        var locationsJson = [];
        $.each(attrs_d3_diag.site, function () {
            //add first level of locations to tree
            if (this.ParentLocationID == 0) {
                var locationJson = createJsonItem('location_' + this.LocationID, this.LocationName,
                    this.LocationDescr, '', '', 0, false);
                locationsJson.push(addOtherLocationAttrs(locationJson, this));
            }
        });

        attrs_d3_diag.fullLocations.sort((a, b) => {
            return a.LocationID - b.LocationID;
        });
        //FG introdotta questo dizionario per gestire possibili figli con id minore di quello del padre 
        var Newparents = {};
        // LocationSiteID
        //        $.each(attrs_d3_diag.locations, function () {
        $.each(attrs_d3_diag.fullLocations, function () {

            //add second level of locations to tree
            var parentLoc = this.ParentLocationID;
            if (parentLoc != 0) {
                var locationJson = createJsonItem('location_' + this.LocationID, this.LocationName,
                    this.LocationDescr, '', '', 0, false);
                locationJson = addOtherLocationAttrs(locationJson, this);

                $.each(locationsJson, function () {
                    parentexist = false;
                    if ('location_' + parentLoc == this.Loca) {
                        this['children'].push(locationJson);

                    }
                });
            }

            var mySite = sites.find(site => site.id === 'siteInfo_' + this.LocationSiteID);
            if (mySite) {
                var locationJson = createJsonItem('location_' + this.LocationID, this.LocationName,
                    this.LocationDescr, '', '', 0, false);
                locationJson = addOtherLocationAttrs(locationJson, this);
                if (this.ParentLocationID == 0) {
                    if (typeof mySite['children'] === 'undefined')
                        mySite['children'] = [];
                    mySite['children'].push(locationJson);
                } else {
                    var i;
                    var parentLocation = null;
                    for (i = 0; parentLocation == null && i < mySite.children.length; i++) {
                        parentLocation = getParentLoc(mySite.children[i], this.ParentLocationID);
                    }
                    if (parentLocation) {
                        if (typeof parentLocation['children'] === 'undefined')
                            parentLocation['children'] = [];
                        parentLocation['children'].push(locationJson);
                    } else {

                        if (!Newparents[this.ParentLocationID]) Newparents[this.ParentLocationID] = [];
                        Newparents[this.ParentLocationID].push(locationJson);
                    }
                }
                
                if (Newparents[this.LocationID]) {
                    $.each(Newparents[this.LocationID], function (k, val2) {
                        if (typeof locationJson['children'] === 'undefined') locationJson['children'] = [];
                        locationJson['children'].push(val2);

                    });
                }
            }
            else {
                //alert('site non trovato')
            }

        });


        
        //siteJson['children'] = locationsJson;
        siteJson['children'] = sites;
        attrs_d3_diag.TREE_DATA.push(siteJson);

        if (attrs_d3_diag.treeCreated) d3tree.update(attrs_d3_diag.root);
        else {
            //call generate after generate json list
            d3tree.generateTechDiagram();
            attrs_d3_diag.treeCreated = true;
        }

    }



    // attrs_d3_diag.
    if (attrs_d3_diag.START_SITE) {

    }

    //hide loading
    $('#loading_techtree').hide();
}

//FG inserita creazione nodi location in modalità ricorsiva
function getParentLoc(locationSites, locationId) {
    if (!locationSites.id || !locationSites.id.includes('location_')) return null;
    else if (locationSites.id === 'location_' + locationId) return locationSites;

    else if (locationSites.children) {
        var i;
        var result = null;
        for (i = 0; result == null && i < locationSites.children.length; i++) {
            result = getParentLoc(locationSites.children[i], locationId);
        }
        return result;

    }
}

function onDeviceNodeTreeEnter(deviceID, locationID, deviceClassID, deviceParentID) {

    if (typeof onDeviceNodeEnter === "function") {

        //viewLocation.js   -   devicePage.js
        onDeviceNodeEnter(deviceID, locationID, deviceClassID, deviceParentID)
    }
    else {

        if (!attrs_d3_diag.siteStatus['location_' + locationID])
            return;

        var device = attrs_d3_diag.siteStatus['location_' + locationID].filter(function (x) { return x.DeviceID == deviceID })[0];
        if (device) {
            if (device.LocationID != getParam("id") && device.DeviceSubLocationID != getParam("id")) {
                document.location = "ViewLocation.aspx?id=" + device.LocationID + "&devID=" + deviceID;
                return;
            }
        }
        else {
            if (locationID > 0 && locationID != getParam("id")) {
                document.location = "ViewLocation.aspx?id=" + locationID + "&devID=" + deviceID;
                return;
            }
        }
    }
}

function hideTechTree() {
    if (!attrs_d3_diag.treeCreated)
        return;

    $('#tdMainContent').show();
    $('#tech-tree-embedded').hide();
    if (window.location.href.indexOf("ViewLocation.aspx") > -1) {
        $('#button_mapBar').show();
        $('#sectionContent').removeClass("background_gray_434A54");
    }
}

function showTechTreeInSite(siteId) {
    attrs_d3_diag.START_SITE = siteId;
    return showTechTree(false, true);
}

function showTechTree(modal, locate) {
    attrs_d3_diag.MODAL_VIEW = modal;
    attrs_d3_diag.LOCATE = locate;
    if (attrs_d3_diag.treeCreated) {
        switchTechTreeDisplay(attrs_d3_diag.MODAL_VIEW);
        attachDragMoveToTree(attrs_d3_diag.MODAL_VIEW);
        openCurrentSite();
    }
    else {
        getAllSites(function (result) {
            allSites = result;
            loadAllLocationsAndInitTree();
            switchTechTreeDisplay(attrs_d3_diag.MODAL_VIEW);
        });
    }
}

function loadAllLocationsAndInitTree() {
    _api("getList", "Location", "LocationInfoGet", "0/0", _getAllLocationsInfo);
}

function loadAllLocationsAndUpdate() {
    _api("getList", "Location", "LocationInfoGet", "0/0", _getAllLocationsInfoForUpdate);
}

function _getAllLocationsInfoForUpdate(result) {
    allLocations = result;

    //const moreFruits = Object.assign({}, allSites[2]);
    //moreFruits.Alarms = 3;
    //allSites.push(moreFruits);

    attrs_d3_diag.fullSites = mergeSites(allSites);

    attrs_d3_diag.fullLocations = mergeLocations(result);
    $.each(attrs_d3_diag.fullLocations, function (k, loc) {
        UpdateLocationParentAlarm(loc);
    });
    //d3tree.initTechnologicalTree();
}

// prende i dati della LocationInfoGet, quindi ra
function _getAllLocationsInfo(result) {
    allLocations = result;

    //const moreFruits = Object.assign({}, allSites[2]);
    //moreFruits.Alarms = 3;
    //allSites.push(moreFruits);

    attrs_d3_diag.fullSites = mergeSites(allSites);

    attrs_d3_diag.fullLocations = mergeLocations(result);
    $.each(attrs_d3_diag.fullLocations, function (k, loc) {
        UpdateLocationParentAlarm(loc);
    });
    d3tree.initTechnologicalTree();
}

// caricamento di tutte le locations in archivio
function loadLocationsAndInitTree() {
    _api("getList", "Location", "LocationGet", "0/0/" + _currentSiteID() + "/0/0/0/NULL", getLocationsAndInitTree);
}
// ricezione dati locations, caricamento su struttura albero, inizializzazione visualizzazione
function getLocationsAndInitTree(result) {
    attrs_d3_diag.locations = result;

    attrs_d3_diag.fullSites = allSites;
    attrs_d3_diag.fullLocations = result;
    d3tree.initTechnologicalTree();
}

$(document).ready(function () {
    //RDD questa versione del bind del click ($(document).on('click',...) rispetto al classico .click(...)) 
    //permette di fare il bind anche se il tag con quello id non Ã¨ disponibile quando viene eseguito il codice
    $(document).on('click', "#link-technological-tree", function (e) {
        showTechTree(true, false);
    });
    //$('#link-technological-tree').click(function () {
    //    showTechTree(true,false);
    //});
    $(document).on('click', "#link-embedded-technological-tree", function (e) {
        showTechTree(false, true);
    });
    //$('#link-embedded-technological-tree').click(function () {
    //    showTechTree(false,true);
    //});

    var currentPage = document.location.href.substring(document.location.href.lastIndexOf('/') + 1,
        document.location.href.lastIndexOf('?') > -1 ? document.location.href.lastIndexOf('?') : document.location.href.length);

    //RDD mostra openlayer
    if (!activeOL) {
        $("#divMap").remove();
    }
    if (!(activeOL && showOL)) {
        if (currentPage.length == 0 || currentPage == '#!' || currentPage.indexOf('Default.aspx') > -1)
            showTechTree(false, true);
    }
});

//FG Modifica clean  Location per più di 2 livelli  
function cleanLocationsChildren(locations, excludeLocations) {
    if (locations != undefined) {
        locations = locations.filter(function (item) {
            return item.location;
        });
    }

    $.each(locations, function (ind, val) {
        attrs_d3_diag.siteStatusAttribs[val.id] = undefined;
        attrs_d3_diag.siteStatus[val.id] = undefined;
        if (!excludeLocations.includes(val.id)) {

            val.load = false;
            if (val._children != undefined) {
                val._children = val._children.filter(function (item) {
                    return item.location;
                });
                $.each(val._children, function (index, value) {
                    if (value != undefined)
                        cleanLocationsChildren(value._children, excludeLocations);

                });
            }

            if (val.children != undefined) {
                val.children = val.children.filter(function (item) {
                    return item.location;
                });
                $.each(val.children, function (index, value) {
                    if (value != undefined) cleanLocationsChildren(value.children, excludeLocations);
                });
            }
        }


    });

    return locations;
}


function openCurrentLocation() {
    if (_locationInfo == undefined && typeof _device !== "undefined" && _device != undefined && attrs_d3_diag.locations != undefined) {
        _locationInfo = attrs_d3_diag.locations.filter(function (x) { return x.LocationID == _device.DeviceLocationID })[0];
    }

    if (_locationInfo != undefined) {

        var parentNode;
        $.each(attrs_d3_diag.TREE_DATA[0].children, function () {
            var id = this.id.replace('location_', '');
            if (id == _locationInfo.LocationID || id == _locationInfo.ParentLocationID) {
                d3tree.click(this);
                parentNode = this;

                if (_device != undefined) {
                    setTimeout(function () {
                        var path = [];
                        locateNode(parentNode.children, _device.DeviceID + '-' + _device.DeviceParentID + '-location_' + _device.DeviceLocationID, path);
                        openPath(parentNode.children, path.reverse());
                    }, attrs_d3_diag.OPEN_NODE_DELAY);
                }

                return false;
            }
        });

        if (_locationInfo.ParentLocationID != 0) {
            setTimeout(function () {
                $.each(parentNode.children, function (k, v) {
                    var id = v.id.replace('location_', '');
                    if (id == _locationInfo.LocationID) {
                        d3tree.click(v);

                        if (_device != undefined) {
                            setTimeout(function () {
                                var path = [];
                                locateNode(v.children, _device.DeviceID + '-' + _device.DeviceParentID + '-location_' + _device.DeviceLocationID, path);
                                console.warn('path ' + path.toString());
                                openPath(v.children, path.reverse());
                            }, attrs_d3_diag.OPEN_NODE_DELAY);
                        }

                        return false;
                    }
                });
            }, attrs_d3_diag.OPEN_NODE_DELAY);
        }
    }
}

function openCurrentSite() {

    if (attrs_d3_diag.START_SITE) {

        $.each(attrs_d3_diag.TREE_DATA[0].children, function () {
            if (this.id.indexOf('siteInfo_') == 0) {
                var id = this.id.replace('siteInfo_', '');
                if (id == attrs_d3_diag.START_SITE) {
                    d3tree.click(this);

                    return false;
                }
            }
        });
        attrs_d3_diag.START_SITE = 0;
    }
}

/* Locate path of node with id equal a value param and push in result path
    - obj: children of node
    - value: node id
    - result: array with node id of path
*/
function locateNode(obj, value, result) {
    var find = false;
    $.each(obj, function (k, child) {
        if (child.id == value) {
            find = true;
        }

        if (child.children != undefined && child.children.length > 0) {
            if (locateNode(child.children, value, result)) { result.push(child.id); find = true; }
        }
        else if (child._children != undefined && child._children.length > 0) {
            if (locateNode(child._children, value, result)) { result.push(child.id); find = true; }
        }
    });
    return find;
}

function openPath(obj, path) {
    $.each(obj, function (k, child) {
        if (child.id == path[0]) {
            d3tree.click(this);
            path.splice(0, 1);
            if (path.length > 0) {
                setTimeout(function () {
                    if (child.children != undefined && child.children.length > 0) {
                        openPath(child.children, path);
                    }
                    else if (child._children != undefined && child._children.length > 0) {
                        openPath(child._children, path);
                    }
                }, attrs_d3_diag.OPEN_NODE_DELAY);
            }
            return false;
        }
    });
}
// Show Tree in modal or center of screen
function switchTechTreeDisplay(modal) {
    if (modal) {
        if ($('#tdMainContent').is(":visible")) {
            if ($('#tech-tree-embedded').html().length > 1) {
                $('#techTreeModal .modal-body').append($('#tech-tree-wrapper'));
            }
            $('#techTreeModal').modal('show');
        }
    }
    else {
        $('#link-embedded-technological-tree i').toggleClass('fa-sitemap fa-map fa-rotate-270');
        if ($('#tdMainContent').is(":visible")) {
            $('#sectionContent').addClass("background_gray_434A54");
            $('#button_mapBar').hide();
            $('#tech-tree-embedded').append($('#tech-tree-wrapper'));
            $('#tdMainContent').hide();
            $('#tech-tree-embedded').show();
        }
        else {
            $('#tdMainContent').show();
            $('#tech-tree-embedded').hide();
            if (window.location.href.indexOf("ViewLocation.aspx") > -1) {
                $('#button_mapBar').show();
                $('#sectionContent').removeClass("background_gray_434A54");
            }
            //fit plan
            if (_locationID != undefined && _locationID != -1)
                onBtnFitClick();
        }
    }
}

// Attach behavior drag for move tree
function attachDragMoveToTree(modal) {

    if (modal && $('#techTreeModal').is(":visible")) {
        d3.select("#tech-tree").select("svg").on(".drag", null);
        d3.select("#tech-tree").selectAll("g.node").on(".drag", null);
        d3.select("#tech-tree").select("svg").attr("transform", "translate(0,0)").data([{ "x": 0, "y": 0 }]);
    }
    else if ($('#tech-tree-embedded').is(":visible")) {
        d3.select("#tech-tree").select("svg").call(attrs_d3_diag.DRAG);
        d3.select("#tech-tree").select("svg").attr("transform", "translate(0,0)").data([{ "x": 0, "y": 0 }]);
    }


}

function updateColorNodes(child, locStat) {
    var deviceID = child.id.toString().split("-")[0];
    var deviceStatus = locStat.filter(function (x) { return x.DeviceID == deviceID })[0];

    if (deviceStatus != undefined) {
        child.color = deviceStatus.MarkerColor;
        // update color if node is visible 
        d3.select("*[data-id='" + child.id + "']")
            .select('rect')
            .attr("fill", deviceStatus.MarkerColor)
            .attr("stroke", deviceStatus.MarkerColor);
    }

}

// recursive update of node's color
// locChild contiene la lista dei nodichild
// locStat contiene la lista degli status
function updateLocationColorNodes(locChild, locStat) {
    $.each(locChild, function (k, child) {
        // controllo se è un nodo location

        if (!child.hasOwnProperty('id'))
            return;

        if (child.children != undefined) {
            updateColorNodes(child, locStat);
            updateLocationColorNodes(child.children, locStat);
        }
        else if (child._children != undefined) {
            updateColorNodes(child, locStat);
            updateLocationColorNodes(child._children, locStat);
        }

        UpColorLocation(child);


        if (child.device) {
            var deviceID = child.id.split("-")[0];
            var deviceStatus = locStat.filter(function (x) { return x.DeviceID == deviceID })[0];

            if (deviceStatus != undefined) {
                child.color = deviceStatus.MarkerColor;
                // update color if node is visible 
                d3.select("*[data-id='" + child.id + "']")
                    .select('rect')
                    .attr("fill", deviceStatus.MarkerColor)
                    .attr("stroke", deviceStatus.MarkerColor);
            }
        }
        //if (child.children != undefined) {
        //    updateColorNodes(child, locStat);
        //    updateLocationColorNodes(child.children, locStat);
        //}
        //else if (child._children != undefined) {
        //    updateColorNodes(child, locStat);
        //    updateLocationColorNodes(child._children, locStat);
        //}
    });



}
function UpColorLocation(child) {
    if (child.id.toString().indexOf('location_') == 0) {


        var id = +child.id.replace('location_', '');

        var locationData = attrs_d3_diag.fullLocations.filter(function (x) { return x.LocationID == id; })[0];
        if (locationData) {

            //FG messo nell elemnto i colori aggiornati delle location

            child.alarms = locationData.Alarms;
            child.alarms2 = locationData.alarms2;
            child.alarms3 = locationData.alarms3;
            child.alarms5 = locationData.alarms4;
            child.alarms4 = locationData.alarms5;
            child.color = locationData.color;

            d3.select("[data-alarm-id='" + child.id + "'] [data-alarm-itm='1']").style("display", 'none');
            d3.select("[data-alarm-id='" + child.id + "'] [data-alarm-itm='2']").style("display", 'none');
            d3.select("[data-alarm-id='" + child.id + "'] [data-alarm-itm='3']").style("display", 'none');
            d3.select("[data-alarm-id='" + child.id + "'] [data-alarm-itm='4']").style("display", 'none');
            d3.select("[data-alarm-id='" + child.id + "'] [data-alarm-itm='5']").style("display", 'none');

            if (locationData.Alarms > 0) {

                d3.select("[data-alarm-id='" + child.id + "'] [data-alarm-itm='1']")
                    .style("display", 'block')
                    .text(locationData.Alarms + ' ' + attrs_d3_diag.ALARMS_SYMBOL)
                    .style('fill', locationData.alarmsColor1);

            }
            if (locationData.alarms2 > 0) {

                d3.select("[data-alarm-id='" + child.id + "'] [data-alarm-itm='2']")
                    .style("display", 'block')
                    .text(locationData.alarms2 + ' ' + attrs_d3_diag.ALARMS_SYMBOL)
                    .style('fill', locationData.alarmsColor2);

            }
            if (locationData.alarms3 > 0) {

                d3.select("[data-alarm-id='" + child.id + "'] [data-alarm-itm='3']")
                    .style("display", 'block')
                    .text(locationData.alarms3 + ' ' + attrs_d3_diag.ALARMS_SYMBOL)
                    .style('fill', locationData.alarmsColor3);
            }
            if (locationData.alarms4 > 0) {

                d3.select("[data-alarm-id='" + child.id + "'] [data-alarm-itm='4']")
                    .style("display", 'block')
                    .text(locationData.alarms4 + ' ' + attrs_d3_diag.ALARMS_SYMBOL)
                    .style('fill', locationData.alarmsColor4);
            }

            if (locationData.alarms5 > 0) {

                d3.select("[data-alarm-id='" + child.id + "'] [data-alarm-itm='5']")
                    .style("display", 'block')
                    .text(locationData.alarms5 + ' ' + attrs_d3_diag.ALARMS_SYMBOL)
                    .style('fill', locationData.alarmsColor5);
            }

            d3.select("*[data-id='" + child.id + "']")
                .select('rect')
                .attr("fill", locationData.color)
                .attr("stroke", locationData.color);

        }
    }
}


//FG serve per calcolare gli allarmi delle location in modo che il padre aggiunga al contatore degli allarmi quelli dei figli in modalità ricoesiva
//e aggiorni la priorità degli allarmi
function UpdateLocationParentAlarm(loc) {

    var dicNumPrio = {};
    var dicPrioCol = {};
    UpdateLocationParentAlarmCalc(loc, dicNumPrio, dicPrioCol);

    if (Object.values(dicNumPrio)[0] > 0) {

        loc.Alarms = Object.values(dicNumPrio)[0];
        loc.alarmsColor1 = Object.values(dicPrioCol)[0];
        loc.color = Object.values(dicPrioCol)[0];
        loc.StatePriorityColorBg = Object.values(dicPrioCol)[0];
        loc.priority1 = Object.keys(dicNumPrio)[0];


        if (Object.values(dicNumPrio)[1] > 0) {
            loc.alarms2 = Object.values(dicNumPrio)[1];
            loc.alarmsColor2 = Object.values(dicPrioCol)[1];
            loc.priority2 = Object.keys(dicNumPrio)[1];

            if (Object.values(dicNumPrio)[2] > 0) {
                loc.alarms3 = Object.values(dicNumPrio)[2];
                loc.alarmsColor3 = Object.values(dicPrioCol)[2];
                loc.priority3 = Object.keys(dicNumPrio)[2];

                if (Object.values(dicNumPrio)[3] > 0) {
                    loc.alarms4 = Object.values(dicNumPrio)[3];
                    loc.alarmsColor4 = Object.values(dicPrioCol)[3];
                    loc.priority4 = Object.keys(dicNumPrio)[3];

                    if (Object.values(dicNumPrio)[5] > 0) {
                        loc.alarms5 = Object.values(dicNumPrio)[5];
                        loc.alarmsColor5 = Object.values(dicPrioCol)[5];
                        loc.priority5 = Object.keys(dicNumPrio)[5];
                    }
                }
            }
        }
    }
}


function UpdateLocationParentAlarmCalc(loc, dicNumPrio, dicPrioCol) {
    if (!loc) return;

    var locChilds = attrs_d3_diag.fullLocations.filter(function (x) { return x.ParentLocationID == loc.LocationID });

    if (locChilds) {
        $.each(locChilds, function (k, child) {
            UpdateLocationParentAlarmCalc(child, dicNumPrio, dicPrioCol);
        });
    }

    if (loc.Alarms > 0) {
        if (dicNumPrio[loc.priority1])
            dicNumPrio[loc.priority1] += loc.Alarms;
        else dicNumPrio[loc.priority1] = loc.Alarms;
        dicPrioCol[loc.priority1] = loc.alarmsColor1;

    }
    if (loc.alarms2 > 0) {

        if (dicNumPrio[loc.priority2]) dicNumPrio[loc.priority2] += loc.alarms2;
        else dicNumPrio[loc.priority2] = loc.alarms2;
        dicPrioCol[loc.priority2] = loc.alarmsColor2;
    }

    if (loc.alarms3 > 0) {
        if (dicNumPrio[loc.priority3]) dicNumPrio[loc.priority3] += loc.alarms3;
        else dicNumPrio[loc.priority3] = loc.alarms3;
        dicPrioCol[loc.priority3] = loc.alarmsColor3;
    }
    if (loc.alarms4 > 0) {
        if (dicNumPrio[loc.priority4]) dicNumPrio[loc.priority4] += loc.alarms4;
        else dicNumPrio[loc.priority4] = loc.alarms4;
        dicPrioCol[loc.priority4] = loc.alarmsColor4;
    }
    if (loc.alarms5 > 0) {
        if (dicNumPrio[loc.priority5]) dicNumPrio[loc.priority5] += loc.alarms5;
        else dicNumPrio[loc.priority5] = loc.alarms5;
        dicPrioCol[loc.priority5] = loc.alarmsColor5;
    }
}
var items;
var pageSize = 14;
var searchText = null;
var ticketGetQuery = "";

document.getElementById("paging-control").innerHTML = pagingControlStr;

function ticketUpdateDone(result) {
    pagingPageNumber--;
    getNextPage();
}

function selectedID() {
    if (typeof pagingViewModel == "undefined") return null;
    var item = pagingViewModel.selected();
    if (item == null) return null;
    return typeof item.TicketID == "function" ? item.TicketID() : item.TicketID;
}

function onSearch() {
    bootbox.prompt(msgItemFind,
                    function (result) {
                        pagingPageNumber = searchText != result ? 1 : pagingPageNumber;
                        searchText = result;
                        pagingPageNumber = 0;
                        getNextPage();
                    });
}

function onSelectionChanged() {
    if (selectedID() != null) {
        ticketFormSetTicket(selectedID());
        $("#tabInfo")[0].checked = "checked";
    }
}

function getItem(result) {

    items = result;

    if (typeof result[0] == "undefined")
        updatePagingCustom(0, 0, items, onSelectionChanged, "");
    else {
        if (pagingPageNumber > result[0].TotalPages)
            pagingPageNumber--;

        updatePagingCustom(result[0].TotalCount, result[0].TotalPages, items, onSelectionChanged, "");
    }
    
    setTimeout(function () { $("#tblTicketConfig").show(); }, 100);
}

function getNextPage() {
    pagingPageNumber++;
    _api("GetList", "Ticket", "TicketGet", ticketGetQuery + "/" + pagingPageNumber + "/" + pagingPageSize + "/" + searchText, getItem);
}

function getPrevPage() {
    pagingPageNumber--;
    _api("GetList", "Ticket", "TicketGet", ticketGetQuery + "/" + pagingPageNumber + "/" + pagingPageSize + "/" + searchText, getItem);
}

function updatePagingCustom(totalCount, totalPages, data, selectionChanged, buildVmEval) {
    pagingTotalCount = totalCount;
    pagingTotalPages = totalPages;
    pagingOnselectionChanged = selectionChanged;

    if (!pagingInitDone) {
        pagingData = data;
        pagingViewModel = buildPagingViewModel(data, buildVmEval);
        ko.applyBindings(pagingViewModel, $("#trItems")[0]);
        ko.applyBindings(pagingViewModel, $("#trPaging")[0]);
        pagingInitDone = true;
    }
    else {
        pagingData = data;
        pagingViewModel.page(pagingData);

        if (pagingPageNumber == 1)
            pagingPageOffset = 0;

        pagingViewModel.pageIndex(pagingPageNumber - 1);
        pagingViewModel.update.valueHasMutated();
    }
}

$(document).ready(function () {
    $(document).ready(function () {

        if (_currentSiteID() == -1)
            document.location = "Default.aspx";

        $('#divTicketForm').append($('<div/>').load('controls/ticketForm.html?' + $.cookie("Version"), function () {
            TicketFormInit(ticketUpdateDone);
        }));

        statusParam = getParam("status");

        if (!statusParam) {
            if (_vars.RoleID == 1 || _vars.RoleID == 2)
                statusParam = "open";
            else
                statusParam = "assigned";
        }

        switch (statusParam) {
            case "assigned":
                $("#tdTitle")[0].innerHTML = "§§STATUS/ASSIGNED";
                ticketGetQuery = "0/" + _currentSiteID() + "/0/0/0/0/" + _vars.UserID + "/1/3";
                break;
            case "open":
                $("#tdTitle")[0].innerHTML = "§§STATUS/OPEN";
                ticketGetQuery = "0/" + _currentSiteID() + "/0/0/0/0/0/1/4";
                break;
            case "closed":
                $("#tdTitle")[0].innerHTML = "§§STATUS/CLOSED";
                ticketGetQuery = "0/" + _currentSiteID() + "/0/0/0/0/0/5/5";
                break;
            case "created":
                $("#tdTitle")[0].innerHTML = "§§STATUS/CREATED";
                ticketGetQuery = "0/" + _currentSiteID() + "/0/0/0/" + _vars.UserID + "/0/1/3";
                break;
            default:
        }

        pagingPageSize = pageSize;
        getNextPage();
    });
});
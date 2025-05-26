var pagingData;
var pagingPageNumber = 0;
var pagingPageSize = 15;
var pagingTotalCount = 0;
var pagingTotalPages = 0;
var pagingmMaxPages = 7;
var pagingPageOffset = 0;
var pagingInitDone = false;
var pagingOnselectionChanged;
var pagingViewModel;

var pagingControlStr =  "<ul name='layout_paging' class='pagination'>" +
                            "<li data-bind='css: { disabled: atFirstPage }'><a href='#' data-bind='click: previousPage'>&laquo;</a></li>" +
                            "<!--ko foreach: pages-->" +
                            "<li data-bind='css: { active: isCurrentPage }'><a href='#' data-bind='text: label, click: changePage'></a></li>" +
                            "<!--/ko-->" +
                            "<li data-bind='css: { disabled: atLastPage }'>" +
                                "<a href='#' data-bind='click: nextPage'>&raquo</a>" +
                            "</li>" +
                        "</ul>";

ko.bindingHandlers['paging-control'] = {
    makeTemplateValueAccessor: function (valueAccessor) {
        return function () {
            var config = valueAccessor(),
              pageIndex = config.pageIndex,
              itemCount = ko.isObservable(config.itemCount) ? config.itemCount : ko.observable(config.itemCount),
              perPage = ko.isObservable(config.perPage) ? config.perPage : ko.observable(config.perPage);
            if (!ko.isWriteableObservable(pageIndex)) {
                throw new Error('pageIndex must be a writable observable');
            }
            return {
                name: 'paging-control',
                data: {
                    atFirstPage: ko.computed(function () {
                        return pageIndex() === 0;
                    }),
                    atLastPage: ko.computed(function () {
                        this.update();
                        return pageIndex() === pagingTotalPages - 1;
                    }),
                    previousPage: function () {
                        if (!this.atFirstPage()) {

                            if (pageIndex() - pagingPageOffset == 0 && pagingPageOffset > 0)
                                pagingPageOffset -= pagingmMaxPages;

                            pageIndex(pageIndex() - 1);
                            getPrevPage();
                        }
                    },
                    nextPage: function () {
                        if (!this.atLastPage()) {

                            if (pageIndex() == pagingPageOffset + pagingmMaxPages - 1)
                                pagingPageOffset += pagingmMaxPages;

                            pageIndex(pageIndex() + 1);
                            getNextPage();
                        }
                    },
                    pages: ko.computed(function () {

                        var indicies = [], absPage = 0;
                        this.update(); // dummy observable for manually re-evaluation
                        for (var i = 0; i < pagingmMaxPages && absPage < pagingTotalPages; i++) {
                            absPage = pagingPageOffset + i + 1;
                            indicies.push({
                                label: absPage,
                                isCurrentPage: pageIndex() - pagingPageOffset === i,
                            });
                        }
                        return indicies;
                    })
                }
            };
        };
    },
    init: function (element, valueAccessor, allBindings) {
        return ko.bindingHandlers.template.init(element,
          ko.bindingHandlers['paging-control'].makeTemplateValueAccessor(valueAccessor), allBindings);
    },
    update: function (element, valueAccessor, allBindings, viewModel, bindingContext) {
        return ko.bindingHandlers.template.update(element,
          ko.bindingHandlers['paging-control'].makeTemplateValueAccessor(valueAccessor), allBindings, viewModel, bindingContext);
    }
};
ko.virtualElements.allowedBindings['paging-control'] = true;
   
function buildPagingViewModel(items, buildVmEval) {

    var self = this;
    self.itemCount = ko.computed(function () { return items ? items.length : 0; });
    self.perPage = ko.observable(pagingPageSize);
    self.pageIndex = ko.observable(pagingPageNumber - 1);
    self.page = ko.observableArray(items);

    self.selected = ko.observable();
    self.selectedIndex = ko.observable();
    self.update = ko.observable();

    self.iconImg = function (index) {
        return pagingData[index].IconImg;
    }
    self.changePage = function (page) {
        pagingPageNumber = page.label - 1;
        pageIndex(page.label - 1);
        getNextPage();
    }
    self.select = function (index, item) {
        self.selected(item);
        self.selectedIndex(index);
        pagingOnselectionChanged();
        return true; // allow the event to propagate down (ie. checkbox)
    };

    eval(buildVmEval);

    return self;
}



// Salva colonne nascoste
let h_Columns = {};
function saveHiddenColumns(uniqueIdTable) {

    const hiddenColumns = [];
    document.querySelectorAll("th").forEach((th, index) => {
        if (th.style.display === "none") {
            hiddenColumns.push(index);
        }
    });
    console.log('SAVE : ')
    console.log(hiddenColumns)
    h_Columns["hiddenColumns" + uniqueIdTable] = hiddenColumns;
    //localStorage.setItem("hiddenColumns" + uniqueIdTable, JSON.stringify(hiddenColumns));
}
 
function restoreHiddenColumns(uniqueIdTable) {
 //   h_Columns["hiddenColumns" + uniqueIdTable] = hiddenColumns;

    let hiddenColumns = h_Columns["hiddenColumns" + uniqueIdTable]; //[JSON.parse(localStorage.getItem("hiddenColumns" + uniqueIdTable) || "[]")];
    if (hiddenColumns != []) {
        console.log('Da restored')
        saveHiddenColumns(uniqueIdTable);
        hiddenColumns = h_Columns["hiddenColumns" + uniqueIdTable]; //JSON.parse(localStorage.getItem("hiddenColumns" + uniqueIdTable) || "[]");
    }
  
    var tg = document.querySelector(".table-test");
    if (!tg) return;

    // Nascondi temporaneamente la tabella per evitare flicker
    // Usare "display: none" funziona bene, ma se vuoi mantenere lo spazio occupato
    // potresti usare "visibility: hidden".
    tg.style.display = "none";

    var stickyTable = new StickyTable(tg.id, uniqueIdTable);
    stickyTable.fixLeft(null)
    console.log(hiddenColumns);
    // Aggiorna le celle della tabella applicando le regole per colonne nascoste
    
    tg.querySelectorAll("tr").forEach(row => {
        row.querySelectorAll("td").forEach((td, index) => {
            if (hiddenColumns.includes(index + 1)) {
                td.style.display = "none";
                td.style.position = "relative";
            } else {
                td.style.display = "";
                td.style.position = "";
            }
        });
    });
   

    // Una volta applicate le modifiche, salva lo stato (qui lo resetti, ma potresti
    // decidere di salvarlo a seconda del tuo flusso)

    // Forza il reflow e poi mostra di nuovo la tabella
    // Usando requestAnimationFrame assicuriamo che il browser applichi gli aggiornamenti in un ciclo di rendering successivo
    requestAnimationFrame(() => {
        tg.style.display = "";
    });
}

function retriveHiddenColumns(uniqueIdTable){
    return h_Columns["hiddenColumns" + uniqueIdTable]; // JSON.parse(localStorage.getItem("hiddenColumns") || "[]")
}

function updatePaging(totalCount, totalPages, data, selectionChanged, buildVmEval)
{
    pagingTotalCount = totalCount;
    pagingTotalPages = totalPages;
    pagingOnselectionChanged = selectionChanged;

   // saveHiddenColumns();

    if (!pagingInitDone) {
        pagingData = data;
        pagingViewModel = buildPagingViewModel(data, buildVmEval);
        //ko.applyBindings(pagingViewModel);

        ko.applyBindings({
            paging: pagingViewModel,
           // onPagingAfterRender: restoreHiddenColumns
        }, $("#tblPaging")[0]);

        pagingInitDone = true;
    }
    else {
        pagingData = data;
        pagingViewModel.page(pagingData);

        if (pagingPageNumber==1)
            pagingPageOffset = 0;

        pagingViewModel.pageIndex(pagingPageNumber - 1);
        pagingViewModel.update.valueHasMutated();
        /*
        ko.tasks.schedule(function () {
            console.log("Aggiornamento del paging completato");
            restoreHiddenColumns()


        });
        */
    }

}

function updatePagingFilterTable(totalCount, totalPages, data, selectionChanged, buildVmEval,uniqueIdTable) {
    pagingTotalCount = totalCount;
    pagingTotalPages = totalPages;
    pagingOnselectionChanged = selectionChanged;
    

    saveHiddenColumns(uniqueIdTable);

    if (!pagingInitDone) {
        pagingData = data;
        pagingViewModel = buildPagingViewModel(data, buildVmEval);
        //ko.applyBindings(pagingViewModel);

         
        ko.applyBindings({
            paging: pagingViewModel,
            onPagingAfterRender: restoreHiddenColumns(uniqueIdTable)
        }, $("#tblPaging")[0]);

        pagingInitDone = true;
    }
    else {
        pagingData = data;
        pagingViewModel.page(pagingData);

        if (pagingPageNumber == 1)
            pagingPageOffset = 0;

        pagingViewModel.pageIndex(pagingPageNumber - 1);
        pagingViewModel.update.valueHasMutated();
        ko.tasks.schedule(function () {
            console.log("Aggiornamento del paging completato");
            restoreHiddenColumns(uniqueIdTable)


        });
    }
    //  restoreHiddenColumns()
}

 
function OrderByBinding(defaultColumn) {
    return  "self.OrderBy = ko.observable('" + defaultColumn + "');" +
            "self.ChangeOrder = function (columnName) {" +
                "if (self.OrderBy() == columnName) " +
                    "return; " +
                "self.OrderBy(columnName); " +
                "pagingPageNumber = 0;" +
                "getNextPage();" +
            "}; " +
            "self.OrderBySrc = function (thisColumn) {" +
                "return ko.computed(function () {" +
                    "if(self.OrderBy() == thisColumn)" +
                        "return 'img/sortDesc.png';" +
                    "else " +
                        "return 'data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/wcAAgAB/ax3nUQAAAAASUVORK5CYII=';" + // trasparente
                "}, this);" +
            "};" +
            "self.thLine = function (data, event) {" +
                "event.target.style.textDecoration = event.type === 'mouseover' ? 'underline' : 'none';" +
            "};";
}


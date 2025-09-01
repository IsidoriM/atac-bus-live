
/* Struttura filterConfig
 [
 {
        field: "desinenza_nome_campo_th",
        label: "Valore Label FE",
        order: "Campo Ordinabile DB",
        get filter_value() { return variabile_amb_collegata; },
        set filter_value(value) { return variabile_amb_collegata = value; },
        type: "tipo_input",
        include: true,// checkato di default
        filterOptions: null, // liste x select checkbox
        funzioneCallback: (value) => console.log(`Filtro ID: ${value}`) // eventuali funzioni personalizzate
    },...
 ]

*/


/*  GESTISCE requestAnimationFrame a seconda del broswer */
window.requestAnimationFrame = window.requestAnimationFrame ||
    window.webkitRequestAnimationFrame ||
    window.mozRequestAnimationFrame ||
    function (callback) {
        return setTimeout(callback, 1000 / 60);
    };



function CommonField(CommonId) {

    this.splitTimeFromColumn = function FilterMap() {

        const splitTime = filterConfig.filter(x => x.label == CommonId);
        var Form = null;
        var FormMark = [];

        var Tipo = null;
        var mark = null;
        var form = null;

        for (var i = 0; i < splitTime.length; i++) {
            tmp = splitTime[i]
            tipo = (tmp.label);
            mark = (tmp.filter_value);
            form = (tmp.input);
        }

        switch (CommonId) {
            case tipo = CommonId:

                FormMark.push(mark);
                FormMark.push(form);
                
                return FormMark;

                break;

            default:
                break;
        }


        return CommonId;



    }


    this.SetMapField = function FilterMapField(th, config) {

        

        var dayone = [];
        var daydouble = [];

        var searchTextDayOne = null;
        var searchTextMinutesOne = null;
        var searchTextHourOne = null;

        var totalMinuteone = null;
        var totalMinutesDa = null;
        var totalMinutesA = null;


        var searchTextDayDa = null;
        var searchTextMinutesDa = null;
        var searchTextHourDa = null;

        var searchTextDayA = null;
        var searchTextMinutesA = null;
        var searchTextHourA = null;


        var stateSingle = new Boolean(false);
        var stateDouble = new Boolean(false);
        var stateSticky = new Boolean(false);
        var stateStickyDouble = new Boolean(false);

        var form = null;
        var myArray = [];

        for (var i = 0; i < config.length; i++) {
            if (i > 0)
            {
                form = config[i];
                myArray = form.split(",");
            }

        }

        for (var j = 0; j < myArray.length; j++) {
            
            let form = myArray[j];
            var x = document.getElementById(form);
            
            for (var i = 0; i < x.length; i++) {

                if (x.length == 3)

                {
                    if (x.elements[i].getAttribute('type') == 'number') {
                        valobj = x.elements[i].value;
                        idobj = x.elements[i].id;
                        nameobj = x.elements[i].name;
                        dayone.push(document.getElementById(idobj).value);


                    }
                }

                if (x.length == 6) {
                    if (x.elements[i].getAttribute('type') == 'number') {
                        valobj = x.elements[i].value;
                        idobj = x.elements[i].id;
                        nameobj = x.elements[i].name;
                        daydouble.push(document.getElementById(idobj).value);


                    }
                }

                

            }

               
        }


        
        

       

        for (let   i = 0; i < dayone.length; i++) {


            let tmp = dayone[i];
           
            switch (i) {
                case 0:
                    stateSingle = window.nullify(tmp);
                    if (stateSingle == true) {

                        searchTextDayOne = Number(tmp);
                        totalMinuteone = totalMinuteone + (searchTextDayOne * 24 * 60);
                        stateSticky = true;
                    }
                        
                    
                    break;

                case 1:
                    stateSingle = window.nullify(tmp);
                    if (stateSingle == true) {
                        searchTextHourOne = Number(tmp);
                        totalMinuteone = totalMinuteone + (searchTextHourOne * 60);
                        stateSticky = true;
                    }   
                        
                                        
                    break;

                case 2:
                    stateSingle = window.nullify(tmp);
                    if (stateSingle == true) {
                        searchTextMinutesOne = Number(tmp);
                        totalMinuteone = totalMinuteone + searchTextMinutesOne;
                        stateSticky = true;
                    }
                        
                    
                    break;

                default:
                    break;
            }

        }

        
        for (let i = 0; i < daydouble.length; i++) {


            let tmp = daydouble[i];

            switch (i) {
                case 0:
                    stateDouble = window.nullify(tmp);
                    if (stateDouble == true) {

                        searchTextDayDa = Number(tmp);
                        totalMinutesDa = totalMinutesDa + (searchTextDayDa * 24 * 60);
                        stateSticky = false;
                        stateSingle = false;
                        stateStickyDouble = true;
                    }

                    
                    

                    break;

                case 1:
                    stateDouble = window.nullify(tmp);
                    if (stateDouble == true) {

                        searchTextDayA = Number(tmp);
                        totalMinutesA = totalMinutesA + (searchTextDayA * 24 * 60);

                        stateSticky = false;
                        stateSingle = false;
                        stateStickyDouble = true;
                    }

                    
                    break;

                case 2:
                    stateDouble = window.nullify(tmp);
                    if (stateDouble == true) {

                        searchTextHourDa = Number(tmp);
                        totalMinutesDa = totalMinutesDa + (searchTextHourDa *  60);

                        stateSticky = false;
                        stateSingle = false;
                        stateStickyDouble = true;
                    }

                    
                    break;

                case 3:
                    stateDouble = window.nullify(tmp);
                    if (stateDouble == true) {

                        searchTextHourA = Number(tmp);
                        totalMinutesA = totalMinutesA + (searchTextHourA * 60);

                        stateSticky = false;
                        stateSingle = false;
                        stateStickyDouble = true;
                    }
                    
                    break;


                case 4:
                    stateDouble = window.nullify(tmp);
                    if (stateDouble == true) {

                        searchTextMinutesDa = Number(tmp);
                        totalMinutesDa = totalMinutesDa + (searchTextMinutesDa);

                        stateSticky = false;
                        stateSingle = false;
                        stateStickyDouble = true;
                    }

                    
                    break;

                case 5:
                    stateDouble = window.nullify(tmp);
                    if (stateDouble == true) {

                        searchTextMinutesA = Number(tmp);
                        totalMinutesA = totalMinutesA + (searchTextMinutesA);

                        stateSticky = false;
                        stateSingle = false;
                        stateStickyDouble = true;
                    }
                    
                    break;

                default:
                    break;
            }

        }
        


        if (stateSticky == true) {

            SetStickyTableFromOne(totalMinuteone, totalMinutesA,stateSingle, th);

        }

        if (stateStickyDouble == true) {

            SetStickyTableFromOne(totalMinutesDa, totalMinutesA, stateSingle, th);

        }

       
       
    }



    function SetStickyTableFromOne(totalMinuteone, totalMinutesa,stateSingle,th) {
        
        
       
        stickyTable.managerValueFilter(totalMinuteone, totalMinutesa, th, 'day_hour_min');

        pagingPageNumber = 0;
        getNextPage();
        
    }

    window.nullify = function (data) {
        return (isNumeric(data));
    }

    function isNumeric(value) {
        return /^-?\d+$/.test(value);
    }

    const filterConfig = [
        {
            field: "id",
            label: "Rival. oraria (gg/hh:mm)",
            order: "AcsBadgeID",
            get filter_value() { return searchCommonField; },
            set filter_value(value) { return searchCommonField = value; },
            input:"Form1,Form2",
            type: "number",
            include: true,
            filterOptions: null,
            funzioneCallback: (value) => console.log(`Filtro ID: ${value}`)
        }
    ];
    var checkbox = '<label class="switch" for="myCheck"> ' +
        ' <input type="checkbox" class="checkbox-inline" id="myCheck" onclick="myFunction()" id="checkbox" value="false"> ' +
        '  <span class="slider round"></span> ' +
        ' </label> ';


    var Form1 = '<div id="checkbox-value"></div> ' +
        ' <form id="Form1"> ' +
        ' <div class="div-body-dialog-bootbox"> ' +
        ' <label for="searchDays_Input">Giorni:</label> ' +
        ' <input type="number" id="searchDays_Input" name="searchDays_Input" class="form-control , minZero"  /> ' +
        ' <label for="searchHours_Input">Ore:</label> ' +
        ' <input type="number" id="searchHours_Input" name="searchHours_Input" class="form-control" /> ' +
        ' <label for="searchMinutes_Input">Minuti:</label> ' +
        ' <input type="number" id="searchMinutes_Input" name="searchMinutes_Input" class="form-control" /> ' +
        ' </div> ' +
        ' </form> ';



    var Form2 = '<form id="Form2" style="display: none;"> ' +
        ' <div id="ricercadoppia" > ' +
        ' <div class="labels" >  ' +
        '  <label for="campo1">Giorni Da:</label> ' +
        ' <label for="campo2">Giorni A:</label>  ' +
        ' </div>  ' +
        ' <div class="inputs">  ' +
        ' <input type="number" id="searchDays_Input_da" name="searchDays_Input-da" class="form-control" >  ' +
        ' <p>&nbsp;&nbsp;</p> ' +
        ' <input type="number" id="searchDays_Input_a" name="searchDays_Input_a" class="form-control" > ' +
        ' </div> ' +
        ' <div class="labels"> ' +
        ' <label for="campo3">Ore Da:</label> ' +
        ' <label for="campo4">Ore A:</label> ' +
        ' </div> ' +
        ' <div class="inputs"> ' +
        ' <input type="number" id="searchHours_Input-da" name="searchHours_Input-da" class="form-control" > ' +
        ' <p>&nbsp;&nbsp;</p> ' +
        ' <input type="number" id="searchHours_Input-a" name="searchHours_Input-a" class="form-control" > ' +
        ' </div> ' +
        ' <div class="labels"> ' +
        ' <label for="campo5">Minuti Da:</label> ' +
        ' <label for="campo6">Minuti A:</label> ' +
        ' </div> ' +
        ' <div class="inputs"> ' +
        ' <input type="number" id="searchMinutes_Input-da" name="searchMinutes_Input-da" class="form-control" > ' +
        ' <p>&nbsp;&nbsp;</p> ' +
        ' <input type="number" id="searchMinutes_Input-a" name="searchMinutes_Input-a" class="form-control" > ' +
        ' </div> ' +
        ' </div> ' +
        ' </form> ';

    var searchCommonField = '<div class="div-body-dialog-bootbox" style="text-align: center;">  ' +
        '  <div class="div-body-dialog-bootbox" style="text-align: center;"> ' +
        ' <p id="text" style="font-weight: bold;">Range Singolo</p> ' +
        ' <div class="bootbox-boolean-sticky"> ' +
        '</div>' +
        ' </div>' +
        '</br> ' + checkbox + Form1 + Form2;

   
       
}

 
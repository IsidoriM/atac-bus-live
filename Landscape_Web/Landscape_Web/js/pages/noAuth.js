


$(document).ready(function () {
    
    console.log(99)

    // Settaggio observable-List
    $(document).ajaxStop(function () {
        $(this).unbind("ajaxStop");
 
    });
 
});

var deviceID = getParam("devID");

var timer_ext;
$(document).ready(function () {
    startLiteStreaming(deviceID);  
	timer_ext=setInterval(timer_ext_f, 500);
})

function timer_ext_f(){
	var img = $("[name = 'divCamView']:eq(" + 0 + ")");
	if (img.outerHeight() > 50) {
		$("[name = 'divCamWindow']").css( "maxWidth",'85%');
		clearInterval(timer_ext);
	}
}
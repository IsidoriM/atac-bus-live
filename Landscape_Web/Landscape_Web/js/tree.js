
var divTreeMoveFactor = 1.5;
var treeIsExpandEvent = false;
var slideTime = 200;

function updateULTree() {

    $('.tree li').each(function () {
        if ($(this).children('ul').length > 0) {
            $(this).addClass('parent');
        }
    });

    $('.tree li').click(function (e) {
        treeIsExpandEvent = false;
    });

    $('.tree li.parent > a').click(function (e) {

        e.stopPropagation();

        if (e.offsetX > e.target.offsetLeft) {
            treeIsExpandEvent = false;
            return;
        }

        treeIsExpandEvent = true;
        $(this).parent().toggleClass('active');
        $(this).parent().children('ul').slideToggle(slideTime);
    });

    $('.tree li > a').on('mouseenter', function (e) {

        var offset = $(this).offset();
        var x = e.pageX - offset.left | 0;

        if (x < 3)
            return;

        active = $(this).parent()[0].className;
        nodeLevel = $(this).parents('ul').length - 1;

        divTreeMarginLeft = -divTreeMoveFactor * nodeLevel;

        $('#divTree').css('margin-left', divTreeMarginLeft + 'vw');
    });

    $('#all').click(function () {
        $('.tree li').each(function () {
            $(this).toggleClass('active');
            $(this).children('ul').slideToggle(slideTime);
        });
    });
}

var buildTreeData = function (_data, _name, _id, _parentID) {

    var source = [];
    var items = [];

    for (i = 0; i < _data.length; i++) {
        var item = _data[i];
        var label = item[_name];
        var parentid = item[_parentID];
        var id = item[_id];

        if (item.DeviceShowTree && items[parentid]) {
            var item = { parentid: parentid, label: label, item: item };
            if (!items[parentid].items) {
                items[parentid].items = [];
            }
            items[parentid].items[items[parentid].items.length] = item;
            items[id] = item;
        }
        else {
            items[id] = { parentid: parentid, label: label, item: item };
            source[id] = items[id];
        }
    }

    var sorted = source.sort(function (a, b) {
        var textA = a.label.toUpperCase();
        var textB = b.label.toUpperCase();
        return (textA < textB) ? -1 : (textA > textB) ? 1 : 0;
    });

    return sorted;
}
var scTemplate = null;
var configViewModel = null;

function createEditor() {

    var oldContent = "";
    var templates = null;

    if (scTemplate)
        scTemplate.destroy();

    scTemplate = $("#txtTemplate").sceditor({
        plugins: "bbcode"
    }).sceditor('instance');
}

function getCaret(el) {
    if (el.selectionStart) {
        return el.selectionStart;
    } else if (document.selection) {
        el.focus();

        var r = document.selection.createRange();
        if (r == null) {
            return 0;
        }

        var re = el.createTextRange(),
            rc = re.duplicate();
        re.moveToBookmark(r.getBookmark());
        rc.setEndPoint('EndToStart', re);

        return rc.text.length;
    }
    return 0;
}

function configUpdated(result) {
    if (result > 0) {
        _api("GetInt", "Notifier", "UpdateConfig", "");
        $.alert(msgDataUpdated, { type: 'success' });
    }
    else {
        $.alert(msgDataUpdateError);
    }
}

function saveTemplate() {
    var config = { ConfigID: configViewModel.selectedTemplate() };

    if (configViewModel.selectedTemplateType() == 1) {
        var t = templates.filter(function (x) { return x.ConfigID == config.ConfigID })[0];
        config.ConfigValue1 = scTemplate.getBody().html();
        config.ConfigValue2 = t.ConfigValue2;
        config.ConfigValue3 = $("#txtSubject")[0].value
        t.ConfigValue1 = config.ConfigValue1;
        t.ConfigValue3 = config.ConfigValue3;
    }
    else if (configViewModel.selectedTemplateType() == 3) { // telegram
        var t = templates.filter(function (x) { return x.ConfigID == config.ConfigID })[0];
        config.ConfigValue1 = t.ConfigValue1;
        config.ConfigValue2 = t.ConfigValue2;
        config.ConfigValue3 = t.ConfigValue3;
        config.ConfigValue4 = scTemplate.getBody().html();
        t.ConfigValue4 = config.ConfigValue4;
    }
    else {
        var t = templates.filter(function (x) { return x.ConfigID == config.ConfigID })[0];
        config.ConfigValue1 = t.ConfigValue1;
        config.ConfigValue2 = scTemplate.getBody().html();
        config.ConfigValue3 = t.ConfigValue3
        t.ConfigValue2 = config.ConfigValue2;
    }

    ko.mapping.fromJS(templates, {}, configViewModel.Templates);

    _api("GetIntObj", "Config", "ConfigUpd", config, configUpdated);
}

function btnOnSave() {
    var msg = "", item;

    if (scTemplate.getBody().text().length < 10) {
        msg = "§§MSG/SELECT_TEXT"; item = $("#txtTemplate")[0];
    }
    else if (scTemplate.getBody().html().length > 4096) {
        msg = "§§MSG/TEXT_LONG"; item = $("#txtTemplate")[0];
    }
    else if (configViewModel.selectedTemplateType() == 1 && $("#txtSubject")[0].value == "") {
        msg = "§§MSG/SELECT_OBJ"; item = $("#txtSubject")[0];
    }
    else if (configViewModel.selectedTemplateType() == 1 && $("#txtSubject")[0].value.length > 255) {
        msg = "§§MSG/OBJ_LONG"; item = $("#txtSubject")[0];
    }

    if (msg != "")
        bootbox.alert(msg, function (result) { setTimeout(function () { item.focus() }, 100); });
    else
        saveTemplate();
}

function onDataGet(result) {
    result = result.filter(function (x) { return (x.ConfigID >= ticketOpenTemplConfigID && x.ConfigID <= procAlarmTemplConfigID) || x.ConfigID == userChangePwdRequired || x.ConfigID == badgeAssignedConfigID });
    ko.mapping.fromJS(result, {}, configViewModel.Templates);
    templates = result;
}

function getData() {
    _api("GetList", "Config", "ConfigGet", "0/0/0", onDataGet);
}

function ConfigViewModel() {
    var self = this;
    self.Templates = ko.observableArray();
    self.TemplateTypes = ko.observableArray([{ TemplTypeID: 1, TemplTypeName: 'Email' },
                                             { TemplTypeID: 2, TemplTypeName: 'SMS' },
                                             { TemplTypeID: 3, TemplTypeName: 'Telegram' }]);
    self.selectedTemplate = ko.observable();
    self.selectedTemplateType = ko.observable();

    self.isTicketTemplate = ko.computed(function () {
        if (!self.selectedTemplate() || !self.selectedTemplateType()) {
            return null;
        }

        switch (self.selectedTemplate()) {
            case ticketOpenTemplConfigID: return true; break;
            case ticketAssignTemplConfigID: return true; break;
            case ticketWorkTemplConfigID: return true; break;
            case ticketRejectTemplConfigID: return true; break;
            case ticketCloseTemplConfigID: return true; break;
            case procEditTemplConfigID: return false; break;
            case procDoneTemplConfigID: return false; break;
            default: null;
        }

    }, this);

    self.templateHelp = ko.computed(function () {
        if (!self.selectedTemplate() || !self.selectedTemplateType()) {
            return null;
        }
        if (self.isTicketTemplate())
            return ticketTemplLabels;
        else if (self.selectedTemplate() == userChangePwdRequired)
            return userChangePwdLabels;
        else
            return procedureTemplLabels;

    }, this);

    self.templateSubject = ko.computed(function () {
        if (!self.selectedTemplate() || !self.selectedTemplateType()) {
            return null;
        }

        text = self.Templates().filter(function (x) {
            return x.ConfigID() == self.selectedTemplate();
        })[0].ConfigValue3();

        return text;

    }, this);

    self.templateText = ko.computed(function () {
        if (!self.selectedTemplate() || !self.selectedTemplateType()) {
            $("#btnSave")[0].className = "formButtonDisabled";
            if (scTemplate) scTemplate.val("", false);
            return null;
        }

        $("#btnSave")[0].className = "formButton";

        text = self.Templates().filter(function (x) {
            return x.ConfigID() == self.selectedTemplate();
        })[0];

        if (self.selectedTemplateType() == 1)
            scTemplate.val(text.ConfigValue1(), false);
        else if (self.selectedTemplateType() == 3)
            scTemplate.val(text.ConfigValue4(), false);
        else
            scTemplate.val(text.ConfigValue2(), false);

    }, this);

    return self;
}

$(document).ready(function () {
    configViewModel = new ConfigViewModel();
    ko.applyBindings(configViewModel, $("#tblConfigNoticeTempl")[0]);
    getData();
    createEditor();
});
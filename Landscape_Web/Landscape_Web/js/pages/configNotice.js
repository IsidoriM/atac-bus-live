var configs = null;
var configViewModel = null;
var configToUpdate = 0;
var configUpdated = 0;

function setDefaultFocus() {
    setTimeout(function () { $("#txtSMTPServer")[0].focus() }, 100);
}

function itemUpd(result) {
    if (result > 0)
        configUpdated++;
}

function updateItem(configID, value1, value2) {
    _api("GetIntObj", "Config", "ConfigUpd",{
        ConfigID: configID,
        ConfigValue1: value1,
        ConfigValue2: value2
    }, itemUpd);

    configToUpdate++;
}

function chkValue(value) {
    return value ? '1' : '';
}

function updateConfig() {

    configUpdated = 0;
    configToUpdate = 0;
    updateItem(SMTPServerConfigID, configViewModel.SMTPServer(), null);
    updateItem(SMTPUsernameConfigID, configViewModel.SMTPUsername(), null);
    updateItem(SMTPPasswordConfigID, configViewModel.SMTPPassword(), null);
    updateItem(SMTPAddressConfigID, configViewModel.SMTPAddress(), null);
    updateItem(SMTPPortConfigID, configViewModel.SMTPPort(), null);
    updateItem(SMTPSSLConfigID, chkValue(configViewModel.SMTPSSL()), null);
    updateItem(smsNumberConfigID, configViewModel.smsNumber(), null);
    updateItem(smsPwdConfigID, configViewModel.smsPwd(), null);

    updateItem(ownerTicketOpenConfigID, chkValue(configViewModel.ownerTicketOpenEmail()),
                                            chkValue(configViewModel.ownerTicketOpenWA()), null);

    updateItem(ownerTicketAssignConfigID, chkValue(configViewModel.ownerTicketAssignEmail()),
                                            chkValue(configViewModel.ownerTicketAssignWA()), null);

    updateItem(ownerTicketWorkConfigID, chkValue(configViewModel.ownerTicketWorkEmail()),
                                            chkValue(configViewModel.ownerTicketWorkWA()), null);

    updateItem(ownerTicketRejectConfigID, chkValue(configViewModel.ownerTicketRejectEmail()),
                                            chkValue(configViewModel.ownerTicketRejectWA()), null);

    updateItem(ownerTicketCloseConfigID, chkValue(configViewModel.ownerTicketCloseEmail()),
                                            chkValue(configViewModel.ownerTicketCloseWA()), null);

    updateItem(ownerProcEditConfigID, chkValue(configViewModel.ownerProcEditEmail()),
                                            chkValue(configViewModel.ownerProcEditWA()), null);

    updateItem(ownerProcDoneConfigID, chkValue(configViewModel.ownerProcDoneEmail()),
                                            chkValue(configViewModel.ownerProcDoneWA()), null);

    updateItem(assignTicketOpenConfigID, chkValue(configViewModel.assignTicketOpenEmail()),
                                            chkValue(configViewModel.assignTicketOpenWA()), null);

    updateItem(assignTicketAssignConfigID, chkValue(configViewModel.assignTicketAssignEmail()),
                                            chkValue(configViewModel.assignTicketAssignWA()), null);

    updateItem(assignTicketWorkConfigID, chkValue(configViewModel.assignTicketWorkEmail()),
                                            chkValue(configViewModel.assignTicketWorkWA()), null);

    updateItem(assignTicketRejectConfigID, chkValue(configViewModel.assignTicketRejectEmail()),
                                            chkValue(configViewModel.assignTicketRejectWA()), null);

    updateItem(assignTicketCloseConfigID, chkValue(configViewModel.assignTicketCloseEmail()),
                                            chkValue(configViewModel.assignTicketCloseWA()), null);

    updateItem(assignProcEditConfigID, chkValue(configViewModel.assignProcEditEmail()),
                                            chkValue(configViewModel.assignProcEditWA()), null);

    updateItem(assignProcDoneConfigID, chkValue(configViewModel.assignProcDoneEmail()),
                                            chkValue(configViewModel.assignProcDoneWA()), null);

    updateItem(operTicketOpenConfigID, chkValue(configViewModel.operTicketOpenEmail()),
                                            chkValue(configViewModel.operTicketOpenWA()), null);

    updateItem(operTicketAssignConfigID, chkValue(configViewModel.operTicketAssignEmail()),
                                            chkValue(configViewModel.operTicketAssignWA()), null);

    updateItem(operTicketWorkConfigID, chkValue(configViewModel.operTicketWorkEmail()),
                                            chkValue(configViewModel.operTicketWorkWA()), null);

    updateItem(operTicketRejectConfigID, chkValue(configViewModel.operTicketRejectEmail()),
                                            chkValue(configViewModel.operTicketRejectWA()), null);

    updateItem(operTicketCloseConfigID, chkValue(configViewModel.operTicketCloseEmail()),
                                            chkValue(configViewModel.operTicketCloseWA()), null);

    updateItem(operProcEditConfigID, chkValue(configViewModel.operProcEditEmail()),
                                            chkValue(configViewModel.operProcEditWA()), null);

    updateItem(operProcDoneConfigID, chkValue(configViewModel.operProcDoneEmail()),
                                            chkValue(configViewModel.operProcDoneWA()), null);

    $(document).ajaxStop(function () {
        $(this).unbind("ajaxStop");

        if (configUpdated = configToUpdate) {
            $.alert(msgDataUpdated, { type: 'success' });
            _api("GetInt", "Notifier", "UpdateConfig", "");
        }
        else
            $.alert(msgDataUpdateError);
    });
}

function btnOnSave() {
    var msg = "", item;

    if ($("#txtSMTPServer")[0].value == "") {
        msg = "§§MSG/SELECT_SMTP"; item = $("#txtSMTPServer")[0];
    }
    else if ($("#txtSMTPPort")[0].value == "") {
        msg = "§§MSG/SELECT_SMTP_PORT"; item = $("#txtSMTPPort")[0];
    }
    else if ($("#txtSMTPAddress")[0].value == "") {
        msg = "§§MSG/SELECT_MAIL"; item = $("#txtSMTPAddress")[0];
    }
    else if ($("#txtSMTPUsername")[0].value == "") {
        msg = "§§MSG/SELECT_USER"; item = $("#txtSMTPUsername")[0];
    }
    else if ($("#txtSMTPPassword")[0].value == "") {
        msg = "§§MSG/SELECT_PASS"; item = $("#txtSMTPPassword")[0];
    }

    if (msg != "")
        bootbox.alert(msg, function (result) { setTimeout(function () { item.focus() }, 100); });
    else
        updateConfig();
}

function onDataGet(result) {
    configs = result;

    $.each(configs, function (i, val) {

        switch (configs[i].ConfigID) {
            case SMTPServerConfigID:
                ko.mapping.fromJS(configs[i].ConfigValue1, {}, configViewModel.SMTPServer);
                break;
            case SMTPUsernameConfigID:
                ko.mapping.fromJS(configs[i].ConfigValue1, {}, configViewModel.SMTPUsername);
                break;
            case SMTPPasswordConfigID:
                ko.mapping.fromJS(configs[i].ConfigValue1, {}, configViewModel.SMTPPassword);
                break;
            case SMTPAddressConfigID:
                ko.mapping.fromJS(configs[i].ConfigValue1, {}, configViewModel.SMTPAddress);
                break;
            case SMTPPortConfigID:
                ko.mapping.fromJS(configs[i].ConfigValue1, {}, configViewModel.SMTPPort);
                break;
            case SMTPSSLConfigID:
                ko.mapping.fromJS(configs[i].ConfigValue1, {}, configViewModel.SMTPSSL);
                break;
            case smsNumberConfigID:
                ko.mapping.fromJS(configs[i].ConfigValue1, {}, configViewModel.smsNumber);
                break;
            case smsPwdConfigID:
                ko.mapping.fromJS(configs[i].ConfigValue1, {}, configViewModel.smsPwd);
                break;

            case ownerTicketOpenConfigID:
                ko.mapping.fromJS(configs[i].ConfigValue1, {}, configViewModel.ownerTicketOpenEmail);
                ko.mapping.fromJS(configs[i].ConfigValue2, {}, configViewModel.ownerTicketOpenWA);
                break;
            case ownerTicketAssignConfigID:
                ko.mapping.fromJS(configs[i].ConfigValue1, {}, configViewModel.ownerTicketAssignEmail);
                ko.mapping.fromJS(configs[i].ConfigValue2, {}, configViewModel.ownerTicketAssignWA);
                break;
            case ownerTicketWorkConfigID:
                ko.mapping.fromJS(configs[i].ConfigValue1, {}, configViewModel.ownerTicketWorkEmail);
                ko.mapping.fromJS(configs[i].ConfigValue2, {}, configViewModel.ownerTicketWorkWA);
                break;
            case ownerTicketRejectConfigID:
                ko.mapping.fromJS(configs[i].ConfigValue1, {}, configViewModel.ownerTicketRejectEmail);
                ko.mapping.fromJS(configs[i].ConfigValue2, {}, configViewModel.ownerTicketRejectWA);
                break;
            case ownerTicketCloseConfigID:
                ko.mapping.fromJS(configs[i].ConfigValue1, {}, configViewModel.ownerTicketCloseEmail);
                ko.mapping.fromJS(configs[i].ConfigValue2, {}, configViewModel.ownerTicketCloseWA);
                break;
            case ownerProcEditConfigID:
                ko.mapping.fromJS(configs[i].ConfigValue1, {}, configViewModel.ownerProcEditEmail);
                ko.mapping.fromJS(configs[i].ConfigValue2, {}, configViewModel.ownerProcEditWA);
                break;
            case ownerProcDoneConfigID:
                ko.mapping.fromJS(configs[i].ConfigValue1, {}, configViewModel.ownerProcDoneEmail);
                ko.mapping.fromJS(configs[i].ConfigValue2, {}, configViewModel.ownerProcDoneWA);
                break;

            case assignTicketOpenConfigID:
                ko.mapping.fromJS(configs[i].ConfigValue1, {}, configViewModel.assignTicketOpenEmail);
                ko.mapping.fromJS(configs[i].ConfigValue2, {}, configViewModel.assignTicketOpenWA);
                break;
            case assignTicketAssignConfigID:
                ko.mapping.fromJS(configs[i].ConfigValue1, {}, configViewModel.assignTicketAssignEmail);
                ko.mapping.fromJS(configs[i].ConfigValue2, {}, configViewModel.assignTicketAssignWA);
                break;
            case assignTicketWorkConfigID:
                ko.mapping.fromJS(configs[i].ConfigValue1, {}, configViewModel.assignTicketWorkEmail);
                ko.mapping.fromJS(configs[i].ConfigValue2, {}, configViewModel.assignTicketWorkWA);
                break;
            case assignTicketRejectConfigID:
                ko.mapping.fromJS(configs[i].ConfigValue1, {}, configViewModel.assignTicketRejectEmail);
                ko.mapping.fromJS(configs[i].ConfigValue2, {}, configViewModel.assignTicketRejectWA);
                break;
            case assignTicketCloseConfigID:
                ko.mapping.fromJS(configs[i].ConfigValue1, {}, configViewModel.assignTicketCloseEmail);
                ko.mapping.fromJS(configs[i].ConfigValue2, {}, configViewModel.assignTicketCloseWA);
                break;
            case assignProcEditConfigID:
                ko.mapping.fromJS(configs[i].ConfigValue1, {}, configViewModel.assignProcEditEmail);
                ko.mapping.fromJS(configs[i].ConfigValue2, {}, configViewModel.assignProcEditWA);
                break;
            case assignProcDoneConfigID:
                ko.mapping.fromJS(configs[i].ConfigValue1, {}, configViewModel.assignProcDoneEmail);
                ko.mapping.fromJS(configs[i].ConfigValue2, {}, configViewModel.assignProcDoneWA);
                break;

            case operTicketOpenConfigID:
                ko.mapping.fromJS(configs[i].ConfigValue1, {}, configViewModel.operTicketOpenEmail);
                ko.mapping.fromJS(configs[i].ConfigValue2, {}, configViewModel.operTicketOpenWA);
                break;
            case operTicketAssignConfigID:
                ko.mapping.fromJS(configs[i].ConfigValue1, {}, configViewModel.operTicketAssignEmail);
                ko.mapping.fromJS(configs[i].ConfigValue2, {}, configViewModel.operTicketAssignWA);
                break;
            case operTicketWorkConfigID:
                ko.mapping.fromJS(configs[i].ConfigValue1, {}, configViewModel.operTicketWorkEmail);
                ko.mapping.fromJS(configs[i].ConfigValue2, {}, configViewModel.operTicketWorkWA);
                break;
            case operTicketRejectConfigID:
                ko.mapping.fromJS(configs[i].ConfigValue1, {}, configViewModel.operTicketRejectEmail);
                ko.mapping.fromJS(configs[i].ConfigValue2, {}, configViewModel.operTicketRejectWA);
                break;
            case operTicketCloseConfigID:
                ko.mapping.fromJS(configs[i].ConfigValue1, {}, configViewModel.operTicketCloseEmail);
                ko.mapping.fromJS(configs[i].ConfigValue2, {}, configViewModel.operTicketCloseWA);
                break;
            case operProcEditConfigID:
                ko.mapping.fromJS(configs[i].ConfigValue1, {}, configViewModel.operProcEditEmail);
                ko.mapping.fromJS(configs[i].ConfigValue2, {}, configViewModel.operProcEditWA);
                break;
            case operProcDoneConfigID:
                ko.mapping.fromJS(configs[i].ConfigValue1, {}, configViewModel.operProcDoneEmail);
                ko.mapping.fromJS(configs[i].ConfigValue2, {}, configViewModel.operProcDoneWA);
                break;
        }
    });
}

function getData() {
    _api("GetList", "Config", "ConfigGet", "0/0/0", onDataGet);
}

function ConfigViewModel() {
    var self = this;

    self.SMTPServer = ko.observable();
    self.SMTPUsername = ko.observable();
    self.SMTPPassword = ko.observable();
    self.SMTPAddress = ko.observable();
    self.SMTPPort = ko.observable();
    self.SMTPSSL = ko.observable();
    self.smsNumber = ko.observable();
    self.smsPwd = ko.observable();

    self.ownerTicketOpenEmail = ko.observable();
    self.ownerTicketOpenWA = ko.observable();
    self.ownerTicketAssignEmail = ko.observable();
    self.ownerTicketAssignWA = ko.observable();
    self.ownerTicketWorkEmail = ko.observable();
    self.ownerTicketWorkWA = ko.observable();
    self.ownerTicketRejectEmail = ko.observable();
    self.ownerTicketRejectWA = ko.observable();
    self.ownerTicketCloseEmail = ko.observable();
    self.ownerTicketCloseWA = ko.observable();
    self.ownerProcEditEmail = ko.observable();
    self.ownerProcEditWA = ko.observable();
    self.ownerProcDoneEmail = ko.observable();
    self.ownerProcDoneWA = ko.observable();

    self.assignTicketOpenEmail = ko.observable();
    self.assignTicketOpenWA = ko.observable();
    self.assignTicketAssignEmail = ko.observable();
    self.assignTicketAssignWA = ko.observable();
    self.assignTicketWorkEmail = ko.observable();
    self.assignTicketWorkWA = ko.observable();
    self.assignTicketRejectEmail = ko.observable();
    self.assignTicketRejectWA = ko.observable();
    self.assignTicketCloseEmail = ko.observable();
    self.assignTicketCloseWA = ko.observable();
    self.assignProcEditEmail = ko.observable();
    self.assignProcEditWA = ko.observable();
    self.assignProcDoneEmail = ko.observable();
    self.assignProcDoneWA = ko.observable();

    self.operTicketOpenEmail = ko.observable();
    self.operTicketOpenWA = ko.observable();
    self.operTicketAssignEmail = ko.observable();
    self.operTicketAssignWA = ko.observable();
    self.operTicketWorkEmail = ko.observable();
    self.operTicketWorkWA = ko.observable();
    self.operTicketRejectEmail = ko.observable();
    self.operTicketRejectWA = ko.observable();
    self.operTicketCloseEmail = ko.observable();
    self.operTicketCloseWA = ko.observable();
    self.operProcEditEmail = ko.observable();
    self.operProcEditWA = ko.observable();
    self.operProcDoneEmail = ko.observable();
    self.operProcDoneWA = ko.observable();

    return self;
}

$(document).ready(function () {

    configViewModel = new ConfigViewModel();
    var viewModel = {
        config: configViewModel
    };

    ko.applyBindings(viewModel);
    getData();
    setDefaultFocus();
});
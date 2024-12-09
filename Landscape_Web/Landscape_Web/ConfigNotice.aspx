<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="ConfigNotice.aspx.cs" Inherits="Landscape.Web.ConfigNotice" %>
<%@ Register Src="~/controls/NavMenu.ascx" TagPrefix="uc1" TagName="NavMenu" %>

<asp:Content ID="Content1" ContentPlaceHolderID="LeftPanel" runat="server">
    <section id="sidebar-menu" class="sidebar">
        <!-- Sidebar user panel -->
        <!-- Logo -->
        <a href="./" class="logo">
            <!-- mini logo for sidebar mini 50x50 pixels -->
            <span class="logo-mini"></span>
            <!-- logo for regular state and mobile devices -->
            <span class="logo-lg"></span>
            <img src="img/LandscapeLogo.png"  />
        </a>

        <ul id="tblLeft" class="sidebar-menu" data-widget="tree">
                
        </ul>
    </section>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="Content" runat="server">

    <table border="0" style="top:0; position:relative; width:100%; height:100%;" data-bind="with: config">
        <tr style="text-align:center; height:1%">
            <td class="LabelBig" colspan="3" style="text-align:center;">§§TBL/TITLE</td>
        </tr>
        <tr>
            <td colspan="1" style="vertical-align:top">
                <table style="border-spacing:0.5vw; border-collapse:separate; margin-left:auto; margin-right:auto;">
                    <tr>
                        <td colspan="2" style="font-size:1.7vw">§§TBL/MAIL&nbsp;<img src="img/email.png" style="height:2vw"/></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/SMTP</td>
                        <td>
                            <input id="txtSMTPServer" class="formInput" style="width:13vw" type="text" data-bind="value: SMTPServer" />
                        </td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/SMTP_PORT</td>
                        <td>
                            <input id="txtSMTPPort" class="formInput" style="width:13vw" type="text" data-bind="value: SMTPPort" />
                        </td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/SSL</td>
                        <td>
                            <input id="txtSMTPSSL" class="formCheckbox" type="checkbox" data-bind="checked: SMTPSSL"/>
                        </td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/MAIL</td>
                        <td>
                            <input id="txtSMTPAddress" class="formInput" style="width:13vw" type="text" data-bind="value: SMTPAddress" />
                        </td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/USER</td>
                        <td>
                            <input id="txtSMTPUsername" class="formInput" style="width:13vw" type="text" data-bind="value: SMTPUsername" />
                        </td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/PASS</td>
                        <td>
                            <input id="txtSMTPPassword" class="formInput" style="width:13vw" type="password" data-bind="value: SMTPPassword" />
                        </td>
                    </tr>
                </table>
            </td>
            <td colspan="2" style="vertical-align:top">
                <table style="border-spacing:0.5vw; border-collapse:separate;">
                    <tr>
                        <td colspan="2" style="font-size:1.7vw">SMS&nbsp;<img src="img/sms.png" style="height:2vw"/></td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/PHONE</td>
                        <td>
                            <input id="txtsmsNumber" class="formInput" style="width:13vw" type="text" data-bind="value: smsNumber" />
                        </td>
                    </tr>
                    <tr>
                        <td class="formLabel">§§TBL/PHONE_PASS</td>
                        <td>
                            <input id="txtsmsPwd" class="formInput" style="width:13vw" type="password" data-bind="value: smsPwd" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td style="vertical-align:top">
                <table border="0" style="border-spacing:0.5vw; border-collapse:separate; margin-left:auto; margin-right:auto;" class="formLabel" >
                    <tr>
                        <td colspan="3" style="font-size:1.4vw">§§TBL_ACTIONS/OWNER_TITLE</td>
                    </tr>
                    <tr>
                        <td>§§TBL_ACTIONS/OPEN&nbsp;</td>
                        <td><img src="img/email.png" style="height:1.5vw"/>&nbsp;<input id="chkOwnerTicketOpenEmail" class="formCheckbox" type="checkbox" data-bind="checked: ownerTicketOpenEmail"/>&nbsp;&nbsp;</td>
                        <td><img src="img/sms.png" style="height:1.4vw"/>&nbsp;<input id="chkOwnerTicketOpenWA" class="formCheckbox" type="checkbox" data-bind="checked: ownerTicketOpenWA"/></td>
                    </tr>
                    <tr>
                        <td>§§TBL_ACTIONS/ASSIGN&nbsp;</td>
                        <td><img src="img/email.png" style="height:1.5vw"/>&nbsp;<input id="chkOwnerTicketAssignEmail" class="formCheckbox" type="checkbox" data-bind="checked: ownerTicketAssignEmail"/>&nbsp;&nbsp;&nbsp;</td>
                        <td><img src="img/sms.png" style="height:1.4vw"/>&nbsp;<input id="chkOwnerTicketAssignWA" class="formCheckbox" type="checkbox" data-bind="checked: ownerTicketAssignWA"/></td>
                    </tr>
                    <tr>
                        <td>§§TBL_ACTIONS/WORK&nbsp;</td>
                        <td><img src="img/email.png" style="height:1.5vw"/>&nbsp;<input id="chkOwnerTicketWorkEmail" class="formCheckbox" type="checkbox" data-bind="checked: ownerTicketWorkEmail"/>&nbsp;&nbsp;&nbsp;</td>
                        <td><img src="img/sms.png" style="height:1.4vw"/>&nbsp;<input id="chkOwnerTicketWorkWA" class="formCheckbox" type="checkbox" data-bind="checked: ownerTicketWorkWA"/></td>
                    </tr>
                    <tr>
                        <td>§§TBL_ACTIONS/REJECT&nbsp;</td>
                        <td><img src="img/email.png" style="height:1.5vw"/>&nbsp;<input id="chkOwnerTicketRejectEmail" class="formCheckbox" type="checkbox" data-bind="checked: ownerTicketRejectEmail"/>&nbsp;&nbsp;&nbsp;</td>
                        <td><img src="img/sms.png" style="height:1.4vw"/>&nbsp;<input id="chkOwnerTicketRejectWA" class="formCheckbox" type="checkbox" data-bind="checked: ownerTicketRejectWA"/></td>
                    </tr>
                    <tr>
                        <td>§§TBL_ACTIONS/CLOSE&nbsp;</td>
                        <td><img src="img/email.png" style="height:1.5vw"/>&nbsp;<input id="chkOwnerTicketCloseEmail" class="formCheckbox" type="checkbox" data-bind="checked: ownerTicketCloseEmail"/>&nbsp;&nbsp;&nbsp;</td>
                        <td><img src="img/sms.png" style="height:1.4vw"/>&nbsp;<input id="chkOwnerTicketCloseWA" class="formCheckbox" type="checkbox" data-bind="checked: ownerTicketCloseWA"/></td>
                    </tr>
                    <tr>
                        <td>§§TBL_ACTIONS/PROC_EDIT&nbsp;</td>
                        <td><img src="img/email.png" style="height:1.5vw"/>&nbsp;<input id="chkOwnerProcEditEmail" class="formCheckbox" type="checkbox" data-bind="checked: ownerProcEditEmail"/>&nbsp;&nbsp;&nbsp;</td>
                        <td><img src="img/sms.png" style="height:1.4vw"/>&nbsp;<input id="chkOwnerProcEditWA" class="formCheckbox" type="checkbox" data-bind="checked: ownerProcEditWA"/></td>
                    </tr>
                    <tr>
                        <td>§§TBL_ACTIONS/PROC_DONE&nbsp;</td>
                        <td><img src="img/email.png" style="height:1.5vw"/>&nbsp;<input id="chkOwnerProcDoneEmail" class="formCheckbox" type="checkbox" data-bind="checked: ownerProcDoneEmail"/>&nbsp;&nbsp;&nbsp;</td>
                        <td><img src="img/sms.png" style="height:1.4vw"/>&nbsp;<input id="chkOwnerProcDoneWA" class="formCheckbox" type="checkbox" data-bind="checked: ownerProcDoneWA"/></td>
                    </tr>
                </table>
            </td>
            <td style="vertical-align:top">
                <table border="0" style="border-spacing:0.5vw; border-collapse:separate; margin-left:auto; margin-right:auto" class="formLabel" >
                    <tr>
                        <td colspan="3" style="font-size:1.4vw">§§TBL_ACTIONS/ASSIGN_TITLE</td>
                    </tr>
                    <tr>
                        <td>§§TBL_ACTIONS/OPEN&nbsp;</td>
                        <td><img src="img/email.png" style="height:1.5vw"/>&nbsp;<input id="chkAssignTicketOpenEmail" class="formCheckbox" type="checkbox" data-bind="checked: assignTicketOpenEmail"/>&nbsp;&nbsp;</td>
                        <td><img src="img/sms.png" style="height:1.4vw"/>&nbsp;<input id="chkAssignTicketOpenWA" class="formCheckbox" type="checkbox" data-bind="checked: assignTicketOpenWA"/></td>
                    </tr>
                    <tr>
                        <td>§§TBL_ACTIONS/ASSIGN&nbsp;</td>
                        <td><img src="img/email.png" style="height:1.5vw"/>&nbsp;<input id="chkAssignTicketAssignEmail" class="formCheckbox" type="checkbox" data-bind="checked: assignTicketAssignEmail"/>&nbsp;&nbsp;&nbsp;</td>
                        <td><img src="img/sms.png" style="height:1.4vw"/>&nbsp;<input id="chkAssignTicketAssignWA" class="formCheckbox" type="checkbox" data-bind="checked: assignTicketAssignWA"/></td>
                    </tr>
                    <tr>
                        <td>§§TBL_ACTIONS/WORK&nbsp;</td>
                        <td><img src="img/email.png" style="height:1.5vw"/>&nbsp;<input id="chkAssignTicketWorkEmail" class="formCheckbox" type="checkbox" data-bind="checked: assignTicketWorkEmail"/>&nbsp;&nbsp;&nbsp;</td>
                        <td><img src="img/sms.png" style="height:1.4vw"/>&nbsp;<input id="chkAssignTicketWorkWA" class="formCheckbox" type="checkbox" data-bind="checked: assignTicketWorkWA"/></td>
                    </tr>
                    <tr>
                        <td>§§TBL_ACTIONS/REJECT&nbsp;</td>
                        <td><img src="img/email.png" style="height:1.5vw"/>&nbsp;<input id="chkAssignTicketRejectEmail" class="formCheckbox" type="checkbox" data-bind="checked: assignTicketRejectEmail"/>&nbsp;&nbsp;&nbsp;</td>
                        <td><img src="img/sms.png" style="height:1.4vw"/>&nbsp;<input id="chkAssignTicketRejectWA" class="formCheckbox" type="checkbox" data-bind="checked: assignTicketRejectWA"/></td>
                    </tr>
                    <tr>
                        <td>§§TBL_ACTIONS/CLOSE&nbsp;</td>
                        <td><img src="img/email.png" style="height:1.5vw"/>&nbsp;<input id="chkAssignTicketCloseEmail" class="formCheckbox" type="checkbox" data-bind="checked: assignTicketCloseEmail"/>&nbsp;&nbsp;&nbsp;</td>
                        <td><img src="img/sms.png" style="height:1.4vw"/>&nbsp;<input id="chkAssignTicketCloseWA" class="formCheckbox" type="checkbox" data-bind="checked: assignTicketCloseWA"/></td>
                    </tr>
                    <tr>
                        <td>§§TBL_ACTIONS/PROC_EDIT&nbsp;</td>
                        <td><img src="img/email.png" style="height:1.5vw"/>&nbsp;<input id="chkAssignProcEditEmail" class="formCheckbox" type="checkbox" data-bind="checked: assignProcEditEmail"/>&nbsp;&nbsp;&nbsp;</td>
                        <td><img src="img/sms.png" style="height:1.4vw"/>&nbsp;<input id="chkAssignProcEditWA" class="formCheckbox" type="checkbox" data-bind="checked: assignProcEditWA"/></td>
                    </tr>
                    <tr>
                        <td>§§TBL_ACTIONS/PROC_DONE&nbsp;</td>
                        <td><img src="img/email.png" style="height:1.5vw"/>&nbsp;<input id="chkAssignProcDoneEmail" class="formCheckbox" type="checkbox" data-bind="checked: assignProcDoneEmail"/>&nbsp;&nbsp;&nbsp;</td>
                        <td><img src="img/sms.png" style="height:1.4vw"/>&nbsp;<input id="chkAssignProcDoneWA" class="formCheckbox" type="checkbox" data-bind="checked: assignProcDoneWA"/></td>
                    </tr>
                </table>
            </td>
            <td style="vertical-align:top">
                <table border="0" style="border-spacing:0.5vw; border-collapse:separate; margin-left:auto; margin-right:auto" class="formLabel" >
                    <tr>
                        <td colspan="3" style="font-size:1.4vw">§§TBL_ACTIONS/OPER_TITLE</td>
                    </tr>
                    <tr>
                        <td>§§TBL_ACTIONS/OPEN&nbsp;</td>
                        <td><img src="img/email.png" style="height:1.5vw"/>&nbsp;<input id="chkOperTicketOpenEmail" class="formCheckbox" type="checkbox" data-bind="checked: operTicketOpenEmail"/>&nbsp;&nbsp;</td>
                        <td><img src="img/sms.png" style="height:1.4vw"/>&nbsp;<input id="chkOperTicketOpenWA" class="formCheckbox" type="checkbox" data-bind="checked: operTicketOpenWA"/></td>
                    </tr>
                    <tr>
                        <td>§§TBL_ACTIONS/ASSIGN&nbsp;</td>
                        <td><img src="img/email.png" style="height:1.5vw"/>&nbsp;<input id="chkOperTicketAssignEmail" class="formCheckbox" type="checkbox" data-bind="checked: operTicketAssignEmail"/>&nbsp;&nbsp;&nbsp;</td>
                        <td><img src="img/sms.png" style="height:1.4vw"/>&nbsp;<input id="chkOperTicketAssignWA" class="formCheckbox" type="checkbox" data-bind="checked: operTicketAssignWA"/></td>
                    </tr>
                    <tr>
                        <td>§§TBL_ACTIONS/WORK&nbsp;</td>
                        <td><img src="img/email.png" style="height:1.5vw"/>&nbsp;<input id="chkOperTicketWorkEmail" class="formCheckbox" type="checkbox" data-bind="checked: operTicketWorkEmail"/>&nbsp;&nbsp;&nbsp;</td>
                        <td><img src="img/sms.png" style="height:1.4vw"/>&nbsp;<input id="chkOperTicketWorkWA" class="formCheckbox" type="checkbox" data-bind="checked: operTicketWorkWA"/></td>
                    </tr>
                    <tr>
                        <td>§§TBL_ACTIONS/REJECT&nbsp;</td>
                        <td><img src="img/email.png" style="height:1.5vw"/>&nbsp;<input id="chkOperTicketRejectEmail" class="formCheckbox" type="checkbox" data-bind="checked: operTicketRejectEmail"/>&nbsp;&nbsp;&nbsp;</td>
                        <td><img src="img/sms.png" style="height:1.4vw"/>&nbsp;<input id="chkOperTicketRejectWA" class="formCheckbox" type="checkbox" data-bind="checked: operTicketRejectWA"/></td>
                    </tr>
                    <tr>
                        <td>§§TBL_ACTIONS/CLOSE&nbsp;</td>
                        <td><img src="img/email.png" style="height:1.5vw"/>&nbsp;<input id="chkOperTicketCloseEmail" class="formCheckbox" type="checkbox" data-bind="checked: operTicketCloseEmail"/>&nbsp;&nbsp;&nbsp;</td>
                        <td><img src="img/sms.png" style="height:1.4vw"/>&nbsp;<input id="chkOperTicketCloseWA" class="formCheckbox" type="checkbox" data-bind="checked: operTicketCloseWA"/></td>
                    </tr>
                    <tr>
                        <td>§§TBL_ACTIONS/PROC_EDIT&nbsp;</td>
                        <td><img src="img/email.png" style="height:1.5vw"/>&nbsp;<input id="chkOperProcEditEmail" class="formCheckbox" type="checkbox" data-bind="checked: operProcEditEmail"/>&nbsp;&nbsp;&nbsp;</td>
                        <td><img src="img/sms.png" style="height:1.4vw"/>&nbsp;<input id="chkOperProcEditWA" class="formCheckbox" type="checkbox" data-bind="checked: operProcEditWA"/></td>
                    </tr>
                    <tr>
                        <td>§§TBL_ACTIONS/PROC_DONE&nbsp;</td>
                        <td><img src="img/email.png" style="height:1.5vw"/>&nbsp;<input id="chkOperProcDoneEmail" class="formCheckbox" type="checkbox" data-bind="checked: operProcDoneEmail"/>&nbsp;&nbsp;&nbsp;</td>
                        <td><img src="img/sms.png" style="height:1.4vw"/>&nbsp;<input id="chkOperProcDoneWA" class="formCheckbox" type="checkbox" data-bind="checked: operProcDoneWA"/></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td colspan="3" style="text-align:center">
                <input type="button" class="formButton" id="btnSave" value="§§BTN/SAVE" onclick="btnOnSave();" style="width:10vw"/>
            </td>
        </tr>
    </table>

    <script id="paging-control" type="text/html"></script>
  
    <% #if DEBUG %>
        <script type="text/javascript" src="js/pages/configNotice.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
        <script type="text/javascript" src="dist/pages/configNotice.min.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #endif %>
    
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentInfo" runat="server">
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="ContentAlarms" runat="server">
    <uc1:NavMenu runat="server" ID="NavMenu" />

    <script type="text/javascript">
        $(document).ready(function () {
            initSysConfigMenu();
        });
    </script>
</asp:Content>

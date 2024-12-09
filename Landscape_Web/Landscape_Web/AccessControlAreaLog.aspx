<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="AccessControlArea.aspx.cs" Inherits="Landscape.Web.AccessControlArea" %>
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
            <img src="img/LandscapeLogo.png" />
        </a>

        <ul id="tblLeft" class="sidebar-menu" data-widget="tree">
        </ul>
    </section>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Content" runat="server">
      <table id="tblPaging" border="0" style="top: 0; position: relative; width: 95%; height: 100%;" data-bind="visible: true">
        <tr style="text-align: center; height:10%">
            <td class="LabelBig" colspan="2" style="text-align: center;">§§TBL/TITLE</td>
        </tr>
          <tr id="trArea" style="vertical-align: top; height:55%">
              <td data-bind="foreach: acsAreas" style="height: 95%; display: flex;  flex-wrap: wrap;  flex-direction: row; justify-content: space-around">
                  <div class="box-post">
                               
                    <div class="post-title" style="padding: 10px 15px 12px; font-size: x-large; line-height: 3vw; background-color: #282828; text-align: center; color: white;" data-bind="text: AcsAreaName">
                        
                    </div>
                    <div style="text-align:center;color: white">
                        <h3>§§MSG/N_PERSON</h3>
                        <h1 style="font-size:500%;"  data-bind="text: TotalPresent"></h1>
                    </div>
                      <input type="button" style="margin-left: 39%" value="§§BTN/SHOW_LIST" data-bind="click: btnShowListClick , enable: TotalPresent > 0, css: {formButton: TotalPresent > 0 ,formButtonDisabled: TotalPresent <= 0}"  />     
                </div>
              </td>
          </tr>
    </table>
        <div class="modal fade" id="modalAccess" role="dialog">
        <div class="modal-dialog" style="width: 50%;">
        
          <!-- Modal content-->
          <div class="modal-content" style="margin: auto;">
              <div class="modal-header" style="text-align:center">
                   <h3 >§§MSG/PERSON_IN_AREA</h3>
              </div>
            <div class="modal-body"  style="color: white;overflow: auto;max-height: 41vw; min-width:50%; padding-top:0" >
             
                <table class="dataTable">
                    <thead>
                       <%-- <tr style="position: sticky; top: 0; z-index: 1;">
                        <th onclick="clickOrderDate();" id="thDate">§§TBL/DATE&nbsp;</th>
                        <th >§§TBL/LASTNAME&nbsp;</th>
                        <th >§§TBL/NAME&nbsp;</th>
                        <th >§§TBL/CODE&nbsp;</th>
                        </tr>--%>
                        <tr style="position: sticky; top: 0; z-index: 1;" data-bind="foreach: headers">
                        <th data-bind="click: sort">
                            <h4 style="display:inline" data-bind="text: title">  </h4>
                            <i data-bind="visible: arrowUp" class="btnSquare btnSquare_size_small fa fa-chevron-up"></i>
                            <i data-bind="visible: arrowDown" class="btnSquare btnSquare_size_small fa fa-chevron-down"></i>
                            <%--<span data-bind="if: arrowDown"> v </span>
                            <span data-bind="if: arrowUp"  style="color:white"> ^ </span>--%>
                        </th>
                        </tr>
                    </thead>
                    <tbody data-bind="foreach: AcsUserInArea">
                        <tr style="line-height: 2vw" >
                            <td style="width: 12vw" data-bind="text: fullDate(AcsAccessDate)"></td>
                            <td style="width: 10vw" data-bind="text: AcsUserLastName"></td>
                            <td style="width: 10vw" data-bind="text: AcsUserName"></td>
                            <td style="width: 10vw" data-bind="text: AcsBadgeCode"></td>
                        </tr>
                    </tbody>
                </table>
                
            </div>
            <div class="modal-footer">
              <button type="button" id="btnCloseModal" onclick="clickBtnClose();" class="btn btn-default">§§BTN/CLOSE</button>
            </div>
          </div>
      
        </div>
    </div>
<script id="paging-control" type="text/html"></script>

     <% #if DEBUG %>
    <script type="text/javascript" src="js/pages/accessControlAreaLog.js?v=<%=Application["Version"].ToString()%>">
      
        
    </script>
    <% #else %>
    <script type="text/javascript" src="dist/pages/accessControlAreaLog.min.js?v=<%=Application["Version"].ToString()%>">
      
    </script>
    <% #endif %>

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentInfo" runat="server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="ContentAlarms" runat="server">
     <uc1:NavMenu runat="server" ID="NavMenu" />
    <script type="text/javascript">
        $(document).ready(function () {
            initAccessControlMenu();
           
        });
    </script>
</asp:Content>

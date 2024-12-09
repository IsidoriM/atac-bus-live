<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="TreeDevice.aspx.cs" Inherits="Landscape.Web.TreeDevice" %>
  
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
      <script src="js/d3.v3.min.js"></script>
    <script src="js/d3-tree-diagram.js"></script>
   <div id="tech-tree-embedded" oncontextmenu="return false;"></div>
     <div id="techTreePage" style="display: none;" >
       
           <%-- <div class="modal-content">
                <div class="modal-header">
                    <span class="modal-title" id="techTreeModalLabel">Albero Tecnologico</span>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body">--%>
                    <div id="tech-tree-wrapper">
                        <div id="tech-tree" style="display: none;"></div>
                        
                        <div id='loading_techtree' style="width: 100%; height: 100%;">
                            <div class="spinner" style="top: 40%; left: 50%; transform: translate(-52%,-60%); position: absolute">
                                <div class="bounce1"></div> 
                                <div class="bounce2"></div>
                                <div class="bounce3"></div>
                            </div>
                        </div>
                    </div>
                </div>
           
<%--        </div>
    </div>--%>
  

     <% #if DEBUG %>
   
      
    <% #else %>

    <% #endif %>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentInfo" runat="server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="ContentAlarms" runat="server">
        <script type="text/javascript">
            function _getTreeCurrentSiteInfo(result) {
                if (result == -1 || result == undefined)
                    return;

                _siteInfo = sumSites(result);
                //_runSiteStatusChangedListeners();
                //_apiSetCurrentSiteInfo(_siteInfo);
                showTechTree(false, true);
            }
            function getTreeSiteInfo() {
                _api("GetList", "Site", "SiteInfoGet", 0, _getTreeCurrentSiteInfo);
            }
            $(document).ready(function () {
                getTreeSiteInfo();
        });
        </script>
</asp:Content>

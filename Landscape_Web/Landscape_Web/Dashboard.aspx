<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="True" CodeBehind="Dashboard.aspx.cs" Inherits="Landscape.Web.Dashboard" %>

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
    <style>
 

 </style>
    <div class="pageCentral" id="pageCentral">
        <br />

        <!-- Contatore TOTALITARIO -->
        <div class="countsItems">
            <!-- Unità Territoriali gestite -->
            <div class="column">
                <img src="img/dashboard/ut_white.png" id="imgUT" style="width: 50%;" />

                <div class="counterIcon">
                    <span class="circle-text" id="tot-ut"></span>
                </div>
                <h3 class="mb-0 title-count">§§COUNTERS_LABELS/UNIT_DES</h3>
            </div>

            <!-- Siti gestiti -->
            <div class="column">
                <img src="img/dashboard/site_white.png" id="imgCabina" style="width: 50%;" />

                <div class="counterIcon">
                    <span class="circle-text" id="tot-site"></span>
                </div>
                <h3 class="mb-0 title-count">§§COUNTERS_LABELS/SITE_DES</h3>
            </div>

            <!-- Dispositivi assegnati -->
            <div class="column">
                <img src="img/dashboard/device_white.png" id="imgDevic0e" style="width: 50%; transform: scale(1.4);" />

                <div class="counterIcon">
                    <span class="circle-text" id="tot-device"></span>
                </div>
                <h3 class="mb-0 title-count">§§COUNTERS_LABELS/DEVICE_DES</h3>
            </div>

            <!-- Persone assegnati -->
            <div class="column">
                <img src="img/dashboard/persons_white.png" id="imgPersons" style="width: 50%;" />

                <div class="counterIcon">
                    <span class="circle-text" id="tot-users"></span>
                </div>
                <h3 class="mb-0 title-count">§§COUNTERS_LABELS/PERSONS_DES</h3>
            </div>

            <!-- Accessi eseguiti -->
            <div class="column">
                <img src="img/dashboard/access_door_white4.png" id="imgAccessTot" style="width: 50%; position: sticky; margin-right: 18px;" />

                <div class="counterIcon">
                    <div class="access-counter">

                        <div id="period-count-access" class="partial-access-counter hidden-element">
                            <i class="fa fa-info-circle fa-2x" id="tooltip-date" data-bs-toggle="tooltip" title="accessi relativi al periodo :"></i>
                            <span class="circle-text" id="period-tot-access"></span>
                        </div>

                        <span class="circle-text" id="tot-access"></span>
                    </div>
                </div>
                <h3 class="mb-0 title-count">§§COUNTERS_LABELS/ACCESS_DES</h3>
            </div>

        </div>


        <!-- Sezione generatrice Unità -->
        <div id="openDetail">
            <div class="header-unit-dash">
                <h2 style="justify-self: center;" class="title-section-font">§§PAGE_LABELS/UNIT </h2>
                <a id="block-all" class="button-link block-container" style="background-color: transparent !important; border: 0px solid transparent !important; box-shadow: none;">(Tutte) </a>
            </div>


            <br />
            <div id="data-ut-unavailable" style="display: none; position: absolute;">
                <h2 id="ut-unavailable"></h2>
            </div>

            <!-- Blocchi GU generati dinamicamente -->
            <div id="containerTU" class="grid-container">
            </div>

            <!-- Dettaglio GU selezionati -->
            <div id="detailsTU" class="details-section" hidden="hidden">

                <!-- Spinner -->
                <div class="overlay" id="overlay" hidden="hidden"></div>
                <div class="loading-spinner" id="loadingSpinner" hidden="hidden"></div>

                <div class="details-block-name" style="display: flex; justify-content: center; align-items: baseline;">
                    <h4 id="chartNameGU1"></h4>
                </div>

                <br />

                <!-- RIGA 1 Dettaglio -->
                <div class="row-detail">

                    <!-- Sezione Siti -->
                    <div class="details-block card zoom" style="transform-origin: left;">

                        <div class="column-partial">
                            <img src="img/dashboard/site_white.png" id="imgCabina-partial" style="width: 50%;" />

                            <div class="counterIcon">
                                <span class="circle-text-mini site-count" id="partial-site"></span>
                            </div>
                        </div>
                        <h2 class="mb-0">§§COUNTERS_LABELS/SITE_TITLE</h2>


                        <div id="data-site-unavailable" style="display: none; position: absolute; top: 50%;">
                            <h2 id="site-unavailable"></h2>
                        </div>

                        <div id="site-graph-card" class="graph-card-layout">
                            <div class="container-canv">
                                <canvas id="sitesCake"></canvas>
                            </div>
                            <div class="box">

                                <div class="card-new">
                                    <ul class="graph-site-list">
                                    </ul>
                                </div>
                            </div>
                        </div>

                        <div class="button-container">
                            <a href="ConfigSite.aspx" class="button-link">§§PAGE_LABELS/SITES_LINK
                                <span class="icon">
                                    <svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" aria-hidden="true" role="img" class="iconify iconify--material-symbols" width="1em" height="1em" viewBox="0 0 24 24">
                                        <path fill="currentColor" d="M5 21q-.825 0-1.412-.587T3 19V5q0-.825.588-1.412T5 3h6q.425 0 .713.288T12 4t-.288.713T11 5H5v14h14v-6q0-.425.288-.712T20 12t.713.288T21 13v6q0 .825-.587 1.413T19 21zM19 6.4L10.4 15q-.275.275-.7.275T9 15t-.275-.7t.275-.7L17.6 5H15q-.425 0-.712-.288T14 4t.288-.712T15 3h5q.425 0 .713.288T21 4v5q0 .425-.288.713T20 10t-.712-.288T19 9z"></path>
                                    </svg>
                                </span>
                            </a>
                        </div>

                    </div>

                    <!-- Sezione Dispositivi -->
                    <div class="details-block card zoom" style="transform-origin: right;">

                        <div class="column-partial">
                            <img src="img/dashboard/device_white.png" id="imgDevice" style="width: 50%; transform: scale(1.6);" />

                            <div class="counterIcon">
                                <span class="circle-text-mini device-count" id="partial-device"></span>
                            </div>
                        </div>
                        <h2 class="mb-0">§§COUNTERS_LABELS/DEVICE_TITLE</h2>


                        <div id="data-device-unavailable" style="display: none; position: absolute; top: 50%;">
                            <h2 id="device-unavailable"></h2>
                        </div>


                        <div id="device-graph-card" class="graph-card-layout">
                            <div class="container-canv">
                                <canvas id="barDeviceChart"></canvas>
                            </div>
                            <div class="box">

                                <div class="card-new">
                                    <ul class="graph-device-list">
                                    </ul>
                                </div>
                            </div>

                        </div>
                        <div class="button-container">
                            <a href="ConfigDevice.aspx" class="button-link">§§PAGE_LABELS/DEVICE_LINK
                                <span class="icon">
                                    <svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" aria-hidden="true" role="img" class="iconify iconify--material-symbols" width="1em" height="1em" viewBox="0 0 24 24">
                                        <path fill="currentColor" d="M5 21q-.825 0-1.412-.587T3 19V5q0-.825.588-1.412T5 3h6q.425 0 .713.288T12 4t-.288.713T11 5H5v14h14v-6q0-.425.288-.712T20 12t.713.288T21 13v6q0 .825-.587 1.413T19 21zM19 6.4L10.4 15q-.275.275-.7.275T9 15t-.275-.7t.275-.7L17.6 5H15q-.425 0-.712-.288T14 4t.288-.712T15 3h5q.425 0 .713.288T21 4v5q0 .425-.288.713T20 10t-.712-.288T19 9z"></path>
                                    </svg>
                                </span>
                            </a>
                        </div>

                    </div>

                </div>

                <!-- RIGA 2 Dettaglio -->
                <div class="row-detail">

                    <!-- Sezione Utenti -->
                    <div class="details-block card zoom" style="transform-origin: left;">
                        <div class="column-partial">
                            <img src="img/dashboard/persons_white.png" id="imgUsers-partial" style="width: 50%;" />

                            <div class="counterIcon">
                                <span class="circle-text-mini users-count" id="partial-persons"></span>
                            </div>
                        </div>
                        <h2 class="mb-0">§§COUNTERS_LABELS/PERSONS_TITLE</h2>


                        <div id="data-persons-unavailable" style="display: none; position: absolute; top: 50%;">
                            <h2 id="persons-unavailable"></h2>
                        </div>

                        <div id="persons-graph-card" class="container-graph-table">
                            <div class="container-canv" style="width: 80%;">
                                <canvas id="doughnutPersons"></canvas>
                            </div>
                        </div>


                        <div class="button-container">
                            <a href="ConfigUser.aspx" class="button-link">§§PAGE_LABELS/PERSONS_LINK
                                <span class="icon">
                                    <svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" aria-hidden="true" role="img" class="iconify iconify--material-symbols" width="1em" height="1em" viewBox="0 0 24 24">
                                        <path fill="currentColor" d="M5 21q-.825 0-1.412-.587T3 19V5q0-.825.588-1.412T5 3h6q.425 0 .713.288T12 4t-.288.713T11 5H5v14h14v-6q0-.425.288-.712T20 12t.713.288T21 13v6q0 .825-.587 1.413T19 21zM19 6.4L10.4 15q-.275.275-.7.275T9 15t-.275-.7t.275-.7L17.6 5H15q-.425 0-.712-.288T14 4t.288-.712T15 3h5q.425 0 .713.288T21 4v5q0 .425-.288.713T20 10t-.712-.288T19 9z"></path>
                                    </svg>
                                </span>
                            </a>
                        </div>
                    </div>

                    <!-- Sezione Accessi Temporali   -->
                    <div class="details-block card zoom" style="transform-origin: right;">

                        <div class="access-counts">
                            <div class="column-partial">
                                <img src="img/dashboard/access_door_white4.png" id="imgUsers-partial2" style="width: 50%;" />

                                <div class="counterIcon">
                                    <span class="circle-text-mini access-count" id="partial-access"></span>
                                </div>
                            </div>
                            <div class="column-partial" style="transform: scale(0.6)">
                                <span class="circle-text">(</span>
                                <img src="img/dashboard/access_ok.png" alt="Icona Accessi OK" style="width: 40%;" />

                                <!-- Contatore Accessi OK -->
                                <div>
                                    <div class="counterIcon">
                                        <span class="circle-text-mini access-ok-count" id="partial-ok-access"></span>
                                    </div>
                                </div>

                                <!-- Contatore Accessi Negati -->
                                <img src="img/dashboard/access_ko.png" alt="Icona Accessi Negati" style="width: 40%;" />

                                <div>
                                    <div class="counterIcon">
                                        <span class="circle-text-mini access-denied-count" id="partial-ko-access"></span>
                                    </div>
                                </div>
                                <span class="circle-text">)</span>
                            </div>
                        </div>

                        <!-- Titolo della sezione -->
                        <h2 class="mb-0">§§COUNTERS_LABELS/ACCESS_TITLE</h2>

                        <div id="data-access-unavailable" style="display: none; position: absolute; top: 50%;">
                            <h2 id="access-unavailable"></h2>
                        </div>

                        <div>

                            <div id="access-graph-card" class="container-graph-table graph-card-layout">

                                <div class="container-canv" style="flex-direction: column">

                                    <div class="singleContainer">
                                        <canvas id="seriesAccess"></canvas>
                                    </div>

                                </div>

                                <div class="box">

                                    <div class="card-new">
                                        <ul class="graph-access-list">
                                        </ul>
                                    </div>
                                </div>

                            </div>
                        </div>

                        <div class="access-footer-graph">
                            <div class="date-filter time-container">
                                <div class="formLabel" style="padding: 5px;">
                                    §§PAGE_LABELS/ACCESS_START<br />
                                    <input type="text" id="txtDtStart" class="formInput" style="width: 6.5vw" />
                                    <input type="button" id="btnDtStart" class="formButtonDate" value=">>" />
                                </div>
                                <div class="formLabel" style="padding: 5px;">
                                    §§PAGE_LABELS/ACCESS_END<br />
                                    <input type="text" id="txtDtEnd" class="formInput" style="width: 6.5vw" />
                                    <input type="button" id="btnDtEnd" class="formButtonDate" value=">>" />
                                </div>
                            </div>
                            <div class="button-container">

                                <a href="AccessControlLog.aspx" class="button-link">§§PAGE_LABELS/ACCESS_LINK
                                    <span class="icon">
                                        <svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" aria-hidden="true" role="img" class="iconify iconify--material-symbols" width="1em" height="1em" viewBox="0 0 24 24">
                                            <path fill="currentColor" d="M5 21q-.825 0-1.412-.587T3 19V5q0-.825.588-1.412T5 3h6q.425 0 .713.288T12 4t-.288.713T11 5H5v14h14v-6q0-.425.288-.712T20 12t.713.288T21 13v6q0 .825-.587 1.413T19 21zM19 6.4L10.4 15q-.275.275-.7.275T9 15t-.275-.7t.275-.7L17.6 5H15q-.425 0-.712-.288T14 4t.288-.712T15 3h5q.425 0 .713.288T21 4v5q0 .425-.288.713T20 10t-.712-.288T19 9z"></path>
                                        </svg>
                                    </span>
                                </a>
                            </div>
                        </div>
                    </div>
                </div>

            </div>

        </div>


        <!-- Sezione info utente loggato -->
        <div id="container">

            <br />
            <div id="blockLog" class="details-block card" style="transform-origin: left; margin: 0px 20px;">

                <div class="overlayLog" id="overlayLog">
                </div>

                <div id="data-logs-unavailable" style="display: none; position: absolute; top: 50%;">
                    <h2 id="logs-unavailable"></h2>
                </div>


                <header class="card-header">
                    <h3 class="title-section-font">§§PAGE_LABELS/GRAPH_LOG</h3>

                    <!--INTERVALLO DATE -->
                    <div class="log-user-filter-header-interval border-bottom-log-access">
                        <h4 style="margin-bottom: 7px;">§§PAGE_LABELS/DATE_INTERVAL</h4>

                        <div class="date-filter zoom" style="transform-origin: left;">
                            <div class="formLabel" style="padding: 5px;">
                                §§PAGE_LABELS/ACCESS_START<br />
                                <input type="text" id="txtDtStartLog" class="formInput" style="width: 6.5vw" />
                                <input type="button" id="btnDtStartLog" class="formButtonDate" value=">>" />
                            </div>
                            <div class="formLabel" style="padding: 5px;">
                                §§PAGE_LABELS/ACCESS_END<br />
                                <input type="text" id="txtDtEndLog" class="formInput" style="width: 6.5vw" />
                                <input type="button" id="btnDtEndLog" class="formButtonDate" value=">>" />
                            </div>
                        </div>
                    </div>


                    <div class="log-dash-filter-day">


                        <!--INTERVALLO ORE -->
                        <div class="log-user-filter-header-interval"style="width:30%">
                            <h4 style="margin-bottom: 7px;">§§PAGE_LABELS/TIME_INTERVAL</h4>

                            <div class="date-filter zoom" style="transform-origin: left;">
                                <div class="formLabel" style="padding: 5px;">
                                    §§PAGE_LABELS/ACCESS_START<br />
                                    <div class="filter-input-wrapper">
                                        <input type="time" id="filterTime-start" class="formInput" placeholder="Orario" value="00:00" />
                                        <span class="clear-btn" data-target="filterTime-start">&times;</span>
                                    </div>
                                </div>
                                <div class="formLabel" style="padding: 5px;">
                                    §§PAGE_LABELS/ACCESS_END<br />
                                    <div class="filter-input-wrapper">
                                        <input type="time" id="filterTime-end" class="formInput" placeholder="Orario" value="23:59" />
                                        <span class="clear-btn" data-target="filterTime-end">&times;</span>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <!-- Filtro giorno -->
                        <div class="log-user-filter-header-interval" style="width:60%">
                            <h4 style="margin-bottom: 7px;">§§PAGE_LABELS/DAY_SELECTED</h4>

                            <div class="date-filter zoom" style="transform-origin: left;">
                                <div class="formLabel" style="padding: 5px;">
                                    <br />
                                    <input type="text" id="txtDtSelectedLog" class="formInput" style="width: 6.5vw" />
                                    <input type="button" id="btnDtSelectedLog" class="formButtonDate" value=">>" />
                                </div>


                            </div>

                        </div>

                        <div style="width:10%"></div>
                    </div>

                </header>


                <div class="info-log-dash-row-graph">

                    <div class="container-log">
                        <div class="box zoom" style="transform-origin: left;">



                            <div id="sectionFilterLog">
                                <!-- filtro nel dettaglio log -->
                            </div>

                            <div id="tab-log" class="card-new">
                                <ul class="log-access">
                                </ul>
                            </div>

                        </div>

                    </div>

                    <div class="container-canv canv-time-log zoom">
                        <canvas id="logTimeLine" style="z-index: 5;"></canvas>
                    </div>

                    <div class="container-canv canv-cake-log zoom">
                        <canvas id="logCake"></canvas>
                    </div>

                </div>

                <div class="button-container" disabled="!_vars.RoleID == adminRoleID && _vars.RoleID != operatorRoleID">
                    <a href="LogOperator.aspx" class="button-link">§§PAGE_LABELS/LOGIN_LINK
                        <span class="icon">
                            <svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" aria-hidden="true" role="img" class="iconify iconify--material-symbols" width="1em" height="1em" viewBox="0 0 24 24">
                                <path fill="currentColor" d="M5 21q-.825 0-1.412-.587T3 19V5q0-.825.588-1.412T5 3h6q.425 0 .713.288T12 4t-.288.713T11 5H5v14h14v-6q0-.425.288-.712T20 12t.713.288T21 13v6q0 .825-.587 1.413T19 21zM19 6.4L10.4 15q-.275.275-.7.275T9 15t-.275-.7t.275-.7L17.6 5H15q-.425 0-.712-.288T14 4t.288-.712T15 3h5q.425 0 .713.288T21 4v5q0 .425-.288.713T20 10t-.712-.288T19 9z"></path>
                            </svg>
                        </span>
                    </a>
                </div>
            </div>





        </div>



    </div>





    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/moment@2.29.4/moment.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/chartjs-adapter-moment"></script>
    <script src="https://cdn.jsdelivr.net/npm/chartjs-plugin-datalabels"></script>

    <% #if DEBUG %>
    <script type="text/javascript" src="js/pages/dashboard.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #else %>
    <script type="text/javascript" src="dist/pages/dashboard.min.js?v=<%=Application["Version"].ToString()%>"></script>
    <% #endif %>

    <script type="text/javascript">

        $(document).ready(function () {
            initPage();
        });

    </script>

</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="ContentAlarms" runat="server" Visible="false">
    <style>
    </style>
</asp:Content>

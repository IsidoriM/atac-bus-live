module.exports = function (grunt) {
    'use strict';

    grunt.initConfig({
        pkg: grunt.file.readJSON('package.json'),
        uglify: {
            options: {
                compress: {
                    drop_console: true
                }
            },
            dist: {
                files: {

                    //nota: tutti i javascript in /pages devono avere la versione min in /dist/pages
                    //correggere quindi l'include

                    'dist/cameraView.min.js': ['js/cameraView.js'],
                    'dist/pages/noAuth.min.js': ['js/pages/noAuth.js'],

                    'dist/pages/default.min.js': ['js/pages/default.js'],
                    'dist/pages/master.min.js': ['js/pages/master.js'],
                    'dist/pages/viewLocation.min.js': ['js/pages/viewLocation.js'],
                    'dist/pages/editPage.min.js': ['js/pages/editPage.js'],
                    'dist/pages/devicePage.min.js': ['js/pages/devicePage.js'],
                    'dist/pages/configAlarmCommands.min.js': ['js/pages/configAlarmCommands.js'],
                    'dist/pages/configRolePermission.min.js': ['js/pages/configRolePermission.js'],
                    'dist/pages/configDevice.min.js': ['js/pages/configDevice.js'],
                    'dist/pages/configNoticeState.min.js': ['js/pages/configNoticeState.js'],
                    'dist/pages/configNoticeGroup.min.js': ['js/pages/configNoticeGroup.js'],
                    'dist/pages/configNoticeTime.min.js': ['js/pages/configNoticeTime.js'],
                    'dist/pages/configNoticeGroup.min.js': ['js/pages/configNoticeGroup.js'],
                    'dist/pages/configNoticeTime.min.js': ['js/pages/configNoticeTime.js'],
                    'dist/pages/configNoticeLevel.min.js': ['js/pages/configNoticeLevel.js'],
                    'dist/pages/configNotice.min.js': ['js/pages/configNotice.js'],
                    'dist/pages/configNoticeTempl.min.js': ['js/pages/configNoticeTempl.js'],
                    'dist/pages/configPage.min.js': ['js/pages/configPage.js'],
                    'dist/pages/alarms.min.js': ['js/pages/alarms.js'],
                    'dist/pages/alarmsPanel.min.js': ['js/pages/alarmsPanel.js'],
                    'dist/pages/alarmsLog.min.js': ['js/pages/alarmsLog.js'],
                    'dist/pages/accessControlLog.min.js': ['js/pages/accessControlLog.js'],
                    'dist/pages/accessControlHistoryLog.min.js': ['js/pages/accessControlHistoryLog.js'],
                    'dist/pages/ticket.min.js': ['js/pages/ticket.js'],
                    'dist/pages/stats.min.js': ['js/pages/stats.js'],
                    'dist/pages/statsValue.min.js': ['js/pages/statsValue.js'],
                    'dist/pages/userLog.min.js': ['js/pages/userLog.js'],
                    'dist/pages/logOperator.min.js': ['js/pages/logOperator.js'],
                    'dist/pages/sked.min.js': ['js/pages/sked.js'],
                    'dist/pages/skedJob.min.js': ['js/pages/skedJob.js'],
                    'dist/pages/asset.min.js': ['js/pages/asset.js'],
                    'dist/pages/configProcedure.min.js': ['js/pages/configProcedure.js'],
                    'dist/pages/configRule.min.js': ['js/pages/configRule.js'],
                    'dist/pages/configPatrol.min.js': ['js/pages/configPatrol.js'],
                    'dist/pages/configView.min.js': ['js/pages/configView.js'],
                    'dist/pages/configTenant.min.js': ['js/pages/configTenant.js'],
                    'dist/pages/configSite.min.js': ['js/pages/configSite.js'],
                    'dist/pages/configUser.min.js': ['js/pages/configUser.js'],
                    'dist/pages/configLocation.min.js': ['js/pages/configLocation.js'],
                    'dist/pages/accessControlAssignment.min.js': ['js/pages/accessControlAssignment.js'],
                    'dist/pages/accessControlAssignmentFileImport.min.js': ['js/pages/accessControlAssignmentFileImport.js'],
                    'dist/pages/accessControlTimeSlot.min.js': ['js/pages/accessControlTimeSlot.js'],
                    'dist/pages/accessControlKey.min.js': ['js/pages/accessControlKey.js'],
                    'dist/pages/accessControlZone.min.js': ['js/pages/accessControlZone.js'],
                    'dist/pages/accessControlCategory.min.js': ['js/pages/accessControlCategory.js'],
                    'dist/pages/accessControlPerson.min.js': ['js/pages/accessControlPerson.js'],
                    'dist/pages/accessControlHoliday.min.js': ['js/pages/accessControlHoliday.js'],
                    'dist/pages/accessControlCompany.min.js': ['js/pages/accessControlCompany.js'],
                    'dist/pages/accessControlRole.min.js': ['js/pages/accessControlRole.js'],
                    'dist/pages/accessControlGates.min.js': ['js/pages/accessControlGates.js'],
                    'dist/pages/accessControlArea.min.js': ['js/pages/accessControlArea.js'],
                    'dist/pages/statsCount.min.js': ['js/pages/statsCount.js'],
                    'dist/pages/cameraViewLiteExt.min.js': ['js/pages/cameraViewLiteExt.js'],
                    'dist/pages/dashboard.min.js': ['js/pages/dashboard.js'],
                    'dist/pages/accessControlImport.min.js': ['js/pages/accessControlImport.js'],
                    'dist/page.min.js': ['js/page.js'],
                    'dist/date.min.js': ['js/date.js'],
                    'dist/const.min.js': ['js/const.js'],
                    'dist/stickyTable.min.js': ['js/stickyTable.js'],
                    'dist/utils.min.js': ['js/utils.js'],
                    'dist/alert.min.js': ['js/alert.js'],
                    'dist/olNS.min.js': ['js/olNS.js'],
                    'dist/tree.min.js': ['js/tree.js'],
                    'dist/navMenu.min.js': ['js/navMenu.js'],
                    'dist/main.min.js': ['js/main.js'],
                    'dist/d3-tree-diagram.min.js': ['js/d3-tree-diagram.js'],

                    'dist/main-beta80.min.js': ['js/main-beta80.js'],
                    'dist/header.min.js': ['js/header.js'],

                    'dist/libs.min.js': ['js/jquery-3.1.1.min.js',
                                        'js/jquery-ui.min.js',
                                        'js/jquery.ui.touch-punch.js',
                                        'js/jquery.cookie.js',
                                        'js/jsDraw2DX.js',
                                        'js/screenfull.js',
                                        'js/chart.min.js',
                                        'js/gauge.min.js',
                                        'js/raphael-2.1.4.min.js',
                                        'js/justgage.js',
                                        //'js/page.js',//////
                                        'js/jquery.sceditor.bbcode.min.js',
                                        //'js/date.js',//////
                                        'js/bootstrap-datepicker.min.js',
                                        'js/bootstrap-datepicker.it.js',
                                        'js/soundjs-0.6.2.min.js',
                                        'js/knockout-3.4.2.js',
                                        'js/knockout.mapping.js',
                                        'js/knockout.mapper.js',
                                        'js/knockout.autocomplete.js',
                                        'js/knockout.contextmenu.min.js',
                                        //'js/const.js',//////
                                        'js/koPaging.js',
                                        //'js/utils.js',//////
                                        'js/dropDownMenu.js',
                                        //RDD map
                                        //'js/ol.js',
                                        'js/spectrum.js',
                                        'js/bootstrap.min.js',
                                        'js/bootbox.min.js',
                                        //'js/alert.js',//////
                                        'js/jquery.mousewheel.js',
                                        //'js/olNS.js',//////
                                        'js/hammer.min.js',
                                        'js/zingtouch.min.js',
                                        'js/tableHeadFixer.js',
                                        'js/textFit.min.js',
                                        'js/bootstrap-treeview.min.js',
                                        'js/jquery.signalr-2.2.2.min.js',
                                        'js/d3.v3.min.js',
                                        'js/bootstrap-clockpicker.min.js',
                                        'js/chosen.jquery.js',
                                        'js/tooltipster.bundle.js',
                                        'js/underscore.js',
                                        'js/moment-with-locales.js',
                                        'js/fullcalendar_year/2.2/fullcalendar.js',
                                        'js/fullcalendar_year/2.2/lang-all.js',
                                        'js/fullcalendar_year/2.2/gcal.js',
                                        'js/selectize.min.js',
                                        'js/ko_selectize.js',
                                        'js/ko_chosen.js',
                                        'js/jquery.inputmask.bundle.js',
                                        'js/leaflet/leaflet-src.js',
                                        'js/leaflet/Leaflet.Coordinates-0.1.5.min.js']
                                        //'js/tree.js',//////
                                        //'js/navMenu.js',//////
                                        //'js/main.js']//////
                }
            }
        },

        cssmin: {
            options: {
                sourceMap: false
            },
            dist: {
                src: ['css/fixedHeader.css',
                        'css/loader.css',
                        'css/jquery-ui.min.css',
                        'css/jquery.sceditor.default.css',
                        'css/bootstrap-datepicker3.css',
                        'css/knockout.contextmenu.min.css',
                        'css/tab.css',
                        'css/dropDown.css',
                        'css/Main.css',
                        'css/tooltip.css',
                        'css/ol.css',
                        'css/DropDownMenu.css',
                        'css/dataTable.css',
                        'css/spectrum.css',
                        'css/bootstrap.min.css',
                        //'css/tree.css',
                        'css/main-beta80.css',
                        'css/skin-beta80.css',
                        'css/font-awesome/css/font-awesome.min.css',
                        'css/d3-tree.css',
                        'css/bootstrap-clockpicker.min.css',
                        'css/chosen.css',
                        'css/d3-tree.css',
                        'css/Map.css',
                        'css/tooltipster.bundle.css',
                        'css/fullcalendar.css',
                        'css/selectize.bootstrap3.css',
                        'css/leaflet/leaflet.css',
                        'css/leaflet/Leaflet.Coordinates-0.1.5.css',
                        'css/layout_paging.css',
                        'css/dashboard.css',
                        'css/accessControlImport.css',
                        'css/filtrableTable.css'
                        //'css/fullcalendar.print.css'


                ],
                dest: 'dist/landscape.min.css'
            }
        },
        copy: {
            task0: {
                expand: true,
                cwd: 'css/leaflet/images',
                src: ['**'],
                dest: 'dist/images'
            }
        }

    });

    grunt.loadNpmTasks('grunt-contrib-copy');
    grunt.loadNpmTasks('grunt-contrib-concat');
    grunt.loadNpmTasks('grunt-contrib-uglify');
    grunt.loadNpmTasks('grunt-contrib-cssmin');
    grunt.loadNpmTasks('grunt-obfuscator-redux');
    grunt.registerTask('obfuscate', ['obfuscator']);

    grunt.registerTask('default', ['copy:task0', 'concat', 'uglify', 'cssmin']);
};
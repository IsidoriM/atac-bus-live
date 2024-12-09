using System;
using System.IO;
using System.Linq;
using System.Drawing;
using Microsoft.VisualBasic;
using System.Collections.Generic;
using System.Windows.Forms.DataVisualization.Charting;

using Landscape.DB.DML;

namespace Landscape.HistoricalDevicesData
{
    public class DayAlarms
    {
        public DateTime day { get; set; }
        public int count { get; set; }
        public DayAlarms(DateTime day, int count) { this.day = day; this.count = count; }
    }

    public class Charts
    {
        static string GetKey(StatusHistoryStat status, StatusHistoryStatParam Params)
        {
            String sep = " \\ ";
            switch (Params.GroupMode)
            {
                case 1:     return status.AlarmDescr;
                case 2:     return status.DeviceName + sep + status.AlarmDescr;
                case 3:     return status.DeviceTypeName + sep + status.AlarmDescr;
                case 4:     return status.DeviceModelName + sep + status.AlarmDescr;
                case 5:     return status.LocationName + sep + status.AlarmDescr;
                case 6:     return status.SiteName + sep + status.AlarmDescr;
                default:    return "";
            }
        }

        static int GetDayCount(Dictionary<String, List<DayAlarms>> stats, DateTime day, String alarmName)
        {
            foreach (DayAlarms d in stats[alarmName])
            {
                if (d.day == day)
                    return d.count;
            }
            return 0;
        }

        static double GetXInterval(StatusHistoryStatParam Params, DateTime dateFrom, DateTime dateTo)
        {
            int t = 0;
            double totalDays;

            if (Params.TimeMode == 1)
                t = 1;
            else if (Params.TimeMode == 2)
                t = 31;
            else if (Params.TimeMode == 3)
                t = 365;

            totalDays = (dateTo).Subtract(dateFrom).TotalDays / t;

            return Math.Round(totalDays / 25);
        }

        static int GetXInterval(int Count)
        {
            if (Count > 100)
                return Count / 50;
            else if (Count > 50)
                return 3;
            else
                return 1;
        }

        static double GetYInterval(double MaxCount)
        {
            //if (MaxCount < 30) return 1;
            //else if (MaxCount < 50) return 2;
            //else if (MaxCount < 100) return 4;
            //else if (MaxCount < 400) return 8;
            //else if (MaxCount < 600) return 16;
            //else if (MaxCount < 1000) return 32;
            //else return 64;

            if (MaxCount < 10)
                return 1;

            return  Math.Round(MaxCount/5);
        }

        public static String ChartStatValue(List<StatValue> result, StatValueParam Params)
        {
            StatValue val;
            DataPoint dp = null;
            String AttribName;
            Chart chart = new Chart();
            List<String> DisplayTimes;
            Dictionary<String, int> DisplayTimeIndex = new Dictionary<String, int>();
            double maxY = Double.MinValue;
            double minY = Double.MaxValue; 

            DisplayTimes = result.Select(i => i.DisplayTime).Distinct().ToList();
            DisplayTimeIndex = DisplayTimes.Select((i, s) => new { i, s }).ToDictionary(x => x.i, x => x.s);

            chart.Palette = ChartColorPalette.Pastel;
            chart.BackColor = Color.Transparent;
            chart.Location = new System.Drawing.Point(10, 10);
            chart.Size = new System.Drawing.Size(1200, 600);
            chart.ChartAreas.Add("chart");

            //chart.ChartAreas[0].AxisX.Minimum = 0;
            chart.ChartAreas[0].AxisX.LineColor = Params.ForDevicePage ? Const.LighGray : Const.OneColor;
            chart.ChartAreas[0].AxisX.Interval = GetXInterval(DisplayTimes.Count);
            chart.ChartAreas[0].AxisX.LabelStyle.ForeColor = Params.ForDevicePage ? Const.LighGray : Const.OneColor;
            chart.ChartAreas[0].AxisX.MajorGrid.LineColor = Color.LightGray;
            chart.ChartAreas[0].AxisX.MajorGrid.LineDashStyle = ChartDashStyle.Dash;
            chart.ChartAreas[0].AxisX.IsLabelAutoFit = true;

            chart.ChartAreas[0].AxisY.LineColor = Params.ForDevicePage ? Const.LighGray : Const.OneColor;
            chart.ChartAreas[0].AxisY.LabelStyle.Format = "{0.00}";
            chart.ChartAreas[0].AxisY.IntervalAutoMode = IntervalAutoMode.VariableCount;
            chart.ChartAreas[0].AxisY.LabelStyle.ForeColor = Params.ForDevicePage ? Const.LighGray : Const.OneColor;
            chart.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.LightGray;
            chart.ChartAreas[0].AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dash;
            
            chart.ChartAreas[0].BackColor = Color.Transparent;

            if (Params.ForDevicePage)
            {
                chart.ChartAreas[0].AxisX.LabelAutoFitMinFontSize = 26;
                chart.ChartAreas[0].AxisY.LabelAutoFitMinFontSize = 17;
                chart.ChartAreas[0].AxisY.LabelAutoFitStyle = LabelAutoFitStyles.IncreaseFont;
            }

            for (int x = 0; x < result.Count; x++)
            {
                val = result[x];

                AttribName = val.DeviceName + ' ' + val.AttribName;

                if (chart.Series.FindByName(AttribName) == null)
                {
                    chart.Series.Add(AttribName);
                    chart.Series[AttribName].ChartType = SeriesChartType.Line;
                    chart.Series[AttribName].BorderWidth = 2;
                    chart.Series[AttribName].LegendText = AttribName;
                }
                
                dp = new DataPoint();
                dp.MarkerSize = 8;
                dp.MarkerStyle = MarkerStyle.Circle;

                dp.SetValueXY(DisplayTimeIndex[val.DisplayTime], val.Value);
                dp.AxisLabel = Params.ForDevicePage ? val.DisplayTime.Split(' ')[1] : val.DisplayTime;
                chart.Series[AttribName].Points.Add(dp);

                minY = Math.Min(minY, dp.YValues[0]);
                maxY = Math.Max(maxY, dp.YValues[0]);
            }

            if (maxY == minY)
            {
                minY -= 10;
                maxY += 10;
            }

            chart.ChartAreas[0].AxisY.Minimum = minY-1;
            chart.ChartAreas[0].AxisY.Maximum = maxY+1;

            if (!Params.NoLegend)
            {
                chart.Legends.Add("legend");
                chart.Legends[0].BorderColor = Const.OneColor;
                chart.Legends[0].Docking = Docking.Bottom;
                chart.Legends[0].Alignment = System.Drawing.StringAlignment.Center;

                if (Params.ForDevicePage)
                    chart.Legends[0].Font = new Font("Arial", 15);

            }

            using (var chartimage = new MemoryStream())
            {
                chart.SaveImage(chartimage, ChartImageFormat.Png);
                return "data:image;base64," + Convert.ToBase64String(chartimage.GetBuffer());
            }
        }

        public static String ChartStatusHistory(List<StatusHistoryStat> result, StatusHistoryStatParam Params)
        {
            DateTime day;
            double maxY=0;
            DataPoint dp = null;
            List<String> alarms;
            Chart chart = new Chart();
            bool addPoints = false;
            List<DayAlarms> newList = new List<DayAlarms>();
            Dictionary<String, List<DayAlarms>> stats = new Dictionary<String, List<DayAlarms>>();

            if(Params.ChartType==2)
                result = result.GroupBy(l => new
                {
                    l.AlarmDescr,
                    l.DeviceName,
                    l.DeviceTypeName,
                    l.DeviceModelName,
                    l.LocationName,
                    l.SiteName
                }).Select(lg => new StatusHistoryStat()
                {
                    Year = 0,
                    Month = 0,
                    Day = DateTime.MinValue,
                    Count = lg.Sum(w => w.Count),
                    DeviceName = lg.Key.DeviceName,
                    DeviceTypeName = lg.Key.DeviceTypeName,
                    DeviceModelName = lg.Key.DeviceModelName,
                    LocationName = lg.Key.LocationName,
                    SiteName = lg.Key.SiteName,
                    AlarmDescr = lg.Key.AlarmDescr,
                    TotalCount = 0,
                    TotalPages = 0
                }).ToList();

            /////////////////////////////////////

            chart.Location = new System.Drawing.Point(10, 10);
            chart.Size = new System.Drawing.Size(1200, 600);
            chart.ChartAreas.Add("chart");

            chart.ChartAreas[0].AxisX.Minimum = 0;
            chart.ChartAreas[0].AxisX.LineColor = Const.OneColor;
            chart.ChartAreas[0].AxisX.Interval = GetXInterval(Params, Params.DateFrom, Params.DateTo);
            chart.ChartAreas[0].AxisX.LabelStyle.ForeColor = Const.OneColor;
            chart.ChartAreas[0].AxisX.MajorGrid.LineColor = Color.LightGray;
            chart.ChartAreas[0].AxisX.MajorGrid.LineDashStyle = ChartDashStyle.Dash;
            chart.ChartAreas[0].AxisX.IsLabelAutoFit = true;

            chart.ChartAreas[0].AxisY.Minimum = 0;
            //chart.ChartAreas[0].AxisY.Maximum = 0;
            
            chart.ChartAreas[0].AxisY.LineColor = Const.OneColor;
            chart.ChartAreas[0].AxisY.IntervalAutoMode = IntervalAutoMode.VariableCount;
            chart.ChartAreas[0].AxisY.LabelStyle.ForeColor = Const.OneColor;
            chart.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.LightGray;
            chart.ChartAreas[0].AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dash;
            chart.ChartAreas[0].BackColor = Color.Transparent;

            if (Params.ChartType == 2)
            {
                chart.Series.Add("pie");
                chart.Series[0].Points.Clear();
                chart.Series[0].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;

                foreach (StatusHistoryStat stat in result)
                {
                    if (stat.AlarmDescr == "")
                        continue;
                    
                    chart.Series[0].BorderWidth = 1;
                    chart.Series[0].BorderColor = Const.OneColor;
                    chart.Series[0]["PieLabelStyle"] = "Outside";
                    chart.Series[0].Points.AddXY(GetKey(stat, Params), stat.Count);
                }

                // prevent labels overlapping
                chart.ChartAreas[0].Area3DStyle.Enable3D = true;
                chart.ChartAreas[0].Area3DStyle.Inclination = 0;

                chart.Legends.Add("legend");
                chart.Legends[0].Docking = Docking.Bottom;
                chart.Legends[0].Alignment = System.Drawing.StringAlignment.Center;
                chart.Series[0].LegendText = "#AXISLABEL (#VALY)";
                chart.Legends[0].BorderColor = Const.OneColor;
            }
            else
            {
                for (int i = 0; i < result.Count; i++)
                {
                    if (result[i].AlarmDescr == "")
                        continue;

                    if (!stats.ContainsKey(GetKey(result[i], Params)))
                    {
                        newList = new List<DayAlarms>();

                        if (Params.TimeMode == 1)
                            newList.Add(new DayAlarms((DateTime)result[i].Day, result[i].Count));
                        else if (Params.TimeMode == 2)
                            newList.Add(new DayAlarms(new DateTime(result[i].Year, result[i].Month, 1), result[i].Count));
                        else if (Params.TimeMode == 3)
                            newList.Add(new DayAlarms(new DateTime(result[i].Year, 1, 1), result[i].Count));

                        stats.Add(GetKey(result[i], Params), newList);
                    }
                    else
                    {
                        if (Params.TimeMode == 1)
                            stats[GetKey(result[i], Params)].Add(new DayAlarms((DateTime)result[i].Day, result[i].Count));
                        else if (Params.TimeMode == 2)
                            stats[GetKey(result[i], Params)].Add(new DayAlarms(new DateTime(result[i].Year, result[i].Month, 1), result[i].Count));
                        else if (Params.TimeMode == 3)
                            stats[GetKey(result[i], Params)].Add(new DayAlarms(new DateTime(result[i].Year, 1, 1), result[i].Count));
                    }
                }

                alarms = stats.Keys.ToList();

                if (Params.TimeMode == 1)
                    addPoints = DateAndTime.DateDiff(DateInterval.Day, Params.DateFrom, Params.DateTo) > 0 ? false : true;
                else if (Params.TimeMode == 2)
                    addPoints = DateAndTime.DateDiff(DateInterval.Month, Params.DateFrom, Params.DateTo) > 0 ? false : true;
                else if (Params.TimeMode == 3)
                    addPoints = DateAndTime.DateDiff(DateInterval.Year, Params.DateFrom, Params.DateTo) > 0 ? false : true;

                foreach (String alarm in alarms)
                {
                    chart.Series.Add(alarm);
                    chart.Series[alarm].ChartType = SeriesChartType.Line;
                    chart.Series[alarm].BorderWidth = 2;
                    chart.Series[alarm].LegendText = alarm;

                    if (Params.TimeMode == 1)
                        day = Params.DateFrom;
                    else if (Params.TimeMode == 2)
                        day = new DateTime(Params.DateFrom.Year, Params.DateFrom.Month, 1);
                    else
                        day = new DateTime(Params.DateFrom.Year, 1, 1);

                    while (day < Params.DateTo)
                    {
                        dp = new DataPoint();

                        if (Params.ChartType == 1 && addPoints)
                        {
                            dp.MarkerSize = 8;
                            dp.MarkerStyle = MarkerStyle.Circle;
                        }

                        if (Params.TimeMode == 1)
                        {
                            dp.SetValueXY(day.Subtract(Params.DateFrom).TotalDays, GetDayCount(stats, day, alarm));
                            dp.AxisLabel = day.ToString("dd/MM/yy");
                            day = day.AddDays(1);
                        }
                        else if (Params.TimeMode == 2)
                        {
                            dp.SetValueXY(DateAndTime.DateDiff(DateInterval.Month, Params.DateFrom, day),
                                          GetDayCount(stats, day, alarm));
                            dp.AxisLabel = day.ToString("MM/yyyy");
                            day = day.AddMonths(1);
                        }
                        else
                        {
                            dp.SetValueXY(day.Year - Params.DateFrom.Year, GetDayCount(stats, day, alarm));
                            dp.AxisLabel = day.ToString("yyyy");
                            day = day.AddYears(1);
                        }

                        if (maxY < dp.YValues[0])
                            maxY = dp.YValues[0];

                        chart.Series[alarm].Points.Add(dp);
                    }
                }

                chart.Legends.Add("legend");
                chart.Legends[0].BorderColor = Const.OneColor;
                chart.Legends[0].Docking = Docking.Bottom;
                chart.Legends[0].Alignment = System.Drawing.StringAlignment.Center;
            }

            chart.ChartAreas[0].AxisY.Interval = GetYInterval(maxY);
            chart.ChartAreas[0].RecalculateAxesScale();
           
            using (var chartimage = new MemoryStream())
            {
                chart.SaveImage(chartimage, ChartImageFormat.Png);
                return "data:image;base64," + Convert.ToBase64String(chartimage.GetBuffer());
            }
        }
    }
}
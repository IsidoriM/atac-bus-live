using System;
using System.Linq;
using System.Collections.Generic;
using Landscape.HistoricalDevicesData;
using Landscape.DB.DML;

namespace Landscape.Server
{
    public static class Stats
    {
        static public TimeSpan PeriodInters(DateTime mainStart, DateTime mainEnd, DateTime intervalStart, DateTime intervalEnd)
        {
            if (mainStart >= mainEnd)
                mainEnd += new TimeSpan(24, 0, 0);

            if (intervalStart >= intervalEnd)
                intervalEnd += new TimeSpan(24, 0, 0);

            if (intervalStart >= mainEnd || intervalEnd <= mainStart)
                return TimeSpan.Zero;

            if (intervalStart >= mainStart && intervalEnd <= mainEnd)
                return intervalEnd - intervalStart;

            DateTime tempStart = intervalStart;
            DateTime tempEnd = intervalEnd;

            if (intervalStart < mainStart) tempStart = mainStart;
            if (intervalEnd > mainEnd) tempEnd = mainEnd;
            return tempEnd - tempStart;
        }

        static List<StatusHistoryStatList> GetDayEvents(List<StatusHistoryStatList> status, DateTime Day, StatusHistoryStatParam Params)
        {
            int duration;
            DateTime DayEnd = Day.Date.AddDays(1);// +new TimeSpan(23, 59, 59, 59);
            List<StatusHistoryStatList> dayStatus = new List<StatusHistoryStatList>();
            Dictionary<DualKey, StatusHistoryStatList> result = new Dictionary<DualKey, StatusHistoryStatList>();
            
            dayStatus = status.Where(x => ((x.StatusHistoryEndDate == DateTime.MinValue && x.StatusHistoryDate <= DayEnd) ||
                                    (x.StatusHistoryEndDate >= Day && x.StatusHistoryDate <= DayEnd))).ToList();

            foreach (StatusHistoryStatList e in dayStatus)
            {
                StatusHistoryStatList evt = (StatusHistoryStatList)e.Clone();

                if (evt.StatusHistoryEndDate == DateTime.MinValue)
                    evt.StatusHistoryEndDate = DayEnd;

                duration = (int)PeriodInters(Day, DayEnd, evt.StatusHistoryDate, evt.StatusHistoryEndDate).TotalMinutes;

                if (result.ContainsKey(new DualKey(evt.StatusHistoryMultiAttribStateID, evt.StatusHistoryDeviceID)))
                {
                    result[new DualKey(evt.StatusHistoryMultiAttribStateID, evt.StatusHistoryDeviceID)].Duration += duration;
                }
                else
                {
                    result.Add(new DualKey(evt.StatusHistoryMultiAttribStateID, evt.StatusHistoryDeviceID), evt);
                    result[new DualKey(evt.StatusHistoryMultiAttribStateID, evt.StatusHistoryDeviceID)].Duration = duration;
                }

                result[new DualKey(evt.StatusHistoryMultiAttribStateID, evt.StatusHistoryDeviceID)].StatusHistoryDate = Day;
                result[new DualKey(evt.StatusHistoryMultiAttribStateID, evt.StatusHistoryDeviceID)].StatusHistoryEndDate = DateTime.MinValue;
            }

            return result.Values.ToList();
        }

        static List<StatusHistoryStat> StatListToStat(List<StatusHistoryStatList> events, StatusHistoryStatParam Params)
        {
            StatusHistoryStat item = new StatusHistoryStat();
            List<StatusHistoryStat> result = new List<StatusHistoryStat>();

            for (int i = 0; i < events.Count; i++)
            {
                item = new StatusHistoryStat();
                item.Count = events[i].Duration;

                if(Params.TimeMode==1) item.Day = events[i].StatusHistoryDate;
                else if (Params.TimeMode == 2) item.Month = events[i].StatusHistoryDate.Month;
                if (Params.TimeMode == 2 || Params.TimeMode == 3) item.Year = events[i].StatusHistoryDate.Year;

                item.AlarmDescr = events[i].AttribName + ": " + events[i].MultiAttribStateName;
                if (Params.GroupMode == 2) item.DeviceName = events[i].DeviceName;
                else if (Params.GroupMode == 3) item.DeviceTypeName = events[i].DeviceTypeName;
                else if (Params.GroupMode == 4) item.DeviceModelName = events[i].DeviceModelName;
                else if (Params.GroupMode == 5) item.LocationName = events[i].LocationName;
                else if (Params.GroupMode == 6) item.SiteName = events[i].SiteName;
                    
                result.Add(item);
            }

            result = result.GroupBy(l => new
            {
                l.Year,
                l.Month,
                l.Day,
                l.AlarmDescr,
                l.DeviceName,
                l.DeviceTypeName,
                l.DeviceModelName,
                l.LocationName,
                l.SiteName
            }).Select(lg => new StatusHistoryStat()
            {
                Year = lg.Key.Year,
                Month = lg.Key.Month,
                Day = lg.Key.Day,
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

            return result;
        }

        public static List<StatusHistoryStat> GetStats(List<StatusHistoryStatList> status, StatusHistoryStatParam Params)
        {
            DateTime day;
            DateTime startDay = Params.DateFrom.Date;
            DateTime endDay = Params.DateTo.Date; //+ new TimeSpan(23, 59, 59);
            List<StatusHistoryStatList> dayEvents = new List<StatusHistoryStatList>();
            List<StatusHistoryStat> result = new List<StatusHistoryStat>();
            List<StatusHistoryStatList> events = new List<StatusHistoryStatList>();

            for (day = startDay; day <= endDay; day = day.AddDays(1))
            {
                dayEvents = GetDayEvents(status, day, Params);
                events.AddRange(dayEvents);
            }

            //System.Diagnostics.Debug.WriteLine("-------------------------------");

            //for (int i = 0; i < events.Count; i++)
            //{
            //    System.Diagnostics.Debug.WriteLine(String.Format("{0} Dev:{1}, AttrSt:{2}, Dur:{3}", events[i].StatusHistoryDate, events[i].StatusHistoryDeviceID, events[i].StatusHistoryMultiAttribStateID, events[i].Duration));
            //}

            return StatListToStat(events, Params);
        }
    }
}
using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class StatusHistoryStatResult
    {
        #region attributes
        List<StatusHistoryStat> _Data;
        String _LineChart;
        String _PieChart;
        #endregion

        #region properties
        public List<StatusHistoryStat> Data
        {
            get { return _Data; }
            set { _Data = value; }
        }
        public String LineChart
        {
            get { return _LineChart; }
            set { _LineChart = value; }
        }
        public String PieChart
        {
            get { return _PieChart; }
            set { _PieChart = value; }
        }
        #endregion
    }
}

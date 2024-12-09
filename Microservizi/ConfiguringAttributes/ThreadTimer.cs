using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Diagnostics;

namespace Landscape.ConfiguringAttributes
{
    public class ThreadTimer
    {
        long Interval;
        bool StopInProgress = false;
        System.Threading.Timer EventTimer;
        public event EventHandler Elapsed;

        public ThreadTimer()
        {
        }

        public ThreadTimer(long Interval)
        {
            this.Interval = Interval;
            
        }

        public void Start()
        {
            StopInProgress = false;
            EventTimer = new System.Threading.Timer(EventTimer_Elapsed, null, Interval, Timeout.Infinite);
        }

        public void Stop()
        {
            StopInProgress = true;
            EventTimer = null;
        }

        private void EventTimer_Elapsed(Object state)
        {
            if (StopInProgress)
                return;

            Stopwatch watch = new Stopwatch();
            watch.Start();

            if (Elapsed != null)
                Elapsed(this, null);

            if (EventTimer != null)
                EventTimer.Change(Math.Max(0, Interval - watch.ElapsedMilliseconds), Timeout.Infinite);
        }

    }
}

using System.Diagnostics;

namespace Rts
{
    public struct ProfileTimer
    {
        public bool active;
        public long startTimestamp;
        public double ticksToMs;
        public double previousMs;

        public void Begin(bool isActive)
        {
            active = isActive;
            previousMs = 0.0;
            if (active)
            {
                ticksToMs = 1000.0 / Stopwatch.Frequency;
                startTimestamp = Stopwatch.GetTimestamp();
            }
            else
            {
                ticksToMs = 0.0;
                startTimestamp = 0;
            }
        }

        public double ElapsedMs()
        {
            if (!active)
            {
                return 0.0;
            }
            return (Stopwatch.GetTimestamp() - startTimestamp) * ticksToMs;
        }

        public double LapMs()
        {
            if (!active)
            {
                return 0.0;
            }
            double nowMs = ElapsedMs();
            double deltaMs = nowMs - previousMs;
            previousMs = nowMs;
            return deltaMs;
        }

        public void RecordLapFloat(ref float outMs)
        {
            if (active)
            {
                outMs = (float)LapMs();
            }
        }

        public void RecordLapDouble(ref double outMs)
        {
            if (active)
            {
                outMs = LapMs();
            }
        }

        public void RecordTotalFloat(ref float outMs)
        {
            if (active)
            {
                outMs = (float)ElapsedMs();
            }
        }

        public void RecordTotalDouble(ref double outMs)
        {
            if (active)
            {
                outMs = ElapsedMs();
            }
        }
    }
}

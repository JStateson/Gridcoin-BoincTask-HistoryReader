using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTHistoryReader
{

    public class cPerformanceData
    {
        public int TotalWorkUnits;
        public int GoodWorkUnits;
        public int BadWorkUnits;

        public int AcceptedWorkUnits;
        public int Interruptions;

        public double MedianInterval;
        public double AverageInterval;
        public double ActiveHours;
        public double ExcludedHours;

        public double WorkUnitsPerHour;
        public double AverageElapsedTime;
        public double StdDevElapsedTime;

        public double ActualWorkUnitsPerHour =>
    ActiveHours + ExcludedHours > 0
        ? GoodWorkUnits / (ActiveHours + ExcludedHours)
        : 0;

        public double ActivePercentage =>
            ActiveHours + ExcludedHours > 0
                ? 100.0 * ActiveHours / (ActiveHours + ExcludedHours)
                : 0;

        public double EffectiveConcurrency =>
            WorkUnitsPerHour * AverageElapsedTime / 3600.0;

        public double ErrorPercentage =>
            TotalWorkUnits > 0
                ? 100.0 * BadWorkUnits / TotalWorkUnits
                : 0;

        public int GetRecommendedBinWidth(ref int displayBinWidth)
        {

            double avgMinutes = AverageElapsedTime / 60.0;

            // Select initial bin width
            double target = avgMinutes * 2.0;

            int initialWidth = ChartSettings.bin_widths
                .Where(x => x >= target)
                .DefaultIfEmpty(ChartSettings.bin_widths.Last())
                .First();

            // Select default display width
            target = avgMinutes * 30.0;

            displayBinWidth = ChartSettings.bin_widths
                .Where(x => x >= target &&
                            x >= initialWidth &&
                            x % initialWidth == 0)
                .DefaultIfEmpty(ChartSettings.bin_widths.Last())
                .First();

            return initialWidth;
        }

    }


    public class MyPerformance
    {
        private readonly List<cSortedData> _sortedData;

        public MyPerformance(List<cSortedData> sortedData)
        {
            _sortedData = sortedData;
        }


        public List<double> GetConcurrencyHistogram(
           int binWidthMinutes,
           ref double average,
           ref double stdDev,
           ref List<DateTime> binDates)
        {
            List<double> results = new List<double>();
            binDates = new List<DateTime>();

            average = 0.0;
            stdDev = 0.0;

            if (binWidthMinutes <= 0)
                throw new ArgumentOutOfRangeException(nameof(binWidthMinutes));

            if (_sortedData == null || _sortedData.Count == 0)
                return results;

            long binWidthSeconds = binWidthMinutes * 60L;

            long firstTime = _sortedData.Min(x => x.time_t_Completed);
            long lastTime = _sortedData.Max(x => x.time_t_Completed);

            long startTime = firstTime - (firstTime % binWidthSeconds);

            int binCount = (int)((lastTime - startTime)
                                 / binWidthSeconds) + 1;

            double[] bins = new double[binCount];
            /*
                        foreach (cSortedData item in _sortedData)
                        {
                            //if (!item.bGood)continue;
                            if (item.dElapsedTime <= 0 ||
                double.IsNaN(item.dElapsedTime) ||
                double.IsInfinity(item.dElapsedTime))
                                continue;

                            int index = (int)((item.time_t_Completed - startTime)
                                              / binWidthSeconds);

                            bins[index] += item.dElapsedTime;
                        }
            */

            foreach (cSortedData item in _sortedData)
            {
                double elapsed = item.dElapsedTime;

                if (elapsed <= 0 ||
                    double.IsNaN(elapsed) ||
                    double.IsInfinity(elapsed))
                    continue;

                double taskEnd = item.time_t_Completed;
                double taskStart = taskEnd - elapsed;

                int firstBin = Math.Max(0,
                    (int)Math.Floor(
                        (taskStart - startTime) / binWidthSeconds));

                int lastBin = Math.Min(binCount - 1,
                    (int)Math.Floor(
                        (taskEnd - startTime) / binWidthSeconds));

                for (int i = firstBin; i <= lastBin; i++)
                {
                    double binStart = startTime + i * binWidthSeconds;
                    double binEnd = binStart + binWidthSeconds;

                    double overlap =
                        Math.Min(taskEnd, binEnd) -
                        Math.Max(taskStart, binStart);

                    if (overlap > 0)
                        bins[i] += overlap;
                }
            }

            for (int i = 0; i < binCount; i++)
            {
                results.Add(bins[i] / binWidthSeconds);

                long binTime = startTime + i * binWidthSeconds;

                binDates.Add(DateTimeOffset
                    .FromUnixTimeSeconds(binTime).LocalDateTime);
            }

            average = results.Average();

            double mean = average;

            stdDev = Math.Sqrt(results.Average(
                x => (x - mean) * (x - mean)));

            return results;
        }

        public cPerformanceData Calculate(double gapMultiplier = 5.0)
        {
            cPerformanceData result = new cPerformanceData();

            result.TotalWorkUnits = _sortedData.Count;

            if (_sortedData.Count < 2)
                return result;

            // Collect positive completion intervals.
            List<double> intervals = new List<double>();

            for (int i = 1; i < _sortedData.Count; i++)
            {
                double gap = _sortedData[i].time_t_Completed -
                             _sortedData[i - 1].time_t_Completed;

                if (gap > 0)
                    intervals.Add(gap);
            }

            if (intervals.Count == 0)
                return result;

            // Establish the normal interval using the median.
            intervals.Sort();

            int mid = intervals.Count / 2;

            double median = intervals.Count % 2 == 0
                ? (intervals[mid - 1] + intervals[mid]) / 2.0
                : intervals[mid];

            result.MedianInterval = median;

            //double maxGap = median * gapMultiplier;
            double averageElapsed = _sortedData
    .Where(x => x.bGood && x.dElapsedTime > 0)
    .Average(x => x.dElapsedTime);

            double maxGap = averageElapsed * gapMultiplier;

            double activeSeconds = 0;
            double excludedSeconds = 0;

            double mean = 0;
            double m2 = 0;

            int acceptedIntervals = 0;
            int n = 0;

            for (int i = 0; i < _sortedData.Count; i++)
            {
                cSortedData item = _sortedData[i];

                if (item.bGood)
                    result.GoodWorkUnits++;
                else
                    result.BadWorkUnits++;

                if (i == 0)
                    continue;

                double gap = item.time_t_Completed -
                             _sortedData[i - 1].time_t_Completed;

                // Detect interruptions.
                if (gap > maxGap)
                {

                    DateTime dt = DateTimeOffset
    .FromUnixTimeSeconds(
        _sortedData[i - 1].time_t_Completed)
    .LocalDateTime;

                    System.Diagnostics.Debug.WriteLine(
                        $"{dt:yyyy-MM-dd HH:mm:ss}  " +
                        $"Gap: {gap / 60.0:F2} minutes");

                    result.Interruptions++;
                    excludedSeconds += gap;
                    continue;
                }

                if (gap < 0)
                    continue;

                activeSeconds += gap;
                acceptedIntervals++;

                // Include time spent on failed work units,
                // but do not count them as successful results.
                if (!item.bGood)
                    continue;

                result.AcceptedWorkUnits++;

                // Welford's algorithm for mean and variance.
                n++;

                double delta = item.dElapsedTime - mean;
                mean += delta / n;

                double delta2 = item.dElapsedTime - mean;
                m2 += delta * delta2;
            }

            result.ActiveHours = activeSeconds / 3600.0;
            result.ExcludedHours = excludedSeconds / 3600.0;

            if (acceptedIntervals > 0)
            {
                result.AverageInterval =
                    activeSeconds / acceptedIntervals;
            }

            if (activeSeconds > 0)
            {
                result.WorkUnitsPerHour =
                    result.AcceptedWorkUnits * 3600.0 /
                    activeSeconds;
            }

            result.AverageElapsedTime = mean;

            if (n > 1)
                result.StdDevElapsedTime = Math.Sqrt(m2 / (n - 1));

            return result;
        }
    }

}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using static BTHistoryReader.BTHistory;
using static System.Windows.Forms.MonthCalendar;

namespace BTHistoryReader
{
    public partial class TPchart : Form
    {
        private List<double> ct;      // completion times in seconds since 1970
        private List<double> it;    // idle time in seconds
       // private List<int> gl;       // group list
       // private cDataName cds;
        private double WORKctStart;   // start time of WORKct in event it is normalized to 0 
        private int iLastIndex;     // index of last time that is <= the lookback limit
        private double[] WORKct;      // completion times in seconds since 1970
        private double[] WORKit;    // idle time in seconds
        private int ValidWork;
        private double AvgGap;
        private double StdGap;
        private double SigGap;
        private int iSig;
        private Series sCT = new Series("CompletionTime");
        private Series sET = new Series("ElapsedTime");
        private Series sCON = new Series("Concurrency");
        static bool bDoingHist = false;
        private long LKBhours = 24;
        private int iBinCnt = 2;   // 2 (show in spinner box) raised to power of 1 (spinner value) 
        private string strStartDT;  // date and time started (x axis origin)
        private double dFirst, dLast;
        List<double> xAxis;
        List<double> yAxis;
        private bool bDoingCredits = false;

        private List<double> _originalHistogram;
        private List<DateTime> _originalBinDates;
        private int _originalBinWidth;

        private void ShowOrHideHist(bool bValue)
        {
            lbBinSize.Visible = bValue;
            tbSpinBinValue.Visible = bValue;
            SpinBin.Visible = bValue;
            bDoingHist = bValue;
            nudConcur.Visible = bValue;
            labConcur.Visible = bValue;
            gboxLKBACK.Visible = !bValue;
        }

        // ctStart if > 0 then setting to 0 for for "now" and positive axis is going back in time
        // did not want to overwrite the data that was passed by reference
        // note there is one more completion time then elapsed time for IDLE but not for elapsed time plots
        // so n (ct) is 1 too big compare to (it)
        // not sure why I did that or how it happened
        private void ID_SaveWorking(int nCT)
        {
            int i, j, n = it.Count;
            nCT--;
            WORKctStart = ct[nCT];
            WORKit = new double[n];
            WORKct = new double[n];
            j = n - 1;
            for (i = 0; i < n; i ++)
            {
                WORKit[i] = it[j];
                WORKct[i] = WORKctStart - ct[nCT - i];
                j--;
            }
            ValidWork = n;
        }

        private void ET_SaveWorking(int n)
        {
            int i;
            WORKit = new double[n];
            WORKct = new double[n];
            WORKctStart = ct[0];
            for (i = 0; i < n; i++)
            {
                WORKct[i] = ct[i];
                WORKit[i] = it[i];
            }
            ValidWork = n;
        }

        // used by idle plot and returns time in seconds
        private double SetLastTimeDisplayed()
        {
            long tMax = LKBhours * 3600;
            int i = 0;
            for (i = 0; i < ValidWork; i++)
            {
                if (WORKct[i] >= tMax) break;
            }
            if (i >= ValidWork)
                i = ValidWork - 1;
            iLastIndex = i;
            return WORKct[i];
        }

        // bin original data then put into working area
        // iBinCnt is the number of bins
        private int NewBins()
        {
            int iPtr=0;   // traverse the entire array
            int iCnt=0;   // number in the current transversal (0..iBinCnt-1)
            int jBinCnt = 0;   //traversal for the working bin
            int nInBin=0; // actual number in bin
            int nExpected = 1 +( ct.Count / iBinCnt);
            if (nExpected < 2) nExpected = 2;   // put this many in each bin
            WORKct = new double[iBinCnt+1];
            WORKit = new double[iBinCnt+1];
            do
            {
                if (iCnt == 0)
                {
                    WORKct[jBinCnt] = 0;
                    WORKit[jBinCnt] = 0;
                    nInBin = 0;  // need to count actual since last bin may not be full;
                }
                WORKct[jBinCnt]+= ct[iPtr];
                WORKit[jBinCnt]+= it[iPtr];
                iPtr++;
                iCnt++;
                nInBin++;
                if(iCnt == nExpected || iPtr == ct.Count)
                {
                    WORKct[jBinCnt] /= nInBin;
                    iCnt = 0;   // start next bin
                    jBinCnt++;
                    nInBin = 0;
                    if (iPtr == ct.Count) break;
                }
            } while (true);
            ValidWork = WORKct.Length;
            for(int i = WORKct.Length-1; i >= 0;i--)
            {
                if (WORKct[i] == 0)
                    ValidWork--;
            }
            // could have a 0 in the last bin due to my expedient algorithm
            return ValidWork;
        }

        public void ShowConcurrencyPlot(ref List<DateTime> binDates, int initialBinWidth, int displayBinWidth)
        {
            // plot of concurrency
            this.Text = $"Concurrency Plot bin width: {displayBinWidth}";
            ShowOrHideHist(true);
            cbWidth.Items.Clear();
            _originalBinWidth = initialBinWidth;
            cbWidth.SelectedIndexChanged -= cbWidth_SelectedIndexChanged;
            foreach (int width in ChartSettings.bin_widths)
            {
                if(width >= initialBinWidth && width % initialBinWidth == 0)    
                    cbWidth.Items.Add(width);

            }
            sCON.ChartType = SeriesChartType.Column;
            sCON.Color = Color.SteelBlue;
            sCON.XValueType = ChartValueType.Double;
            sCON.IsXValueIndexed = false;
            sCON.IsVisibleInLegend = false;
            sCON["PointWidth"] = "0.9";
            _originalBinDates = new List<DateTime>(binDates);
            chart1.Series.Add(sCON);
            //DrawChart(ct, binDates, displayBinWidth, AvgGap, StdGap);
            cbWidth.SelectedIndexChanged += cbWidth_SelectedIndexChanged;
            cbWidth.SelectedItem = displayBinWidth;
        }

        private void DrawChart(
    List<double> histogram,
    List<DateTime> binDates,
    int binWidthMinutes,
    double average,
    double stdDev)
        {
            sCON.Points.Clear();
            DateTime startDate = binDates[0];

            for (int i = 0; i < histogram.Count; i++)
            {
                double elapsedHours = i * binWidthMinutes / 60.0;
                sCON.Points.AddXY(
                    elapsedHours,
                    histogram[i]);
            }

            chart1.Titles.Clear();

            chart1.Titles.Add(
                $"Effective Concurrency ({binWidthMinutes} min)");

            Text = $"Average: {average:F2}   Std Dev: {stdDev:F2}";

            ChartArea area = chart1.ChartAreas[0];

            area.AxisX.Title = $"Elapsed hours (Start: {startDate:MM/dd/yyyy HH:mm})";
            area.AxisX.LabelStyle.Format = "MM/dd HH:mm";

            area.AxisX.Minimum = 0;
            area.AxisX.Maximum = double.NaN;

            area.AxisX.IntervalType = DateTimeIntervalType.Hours;

            double totalHours = histogram.Count * binWidthMinutes / 60.0;

            area.AxisX.Interval = GetXAxisInterval(totalHours);
            area.AxisX.LabelStyle.Interval = area.AxisX.Interval;

            area.AxisY.Title = "Effective concurrency";
            area.AxisY.Minimum = 0;
            

            // Update the horizontal average line
            area.AxisY.StripLines.Clear();

            area.AxisY.StripLines.Add(new StripLine
            {
                Interval = 0,
                IntervalOffset = average,
                StripWidth = 0,
                BorderColor = Color.Red,
                BorderWidth = 2,
                BorderDashStyle = ChartDashStyle.Dash
            });


            area.AxisX.ScaleView.ZoomReset(0);
            area.AxisY.ScaleView.ZoomReset(0);

            area.AxisX.Minimum = double.NaN;
            area.AxisX.Maximum = double.NaN;

            area.AxisY.Minimum = 0;
            area.AxisY.Maximum = double.NaN;

            area.RecalculateAxesScale();

            double binHours = binWidthMinutes / 60.0;

            // Allow enough room for the first and last columns.
            area.AxisX.Minimum = -binHours / 2.0;
            area.AxisX.Maximum = (histogram.Count - 0.5) * binHours;

            // Start the labels at zero.
            area.AxisX.IntervalOffset = binHours / 2.0;
            area.AxisX.LabelStyle.IntervalOffset = binHours / 2.0;

            area.AxisX.IntervalType = DateTimeIntervalType.Hours;


            area.AxisX.LabelStyle.IntervalType = DateTimeIntervalType.Number;

            area.AxisX.LabelStyle.Format = "0.#";
            area.AxisX.LabelStyle.Angle = 0;

            chart1.Invalidate();
        }

        //  microsofts neat charting program
        public TPchart(ref List<double> refCT, ref List<double> refIT, double rAvgGap, double rStdGap, string strProject)
        {
            int i;
            InitializeComponent();
            AvgGap = rAvgGap;
            StdGap = rStdGap;
            ct = refCT;
            it = refIT;
            // cds = refCDS;
            // gl = refGL;
            lbl_sysname.Text = "System: " + strProject;
            ShowOrHideHist(AvgGap == -1);

            labStartTime.Visible = (AvgGap != -1);  // only for plot of idle time
            labYoffset.Visible = (AvgGap != -1);

            if (refIT == null)
            {
                _originalHistogram = new List<double>(ct);
                return;            
            }

            if (AvgGap != -1)
            {   // plotting idle time and the first arg is in seconds, not minutes
                //SaveWorking(ct.Count-1, ct[0]); // since it is difference between ct then there is always one less item
                ID_SaveWorking(ct.Count); // 9/19/2019
                gboxFilter.Text = "Detail Filter (0 is all)";
                this.Text = "Idle Plot";
                i = Convert.ToInt32(StdGap / AvgGap);
                DetailFilter.ValueChanged -= new System.EventHandler(this.DetailFilter_ValueChanged);
                if (i < 1) DetailFilter.Value = 0;
                else if (i < 2) DetailFilter.Value = 1;
                DetailFilter.ValueChanged += new System.EventHandler(this.DetailFilter_ValueChanged);
                iSig = Convert.ToInt32(DetailFilter.Value);
                SetStartTime(WORKctStart);
                DrawCompletion();
                return;
            }
            // plotting elapsed time, first arg is in minutes
            this.Text = "Elapsed Time";
            gboxFilter.Text = "Visual Scaling";
            ET_SaveWorking(ct.Count);
            toolTip1.SetToolTip(DetailFilter, "Change x-axis scale");
            lbSpinFilter.Text = "adj xAxis scale";
            DrawHist();
        }

        private double GetXAxisInterval(double totalHours)
        {
            double[] intervals =
            {
        0.0833333333,  // 5 minutes
        0.25,          // 15 minutes
        0.5,           // 30 minutes
        1, 2, 3, 4, 6, 8, 12,
        24, 48, 72, 96, 168
    };

            double target = totalHours / 10.0;

            foreach (double interval in intervals)
            {
                if (interval >= target)
                    return interval;
            }

            return Math.Ceiling(target / 24.0) * 24.0;
        }


        // uses linux time stuff and I wanted local to match what is displayed by the history tab in boinctasks
        private void SetStartTime(double n)
        {
            System.DateTime dt_1970 = new System.DateTime(1970, 1, 1);
            System.DateTime dt_this = DateTime.SpecifyKind(dt_1970.AddSeconds(n), DateTimeKind.Utc);
            labStartTime.Text = "Start: " +  dt_this.ToLocalTime().ToString();
        }

        // need number of seconds (eventualy) in the lookback but for now just select hours 
        private void GetLKHours()
        {
            LKBhours = Convert.ToInt64(cbHours.Text);
            if (LKBhours < 1) LKBhours = 1;
            // the std and average probably changed

        }

        // avg and std passed into this form will change when the lookback hours are changed
        private void GetChangedStats()
        {
            double avg = 0, rms = 0, std;
            for (int i = 0; i < iLastIndex; i++)
            {
                avg += WORKit[i];
            }
            avg /= iLastIndex;
            for (int i = 0; i < iLastIndex; i++)
            {
                double d = WORKit[i] - avg;
                rms += d * d;
            }
            std = Math.Sqrt(rms / iLastIndex);
            AvgGap = avg;
            StdGap = std;
        }

        // used for x axis only
        private double GetBestScaleingBottom(double a)
        {
            if (a < 100) return 0;
            if (a < 1000) return 100;
            return 1000;
        }

        // used for x axis only
        private double GetBestScaleingUpper(double a)
        {
            double r = 1.0 / (1 + iSig);
            if (a < 10) return Math.Max(a, 10*r);
            if (a < 100) return Math.Max(a,100*r);
            if (a < 1000) return Math.Max(a,1000*r);
            return a;
        }

        // used by idle to truncate outliers when project off line a long time
        private double GetBestYscale(double a)
        {
            double r = 1.0;
            if (a < 10) return Math.Max(a, 10 * r);
            if (a < 100) return Math.Max(a, 100 * r);
            if (a < 1000) return Math.Max(a, 1000 * r);
            if (a < 10000) return Math.Max(a, 10000 * r);
            return a;
        }

        // resize time by number of concurrent tasks
        double dConcurrent = 1;
        double iScaleTime(double l)
        {
            double d = l / dConcurrent;
            return d;
        }

        // this plots our histogram of elapsed time
        private void DrawHist()
        {
            int i, n;
            double d;
            dConcurrent = Convert.ToDouble(nudConcur.Value);
            xAxis = new List<double>();
            yAxis = new List<double>();
            chart1.Series.Add(sET);
            chart1.Series["ElapsedTime"].AxisLabel = "";
            chart1.ChartAreas["ChartArea1"].AxisX.Title = "Elapsed Time(min)";
            chart1.ChartAreas["ChartArea1"].AxisY.Title = "Number Samples";
            lbChart.Text = "Distribution of elapsed time";
            n = ValidWork; // WORKct.Length ;
            for(i = 0; i < n; i++)
            {
                xAxis.Add(iScaleTime(WORKct[i]));
                yAxis.Add(WORKit[i]);
            }
            dLast = GetBestScaleingUpper(xAxis.Last());
            chart1.ChartAreas["ChartArea1"].AxisX.Maximum = dLast;
            dFirst = GetBestScaleingBottom(xAxis.First());
            chart1.ChartAreas["ChartArea1"].AxisX.Minimum = dFirst;
            d = dLast - dFirst;
            d = Math.Floor(Math.Log10(d));
            n = Convert.ToInt32(Math.Pow(10, d));
            chart1.ChartAreas["ChartArea1"].AxisX.Interval = n; 
            //chart1.ChartAreas["ChartArea1"].AxisX.IntervalAutoMode = IntervalAutoMode.VariableCount;
            chart1.Series["ElapsedTime"].Points.DataBindXY(xAxis.ToArray(), yAxis.ToArray());
        }

        // adjustment of filter uses STD to hide small small gaps
        private double GetSigGap()
        {
            if (iSig == 0) return 0;
            return AvgGap + ((iSig-1) * StdGap);
        }


        // this is a plot (histogram) of the gap in completion time
        // if the elapsed time is smaller than the gap, then the gap is project idle time
        //1-jun-2019: simplflying and bug fix as outliers can hide all useful data when project down for hours.
        private void DrawCompletion()
        {
            xAxis = new List<double>();
            yAxis = new List<double>();
            double d;
            double tMinutes;    // total minutes
            double tHours;
            double tSecs, tMax;
            double dSum = 0;
            int iStartIndex;
            long iStartValue;
            int i, n = ct.Count -1;

            chart1.Series.Add(sCT);
            chart1.Series["CompletionTime"].LegendText = "Idle Time (minutes)";

            //normalized(already) and stop after 24 or specified hours.  probably could use binary search here
            tSecs = SetLastTimeDisplayed();
            tMinutes = (tSecs / 60.0);
            tHours = tSecs / 3600;
            SigGap = GetSigGap();
            chart1.ChartAreas["ChartArea1"].AxisX.Maximum = (tHours == 0) ? 1 : tHours;
            chart1.ChartAreas["ChartArea1"].AxisX.Minimum = -2; // was -2
            chart1.ChartAreas["ChartArea1"].AxisX.IntervalAutoMode = IntervalAutoMode.VariableCount;
            TryTruncate();

            //chart1.Series["CompletionTime"].MarkerSize = 1;
            // chart1.ChartAreas["ChartArea1"].AxisX.IsLabelAutoFit = true;


            for ( i = 0; i < iLastIndex; i++)
            {
                d = Convert.ToDouble(WORKct[i]);
                d /= 3600;  // xAxis to be hours behind us
                xAxis.Add( d);
                d = WORKit[i];  // seconds between completions "idle " time 
                if (d < SigGap) d = 0; 
                d = d / 60.0;
                // log scale is screwed with 0, not worth fixing
                yAxis.Add(d);    // want minutes for y axis
            }

            chart1.Series["CompletionTime"].Points.DataBindXY(xAxis.ToArray(), yAxis.ToArray());
            chart1.ChartAreas["ChartArea1"].AxisY.Crossing = -1;
            //chart1.ChartAreas["ChartArea1"].AxisX.Crossing = -1;
        }

        // following two programs redraw the graphcs when changes to the data require it
        private void DrawIdleChanged()
        {
            chart1.Series.Remove(sCT);
            DrawCompletion();
        }

        private void DrawHistChanged()
        {
            chart1.Series.Remove(sET);
            if (NewBins() > 0)
                DrawHist();
        }

        // changed the filter value so need to either recalculate the whole graph
        // or change scale factors
        private void DetailFilter_ValueChanged(object sender, EventArgs e)
        {
            double d;
            int n;
            iSig = Convert.ToInt32(DetailFilter.Value);
            if (bDoingHist)
            {
                dLast = GetBestScaleingUpper(xAxis.Last());
                chart1.ChartAreas["ChartArea1"].AxisX.Maximum = dLast;
                dFirst = GetBestScaleingBottom(xAxis.First());
                chart1.ChartAreas["ChartArea1"].AxisX.Minimum = dFirst;
                d = dLast - dFirst;
                d = Math.Floor(Math.Log10(d));
                n = Convert.ToInt32(Math.Pow(10, d));
                chart1.ChartAreas["ChartArea1"].AxisX.Interval = n;
                return; //there was no need to recaculate the enter ET plot
            }
            //TODO: the following needs to be change to avoid a total recalculate
            DrawIdleChanged();
        }

        private void TPchart_FormClosing(object sender, FormClosingEventArgs e)
        {
            chart1.Series.Remove(sCT);
            chart1.Series.Remove(sET);
        }

        // this only applies to Idle plots as it is hidden for elapsed time
        private void cbHours_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetLKHours();
            SetLastTimeDisplayed();
            GetChangedStats();
            DrawIdleChanged();
        }

        // implemented exponential type of filter change.
        private void SpinBin_ValueChanged(object sender, EventArgs e)
        {
            int i = Convert.ToInt32(SpinBin.Value);
            int j = Convert.ToInt32( Math.Pow(2.0, i));
            tbSpinBinValue.Text = j.ToString();
            iBinCnt = j;
            if (bDoingHist) DrawHistChanged();
            else DrawIdleChanged();
        }

        private void cboxLOG_CheckedChanged(object sender, EventArgs e)
        {
            //chart1.ChartAreas["ChartArea1"].AxisY.IsLogarithmic = cboxTruncate.Text
            //would have worked nicely but I didnt come up with a good idea on how to handle zero values.
        }

        // simple traversal of list to find biggers.  Since sorted, could have used binary search.
        private double FindLargest()
        {
            SetLastTimeDisplayed();    // search no further than this
            double dBig = -1;
            for(int i = 0; i < iLastIndex; i++)
            {
                dBig = Math.Max(dBig, WORKit[i]);
            }
            return dBig;
        }

        // try to truncate series, but only if needed to be truncated.
        private void TryTruncate()
        {
            if (cboxTruncate.Checked)
            {
                double dMinutesTrunc = Convert.ToDouble(tBoxTruncValue.Text);
                double dBiggie = FindLargest();
                if (dBiggie > 60 * dMinutesTrunc)
                    chart1.ChartAreas["ChartArea1"].AxisY.Maximum = Convert.ToDouble(dMinutesTrunc);
                else
                    chart1.ChartAreas["ChartArea1"].AxisY.Maximum = double.NaN;
            }
            else
                chart1.ChartAreas["ChartArea1"].AxisY.Maximum = double.NaN;
        }

        private void cboxTruncate_CheckedChanged(object sender, EventArgs e)
        {
            //double dlast = chart1.ChartAreas["ChartArea1"].AxisY.Maximum;
            TryTruncate();
        }

        private List<double> RebinHistogram(
    int newBinWidth,
    ref List<DateTime> binDates,
    ref double average,
    ref double stdDev)
        {
            List<double> results = new List<double>();
            binDates = new List<DateTime>();

            average = 0;
            stdDev = 0;

            if (newBinWidth < _originalBinWidth ||
                newBinWidth % _originalBinWidth != 0)
            {
                throw new ArgumentException("Invalid bin width");
            }

            if (_originalHistogram.Count == 0)
                return results;

            int factor = newBinWidth / _originalBinWidth;
            long widthSeconds = newBinWidth * 60L;

            // Group original bins by the new time boundaries
            var groups = Enumerable.Range(0, _originalHistogram.Count)
                .GroupBy(i =>
                {
                    long t = new DateTimeOffset(_originalBinDates[i])
                        .ToUnixTimeSeconds();

                    return t - (t % widthSeconds);
                })
                .OrderBy(g => g.Key);

            foreach (var group in groups)
            {
                double sum = group.Sum(i => _originalHistogram[i]);

                results.Add(sum / factor);

                binDates.Add(DateTimeOffset
                    .FromUnixTimeSeconds(group.Key).LocalDateTime);
            }

            average = results.Average();

            double mean = average;

            stdDev = Math.Sqrt(results.Average(
                x => (x - mean) * (x - mean)));

            return results;
        }

        private void cbWidth_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cbWidth.SelectedItem == null)
                return;

            int binWidth = Convert.ToInt32(cbWidth.SelectedItem);

            double average = 0;
            double stdDev = 0;
            List<DateTime> binDates = null;

            List<double> histogram = RebinHistogram(
                binWidth, ref binDates, ref average, ref stdDev);

            DrawChart(histogram, binDates, binWidth, average, stdDev);
        }

        private void nudConcur_ValueChanged(object sender, EventArgs e)
        {
            if (bDoingHist) DrawHistChanged();
            else DrawIdleChanged();
        }
    }
}

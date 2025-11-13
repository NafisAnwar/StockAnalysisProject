//COP4365 - Stock Analysis Project 2 - Nafis Anwar (U20920991)

//this form displays a single stock's candlestick chart (OHLC) and volume chart
//it handles loading the CSV data, filtering by date range, and refreshing the display, with the chart using data binding

//namespaces and libraries used:
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace NafisAnwar_StockAnalysisProject2 //project namespace
{
    public partial class Form_Display : Form //main display form for the individual charts
    {
        
        private readonly StockReader stockReader = new StockReader(); //csv reader and filter 
        private List<Candlestick> allCandlesticks = new List<Candlestick>(); //dataset from file
        private string filePath = string.Empty; //currently loaded csv file path
        private readonly BindingSource candlestickBindingSource = new BindingSource(); //binding source; binds filtered data to chart

        ///create a display form with a date window
        public Form_Display(string filePath, DateTime startDate, DateTime endDate) //pre-loaded stock constructor
        {
            InitializeComponent(); //initialize designer components
            InitChartAppearance(); //set up chart areas and series

            this.filePath = filePath; //save the file path
            dateTimePicker_StartDate.Value = startDate; //set the start date picker
            dateTimePicker_EndDate.Value = endDate; //set the end date picker

            allCandlesticks = LoadTicker(filePath); //read all data from csv
            openFileDialog_LoadTicker.FileName = filePath; //remember the file name in dialog

            SetDefaultDateRangeFromData(allCandlesticks); //configure date pickers based on data range
            RefreshDisplay(); //render the chart with initial data
        }

        ///blank form which uses loadticker then hits refreshs
        public Form_Display() //default constructor
        {
            InitializeComponent(); //initialize designer components
            InitChartAppearance(); //set up chart areas and series
        }

        ///ensure a chart area exists
        private ChartArea EnsureArea(string name) //get/create chart area by name
        {
            var area = chart_OHLCV.ChartAreas.FindByName(name); //look for existing area

            if (area == null) //if not found
            {
                area = new ChartArea(name); //create area
                chart_OHLCV.ChartAreas.Add(area); //add to chart
            }
            return area; //return area
        }

        ///ensure a series exists, with right type, area, and binding
        private Series EnsureSeries(string name, SeriesChartType type, string chartArea) //get/create series 
        {
            var s = chart_OHLCV.Series.FindByName(name); //look for existing series
            if (s == null) //if not found
            {
                s = new Series(name); //create new series
                chart_OHLCV.Series.Add(s); //add to chart
            }

            s.ChartType = type; //set the chart type (candlestick or column)
            s.ChartArea = chartArea; //assign to chart area
            s.XValueType = ChartValueType.DateTime; //x-axis with dates
            s.IsXValueIndexed = true; //remove weekend/holiday gaps per requirement
            s.YValuesPerPoint = (type == SeriesChartType.Candlestick) ? 4 : 1; //4 values for OHLC, 1 for volume
            return s; //return the configured series
        }

        ///chart appearance
        private void InitChartAppearance() //configure all chart visuals
        {
            chart_OHLCV.TextAntiAliasingQuality = TextAntiAliasingQuality.High; //text rendering
            chart_OHLCV.Padding = new Padding(0, 6, 0, 0); //padding for spacing

            //areas
            var caOHLC = EnsureArea("OHLC"); //get/create OHLC chart area
            var caVolume = EnsureArea("Volume"); //get/create volume chart area

            caOHLC.Position = new ElementPosition(5, 18, 92, 48); //position OHLC and title space
            caVolume.Position = new ElementPosition(5, 68, 92, 28); //position volume area below

            //align X axes so the grids line up
            caVolume.AlignWithChartArea = caOHLC.Name; //stablizie volume x-axis with OHLC

            caOHLC.AxisX.LabelStyle.Format = "MM/dd/yyyy"; //full date format for OHLC
            caVolume.AxisX.LabelStyle.Format = "MM/dd"; //short date format for volume
            caOHLC.AxisX.IntervalAutoMode = IntervalAutoMode.VariableCount; //auto-adjust date spacing

            caOHLC.AxisX.MajorGrid.LineDashStyle = ChartDashStyle.Dot; //dotted vertical gridlines
            caOHLC.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dot; //dotted horizontal gridlines
            caVolume.AxisX.MajorGrid.Enabled = false; //no gridlines on volume x-axis
            caVolume.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dot; //dotted gridlines for volume y-axis

            //series
            var sCandle = EnsureSeries("Candle", SeriesChartType.Candlestick, "OHLC"); //create candlestick series
            var sVol = EnsureSeries("Volume", SeriesChartType.Column, "Volume"); //create volume bar series

            //candlestick
            sCandle["ShowOpenClose"] = "Both"; //show both open and close markers
            sCandle["OpenCloseStyle"] = "Triangle"; //triangle markers
            sCandle["PriceUpColor"] = "LimeGreen"; //green for up candles 
            sCandle["PriceDownColor"] = "Red"; //red for down candles

            sVol.YValuesPerPoint = 1; //volume has single value per bar

            chart_OHLCV.Legends.Clear(); //remove legend
        }

        ///handles Load Ticker button click which leads to opening of file dialog
        private void button_LoadTicker_Click(object sender, EventArgs e) //load button clicked
        {
            openFileDialog_LoadTicker.FileName = string.Empty; //clear previous file's name
            openFileDialog_LoadTicker.ShowDialog(this); //show file selection dialog box
        }

        ///handles file dialog by loading the selected CSV and displays it
        private void openFileDialog_LoadTicker_FileOk(object sender, System.ComponentModel.CancelEventArgs e) //file selected in dialog
        {
            filePath = openFileDialog_LoadTicker.FileName; //save selected file path
            allCandlesticks = LoadTicker(filePath); //read candlesticks from file
            SetDefaultDateRangeFromData(allCandlesticks); //update date pickers to match data
            RefreshDisplay(); //update chart display
        }

        ///handles refresh button where it updates chart with current date 
        private void button_Refresh_Click(object sender, EventArgs e) => RefreshDisplay(); //update display

        ///handles chart click event
        private void chart_OHLCV_Click(object sender, EventArgs e) {} //if chart clicked

        ///handles form load event and initializes chart and displays data if available
        private void Form_Display_Load(object sender, EventArgs e) //form loading
        {
            InitChartAppearance(); //ensure chart is configured
            if (allCandlesticks != null && allCandlesticks.Count > 0) //if we have data we display it
                RefreshDisplay(); 
        }

        ///load and return all candlesticks from a CSV
        private List<Candlestick> LoadTicker(string path) => stockReader.ReadCsv(path); //pass to reader

        ///filter by date, normalize Y, bind both series, and set titles
        private void RefreshDisplay() //update chart with filtered data
        {
            if (allCandlesticks == null || allCandlesticks.Count == 0) //no data loaded
            {
                chart_OHLCV.Series["Candle"].Points.Clear(); //clear candlestick points
                chart_OHLCV.Series["Volume"].Points.Clear(); //clear volume points
                chart_OHLCV.Titles.Clear(); //clear titles
                return; //nothing to display
            }

            var start = dateTimePicker_StartDate.Value.Date; //get start date 
            var end = dateTimePicker_EndDate.Value.Date; //get end date 
            if (start > end) (start, end) = (end, start); //swap if user entered backwards

            var filtered = stockReader.FilterByDate(allCandlesticks, start, end); //get data in range

            string ticker = string.IsNullOrWhiteSpace(filePath) //extract ticker name
                ? "(unsaved)" //fallback if no file
                : Path.GetFileNameWithoutExtension(filePath); //get filename without extension

            chart_OHLCV.Titles.Clear(); //remove old titles

            string titleText = //build title
                $"{ticker}{Environment.NewLine}{Environment.NewLine}" + //ticker name
                $"{start:M/d/yyyy} \u2013 {end:M/d/yyyy}"; //date range

            var title = new Title(titleText) //title object
            {
                Docking = Docking.Top, //dock at top
                DockedToChartArea = "OHLC", //associate with OHLC area
                IsDockedInsideChartArea = false, //place outside the plot area
                Alignment = ContentAlignment.MiddleCenter, //center horizontally
                DockingOffset = 0 //no offset
            };

            chart_OHLCV.Titles.Add(title); //add title to chart


            stockReader.GetYAxisRange(filtered, out double minY, out double maxY); //compute range with ±2% padding
            var caOHLC = chart_OHLCV.ChartAreas["OHLC"]; //get OHLC chart area
            caOHLC.AxisY.Minimum = minY; //set y-axis minimum
            caOHLC.AxisY.Maximum = maxY; //set y-axis maximum


            var sCandle = chart_OHLCV.Series["Candle"]; //get candlestick series
            var sVol = chart_OHLCV.Series["Volume"]; //get volume series

            sCandle.XValueMember = nameof(Candlestick.Date); //bind x-axis to Date property
            sCandle.YValueMembers = //bind y-values to OHLC properties (order matters!)
                $"{nameof(Candlestick.High)},{nameof(Candlestick.Low)},{nameof(Candlestick.Open)},{nameof(Candlestick.Close)}";

            sVol.XValueMember = nameof(Candlestick.Date); //bind volume x-axis to date
            sVol.YValueMembers = nameof(Candlestick.Volume); //bind y-axis to volume property

            candlestickBindingSource.DataSource = filtered; //set binding source to filtered data
            chart_OHLCV.DataSource = candlestickBindingSource; //connect chart to binding source
            chart_OHLCV.DataBind(); //perform data binding operation
        }

        ///clamp date pickers to the data range and choose an early time/window
        private void SetDefaultDateRangeFromData(List<Candlestick> rows) //configure date pickers from data
        {
            if (rows == null || rows.Count == 0) return; //no data to analyze

            var min = rows.First().Date.Date; //earliest date in dataset
            var max = rows.Last().Date.Date; //latest date in dataset

            dateTimePicker_StartDate.MinDate = min; //set minimum selectable start date
            dateTimePicker_StartDate.MaxDate = max; //set maximum selectable start date
            dateTimePicker_EndDate.MinDate = min; //set minimum selectable end date
            dateTimePicker_EndDate.MaxDate = max; //set maximum selectable end date

            double spanDays = (max - min).TotalDays; //total days in dataset
            var start = min; //default to earliest date
            var end = //choose appropriate end date
                spanDays >= 30 ? min.AddDays(30) : //30 days if data spans that long
                spanDays >= 10 ? min.AddDays(10) : //10 days if shorter
                max; //entire dataset if very short

            if (end > max) end = max; //cap at latest date

            dateTimePicker_StartDate.Value = start; //set start picker value
            dateTimePicker_EndDate.Value = end; //set end picker value
        }
    }
}

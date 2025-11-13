//COP4365 - Stock Analysis Project 1 - Nafis Anwar (U20920991)

//namespaces and libraries used:

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NafisAnwar_StockAnalysisProject2 
{
    public partial class Form_MainDisplay : Form  
    {
        private readonly StockReader _reader = new StockReader(); //csv reader and helpers
        private List<Candlestick> _allRows = new List<Candlestick>(); //main list
        private BindingList<Candlestick> _viewRows = new BindingList<Candlestick>(); //filtered list bound to grid


        /// sets up our basic bindings and default dates and chart series/areas were configured using the designer

        public Form_MainDisplay() //form constructor
        {
            InitializeComponent(); //build controls from designer

            dataGridView_OHLCV.AutoGenerateColumns = true; //auto columns generated from designer using candlestick properties
            dataGridView_OHLCV.ReadOnly = true; //make sure this is view only
            dataGridView_OHLCV.DataSource = _viewRows; //here we bind an empty list to start

            if (comboBox_Period.Items.Count == 0) //load daily files first 
                comboBox_Period.Items.AddRange(new object[] { "Daily", "Weekly", "Monthly" }); //add three options
            comboBox_Period.SelectedIndex = 0; //default to daily

            dateTimePicker_StartDate.Value = new DateTime(2021, 1, 1); //preset value for start date
            dateTimePicker_EndDate.Value = DateTime.Today; //preset value for end data
        }

        /// opens a file dialog in "Stock Data", reads the .csv, then filters the data, normalizes the data and then displays the data

        private void button_LoadTicker_Click(object sender, EventArgs e) //click handler for Load Ticker
        {
            string stockDataDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Stock Data"); //preferred folder

            using (var dlg = new OpenFileDialog()) //create file dialog
            {
                dlg.Title = "select stock csv"; //title 
                dlg.InitialDirectory = Directory.Exists(stockDataDir) ? stockDataDir : AppDomain.CurrentDomain.BaseDirectory; //start folder
                dlg.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*"; //filter to csv by default

                if (dlg.ShowDialog(this) == DialogResult.OK) //user picks a file here
                {
                    _allRows = _reader.ReadCsv(dlg.FileName); //read everything and anything 
                    SetPickerRangeFromData(_allRows); //lock the pickers
                    Refresh_Data(); //filter then normalize then display
                }
            }
        }

        /// applies the filter/normalize/display again using the current pickers

        private void button_Refresh_Click(object sender, EventArgs e) //click event; for Refresh
        {
            Refresh_Data(); //refresh
        }

        private void comboBox_Period_SelectedIndexChanged(object sender, EventArgs e) //period selection changed
        {
            //nothing here 
        }

        private void dateTimePicker_StartDate_ValueChanged(object sender, EventArgs e) //start date changed
        {
            Refresh_Data(); //refresh
        }

        private void dateTimePicker_EndDate_ValueChanged(object sender, EventArgs e) //end date changed
        {
            Refresh_Data(); //refresh
        }

        /// filters all the rows by the dates and binds to the grid in a readable format

        private void ApplyFilter() //sort _allRows by picker dates and then bind to the grid
        {
            var filtered = _reader.FilterByDate(_allRows, dateTimePicker_StartDate.Value, dateTimePicker_EndDate.Value); //compute the subset
            _viewRows = new BindingList<Candlestick>(filtered); //binding list 
            dataGridView_OHLCV.DataSource = _viewRows; //rebind to the grid
            FormatGridColumns(); //apply the date-price-volume formats
        }


        /// computes the y-axis bounds from the filtered rows and applies them to the OHLC chart area

        private void ApplyNormalize() //set axis Y min/max with +-2% padding
        {
            _reader.GetYAxisRange(_viewRows.ToList(), out double minY, out double maxY); //get bounds from the data

            if (_viewRows.Count == 0) return; //no data so it is set to nothing

            var area = chart_Stock.ChartAreas["ChartArea_OHLC"]; //reference the top chart area
            area.AxisY.Minimum = minY; //apply the minY
            area.AxisY.Maximum = maxY; //apply the maxY
        }

        /// binds the filtered rows to both our series and then draws the chart again

        private void ApplyDisplay() //bind series and redraw chart
        {
            chart_Stock.DataSource = _viewRows.ToList(); //chart's data source is a filtered list

            var sPrice = chart_Stock.Series["Series_OHLC"]; //price series candlestick
            sPrice.ChartArea = "ChartArea_OHLC"; //top area of UI
            sPrice.XValueMember = "Date"; //x axis is set as the date
            sPrice.YValueMembers = "High,Low,Open,Close"; //y members in our required order

            var sVol = chart_Stock.Series["Series_Volume"]; //volume series
            sVol.ChartArea = "ChartArea_Volume"; //bottom area
            sVol.XValueMember = "Date"; //x axis = date
            sVol.YValueMembers = "Volume"; //y = volume

            chart_Stock.DataBind(); //apply bindings and then render to display the data
        }

        /// refresh will filter then normalize then display the data

        private void Refresh_Data() //used by buttons and pickers
        {
            ApplyFilter(); //filter
            ApplyNormalize(); //normalize
            ApplyDisplay(); //display
        }

        /// sets the min/max on data pickers to match the data and sets thge values inside the range

        private void SetPickerRangeFromData(List<Candlestick> rows) //sync the DateTimePickers with dataset range
        {
            if (rows == null || rows.Count == 0) return; //no rows then skip

            var min = rows.First().Date; //earliest date
            var max = rows.Last().Date; //latest date

            dateTimePicker_StartDate.MinDate = min; //limit start_min
            dateTimePicker_StartDate.MaxDate = max; //limit start_max
            dateTimePicker_EndDate.MinDate = min; //limit end_min
            dateTimePicker_EndDate.MaxDate = max; //limit the end_max

            if (dateTimePicker_StartDate.Value < min || dateTimePicker_StartDate.Value > max) //set start 
                dateTimePicker_StartDate.Value = min; 
            if (dateTimePicker_EndDate.Value < min || dateTimePicker_EndDate.Value > max) //set end
                dateTimePicker_EndDate.Value = max; 
        }

        /// formats date, price and volume columns 
        private void FormatGridColumns() //grid formatting
        {
            if (dataGridView_OHLCV.Columns.Contains("Date")) //check if date column exists
                dataGridView_OHLCV.Columns["Date"].DefaultCellStyle.Format = "MM/dd/yyyy"; //format to month-day-year

            const string priceFmt = "0.##"; //set to 2 decimal places max
            if (dataGridView_OHLCV.Columns.Contains("Open")) dataGridView_OHLCV.Columns["Open"].DefaultCellStyle.Format = priceFmt; //open
            if (dataGridView_OHLCV.Columns.Contains("High")) dataGridView_OHLCV.Columns["High"].DefaultCellStyle.Format = priceFmt; //high
            if (dataGridView_OHLCV.Columns.Contains("Low")) dataGridView_OHLCV.Columns["Low"].DefaultCellStyle.Format = priceFmt; //low
            if (dataGridView_OHLCV.Columns.Contains("Close")) dataGridView_OHLCV.Columns["Close"].DefaultCellStyle.Format = priceFmt; //close

            if (dataGridView_OHLCV.Columns.Contains("Volume")) //check if volume column exists
                dataGridView_OHLCV.Columns["Volume"].DefaultCellStyle.Format = "N0"; //use the thousands separators
        }

        private void Form_MainDisplay_Load(object sender, EventArgs e)
        {

        }
    }
}
//COP4365 - Stock Analysis Project 2 - Nafis Anwar (U20920991)

//this is the main home form for the application
//it allows users to select start/end dates and load multiple stock .CSV files


//namespaces and libraries used:

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NafisAnwar_StockAnalysisProject2 //project namespace
{
    ///main home form that serves as the ticker selector with date range selection
    public partial class Form_home : Form //main entry form
    {
        ///constructor initializes the form and sets default date values
        public Form_home() //default constructor
        {
            InitializeComponent(); //initialize designer components

            //set default dates: start = 1 month ago, end = today
            dateTimePicker_StartDate.Value = DateTime.Today.AddMonths(-1); //preset start date to last month 
            dateTimePicker_EndDate.Value = DateTime.Today; //preset end date to today
        }

        ///handles the form load event if needed
        private void Form_home_Load(object sender, EventArgs e) 
        {
            //placeholder; no use now, was done in designer
        }

        ///handles label click event 
        private void label__Click(object sender, EventArgs e) 
        {
            //placeholder; no use now, was done in designer
        }

        ///handles file dialog event - validates dates and opens display forms
        private void openFileDialog_LoadTicker_FileOk(object sender, CancelEventArgs e) //files selected in dialog box
        {
            var start = dateTimePicker_StartDate.Value.Date; //get start date (date only, no time)
            var end = dateTimePicker_EndDate.Value.Date; //get end date (date only, no time)

            //open a display window per CSV
            foreach (var path in openFileDialog_LoadTicker.FileNames) //iterate through each selected file
            {
                var frm = new Form_Display(path, start, end); //create display form with file and date range
                frm.Show(); //show form 
            }
        }

        ///handles Load Tickers button click
        private void button_LoadTickers_Click(object sender, EventArgs e) //load button clicked
        {
            openFileDialog_LoadTicker.FileName = string.Empty; // clear old filename from previous selection
            openFileDialog_LoadTicker.ShowDialog(this); // show file selection dialog box
        }
    }
}
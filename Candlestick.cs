// COP4365 - Stock Analysis Project 2 - Nafis Anwar (U20920991)

//For this project, the Candlestick class is a data container for the provided stock information on a single date. 
//It stores and takes into account the Date, Open, High, Low, Close, and Volume values (prices as decimal, volume as long) 
//and outputs as read-only. 

//namespaces and libraries used:

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace NafisAnwar_StockAnalysisProject2
{
    
    /// represents only one stock bar (OHLCV) where the constructor takes date, open, high, low, close, volume into account 
    /// and stores them as read-only properties
    
    public class Candlestick
    {
        public DateTime Date { get; private set; } //date
        public decimal Open { get; private set; } //open
        public decimal High { get; private set; } //high
        public decimal Low { get; private set; } //low
        public decimal Close { get; private set; } //close
        public long Volume { get; private set; } //volume

        
        /// builds a candlestick from provided values and returns a ready-to-bind row with Date/Open/High/Low/Close/Volume
        
        public Candlestick(DateTime date, decimal open, decimal high, decimal low, decimal close, long volume)
        {
            Date = date; //save date
            Open = open; //save open
            High = high; //save high
            Low = low; //save low
            Close = close; //save close
            Volume = volume; //save volume
        }
    }
}
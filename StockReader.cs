//COP4365 - Stock Analysis Project 2 - Nafis Anwar (U20920991)

//this class is for file i/o and transformations where it reads the .csv then
//converts it to a list of candlesticks, filter by date and finally computes y-axis range

//namespaces and libraries used:

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NafisAnwar_StockAnalysisProject2 //project namespace
{

    /// reads csv files into candlestick rows, filters by date, and computates the y-axis bounds

    public class StockReader //helper/service class
    {

        /// reads a .csv with header (Date,Open,High,Low,Close,Volume) and returns rows sorted by date
        /// returns empty list if file is missing


        public List<Candlestick> ReadCsv(string filePath) //load and parse the candlesticks
        {
            var rows = new List<Candlestick>(); //parsed output

            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath)) return rows; //no file so we get nothing

            try
            {
                using (var sr = new StreamReader(filePath)) //open the file
                {
                    //read first non-empty header line

                    string headerLine = null; //placeholder
                    while (headerLine == null && !sr.EndOfStream) //find a non-empty header
                    {
                        var line = sr.ReadLine(); //read next line
                        if (!string.IsNullOrWhiteSpace(line)) headerLine = line; //keep if it is not empty
                    }
                    if (string.IsNullOrEmpty(headerLine)) return rows; //no header

                    var header = Split(headerLine); //split the header
                    int iDate = Find(header, "date"); //find date index
                    int iOpen = Find(header, "open"); //find open index
                    int iHigh = Find(header, "high"); //find high index
                    int iLow = Find(header, "low"); //find low index
                    int iClose = Find(header, "close"); //find close index
                    int iVolume = Find(header, "volume"); //find volume index
                    if (new[] { iDate, iOpen, iHigh, iLow, iClose, iVolume }.Any(i => i < 0)) return rows; //for any missing columns

                    //read the data lines

                    while (!sr.EndOfStream) //iterate through each rows
                    {
                        var line = sr.ReadLine(); //read one row
                        if (string.IsNullOrWhiteSpace(line)) continue; //skip blank rows

                        var cells = Split(line); //split the row values
                        if (cells.Length < header.Length) continue; //skip disfigured rows 

                        string sDate = Clean(cells[iDate]); //date text
                        string sOpen = Clean(cells[iOpen]); //open text
                        string sHigh = Clean(cells[iHigh]); //high text
                        string sLow = Clean(cells[iLow]); //low text
                        string sClose = Clean(cells[iClose]); //close text
                        string sVol = Clean(cells[iVolume]); //volume text

                        DateTime dt; //parsed date
                        try
                        {
                            dt = Parse_Data(sDate); //parse date using our direct parser (throws on bad input)
                        }
                        catch
                        {
                            continue; //if parsing fails, skip this row
                        }

                        if (!decimal.TryParse(sOpen, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal op)) continue; //open
                        if (!decimal.TryParse(sHigh, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal hi)) continue; //high
                        if (!decimal.TryParse(sLow, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal lo)) continue; //low
                        if (!decimal.TryParse(sClose, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal cl)) continue; //close

                        long vol; //parsed volume
                        if (!long.TryParse(sVol, NumberStyles.Integer, CultureInfo.InvariantCulture, out vol)) //try integer
                        {
                            if (decimal.TryParse(sVol, NumberStyles.Number, CultureInfo.InvariantCulture, out var tmp)) //try decimal volume
                                vol = (long)Math.Round(tmp); //round to achieve volume in our required format

                            else
                                continue; //skip
                        }

                        if (lo > hi) { var t = lo; lo = hi; hi = t; } //swap

                        rows.Add(new Candlestick(dt, op, hi, lo, cl, vol)); //store the new row
                    }
                }
            }
            catch
            {
                return new List<Candlestick>(); //empty list
            }

            return rows.OrderBy(r => r.Date).ToList(); //ensure chronological order
        }


        /// returns rows between start and end inclusive; normalizes to date-only

        public List<Candlestick> FilterByDate(List<Candlestick> source, DateTime start, DateTime end) //date range filter
        {
            if (source == null || source.Count == 0) return new List<Candlestick>(); //no input → empty
            var s = start.Date; //strip time
            var e = end.Date; //strip time
            return source.Where(r => r.Date >= s && r.Date <= e).ToList(); //inclusive filter
        }


        /// finds minimum low and maximum high and adds +-2% as per requirement

        public void GetYAxisRange(List<Candlestick> rows, out double minY, out double maxY) //compute y-axis bounds with padding
        {
            minY = 0; maxY = 0; //defaults
            if (rows == null || rows.Count == 0) return; //no data → keep defaults

            double lo = (double)rows.Min(r => r.Low); //min low
            double hi = (double)rows.Max(r => r.High); //max high
            double span = Math.Max(1e-9, hi - lo); //avoid zero-span
            double pad = span * 0.02; //2% padding

            minY = lo - pad; //lower bound
            maxY = hi + pad; //upper bound
        }

        //helpers for simplicity

        private string[] Split(string line) //csv split and trim data
        {
            return (line ?? string.Empty) //null case
                .Split(',') //split by comma
                .Select(s => s.Trim().Trim('"')) //trim white spaces and surrounding quotes
                .ToArray(); //send to array
        }

        private int Find(string[] header, string name) //find column index by name
        {
            for (int i = 0; i < header.Length; i++) //scan the columns
                if (string.Equals(header[i], name, StringComparison.OrdinalIgnoreCase)) //case-insensitive match
                    return i; //return the index

            return -1; //in the case of not found
        }

        private string Clean(string s) => (s ?? string.Empty).Trim().Trim('"'); //trim 

        private DateTime Parse_Data(string text) //parse date in common formats (throws on failure)
        {
            string[] fmts = { "yyyy-MM-dd", "M/d/yyyy", "MM/dd/yyyy" }; //formats to try parsing in

            foreach (var f in fmts) //test each format
            {
                try
                {
                    return DateTime.ParseExact(text, f, CultureInfo.InvariantCulture); //exact parse
                }
                catch
                {
                    //ignore and try next
                }
            }

            return DateTime.Parse(text, CultureInfo.InvariantCulture); //fallback general parsing (throws if invalid)
        }
    }
}
# StockAnalysisProject
Windows Forms application for visualizing stock OHLC candlesticks and volume

Windows Forms application for visualizing stock OHLC candlesticks and volume using
`System.Windows.Forms.DataVisualization.Charting`.

- Multiple CSVs selectable; each opens in its **own form**.
- **No DataGridView** on display forms (per spec).
- **Data binding** to the chart (P1 requirement kept).
- **Candlesticks on top**, **Volume on bottom**.
- **Normalized Y** range for OHLC with padding.
- **Up candles = green**, **down candles = red**.
- **No legend**; **two-line Title** centered above the plot:
- **Daily** charts show **no weekend/holiday gaps** (indexed X).
- **Refresh** button updates the view **without reloading** the file.

## CSV Naming (Yahoo Finance)
Place files in `Stock Data/` with names like:
- `AAPL-Day.csv`, `AAPL-Week.csv`, `AAPL-Month.csv`

## Build & Run
- **Windows + Visual Studio 2022** (WinForms, .NET Framework)
- Open `NafisAnwar_StockAnalysisProject2.sln`
- Build → Run  
- Use **Load Ticker** → pick CSV(s) → adjust **Start/End Date** → **Refresh**
  
<img width="1288" height="538" alt="image" src="https://github.com/user-attachments/assets/c428c50a-f728-4a92-8ac8-e3deb5338057" />

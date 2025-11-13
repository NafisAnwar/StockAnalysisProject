//COP4365 - Stock Analysis Project 2 - Nafis Anwar (U20920991)

//designer file for Form_Display

namespace NafisAnwar_StockAnalysisProject2
{
    partial class Form_Display
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.label_Start = new System.Windows.Forms.Label();
            this.dateTimePicker_StartDate = new System.Windows.Forms.DateTimePicker();
            this.button_LoadTicker = new System.Windows.Forms.Button();
            this.label_End = new System.Windows.Forms.Label();
            this.dateTimePicker_EndDate = new System.Windows.Forms.DateTimePicker();
            this.button_Refresh = new System.Windows.Forms.Button();
            this.chart_OHLCV = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.openFileDialog_LoadTicker = new System.Windows.Forms.OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)(this.chart_OHLCV)).BeginInit();
            this.SuspendLayout();
            // 
            // label_Start
            // 
            this.label_Start.AutoSize = true;
            this.label_Start.Location = new System.Drawing.Point(26, 16);
            this.label_Start.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_Start.Name = "label_Start";
            this.label_Start.Size = new System.Drawing.Size(114, 25);
            this.label_Start.TabIndex = 0;
            this.label_Start.Text = "Start Date:";
            // 
            // dateTimePicker_StartDate
            // 
            this.dateTimePicker_StartDate.Location = new System.Drawing.Point(150, 14);
            this.dateTimePicker_StartDate.Margin = new System.Windows.Forms.Padding(4);
            this.dateTimePicker_StartDate.Name = "dateTimePicker_StartDate";
            this.dateTimePicker_StartDate.Size = new System.Drawing.Size(396, 31);
            this.dateTimePicker_StartDate.TabIndex = 1;
            // 
            // button_LoadTicker
            // 
            this.button_LoadTicker.Location = new System.Drawing.Point(567, 11);
            this.button_LoadTicker.Margin = new System.Windows.Forms.Padding(4);
            this.button_LoadTicker.Name = "button_LoadTicker";
            this.button_LoadTicker.Size = new System.Drawing.Size(160, 43);
            this.button_LoadTicker.TabIndex = 2;
            this.button_LoadTicker.Text = "Load Ticker";
            this.button_LoadTicker.UseVisualStyleBackColor = true;
            this.button_LoadTicker.Click += new System.EventHandler(this.button_LoadTicker_Click);
            // 
            // label_End
            // 
            this.label_End.AutoSize = true;
            this.label_End.Location = new System.Drawing.Point(746, 17);
            this.label_End.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_End.Name = "label_End";
            this.label_End.Size = new System.Drawing.Size(107, 25);
            this.label_End.TabIndex = 3;
            this.label_End.Text = "End Date:";
            // 
            // dateTimePicker_EndDate
            // 
            this.dateTimePicker_EndDate.Location = new System.Drawing.Point(863, 14);
            this.dateTimePicker_EndDate.Margin = new System.Windows.Forms.Padding(4);
            this.dateTimePicker_EndDate.Name = "dateTimePicker_EndDate";
            this.dateTimePicker_EndDate.Size = new System.Drawing.Size(396, 31);
            this.dateTimePicker_EndDate.TabIndex = 4;
            // 
            // button_Refresh
            // 
            this.button_Refresh.Location = new System.Drawing.Point(1276, 11);
            this.button_Refresh.Margin = new System.Windows.Forms.Padding(4);
            this.button_Refresh.Name = "button_Refresh";
            this.button_Refresh.Size = new System.Drawing.Size(133, 43);
            this.button_Refresh.TabIndex = 5;
            this.button_Refresh.Text = "Refresh";
            this.button_Refresh.UseVisualStyleBackColor = true;
            this.button_Refresh.Click += new System.EventHandler(this.button_Refresh_Click);
            // 
            // chart_OHLCV
            // 
            this.chart_OHLCV.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.chart_OHLCV.Location = new System.Drawing.Point(16, 62);
            this.chart_OHLCV.Margin = new System.Windows.Forms.Padding(4);
            this.chart_OHLCV.Name = "chart_OHLCV";
            this.chart_OHLCV.Size = new System.Drawing.Size(1400, 700);
            this.chart_OHLCV.TabIndex = 6;
            this.chart_OHLCV.Text = "chart1";
            this.chart_OHLCV.Click += new System.EventHandler(this.chart_OHLCV_Click);
            // 
            // openFileDialog_LoadTicker
            // 
            this.openFileDialog_LoadTicker.DefaultExt = "csv";
            this.openFileDialog_LoadTicker.Filter = "CSV files|*.csv|All files|*.*";
            this.openFileDialog_LoadTicker.ReadOnlyChecked = true;
            this.openFileDialog_LoadTicker.RestoreDirectory = true;
            this.openFileDialog_LoadTicker.ShowReadOnly = true;
            this.openFileDialog_LoadTicker.Title = "Select a CSV file";
            this.openFileDialog_LoadTicker.FileOk += new System.ComponentModel.CancelEventHandler(this.openFileDialog_LoadTicker_FileOk);
            // 
            // Form_Display
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1432, 778);
            this.Controls.Add(this.chart_OHLCV);
            this.Controls.Add(this.button_Refresh);
            this.Controls.Add(this.dateTimePicker_EndDate);
            this.Controls.Add(this.label_End);
            this.Controls.Add(this.button_LoadTicker);
            this.Controls.Add(this.dateTimePicker_StartDate);
            this.Controls.Add(this.label_Start);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form_Display";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Stock Display";
            this.Load += new System.EventHandler(this.Form_Display_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chart_OHLCV)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label_Start;
        private System.Windows.Forms.DateTimePicker dateTimePicker_StartDate;
        private System.Windows.Forms.Button button_LoadTicker;
        private System.Windows.Forms.Label label_End;
        private System.Windows.Forms.DateTimePicker dateTimePicker_EndDate;
        private System.Windows.Forms.Button button_Refresh;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart_OHLCV;
        private System.Windows.Forms.OpenFileDialog openFileDialog_LoadTicker;
    }
}

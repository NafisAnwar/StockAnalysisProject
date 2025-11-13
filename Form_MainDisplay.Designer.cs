namespace NafisAnwar_StockAnalysisProject2
{
    partial class Form_MainDisplay
    {

        /// Required designer variable.

        private System.ComponentModel.IContainer components = null;


        /// Clean up any resources being used.

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.dataGridView_OHLCV = new System.Windows.Forms.DataGridView();
            this.panel_Controls = new System.Windows.Forms.Panel();
            this.button_Refresh = new System.Windows.Forms.Button();
            this.button_LoadTicker = new System.Windows.Forms.Button();
            this.dateTimePicker_EndDate = new System.Windows.Forms.DateTimePicker();
            this.dateTimePicker_StartDate = new System.Windows.Forms.DateTimePicker();
            this.label_EndDate = new System.Windows.Forms.Label();
            this.label_StartDate = new System.Windows.Forms.Label();
            this.comboBox_Period = new System.Windows.Forms.ComboBox();
            this.label_Period = new System.Windows.Forms.Label();
            this.chart_Stock = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_OHLCV)).BeginInit();
            this.panel_Controls.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart_Stock)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView_OHLCV
            // 
            this.dataGridView_OHLCV.AllowUserToAddRows = false;
            this.dataGridView_OHLCV.AllowUserToDeleteRows = false;
            this.dataGridView_OHLCV.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView_OHLCV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_OHLCV.Location = new System.Drawing.Point(12, 12);
            this.dataGridView_OHLCV.Name = "dataGridView_OHLCV";
            this.dataGridView_OHLCV.ReadOnly = true;
            this.dataGridView_OHLCV.RowHeadersVisible = false;
            this.dataGridView_OHLCV.RowHeadersWidth = 82;
            this.dataGridView_OHLCV.RowTemplate.Height = 33;
            this.dataGridView_OHLCV.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView_OHLCV.Size = new System.Drawing.Size(718, 290);
            this.dataGridView_OHLCV.TabIndex = 0;
            // 
            // panel_Controls
            // 
            this.panel_Controls.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.panel_Controls.Controls.Add(this.button_Refresh);
            this.panel_Controls.Controls.Add(this.button_LoadTicker);
            this.panel_Controls.Controls.Add(this.dateTimePicker_EndDate);
            this.panel_Controls.Controls.Add(this.dateTimePicker_StartDate);
            this.panel_Controls.Controls.Add(this.label_EndDate);
            this.panel_Controls.Controls.Add(this.label_StartDate);
            this.panel_Controls.Controls.Add(this.comboBox_Period);
            this.panel_Controls.Controls.Add(this.label_Period);
            this.panel_Controls.Location = new System.Drawing.Point(739, 12);
            this.panel_Controls.Name = "panel_Controls";
            this.panel_Controls.Size = new System.Drawing.Size(547, 290);
            this.panel_Controls.TabIndex = 1;
            // 
            // button_Refresh
            // 
            this.button_Refresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_Refresh.Location = new System.Drawing.Point(210, 29);
            this.button_Refresh.Name = "button_Refresh";
            this.button_Refresh.Size = new System.Drawing.Size(170, 52);
            this.button_Refresh.TabIndex = 7;
            this.button_Refresh.Text = "Refresh";
            this.button_Refresh.UseVisualStyleBackColor = true;
            this.button_Refresh.Click += new System.EventHandler(this.button_Refresh_Click);
            // 
            // button_LoadTicker
            // 
            this.button_LoadTicker.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_LoadTicker.Location = new System.Drawing.Point(24, 29);
            this.button_LoadTicker.Name = "button_LoadTicker";
            this.button_LoadTicker.Size = new System.Drawing.Size(170, 52);
            this.button_LoadTicker.TabIndex = 6;
            this.button_LoadTicker.Text = "Load Ticker";
            this.button_LoadTicker.UseVisualStyleBackColor = true;
            this.button_LoadTicker.Click += new System.EventHandler(this.button_LoadTicker_Click);
            // 
            // dateTimePicker_EndDate
            // 
            this.dateTimePicker_EndDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dateTimePicker_EndDate.Location = new System.Drawing.Point(139, 217);
            this.dateTimePicker_EndDate.Name = "dateTimePicker_EndDate";
            this.dateTimePicker_EndDate.Size = new System.Drawing.Size(395, 31);
            this.dateTimePicker_EndDate.TabIndex = 5;
            this.dateTimePicker_EndDate.Value = new System.DateTime(2025, 10, 19, 18, 29, 35, 0);
            this.dateTimePicker_EndDate.ValueChanged += new System.EventHandler(this.dateTimePicker_EndDate_ValueChanged);
            // 
            // dateTimePicker_StartDate
            // 
            this.dateTimePicker_StartDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dateTimePicker_StartDate.Location = new System.Drawing.Point(139, 170);
            this.dateTimePicker_StartDate.Name = "dateTimePicker_StartDate";
            this.dateTimePicker_StartDate.Size = new System.Drawing.Size(395, 31);
            this.dateTimePicker_StartDate.TabIndex = 4;
            this.dateTimePicker_StartDate.Value = new System.DateTime(2021, 1, 1, 0, 0, 0, 0);
            this.dateTimePicker_StartDate.ValueChanged += new System.EventHandler(this.dateTimePicker_StartDate_ValueChanged);
            // 
            // label_EndDate
            // 
            this.label_EndDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label_EndDate.AutoSize = true;
            this.label_EndDate.Location = new System.Drawing.Point(19, 217);
            this.label_EndDate.Name = "label_EndDate";
            this.label_EndDate.Size = new System.Drawing.Size(107, 25);
            this.label_EndDate.TabIndex = 3;
            this.label_EndDate.Text = "End Date:";
            // 
            // label_StartDate
            // 
            this.label_StartDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label_StartDate.AutoSize = true;
            this.label_StartDate.Location = new System.Drawing.Point(19, 170);
            this.label_StartDate.Name = "label_StartDate";
            this.label_StartDate.Size = new System.Drawing.Size(114, 25);
            this.label_StartDate.TabIndex = 2;
            this.label_StartDate.Text = "Start Date:";
            // 
            // comboBox_Period
            // 
            this.comboBox_Period.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.comboBox_Period.FormattingEnabled = true;
            this.comboBox_Period.Items.AddRange(new object[] {
            "Daily",
            "Weekly",
            "Monthly"});
            this.comboBox_Period.Location = new System.Drawing.Point(107, 114);
            this.comboBox_Period.Name = "comboBox_Period";
            this.comboBox_Period.Size = new System.Drawing.Size(121, 33);
            this.comboBox_Period.TabIndex = 1;
            this.comboBox_Period.SelectedIndexChanged += new System.EventHandler(this.comboBox_Period_SelectedIndexChanged);
            // 
            // label_Period
            // 
            this.label_Period.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label_Period.AutoSize = true;
            this.label_Period.Location = new System.Drawing.Point(19, 117);
            this.label_Period.Name = "label_Period";
            this.label_Period.Size = new System.Drawing.Size(80, 25);
            this.label_Period.TabIndex = 0;
            this.label_Period.Text = "Period:";
            // 
            // chart_Stock
            // 
            this.chart_Stock.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            chartArea1.AxisX.IntervalAutoMode = System.Windows.Forms.DataVisualization.Charting.IntervalAutoMode.VariableCount;
            chartArea1.AxisX.LabelStyle.Format = "MM/dd/yyyy";
            chartArea1.AxisX.MajorGrid.LineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.NotSet;
            chartArea1.AxisY.LabelStyle.Format = "0.##";
            chartArea1.Name = "ChartArea_OHLC";
            chartArea2.AxisX.LabelStyle.Format = "MM/dd/YYYY";
            chartArea2.AxisY.LabelStyle.Format = "N0";
            chartArea2.Name = "ChartArea_Volume";
            this.chart_Stock.ChartAreas.Add(chartArea1);
            this.chart_Stock.ChartAreas.Add(chartArea2);
            legend1.Alignment = System.Drawing.StringAlignment.Center;
            legend1.Name = "Legend_OHLC";
            legend1.Title = "OHLC";
            this.chart_Stock.Legends.Add(legend1);
            this.chart_Stock.Location = new System.Drawing.Point(14, 315);
            this.chart_Stock.Name = "chart_Stock";
            series1.ChartArea = "ChartArea_OHLC";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Candlestick;
            series1.CustomProperties = "PriceDownColor=Lime, PriceUpColor=Red";
            series1.Legend = "Legend_OHLC";
            series1.Name = "Series_OHLC";
            series1.XValueMember = "Date";
            series1.XValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.DateTime;
            series1.YValueMembers = "High,Low,Open,Close";
            series1.YValuesPerPoint = 4;
            series1.YValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.Double;
            series2.ChartArea = "ChartArea_Volume";
            series2.Legend = "Legend_OHLC";
            series2.Name = "Series_Volume";
            series2.XValueMember = "Date";
            series2.XValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.DateTime;
            series2.YValueMembers = "Volume";
            series2.YValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.Double;
            this.chart_Stock.Series.Add(series1);
            this.chart_Stock.Series.Add(series2);
            this.chart_Stock.Size = new System.Drawing.Size(1271, 359);
            this.chart_Stock.TabIndex = 2;
            this.chart_Stock.Text = "chart1";
            // 
            // Form_MainDisplay
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1298, 686);
            this.Controls.Add(this.chart_Stock);
            this.Controls.Add(this.panel_Controls);
            this.Controls.Add(this.dataGridView_OHLCV);
            this.Name = "Form_MainDisplay";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Stock Display Form";
            this.Load += new System.EventHandler(this.Form_MainDisplay_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_OHLCV)).EndInit();
            this.panel_Controls.ResumeLayout(false);
            this.panel_Controls.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart_Stock)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView_OHLCV;
        private System.Windows.Forms.Panel panel_Controls;
        private System.Windows.Forms.DateTimePicker dateTimePicker_StartDate;
        private System.Windows.Forms.Label label_EndDate;
        private System.Windows.Forms.Label label_StartDate;
        private System.Windows.Forms.ComboBox comboBox_Period;
        private System.Windows.Forms.Label label_Period;
        private System.Windows.Forms.Button button_Refresh;
        private System.Windows.Forms.Button button_LoadTicker;
        private System.Windows.Forms.DateTimePicker dateTimePicker_EndDate;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart_Stock;
    }
}


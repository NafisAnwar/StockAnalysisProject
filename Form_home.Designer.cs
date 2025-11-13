//COP4365 - Stock Analysis Project 2 - Nafis Anwar (U20920991)

//designer file for Form_home

namespace NafisAnwar_StockAnalysisProject2
{
    partial class Form_home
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
            this.label_End = new System.Windows.Forms.Label();
            this.dateTimePicker_EndDate = new System.Windows.Forms.DateTimePicker();
            this.button_LoadTickers = new System.Windows.Forms.Button();
            this.openFileDialog_LoadTicker = new System.Windows.Forms.OpenFileDialog();
            this.SuspendLayout();
            // 
            // label_Start
            // 
            this.label_Start.AutoSize = true;
            this.label_Start.Location = new System.Drawing.Point(23, 47);
            this.label_Start.Name = "label_Start";
            this.label_Start.Size = new System.Drawing.Size(114, 25);
            this.label_Start.TabIndex = 0;
            this.label_Start.Text = "Start Date:";
            // 
            // dateTimePicker_StartDate
            // 
            this.dateTimePicker_StartDate.Location = new System.Drawing.Point(142, 43);
            this.dateTimePicker_StartDate.Name = "dateTimePicker_StartDate";
            this.dateTimePicker_StartDate.Size = new System.Drawing.Size(399, 31);
            this.dateTimePicker_StartDate.TabIndex = 1;
            // 
            // label_End
            // 
            this.label_End.AutoSize = true;
            this.label_End.Location = new System.Drawing.Point(774, 47);
            this.label_End.Name = "label_End";
            this.label_End.Size = new System.Drawing.Size(107, 25);
            this.label_End.TabIndex = 2;
            this.label_End.Text = "End Date:";
            this.label_End.Click += new System.EventHandler(this.label__Click);
            // 
            // dateTimePicker_EndDate
            // 
            this.dateTimePicker_EndDate.Location = new System.Drawing.Point(886, 47);
            this.dateTimePicker_EndDate.Name = "dateTimePicker_EndDate";
            this.dateTimePicker_EndDate.Size = new System.Drawing.Size(399, 31);
            this.dateTimePicker_EndDate.TabIndex = 3;
            // 
            // button_LoadTickers
            // 
            this.button_LoadTickers.Location = new System.Drawing.Point(577, 43);
            this.button_LoadTickers.Name = "button_LoadTickers";
            this.button_LoadTickers.Size = new System.Drawing.Size(157, 36);
            this.button_LoadTickers.TabIndex = 4;
            this.button_LoadTickers.Text = "Load Tickers";
            this.button_LoadTickers.UseVisualStyleBackColor = true;
            this.button_LoadTickers.Click += new System.EventHandler(this.button_LoadTickers_Click);
            // 
            // openFileDialog_LoadTicker
            // 
            this.openFileDialog_LoadTicker.DefaultExt = "CSV";
            this.openFileDialog_LoadTicker.FileName = "openFileDialog1";
            this.openFileDialog_LoadTicker.Filter = "All|*.csv|Month|*-Month.csv|Week|*-Week.csv|Day|*-Day.csv";
            this.openFileDialog_LoadTicker.FilterIndex = 4;
            this.openFileDialog_LoadTicker.Multiselect = true;
            this.openFileDialog_LoadTicker.ReadOnlyChecked = true;
            this.openFileDialog_LoadTicker.RestoreDirectory = true;
            this.openFileDialog_LoadTicker.ShowReadOnly = true;
            this.openFileDialog_LoadTicker.FileOk += new System.ComponentModel.CancelEventHandler(this.openFileDialog_LoadTicker_FileOk);
            // 
            // Form_home
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1316, 117);
            this.Controls.Add(this.button_LoadTickers);
            this.Controls.Add(this.dateTimePicker_EndDate);
            this.Controls.Add(this.label_End);
            this.Controls.Add(this.dateTimePicker_StartDate);
            this.Controls.Add(this.label_Start);
            this.Name = "Form_home";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ticker Selector";
            this.Load += new System.EventHandler(this.Form_home_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label_Start;
        private System.Windows.Forms.DateTimePicker dateTimePicker_StartDate;
        private System.Windows.Forms.Label label_End;
        private System.Windows.Forms.DateTimePicker dateTimePicker_EndDate;
        private System.Windows.Forms.Button button_LoadTickers;
        private System.Windows.Forms.OpenFileDialog openFileDialog_LoadTicker;
    }
}

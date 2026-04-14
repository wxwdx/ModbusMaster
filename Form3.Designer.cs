namespace ModbusMaster
{
    partial class Form3
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            this.chartRealTime = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartHistory = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnStartRealTime = new System.Windows.Forms.Button();
            this.btnStopRealTime = new System.Windows.Forms.Button();
            this.lblCurrentValue = new System.Windows.Forms.Label();
            this.lblDeviceInfo = new System.Windows.Forms.Label();
            this.lblDeviceFilter = new System.Windows.Forms.Label();
            this.cmbDeviceFilter = new System.Windows.Forms.ComboBox();
            this.btnRefreshDevices = new System.Windows.Forms.Button();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
            this.btnQueryHistory = new System.Windows.Forms.Button();
            this.btnExportExcel = new System.Windows.Forms.Button();
            this.btnExportImage = new System.Windows.Forms.Button();
            this.lblHistoryInfo = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.chartRealTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartHistory)).BeginInit();
            this.SuspendLayout();

            // chartRealTime
            this.chartRealTime.BackColor = System.Drawing.Color.WhiteSmoke;
            this.chartRealTime.BorderlineColor = System.Drawing.Color.Black;
            this.chartRealTime.BorderlineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid;
            chartArea1.Name = "ChartArea1";
            this.chartRealTime.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartRealTime.Legends.Add(legend1);
            this.chartRealTime.Location = new System.Drawing.Point(20, 50);
            this.chartRealTime.Name = "chartRealTime";
            this.chartRealTime.Size = new System.Drawing.Size(820, 190);
            this.chartRealTime.TabIndex = 0;

            // chartHistory
            this.chartHistory.BackColor = System.Drawing.Color.WhiteSmoke;
            this.chartHistory.BorderlineColor = System.Drawing.Color.Black;
            this.chartHistory.BorderlineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid;
            chartArea2.Name = "ChartArea1";
            this.chartHistory.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chartHistory.Legends.Add(legend2);
            this.chartHistory.Location = new System.Drawing.Point(20, 310);
            this.chartHistory.Name = "chartHistory";
            this.chartHistory.Size = new System.Drawing.Size(820, 190);
            this.chartHistory.TabIndex = 1;

            // 设备筛选标签
            this.lblDeviceFilter.AutoSize = true;
            this.lblDeviceFilter.Location = new System.Drawing.Point(20, 18);
            this.lblDeviceFilter.Name = "lblDeviceFilter";
            this.lblDeviceFilter.Text = "设备筛选:";

            // 设备筛选下拉框
            this.cmbDeviceFilter.FormattingEnabled = true;
            this.cmbDeviceFilter.Location = new System.Drawing.Point(90, 15);
            this.cmbDeviceFilter.Name = "cmbDeviceFilter";
            this.cmbDeviceFilter.Size = new System.Drawing.Size(120, 23);
            this.cmbDeviceFilter.TabIndex = 0;
            this.cmbDeviceFilter.SelectedIndexChanged += new System.EventHandler(this.cmbDeviceFilter_SelectedIndexChanged);

            // 地址筛选标签
            this.lblAddressFilter = new System.Windows.Forms.Label();
            this.lblAddressFilter.AutoSize = true;
            this.lblAddressFilter.Location = new System.Drawing.Point(220, 18);
            this.lblAddressFilter.Name = "lblAddressFilter";
            this.lblAddressFilter.Text = "地址筛选:";

            // 地址筛选下拉框
            this.cmbAddressFilter = new System.Windows.Forms.ComboBox();
            this.cmbAddressFilter.FormattingEnabled = true;
            this.cmbAddressFilter.Location = new System.Drawing.Point(290, 15);
            this.cmbAddressFilter.Name = "cmbAddressFilter";
            this.cmbAddressFilter.Size = new System.Drawing.Size(120, 23);
            this.cmbAddressFilter.TabIndex = 1;
            this.cmbAddressFilter.SelectedIndexChanged += new System.EventHandler(this.cmbAddressFilter_SelectedIndexChanged);

            // 刷新设备列表按钮
            this.btnRefreshDevices.Location = new System.Drawing.Point(420, 14);
            this.btnRefreshDevices.Name = "btnRefreshDevices";
            this.btnRefreshDevices.Size = new System.Drawing.Size(80, 25);
            this.btnRefreshDevices.Text = "刷新设备";
            this.btnRefreshDevices.UseVisualStyleBackColor = true;
            this.btnRefreshDevices.Click += new System.EventHandler(this.btnRefreshDevices_Click);

            // 当前设备信息标签
            this.lblDeviceInfo.AutoSize = true;
            this.lblDeviceInfo.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblDeviceInfo.Location = new System.Drawing.Point(380, 18);
            this.lblDeviceInfo.Name = "lblDeviceInfo";
            this.lblDeviceInfo.Text = "设备: - | 地址: - | 类型: -";

            // btnStartRealTime
            this.btnStartRealTime.Location = new System.Drawing.Point(20, 250);
            this.btnStartRealTime.Name = "btnStartRealTime";
            this.btnStartRealTime.Size = new System.Drawing.Size(100, 28);
            this.btnStartRealTime.TabIndex = 2;
            this.btnStartRealTime.Text = "开始实时";
            this.btnStartRealTime.UseVisualStyleBackColor = true;
            this.btnStartRealTime.Click += new System.EventHandler(this.btnStartRealTime_Click);

            // btnStopRealTime
            this.btnStopRealTime.Enabled = false;
            this.btnStopRealTime.Location = new System.Drawing.Point(130, 250);
            this.btnStopRealTime.Name = "btnStopRealTime";
            this.btnStopRealTime.Size = new System.Drawing.Size(100, 28);
            this.btnStopRealTime.TabIndex = 3;
            this.btnStopRealTime.Text = "停止实时";
            this.btnStopRealTime.UseVisualStyleBackColor = true;
            this.btnStopRealTime.Click += new System.EventHandler(this.btnStopRealTime_Click);

            // cmbCurrentValue
            this.cmbCurrentValue = new System.Windows.Forms.ComboBox();
            this.cmbCurrentValue.FormattingEnabled = true;
            this.cmbCurrentValue.Location = new System.Drawing.Point(250, 254);
            this.cmbCurrentValue.Name = "cmbCurrentValue";
            this.cmbCurrentValue.Size = new System.Drawing.Size(300, 23);
            this.cmbCurrentValue.TabIndex = 4;

            // 历史查询区域
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 512);
            this.label1.Name = "label1";
            this.label1.Text = "开始时间：";

            this.dtpStartDate.Location = new System.Drawing.Point(90, 508);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new System.Drawing.Size(150, 23);
            this.dtpStartDate.TabIndex = 5;

            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(255, 512);
            this.label2.Name = "label2";
            this.label2.Text = "结束时间：";

            this.dtpEndDate.Location = new System.Drawing.Point(325, 508);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.Size = new System.Drawing.Size(150, 23);
            this.dtpEndDate.TabIndex = 6;

            this.btnQueryHistory.Location = new System.Drawing.Point(490, 507);
            this.btnQueryHistory.Name = "btnQueryHistory";
            this.btnQueryHistory.Size = new System.Drawing.Size(90, 25);
            this.btnQueryHistory.TabIndex = 7;
            this.btnQueryHistory.Text = "查询历史";
            this.btnQueryHistory.UseVisualStyleBackColor = true;
            this.btnQueryHistory.Click += new System.EventHandler(this.btnQueryHistory_Click);

            this.btnExportExcel.Location = new System.Drawing.Point(595, 507);
            this.btnExportExcel.Name = "btnExportExcel";
            this.btnExportExcel.Size = new System.Drawing.Size(90, 25);
            this.btnExportExcel.TabIndex = 8;
            this.btnExportExcel.Text = "导出Excel";
            this.btnExportExcel.UseVisualStyleBackColor = true;
            this.btnExportExcel.Click += new System.EventHandler(this.btnExportExcel_Click);

            this.btnExportImage.Location = new System.Drawing.Point(700, 507);
            this.btnExportImage.Name = "btnExportImage";
            this.btnExportImage.Size = new System.Drawing.Size(90, 25);
            this.btnExportImage.TabIndex = 9;
            this.btnExportImage.Text = "导出图片";
            this.btnExportImage.UseVisualStyleBackColor = true;
            this.btnExportImage.Click += new System.EventHandler(this.btnExportImage_Click);

            this.lblHistoryInfo.AutoSize = true;
            this.lblHistoryInfo.Location = new System.Drawing.Point(20, 542);
            this.lblHistoryInfo.Name = "lblHistoryInfo";
            this.lblHistoryInfo.Text = "历史数据信息";

            // Form3
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(860, 570);
            this.Controls.Add(this.lblDeviceFilter);
            this.Controls.Add(this.cmbDeviceFilter);
            this.Controls.Add(this.lblAddressFilter);
            this.Controls.Add(this.cmbAddressFilter);
            this.Controls.Add(this.btnRefreshDevices);
            this.Controls.Add(this.lblDeviceInfo);
            this.Controls.Add(this.chartRealTime);
            this.Controls.Add(this.btnStartRealTime);
            this.Controls.Add(this.btnStopRealTime);
            this.Controls.Add(this.cmbCurrentValue);
            this.Controls.Add(this.chartHistory);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dtpStartDate);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dtpEndDate);
            this.Controls.Add(this.btnQueryHistory);
            this.Controls.Add(this.btnExportExcel);
            this.Controls.Add(this.btnExportImage);
            this.Controls.Add(this.lblHistoryInfo);
            this.Name = "Form3";
            this.Text = "数据曲线与报表";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form3_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.chartRealTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartHistory)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart chartRealTime;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartHistory;
        private System.Windows.Forms.Button btnStartRealTime;
        private System.Windows.Forms.Button btnStopRealTime;
        private System.Windows.Forms.Label lblCurrentValue;
        private System.Windows.Forms.Label lblDeviceInfo;
        private System.Windows.Forms.Label lblDeviceFilter;
        private System.Windows.Forms.ComboBox cmbDeviceFilter;
        private System.Windows.Forms.Label lblAddressFilter;
        private System.Windows.Forms.ComboBox cmbAddressFilter;
        private System.Windows.Forms.Button btnRefreshDevices;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.DateTimePicker dtpEndDate;
        private System.Windows.Forms.Button btnQueryHistory;
        private System.Windows.Forms.Button btnExportExcel;
        private System.Windows.Forms.Button btnExportImage;
        private System.Windows.Forms.Label lblHistoryInfo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbCurrentValue;
    }
}
namespace ModbusMaster
{
    partial class AlarmManagementForm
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
            this.dgvAlarms = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbAlarmLevel = new System.Windows.Forms.ComboBox();
            this.txtAlarmMessage = new System.Windows.Forms.TextBox();
            this.btnAddAlarm = new System.Windows.Forms.Button();
            this.btnClearAlarms = new System.Windows.Forms.Button();
            this.btnExportExcel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAlarms)).BeginInit();
            this.SuspendLayout();
        // 
        // dgvAlarms
        // 
        this.dgvAlarms.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvAlarms.Location = new System.Drawing.Point(20, 20);
        this.dgvAlarms.Name = "dgvAlarms";
        this.dgvAlarms.RowTemplate.Height = 25;
        this.dgvAlarms.Size = new System.Drawing.Size(600, 300);
        this.dgvAlarms.TabIndex = 0;
        // 
        // label1
        // 
        this.label1.AutoSize = true;
        this.label1.Location = new System.Drawing.Point(20, 340);
        this.label1.Name = "label1";
        this.label1.Size = new System.Drawing.Size(44, 15);
        this.label1.TabIndex = 1;
        this.label1.Text = "报警级别";
        // 
        // label2
        // 
        this.label2.AutoSize = true;
        this.label2.Location = new System.Drawing.Point(20, 380);
        this.label2.Name = "label2";
        this.label2.Size = new System.Drawing.Size(44, 15);
        this.label2.TabIndex = 2;
        this.label2.Text = "报警信息";
        // 
        // cmbAlarmLevel
        // 
        this.cmbAlarmLevel.FormattingEnabled = true;
        this.cmbAlarmLevel.Items.AddRange(new object[] { "严重", "警告", "一般" });
        this.cmbAlarmLevel.Location = new System.Drawing.Point(80, 336);
        this.cmbAlarmLevel.Name = "cmbAlarmLevel";
        this.cmbAlarmLevel.Size = new System.Drawing.Size(100, 23);
        this.cmbAlarmLevel.TabIndex = 3;
        this.cmbAlarmLevel.SelectedIndex = 0;
        // 
        // txtAlarmMessage
        // 
        this.txtAlarmMessage.Location = new System.Drawing.Point(80, 376);
        this.txtAlarmMessage.Name = "txtAlarmMessage";
        this.txtAlarmMessage.Size = new System.Drawing.Size(300, 23);
        this.txtAlarmMessage.TabIndex = 4;
        // 
        // btnAddAlarm
        // 
        this.btnAddAlarm.Location = new System.Drawing.Point(200, 376);
        this.btnAddAlarm.Name = "btnAddAlarm";
        this.btnAddAlarm.Size = new System.Drawing.Size(70, 23);
        this.btnAddAlarm.TabIndex = 5;
        this.btnAddAlarm.Text = "添加报警";
        this.btnAddAlarm.UseVisualStyleBackColor = true;
        this.btnAddAlarm.Click += new System.EventHandler(this.btnAddAlarm_Click);
        // 
        // btnClearAlarms
        // 
        this.btnClearAlarms.Location = new System.Drawing.Point(300, 376);
        this.btnClearAlarms.Name = "btnClearAlarms";
        this.btnClearAlarms.Size = new System.Drawing.Size(100, 23);
        this.btnClearAlarms.TabIndex = 6;
        this.btnClearAlarms.Text = "清空报警记录";
        this.btnClearAlarms.UseVisualStyleBackColor = true;
        this.btnClearAlarms.Click += new System.EventHandler(this.btnClearAlarms_Click);
        // 
        // btnExportExcel
        // 
        this.btnExportExcel.Location = new System.Drawing.Point(420, 376);
        this.btnExportExcel.Name = "btnExportExcel";
        this.btnExportExcel.Size = new System.Drawing.Size(70, 23);
        this.btnExportExcel.TabIndex = 7;
        this.btnExportExcel.Text = "导出Excel";
        this.btnExportExcel.UseVisualStyleBackColor = true;
        this.btnExportExcel.Click += new System.EventHandler(this.btnExportExcel_Click);
        // 
        // AlarmManagementForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(644, 421);
        this.Controls.Add(this.btnExportExcel);
        this.Controls.Add(this.btnClearAlarms);
        this.Controls.Add(this.btnAddAlarm);
        this.Controls.Add(this.txtAlarmMessage);
        this.Controls.Add(this.cmbAlarmLevel);
        this.Controls.Add(this.label2);
        this.Controls.Add(this.label1);
        this.Controls.Add(this.dgvAlarms);
        this.Name = "AlarmManagementForm";
        this.Text = "报警管理";
        ((System.ComponentModel.ISupportInitialize)(this.dgvAlarms)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.DataGridView dgvAlarms;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.ComboBox cmbAlarmLevel;
    private System.Windows.Forms.TextBox txtAlarmMessage;
    private System.Windows.Forms.Button btnAddAlarm;
    private System.Windows.Forms.Button btnClearAlarms;
    private System.Windows.Forms.Button btnExportExcel;
    }
}

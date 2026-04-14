namespace ModbusMaster
{
    partial class ConfigurationForm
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
        this.label1 = new System.Windows.Forms.Label();
        this.label2 = new System.Windows.Forms.Label();
        this.label3 = new System.Windows.Forms.Label();
        this.label4 = new System.Windows.Forms.Label();
        this.label5 = new System.Windows.Forms.Label();
        this.label6 = new System.Windows.Forms.Label();
        this.label7 = new System.Windows.Forms.Label();
        this.label8 = new System.Windows.Forms.Label();
        this.label9 = new System.Windows.Forms.Label();
        this.txtBaudRate = new System.Windows.Forms.TextBox();
        this.txtDataBits = new System.Windows.Forms.TextBox();
        this.cmbParity = new System.Windows.Forms.ComboBox();
        this.txtStopBits = new System.Windows.Forms.TextBox();
        this.txtPlcIp = new System.Windows.Forms.TextBox();
        this.cmbPlcType = new System.Windows.Forms.ComboBox();
        this.chkAutoReconnect = new System.Windows.Forms.CheckBox();
        this.txtRefreshInterval = new System.Windows.Forms.TextBox();
        this.txtDatabasePath = new System.Windows.Forms.TextBox();
        this.btnSave = new System.Windows.Forms.Button();
        this.btnCancel = new System.Windows.Forms.Button();
        this.SuspendLayout();
        // 
        // label1
        // 
        this.label1.AutoSize = true;
        this.label1.Location = new System.Drawing.Point(50, 30);
        this.label1.Name = "label1";
        this.label1.Size = new System.Drawing.Size(44, 15);
        this.label1.TabIndex = 0;
        this.label1.Text = "波特率";
        // 
        // label2
        // 
        this.label2.AutoSize = true;
        this.label2.Location = new System.Drawing.Point(50, 70);
        this.label2.Name = "label2";
        this.label2.Size = new System.Drawing.Size(44, 15);
        this.label2.TabIndex = 1;
        this.label2.Text = "数据位";
        // 
        // label3
        // 
        this.label3.AutoSize = true;
        this.label3.Location = new System.Drawing.Point(50, 110);
        this.label3.Name = "label3";
        this.label3.Size = new System.Drawing.Size(44, 15);
        this.label3.TabIndex = 2;
        this.label3.Text = "校验位";
        // 
        // label4
        // 
        this.label4.AutoSize = true;
        this.label4.Location = new System.Drawing.Point(50, 150);
        this.label4.Name = "label4";
        this.label4.Size = new System.Drawing.Size(44, 15);
        this.label4.TabIndex = 3;
        this.label4.Text = "停止位";
        // 
        // label5
        // 
        this.label5.AutoSize = true;
        this.label5.Location = new System.Drawing.Point(50, 190);
        this.label5.Name = "label5";
        this.label5.Size = new System.Drawing.Size(44, 15);
        this.label5.TabIndex = 4;
        this.label5.Text = "PLC IP";
        // 
        // label6
        // 
        this.label6.AutoSize = true;
        this.label6.Location = new System.Drawing.Point(50, 230);
        this.label6.Name = "label6";
        this.label6.Size = new System.Drawing.Size(44, 15);
        this.label6.TabIndex = 5;
        this.label6.Text = "PLC类型";
        // 
        // label7
        // 
        this.label7.AutoSize = true;
        this.label7.Location = new System.Drawing.Point(50, 270);
        this.label7.Name = "label7";
        this.label7.Size = new System.Drawing.Size(44, 15);
        this.label7.TabIndex = 6;
        this.label7.Text = "自动重连";
        // 
        // label8
        // 
        this.label8.AutoSize = true;
        this.label8.Location = new System.Drawing.Point(50, 310);
        this.label8.Name = "label8";
        this.label8.Size = new System.Drawing.Size(74, 15);
        this.label8.TabIndex = 7;
        this.label8.Text = "刷新间隔(ms)";
        // 
        // label9
        // 
        this.label9.AutoSize = true;
        this.label9.Location = new System.Drawing.Point(50, 350);
        this.label9.Name = "label9";
        this.label9.Size = new System.Drawing.Size(74, 15);
        this.label9.TabIndex = 8;
        this.label9.Text = "数据库路径";
        // 
        // txtBaudRate
        // 
        this.txtBaudRate.Location = new System.Drawing.Point(140, 26);
        this.txtBaudRate.Name = "txtBaudRate";
        this.txtBaudRate.Size = new System.Drawing.Size(100, 23);
        this.txtBaudRate.TabIndex = 9;
        // 
        // txtDataBits
        // 
        this.txtDataBits.Location = new System.Drawing.Point(140, 66);
        this.txtDataBits.Name = "txtDataBits";
        this.txtDataBits.Size = new System.Drawing.Size(100, 23);
        this.txtDataBits.TabIndex = 10;
        // 
        // cmbParity
        // 
        this.cmbParity.FormattingEnabled = true;
        this.cmbParity.Items.AddRange(new object[] { "None", "Odd", "Even", "Mark", "Space" });
        this.cmbParity.Location = new System.Drawing.Point(140, 106);
        this.cmbParity.Name = "cmbParity";
        this.cmbParity.Size = new System.Drawing.Size(100, 23);
        this.cmbParity.TabIndex = 11;
        // 
        // txtStopBits
        // 
        this.txtStopBits.Location = new System.Drawing.Point(140, 146);
        this.txtStopBits.Name = "txtStopBits";
        this.txtStopBits.Size = new System.Drawing.Size(100, 23);
        this.txtStopBits.TabIndex = 12;
        // 
        // txtPlcIp
        // 
        this.txtPlcIp.Location = new System.Drawing.Point(140, 186);
        this.txtPlcIp.Name = "txtPlcIp";
        this.txtPlcIp.Size = new System.Drawing.Size(150, 23);
        this.txtPlcIp.TabIndex = 13;
        // 
        // cmbPlcType
        // 
        this.cmbPlcType.FormattingEnabled = true;
        this.cmbPlcType.Items.AddRange(new object[] { "S71200", "S71500", "S7300" });
        this.cmbPlcType.Location = new System.Drawing.Point(140, 226);
        this.cmbPlcType.Name = "cmbPlcType";
        this.cmbPlcType.Size = new System.Drawing.Size(100, 23);
        this.cmbPlcType.TabIndex = 14;
        // 
        // chkAutoReconnect
        // 
        this.chkAutoReconnect.AutoSize = true;
        this.chkAutoReconnect.Location = new System.Drawing.Point(140, 270);
        this.chkAutoReconnect.Name = "chkAutoReconnect";
        this.chkAutoReconnect.Size = new System.Drawing.Size(70, 19);
        this.chkAutoReconnect.TabIndex = 15;
        this.chkAutoReconnect.Text = "自动重连";
        this.chkAutoReconnect.UseVisualStyleBackColor = true;
        // 
        // txtRefreshInterval
        // 
        this.txtRefreshInterval.Location = new System.Drawing.Point(140, 306);
        this.txtRefreshInterval.Name = "txtRefreshInterval";
        this.txtRefreshInterval.Size = new System.Drawing.Size(100, 23);
        this.txtRefreshInterval.TabIndex = 16;
        // 
        // txtDatabasePath
        // 
        this.txtDatabasePath.Location = new System.Drawing.Point(140, 346);
        this.txtDatabasePath.Name = "txtDatabasePath";
        this.txtDatabasePath.Size = new System.Drawing.Size(200, 23);
        this.txtDatabasePath.TabIndex = 17;
        // 
        // btnSave
        // 
        this.btnSave.Location = new System.Drawing.Point(140, 390);
        this.btnSave.Name = "btnSave";
        this.btnSave.Size = new System.Drawing.Size(70, 23);
        this.btnSave.TabIndex = 18;
        this.btnSave.Text = "保存";
        this.btnSave.UseVisualStyleBackColor = true;
        this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
        // 
        // btnCancel
        // 
        this.btnCancel.Location = new System.Drawing.Point(220, 390);
        this.btnCancel.Name = "btnCancel";
        this.btnCancel.Size = new System.Drawing.Size(70, 23);
        this.btnCancel.TabIndex = 19;
        this.btnCancel.Text = "取消";
        this.btnCancel.UseVisualStyleBackColor = true;
        this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
        // 
        // ConfigurationForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(404, 451);
        this.Controls.Add(this.btnCancel);
        this.Controls.Add(this.btnSave);
        this.Controls.Add(this.txtDatabasePath);
        this.Controls.Add(this.txtRefreshInterval);
        this.Controls.Add(this.chkAutoReconnect);
        this.Controls.Add(this.cmbPlcType);
        this.Controls.Add(this.txtPlcIp);
        this.Controls.Add(this.txtStopBits);
        this.Controls.Add(this.cmbParity);
        this.Controls.Add(this.txtDataBits);
        this.Controls.Add(this.txtBaudRate);
        this.Controls.Add(this.label9);
        this.Controls.Add(this.label8);
        this.Controls.Add(this.label7);
        this.Controls.Add(this.label6);
        this.Controls.Add(this.label5);
        this.Controls.Add(this.label4);
        this.Controls.Add(this.label3);
        this.Controls.Add(this.label2);
        this.Controls.Add(this.label1);
        this.Name = "ConfigurationForm";
        this.Text = "系统配置";
        this.ResumeLayout(false);
        this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.Label label4;
    private System.Windows.Forms.Label label5;
    private System.Windows.Forms.Label label6;
    private System.Windows.Forms.Label label7;
    private System.Windows.Forms.Label label8;
    private System.Windows.Forms.Label label9;
    private System.Windows.Forms.TextBox txtBaudRate;
    private System.Windows.Forms.TextBox txtDataBits;
    private System.Windows.Forms.ComboBox cmbParity;
    private System.Windows.Forms.TextBox txtStopBits;
    private System.Windows.Forms.TextBox txtPlcIp;
    private System.Windows.Forms.ComboBox cmbPlcType;
    private System.Windows.Forms.CheckBox chkAutoReconnect;
    private System.Windows.Forms.TextBox txtRefreshInterval;
    private System.Windows.Forms.TextBox txtDatabasePath;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Button btnCancel;
    }
}

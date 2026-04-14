namespace ModbusMaster
{
    partial class Form2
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
        txtPlcIp = new TextBox();
        cmbPlcType = new ComboBox();
        btnConnectPlc = new Button();
        lblPlcStatus = new Label();
        btnReadM = new Button();
        btnReadI = new Button();
        btnReadQ = new Button();
        btnReadDB = new Button();
        btnWriteM = new Button();
        btnWriteQ = new Button();
        btnWriteDB = new Button();
        dgvPlcData = new DataGridView();
        chkAutoReconnect = new CheckBox();
        label1 = new Label();
        label2 = new Label();
        // 机架/槽号
        lblRack = new Label();
        txtRack = new TextBox();
        lblSlot = new Label();
        txtSlot = new TextBox();
        // 读取地址
        lblReadAddress = new Label();
        txtReadAddress = new TextBox();
        // 写入地址和值
        lblWriteAddress = new Label();
        txtWriteAddress = new TextBox();
        lblWriteValue = new Label();
        txtWriteValue = new TextBox();

        ((System.ComponentModel.ISupportInitialize)dgvPlcData).BeginInit();
        SuspendLayout();

        // txtPlcIp
        txtPlcIp.Location = new Point(176, 32);
        txtPlcIp.Name = "txtPlcIp";
        txtPlcIp.Size = new Size(200, 30);
        txtPlcIp.TabIndex = 0;
        txtPlcIp.Text = "192.168.1.100";

        // cmbPlcType
        cmbPlcType.FormattingEnabled = true;
        cmbPlcType.Location = new Point(480, 32);
        cmbPlcType.Name = "cmbPlcType";
        cmbPlcType.Size = new Size(140, 32);
        cmbPlcType.TabIndex = 1;

        // 机架号
        lblRack.AutoSize = true;
        lblRack.Location = new Point(640, 38);
        lblRack.Name = "lblRack";
        lblRack.Text = "机架:";

        txtRack.Location = new Point(690, 35);
        txtRack.Name = "txtRack";
        txtRack.Size = new Size(50, 30);
        txtRack.TabIndex = 2;
        txtRack.Text = "0";

        // 槽号
        lblSlot.AutoSize = true;
        lblSlot.Location = new Point(755, 38);
        lblSlot.Name = "lblSlot";
        lblSlot.Text = "槽号:";

        txtSlot.Location = new Point(805, 35);
        txtSlot.Name = "txtSlot";
        txtSlot.Size = new Size(50, 30);
        txtSlot.TabIndex = 3;
        txtSlot.Text = "1";

        // btnConnectPlc
        btnConnectPlc.Location = new Point(875, 32);
        btnConnectPlc.Name = "btnConnectPlc";
        btnConnectPlc.Size = new Size(130, 37);
        btnConnectPlc.TabIndex = 4;
        btnConnectPlc.Text = "连接PLC";
        btnConnectPlc.UseVisualStyleBackColor = true;
        btnConnectPlc.Click += btnConnectPlc_Click;

        // lblPlcStatus
        lblPlcStatus.AutoSize = true;
        lblPlcStatus.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
        lblPlcStatus.Location = new Point(1020, 40);
        lblPlcStatus.Name = "lblPlcStatus";
        lblPlcStatus.Text = "未连接";

        // chkAutoReconnect
        chkAutoReconnect.AutoSize = true;
        chkAutoReconnect.Location = new Point(1120, 40);
        chkAutoReconnect.Name = "chkAutoReconnect";
        chkAutoReconnect.Text = "自动重连";
        chkAutoReconnect.TabIndex = 5;

        // ── 读取区域 ──
        // 读取地址输入框
        lblReadAddress.AutoSize = true;
        lblReadAddress.Location = new Point(31, 90);
        lblReadAddress.Name = "lblReadAddress";
        lblReadAddress.Text = "读取地址:";

        txtReadAddress.Location = new Point(120, 87);
        txtReadAddress.Name = "txtReadAddress";
        txtReadAddress.Size = new Size(120, 30);
        txtReadAddress.TabIndex = 6;
        txtReadAddress.Text = "M0.0";

        // 读取按钮
        btnReadM.Location = new Point(260, 85);
        btnReadM.Name = "btnReadM";
        btnReadM.Size = new Size(120, 35);
        btnReadM.TabIndex = 7;
        btnReadM.Text = "读取M区";
        btnReadM.UseVisualStyleBackColor = true;
        btnReadM.Click += btnReadM_Click;

        btnReadI.Location = new Point(395, 85);
        btnReadI.Name = "btnReadI";
        btnReadI.Size = new Size(120, 35);
        btnReadI.TabIndex = 8;
        btnReadI.Text = "读取I区";
        btnReadI.UseVisualStyleBackColor = true;
        btnReadI.Click += btnReadI_Click;

        btnReadQ.Location = new Point(530, 85);
        btnReadQ.Name = "btnReadQ";
        btnReadQ.Size = new Size(120, 35);
        btnReadQ.TabIndex = 9;
        btnReadQ.Text = "读取Q区";
        btnReadQ.UseVisualStyleBackColor = true;
        btnReadQ.Click += btnReadQ_Click;

        btnReadDB.Location = new Point(665, 85);
        btnReadDB.Name = "btnReadDB";
        btnReadDB.Size = new Size(120, 35);
        btnReadDB.TabIndex = 10;
        btnReadDB.Text = "读取DB块";
        btnReadDB.UseVisualStyleBackColor = true;
        btnReadDB.Click += btnReadDB_Click;

        // ── 写入区域 ──
        lblWriteAddress.AutoSize = true;
        lblWriteAddress.Location = new Point(31, 140);
        lblWriteAddress.Name = "lblWriteAddress";
        lblWriteAddress.Text = "写入地址:";

        txtWriteAddress.Location = new Point(120, 137);
        txtWriteAddress.Name = "txtWriteAddress";
        txtWriteAddress.Size = new Size(120, 30);
        txtWriteAddress.TabIndex = 11;
        txtWriteAddress.Text = "M0.0";

        lblWriteValue.AutoSize = true;
        lblWriteValue.Location = new Point(260, 140);
        lblWriteValue.Name = "lblWriteValue";
        lblWriteValue.Text = "写入值:";

        txtWriteValue.Location = new Point(330, 137);
        txtWriteValue.Name = "txtWriteValue";
        txtWriteValue.Size = new Size(100, 30);
        txtWriteValue.TabIndex = 12;
        txtWriteValue.Text = "true";

        btnWriteM.Location = new Point(450, 135);
        btnWriteM.Name = "btnWriteM";
        btnWriteM.Size = new Size(120, 35);
        btnWriteM.TabIndex = 13;
        btnWriteM.Text = "写入M区";
        btnWriteM.UseVisualStyleBackColor = true;
        btnWriteM.Click += btnWriteM_Click;

        btnWriteQ.Location = new Point(585, 135);
        btnWriteQ.Name = "btnWriteQ";
        btnWriteQ.Size = new Size(120, 35);
        btnWriteQ.TabIndex = 14;
        btnWriteQ.Text = "写入Q区";
        btnWriteQ.UseVisualStyleBackColor = true;
        btnWriteQ.Click += btnWriteQ_Click;

        btnWriteDB.Location = new Point(720, 135);
        btnWriteDB.Name = "btnWriteDB";
        btnWriteDB.Size = new Size(120, 35);
        btnWriteDB.TabIndex = 15;
        btnWriteDB.Text = "写入DB块";
        btnWriteDB.UseVisualStyleBackColor = true;
        btnWriteDB.Click += btnWriteDB_Click;

        // dgvPlcData
        dgvPlcData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvPlcData.Location = new Point(31, 195);
        dgvPlcData.Name = "dgvPlcData";
        dgvPlcData.RowHeadersWidth = 62;
        dgvPlcData.RowTemplate.Height = 25;
        dgvPlcData.Size = new Size(1163, 380);
        dgvPlcData.TabIndex = 16;

        // label1 / label2
        label1.AutoSize = true;
        label1.Location = new Point(31, 38);
        label1.Name = "label1";
        label1.Text = "PLC IP地址:";

        label2.AutoSize = true;
        label2.Location = new Point(395, 38);
        label2.Name = "label2";
        label2.Text = "PLC类型:";

        // Form2
        AutoScaleDimensions = new SizeF(11F, 24F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1232, 610);
        Controls.Add(label1);
        Controls.Add(txtPlcIp);
        Controls.Add(label2);
        Controls.Add(cmbPlcType);
        Controls.Add(lblRack);
        Controls.Add(txtRack);
        Controls.Add(lblSlot);
        Controls.Add(txtSlot);
        Controls.Add(btnConnectPlc);
        Controls.Add(lblPlcStatus);
        Controls.Add(chkAutoReconnect);
        Controls.Add(lblReadAddress);
        Controls.Add(txtReadAddress);
        Controls.Add(btnReadM);
        Controls.Add(btnReadI);
        Controls.Add(btnReadQ);
        Controls.Add(btnReadDB);
        Controls.Add(lblWriteAddress);
        Controls.Add(txtWriteAddress);
        Controls.Add(lblWriteValue);
        Controls.Add(txtWriteValue);
        Controls.Add(btnWriteM);
        Controls.Add(btnWriteQ);
        Controls.Add(btnWriteDB);
        Controls.Add(dgvPlcData);
        Margin = new Padding(5, 5, 5, 5);
        Name = "Form2";
        Text = "西门子PLC通信";
        FormClosing += Form2_FormClosing;
        ((System.ComponentModel.ISupportInitialize)dgvPlcData).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private System.Windows.Forms.TextBox txtPlcIp;
    private System.Windows.Forms.ComboBox cmbPlcType;
    private System.Windows.Forms.Button btnConnectPlc;
    private System.Windows.Forms.Label lblPlcStatus;
    private System.Windows.Forms.Button btnReadM;
    private System.Windows.Forms.Button btnReadI;
    private System.Windows.Forms.Button btnReadQ;
    private System.Windows.Forms.Button btnReadDB;
    private System.Windows.Forms.Button btnWriteM;
    private System.Windows.Forms.Button btnWriteQ;
    private System.Windows.Forms.Button btnWriteDB;
    private System.Windows.Forms.DataGridView dgvPlcData;
    private System.Windows.Forms.CheckBox chkAutoReconnect;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.Label label2;
    // 新增控件
    private System.Windows.Forms.Label lblRack;
    private System.Windows.Forms.TextBox txtRack;
    private System.Windows.Forms.Label lblSlot;
    private System.Windows.Forms.TextBox txtSlot;
    private System.Windows.Forms.Label lblReadAddress;
    private System.Windows.Forms.TextBox txtReadAddress;
    private System.Windows.Forms.Label lblWriteAddress;
    private System.Windows.Forms.TextBox txtWriteAddress;
    private System.Windows.Forms.Label lblWriteValue;
    private System.Windows.Forms.TextBox txtWriteValue;
    }
}

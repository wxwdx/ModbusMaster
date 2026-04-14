﻿namespace ModbusMaster
{
    partial class Form1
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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
        
        // 串口配置区域控件
        cmbComPort = new ComboBox();
        cmbBaudRate = new ComboBox();
        cmbDataBits = new ComboBox();
        cmbParity = new ComboBox();
        cmbStopBits = new ComboBox();
        btnConnect = new Button();
        btnRefreshPorts = new Button();
        lblStatus = new Label();
        
        // 标签
        label1 = new Label();
        label2 = new Label();
        label3 = new Label();
        label4 = new Label();
        label5 = new Label();
        
        // Modbus TCP区域控件
        txtTcpIp = new TextBox();
        txtTcpPort = new TextBox();
        btnTcpConnect = new Button();
        lblTcpStatus = new Label();
        label9 = new Label();
        label10 = new Label();
        
        // 通信参数区域控件
        txtSlaveAddress = new TextBox();
        txtStartAddress = new TextBox();
        txtReadCount = new TextBox();
        label6 = new Label();
        label7 = new Label();
        label8 = new Label();
        chkAutoRefresh = new CheckBox();
        
        // 读取按钮区域
        btnReadHolding = new Button();
        btnReadInput = new Button();
        btnReadCoil = new Button();
        
        // 写入按钮区域
        btnWriteSingle = new Button();
        btnWriteMultiple = new Button();
        btnWriteCoil = new Button();
        btnWriteMultipleCoil = new Button();
        
        // 其他功能按钮
        btnPlcCommunication = new Button();
        btnDataCurves = new Button();
        btnBatchRead = new Button();
        
        // 数据表格
        dgvData = new DataGridView();
        
        ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
        SuspendLayout();
        
        // 
        // 串口配置区域 - 第一行
        // 
        
        // label1 - 串口选择
        label1.AutoSize = true;
        label1.Location = new Point(20, 20);
        label1.Name = "label1";
        label1.Size = new Size(82, 24);
        label1.TabIndex = 17;
        label1.Text = "串口选择";
        
        // cmbComPort
        cmbComPort.FormattingEnabled = true;
        cmbComPort.Location = new Point(110, 17);
        cmbComPort.Name = "cmbComPort";
        cmbComPort.Size = new Size(100, 32);
        cmbComPort.TabIndex = 0;
        
        // label2 - 波特率
        label2.AutoSize = true;
        label2.Location = new Point(230, 20);
        label2.Name = "label2";
        label2.Size = new Size(64, 24);
        label2.TabIndex = 18;
        label2.Text = "波特率";
        
        // cmbBaudRate
        cmbBaudRate.FormattingEnabled = true;
        cmbBaudRate.Location = new Point(300, 17);
        cmbBaudRate.Name = "cmbBaudRate";
        cmbBaudRate.Size = new Size(100, 32);
        cmbBaudRate.TabIndex = 1;
        
        // label3 - 数据位
        label3.AutoSize = true;
        label3.Location = new Point(420, 20);
        label3.Name = "label3";
        label3.Size = new Size(64, 24);
        label3.TabIndex = 19;
        label3.Text = "数据位";
        
        // cmbDataBits
        cmbDataBits.FormattingEnabled = true;
        cmbDataBits.Location = new Point(490, 17);
        cmbDataBits.Name = "cmbDataBits";
        cmbDataBits.Size = new Size(80, 32);
        cmbDataBits.TabIndex = 2;
        
        // label4 - 校验位
        label4.AutoSize = true;
        label4.Location = new Point(590, 20);
        label4.Name = "label4";
        label4.Size = new Size(64, 24);
        label4.TabIndex = 20;
        label4.Text = "校验位";
        
        // cmbParity
        cmbParity.FormattingEnabled = true;
        cmbParity.Location = new Point(660, 17);
        cmbParity.Name = "cmbParity";
        cmbParity.Size = new Size(100, 32);
        cmbParity.TabIndex = 3;
        
        // label5 - 停止位
        label5.AutoSize = true;
        label5.Location = new Point(780, 20);
        label5.Name = "label5";
        label5.Size = new Size(64, 24);
        label5.TabIndex = 21;
        label5.Text = "停止位";
        
        // cmbStopBits
        cmbStopBits.FormattingEnabled = true;
        cmbStopBits.Location = new Point(850, 17);
        cmbStopBits.Name = "cmbStopBits";
        cmbStopBits.Size = new Size(100, 32);
        cmbStopBits.TabIndex = 4;
        
        // 
        // 串口操作按钮 - 第二行
        // 
        
        // btnConnect - 打开串口
        btnConnect.Location = new Point(110, 60);
        btnConnect.Name = "btnConnect";
        btnConnect.Size = new Size(120, 35);
        btnConnect.TabIndex = 5;
        btnConnect.Text = "打开串口";
        btnConnect.UseVisualStyleBackColor = true;
        btnConnect.Click += btnConnect_Click;
        
        // btnRefreshPorts - 刷新串口
        btnRefreshPorts.Location = new Point(250, 60);
        btnRefreshPorts.Name = "btnRefreshPorts";
        btnRefreshPorts.Size = new Size(120, 35);
        btnRefreshPorts.TabIndex = 6;
        btnRefreshPorts.Text = "刷新串口";
        btnRefreshPorts.UseVisualStyleBackColor = true;
        btnRefreshPorts.Click += btnRefreshPorts_Click;
        
        // lblStatus - 连接状态
        lblStatus.AutoSize = true;
        lblStatus.ForeColor = Color.Red;
        lblStatus.Location = new Point(400, 66);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(64, 24);
        lblStatus.TabIndex = 7;
        lblStatus.Text = "未连接";
        
        // 
        // Modbus TCP区域 - 第三行
        // 
        
        // label9 - IP地址
        label9.AutoSize = true;
        label9.Location = new Point(20, 110);
        label9.Name = "label9";
        label9.Size = new Size(82, 24);
        label9.TabIndex = 30;
        label9.Text = "IP地址";
        
        // txtTcpIp
        txtTcpIp.Location = new Point(110, 107);
        txtTcpIp.Name = "txtTcpIp";
        txtTcpIp.Size = new Size(150, 30);
        txtTcpIp.TabIndex = 31;
        txtTcpIp.Text = "127.0.0.1";
        
        // label10 - 端口
        label10.AutoSize = true;
        label10.Location = new Point(280, 110);
        label10.Name = "label10";
        label10.Size = new Size(46, 24);
        label10.TabIndex = 32;
        label10.Text = "端口";
        
        // txtTcpPort
        txtTcpPort.Location = new Point(330, 107);
        txtTcpPort.Name = "txtTcpPort";
        txtTcpPort.Size = new Size(80, 30);
        txtTcpPort.TabIndex = 33;
        txtTcpPort.Text = "502";
        
        // btnTcpConnect - 连接TCP
        btnTcpConnect.Location = new Point(430, 105);
        btnTcpConnect.Name = "btnTcpConnect";
        btnTcpConnect.Size = new Size(120, 35);
        btnTcpConnect.TabIndex = 34;
        btnTcpConnect.Text = "连接TCP";
        btnTcpConnect.UseVisualStyleBackColor = true;
        btnTcpConnect.Click += btnTcpConnect_Click;
        
        // lblTcpStatus - TCP连接状态
        lblTcpStatus.AutoSize = true;
        lblTcpStatus.ForeColor = Color.Red;
        lblTcpStatus.Location = new Point(570, 112);
        lblTcpStatus.Name = "lblTcpStatus";
        lblTcpStatus.Size = new Size(64, 24);
        lblTcpStatus.TabIndex = 35;
        lblTcpStatus.Text = "未连接";
        
        // 
        // 通信参数区域 - 第四行
        // 
        
        // label6 - 从站地址
        label6.AutoSize = true;
        label6.Location = new Point(20, 160);
        label6.Name = "label6";
        label6.Size = new Size(82, 24);
        label6.TabIndex = 22;
        label6.Text = "从站地址";
        
        // txtSlaveAddress
        txtSlaveAddress.Location = new Point(110, 157);
        txtSlaveAddress.Name = "txtSlaveAddress";
        txtSlaveAddress.Size = new Size(80, 30);
        txtSlaveAddress.TabIndex = 25;
        txtSlaveAddress.Text = "1";
        
        // label7 - 起始地址
        label7.AutoSize = true;
        label7.Location = new Point(210, 160);
        label7.Name = "label7";
        label7.Size = new Size(82, 24);
        label7.TabIndex = 23;
        label7.Text = "起始地址";
        
        // txtStartAddress
        txtStartAddress.Location = new Point(300, 157);
        txtStartAddress.Name = "txtStartAddress";
        txtStartAddress.Size = new Size(80, 30);
        txtStartAddress.TabIndex = 26;
        txtStartAddress.Text = "0";
        
        // label8 - 读取数量
        label8.AutoSize = true;
        label8.Location = new Point(400, 160);
        label8.Name = "label8";
        label8.Size = new Size(82, 24);
        label8.TabIndex = 24;
        label8.Text = "读取数量";
        
        // txtReadCount
        txtReadCount.Location = new Point(490, 157);
        txtReadCount.Name = "txtReadCount";
        txtReadCount.Size = new Size(80, 30);
        txtReadCount.TabIndex = 27;
        txtReadCount.Text = "10";
        
        // chkAutoRefresh - 自动刷新
        chkAutoRefresh.AutoSize = true;
        chkAutoRefresh.Location = new Point(600, 159);
        chkAutoRefresh.Name = "chkAutoRefresh";
        chkAutoRefresh.Size = new Size(108, 28);
        chkAutoRefresh.TabIndex = 16;
        chkAutoRefresh.Text = "自动刷新";
        chkAutoRefresh.UseVisualStyleBackColor = true;
        chkAutoRefresh.CheckedChanged += chkAutoRefresh_CheckedChanged;
        
        // 
        // 读取按钮区域 - 第五行
        // 
        
        // btnReadHolding - 读取保持寄存器
        btnReadHolding.Location = new Point(20, 210);
        btnReadHolding.Name = "btnReadHolding";
        btnReadHolding.Size = new Size(150, 40);
        btnReadHolding.TabIndex = 8;
        btnReadHolding.Text = "读取保持寄存器";
        btnReadHolding.UseVisualStyleBackColor = true;
        btnReadHolding.Click += btnReadHolding_Click;
        
        // btnReadInput - 读取输入寄存器
        btnReadInput = new Button();
        btnReadInput.Location = new Point(190, 210);
        btnReadInput.Name = "btnReadInput";
        btnReadInput.Size = new Size(150, 40);
        btnReadInput.TabIndex = 9;
        btnReadInput.Text = "读取输入寄存器";
        btnReadInput.UseVisualStyleBackColor = true;
        btnReadInput.Click += btnReadInput_Click;
        
        // btnReadCoil - 读取线圈
        btnReadCoil.Location = new Point(360, 210);
        btnReadCoil.Name = "btnReadCoil";
        btnReadCoil.Size = new Size(120, 40);
        btnReadCoil.TabIndex = 10;
        btnReadCoil.Text = "读取线圈";
        btnReadCoil.UseVisualStyleBackColor = true;
        btnReadCoil.Click += btnReadCoil_Click;
        
        // 
        // 写入按钮区域 - 第六行
        // 
        
        // btnWriteSingle - 写入单个寄存器
        btnWriteSingle.Location = new Point(20, 270);
        btnWriteSingle.Name = "btnWriteSingle";
        btnWriteSingle.Size = new Size(150, 40);
        btnWriteSingle.TabIndex = 11;
        btnWriteSingle.Text = "写入单个寄存器";
        btnWriteSingle.UseVisualStyleBackColor = true;
        btnWriteSingle.Click += btnWriteSingle_Click;
        
        // btnWriteMultiple - 写入多个寄存器
        btnWriteMultiple.Location = new Point(190, 270);
        btnWriteMultiple.Name = "btnWriteMultiple";
        btnWriteMultiple.Size = new Size(150, 40);
        btnWriteMultiple.TabIndex = 12;
        btnWriteMultiple.Text = "写入多个寄存器";
        btnWriteMultiple.UseVisualStyleBackColor = true;
        btnWriteMultiple.Click += btnWriteMultiple_Click;
        
        // btnWriteCoil - 写入单个线圈
        btnWriteCoil.Location = new Point(360, 270);
        btnWriteCoil.Name = "btnWriteCoil";
        btnWriteCoil.Size = new Size(150, 40);
        btnWriteCoil.TabIndex = 13;
        btnWriteCoil.Text = "写入单个线圈";
        btnWriteCoil.UseVisualStyleBackColor = true;
        btnWriteCoil.Click += btnWriteCoil_Click;
        
        // btnWriteMultipleCoil - 写入多个线圈
        btnWriteMultipleCoil.Location = new Point(530, 270);
        btnWriteMultipleCoil.Name = "btnWriteMultipleCoil";
        btnWriteMultipleCoil.Size = new Size(150, 40);
        btnWriteMultipleCoil.TabIndex = 14;
        btnWriteMultipleCoil.Text = "写入多个线圈";
        btnWriteMultipleCoil.UseVisualStyleBackColor = true;
        btnWriteMultipleCoil.Click += btnWriteMultipleCoil_Click;
        
        // 
        // 其他功能按钮 - 第七行
        // 
        
        // btnPlcCommunication - PLC通信
        btnPlcCommunication.Location = new Point(20, 330);
        btnPlcCommunication.Name = "btnPlcCommunication";
        btnPlcCommunication.Size = new Size(150, 40);
        btnPlcCommunication.TabIndex = 28;
        btnPlcCommunication.Text = "PLC通信";
        btnPlcCommunication.UseVisualStyleBackColor = true;
        btnPlcCommunication.Click += btnPlcCommunication_Click;
        
        // btnDataCurves - 数据曲线
        btnDataCurves.Location = new Point(190, 330);
        btnDataCurves.Name = "btnDataCurves";
        btnDataCurves.Size = new Size(150, 40);
        btnDataCurves.TabIndex = 29;
        btnDataCurves.Text = "数据曲线";
        btnDataCurves.UseVisualStyleBackColor = true;
        btnDataCurves.Click += btnDataCurves_Click;
        
        // btnBatchRead - 批量读取（使用DeviceManager批量读取优化）
        btnBatchRead.Location = new Point(360, 330);
        btnBatchRead.Name = "btnBatchRead";
        btnBatchRead.Size = new Size(150, 40);
        btnBatchRead.TabIndex = 36;
        btnBatchRead.Text = "批量读取";
        btnBatchRead.UseVisualStyleBackColor = true;
        btnBatchRead.Click += btnBatchRead_Click;
        
        // 
        // 数据表格 - 底部区域
        // 
        
        // dgvData
        dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvData.Location = new Point(20, 400);
        dgvData.Name = "dgvData";
        dgvData.RowHeadersWidth = 62;
        dgvData.RowTemplate.Height = 25;
        dgvData.Size = new Size(1100, 350);
        dgvData.TabIndex = 15;
        
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(11F, 24F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1150, 780);
        
        // 添加所有控件到窗体
        Controls.Add(label1);
        Controls.Add(cmbComPort);
        Controls.Add(label2);
        Controls.Add(cmbBaudRate);
        Controls.Add(label3);
        Controls.Add(cmbDataBits);
        Controls.Add(label4);
        Controls.Add(cmbParity);
        Controls.Add(label5);
        Controls.Add(cmbStopBits);
        
        Controls.Add(btnConnect);
        Controls.Add(btnRefreshPorts);
        Controls.Add(lblStatus);
        
        Controls.Add(label9);
        Controls.Add(txtTcpIp);
        Controls.Add(label10);
        Controls.Add(txtTcpPort);
        Controls.Add(btnTcpConnect);
        Controls.Add(lblTcpStatus);
        
        Controls.Add(label6);
        Controls.Add(txtSlaveAddress);
        Controls.Add(label7);
        Controls.Add(txtStartAddress);
        Controls.Add(label8);
        Controls.Add(txtReadCount);
        Controls.Add(chkAutoRefresh);
        
        Controls.Add(btnReadHolding);
        Controls.Add(btnReadInput);
        Controls.Add(btnReadCoil);
        
        Controls.Add(btnWriteSingle);
        Controls.Add(btnWriteMultiple);
        Controls.Add(btnWriteCoil);
        Controls.Add(btnWriteMultipleCoil);
        
        Controls.Add(btnPlcCommunication);
        Controls.Add(btnDataCurves);
        Controls.Add(btnBatchRead);
        
        Controls.Add(dgvData);
        
        Margin = new Padding(5);
        Name = "Form1";
        Text = "Modbus主站调试工具";
        ((System.ComponentModel.ISupportInitialize)dgvData).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    // 串口配置区域
    private System.Windows.Forms.ComboBox cmbComPort;
    private System.Windows.Forms.ComboBox cmbBaudRate;
    private System.Windows.Forms.ComboBox cmbDataBits;
    private System.Windows.Forms.ComboBox cmbParity;
    private System.Windows.Forms.ComboBox cmbStopBits;
    private System.Windows.Forms.Button btnConnect;
    private System.Windows.Forms.Button btnRefreshPorts;
    private System.Windows.Forms.Label lblStatus;
    
    // 标签
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.Label label4;
    private System.Windows.Forms.Label label5;
    
    // Modbus TCP区域
    private System.Windows.Forms.TextBox txtTcpIp;
    private System.Windows.Forms.TextBox txtTcpPort;
    private System.Windows.Forms.Button btnTcpConnect;
    private System.Windows.Forms.Label lblTcpStatus;
    private System.Windows.Forms.Label label9;
    private System.Windows.Forms.Label label10;
    
    // 通信参数区域
    private System.Windows.Forms.TextBox txtSlaveAddress;
    private System.Windows.Forms.TextBox txtStartAddress;
    private System.Windows.Forms.TextBox txtReadCount;
    private System.Windows.Forms.Label label6;
    private System.Windows.Forms.Label label7;
    private System.Windows.Forms.Label label8;
    private System.Windows.Forms.CheckBox chkAutoRefresh;
    
    // 读取按钮
    private System.Windows.Forms.Button btnReadHolding;
    private System.Windows.Forms.Button btnReadInput;
    private System.Windows.Forms.Button btnReadCoil;
    
    // 写入按钮
    private System.Windows.Forms.Button btnWriteSingle;
    private System.Windows.Forms.Button btnWriteMultiple;
    private System.Windows.Forms.Button btnWriteCoil;
    private System.Windows.Forms.Button btnWriteMultipleCoil;
    
    // 其他功能按钮
    private System.Windows.Forms.Button btnPlcCommunication;
    private System.Windows.Forms.Button btnDataCurves;
    private System.Windows.Forms.Button btnBatchRead;
    
    // 数据表格
    private System.Windows.Forms.DataGridView dgvData;
    }
}

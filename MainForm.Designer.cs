namespace ModbusMaster
{
    partial class MainForm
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
        this.btnModbusMaster = new System.Windows.Forms.Button();
        this.btnPlcCommunication = new System.Windows.Forms.Button();
        this.btnDataCurves = new System.Windows.Forms.Button();
        this.btnUserManagement = new System.Windows.Forms.Button();
        this.btnConfiguration = new System.Windows.Forms.Button();
        this.btnAlarmManagement = new System.Windows.Forms.Button();
        this.btnLogout = new System.Windows.Forms.Button();
        this.lblCurrentUser = new System.Windows.Forms.Label();
        this.label1 = new System.Windows.Forms.Label();
        this.SuspendLayout();
        // 
        // btnModbusMaster
        // 
        this.btnModbusMaster.Location = new System.Drawing.Point(50, 60);
        this.btnModbusMaster.Name = "btnModbusMaster";
        this.btnModbusMaster.Size = new System.Drawing.Size(150, 40);
        this.btnModbusMaster.TabIndex = 0;
        this.btnModbusMaster.Text = "Modbus 主站调试";
        this.btnModbusMaster.UseVisualStyleBackColor = true;
        this.btnModbusMaster.Click += new System.EventHandler(this.btnModbusMaster_Click);
        // 
        // btnPlcCommunication
        // 
        this.btnPlcCommunication.Location = new System.Drawing.Point(250, 60);
        this.btnPlcCommunication.Name = "btnPlcCommunication";
        this.btnPlcCommunication.Size = new System.Drawing.Size(150, 40);
        this.btnPlcCommunication.TabIndex = 1;
        this.btnPlcCommunication.Text = "PLC 通信";
        this.btnPlcCommunication.UseVisualStyleBackColor = true;
        this.btnPlcCommunication.Click += new System.EventHandler(this.btnPlcCommunication_Click);
        // 
        // btnDataCurves
        // 
        this.btnDataCurves.Location = new System.Drawing.Point(450, 60);
        this.btnDataCurves.Name = "btnDataCurves";
        this.btnDataCurves.Size = new System.Drawing.Size(150, 40);
        this.btnDataCurves.TabIndex = 2;
        this.btnDataCurves.Text = "数据曲线与报表";
        this.btnDataCurves.UseVisualStyleBackColor = true;
        this.btnDataCurves.Click += new System.EventHandler(this.btnDataCurves_Click);
        // 
        // btnUserManagement
        // 
        this.btnUserManagement.Location = new System.Drawing.Point(50, 140);
        this.btnUserManagement.Name = "btnUserManagement";
        this.btnUserManagement.Size = new System.Drawing.Size(150, 40);
        this.btnUserManagement.TabIndex = 3;
        this.btnUserManagement.Text = "用户管理";
        this.btnUserManagement.UseVisualStyleBackColor = true;
        this.btnUserManagement.Click += new System.EventHandler(this.btnUserManagement_Click);
        // 
        // btnConfiguration
        // 
        this.btnConfiguration.Location = new System.Drawing.Point(250, 140);
        this.btnConfiguration.Name = "btnConfiguration";
        this.btnConfiguration.Size = new System.Drawing.Size(150, 40);
        this.btnConfiguration.TabIndex = 4;
        this.btnConfiguration.Text = "系统配置";
        this.btnConfiguration.UseVisualStyleBackColor = true;
        this.btnConfiguration.Click += new System.EventHandler(this.btnConfiguration_Click);
        // 
        // btnAlarmManagement
        // 
        this.btnAlarmManagement.Location = new System.Drawing.Point(450, 100);
        this.btnAlarmManagement.Name = "btnAlarmManagement";
        this.btnAlarmManagement.Size = new System.Drawing.Size(150, 40);
        this.btnAlarmManagement.TabIndex = 5;
        this.btnAlarmManagement.Text = "报警管理";
        this.btnAlarmManagement.UseVisualStyleBackColor = true;
        this.btnAlarmManagement.Click += new System.EventHandler(this.btnAlarmManagement_Click);
        // 
        // btnPointConfig
        // 
        this.btnPointConfig = new System.Windows.Forms.Button();
        this.btnPointConfig.Location = new System.Drawing.Point(450, 150);
        this.btnPointConfig.Name = "btnPointConfig";
        this.btnPointConfig.Size = new System.Drawing.Size(150, 40);
        this.btnPointConfig.TabIndex = 6;
        this.btnPointConfig.Text = "点位配置";
        this.btnPointConfig.UseVisualStyleBackColor = true;
        this.btnPointConfig.Click += new System.EventHandler(this.btnPointConfig_Click);
        // 
        // btnLogout
        // 
        this.btnLogout.Location = new System.Drawing.Point(550, 20);
        this.btnLogout.Name = "btnLogout";
        this.btnLogout.Size = new System.Drawing.Size(100, 23);
        this.btnLogout.TabIndex = 7;
        this.btnLogout.Text = "退出登录";
        this.btnLogout.UseVisualStyleBackColor = true;
        this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
        // 
        // lblCurrentUser
        // 
        this.lblCurrentUser.AutoSize = true;
        this.lblCurrentUser.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblCurrentUser.Location = new System.Drawing.Point(100, 24);
        this.lblCurrentUser.Name = "lblCurrentUser";
        this.lblCurrentUser.Size = new System.Drawing.Size(80, 17);
        this.lblCurrentUser.TabIndex = 7;
        this.lblCurrentUser.Text = "当前用户: ";
        // 
        // label1
        // 
        this.label1.AutoSize = true;
        this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.label1.Location = new System.Drawing.Point(20, 24);
        this.label1.Name = "label1";
        this.label1.Size = new System.Drawing.Size(74, 17);
        this.label1.TabIndex = 8;
        this.label1.Text = "欢迎使用: ";
        // 
        // MainForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(684, 250);
        this.Controls.Add(this.label1);
        this.Controls.Add(this.lblCurrentUser);
        this.Controls.Add(this.btnLogout);
        this.Controls.Add(this.btnAlarmManagement);
        this.Controls.Add(this.btnPointConfig);
        this.Controls.Add(this.btnConfiguration);
        this.Controls.Add(this.btnUserManagement);
        this.Controls.Add(this.btnDataCurves);
        this.Controls.Add(this.btnPlcCommunication);
        this.Controls.Add(this.btnModbusMaster);
        this.Name = "MainForm";
        this.Text = "工业监控系统主界面";
        this.ResumeLayout(false);
        this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.Button btnModbusMaster;
    private System.Windows.Forms.Button btnPlcCommunication;
    private System.Windows.Forms.Button btnDataCurves;
    private System.Windows.Forms.Button btnUserManagement;
    private System.Windows.Forms.Button btnConfiguration;
    private System.Windows.Forms.Button btnAlarmManagement;
    private System.Windows.Forms.Button btnPointConfig;
    private System.Windows.Forms.Button btnLogout;
    private System.Windows.Forms.Label lblCurrentUser;
    private System.Windows.Forms.Label label1;
    }
}

namespace ModbusMaster
{
    partial class LoginForm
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
        label1 = new Label();
        label2 = new Label();
        txtUsername = new TextBox();
        txtPassword = new TextBox();
        btnLogin = new Button();
        btnCancel = new Button();
        SuspendLayout();
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Location = new Point(79, 80);
        label1.Margin = new Padding(5, 0, 5, 0);
        label1.Name = "label1";
        label1.Size = new Size(64, 24);
        label1.TabIndex = 0;
        label1.Text = "用户名";
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Location = new Point(79, 144);
        label2.Margin = new Padding(5, 0, 5, 0);
        label2.Name = "label2";
        label2.Size = new Size(46, 24);
        label2.TabIndex = 1;
        label2.Text = "密码";
        // 
        // txtUsername
        // 
        txtUsername.Location = new Point(189, 74);
        txtUsername.Margin = new Padding(5, 5, 5, 5);
        txtUsername.Name = "txtUsername";
        txtUsername.Size = new Size(233, 30);
        txtUsername.TabIndex = 2;
        // 
        // txtPassword
        // 
        txtPassword.Location = new Point(189, 138);
        txtPassword.Margin = new Padding(5, 5, 5, 5);
        txtPassword.Name = "txtPassword";
        txtPassword.PasswordChar = '*';
        txtPassword.Size = new Size(233, 30);
        txtPassword.TabIndex = 3;
        // 
        // btnLogin
        // 
        btnLogin.Location = new Point(189, 208);
        btnLogin.Margin = new Padding(5, 5, 5, 5);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(110, 37);
        btnLogin.TabIndex = 4;
        btnLogin.Text = "登录";
        btnLogin.UseVisualStyleBackColor = true;
        btnLogin.Click += btnLogin_Click;
        // 
        // btnCancel
        // 
        btnCancel.Location = new Point(314, 208);
        btnCancel.Margin = new Padding(5, 5, 5, 5);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(110, 37);
        btnCancel.TabIndex = 5;
        btnCancel.Text = "取消";
        btnCancel.UseVisualStyleBackColor = true;
        btnCancel.Click += btnCancel_Click;
        // 
        // LoginForm
        // 
        AutoScaleDimensions = new SizeF(11F, 24F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(572, 320);
        Controls.Add(btnCancel);
        Controls.Add(btnLogin);
        Controls.Add(txtPassword);
        Controls.Add(txtUsername);
        Controls.Add(label2);
        Controls.Add(label1);
        Margin = new Padding(5, 5, 5, 5);
        Name = "LoginForm";
        Text = "工业监控系统 - 登录";
        FormClosing += LoginForm_FormClosing;
        ResumeLayout(false);
        PerformLayout();

    }

    #endregion

    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.TextBox txtUsername;
    private System.Windows.Forms.TextBox txtPassword;
    private System.Windows.Forms.Button btnLogin;
    private System.Windows.Forms.Button btnCancel;
    }
}

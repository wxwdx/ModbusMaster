namespace ModbusMaster
{
    partial class UserManagementForm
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
        this.dgvUsers = new System.Windows.Forms.DataGridView();
        this.label1 = new System.Windows.Forms.Label();
        this.label2 = new System.Windows.Forms.Label();
        this.txtUsername = new System.Windows.Forms.TextBox();
        this.txtPassword = new System.Windows.Forms.TextBox();
        this.chkIsAdmin = new System.Windows.Forms.CheckBox();
        this.btnAddUser = new System.Windows.Forms.Button();
        this.btnUpdateUser = new System.Windows.Forms.Button();
        this.btnDeleteUser = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
        this.SuspendLayout();
        // 
        // dgvUsers
        // 
        this.dgvUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvUsers.Location = new System.Drawing.Point(20, 20);
        this.dgvUsers.Name = "dgvUsers";
        this.dgvUsers.RowTemplate.Height = 25;
        this.dgvUsers.Size = new System.Drawing.Size(400, 200);
        this.dgvUsers.TabIndex = 0;
        this.dgvUsers.SelectionChanged += new System.EventHandler(this.dgvUsers_SelectionChanged);
        // 
        // label1
        // 
        this.label1.AutoSize = true;
        this.label1.Location = new System.Drawing.Point(20, 240);
        this.label1.Name = "label1";
        this.label1.Size = new System.Drawing.Size(44, 15);
        this.label1.TabIndex = 1;
        this.label1.Text = "用户名";
        // 
        // label2
        // 
        this.label2.AutoSize = true;
        this.label2.Location = new System.Drawing.Point(20, 280);
        this.label2.Name = "label2";
        this.label2.Size = new System.Drawing.Size(44, 15);
        this.label2.TabIndex = 2;
        this.label2.Text = "密码";
        // 
        // txtUsername
        // 
        this.txtUsername.Location = new System.Drawing.Point(80, 236);
        this.txtUsername.Name = "txtUsername";
        this.txtUsername.Size = new System.Drawing.Size(150, 23);
        this.txtUsername.TabIndex = 3;
        // 
        // txtPassword
        // 
        this.txtPassword.Location = new System.Drawing.Point(80, 276);
        this.txtPassword.Name = "txtPassword";
        this.txtPassword.Size = new System.Drawing.Size(150, 23);
        this.txtPassword.TabIndex = 4;
        // 
        // chkIsAdmin
        // 
        this.chkIsAdmin.AutoSize = true;
        this.chkIsAdmin.Location = new System.Drawing.Point(80, 310);
        this.chkIsAdmin.Name = "chkIsAdmin";
        this.chkIsAdmin.Size = new System.Drawing.Size(70, 19);
        this.chkIsAdmin.TabIndex = 5;
        this.chkIsAdmin.Text = "管理员";
        this.chkIsAdmin.UseVisualStyleBackColor = true;
        // 
        // btnAddUser
        // 
        this.btnAddUser.Location = new System.Drawing.Point(260, 236);
        this.btnAddUser.Name = "btnAddUser";
        this.btnAddUser.Size = new System.Drawing.Size(70, 23);
        this.btnAddUser.TabIndex = 6;
        this.btnAddUser.Text = "添加";
        this.btnAddUser.UseVisualStyleBackColor = true;
        this.btnAddUser.Click += new System.EventHandler(this.btnAddUser_Click);
        // 
        // btnUpdateUser
        // 
        this.btnUpdateUser.Location = new System.Drawing.Point(260, 276);
        this.btnUpdateUser.Name = "btnUpdateUser";
        this.btnUpdateUser.Size = new System.Drawing.Size(70, 23);
        this.btnUpdateUser.TabIndex = 7;
        this.btnUpdateUser.Text = "修改";
        this.btnUpdateUser.UseVisualStyleBackColor = true;
        this.btnUpdateUser.Click += new System.EventHandler(this.btnUpdateUser_Click);
        // 
        // btnDeleteUser
        // 
        this.btnDeleteUser.Location = new System.Drawing.Point(260, 310);
        this.btnDeleteUser.Name = "btnDeleteUser";
        this.btnDeleteUser.Size = new System.Drawing.Size(70, 23);
        this.btnDeleteUser.TabIndex = 8;
        this.btnDeleteUser.Text = "删除";
        this.btnDeleteUser.UseVisualStyleBackColor = true;
        this.btnDeleteUser.Click += new System.EventHandler(this.btnDeleteUser_Click);
        // 
        // UserManagementForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(444, 351);
        this.Controls.Add(this.btnDeleteUser);
        this.Controls.Add(this.btnUpdateUser);
        this.Controls.Add(this.btnAddUser);
        this.Controls.Add(this.chkIsAdmin);
        this.Controls.Add(this.txtPassword);
        this.Controls.Add(this.txtUsername);
        this.Controls.Add(this.label2);
        this.Controls.Add(this.label1);
        this.Controls.Add(this.dgvUsers);
        this.Name = "UserManagementForm";
        this.Text = "用户管理";
        ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.DataGridView dgvUsers;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.TextBox txtUsername;
    private System.Windows.Forms.TextBox txtPassword;
    private System.Windows.Forms.CheckBox chkIsAdmin;
    private System.Windows.Forms.Button btnAddUser;
    private System.Windows.Forms.Button btnUpdateUser;
    private System.Windows.Forms.Button btnDeleteUser;
    }
}

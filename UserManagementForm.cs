using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using ModbusMaster.Models;
using ModbusMaster.Utils;



// 最通俗比喻
// namespace = 你的班级
// class = 你这个人
// partial = 你的身体分成了「上半身」和「下半身」，合起来才是完整的你
namespace ModbusMaster
{
    /// <summary>
    /// 用户管理表单
    /// 用于管理系统用户和权限
    /// </summary>
    public partial class UserManagementForm : Form
    {
        // 用户信息字典
        private Dictionary<string, UserModel> _users;

        /// <summary>
        /// 构造函数
        /// 初始化表单和所有组件
        /// </summary>
        public UserManagementForm()
        {
            // 初始化表单组件
            InitializeComponent();
            // 初始化用户信息
            InitializeUsers();
            // 初始化数据表格
            InitializeDataGridView();
            // 加载用户列表
            LoadUsers();
        }
        
        /// <summary>
        /// 初始化数据表格
        /// 为DataGridView添加列
        /// </summary>
        private void InitializeDataGridView()
        {
            // 检查dgvUsers控件是否存在
            if (Controls.Find("dgvUsers", true).Length > 0)
            {
                DataGridView usersDataGridView = (DataGridView)Controls.Find("dgvUsers", true)[0];
                // 清空现有列
                usersDataGridView.Columns.Clear();
                
                // 添加列
                usersDataGridView.Columns.Add("username", "用户名");
                usersDataGridView.Columns.Add("role", "角色");
                
                // 设置列宽
                usersDataGridView.Columns["username"].Width = 150;
                usersDataGridView.Columns["role"].Width = 100;
            }
        }

        // 用户数据文件路径
        private string _userDataFile = "users.json";

        /// <summary>
        /// 初始化用户信息
        /// </summary>
        private void InitializeUsers()
        {
            // 尝试从文件加载用户数据
            if (LoadUsersFromFile())
            {
                LogManager.Information("从文件加载用户数据成功");
            }
            else
            {
                // 如果加载失败，使用默认用户（使用MD5加密）
                _users = new Dictionary<string, UserModel>
                {
                    // 管理员用户
                    { "admin", CreateUserWithEncryptedPassword("admin", "admin123", "管理员") },
                    // 普通用户
                    { "user", CreateUserWithEncryptedPassword("user", "user123", "普通用户") }
                };
                // 保存默认用户到文件
                SaveUsersToFile();
                LogManager.Information("使用默认用户数据并保存到文件");
            }
        }

        /// <summary>
        /// 从文件加载用户数据
        /// </summary>
        /// <returns>是否加载成功</returns>
        private bool LoadUsersFromFile()
        {
            try
            {
                if (File.Exists(_userDataFile))
                {
                    string jsonContent = File.ReadAllText(_userDataFile);
                    var usersList = JsonSerializer.Deserialize<List<UserModel>>(jsonContent);
                    
                    if (usersList != null)
                    {
                        _users = new Dictionary<string, UserModel>();
                        foreach (var user in usersList)
                        {
                            _users[user.Username] = user;
                        }
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, "加载用户数据失败");
            }
            return false;
        }

        /// <summary>
        /// 创建带有加密密码的用户
        /// </summary>
        /// <param name="username">用户名</param>
        /// <param name="password">明文密码</param>
        /// <param name="role">角色</param>
        /// <returns>用户信息</returns>
        private UserModel CreateUserWithEncryptedPassword(string username, string password, string role)
        {
            // 生成随机盐值
            string salt = EncryptionHelper.GenerateSalt();
            
            // 计算加密后的密码
            string encryptedPassword = EncryptionHelper.EncryptPassword(password, salt);
            
            // 创建用户信息
            return new UserModel
            {
                Username = username,
                Password = encryptedPassword,
                Salt = salt,
                Role = role
            };
        }

        /// <summary>
        /// 保存用户数据到文件
        /// </summary>
        private void SaveUsersToFile()
        {
            try
            {
                var usersList = _users.Values.ToList();
                string jsonContent = JsonSerializer.Serialize(usersList, new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                });
                File.WriteAllText(_userDataFile, jsonContent);
                LogManager.Information("用户数据保存成功");
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, "保存用户数据失败");
            }
        }

        /// <summary>
        /// 加载用户列表
        /// </summary>
        private void LoadUsers()
        {
            // 清空用户列表
            if (Controls.Find("dgvUsers", true).Length > 0)
            {
                DataGridView usersDataGridView = (DataGridView)Controls.Find("dgvUsers", true)[0];
                usersDataGridView.Rows.Clear();
                // 添加用户到列表
                foreach (var user in _users.Values)
                {
                    usersDataGridView.Rows.Add(user.Username, user.Role);
                }
            }
        }

        /// <summary>
        /// 添加用户按钮点击事件
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="e">事件参数</param>
        private void btnAddUser_Click(object sender, EventArgs e)
        {
            // 获取用户名
            string username = "";
            if (Controls.Find("txtUsername", true).Length > 0)
            {
                TextBox usernameTextBox = (TextBox)Controls.Find("txtUsername", true)[0];
                username = usernameTextBox.Text.Trim();
            }

            // 获取密码
            string password = "";
            if (Controls.Find("txtPassword", true).Length > 0)
            {
                TextBox passwordTextBox = (TextBox)Controls.Find("txtPassword", true)[0];
                password = passwordTextBox.Text.Trim();
            }

            // 获取角色
            string role = "普通用户";
            // 检查是否有管理员复选框
            if (Controls.Find("chkIsAdmin", true).Length > 0)
            {
                CheckBox adminCheckBox = (CheckBox)Controls.Find("chkIsAdmin", true)[0];
                role = adminCheckBox.Checked ? "管理员" : "普通用户";
            }
            // 兼容原来的ComboBox方式
            else if (Controls.Find("cmbRole", true).Length > 0)
            {
                ComboBox roleComboBox = (ComboBox)Controls.Find("cmbRole", true)[0];
                role = roleComboBox.SelectedItem?.ToString() ?? "普通用户";
            }

            // 检查用户名、密码和角色是否为空
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(role))
            {
                MessageBox.Show("请输入用户名、密码和角色");
                return;
            }

            // 检查用户是否已存在
            if (_users.ContainsKey(username))
            {
                MessageBox.Show("用户名已存在");
                return;
            }

            // 添加用户（使用MD5加密）
            _users.Add(username, CreateUserWithEncryptedPassword(username, password, role));
            // 保存用户数据到文件
            SaveUsersToFile();
            // 重新加载用户列表
            LoadUsers();
            // 清空输入框
            if (Controls.Find("txtUsername", true).Length > 0)
            {
                TextBox usernameTextBox = (TextBox)Controls.Find("txtUsername", true)[0];
                usernameTextBox.Text = "";
            }
            if (Controls.Find("txtPassword", true).Length > 0)
            {
                TextBox passwordTextBox = (TextBox)Controls.Find("txtPassword", true)[0];
                passwordTextBox.Text = "";
            }
            //这里没有这个控件！！！
            if (Controls.Find("cmbRole", true).Length > 0)
            {
                ComboBox roleComboBox = (ComboBox)Controls.Find("cmbRole", true)[0];
                roleComboBox.SelectedIndex = 0;
            }
        }

        /// <summary>
        /// 修改用户按钮点击事件
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="e">事件参数</param>
        private void btnModifyUser_Click(object sender, EventArgs e)
        {
            // 检查是否选择了用户
            string username = "";
            if (Controls.Find("dgvUsers", true).Length > 0)
            {
                DataGridView usersDataGridView = (DataGridView)Controls.Find("dgvUsers", true)[0];
                if (usersDataGridView.SelectedRows.Count == 0)
                {
                    MessageBox.Show("请选择要修改的用户");
                    return;
                }
                username = usersDataGridView.SelectedRows[0].Cells[0].Value?.ToString();
            }

            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("请选择要修改的用户");
                return;
            }

            // 获取密码
            string password = "";
            if (Controls.Find("txtPassword", true).Length > 0)
            {
                TextBox passwordTextBox = (TextBox)Controls.Find("txtPassword", true)[0];
                password = passwordTextBox.Text.Trim();
            }

            // 获取角色
            string role = "普通用户";
            // 检查是否有管理员复选框
            if (Controls.Find("chkIsAdmin", true).Length > 0)
            {
                CheckBox adminCheckBox = (CheckBox)Controls.Find("chkIsAdmin", true)[0];
                role = adminCheckBox.Checked ? "管理员" : "普通用户";
            }
            // 兼容原来的ComboBox方式
            else if (Controls.Find("cmbRole", true).Length > 0)
            {
                ComboBox roleComboBox = (ComboBox)Controls.Find("cmbRole", true)[0];
                role = roleComboBox.SelectedItem?.ToString() ?? "普通用户";
            }

            // 检查密码和角色是否为空
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(role))
            {
                MessageBox.Show("请输入密码和角色");
                return;
            }

            // 修改用户（使用MD5加密）
            _users[username] = CreateUserWithEncryptedPassword(username, password, role);
            // 保存用户数据到文件
            SaveUsersToFile();
            // 重新加载用户列表
            LoadUsers();
        }

        /// <summary>
        /// 删除用户按钮点击事件
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="e">事件参数</param>
        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            // 检查是否选择了用户
            string username = "";
            if (Controls.Find("dgvUsers", true).Length > 0)
            {
                DataGridView usersDataGridView = (DataGridView)Controls.Find("dgvUsers", true)[0];
                if (usersDataGridView.SelectedRows.Count == 0)
                {
                    MessageBox.Show("请选择要删除的用户");
                    return;
                }
                username = usersDataGridView.SelectedRows[0].Cells[0].Value?.ToString();
            }

            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("请选择要删除的用户");
                return;
            }

            // 检查是否是管理员用户
            if (username == "admin")
            {
                MessageBox.Show("不能删除管理员用户");
                return;
            }

            // 确认删除
            if (MessageBox.Show("确定要删除该用户吗？", "确认删除", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                // 删除用户
                _users.Remove(username);
                // 保存用户数据到文件
                SaveUsersToFile();
                // 重新加载用户列表
                LoadUsers();
            }
        }

        /// <summary>
        /// 用户列表选择变化事件
        /// 当用户在表格中选择不同的用户行时触发
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="e">事件参数</param>
        private void dgvUsers_SelectionChanged(object sender, EventArgs e)
        {
            DataGridView usersDataGridView = sender as DataGridView;
            if (usersDataGridView != null && usersDataGridView.SelectedRows.Count > 0)
            {
                // 获取选中的用户名
                string username = usersDataGridView.SelectedRows[0].Cells[0].Value?.ToString();
                if (!string.IsNullOrEmpty(username) && _users.ContainsKey(username))
                {
                    // 获取用户信息
                    UserModel user = _users[username];
                    // 填充输入框
                    if (Controls.Find("txtUsername", true).Length > 0)
                    {
                        TextBox usernameTextBox = (TextBox)Controls.Find("txtUsername", true)[0];
                        usernameTextBox.Text = user.Username;
                    }
                    if (Controls.Find("txtPassword", true).Length > 0)
                    {
                        TextBox passwordTextBox = (TextBox)Controls.Find("txtPassword", true)[0];
                        passwordTextBox.Text = ""; // 密码输入框显示为空，不显示加密后的密码
                    }
                    // 检查是否有管理员复选框
                    if (Controls.Find("chkIsAdmin", true).Length > 0)
                    {
                        CheckBox adminCheckBox = (CheckBox)Controls.Find("chkIsAdmin", true)[0];
                        adminCheckBox.Checked = user.Role == "管理员";
                    }
                    // 兼容原来的ComboBox方式
                    else if (Controls.Find("cmbRole", true).Length > 0)
                    {
                        ComboBox roleComboBox = (ComboBox)Controls.Find("cmbRole", true)[0];
                        roleComboBox.SelectedItem = user.Role;
                    }
                }
            }
        }

        // 添加缺失的事件处理方法
        private void btnUpdateUser_Click(object sender, EventArgs e)
        {
            btnModifyUser_Click(sender, e);
        }
    }
}

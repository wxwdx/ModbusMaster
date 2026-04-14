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
using ModbusMaster.Utils;
using ModbusMaster.Models;

namespace ModbusMaster
{
    /// <summary>
    /// 登录表单
    /// 用于用户登录和身份验证
    /// 这是用户进入系统的第一个界面，负责验证用户身份
    /// </summary>
    public partial class LoginForm : Form
    {
        // 模拟用户数据库
        // 使用 Dictionary 存储用户名和对应的用户信息
        private Dictionary<string, UserModel> _users;

        /// <summary>
        /// 构造函数
        /// 初始化表单和所有组件
        /// 当创建 LoginForm 实例时会自动调用此方法
        /// </summary>
        public LoginForm()
        {
            // 初始化表单组件，这是 WinForm 自动生成的方法
            // 用于创建和设置表单上的所有控件
            InitializeComponent();
            
            // 初始化用户数据，创建模拟的用户账户
            InitializeUsers();
        }

        // 用户数据文件路径
        private string _userDataFile = "users.json";

        /// <summary>
        /// 初始化用户数据
        /// 从文件加载用户账户信息
        /// </summary>
        private void InitializeUsers()
        {
            // 尝试从文件加载用户数据
            if (LoadUsersFromFile())
            {
                LogManager.Information("从文件加载用户数据成功");
                // 显示加载的用户信息
                foreach (var user in _users)
                {
                    LogManager.Information("加载的用户：用户名={0}, 密码长度={1}, 盐值长度={2}", user.Key, user.Value.Password.Length, user.Value.Salt.Length);
                }
            }
            else
            {
                // 如果加载失败，使用默认用户
                _users = new Dictionary<string, UserModel>();
                
                // 创建管理员用户
                string adminSalt = EncryptionHelper.GenerateSalt();
                string adminPassword = EncryptionHelper.EncryptPassword("admin123", adminSalt);
                _users["admin"] = new UserModel
                {
                    Username = "admin",
                    Password = adminPassword,
                    Salt = adminSalt,
                    Role = "管理员"
                };
                LogManager.Information("创建管理员用户：用户名=admin, 密码={0}, 盐值={1}", adminPassword, adminSalt);
                
                // 创建普通用户
                string userSalt = EncryptionHelper.GenerateSalt();
                string userPassword = EncryptionHelper.EncryptPassword("user123", userSalt);
                _users["user"] = new UserModel
                {
                    Username = "user",
                    Password = userPassword,
                    Salt = userSalt,
                    Role = "普通用户"
                };
                LogManager.Information("创建普通用户：用户名=user, 密码={0}, 盐值={1}", userPassword, userSalt);
                
                LogManager.Information("使用默认用户数据");
            }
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
            LogManager.Information("为用户 {0} 生成盐值: {1}", username, salt);
            
            // 计算加密后的密码
            string encryptedPassword = EncryptionHelper.EncryptPassword(password, salt);
            LogManager.Information("用户 {0} 的加密密码: {1}", username, encryptedPassword);
            
            // 手动计算哈希值进行验证
            string combinedPassword = password + salt;
            using (var md5 = System.Security.Cryptography.MD5.Create())
            {
                byte[] hashBytes = md5.ComputeHash(System.Text.Encoding.UTF8.GetBytes(combinedPassword));
                string manualHash = Convert.ToBase64String(hashBytes);
                LogManager.Information("用户 {0} 的手动计算哈希值: {1}", username, manualHash);
                LogManager.Information("哈希值是否匹配: {0}", manualHash == encryptedPassword);
            }
            
            // 创建用户信息
            var user = new UserModel
            {
                Username = username,
                Password = encryptedPassword,
                Salt = salt,
                Role = role
            };
            
            LogManager.Information("创建用户 {0} 成功", username);
            return user;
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
                        bool needUpdate = false;
                        
                        foreach (var user in usersList)
                        {
                            // 检查密码是否已经加密（如果盐值为空）
                            if (string.IsNullOrEmpty(user.Salt))
                            {
                                // 密码未加密或使用旧的加密方式，需要重新加密
                                string salt = EncryptionHelper.GenerateSalt();
                                user.Salt = salt;
                                user.Password = EncryptionHelper.EncryptPassword(user.Password, salt);
                                needUpdate = true;
                            }
                            _users[user.Username] = user;
                        }
                        
                        // 如果有用户密码被加密，更新文件
                        if (needUpdate)
                        {
                            SaveUsersToFile();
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
                LogManager.Information("用户数据已更新并保存到文件");
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, "保存用户数据失败");
            }
        }

        /// <summary>
        /// 登录按钮点击事件
        /// 当用户点击登录按钮时触发
        /// </summary>
        /// <param name="sender">事件发送者，这里指登录按钮</param>
        /// <param name="e">事件参数，包含事件的相关信息</param>
        private void btnLogin_Click(object sender, EventArgs e)
        {
            // 获取用户名，Trim() 方法用于去除输入字符串前后的空格
            string username = txtUsername.Text.Trim();
            // 获取密码
            string password = txtPassword.Text.Trim();

            // 检查用户名和密码是否为空
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                // 记录警告日志
                LogManager.Warning("用户登录失败：用户名或密码为空");
                // 显示提示消息
                MessageBox.Show("请输入用户名和密码");
                // 终止方法执行
                return;
            }

            // 检查用户是否存在
            if (!_users.ContainsKey(username))
            {
                // 记录警告日志
                LogManager.Warning("用户登录失败：用户名不存在 - 用户名：{0}", username);
                MessageBox.Show("用户名不存在");
                return;
            }

            // 检查密码是否正确
            UserModel user = _users[username];
            
            // 添加详细日志
            LogManager.Information("验证密码：用户名={0}, 盐值={1}, 存储的密码={2}, 输入密码={3}", username, user.Salt, user.Password, password);
            
            // 验证密码
            bool isPasswordValid = EncryptionHelper.VerifyPassword(password, user.Salt, user.Password);
            LogManager.Information("密码验证结果：{0}", isPasswordValid);
            
            // 手动计算哈希值进行对比
            string combinedPassword = password + user.Salt;
            using (var md5 = System.Security.Cryptography.MD5.Create())
            {
                byte[] hashBytes = md5.ComputeHash(System.Text.Encoding.UTF8.GetBytes(combinedPassword));
                string computedHash = Convert.ToBase64String(hashBytes);
                LogManager.Information("手动计算的哈希值：{0}", computedHash);
                LogManager.Information("存储的哈希值：{0}", user.Password);
                LogManager.Information("哈希值是否匹配：{0}", computedHash == user.Password);
            }
            
            if (!isPasswordValid)
            {
                // 记录警告日志
                LogManager.Warning("用户登录失败：密码错误 - 用户名：{0}", username);
                // 显示详细的错误信息
                string errorMessage = $"登录失败！\n" +
                                     $"用户名：{username}\n" +
                                     $"密码：{password}\n" +
                                     $"盐值：{user.Salt}\n" +
                                     $"存储的密码：{user.Password}\n" +
                                     $"计算的哈希：{ComputeHash(password, user.Salt)}";
                MessageBox.Show(errorMessage, "登录失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 登录成功
            LogManager.Information("用户登录成功：{0} (角色：{1})", username, user.Role);
            
            // 隐藏当前登录表单
            this.Hide();
            //Application.Run(new MainForm()) 是标准 WinForm 入口写法，而你现在的代码是登录窗体作为启动窗体的写法：
            //把这个窗体设为 “程序的主线程锚点”—— 只要这个窗体没关，程序的主线程就一直运行；这个窗体一关，整个程序直接退出。
            // 创建并显示主表单，将当前登录用户信息传递给主表单
            MainForm mainForm = new MainForm(user);
            // 使用 ShowDialog() 显示主表单，这样主表单关闭后才会继续执行下面的代码
            mainForm.ShowDialog();
            
            // 关闭登录表单
            this.Close();
        }

        /// <summary>
        /// 退出按钮点击事件
        /// 当用户点击退出按钮时触发
        /// </summary>
        /// <param name="sender">事件发送者，这里指退出按钮</param>
        /// <param name="e">事件参数</param>
        private void btnExit_Click(object sender, EventArgs e)
        {
            // 关闭整个应用程序
            Application.Exit();
        }

        // 添加缺失的事件处理方法
        /// <summary>
        /// 取消按钮点击事件
        /// 当用户点击取消按钮时触发
        /// </summary>
        /// <param name="sender">事件发送者，这里指取消按钮</param>
        /// <param name="e">事件参数</param>
        private void btnCancel_Click(object sender, EventArgs e)
        {
            // 关闭整个应用程序
            Application.Exit();
        }

        /// <summary>
        /// 计算密码的哈希值
        /// </summary>
        /// <param name="password">密码</param>
        /// <param name="salt">盐值</param>
        /// <returns>哈希值</returns>
        private string ComputeHash(string password, string salt)
        {
            string combinedPassword = password + salt;
            using (var md5 = System.Security.Cryptography.MD5.Create())
            {
                byte[] hashBytes = md5.ComputeHash(System.Text.Encoding.UTF8.GetBytes(combinedPassword));
                return Convert.ToBase64String(hashBytes);
            }
        }

        /// <summary>
        /// 表单关闭事件
        /// 当登录表单关闭时触发
        /// </summary>
        /// <param name="sender">事件发送者，这里指登录表单</param>
        /// <param name="e">事件参数，包含表单关闭的相关信息</param>
        private void LoginForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // 可以添加表单关闭时的处理逻辑
            // 例如清理资源、保存数据等
        }
    }
}

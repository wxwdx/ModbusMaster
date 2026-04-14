using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ModbusMaster.Models;

namespace ModbusMaster
{
    /// <summary>
    /// 主界面表单
    /// 作为系统的主入口，提供导航到各个功能模块的入口
    /// 这是用户登录后看到的主要界面，包含了所有功能模块的入口按钮
    /// </summary>
    public partial class MainForm : Form
    {
        // 当前登录用户信息
        // 存储当前登录用户的详细信息，包括用户名、密码和角色
        private UserModel _currentUser;

        /// <summary>
        /// 构造函数
        /// 初始化表单和所有组件
        /// 当创建 MainForm 实例时会自动调用此方法
        /// </summary>
        /// <param name="user">当前登录用户信息，从登录表单传递过来</param>
        public MainForm(UserModel user)
        {
            // 初始化表单组件，这是 WinForm 自动生成的方法
            InitializeComponent();
            
            // 设置当前登录用户
            _currentUser = user;
            
            // 在CurrentUserManager中设置当前用户
            ModbusMaster.Utils.CurrentUserManager.SetCurrentUser(user);
            
            // 显示欢迎信息
            // 检查 lblWelcome 控件是否存在
            if (Controls.Find("lblWelcome", true).Length > 0)
            {
                // 找到欢迎标签控件并设置文本
                Label welcomeLabel = (Label)Controls.Find("lblWelcome", true)[0];
                welcomeLabel.Text = $"欢迎，{_currentUser.Username} ({_currentUser.Role})";
            }
            
            // 根据用户角色设置权限
            SetUserPermissions();
        }

        /// <summary>
        /// 根据用户角色设置权限
        /// 控制不同角色用户可以访问的功能
        /// </summary>
        private void SetUserPermissions()
        {
            // 检查是否是管理员用户
            if (_currentUser.Role != "管理员")
            {
                // 非管理员用户禁用用户管理按钮
                if (Controls.Find("btnUserManagement", true).Length > 0)
                {
                    Button userManagementButton = (Button)Controls.Find("btnUserManagement", true)[0];
                    userManagementButton.Enabled = false;
                }
            }
        }

        /// <summary>
        /// Modbus调试工具按钮点击事件
        /// 当用户点击 Modbus 调试工具按钮时触发
        /// </summary>
        /// <param name="sender">事件发送者，这里指 Modbus 调试工具按钮</param>
        /// <param name="e">事件参数</param>
        private void btnModbusTool_Click(object sender, EventArgs e)
        {
            // 创建并显示 Modbus 调试工具表单
            Form1 modbusForm = new Form1();
            // 使用 Show() 方法显示表单，这样可以同时打开多个表单
            modbusForm.Show();
        }

        /// <summary>
        /// PLC通信按钮点击事件
        /// 当用户点击 PLC 通信按钮时触发
        /// </summary>
        /// <param name="sender">事件发送者，这里指 PLC 通信按钮</param>
        /// <param name="e">事件参数</param>
        private void btnPlcCommunication_Click(object sender, EventArgs e)
        {
            // 创建并显示 PLC 通信表单
            Form2 plcForm = new Form2();
            plcForm.Show();
        }

        /// <summary>
        /// 数据曲线与报表按钮点击事件
        /// 当用户点击数据曲线与报表按钮时触发
        /// </summary>
        /// <param name="sender">事件发送者，这里指数据曲线与报表按钮</param>
        /// <param name="e">事件参数</param>
        private void btnDataCurves_Click(object sender, EventArgs e)
        {
            // 创建并显示数据曲线与报表表单
            Form3 dataForm = new Form3();
            dataForm.Show();
        }

        /// <summary>
        /// 系统配置按钮点击事件
        /// 当用户点击系统配置按钮时触发
        /// </summary>
        /// <param name="sender">事件发送者，这里指系统配置按钮</param>
        /// <param name="e">事件参数</param>
        private void btnConfiguration_Click(object sender, EventArgs e)
        {
            // 创建并显示系统配置表单
            ConfigurationForm configForm = new ConfigurationForm();
            configForm.Show();
        }

        /// <summary>
        /// 报警管理按钮点击事件
        /// 当用户点击报警管理按钮时触发
        /// </summary>
        /// <param name="sender">事件发送者，这里指报警管理按钮</param>
        /// <param name="e">事件参数</param>
        private void btnAlarmManagement_Click(object sender, EventArgs e)
        {
            // 创建并显示报警管理表单
            AlarmManagementForm alarmForm = new AlarmManagementForm();
            alarmForm.Show();
        }

        /// <summary>
        /// 点位配置按钮点击事件
        /// 当用户点击点位配置按钮时触发
        /// </summary>
        /// <param name="sender">事件发送者，这里指点位配置按钮</param>
        /// <param name="e">事件参数</param>
        private void btnPointConfig_Click(object sender, EventArgs e)
        {
            // 创建并显示点位配置表单
            PointConfigForm configForm = new PointConfigForm();
            configForm.Show();
        }

        /// <summary>
        /// 用户管理按钮点击事件
        /// 当用户点击用户管理按钮时触发
        /// </summary>
        /// <param name="sender">事件发送者，这里指用户管理按钮</param>
        /// <param name="e">事件参数</param>
        private void btnUserManagement_Click(object sender, EventArgs e)
        {
            // 创建并显示用户管理表单
            UserManagementForm userForm = new UserManagementForm();
            userForm.Show();
        }

        /// <summary>
        /// 退出系统按钮点击事件
        /// 当用户点击退出系统按钮时触发
        /// </summary>
        /// <param name="sender">事件发送者，这里指退出系统按钮</param>
        /// <param name="e">事件参数</param>
        private void btnExit_Click(object sender, EventArgs e)
        {
            // 关闭整个应用程序
            Application.Exit();
        }

        /// <summary>
        /// 注销按钮点击事件
        /// 当用户点击注销按钮时触发
        /// </summary>
        /// <param name="sender">事件发送者，这里指注销按钮</param>
        /// <param name="e">事件参数</param>
        private void btnLogout_Click(object sender, EventArgs e)
        {
            // 记录退出登录日志
            LogManager.Information("用户退出登录：{0}", _currentUser.Username);
            
            // 清除当前用户
            ModbusMaster.Utils.CurrentUserManager.ClearCurrentUser();
            
            // 关闭当前主表单
            this.Close();
            
            // 创建并显示登录表单，让用户可以重新登录
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
        }

        // 添加缺失的事件处理方法
        /// <summary>
        /// Modbus主站按钮点击事件
        /// 当用户点击 Modbus 主站按钮时触发
        /// </summary>
        /// <param name="sender">事件发送者，这里指 Modbus 主站按钮</param>
        /// <param name="e">事件参数</param>
        private void btnModbusMaster_Click(object sender, EventArgs e)
        {
            // 调用 Modbus 调试工具按钮的点击事件处理方法
            btnModbusTool_Click(sender, e);
        }
    }


}

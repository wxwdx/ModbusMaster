using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;
using ModbusMaster.BLL;

namespace ModbusMaster
{
    /// <summary>
    /// 程序入口类
    /// 负责应用程序的启动和初始化
    /// 这是整个应用程序的起点，所有代码从这里开始执行
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// 应用程序的主入口点
        /// [STAThread] 特性表示此应用程序使用单线程 apartments 模型
        /// 这是 WinForm 应用程序的标准设置
        /// </summary>
        [STAThread]
        static void Main()
        {
            try
            {
                // 初始化日志系统
                LogManager.Initialize();
                LogManager.Information("应用程序启动");
                
                // 初始化全局异常处理器
                GlobalExceptionHandler.Initialize();
                
                // 初始化共享管理器
                SharedManager.Initialize();
                
                // 测试配置保存功能
                ConfigurationForm.TestConfigSaveStatic();
                
                // 启用视觉样式，使应用程序界面更美观
                Application.EnableVisualStyles();
                
                // 设置兼容文本渲染为 false，使用新的 GDI+ 文本渲染
                // 这样可以获得更好的文本显示效果
                Application.SetCompatibleTextRenderingDefault(false);
                
                // 运行登录表单，作为应用程序的第一个界面
                // 这里创建了 LoginForm 的实例并启动它
                Application.Run(new LoginForm());
            }
            catch (Exception ex)
            {
                // 记录未处理的异常
                LogManager.Critical(ex, "应用程序发生未处理异常");
                MessageBox.Show($"应用程序发生错误: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // 清理共享管理器
                SharedManager.Cleanup();
                
                // 关闭日志系统
                LogManager.Close();
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ModbusMaster.BLL
{
    /// <summary>
    /// 全局异常处理类
    /// 捕获和处理应用程序中的异常
    /// </summary>
    public class GlobalExceptionHandler
    {
        /// <summary>
        /// 初始化全局异常处理
        /// </summary>
        public static void Initialize()
        {
            // 注册应用程序域异常处理
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

            // 注册Windows Forms异常处理
            //Thread = 界面线程（UI 线程）
            //WinForm 界面（按钮、文本框、窗口）都跑在主线程。
            Application.ThreadException += Application_ThreadException;

            // 注册任务并行库异常处理
            //Task = 异步任务（后台运行的代码）
            TaskScheduler.UnobservedTaskException += TaskScheduler_UnobservedTaskException;

            LogManager.Information("全局异常处理已初始化");
        }

        /// <summary>
        /// 处理应用程序域未处理异常
        /// </summary>
        /// <param name="sender">发送者</param>
        /// <param name="e">事件参数</param>
        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            var exception = e.ExceptionObject as Exception;
            if (exception != null)
            {
                HandleException(exception, "应用程序域未处理异常");
            }
        }

        /// <summary>
        /// 处理Windows Forms线程异常
        /// </summary>
        /// <param name="sender">发送者</param>
        /// <param name="e">事件参数</param>
        private static void Application_ThreadException(object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            HandleException(e.Exception, "Windows Forms线程异常");
        }

        /// <summary>
        /// 处理任务并行库未观察到的任务异常
        /// </summary>
        /// <param name="sender">发送者</param>
        /// <param name="e">事件参数</param>
        private static void TaskScheduler_UnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs e)
        {
            HandleException(e.Exception, "任务并行库未观察到的任务异常");
            //告诉系统：这个异常我已经接住了，你别让程序崩溃了！
            e.SetObserved(); // 标记异常为已观察
        }

        /// <summary>
        /// 处理异常
        /// </summary>
        /// <param name="ex">异常对象</param>
        /// <param name="context">异常上下文</param>
        public static void HandleException(Exception ex, string context = "未知上下文")
        {
            try
            {
                // 记录异常
                LogManager.Error(ex, context);

                // 显示异常信息
                ShowExceptionDialog(ex, context);

                // 尝试恢复系统状态
                TryRecoverSystem();
            }
            catch (Exception handlerEx)
            {
                // 处理异常处理程序本身的异常
                try
                {
                    LogManager.Error(handlerEx, "异常处理程序异常");
                }
                catch
                {
                    // 最后的安全网
                }
            }
        }

        /// <summary>
        /// 显示异常对话框
        /// </summary>
        /// <param name="ex">异常对象</param>
        /// <param name="context">异常上下文</param>
        private static void ShowExceptionDialog(Exception ex, string context)
        {
            try
            {
                string message = $"{context}\n\n" +
                               $"异常类型: {ex.GetType().Name}\n" +
                               $"异常消息: {ex.Message}\n" +
                               $"堆栈跟踪: {ex.StackTrace}\n";

                if (ex.InnerException != null)
                {
                    message += $"\n内部异常: {ex.InnerException.Message}\n" +
                              $"内部异常堆栈: {ex.InnerException.StackTrace}\n";
                }

                // 显示异常对话框
                MessageBox.Show(
                    message,
                    "系统异常",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            catch
            {
                // 对话框显示失败，忽略
            }
        }

        /// <summary>
        /// 尝试恢复系统状态
        /// </summary>
        private static void TryRecoverSystem()
        {
            try
            {
                // 这里可以添加系统恢复逻辑
                // 例如：重新初始化设备连接、清除缓存等
                LogManager.Information("尝试恢复系统状态");
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, "系统恢复失败");
            }
        }

        /// <summary>
        /// 安全执行操作
        /// </summary>
        /// <param name="action">要执行的操作</param>
        /// <param name="context">操作上下文</param>
        public static void SafeExecute(Action action, string context = "未知操作")
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                HandleException(ex, context);
            }
        }

        /// <summary>
        /// 安全执行函数
        /// </summary>
        /// <typeparam name="T">返回类型</typeparam>
        /// <param name="func">要执行的函数</param>
        /// <param name="defaultValue">默认返回值</param>
        /// <param name="context">操作上下文</param>
        /// <returns>函数执行结果或默认值</returns>
        //<T> = 占位符（代表任意类型）int string bool
        public static T SafeExecute<T>(Func<T> func, T defaultValue, string context = "未知操作")
        {
            try
            {
                return func();
            }
            catch (Exception ex)
            {
                HandleException(ex, context);
                //如果报错了，就返回这个默认值，不让程序崩
                return defaultValue;
            }
        }
    }
}
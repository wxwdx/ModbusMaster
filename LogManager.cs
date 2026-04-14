using System;
using System.IO;
using Serilog;
using Serilog.Events;

namespace ModbusMaster
{
    /// <summary>
    /// 日志管理类
    /// 使用 Serilog 实现日志功能
    /// 提供全局的日志记录方法
    /// </summary>
    public static class LogManager
    {
        /// <summary>
        /// 初始化日志系统
        /// 在应用程序启动时调用
        /// </summary>
        public static void Initialize()
        {
            // 创建日志目录
            string logDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
            if (!Directory.Exists(logDirectory))
            {
                Directory.CreateDirectory(logDirectory);
            }

            // 配置 Serilog
            Log.Logger = new LoggerConfiguration()
                // 最小日志级别
                .MinimumLevel.Debug()
                // 配置控制台输出
                .WriteTo.Console(
                    outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff}] [{Level:u3}] {Message:lj}{NewLine}{Exception}"
                )
                // 配置文件输出
                .WriteTo.File(
                    path: Path.Combine(logDirectory, "log-.txt"),
                    rollingInterval: RollingInterval.Day,  // 按天滚动
                    retainedFileCountLimit: 7,            // 保留7天的日志
                    outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff}] [{Level:u3}] {Message:lj}{NewLine}{Exception}",
                    restrictedToMinimumLevel: LogEventLevel.Information
                )
                // 配置错误日志单独文件
                .WriteTo.File(
                    path: Path.Combine(logDirectory, "error-.txt"),
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 14,  // 错误日志保留14天
                    outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff}] [{Level:u3}] {Message:lj}{NewLine}{Exception}",
                    restrictedToMinimumLevel: LogEventLevel.Error
                )
                .CreateLogger();

            // 记录日志系统初始化
            Log.Information("日志系统初始化完成");
        }

        /// <summary>
        /// 记录调试信息
        /// 用于详细的调试信息，生产环境通常会关闭
        /// </summary>
        /// <param name="message">日志消息</param>
        /// <param name="args">消息参数</param>
        public static void Debug(string message, params object[] args)
        {
            Log.Debug(message, args);
        }

        /// <summary>
        /// 记录信息
        /// 用于一般信息，如系统启动、用户登录等
        /// </summary>
        /// <param name="message">日志消息</param>
        /// <param name="args">消息参数</param>
        public static void Information(string message, params object[] args)
        {
            Log.Information(message, args);
        }

        /// <summary>
        /// 记录警告
        /// 用于警告信息，如连接超时、参数错误等
        /// </summary>
        /// <param name="message">日志消息</param>
        /// <param name="args">消息参数</param>
        public static void Warning(string message, params object[] args)
        {
            Log.Warning(message, args);
        }

        /// <summary>
        /// 记录错误
        /// 用于错误信息，如通信失败、异常等
        /// </summary>
        /// <param name="message">日志消息</param>
        /// <param name="args">消息参数</param>
        public static void Error(string message, params object[] args)
        {
            Log.Error(message, args);
        }

        /// <summary>
        /// 记录错误（带异常）
        /// 用于记录带有异常的错误
        /// </summary>
        /// <param name="exception">异常对象</param>
        /// <param name="message">日志消息</param>
        /// <param name="args">消息参数</param>
        public static void Error(Exception exception, string message, params object[] args)
        {
            Log.Error(exception, message, args);
        }

        /// <summary>
        /// 记录严重错误
        /// 用于严重错误，如系统崩溃、关键功能失效等
        /// </summary>
        /// <param name="message">日志消息</param>
        /// <param name="args">消息参数</param>
        public static void Critical(string message, params object[] args)
        {
            Log.Fatal(message, args);
        }

        /// <summary>
        /// 记录严重错误（带异常）
        /// 用于记录带有异常的严重错误
        /// </summary>
        /// <param name="exception">异常对象</param>
        /// <param name="message">日志消息</param>
        /// <param name="args">消息参数</param>
        public static void Critical(Exception exception, string message, params object[] args)
        {
            Log.Fatal(exception, message, args);
        }

        /// <summary>
        /// 关闭日志系统
        /// 在应用程序退出时调用
        /// </summary>
        public static void Close()
        {
            Log.Information("日志系统正在关闭");
            Log.CloseAndFlush();
        }
    }
}
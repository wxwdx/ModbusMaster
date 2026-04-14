using System;
using System.IO;
using System.Text.Json;

namespace ModbusMaster.Utils
{
    /// <summary>
    /// 配置管理类
    /// 提供配置的读取和应用功能
    /// 让系统的其他模块能够访问配置参数
    /// </summary>
    public class ConfigManager
    {
        // 配置文件路径
        private static string _configFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.json");
        
        // 配置数据
        private static ConfigData _config;
        
        // 配置数据类
        public class ConfigData
        {
            /// <summary>
            /// 数据刷新间隔（毫秒）
            /// </summary>
            public int RefreshInterval { get; set; } = 1000;

            /// <summary>
            /// 系统名称
            /// </summary>
            public string SystemName { get; set; } = "工业监控系统";

            /// <summary>
            /// 报警阈值（超过这个值报警）
            /// </summary>
            public int AlarmThreshold { get; set; } = 100000;

            /// <summary>
            /// 自动保存间隔（分钟）
            /// </summary>
            public int AutoSaveInterval { get; set; } = 5;

            /// <summary>
            /// 是否启用自动刷新数据
            /// </summary>
            public bool EnableAutoRefresh { get; set; } = true;

            /// <summary>
            /// 数据库连接字符串
            /// </summary>
            public string ConnectionString { get; set; } = "Server=localhost;Database=ModbusMaster;Trusted_Connection=True;TrustServerCertificate=True;";
        }

        /// <summary>
        /// 静态构造函数
        /// 初始化配置
        /// </summary>
        static ConfigManager()
        {
            LoadConfig();
        }

        /// <summary>
        /// 加载配置
        /// </summary>
        private static void LoadConfig()
        {
            try
            {
                if (File.Exists(_configFilePath))
                {
                    string configContent = File.ReadAllText(_configFilePath);
                    _config = JsonSerializer.Deserialize<ConfigData>(configContent);
                }
                else
                {
                    _config = new ConfigData();
                }
            }
            catch (Exception ex)
            {
                // 使用 Console.WriteLine 替代 LogManager.Error，避免循环依赖
                Console.WriteLine($"加载配置失败: {ex.Message}");
                _config = new ConfigData();
            }
        }

        /// <summary>
        /// 获取配置实例
        /// </summary>
        /// <returns>配置数据</returns>
        public static ConfigData GetConfig()
        {
            if (_config == null)
            {
                LoadConfig();
            }
            return _config;
        }

        /// <summary>
        /// 重新加载配置
        /// </summary>
        public static void ReloadConfig()
        {
            LoadConfig();
        }

        /// <summary>
        /// 获取数据刷新间隔（毫秒）
        /// </summary>
        /// <returns>刷新间隔</returns>
        public static int GetRefreshInterval()
        {
            return GetConfig().RefreshInterval;
        }

        /// <summary>
        /// 获取系统名称
        /// </summary>
        /// <returns>系统名称</returns>
        public static string GetSystemName()
        {
            return GetConfig().SystemName;
        }

        /// <summary>
        /// 获取报警阈值
        /// </summary>
        /// <returns>报警阈值</returns>
        public static int GetAlarmThreshold()
        {
            return GetConfig().AlarmThreshold;
        }

        /// <summary>
        /// 获取自动保存间隔（分钟）
        /// </summary>
        /// <returns>自动保存间隔</returns>
        public static int GetAutoSaveInterval()
        {
            return GetConfig().AutoSaveInterval;
        }

        /// <summary>
        /// 获取是否启用自动刷新
        /// </summary>
        /// <returns>是否启用自动刷新</returns>
        public static bool GetEnableAutoRefresh()
        {
            return GetConfig().EnableAutoRefresh;
        }

        /// <summary>
        /// 获取数据库连接字符串
        /// </summary>
        /// <returns>数据库连接字符串</returns>
        public static string GetConnectionString()
        {
            return GetConfig().ConnectionString;
        }

        /// <summary>
        /// 保存配置
        /// </summary>
        /// <param name="config">配置数据</param>
        public static void SaveConfig(ConfigData config)
        {
            try
            {
                string configContent = JsonSerializer.Serialize(config, new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                });
                File.WriteAllText(_configFilePath, configContent);
                _config = config;
            }
            catch (Exception ex)
            {
                // 使用 Console.WriteLine 替代 LogManager.Error，避免循环依赖
                Console.WriteLine($"保存配置失败: {ex.Message}");
            }
        }
    }
}

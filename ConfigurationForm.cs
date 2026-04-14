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

namespace ModbusMaster
{
    /// <summary>
    /// 系统配置窗口
    /// 作用：让用户设置系统参数（刷新速度、报警值、自动保存等）
    ///       并且把设置保存到文件，下次打开自动加载
    /// </summary>
    public partial class ConfigurationForm : Form
    {
        // ===================== 【1. 配置文件路径】 =====================
        // 配置文件保存在程序运行目录下，名字叫 config.json
        // json = 专门存配置的文本格式，简单、通用、易懂
        private string _configFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.json");

        /// <summary>
        /// 静态测试方法（给程序员测试用的）
        /// 作用：直接测试配置能不能保存
        /// 正式运行时可以不用
        /// </summary>
        public static void TestConfigSaveStatic()
        {
            // 拼接配置文件路径
            string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.json");

            Console.WriteLine("=== 配置保存测试 ===");
            Console.WriteLine("配置文件路径: " + configPath);
            Console.WriteLine("目录是否存在: " + Directory.Exists(Path.GetDirectoryName(configPath)));

            // 创建一个测试用的配置对象
            ConfigData testConfig = new ConfigData
            {
                RefreshInterval = 2000,
                SystemName = "测试系统",
                AlarmThreshold = 100000,
                AutoSaveInterval = 10,
                EnableAutoRefresh = false
            };

            // 把配置对象 转成 JSON 字符串（序列化）
            string testConfigContent = JsonSerializer.Serialize(testConfig, new JsonSerializerOptions
            {
                WriteIndented = true,                // 格式化JSON，让它好看
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping // 支持中文不乱码
            });

            Console.WriteLine("\n准备保存的配置内容:");
            Console.WriteLine(testConfigContent);

            // 把JSON字符串写入文件
            try
            {
                File.WriteAllText(configPath, testConfigContent);
                Console.WriteLine("\n✓ 配置保存成功！");
            }
            catch (Exception ex)
            {
                Console.WriteLine("\n✗ 配置保存失败: " + ex.Message);
            }
        }

        // ===================== 【2. 配置数据类】 =====================
        /// <summary>
        /// 配置数据类
        /// 作用：把所有配置项“打包”成一个对象，方便保存/读取
        /// </summary>
        private class ConfigData
        {
            /// <summary>
            /// 数据刷新间隔（毫秒）
            /// </summary>
            public int RefreshInterval { get; set; } = 100;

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
        }

        // ===================== 【3. 窗口构造函数】 =====================
        /// <summary>
        /// 窗口构造函数
        /// 窗口打开时最先运行
        /// </summary>
        public ConfigurationForm()
        {
            InitializeComponent();   // 初始化界面上的按钮、文本框
            LoadConfig();            // 加载已保存的配置，显示到界面上
            TestConfigSave();        // 测试保存功能（测试用）
        }

        /// <summary>
        /// 测试配置保存是否正常
        /// </summary>
        private void TestConfigSave()
        {
            // 创建测试配置
            ConfigData testConfig = new ConfigData
            {
                RefreshInterval = 2000,
                SystemName = "测试系统",
                AlarmThreshold = 75,
                AutoSaveInterval = 10,
                EnableAutoRefresh = false
            };

            // 转成JSON格式
            string testConfigContent = JsonSerializer.Serialize(testConfig, new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });

            // 写入文件
            try
            {
                File.WriteAllText(_configFilePath, testConfigContent);
            }
            catch (Exception ex)
            {
                Console.WriteLine("测试配置保存失败: " + ex.Message);
            }
        }

        // ===================== 【4. 加载配置】 =====================
        /// <summary>
        /// 加载配置
        /// 从ConfigManager读取配置，并显示到界面
        /// </summary>
        private void LoadConfig()
        {
            try
            {
                // 从ConfigManager获取配置
                var configData = ConfigManager.GetConfig();
                
                // 转换为本地ConfigData对象
                ConfigData config = new ConfigData
                {
                    RefreshInterval = configData.RefreshInterval,
                    SystemName = configData.SystemName,
                    AlarmThreshold = configData.AlarmThreshold,
                    AutoSaveInterval = configData.AutoSaveInterval,
                    EnableAutoRefresh = configData.EnableAutoRefresh
                };

                // 把配置显示到界面的文本框、复选框
                DisplayConfig(config);
            }
            catch (Exception ex)
            {
                // 读取出错 → 用默认值
                MessageBox.Show($"加载配置失败: {ex.Message}");
                SetDefaultConfig();
            }
        }

        /// <summary>
        /// 将配置显示到界面控件
        /// </summary>
        private void DisplayConfig(ConfigData config)
        {
            // 把刷新间隔显示到文本框
            if (Controls.Find("txtRefreshInterval", true).Length > 0)
            {
                TextBox refreshIntervalTextBox = (TextBox)Controls.Find("txtRefreshInterval", true)[0];
                refreshIntervalTextBox.Text = config.RefreshInterval.ToString();
            }

            // 系统名称
            if (Controls.Find("txtSystemName", true).Length > 0)
            {
                TextBox systemNameTextBox = (TextBox)Controls.Find("txtSystemName", true)[0];
                systemNameTextBox.Text = config.SystemName;
            }

            // 报警阈值
            if (Controls.Find("txtAlarmThreshold", true).Length > 0)
            {
                TextBox alarmThresholdTextBox = (TextBox)Controls.Find("txtAlarmThreshold", true)[0];
                alarmThresholdTextBox.Text = config.AlarmThreshold.ToString();
            }

            // 自动保存间隔
            if (Controls.Find("txtAutoSaveInterval", true).Length > 0)
            {
                TextBox autoSaveIntervalTextBox = (TextBox)Controls.Find("txtAutoSaveInterval", true)[0];
                autoSaveIntervalTextBox.Text = config.AutoSaveInterval.ToString();
            }

            // 自动刷新复选框
            if (Controls.Find("chkEnableAutoRefresh", true).Length > 0)
            {
                CheckBox enableAutoRefreshCheckBox = (CheckBox)Controls.Find("chkEnableAutoRefresh", true)[0];
                enableAutoRefreshCheckBox.Checked = config.EnableAutoRefresh;
            }
        }

        /// <summary>
        /// 设置默认配置
        /// </summary>
        private void SetDefaultConfig()
        {
            // 创建一个使用默认值的配置对象
            ConfigData defaultConfig = new ConfigData();
            // 显示到界面
            DisplayConfig(defaultConfig);
        }

        // ===================== 【5. 从界面读取配置】 =====================
        /// <summary>
        /// 从界面上的文本框、复选框读取值，打包成配置对象
        /// </summary>
        private ConfigData GetConfigFromUI()
        {
            ConfigData config = new ConfigData();

            // 读取刷新间隔（文本框 → 数字）
            if (Controls.Find("txtRefreshInterval", true).Length > 0)
            {
                TextBox refreshIntervalTextBox = (TextBox)Controls.Find("txtRefreshInterval", true)[0];
                if (int.TryParse(refreshIntervalTextBox.Text, out int refreshInterval))
                {
                    config.RefreshInterval = refreshInterval;
                }
            }

            // 读取系统名称
            if (Controls.Find("txtSystemName", true).Length > 0)
            {
                TextBox systemNameTextBox = (TextBox)Controls.Find("txtSystemName", true)[0];
                config.SystemName = systemNameTextBox.Text;
            }

            // 读取报警阈值
            if (Controls.Find("txtAlarmThreshold", true).Length > 0)
            {
                TextBox alarmThresholdTextBox = (TextBox)Controls.Find("txtAlarmThreshold", true)[0];
                if (int.TryParse(alarmThresholdTextBox.Text, out int alarmThreshold))
                {
                    config.AlarmThreshold = alarmThreshold;
                }
            }

            // 读取自动保存间隔
            if (Controls.Find("txtAutoSaveInterval", true).Length > 0)
            {
                TextBox autoSaveIntervalTextBox = (TextBox)Controls.Find("txtAutoSaveInterval", true)[0];
                if (int.TryParse(autoSaveIntervalTextBox.Text, out int autoSaveInterval))
                {
                    config.AutoSaveInterval = autoSaveInterval;
                }
            }

            // 读取是否自动刷新
            if (Controls.Find("chkEnableAutoRefresh", true).Length > 0)
            {
                CheckBox enableAutoRefreshCheckBox = (CheckBox)Controls.Find("chkEnableAutoRefresh", true)[0];
                config.EnableAutoRefresh = enableAutoRefreshCheckBox.Checked;
            }

            return config;
        }

        // ===================== 【6. 保存配置按钮】 =====================
        /// <summary>
        /// 保存按钮点击事件
        /// </summary>
        private void btnSaveConfig_Click(object sender, EventArgs e)
        {
            try
            {
                // 第一步：从界面读取配置
                ConfigData config = GetConfigFromUI();

                // 第二步：使用ConfigManager保存配置
                ConfigManager.SaveConfig(new ConfigManager.ConfigData
                {
                    RefreshInterval = config.RefreshInterval,
                    SystemName = config.SystemName,
                    AlarmThreshold = config.AlarmThreshold,
                    AutoSaveInterval = config.AutoSaveInterval,
                    EnableAutoRefresh = config.EnableAutoRefresh
                });

                MessageBox.Show("配置保存成功");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存配置失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 恢复默认按钮
        /// </summary>
        private void btnRestoreDefault_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("确定要恢复默认配置吗？", "确认恢复", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                SetDefaultConfig();
                MessageBox.Show("已恢复默认配置");
            }
        }

        /// <summary>
        /// 另一个保存按钮（和上面功能一样）
        /// </summary>
        private void btnSave_Click(object sender, EventArgs e)
        {
            btnSaveConfig_Click(sender, e);
        }

        /// <summary>
        /// 取消按钮 → 关闭窗口
        /// </summary>
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
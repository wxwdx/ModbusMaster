using System;
using System.Collections.Generic;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ModbusMaster;
using ModbusMaster.Models;

namespace ModbusMaster.BLL
{
    /// <summary>
    /// 报警管理器
    /// 负责处理报警的弹窗、声音和记录功能
    /// </summary>
    public class AlarmManager
    {
        // 业务逻辑层
        private BusinessLogic _businessLogic;
        
        // 数据访问对象
        private DAL.DataAccess _dataAccess;
        
        // 报警声音
        private SoundPlayer _alarmSound;
        
        // 报警历史
        private List<AlarmModel> _alarmHistory;

        /// <summary>
        /// 构造函数
        /// 初始化报警管理器
        /// </summary>
        /// <param name="businessLogic">业务逻辑层实例，由外部传入避免循环依赖</param>
        public AlarmManager(BusinessLogic businessLogic = null)
        {
            _businessLogic = businessLogic; // 允许为null，触发报警时再判断
            _dataAccess = new DAL.DataAccess();
            _alarmHistory = new List<AlarmModel>();
            InitializeAlarmSound();
        }

        /// <summary>
        /// 初始化报警声音
        /// </summary>
        private void InitializeAlarmSound()
        {
            try
            {
                // 创建默认的报警声音
                _alarmSound = new SoundPlayer();
                // 使用系统默认的蜂鸣音
                _alarmSound.Stream = System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream("System.Media.Sounds.Exclamation.wav");
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, "初始化报警声音失败");
            }
        }

        /// <summary>
        /// 触发报警
        /// </summary>
        /// <param name="device">设备名称</param>
        /// <param name="address">寄存器地址</param>
        /// <param name="value">报警值</param>
        /// <param name="message">报警消息</param>
        public void TriggerAlarm(string device, int address, double value, string message)
        {
            try
            {
                // 创建报警模型
                AlarmModel alarm = new AlarmModel
                {
                    Time = DateTime.Now,
                    Device = device,
                    Address = address,
                    Value = value,
                    Message = message,
                    Status = "未处理"
                };

                // 保存报警到数据库
                _businessLogic.SaveAlarm(device, address, value, message, "未处理");

                // 添加到报警历史
                _alarmHistory.Add(alarm);

                // 播放报警声音
                PlayAlarmSound();

                // 显示报警弹窗
                ShowAlarmPopup(alarm);

                // 记录报警日志
                LogManager.Warning($"报警触发: {message}");
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, "触发报警失败");
            }
        }

        /// <summary>
        /// 播放报警声音
        /// </summary>
        private void PlayAlarmSound()
        {
            try
            {
                if (_alarmSound != null)
                {
                    _alarmSound.Play();
                }
                else
                {
                    // 如果没有声音文件，使用系统蜂鸣音
                    Console.Beep(1000, 500);
                }
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, "播放报警声音失败");
            }
        }

        /// <summary>
        /// 显示报警弹窗
        /// </summary>
        /// <param name="alarm">报警模型</param>
        private void ShowAlarmPopup(AlarmModel alarm)
        {
            try
            {
                // 创建一个临时表单来获取UI线程
                Form tempForm = new Form();
                tempForm.TopMost = true;
                
                // 使用Invoke在UI线程中显示弹窗
                tempForm.Invoke(new Action(() =>
                {
                    try
                    {
                        // 创建报警弹窗
                        Form alarmForm = new Form
                        {
                            Text = "报警",
                            Size = new System.Drawing.Size(400, 200),
                            StartPosition = FormStartPosition.CenterScreen,
                            TopMost = true
                        };

                        // 添加标签
                        Label label = new Label
                        {
                            Text = $"时间: {alarm.Time}\n设备: {alarm.Device}\n地址: {alarm.Address}\n值: {alarm.Value}\n消息: {alarm.Message}",
                            Dock = DockStyle.Fill,
                            TextAlign = System.Drawing.ContentAlignment.MiddleCenter
                        };
                        alarmForm.Controls.Add(label);

                        // 添加确认按钮
                        Button button = new Button
                        {
                            Text = "确认",
                            Dock = DockStyle.Bottom
                        };
                        button.Click += (sender, e) => alarmForm.Close();
                        alarmForm.Controls.Add(button);

                        // 显示弹窗
                        alarmForm.ShowDialog();
                    }
                    catch (Exception ex)
                    {
                        LogManager.Error(ex, "显示报警弹窗失败");
                    }
                }));
                
                // 关闭临时表单
                tempForm.Dispose();
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, "显示报警弹窗失败");
            }
        }

        /// <summary>
        /// 获取报警历史
        /// </summary>
        /// <returns>报警历史列表</returns>
        public List<AlarmModel> GetAlarmHistory()
        {
            return _alarmHistory;
        }

        /// <summary>
        /// 处理报警
        /// </summary>
        /// <param name="alarmId">报警ID</param>
        public void HandleAlarm(int alarmId)
        {
            try
            {
                // 更新报警状态
                var alarm = _alarmHistory.FirstOrDefault(a => a.Id == alarmId);
                if (alarm != null)
                {
                    alarm.Status = "已处理";
                    LogManager.Information($"报警已处理: {alarm.Message}");
                }
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, "处理报警失败");
            }
        }

        /// <summary>
        /// 检查数据是否触发报警
        /// </summary>
        /// <param name="device">设备名称</param>
        /// <param name="address">寄存器地址</param>
        /// <param name="value">数据值</param>
        /// <returns>是否触发报警</returns>
        public bool CheckAlarm(string device, int address, double value)
        {
            try
            {
                // 从点位配置表获取报警阈值
                Models.PointConfigModel config = _dataAccess.GetPointConfig(device, address);
                if (config != null)
                {
                    // 检查上限报警
                    if (config.AlarmUpperLimit.HasValue && value > config.AlarmUpperLimit.Value)
                    {
                        string message = $"{device} {config.VarName} 值 {value} 超过上限 {config.AlarmUpperLimit.Value}";
                        TriggerAlarm(device, address, value, message);
                        return true;
                    }
                    
                    // 检查下限报警
                    if (config.AlarmLowerLimit.HasValue && value < config.AlarmLowerLimit.Value)
                    {
                        string message = $"{device} {config.VarName} 值 {value} 低于下限 {config.AlarmLowerLimit.Value}";
                        TriggerAlarm(device, address, value, message);
                        return true;
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, "检查报警失败");
                return false;
            }
        }
    }
}

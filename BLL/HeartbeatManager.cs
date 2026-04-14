using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using ModbusMaster.Models;

namespace ModbusMaster.BLL
{
    /// <summary>
    /// 心跳检测管理器
    /// 负责检测设备连接状态并在断线时自动重连
    /// </summary>
    public class HeartbeatManager
    {
        // 设备管理器
        private DeviceManager _deviceManager;
        
        // 心跳定时器
        private System.Timers.Timer _heartbeatTimer;
        
        // 心跳间隔（毫秒）
        private int _heartbeatInterval = 5000;
        
        // 设备列表
        private List<DeviceConfigModel> _devices;

        /// <summary>
        /// 构造函数
        /// 初始化心跳检测管理器
        /// </summary>
        /// <param name="deviceManager">设备管理器</param>
        public HeartbeatManager(DeviceManager deviceManager)
        {
            _deviceManager = deviceManager;
            _devices = new List<DeviceConfigModel>();
            InitializeHeartbeatTimer();
        }

        /// <summary>
        /// 初始化心跳定时器
        /// </summary>
        private void InitializeHeartbeatTimer()
        {
            _heartbeatTimer = new System.Timers.Timer();
            _heartbeatTimer.Interval = _heartbeatInterval;
            _heartbeatTimer.Elapsed += HeartbeatTimer_Elapsed;
        }

        /// <summary>
        /// 心跳定时器事件
        /// 定期检测设备连接状态
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="e">事件参数</param>
        private async void HeartbeatTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            try
            {
                foreach (var device in _devices.Where(d => d.Enabled))
                {
                    await CheckDeviceStatusAsync(device);
                }
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, "心跳检测失败");
            }
        }

        /// <summary>
        /// 检查设备状态
        /// </summary>
        /// <param name="device">设备配置</param>
        private async Task CheckDeviceStatusAsync(DeviceConfigModel device)
        {
            try
            {
                string status = _deviceManager.GetDeviceStatus(device.Name);
                if (status != "已连接")
                {
                    // 设备断线，尝试重连
                    LogManager.Warning($"设备 {device.Name} 断线，正在尝试重连...");
                    await _deviceManager.ConnectDeviceAsync(device);
                    
                    // 检查重连是否成功
                    status = _deviceManager.GetDeviceStatus(device.Name);
                    if (status == "已连接")
                    {
                        LogManager.Information($"设备 {device.Name} 重连成功");
                    }
                    else
                    {
                        LogManager.Error($"设备 {device.Name} 重连失败");
                    }
                }
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, $"检查设备 {device.Name} 状态失败");
            }
        }

        /// <summary>
        /// 添加设备到心跳检测
        /// </summary>
        /// <param name="device">设备配置</param>
        public void AddDevice(DeviceConfigModel device)
        {
            _devices.Add(device);
        }

        /// <summary>
        /// 启动心跳检测
        /// </summary>
        public void StartHeartbeat()
        {
            _heartbeatTimer.Start();
            LogManager.Information("心跳检测已启动");
        }

        /// <summary>
        /// 停止心跳检测
        /// </summary>
        public void StopHeartbeat()
        {
            _heartbeatTimer.Stop();
            LogManager.Information("心跳检测已停止");
        }

        /// <summary>
        /// 设置心跳间隔
        /// </summary>
        /// <param name="interval">间隔（毫秒）</param>
        public void SetHeartbeatInterval(int interval)
        {
            _heartbeatInterval = interval;
            _heartbeatTimer.Interval = interval;
        }
    }
}
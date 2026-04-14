using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModbusMaster.BLL
{
    /// <summary>
    /// 共享管理器
    /// 负责管理DeviceManager、HeartbeatManager、CommunicationQueueManager和DataProcessingManager的共享实例
    /// 确保整个应用程序使用同一个实例
    /// </summary>
    public static class SharedManager
    {
        private static DeviceManager _deviceManager;
        private static HeartbeatManager _heartbeatManager;
        private static CommunicationQueueManager _communicationQueueManager;
        private static DataProcessingManager _dataProcessingManager;

        /// <summary>
        /// 获取DeviceManager实例
        /// </summary>
        /// <returns>DeviceManager实例</returns>
        public static DeviceManager GetDeviceManager()
        {
            if (_deviceManager == null)
            {
                _deviceManager = new DeviceManager();
            }
            return _deviceManager;
        }

        /// <summary>
        /// 获取HeartbeatManager实例
        /// </summary>
        /// <returns>HeartbeatManager实例</returns>
        public static HeartbeatManager GetHeartbeatManager()
        {
            if (_heartbeatManager == null)
            {
                _heartbeatManager = new HeartbeatManager(GetDeviceManager());
            }
            return _heartbeatManager;
        }

        /// <summary>
        /// 获取CommunicationQueueManager实例
        /// </summary>
        /// <returns>CommunicationQueueManager实例</returns>
        public static CommunicationQueueManager GetCommunicationQueueManager()
        {
            if (_communicationQueueManager == null)
            {
                _communicationQueueManager = new CommunicationQueueManager();
            }
            return _communicationQueueManager;
        }

        /// <summary>
        /// 获取DataProcessingManager实例
        /// </summary>
        /// <returns>DataProcessingManager实例</returns>
        public static DataProcessingManager GetDataProcessingManager()
        {
            if (_dataProcessingManager == null)
            {
                _dataProcessingManager = new DataProcessingManager();
            }
            return _dataProcessingManager;
        }

        /// <summary>
        /// 初始化所有共享管理器
        /// </summary>
        public static void Initialize()
        {
            GetDeviceManager();
            GetHeartbeatManager();
            GetCommunicationQueueManager();
            GetDataProcessingManager();
        }

        /// <summary>
        /// 清理所有共享管理器
        /// </summary>
        public static void Cleanup()
        {
            if (_heartbeatManager != null)
            {
                _heartbeatManager.StopHeartbeat();
            }

            if (_communicationQueueManager != null)
            {
                _communicationQueueManager.Stop();
            }

            if (_deviceManager != null)
            {
                _deviceManager.DisconnectAllDevices();
            }

            if (_dataProcessingManager != null)
            {
                _dataProcessingManager.ClearCache();
            }

            _heartbeatManager = null;
            _communicationQueueManager = null;
            _dataProcessingManager = null;
            _deviceManager = null;
        }
    }
}
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ModbusMaster;
using ModbusMaster.DAL;
using ModbusMaster.Models;
using ModbusMaster.Utils;

namespace ModbusMaster.BLL
{
    /// <summary>
    /// 业务逻辑层
    /// 负责处理业务逻辑，连接UI层和DAL层
    /// </summary>
    public class BusinessLogic
    {
        // 数据访问对象
        private DataAccess _dataAccess;
        
        // 报警管理器
        private AlarmManager _alarmManager;

        /// <summary>
        /// 构造函数
        /// 初始化业务逻辑层
        /// </summary>
        public BusinessLogic()
        {
            // 初始化数据访问层
            _dataAccess = new DataAccess();
            
            // 初始化报警管理器，传入自身避免循环依赖
            _alarmManager = new AlarmManager(this);
            
            LogManager.Information("业务逻辑层初始化完成");
        }

        /// <summary>
        /// 保存数据（使用定时批量存储）
        /// 数据会先进入缓存队列，定时批量写入数据库
        /// </summary>
        /// <param name="device">设备名称</param>
        /// <param name="address">寄存器地址</param>
        /// <param name="value">数据值</param>
        /// <param name="type">数据类型</param>
        public void SaveData(string device, int address, double value, string type)
        {
            try
            {
                // 直接写库，不经过定时器缓冲
                SaveDataImmediately(device, address, value, type);
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, "保存数据失败");
            }
        }

        /// <summary>
        /// 立即保存数据到数据库（不使用缓存）
        /// 用于需要立即存储的场景
        /// </summary>
        /// <param name="device">设备名称</param>
        /// <param name="address">寄存器地址</param>
        /// <param name="value">数据值</param>
        /// <param name="type">数据类型</param>
        public void SaveDataImmediately(string device, int address, double value, string type)
        {
            try
            {
                // 创建数据模型
                DataModel data = new DataModel
                {
                    Time = DateTime.Now,
                    Device = device,
                    Address = address,
                    Value = value,
                    Type = type
                };

                // 获取数据处理管理器
                var dataProcessingManager = SharedManager.GetDataProcessingManager();

                // 预处理数据
                var processedData = dataProcessingManager.PreprocessData(data);

                // 添加到缓存
                dataProcessingManager.AddDataToCache(processedData);

                // 直接保存到数据库
                _dataAccess.SaveData(processedData);
                
                // 检查是否需要报警
                _alarmManager.CheckAlarm(device, address, processedData.Value);
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, "立即保存数据失败");
            }
        }

        /// <summary>
        /// 批量保存数据到缓存
        /// 用于批量读取后一次性添加多条数据
        /// </summary>
        /// <param name="dataList">数据列表</param>
        public void SaveDataBatch(List<DataModel> dataList)
        {
            try
            {
                // 获取数据处理管理器
                var dataProcessingManager = SharedManager.GetDataProcessingManager();

                // 预处理数据
                var processedDataList = dataProcessingManager.PreprocessDataBatch(dataList);

                // 添加到缓存
                foreach (var data in processedDataList)
                {
                    dataProcessingManager.AddDataToCache(data);
                }

                // 直接写库
                foreach (var data in processedDataList)
                    _dataAccess.SaveData(data);
                
                // 检查是否需要报警
                foreach (var data in processedDataList)
                    _alarmManager.CheckAlarm(data.Device, data.Address, data.Value);
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, "批量保存数据到缓存失败");
            }
        }

        /// <summary>
        /// 保存报警
        /// </summary>
        /// <param name="device">设备名称</param>
        /// <param name="address">寄存器地址</param>
        /// <param name="value">报警值</param>
        /// <param name="message">报警消息</param>
        /// <param name="status">报警状态</param>
        public void SaveAlarm(string device, int address, double value, string message, string status)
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
                    Status = status
                };

                // 保存报警（报警通常需要立即存储）
                _dataAccess.SaveAlarm(alarm);
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, "保存报警失败");
            }
        }

        /// <summary>
        /// 获取历史数据
        /// </summary>
        /// <param name="limit">返回记录数</param>
        /// <returns>历史数据表格</returns>
        public DataTable GetHistoricalData(int limit = 100)
        {
            try
            {
                return _dataAccess.GetHistoricalData(limit);
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, "获取历史数据失败");
                return new DataTable();
            }
        }

        /// <summary>
        /// 根据条件获取历史数据
        /// </summary>
        /// <param name="device">设备名称</param>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <returns>历史数据表格</returns>
        public DataTable GetHistoricalData(string device, string startTime, string endTime)
        {
            try
            {
                return _dataAccess.GetHistoricalData(device, startTime, endTime);
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, "获取历史数据失败");
                return new DataTable();
            }
        }

        /// <summary>
        /// 获取报警数据
        /// </summary>
        /// <param name="limit">返回记录数</param>
        /// <returns>报警数据表格</returns>
        public DataTable GetAlarms(int limit = 100)
        {
            try
            {
                return _dataAccess.GetAlarms(limit);
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, "获取报警数据失败");
                return new DataTable();
            }
        }

        /// <summary>
        /// 检查是否需要报警
        /// </summary>
        /// <param name="device">设备名称</param>
        /// <param name="address">寄存器地址</param>
        /// <param name="value">数据值</param>
        /// <param name="threshold">报警阈值</param>
        /// <returns>是否需要报警</returns>
        public bool CheckAlarm(string device, int address, double value, double threshold)
        {
            try
            {
                if (value > threshold)
                {
                    // 保存报警
                    SaveAlarm(device, address, value, $"{device} 地址 {address} 值 {value} 超过阈值 {threshold}", "未处理");
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, "检查报警失败");
                return false;
            }
        }

        /// <summary>
        /// 数据滤波
        /// 使用移动平均滤波
        /// </summary>
        /// <param name="values">数据数组</param>
        /// <param name="windowSize">窗口大小</param>
        /// <returns>滤波后的数据</returns>
        public double[] FilterData(double[] values, int windowSize = 5)
        {
            try
            {
                if (values.Length < windowSize)
                {
                    return values;
                }

                double[] filtered = new double[values.Length];

                for (int i = 0; i < values.Length; i++)
                {
                    int start = Math.Max(0, i - windowSize / 2);
                    int end = Math.Min(values.Length - 1, i + windowSize / 2);
                    int count = end - start + 1;

                    double sum = 0;
                    for (int j = start; j <= end; j++)
                    {
                        sum += values[j];
                    }

                    filtered[i] = sum / count;
                }

                return filtered;
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, "数据滤波失败");
                return values;
            }
        }

        /// <summary>
        /// 高低字节转换
        /// 用于处理Modbus设备的高低字节顺序问题
        /// </summary>
        /// <param name="value">16位值</param>
        /// <returns>转换后的值</returns>
        public ushort SwapBytes(ushort value)
        {
            return (ushort)((value >> 8) | (value << 8));
        }

        /// <summary>
        /// 从两个16位寄存器解析32位浮点数
        /// Modbus设备通常将32位浮点数存储在两个16位寄存器中
        /// </summary>
        /// <param name="highWord">高16位</param>
        /// <param name="lowWord">低16位</param>
        /// <returns>32位浮点数</returns>
        /// 0xFF 就是 8 个二进制的 11111111


        public float ParseFloat(ushort highWord, ushort lowWord)
        {
            try
            {
                byte[] bytes = new byte[4];
                bytes[0] = (byte)(lowWord & 0xFF);
                bytes[1] = (byte)(lowWord >> 8);
                bytes[2] = (byte)(highWord & 0xFF);
                bytes[3] = (byte)(highWord >> 8);
                return BitConverter.ToSingle(bytes, 0);
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, "解析浮点数失败");
                return 0;
            }
        }

        /// <summary>
        /// 从两个16位寄存器解析32位整数
        /// Modbus设备通常将32位整数存储在两个16位寄存器中
        /// </summary>
        /// <param name="highWord">高16位</param>
        /// <param name="lowWord">低16位</param>
        /// <returns>32位整数</returns>
        public int ParseInt32(ushort highWord, ushort lowWord)
        {
            try
            {
                byte[] bytes = new byte[4];
                bytes[0] = (byte)(lowWord & 0xFF);
                bytes[1] = (byte)(lowWord >> 8);
                bytes[2] = (byte)(highWord & 0xFF);
                bytes[3] = (byte)(highWord >> 8);
                return BitConverter.ToInt32(bytes, 0);
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, "解析整数失败");
                return 0;
            }
        }

        /// <summary>
        /// 刷新所有缓存数据到数据库
        /// 用于程序退出前保存所有未存储的数据
        /// </summary>
        public async Task FlushDataAsync()
        {
            // 由于移除了DataStorageManager，此方法现在为空实现
            await Task.CompletedTask;
        }
    }
}

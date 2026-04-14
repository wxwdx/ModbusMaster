using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NModbus;
using S7.Net;
using ModbusMaster.Models;

namespace ModbusMaster.BLL
{
    /// <summary>
    /// 设备管理器
    /// 负责管理多个设备的连接和通信
    /// 支持Modbus RTU、Modbus TCP和S7 PLC设备
    /// </summary>
    public class DeviceManager
    {
        // 设备列表
        private List<DeviceConfigModel> _devices;
        
        // Modbus RTU设备连接
        private Dictionary<string, IModbusMaster> _modbusRtuDevices;
        
        // Modbus TCP设备连接
        private Dictionary<string, IModbusMaster> _modbusTcpDevices;
        
        // S7 PLC设备连接
        private Dictionary<string, Plc> _s7Devices;

        /// <summary>
        /// 构造函数
        /// 初始化设备管理器
        /// </summary>
        public DeviceManager()
        {
            _devices = new List<DeviceConfigModel>();
            _modbusRtuDevices = new Dictionary<string, IModbusMaster>();
            _modbusTcpDevices = new Dictionary<string, IModbusMaster>();
            _s7Devices = new Dictionary<string, Plc>();
        }

        /// <summary>
        /// 添加设备
        /// </summary>
        /// <param name="device">设备配置</param>
        public void AddDevice(DeviceConfigModel device)
        {
            _devices.Add(device);
        }

        /// <summary>
        /// 注册Modbus RTU设备连接
        /// 用于将外部创建的Modbus主站连接注册到设备管理器
        /// </summary>
        /// <param name="deviceName">设备名称</param>
        /// <param name="master">Modbus主站实例</param>
        public void RegisterModbusRtuMaster(string deviceName, IModbusMaster master)
        {
            try
            {
                _modbusRtuDevices[deviceName] = master;
                LogManager.Information($"Modbus RTU设备 {deviceName} 已注册到设备管理器");
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, $"注册Modbus RTU设备 {deviceName} 失败");
            }
        }

        /// <summary>
        /// 注册Modbus TCP设备连接
        /// 用于将外部创建的Modbus主站连接注册到设备管理器
        /// </summary>
        /// <param name="deviceName">设备名称</param>
        /// <param name="master">Modbus主站实例</param>
        public void RegisterModbusTcpMaster(string deviceName, IModbusMaster master)
        {
            try
            {
                _modbusTcpDevices[deviceName] = master;
                LogManager.Information($"Modbus TCP设备 {deviceName} 已注册到设备管理器");
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, $"注册Modbus TCP设备 {deviceName} 失败");
            }
        }

        /// <summary>
        /// 注册S7 PLC设备连接
        /// 用于将外部创建的PLC连接注册到设备管理器
        /// </summary>
        /// <param name="deviceName">设备名称</param>
        /// <param name="plc">PLC实例</param>
        public void RegisterS7Plc(string deviceName, Plc plc)
        {
            try
            {
                _s7Devices[deviceName] = plc;
                LogManager.Information($"S7 PLC设备 {deviceName} 已注册到设备管理器");
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, $"注册S7 PLC设备 {deviceName} 失败");
            }
        }

        /// <summary>
        /// 连接所有启用的设备
        /// </summary>
        public async Task ConnectAllDevicesAsync()
        {
            foreach (var device in _devices.Where(d => d.Enabled))
            {
                await ConnectDeviceAsync(device);
            }
        }

        /// <summary>
        /// 连接单个设备
        /// </summary>
        /// <param name="device">设备配置</param>
        public async Task ConnectDeviceAsync(DeviceConfigModel device)
        {
            try
            {
                switch (device.Type)
                {
                    case "Modbus RTU":
                        await ConnectModbusRtuDeviceAsync(device);
                        break;
                    case "Modbus TCP":
                        await ConnectModbusTcpDeviceAsync(device);
                        break;
                    case "S7 PLC":
                        await ConnectS7DeviceAsync(device);
                        break;
                }
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, $"连接设备 {device.Name} 失败");
            }
        }

        /// <summary>
        /// 连接Modbus RTU设备
        /// </summary>
        /// <param name="device">设备配置</param>
        private Task ConnectModbusRtuDeviceAsync(DeviceConfigModel device)
        {
            return Task.Run(() =>
            {
                try
                {
                    // 解析连接参数
                    var paramsDict = ParseConnectionParams(device.ConnectionParams);
                    string portName = paramsDict.ContainsKey("Port") ? paramsDict["Port"] : "COM1";
                    int baudRate = paramsDict.ContainsKey("BaudRate") ? int.Parse(paramsDict["BaudRate"]) : 9600;
                    int dataBits = paramsDict.ContainsKey("DataBits") ? int.Parse(paramsDict["DataBits"]) : 8;
                    Parity parity = paramsDict.ContainsKey("Parity") ? (Parity)Enum.Parse(typeof(Parity), paramsDict["Parity"]) : Parity.None;
                    StopBits stopBits = paramsDict.ContainsKey("StopBits") ? (StopBits)Enum.Parse(typeof(StopBits), paramsDict["StopBits"]) : StopBits.One;

                    // 创建串口
                    SerialPort serialPort = new SerialPort();
                    serialPort.PortName = portName;
                    serialPort.BaudRate = baudRate;
                    serialPort.DataBits = dataBits;
                    serialPort.Parity = parity;
                    serialPort.StopBits = stopBits;
                    serialPort.ReadTimeout = 1000;
                    serialPort.WriteTimeout = 1000;

                    // 打开串口
                    serialPort.Open();

                    // 创建Modbus主站
                    var factory = new ModbusFactory();
                    var streamResource = new SerialPortStreamResource(serialPort);
                    var transport = factory.CreateRtuTransport(streamResource);
                    var master = factory.CreateMaster(transport);

                    // 添加到设备列表
                    _modbusRtuDevices[device.Name] = master;

                    LogManager.Information($"Modbus RTU设备 {device.Name} 连接成功");
                }
                catch (Exception ex)
                {
                    LogManager.Error(ex, $"连接Modbus RTU设备 {device.Name} 失败");
                    throw;
                }
            });
        }

        /// <summary>
        /// 连接Modbus TCP设备
        /// </summary>
        /// <param name="device">设备配置</param>
        private async Task ConnectModbusTcpDeviceAsync(DeviceConfigModel device)
        {
            try
            {
                // 解析连接参数
                var paramsDict = ParseConnectionParams(device.ConnectionParams);
                string ipAddress = paramsDict.ContainsKey("IP") ? paramsDict["IP"] : "127.0.0.1";
                int port = paramsDict.ContainsKey("Port") ? int.Parse(paramsDict["Port"]) : 502;

                // 创建TCP客户端
                var client = new System.Net.Sockets.TcpClient();
                await client.ConnectAsync(ipAddress, port);

                // 创建Modbus主站
                var factory = new ModbusFactory();
                var master = factory.CreateMaster(client);

                // 添加到设备列表
                _modbusTcpDevices[device.Name] = master;

                LogManager.Information($"Modbus TCP设备 {device.Name} 连接成功");
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, $"连接Modbus TCP设备 {device.Name} 失败");
                throw;
            }
        }

        /// <summary>
        /// 连接S7 PLC设备
        /// </summary>
        /// <param name="device">设备配置</param>
        private Task ConnectS7DeviceAsync(DeviceConfigModel device)
        {
            return Task.Run(() =>
            {
                try
                {
                    // 解析连接参数
                    var paramsDict = ParseConnectionParams(device.ConnectionParams);
                    string ipAddress = paramsDict.ContainsKey("IP") ? paramsDict["IP"] : "127.0.0.1";
                    string plcType = paramsDict.ContainsKey("PLCType") ? paramsDict["PLCType"] : "S7-1200";
                    short rack = paramsDict.ContainsKey("Rack") ? (short)int.Parse(paramsDict["Rack"]) : (short)0;
                    short slot = paramsDict.ContainsKey("Slot") ? (short)int.Parse(paramsDict["Slot"]) : (short)1;

                    // 转换PLC类型
                    CpuType cpuType;
                    switch (plcType)
                    {
                        case "S7-200":
                            cpuType = CpuType.S7200;
                            break;
                        case "S7-300":
                            cpuType = CpuType.S7300;
                            break;
                        case "S7-400":
                            cpuType = CpuType.S7400;
                            break;
                        case "S7-1200":
                            cpuType = CpuType.S71200;
                            break;
                        case "S7-1500":
                            cpuType = CpuType.S71500;
                            break;
                        default:
                            cpuType = CpuType.S71200;
                            break;
                    }

                    // 创建PLC连接
                    Plc plc = new Plc(cpuType, ipAddress, rack, slot);
                    plc.Open();

                    // 添加到设备列表
                    _s7Devices[device.Name] = plc;

                    LogManager.Information($"S7 PLC设备 {device.Name} 连接成功");
                }
                catch (Exception ex)
                {
                    LogManager.Error(ex, $"连接S7 PLC设备 {device.Name} 失败");
                    throw;
                }
            });
        }

        /// <summary>
        /// 断开所有设备连接
        /// </summary>
        public void DisconnectAllDevices()
        {
            // 断开Modbus RTU设备
            foreach (var device in _modbusRtuDevices)
            {
                try
                {
                    // 释放资源
                    device.Value.Dispose();
                }
                catch (Exception ex)
                {
                    LogManager.Error(ex, $"断开Modbus RTU设备 {device.Key} 失败");
                }
            }
            _modbusRtuDevices.Clear();

            // 断开Modbus TCP设备
            foreach (var device in _modbusTcpDevices)
            {
                try
                {
                    // 释放资源
                    device.Value.Dispose();
                }
                catch (Exception ex)
                {
                    LogManager.Error(ex, $"断开Modbus TCP设备 {device.Key} 失败");
                }
            }
            _modbusTcpDevices.Clear();

            // 断开S7 PLC设备
            foreach (var device in _s7Devices)
            {
                try
                {
                    // 断开连接
                    device.Value.Close();
                }
                catch (Exception ex)
                {
                    LogManager.Error(ex, $"断开S7 PLC设备 {device.Key} 失败");
                }
            }
            _s7Devices.Clear();
        }

        /// <summary>
        /// 批量读取Modbus设备数据
        /// </summary>
        /// <param name="deviceName">设备名称</param>
        /// <param name="slaveAddress">从站地址</param>
        /// <param name="startAddress">起始地址</param>
        /// <param name="count">读取数量</param>
        /// <param name="registerType">寄存器类型</param>
        /// <returns>读取的数据</returns>
        public async Task<ushort[]> BatchReadModbusAsync(string deviceName, byte slaveAddress, ushort startAddress, ushort count, string registerType)
        {
            try
            {
                if (_modbusRtuDevices.ContainsKey(deviceName))
                {
                    var master = _modbusRtuDevices[deviceName];
                    return await Task.Run(() =>
                    {
                        switch (registerType)
                        {
                            case "保持寄存器":
                                return master.ReadHoldingRegisters(slaveAddress, startAddress, count);
                            case "输入寄存器":
                                return master.ReadInputRegisters(slaveAddress, startAddress, count);
                            default:
                                return new ushort[0];
                        }
                    });
                }
                else if (_modbusTcpDevices.ContainsKey(deviceName))
                {
                    var master = _modbusTcpDevices[deviceName];
                    return await Task.Run(() =>
                    {
                        switch (registerType)
                        {
                            case "保持寄存器":
                                return master.ReadHoldingRegisters(slaveAddress, startAddress, count);
                            case "输入寄存器":
                                return master.ReadInputRegisters(slaveAddress, startAddress, count);
                            default:
                                return new ushort[0];
                        }
                    });
                }
                return new ushort[0];
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, $"批量读取Modbus设备 {deviceName} 失败");
                return new ushort[0];
            }
        }

        /// <summary>
        /// 批量写入Modbus设备数据
        /// </summary>
        /// <param name="deviceName">设备名称</param>
        /// <param name="slaveAddress">从站地址</param>
        /// <param name="startAddress">起始地址</param>
        /// <param name="values">写入的值</param>
        /// <param name="registerType">寄存器类型</param>
        public async Task BatchWriteModbusAsync(string deviceName, byte slaveAddress, ushort startAddress, ushort[] values, string registerType)
        {
            try
            {
                if (_modbusRtuDevices.ContainsKey(deviceName))
                {
                    var master = _modbusRtuDevices[deviceName];
                    await Task.Run(() =>
                    {
                        if (registerType == "保持寄存器")
                        {
                            master.WriteMultipleRegisters(slaveAddress, startAddress, values);
                        }
                    });
                }
                else if (_modbusTcpDevices.ContainsKey(deviceName))
                {
                    var master = _modbusTcpDevices[deviceName];
                    await Task.Run(() =>
                    {
                        if (registerType == "保持寄存器")
                        {
                            master.WriteMultipleRegisters(slaveAddress, startAddress, values);
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, $"批量写入Modbus设备 {deviceName} 失败");
            }
        }

        /// <summary>
        /// 读取S7 PLC数据
        /// </summary>
        /// <param name="deviceName">设备名称</param>
        /// <param name="address">地址</param>
        /// <returns>读取的数据</returns>
        public async Task<object> ReadS7Async(string deviceName, string address)
        {
            try
            {
                if (_s7Devices.ContainsKey(deviceName))
                {
                    var plc = _s7Devices[deviceName];
                    return await Task.Run(() =>
                    {
                        return plc.Read(address);
                    });
                }
                return null;
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, $"读取S7 PLC设备 {deviceName} 失败");
                return null;
            }
        }

        /// <summary>
        /// 写入S7 PLC数据
        /// </summary>
        /// <param name="deviceName">设备名称</param>
        /// <param name="address">地址</param>
        /// <param name="value">写入的值</param>
        public async Task WriteS7Async(string deviceName, string address, object value)
        {
            try
            {
                if (_s7Devices.ContainsKey(deviceName))
                {
                    var plc = _s7Devices[deviceName];
                    await Task.Run(() =>
                    {
                        plc.Write(address, value);
                    });
                }
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, $"写入S7 PLC设备 {deviceName} 失败");
            }
        }

        /// <summary>
        /// 解析连接参数
        /// </summary>
        /// <param name="paramsString">参数字符串</param>
        /// <returns>参数字典</returns>
        private Dictionary<string, string> ParseConnectionParams(string paramsString)
        {
            Dictionary<string, string> paramsDict = new Dictionary<string, string>();
            
            if (!string.IsNullOrEmpty(paramsString))
            {
                string[] pairs = paramsString.Split(';');
                foreach (string pair in pairs)
                {
                    string[] keyValue = pair.Split('=');
                    if (keyValue.Length == 2)
                    {
                        paramsDict[keyValue[0].Trim()] = keyValue[1].Trim();
                    }
                }
            }
            
            return paramsDict;
        }

        /// <summary>
        /// 获取设备状态
        /// </summary>
        /// <param name="deviceName">设备名称</param>
        /// <returns>设备状态</returns>
        public string GetDeviceStatus(string deviceName)
        {
            if (_modbusRtuDevices.ContainsKey(deviceName))
            {
                return "已连接";
            }
            else if (_modbusTcpDevices.ContainsKey(deviceName))
            {
                return "已连接";
            }
            else if (_s7Devices.ContainsKey(deviceName))
            {
                return _s7Devices[deviceName].IsConnected ? "已连接" : "未连接";
            }
            return "未连接";
        }
    }
}

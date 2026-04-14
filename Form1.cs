using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Timers;
using NModbus;
using ModbusMaster.BLL;
using ModbusMaster.DAL;
using ModbusMaster.Models;
using ModbusMaster.Utils;

namespace ModbusMaster
{
    /// <summary>
    /// Modbus 主站调试工具主表单
    /// 用于与Modbus设备通信，支持串口配置、寄存器读写等功能
    /// 这是系统的核心功能之一，用于与Modbus从站设备进行通信
    /// 
    /// 【功能说明】
    /// 1. 支持Modbus RTU（串口）和Modbus TCP（网络）两种通信方式
    /// 2. 使用DeviceManager统一管理设备连接，支持多设备同时通信
    /// 3. 使用HeartbeatManager实现断线重连和心跳检测
    /// 4. 使用DataStorageManager实现定时批量存库
    /// 5. 使用BusinessLogic处理业务逻辑和数据解析
    /// </summary>
    public partial class Form1 : Form
    {
        // ============================================
        // 设备管理相关
        // ============================================
        
        /// <summary>
        /// 设备管理器
        /// 统一管理所有设备连接，支持多设备同时通信
        /// </summary>
        private DeviceManager _deviceManager;
        
        /// <summary>
        /// 心跳检测管理器
        /// 负责检测设备连接状态并在断线时自动重连
        /// </summary>
        private HeartbeatManager _heartbeatManager;
        
        /// <summary>
        /// 当前设备名称
        /// 用于标识当前正在操作的设备
        /// </summary>
        private string _currentDeviceName = "ModbusRTU_Device1";

        // ============================================
        // 串口通信相关（兼容旧代码，逐步迁移到DeviceManager）
        // ============================================
        
        /// <summary>
        /// 串口对象
        /// 用于与Modbus RTU设备建立物理连接
        /// </summary>
        private SerialPort _serialPort;
        
        /// <summary>
        /// TCP客户端对象
        /// 用于与Modbus TCP设备建立网络连接
        /// </summary>
        private TcpClient _tcpClient;
        
        /// <summary>
        /// Modbus主站对象
        /// 用于执行Modbus通信操作，如读取和写入寄存器
        /// </summary>
        private IModbusMaster? _modbusMaster;

        // ============================================
        // 业务逻辑和定时器
        // ============================================
        
        /// <summary>
        /// 业务逻辑对象
        /// 用于处理业务逻辑，包括数据保存、数据解析等操作
        /// </summary>
        private BusinessLogic _businessLogic;
        
        /// <summary>
        /// 自动刷新定时器
        /// 用于定期自动读取寄存器数据
        /// </summary>
        private System.Timers.Timer _refreshTimer;
        
        /// <summary>
        /// 串口扫描定时器
        /// 用于定期扫描可用的串口
        /// </summary>
        private System.Timers.Timer _serialPortTimer;
        
        /// <summary>
        /// 当前通信模式
        /// 0: Modbus RTU, 1: Modbus TCP
        /// </summary>
        private int _communicationMode = 0;

        // ============================================
        // 批量读写优化相关
        // ============================================
        
        /// <summary>
        /// 批量读取的数据缓存
        /// 用于存储批量读取的数据，减少数据库写入次数
        /// </summary>
        private List<DataModel> _batchDataCache;
        
        /// <summary>
        /// 是否启用批量读写模式
        /// </summary>
        private bool _enableBatchMode = true;

        /// <summary>
        /// 构造函数
        /// 初始化表单和所有组件
        /// 当创建 Form1 实例时会自动调用此方法
        /// </summary>
        public Form1()
        {
            // 初始化表单组件，这是 WinForm 自动生成的方法
            InitializeComponent();
            
            // 初始化设备管理器和心跳检测管理器
            InitializeDeviceManager();
            
            // 初始化业务逻辑对象
            _businessLogic = new BusinessLogic();
            
            // 初始化批量数据缓存
            _batchDataCache = new List<DataModel>();
            
            // 初始化串口
            InitializeSerialPort();
            
            // 初始化定时器
            InitializeTimers();
            
            // 初始化数据表格列
            InitializeDataGridViewColumns();
            
            LogManager.Information("Form1初始化完成");
        }

        /// <summary>
        /// 初始化设备管理器和心跳检测管理器
        /// 实现多设备同时通信和断线重连功能
        /// </summary>
        private void InitializeDeviceManager()
        {
            try
            {
                // 使用共享管理器获取DeviceManager实例
                _deviceManager = SharedManager.GetDeviceManager();
                
                // 使用共享管理器获取HeartbeatManager实例
                _heartbeatManager = SharedManager.GetHeartbeatManager();
                
                // 启动心跳检测（每5秒检测一次）
                _heartbeatManager.StartHeartbeat();
                
                LogManager.Information("设备管理器和心跳检测管理器初始化完成");
            }
            catch (Exception ex)
                {
                LogManager.Error(ex, "初始化设备管理器失败");
                MessageBox.Show($"初始化设备管理器失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 初始化串口
        /// 设置串口参数并填充可用的串口列表
        /// </summary>
        private void InitializeSerialPort()
        {
            // 初始化串口对象
            _serialPort = new SerialPort();
            
            // 扫描并填充可用串口
            RefreshSerialPorts();
            
            // 填充波特率选项
            cmbBaudRate.Items.AddRange(new string[] { "9600", "19200", "38400", "57600", "115200" });
            cmbBaudRate.SelectedItem = "9600"; // 默认波特率
            
            // 填充数据位选项
            cmbDataBits.Items.AddRange(new string[] { "7", "8" });
            cmbDataBits.SelectedItem = "8"; // 默认数据位
            
            // 填充校验位选项
            cmbParity.Items.AddRange(new string[] { "None", "Odd", "Even", "Mark", "Space" });
            cmbParity.SelectedItem = "None"; // 默认无校验
            
            // 填充停止位选项
            cmbStopBits.Items.AddRange(new string[] { "1", "1.5", "2" });
            cmbStopBits.SelectedItem = "1"; // 默认1位停止位
        }

        /// <summary>
        /// 初始化数据表格列
        /// 为数据表格添加必要的列
        /// </summary>
        private void InitializeDataGridViewColumns()
        {
            dgvData.Columns.Clear();
            
            DataGridViewTextBoxColumn addressColumn = new DataGridViewTextBoxColumn();
            addressColumn.Name = "Address";
            addressColumn.HeaderText = "地址";
            addressColumn.Width = 80;
            dgvData.Columns.Add(addressColumn);
            
            // 变量名列 - 显示该地址对应的变量名（如 Temperature、Pressure）
            DataGridViewTextBoxColumn varNameColumn = new DataGridViewTextBoxColumn();
            varNameColumn.Name = "VarName";
            varNameColumn.HeaderText = "变量名";
            varNameColumn.Width = 120;
            dgvData.Columns.Add(varNameColumn);
            
            DataGridViewTextBoxColumn valueColumn = new DataGridViewTextBoxColumn();
            valueColumn.Name = "Value";
            valueColumn.HeaderText = "值";
            valueColumn.Width = 120;
            dgvData.Columns.Add(valueColumn);
            
            DataGridViewTextBoxColumn typeColumn = new DataGridViewTextBoxColumn();
            typeColumn.Name = "Type";
            typeColumn.HeaderText = "类型";
            typeColumn.Width = 120;
            dgvData.Columns.Add(typeColumn);
        }

        // 数据访问对象，用于获取点位配置
        private DataAccess _dataAccess;

        /// <summary>
        /// 根据地址获取变量名，从点位配置表中查询
        /// </summary>
        private string GetVarName(int address)
        {
            try
            {
                if (_dataAccess == null)
                {
                    _dataAccess = new DataAccess();
                }
                
                PointConfigModel config = _dataAccess.GetPointConfig(_currentDeviceName, address);
                return config != null ? config.VarName : $"Address_{address}";
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, "获取变量名失败");
                return $"Address_{address}";
            }
        }

        /// <summary>
        /// 初始化定时器
        /// 创建并配置串口扫描定时器和数据刷新定时器
        /// </summary>
        private void InitializeTimers()
        {
            // 从配置获取刷新间隔
            int refreshInterval = ConfigManager.GetRefreshInterval();
            
            // 初始化自动刷新定时器
            _refreshTimer = new System.Timers.Timer();
            _refreshTimer.Interval = refreshInterval; // 使用配置的刷新间隔
            _refreshTimer.Elapsed += RefreshTimer_Elapsed; // 绑定事件处理方法

            // 初始化串口扫描定时器
            _serialPortTimer = new System.Timers.Timer();
            _serialPortTimer.Interval = 5000; // 5秒扫描一次
            _serialPortTimer.Elapsed += SerialPortTimer_Elapsed; // 绑定事件处理方法
            _serialPortTimer.Start(); // 启动定时器
        }

        /// <summary>
        /// 刷新串口列表
        /// 扫描并显示当前可用的串口
        /// </summary>
        private void RefreshSerialPorts()
        {
            try
            {
                // 获取所有可用串口
                string[] ports = SerialPort.GetPortNames();
                
                // 保存当前选中的串口
                string selectedPort = cmbComPort.SelectedItem?.ToString();
                
                // 清空下拉框
                cmbComPort.Items.Clear();
                
                // 添加所有可用串口
                foreach (string port in ports)
                {
                    cmbComPort.Items.Add(port);
                }
                
                // 恢复之前选中的串口
                if (!string.IsNullOrEmpty(selectedPort) && cmbComPort.Items.Contains(selectedPort))
                {
                    cmbComPort.SelectedItem = selectedPort;
                }
                else if (cmbComPort.Items.Count > 0)
                {
                    cmbComPort.SelectedIndex = 0; // 选择第一个串口
                }
            }
            catch (Exception ex)
            {
                // 显示错误消息
                MessageBox.Show($"刷新串口失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 串口扫描定时器事件
        /// 定期扫描可用的串口并更新界面
        /// </summary>
        /// <param name="sender">事件发送者，这里指串口扫描定时器</param>
        /// <param name="e">事件参数</param>
        private void SerialPortTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            try
            {
                // 获取所有可用串口
                string[] ports = SerialPort.GetPortNames();
                
                // 在UI线程中更新串口列表
                // 因为定时器事件在后台线程执行，不能直接操作UI控件
                Invoke(new Action(() =>
                {
                    // 保存当前选中的串口

                    
                    string selectedPort = cmbComPort.SelectedItem?.ToString();
                    
                    // 清空下拉框
                    cmbComPort.Items.Clear();
                    
                    // 添加所有可用串口
                    foreach (string port in ports)
                    {
                        cmbComPort.Items.Add(port);
                    }
                    
                    // 恢复之前选中的串口
                    if (!string.IsNullOrEmpty(selectedPort) && cmbComPort.Items.Contains(selectedPort))
                    {
                        cmbComPort.SelectedItem = selectedPort;
                    }
                    else if (cmbComPort.Items.Count > 0)
                    {
                        cmbComPort.SelectedIndex = 0;
                    }
                }));
            }
            catch (Exception ex)
            {
                // 忽略异常，避免定时器停止
            }
        }

        /// <summary>
        /// 自动刷新定时器事件
        /// 定期自动读取保持寄存器数据
        /// </summary>
        /// <param name="sender">事件发送者，这里指自动刷新定时器</param>
        /// <param name="e">事件参数</param>
        private void RefreshTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            try
            {
                // 检查连接状态
                bool isConnected = false;
                if (_communicationMode == 0)
                {
                    // Modbus RTU模式
                    isConnected = _serialPort.IsOpen;
                }
                else
                {
                    // Modbus TCP模式
                    isConnected = _tcpClient != null && _tcpClient.Connected;
                }
                
                if (isConnected)
                {
                    // 使用通信队列管理器执行读取操作
                    var communicationQueueManager = SharedManager.GetCommunicationQueueManager();
                    communicationQueueManager.AddTask(async () =>
                    {
                        // 执行保持寄存器读取操作
                        await ReadHoldingRegistersAsync();
                    }, BLL.CommunicationQueueManager.TaskPriority.Normal, "读取保持寄存器");
                }
            }
            catch (Exception ex)
            {
                // 忽略异常，避免定时器停止
            }
        }

        /// <summary>
        /// 打开/关闭串口按钮点击事件
        /// 用于建立或断开与Modbus RTU设备的连接
        /// 使用DeviceManager管理设备连接
        /// </summary>
        /// <param name="sender">事件发送者，这里指打开/关闭串口按钮</param>
        /// <param name="e">事件参数</param>
        private async void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                // 检查串口是否已经打开
                if (_serialPort.IsOpen)
                {
                    // 关闭串口
                    await Task.Run(() =>
                    {
                        _serialPort.Close();
                        if (_modbusMaster != null)
                        {
                            _modbusMaster.Dispose();
                            _modbusMaster = null;
                        }
                    });
                    
                    // 更新按钮文本
                    btnConnect.Text = "打开串口";
                    
                    // 更新状态标签
                    lblStatus.Text = "未连接";
                    lblStatus.ForeColor = Color.Red;
                    
                    // 设置通信模式
                    _communicationMode = 0;
                    
                    LogManager.Information("串口已关闭");
                }
                else
                {
                    // 检查是否选择了串口
                    if (cmbComPort.SelectedItem == null)
                    {
                        MessageBox.Show("请选择串口");
                        return;
                    }

                    // 配置串口参数
                    _serialPort.PortName = cmbComPort.SelectedItem.ToString();
                    _serialPort.BaudRate = int.Parse(cmbBaudRate.SelectedItem?.ToString() ?? "9600");
                    _serialPort.DataBits = int.Parse(cmbDataBits.SelectedItem?.ToString() ?? "8");
                    _serialPort.Parity = (Parity)Enum.Parse(typeof(Parity), cmbParity.SelectedItem?.ToString() ?? "None");
                    _serialPort.StopBits = (StopBits)Enum.Parse(typeof(StopBits), cmbStopBits.SelectedItem?.ToString() ?? "1");
                    _serialPort.ReadTimeout = 1000; // 读取超时时间
                    _serialPort.WriteTimeout = 1000; // 写入超时时间

                    // 打开串口
                    await Task.Run(() =>
                    {
                        _serialPort.Open();

                        //串口 → 数据流 → RTU 协议 → 主站

                        // 创建Modbus主站
                        var factory = new ModbusFactory();
                        var streamResource = new SerialPortStreamResource(_serialPort);
                        var transport = factory.CreateRtuTransport(streamResource);
                        _modbusMaster = factory.CreateMaster(transport);
                    });

                    // 更新按钮文本
                    btnConnect.Text = "关闭串口";
                    
                    // 更新状态标签
                    lblStatus.Text = "已连接";
                    lblStatus.ForeColor = Color.Green;
                    
                    // 设置通信模式
                    _communicationMode = 0;
                    
                    // 同时将设备添加到DeviceManager进行管理
                    AddDeviceToManager("ModbusRTU_Device1", "Modbus RTU");
                    //这里有问题实际上创建的主站只有一个所以不能批量通信
                    // 将Modbus主站注册到DeviceManager，以便批量读取使用
                    _deviceManager.RegisterModbusRtuMaster("ModbusRTU_Device1", _modbusMaster);
                    
                    LogManager.Information($"串口 {_serialPort.PortName} 已打开");
                }
            }
            catch (Exception ex)
            {
                // 显示错误消息
                MessageBox.Show($"操作失败: {ex.Message}");
                LogManager.Error(ex, "打开/关闭串口失败");
            }
        }
        
        /// <summary>
        /// 将设备添加到设备管理器
        /// 实现多设备同时通信的管理
        /// </summary>
        /// <param name="deviceName">设备名称</param>
        /// <param name="deviceType">设备类型</param>
        private void AddDeviceToManager(string deviceName, string deviceType)
        {
            try
            {
                // 创建设备配置
                DeviceConfigModel device = new DeviceConfigModel
                {
                    Name = deviceName,
                    Type = deviceType,
                    Enabled = true,
                    //这里有问题参数不完整
                    ConnectionParams = GetConnectionParams(deviceType)
                };

                // 添加到设备管理器
                _deviceManager.AddDevice(device);
                
                // 添加到心跳检测管理器
                _heartbeatManager.AddDevice(device);
                
                // 设置当前设备名称
                _currentDeviceName = deviceName;
                
                LogManager.Information($"设备 {deviceName} 已添加到设备管理器");
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, $"添加设备到管理器失败: {deviceName}");
            }
        }

        /// <summary>
        /// 获取连接参数字符串
        /// </summary>
        /// <param name="deviceType">设备类型</param>
        /// <returns>连接参数字符串</returns>
        private string GetConnectionParams(string deviceType)
        {
            switch (deviceType)
            {
                case "Modbus RTU":
                    return $"Port={_serialPort.PortName};BaudRate={_serialPort.BaudRate};DataBits={_serialPort.DataBits};Parity={_serialPort.Parity};StopBits={_serialPort.StopBits}";
                case "Modbus TCP":
                    return $"IP={txtTcpIp.Text};Port={txtTcpPort.Text}";
                default:
                    return "";
            }
        }
        
        /// <summary>
        /// Modbus TCP连接按钮点击事件
        /// 用于建立或断开与Modbus TCP设备的连接
        /// 使用DeviceManager管理设备连接
        /// </summary>
        /// <param name="sender">事件发送者，这里指Modbus TCP连接按钮</param>
        /// <param name="e">事件参数</param>
        private async void btnTcpConnect_Click(object sender, EventArgs e)
        {
            try
            {
                // 获取IP地址和端口
                TextBox txtIpAddress = txtTcpIp;
                TextBox txtPort = txtTcpPort;
                Label statusLabel = lblTcpStatus;
                Button btnTcpConnect = (Button)sender;
                
                // 检查是否已经连接
                if (_tcpClient != null && _tcpClient.Connected)
                {
                    // 关闭连接
                    await Task.Run(() =>
                    {
                        _tcpClient.Close();
                        if (_modbusMaster != null)
                        {
                            _modbusMaster.Dispose();
                            _modbusMaster = null;
                        }
                    });
                    
                    // 更新按钮文本
                    btnTcpConnect.Text = "连接";
                    
                    // 更新状态标签
                    statusLabel.Text = "未连接";
                    statusLabel.ForeColor = Color.Red;
                    
                    // 设置通信模式
                    _communicationMode = 0;
                    
                    LogManager.Information("Modbus TCP连接已关闭");
                }
                else
                {
                    // 获取IP地址
                    string ipAddress = txtIpAddress.Text.Trim();
                    if (string.IsNullOrEmpty(ipAddress))
                    {
                        MessageBox.Show("请输入IP地址");
                        return;
                    }
                    
                    // 获取端口
                    int port;
                    if (!int.TryParse(txtPort.Text.Trim(), out port))
                    {
                        MessageBox.Show("请输入有效的端口号");
                        return;
                    }

                    // 连接TCP服务器
                    await Task.Run(() =>
                    {
                        _tcpClient = new TcpClient();
                        // 使用异步连接方法，设置超时时间
                        var connectTask = _tcpClient.ConnectAsync(ipAddress, port);
                        if (!connectTask.Wait(5000)) // 5秒超时
                        {
                            throw new TimeoutException("连接超时，请检查网络连接和设备状态");
                        }

                        // 创建Modbus主站
                        var factory = new ModbusFactory();
                        _modbusMaster = factory.CreateMaster(_tcpClient);
                    });

                    // 更新按钮文本
                    btnTcpConnect.Text = "断开";
                    
                    // 更新状态标签
                    statusLabel.Text = "已连接";
                    statusLabel.ForeColor = Color.Green;
                    
                    // 设置通信模式
                    _communicationMode = 1;
                    
                    // 同时将设备添加到DeviceManager进行管理
                    AddDeviceToManager("ModbusTCP_Device1", "Modbus TCP");
                    
                    // 将Modbus主站注册到DeviceManager，以便批量读取使用
                    _deviceManager.RegisterModbusTcpMaster("ModbusTCP_Device1", _modbusMaster);
                    
                    LogManager.Information($"Modbus TCP连接成功: {ipAddress}:{port}");
                }
            }
            catch (SocketException ex)
            {
                // 处理网络连接异常
                string errorMessage = "连接失败: ";
                switch (ex.SocketErrorCode)
                {
                    case SocketError.ConnectionRefused:
                        errorMessage += "目标设备拒绝连接，请检查IP地址、端口和设备状态";
                        break;
                    case SocketError.TimedOut:
                        errorMessage += "连接超时，请检查网络连接和设备状态";
                        break;
                    case SocketError.HostNotFound:
                        errorMessage += "找不到主机，请检查IP地址是否正确";
                        break;
                    default:
                        errorMessage += ex.Message;
                        break;
                }
                MessageBox.Show(errorMessage, "连接错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LogManager.Error(ex, "Modbus TCP连接失败");
            }
            catch (TimeoutException ex)
            {
                // 处理超时异常
                MessageBox.Show(ex.Message, "连接超时", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LogManager.Error(ex, "Modbus TCP连接超时");
            }
            catch (Exception ex)
            {
                // 处理其他异常
                MessageBox.Show($"操作失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LogManager.Error(ex, "Modbus TCP操作失败");
            }
        }

        /// <summary>
        /// 刷新串口按钮点击事件
        /// 手动刷新可用的串口列表
        /// </summary>
        /// <param name="sender">事件发送者，这里指刷新串口按钮</param>
        /// <param name="e">事件参数</param>
        private void btnRefreshPorts_Click(object sender, EventArgs e)
        {
            // 调用刷新串口列表的方法
            RefreshSerialPorts();
        }

        /// <summary>
        /// 读取保持寄存器
        /// 读取Modbus设备的保持寄存器数据
        /// 支持批量读取优化
        /// </summary>
        private async Task ReadHoldingRegistersAsync()
        {
            try
            {
                // 检查连接状态
                if (_communicationMode == 0)
                {
                    // Modbus RTU模式
                    if (!_serialPort.IsOpen)
                    {
                        return;
                    }
                }
                else
                {
                    // Modbus TCP模式
                    if (_tcpClient == null || !_tcpClient.Connected)
                    {
                        return;
                    }
                }
                
                // 获取从站地址
                if (!byte.TryParse(txtSlaveAddress.Text, out byte slaveAddress))
                {
                    return;
                }
                
                // 获取起始地址
                if (!ushort.TryParse(txtStartAddress.Text, out ushort startAddress))
                {
                    return;
                }
                
                // 获取读取数量
                if (!ushort.TryParse(txtReadCount.Text, out ushort count))
                {
                    return;
                }
                
                // 验证读取数量是否合理
                if (count <= 0 || count > 125) // Modbus协议限制单次最多读取125个寄存器
                {
                    return;
                }
                
                // 检查_modbusMaster是否为null
                if (_modbusMaster == null)
                {
                    throw new Exception("Modbus主站未初始化，请先打开串口或连接Modbus TCP设备");
                }
                
                // 读取保持寄存器
                // 使用 Task.Run 在后台线程执行，避免阻塞UI
                ushort[] values = await Task.Run(() =>
                {
                    try
                    {
                        return _modbusMaster.ReadHoldingRegisters(slaveAddress, startAddress, count);
                    }
                    catch (TimeoutException ex)
                    {
                        // 处理超时异常
                        throw new Exception($"读取保持寄存器超时: {ex.Message}，请检查设备连接和通信参数");
                    }
                    catch (Exception ex)
                    {
                        // 处理Modbus从站异常
                        if (ex.Message.Contains("Function Code: 132"))
                        {
                            throw new Exception("读取保持寄存器失败: 设备不支持读取保持寄存器操作，请检查设备功能");
                        }
                        // 处理其他异常
                        throw new Exception($"读取保持寄存器失败: {ex.Message}");
                    }
                });
                
                // 清空批量数据缓存
                _batchDataCache.Clear();
                
                // 清空数据表格并显示读取的数据
                Invoke(new Action(() =>
                {
                    dgvData.Rows.Clear();
                    
                    // 显示读取的数据
                    for (int i = 0; i < values.Length; i++)
                    {
                        dgvData.Rows.Add(i + startAddress, GetVarName(i + startAddress), values[i], "保持寄存器");
                    }
                }));
                
                // 添加到批量数据缓存
                for (int i = 0; i < values.Length; i++)
                {
                    _batchDataCache.Add(new DataModel
                    {
                        Time = DateTime.Now,
                        Device = _currentDeviceName,
                        Address = i + startAddress,
                        Value = values[i],
                        Type = "保持寄存器"
                    });
                }
                
                // 批量保存数据到缓存（定时存库）
                if (_enableBatchMode && _batchDataCache.Count > 0)
                {
                    _businessLogic.SaveDataBatch(_batchDataCache);
                    string currentUser = ModbusMaster.Utils.CurrentUserManager.GetCurrentUsername();
                    LogManager.Information($"[{currentUser}] 批量保存 {_batchDataCache.Count} 条数据到缓存");
                }
                else
                {
                    // 逐个保存（兼容旧方式）
                    foreach (var data in _batchDataCache)
                    {
                        _businessLogic.SaveData(data.Device, data.Address, data.Value, data.Type);
                    }
                }
            }
            catch (Exception ex)
            {
                // 记录异常到日志
                LogManager.Error(ex, "读取保持寄存器异常");
                // 显示错误提示
                if (this.InvokeRequired)
                {
                    this.Invoke(new Action(() =>
                    {
                        MessageBox.Show($"读取失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }));
                }
                else
                {
                    MessageBox.Show($"读取失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        
        /// <summary>
        /// 读取输入寄存器
        /// 读取Modbus设备的输入寄存器数据
        /// 支持批量读取优化
        /// </summary>
        private async Task ReadInputRegistersAsync()
        {
            try
            {
                // 检查连接状态
                if (_communicationMode == 0)
                {
                    // Modbus RTU模式
                    if (!_serialPort.IsOpen)
                    {
                        return;
                    }
                }
                else
                {
                    // Modbus TCP模式
                    if (_tcpClient == null || !_tcpClient.Connected)
                    {
                        return;
                    }
                }
                
                // 获取从站地址
                if (!byte.TryParse(txtSlaveAddress.Text, out byte slaveAddress))
                {
                    return;
                }
                
                // 获取起始地址
                if (!ushort.TryParse(txtStartAddress.Text, out ushort startAddress))
                {
                    return;
                }
                
                // 获取读取数量
                if (!ushort.TryParse(txtReadCount.Text, out ushort count))
                {
                    return;
                }
                
                // 验证读取数量是否合理
                if (count <= 0 || count > 125) // Modbus协议限制单次最多读取125个寄存器
                {
                    return;
                }
                
                // 检查_modbusMaster是否为null
                if (_modbusMaster == null)
                {
                    throw new Exception("Modbus主站未初始化，请先打开串口或连接Modbus TCP设备");
                }
                
                // 读取输入寄存器
                ushort[] values = await Task.Run(() =>
                {
                    try
                    {
                        return _modbusMaster.ReadInputRegisters(slaveAddress, startAddress, count);
                    }
                    catch (TimeoutException ex)
                    {
                        // 处理超时异常
                        throw new Exception($"读取输入寄存器超时: {ex.Message}，请检查设备连接和通信参数");
                    }
                    catch (Exception ex)
                    {
                        // 处理Modbus从站异常
                        if (ex.Message.Contains("Function Code: 132"))
                        {
                            throw new Exception("读取输入寄存器失败: 设备不支持读取输入寄存器操作，请检查设备功能");
                        }
                        // 处理其他异常
                        throw new Exception($"读取输入寄存器失败: {ex.Message}");
                    }
                });
                
                // 清空批量数据缓存
                _batchDataCache.Clear();
                
                // 清空数据表格并显示读取的数据
                Invoke(new Action(() =>
                {
                    dgvData.Rows.Clear();
                    
                    // 显示读取的数据
                    for (int i = 0; i < values.Length; i++)
                    {
                        dgvData.Rows.Add(i + startAddress, GetVarName(i + startAddress), values[i], "输入寄存器");
                    }
                }));
                
                // 添加到批量数据缓存
                for (int i = 0; i < values.Length; i++)
                {
                    _batchDataCache.Add(new DataModel
                    {
                        Time = DateTime.Now,
                        Device = _currentDeviceName,
                        Address = i + startAddress,
                        Value = values[i],
                        Type = "输入寄存器"
                    });
                }
                
                // 批量保存数据到缓存（定时存库）
                if (_enableBatchMode && _batchDataCache.Count > 0)
                {
                    _businessLogic.SaveDataBatch(_batchDataCache);
                    string currentUser = ModbusMaster.Utils.CurrentUserManager.GetCurrentUsername();
                    LogManager.Information($"[{currentUser}] 批量保存 {_batchDataCache.Count} 条数据到缓存");
                }
                else
                {
                    // 逐个保存（兼容旧方式）
                    foreach (var data in _batchDataCache)
                    {
                        _businessLogic.SaveData(data.Device, data.Address, data.Value, data.Type);
                    }
                }
            }
            catch (Exception ex)
            {
                // 记录异常到日志
                LogManager.Error(ex, "读取输入寄存器异常");
                // 显示错误提示
                if (this.InvokeRequired)
                {
                    this.Invoke(new Action(() =>
                    {
                        MessageBox.Show($"读取失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }));
                }
                else
                {
                    MessageBox.Show($"读取失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        
        /// <summary>
        /// 读取线圈
        /// 读取Modbus设备的线圈数据
        /// 支持批量读取优化
        /// </summary>
        private async Task ReadCoilsAsync()
        {
            try
            {
                // 检查连接状态
                if (_communicationMode == 0)
                {
                    // Modbus RTU模式
                    if (!_serialPort.IsOpen)
                    {
                        return;
                    }
                }
                else
                {
                    // Modbus TCP模式
                    if (_tcpClient == null || !_tcpClient.Connected)
                    {
                        return;
                    }
                }
                
                // 获取从站地址
                if (!byte.TryParse(txtSlaveAddress.Text, out byte slaveAddress))
                {
                    return;
                }
                
                // 获取起始地址
                if (!ushort.TryParse(txtStartAddress.Text, out ushort startAddress))
                {
                    return;
                }
                
                // 获取读取数量
                if (!ushort.TryParse(txtReadCount.Text, out ushort count))
                {
                    return;
                }
                
                // 验证读取数量是否合理
                if (count <= 0 || count > 125) // Modbus协议限制单次最多读取125个线圈
                {
                    return;
                }
                
                // 检查_modbusMaster是否为null
                if (_modbusMaster == null)
                {
                    throw new Exception("Modbus主站未初始化，请先打开串口或连接Modbus TCP设备");
                }
                
                // 读取线圈
                bool[] values = await Task.Run(() =>
                {
                    try
                    {
                        return _modbusMaster.ReadCoils(slaveAddress, startAddress, count);
                    }
                    catch (TimeoutException ex)
                    {
                        // 处理超时异常
                        throw new Exception($"读取线圈超时: {ex.Message}，请检查设备连接和通信参数");
                    }
                    catch (Exception ex)
                    {
                        // 处理Modbus从站异常
                        if (ex.Message.Contains("Function Code: 132"))
                        {
                            throw new Exception("读取线圈失败: 设备不支持读取线圈操作，请检查设备功能");
                        }
                        // 处理其他异常
                        throw new Exception($"读取线圈失败: {ex.Message}");
                    }
                });
                
                // 清空批量数据缓存
                _batchDataCache.Clear();
                
                // 清空数据表格并显示读取的数据
                Invoke(new Action(() =>
                {
                    dgvData.Rows.Clear();
                    
                    // 显示读取的数据
                    for (int i = 0; i < values.Length; i++)
                    {
                        dgvData.Rows.Add(i + startAddress, GetVarName(i + startAddress), values[i] ? 1 : 0, "线圈");
                    }
                }));
                
                // 添加到批量数据缓存
                for (int i = 0; i < values.Length; i++)
                {
                    _batchDataCache.Add(new DataModel
                    {
                        Time = DateTime.Now,
                        Device = _currentDeviceName,
                        Address = i + startAddress,
                        Value = values[i] ? 1 : 0,
                        Type = "线圈"
                    });
                }
                
                // 批量保存数据到缓存（定时存库）
                if (_enableBatchMode && _batchDataCache.Count > 0)
                {
                    _businessLogic.SaveDataBatch(_batchDataCache);
                    string currentUser = ModbusMaster.Utils.CurrentUserManager.GetCurrentUsername();
                    LogManager.Information($"[{currentUser}] 批量保存 {_batchDataCache.Count} 条数据到缓存");
                }
                else
                {
                    // 逐个保存（兼容旧方式）
                    foreach (var data in _batchDataCache)
                    {
                        _businessLogic.SaveData(data.Device, data.Address, data.Value, data.Type);
                    }
                }
            }
            catch (Exception ex)
            {
                // 记录异常到日志
                LogManager.Error(ex, "读取线圈异常");
                // 显示错误提示
                if (this.InvokeRequired)
                {
                    this.Invoke(new Action(() =>
                    {
                        MessageBox.Show($"读取失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }));
                }
                else
                {
                    MessageBox.Show($"读取失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// 读取保持寄存器按钮点击事件
        /// 读取Modbus设备的保持寄存器数据
        /// </summary>
        /// <param name="sender">事件发送者，这里指读取保持寄存器按钮</param>
        /// <param name="e">事件参数</param>
        private async void btnReadHolding_Click(object sender, EventArgs e)
        {
            try
            {
                // 检查连接状态
                if (_communicationMode == 0)
                {
                    // Modbus RTU模式
                    if (!_serialPort.IsOpen)
                    {
                        MessageBox.Show("请先打开串口");
                        return;
                    }
                }
                else
                {
                    // Modbus TCP模式
                    if (_tcpClient == null || !_tcpClient.Connected)
                    {
                        MessageBox.Show("请先连接Modbus TCP设备");
                        return;
                    }
                }
                
                // 调用读取保持寄存器的方法
                await ReadHoldingRegistersAsync();
            }
            catch (Exception ex)
            {
                // 显示错误消息
                MessageBox.Show($"读取失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 读取输入寄存器按钮点击事件
        /// 读取Modbus设备的输入寄存器数据
        /// </summary>
        /// <param name="sender">事件发送者，这里指读取输入寄存器按钮</param>
        /// <param name="e">事件参数</param>
        private async void btnReadInput_Click(object sender, EventArgs e)
        {
            try
            {
                // 检查连接状态
                if (_communicationMode == 0)
                {
                    // Modbus RTU模式
                    if (!_serialPort.IsOpen)
                    {
                        MessageBox.Show("请先打开串口");
                        return;
                    }
                }
                else
                {
                    // Modbus TCP模式
                    if (_tcpClient == null || !_tcpClient.Connected)
                    {
                        MessageBox.Show("请先连接Modbus TCP设备");
                        return;
                    }
                }
                
                // 调用读取输入寄存器的方法
                await ReadInputRegistersAsync();
            }
            catch (Exception ex)
            {
                // 显示错误消息
                MessageBox.Show($"读取失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 读取线圈按钮点击事件
        /// 读取Modbus设备的线圈数据
        /// </summary>
        /// <param name="sender">事件发送者，这里指读取线圈按钮</param>
        /// <param name="e">事件参数</param>
        private async void btnReadCoil_Click(object sender, EventArgs e)
        {
            try
            {
                // 检查连接状态
                if (_communicationMode == 0)
                {
                    // Modbus RTU模式
                    if (!_serialPort.IsOpen)
                    {
                        MessageBox.Show("请先打开串口");
                        return;
                    }
                }
                else
                {
                    // Modbus TCP模式
                    if (_tcpClient == null || !_tcpClient.Connected)
                    {
                        MessageBox.Show("请先连接Modbus TCP设备");
                        return;
                    }
                }
                
                // 调用读取线圈的方法
                await ReadCoilsAsync();
            }
            catch (Exception ex)
            {
                // 显示错误消息
                MessageBox.Show($"读取失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 写入单个寄存器按钮点击事件
        /// 向Modbus设备写入单个保持寄存器数据
        /// </summary>
        /// <param name="sender">事件发送者，这里指写入单个寄存器按钮</param>
        /// <param name="e">事件参数</param>
        private async void btnWriteSingle_Click(object sender, EventArgs e)
        {
            try
            {
                // 检查连接状态
                if (_communicationMode == 0)
                {
                    // Modbus RTU模式
                    if (!_serialPort.IsOpen)
                    {
                        MessageBox.Show("请先打开串口");
                        return;
                    }
                }
                else
                {
                    // Modbus TCP模式
                    if (_tcpClient == null || !_tcpClient.Connected)
                    {
                        MessageBox.Show("请先连接Modbus TCP设备");
                        return;
                    }
                }
                
                // 显示输入对话框，获取写入值
                string input = Microsoft.VisualBasic.Interaction.InputBox("请输入要写入的值", "写入单个寄存器", "0");
                if (string.IsNullOrEmpty(input)) return;
                
                // 解析输入值
                if (!ushort.TryParse(input, out ushort value))
                {
                    MessageBox.Show("请输入有效的写入值");
                    return;
                }
                
                // 获取从站地址
                if (!byte.TryParse(txtSlaveAddress.Text, out byte slaveAddress))
                {
                    MessageBox.Show("请输入有效的从站地址（0-255）");
                    return;
                }
                
                // 获取起始地址
                if (!ushort.TryParse(txtStartAddress.Text, out ushort startAddress))
                {
                    MessageBox.Show("请输入有效的起始地址");
                    return;
                }
                
                // 检查_modbusMaster是否为null
                if (_modbusMaster == null)
                {
                    throw new Exception("Modbus主站未初始化，请先打开串口或连接Modbus TCP设备");
                }
                
                // 写入单个寄存器
                await Task.Run(() =>
                {
                    try
                    {
                        _modbusMaster.WriteSingleRegister(slaveAddress, startAddress, value);
                    }
                    catch (TimeoutException ex)
                    {
                        // 处理超时异常
                        throw new Exception($"写入单个寄存器超时: {ex.Message}，请检查设备连接和通信参数");
                    }
                    catch (Exception ex)
                    {
                        // 处理Modbus从站异常
                        if (ex.Message.Contains("Function Code: 132"))
                        {
                            throw new Exception("写入单个寄存器失败: 设备不支持写入寄存器操作，请检查设备功能");
                        }
                        // 处理其他异常
                        throw new Exception($"写入单个寄存器失败: {ex.Message}");
                    }
                });
                
                // 显示成功消息
                MessageBox.Show("写入成功");
                
                // 记录操作日志，包含操作人
                string currentUser = ModbusMaster.Utils.CurrentUserManager.GetCurrentUsername();
                LogManager.Information($"[{currentUser}] 写入单个寄存器成功: 从站地址={slaveAddress}, 起始地址={startAddress}, 值={value}");
                
                // 保存数据到数据库
                _businessLogic.SaveData(_currentDeviceName, startAddress, value, "保持寄存器");
            }
            catch (Exception ex)
            {
                // 显示错误消息
                MessageBox.Show($"写入失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 写入多个寄存器按钮点击事件
        /// 向Modbus设备写入多个保持寄存器数据
        /// </summary>
        /// <param name="sender">事件发送者，这里指写入多个寄存器按钮</param>
        /// <param name="e">事件参数</param>
        private async void btnWriteMultiple_Click(object sender, EventArgs e)
        {
            try
            {
                // 检查连接状态
                if (_communicationMode == 0)
                {
                    // Modbus RTU模式
                    if (!_serialPort.IsOpen)
                    {
                        MessageBox.Show("请先打开串口");
                        return;
                    }
                }
                else
                {
                    // Modbus TCP模式
                    if (_tcpClient == null || !_tcpClient.Connected)
                    {
                        MessageBox.Show("请先连接Modbus TCP设备");
                        return;
                    }
                }
                
                // 显示输入对话框，获取写入值
                string input = Microsoft.VisualBasic.Interaction.InputBox("请输入要写入的值（用逗号分隔）", "写入多个寄存器", "0,1,2,3,4");
                if (string.IsNullOrEmpty(input)) return;
                
                // 解析输入值
                string[] valueStrings = input.Split(',');
                ushort[] values = new ushort[valueStrings.Length];
                for (int i = 0; i < valueStrings.Length; i++)
                {
                    if (!ushort.TryParse(valueStrings[i].Trim(), out values[i]))
                    {
                        MessageBox.Show("请输入有效的写入值");
                        return;
                    }
                }
                
                // 验证写入数量是否合理
                if (values.Length <= 0 || values.Length > 123) // Modbus协议限制单次最多写入123个寄存器
                {
                    MessageBox.Show("写入数量必须在1-123之间");
                    return;
                }
                
                // 获取从站地址
                if (!byte.TryParse(txtSlaveAddress.Text, out byte slaveAddress))
                {
                    MessageBox.Show("请输入有效的从站地址（0-255）");
                    return;
                }
                
                // 获取起始地址
                if (!ushort.TryParse(txtStartAddress.Text, out ushort startAddress))
                {
                    MessageBox.Show("请输入有效的起始地址");
                    return;
                }
                
                // 检查_modbusMaster是否为null
                if (_modbusMaster == null)
                {
                    MessageBox.Show("设备连接异常，请重新连接");
                    return;
                }
                
                // 写入多个寄存器
                await Task.Run(() =>
                {
                    try
                    {
                        _modbusMaster.WriteMultipleRegisters(slaveAddress, startAddress, values);
                    }
                    catch (TimeoutException ex)
                    {
                        // 处理超时异常
                        throw new Exception($"写入多个寄存器超时: {ex.Message}，请检查设备连接和通信参数");
                    }
                    catch (Exception ex)
                    {
                        // 处理Modbus从站异常
                        if (ex.Message.Contains("Function Code: 132"))
                        {
                            throw new Exception("写入多个寄存器失败: 设备不支持写入寄存器操作，请检查设备功能");
                        }
                        // 处理其他异常
                        throw new Exception($"写入多个寄存器失败: {ex.Message}");
                    }
                });
                
                // 显示成功消息
                MessageBox.Show("写入成功");
                
                // 记录操作日志
                string valuesStr = string.Join(", ", values);
                LogManager.Information($"写入多个寄存器成功: 从站地址={slaveAddress}, 起始地址={startAddress}, 值={valuesStr}");
                
                // 保存数据到数据库
                for (int i = 0; i < values.Length; i++)
                {
                    _businessLogic.SaveData(_currentDeviceName, i + startAddress, values[i], "保持寄存器");
                }
            }
            catch (Exception ex)
            {
                // 显示错误消息
                MessageBox.Show($"写入失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 写入单个线圈按钮点击事件
        /// 向Modbus设备写入单个线圈数据
        /// </summary>
        /// <param name="sender">事件发送者，这里指写入单个线圈按钮</param>
        /// <param name="e">事件参数</param>
        private async void btnWriteCoil_Click(object sender, EventArgs e)
        {
            try
            {
                // 检查连接状态
                if (_communicationMode == 0)
                {
                    // Modbus RTU模式
                    if (!_serialPort.IsOpen)
                    {
                        MessageBox.Show("请先打开串口");
                        return;
                    }
                }
                else
                {
                    // Modbus TCP模式
                    if (_tcpClient == null || !_tcpClient.Connected)
                    {
                        MessageBox.Show("请先连接Modbus TCP设备");
                        return;
                    }
                }
                
                // 显示输入对话框，获取写入值
                string input = Microsoft.VisualBasic.Interaction.InputBox("请输入要写入的值（0或1）", "写入单个线圈", "0");
                if (string.IsNullOrEmpty(input)) return;
                
                // 解析输入值
                bool value = input == "1";
                
                // 获取从站地址
                if (!byte.TryParse(txtSlaveAddress.Text, out byte slaveAddress))
                {
                    MessageBox.Show("请输入有效的从站地址（0-255）");
                    return;
                }
                
                // 获取起始地址
                if (!ushort.TryParse(txtStartAddress.Text, out ushort startAddress))
                {
                    MessageBox.Show("请输入有效的起始地址");
                    return;
                }
                
                // 检查_modbusMaster是否为null
                if (_modbusMaster == null)
                {
                    MessageBox.Show("设备连接异常，请重新连接");
                    return;
                }
                
                // 写入单个线圈
                await Task.Run(() =>
                {
                    try
                    {
                        _modbusMaster.WriteSingleCoil(slaveAddress, startAddress, value);
                    }
                    catch (TimeoutException ex)
                    {
                        // 处理超时异常
                        throw new Exception($"写入单个线圈超时: {ex.Message}，请检查设备连接和通信参数");
                    }
                    catch (Exception ex)
                    {
                        // 处理Modbus从站异常
                        if (ex.Message.Contains("Function Code: 132"))
                        {
                            throw new Exception("写入单个线圈失败: 设备不支持写入线圈操作，请检查设备功能");
                        }
                        // 处理其他异常
                        throw new Exception($"写入单个线圈失败: {ex.Message}");
                    }
                });
                
                // 显示成功消息
                MessageBox.Show("写入成功");
                
                // 保存数据到数据库
                _businessLogic.SaveData(_currentDeviceName, startAddress, value ? 1 : 0, "线圈");
            }
            catch (Exception ex)
            {
                // 显示错误消息
                MessageBox.Show($"写入失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 写入多个线圈按钮点击事件
        /// 向Modbus设备写入多个线圈数据
        /// </summary>
        /// <param name="sender">事件发送者，这里指写入多个线圈按钮</param>
        /// <param name="e">事件参数</param>
        private async void btnWriteMultipleCoil_Click(object sender, EventArgs e)
        {
            try
            {
                // 检查连接状态
                if (_communicationMode == 0)
                {
                    // Modbus RTU模式
                    if (!_serialPort.IsOpen)
                    {
                        MessageBox.Show("请先打开串口");
                        return;
                    }
                }
                else
                {
                    // Modbus TCP模式
                    if (_tcpClient == null || !_tcpClient.Connected)
                    {
                        MessageBox.Show("请先连接Modbus TCP设备");
                        return;
                    }
                }
                
                // 显示输入对话框，获取写入值
                string input = Microsoft.VisualBasic.Interaction.InputBox("请输入要写入的值（用逗号分隔，0或1）", "写入多个线圈", "0,1,0,1,0");
                if (string.IsNullOrEmpty(input)) return;
                
                // 解析输入值
                string[] valueStrings = input.Split(',');
                bool[] values = new bool[valueStrings.Length];
                for (int i = 0; i < valueStrings.Length; i++)
                {
                    values[i] = valueStrings[i].Trim() == "1";
                }
                
                // 验证写入数量是否合理
                if (values.Length <= 0 || values.Length > 1968) // Modbus协议限制单次最多写入1968个线圈
                {
                    MessageBox.Show("写入数量必须在1-1968之间");
                    return;
                }
                
                // 获取从站地址
                if (!byte.TryParse(txtSlaveAddress.Text, out byte slaveAddress))
                {
                    MessageBox.Show("请输入有效的从站地址（0-255）");
                    return;
                }
                
                // 获取起始地址
                if (!ushort.TryParse(txtStartAddress.Text, out ushort startAddress))
                {
                    MessageBox.Show("请输入有效的起始地址");
                    return;
                }
                
                // 检查_modbusMaster是否为null
                if (_modbusMaster == null)
                {
                    MessageBox.Show("设备连接异常，请重新连接");
                    return;
                }
                
                // 写入多个线圈
                await Task.Run(() =>
                {
                    try
                    {
                        _modbusMaster.WriteMultipleCoils(slaveAddress, startAddress, values);
                    }
                    catch (TimeoutException ex)
                    {
                        // 处理超时异常
                        throw new Exception($"写入多个线圈超时: {ex.Message}，请检查设备连接和通信参数");
                    }
                    catch (Exception ex)
                    {
                        // 处理Modbus从站异常
                        if (ex.Message.Contains("Function Code: 132"))
                        {
                            throw new Exception("写入多个线圈失败: 设备不支持写入线圈操作，请检查设备功能");
                        }
                        // 处理其他异常
                        throw new Exception($"写入多个线圈失败: {ex.Message}");
                    }
                });
                
                // 显示成功消息
                MessageBox.Show("写入成功");
                
                // 保存数据到数据库
                for (int i = 0; i < values.Length; i++)
                {
                    _businessLogic.SaveData(_currentDeviceName, i + startAddress, values[i] ? 1 : 0, "线圈");
                }
            }
            catch (Exception ex)
            {
                // 显示错误消息
                MessageBox.Show($"写入失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 自动刷新复选框状态变化事件
        /// 控制是否启用自动刷新功能
        /// </summary>
        /// <param name="sender">事件发送者，这里指自动刷新复选框</param>
        /// <param name="e">事件参数</param>
        private void chkAutoRefresh_CheckedChanged(object sender, EventArgs e)
        {
            // 检查是否选中自动刷新
            if (chkAutoRefresh.Checked)
            {
                // 启动自动刷新定时器
                _refreshTimer.Start();
                LogManager.Information("自动刷新已启动");
            }
            else
            {
                // 停止自动刷新定时器
                _refreshTimer.Stop();
                LogManager.Information("自动刷新已停止");
            }
        }

        /// <summary>
        /// 表单关闭事件
        /// 当表单关闭时清理资源
        /// </summary>
        /// <param name="sender">事件发送者，这里指表单</param>
        /// <param name="e">事件参数</param>
        private async void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            LogManager.Information("Form1正在关闭，开始清理资源...");
            
            // 停止自动刷新定时器
            _refreshTimer?.Stop();
            
            // 停止串口扫描定时器
            _serialPortTimer?.Stop();
            
            // 停止心跳检测
            _heartbeatManager?.StopHeartbeat();
            
            // 刷新所有缓存数据到数据库
            if (_businessLogic != null)
            {
                await _businessLogic.FlushDataAsync();
            }
            
            // 断开所有设备连接
            _deviceManager?.DisconnectAllDevices();
            
            // 关闭串口
            if (_serialPort != null && _serialPort.IsOpen)
            {
                _serialPort.Close();
            }
            
            // 关闭TCP连接
            if (_tcpClient != null)
            {
                _tcpClient.Close();
            }
            
            LogManager.Information("Form1资源清理完成");
        }

        /// <summary>
        /// PLC通信按钮点击事件
        /// 打开PLC通信表单
        /// </summary>
        /// <param name="sender">事件发送者，这里指PLC通信按钮</param>
        /// <param name="e">事件参数</param>
        private void btnPlcCommunication_Click(object sender, EventArgs e)
        {
            // 创建并显示PLC通信表单
            Form2 plcForm = new Form2();
            plcForm.Show();
        }

        /// <summary>
        /// 数据曲线按钮点击事件
        /// 打开数据曲线表单
        /// </summary>
        /// <param name="sender">事件发送者，这里指数据曲线按钮</param>
        /// <param name="e">事件参数</param>
        private void btnDataCurves_Click(object sender, EventArgs e)
        {
            // 创建并显示数据曲线表单
            Form3 dataForm = new Form3();
            dataForm.Show();
        }

        /// <summary>
        /// 批量读取按钮点击事件
        /// 使用DeviceManager的批量读取功能
        /// 没有必要！！！！
        /// </summary>
        private async void btnBatchRead_Click(object sender, EventArgs e)
        {
            try
            {
                // 检查是否已连接
                if (_communicationMode == 0 && !_serialPort.IsOpen)
                {
                    MessageBox.Show("请先打开串口");
                    return;
                }
                else if (_communicationMode == 1 && (_tcpClient == null || !_tcpClient.Connected))
                {
                    MessageBox.Show("请先连接Modbus TCP设备");
                    return;
                }

                // 获取参数
                if (!byte.TryParse(txtSlaveAddress.Text, out byte slaveAddress))
                {
                    MessageBox.Show("请输入有效的从站地址");
                    return;
                }

                if (!ushort.TryParse(txtStartAddress.Text, out ushort startAddress))
                {
                    MessageBox.Show("请输入有效的起始地址");
                    return;
                }

                if (!ushort.TryParse(txtReadCount.Text, out ushort count))
                {
                    MessageBox.Show("请输入有效的读取数量");
                    return;
                }

                // 使用DeviceManager进行批量读取
                ushort[] values = await _deviceManager.BatchReadModbusAsync(
                    _currentDeviceName, 
                    slaveAddress, 
                    startAddress, 
                    count, 
                    "保持寄存器");

                if (values.Length > 0)
                {
                    // 清空数据表格
                    dgvData.Rows.Clear();
                    
                    // 清空批量数据缓存
                    _batchDataCache.Clear();

                    // 显示数据并添加到缓存
                    for (int i = 0; i < values.Length; i++)
                    {
                        dgvData.Rows.Add(i + startAddress, GetVarName(i + startAddress), values[i], "保持寄存器");
                        
                        _batchDataCache.Add(new DataModel
                        {
                            Time = DateTime.Now,
                            Device = _currentDeviceName,
                            Address = i + startAddress,
                            Value = values[i],
                            Type = "保持寄存器"
                        });
                    }

                    // 批量保存已在ReadHoldingRegistersAsync中完成
                    
                    MessageBox.Show($"批量读取成功，共读取 {values.Length} 个寄存器", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LogManager.Information($"批量读取成功，共读取 {values.Length} 个寄存器");
                }
                else
                {
                    MessageBox.Show("批量读取失败或没有数据", "警告", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"批量读取失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LogManager.Error(ex, "批量读取失败");
            }
        }
    }

    /// <summary>
    /// 串口流资源适配器
    /// 用于NModbus 3.0+版本，实现IStreamResource接口
    /// 这是一个适配器类，将SerialPort包装为NModbus需要的流资源
    /// </summary>
    public class SerialPortStreamResource : NModbus.IO.IStreamResource
    {
        // 串口对象
        private readonly SerialPort _serialPort;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="serialPort">串口对象</param>
        public SerialPortStreamResource(SerialPort serialPort)
        {
            _serialPort = serialPort;
        }

        /// <summary>
        /// 读取数据
        /// 从串口读取指定数量的字节
        /// </summary>
        /// <param name="buffer">缓冲区，用于存储读取的数据</param>
        /// <param name="offset">缓冲区的偏移量</param>
        /// <param name="count">要读取的字节数</param>
        /// <returns>实际读取的字节数</returns>
        public int Read(byte[] buffer, int offset, int count)
        {
            try
            {
                return _serialPort.BaseStream.Read(buffer, offset, count);
            }
            catch (TimeoutException ex)
            {
                throw new Exception($"读取数据超时: {ex.Message}");
            }
            catch (Exception ex)
            {
                throw new Exception($"读取数据失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 写入数据
        /// 向串口写入指定数量的字节
        /// </summary>
        /// <param name="buffer">缓冲区，包含要写入的数据</param>
        /// <param name="offset">缓冲区的偏移量</param>
        /// <param name="count">要写入的字节数</param>
        public void Write(byte[] buffer, int offset, int count)
        {
            try
            {
                _serialPort.BaseStream.Write(buffer, offset, count);
            }
            catch (TimeoutException ex)
            {
                throw new Exception($"写入数据超时: {ex.Message}");
            }
            catch (Exception ex)
            {
                throw new Exception($"写入数据失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 读取超时时间
        /// 获取或设置串口的读取超时时间
        /// </summary>
        public int ReadTimeout
        {
            get => _serialPort.ReadTimeout;
            set => _serialPort.ReadTimeout = value;
        }

        /// <summary>
        /// 写入超时时间
        /// 获取或设置串口的写入超时时间
        /// </summary>
        public int WriteTimeout
        {
            get => _serialPort.WriteTimeout;
            set => _serialPort.WriteTimeout = value;
        }

        /// <summary>
        /// 无限超时时间
        /// 返回系统定义的无限超时值
        /// </summary>
        public int InfiniteTimeout => System.Threading.Timeout.Infinite;

        /// <summary>
        /// 丢弃输入缓冲区
        /// 清空串口的输入缓冲区
        /// </summary>
        public void DiscardInBuffer()
        {
            _serialPort.DiscardInBuffer();
        }

        /// <summary>
        /// 释放资源
        /// 释放串口资源
        /// </summary>
        public void Dispose()
        {
            _serialPort.Dispose();
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using S7.Net;
using ModbusMaster.BLL;
using ModbusMaster.Models;

namespace ModbusMaster
{
    /// <summary>
    /// PLC通信表单
    /// 用于与西门子S7系列PLC通信，支持读写M、I、Q、DB等区域
    /// 
    /// 【功能说明】
    /// 1. 支持S7-200/300/400/1200/1500系列PLC
    /// 2. 使用DeviceManager统一管理设备连接
    /// 3. 支持心跳检测和断线重连
    /// 4. 使用BusinessLogic处理业务逻辑和数据存储
    /// </summary>
    public partial class Form2 : Form
    {
        // PLC连接对象（兼容旧代码）
        private Plc _plc;
        
        /// <summary>
        /// 业务逻辑对象
        /// 用于处理业务逻辑和数据存储
        /// </summary>
        private BusinessLogic _businessLogic;
        
        /// 设备管理器
        /// <summary>
        /// 统一管理设备连接
        /// </summary>
        private DeviceManager _deviceManager;
        
        /// <summary>
        /// 心跳检测管理器
        /// 负责检测设备连接状态并自动重连
        /// </summary>
        private HeartbeatManager _heartbeatManager;
        
        /// <summary>
        /// 当前设备名称
        /// </summary>
        private string _currentDeviceName = "S7PLC_Device1";

        /// <summary>
        /// 状态指示灯控件
        /// </summary>
        private PictureBox _statusIndicator;

        /// <summary>
        /// 构造函数
        /// 初始化表单和所有组件
        /// </summary>
        public Form2()
        {
            // 初始化表单组件
            InitializeComponent();
            
            // 初始化业务逻辑对象
            _businessLogic = new BusinessLogic();
            
            // 使用共享管理器获取DeviceManager实例
            _deviceManager = SharedManager.GetDeviceManager();
            
            // 使用共享管理器获取HeartbeatManager实例
            _heartbeatManager = SharedManager.GetHeartbeatManager();
            
            // 填充PLC类型选项
            cmbPlcType.Items.AddRange(new string[] { "S7-200", "S7-300", "S7-400", "S7-1200", "S7-1500" });
            cmbPlcType.SelectedItem = "S7-1200";
            
            // 设置默认IP地址
            txtPlcIp.Text = "127.0.0.1";
            
            // 设置默认机架号和槽号
            txtRack.Text = "0";
            txtSlot.Text = "1";
            
            // 设置默认读写地址
            txtReadAddress.Text = "M0.0";
            txtWriteAddress.Text = "M0.0";
            txtWriteValue.Text = "true";
            
            // 绑定自动重连复选框事件
            chkAutoReconnect.CheckedChanged += ChkAutoReconnect_CheckedChanged;
            
            // 初始化数据表格列
            dgvPlcData.Columns.Add("Time", "时间");
            dgvPlcData.Columns.Add("Address", "地址");
            dgvPlcData.Columns.Add("Value", "值");
            dgvPlcData.Columns.Add("Area", "区域");
            dgvPlcData.Columns["Time"].Width = 120;
            dgvPlcData.Columns["Address"].Width = 150;
            dgvPlcData.Columns["Value"].Width = 150;
            dgvPlcData.Columns["Area"].Width = 80;
            
            // 初始化状态指示灯
            InitializeStatusIndicator();
            
            LogManager.Information("Form2初始化完成");
        }

        /// <summary>
        /// 初始化状态指示灯
        /// </summary>
        private void InitializeStatusIndicator()
        {
            // 创建PictureBox控件作为状态指示灯
            _statusIndicator = new PictureBox
            {
                Size = new Size(20, 20),
                Location = new Point(lblPlcStatus.Location.X + lblPlcStatus.Width + 10, lblPlcStatus.Location.Y - 2),
                BackColor = Color.Red, // 初始为红色，表示未连接
                SizeMode = PictureBoxSizeMode.StretchImage//图片自动拉伸填满整个框
            };

            // 设置圆形形状
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddEllipse(0, 0, _statusIndicator.Width - 1, _statusIndicator.Height - 1);
            _statusIndicator.Region = new Region(path);

            // 添加到表单
            this.Controls.Add(_statusIndicator);
        }

        /// <summary>
        /// 更新状态指示灯
        /// </summary>
        /// <param name="isConnected">是否连接</param>
        private void UpdateStatusIndicator(bool isConnected)
        {
            if (_statusIndicator != null)
            {
                _statusIndicator.BackColor = isConnected ? Color.Green : Color.Red;
            }
        }

        /// <summary>
        /// 连接PLC按钮点击事件
        /// 使用DeviceManager管理设备连接
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="e">事件参数</param>
        private async void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                // 检查是否已经连接
                if (_plc != null && _plc.IsConnected)
                {
                    // 断开连接
                    await Task.Run(() =>
                    {
                        _plc.Close();
                    });
                    
                    // 更新状态标签
                    lblPlcStatus.Text = "未连接";
                    lblPlcStatus.ForeColor = System.Drawing.Color.Red;
                    
                    // 更新状态指示灯
                    UpdateStatusIndicator(false);
                    
                    // 更新按钮文本
                    btnConnectPlc.Text = "连接PLC";
                    
                    MessageBox.Show("已断开连接");
                    LogManager.Information("PLC连接已断开");
                }
                else
                {
                    // 获取PLC类型
                    string plcType = cmbPlcType.SelectedItem?.ToString() ?? "S7-1200";
                    
                    // 获取IP地址
                    string ipAddress = txtPlcIp.Text.Trim();
                    if (string.IsNullOrEmpty(ipAddress))
                    {
                        MessageBox.Show("请输入IP地址");
                        return;
                    }
                    
                    // 获取机架号
                    short rack = 0;
                    short.TryParse(txtRack.Text, out rack);
                    
                    // 获取槽号
                    short slot = 1;
                    short.TryParse(txtSlot.Text, out slot);

                    // 根据PLC类型创建连接对象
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

                    // 创建PLC连接对象
                    _plc = new Plc(cpuType, ipAddress, rack, slot);
                    
                    // 异步连接PLC，避免阻塞UI
                    await Task.Run(() =>
                    {
                        _plc.Open();
                    });

                    // 更新状态标签
                    lblPlcStatus.Text = "已连接";
                    lblPlcStatus.ForeColor = System.Drawing.Color.Green;
                    
                    // 更新状态指示灯
                    UpdateStatusIndicator(true);
                    
                    // 更新按钮文本
                    btnConnectPlc.Text = "断开PLC";
                    
                    // 显示连接成功消息
                    MessageBox.Show("连接成功");
                    
                    // 将设备添加到DeviceManager进行管理
                    AddDeviceToManager(plcType, ipAddress, rack, slot);
                    
                    // 将PLC连接注册到DeviceManager
                    _deviceManager.RegisterS7Plc(_currentDeviceName, _plc);
                    
                    // 如果勾选了自动重连，启动心跳检测
                    if (chkAutoReconnect.Checked)
                    {
                        _heartbeatManager.StartHeartbeat();
                    }
                    
                    LogManager.Information($"PLC连接成功: {plcType} @ {ipAddress}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"操作失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LogManager.Error(ex, "PLC连接失败");
            }
        }

        /// <summary>
        /// 将设备添加到设备管理器
        /// </summary>
        /// <param name="plcType">PLC类型</param>
        /// <param name="ipAddress">IP地址</param>
        /// <param name="rack">机架号</param>
        /// <param name="slot">槽号</param>
        private void AddDeviceToManager(string plcType, string ipAddress, short rack, short slot)
        {
            try
            {
                // 创建设备配置
                DeviceConfigModel device = new DeviceConfigModel
                {
                    Name = _currentDeviceName,
                    Type = "S7 PLC",
                    Enabled = true,
                    ConnectionParams = $"PLCType={plcType};IP={ipAddress};Rack={rack};Slot={slot}"
                };

                // 添加到设备管理器
                _deviceManager.AddDevice(device);
                
                LogManager.Information($"S7 PLC设备已添加到设备管理器: {_currentDeviceName}");
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, $"添加S7 PLC设备到管理器失败: {_currentDeviceName}");
            }
        }

        private async void btnReadM_Click(object sender, EventArgs e)
        {
            try
            {
                if (_plc == null || !_plc.IsConnected) { MessageBox.Show("请先连接PLC"); return; }
                string address = txtReadAddress.Text.Trim();
                if (string.IsNullOrEmpty(address)) { MessageBox.Show("请输入读取地址"); return; }

                object value = await Task.Run(() => _plc.Read(address));
                
                // 显示到表格
                dgvPlcData.Rows.Add(DateTime.Now.ToString("HH:mm:ss"), address, value, "M区");
                
                _businessLogic.SaveData(_currentDeviceName, Convert.ToInt32(address), Convert.ToDouble(value), "M区");
                LogManager.Information($"读取M区成功: {address} = {value}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"读取失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LogManager.Error(ex, "读取M区失败");
            }
        }

        private async void btnReadI_Click(object sender, EventArgs e)
        {
            try
            {
                if (_plc == null || !_plc.IsConnected) { MessageBox.Show("请先连接PLC"); return; }
                string address = txtReadAddress.Text.Trim();
                if (string.IsNullOrEmpty(address)) { MessageBox.Show("请输入读取地址"); return; }

                object value = await Task.Run(() => _plc.Read(address));
                
                dgvPlcData.Rows.Add(DateTime.Now.ToString("HH:mm:ss"), address, value, "I区");
                
                _businessLogic.SaveData(_currentDeviceName, 0, Convert.ToDouble(value), "I区");
                LogManager.Information($"读取I区成功: {address} = {value}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"读取失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LogManager.Error(ex, "读取I区失败");
            }
        }

        private async void btnReadQ_Click(object sender, EventArgs e)
        {
            try
            {
                if (_plc == null || !_plc.IsConnected) { MessageBox.Show("请先连接PLC"); return; }
                string address = txtReadAddress.Text.Trim();
                if (string.IsNullOrEmpty(address)) { MessageBox.Show("请输入读取地址"); return; }

                object value = await Task.Run(() => _plc.Read(address));
                
                dgvPlcData.Rows.Add(DateTime.Now.ToString("HH:mm:ss"), address, value, "Q区");
                
                _businessLogic.SaveData(_currentDeviceName, 0, Convert.ToDouble(value), "Q区");
                LogManager.Information($"读取Q区成功: {address} = {value}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"读取失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LogManager.Error(ex, "读取Q区失败");
            }
        }

        private async void btnReadDB_Click(object sender, EventArgs e)
        {
            try
            {
                if (_plc == null || !_plc.IsConnected) { MessageBox.Show("请先连接PLC"); return; }
                string address = txtReadAddress.Text.Trim();
                if (string.IsNullOrEmpty(address)) { MessageBox.Show("请输入读取地址"); return; }

                object value = await Task.Run(() => _plc.Read(address));
                
                dgvPlcData.Rows.Add(DateTime.Now.ToString("HH:mm:ss"), address, value, "DB区");
                
                _businessLogic.SaveData(_currentDeviceName, 0, Convert.ToDouble(value), "DB区");
                LogManager.Information($"读取DB区成功: {address} = {value}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"读取失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LogManager.Error(ex, "读取DB区失败");
            }
        }

        /// <summary>
        /// 写入按钮点击事件
        /// 支持 bool（true/false）、整数、浮点数三种类型自动识别
        /// </summary>
        private async void btnWrite_Click(object sender, EventArgs e)
        {
            try
            {
                if (_plc == null || !_plc.IsConnected) { MessageBox.Show("请先连接PLC"); return; }

                string address = txtWriteAddress.Text.Trim();
                if (string.IsNullOrEmpty(address)) { MessageBox.Show("请输入写入地址"); return; }

                string rawValue = txtWriteValue.Text.Trim();
                if (string.IsNullOrEmpty(rawValue)) { MessageBox.Show("请输入写入值"); return; }

                // 自动识别值类型：bool → int → float
                object writeValue;
                if (bool.TryParse(rawValue, out bool boolVal))
                    writeValue = boolVal;
                else if (int.TryParse(rawValue, out int intVal))
                    writeValue = intVal;
                else if (float.TryParse(rawValue, out float floatVal))
                    writeValue = floatVal;
                else
                {
                    MessageBox.Show("写入值格式无效，支持 true/false、整数、小数");
                    return;
                }

                await Task.Run(() => _plc.Write(address, writeValue));

                dgvPlcData.Rows.Add(DateTime.Now.ToString("HH:mm:ss"), address, writeValue, "写入");
                _businessLogic.SaveData(_currentDeviceName, 0, Convert.ToDouble(writeValue), address);
                LogManager.Information($"写入成功: {address} = {writeValue}");
                MessageBox.Show("写入成功");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"写入失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LogManager.Error(ex, "写入失败");
            }
        }



        // 按钮转发方法
        /// <summary>
        /// 连接PLC按钮转发
        /// </summary>
        private void btnConnectPlc_Click(object sender, EventArgs e)
        {
            btnConnect_Click(sender, e);
        }

        /// <summary>
        /// 写入M区按钮转发
        /// </summary>
        private void btnWriteM_Click(object sender, EventArgs e)
        {
            // 设置默认M区地址格式
            if (!txtWriteAddress.Text.StartsWith("M"))
            {
                txtWriteAddress.Text = "M0.0";
            }
            btnWrite_Click(sender, e);
        }

        /// <summary>
        /// 写入Q区按钮转发
        /// </summary>
        private void btnWriteQ_Click(object sender, EventArgs e)
        {
            // 设置默认Q区地址格式
            if (!txtWriteAddress.Text.StartsWith("Q"))
            {
                txtWriteAddress.Text = "Q0.0";
            }
            btnWrite_Click(sender, e);
        }

        /// <summary>
        /// 写入DB区按钮转发
        /// </summary>
        private void btnWriteDB_Click(object sender, EventArgs e)
        {
            // 设置默认DB区地址格式
            if (!txtWriteAddress.Text.StartsWith("DB"))
            {
                txtWriteAddress.Text = "DB1.DBX0.0";
            }
            btnWrite_Click(sender, e);
        }

        /// <summary>
        /// 自动重连复选框状态变化事件
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="e">事件参数</param>
        private void ChkAutoReconnect_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (chkAutoReconnect.Checked)
                {
                    // 启动心跳检测
                    _heartbeatManager.StartHeartbeat();
                    LogManager.Information("PLC自动重连功能已启用");
                }
                else
                {
                    // 停止心跳检测
                    _heartbeatManager.StopHeartbeat();
                    LogManager.Information("PLC自动重连功能已禁用");
                }
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, "设置自动重连状态失败");
            }
        }

        /// <summary>
        /// 表单关闭事件
        /// 清理资源
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="e">事件参数</param>
        private async void Form2_FormClosing(object sender, FormClosingEventArgs e)
        {
            LogManager.Information("Form2正在关闭，开始清理资源...");
            
            // 停止心跳检测
            _heartbeatManager?.StopHeartbeat();
            
            // 刷新所有缓存数据到数据库
            if (_businessLogic != null)
            {
                await _businessLogic.FlushDataAsync();
            }
            
            // 断开PLC连接
            if (_plc != null && _plc.IsConnected)
            {
                _plc.Close();
            }
            
            // 断开所有设备连接
            _deviceManager?.DisconnectAllDevices();
            
            LogManager.Information("Form2资源清理完成");
        }
    }
}

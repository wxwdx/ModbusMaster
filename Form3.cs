using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Timers;
using System.Windows.Forms.DataVisualization.Charting;
using ModbusMaster.BLL;
using ModbusMaster.DAL;

namespace ModbusMaster
{
    /// <summary>
    /// 数据曲线与报表表单
    /// 用于实时和历史数据的可视化展示，支持数据导出和报表生成
    /// 实现了真实Modbus数据的绑定和实时监控
    /// </summary>
    public partial class Form3 : Form
    {
        // 业务逻辑对象
        private BusinessLogic _businessLogic;
        
        // 数据访问对象
        private DataAccess _dataAccess;
        
        // 实时数据定时器
        private System.Timers.Timer _realTimeTimer;
        
        // 数据点列表
        private List<DataPoint> _realTimeDataPoints;
        
        // 最大数据点数量
        private const int MAX_DATA_POINTS = 50;
        
        // 当前值
        private double _currentValue;

        /// <summary>
        /// 构造函数
        /// 初始化表单和所有组件
        /// </summary>
        public Form3()
        {
            // 初始化表单组件
            InitializeComponent();
            
            // 初始化业务逻辑对象
            _businessLogic = new BusinessLogic();
            
            // 初始化数据访问对象
            _dataAccess = new DataAccess();
            
            // 初始化数据点列表
            _realTimeDataPoints = new List<DataPoint>();
            
            // 初始化定时器
            InitializeTimer();
            
            // 初始化图表
            InitializeCharts();
            
            // 加载设备列表
            LoadDeviceList();
            
            // 打开时自动启动实时监控
            _realTimeTimer.Start();
            btnStartRealTime.Enabled = false;
            btnStopRealTime.Enabled = true;
            
            LogManager.Information("Form3初始化完成");
        }

        /// <summary>
        /// 初始化定时器
        /// 用于实时数据采集和更新
        /// </summary>
        private void InitializeTimer()
        {
            _realTimeTimer = new System.Timers.Timer();
            _realTimeTimer.Interval = 1000; // 1秒更新一次
            _realTimeTimer.Elapsed += RealTimeTimer_Elapsed;
        }

        /// <summary>
        /// 初始化图表
        /// 设置图表的基本属性和样式
        /// </summary>
        private void InitializeCharts()
        {
            chartRealTime.Series.Clear();
            Series realTimeSeries = chartRealTime.Series.Add("实时数据");
            realTimeSeries.ChartType = SeriesChartType.Line;
            realTimeSeries.Color = Color.Blue;
            realTimeSeries.BorderWidth = 2;
            realTimeSeries.XValueType = ChartValueType.DateTime;
            chartRealTime.ChartAreas[0].AxisX.Title = "时间";
            chartRealTime.ChartAreas[0].AxisX.LabelStyle.Format = "HH:mm:ss";
            chartRealTime.ChartAreas[0].AxisY.Title = "值";
            // Y轴自动缩放，不固定范围
            chartRealTime.ChartAreas[0].AxisY.IsStartedFromZero = false;

            chartHistory.Series.Clear();
            Series historySeries = chartHistory.Series.Add("历史数据");
            historySeries.ChartType = SeriesChartType.Line;
            historySeries.Color = Color.Green;
            historySeries.BorderWidth = 2;
            historySeries.XValueType = ChartValueType.DateTime;
            chartHistory.ChartAreas[0].AxisX.Title = "时间";
            chartHistory.ChartAreas[0].AxisX.LabelStyle.Format = "HH:mm:ss";
            chartHistory.ChartAreas[0].AxisY.Title = "值";
            chartHistory.ChartAreas[0].AxisY.IsStartedFromZero = false;
        }

        /// <summary>
        /// 实时数据定时器事件
        /// 定时更新实时数据和图表
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="e">事件参数</param>
        private void RealTimeTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            try
            {
                // 根据选中设备和地址筛选最新数据
                string selectedDevice = null;
                string selectedAddress = null;
                
                Invoke(new Action(() =>
                {
                    if (cmbDeviceFilter.SelectedItem != null && cmbDeviceFilter.SelectedItem.ToString() != "全部")
                        selectedDevice = cmbDeviceFilter.SelectedItem.ToString();
                    
                    if (cmbAddressFilter.SelectedItem != null && cmbAddressFilter.SelectedItem.ToString() != "全部")
                        selectedAddress = cmbAddressFilter.SelectedItem.ToString();
                }));

                DataTable latestData = _dataAccess.GetLatestData(1, selectedDevice, selectedAddress);
                
                if (latestData != null && latestData.Rows.Count > 0)
                {
                    DataRow row = latestData.Rows[0];
                    double value = Convert.ToDouble(row["Value"]);
                    DateTime time = Convert.ToDateTime(row["Time"]);
                    string device = row["Device"].ToString();
                    string address = row["Address"].ToString();
                    string type = row["Type"].ToString();
                    
                    _currentValue = value;
                    
                    Invoke(new Action(() =>
                    {
                        // 更新当前值和设备信息
                        lblCurrentValue.Text = $"当前值: {value:F2}";
                        lblDeviceInfo.Text = $"设备: {device} | 地址: {address} | 类型: {type}";
                        
                        // 图表标题显示设备来源
                        chartRealTime.Titles.Clear();
                        chartRealTime.Titles.Add($"实时数据 - {device} [{type}]");
                        
                        AddRealTimeDataPoint(time, value);
                    }));
                }
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, "更新实时数据失败");
            }
        }

        /// <summary>
        /// 添加实时数据点
        /// 更新实时图表
        /// </summary>
        /// <param name="time">时间</param>
        /// <param name="value">值</param>
        private void AddRealTimeDataPoint(DateTime time, double value)
        {
            // 创建数据点
            DataPoint point = new DataPoint();
            point.XValue = time.ToOADate();
            point.YValues = new double[] { value };
            
            // 添加到数据点列表
            _realTimeDataPoints.Add(point);
            
            // 限制数据点数量
            if (_realTimeDataPoints.Count > MAX_DATA_POINTS)
            {
                _realTimeDataPoints.RemoveAt(0);
            }
            
            // 更新图表
            chartRealTime.Series[0].Points.Clear();
            foreach (var dataPoint in _realTimeDataPoints)
            {
                chartRealTime.Series[0].Points.Add(dataPoint);
            }
            
            // X轴设置为最近5分钟
            if (_realTimeDataPoints.Count > 0)
            {
                DateTime now = DateTime.Now;
                DateTime fiveMinutesAgo = now.AddMinutes(-5);
                chartRealTime.ChartAreas[0].AxisX.Minimum = fiveMinutesAgo.ToOADate();
                chartRealTime.ChartAreas[0].AxisX.Maximum = now.ToOADate();
            }
            else
            {
                // 没有数据时使用默认范围
                DateTime now = DateTime.Now;
                chartRealTime.ChartAreas[0].AxisX.Minimum = now.AddMinutes(-5).ToOADate();
                chartRealTime.ChartAreas[0].AxisX.Maximum = now.ToOADate();
            }
        }

        /// <summary>
        /// 开始实时数据采集按钮点击事件
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="e">事件参数</param>
        private void btnStartRealTime_Click(object sender, EventArgs e)
        {
            try
            {
                // 启动定时器
                _realTimeTimer.Start();
                
                // 更新按钮状态
                btnStartRealTime.Enabled = false;
                btnStopRealTime.Enabled = true;
                
                // 记录操作日志
                LogManager.Information("开始实时数据采集");
                
                // 显示启动消息
                MessageBox.Show("实时数据采集已启动");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"启动失败: {ex.Message}");
                LogManager.Error(ex, "启动实时数据采集失败");
            }
        }

        /// <summary>
        /// 停止实时数据采集按钮点击事件
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="e">事件参数</param>
        private void btnStopRealTime_Click(object sender, EventArgs e)
        {
            try
            {
                // 停止定时器
                _realTimeTimer.Stop();
                
                // 更新按钮状态
                btnStartRealTime.Enabled = true;
                btnStopRealTime.Enabled = false;
                
                // 记录操作日志
                LogManager.Information("停止实时数据采集");
                
                // 显示停止消息
                MessageBox.Show("实时数据采集已停止");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"停止失败: {ex.Message}");
                LogManager.Error(ex, "停止实时数据采集失败");
            }
        }

        private void btnQueryHistory_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime startTime = dtpStartDate.Value.Date;
                DateTime endTime = dtpEndDate.Value.Date.AddDays(1).AddSeconds(-1);
                
                if (startTime > endTime)
                {
                    MessageBox.Show("开始时间不能晚于结束时间");
                    return;
                }

                // 根据选中设备和地址筛选
                string selectedDevice = cmbDeviceFilter.SelectedItem?.ToString();
                if (selectedDevice == "全部") selectedDevice = null;
                
                string selectedAddress = cmbAddressFilter.SelectedItem?.ToString();
                if (selectedAddress == "全部") selectedAddress = null;
                
                DataTable historyData = _dataAccess.GetHistoricalDataByTime(startTime, endTime, selectedDevice, selectedAddress);
                
                if (historyData != null && historyData.Rows.Count > 0)
                {
                    chartHistory.Series[0].Points.Clear();
                    
                    foreach (DataRow row in historyData.Rows)
                    {
                        DateTime time = Convert.ToDateTime(row["Time"]);
                        double value = Convert.ToDouble(row["Value"]);
                        
                        DataPoint point = new DataPoint();
                        point.XValue = time.ToOADate();
                        point.YValues = new double[] { value };
                        chartHistory.Series[0].Points.Add(point);
                    }
                    
                    chartHistory.ChartAreas[0].AxisX.Minimum = startTime.ToOADate();
                    chartHistory.ChartAreas[0].AxisX.Maximum = endTime.ToOADate();
                    lblHistoryInfo.Text = $"历史数据信息: 共 {historyData.Rows.Count} 条记录";
                    LogManager.Information($"查询历史数据，时间范围: {startTime} 至 {endTime}");
                }
                else
                {
                    MessageBox.Show("未找到历史数据");
                    lblHistoryInfo.Text = "历史数据信息: 无数据";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"查询失败: {ex.Message}");
                LogManager.Error(ex, "查询历史数据失败");
            }
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime startTime = dtpStartDate.Value.Date;
                DateTime endTime = dtpEndDate.Value.Date.AddDays(1).AddSeconds(-1);
                
                // 根据选中设备和地址筛选
                string selectedDevice = cmbDeviceFilter.SelectedItem?.ToString();
                if (selectedDevice == "全部") selectedDevice = null;
                
                string selectedAddress = cmbAddressFilter.SelectedItem?.ToString();
                if (selectedAddress == "全部") selectedAddress = null;
                
                DataTable historyData = _dataAccess.GetHistoricalDataByTime(startTime, endTime, selectedDevice, selectedAddress);
                
                if (historyData != null && historyData.Rows.Count > 0)
                {
                    SaveFileDialog saveFileDialog = new SaveFileDialog();
                    saveFileDialog.Filter = "Excel文件|*.xlsx";
                    saveFileDialog.Title = "导出历史数据";
                    saveFileDialog.FileName = $"历史数据_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                    
                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        ExcelExporter exporter = new ExcelExporter();
                        exporter.ExportHistoricalData(historyData);
                        // 将文件保存到指定路径
                        System.IO.File.Copy("HistoricalData.xlsx", saveFileDialog.FileName, true);
                        MessageBox.Show("导出成功！");
                        LogManager.Information($"导出历史数据到Excel: {saveFileDialog.FileName}");
                    }
                }
                else
                {
                    MessageBox.Show("没有数据可导出");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"导出失败: {ex.Message}");
                LogManager.Error(ex, "导出历史数据失败");
            }
        }

        /// <summary>
        /// 加载数据库中存在的设备列表到下拉框
        /// </summary>
        private void LoadDeviceList()
        {
            try
            {
                DataTable devices = _dataAccess.GetDeviceList();
                cmbDeviceFilter.Items.Clear();
                cmbDeviceFilter.Items.Add("全部");
                foreach (DataRow row in devices.Rows)
                    cmbDeviceFilter.Items.Add(row["device"].ToString());
                if (cmbDeviceFilter.Items.Count > 0)
                {
                    cmbDeviceFilter.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, "加载设备列表失败");
            }
        }

        /// <summary>
        /// 刷新设备列表按钮
        /// </summary>
        private void btnRefreshDevices_Click(object sender, EventArgs e)
        {
            LoadDeviceList();
            LoadAddressList();
        }

        /// <summary>
        /// 加载地址列表到下拉框
        /// </summary>
        private void LoadAddressList()
        {
            try
            {
                // 获取当前选中的设备
                string selectedDevice = null;
                if (cmbDeviceFilter.SelectedItem != null && cmbDeviceFilter.SelectedItem.ToString() != "全部")
                {
                    selectedDevice = cmbDeviceFilter.SelectedItem.ToString();
                }
                
                // 从数据库获取地址列表
                DataTable addresses = _dataAccess.GetAddressList(selectedDevice);
                cmbAddressFilter.Items.Clear();
                cmbAddressFilter.Items.Add("全部");
                
                foreach (DataRow row in addresses.Rows)
                {
                    cmbAddressFilter.Items.Add(row["address"].ToString());
                }
                
                if (cmbAddressFilter.Items.Count > 0)
                {
                    cmbAddressFilter.SelectedIndex = 0;
                }
                
                LogManager.Information($"加载地址列表完成，共 {addresses.Rows.Count} 个地址");
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, "加载地址列表失败");
            }
        }

        /// <summary>
        /// 设备筛选下拉框切换时，清空实时图表重新开始
        /// </summary>
        private void cmbDeviceFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            _realTimeDataPoints.Clear();
            if (chartRealTime.Series.Count > 0)
            {
                chartRealTime.Series[0].Points.Clear();
            }
            
            // 重新加载地址列表
            LoadAddressList();
        }

        /// <summary>
        /// 地址筛选下拉框切换事件
        /// </summary>
        private void cmbAddressFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            // 清空图表数据
            _realTimeDataPoints.Clear();
            if (chartRealTime.Series.Count > 0)
            {
                chartRealTime.Series[0].Points.Clear();
            }
            
            LogManager.Information($"地址筛选切换为: {cmbAddressFilter.SelectedItem}");
        }

        /// <summary>
        /// 导出图片按钮点击事件
        /// </summary>
        private void btnExportImage_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "PNG图片|*.png|JPEG图片|*.jpg|Bitmap图片|*.bmp";
                saveFileDialog.Title = "导出图表图片";
                saveFileDialog.FileName = $"实时数据图表_{DateTime.Now:yyyyMMdd_HHmmss}.png";
                
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ChartImageFormat format = ChartImageFormat.Png;
                    string ext = System.IO.Path.GetExtension(saveFileDialog.FileName).ToLower();
                    switch (ext)
                    {
                        case ".jpg":
                        case ".jpeg":
                            format = ChartImageFormat.Jpeg;
                            break;
                        case ".bmp":
                            format = ChartImageFormat.Bmp;
                            break;
                    }
                    
                    chartRealTime.SaveImage(saveFileDialog.FileName, format);
                    MessageBox.Show("图片导出成功！");
                    LogManager.Information($"导出图表图片: {saveFileDialog.FileName}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"导出失败: {ex.Message}");
                LogManager.Error(ex, "导出图表图片失败");
            }
        }

        /// <summary>
        /// 窗体关闭事件
        /// </summary>
        private void Form3_FormClosing(object sender, FormClosingEventArgs e)
        {
            // 停止定时器
            if (_realTimeTimer != null)
            {
                _realTimeTimer.Stop();
                _realTimeTimer.Dispose();
            }
            LogManager.Information("Form3关闭");
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ModbusMaster.DAL;
using ModbusMaster.Models;

namespace ModbusMaster
{
    /// <summary>
    /// 点位配置表单
    /// 用于管理地址和变量名的对应关系
    /// </summary>
    public partial class PointConfigForm : Form
    {
        // 数据访问对象
        private DataAccess _dataAccess;
        
        // 当前选中的配置
        private PointConfigModel _currentConfig;

        /// <summary>
        /// 构造函数
        /// 初始化表单和所有组件
        /// </summary>
        public PointConfigForm()
        {
            // 初始化表单组件
            InitializeComponent();
            
            // 初始化数据访问对象
            _dataAccess = new DataAccess();
            
            // 加载设备列表
            LoadDeviceList();
            
            // 加载点位配置列表
            LoadPointConfigs();
        }

        /// <summary>
        /// 加载设备列表
        /// </summary>
        private void LoadDeviceList()
        {
            try
            {
                DataTable deviceTable = _dataAccess.GetDeviceList();
                cmbDevice.Items.Clear();
                foreach (DataRow row in deviceTable.Rows)
                {
                    cmbDevice.Items.Add(row["device"].ToString());
                }
                if (cmbDevice.Items.Count > 0)
                {
                    cmbDevice.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, "加载设备列表失败");
                MessageBox.Show("加载设备列表失败: " + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 加载点位配置列表
        /// </summary>
        private void LoadPointConfigs()
        {
            try
            {
                string device = cmbDevice.SelectedItem?.ToString();
                DataTable configTable = _dataAccess.GetPointConfigs(device);
                dgvConfig.DataSource = configTable;
                
                // 设置列标题
                if (dgvConfig.Columns.Count > 0)
                {
                    dgvConfig.Columns["id"].HeaderText = "ID";
                    dgvConfig.Columns["device"].HeaderText = "设备";
                    dgvConfig.Columns["address"].HeaderText = "地址";
                    dgvConfig.Columns["var_name"].HeaderText = "变量名";
                    dgvConfig.Columns["type"].HeaderText = "类型";
                    dgvConfig.Columns["unit"].HeaderText = "单位";
                    dgvConfig.Columns["alarm_upper_limit"].HeaderText = "报警上限";
                    dgvConfig.Columns["alarm_lower_limit"].HeaderText = "报警下限";
                    dgvConfig.Columns["description"].HeaderText = "描述";
                }
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, "加载点位配置失败");
                MessageBox.Show("加载点位配置失败: " + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 设备选择变化事件
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="e">事件参数</param>
        private void cmbDevice_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadPointConfigs();
        }

        /// <summary>
        /// 数据表格选择变化事件
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="e">事件参数</param>
        private void dgvConfig_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvConfig.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvConfig.SelectedRows[0];
                _currentConfig = new PointConfigModel
                {
                    Id = Convert.ToInt32(row.Cells["id"].Value),
                    Device = row.Cells["device"].Value.ToString(),
                    Address = Convert.ToInt32(row.Cells["address"].Value),
                    VarName = row.Cells["var_name"].Value.ToString(),
                    Type = row.Cells["type"].Value?.ToString(),
                    Unit = row.Cells["unit"].Value?.ToString(),
                    AlarmUpperLimit = row.Cells["alarm_upper_limit"].Value != DBNull.Value ? (double?)Convert.ToDouble(row.Cells["alarm_upper_limit"].Value) : null,
                    AlarmLowerLimit = row.Cells["alarm_lower_limit"].Value != DBNull.Value ? (double?)Convert.ToDouble(row.Cells["alarm_lower_limit"].Value) : null,
                    Description = row.Cells["description"].Value?.ToString()
                };
                
                // 填充表单
                txtAddress.Text = _currentConfig.Address.ToString();
                txtVarName.Text = _currentConfig.VarName;
                txtType.Text = _currentConfig.Type;
                txtUnit.Text = _currentConfig.Unit;
                txtUpperLimit.Text = _currentConfig.AlarmUpperLimit?.ToString();
                txtLowerLimit.Text = _currentConfig.AlarmLowerLimit?.ToString();
                txtDescription.Text = _currentConfig.Description;
            }
        }

        /// <summary>
        /// 添加按钮点击事件
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="e">事件参数</param>
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // 验证输入
                if (string.IsNullOrEmpty(cmbDevice.Text))
                {
                    MessageBox.Show("请选择设备", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                
                if (string.IsNullOrEmpty(txtAddress.Text) || !int.TryParse(txtAddress.Text, out int address))
                {
                    MessageBox.Show("请输入有效的地址", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                
                if (string.IsNullOrEmpty(txtVarName.Text))
                {
                    MessageBox.Show("请输入变量名", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                
                // 检查是否已存在
                PointConfigModel existingConfig = _dataAccess.GetPointConfig(cmbDevice.Text, address);
                if (existingConfig != null)
                {
                    MessageBox.Show("该地址的配置已存在", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                
                // 创建新配置
                PointConfigModel newConfig = new PointConfigModel
                {
                    Device = cmbDevice.Text,
                    Address = address,
                    VarName = txtVarName.Text,
                    Type = txtType.Text,
                    Unit = txtUnit.Text,
                    AlarmUpperLimit = string.IsNullOrEmpty(txtUpperLimit.Text) ? null : (double?)Convert.ToDouble(txtUpperLimit.Text),
                    AlarmLowerLimit = string.IsNullOrEmpty(txtLowerLimit.Text) ? null : (double?)Convert.ToDouble(txtLowerLimit.Text),
                    Description = txtDescription.Text
                };
                
                // 保存配置
                _dataAccess.SavePointConfig(newConfig);
                
                // 重新加载配置列表
                LoadPointConfigs();
                
                // 清空表单
                ClearForm();
                
                MessageBox.Show("添加成功", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, "添加点位配置失败");
                MessageBox.Show("添加失败: " + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 更新按钮点击事件
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="e">事件参数</param>
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (_currentConfig == null)
                {
                    MessageBox.Show("请选择要更新的配置", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                
                // 验证输入
                if (string.IsNullOrEmpty(txtAddress.Text) || !int.TryParse(txtAddress.Text, out int address))
                {
                    MessageBox.Show("请输入有效的地址", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                
                if (string.IsNullOrEmpty(txtVarName.Text))
                {
                    MessageBox.Show("请输入变量名", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                
                // 更新配置
                _currentConfig.Address = address;
                _currentConfig.VarName = txtVarName.Text;
                _currentConfig.Type = txtType.Text;
                _currentConfig.Unit = txtUnit.Text;
                _currentConfig.AlarmUpperLimit = string.IsNullOrEmpty(txtUpperLimit.Text) ? null : (double?)Convert.ToDouble(txtUpperLimit.Text);
                _currentConfig.AlarmLowerLimit = string.IsNullOrEmpty(txtLowerLimit.Text) ? null : (double?)Convert.ToDouble(txtLowerLimit.Text);
                _currentConfig.Description = txtDescription.Text;
                
                // 保存配置
                _dataAccess.UpdatePointConfig(_currentConfig);
                
                // 重新加载配置列表
                LoadPointConfigs();
                
                MessageBox.Show("更新成功", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, "更新点位配置失败");
                MessageBox.Show("更新失败: " + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 删除按钮点击事件
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="e">事件参数</param>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (_currentConfig == null)
                {
                    MessageBox.Show("请选择要删除的配置", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                
                if (MessageBox.Show("确定要删除该配置吗？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    // 删除配置
                    _dataAccess.DeletePointConfig(_currentConfig.Device, _currentConfig.Address);
                    
                    // 重新加载配置列表
                    LoadPointConfigs();
                    
                    // 清空表单
                    ClearForm();
                    _currentConfig = null;
                    
                    MessageBox.Show("删除成功", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, "删除点位配置失败");
                MessageBox.Show("删除失败: " + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 清空表单
        /// </summary>
        private void ClearForm()
        {
            txtAddress.Text = "";
            txtVarName.Text = "";
            txtType.Text = "";
            txtUnit.Text = "";
            txtUpperLimit.Text = "";
            txtLowerLimit.Text = "";
            txtDescription.Text = "";
        }

        /// <summary>
        /// 关闭按钮点击事件
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="e">事件参数</param>
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

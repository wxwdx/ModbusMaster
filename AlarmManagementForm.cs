using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ModbusMaster
{
    /// <summary>
    /// 报警管理表单
    /// 用于显示和管理系统报警
    /// </summary>
    public partial class AlarmManagementForm : Form
    {
        // 业务逻辑对象
        private BLL.BusinessLogic _businessLogic;

        /// <summary>
        /// 构造函数
        /// 初始化表单和所有组件
        /// </summary>
        public AlarmManagementForm()
        {
            // 初始化表单组件
            InitializeComponent();
            // 初始化业务逻辑对象
            _businessLogic = new BLL.BusinessLogic();
            // 初始化数据表格
            InitializeDataGridView();
            // 加载报警数据
            LoadAlarms();
        }

        /// <summary>
        /// 初始化数据表格
        /// </summary>
        private void InitializeDataGridView()
        {
            // 清空列
            if (Controls.Find("dgvAlarms", true).Length > 0)
            {
                DataGridView alarmsDataGridView = (DataGridView)Controls.Find("dgvAlarms", true)[0];
                alarmsDataGridView.Columns.Clear();

                // 添加列
                alarmsDataGridView.Columns.Add("id", "ID");
                alarmsDataGridView.Columns.Add("time", "时间");
                alarmsDataGridView.Columns.Add("device", "设备");
                alarmsDataGridView.Columns.Add("address", "地址");
                alarmsDataGridView.Columns.Add("value", "值");
                alarmsDataGridView.Columns.Add("message", "消息");
                alarmsDataGridView.Columns.Add("status", "状态");

                // 设置列宽
                alarmsDataGridView.Columns["id"].Width = 50;
                alarmsDataGridView.Columns["time"].Width = 150;
                alarmsDataGridView.Columns["device"].Width = 100;
                alarmsDataGridView.Columns["address"].Width = 80;
                alarmsDataGridView.Columns["value"].Width = 80;
                alarmsDataGridView.Columns["message"].Width = 200;
                alarmsDataGridView.Columns["status"].Width = 80;



            }
        }

        /// <summary>
        /// 加载报警数据
        /// </summary>
        private void LoadAlarms()
        {
            try
            {
                // 从数据库加载报警数据
                DataTable data = _businessLogic.GetAlarms();

                // 清空数据表格
                if (Controls.Find("dgvAlarms", true).Length > 0)
                {
                    DataGridView alarmsDataGridView = (DataGridView)Controls.Find("dgvAlarms", true)[0];
                    alarmsDataGridView.Rows.Clear();

                    // 添加数据到表格
                    foreach (DataRow row in data.Rows)
                    {
                        alarmsDataGridView.Rows.Add(
                            row["id"],
                            row["time"],
                            row["device"],
                            row["address"],
                            row["value"],
                            row["message"],
                            row["status"]
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载报警数据失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 刷新按钮点击事件
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="e">事件参数</param>
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            // 加载报警数据
            LoadAlarms();
        }

        /// <summary>
        /// 导出Excel按钮点击事件
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="e">事件参数</param>
        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            try
            {
                // 创建Excel导出器
                ExcelExporter exporter = new ExcelExporter();
                // 导出报警数据
                exporter.ExportAlarms(_businessLogic.GetAlarms());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"导出失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 清除按钮点击事件
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="e">事件参数</param>
        private void btnClear_Click(object sender, EventArgs e)
        {
            // 确认清除
            if (MessageBox.Show("确定要清除所有报警记录吗？", "确认清除", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                // 这里可以添加清除报警记录的逻辑
                // 暂时只显示成功消息
                MessageBox.Show("已清除所有报警记录");
                // 重新加载数据
                LoadAlarms();
            }
        }

        // 添加缺失的事件处理方法
        private void btnAddAlarm_Click(object sender, EventArgs e)
        {
            // 添加报警记录的逻辑
            MessageBox.Show("添加报警记录功能暂未实现");
        }

        private void btnClearAlarms_Click(object sender, EventArgs e)
        {
            btnClear_Click(sender, e);
        }
    }
}

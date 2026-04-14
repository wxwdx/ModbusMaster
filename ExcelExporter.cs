using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace ModbusMaster
{
    /// <summary>
    /// Excel导出器
    /// 负责将数据导出到Excel文件
    /// 使用NPOI库实现，替代EPPlus
    /// </summary>
    public class ExcelExporter
    {
        /// <summary>
        /// 导出数据到Excel文件
        /// </summary>
        /// <param name="dataTable">数据表格</param>
        /// <param name="sheetName">工作表名称</param>
        public void ExportData(DataTable dataTable, string sheetName)
        {
            try
            {
                // 创建保存文件对话框
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Excel文件|*.xlsx";
                saveFileDialog.Title = "保存Excel文件";
                saveFileDialog.FileName = $"{sheetName}_{DateTime.Now.ToString("yyyyMMdd_HHmmss")}.xlsx";

                // 显示对话框
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    // 创建工作簿
                    IWorkbook workbook = new XSSFWorkbook();
                    
                    // 创建工作表
                    ISheet worksheet = workbook.CreateSheet(sheetName);

                    // 创建表头样式
                    ICellStyle headerStyle = workbook.CreateCellStyle();
                    headerStyle.FillForegroundColor = IndexedColors.Grey25Percent.Index;
                    headerStyle.FillPattern = FillPattern.SolidForeground;
                    IFont headerFont = workbook.CreateFont();
                    headerFont.Boldweight = (short)FontBoldWeight.Bold;
                    headerStyle.SetFont(headerFont);

                    // 创建数据行样式
            ICellStyle dataStyle = workbook.CreateCellStyle();
            dataStyle.BorderBottom = NPOI.SS.UserModel.BorderStyle.Thin;
            dataStyle.BorderLeft = NPOI.SS.UserModel.BorderStyle.Thin;
            dataStyle.BorderRight = NPOI.SS.UserModel.BorderStyle.Thin;
            dataStyle.BorderTop = NPOI.SS.UserModel.BorderStyle.Thin;

                    // 添加表头
                    IRow headerRow = worksheet.CreateRow(0);
                    for (int i = 0; i < dataTable.Columns.Count; i++)
                    {
                        ICell cell = headerRow.CreateCell(i);
                        cell.SetCellValue(dataTable.Columns[i].ColumnName);
                        cell.CellStyle = headerStyle;
                    }

                    // 添加数据
                    for (int i = 0; i < dataTable.Rows.Count; i++)
                    {
                        IRow dataRow = worksheet.CreateRow(i + 1);
                        for (int j = 0; j < dataTable.Columns.Count; j++)
                        {
                            ICell cell = dataRow.CreateCell(j);
                            object value = dataTable.Rows[i][j];
                            
                            // 根据数据类型设置单元格值
                            if (value == null || value == DBNull.Value)
                            {
                                cell.SetCellValue("");
                            }
                            else if (value is int || value is long || value is short)
                            {
                                cell.SetCellValue(Convert.ToDouble(value));
                            }
                            else if (value is float || value is double || value is decimal)
                            {
                                cell.SetCellValue(Convert.ToDouble(value));
                            }
                            else if (value is DateTime)
                            {
                                cell.SetCellValue((DateTime)value);
                            }
                            else
                            {
                                cell.SetCellValue(value.ToString());
                            }
                            
                            cell.CellStyle = dataStyle;
                        }
                    }

                    // 自动调整列宽
                    for (int i = 0; i < dataTable.Columns.Count; i++)
                    {
                        worksheet.AutoSizeColumn(i);
                    }

                    // 保存文件
                    using (FileStream fileStream = new FileStream(saveFileDialog.FileName, FileMode.Create, FileAccess.Write))
                    {
                        workbook.Write(fileStream);
                    }

                    // 释放资源
                    workbook.Close();

                    // 显示成功消息
                    MessageBox.Show($"导出成功: {saveFileDialog.FileName}", "导出成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"导出失败: {ex.Message}", "导出错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LogManager.Error(ex, "导出Excel失败");
            }
        }

        /// <summary>
        /// 导出报警数据到Excel文件
        /// </summary>
        /// <param name="dataTable">报警数据表格</param>
        public void ExportAlarms(DataTable dataTable)
        {
            // 调用通用导出方法
            ExportData(dataTable, "报警数据");
        }

        /// <summary>
        /// 导出历史数据到Excel文件
        /// </summary>
        /// <param name="dataTable">历史数据表格</param>
        public void ExportHistoricalData(DataTable dataTable)
        {
            // 调用通用导出方法
            ExportData(dataTable, "历史数据");
        }

        /// <summary>
        /// 导出设备数据到Excel文件
        /// </summary>
        /// <param name="dataTable">设备数据表格</param>
        public void ExportDeviceData(DataTable dataTable)
        {
            // 调用通用导出方法
            ExportData(dataTable, "设备数据");
        }
    }
}

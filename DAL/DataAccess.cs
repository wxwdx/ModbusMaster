using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ModbusMaster;
using ModbusMaster.Models;
using ModbusMaster.Utils;

namespace ModbusMaster.DAL
{
    /// <summary>
    /// 数据访问层 - 负责数据库的创建、连接和数据操作
    /// </summary>
    public class DataAccess
    {
        // 数据库连接字符串
        private string _connectionString;

        /// <summary>
        /// 构造函数 - 初始化数据库
        /// </summary>
        public DataAccess()
        {
            // 从配置中获取连接字符串
            _connectionString = ConfigManager.GetConnectionString();
            // 初始化数据库
            InitializeDatabase();
        }

        /// <summary>
        /// 初始化数据库 - 创建必要的表结构
        /// </summary>
        private void InitializeDatabase()
        {
            try
            {
                // 如果数据库文件不存在，会自动创建
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    // 打开连接
                    connection.Open();

                    // 创建数据表
                    string createDataTable = @"
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='data' and xtype='U')
                    CREATE TABLE data (
                        id INT IDENTITY(1,1) PRIMARY KEY,
                        time DATETIME,
                        device NVARCHAR(100),
                        address INT,
                        value FLOAT,
                        type NVARCHAR(50)
                    )
                    
                                        IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name='IX_data_time') CREATE INDEX IX_data_time ON data(time);
                    IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name='IX_data_device') CREATE INDEX IX_data_device ON data(device);
                    IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name='IX_data_address') CREATE INDEX IX_data_address ON data(address);
                    ";

                    // 创建报警表
                    string createAlarmTable = @"
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='alarms' and xtype='U')
                    CREATE TABLE alarms (
                        id INT IDENTITY(1,1) PRIMARY KEY,
                        time DATETIME,
                        device NVARCHAR(100),
                        address INT,
                        value FLOAT,
                        message NVARCHAR(500),
                        status NVARCHAR(50)
                    )
                    
                                        IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name='IX_alarms_time') CREATE INDEX IX_alarms_time ON alarms(time);
                    IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name='IX_alarms_device') CREATE INDEX IX_alarms_device ON alarms(device);
                    IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name='IX_alarms_status') CREATE INDEX IX_alarms_status ON alarms(status);
                    ";

                    // 执行SQL语句
                    using (SqlCommand command = new SqlCommand(createDataTable, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    using (SqlCommand command = new SqlCommand(createAlarmTable, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    // 创建点位配置表
                    string createPointConfigTable = @"
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='point_config' and xtype='U')
                    CREATE TABLE point_config (
                        id INT IDENTITY(1,1) PRIMARY KEY,
                        device NVARCHAR(100),
                        address INT,
                        var_name NVARCHAR(100),
                        type NVARCHAR(50),
                        unit NVARCHAR(50),
                        alarm_upper_limit FLOAT,
                        alarm_lower_limit FLOAT,
                        description NVARCHAR(500)
                    )
                    
                                        IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name='IX_point_config_device') CREATE INDEX IX_point_config_device ON point_config(device);
                    IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name='IX_point_config_address') CREATE INDEX IX_point_config_address ON point_config(address);
                    ";

                    using (SqlCommand command = new SqlCommand(createPointConfigTable, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                // 记录异常
                LogManager.Error(ex, "初始化数据库失败");
            }
        }

        /// <summary>
        /// 保存数据到数据库
        /// </summary>
        /// <param name="data">数据模型</param>
        public void SaveData(DataModel data)
        {
            try
            {
                // 创建数据库连接
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    // 打开连接
                    connection.Open();

                    // 插入数据
                    string insertData = @"
                    INSERT INTO data (time, device, address, value, type)
                    VALUES (@time, @device, @address, @value, @type);
                    ";

                    // 执行SQL语句
                    using (SqlCommand command = new SqlCommand(insertData, connection))
                    {
                        // 添加参数
                        command.Parameters.AddWithValue("@time", data.Time);
                        command.Parameters.AddWithValue("@device", data.Device);
                        command.Parameters.AddWithValue("@address", data.Address);
                        command.Parameters.AddWithValue("@value", data.Value);
                        command.Parameters.AddWithValue("@type", data.Type);
                        // 执行命令
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                // 记录异常
                LogManager.Error(ex, "保存数据失败");
            }
        }

        /// <summary>
        /// 批量保存数据到数据库
        /// </summary>
        /// <param name="dataList">数据模型列表</param>
        public void BatchSaveData(List<DataModel> dataList)
        {
            if (dataList == null || dataList.Count == 0)
                return;

            try
            {
                // 创建数据库连接
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    // 打开连接
                    connection.Open();
                    // 开始事务
                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        // 插入数据
                        string insertData = @"
                        INSERT INTO data (time, device, address, value, type)
                        VALUES (@time, @device, @address, @value, @type);
                        ";

                        // 执行SQL语句
                        using (SqlCommand command = new SqlCommand(insertData, connection, transaction))
                        {
                            // 准备参数
                            SqlParameter timeParam = command.Parameters.Add("@time", SqlDbType.DateTime);
                            SqlParameter deviceParam = command.Parameters.Add("@device", SqlDbType.NVarChar);
                            SqlParameter addressParam = command.Parameters.Add("@address", SqlDbType.Int);
                            SqlParameter valueParam = command.Parameters.Add("@value", SqlDbType.Float);
                            SqlParameter typeParam = command.Parameters.Add("@type", SqlDbType.NVarChar);

                            // 批量执行
                            foreach (var data in dataList)
                            {
                                timeParam.Value = data.Time;
                                deviceParam.Value = data.Device;
                                addressParam.Value = data.Address;
                                valueParam.Value = data.Value;
                                typeParam.Value = data.Type;
                                command.ExecuteNonQuery();
                            }
                        }

                        // 提交事务
                        transaction.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                // 记录异常
                LogManager.Error(ex, "批量保存数据失败");
            }
        }

        /// <summary>
        /// 保存报警到数据库
        /// </summary>
        /// <param name="alarm">报警模型</param>
        public void SaveAlarm(AlarmModel alarm)
        {
            try
            {
                // 创建数据库连接
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    // 打开连接
                    connection.Open();

                    // 插入报警
                    string insertAlarm = @"
                    INSERT INTO alarms (time, device, address, value, message, status)
                    VALUES (@time, @device, @address, @value, @message, @status);
                    ";

                    // 执行SQL语句
                    using (SqlCommand command = new SqlCommand(insertAlarm, connection))
                    {
                        // 添加参数
                        command.Parameters.AddWithValue("@time", alarm.Time);
                        command.Parameters.AddWithValue("@device", alarm.Device);
                        command.Parameters.AddWithValue("@address", alarm.Address);
                        command.Parameters.AddWithValue("@value", alarm.Value);
                        command.Parameters.AddWithValue("@message", alarm.Message);
                        command.Parameters.AddWithValue("@status", alarm.Status);
                        // 执行命令
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                // 记录异常
                LogManager.Error(ex, "保存报警失败");
            }
        }

        /// <summary>
        /// 批量保存报警到数据库
        /// </summary>
        /// <param name="alarmList">报警模型列表</param>
        public void BatchSaveAlarm(List<AlarmModel> alarmList)
        {
            if (alarmList == null || alarmList.Count == 0)
                return;

            try
            {
                // 创建数据库连接
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    // 打开连接
                    connection.Open();
                    // 开始事务
                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        // 插入报警
                        string insertAlarm = @"
                        INSERT INTO alarms (time, device, address, value, message, status)
                        VALUES (@time, @device, @address, @value, @message, @status);
                        ";

                        // 执行SQL语句
                        using (SqlCommand command = new SqlCommand(insertAlarm, connection, transaction))
                        {
                            // 准备参数
                            SqlParameter timeParam = command.Parameters.Add("@time", SqlDbType.DateTime);
                            SqlParameter deviceParam = command.Parameters.Add("@device", SqlDbType.NVarChar);
                            SqlParameter addressParam = command.Parameters.Add("@address", SqlDbType.Int);
                            SqlParameter valueParam = command.Parameters.Add("@value", SqlDbType.Float);
                            SqlParameter messageParam = command.Parameters.Add("@message", SqlDbType.NVarChar);
                            SqlParameter statusParam = command.Parameters.Add("@status", SqlDbType.NVarChar);

                            // 批量执行
                            foreach (var alarm in alarmList)
                            {
                                timeParam.Value = alarm.Time;
                                deviceParam.Value = alarm.Device;
                                addressParam.Value = alarm.Address;
                                valueParam.Value = alarm.Value;
                                messageParam.Value = alarm.Message;
                                statusParam.Value = alarm.Status;
                                command.ExecuteNonQuery();
                            }
                        }

                        // 提交事务
                        transaction.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                // 记录异常
                LogManager.Error(ex, "批量保存报警失败");
            }
        }

        /// <summary>
        /// 获取历史数据
        /// </summary>
        /// <param name="limit">返回记录数</param>
        /// <returns>历史数据表格</returns>
        public DataTable GetHistoricalData(int limit = 100)
        {
            // 创建数据表格
            DataTable dataTable = new DataTable();

            try
            {
                // 创建数据库连接
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    // 打开连接
                    connection.Open();

                    // 查询数据
                    string query = "SELECT * FROM data ORDER BY time DESC OFFSET 0 ROWS FETCH NEXT @limit ROWS ONLY";

                    // 执行SQL语句
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // 添加参数
                        command.Parameters.AddWithValue("@limit", limit);
                        
                        // 创建数据适配器
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            // 填充数据表格
                            adapter.Fill(dataTable);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // 记录异常
                LogManager.Error(ex, "获取历史数据失败");
            }

            // 返回数据表格
            return dataTable;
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
            // 创建数据表格
            DataTable dataTable = new DataTable();

            try
            {
                // 创建数据库连接
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    // 打开连接
                    connection.Open();

                    // 查询数据
                    string query = "SELECT * FROM data WHERE device = @device AND time BETWEEN @startTime AND @endTime ORDER BY time DESC";

                    // 执行SQL语句
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // 添加参数
                        command.Parameters.AddWithValue("@device", device);
                        command.Parameters.AddWithValue("@startTime", startTime);
                        command.Parameters.AddWithValue("@endTime", endTime);
                        
                        // 创建数据适配器
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            // 填充数据表格
                            adapter.Fill(dataTable);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // 记录异常
                LogManager.Error(ex, "获取历史数据失败");
            }

            // 返回数据表格
            return dataTable;
        }

        /// <summary>
        /// 获取报警数据
        /// </summary>
        /// <param name="limit">返回记录数</param>
        /// <returns>报警数据表格</returns>
        public DataTable GetAlarms(int limit = 100)
        {
            // 创建数据表格
            DataTable dataTable = new DataTable();

            try
            {
                // 创建数据库连接
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    // 打开连接
                    connection.Open();

                    // 查询数据
                    string query = "SELECT * FROM alarms ORDER BY time DESC OFFSET 0 ROWS FETCH NEXT @limit ROWS ONLY";

                    // 执行SQL语句
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // 添加参数
                        command.Parameters.AddWithValue("@limit", limit);
                        
                        // 创建数据适配器
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            // 填充数据表格
                            adapter.Fill(dataTable);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // 记录异常
                LogManager.Error(ex, "获取报警数据失败");
            }

            // 返回数据表格
            return dataTable;
        }

        /// <summary>
        /// 获取数据库中所有设备名称列表
        /// </summary>
        public DataTable GetDeviceList()
        {
            DataTable dataTable = new DataTable();
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    string query = "SELECT DISTINCT device FROM data ORDER BY device";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        adapter.Fill(dataTable);
                }
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, "获取设备列表失败");
            }
            return dataTable;
        }

        /// <summary>
        /// 获取地址列表，支持按设备筛选
        /// </summary>
        public DataTable GetAddressList(string device = null)
        {
            DataTable dataTable = new DataTable();
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    string query = string.IsNullOrEmpty(device)
                        ? "SELECT DISTINCT address FROM data ORDER BY CAST(address AS INT)"
                        : "SELECT DISTINCT address FROM data WHERE device = @device ORDER BY CAST(address AS INT)";
                    
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        if (!string.IsNullOrEmpty(device))
                            command.Parameters.AddWithValue("@device", device);
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                            adapter.Fill(dataTable);
                    }
                }
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, "获取地址列表失败");
            }
            return dataTable;
        }

        /// <summary>
        /// 获取最新数据，支持按设备筛选
        /// </summary>
        public DataTable GetLatestData(int count = 1, string device = null, string address = null)
        {
            DataTable dataTable = new DataTable();
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM data";
                    List<string> conditions = new List<string>();
                    
                    if (!string.IsNullOrEmpty(device))
                        conditions.Add("device = @device");
                    if (!string.IsNullOrEmpty(address))
                        conditions.Add("address = @address");
                    
                    if (conditions.Count > 0)
                        query += " WHERE " + string.Join(" AND ", conditions);
                    
                    query += " ORDER BY time DESC OFFSET 0 ROWS FETCH NEXT @count ROWS ONLY";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@count", count);
                        if (!string.IsNullOrEmpty(device))
                            command.Parameters.AddWithValue("@device", device);
                        if (!string.IsNullOrEmpty(address))
                            command.Parameters.AddWithValue("@address", address);
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                            adapter.Fill(dataTable);
                    }
                }
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, "获取最新数据失败");
            }
            return dataTable;
        }

        /// <summary>
        /// 根据时间范围获取历史数据，支持按设备筛选
        /// </summary>
        public DataTable GetHistoricalDataByTime(DateTime startTime, DateTime endTime, string device = null, string address = null)
        {
            DataTable dataTable = new DataTable();
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM data WHERE time BETWEEN @startTime AND @endTime";
                    List<string> conditions = new List<string>();
                    
                    if (!string.IsNullOrEmpty(device))
                        conditions.Add("device = @device");
                    if (!string.IsNullOrEmpty(address))
                        conditions.Add("address = @address");
                    
                    if (conditions.Count > 0)
                        query += " AND " + string.Join(" AND ", conditions);
                    
                    query += " ORDER BY time";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@startTime", startTime);
                        command.Parameters.AddWithValue("@endTime", endTime);
                        if (!string.IsNullOrEmpty(device))
                            command.Parameters.AddWithValue("@device", device);
                        if (!string.IsNullOrEmpty(address))
                            command.Parameters.AddWithValue("@address", address);
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                            adapter.Fill(dataTable);
                    }
                }
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, "获取历史数据失败");
            }
            return dataTable;
        }

        /// <summary>
        /// 保存点位配置
        /// </summary>
        /// <param name="config">点位配置模型</param>
        public void SavePointConfig(PointConfigModel config)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();

                    string insertConfig = @"
                    INSERT INTO point_config (device, address, var_name, type, unit, alarm_upper_limit, alarm_lower_limit, description)
                    VALUES (@device, @address, @var_name, @type, @unit, @alarm_upper_limit, @alarm_lower_limit, @description);
                    ";

                    using (SqlCommand command = new SqlCommand(insertConfig, connection))
                    {
                        command.Parameters.AddWithValue("@device", config.Device);
                        command.Parameters.AddWithValue("@address", config.Address);
                        command.Parameters.AddWithValue("@var_name", config.VarName);
                        command.Parameters.AddWithValue("@type", config.Type);
                        command.Parameters.AddWithValue("@unit", config.Unit);
                        command.Parameters.AddWithValue("@alarm_upper_limit", config.AlarmUpperLimit.HasValue ? (object)config.AlarmUpperLimit.Value : DBNull.Value);
                        command.Parameters.AddWithValue("@alarm_lower_limit", config.AlarmLowerLimit.HasValue ? (object)config.AlarmLowerLimit.Value : DBNull.Value);
                        command.Parameters.AddWithValue("@description", config.Description);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, "保存点位配置失败");
            }
        }

        /// <summary>
        /// 更新点位配置
        /// </summary>
        /// <param name="config">点位配置模型</param>
        public void UpdatePointConfig(PointConfigModel config)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();

                    string updateConfig = @"
                    UPDATE point_config
                    SET var_name = @var_name, type = @type, unit = @unit, 
                        alarm_upper_limit = @alarm_upper_limit, alarm_lower_limit = @alarm_lower_limit, 
                        description = @description
                    WHERE device = @device AND address = @address;
                    ";

                    using (SqlCommand command = new SqlCommand(updateConfig, connection))
                    {
                        command.Parameters.AddWithValue("@device", config.Device);
                        command.Parameters.AddWithValue("@address", config.Address);
                        command.Parameters.AddWithValue("@var_name", config.VarName);
                        command.Parameters.AddWithValue("@type", config.Type);
                        command.Parameters.AddWithValue("@unit", config.Unit);
                        command.Parameters.AddWithValue("@alarm_upper_limit", config.AlarmUpperLimit.HasValue ? (object)config.AlarmUpperLimit.Value : DBNull.Value);
                        command.Parameters.AddWithValue("@alarm_lower_limit", config.AlarmLowerLimit.HasValue ? (object)config.AlarmLowerLimit.Value : DBNull.Value);
                        command.Parameters.AddWithValue("@description", config.Description);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, "更新点位配置失败");
            }
        }

        /// <summary>
        /// 删除点位配置
        /// </summary>
        /// <param name="device">设备名称</param>
        /// <param name="address">寄存器地址</param>
        public void DeletePointConfig(string device, int address)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();

                    string deleteConfig = @"
                    DELETE FROM point_config
                    WHERE device = @device AND address = @address;
                    ";

                    using (SqlCommand command = new SqlCommand(deleteConfig, connection))
                    {
                        command.Parameters.AddWithValue("@device", device);
                        command.Parameters.AddWithValue("@address", address);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, "删除点位配置失败");
            }
        }

        /// <summary>
        /// 获取点位配置列表
        /// </summary>
        /// <param name="device">设备名称（可选）</param>
        /// <returns>点位配置表格</returns>
        public DataTable GetPointConfigs(string device = null)
        {
            DataTable dataTable = new DataTable();
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    string query = string.IsNullOrEmpty(device)
                        ? "SELECT * FROM point_config ORDER BY device, address"
                        : "SELECT * FROM point_config WHERE device = @device ORDER BY address";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        if (!string.IsNullOrEmpty(device))
                            command.Parameters.AddWithValue("@device", device);
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                            adapter.Fill(dataTable);
                    }
                }
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, "获取点位配置失败");
            }
            return dataTable;
        }

        /// <summary>
        /// 根据设备和地址获取点位配置
        /// </summary>
        /// <param name="device">设备名称</param>
        /// <param name="address">寄存器地址</param>
        /// <returns>点位配置模型</returns>
        public PointConfigModel GetPointConfig(string device, int address)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM point_config WHERE device = @device AND address = @address";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@device", device);
                        command.Parameters.AddWithValue("@address", address);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new PointConfigModel
                                {
                                    Id = reader.GetInt32(0),
                                    Device = reader.GetString(1),
                                    Address = reader.GetInt32(2),
                                    VarName = reader.GetString(3),
                                    Type = reader.IsDBNull(4) ? null : reader.GetString(4),
                                    Unit = reader.IsDBNull(5) ? null : reader.GetString(5),
                                    AlarmUpperLimit = reader.IsDBNull(6) ? (double?)null : reader.GetDouble(6),
                                    AlarmLowerLimit = reader.IsDBNull(7) ? (double?)null : reader.GetDouble(7),
                                    Description = reader.IsDBNull(8) ? null : reader.GetString(8)
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, "获取点位配置失败");
            }
            return null;
        }
    }
}
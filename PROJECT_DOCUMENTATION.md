# ModbusMaster 工业控制系统 - 详细技术文档

## 📋 目录

1. [项目概述](#项目概述)
2. [技术栈详解](#技术栈详解)
3. [项目架构](#项目架构)
4. [模块详细说明](#模块详细说明)
5. [文件功能说明](#文件功能说明)
6. [模块间关系](#模块间关系)
7. [未使用模块说明](#未使用模块说明)
8. [系统流程](#系统流程)
9. [数据库设计](#数据库设计)
10. [配置说明](#配置说明)

---

## 项目概述

ModbusMaster是一个功能完整的工业控制系统上位机软件，主要用于与Modbus设备和PLC进行通信，实现数据采集、监控、报警和管理功能。该系统适用于工业自动化领域，可作为SCADA系统的客户端软件使用。

### 核心功能

- **多协议支持**：Modbus RTU、Modbus TCP、S7 PLC
- **实时数据采集**：支持定时采集、批量采集
- **数据可视化**：实时曲线、历史趋势、多测点对比
- **报警管理**：基于阈值的报警、报警记录、报警通知
- **点位配置**：可视化配置、数据库持久化
- **用户管理**：角色权限、登录认证
- **MES集成**：支持与企业MES系统对接
- **API接口**：RESTful API供第三方集成

---

## 技术栈详解

### 1. 核心技术框架

| 技术/库 | 版本 | 用途 | 详细说明 |
|---------|------|------|----------|
| **.NET** | 9.0 | 核心运行环境 | 使用.NET 9.0-windows目标框架，支持Windows Forms桌面应用 |
| **Windows Forms** | - | 桌面应用界面 | 传统的Windows桌面应用程序UI框架 |
| **C# 12.0** | - | 编程语言 | 使用最新的C#语言特性 |

### 2. 通信协议库

| 技术/库 | 版本 | 用途 | 详细说明 |
|---------|------|------|----------|
| **NModbus** | 3.0.81 | Modbus通信协议实现 | 开源Modbus协议库，支持RTU和TCP模式 |
| **S7netplus** | 0.20.0 | S7 PLC通信 | 西门子S7系列PLC通信库，支持S7-200/300/400/1200/1500 |
| **System.IO.Ports** | 10.0.5 | 串口通信 | .NET内置串口通信库 |

### 3. 数据访问与存储

| 技术/库 | 版本 | 用途 | 详细说明 |
|---------|------|------|----------|
| **System.Data.SqlClient** | 4.9.1 | SQL Server数据库访问 | 使用SQL Server作为数据存储（注意：项目配置使用SQLite，但代码中使用的是SqlClient） |
| **Dapper** | 2.1.72 | ORM框架 | 轻量级ORM，用于简化数据库操作 |

### 4. 数据可视化

| 技术/库 | 版本 | 用途 | 详细说明 |
|---------|------|------|----------|
| **LiveCharts.WinForms** | 0.9.7.1 | 数据可视化图表 | 实时数据曲线、历史趋势图表 |
| **System.Windows.Forms.DataVisualization** | 1.0.0 | 图表控件 | .NET内置图表控件 |
| **ZedGraph** | 5.2.1 | 图表库 | 备用图表库 |

### 5. 日志与序列化

| 技术/库 | 版本 | 用途 | 详细说明 |
|---------|------|------|----------|
| **Serilog** | 4.3.1 | 日志记录 | 结构化日志库，支持多种输出目标 |
| **Serilog.Sinks.Console** | 6.1.1 | 控制台日志输出 | Serilog的控制台输出插件 |
| **Serilog.Sinks.File** | 7.0.0 | 文件日志输出 | Serilog的文件输出插件 |
| **Newtonsoft.Json** | 13.0.3 | JSON序列化 | 高性能JSON序列化库 |

### 6. Web API

| 技术/库 | 版本 | 用途 | 详细说明 |
|---------|------|------|----------|
| **Microsoft.AspNetCore** | 2.3.9 | Web服务器 | ASP.NET Core基础框架 |
| **Microsoft.AspNetCore.Mvc** | 2.2.0 | MVC框架 | RESTful API开发 |
| **Microsoft.AspNetCore.Hosting** | 2.3.0 | 主机服务 | Web服务器托管 |
| **Microsoft.AspNetCore.Server.HttpSys** | 2.3.9 | HTTP服务器 | 使用HttpSys作为HTTP服务器 |

### 7. 其他工具库

| 技术/库 | 版本 | 用途 | 详细说明 |
|---------|------|------|----------|
| **NPOI** | 2.7.2 | Excel操作 | 读写Excel文件，用于数据导出 |
| **Microsoft.VisualBasic** | 10.3.0 | VB交互 | 提供InputBox等VB交互功能 |

---

## 项目架构

### 1. 分层架构

```
┌─────────────────────────────────────────────────────────────┐
│                        表现层 (UI)                           │
│  ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌──────────┐       │
│  │LoginForm │ │MainForm  │ │ Form1    │ │ Form2    │ ...   │
│  └──────────┘ └──────────┘ └──────────┘ └──────────┘       │
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│                      业务逻辑层 (BLL)                        │
│  ┌──────────────┐ ┌──────────────┐ ┌──────────────┐        │
│  │BusinessLogic │ │DeviceManager │ │AlarmManager  │        │
│  └──────────────┘ └──────────────┘ └──────────────┘        │
│  ┌──────────────┐ ┌──────────────┐ ┌──────────────┐        │
│  │Communication │ │RealTimeThread│ │Heartbeat     │        │
│  │QueueManager  │ │Manager       │ │Manager       │        │
│  └──────────────┘ └──────────────┘ └──────────────┘        │
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│                      数据访问层 (DAL)                        │
│  ┌──────────────────────────────────────────────────┐      │
│  │              DataAccess.cs                        │      │
│  │  - 数据库连接管理                                 │      │
│  │  - CRUD操作                                      │      │
│  │  - 批量数据处理                                  │      │
│  └──────────────────────────────────────────────────┘      │
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│                        数据层                               │
│  ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌──────────┐       │
│  │  data    │ │point_    │ │  users   │ │ alarms   │       │
│  │  表      │ │config表  │ │  表      │ │  表      │       │
│  └──────────┘ └──────────┘ └──────────┘ └──────────┘       │
└─────────────────────────────────────────────────────────────┘
```

### 2. 模块依赖关系

```
Program.cs (入口)
    │
    ├── GlobalExceptionHandler (全局异常处理)
    │
    ├── SharedManager (共享管理器)
    │       ├── DeviceManager (设备管理)
    │       ├── HeartbeatManager (心跳检测)
    │       ├── RealTimeThreadManager (实时线程)
    │       ├── CommunicationQueueManager (通信队列)
    │       ├── CommunicationQualityManager (通信质量)
    │       ├── DataProcessingManager (数据处理)
    │       └── MESIntegrationManager (MES集成)
    │
    └── LoginForm (登录界面)
            │
            └── MainForm (主界面)
                    │
                    ├── Form1 (Modbus调试)
                    ├── Form2 (PLC通信)
                    ├── Form3 (数据曲线)
                    ├── AlarmManagementForm (报警管理)
                    ├── PointConfigForm (点位配置)
                    ├── UserManagementForm (用户管理)
                    └── ConfigurationForm (系统配置)
```

---

## 模块详细说明

### 1. 表现层 (UI Layer)

#### 1.1 LoginForm.cs - 登录界面
**功能**：用户登录认证界面
**主要组件**：
- 用户名输入框
- 密码输入框
- 登录按钮
- 错误提示标签

**核心逻辑**：
```csharp
// 验证用户名密码
// 根据角色设置权限
// 记录登录日志
// 跳转到主界面
```

#### 1.2 MainForm.cs - 主界面
**功能**：系统主入口，导航到各个功能模块
**主要组件**：
- 欢迎标签（显示当前用户）
- 功能按钮（Modbus主站、PLC通信、数据曲线等）
- 退出/注销按钮

**核心逻辑**：
```csharp
// 根据用户角色设置按钮权限
// 打开各功能模块窗口
// 处理注销和退出
```

#### 1.3 Form1.cs - Modbus主站调试工具
**功能**：Modbus设备通信调试
**主要组件**：
- 串口配置区域（COM口、波特率、数据位、校验位、停止位）
- TCP配置区域（IP地址、端口）
- 连接控制按钮
- 数据读取/写入按钮
- 数据表格显示

**核心逻辑**：
```csharp
// 初始化串口和TCP连接
// 读取保持寄存器、输入寄存器、线圈
// 写入单个/多个寄存器
// 批量数据采集和存储
// 定时自动刷新
```

#### 1.4 Form2.cs - PLC通信工具
**功能**：西门子S7 PLC通信
**主要组件**：
- PLC类型选择
- IP地址和机架/槽位配置
- 读写按钮
- 数据展示区

**核心逻辑**：
```csharp
// 连接S7 PLC
// 读取DB块、M区、Q区数据
// 写入数据到PLC
```

#### 1.5 Form3.cs - 数据曲线与报表
**功能**：数据可视化和历史查询
**主要组件**：
- 实时数据图表
- 历史数据图表
- 设备/地址筛选
- 地址复选框列表
- 时间范围选择
- 导出按钮（Excel、图片）

**核心逻辑**：
```csharp
// 定时刷新实时数据
// 多曲线显示（不同颜色）
// 历史数据查询
// 数据导出功能
```

#### 1.6 AlarmManagementForm.cs - 报警管理
**功能**：报警记录查看和处理
**主要组件**：
- 报警列表
- 筛选条件
- 处理按钮

**核心逻辑**：
```csharp
// 加载报警记录
// 筛选和排序
// 标记报警状态
```

#### 1.7 PointConfigForm.cs - 点位配置
**功能**：配置地址和变量名的对应关系
**主要组件**：
- 设备选择
- 地址输入
- 变量名输入
- 报警阈值设置
- 保存/更新/删除按钮

**核心逻辑**：
```csharp
// 加载现有配置
// 添加新配置
// 修改配置
// 删除配置
// 保存到数据库
```

#### 1.8 UserManagementForm.cs - 用户管理
**功能**：管理系统用户
**主要组件**：
- 用户列表
- 添加/编辑/删除按钮
- 权限设置

**核心逻辑**：
```csharp
// 加载用户列表
// 添加新用户（密码加密）
// 修改用户信息
// 删除用户
```

#### 1.9 ConfigurationForm.cs - 系统配置
**功能**：配置系统参数
**主要组件**：
- 通信参数设置
- 采集间隔设置
- 数据库连接设置

**核心逻辑**：
```csharp
// 加载当前配置
// 保存配置到文件/数据库
```

---

### 2. 业务逻辑层 (BLL)

#### 2.1 BusinessLogic.cs - 核心业务逻辑
**功能**：连接UI层和DAL层，处理业务逻辑
**主要方法**：
```csharp
// 数据保存（立即保存）
public void SaveData(string device, int address, double value, string type)

// 批量保存数据
public void SaveDataBatch(List<DataModel> dataList)

// 保存报警
public void SaveAlarm(string device, int address, double value, string message, string status)

// 获取历史数据
public DataTable GetHistoricalData(int limit = 100)

// 数据滤波
public double[] FilterData(double[] values, int windowSize = 5)

// 数据解析（32位浮点数、整数）
public float ParseFloat(ushort highWord, ushort lowWord)
public int ParseInt32(ushort highWord, ushort lowWord)
```

**依赖关系**：
- 依赖：DataAccess、AlarmManager、DataProcessingManager
- 被依赖：Form1、Form2、Form3

#### 2.2 DeviceManager.cs - 设备管理器
**功能**：统一管理多个设备的连接和通信
**主要功能**：
- 支持Modbus RTU设备管理
- 支持Modbus TCP设备管理
- 支持S7 PLC设备管理
- 设备连接和断开
- 批量读写操作

**核心数据结构**：
```csharp
private List<DeviceConfigModel> _devices;                    // 设备列表
private Dictionary<string, IModbusMaster> _modbusRtuDevices; // Modbus RTU连接
private Dictionary<string, IModbusMaster> _modbusTcpDevices; // Modbus TCP连接
private Dictionary<string, Plc> _s7Devices;                  // S7 PLC连接
```

**主要方法**：
```csharp
// 添加设备
public void AddDevice(DeviceConfigModel device)

// 注册设备连接
public void RegisterModbusRtuMaster(string deviceName, IModbusMaster master)
public void RegisterModbusTcpMaster(string deviceName, IModbusMaster master)
public void RegisterS7Plc(string deviceName, Plc plc)

// 连接设备
public async Task ConnectDeviceAsync(DeviceConfigModel device)
public async Task ConnectAllDevicesAsync()

// 断开设备
public void DisconnectAllDevices()

// 批量读写
public async Task<ushort[]> BatchReadModbusAsync(...)
public async Task BatchWriteModbusAsync(...)
public async Task<object> ReadS7Async(string deviceName, string address)
public async Task WriteS7Async(string deviceName, string address, object value)
```

**依赖关系**：
- 依赖：DeviceConfigModel、NModbus、S7.Net
- 被依赖：SharedManager、Form1、Form2

#### 2.3 AlarmManager.cs - 报警管理器
**功能**：管理报警检测和记录
**主要方法**：
```csharp
// 检查是否需要报警（使用点位配置的阈值）
public void CheckAlarm(string device, int address, double value)

// 显示报警弹窗
private void ShowAlarmPopup(string message)

// 保存报警记录
private void SaveAlarmRecord(string device, int address, double value, string message)
```

**依赖关系**：
- 依赖：DataAccess、PointConfigModel
- 被依赖：BusinessLogic

#### 2.4 CommunicationQueueManager.cs - 通信队列管理器
**功能**：管理通信任务的优先级队列和流量控制
**核心特性**：
- 四级优先级：Low、Normal、High、Critical
- 最大并发数控制（默认3个）
- 流量控制（默认每秒10个任务）
- 独立处理线程

**核心数据结构**：
```csharp
private SortedDictionary<TaskPriority, Queue<QueueTask>> _taskQueues; // 优先级队列
private Thread _processThread;                                         // 处理线程
private int _maxConcurrentTasks;                                       // 最大并发数
private int _maxTasksPerSecond;                                        // 最大任务数/秒
```

**主要方法**：
```csharp
// 添加任务到队列
public void AddTask(CommunicationTask task, TaskPriority priority, string description)

// 启动/停止处理
public void Start()
public void Stop()

// 获取队列状态
public int GetQueueLength(TaskPriority priority)
public int GetTotalTaskCount()
```

**依赖关系**：
- 被依赖：SharedManager、Form1

#### 2.5 RealTimeThreadManager.cs - 实时线程管理器
**功能**：管理实时线程，提供优先级和调度策略
**核心特性**：
- 四级优先级：Low、Normal、High、Critical
- 多线程并行处理（默认4个线程）
- 最高线程优先级（ThreadPriority.Highest）

**核心数据结构**：
```csharp
private Dictionary<ThreadPriority, Queue<Action>> _taskQueues; // 任务队列
private Thread[] _threads;                                      // 线程数组
private CancellationTokenSource _cancellationTokenSource;      // 取消令牌
```

**主要方法**：
```csharp
// 添加任务
public void AddTask(Action task, ThreadPriority priority)
public void ExecuteHighPriorityTask(Action task)
public void ExecuteCriticalTask(Action task)

// 获取队列状态
public int GetQueueLength(ThreadPriority priority)
public int GetTotalTaskCount()

// 停止线程
public void Stop()
```

**依赖关系**：
- 被依赖：SharedManager

#### 2.6 HeartbeatManager.cs - 心跳检测管理器
**功能**：检测设备连接状态，实现断线重连
**核心特性**：
- 定时心跳检测（可配置间隔）
- 自动重连机制
- 连接状态通知

**主要方法**：
```csharp
// 启动心跳检测
public void StartHeartbeat()

// 停止心跳检测
public void StopHeartbeat()

// 添加设备到心跳检测
public void AddDevice(DeviceConfigModel device)

// 检查设备连接状态
private async Task CheckDeviceConnection(DeviceConfigModel device)
```

**依赖关系**：
- 依赖：DeviceManager
- 被依赖：SharedManager

#### 2.7 CommunicationQualityManager.cs - 通信质量管理器
**功能**：监控通信质量，统计成功率、响应时间等指标
**核心特性**：
- 通信成功率统计
- 响应时间监控
- CRC校验
- 质量报告生成

**主要方法**：
```csharp
// 记录通信结果
public void RecordCommunicationResult(string device, bool success, int responseTimeMs)

// 获取通信质量统计
public CommunicationQualityStats GetQualityStats(string device)

// 生成质量报告
public string GenerateQualityReport()

// CRC校验
public bool ValidateCRC(byte[] data, ushort expectedCRC)
```

**依赖关系**：
- 被依赖：SharedManager

#### 2.8 DataProcessingManager.cs - 数据处理管理器
**功能**：数据预处理、缓存、滤波
**核心特性**：
- 数据预处理（NaN/Infinity检查、范围校验）
- 内存缓存
- 数据滤波（中值滤波、移动平均）

**主要方法**：
```csharp
// 预处理数据
public DataModel PreprocessData(DataModel data)
public List<DataModel> PreprocessDataBatch(List<DataModel> dataList)

// 添加到缓存
public void AddDataToCache(DataModel data)

// 数据滤波
public double ApplyMedianFilter(double[] values)
public double ApplyMovingAverageFilter(double[] values, int windowSize)

// 清空缓存
public void ClearCache()
```

**依赖关系**：
- 被依赖：SharedManager、BusinessLogic

#### 2.9 MESIntegrationManager.cs - MES系统集成管理器
**功能**：与MES系统进行数据交换
**核心特性**：
- HTTP REST API通信
- 数据发送到MES
- 生产计划获取
- 生产状态报告
- 自动重试机制

**主要方法**：
```csharp
// 发送数据到MES
public async Task<bool> SendDataToMES(MESData data)

// 批量发送数据
public async Task<bool> SendBatchDataToMES(List<MESData> dataList)

// 获取生产计划
public async Task<dynamic> GetProductionPlan()

// 报告生产状态
public async Task<bool> ReportProductionStatus(string device, string status, string batchId)

// 检查MES连接
public async Task<bool> CheckMESConnection()
```

**依赖关系**：
- 依赖：HttpClient、Newtonsoft.Json
- 被依赖：SharedManager

#### 2.10 GlobalExceptionHandler.cs - 全局异常处理器
**功能**：捕获和处理应用程序中的所有未处理异常
**核心特性**：
- 应用程序域异常捕获
- UI线程异常捕获
- 任务并行库异常捕获
- 异常恢复机制

**主要方法**：
```csharp
// 初始化全局异常处理
public static void Initialize()

// 处理异常
public static void HandleException(Exception ex, string context)

// 安全执行操作
public static void SafeExecute(Action action, string context)
public static T SafeExecute<T>(Func<T> func, T defaultValue, string context)
```

**依赖关系**：
- 被依赖：Program.cs

#### 2.11 SharedManager.cs - 共享管理器
**功能**：统一管理所有BLL层管理器的单例实例
**核心特性**：
- 单例模式管理
- 统一初始化
- 统一清理

**管理的实例**：
```csharp
private static DeviceManager _deviceManager;
private static HeartbeatManager _heartbeatManager;
private static RealTimeThreadManager _realTimeThreadManager;
private static CommunicationQueueManager _communicationQueueManager;
private static CommunicationQualityManager _communicationQualityManager;
private static DataProcessingManager _dataProcessingManager;
private static MESIntegrationManager _mesIntegrationManager;
```

**主要方法**：
```csharp
// 获取各管理器实例
public static DeviceManager GetDeviceManager()
public static HeartbeatManager GetHeartbeatManager()
public static RealTimeThreadManager GetRealTimeThreadManager()
public static CommunicationQueueManager GetCommunicationQueueManager()
public static CommunicationQualityManager GetCommunicationQualityManager()
public static DataProcessingManager GetDataProcessingManager()
public static MESIntegrationManager GetMESIntegrationManager(string mesApiUrl, string authToken)

// 初始化和清理
public static void Initialize()
public static void Cleanup()
```

**依赖关系**：
- 依赖：所有BLL层管理器
- 被依赖：Program.cs、Form1、Form2

---

### 3. 数据访问层 (DAL)

#### 3.1 DataAccess.cs - 数据访问类
**功能**：数据库连接和操作
**核心功能**：
- 数据库初始化和表创建
- 数据CRUD操作
- 批量数据处理
- 点位配置管理

**数据库表**：
```sql
-- 数据表
CREATE TABLE data (
    id INT IDENTITY(1,1) PRIMARY KEY,
    time DATETIME,
    device NVARCHAR(100),
    address INT,
    value FLOAT,
    type NVARCHAR(50)
);

-- 报警表
CREATE TABLE alarms (
    id INT IDENTITY(1,1) PRIMARY KEY,
    time DATETIME,
    device NVARCHAR(100),
    address INT,
    value FLOAT,
    message NVARCHAR(500),
    status NVARCHAR(50)
);

-- 点位配置表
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
);
```

**主要方法**：
```csharp
// 数据操作
public void SaveData(DataModel data)
public void BatchSaveData(List<DataModel> dataList)
public DataTable GetHistoricalData(int limit = 100)
public DataTable GetHistoricalDataByTime(DateTime startTime, DateTime endTime, string device = null)
public DataTable GetLatestData(int count = 1, string device = null)

// 报警操作
public void SaveAlarm(AlarmModel alarm)
public DataTable GetAlarms(int limit = 100)

// 点位配置操作
public void SavePointConfig(PointConfigModel config)
public void UpdatePointConfig(PointConfigModel config)
public void DeletePointConfig(string device, int address)
public PointConfigModel GetPointConfig(string device, int address)
public DataTable GetPointConfigs(string device = null)

// 设备/地址列表
public DataTable GetDeviceList()
public DataTable GetAddressList(string device = null)
```

**依赖关系**：
- 依赖：System.Data.SqlClient、DataModel、AlarmModel、PointConfigModel
- 被依赖：BusinessLogic、AlarmManager、各Form类

---

### 4. 数据模型层 (Models)

#### 4.1 DataModel.cs - 数据模型
**功能**：定义数据实体
```csharp
public class DataModel
{
    public int Id { get; set; }
    public DateTime Time { get; set; }
    public string Device { get; set; }
    public int Address { get; set; }
    public double Value { get; set; }
    public string Type { get; set; }
}
```

#### 4.2 AlarmModel.cs - 报警模型
**功能**：定义报警实体
```csharp
public class AlarmModel
{
    public int Id { get; set; }
    public DateTime Time { get; set; }
    public string Device { get; set; }
    public int Address { get; set; }
    public double Value { get; set; }
    public string Message { get; set; }
    public string Status { get; set; }
}
```

#### 4.3 PointConfigModel.cs - 点位配置模型
**功能**：定义点位配置实体
```csharp
public class PointConfigModel
{
    public int Id { get; set; }
    public string Device { get; set; }
    public int Address { get; set; }
    public string VarName { get; set; }
    public string Type { get; set; }
    public string Unit { get; set; }
    public double? AlarmUpperLimit { get; set; }
    public double? AlarmLowerLimit { get; set; }
    public string Description { get; set; }
}
```

#### 4.4 DeviceConfigModel.cs - 设备配置模型
**功能**：定义设备配置实体
```csharp
public class DeviceConfigModel
{
    public string Name { get; set; }
    public string Type { get; set; }  // Modbus RTU / Modbus TCP / S7 PLC
    public bool Enabled { get; set; }
    public string ConnectionParams { get; set; }
}
```

#### 4.5 UserModel.cs - 用户模型
**功能**：定义用户实体
```csharp
public class UserModel
{
    public string Username { get; set; }
    public string PasswordHash { get; set; }
    public string Salt { get; set; }
    public string Role { get; set; }  // 管理员 / 普通用户
}
```

---

### 5. 工具类层 (Utils)

#### 5.1 ConfigManager.cs - 配置管理器
**功能**：管理系统配置
**主要方法**：
```csharp
// 获取连接字符串
public static string GetConnectionString()

// 获取刷新间隔
public static int GetRefreshInterval()

// 获取报警阈值（已废弃，使用点位配置）
public static double AlarmThreshold { get; set; }
```

#### 5.2 CurrentUserManager.cs - 当前用户管理器
**功能**：管理当前登录用户
**主要方法**：
```csharp
public static void SetCurrentUser(UserModel user)
public static void ClearCurrentUser()
public static string GetCurrentUsername()
public static bool IsLoggedIn()
```

#### 5.3 EncryptionHelper.cs - 加密辅助类
**功能**：密码加密和验证
**主要方法**：
```csharp
public static string HashPassword(string password, out string salt)
public static bool VerifyPassword(string password, string hash, string salt)
```

#### 5.4 LogManager.cs - 日志管理器
**功能**：日志记录
**主要方法**：
```csharp
public static void Initialize()
public static void Information(string message)
public static void Warning(string message)
public static void Error(Exception ex, string message)
public static void Critical(Exception ex, string message)
public static void Close()
```

---

### 6. API层 (Controllers)

#### 6.1 ApiController.cs - API控制器
**功能**：提供RESTful API接口
**主要接口**：
```csharp
// 获取实时数据
[HttpGet("api/data/realtime")]
public IActionResult GetRealtimeData()

// 获取历史数据
[HttpGet("api/data/history")]
public IActionResult GetHistoricalData(DateTime start, DateTime end)

// 获取设备列表
[HttpGet("api/devices")]
public IActionResult GetDevices()

// 获取报警记录
[HttpGet("api/alarms")]
public IActionResult GetAlarms()

// 发送控制命令
[HttpPost("api/control")]
public IActionResult SendControlCommand([FromBody] ControlCommand command)
```

---

## 未使用模块说明

以下模块在项目中存在但**未被实际使用**：

### 1. 已删除的模块（重复或未使用）

| 模块名称 | 删除原因 | 替代方案 |
|---------|---------|---------|
| **PriorityQueueManager** | 与CommunicationQueueManager功能重复 | 使用CommunicationQueueManager |
| **OptimizedCacheManager** | 与DataProcessingManager功能重复 | 使用DataProcessingManager |
| **DataStorageManager** | 未被使用，BusinessLogic直接写库 | BusinessLogic.SaveDataImmediately |
| **DynamicCollectionManager** | 未被使用 | 未替代 |
| **DataIntegrityManager** | 功能被DataProcessingManager覆盖 | DataProcessingManager.PreprocessData |
| **DataCompressionManager** | 未被使用 | 未替代 |
| **DatabaseManager** | 与DataAccess功能重复 | 使用DataAccess |

### 2. 存在但使用不足的模块

| 模块名称 | 当前使用情况 | 建议使用场景 |
|---------|-------------|-------------|
| **MESIntegrationManager** | 仅在SharedManager中初始化，未在业务中使用 | 在数据采集后自动同步到MES系统 |
| **CommunicationQualityManager** | 已创建但未在通信流程中调用 | 在每次通信后记录质量指标 |
| **RealTimeThreadManager** | 已创建但未在关键业务中使用 | 将数据采集任务放入实时线程 |
| **ApiController** | 已创建但未启动Web服务器 | 启动Web API服务供第三方调用 |

---

## 系统流程

### 1. 应用程序启动流程

```
Program.Main()
    │
    ├── LogManager.Initialize()              # 初始化日志系统
    │
    ├── GlobalExceptionHandler.Initialize()  # 注册全局异常处理
    │
    ├── SharedManager.Initialize()           # 初始化所有管理器
    │       ├── DeviceManager
    │       ├── HeartbeatManager
    │       ├── RealTimeThreadManager
    │       ├── CommunicationQueueManager
    │       ├── CommunicationQualityManager
    │       └── DataProcessingManager
    │
    ├── ConfigurationForm.TestConfigSaveStatic()  # 测试配置保存
    │
    ├── Application.EnableVisualStyles()     # 启用视觉样式
    │
    ├── Application.Run(new LoginForm())     # 启动登录界面
    │       │
    │       └── 登录成功
    │               │
    │               └── new MainForm(user)   # 进入主界面
    │                       │
    │                       ├── 打开Modbus调试 (Form1)
    │                       ├── 打开PLC通信 (Form2)
    │                       ├── 打开数据曲线 (Form3)
    │                       ├── 打开报警管理 (AlarmManagementForm)
    │                       ├── 打开点位配置 (PointConfigForm)
    │                       ├── 打开用户管理 (UserManagementForm)
    │                       └── 打开系统配置 (ConfigurationForm)
    │
    └── finally
            │
            ├── SharedManager.Cleanup()      # 清理资源
            └── LogManager.Close()           # 关闭日志
```

### 2. 数据采集流程

```
Form1.RefreshTimer_Elapsed (定时触发)
    │
    ├── 检查连接状态
    │
    ├── CommunicationQueueManager.AddTask()  # 添加通信任务到队列
    │       │
    │       └── ReadHoldingRegistersAsync()  # 执行读取操作
    │               │
    │               ├── _modbusMaster.ReadHoldingRegisters()  # Modbus读取
    │               │
    │               ├── 更新UI显示
    │               │
    │               ├── BusinessLogic.SaveDataBatch()  # 批量保存数据
    │               │       │
    │               │       ├── DataProcessingManager.PreprocessDataBatch()  # 预处理
    │               │       ├── DataAccess.BatchSaveData()  # 批量写入数据库
    │               │       └── AlarmManager.CheckAlarm()  # 检查报警
    │               │
    │               └── 记录操作日志
    │
    └── 等待下次定时触发
```

### 3. 报警处理流程

```
BusinessLogic.SaveData() / SaveDataBatch()
    │
    └── AlarmManager.CheckAlarm(device, address, value)
            │
            ├── DataAccess.GetPointConfig(device, address)  # 获取点位配置
            │
            ├── 比较值与阈值
            │       │
            │       └── 如果超过阈值
            │               │
            │               ├── ShowAlarmPopup()  # 显示报警弹窗
            │               │
            │               ├── DataAccess.SaveAlarm()  # 保存报警记录
            │               │
            │               └── LogManager.Information()  # 记录报警日志
            │
            └── 返回报警状态
```

### 4. 数据可视化流程

```
Form3.RealTimeTimer_Elapsed (定时触发)
    │
    ├── DataAccess.GetLatestData()  # 获取最新数据
    │
    ├── 按地址去重，获取每个地址的最新值
    │
    ├── 更新多曲线数据字典 _multiSeriesDataPoints
    │
    ├── UpdateRealTimeChart()  # 更新图表
    │       │
    │       ├── 清除所有系列
    │       ├── 遍历选中的地址
    │       ├── 为每个地址创建Series（不同颜色）
    │       └── 添加数据点
    │
    └── 更新UI显示
```

---

## 数据库设计

### 1. 数据表 (data)

| 字段名 | 类型 | 说明 | 索引 |
|--------|------|------|------|
| id | INT IDENTITY(1,1) | 主键，自增 | 主键索引 |
| time | DATETIME | 数据时间 | IX_data_time |
| device | NVARCHAR(100) | 设备名称 | IX_data_device |
| address | INT | 寄存器地址 | IX_data_address |
| value | FLOAT | 数据值 | - |
| type | NVARCHAR(50) | 数据类型 | - |

### 2. 报警表 (alarms)

| 字段名 | 类型 | 说明 | 索引 |
|--------|------|------|------|
| id | INT IDENTITY(1,1) | 主键，自增 | 主键索引 |
| time | DATETIME | 报警时间 | IX_alarms_time |
| device | NVARCHAR(100) | 设备名称 | IX_alarms_device |
| address | INT | 寄存器地址 | - |
| value | FLOAT | 报警值 | - |
| message | NVARCHAR(500) | 报警消息 | - |
| status | NVARCHAR(50) | 报警状态 | IX_alarms_status |

### 3. 点位配置表 (point_config)

| 字段名 | 类型 | 说明 | 索引 |
|--------|------|------|------|
| id | INT IDENTITY(1,1) | 主键，自增 | 主键索引 |
| device | NVARCHAR(100) | 设备名称 | IX_point_config_device |
| address | INT | 寄存器地址 | IX_point_config_address |
| var_name | NVARCHAR(100) | 变量名 | - |
| type | NVARCHAR(50) | 数据类型 | - |
| unit | NVARCHAR(50) | 单位 | - |
| alarm_upper_limit | FLOAT | 报警上限 | - |
| alarm_lower_limit | FLOAT | 报警下限 | - |
| description | NVARCHAR(500) | 描述 | - |

### 4. 用户表 (users)

| 字段名 | 类型 | 说明 | 索引 |
|--------|------|------|------|
| id | INT IDENTITY(1,1) | 主键，自增 | 主键索引 |
| username | NVARCHAR(100) | 用户名 | 唯一索引 |
| password_hash | NVARCHAR(256) | 密码哈希 | - |
| salt | NVARCHAR(128) | 密码盐值 | - |
| role | NVARCHAR(50) | 角色 | - |
| created_at | DATETIME | 创建时间 | - |

---

## 配置说明

### 1. 应用程序配置

配置文件位置：`appsettings.json` 或代码中硬编码

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=ModbusMaster;Trusted_Connection=True;"
  },
  "AppSettings": {
    "RefreshInterval": 1000,
    "AlarmThreshold": 100000,
    "LogLevel": "Information"
  }
}
```

### 2. 通信参数配置

**Modbus RTU默认参数**：
- 波特率：9600
- 数据位：8
- 校验位：None
- 停止位：1
- 读取超时：1000ms
- 写入超时：1000ms

**Modbus TCP默认参数**：
- 端口：502
- 连接超时：5000ms

**S7 PLC默认参数**：
- 机架号：0
- 槽位号：1

### 3. 日志配置

日志文件位置：`Logs/log-.txt`（按日期分割）

日志级别：
- Information：一般信息
- Warning：警告信息
- Error：错误信息
- Critical：严重错误

---

## 总结

ModbusMaster是一个功能较为完整的工业控制系统上位机软件，具有以下特点：

### 优点
1. **多协议支持**：支持Modbus RTU/TCP和S7 PLC
2. **模块化设计**：分层架构，职责清晰
3. **丰富的功能**：数据采集、可视化、报警、配置管理
4. **实时性考虑**：实时线程、优先级队列
5. **扩展性**：MES集成、API接口预留

### 待改进项
1. **模块使用率**：部分模块（如MESIntegrationManager、CommunicationQualityManager）创建但未充分使用
2. **数据库一致性**：项目配置使用SQLite，但代码中使用的是SQL Server的SqlClient
3. **Web API**：ApiController已创建但未启动Web服务器
4. **配置管理**：部分配置硬编码，建议统一到配置文件
5. **单元测试**：缺少单元测试覆盖

### 技术债务
1. 过时的API警告（SqlDataAdapter等）
2. 未使用的变量警告
3. 部分代码重复
4. 异常处理可以更完善

---

**文档版本**：v1.0  
**最后更新**：2026-04-03  
**作者**：AI Assistant

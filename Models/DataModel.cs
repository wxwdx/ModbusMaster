using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModbusMaster.Models
{
    /// <summary>
    /// 数据模型类
    /// 用于表示系统中的数据记录
    /// </summary>
    public class DataModel
    {
        /// <summary>
        /// 数据ID
        /// </summary>
        public int Id { get; set; }
        
        /// <summary>
        /// 时间戳
        /// </summary>
        public DateTime Time { get; set; }
        
        /// <summary>
        /// 设备名称
        /// </summary>
        public string Device { get; set; }
        
        /// <summary>
        /// 寄存器地址
        /// </summary>
        public int Address { get; set; }
        
        /// <summary>
        /// 数据值
        /// </summary>
        public double Value { get; set; }
        
        /// <summary>
        /// 数据类型
        /// </summary>
        public string Type { get; set; }
    }
    
    /// <summary>
    /// 报警模型类
    /// 用于表示系统中的报警记录
    /// </summary>
    public class AlarmModel
    {
        /// <summary>
        /// 报警ID
        /// </summary>
        public int Id { get; set; }
        
        /// <summary>
        /// 时间戳
        /// </summary>
        public DateTime Time { get; set; }
        
        /// <summary>
        /// 设备名称
        /// </summary>
        public string Device { get; set; }
        
        /// <summary>
        /// 寄存器地址
        /// </summary>
        public int Address { get; set; }
        
        /// <summary>
        /// 报警值
        /// </summary>
        public double Value { get; set; }
        
        /// <summary>
        /// 报警消息
        /// </summary>
        public string Message { get; set; }
        
        /// <summary>
        /// 报警状态
        /// </summary>
        public string Status { get; set; }
    }
    
    /// <summary>
    /// 设备配置模型类
    /// 用于表示设备的配置信息
    /// </summary>
    public class DeviceConfigModel
    {
        /// <summary>
        /// 设备ID
        /// </summary>
        public int Id { get; set; }
        
        /// <summary>
        /// 设备名称
        /// </summary>
        public string Name { get; set; }
        
        /// <summary>
        /// 设备类型
        /// </summary>
        public string Type { get; set; }
        
        /// <summary>
        /// 通信参数
        /// </summary>
        public string ConnectionParams { get; set; }
        
        /// <summary>
        /// 是否启用
        /// </summary>
        public bool Enabled { get; set; }
    }
    
    /// <summary>
    /// 用户模型类
    /// 用于表示系统用户
    /// </summary>
    public class UserModel
    {
        /// <summary>
        /// 用户名
        /// </summary>
        public string Username { get; set; }
        
        /// <summary>
        /// 密码
        /// </summary>
        public string Password { get; set; }
        
        /// <summary>
        /// 盐值
        /// 用于增强密码安全性
        /// </summary>
        public string Salt { get; set; }
        
        /// <summary>
        /// 角色
        /// </summary>
        public string Role { get; set; }
    }
    
    /// <summary>
    /// 点位配置模型类
    /// 用于存储地址和变量名的对应关系
    /// </summary>
    public class PointConfigModel
    {
        /// <summary>
        /// 配置ID
        /// </summary>
        public int Id { get; set; }
        
        /// <summary>
        /// 设备名称
        /// </summary>
        public string Device { get; set; }
        
        /// <summary>
        /// 寄存器地址
        /// </summary>
        public int Address { get; set; }
        
        /// <summary>
        /// 变量名
        /// </summary>
        public string VarName { get; set; }
        
        /// <summary>
        /// 数据类型
        /// </summary>
        public string Type { get; set; }
        
        /// <summary>
        /// 单位
        /// </summary>
        public string Unit { get; set; }
        
        /// <summary>
        /// 报警上限
        /// </summary>
        public double? AlarmUpperLimit { get; set; }
        
        /// <summary>
        /// 报警下限
        /// </summary>
        public double? AlarmLowerLimit { get; set; }
        
        /// <summary>
        /// 描述
        /// </summary>
        public string Description { get; set; }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ModbusMaster.Models;

namespace ModbusMaster.BLL
{
    /// <summary>
    /// 数据处理管理器
    /// 负责管理数据的缓存、滤波、预处理
    /// </summary>
    public class DataProcessingManager
    {
        // 数据缓存
        private readonly Dictionary<string, List<DataModel>> _dataCache;

        // 锁对象
        private readonly object _lockObj = new object();

        // 缓存大小
        private readonly int _cacheSize;

        // 滤波窗口大小
        private readonly int _filterWindowSize;

        /// <summary>
        /// 构造函数
        /// 初始化数据处理管理器
        /// </summary>
        /// <param name="cacheSize">缓存大小</param>
        /// <param name="filterWindowSize">滤波窗口大小</param>
        public DataProcessingManager(int cacheSize = 100, int filterWindowSize = 5)
        {
            _cacheSize = cacheSize;
            _filterWindowSize = filterWindowSize;
            _dataCache = new Dictionary<string, List<DataModel>>();
        }

        /// <summary>
        /// 添加数据到缓存
        /// </summary>
        /// <param name="data">数据模型</param>
        public void AddDataToCache(DataModel data)
        {
            if (data == null)
                return;

            string key = $"{data.Device}_{data.Address}";

            lock (_lockObj)
            {
                if (!_dataCache.ContainsKey(key))
                {
                    _dataCache[key] = new List<DataModel>();
                }

                // 添加数据到缓存
                _dataCache[key].Add(data);

                // 限制缓存大小
                if (_dataCache[key].Count > _cacheSize)
                {
                    _dataCache[key].RemoveRange(0, _dataCache[key].Count - _cacheSize);
                }
            }
        }

        /// <summary>
        /// 获取缓存数据
        /// </summary>
        /// <param name="device">设备名称</param>
        /// <param name="address">地址</param>
        /// <returns>缓存数据列表</returns>
        public List<DataModel> GetCachedData(string device, int address)
        {
            string key = $"{device}_{address}";

            lock (_lockObj)
            {
                if (_dataCache.ContainsKey(key))
                {
                    return _dataCache[key].ToList();
                }
                return new List<DataModel>();
            }
        }

        /// <summary>
        /// 应用中值滤波
        /// </summary>
        /// <param name="data">数据列表</param>
        /// <returns>滤波后的数据</returns>
        public List<DataModel> ApplyMedianFilter(List<DataModel> data)
        {
            if (data == null || data.Count < _filterWindowSize)
                return data;

            var filteredData = new List<DataModel>();

            for (int i = 0; i < data.Count; i++)
            {
                // 计算窗口范围
                int start = Math.Max(0, i - _filterWindowSize / 2);
                int end = Math.Min(data.Count - 1, i + _filterWindowSize / 2);

                // 获取窗口数据
                var windowData = data.GetRange(start, end - start + 1);

                // 计算中值
                double medianValue = CalculateMedian(windowData.Select(d => d.Value).ToList());

                // 创建滤波后的数据模型
                var filteredDataModel = new DataModel
                {
                    Time = data[i].Time,
                    Device = data[i].Device,
                    Address = data[i].Address,
                    Value = medianValue,
                    Type = data[i].Type
                };

                filteredData.Add(filteredDataModel);
            }

            return filteredData;
        }

        /// <summary>
        /// 应用移动平均滤波
        /// </summary>
        /// <param name="data">数据列表</param>
        /// <returns>滤波后的数据</returns>
        public List<DataModel> ApplyMovingAverageFilter(List<DataModel> data)
        {
            if (data == null || data.Count < _filterWindowSize)
                return data;

            var filteredData = new List<DataModel>();

            for (int i = 0; i < data.Count; i++)
            {
                // 计算窗口范围
                int start = Math.Max(0, i - _filterWindowSize / 2);
                int end = Math.Min(data.Count - 1, i + _filterWindowSize / 2);

                // 获取窗口数据
                var windowData = data.GetRange(start, end - start + 1);

                // 计算平均值
                double averageValue = windowData.Average(d => d.Value);

                // 创建滤波后的数据模型
                var filteredDataModel = new DataModel
                {
                    Time = data[i].Time,
                    Device = data[i].Device,
                    Address = data[i].Address,
                    Value = averageValue,
                    Type = data[i].Type
                };

                filteredData.Add(filteredDataModel);
            }

            return filteredData;
        }

        /// <summary>
        /// 计算中值
        /// </summary>
        /// <param name="values">值列表</param>
        /// <returns>中值</returns>
        private double CalculateMedian(List<double> values)
        {
            if (values == null || values.Count == 0)
                return 0;

            var sortedValues = values.OrderBy(v => v).ToList();
            int middle = sortedValues.Count / 2;

            if (sortedValues.Count % 2 == 0)
            {
                return (sortedValues[middle - 1] + sortedValues[middle]) / 2;
            }
            else
            {
                return sortedValues[middle];
            }
        }

        /// <summary>
        /// 预处理数据
        /// </summary>
        /// <param name="data">数据模型</param>
        /// <returns>预处理后的数据</returns>
        public DataModel PreprocessData(DataModel data)
        {
            if (data == null)
                return null;

            // 1. 数据范围检查
            if (double.IsNaN(data.Value) || double.IsInfinity(data.Value))
            {
                data.Value = 0; // 替换无效值为0
            }

            // 2. 数据类型转换
            // 这里可以根据需要添加数据类型转换逻辑

            // 3. 数据单位转换
            // 这里可以根据需要添加数据单位转换逻辑

            return data;
        }

        /// <summary>
        /// 批量预处理数据
        /// </summary>
        /// <param name="dataList">数据模型列表</param>
        /// <returns>预处理后的数据列表</returns>
        public List<DataModel> PreprocessDataBatch(List<DataModel> dataList)
        {
            if (dataList == null)
                return new List<DataModel>();

            return dataList.Select(PreprocessData).Where(d => d != null).ToList();
        }

        /// <summary>
        /// 清理缓存
        /// </summary>
        public void ClearCache()
        {
            lock (_lockObj)
            {
                _dataCache.Clear();
            }
        }

        /// <summary>
        /// 清理指定设备的缓存
        /// </summary>
        /// <param name="device">设备名称</param>
        public void ClearCache(string device)
        {
            lock (_lockObj)
            {
                var keysToRemove = _dataCache.Where(kv => kv.Key.StartsWith($"{device}_")).Select(kv => kv.Key).ToList();
                foreach (var key in keysToRemove)
                {
                    _dataCache.Remove(key);
                }
            }
        }

        /// <summary>
        /// 获取缓存大小
        /// </summary>
        /// <returns>缓存大小</returns>
        public int GetCacheSize()
        {
            lock (_lockObj)
            {
                return _dataCache.Sum(kv => kv.Value.Count);
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ModbusMaster.BLL
{
    /// <summary>
    /// 通信队列管理器
    /// 负责管理通信任务的队列，提供优先级和流量控制
    /// </summary>
    public class CommunicationQueueManager
    {
        // 通信任务优先级枚举
        public enum TaskPriority
        {
            Low = 0,
            Normal = 1,
            High = 2,
            Critical = 3
        }

        // 通信任务委托
        public delegate Task CommunicationTask();

        // 通信任务类
        public class QueueTask
        {
            public CommunicationTask Task { get; set; }
            public TaskPriority Priority { get; set; }
            public string Description { get; set; }
            public DateTime EnqueueTime { get; set; }
        }

        // 任务队列（按优先级排序）
        private readonly SortedDictionary<TaskPriority, Queue<QueueTask>> _taskQueues;

        // 处理线程
        private Thread _processThread;

        // 取消令牌
        private CancellationTokenSource _cancellationTokenSource;

        // 任务完成事件
        private AutoResetEvent _taskCompletedEvent;

        // 最大并发数
        private readonly int _maxConcurrentTasks;

        // 当前并发数
        private int _currentConcurrentTasks;

        // 流量控制：最大任务数/秒
        private readonly int _maxTasksPerSecond;

        // 任务计数器
        private int _taskCounter;

        // 时间窗口开始时间
        private DateTime _timeWindowStart;

        /// <summary>
        /// 构造函数
        /// 初始化通信队列管理器
        /// </summary>
        /// <param name="maxConcurrentTasks">最大并发任务数</param>
        /// <param name="maxTasksPerSecond">最大任务数/秒</param>
        public CommunicationQueueManager(int maxConcurrentTasks = 3, int maxTasksPerSecond = 10)
        {
            _maxConcurrentTasks = maxConcurrentTasks;
            _maxTasksPerSecond = maxTasksPerSecond;
            _currentConcurrentTasks = 0;
            _taskCounter = 0;
            _timeWindowStart = DateTime.Now;

            _taskQueues = new SortedDictionary<TaskPriority, Queue<QueueTask>>();

            // 初始化不同优先级的任务队列
            foreach (TaskPriority priority in Enum.GetValues(typeof(TaskPriority)))
            {
                _taskQueues[priority] = new Queue<QueueTask>();
            }

            _cancellationTokenSource = new CancellationTokenSource();
            _taskCompletedEvent = new AutoResetEvent(false);

            // 启动处理线程
            StartProcessingThread();

            LogManager.Information($"通信队列管理器初始化完成，最大并发数: {maxConcurrentTasks}, 最大任务数/秒: {maxTasksPerSecond}");
        }

        /// <summary>
        /// 启动处理线程
        /// </summary>
        private void StartProcessingThread()
        {
            _processThread = new Thread(ProcessTasks)
            {
                Name = "CommunicationQueueProcessor",
                Priority = ThreadPriority.AboveNormal
            };
            _processThread.Start();
        }

        /// <summary>
        /// 处理任务
        /// </summary>
        private async void ProcessTasks()
        {
            while (!_cancellationTokenSource.IsCancellationRequested)
            {
                try
                {
                    // 检查流量控制
                    if (!CheckFlowControl())
                    {
                        Thread.Sleep(10);
                        continue;
                    }

                    // 检查并发限制
                    if (_currentConcurrentTasks >= _maxConcurrentTasks)
                    {
                        _taskCompletedEvent.WaitOne(100);
                        continue;
                    }

                    // 按优先级顺序获取任务
                    QueueTask task = GetNextTask();
                    if (task != null)
                    {
                        // 增加并发计数
                        Interlocked.Increment(ref _currentConcurrentTasks);

                        // 增加任务计数器
                        Interlocked.Increment(ref _taskCounter);

                        // 执行任务
                        try
                        {
                            await task.Task();
                            LogManager.Information($"执行通信任务成功: {task.Description}");
                        }
                        catch (Exception ex)
                        {
                            LogManager.Error(ex, $"执行通信任务失败: {task.Description}");
                        }
                        finally
                        {
                            // 减少并发计数
                            Interlocked.Decrement(ref _currentConcurrentTasks);
                            _taskCompletedEvent.Set();
                        }
                    }
                }
                catch (Exception ex)
                {
                    LogManager.Error(ex, "处理通信任务失败");
                }
            }
        }

        /// <summary>
        /// 检查流量控制
        /// </summary>
        /// <returns>是否允许执行任务</returns>
        private bool CheckFlowControl()
        {
            DateTime now = DateTime.Now;
            TimeSpan elapsed = now - _timeWindowStart;

            // 如果时间窗口超过1秒，重置计数器和时间窗口
            if (elapsed.TotalSeconds >= 1)
            {
                Interlocked.Exchange(ref _taskCounter, 0);
                _timeWindowStart = now;
                return true;
            }

            // 检查任务数是否超过限制
            return Interlocked.CompareExchange(ref _taskCounter, 0, 0) < _maxTasksPerSecond;
        }

        /// <summary>
        /// 获取下一个任务
        /// </summary>
        /// <returns>下一个任务</returns>
        private QueueTask GetNextTask()
        {
            lock (_taskQueues)
            {
                // 按优先级从高到低检查队列
                foreach (TaskPriority priority in Enum.GetValues(typeof(TaskPriority)))
                {
                    if (priority == TaskPriority.Critical || 
                        priority == TaskPriority.High || 
                        priority == TaskPriority.Normal || 
                        priority == TaskPriority.Low)
                    {
                        if (_taskQueues[priority].Count > 0)
                        {
                            return _taskQueues[priority].Dequeue();
                        }
                    }
                }
                return null;
            }
        }

        /// <summary>
        /// 添加通信任务
        /// </summary>
        /// <param name="task">通信任务</param>
        /// <param name="priority">优先级</param>
        /// <param name="description">任务描述</param>
        public void AddTask(CommunicationTask task, TaskPriority priority = TaskPriority.Normal, string description = "")
        {
            if (task == null)
                throw new ArgumentNullException(nameof(task));

            QueueTask queueTask = new QueueTask
            {
                Task = task,
                Priority = priority,
                Description = description,
                EnqueueTime = DateTime.Now
            };

            lock (_taskQueues)
            {
                _taskQueues[priority].Enqueue(queueTask);
            }

            _taskCompletedEvent.Set();
        }

        /// <summary>
        /// 添加高优先级任务
        /// </summary>
        /// <param name="task">通信任务</param>
        /// <param name="description">任务描述</param>
        public void AddHighPriorityTask(CommunicationTask task, string description = "")
        {
            AddTask(task, TaskPriority.High, description);
        }

        /// <summary>
        /// 添加关键任务
        /// </summary>
        /// <param name="task">通信任务</param>
        /// <param name="description">任务描述</param>
        public void AddCriticalTask(CommunicationTask task, string description = "")
        {
            AddTask(task, TaskPriority.Critical, description);
        }

        /// <summary>
        /// 获取任务队列长度
        /// </summary>
        /// <param name="priority">优先级</param>
        /// <returns>任务队列长度</returns>
        public int GetQueueLength(TaskPriority priority)
        {
            lock (_taskQueues)
            {
                return _taskQueues[priority].Count;
            }
        }

        /// <summary>
        /// 获取总任务数
        /// </summary>
        /// <returns>总任务数</returns>
        public int GetTotalTaskCount()
        {
            int total = 0;
            lock (_taskQueues)
            {
                foreach (var queue in _taskQueues.Values)
                {
                    total += queue.Count;
                }
            }
            return total;
        }

        /// <summary>
        /// 清空任务队列
        /// </summary>
        public void ClearQueue()
        {
            lock (_taskQueues)
            {
                foreach (var queue in _taskQueues.Values)
                {
                    queue.Clear();
                }
            }
            LogManager.Information("通信任务队列已清空");
        }

        /// <summary>
        /// 停止处理
        /// </summary>
        public void Stop()
        {
            try
            {
                _cancellationTokenSource.Cancel();

                // 等待处理线程结束
                if (_processThread != null && _processThread.IsAlive)
                {
                    _processThread.Join(1000);
                }

                _taskCompletedEvent.Dispose();
                _cancellationTokenSource.Dispose();

                LogManager.Information("通信队列管理器已停止");
            }
            catch (Exception ex)
            {
                LogManager.Error(ex, "停止通信队列管理器失败");
            }
        }
    }
}
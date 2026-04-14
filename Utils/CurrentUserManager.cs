using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ModbusMaster.Models;
using static ModbusMaster.LogManager;

namespace ModbusMaster.Utils
{
    /// <summary>
    /// 当前用户管理类
    /// 用于管理当前登录用户信息
    /// 提供全局访问当前用户的方法
    /// </summary>
    public static class CurrentUserManager
    {
        /// <summary>
        /// 当前登录用户
        /// </summary>
        private static UserModel _currentUser;

        /// <summary>
        /// 设置当前用户
        /// </summary>
        /// <param name="user">用户模型</param>
        public static void SetCurrentUser(UserModel user)
        {
            _currentUser = user;
            Information("当前用户已设置: {0} (角色: {1})", user.Username, user.Role);
        }

        /// <summary>
        /// 获取当前用户
        /// </summary>
        /// <returns>当前用户模型</returns>
        public static UserModel GetCurrentUser()
        {
            return _currentUser;
        }

        /// <summary>
        /// 获取当前用户名
        /// </summary>
        /// <returns>当前用户名，如果未登录则返回"未知用户"</returns>
        public static string GetCurrentUsername()
        {
            return _currentUser?.Username ?? "未知用户";
        }

        /// <summary>
        /// 清除当前用户
        /// </summary>
        public static void ClearCurrentUser()
        {
            string username = GetCurrentUsername();
            Information("当前用户已清除: {0}", username);
            _currentUser = null;
        }

        /// <summary>
        /// 检查用户是否已登录
        /// </summary>
        /// <returns>是否已登录</returns>
        public static bool IsUserLoggedIn()
        {
            return _currentUser != null;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Security.Cryptography;

namespace ModbusMaster.Utils
{
    /// <summary>
    /// 加密工具类
    /// 提供密码加密和验证功能
    /// </summary>
    public static class EncryptionHelper
    {
        /// <summary>
        /// 生成随机盐值
        /// 用于增强密码安全性
        /// </summary>
        /// <param name="length">盐值长度</param>
        /// <returns>随机盐值</returns>
        public static string GenerateSalt(int length = 16)
        {
            using (var rng = new RNGCryptoServiceProvider())
            {
                byte[] saltBytes = new byte[length];
                rng.GetBytes(saltBytes);
                return Convert.ToBase64String(saltBytes);
            }
        }

        /// <summary>
        /// 带盐值的密码加密
        /// 使用MD5算法
        /// </summary>
        /// <param name="password">密码</param>
        /// <param name="salt">盐值</param>
        /// <returns>加密后的密码</returns>
        public static string EncryptPassword(string password, string salt)
        {
            // 盐值不能为空
            if (string.IsNullOrEmpty(salt))
            {
                throw new ArgumentNullException("salt", "盐值不能为空");
            }
            
            try
            {
                // 组合密码和盐值
                string combinedPassword = password + salt;
                
                // 使用MD5加密
                using (var md5 = MD5.Create())
                {
                    byte[] hashBytes = md5.ComputeHash(Encoding.UTF8.GetBytes(combinedPassword));
                    return Convert.ToBase64String(hashBytes);
                }
            }
            catch (Exception ex)
            {
                // 如果加密失败，使用默认值
                Console.WriteLine($"加密密码时出错: {ex.Message}");
                return password;
            }
        }

        /// <summary>
        /// 验证密码是否匹配
        /// </summary>
        /// <param name="password">密码</param>
        /// <param name="salt">盐值</param>
        /// <param name="hash">哈希值</param>
        /// <returns>是否匹配</returns>
        public static bool VerifyPassword(string password, string salt, string hash)
        {
            try
            {
                // 当盐值为null或空时，返回false
                if (string.IsNullOrEmpty(salt))
                {
                    return false;
                }
                
                // 组合密码和盐值
                string combinedPassword = password + salt;
                
                // 使用MD5加密
                using (var md5 = MD5.Create())
                {
                    byte[] hashBytes = md5.ComputeHash(Encoding.UTF8.GetBytes(combinedPassword));
                    string computedHash = Convert.ToBase64String(hashBytes);
                    return computedHash == hash;
                }
            }
            catch (Exception ex)
            {
                // 如果盐值无效或计算失败，返回false
                return false;
            }
        }
    }
}

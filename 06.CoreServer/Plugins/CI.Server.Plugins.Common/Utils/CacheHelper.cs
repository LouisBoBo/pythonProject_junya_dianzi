using CI.Server.Infrastructure.Domain.IServices.Cache;
using CI.Server.Infrastructure.Extensions;
using FreeRedis;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CI.Server.Plugins.Common.Utils
{
    public class CacheHelper
    {
        public string initkey { get;private set; } = $"CIMOM.PluginConsts.PluginName";
        readonly RedisClient _redisClient;
        readonly ICustomCache _customCache;
        public CacheHelper(IConfiguration _configuration, ICustomCache customCache,string InitKey)
        {
            try
            {
                initkey = InitKey;
                var mode = _configuration.GetRequiredSection("Redis").GetSection("Mode").Value;
                RedisMode redisMode;
                if (Enum.TryParse<RedisMode>(mode, true, out redisMode))
                {
                    _redisClient = RedisFactory.GetRedis(redisMode, _configuration.GetRequiredSection("Redis"));
                    _redisClient.Set<string>(initkey, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                }
                else
                {
                    _redisClient = null;
                }
            }
            catch (Exception ex)
            {
                _redisClient = null;
            }
            _customCache = customCache;
        }
        /// <summary>
        /// 获取缓存
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <returns></returns>
        public T? Get<T>(string key) where T : class
        {
            if (_redisClient != null)
            {
                var str = _redisClient.Get(key);
                if (string.IsNullOrEmpty(str)) 
                {
                    return null;
                }
                return JsonConvert.DeserializeObject<T>(str);
            }
            else
            {
                return _customCache.Get<T>(key);
            }
        }
        /// <summary>
        /// 获取缓存
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public string Get(string key)
        {
            if (_redisClient != null)
            {
                return _redisClient.Get(key);
            }
            else
            {
                return _customCache.Get(key);
            }
        }
        /// <summary>
        /// 设置缓存
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="timeoutSecond"></param>
        public void Set<T>(string key, T value, int timeoutSecond = 0) where T : class
        {
            if (_redisClient != null)
            {
                _redisClient.Set(key,JsonConvert.SerializeObject(value), timeoutSecond);
            }
            else
            {
                _customCache.Set(key, value, timeoutSecond);
            }
        }
        /// <summary>
        /// 设置缓存
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="timeoutSecond"></param>
        public void Set(string key, string value, int timeoutSecond = 0)
        {
            if (_redisClient != null)
            {
                _redisClient.Set(key, value, timeoutSecond);
            }
            else
            {
                _customCache.Set(key, value, timeoutSecond);
            }
        }
        /// <summary>
        /// 删除缓存
        /// </summary>
        /// <param name="key"></param>
        public void Del(string key)
        {
            if (_redisClient != null)
            {
                _redisClient.Del(key);
            }
            else
            {
                _customCache.Remove(key);
            }
        }
        /// <summary>
        /// 清除指定匹配的缓存
        /// </summary>
        /// <param name="keyPartiton"></param>
        public string[] Clear(string keyPartiton)
        {
            if (_redisClient != null)
            {
                var keys = _redisClient.Keys($"{keyPartiton}*");
                if (keys != null && keys.Length > 0)
                {
                    _redisClient.Del(keys);
                }
                return keys;
            }
            else
            {
                _customCache.RemoveStartWith(keyPartiton);
                return new string[] { $"已清除Key以{keyPartiton}开头的本地缓存" };
            }
        }
    }
}

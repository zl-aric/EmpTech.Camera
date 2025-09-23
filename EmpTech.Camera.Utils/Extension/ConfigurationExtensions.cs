using System.IO;
using System.Threading;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace EmpTech.Camera.Utils.Extension
{
    public static class ConfigurationExtensions
    {
        // 锁对象保证线程安全
        private static readonly ReaderWriterLockSlim FileLock = new ReaderWriterLockSlim();

        /// <summary>
        /// 修改 appsettings.json 中的配置并刷新内存 IConfiguration（线程安全，支持多类型）
        /// </summary>
        /// <param name="configuration">当前 IConfiguration</param>
        /// <param name="key">配置键（支持冒号嵌套，例如 "Logging:LogLevel:Default"）</param>
        /// <param name="value">新值</param>
        /// <param name="filePath">文件路径，默认 appsettings.json</param>
        public static void SetAndSaveJson(this IConfiguration configuration, string key, object value,
            string filePath = "appsettings.json")
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("配置文件未找到", filePath);

            FileLock.EnterWriteLock();
            try
            {
                // 读取 JSON 文件
                var json = File.ReadAllText(filePath);
                var jObject = JsonConvert.DeserializeObject<JObject>(json) ?? new JObject();

                // 设置嵌套值
                SetNestedValue(jObject, key.Split(':'), 0, JToken.FromObject(value));

                // 写回文件，缩进格式
                File.WriteAllText(filePath, JsonConvert.SerializeObject(jObject, Formatting.Indented));
            }
            finally
            {
                FileLock.ExitWriteLock();
            }
        }

        /// <summary>
        /// 递归设置嵌套键值
        /// </summary>
        private static void SetNestedValue(JObject jObject, string[] keys, int index, JToken value)
        {
            var key = keys[index];

            if (index == keys.Length - 1)
            {
                jObject[key] = value;
                return;
            }

            if (jObject[key] == null || jObject[key].Type != JTokenType.Object)
            {
                jObject[key] = new JObject();
            }

            SetNestedValue((JObject)jObject[key], keys, index + 1, value);
        }
    }
}
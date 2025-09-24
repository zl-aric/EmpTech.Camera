using System.IO;
using Newtonsoft.Json;

namespace EmpTech.Camera.App.Settings;

/// <summary>
/// 配置选项基类，提供从JSON文件加载和保存的通用功能
/// </summary>
/// <typeparam name="T">配置选项类型</typeparam>
public abstract class BaseOption<T> where T : BaseOption<T>, new()
{
    /// <summary>
    /// 配置文件路径
    /// </summary>
    [JsonIgnore]
    public string ConfigFilePath { get; set; } = $"Configs/{typeof(T).Name}.json";

    /// <summary>
    /// 从JSON文件加载配置
    /// </summary>
    /// <returns>配置选项实例</returns>
    public static T LoadFromFile()
    {
        var instance = new T();

        if (!File.Exists(instance.ConfigFilePath))
        {
            instance.SaveToFile();
            return instance;
        }

        var json = File.ReadAllText(instance.ConfigFilePath);
        var option = JsonConvert.DeserializeObject<T>(json,
            new JsonSerializerSettings { ObjectCreationHandling = ObjectCreationHandling.Replace });
        return option;
    }

    /// <summary>
    /// 保存配置到JSON文件
    /// </summary>
    public void SaveToFile()
    {
        // 确保目录存在
        var directory = Path.GetDirectoryName(ConfigFilePath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var json = JsonConvert.SerializeObject(this, Formatting.Indented);
        File.WriteAllText(ConfigFilePath, json);
    }
}
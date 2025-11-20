using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace EmpTech.Camera.App.Localization;

public class LocalizationService : ILocalizationService
{
    private readonly ILogger<LocalizationService> _logger;
    private readonly IOptionsMonitor<LocalizationSetting> _setting;
    private readonly string _localizationPath;
    private readonly ConcurrentDictionary<string, Dictionary<string, string>> _languageCache;
    private readonly object _cacheLock = new();
    private readonly bool _fallbackToDefault;
    private readonly bool _cacheEnabled;

    private CultureInfo _currentCulture;

    public CultureInfo CurrentCulture
    {
        get => _currentCulture;
        private set
        {
            _currentCulture = value;
            CultureInfo.CurrentUICulture = value;
            CultureInfo.CurrentCulture = value;
            CultureInfo.DefaultThreadCurrentCulture = value;
            CultureInfo.DefaultThreadCurrentUICulture = value;
        }
    }

    public event EventHandler<CultureInfo> LanguageChanged;

    public LocalizationService(ILogger<LocalizationService> logger, IOptionsMonitor<LocalizationSetting> setting)
    {
        _logger = logger;
        _setting = setting;
        _localizationPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Localization/Lang");
        _languageCache = new ConcurrentDictionary<string, Dictionary<string, string>>();

        // 读取配置
        _fallbackToDefault = _setting.CurrentValue.FallbackToDefault;
        _cacheEnabled = _setting.CurrentValue.CacheEnabled;

        var defaultCulture = GetDefaultCulture();
        _currentCulture = defaultCulture;
        CultureInfo.CurrentUICulture = defaultCulture;
        CultureInfo.CurrentCulture = defaultCulture;
        CultureInfo.DefaultThreadCurrentCulture = defaultCulture;
        CultureInfo.DefaultThreadCurrentUICulture = defaultCulture;

        _logger.LogInformation(
            "LanguageService initialized with culture: {DefaultCultureName}, Cache: {CacheEnabled}, Fallback: {FallbackToDefault}",
            defaultCulture.Name, _cacheEnabled, _fallbackToDefault);
    }

    public string GetString(string key)
    {
        if (string.IsNullOrEmpty(key))
            return string.Empty;

        var candidateFiles = GetLanguageFileCandidates(CurrentCulture);

        foreach (var fileName in candidateFiles)
        {
            if (TryGetStringFromFile(fileName, key, out var value))
            {
                return value;
            }
        }

        _logger.LogWarning("Missing localization key: {Key}", key);
        return key;
    }

    private bool TryGetStringFromFile(string fileName, string key, out string value)
    {
        value = string.Empty;
        try
        {
            var languageData = GetOrLoadLanguageData(fileName);

            if (languageData.TryGetValue(key, out var result))
            {
                value = result;
                return true;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error reading language file: {fileName}");
        }

        return false;
    }

    public string GetString(string key, params object[] args)
    {
        var format = GetString(key);
        try
        {
            return string.Format(format, args);
        }
        catch (FormatException ex)
        {
            _logger.LogError(ex, $"Format error for key {key}");
            return format;
        }
    }

    public string GetErrorString(string key)
    {
        var newKey = $"Error.{key}";
        var message = GetString(newKey);
        var exit = newKey != message;
        if (exit) return message;
        newKey = "Error.SystemError";
        message = $"{GetString(newKey)}:{key}";
        return message;
    }

    public string GetErrorString(string key, params object[] args)
    {
        var newKey = $"Error.{key}";
        var message = GetString(newKey, args);
        var exit = newKey != message;
        if (exit) return message;
        newKey = "Error.SystemError";
        message = $"{GetString(newKey)}:{key}";
        return message;
    }

    public void ChangeLanguage(CultureInfo culture)
    {
        ArgumentNullException.ThrowIfNull(culture);
        var oldCulture = CurrentCulture;
        CurrentCulture = culture;
        _logger.LogInformation("Language changed from {OldCultureName} to {CultureName}", oldCulture.Name,
            culture.Name);
        LanguageChanged?.Invoke(this, culture);
    }

    public void ChangeLanguage(string cultureName)
    {
        ArgumentException.ThrowIfNullOrEmpty(cultureName);

        try
        {
            var culture = CultureInfo.GetCultureInfo(cultureName);
            ChangeLanguage(culture);
        }
        catch (CultureNotFoundException ex)
        {
            throw new ArgumentException($"Invalid culture name: {cultureName}", nameof(cultureName), ex);
        }
    }

    public IEnumerable<CultureInfo> AvailableLanguages
    {
        get
        {
            var availableLanguages = new List<CultureInfo>();

            // 1. 添加配置中支持的语言（优先级更高）
            var supportedCultures = GetSupportedCultures();
            availableLanguages.AddRange(supportedCultures);

            // 2. 添加文件系统中存在的语言文件
            if (Directory.Exists(_localizationPath))
            {
                var jsonFiles = Directory.GetFiles(_localizationPath, "*.json")
                    .Select(f => Path.GetFileNameWithoutExtension(f));

                foreach (var fileName in jsonFiles)
                {
                    try
                    {
                        if (fileName.Length < 2) continue;
                        var culture = CultureInfo.GetCultureInfo(fileName);
                        availableLanguages.Add(culture);
                    }
                    catch (CultureNotFoundException)
                    {
                        _logger.LogWarning($"Invalid culture file name: {fileName}.json");
                    }
                }
            }
            else
            {
                _logger.LogWarning($"Localization directory not found: {_localizationPath}");
            }

            return availableLanguages.Distinct();
        }
    }

    public bool IsLanguageSupported(string cultureName)
    {
        if (string.IsNullOrEmpty(cultureName))
            return false;

        try
        {
            var culture = CultureInfo.GetCultureInfo(cultureName);
            return true; // 只要是有效的文化代码就支持，因为有回退机制
        }
        catch (CultureNotFoundException)
        {
            return false;
        }
    }

    public void InvalidateCache()
    {
        if (!_cacheEnabled)
        {
            _logger.LogInformation("Cache is disabled, no need to invalidate");
            return;
        }

        lock (_cacheLock)
        {
            _languageCache.Clear();
            _logger.LogInformation("Language cache invalidated");
        }
    }

    // 新增方法：更新指定语言的文本
    public void UpdateString(CultureInfo culture, string key, string value)
    {
        ArgumentNullException.ThrowIfNull(culture);
        ArgumentException.ThrowIfNullOrEmpty(key);
        var fileName = $"{culture.Name.ToLowerInvariant()}.json";
        // 确保语言数据已加载
        var languageData = GetOrLoadLanguageData(fileName);
        // 更新内存中的数据
        languageData[key] = value ?? string.Empty;
    }

    // 新增方法：保存语言文件
    public void SaveLanguageFile(CultureInfo culture)
    {
        ArgumentNullException.ThrowIfNull(culture);
        var fileName = $"{culture.Name.ToLowerInvariant()}.json";
        var filePath = Path.Combine(_localizationPath, fileName);
        if (!_languageCache.TryGetValue(fileName, out var languageData)) return;
        try
        {
            // 将扁平化的数据转换回嵌套结构
            var nestedData = UnflattenJsonObject(languageData);
            // 序列化并保存到文件
            var json = JsonConvert.SerializeObject(nestedData, Formatting.Indented);
            File.WriteAllText(filePath, json);
            _logger.LogInformation("Language file saved: {FilePath}", filePath);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to save language file: {FilePath}", filePath);
            throw;
        }
    }

    // 新增方法：获取指定语言的数据
    public Dictionary<string, string> GetLanguageData(CultureInfo culture)
    {
        ArgumentNullException.ThrowIfNull(culture);
        var fileName = $"{culture.Name.ToLowerInvariant()}.json";
        return GetOrLoadLanguageData(fileName);
    }

    private List<string> GetLanguageFileCandidates(CultureInfo culture)
    {
        var candidates = new List<string>();
        var cultureName = culture.Name.ToLowerInvariant();

        // 1. 尝试完整文化名称
        candidates.Add($"{cultureName}.json");

        // 2. 如果是复合文化名称，尝试基础语言
        if (cultureName.Contains('-'))
        {
            var baseLang = cultureName.Split('-')[0];
            candidates.Add($"{baseLang}.json");
        }

        // 3. 回退到配置中的默认语言
        if (!_fallbackToDefault) return candidates.Distinct().ToList();
        var defaultCultureName = _setting.CurrentValue.DefaultCulture;
        var defaultFileName = $"{defaultCultureName.ToLowerInvariant()}.json";

        // 只有当当前语言不是默认语言时才添加回退
        if (!cultureName.StartsWith(defaultCultureName, StringComparison.InvariantCultureIgnoreCase))
        {
            candidates.Add(defaultFileName);
        }

        return candidates.Distinct().ToList();
    }

    private Dictionary<string, string> GetOrLoadLanguageData(string fileName)
    {
        return !_cacheEnabled ? LoadLanguageFile(fileName) : _languageCache.GetOrAdd(fileName, LoadLanguageFile);
    }

    private Dictionary<string, string> LoadLanguageFile(string fileName)
    {
        try
        {
            var filePath = Path.Combine(_localizationPath, fileName);
            if (!File.Exists(filePath))
                return new Dictionary<string, string>();

            var content = File.ReadAllText(filePath);
            var nestedData = JsonConvert.DeserializeObject<Dictionary<string, object>>(content);

            var flatData = new Dictionary<string, string>();
            FlattenJsonObject(nestedData, flatData);

            _logger.LogDebug("Loaded language file: {FileName} with {FlatDataCount} entries", fileName, flatData.Count);
            return flatData;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load language file: {FileName}", fileName);
            return new Dictionary<string, string>();
        }
    }

    private void FlattenJsonObject(Dictionary<string, object> source, Dictionary<string, string> target,
        string prefix = "")
    {
        foreach (var kvp in source)
        {
            var currentKey = string.IsNullOrEmpty(prefix) ? kvp.Key : $"{prefix}.{kvp.Key}";

            switch (kvp.Value)
            {
                case Newtonsoft.Json.Linq.JObject jObject:
                {
                    var nestedDict = jObject.ToObject<Dictionary<string, object>>();
                    FlattenJsonObject(nestedDict, target, currentKey);
                    break;
                }
                case Dictionary<string, object> nestedDict:
                    FlattenJsonObject(nestedDict, target, currentKey);
                    break;
                default:
                    target[currentKey] = kvp.Value?.ToString() ?? string.Empty;
                    break;
            }
        }
    }

    // 新增方法：将扁平化的数据转换回嵌套结构
    private Dictionary<string, object> UnflattenJsonObject(Dictionary<string, string> flatData)
    {
        var result = new Dictionary<string, object>();

        foreach (var kvp in flatData)
        {
            var keys = kvp.Key.Split('.');
            var currentDict = result;

            for (var i = 0; i < keys.Length - 1; i++)
            {
                var key = keys[i];
                if (!currentDict.ContainsKey(key))
                {
                    var newDict = new Dictionary<string, object>();
                    currentDict[key] = newDict;
                    currentDict = newDict;
                }
                else if (currentDict[key] is Dictionary<string, object> dict)
                {
                    currentDict = dict;
                }
                else
                {
                    // 如果已存在但不是字典类型，创建新字典并替换
                    var newDict = new Dictionary<string, object>();
                    currentDict[key] = newDict;
                    currentDict = newDict;
                }
            }

            currentDict[keys[^1]] = kvp.Value ?? string.Empty;
        }

        return result;
    }

    private CultureInfo GetDefaultCulture()
    {
        var defaultCultureName = _setting.CurrentValue.DefaultCulture;

        try
        {
            return CultureInfo.GetCultureInfo(defaultCultureName);
        }
        catch (CultureNotFoundException)
        {
            _logger.LogWarning("Invalid default culture: {DefaultCultureName}, using zh", defaultCultureName);
            return CultureInfo.GetCultureInfo("zh");
        }
    }

    private IEnumerable<CultureInfo> GetSupportedCultures()
    {
        var supportedCultures = _setting.CurrentValue.SupportedCultures ?? ["zh", "en"];

        var cultures = new List<CultureInfo>();
        foreach (var cultureName in supportedCultures)
        {
            try
            {
                cultures.Add(CultureInfo.GetCultureInfo(cultureName));
            }
            catch (CultureNotFoundException ex)
            {
                _logger.LogWarning(ex, "Invalid supported culture: {CultureName}", cultureName);
            }
        }

        return cultures;
    }
}
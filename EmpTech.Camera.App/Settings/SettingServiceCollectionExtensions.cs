using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using EmpTech.Camera.App.Settings.WorkTime;
using EmpTech.Camera.App.Settings.BusinessType;
using EmpTech.Camera.App.Settings.IdentityAuth;

namespace EmpTech.Camera.App.Settings;

public static class SettingServiceCollectionExtensions
{
    public static void AddAppSettings(this IServiceCollection services)
    {
        // 注册 WorkTimeOption
        services.Configure<WorkTimeOption>(options =>
        {
            var workTimeOption = WorkTimeOption.LoadFromFile();
            options.Enable = workTimeOption.Enable;
            options.Periods = workTimeOption.Periods;
            options.ConfigFilePath = workTimeOption.ConfigFilePath;
        });
        
        // 注册 BusinessTypeOption
        services.Configure<BusinessTypeOption>(options =>
        {
            var businessTypeOption = BusinessTypeOption.LoadFromFile();
            options.Types = businessTypeOption.Types;
            options.ConfigFilePath = businessTypeOption.ConfigFilePath;
        });
        
        // 注册 IdentityAuthOption
        services.Configure<IdentityAuthOption>(options =>
        {
            var identityAuthOption = IdentityAuthOption.LoadFromFile();
            options.AuthMethods = identityAuthOption.AuthMethods;
            options.RequireBiometric = identityAuthOption.RequireBiometric;
            options.ConfigFilePath = identityAuthOption.ConfigFilePath;
        });
    }
    
    // 提供一个方法来更新配置并保存到文件
    public static void UpdateAndSaveWorkTimeOption(this IServiceCollection services, WorkTimeOption updatedOption)
    {
        updatedOption.SaveToFile();
    }
    
    public static void UpdateAndSaveBusinessTypeOption(this IServiceCollection services, BusinessTypeOption updatedOption)
    {
        updatedOption.SaveToFile();
    }
    
    public static void UpdateAndSaveIdentityAuthOption(this IServiceCollection services, IdentityAuthOption updatedOption)
    {
        updatedOption.SaveToFile();
    }
}
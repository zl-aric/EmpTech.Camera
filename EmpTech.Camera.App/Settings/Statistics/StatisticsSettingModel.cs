using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.App.Settings;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.Service.Logic;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Generic;
using System.Linq;

// 添加对 StatisticsService 命名空间中定义的类的引用
using AggregatedStatistics = EmpTech.Camera.Service.Logic.AggregatedStatistics;
using FlowStatistics = EmpTech.Camera.Service.Logic.FlowStatistics;
using PageDurationStats = EmpTech.Camera.Service.Logic.PageDurationStats;
using EventDurationStats = EmpTech.Camera.Service.Logic.EventDurationStats;
using AuthBusinessTypeStatistics = EmpTech.Camera.Service.Logic.AuthBusinessTypeStatistics;

namespace EmpTech.Camera.App.Settings.Statistics
{
    [Menu(3)]
    public partial class StatisticsSettingModel : ObservableObject
    {
        private StatisticsService _statisticsService;
        private IServiceProvider _serviceProvider;

        // [ObservableProperty] private ObservableCollection<DailyStatistics> dailyStatistics = new();

        // 新增聚合统计数据
        [ObservableProperty] private AggregatedStatistics aggregatedStatistics = new();

        // 时间范围选项
        [ObservableProperty] private DateRangeOption selectedDateRange = DateRangeOption.Today;

        // 自定义日期范围
        [ObservableProperty] private DateTimeOffset customStartDate = DateTime.Today.AddDays(-7);
        [ObservableProperty] private DateTimeOffset customEndDate = DateTime.Today;

        // 保留原有构造函数以支持依赖注入
        public StatisticsSettingModel(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
            _statisticsService = serviceProvider.GetRequiredService<StatisticsService>();
            _ = LoadStatisticsAsync();
        }

        public async Task LoadStatisticsAsync()
        {
            _statisticsService = _serviceProvider.GetRequiredService<StatisticsService>();

            // 根据选择的时间范围获取统计数据
            DateTime startDate, endDate;

            switch (SelectedDateRange)
            {
                case DateRangeOption.Today:
                    startDate = DateTime.Today;
                    endDate = DateTime.Today;
                    break;
                case DateRangeOption.LastWeek:
                    startDate = DateTime.Today.AddDays(-7);
                    endDate = DateTime.Today;
                    break;
                case DateRangeOption.LastMonth:
                    startDate = DateTime.Today.AddMonths(-1);
                    endDate = DateTime.Today;
                    break;
                case DateRangeOption.Custom:
                    startDate = CustomStartDate.DateTime;
                    endDate = CustomEndDate.DateTime;
                    break;
                default:
                    startDate = DateTime.Today;
                    endDate = DateTime.Today;
                    break;
            }

            // 计算聚合统计
            var aggregated = await _statisticsService.GetAggregatedStatisticsAsync(startDate, endDate);
            AggregatedStatistics = aggregated;
        }

        [RelayCommand]
        private async Task RefreshStatistics()
        {
            await LoadStatisticsAsync();
        }

        [RelayCommand]
        private void SelectDateRange(string range)
        {
            SelectedDateRange = range switch
            {
                "Today" => DateRangeOption.Today,
                "LastWeek" => DateRangeOption.LastWeek,
                "LastMonth" => DateRangeOption.LastMonth,
                "Custom" => DateRangeOption.Custom,
                _ => DateRangeOption.Today
            };

            // 自动刷新统计
            _ = LoadStatisticsAsync();
        }
    }

    // 时间范围选项枚举
    public enum DateRangeOption
    {
        Today,
        LastWeek,
        LastMonth,
        Custom
    }
}
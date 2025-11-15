using EmpTech.Camera.Data;
using EmpTech.Camera.Data.Enums;
using EmpTech.Camera.Service.Lifetime;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EmpTech.Camera.Service.Logic
{
    public class StatisticsService(IDbContextFactory<EmpTechDbContext> contextFactory) : ITransientService
    {
        /// <summary>
        /// 获取聚合统计数据
        /// </summary>
        /// <param name="startDate">开始日期</param>
        /// <param name="endDate">结束日期</param>
        /// <returns>聚合统计数据</returns>
        public async Task<AggregatedStatistics> GetAggregatedStatisticsAsync(DateTime startDate, DateTime endDate)
        {
            var context = await contextFactory.CreateDbContextAsync();

            // 确保日期范围正确
            var start = startDate.Date;
            var end = endDate.Date.AddDays(1); // 包含结束日期当天

            // 获取流程统计（只统计正常完成的流程的时长）
            var completedFlows = await context.BusinessFlows
                .Where(f => f.StartTime >= start && f.EndTime < end && f.FlowState == FlowStates.Completed)
                .ToListAsync();

            // 获取所有流程统计（用于数量统计）
            var allFlows = await context.BusinessFlows
                .Where(f => f.StartTime >= start && f.EndTime < end && f.FlowState != FlowStates.InProgress)
                .ToListAsync();

            // 获取页面访问统计
            var pageVisits = await context.PageVisits
                .Where(v => v.EnterTime >= start && v.LeaveTime < end)
                .ToListAsync();

            // 获取事件统计
            var pageEvents = await context.PageEvents
                .Where(e => e.EventStartTime >= start && e.EventEndTime < end)
                .ToListAsync();

            var aggregatedStats = new AggregatedStatistics
            {
                // 流程统计
                FlowStats = new FlowStatistics
                {
                    Total = allFlows.Count,
                    Completed = allFlows.Count(f => f.FlowState == FlowStates.Completed),
                    Failed = allFlows.Count(f => f.FlowState == FlowStates.Failed),
                    Cancelled = allFlows.Count(f => f.FlowState == FlowStates.AutoCancelled ||
                                                    f.FlowState == FlowStates.ManualCancelled),
                    MaxDuration = completedFlows.Any() ? completedFlows.Max(f => f.Duration) : 0,
                    MinDuration = completedFlows.Any() ? completedFlows.Min(f => f.Duration) : 0,
                    AvgDuration = completedFlows.Any() ? completedFlows.Average(f => f.Duration) : 0
                },
                // 按认证方式和业务类型组合统计
                AuthBusinessTypeStats = allFlows
                    .GroupBy(f => new { f.AuthType, f.BusinessType })
                    .Select(g => new AuthBusinessTypeStatistics
                    {
                        AuthType = g.Key.AuthType,
                        BusinessType = g.Key.BusinessType,
                        Total = g.Count(),
                        Completed = g.Count(f => f.FlowState == FlowStates.Completed),
                        Failed = g.Count(f => f.FlowState == FlowStates.Failed),
                        Cancelled = g.Count(f => f.FlowState == FlowStates.AutoCancelled ||
                                                 f.FlowState == FlowStates.ManualCancelled),
                        MaxDuration = g.Any(f => f.FlowState == FlowStates.Completed) ? 
                            g.Where(f => f.FlowState == FlowStates.Completed).Max(f => f.Duration) : 0,
                        MinDuration = g.Any(f => f.FlowState == FlowStates.Completed) ? 
                            g.Where(f => f.FlowState == FlowStates.Completed).Min(f => f.Duration) : 0,
                        AvgDuration = g.Any(f => f.FlowState == FlowStates.Completed) ? 
                            g.Where(f => f.FlowState == FlowStates.Completed).Average(f => f.Duration) : 0
                    })
                    .ToList(),
                // 页面统计（按页面名称分组）
                PageStats = pageVisits
                    .GroupBy(v => v.PageName)
                    .Select(g => new PageDurationStats
                    {
                        PageName = g.Key,
                        VisitCount = g.Count(),
                        MaxDuration = g.Max(v => v.Duration),
                        MinDuration = g.Min(v => v.Duration),
                        AvgDuration = g.Average(v => v.Duration)
                    })
                    .ToList(),
                // 事件统计（按事件名称分组）
                EventStats = pageEvents
                    .GroupBy(e => e.EventName)
                    .Select(g => new EventDurationStats
                    {
                        EventName = g.Key,
                        EventCount = g.Count(),
                        SuccessCount = g.Count(e => e.EventState == EventState.Success),
                        FailureCount = g.Count(e => e.EventState == EventState.Failure),
                        MaxDuration = g.Max(e => e.Duration),
                        MinDuration = g.Min(e => e.Duration),
                        AvgDuration = g.Average(e => e.Duration)
                    })
                    .ToList()
            };

            return aggregatedStats;
        }
    }

    public class DailyStatistics
    {
        public DateTime Date { get; set; }
        public int TotalFlows { get; set; }
        public int CompletedFlows { get; set; }
        public int FailedFlows { get; set; }
        public int CancelledFlows { get; set; }
        public int TotalPageVisits { get; set; }
        public int TotalEvents { get; set; }
        public int SuccessfulEvents { get; set; }
        public int FailedEvents { get; set; }

        // 修改完成率计算逻辑：只计算不包含取消的流程
        public double CompletionRate => (TotalFlows - CancelledFlows) > 0
            ? (double)CompletedFlows / (TotalFlows - CancelledFlows) * 100
            : 0;

        // 修改事件成功率计算逻辑：只计算不包含取消的事件
        public double SuccessRate => (TotalEvents - (TotalEvents - SuccessfulEvents - FailedEvents)) > 0
            ? (double)SuccessfulEvents / (SuccessfulEvents + FailedEvents) * 100
            : 0;

        // 新增流程取消率计算
        public double CancellationRate => TotalFlows > 0 ? (double)CancelledFlows / TotalFlows * 100 : 0;
    }

    // 聚合统计数据
    public class AggregatedStatistics
    {
        public FlowStatistics FlowStats { get; set; } = new();
        public List<AuthBusinessTypeStatistics> AuthBusinessTypeStats { get; set; } = new();
        public List<PageDurationStats> PageStats { get; set; } = new();
        public List<EventDurationStats> EventStats { get; set; } = new();
    }

    // 流程统计
    public class FlowStatistics
    {
        public int Total { get; set; }
        public int Completed { get; set; }
        public int Failed { get; set; }
        public int Cancelled { get; set; }
        public double MaxDuration { get; set; }
        public double MinDuration { get; set; }

        public double AvgDuration { get; set; }

        // 修改完成率计算逻辑：只计算不包含取消的流程
        public double CompletionRate => (Total - Cancelled) > 0 ? (double)Completed / (Total - Cancelled) * 100 : 0;

        // 新增流程取消率计算
        public double CancellationRate => Total > 0 ? (double)Cancelled / Total * 100 : 0;
    }

    // 认证方式和业务类型组合统计
    public class AuthBusinessTypeStatistics
    {
        public AuthType AuthType { get; set; }
        public BusinessType BusinessType { get; set; }
        public int Total { get; set; }
        public int Completed { get; set; }
        public int Failed { get; set; }
        public int Cancelled { get; set; }
        public double MaxDuration { get; set; }
        public double MinDuration { get; set; }
        public double AvgDuration { get; set; }

        // 完成率计算
        public double CompletionRate => (Total - Cancelled) > 0 ? (double)Completed / (Total - Cancelled) * 100 : 0;

        // 取消率计算
        public double CancellationRate => Total > 0 ? (double)Cancelled / Total * 100 : 0;
    }

    // 页面时长统计
    public class PageDurationStats
    {
        public string PageName { get; set; } = string.Empty;
        public double MaxDuration { get; set; }
        public double MinDuration { get; set; }
        public double AvgDuration { get; set; }
        public int VisitCount { get; set; }
    }

    // 事件时长统计
    public class EventDurationStats
    {
        public string EventName { get; set; } = string.Empty;
        public double MaxDuration { get; set; }
        public double MinDuration { get; set; }
        public double AvgDuration { get; set; }
        public int EventCount { get; set; }
        public int SuccessCount { get; set; }

        public int FailureCount { get; set; }

        // 修改事件成功率计算逻辑：只计算不包含取消的事件
        public double SuccessRate => (SuccessCount + FailureCount) > 0
            ? (double)SuccessCount / (SuccessCount + FailureCount) * 100
            : 0;
    }
}
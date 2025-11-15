using EmpTech.Camera.Data;
using EmpTech.Camera.Data.Entities;
using EmpTech.Camera.Data.Enums;
using EmpTech.Camera.Service.Lifetime;
using Microsoft.EntityFrameworkCore;

namespace EmpTech.Camera.Service.Logic;

public class BusinessFlowService(IDbContextFactory<EmpTechDbContext> contextFactory) : ITransientService
{
    /// <summary>
    /// 开始流程
    /// </summary>
    /// <param name="authType"></param>
    /// <param name="businessType"></param>
    /// <returns></returns>
    public async Task<long> StartFlowAsync(AuthType authType, BusinessType businessType)
    {
        var context = await contextFactory.CreateDbContextAsync();
        //清理非正常流程
        var invalidDatas = context.BusinessFlows.Where(r => r.FlowState == FlowStates.InProgress);
        foreach (var item in invalidDatas)
        {
            context.BusinessFlows.Remove(item);
        }

        //新的数据
        var newBusinessFlow = new BusinessFlow()
        {
            AuthType = authType,
            BusinessType = businessType,
            StartTime = DateTime.Now,
            EndTime = DateTime.Now,
            Duration = 0,
            FlowState = FlowStates.InProgress
        };
        await context.BusinessFlows.AddAsync(newBusinessFlow);
        await context.SaveChangesAsync();
        return newBusinessFlow.Id;
    }

    /// <summary>
    /// 更新认证方式
    /// </summary>
    /// <param name="flowId"></param>
    /// <param name="authType"></param>
    public async Task UpdateAuthTypeAsync(long flowId, AuthType authType)
    {
        var context = await contextFactory.CreateDbContextAsync();
        var businessFlow = await context.BusinessFlows.FirstOrDefaultAsync(r => r.Id == flowId);
        if (businessFlow != null)
        {
            businessFlow.AuthType = authType;
            await context.SaveChangesAsync();
        }
    }

    /// <summary>
    /// 取消流程
    /// </summary>
    /// <param name="flowId"></param>
    /// <param name="isManual"></param>
    public async Task CancelFlowAsync(long flowId, bool isManual)
    {
        var context = await contextFactory.CreateDbContextAsync();
        var flowItem = await context.BusinessFlows.FirstOrDefaultAsync(r => r.Id == flowId);
        if (flowItem is { FlowState: FlowStates.InProgress })
        {
            flowItem.EndTime = DateTime.Now;
            flowItem.Duration = (flowItem.EndTime - flowItem.StartTime).TotalSeconds;
            flowItem.FlowState = isManual ? FlowStates.ManualCancelled : FlowStates.AutoCancelled;
            await context.SaveChangesAsync();
        }
    }

    /// <summary>
    /// 结束流程
    /// </summary>
    /// <param name="flowId"></param>
    public async Task FinishFlowAsync(long flowId)
    {
        var context = await contextFactory.CreateDbContextAsync();
        var flowItem = await context.BusinessFlows.FirstOrDefaultAsync(r => r.Id == flowId);
        if (flowItem is { FlowState: FlowStates.InProgress })
        {
            flowItem.EndTime = DateTime.Now;
            flowItem.Duration = (flowItem.EndTime - flowItem.StartTime).TotalSeconds;
            flowItem.FlowState = FlowStates.Completed;
            await context.SaveChangesAsync();
        }
    }

    /// <summary>
    /// 流程失败
    /// </summary>
    /// <param name="flowId"></param>
    /// <param name="errorCode"></param>
    /// <param name="errorMessage"></param>
    public async Task FailFlowAsync(long flowId, string errorCode, string errorMessage)
    {
        var context = await contextFactory.CreateDbContextAsync();
        var flowItem = await context.BusinessFlows.FirstOrDefaultAsync(r => r.Id == flowId);
        if (flowItem is { FlowState: FlowStates.InProgress })
        {
            flowItem.EndTime = DateTime.Now;
            flowItem.Duration = (flowItem.EndTime - flowItem.StartTime).TotalSeconds;
            flowItem.FlowState = FlowStates.Failed;
            flowItem.ErrorCode = errorCode;
            flowItem.ErrorMessage = errorMessage;
            await context.SaveChangesAsync();
        }
    }

    /// <summary>
    /// 记录页面的进入
    /// </summary>
    /// <param name="flowId"></param>
    /// <param name="pageName"></param>
    /// <returns></returns>
    public async Task<long> RecordPageEnterAsync(long flowId, string pageName)
    {
        var context = await contextFactory.CreateDbContextAsync();
        var pageVisitRecord = new PageVisit
        {
            PageName = pageName,
            EnterTime = DateTime.Now,
            LeaveTime = DateTime.Now,
            Duration = 0,
            FlowId = flowId
        };
        context.PageVisits.Add(pageVisitRecord);
        await context.SaveChangesAsync();
        return pageVisitRecord.Id;
    }

    /// <summary>
    /// 更新页面离开的时候
    /// </summary>
    /// <param name="pageId"></param>
    public async Task UpdatePageLeaveAsync(long pageId)
    {
        var context = await contextFactory.CreateDbContextAsync();
        var enterItem = await context.PageVisits.FirstOrDefaultAsync(r => r.Id == pageId);
        if (enterItem != null)
        {
            enterItem.LeaveTime = DateTime.Now;
            enterItem.Duration = (enterItem.LeaveTime - enterItem.EnterTime).TotalSeconds;
            await context.SaveChangesAsync();
        }
    }

    /// <summary>
    /// 记录事件开始时间
    /// </summary>
    /// <param name="pageId"></param>
    /// <param name="eventName"></param>
    /// <returns></returns>
    public async Task<long> RecordEventStartAsync(long pageId, string eventName)
    {
        var context = await contextFactory.CreateDbContextAsync();
        var pageEvent = new PageEvent();
        pageEvent.PageId = pageId;
        pageEvent.EventName = eventName;
        pageEvent.EventEndTime = pageEvent.EventStartTime = DateTime.Now;
        pageEvent.EventState = EventState.InProgress;
        pageEvent.Duration = 0;
        context.PageEvents.Add(pageEvent);
        await context.SaveChangesAsync();
        return pageEvent.Id;
    }

    /// <summary>
    /// 更新事件结束时间
    /// </summary>
    /// <param name="eventId"></param>
    /// <param name="state"></param>
    /// <param name="errorCode"></param>
    /// <param name="errorMessage"></param>
    public async Task UpdateEventEndAsync(long eventId, EventState state, string? errorCode = null,
        string? errorMessage = null)
    {
        var context = await contextFactory.CreateDbContextAsync();
        var eventItem = await context.PageEvents.FirstOrDefaultAsync(r => r.Id == eventId);
        if (eventItem != null)
        {
            eventItem.EventState = state;
            eventItem.EventEndTime = DateTime.Now;
            eventItem.Duration = (eventItem.EventEndTime - eventItem.EventStartTime).TotalSeconds;
            eventItem.ErrorCode = errorCode;
            eventItem.ErrorMessage = errorMessage;
            await context.SaveChangesAsync();
        }
    }
}
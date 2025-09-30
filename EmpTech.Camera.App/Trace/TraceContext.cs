using System;
using System.Diagnostics;
using System.Threading;
using Serilog;

namespace EmpTech.Camera.App.Trace;

public class TraceContext : ITraceContext
{
    private static readonly ActivitySource ActivitySource = new("Camera.Flow");
    private static readonly AsyncLocal<Activity?> _current = new();

    public Activity? CurrentActivity => _current.Value;

    public Activity StartNewFlow()
    {
        // 每次新流程创建新的根 Activity（新的 TraceId）
        var activity = ActivitySource.StartActivity(
            $"Flow",
            ActivityKind.Internal,
            parentContext: default // new trace root
        );

        if (activity == null)
        {
            return default;
        }

        _current.Value = activity;

        Log.Information("Started new flow| TraceId={TraceId}", activity!.TraceId);
        return activity;
    }

    public void EndFlow()
    {
        if (_current.Value is { } current)
        {
            Log.Information("End flow | TraceId={TraceId}", current.TraceId);
            current.Stop();
        }

        _current.Value = null;
    }
}
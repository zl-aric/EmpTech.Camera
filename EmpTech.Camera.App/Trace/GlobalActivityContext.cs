using System.Diagnostics;
using System.Threading;

namespace EmpTech.Camera.App.Trace;

public static class GlobalActivityContext
{
    public static readonly ActivitySource ActivitySource = new("Camera.Trace");
    private static readonly AsyncLocal<Activity?> _current = new();

    public static Activity? Current
    {
        get => _current.Value;
        set => _current.Value = value;
    }

    public static void Set(Activity? activity)
    {
        _current.Value = activity;
        Activity.Current = activity; // ⚡ 同步更新系统的 Activity.Current
    }

    public static void StartRootActivity()
    {
        var rootActivity = ActivitySource.StartActivity("RootActivity");
        Set(rootActivity);
    }

    public static void StartSubActivity()
    {
        var parentContext = Current?.Context ?? default;
        var subActivity = ActivitySource.StartActivity("SubActivity", ActivityKind.Internal, parentContext);
        Set(subActivity);
    }
}
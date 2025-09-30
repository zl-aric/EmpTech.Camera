using System.Diagnostics;

namespace EmpTech.Camera.App.Trace;

public interface ITraceContext
{
    Activity? CurrentActivity { get; }
    Activity StartNewFlow();
    void EndFlow();
}
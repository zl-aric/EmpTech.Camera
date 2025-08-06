using EmpTech.Camera.Utils.Exceptions;

namespace EmpTech.Camera.Utils.Extension;

public static class TaskExtensions
{
    public static async Task<T> WithTimeOutAsync<T>(this Task<T> task, int timeout)
    {
        var delayTask = Task.Delay(timeout);
        var completedTask = await Task.WhenAny(task, delayTask);
        if (completedTask == delayTask)
            throw new TimeoutException();
        return await task;
    }
    
    public static async Task<T> WithDisTimeOutAsync<T>(this Task<T> task, int timeout)
    {
        var delayTask = Task.Delay(timeout);
        var completedTask = await Task.WhenAny(task, delayTask);
        if (completedTask == delayTask)
            throw new DisWebSocketTimeOutException();
        return await task;
    }
}
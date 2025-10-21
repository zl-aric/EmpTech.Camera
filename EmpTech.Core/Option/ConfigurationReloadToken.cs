using Microsoft.Extensions.Primitives;

namespace EmpTech.Core.Option;

public class ConfigurationReloadToken : IChangeToken
{
    private readonly FileSystemWatcher? _watcher;
    private event Action? _changeCallback;
    private bool _hasChanged;

    private DateTime _lastChange = DateTime.MinValue;
    private const int DebounceMilliseconds = 200;

    public ConfigurationReloadToken(string filePath)
    {
        if (!File.Exists(filePath)) return;

        var directory = Path.GetDirectoryName(filePath);
        var fileName = Path.GetFileName(filePath);

        if (string.IsNullOrEmpty(directory) || !Directory.Exists(directory)) return;

        _watcher = new FileSystemWatcher(directory, fileName)
        {
            NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.Size,
            EnableRaisingEvents = true
        };

        _watcher.Changed += OnFileChanged;
    }

    private void OnFileChanged(object sender, FileSystemEventArgs e)
    {
        var now = DateTime.Now;
        if ((now - _lastChange).TotalMilliseconds < DebounceMilliseconds) return;
        _lastChange = now;
        _hasChanged = true;
        _changeCallback?.Invoke();
    }

    public bool HasChanged => _hasChanged;
    public bool ActiveChangeCallbacks => true;

    public IDisposable RegisterChangeCallback(Action<object?> callback, object? state)
    {
        _changeCallback += wrapped;
        return new DisposableAction(() => _changeCallback -= wrapped);
        void wrapped() => callback(state);
    }

    private class DisposableAction(Action action) : IDisposable
    {
        public void Dispose() => action();
    }
}
using System;
using System.Buffers;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.Utils;

namespace EmpTech.Camera.App.Controls;

public partial class ForeignerPassportInputControl : UserControl, IDisposable
{
    private const int MaxLength = 18;
    private readonly char[] _buffer = ArrayPool<char>.Shared.Rent(MaxLength);
    private int _position;
    private bool _disposed;

    public ForeignerPassportInputControl()
    {
        InitializeComponent();
        Array.Clear(_buffer, 0, MaxLength);
    }

    // 添加依赖属性代替普通属性
    public static readonly StyledProperty<string> NoProperty =
        AvaloniaProperty.Register<MainlandResidentsIdCardInputControl, string>(nameof(No));

    public string No
    {
        get => GetValue(NoProperty);
        set => SetValue(NoProperty, value);
    }

    [RelayCommand]
    private void Input(string c)
    {
        if (_position >= MaxLength) return;
        _buffer[_position++] = c.AsSpan()[0];
        No = new string(_buffer.AsSpan(0, _position));
    }

    [RelayCommand]
    private void Clear()
    {
        if (_position <= 0) return;
        _buffer[--_position] = '\0';
        No = _position > 0
            ? new string(_buffer.AsSpan(0, _position))
            : string.Empty;
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            ArrayPool<char>.Shared.Return(_buffer);
            _disposed = true;
        }

        GC.SuppressFinalize(this);
    }

    ~ForeignerPassportInputControl() => Dispose();
}
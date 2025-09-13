using System;
using System.Buffers;
using System.Globalization;
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Markup.Xaml;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Enums;
using EmpTech.Camera.Utils;

namespace EmpTech.Camera.App.Controls;

public partial class AdminPassportControl : UserControl, IDisposable
{
    private readonly char[] _buffer = ArrayPool<char>.Shared.Rent(MaxLength);
    private int _position;
    private bool _disposed;
    private const int MaxLength = 16;
    private const string Prefix = "EMP@";
    private const int ValidMinutes = 5;

    private TextBox? _partNo;

    public AdminPassportControl()
    {
        InitializeComponent();
        Array.Clear(_buffer, 0, MaxLength);
    }

    public static readonly StyledProperty<string> PassportProperty =
        AvaloniaProperty.Register<IdCardInputControl, string>(nameof(Passport));

    public string Passport
    {
        get => GetValue(PassportProperty);
        set => SetValue(PassportProperty, value);
    }

    public static readonly StyledProperty<bool?> IsValidProperty =
        AvaloniaProperty.Register<IdCardInputControl, bool?>(nameof(IsValid));

    public bool? IsValid
    {
        get => GetValue(IsValidProperty);
        private set => SetValue(IsValidProperty, value);
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _partNo = this.FindControl<TextBox>("PART_Passport");
    }

    private void ClearClass()
    {
        _partNo?.Classes.Remove("in-progress");
        _partNo?.Classes.Remove("completed");
        _partNo?.Classes.Remove("valid");
        _partNo?.Classes.Remove("invalid");
    }

    private void SetClass(string state)
    {
        _partNo?.Classes.Add(state);
    }


    [RelayCommand]
    private void Input(string c)
    {
        if (_position >= MaxLength) return;

        _buffer[_position++] = c.AsSpan()[0];
        Passport = new string(_buffer.AsSpan(0, _position));
        IsValid = ValidatePassword();
        UpdateTextBoxState();
    }

    private void UpdateTextBoxState()
    {
        if (_partNo == null)
            return;

        ClearClass();
        if (_position != 0)
        {
            SetClass(IsValid switch
            {
                true => "valid", //校验成功
                false => "invalid", //校验失败
                _ => "in-progress" // 输入完成但未校验
            });
        }
    }

    private bool? ValidatePassword()
    {
        var password = this.Passport;
        if (string.IsNullOrWhiteSpace(password) || password.Length != MaxLength)
            return null;

        if (!password.StartsWith(Prefix, StringComparison.Ordinal))
            return false;

        var timePart = password.Substring(Prefix.Length); // 后 12 位
        if (!DateTime.TryParseExact(timePart, "yyyyMMddHHmm",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var parsedTime))
        {
            return false;
        }

        var diff = Math.Abs((DateTime.Now - parsedTime).TotalMinutes);
        return diff <= ValidMinutes;
    }

    [RelayCommand]
    private void Clear()
    {
        if (_position <= 0) return;
        _buffer[--_position] = '\0';
        Passport = _position > 0
            ? new string(_buffer.AsSpan(0, _position))
            : string.Empty;
        IsValid = null;
        UpdateTextBoxState();
    }

    [RelayCommand]
    private void ClearAll()
    {
        if (_position <= 0) return;
        while (_position > 0)
        {
            _buffer[--_position] = '\0';
        }

        Passport = string.Empty;
        IsValid = null;
        UpdateTextBoxState();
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

    ~AdminPassportControl() => Dispose();
}
using System;
using System.Buffers;
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Markup.Xaml;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Enums;
using EmpTech.Camera.Utils;

namespace EmpTech.Camera.App.Controls;

public partial class OtherInputControl : UserControl, IDisposable
{
    private readonly char[] _buffer = ArrayPool<char>.Shared.Rent(MaxLength);
    private int _position;
    private bool _disposed;
    private const int PassportMinLength = 8;
    private const int PassportMaxLength = 14;
    private const int MaxLength = 14;
    private const int HKAndMacaoPermitLength = 9;
    private const int TWPermitLength = 8;

    private TextBox? _partNo;

    // 香港：中国籍 或 非中国籍
    private static readonly Regex HKRegex = new Regex(@"^(?:H[0-9]{8}|HA[0-9]{7})$");

    // 澳门：中国籍 或 非中国籍
    private static readonly Regex MacauRegex = new Regex(@"^(?:M[0-9]{8}|MA[0-9]{7})$");

    // 台胞证（新版常见，8 位数字）
    private static readonly Regex TWRegex = new Regex(@"^[0-9]{8}$");

    public OtherInputControl()
    {
        InitializeComponent();
        Array.Clear(_buffer, 0, MaxLength);
    }

    public static readonly StyledProperty<OtherInputType> InputTypeProperty =
        AvaloniaProperty.Register<OtherInputControl, OtherInputType>(nameof(InputType));

    public OtherInputType InputType
    {
        get => GetValue(InputTypeProperty);
        set => SetValue(InputTypeProperty, value);
    }

    public static readonly StyledProperty<string> NoProperty =
        AvaloniaProperty.Register<IdCardInputControl, string>(nameof(No));

    public string No
    {
        get => GetValue(NoProperty);
        set => SetValue(NoProperty, value);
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
        _partNo = this.FindControl<TextBox>("PART_No");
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

    private bool ValidateIsMaxLimit()
    {
        return InputType switch
        {
            OtherInputType.Passport when _position >= PassportMaxLength => true,
            OtherInputType.HKAndMacaoPermit when _position >= HKAndMacaoPermitLength => true,
            OtherInputType.TWPermit when _position >= TWPermitLength => true,
            _ => false
        };
    }

    [RelayCommand]
    private void Input(string c)
    {
        if (ValidateIsMaxLimit()) return;

        _buffer[_position++] = c.AsSpan()[0];
        No = new string(_buffer.AsSpan(0, _position));
        IsValid = ValidateNo();
        UpdateTextBoxState();
    }

    private bool IsStillInputing()
    {
        return InputType switch
        {
            OtherInputType.Passport when _position < PassportMinLength => true,
            OtherInputType.HKAndMacaoPermit when _position < HKAndMacaoPermitLength => true,
            OtherInputType.TWPermit when _position < TWPermitLength => true,
            _ => false
        };
    }

    private void UpdateTextBoxState()
    {
        if (_partNo == null)
            return;

        ClearClass();
        if (IsStillInputing())
        {
            SetClass("in-progress");
        }
        else
        {
            SetClass(IsValid switch
            {
                true => "valid", //校验成功
                false => "invalid", //校验失败
                _ => "completed" // 输入完成但未校验
            });
        }
    }

    private bool? ValidateNo()
    {
        return InputType switch
        {
            OtherInputType.Passport when _position is >= PassportMinLength and <= PassportMaxLength =>
                No.Length is >= PassportMinLength and <= PassportMaxLength,
            OtherInputType.HKAndMacaoPermit when _position == HKAndMacaoPermitLength => HKRegex.IsMatch(No) ||
                MacauRegex.IsMatch(No),
            OtherInputType.TWPermit when _position == TWPermitLength => TWRegex.IsMatch(No),
            _ => null
        };
    }

    [RelayCommand]
    private void Clear()
    {
        if (_position <= 0) return;
        _buffer[--_position] = '\0';
        No = _position > 0
            ? new string(_buffer.AsSpan(0, _position))
            : string.Empty;
        IsValid = ValidateNo();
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

    ~OtherInputControl() => Dispose();
}
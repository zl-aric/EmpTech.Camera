using System;
using System.Buffers;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.Utils;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.Camera.App.Controls;

public partial class IdCardInputControl : UserControl, IDisposable
{
    private const int MaxLength = 18;
    private readonly char[] _buffer = ArrayPool<char>.Shared.Rent(MaxLength);
    private int _position;
    private bool _disposed;
    private readonly ILocalizationService? _languageService;
    private TextBox? _part1;
    private TextBox? _part2;
    private TextBox? _part3;


    public IdCardInputControl()
    {
        InitializeComponent();
        Array.Clear(_buffer, 0, MaxLength);
        _languageService = App.Services?.GetService<ILocalizationService>();
    }

    // 添加依赖属性代替普通属性
    public static readonly StyledProperty<string> IdCardNoProperty =
        AvaloniaProperty.Register<IdCardInputControl, string>(nameof(IdCardNo));

    public static readonly StyledProperty<bool?> IsIdCardValidProperty =
        AvaloniaProperty.Register<IdCardInputControl, bool?>(nameof(IsIdCardValid));
    
    public bool? IsIdCardValid
    {
        get => GetValue(IsIdCardValidProperty);
        private set => SetValue(IsIdCardValidProperty, value);
    }

    public string IdCardNo
    {
        get => GetValue(IdCardNoProperty);
        set => SetValue(IdCardNoProperty, value);
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        _part1 = this.FindControl<TextBox>("PART_Part1") as TextBox;
        _part2 = this.FindControl<TextBox>("PART_Part2") as TextBox;
        _part3 = this.FindControl<TextBox>("PART_Part3") as TextBox;
    }

    private void SyncToParts()
    {
        var current = IdCardNo ?? string.Empty;

        if (_part1 != null)
            _part1.Text = current.Length > 6 ? current[..6] : current;

        if (_part2 != null)
            _part2.Text = current.Length > 14 ? current.Substring(6, 8) :
                current.Length > 6 ? current[6..] : string.Empty;

        if (_part3 != null)
            _part3.Text = current.Length > 14 ? current[14..] : string.Empty;
    }

    private void ClearClass()
    {
        _part1?.Classes.Remove("in-progress");
        _part1?.Classes.Remove("completed");
        _part1?.Classes.Remove("valid");
        _part1?.Classes.Remove("invalid");
        
        _part2?.Classes.Remove("in-progress");
        _part2?.Classes.Remove("completed");
        _part2?.Classes.Remove("valid");
        _part2?.Classes.Remove("invalid");
        
        _part3?.Classes.Remove("in-progress");
        _part3?.Classes.Remove("completed");
        _part3?.Classes.Remove("valid");
        _part3?.Classes.Remove("invalid");
    }

    private void SetClass(TextBox tb, string state)
    {
        tb.Classes.Add(state);
    }

    private void UpdateTextBoxState()
    {
        if (_part1 == null || _part2 == null || _part3 == null)
            return;

        if (_position < MaxLength)
        {
            switch (_position)
            {
                case 0:
                    ClearClass();
                    break;
                case < 6:
                    ClearClass();
                    SetClass(_part1, "in-progress");
                    break;
                case < 14:
                    ClearClass();
                    SetClass(_part2, "in-progress");
                    break;
                default:
                    ClearClass();
                    SetClass(_part3, "in-progress");
                    break;
            }
        }
        else if (IsIdCardValid == true)
        {
            // 校验成功
            SetClass(_part1, "valid");
            SetClass(_part2, "valid");
            SetClass(_part3, "valid");
        }
        else if (IsIdCardValid == false)
        {
            // 校验失败
            SetClass(_part1, "invalid");
            SetClass(_part2, "invalid");
            SetClass(_part3, "invalid");
        }
        else
        {
            // 输入完成但未校验
            SetClass(_part1, "completed");
            SetClass(_part2, "completed");
            SetClass(_part3, "completed");
        }
    }


    [RelayCommand]
    private void Input(string c)
    {
        if (_position >= MaxLength) return;

        _buffer[_position++] = c.AsSpan()[0];
        IdCardNo = new string(_buffer.AsSpan(0, _position));
        if (_position == MaxLength)
        {
            // 调用身份证校验方法
            var valid = EmpTechUnity.ValidateIdCard(IdCardNo);
            IsIdCardValid = valid;
        }
        else
        {
            IsIdCardValid = null; // 输入未完成
        }

        SyncToParts();
        UpdateTextBoxState();
    }

    [RelayCommand]
    private void Clear()
    {
        if (_position <= 0) return;
        _buffer[--_position] = '\0';
        IdCardNo = _position > 0
            ? new string(_buffer.AsSpan(0, _position))
            : string.Empty;
        IsIdCardValid = null;
        SyncToParts();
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

    ~IdCardInputControl() => Dispose();
}
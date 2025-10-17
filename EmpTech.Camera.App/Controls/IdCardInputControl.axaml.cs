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
    private int _globalCaret;
    private bool _disposed;

    private readonly ILocalizationService? _languageService;
    private TextBox? _part1;
    private TextBox? _part2;
    private TextBox? _part3;
    private TextBox? _activePart;

    public IdCardInputControl()
    {
        InitializeComponent();
        Array.Clear(_buffer, 0, MaxLength);
        _languageService = App.Services?.GetService<ILocalizationService>();
    }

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

        _part1 = this.FindControl<TextBox>("PART_Part1");
        _part2 = this.FindControl<TextBox>("PART_Part2");
        _part3 = this.FindControl<TextBox>("PART_Part3");

        // 点击时记录当前活动输入框和光标位置
        void AttachFocusHandler(TextBox part, int offset)
        {
            part.PointerPressed += (_, __) =>
            {
                _activePart = part;
                _globalCaret = offset + part.CaretIndex;
            };
            part.GotFocus += (_, __) =>
            {
                _activePart = part;
                _globalCaret = offset + part.CaretIndex;
            };
            part.PropertyChanged += (_, args) =>
            {
                if (args.Property == TextBox.CaretIndexProperty && _activePart == part)
                {
                    _globalCaret = offset + part.CaretIndex;
                }
            };
        }

        if (_part1 != null) AttachFocusHandler(_part1, 0);
        if (_part2 != null) AttachFocusHandler(_part2, 6);
        if (_part3 != null) AttachFocusHandler(_part3, 14);
    }

    private void EnsureActivePart()
    {
        if (_activePart != null) return;

        if (_position < 6 && _part1 != null)
            _activePart = _part1;
        else if (_position < 14 && _part2 != null)
            _activePart = _part2;
        else if (_part3 != null)
            _activePart = _part3;

        _globalCaret = _position;
    }

    private void SyncToParts()
    {
        var current = IdCardNo ?? string.Empty;

        if (_part1 != null)
            _part1.Text = current.Length > 6 ? current[..6] : current;

        if (_part2 != null)
            _part2.Text = current.Length > 14 ? current.Substring(6, 8)
                : current.Length > 6 ? current[6..] : string.Empty;

        if (_part3 != null)
            _part3.Text = current.Length > 14 ? current[14..] : string.Empty;

        // ✅ 同步光标位置（不抢焦点）
        if (_activePart == _part1 && _part1 != null)
            _part1.CaretIndex = Math.Clamp(_globalCaret, 0, _part1.Text?.Length ?? 0);
        else if (_activePart == _part2 && _part2 != null)
            _part2.CaretIndex = Math.Clamp(_globalCaret - 6, 0, _part2.Text?.Length ?? 0);
        else if (_activePart == _part3 && _part3 != null)
            _part3.CaretIndex = Math.Clamp(_globalCaret - 14, 0, _part3.Text?.Length ?? 0);
    }

    private void ClearClass()
    {
        if (_part1 == null || _part2 == null || _part3 == null) return;

        foreach (var tb in new[] { _part1, _part2, _part3 })
        {
            tb.Classes.Remove("in-progress");
            tb.Classes.Remove("completed");
            tb.Classes.Remove("valid");
            tb.Classes.Remove("invalid");
        }
    }

    private void SetClass(TextBox tb, string state)
    {
        tb.Classes.Add(state);
    }

    private void UpdateTextBoxState()
    {
        if (_part1 == null || _part2 == null || _part3 == null)
            return;

        ClearClass();

        if (_position < MaxLength)
        {
            if (_position < 6)
                SetClass(_part1, "in-progress");
            else if (_position < 14)
                SetClass(_part2, "in-progress");
            else
                SetClass(_part3, "in-progress");
        }
        else if (IsIdCardValid == true)
        {
            SetClass(_part1, "valid");
            SetClass(_part2, "valid");
            SetClass(_part3, "valid");
        }
        else if (IsIdCardValid == false)
        {
            SetClass(_part1, "invalid");
            SetClass(_part2, "invalid");
            SetClass(_part3, "invalid");
        }
        else
        {
            SetClass(_part1, "completed");
            SetClass(_part2, "completed");
            SetClass(_part3, "completed");
        }
    }

    [RelayCommand]
    private void Input(string c)
    {
        if (_position >= MaxLength) return;
        EnsureActivePart();

        int insertIndex = Math.Clamp(_globalCaret, 0, _position);

        // 插入字符（右移）
        for (int i = _position; i > insertIndex; i--)
            _buffer[i] = _buffer[i - 1];

        _buffer[insertIndex] = c[0];
        _position++;
        _globalCaret = insertIndex + 1;

        IdCardNo = new string(_buffer.AsSpan(0, _position));
        IsIdCardValid = _position == MaxLength ? EmpTechUnity.ValidateIdCard(IdCardNo) : null;

        SyncToParts();
        UpdateTextBoxState();
    }

    [RelayCommand]
    private void Clear()
    {
        if (_position <= 0) return;
        EnsureActivePart();

        if (_globalCaret <= 0) return;
        int deleteIndex = _globalCaret - 1;

        // 删除字符（左移）
        for (int i = deleteIndex; i < _position - 1; i++)
            _buffer[i] = _buffer[i + 1];

        _position--;
        _buffer[_position] = '\0';
        _globalCaret = deleteIndex;

        IdCardNo = new string(_buffer.AsSpan(0, _position));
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

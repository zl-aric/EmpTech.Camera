﻿﻿﻿﻿﻿﻿using System;
using System.Buffers;
using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.Utils;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.Camera.App.Controls;

public partial class MainlandResidentsIdCardInputControl : UserControl, IDisposable
{
    private const int MaxLength = 18;
    private readonly char[] _buffer = ArrayPool<char>.Shared.Rent(MaxLength);
    private int _position;
    private bool _disposed;
    private readonly ILocalizationService? _languageService;

    public MainlandResidentsIdCardInputControl()
    {
        InitializeComponent();
        Array.Clear(_buffer, 0, MaxLength);
        _languageService = App.Services?.GetService<ILocalizationService>();
    }

    // 添加依赖属性代替普通属性
    public static readonly StyledProperty<string> IdCardNoProperty =
        AvaloniaProperty.Register<MainlandResidentsIdCardInputControl, string>(nameof(IdCardNo));

    public static readonly StyledProperty<string> IdCardNoShowTextProperty =
        AvaloniaProperty.Register<MainlandResidentsIdCardInputControl, string>(nameof(IdCardNoShowText));

    public static readonly StyledProperty<bool?> IsIdCardValidProperty =
        AvaloniaProperty.Register<MainlandResidentsIdCardInputControl, bool?>(nameof(IsIdCardValid));

    public static readonly StyledProperty<string> ErorrTextProperty =
        AvaloniaProperty.Register<MainlandResidentsIdCardInputControl, string>(nameof(ErrorText), "");

    public string ErrorText
    {
        get => GetValue(ErorrTextProperty);
        private set => SetValue(ErorrTextProperty, value);
    }

    public bool? IsIdCardValid
    {
        get => GetValue(IsIdCardValidProperty);
        private set => SetValue(IsIdCardValidProperty, value);
    }

    public string IdCardNoShowText
    {
        get => GetValue(IdCardNoShowTextProperty);
        set => SetValue(IdCardNoShowTextProperty, value);
    }

    public string IdCardNo
    {
        get => GetValue(IdCardNoProperty);
        set => SetValue(IdCardNoProperty, value);
    }

    [RelayCommand]
    private void Input(string c)
    {
        if (_position >= MaxLength) return;

        _buffer[_position++] = c.AsSpan()[0];
        IdCardNo = new string(_buffer.AsSpan(0, _position));
        IdCardNoShowText = EmpTechUnity.EncodeIdCardNo(IdCardNo);

        if (_position == MaxLength)
        {
            // 调用身份证校验方法
            var valid = EmpTechUnity.ValidateIdCard(IdCardNo); // 你自己实现这个方法
            IsIdCardValid = valid;
            if (!valid)
                IdCardNoShowText = IdCardNo;
            ErrorText = !valid ? (_languageService?.GetString("AuthError.IdCard") ?? "AuthError.IdCard") : string.Empty;
        }
        else
        {
            IsIdCardValid = null; // 输入未完成
            ErrorText = string.Empty;
        }
    }

    [RelayCommand]
    private void Clear()
    {
        if (_position <= 0) return;
        _buffer[--_position] = '\0';
        IdCardNo = _position > 0
            ? new string(_buffer.AsSpan(0, _position))
            : string.Empty;
        IdCardNoShowText = EmpTechUnity.EncodeIdCardNo(IdCardNo);
        IsIdCardValid = null;
        ErrorText = string.Empty;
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

    ~MainlandResidentsIdCardInputControl() => Dispose();
}
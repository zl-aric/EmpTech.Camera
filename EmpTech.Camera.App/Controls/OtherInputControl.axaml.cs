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

namespace EmpTech.Camera.App.Controls
{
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
            AvaloniaProperty.Register<OtherInputControl, string>(nameof(No));

        public string No
        {
            get => GetValue(NoProperty);
            set => SetValue(NoProperty, value);
        }

        public static readonly StyledProperty<bool?> IsValidProperty =
            AvaloniaProperty.Register<OtherInputControl, bool?>(nameof(IsValid));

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
            if (_partNo == null)
                return;

            if (ValidateIsMaxLimit())
                return;

            int caretIndex = _partNo.CaretIndex;

            // 向后移动字符，为新字符腾出位置
            for (int i = _position; i > caretIndex; i--)
            {
                _buffer[i] = _buffer[i - 1];
            }

            // 插入新字符
            _buffer[caretIndex] = c.AsSpan()[0];
            _position++;

            // 更新绑定值
            No = new string(_buffer.AsSpan(0, _position));
            IsValid = ValidateNo();
            UpdateTextBoxState();

            // 更新光标位置
            _partNo.CaretIndex = caretIndex + 1;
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
                    true => "valid",
                    false => "invalid",
                    _ => "completed"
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
            if (_partNo == null || _position <= 0)
                return;

            int caretIndex = _partNo.CaretIndex;

            // 如果光标在开头，无法删除
            if (caretIndex == 0)
                return;

            // 向前删除光标前一个字符
            for (int i = caretIndex - 1; i < _position - 1; i++)
            {
                _buffer[i] = _buffer[i + 1];
            }

            _position--;
            _buffer[_position] = '\0';

            No = new string(_buffer.AsSpan(0, _position));
            IsValid = ValidateNo();
            UpdateTextBoxState();

            // 更新光标位置
            _partNo.CaretIndex = Math.Max(0, caretIndex - 1);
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
}

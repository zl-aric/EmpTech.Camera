using System;
using System.Globalization;
using System.IO;
using Avalonia.Data.Converters;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace EmpTech.Camera.App.Converters
{
    public class StringToBitmapConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is not string path || string.IsNullOrWhiteSpace(path))
                return null;

            try
            {
                // 1. avares 资源路径
                if (path.StartsWith("avares://", StringComparison.OrdinalIgnoreCase))
                {
                    var uri = new Uri(path);
                    using var stream = AssetLoader.Open(uri);
                    return new Bitmap(stream);
                }

                // 2. Base64 字符串
                if (IsBase64String(path))
                {
                    var bytes = System.Convert.FromBase64String(path);
                    using var ms = new MemoryStream(bytes);
                    return new Bitmap(ms);
                }

                // 3. 绝对路径
                if (Path.IsPathRooted(path) && File.Exists(path))
                {
                    return new Bitmap(path);
                }

                // 4. 相对路径（相对于应用启动目录）
                var relativePath = Path.Combine(AppContext.BaseDirectory, path);
                return File.Exists(relativePath) ? new Bitmap(relativePath) : null;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }

        private bool IsBase64String(string s)
        {
            // 移除可能的 data:image/jpeg;base64, 前缀
            if (s.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
            {
                int commaIndex = s.IndexOf(',');
                if (commaIndex >= 0)
                    s = s[(commaIndex + 1)..];
            }

            // Base64 长度必须是 4 的倍数
            s = s.Trim();
            return (s.Length % 4 == 0) && System.Convert.TryFromBase64String(s, new Span<byte>(new byte[s.Length]), out _);
        }
    }
}

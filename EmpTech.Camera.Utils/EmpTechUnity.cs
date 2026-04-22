using System.Text.RegularExpressions;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using SkiaSharp;
using ZXing;
using ZXing.SkiaSharp.Rendering;

namespace EmpTech.Camera.Utils
{
    /// <summary>
    /// 加密助手
    /// </summary>
    public class EmpTechUnity
    {
        /// <summary>
        /// 默认系统账号
        /// </summary>
        public const string SystemUser = "SystemUser";
        //出入境蓝底
        public const string ExitAndEntryBluePhotoType = "ExitAndEntry_Blue";
        //出入境
        public const string ExitAndEntryPhotoType = "ExitAndEntry";
        //身份证
        public const string IDCardPhotoType = "IDCard";
        //驾驶证
        public const string DriverLicensePhotoType = "DriverLicense";
        //社保卡
        public const string SocialSecurityPhotoType = "SocialSecurity";
        //母片
        public const string MasterPhotoType = "CSJOrgPhoto";

        public static bool ValidateIdCard(string idCard)
        {
            if (string.IsNullOrEmpty(idCard) || idCard.Length != 18)
            {
                return false;
            }

            // 验证前17位是否为数字
            for (var i = 0; i < 17; i++)
            {
                if (!char.IsDigit(idCard[i]))
                {
                    return false;
                }
            }

            // 验证最后一位是否为数字或X/x
            var lastChar = idCard[17];
            if (!(char.IsDigit(lastChar) || lastChar == 'X' || lastChar == 'x'))
            {
                return false;
            }

            var birthDateStr = idCard.Substring(6, 8);
            var isDate = DateTime.TryParseExact(birthDateStr, "yyyyMMdd", null,
                System.Globalization.DateTimeStyles.None, out var birthDate);
            if (!isDate)
                return false;
            // 验证生日是否合理（不能是未来日期）
            if (birthDate > DateTime.Today)
            {
                return false;
            }

            // 计算校验码
            int[] weights = { 7, 9, 10, 5, 8, 4, 2, 1, 6, 3, 7, 9, 10, 5, 8, 4, 2 };
            char[] checkCodes = { '1', '0', 'X', '9', '8', '7', '6', '5', '4', '3', '2' };

            var sum = 0;
            for (var i = 0; i < 17; i++)
            {
                sum += (idCard[i] - '0') * weights[i];
            }

            var mod = sum % 11;
            var correctCheckCode = checkCodes[mod];

            // 比较校验码（不区分大小写）
            return char.ToUpperInvariant(lastChar) == correctCheckCode;
        }

        /// <summary>
        /// 通用脱敏方法
        /// </summary>
        /// <param name="input">原始字符串</param>
        /// <param name="maskChar">掩码字符，默认 * </param>
        /// <param name="prefixLength">保留前几位</param>
        /// <param name="suffixLength">保留后几位</param>
        /// <returns>脱敏后的字符串</returns>
        public static string MaskString(string input, int prefixLength = 0, int suffixLength = 0, char maskChar = '*')
        {
            if (string.IsNullOrEmpty(input)) return input;

            if (input.Length <= prefixLength + suffixLength)
                return new string(maskChar, input.Length);

            string prefix = input.Substring(0, prefixLength);
            string suffix = input.Substring(input.Length - suffixLength);
            string mask = new string(maskChar, input.Length - prefixLength - suffixLength);

            return prefix + mask + suffix;
        }

        /// <summary>
        /// 姓名脱敏
        /// </summary>
        public static string MaskName(string name)
        {
            if (string.IsNullOrEmpty(name)) return name;

            int len = name.Length;

            if (len == 1)
                return "*";
            else if (len == 2)
                return name[0] + "*";
            else
                return name[0] + new string('*', len - 2) + name[len - 1];
        }

        /// <summary>
        /// 手机号脱敏
        /// </summary>
        public static string MaskMobile(string mobile)
        {
            return MaskString(mobile, 3, 4);
        }

        /// <summary>
        /// 身份证号脱敏
        /// </summary>
        public static string MaskIDCard(string id)
        {
            return MaskString(id, 4, 4);
        }

        /// <summary>
        /// 邮箱脱敏（保留前1位+域名，其他用*）
        /// </summary>
        public static string MaskEmail(string email)
        {
            if (string.IsNullOrEmpty(email)) return email;

            int atIndex = email.IndexOf('@');
            if (atIndex <= 1) return "*" + email.Substring(atIndex);

            string prefix = email.Substring(0, 1);
            string mask = new string('*', atIndex - 1);
            string domain = email.Substring(atIndex);

            return prefix + mask + domain;
        }

        public static (int Age, bool IsMan) Parse(string idCard)
        {
            // 验证身份证号码长度
            if (idCard.Length != 18)
            {
                throw new ArgumentException("身份证号码必须是18位");
            }

            var gender = ParseIsMan(idCard);
            var age = ParseAge(idCard);
            return (age, gender);
        }

        /// <summary>
        /// 解析性别（第17位，索引16）
        /// </summary>
        private static bool ParseIsMan(string idCard)
        {
            var genderChar = idCard[16];

            // 转换为数字
            var genderDigit = genderChar - '0';

            // 奇数男性，偶数女性
            return genderDigit % 2 == 1 ? true : false;
        }

        /// <summary>
        /// 解析年龄（第7-14位为出生日期）
        /// </summary>
        private static int ParseAge(string idCard)
        {
            // 提取出生日期字符串（YYYYMMDD格式）
            var birthDateStr = idCard.Substring(6, 8);

            // 解析出生日期
            if (!DateTime.TryParseExact(birthDateStr, "yyyyMMdd",
                    null, System.Globalization.DateTimeStyles.None, out var birthDate))
            {
                throw new ArgumentException("身份证中的出生日期格式错误");
            }

            // 计算年龄
            var today = DateTime.Today;
            var age = today.Year - birthDate.Year;

            // 如果今年还没过生日，年龄减1
            if (birthDate > today.AddYears(-age))
            {
                age--;
            }

            return age;
        }

        /// <summary>
        /// 分片
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="source"></param>
        /// <param name="size"></param>
        /// <returns></returns>
        public static IEnumerable<List<T>> Partition<T>(List<T> source, int size)
        {
            for (int i = 0; i < source.Count; i += size)
            {
                yield return source.GetRange(i, Math.Min(size, source.Count - i));
            }
        }

        public static Bitmap GenerateQRCode(string content, int width = 300, int height = 300)
        {
            var writer = new BarcodeWriter<SKBitmap>
            {
                Format = BarcodeFormat.QR_CODE,
                Options = new ZXing.Common.EncodingOptions
                {
                    Width = width,
                    Height = height,
                    Margin = 0,
                    PureBarcode = true
                },
                Renderer = new SKBitmapRenderer()
            };

            var skBitmap = writer.Write(content);
            skBitmap = CropWhiteEdges(skBitmap);

            using var image = SKImage.FromBitmap(skBitmap);
            using var data = image.Encode(SKEncodedImageFormat.Png, 100);

            using var ms = new MemoryStream(data.ToArray());
            return new Bitmap(ms);
        }
        
        public static Bitmap GenerateBarcode(string content, int width = 300, int height = 100)
        {
            var writer = new BarcodeWriter<SKBitmap>
            {
                Format = BarcodeFormat.CODE_128,
                Options = new ZXing.Common.EncodingOptions
                {
                    Width = width,
                    Height = height,
                    Margin = 0,
                    PureBarcode = true
                },
                Renderer = new SKBitmapRenderer()
            };

            var skBitmap = writer.Write(content);
            skBitmap = CropWhiteEdges(skBitmap);

            using var image = SKImage.FromBitmap(skBitmap);
            using var data = image.Encode(SKEncodedImageFormat.Png, 100);

            using var ms = new MemoryStream(data.ToArray());
            return new Bitmap(ms);
        }

        public static void RunOnUIThread(Action action)
        {
            if (Dispatcher.UIThread.CheckAccess())
                action();
            else
                Dispatcher.UIThread.Post(action);
        }
        
        private static SKBitmap CropWhiteEdges(SKBitmap bitmap)
        {
            int top = 0, bottom = bitmap.Height - 1, left = 0, right = bitmap.Width - 1;

            // 找顶部边界
            for (var y = 0; y < bitmap.Height; y++)
            {
                var hasBlack = false;
                for (var x = 0; x < bitmap.Width; x++)
                {
                    if (bitmap.GetPixel(x, y).Red >= 255) continue;
                    hasBlack = true;
                    break;
                }

                if (!hasBlack) continue;
                top = y;
                break;
            }

            // 找底部边界
            for (var y = bitmap.Height - 1; y >= 0; y--)
            {
                var hasBlack = false;
                for (var x = 0; x < bitmap.Width; x++)
                {
                    if (bitmap.GetPixel(x, y).Red >= 255) continue;
                    hasBlack = true;
                    break;
                }

                if (!hasBlack) continue;
                bottom = y;
                break;
            }

            // 左右边界
            for (var x = 0; x < bitmap.Width; x++)
            {
                var hasBlack = false;
                for (var y = 0; y < bitmap.Height; y++)
                {
                    if (bitmap.GetPixel(x, y).Red >= 255) continue;
                    hasBlack = true;
                    break;
                }

                if (!hasBlack) continue;
                left = x;
                break;
            }

            for (var x = bitmap.Width - 1; x >= 0; x--)
            {
                var hasBlack = false;
                for (var y = 0; y < bitmap.Height; y++)
                {
                    if (bitmap.GetPixel(x, y).Red >= 255) continue;
                    hasBlack = true;
                    break;
                }

                if (!hasBlack) continue;
                right = x;
                break;
            }

            var newWidth = right - left + 1;
            var newHeight = bottom - top + 1;

            var cropped = new SKBitmap(newWidth, newHeight);

            var subset = new SKRectI(left, top, right + 1, bottom + 1);
            bitmap.ExtractSubset(cropped, subset);

            return cropped;
        }
        
        /// <summary>
        /// 根据Base64字符串检测图片格式
        /// </summary>
        private static string DetectImageFormat(string base64String)
        {
            if (string.IsNullOrEmpty(base64String))
                return ".jpg";

            // 检查Base64字符串开头的标识
            if (base64String.StartsWith("/9j/") || base64String.StartsWith("iVBORw0KGgo"))
                return ".jpg";
            else if (base64String.StartsWith("iVBORw0KGgo"))
                return ".png";
            else if (base64String.StartsWith("R0lGODlh"))
                return ".gif";
            else if (base64String.StartsWith("Qk2"))
                return ".bmp";
            else
                return ".jpg"; // 默认格式
        }

        /// <summary>
        /// 保存Base64图片到本地
        /// </summary>
        /// <param name="base64String">Base64字符串</param>
        /// <param name="directoryPath">保存目录</param>
        /// <param name="fileName">文件名（不包含扩展名）</param>
        /// <returns>保存的文件完整路径</returns>
        public static string SaveBase64Image(string base64String, string directoryPath, string fileName = "")
        {
            try
            {
                // 清理Base64字符串
                var cleanBase64 = CleanBase64String(base64String);

                if (string.IsNullOrEmpty(cleanBase64))
                    throw new ArgumentException("Base64字符串无效");

                // 确保目录存在
                if (!Directory.Exists(directoryPath))
                    Directory.CreateDirectory(directoryPath);

                // 生成文件名
                if (string.IsNullOrEmpty(fileName))
                    fileName = $"image_{DateTime.Now:yyyyMMddHHmmssfff}";

                // 检测图片格式并添加扩展名
                var fileExtension = DetectImageFormat(cleanBase64);
                var filePath = Path.Combine(directoryPath, fileName + fileExtension);

                // 避免文件名冲突
                var counter = 1;
                while (File.Exists(filePath))
                {
                    var tempFileName = $"{fileName}_{counter}{fileExtension}";
                    filePath = Path.Combine(directoryPath, tempFileName);
                    counter++;
                }

                // 转换为字节数组并保存
                var imageBytes = Convert.FromBase64String(cleanBase64);
                File.WriteAllBytes(filePath, imageBytes);

                Console.WriteLine($"图片已保存到: {filePath}");
                return filePath;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"保存图片时出错: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// 清理Base64字符串，移除前缀和空格
        /// </summary>
        private static string CleanBase64String(string base64String)
        {
            if (string.IsNullOrEmpty(base64String))
                return base64String;

            // 移除data:image/*;base64,前缀
            if (base64String.Contains(","))
            {
                base64String = base64String.Split(',')[1];
            }

            // 移除所有空白字符
            return Regex.Replace(base64String, @"\s+", "");
        }
    }
}
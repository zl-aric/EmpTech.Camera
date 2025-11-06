using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Extensions.Logging;

namespace EmpTech.LicenseVerification
{
    public class LicenseParserLibWrapper : ILicenseValidator
    {
        private static ILogger<LicenseParserLibWrapper> _staticLogger;

        public LicenseParserLibWrapper(ILogger<LicenseParserLibWrapper> logger)
        {
            _staticLogger = logger;
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate void ProgressCallbackC(int percent, bool success, IntPtr message);

        // 导入 DLL 中的 ParseLicenseFile
        [DllImport("LicenseParserLib", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern int ParseLicenseFile(
            string filePath,
            ProgressCallbackC callback,
            int maxThreads
        );

        // 进度回调函数
        public static void ProgressCallback(int percent, bool success, IntPtr message)
        {
            var msg = UTF8ToLocal(message);
            _staticLogger?.LogInformation("{Percent}%\t{Status} {Message}", percent, success ? "[OK]" : "[FAIL]", msg);
        }

        public static string UTF8ToLocal(IntPtr ptr)
        {
            if (ptr == IntPtr.Zero) return "";

            // 先获取 UTF-8 原始字节长度（以 \0 结尾）
            var len = 0;
            while (Marshal.ReadByte(ptr, len) != 0) len++;

            // 复制 UTF-8 原始字节
            var buffer = new byte[len];
            Marshal.Copy(ptr, buffer, 0, len);

            // 用 UTF-8 解码成 .NET 字符串
            return Encoding.UTF8.GetString(buffer);
        }

        /// <summary>
        /// 自动搜索当前目录下的所有 .lic 文件并验证
        /// </summary>
        /// <param name="maxThreads">并行线程数（默认 4）</param>
        /// <returns>若所有文件验证成功返回 true，否则 false</returns>
        public bool ValidateLicenseFile(int maxThreads = 4)
        {
            var currentDir = AppContext.BaseDirectory;
            var licenseFiles = Directory.GetFiles(currentDir, "*.lic");

            if (licenseFiles.Length == 0)
            {
                _staticLogger?.LogWarning("未找到任何 .lic 许可证文件，路径：{Path}", currentDir);
                return false;
            }

            _staticLogger?.LogInformation("共发现 {Count} 个许可证文件，开始验证...", licenseFiles.Length);

            // 按“最后写入时间”倒序排序（最新的在前）
            var orderedFiles = licenseFiles
                .OrderByDescending(File.GetLastWriteTime)
                .ToArray();
            
            //只要验证通过一个即可
            ProgressCallbackC callback = new(ProgressCallback);

            foreach (var fullPath in orderedFiles)
            {
                var file = Path.GetFileName(fullPath);
                _staticLogger?.LogInformation("🔍 正在验证许可证文件: {File}", fullPath);
                var result = ParseLicenseFile(file, callback, maxThreads);
                if (result == 0)
                {
                    _staticLogger?.LogInformation("许可证验证成功: {File}", fullPath);
                    return true;
                }

                _staticLogger?.LogInformation("许可证验证失败: {File}", fullPath);
            }

            return false;
        }
    }
}
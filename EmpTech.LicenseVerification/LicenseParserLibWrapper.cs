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

        public bool ValidateLicenseFile(string filePath, int maxThreads = 4)
        {
            ProgressCallbackC callbackC = new(ProgressCallback);
            var result = ParseLicenseFile(filePath, callbackC, maxThreads);
            return result == 0;
        }
    }
}
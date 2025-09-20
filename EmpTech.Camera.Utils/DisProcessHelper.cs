using System.Diagnostics;
using System.Runtime.InteropServices;

namespace EmpTech.Camera.Utils
{
    /// <summary>
    /// 进程服务
    /// </summary>
    public class ProcessHelper
    {
        /// <summary>
        /// 启动指定的进程，如果已有同名进程则先杀掉
        /// </summary>
        /// <param name="processName">进程名称或路径</param>
        /// <param name="arguments">启动参数</param>
        public static void ReStartProcess(string processName, string arguments = "")
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                KillWindowsProcess(processName);
                StartWindowsProcess(processName, arguments);
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                KillLinuxProcess(processName);
                StartLinuxProcess(processName, arguments);
            }
            else
            {
                throw new PlatformNotSupportedException("当前操作系统不支持该服务");
            }
        }

        #region Windows

        private static void StartWindowsProcess(string processName, string arguments)
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = processName,
                Arguments = arguments,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            using var process = Process.Start(startInfo);
        }

        private static void KillWindowsProcess(string processName)
        {
            // 如果传入的是路径，则取文件名
            var name = Path.GetFileNameWithoutExtension(processName);
            var processes = Process.GetProcessesByName(name);
            foreach (var process in processes)
            {
                try
                {
                    process.Kill(true); // true表示杀掉子进程
                    process.WaitForExit();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"无法结束进程 {process.ProcessName}: {ex.Message}");
                }
            }
        }

        #endregion

        #region Linux

        private static void StartLinuxProcess(string processName, string arguments)
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = "/bin/bash",
                Arguments = $"-c \"{processName} {arguments}\"",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            using var process = Process.Start(startInfo);
        }

        private static void KillLinuxProcess(string processName)
        {
            try
            {
                // Linux下用 pkill 杀掉进程
                var startInfo = new ProcessStartInfo
                {
                    FileName = "/bin/bash",
                    Arguments = $"-c \"pkill -f {processName}\"",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };

                using var process = Process.Start(startInfo);
                process?.WaitForExit();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"无法结束Linux进程 {processName}: {ex.Message}");
            }
        }

        #endregion
    }
}
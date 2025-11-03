using Serilog;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace EmpTech.Camera.Utils
{
    /// <summary>
    /// 跨平台进程服务工具类
    /// </summary>
    public class ProcessHelper
    {
        /// <summary>
        /// 重启指定进程或服务。
        /// 在 Windows 上：结束同名进程后重新启动。
        /// </summary>
        /// <param name="processName">Windows: 可执行文件路径或进程名；Linux: start.local 的路径</param>
        /// <param name="arguments">启动参数（可选）</param>
        public static void ReStartDisServiceOnWindows(string processName, string arguments = "")
        {
            KillWindowsProcess(processName);
            StartWindowsProcess(processName, arguments);
        }

        #region Windows 实现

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
            var name = Path.GetFileNameWithoutExtension(processName);
            var processes = Process.GetProcessesByName(name);
            foreach (var process in processes)
            {
                try
                {
                    process.Kill(true);
                    process.WaitForExit();
                    Console.WriteLine($"已结束进程: {process.ProcessName} (PID {process.Id})");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"无法结束进程 {process.ProcessName}: {ex.Message}");
                }
            }
        }

        #endregion Windows 实现

        #region Linux 实现

        /// <summary>
        /// 在 Linux 上执行 stop.sh → start.local
        /// </summary>
        public static void ReStartDisServiceOnLinux(string processName, string arguments = "")
        {
            // 获取脚本所在目录
            var dir = Path.GetDirectoryName(Path.GetFullPath(processName)) ?? ".";

            // 1️⃣ 执行 stop.sh
            RunBashCommandSync($"cd {dir} && chmod +x stop.sh && ./stop.sh");

            // 2️⃣ 执行 start.local
            RunBashCommandSync($"cd {dir} && chmod +x start.local && ./start.local {arguments}");
        }

        public static void RunLinuxShellSync(string fullPath, string arguments = "")
        {
            var dir = Path.GetDirectoryName(fullPath) ?? ".";
            var fileName = Path.GetFileName(fullPath);
            RunBashCommandSync($"cd {dir} && chmod +x {fileName} && ./{fileName} {arguments}");
        }
        
        public static void RunLinuxShellDetached(string fullPath, string arguments = "")
        {
            var dir = Path.GetDirectoryName(fullPath) ?? ".";
            var fileName = Path.GetFileName(fullPath);
            RunBashCommandDetached($"cd {dir} && chmod +x {fileName} && ./{fileName} {arguments}");
        }

        /// <summary>
        /// 同步执行
        /// </summary>
        private static void RunBashCommandSync(string command)
        {
            Log.Logger.Information($"正在执行命令：{command}");

            var startInfo = new ProcessStartInfo
            {
                FileName = "/bin/bash",
                Arguments = $"-c \"{command}\"",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            using var process = Process.Start(startInfo);
            if (process == null)
            {
                Log.Logger.Information("无法启动 bash 进程。");
                return;
            }

            string output = process.StandardOutput.ReadToEnd();
            string error = process.StandardError.ReadToEnd();
            process.WaitForExit();

            if (!string.IsNullOrWhiteSpace(output))
            {
                Log.Logger.Information(output.Trim());
            }

            if (!string.IsNullOrWhiteSpace(error))
            {
                Log.Logger.Error(error.Trim());
            }
        }
        
        /// <summary>
        /// 后台执行
        /// </summary>
        private static void RunBashCommandDetached(string command)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "/bin/bash",
                Arguments = $"-c \"{command} > /dev/null 2>&1 &\"",
                UseShellExecute = false,
                CreateNoWindow = true
            });
        }

        #endregion Linux 实现
    }
}
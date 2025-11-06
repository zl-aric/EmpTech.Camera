using Serilog;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace EmpTech.Camera.Utils
{
    /// <summary>
    /// 跨平台进程服务工具类
    /// </summary>
    public static class ProcessHelper
    {
        #region Public Methods

        /// <summary>
        /// 检查 DIS 是否已经启动
        /// </summary>
        /// <returns>返回 true 表示 DIS 正在运行</returns>
        public static bool CheckDIS()
        {
            try
            {
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {
                    return CheckWindowsProcess("EmpDIS");
                }
                else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                {
                    var output = RunBashCommandSyncWithOutput("pgrep -f EmpDIS");
                    return !string.IsNullOrWhiteSpace(output);
                }
                else
                {
                    Log.Logger.Warning("当前平台不支持 CheckDIS");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "CheckDIS 出错");
                return false;
            }
        }

        /// <summary>
        /// 在 Windows 上重启指定进程
        /// </summary>
        public static void ReStartDisServiceOnWindows(string processPath, string arguments = "")
        {
            KillWindowsProcess(processPath);
            StartWindowsProcess(processPath, arguments);
        }

        /// <summary>
        /// 在 Linux 上重启 DIS 服务（stop.sh -> start.local）
        /// </summary>
        public static void ReStartDisServiceOnLinux(string serviceScriptPath, string arguments = "")
        {
            var dir = Path.GetDirectoryName(Path.GetFullPath(serviceScriptPath)) ?? ".";
            RunLinuxShellSync(Path.Combine(dir, "stop.sh"));
            RunLinuxShellSync(Path.Combine(dir, "start.local"), arguments);
        }

        /// <summary>
        /// 同步执行 Linux 脚本
        /// </summary>
        public static void RunLinuxShellSync(string fullPath, string arguments = "")
        {
            var dir = Path.GetDirectoryName(fullPath) ?? ".";
            var fileName = Path.GetFileName(fullPath);
            RunBashCommandSync($"cd {dir} && chmod +x {fileName} && ./{fileName} {arguments}");
        }

        /// <summary>
        /// 后台执行 Linux 脚本
        /// </summary>
        public static void RunLinuxShellDetached(string fullPath, string arguments = "")
        {
            var dir = Path.GetDirectoryName(fullPath) ?? ".";
            var fileName = Path.GetFileName(fullPath);
            RunBashCommandDetached($"cd {dir} && chmod +x {fileName} && ./{fileName} {arguments}");
        }

        #endregion

        #region Windows Implementation

        private static bool CheckWindowsProcess(string processName)
        {
            var processes = Process.GetProcessesByName(processName);
            return processes.Length > 0;
        }

        private static void StartWindowsProcess(string processPath, string arguments)
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = processPath,
                Arguments = arguments,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };
            using var process = Process.Start(startInfo);
            Log.Logger.Information($"已启动进程: {processPath} {arguments}");
        }

        private static void KillWindowsProcess(string processPath)
        {
            var processName = Path.GetFileNameWithoutExtension(processPath);
            var processes = Process.GetProcessesByName(processName);
            foreach (var process in processes)
            {
                try
                {
                    process.Kill(true);
                    process.WaitForExit();
                    Log.Logger.Information($"已结束进程: {process.ProcessName} (PID {process.Id})");
                }
                catch (Exception ex)
                {
                    Log.Logger.Error(ex, $"无法结束进程 {process.ProcessName}");
                }
            }
        }

        #endregion

        #region Linux Implementation

        private static string RunBashCommandSyncWithOutput(string command)
        {
            Log.Logger.Information($"执行 Bash 命令: {command}");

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
                Log.Logger.Warning("无法启动 bash 进程");
                return string.Empty;
            }

            string output = process.StandardOutput.ReadToEnd().Trim();
            string error = process.StandardError.ReadToEnd().Trim();
            process.WaitForExit();

            if (!string.IsNullOrWhiteSpace(output))
                Log.Logger.Information(output);

            if (!string.IsNullOrWhiteSpace(error))
                Log.Logger.Error(error);

            return output;
        }

        private static void RunBashCommandSync(string command) => RunBashCommandSyncWithOutput(command);

        private static void RunBashCommandDetached(string command)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "/bin/bash",
                Arguments = $"-c \"{command} > /dev/null 2>&1 &\"",
                UseShellExecute = false,
                CreateNoWindow = true
            });
            Log.Logger.Information($"后台执行 Bash 命令: {command}");
        }

        #endregion
    }
}
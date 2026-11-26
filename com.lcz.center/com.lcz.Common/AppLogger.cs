using Serilog;
using System;
using System.Collections.Generic;
using System.Text;

namespace com.lcz.Common
{
    public static class AppLogger
    {
        private static bool _init = false;
        private static readonly object _lock = new object();

        public const int RetainedDays = 30;

        public static string LogDirectory = AppPaths.LogDir;
        public static void Init()
        {
            if (_init == true) return;

            lock (_lock)
            {
                if (_init == true) return;

                Log.Logger = new LoggerConfiguration()
                    .MinimumLevel.Debug()//后面改成information
                    .WriteTo.File(
                        path: Path.Combine(LogDirectory, "app-.log"),
                        rollingInterval: RollingInterval.Day,
                        retainedFileCountLimit: RetainedDays,
                        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
                    .CreateLogger();

                _init = true;
            }
            Information("========== 应用程序启动 ==========");
        }
        private static void EnsureInit()
        {
            if (!_init) Init();
        }

        public static void Debug(string message, params object[] args)
        {
            EnsureInit();
            if (args != null && args.Length > 0) Log.Debug(message, args);
            else Log.Debug(message);
        }

        public static void Information(string message, params object[] args)
        {
            EnsureInit();
            if (args != null && args.Length > 0) Log.Information(message, args);
            else Log.Information(message);
        }

        public static void Warning(string message, params object[] args)
        {
            EnsureInit();
            if (args != null && args.Length > 0) Log.Warning(message, args);
            else Log.Warning(message);
        }

        public static void Error(string message, params object[] args)
        {
            EnsureInit();
            if (args != null && args.Length > 0) Log.Error(message, args);
            else Log.Error(message);
        }

        public static void Error(Exception ex, string message, params object[] args)
        {
            EnsureInit();
            if (args != null && args.Length > 0)
                Log.Error(ex, message, args);
            else
                Log.Error(ex, message);
        }

        public static void Close()
        {
            if (!_init) return;
            Information("========== 应用程序退出 ==========");
            Log.CloseAndFlush();
            _init = false;
        }
    }
}

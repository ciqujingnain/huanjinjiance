using com.lcz.Common;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace com.lcz.UI
{
    public static class GlobalException
    {
        //private static bool _shown = false;
        private static DateTime _lastShown = DateTime.MinValue;
        private static void Handle(string tag, Exception? ex)
        {
            
            if (ex == null) return;
            AppLogger.Error(ex, "[{Tag}] 未处理异常：{Msg}", tag, ex.Message);
            //if (_shown)  return;
            if ((DateTime.Now - _lastShown).TotalSeconds < 10) return;
            try
            {
                _lastShown = DateTime.Now;
                MessageBox.Show(
                    "程序发生了未处理的错误：" + Environment.NewLine + Environment.NewLine
                    + ex.Message + Environment.NewLine + Environment.NewLine
                    + "详细信息已记录到运行目录的 Logs 文件夹。",
                    "程序错误",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                    //_shown = true;
            }
            catch { }
        }
        public static void Register()
        {
            Application.ThreadException += (s, e) => Handle("UI线程", e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (s, e) => Handle("非UI线程", e.ExceptionObject as Exception);
            TaskScheduler.UnobservedTaskException += (s, e) => { Handle("后台任务", e.Exception); e.SetObserved(); };
        }
    }
}

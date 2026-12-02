using com.lcz.Common;
using com.lcz.DAL;
using System.Net.Quic;

namespace com.lcz.UI
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            AppLogger.Init();//初始化路径
            GlobalException.Register();//全局异常处理
            DbMigrator.Run();//建表
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            var login = new FrmLog();
            var result = login.ShowDialog();
            if (result != DialogResult.OK)
            {
                AppLogger.Information("有用户取消登录");
                AppLogger.Close();
                return;
            }
            Application.Run(new FrmMain());
            AppLogger.Close();
        }
    }
}
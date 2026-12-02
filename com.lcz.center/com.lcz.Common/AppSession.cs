using System;

namespace com.lcz.Common
{
    public static class AppSession
    {
        public static string UserName { get; private set; } = "";//用户名

        public static int Role { get; private set; }//0:操作员；1：管理员

        public static bool IsAdmin => (Role == 1);//是否为管理员，用于判断

        public static void SetUser(string name, int role)//我觉得该改改，以后想想怎么改。。。这里以后加个错误窗口
        {

            if (string.IsNullOrWhiteSpace(name))
            {
                AppLogger.Warning("用户名为空或null");
                return;
            }

            UserName = name;
            Role = role;
        }
        public static void Clear()
        {
            UserName = "";
            Role = 0;
        }
    }
}

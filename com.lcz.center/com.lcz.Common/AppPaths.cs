using System;
using System.Collections.Generic;
using System.Text;

namespace com.lcz.Common
{
    public static class AppPaths
    {
        public static string BaseDir => AppContext.BaseDirectory;
        public static string ConfigDir
        {
            get { return Path.Combine(BaseDir, "ConfigFiles"); }
            }

        public static string LogDir
        {
            get { return Path.Combine(BaseDir, "Logs"); }
        }
        public static string DataDir
        {
            get { return Path.Combine(BaseDir, "Data"); }
        }

        public static void EnsureAll() {
            Directory.CreateDirectory(ConfigDir);
            Directory.CreateDirectory(LogDir);
            Directory.CreateDirectory(DataDir);
        }

        //public string ConfigDir
        //{
        //    get;
        //}
    }
    }

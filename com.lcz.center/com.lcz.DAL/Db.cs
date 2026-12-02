using com.lcz.Common;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Text;
using com.lcz.Common;

namespace com.lcz.DAL
{
    public class Db
    {
        public static SQLiteConnection Open()
        {
            AppPaths.EnsureAll();
            var conn = new SQLiteConnection("Data Source=" + AppPaths.DataDir + "\\DeviceDBase.sqlite"+";Version=3;");
            conn.Open();
            ExecPragma(conn, "PRAGMA journal_mode=WAL;");
            ExecPragma(conn, "PRAGMA busy_timeout=3000;");
            ExecPragma(conn, "PRAGMA synchronous=NORMAL;");
            return conn;
        }
        private static void ExecPragma(SQLiteConnection conn, string sql)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            cmd.ExecuteNonQuery();
        }
    }
}

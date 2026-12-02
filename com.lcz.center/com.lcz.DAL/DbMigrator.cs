using System;
using System.Collections.Generic;
using System.Text;
using System.Data.SQLite;
using com.lcz.Common;

namespace com.lcz.DAL
{
    public static class DbMigrator
    {
        private static bool TableExists(SQLiteConnection conn, string table)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name=@name";
            cmd.Parameters.AddWithValue("@name", table);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }
        public static void Run()
        {
            using var conn = Db.Open();
            using var tran = conn.BeginTransaction();
            foreach (var t in Schema.AllTableslist)
            {
                if (!TableExists(conn, t.Name))

                {
                    AppLogger.Information("首次创建表{list}", t.Name);
                }
                else
                {
                    AppLogger.Information("已建立表{list}，不再创立新表", t.Name);
                    continue;//以后有时间改成每个表都查，后面加列看着整
                }
                using var cmd = conn.CreateCommand();
                cmd.Transaction = tran;
                cmd.CommandText = t.DDL;
                cmd.ExecuteNonQuery();
                if (!TableExists(conn, t.Name))

                {
                    AppLogger.Information("表{list}已建立", t.Name);
                }
                else
                {
                    AppLogger.Information("表{list}生成错误", t.Name);
                }
                
            }
            using var check = conn.CreateCommand();//如果初始文件没有管理员自己建一个
            check.CommandText = "SELECT COUNT(*) FROM UserInfo";
            object v = check.ExecuteScalar();
            int n = Convert.ToInt32(v);
            if (n>0)
            {
                return;
            }
            else
            {
                check.CommandText = "INSERT INTO UserInfo (UserName, UserPwd, Role)"+"VALUES ('admin', '123456', 1)";
                check.ExecuteNonQuery() ;
            }    
            tran.Commit();
        }
    }
}

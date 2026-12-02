using com.lcz.Models;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace com.lcz.DAL
{
    public class UserDal
    {
        public static UserInfo? Login(string userName, string userPwd)
        {
            using var conn = Db.Open();
            using var cmd = conn.CreateCommand();

            cmd.CommandText =
                "SELECT UserId, UserName, UserPwd, Role FROM UserInfo " +
                "WHERE UserName=@n AND UserPwd=@p";

            cmd.Parameters.AddWithValue("@n", userName);
            cmd.Parameters.AddWithValue("@p", userPwd);

            using var reader = cmd.ExecuteReader();

            if(!reader.Read())
            {
                return null;
            }
            else 
            {
                return new UserInfo
                {
                    UserId = Convert.ToInt32(reader["UserId"]),
                    UserName = reader["UserName"].ToString(),
                    UserPwd = Convert.ToString(reader["UserPwd"]),
                    Role = Convert.ToInt32(reader["Role"])
                };
            }
        }
    }
}

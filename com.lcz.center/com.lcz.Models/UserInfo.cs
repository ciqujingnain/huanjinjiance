using System;
using System.Collections.Generic;
using System.Text;

namespace com.lcz.Models
{
    public class UserInfo
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string UserPwd { get; set; }
        public int Role { get; set; }
    }

    public class OperationLog
    {
        public int OperationLogId { get; set; }
        public string UserName { get; set; }
        public string Action { get; set; }
        public DateTime OperTime { get; set; }
        public string Target { get; set; }
        public string Result { get; set; }
        public string Module { get; set; }
        public string Detail { get; set; }
    }
    public class AlarmEvent
    {
        public int AlarmEventId { get; set; }
        public string DeviceName { get; set; }
        public int DeviceNo { get; set; }
        public DateTime Time { get; set; }
        public string UserName { get; set; }
        public string Parameter { get; set; }
        public double Minnum { get; set; }
        public double Maxnum { get; set; }
        public double Errornum { get; set; }//实时数据
        public double MaxErrornum { get; set; }//记载的最大错误数据
        public DateTime RecoverTime { get; set; }
        public int Status { get; set; }//此时什么状态
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace com.lcz.Models
{
    public enum CommState
    {
        Disconnected,   //未连接：停止监控，或从未连上,一般默认第一个要是无意义或默认状态，因为没赋值时给的就是0（第一个）
        Connecting,       // 连接中
        Connected,      //已连接
        Reconnecting,   //断线后正在自动重连
        Failed          //连续重连失败（仍在后台重试）
    }
}

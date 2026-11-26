using System;
using System.Collections.Generic;
using System.Text;

namespace com.lcz.Models
{
    public class DeviceSample
    {
        public int DeviceNo {  get; set; }
        public bool IsConnected { get; set; }
        public double Temperature {  get; set; }
        public double Humidity {  get; set; }
        public double Power {  get; set; }
        public double Load {  get; set; }
    }
}

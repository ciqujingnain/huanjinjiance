using System;
using System.Collections.Generic;
using System.Text;

namespace com.lcz.Models
{
    public class SampleBatch
    {
        public long Seq
        {
            get;set;
        }
        public DateTime Ts { get; set; } = DateTime.Now;//记录的时间
        public List<DeviceSample> Devices { get; set;} = new List<DeviceSample>();
    }
}

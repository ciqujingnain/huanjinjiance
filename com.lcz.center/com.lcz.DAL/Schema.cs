using System;
using System.Collections.Generic;
using System.Text;

namespace com.lcz.DAL
{
    public class Schema
    {
        public const string CreateUserInfo = @"
        CREATE TABLE IF NOT EXISTS UserInfo
        (
         UserId INTEGER PRIMARY KEY AUTOINCREMENT,
         UserName TEXT NOT NULL UNIQUE,
         UserPwd TEXT NOT NULL,
         Role INTEGER NOT NULL DEFAULT 0
        );
        ";
        public const string CreateOperationLog = @"
CREATE TABLE IF NOT EXISTS OperationLog
(
OperationLogId INTEGER PRIMARY KEY AUTOINCREMENT,
UserName TEXT NOT NULL,
Action TEXT NOT NULL,
OperTime TEXT NOT NULL,
Target TEXT NOT NULL,
Result TEXT NOT NULL,
Module TEXT NOT NULL,
Detail TEXT NOT NULL
);
";
        public const string CreateEnergyDaily = @"
CREATE TABLE IF NOT EXISTS EnergyDaily
(
EnergyDailyId INTEGER PRIMARY KEY AUTOINCREMENT,
ElectricityConsumption REAL NOT NULL DEFAULT 0,
Price REAL NOT NULL DEFAULT 0,
DayTime TEXT NOT NULL,
DeviceName TEXT NOT NULL,
DeviceNo INTEGER NOT NULL
);
";
        public const string CreateAlarmEvent = @"
CREATE TABLE IF NOT EXISTS AlarmEvent
(
AlarmEventId INTEGER PRIMARY KEY AUTOINCREMENT,
DeviceName TEXT NOT NULL,
DeviceNo INTEGER NOT NULL,
Time TEXT NOT NULL,
UserName TEXT,
Parameter TEXT NOT NULL,
Minnum INTEGER NOT NULL,
Maxnum INTEGER NOT NULL,
Errornum REAL,
MaxErrornum REAL,
RecoverTime TEXT,
Status INTEGER
);
";
        public const string CreateDeviceDataLog = @"
CREATE TABLE IF NOT EXISTS DeviceDataLog
(
DeviceDataLogId INTEGER PRIMARY KEY AUTOINCREMENT,
Time TEXT NOT NULL,
DeviceName TEXT NOT NULL,
DeviceNo INTEGER NOT NULL,
Parameter TEXT NOT NULL,
RecordType INTEGER NOT NULL,
Temperature REAL,
Humidity REAL,
Power REAL,
LoadRate REAL,
ParaType TEXT,
ParaValue REAL,
Unit TEXT,
GradeName TEXT,
ThresholdMin REAL,
ThresholdMax REAL
);
";

        public static (string Name, string DDL)[] AllTableslist =
        {
           ("UserInfo" ,Schema.CreateUserInfo),("OperationLog",Schema.CreateOperationLog),("EnergyDaily",Schema.CreateEnergyDaily),("AlarmEvent",Schema.CreateAlarmEvent),("DeviceDataLog",Schema.CreateDeviceDataLog)
        };
        internal static List<string> AllTables = new List<string>
        {
            CreateUserInfo, CreateOperationLog, CreateEnergyDaily,CreateAlarmEvent,CreateDeviceDataLog
        };
        
        //internal enum AllTableslist
        //{
        //  UserInfo, OperationLog, EnergyDaily, AlarmEvent, DeviceDataLog
        //};
    } 
}

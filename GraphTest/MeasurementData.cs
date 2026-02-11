using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraphTest
{
    public class MeasurementData
    {
        public DateTime TimeStamp { get; set; }

        public double Param1 { get; set; }
        public double Param2 { get; set; }
        public double Param3 { get; set; }
        public double Param4 { get; set; }
        public double Param5 { get; set; }
        public double Param6 { get; set; }
        public double Param7 { get; set; }
        public double Param8 { get; set; }
    }

    public class ParameterConfig
    {
        public string Name { get; set; }
        public string ValuePath { get; set; }

        public double MasterValue { get; set; }
        public double PositiveTolerance { get; set; }
        public double NegativeTolerance { get; set; }

        public double UpperLimit => MasterValue + PositiveTolerance;
        public double LowerLimit => MasterValue + NegativeTolerance;
    }




}

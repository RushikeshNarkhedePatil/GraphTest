using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace GraphTest
{
    public class MainViewModel
    {

        public ObservableCollection<MeasurementData> Measurements { get; set; }
        public ObservableCollection<ParameterConfig> Parameters { get; set; }

        public MainViewModel()
        {
            Measurements = new ObservableCollection<MeasurementData>();

            Parameters = new ObservableCollection<ParameterConfig>
            {
                new ParameterConfig { Name="Param 1", ValuePath="Param1", MasterValue=10, PositiveTolerance=0.5, NegativeTolerance=-0.5 },
                new ParameterConfig { Name="Param 2", ValuePath="Param2", MasterValue=20, PositiveTolerance=0.5, NegativeTolerance=-0.5 },
                new ParameterConfig { Name="Param 3", ValuePath="Param3", MasterValue=30, PositiveTolerance=0.5, NegativeTolerance=-0.5 },
                new ParameterConfig { Name="Param 4", ValuePath="Param4", MasterValue=40, PositiveTolerance=0.5, NegativeTolerance=-0.5 },
                new ParameterConfig { Name="Param 5", ValuePath="Param5", MasterValue=50, PositiveTolerance=0.5, NegativeTolerance=-0.5 },
                new ParameterConfig { Name="Param 6", ValuePath="Param6", MasterValue=60, PositiveTolerance=0.5, NegativeTolerance=-0.5 },
                new ParameterConfig { Name="Param 7", ValuePath="Param7", MasterValue=70, PositiveTolerance=0.5, NegativeTolerance=-0.5 },
                new ParameterConfig { Name="Param 8", ValuePath="Param8", MasterValue=80, PositiveTolerance=0.5, NegativeTolerance=-0.5 }
            };
        }

    }


}

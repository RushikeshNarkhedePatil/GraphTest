using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace GraphTest
{
    /// <summary>
    /// Helper class to transform MeasurementData for chart display
    /// </summary>
    public class ChartDataPoint
    {
        public DateTime TimeStamp { get; set; }
        public double Value { get; set; }
    }

    /// <summary>
    /// Helper to get chart data for a specific parameter
    /// </summary>
    public static class ChartDataHelper
    {
        public static ObservableCollection<ChartDataPoint> GetChartData(
            ObservableCollection<MeasurementData> measurements, 
            string parameterId)
        {
            var chartData = new ObservableCollection<ChartDataPoint>();
            
            foreach (var measurement in measurements)
            {
                chartData.Add(new ChartDataPoint
                {
                    TimeStamp = measurement.TimeStamp,
                    Value = measurement.GetParameterValue(parameterId)
                });
            }
            
            return chartData;
        }
    }
}

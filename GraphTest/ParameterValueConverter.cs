using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Data;

namespace GraphTest
{
    /// <summary>
    /// Converter to extract parameter values from MeasurementData dictionary for chart binding
    /// </summary>
    public class ParameterValueConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is MeasurementData measurement && parameter is string parameterId)
            {
                return measurement.GetParameterValue(parameterId);
            }
            return 0.0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}

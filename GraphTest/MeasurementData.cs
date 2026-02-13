using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraphTest
{
    /// <summary>
    /// Represents measurement data for a specific camera
    /// </summary>
    public class MeasurementData
    {
        public DateTime TimeStamp { get; set; }
        public string CameraId { get; set; }
        
        // Dictionary to store parameter values dynamically (ParameterName -> Value)
        public Dictionary<string, double> ParameterValues { get; set; }

        public MeasurementData()
        {
            ParameterValues = new Dictionary<string, double>();
        }

        /// <summary>
        /// Get parameter value by name
        /// </summary>
        public double GetParameterValue(string parameterName)
        {
            return ParameterValues.ContainsKey(parameterName) ? ParameterValues[parameterName] : 0.0;
        }

        /// <summary>
        /// Set parameter value by name
        /// </summary>
        public void SetParameterValue(string parameterName, double value)
        {
            ParameterValues[parameterName] = value;
        }
    }

    public class ParameterConfig : System.ComponentModel.INotifyPropertyChanged
    {
        private bool _isSelected = false; // Default to not selected
        private ObservableCollection<ChartDataPoint> _chartData = new ObservableCollection<ChartDataPoint>();

        public string Name { get; set; }
        public string ParameterId { get; set; } // Unique identifier for the parameter
        public string CameraId { get; set; } // Which camera this parameter belongs to

        public double MasterValue { get; set; }
        public double PositiveTolerance { get; set; }
        public double NegativeTolerance { get; set; }

        public double UpperLimit => MasterValue + PositiveTolerance;
        public double LowerLimit => MasterValue + NegativeTolerance;

        public ObservableCollection<ChartDataPoint> ChartData
        {
            get => _chartData;
            set
            {
                if (_chartData != value)
                {
                    _chartData = value;
                    OnPropertyChanged(nameof(ChartData));
                }
            }
        }

        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected != value)
                {
                    _isSelected = value;
                    OnPropertyChanged(nameof(IsSelected));
                }
            }
        }

        public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(propertyName));
        }
    }

    /// <summary>
    /// Represents a camera in the vision inspection system
    /// </summary>
    public class Camera : System.ComponentModel.INotifyPropertyChanged
    {
        private bool _isSelected = false;

        public string CameraId { get; set; }
        public string Name { get; set; }
        public ObservableCollection<ParameterConfig> Parameters { get; set; }

        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected != value)
                {
                    _isSelected = value;
                    OnPropertyChanged(nameof(IsSelected));
                }
            }
        }

        public Camera()
        {
            Parameters = new ObservableCollection<ParameterConfig>();
        }

        public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(propertyName));
        }
    }




}

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace GraphTest
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private int _minRecords = 10;    // Minimum number of records
        private int _maxRecords = 50;    // Maximum number of records
        private Random _random = new Random();
        private Camera _selectedCamera;

        public ObservableCollection<Camera> Cameras { get; set; }
        public ObservableCollection<MeasurementData> Measurements { get; set; }
        public ObservableCollection<ParameterConfig> SelectedParameters { get; set; }

        /// <summary>
        /// Gets or sets the currently selected camera
        /// </summary>
        public Camera SelectedCamera
        {
            get => _selectedCamera;
            set
            {
                if (_selectedCamera != value)
                {
                    // Unsubscribe from old camera's parameters
                    if (_selectedCamera != null)
                    {
                        foreach (var param in _selectedCamera.Parameters)
                        {
                            param.PropertyChanged -= Parameter_PropertyChanged;
                        }
                    }

                    _selectedCamera = value;
                    OnPropertyChanged(nameof(SelectedCamera));
                    OnPropertyChanged(nameof(CurrentCameraParameters));

                    // Subscribe to new camera's parameters
                    if (_selectedCamera != null)
                    {
                        foreach (var param in _selectedCamera.Parameters)
                        {
                            param.PropertyChanged += Parameter_PropertyChanged;
                            // Update selected parameters based on current selection state
                            UpdateSelectedParameters();
                        }
                    }
                    else
                    {
                        SelectedParameters.Clear();
                    }

                    // Regenerate data for the selected camera
                    GenerateSampleData();
                }
            }
        }

        /// <summary>
        /// Gets the parameters for the currently selected camera
        /// </summary>
        public ObservableCollection<ParameterConfig> CurrentCameraParameters
        {
            get => SelectedCamera?.Parameters ?? new ObservableCollection<ParameterConfig>();
        }

        /// <summary>
        /// Gets or sets the minimum number of records per parameter. Default is 10.
        /// </summary>
        public int MinRecords
        {
            get => _minRecords;
            set
            {
                if (value > 0 && value <= _maxRecords)
                {
                    _minRecords = value;
                    GenerateSampleData();
                }
            }
        }

        /// <summary>
        /// Gets or sets the maximum number of records per parameter. Default is 50.
        /// </summary>
        public int MaxRecords
        {
            get => _maxRecords;
            set
            {
                if (value >= _minRecords)
                {
                    _maxRecords = value;
                    GenerateSampleData();
                }
            }
        }

        public MainViewModel()
        {
            Cameras = new ObservableCollection<Camera>();
            Measurements = new ObservableCollection<MeasurementData>();
            SelectedParameters = new ObservableCollection<ParameterConfig>();

            InitializeCameras();
        }

        /// <summary>
        /// Initialize cameras with their parameters
        /// </summary>
        private void InitializeCameras()
        {
            // Example: Create 3 cameras with different parameters
            // Camera 1 - Defect Detection
            var camera1 = new Camera
            {
                CameraId = "CAM001",
                Name = "Camera 1 - Defect Detection"
            };
            camera1.Parameters.Add(new ParameterConfig { Name = "Defect Count", ParameterId = "DEFECT_COUNT", CameraId = "CAM001", MasterValue = 0, PositiveTolerance = 5, NegativeTolerance = 0 });
            camera1.Parameters.Add(new ParameterConfig { Name = "Surface Quality", ParameterId = "SURFACE_QUALITY", CameraId = "CAM001", MasterValue = 95, PositiveTolerance = 5, NegativeTolerance = -5 });
            camera1.Parameters.Add(new ParameterConfig { Name = "Brightness", ParameterId = "BRIGHTNESS", CameraId = "CAM001", MasterValue = 128, PositiveTolerance = 20, NegativeTolerance = -20 });
            camera1.Parameters.Add(new ParameterConfig { Name = "Contrast", ParameterId = "CONTRAST", CameraId = "CAM001", MasterValue = 50, PositiveTolerance = 10, NegativeTolerance = -10 });

            // Camera 2 - Dimensional Measurement
            var camera2 = new Camera
            {
                CameraId = "CAM002",
                Name = "Camera 2 - Dimensional Measurement"
            };
            camera2.Parameters.Add(new ParameterConfig { Name = "Width", ParameterId = "WIDTH", CameraId = "CAM002", MasterValue = 100, PositiveTolerance = 0.5, NegativeTolerance = -0.5 });
            camera2.Parameters.Add(new ParameterConfig { Name = "Height", ParameterId = "HEIGHT", CameraId = "CAM002", MasterValue = 50, PositiveTolerance = 0.5, NegativeTolerance = -0.5 });
            camera2.Parameters.Add(new ParameterConfig { Name = "Length", ParameterId = "LENGTH", CameraId = "CAM002", MasterValue = 200, PositiveTolerance = 1.0, NegativeTolerance = -1.0 });
            camera2.Parameters.Add(new ParameterConfig { Name = "Area", ParameterId = "AREA", CameraId = "CAM002", MasterValue = 5000, PositiveTolerance = 100, NegativeTolerance = -100 });
            camera2.Parameters.Add(new ParameterConfig { Name = "Perimeter", ParameterId = "PERIMETER", CameraId = "CAM002", MasterValue = 300, PositiveTolerance = 5, NegativeTolerance = -5 });

            // Camera 3 - Color Inspection
            var camera3 = new Camera
            {
                CameraId = "CAM003",
                Name = "Camera 3 - Color Inspection"
            };
            camera3.Parameters.Add(new ParameterConfig { Name = "Red Value", ParameterId = "RED_VALUE", CameraId = "CAM003", MasterValue = 128, PositiveTolerance = 20, NegativeTolerance = -20 });
            camera3.Parameters.Add(new ParameterConfig { Name = "Green Value", ParameterId = "GREEN_VALUE", CameraId = "CAM003", MasterValue = 128, PositiveTolerance = 20, NegativeTolerance = -20 });
            camera3.Parameters.Add(new ParameterConfig { Name = "Blue Value", ParameterId = "BLUE_VALUE", CameraId = "CAM003", MasterValue = 128, PositiveTolerance = 20, NegativeTolerance = -20 });
            camera3.Parameters.Add(new ParameterConfig { Name = "Color Match Score", ParameterId = "COLOR_MATCH", CameraId = "CAM003", MasterValue = 98, PositiveTolerance = 2, NegativeTolerance = -2 });

            Cameras.Add(camera1);
            Cameras.Add(camera2);
            Cameras.Add(camera3);

            // Select first camera by default
            if (Cameras.Count > 0)
            {
                SelectedCamera = Cameras[0];
            }
        }

        /// <summary>
        /// Update the SelectedParameters collection based on checked parameters
        /// </summary>
        private void UpdateSelectedParameters()
        {
            if (SelectedCamera == null) return;

            SelectedParameters.Clear();
            foreach (var param in SelectedCamera.Parameters)
            {
                if (param.IsSelected)
                {
                    SelectedParameters.Add(param);
                }
            }
        }

        private void Parameter_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ParameterConfig.IsSelected))
            {
                var parameter = sender as ParameterConfig;
                if (parameter != null && parameter.CameraId == SelectedCamera?.CameraId)
                {
                    if (parameter.IsSelected && !SelectedParameters.Contains(parameter))
                    {
                        SelectedParameters.Add(parameter);
                    }
                    else if (!parameter.IsSelected && SelectedParameters.Contains(parameter))
                    {
                        SelectedParameters.Remove(parameter);
                    }
                }
            }
        }

        /// <summary>
        /// Generate sample data for the selected camera
        /// </summary>
        public void GenerateSampleData()
        {
            Measurements.Clear();

            if (SelectedCamera == null || SelectedCamera.Parameters.Count == 0)
                return;

            // Generate random number of records between MinRecords and MaxRecords
            int numberOfRecords = _random.Next(_minRecords, _maxRecords + 1);
            DateTime startTime = DateTime.Now.AddMinutes(-numberOfRecords);

            for (int i = 0; i < numberOfRecords; i++)
            {
                var measurement = new MeasurementData
                {
                    TimeStamp = startTime.AddMinutes(i),
                    CameraId = SelectedCamera.CameraId
                };

                // Generate values for each parameter of the selected camera
                foreach (var parameter in SelectedCamera.Parameters)
                {
                    // Generate value around master value with some variation
                    double baseValue = parameter.MasterValue;
                    double variation = (_random.NextDouble() - 0.5) * 2.0; // Random value between -1 and 1
                    double value = baseValue + variation;

                    measurement.SetParameterValue(parameter.ParameterId, value);
                }

                Measurements.Add(measurement);
            }

            // Update chart data for all parameters
            UpdateChartData();
        }

        /// <summary>
        /// Update chart data for all parameters of the selected camera
        /// </summary>
        private void UpdateChartData()
        {
            if (SelectedCamera == null) return;

            foreach (var parameter in SelectedCamera.Parameters)
            {
                var chartData = new ObservableCollection<ChartDataPoint>();
                
                foreach (var measurement in Measurements)
                {
                    chartData.Add(new ChartDataPoint
                    {
                        TimeStamp = measurement.TimeStamp,
                        Value = measurement.GetParameterValue(parameter.ParameterId)
                    });
                }
                
                parameter.ChartData = chartData;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

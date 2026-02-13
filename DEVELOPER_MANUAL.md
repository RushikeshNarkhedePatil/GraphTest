# Vision Inspection Graph Display - Developer Manual

## Table of Contents
1. [Project Overview](#project-overview)
2. [Architecture](#architecture)
3. [Data Binding](#data-binding)
4. [Component Details](#component-details)
5. [Adding Cameras and Parameters](#adding-cameras-and-parameters)
6. [Graph Display System](#graph-display-system)
7. [Extension Points](#extension-points)
8. [Code Examples](#code-examples)

---

## Project Overview

This WPF application provides a dynamic graph display system for vision inspection software. It allows users to:
- Select cameras from a dropdown
- View parameters specific to each camera
- Select which parameters to display as graphs
- View real-time or historical measurement data in chart format

### Key Features
- **Dynamic Camera Selection**: Multiple cameras with different parameter sets
- **Parameter Filtering**: Check/uncheck parameters to show/hide graphs dynamically
- **Flexible Data Model**: Supports unlimited cameras and parameters
- **Real-time Updates**: Observable collections ensure UI updates automatically

---

## Architecture

### Technology Stack
- **Framework**: .NET Framework 4.7.2
- **UI Framework**: WPF (Windows Presentation Foundation)
- **Chart Library**: Infragistics XamDataChart v20.1
- **Pattern**: MVVM (Model-View-ViewModel)

### Project Structure
```
GraphTest/
├── MainWindow.xaml          # Main UI layout
├── MainWindow.xaml.cs       # Code-behind (minimal)
├── MainViewModel.cs         # ViewModel - business logic
├── MeasurementData.cs      # Data models (Camera, ParameterConfig, MeasurementData)
├── ChartDataHelper.cs      # Helper utilities for chart data
├── ParameterValueConverter.cs # Value converter for bindings
└── App.xaml                # Application entry point
```

---

## Data Binding

### Binding Architecture

The application uses **WPF Data Binding** with **MVVM pattern**:

```
View (XAML) ←→ ViewModel ←→ Model
```

### Key Bindings

#### 1. Camera Selection
```xml
<ComboBox ItemsSource="{Binding Cameras}"
          SelectedItem="{Binding SelectedCamera}"
          DisplayMemberPath="Name"/>
```
- **Source**: `Cameras` collection in ViewModel
- **Target**: ComboBox items and selection
- **Update**: Two-way binding updates `SelectedCamera` property

#### 2. Parameter List Display
```xml
<ItemsControl ItemsSource="{Binding CurrentCameraParameters}">
```
- **Source**: `CurrentCameraParameters` property (computed from `SelectedCamera`)
- **Target**: Checkboxes for parameter selection
- **Update**: Automatically updates when camera changes

#### 3. Graph Display
```xml
<ItemsControl ItemsSource="{Binding SelectedParameters}">
    <igChart:LineSeries ItemsSource="{Binding ChartData}"
                        ValueMemberPath="Value"/>
```
- **Source**: `SelectedParameters` collection
- **Target**: Chart series for each selected parameter
- **Update**: Updates when parameters are checked/unchecked

### Property Change Notifications

All models implement `INotifyPropertyChanged` for automatic UI updates:

```csharp
public class ParameterConfig : INotifyPropertyChanged
{
    private bool _isSelected;
    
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
}
```

---

## Component Details

### 1. MainViewModel

**Purpose**: Central ViewModel managing all business logic and data.

**Key Properties**:
- `Cameras`: Collection of all available cameras
- `SelectedCamera`: Currently selected camera (triggers parameter list update)
- `CurrentCameraParameters`: Parameters for selected camera (computed property)
- `SelectedParameters`: Parameters that are checked (for graph display)
- `Measurements`: Measurement data collection

**Key Methods**:
- `InitializeCameras()`: Sets up cameras and their parameters
- `GenerateSampleData()`: Creates sample measurement data
- `UpdateChartData()`: Updates chart data collections for all parameters

**Data Flow**:
```
Camera Selection → Parameter List Update → Parameter Check → Graph Display
```

### 2. Camera Class

**Location**: `MeasurementData.cs`

**Properties**:
```csharp
public class Camera : INotifyPropertyChanged
{
    public string CameraId { get; set; }           // Unique identifier
    public string Name { get; set; }                // Display name
    public ObservableCollection<ParameterConfig> Parameters { get; set; }
    public bool IsSelected { get; set; }           // Selection state
}
```

**Usage**:
- Each camera contains its own set of parameters
- Parameters are camera-specific
- Camera selection triggers parameter list refresh

### 3. ParameterConfig Class

**Location**: `MeasurementData.cs`

**Properties**:
```csharp
public class ParameterConfig : INotifyPropertyChanged
{
    public string Name { get; set; }                    // Display name
    public string ParameterId { get; set; }            // Unique ID
    public string CameraId { get; set; }                // Parent camera
    public double MasterValue { get; set; }             // Target value
    public double PositiveTolerance { get; set; }       // Upper tolerance
    public double NegativeTolerance { get; set; }       // Lower tolerance
    public bool IsSelected { get; set; }                // Checkbox state
    public ObservableCollection<ChartDataPoint> ChartData { get; set; }
    
    // Computed properties
    public double UpperLimit => MasterValue + PositiveTolerance;
    public double LowerLimit => MasterValue + NegativeTolerance;
}
```

**Binding Usage**:
- `IsSelected` binds to checkbox `IsChecked`
- `ChartData` binds to chart `ItemsSource`
- `MasterValue`, `UpperLimit`, `LowerLimit` bind to chart overlays

### 4. MeasurementData Class

**Location**: `MeasurementData.cs`

**Purpose**: Stores measurement data for a specific camera at a point in time.

**Properties**:
```csharp
public class MeasurementData
{
    public DateTime TimeStamp { get; set; }
    public string CameraId { get; set; }
    public Dictionary<string, double> ParameterValues { get; set; }
}
```

**Methods**:
- `GetParameterValue(string parameterId)`: Retrieves value for a parameter
- `SetParameterValue(string parameterId, double value)`: Sets value for a parameter

**Why Dictionary?**
- Supports dynamic number of parameters
- No need to predefine properties for each parameter
- Flexible for different cameras with different parameter sets

### 5. ChartDataPoint Class

**Location**: `ChartDataHelper.cs`

**Purpose**: Simplified data point for chart binding.

```csharp
public class ChartDataPoint
{
    public DateTime TimeStamp { get; set; }
    public double Value { get; set; }
}
```

**Why Separate Class?**
- Infragistics charts require simple property paths
- Dictionary binding is complex in XAML
- Provides clean separation between data model and chart model

---

## Adding Cameras and Parameters

### Step 1: Add Camera

In `MainViewModel.InitializeCameras()`:

```csharp
var newCamera = new Camera
{
    CameraId = "CAM004",
    Name = "Camera 4 - Your Camera Name"
};
```

### Step 2: Add Parameters to Camera

```csharp
newCamera.Parameters.Add(new ParameterConfig 
{ 
    Name = "Parameter Display Name",           // Shown in UI
    ParameterId = "UNIQUE_PARAM_ID",          // Used internally
    CameraId = "CAM004",                      // Must match camera ID
    MasterValue = 100.0,                      // Target value
    PositiveTolerance = 5.0,                  // Upper limit offset
    NegativeTolerance = -5.0                  // Lower limit offset
});
```

### Step 3: Add Camera to Collection

```csharp
Cameras.Add(newCamera);
```

### Complete Example

```csharp
// Camera 4 - Position Measurement
var camera4 = new Camera
{
    CameraId = "CAM004",
    Name = "Camera 4 - Position Measurement"
};

camera4.Parameters.Add(new ParameterConfig 
{ 
    Name = "X Position", 
    ParameterId = "X_POS", 
    CameraId = "CAM004", 
    MasterValue = 50.0, 
    PositiveTolerance = 0.1, 
    NegativeTolerance = -0.1 
});

camera4.Parameters.Add(new ParameterConfig 
{ 
    Name = "Y Position", 
    ParameterId = "Y_POS", 
    CameraId = "CAM004", 
    MasterValue = 50.0, 
    PositiveTolerance = 0.1, 
    NegativeTolerance = -0.1 
});

Cameras.Add(camera4);
```

---

## Graph Display System

### How Graphs Are Created

1. **Parameter Selection**: User checks a parameter checkbox
   ```csharp
   parameter.IsSelected = true;
   // Triggers PropertyChanged event
   ```

2. **Collection Update**: ViewModel adds parameter to `SelectedParameters`
   ```csharp
   if (parameter.IsSelected && !SelectedParameters.Contains(parameter))
   {
       SelectedParameters.Add(parameter);
   }
   ```

3. **Chart Data Update**: Chart data is generated for the parameter
   ```csharp
   foreach (var measurement in Measurements)
   {
       chartData.Add(new ChartDataPoint
       {
           TimeStamp = measurement.TimeStamp,
           Value = measurement.GetParameterValue(parameter.ParameterId)
       });
   }
   parameter.ChartData = chartData;
   ```

4. **UI Update**: XAML binding automatically updates the chart
   ```xml
   <ItemsControl ItemsSource="{Binding SelectedParameters}">
       <!-- Each parameter gets its own chart -->
   </ItemsControl>
   ```

### Chart Components

Each graph displays:
- **Measured Line**: Actual measurement values (black line)
- **Master Value Line**: Target value (blue horizontal line)
- **Upper Limit Line**: Master + PositiveTolerance (green line)
- **Lower Limit Line**: Master + NegativeTolerance (red line)

### Data Flow for Charts

```
MeasurementData (Dictionary)
    ↓
UpdateChartData() extracts values
    ↓
ChartDataPoint collection
    ↓
ParameterConfig.ChartData property
    ↓
XAML Binding
    ↓
Chart Display
```

---

## Extension Points

### 1. Custom Data Sources

Replace `GenerateSampleData()` with real data:

```csharp
public void LoadMeasurementData(string cameraId, List<MeasurementData> data)
{
    if (SelectedCamera?.CameraId == cameraId)
    {
        Measurements.Clear();
        foreach (var item in data)
        {
            Measurements.Add(item);
        }
        UpdateChartData();
    }
}
```

### 2. Real-time Updates

Add timer for continuous updates:

```csharp
private DispatcherTimer _updateTimer;

public MainViewModel()
{
    // ... existing code ...
    
    _updateTimer = new DispatcherTimer
    {
        Interval = TimeSpan.FromSeconds(1)
    };
    _updateTimer.Tick += (s, e) => UpdateRealTimeData();
    _updateTimer.Start();
}

private void UpdateRealTimeData()
{
    // Get latest measurement
    var latest = GetLatestMeasurement();
    if (latest != null)
    {
        Measurements.Add(latest);
        
        // Keep only last N measurements
        if (Measurements.Count > 1000)
        {
            Measurements.RemoveAt(0);
        }
        
        UpdateChartData();
    }
}
```

### 3. Parameter Validation

Add validation logic:

```csharp
public bool ValidateParameter(ParameterConfig parameter, double value)
{
    return value >= parameter.LowerLimit && 
           value <= parameter.UpperLimit;
}
```

### 4. Export Functionality

Add export methods:

```csharp
public void ExportToCSV(string filePath)
{
    using (var writer = new StreamWriter(filePath))
    {
        writer.WriteLine("TimeStamp,CameraId,ParameterId,Value");
        
        foreach (var measurement in Measurements)
        {
            foreach (var kvp in measurement.ParameterValues)
            {
                writer.WriteLine($"{measurement.TimeStamp},{measurement.CameraId},{kvp.Key},{kvp.Value}");
            }
        }
    }
}
```

### 5. Custom Chart Types

Modify XAML to use different chart types:

```xml
<!-- Instead of LineSeries, use AreaSeries -->
<igChart:AreaSeries
    ItemsSource="{Binding ChartData}"
    ValueMemberPath="Value"
    Thickness="2"/>
```

---

## Code Examples

### Example 1: Loading Data from Database

```csharp
public async Task LoadDataFromDatabase(string cameraId)
{
    var measurements = await _dataService.GetMeasurementsAsync(cameraId);
    
    Measurements.Clear();
    foreach (var dbRecord in measurements)
    {
        var measurement = new MeasurementData
        {
            TimeStamp = dbRecord.Timestamp,
            CameraId = cameraId
        };
        
        // Map database columns to parameters
        foreach (var param in SelectedCamera.Parameters)
        {
            var value = dbRecord.GetValue(param.ParameterId);
            measurement.SetParameterValue(param.ParameterId, value);
        }
        
        Measurements.Add(measurement);
    }
    
    UpdateChartData();
}
```

### Example 2: Adding Parameter Validation

```csharp
private void Parameter_PropertyChanged(object sender, PropertyChangedEventArgs e)
{
    if (e.PropertyName == nameof(ParameterConfig.IsSelected))
    {
        var parameter = sender as ParameterConfig;
        if (parameter != null && parameter.CameraId == SelectedCamera?.CameraId)
        {
            if (parameter.IsSelected)
            {
                // Validate parameter has data
                if (HasDataForParameter(parameter))
                {
                    SelectedParameters.Add(parameter);
                }
                else
                {
                    parameter.IsSelected = false;
                    MessageBox.Show($"No data available for {parameter.Name}");
                }
            }
            else
            {
                SelectedParameters.Remove(parameter);
            }
        }
    }
}

private bool HasDataForParameter(ParameterConfig parameter)
{
    return Measurements.Any(m => 
        m.CameraId == parameter.CameraId && 
        m.ParameterValues.ContainsKey(parameter.ParameterId));
}
```

### Example 3: Custom Parameter Configuration

```csharp
public void ConfigureParameter(string cameraId, string parameterId, 
    double masterValue, double tolerance)
{
    var camera = Cameras.FirstOrDefault(c => c.CameraId == cameraId);
    var parameter = camera?.Parameters.FirstOrDefault(p => p.ParameterId == parameterId);
    
    if (parameter != null)
    {
        parameter.MasterValue = masterValue;
        parameter.PositiveTolerance = tolerance;
        parameter.NegativeTolerance = -tolerance;
        
        // Trigger UI update
        OnPropertyChanged(nameof(CurrentCameraParameters));
    }
}
```

### Example 4: Filtering Measurements by Date Range

```csharp
public void FilterMeasurements(DateTime startDate, DateTime endDate)
{
    var filtered = Measurements
        .Where(m => m.TimeStamp >= startDate && m.TimeStamp <= endDate)
        .ToList();
    
    Measurements.Clear();
    foreach (var item in filtered)
    {
        Measurements.Add(item);
    }
    
    UpdateChartData();
}
```

---

## Binding Reference

### ViewModel to View Bindings

| View Element | Binding Path | Type | Direction |
|-------------|--------------|------|-----------|
| ComboBox.ItemsSource | `Cameras` | ObservableCollection<Camera> | OneWay |
| ComboBox.SelectedItem | `SelectedCamera` | Camera | TwoWay |
| ItemsControl.ItemsSource | `CurrentCameraParameters` | ObservableCollection<ParameterConfig> | OneWay |
| CheckBox.IsChecked | `IsSelected` | bool | TwoWay |
| ItemsControl.ItemsSource | `SelectedParameters` | ObservableCollection<ParameterConfig> | OneWay |
| LineSeries.ItemsSource | `ChartData` | ObservableCollection<ChartDataPoint> | OneWay |
| LineSeries.ValueMemberPath | `Value` | double | OneWay |
| ValueOverlay.Value | `MasterValue` | double | OneWay |

### Property Change Flow

```
1. User checks checkbox
   ↓
2. ParameterConfig.IsSelected = true
   ↓
3. PropertyChanged event fired
   ↓
4. MainViewModel.Parameter_PropertyChanged handler
   ↓
5. SelectedParameters collection updated
   ↓
6. UI automatically updates (binding)
   ↓
7. Chart appears/disappears
```

---

## Troubleshooting

### Issue: Graphs Not Displaying

**Check**:
1. Is parameter checked? (`IsSelected = true`)
2. Does `ChartData` have items?
3. Are `Measurements` populated?
4. Is `UpdateChartData()` called after data changes?

### Issue: Parameters Not Showing

**Check**:
1. Is camera selected? (`SelectedCamera != null`)
2. Does camera have parameters? (`SelectedCamera.Parameters.Count > 0`)
3. Is `CurrentCameraParameters` property returning correct collection?

### Issue: Data Not Updating

**Check**:
1. Are collections `ObservableCollection`?
2. Are properties raising `PropertyChanged` events?
3. Is data binding mode correct?

---

## Best Practices

1. **Always use ObservableCollection** for collections that bind to UI
2. **Implement INotifyPropertyChanged** for all properties that affect UI
3. **Use computed properties** for derived data (like `CurrentCameraParameters`)
4. **Keep ViewModel logic separate** from View code-behind
5. **Update chart data** whenever measurements change
6. **Use unique ParameterIds** to avoid conflicts
7. **Validate data** before adding to collections

---

## Version Information

- **Framework**: .NET Framework 4.7.2
- **Chart Library**: Infragistics XamDataChart v20.1
- **Pattern**: MVVM
- **Last Updated**: February 2026

---

## Support

For questions or issues:
1. Check this manual first
2. Review code comments
3. Check Infragistics documentation for chart-specific issues
4. Review WPF data binding documentation

---

**End of Developer Manual**

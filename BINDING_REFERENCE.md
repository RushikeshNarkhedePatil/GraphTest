# Data Binding Quick Reference Guide

## Overview
This document provides a quick reference for all data bindings used in the Vision Inspection Graph Display application.

---

## Binding Patterns Used

### 1. Collection Binding
**Pattern**: `ItemsSource="{Binding CollectionName}"`

**Examples**:
```xml
<!-- Camera dropdown -->
<ComboBox ItemsSource="{Binding Cameras}" />

<!-- Parameter checkboxes -->
<ItemsControl ItemsSource="{Binding CurrentCameraParameters}" />

<!-- Graph display -->
<ItemsControl ItemsSource="{Binding SelectedParameters}" />
```

**ViewModel Property**:
```csharp
public ObservableCollection<Camera> Cameras { get; set; }
public ObservableCollection<ParameterConfig> CurrentCameraParameters { get; }
public ObservableCollection<ParameterConfig> SelectedParameters { get; set; }
```

---

### 2. Selected Item Binding
**Pattern**: `SelectedItem="{Binding PropertyName}"`

**Example**:
```xml
<ComboBox SelectedItem="{Binding SelectedCamera}"
          DisplayMemberPath="Name" />
```

**ViewModel Property**:
```csharp
private Camera _selectedCamera;
public Camera SelectedCamera
{
    get => _selectedCamera;
    set
    {
        _selectedCamera = value;
        OnPropertyChanged(nameof(SelectedCamera));
        OnPropertyChanged(nameof(CurrentCameraParameters)); // Trigger computed property update
    }
}
```

**Key Points**:
- Two-way binding (default)
- `DisplayMemberPath` shows the `Name` property
- Changing selection triggers `PropertyChanged` event

---

### 3. Checkbox Binding
**Pattern**: `IsChecked="{Binding IsSelected}"`

**Example**:
```xml
<CheckBox Content="{Binding Name}"
          IsChecked="{Binding IsSelected}" />
```

**Model Property**:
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

**Event Handler**:
```csharp
private void Parameter_PropertyChanged(object sender, PropertyChangedEventArgs e)
{
    if (e.PropertyName == nameof(ParameterConfig.IsSelected))
    {
        var parameter = sender as ParameterConfig;
        if (parameter.IsSelected)
            SelectedParameters.Add(parameter);
        else
            SelectedParameters.Remove(parameter);
    }
}
```

---

### 4. Computed Property Binding
**Pattern**: Property that returns computed value

**Example**:
```xml
<ItemsControl ItemsSource="{Binding CurrentCameraParameters}" />
```

**ViewModel Property**:
```csharp
public ObservableCollection<ParameterConfig> CurrentCameraParameters
{
    get => SelectedCamera?.Parameters ?? new ObservableCollection<ParameterConfig>();
}
```

**Important**: 
- Must call `OnPropertyChanged(nameof(CurrentCameraParameters))` when `SelectedCamera` changes
- Returns empty collection if no camera selected

---

### 5. Chart Data Binding
**Pattern**: `ItemsSource="{Binding ChartData}"` with `ValueMemberPath`

**Example**:
```xml
<igChart:LineSeries
    ItemsSource="{Binding ChartData}"
    ValueMemberPath="Value"
    XAxis="{Binding ElementName=xAxis}"
    YAxis="{Binding ElementName=yAxis}" />
```

**Data Structure**:
```csharp
public class ChartDataPoint
{
    public DateTime TimeStamp { get; set; }
    public double Value { get; set; }
}

// In ParameterConfig
public ObservableCollection<ChartDataPoint> ChartData { get; set; }
```

**Data Population**:
```csharp
private void UpdateChartData()
{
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
        
        parameter.ChartData = chartData; // Triggers PropertyChanged
    }
}
```

---

### 6. Chart Axis Binding
**Pattern**: `ItemsSource` on axis with `Label`

**Example**:
```xml
<igChart:CategoryXAxis x:Name="xAxis"
    ItemsSource="{Binding ChartData}"
    Label="Time" />
```

**Note**: 
- `ItemsSource` provides the data points
- `Label` is just the axis title (static text)
- Chart automatically uses `TimeStamp` from `ChartDataPoint` for X-axis

---

### 7. Chart Overlay Binding
**Pattern**: `Value="{Binding PropertyName}"`

**Example**:
```xml
<!-- Master Value Line -->
<igChart:ValueOverlay
    Axis="{Binding ElementName=yAxis}"
    Value="{Binding MasterValue}"
    Brush="Blue" />

<!-- Upper Limit -->
<igChart:ValueOverlay
    Axis="{Binding ElementName=yAxis}"
    Value="{Binding UpperLimit}"
    Brush="Green" />

<!-- Lower Limit -->
<igChart:ValueOverlay
    Axis="{Binding ElementName=yAxis}"
    Value="{Binding LowerLimit}"
    Brush="Red" />
```

**Properties**:
```csharp
public double MasterValue { get; set; }
public double UpperLimit => MasterValue + PositiveTolerance;
public double LowerLimit => MasterValue + NegativeTolerance;
```

---

### 8. RelativeSource Binding
**Pattern**: `RelativeSource={RelativeSource AncestorType=...}`

**Example**:
```xml
<!-- Accessing parent DataContext -->
<igChart:CategoryXAxis
    ItemsSource="{Binding DataContext.Measurements,
                  RelativeSource={RelativeSource AncestorType=Window}}" />
```

**Use Case**: 
- When inside a `DataTemplate`, need to access parent ViewModel
- `AncestorType=Window` goes up to Window level
- Accesses `MainViewModel.Measurements` property

---

## Binding Modes

### Default Modes
- **TwoWay**: `SelectedItem`, `IsChecked` (user can change)
- **OneWay**: `ItemsSource`, `Text`, `Value` (read-only display)

### Explicit Mode Setting
```xml
<TextBox Text="{Binding PropertyName, Mode=TwoWay}" />
<TextBlock Text="{Binding PropertyName, Mode=OneWay}" />
```

---

## Property Change Notification

### Required Pattern
```csharp
public class MyClass : INotifyPropertyChanged
{
    private string _myProperty;
    
    public string MyProperty
    {
        get => _myProperty;
        set
        {
            if (_myProperty != value)
            {
                _myProperty = value;
                OnPropertyChanged(nameof(MyProperty));
            }
        }
    }
    
    public event PropertyChangedEventHandler PropertyChanged;
    
    protected virtual void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
```

### When to Raise Events
1. **Property setter**: Always when value changes
2. **Collection changes**: Use `ObservableCollection` (automatic)
3. **Computed properties**: When dependencies change
4. **After data load**: After populating collections

---

## ObservableCollection Usage

### Why ObservableCollection?
- Automatically notifies UI when items added/removed
- No need to manually raise events for collection changes
- Required for `ItemsSource` bindings

### Example:
```csharp
public ObservableCollection<Camera> Cameras { get; set; }

// Adding item automatically updates UI
Cameras.Add(newCamera);

// Removing item automatically updates UI
Cameras.Remove(camera);

// Clearing automatically updates UI
Cameras.Clear();
```

---

## Binding Flow Diagram

```
User Action (Checkbox)
    ↓
ParameterConfig.IsSelected = true
    ↓
PropertyChanged Event
    ↓
MainViewModel.Parameter_PropertyChanged()
    ↓
SelectedParameters.Add(parameter)
    ↓
UI Binding Detects Change
    ↓
Chart Appears in UI
```

---

## Common Binding Issues

### Issue 1: UI Not Updating
**Cause**: Not raising `PropertyChanged` event
**Solution**: 
```csharp
set
{
    _property = value;
    OnPropertyChanged(nameof(Property)); // Add this!
}
```

### Issue 2: Collection Not Updating
**Cause**: Using `List<T>` instead of `ObservableCollection<T>`
**Solution**: 
```csharp
// Wrong
public List<Camera> Cameras { get; set; }

// Correct
public ObservableCollection<Camera> Cameras { get; set; }
```

### Issue 3: Computed Property Not Updating
**Cause**: Not raising event when dependency changes
**Solution**:
```csharp
public Camera SelectedCamera
{
    set
    {
        _selectedCamera = value;
        OnPropertyChanged(nameof(SelectedCamera));
        OnPropertyChanged(nameof(CurrentCameraParameters)); // Add this!
    }
}
```

### Issue 4: Binding Path Error
**Cause**: Property doesn't exist or wrong name
**Solution**: Check property name matches exactly (case-sensitive)

---

## Binding Debugging

### Enable Binding Errors in Output Window
1. View → Output
2. Show output from: "Debug"
3. Look for binding errors

### Common Error Messages
- `"BindingExpression path error"`: Property doesn't exist
- `"Cannot find source"`: DataContext not set
- `"Value produced by BindingExpression is not valid"`: Type mismatch

### Debugging Tips
1. Check `DataContext` is set: `DataContext = new MainViewModel()`
2. Verify property names match exactly
3. Ensure `INotifyPropertyChanged` implemented
4. Use breakpoints in property setters
5. Check Output window for binding errors

---

## Quick Reference Table

| Binding Type | XAML Syntax | C# Property Type | Update Trigger |
|-------------|-------------|------------------|----------------|
| Collection | `ItemsSource="{Binding X}"` | `ObservableCollection<T>` | Auto (collection changes) |
| Selected Item | `SelectedItem="{Binding X}"` | `T` | Manual (`PropertyChanged`) |
| Checkbox | `IsChecked="{Binding X}"` | `bool` | Manual (`PropertyChanged`) |
| Text | `Text="{Binding X}"` | `string` | Manual (`PropertyChanged`) |
| Value | `Value="{Binding X}"` | `double` | Manual (`PropertyChanged`) |
| Computed | `ItemsSource="{Binding X}"` | Property getter | Manual (when dependency changes) |

---

## Best Practices

1. ✅ **Always use `ObservableCollection`** for collections bound to UI
2. ✅ **Implement `INotifyPropertyChanged`** for all bound properties
3. ✅ **Raise `PropertyChanged`** in property setters
4. ✅ **Use `nameof()`** for property names (prevents typos)
5. ✅ **Update computed properties** when dependencies change
6. ✅ **Keep ViewModel properties public** (for binding)
7. ✅ **Use two-way binding** only when user can change value
8. ✅ **Test bindings** by changing values in code

---

**End of Binding Reference**

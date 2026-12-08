using System.IO;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Management;
using System.Text.Json;
using System.Windows.Data;
using Microsoft.Win32;

namespace WirelessDeviceManager;

public partial class MainWindow : System.Windows.Window
{
    private readonly ObservableCollection<HidDeviceInfo> _devices = new();
    private ICollectionView _devicesView = null!;

    public MainWindow()
    {
        InitializeComponent();
        _devicesView = CollectionViewSource.GetDefaultView(_devices);
        _devicesView.Filter = FilterDevice;
        DevicesGrid.ItemsSource = _devicesView;
        Loaded += (_, _) => RefreshDevices();
    }

    private void Refresh_Click(object sender, System.Windows.RoutedEventArgs e) => RefreshDevices();

    private bool FilterDevice(object item)
    {
        if (item is not HidDeviceInfo device) return false;
        var query = SearchTextBox?.Text?.Trim();
        if (string.IsNullOrEmpty(query)) return true;

        return device.Name.Contains(query, StringComparison.OrdinalIgnoreCase)
            || device.Manufacturer.Contains(query, StringComparison.OrdinalIgnoreCase)
            || device.Vid.Contains(query, StringComparison.OrdinalIgnoreCase)
            || device.Pid.Contains(query, StringComparison.OrdinalIgnoreCase)
            || device.DeviceId.Contains(query, StringComparison.OrdinalIgnoreCase);
    }

    private void Search_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
    {
        _devicesView.Refresh();
        StatusText.Text = $"تعداد موارد نمایش‌داده‌شده: {DevicesGrid.Items.Count} از {_devices.Count}";
    }

    private void RefreshDevices()
    {
        _devices.Clear();
        try
        {
            using var searcher = new ManagementObjectSearcher(
                "SELECT Name, Manufacturer, DeviceID, Status FROM Win32_PnPEntity WHERE PNPClass = 'HIDClass'");
            foreach (ManagementObject item in searcher.Get())
            {
                var id = item["DeviceID"]?.ToString() ?? string.Empty;
                var (vid, pid) = ParseVidPid(id);
                _devices.Add(new HidDeviceInfo
                {
                    Name = item["Name"]?.ToString() ?? "(نامشخص)",
                    Manufacturer = item["Manufacturer"]?.ToString() ?? "(نامشخص)",
                    DeviceId = id,
                    Status = item["Status"]?.ToString() ?? "(نامشخص)",
                    Vid = vid,
                    Pid = pid
                });
            }
            _devicesView.Refresh();
            StatusText.Text = $"تعداد رابط‌های HID نمایش‌داده‌شده: {DevicesGrid.Items.Count} از {_devices.Count} — این فهرست لزوماً تعداد دانگل‌های فیزیکی نیست.";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"خطا در خواندن فهرست دستگاه‌ها: {ex.Message}";
        }
    }

    private static (string Vid, string Pid) ParseVidPid(string deviceId)
    {
        static string Find(string input, string key)
        {
            var start = input.IndexOf(key, StringComparison.OrdinalIgnoreCase);
            if (start < 0) return "—";
            start += key.Length;
            var end = input.IndexOf('&', start);
            var value = end < 0 ? input[start..] : input[start..end];
            return value.Length >= 4 ? value[..4].ToUpperInvariant() : value.ToUpperInvariant();
        }
        return (Find(deviceId, "VID_"), Find(deviceId, "PID_"));
    }

    private void CopyDeviceId_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (DevicesGrid.SelectedItem is not HidDeviceInfo device)
        {
            StatusText.Text = "ابتدا یک دستگاه را از فهرست انتخاب کنید.";
            return;
        }

        try
        {
            System.Windows.Clipboard.SetText(device.DeviceId);
            StatusText.Text = "شناسه دستگاه کپی شد.";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"کپی شناسه انجام نشد: {ex.Message}";
        }
    }

    private void Export_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        var dialog = new SaveFileDialog
        {
            Title = "ذخیره گزارش دستگاه‌ها",
            Filter = "JSON files (*.json)|*.json",
            FileName = "hid-devices.json"
        };
        if (dialog.ShowDialog() != true) return;
        try
        {
            var json = JsonSerializer.Serialize(_devices, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(dialog.FileName, json);
            StatusText.Text = $"گزارش ذخیره شد: {dialog.FileName}";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"خطا در ذخیره گزارش: {ex.Message}";
        }
    }
}

public sealed class HidDeviceInfo
{
    public string Name { get; set; } = "";
    public string Manufacturer { get; set; } = "";
    public string DeviceId { get; set; } = "";
    public string Status { get; set; } = "";
    public string Vid { get; set; } = "—";
    public string Pid { get; set; } = "—";
}

using System.IO;
using System.Collections.ObjectModel;
using System.Management;
using System.Text.Json;
using Microsoft.Win32;

namespace WirelessDeviceManager;

public partial class MainWindow : System.Windows.Window
{
    private readonly ObservableCollection<HidDeviceInfo> _devices = new();

    public MainWindow()
    {
        InitializeComponent();
        DevicesGrid.ItemsSource = _devices;
        Loaded += (_, _) => RefreshDevices();
    }

    private void Refresh_Click(object sender, System.Windows.RoutedEventArgs e) => RefreshDevices();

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
            StatusText.Text = $"تعداد رابط‌های HID شناسایی‌شده: {_devices.Count} — این فهرست شامل رابط‌هاست، نه الزاماً تعداد دانگل‌های فیزیکی.";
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

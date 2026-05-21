namespace HardwareInventoryApp.Models;

public class DeviceSnapshot
{
    public int Id { get; set; }

    public int ComputerId { get; set; }

    public DateTime ScanTime { get; set; } = DateTime.Now;

    public int DeviceCount { get; set; }

    public string Comment { get; set; } = string.Empty;

    public List<DeviceInfo> Devices { get; set; } = new();
}
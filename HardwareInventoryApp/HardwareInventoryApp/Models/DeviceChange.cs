namespace HardwareInventoryApp.Models;

public class DeviceChange
{
    public int Id { get; set; }

    public int ComputerId { get; set; }

    public string ChangeType { get; set; } = string.Empty;

    public string DeviceInstanceId { get; set; } = string.Empty;

    public string DeviceName { get; set; } = string.Empty;

    public string OldValue { get; set; } = string.Empty;

    public string NewValue { get; set; } = string.Empty;

    public DateTime ChangeTime { get; set; } = DateTime.Now;
}
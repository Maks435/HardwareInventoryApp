namespace HardwareInventoryApp.Models;

public class DeviceInfo
{
    public string DeviceInstanceId { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string ClassName { get; set; } = string.Empty;

    public string Manufacturer { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
}
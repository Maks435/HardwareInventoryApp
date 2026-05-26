using HardwareInventoryApp.Models;
using HardwareInventoryApp.Native;

namespace HardwareInventoryApp.Services;

public class DeviceService
{
    public string GetNativeModuleVersion()
    {
        return NativeDeviceApi.GetVersion();
    }

    public List<DeviceInfo> GetCurrentDevices()
    {
        return NativeDeviceApi
            .GetDevices()
            .Where(device => !string.IsNullOrWhiteSpace(device.DeviceInstanceId))
            .OrderBy(device => device.ClassName)
            .ThenBy(device => device.Name)
            .ToList();
    }
}
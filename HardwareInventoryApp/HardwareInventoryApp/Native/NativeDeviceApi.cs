using System.Runtime.InteropServices;
using HardwareInventoryApp.Models;

namespace HardwareInventoryApp.Native;

public static class NativeDeviceApi
{
    private const string DllName = "DeviceCore.dll";

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct NativeDeviceInfo
    {
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 512)]
        public string DeviceInstanceId;

        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
        public string Name;

        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
        public string ClassName;

        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
        public string Manufacturer;

        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
        public string Status;

        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 512)]
        public string Description;
    }

    [DllImport(DllName, EntryPoint = "GetDeviceCoreVersion", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
    private static extern IntPtr GetDeviceCoreVersionNative();

    [DllImport(DllName, EntryPoint = "GetDevices", CallingConvention = CallingConvention.StdCall)]
    private static extern int GetDevicesNative(out IntPtr devices, out int count);

    [DllImport(DllName, EntryPoint = "FreeDevices", CallingConvention = CallingConvention.StdCall)]
    private static extern void FreeDevicesNative(IntPtr devices);

    public static string GetVersion()
    {
        IntPtr pointer = GetDeviceCoreVersionNative();

        if (pointer == IntPtr.Zero)
        {
            return "DeviceCore DLL returned empty version.";
        }

        return Marshal.PtrToStringUni(pointer) ?? "Unable to read DeviceCore version.";
    }

    public static List<DeviceInfo> GetDevices()
    {
        IntPtr devicesPointer = IntPtr.Zero;
        int count = 0;

        int result = GetDevicesNative(out devicesPointer, out count);

        if (result == 0)
        {
            throw new InvalidOperationException("DeviceCore.dll не змогла отримати список пристроїв.");
        }

        var devices = new List<DeviceInfo>();

        if (devicesPointer == IntPtr.Zero || count <= 0)
        {
            return devices;
        }

        try
        {
            int structureSize = Marshal.SizeOf<NativeDeviceInfo>();

            for (int i = 0; i < count; i++)
            {
                IntPtr currentPointer = IntPtr.Add(devicesPointer, i * structureSize);

                NativeDeviceInfo nativeDevice = Marshal.PtrToStructure<NativeDeviceInfo>(currentPointer);

                devices.Add(new DeviceInfo
                {
                    DeviceInstanceId = nativeDevice.DeviceInstanceId ?? string.Empty,
                    Name = nativeDevice.Name ?? string.Empty,
                    ClassName = nativeDevice.ClassName ?? string.Empty,
                    Manufacturer = nativeDevice.Manufacturer ?? string.Empty,
                    Status = nativeDevice.Status ?? string.Empty,
                    Description = nativeDevice.Description ?? string.Empty
                });
            }
        }
        finally
        {
            FreeDevicesNative(devicesPointer);
        }

        return devices;
    }
}
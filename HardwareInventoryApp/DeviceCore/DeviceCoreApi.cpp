#include "pch.h"
#include "DeviceCoreApi.h"
#include "DeviceEnumerator.h"

#include <vector>

extern "C"
{
    DEVICECORE_API const wchar_t* __stdcall GetDeviceCoreVersion()
    {
        return L"DeviceCore DLL v1.1 - SetupAPI device enumeration enabled";
    }

    DEVICECORE_API int __stdcall GetDevices(DeviceInfo** devices, int* count)
    {
        if (devices == nullptr || count == nullptr)
        {
            return 0;
        }

        *devices = nullptr;
        *count = 0;

        try
        {
            std::vector<DeviceInfo> deviceList = DeviceEnumerator::GetDevices();

            if (deviceList.empty())
            {
                return 1;
            }

            DeviceInfo* buffer = new DeviceInfo[deviceList.size()];

            for (size_t i = 0; i < deviceList.size(); i++)
            {
                buffer[i] = deviceList[i];
            }

            *devices = buffer;
            *count = static_cast<int>(deviceList.size());

            return 1;
        }
        catch (...)
        {
            *devices = nullptr;
            *count = 0;
            return 0;
        }
    }

    DEVICECORE_API void __stdcall FreeDevices(DeviceInfo* devices)
    {
        delete[] devices;
    }
}
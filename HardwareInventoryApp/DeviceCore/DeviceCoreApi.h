#pragma once

#include "DeviceInfo.h"

#ifdef DEVICECORE_EXPORTS
#define DEVICECORE_API __declspec(dllexport)
#else
#define DEVICECORE_API __declspec(dllimport)
#endif

extern "C"
{
    DEVICECORE_API const wchar_t* __stdcall GetDeviceCoreVersion();

    DEVICECORE_API int __stdcall GetDevices(DeviceInfo** devices, int* count);

    DEVICECORE_API void __stdcall FreeDevices(DeviceInfo* devices);
}
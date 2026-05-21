#pragma once

#include <vector>
#include "DeviceInfo.h"

class DeviceEnumerator
{
public:
    static std::vector<DeviceInfo> GetDevices();

private:
    static void CopyString(wchar_t* destination, size_t destinationSize, const wchar_t* source);
};
#include "pch.h"
#include "DeviceEnumerator.h"

#include <windows.h>
#include <setupapi.h>
#include <cfgmgr32.h>
#include <string>
#include <vector>

#pragma comment(lib, "setupapi.lib")
#pragma comment(lib, "cfgmgr32.lib")

static std::wstring GetDeviceRegistryProperty(
    HDEVINFO deviceInfoSet,
    SP_DEVINFO_DATA& deviceInfoData,
    DWORD property
)
{
    wchar_t buffer[512]{};
    DWORD propertyType = 0;

    BOOL result = SetupDiGetDeviceRegistryPropertyW(
        deviceInfoSet,
        &deviceInfoData,
        property,
        &propertyType,
        reinterpret_cast<PBYTE>(buffer),
        sizeof(buffer),
        nullptr
    );

    if (!result)
    {
        return L"";
    }

    return std::wstring(buffer);
}

static std::wstring GetDeviceInstanceId(SP_DEVINFO_DATA& deviceInfoData)
{
    wchar_t buffer[512]{};

    CONFIGRET result = CM_Get_Device_IDW(
        deviceInfoData.DevInst,
        buffer,
        static_cast<ULONG>(std::size(buffer)),
        0
    );

    if (result != CR_SUCCESS)
    {
        return L"Unknown device instance";
    }

    return std::wstring(buffer);
}

static std::wstring GetDeviceStatus(SP_DEVINFO_DATA& deviceInfoData)
{
    ULONG status = 0;
    ULONG problemNumber = 0;

    CONFIGRET result = CM_Get_DevNode_Status(
        &status,
        &problemNumber,
        deviceInfoData.DevInst,
        0
    );

    if (result != CR_SUCCESS)
    {
        return L"Unknown";
    }

    if ((status & DN_HAS_PROBLEM) != 0)
    {
        return L"Problem code " + std::to_wstring(problemNumber);
    }

    if ((status & DN_STARTED) != 0)
    {
        return L"OK";
    }

    if ((status & DN_DISABLEABLE) != 0)
    {
        return L"Available";
    }

    return L"Not started";
}

void DeviceEnumerator::CopyString(wchar_t* destination, size_t destinationSize, const wchar_t* source)
{
    if (destination == nullptr || destinationSize == 0)
    {
        return;
    }

    if (source == nullptr)
    {
        destination[0] = L'\0';
        return;
    }

    wcsncpy_s(destination, destinationSize, source, _TRUNCATE);
}

std::vector<DeviceInfo> DeviceEnumerator::GetDevices()
{
    std::vector<DeviceInfo> devices;

    HDEVINFO deviceInfoSet = SetupDiGetClassDevsW(
        nullptr,
        nullptr,
        nullptr,
        DIGCF_ALLCLASSES | DIGCF_PRESENT
    );

    if (deviceInfoSet == INVALID_HANDLE_VALUE)
    {
        return devices;
    }

    SP_DEVINFO_DATA deviceInfoData{};
    deviceInfoData.cbSize = sizeof(SP_DEVINFO_DATA);

    DWORD index = 0;

    while (SetupDiEnumDeviceInfo(deviceInfoSet, index, &deviceInfoData))
    {
        DeviceInfo device{};

        std::wstring deviceInstanceId = GetDeviceInstanceId(deviceInfoData);

        std::wstring friendlyName = GetDeviceRegistryProperty(
            deviceInfoSet,
            deviceInfoData,
            SPDRP_FRIENDLYNAME
        );

        std::wstring deviceDescription = GetDeviceRegistryProperty(
            deviceInfoSet,
            deviceInfoData,
            SPDRP_DEVICEDESC
        );

        std::wstring className = GetDeviceRegistryProperty(
            deviceInfoSet,
            deviceInfoData,
            SPDRP_CLASS
        );

        std::wstring manufacturer = GetDeviceRegistryProperty(
            deviceInfoSet,
            deviceInfoData,
            SPDRP_MFG
        );

        std::wstring status = GetDeviceStatus(deviceInfoData);

        if (friendlyName.empty())
        {
            friendlyName = deviceDescription;
        }

        if (friendlyName.empty())
        {
            friendlyName = L"Unknown device";
        }

        if (deviceDescription.empty())
        {
            deviceDescription = friendlyName;
        }

        if (className.empty())
        {
            className = L"Unknown";
        }

        if (manufacturer.empty())
        {
            manufacturer = L"Unknown";
        }

        CopyString(device.deviceInstanceId, std::size(device.deviceInstanceId), deviceInstanceId.c_str());
        CopyString(device.name, std::size(device.name), friendlyName.c_str());
        CopyString(device.className, std::size(device.className), className.c_str());
        CopyString(device.manufacturer, std::size(device.manufacturer), manufacturer.c_str());
        CopyString(device.status, std::size(device.status), status.c_str());
        CopyString(device.description, std::size(device.description), deviceDescription.c_str());

        devices.push_back(device);

        index++;
    }

    SetupDiDestroyDeviceInfoList(deviceInfoSet);

    return devices;
}
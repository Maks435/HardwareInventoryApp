#pragma once

struct DeviceInfo
{
    wchar_t deviceInstanceId[512];
    wchar_t name[256];
    wchar_t className[128];
    wchar_t manufacturer[256];
    wchar_t status[128];
    wchar_t description[512];
};
using HardwareInventoryApp.Models;
using HardwareInventoryApp.UI;

namespace HardwareInventoryApp.Services;

public class DeviceComparisonService
{
    public List<DeviceChange> CompareDevices(
        List<DeviceInfo> oldDevices,
        List<DeviceInfo> newDevices,
        AppLanguage language = AppLanguage.Ukrainian)
    {
        var changes = new List<DeviceChange>();

        var oldById = oldDevices
            .Where(device => !string.IsNullOrWhiteSpace(device.DeviceInstanceId))
            .GroupBy(device => device.DeviceInstanceId)
            .ToDictionary(group => group.Key, group => group.First());

        var newById = newDevices
            .Where(device => !string.IsNullOrWhiteSpace(device.DeviceInstanceId))
            .GroupBy(device => device.DeviceInstanceId)
            .ToDictionary(group => group.Key, group => group.First());

        foreach (var newDevice in newDevices)
        {
            if (!oldById.ContainsKey(newDevice.DeviceInstanceId))
            {
                changes.Add(new DeviceChange
                {
                    ChangeType = "Added",
                    DeviceInstanceId = newDevice.DeviceInstanceId,
                    DeviceName = newDevice.Name,
                    OldValue = "-",
                    NewValue = AppText.Pick(language, "Пристрій додано", "Device added"),
                    ChangeTime = DateTime.Now
                });
            }
        }

        foreach (var oldDevice in oldDevices)
        {
            if (!newById.ContainsKey(oldDevice.DeviceInstanceId))
            {
                changes.Add(new DeviceChange
                {
                    ChangeType = "Removed",
                    DeviceInstanceId = oldDevice.DeviceInstanceId,
                    DeviceName = oldDevice.Name,
                    OldValue = AppText.Pick(language, "Пристрій був у попередньому стані", "Device existed in previous state"),
                    NewValue = "-",
                    ChangeTime = DateTime.Now
                });
            }
        }

        foreach (var newDevice in newDevices)
        {
            if (!oldById.TryGetValue(newDevice.DeviceInstanceId, out var oldDevice))
            {
                continue;
            }

            var changedFields = GetChangedFields(oldDevice, newDevice, language);

            if (changedFields.Count > 0)
            {
                changes.Add(new DeviceChange
                {
                    ChangeType = "Changed",
                    DeviceInstanceId = newDevice.DeviceInstanceId,
                    DeviceName = newDevice.Name,
                    OldValue = string.Join("; ", changedFields.Select(field => $"{field.Name}: {field.OldValue}")),
                    NewValue = string.Join("; ", changedFields.Select(field => $"{field.Name}: {field.NewValue}")),
                    ChangeTime = DateTime.Now
                });
            }
        }

        return changes
            .OrderBy(change => change.ChangeType)
            .ThenBy(change => change.DeviceName)
            .ToList();
    }

    private static List<ChangedField> GetChangedFields(DeviceInfo oldDevice, DeviceInfo newDevice, AppLanguage language)
    {
        var fields = new List<ChangedField>();

        AddIfChanged(fields, AppText.Pick(language, "Назва", "Name"), oldDevice.Name, newDevice.Name);
        AddIfChanged(fields, AppText.Pick(language, "Клас", "Class"), oldDevice.ClassName, newDevice.ClassName);
        AddIfChanged(fields, AppText.Pick(language, "Виробник", "Manufacturer"), oldDevice.Manufacturer, newDevice.Manufacturer);
        AddIfChanged(fields, AppText.Pick(language, "Статус", "Status"), oldDevice.Status, newDevice.Status);
        AddIfChanged(fields, AppText.Pick(language, "Опис", "Description"), oldDevice.Description, newDevice.Description);

        return fields;
    }

    private static void AddIfChanged(List<ChangedField> fields, string name, string oldValue, string newValue)
    {
        string normalizedOldValue = oldValue.Trim();
        string normalizedNewValue = newValue.Trim();

        if (!string.Equals(normalizedOldValue, normalizedNewValue, StringComparison.OrdinalIgnoreCase))
        {
            fields.Add(new ChangedField(name, normalizedOldValue, normalizedNewValue));
        }
    }

    private sealed record ChangedField(string Name, string OldValue, string NewValue);
}

using System.Text;
using HardwareInventoryApp.Models;

namespace HardwareInventoryApp.Services;

public class ExportService
{
    public void ExportDevicesToCsv(string filePath, IEnumerable<DeviceInfo> devices)
    {
        var builder = new StringBuilder();

        builder.AppendLine("DeviceInstanceId;Name;ClassName;Manufacturer;Status;Description");

        foreach (var device in devices)
        {
            builder.AppendLine(
                $"{Escape(device.DeviceInstanceId)};" +
                $"{Escape(device.Name)};" +
                $"{Escape(device.ClassName)};" +
                $"{Escape(device.Manufacturer)};" +
                $"{Escape(device.Status)};" +
                $"{Escape(device.Description)}"
            );
        }

        File.WriteAllText(filePath, builder.ToString(), Encoding.UTF8);
    }

    public void ExportChangesToCsv(string filePath, IEnumerable<DeviceChange> changes)
    {
        var builder = new StringBuilder();

        builder.AppendLine("ChangeTime;ChangeType;DeviceName;DeviceInstanceId;OldValue;NewValue");

        foreach (var change in changes)
        {
            builder.AppendLine(
                $"{Escape(change.ChangeTime.ToString("dd.MM.yyyy HH:mm:ss"))};" +
                $"{Escape(TranslateChangeType(change.ChangeType))};" +
                $"{Escape(change.DeviceName)};" +
                $"{Escape(change.DeviceInstanceId)};" +
                $"{Escape(change.OldValue)};" +
                $"{Escape(change.NewValue)}"
            );
        }

        File.WriteAllText(filePath, builder.ToString(), Encoding.UTF8);
    }

    private static string TranslateChangeType(string changeType)
    {
        return changeType switch
        {
            "Added" => "Додано",
            "Removed" => "Видалено",
            "Changed" => "Змінено",
            _ => changeType
        };
    }

    private static string Escape(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        return value
            .Replace(";", ",")
            .Replace("\r", " ")
            .Replace("\n", " ")
            .Trim();
    }
}
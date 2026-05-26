namespace HardwareInventoryApp.UI;

public enum AppLanguage
{
    Ukrainian,
    English
}

public static class AppText
{
    public static string Pick(AppLanguage language, string ukrainian, string english)
    {
        return language == AppLanguage.Ukrainian ? ukrainian : english;
    }

    public static string NotSelected(AppLanguage language) => Pick(language, "Не вибрано", "Not selected");

    public static string AllCategories(AppLanguage language) => Pick(language, "Усі категорії", "All categories");

    public static string ChangeType(AppLanguage language, string changeType)
    {
        return changeType switch
        {
            "Added" => Pick(language, "Додано", "Added"),
            "Removed" => Pick(language, "Видалено", "Removed"),
            "Changed" => Pick(language, "Змінено", "Changed"),
            _ => changeType
        };
    }

    public static string Statistics(
        AppLanguage language,
        int total,
        int categories,
        int okCount,
        int notOkCount,
        int changeCount,
        int snapshotCount,
        int savedComputersCount)
    {
        return Pick(
            language,
            $"Статистика: пристроїв: {total}; категорій: {categories}; OK: {okCount}; проблемних/неактивних: {notOkCount}; змін у журналі: {changeCount}; знімків: {snapshotCount}; збережених ПК: {savedComputersCount}",
            $"Statistics: devices: {total}; categories: {categories}; OK: {okCount}; problematic/inactive: {notOkCount}; log changes: {changeCount}; snapshots: {snapshotCount}; saved PCs: {savedComputersCount}"
        );
    }

    public static string DeviceCount(AppLanguage language, int count)
    {
        return Pick(language, $"Пристроїв: {count}", $"Devices: {count}");
    }
}

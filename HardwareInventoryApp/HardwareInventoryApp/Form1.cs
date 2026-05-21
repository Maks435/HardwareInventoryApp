using System.Diagnostics;
using HardwareInventoryApp.Models;
using HardwareInventoryApp.Services;
using HardwareInventoryApp.UI;

namespace HardwareInventoryApp;

public partial class Form1 : Form
{
    private readonly DeviceService _deviceService = new();
    private readonly DatabaseService _databaseService = new();
    private readonly DeviceComparisonService _comparisonService = new();
    private readonly ExportService _exportService = new();

    private Form1LayoutControls _controls = null!;

    private List<DeviceInfo> _currentDevices = new();
    private List<DeviceChange> _currentChanges = new();
    private List<DeviceSnapshot> _currentSnapshots = new();

    private bool _isLoadingSavedComputers;

    public Form1()
    {
        InitializeComponent();

        _databaseService.Initialize();

        _controls = Form1LayoutBuilder.Build(this);

        ConnectEvents();

        SetDefaultInventoryNumber();
        LoadSavedComputers();
        LoadDatabaseInfoForCurrentInventory();

        SetStatus("Програма запущена. Натисніть \"Перевірити DLL\" для перевірки зв'язку з C++ модулем.");
        UpdateStatistics();
    }

    private void ConnectEvents()
    {
        _controls.CheckDllButton.Click += CheckDllButton_Click;
        _controls.ScanButton.Click += ScanButton_Click;
        _controls.SaveSnapshotButton.Click += SaveSnapshotButton_Click;
        _controls.CompareButton.Click += CompareButton_Click;
        _controls.RefreshLogButton.Click += RefreshLogButton_Click;
        _controls.ExportButton.Click += ExportButton_Click;
        _controls.ExportChangesButton.Click += ExportChangesButton_Click;
        _controls.ClearFiltersButton.Click += ClearFiltersButton_Click;
        _controls.OpenDataFolderButton.Click += OpenDataFolderButton_Click;
        _controls.DeleteComputerButton.Click += DeleteComputerButton_Click;
        _controls.ClearLogButton.Click += ClearLogButton_Click;
        _controls.ClearDatabaseButton.Click += ClearDatabaseButton_Click;
        _controls.SavedComputersComboBox.SelectedIndexChanged += SavedComputersComboBox_SelectedIndexChanged;
        _controls.SearchTextBox.TextChanged += FilterControls_Changed;
        _controls.CategoryFilterComboBox.SelectedIndexChanged += FilterControls_Changed;
    }

    private void SetDefaultInventoryNumber()
    {
        if (string.IsNullOrWhiteSpace(_controls.InventoryNumberTextBox.Text))
        {
            _controls.InventoryNumberTextBox.Text = Environment.MachineName;
        }
    }

    private void LoadSavedComputers()
    {
        _isLoadingSavedComputers = true;

        try
        {
            string currentInventoryNumber = GetInventoryNumber();

            _controls.SavedComputersComboBox.Items.Clear();
            _controls.SavedComputersComboBox.Items.Add("Не вибрано");

            foreach (var computer in _databaseService.GetAllComputers())
            {
                _controls.SavedComputersComboBox.Items.Add(computer.InventoryNumber);
            }

            int index = _controls.SavedComputersComboBox.Items.IndexOf(currentInventoryNumber);
            _controls.SavedComputersComboBox.SelectedIndex = index >= 0 ? index : 0;
        }
        finally
        {
            _isLoadingSavedComputers = false;
        }
    }

    private void SavedComputersComboBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_isLoadingSavedComputers)
        {
            return;
        }

        string? selectedValue = _controls.SavedComputersComboBox.SelectedItem?.ToString();

        if (string.IsNullOrWhiteSpace(selectedValue) || selectedValue == "Не вибрано")
        {
            return;
        }

        _controls.InventoryNumberTextBox.Text = selectedValue;

        LoadDatabaseInfoForCurrentInventory();
        SetStatus($"Вибрано збережений ПК з інвентарним номером {selectedValue}.");
    }

    private void CheckDllButton_Click(object? sender, EventArgs e)
    {
        try
        {
            string version = _deviceService.GetNativeModuleVersion();

            MessageBox.Show(
                version,
                "Перевірка DeviceCore.dll",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            SetStatus("C++ DLL успішно підключена.");
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Помилка перевірки DLL",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );

            SetStatus("Помилка під час перевірки DLL.");
        }
    }

    private void ScanButton_Click(object? sender, EventArgs e)
    {
        try
        {
            string inventoryNumber = GetInventoryNumber();

            if (string.IsNullOrWhiteSpace(inventoryNumber))
            {
                ShowInventoryNumberWarning();
                return;
            }

            SetStatus("Виконується сканування пристроїв ПК...");
            Cursor = Cursors.WaitCursor;

            _currentDevices = _deviceService.GetCurrentDevices();
            _currentChanges.Clear();

            FillCategoryFilter(_currentDevices);
            ShowDevices(_currentDevices);

            _controls.SaveSnapshotButton.Enabled = _currentDevices.Count > 0;
            _controls.CompareButton.Enabled = _currentDevices.Count > 0;
            _controls.ExportButton.Enabled = _currentDevices.Count > 0;

            AutoCompareIfSnapshotExists(inventoryNumber);

            SetStatus($"Сканування завершено для ПК {inventoryNumber}. Знайдено пристроїв: {_currentDevices.Count}.");
            UpdateStatistics();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Помилка сканування",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );

            SetStatus("Помилка під час сканування пристроїв.");
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private void AutoCompareIfSnapshotExists(string inventoryNumber)
    {
        if (!_databaseService.HasSnapshot(inventoryNumber))
        {
            _currentChanges.Clear();
            ShowChanges(_currentChanges);
            return;
        }

        List<DeviceInfo> previousDevices = _databaseService.GetLatestSnapshotDevices(inventoryNumber);
        _currentChanges = _comparisonService.CompareDevices(previousDevices, _currentDevices);

        ShowChanges(_currentChanges);

        _controls.ExportChangesButton.Enabled = _currentChanges.Count > 0;

        if (_currentChanges.Count > 0)
        {
            SetStatus($"Автоматичне порівняння виконано. Виявлено змін: {_currentChanges.Count}.");
        }
    }

    private void SaveSnapshotButton_Click(object? sender, EventArgs e)
    {
        try
        {
            string inventoryNumber = GetInventoryNumber();

            if (string.IsNullOrWhiteSpace(inventoryNumber))
            {
                ShowInventoryNumberWarning();
                return;
            }

            if (_currentDevices.Count == 0)
            {
                MessageBox.Show(
                    "Немає даних для збереження. Спочатку виконайте сканування пристроїв.",
                    "Збереження неможливе",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (_databaseService.HasSnapshot(inventoryNumber))
            {
                DialogResult confirmResult = MessageBox.Show(
                    "Для цього інвентарного номера вже існує збережений стан.\nНовий стан буде записаний як наступний знімок конфігурації.\n\nПродовжити?",
                    "Підтвердження збереження",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirmResult != DialogResult.Yes)
                {
                    SetStatus("Збереження стану скасовано користувачем.");
                    return;
                }
            }

            int snapshotId = _databaseService.SaveSnapshot(
                inventoryNumber,
                _currentDevices,
                "Стан збережено користувачем"
            );

            LoadSavedComputers();
            LoadSnapshotsForCurrentInventory();

            MessageBox.Show(
                $"Поточний стан апаратної конфігурації збережено.\nНомер знімка: {snapshotId}",
                "Стан збережено",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            SetStatus($"Стан ПК {inventoryNumber} збережено в базі даних. Знімок №{snapshotId}.");
            UpdateStatistics();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Помилка збереження",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );

            SetStatus("Помилка під час збереження стану конфігурації.");
        }
    }

    private void CompareButton_Click(object? sender, EventArgs e)
    {
        try
        {
            string inventoryNumber = GetInventoryNumber();

            if (string.IsNullOrWhiteSpace(inventoryNumber))
            {
                ShowInventoryNumberWarning();
                return;
            }

            if (_currentDevices.Count == 0)
            {
                MessageBox.Show(
                    "Немає поточного списку пристроїв. Спочатку виконайте сканування.",
                    "Порівняння неможливе",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (!_databaseService.HasSnapshot(inventoryNumber))
            {
                MessageBox.Show(
                    "Для цього інвентарного номера ще немає збереженого стану.\nСпочатку натисніть \"Зберегти стан\", а потім після нового сканування виконайте порівняння.",
                    "Немає попереднього стану",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }

            List<DeviceInfo> previousDevices = _databaseService.GetLatestSnapshotDevices(inventoryNumber);

            _currentChanges = _comparisonService.CompareDevices(previousDevices, _currentDevices);

            ShowChanges(_currentChanges);

            if (_currentChanges.Count > 0)
            {
                _databaseService.SaveChanges(inventoryNumber, _currentChanges);

                MessageBox.Show(
                    $"Порівняння завершено. Виявлено змін: {_currentChanges.Count}.",
                    "Зміни виявлено",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                SetStatus($"Порівняння завершено для ПК {inventoryNumber}. Виявлено змін: {_currentChanges.Count}.");
            }
            else
            {
                MessageBox.Show(
                    "Порівняння завершено. Змін апаратної конфігурації не виявлено.",
                    "Змін немає",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                SetStatus($"Порівняння завершено для ПК {inventoryNumber}. Змін не виявлено.");
            }

            LoadDatabaseInfoForCurrentInventory();
            UpdateStatistics();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Помилка порівняння",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );

            SetStatus("Помилка під час порівняння конфігурацій.");
        }
    }

    private void RefreshLogButton_Click(object? sender, EventArgs e)
    {
        LoadDatabaseInfoForCurrentInventory();
    }

    private void LoadDatabaseInfoForCurrentInventory()
    {
        LoadChangeLogForCurrentInventory();
        LoadSnapshotsForCurrentInventory();
    }

    private void LoadChangeLogForCurrentInventory()
    {
        try
        {
            string inventoryNumber = GetInventoryNumber();

            if (string.IsNullOrWhiteSpace(inventoryNumber))
            {
                return;
            }

            _currentChanges = _databaseService.GetChangeLog(inventoryNumber);

            ShowChanges(_currentChanges);

            _controls.ExportChangesButton.Enabled = _currentChanges.Count > 0;

            SetStatus($"Журнал змін оновлено для ПК {inventoryNumber}. Записів: {_currentChanges.Count}.");
            UpdateStatistics();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Помилка оновлення журналу",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );

            SetStatus("Помилка під час оновлення журналу змін.");
        }
    }

    private void LoadSnapshotsForCurrentInventory()
    {
        try
        {
            string inventoryNumber = GetInventoryNumber();

            if (string.IsNullOrWhiteSpace(inventoryNumber))
            {
                _currentSnapshots.Clear();
                ShowSnapshots(_currentSnapshots);
                return;
            }

            _currentSnapshots = _databaseService.GetSnapshots(inventoryNumber);

            ShowSnapshots(_currentSnapshots);
            UpdateStatistics();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Помилка завантаження історії знімків",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    private void DeleteComputerButton_Click(object? sender, EventArgs e)
    {
        string inventoryNumber = GetInventoryNumber();

        if (string.IsNullOrWhiteSpace(inventoryNumber))
        {
            ShowInventoryNumberWarning();
            return;
        }

        DialogResult result = MessageBox.Show(
            $"Видалити ПК \"{inventoryNumber}\" з бази?\n\nБудуть видалені всі знімки, всі пристрої зі знімків та весь журнал змін для цього ПК.",
            "Підтвердження видалення ПК",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning
        );

        if (result != DialogResult.Yes)
        {
            return;
        }

        try
        {
            _databaseService.DeleteComputer(inventoryNumber);

            _currentChanges.Clear();
            _currentSnapshots.Clear();

            ShowChanges(_currentChanges);
            ShowSnapshots(_currentSnapshots);

            LoadSavedComputers();

            SetStatus($"ПК {inventoryNumber} видалено з бази даних.");
            UpdateStatistics();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Помилка видалення ПК",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    private void ClearLogButton_Click(object? sender, EventArgs e)
    {
        string inventoryNumber = GetInventoryNumber();

        if (string.IsNullOrWhiteSpace(inventoryNumber))
        {
            ShowInventoryNumberWarning();
            return;
        }

        DialogResult result = MessageBox.Show(
            $"Очистити журнал змін для ПК \"{inventoryNumber}\"?",
            "Підтвердження очищення журналу",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning
        );

        if (result != DialogResult.Yes)
        {
            return;
        }

        try
        {
            _databaseService.ClearChangeLog(inventoryNumber);

            _currentChanges.Clear();

            ShowChanges(_currentChanges);

            SetStatus($"Журнал змін для ПК {inventoryNumber} очищено.");
            UpdateStatistics();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Помилка очищення журналу",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    private void ClearDatabaseButton_Click(object? sender, EventArgs e)
    {
        DialogResult result = MessageBox.Show(
            "Очистити всю базу даних?\n\nБудуть видалені всі ПК, усі знімки, усі пристрої зі знімків та всі записи журналу змін.",
            "Підтвердження очищення бази",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning
        );

        if (result != DialogResult.Yes)
        {
            return;
        }

        try
        {
            _databaseService.ClearDatabase();

            _currentChanges.Clear();
            _currentSnapshots.Clear();

            ShowChanges(_currentChanges);
            ShowSnapshots(_currentSnapshots);

            LoadSavedComputers();

            SetStatus("Базу даних повністю очищено.");
            UpdateStatistics();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Помилка очищення бази",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    private void ExportButton_Click(object? sender, EventArgs e)
    {
        if (_currentDevices.Count == 0)
        {
            MessageBox.Show(
                "Немає даних для експорту. Спочатку виконайте сканування пристроїв.",
                "Експорт неможливий",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );

            return;
        }

        string fileName = $"devices_{GetSafeInventoryNumber()}_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

        using var saveFileDialog = new SaveFileDialog
        {
            Title = "Зберегти список пристроїв",
            Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
            FileName = fileName
        };

        if (saveFileDialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            _exportService.ExportDevicesToCsv(saveFileDialog.FileName, _currentDevices);

            MessageBox.Show(
                "Список пристроїв успішно експортовано.",
                "Експорт завершено",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            SetStatus($"Експорт списку пристроїв виконано: {saveFileDialog.FileName}");
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Помилка експорту",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );

            SetStatus("Помилка під час експорту CSV.");
        }
    }

    private void ExportChangesButton_Click(object? sender, EventArgs e)
    {
        if (_currentChanges.Count == 0)
        {
            MessageBox.Show(
                "Немає записів журналу для експорту.",
                "Експорт неможливий",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );

            return;
        }

        string fileName = $"changes_{GetSafeInventoryNumber()}_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

        using var saveFileDialog = new SaveFileDialog
        {
            Title = "Зберегти журнал змін",
            Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
            FileName = fileName
        };

        if (saveFileDialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            _exportService.ExportChangesToCsv(saveFileDialog.FileName, _currentChanges);

            MessageBox.Show(
                "Журнал змін успішно експортовано.",
                "Експорт завершено",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            SetStatus($"Експорт журналу змін виконано: {saveFileDialog.FileName}");
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Помилка експорту журналу",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );

            SetStatus("Помилка під час експорту журналу змін.");
        }
    }

    private void ClearFiltersButton_Click(object? sender, EventArgs e)
    {
        _controls.SearchTextBox.Text = string.Empty;

        if (_controls.CategoryFilterComboBox.Items.Count > 0)
        {
            _controls.CategoryFilterComboBox.SelectedIndex = 0;
        }

        ShowDevices(_currentDevices);
        UpdateStatistics();

        SetStatus("Фільтри очищено.");
    }

    private void OpenDataFolderButton_Click(object? sender, EventArgs e)
    {
        try
        {
            Directory.CreateDirectory(_databaseService.DatabaseDirectory);

            Process.Start(new ProcessStartInfo
            {
                FileName = "explorer.exe",
                Arguments = _databaseService.DatabaseDirectory,
                UseShellExecute = true
            });

            SetStatus($"Відкрито папку даних: {_databaseService.DatabaseDirectory}");
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Помилка відкриття папки",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    private void FilterControls_Changed(object? sender, EventArgs e)
    {
        ApplyDeviceFilters();
    }

    private void ApplyDeviceFilters()
    {
        if (_currentDevices.Count == 0)
        {
            return;
        }

        string searchText = _controls.SearchTextBox.Text.Trim().ToLowerInvariant();
        string selectedCategory = _controls.CategoryFilterComboBox.SelectedItem?.ToString() ?? "Усі категорії";

        IEnumerable<DeviceInfo> filtered = _currentDevices;

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            filtered = filtered.Where(device =>
                device.Name.ToLowerInvariant().Contains(searchText) ||
                device.DeviceInstanceId.ToLowerInvariant().Contains(searchText) ||
                device.Description.ToLowerInvariant().Contains(searchText) ||
                device.Manufacturer.ToLowerInvariant().Contains(searchText) ||
                device.ClassName.ToLowerInvariant().Contains(searchText)
            );
        }

        if (selectedCategory != "Усі категорії")
        {
            filtered = filtered.Where(device => device.ClassName == selectedCategory);
        }

        var filteredList = filtered.ToList();

        ShowDevices(filteredList);
        SetStatistics(filteredList.Count);
        UpdateStatistics(filteredList);
    }

    private void FillCategoryFilter(List<DeviceInfo> devices)
    {
        string previousValue = _controls.CategoryFilterComboBox.SelectedItem?.ToString() ?? "Усі категорії";

        _controls.CategoryFilterComboBox.SelectedIndexChanged -= FilterControls_Changed;

        _controls.CategoryFilterComboBox.Items.Clear();
        _controls.CategoryFilterComboBox.Items.Add("Усі категорії");

        foreach (string category in devices
                     .Select(device => device.ClassName)
                     .Where(category => !string.IsNullOrWhiteSpace(category))
                     .Distinct()
                     .OrderBy(category => category))
        {
            _controls.CategoryFilterComboBox.Items.Add(category);
        }

        int previousIndex = _controls.CategoryFilterComboBox.Items.IndexOf(previousValue);
        _controls.CategoryFilterComboBox.SelectedIndex = previousIndex >= 0 ? previousIndex : 0;

        _controls.CategoryFilterComboBox.SelectedIndexChanged += FilterControls_Changed;
    }

    private void ShowDevices(List<DeviceInfo> devices)
    {
        var grid = _controls.DevicesGrid;

        grid.Rows.Clear();

        foreach (var device in devices)
        {
            int rowIndex = grid.Rows.Add(
                device.DeviceInstanceId,
                device.Name,
                device.ClassName,
                device.Manufacturer,
                device.Status,
                device.Description
            );

            var row = grid.Rows[rowIndex];

            if (device.Status.Contains("Problem", StringComparison.OrdinalIgnoreCase))
            {
                row.DefaultCellStyle.BackColor = UiTheme.RemovedColor;
            }
            else if (!device.Status.Equals("OK", StringComparison.OrdinalIgnoreCase))
            {
                row.DefaultCellStyle.BackColor = UiTheme.ChangedColor;
            }
        }
    }

    private void ShowChanges(List<DeviceChange> changes)
    {
        var grid = _controls.ChangesGrid;

        grid.Rows.Clear();

        foreach (var change in changes)
        {
            int rowIndex = grid.Rows.Add(
                TranslateChangeType(change.ChangeType),
                change.DeviceName,
                change.DeviceInstanceId,
                change.OldValue,
                change.NewValue,
                change.ChangeTime.ToString("dd.MM.yyyy HH:mm:ss")
            );

            var row = grid.Rows[rowIndex];

            if (change.ChangeType == "Added")
            {
                row.DefaultCellStyle.BackColor = UiTheme.AddedColor;
            }
            else if (change.ChangeType == "Removed")
            {
                row.DefaultCellStyle.BackColor = UiTheme.RemovedColor;
            }
            else if (change.ChangeType == "Changed")
            {
                row.DefaultCellStyle.BackColor = UiTheme.ChangedColor;
            }
        }

        _controls.ExportChangesButton.Enabled = changes.Count > 0;
    }

    private void ShowSnapshots(List<DeviceSnapshot> snapshots)
    {
        var grid = _controls.SnapshotsGrid;

        grid.Rows.Clear();

        foreach (var snapshot in snapshots)
        {
            grid.Rows.Add(
                snapshot.Id,
                snapshot.ScanTime.ToString("dd.MM.yyyy HH:mm:ss"),
                snapshot.DeviceCount,
                snapshot.Comment
            );
        }
    }

    private void UpdateStatistics()
    {
        UpdateStatistics(_currentDevices);
    }

    private void UpdateStatistics(List<DeviceInfo> devices)
    {
        int total = devices.Count;
        int categories = devices
            .Select(device => device.ClassName)
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .Distinct()
            .Count();

        int okCount = devices.Count(device =>
            device.Status.Equals("OK", StringComparison.OrdinalIgnoreCase));

        int notOkCount = total - okCount;

        int changeCount = _currentChanges.Count;
        int snapshotCount = _currentSnapshots.Count;

        int savedComputersCount = 0;

        try
        {
            savedComputersCount = _databaseService.GetSavedComputerCount();
        }
        catch
        {
            savedComputersCount = 0;
        }

        SetStatistics(total);

        _controls.DetailedStatisticsLabel.Text =
            $"Статистика: пристроїв: {total}; категорій: {categories}; OK: {okCount}; проблемних/неактивних: {notOkCount}; змін у журналі: {changeCount}; знімків: {snapshotCount}; збережених ПК: {savedComputersCount}";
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

    private string GetInventoryNumber()
    {
        return _controls.InventoryNumberTextBox.Text.Trim();
    }

    private string GetSafeInventoryNumber()
    {
        string inventoryNumber = GetInventoryNumber();

        if (string.IsNullOrWhiteSpace(inventoryNumber))
        {
            inventoryNumber = "unknown_pc";
        }

        foreach (char invalidChar in Path.GetInvalidFileNameChars())
        {
            inventoryNumber = inventoryNumber.Replace(invalidChar, '_');
        }

        return inventoryNumber;
    }

    private static void ShowInventoryNumberWarning()
    {
        MessageBox.Show(
            "Введіть інвентарний номер ПК.",
            "Потрібен інвентарний номер",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning
        );
    }

    private void SetStatus(string message)
    {
        _controls.StatusLabel.Text = message;
    }

    private void SetStatistics(int deviceCount)
    {
        _controls.StatisticsLabel.Text = $"Пристроїв: {deviceCount}";
    }
}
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
    private AppLanguage _language = AppLanguage.Ukrainian;

    private List<DeviceInfo> _currentDevices = new();
    private List<DeviceChange> _currentChanges = new();
    private List<DeviceSnapshot> _currentSnapshots = new();

    private bool _isLoadingSavedComputers;

    public Form1()
    {
        InitializeComponent();

        _databaseService.Initialize();

        _controls = Form1LayoutBuilder.Build(this, _language);

        ConnectEvents();

        SetDefaultInventoryNumber();
        LoadSavedComputers();
        LoadDatabaseInfoForCurrentInventory();

        SetStatus(T("Програма запущена.", "Application started."));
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
        _controls.LanguageButton.Click += LanguageButton_Click;
        _controls.ThemeButton.Click += ThemeButton_Click;
        _controls.AboutAuthorButton.Click += AboutAuthorButton_Click;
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
            _controls.SavedComputersComboBox.Items.Add(AppText.NotSelected(_language));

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

        if (string.IsNullOrWhiteSpace(selectedValue) || selectedValue == AppText.NotSelected(_language))
        {
            return;
        }

        _controls.InventoryNumberTextBox.Text = selectedValue;

        LoadDatabaseInfoForCurrentInventory();
        SetStatus(T(
            $"Вибрано збережений ПК з інвентарним номером {selectedValue}.",
            $"Selected saved PC with inventory number {selectedValue}."
        ));
    }

    private void LanguageButton_Click(object? sender, EventArgs e)
    {
        _language = _language == AppLanguage.Ukrainian ? AppLanguage.English : AppLanguage.Ukrainian;
        RebuildInterface(T("Мову інтерфейсу змінено.", "Interface language changed."));
    }

    private void ThemeButton_Click(object? sender, EventArgs e)
    {
        UiTheme.CurrentTheme = UiTheme.CurrentTheme == AppTheme.Light ? AppTheme.Dark : AppTheme.Light;
        RebuildInterface(T("Тему інтерфейсу змінено.", "Interface theme changed."));
    }

    private void AboutAuthorButton_Click(object? sender, EventArgs e)
    {
        MessageBox.Show(
            "Теодорович Максим Михайлович",
            T("Про автора", "About the author"),
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        );
    }

    private void RebuildInterface(string statusMessage)
    {
        string inventoryNumber = _controls.InventoryNumberTextBox.Text;
        string searchText = _controls.SearchTextBox.Text;
        bool saveEnabled = _controls.SaveSnapshotButton.Enabled;
        bool compareEnabled = _controls.CompareButton.Enabled;
        bool exportEnabled = _controls.ExportButton.Enabled;
        bool exportChangesEnabled = _controls.ExportChangesButton.Enabled;

        _controls = Form1LayoutBuilder.Build(this, _language);
        ConnectEvents();

        _controls.InventoryNumberTextBox.Text = inventoryNumber;
        _controls.SearchTextBox.Text = searchText;
        _controls.SaveSnapshotButton.Enabled = saveEnabled;
        _controls.CompareButton.Enabled = compareEnabled;
        _controls.ExportButton.Enabled = exportEnabled;
        _controls.ExportChangesButton.Enabled = exportChangesEnabled;

        LoadSavedComputers();
        FillCategoryFilter(_currentDevices);
        ShowDevices(_currentDevices);
        ShowChanges(_currentChanges);
        ShowSnapshots(_currentSnapshots);
        UpdateStatistics();
        SetStatus(statusMessage);
    }

    private void CheckDllButton_Click(object? sender, EventArgs e)
    {
        try
        {
            string version = _deviceService.GetNativeModuleVersion();

            MessageBox.Show(
                version,
                T("Перевірка DeviceCore.dll", "DeviceCore.dll check"),
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            SetStatus(T("C++ DLL успішно підключена.", "C++ DLL connected successfully."));
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                T("Помилка перевірки DLL", "DLL check error"),
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );

            SetStatus(T("Помилка під час перевірки DLL.", "Error while checking the DLL."));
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

            SetStatus(T("Виконується сканування пристроїв ПК...", "Scanning PC devices..."));
            Cursor = Cursors.WaitCursor;

            _currentDevices = _deviceService.GetCurrentDevices();
            _currentChanges.Clear();

            FillCategoryFilter(_currentDevices);
            ShowDevices(_currentDevices);

            _controls.SaveSnapshotButton.Enabled = _currentDevices.Count > 0;
            _controls.CompareButton.Enabled = _currentDevices.Count > 0;
            _controls.ExportButton.Enabled = _currentDevices.Count > 0;

            AutoCompareIfSnapshotExists(inventoryNumber);

            SetStatus(T(
                $"Сканування завершено для ПК {inventoryNumber}. Знайдено пристроїв: {_currentDevices.Count}.",
                $"Scan completed for PC {inventoryNumber}. Devices found: {_currentDevices.Count}."
            ));
            UpdateStatistics();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                T("Помилка сканування", "Scan error"),
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );

            SetStatus(T("Помилка під час сканування пристроїв.", "Error while scanning devices."));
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
        _currentChanges = _comparisonService.CompareDevices(previousDevices, _currentDevices, _language);

        ShowChanges(_currentChanges);

        _controls.ExportChangesButton.Enabled = _currentChanges.Count > 0;

        if (_currentChanges.Count > 0)
        {
            SetStatus(T(
                $"Автоматичне порівняння виконано. Виявлено змін: {_currentChanges.Count}.",
                $"Automatic comparison completed. Changes found: {_currentChanges.Count}."
            ));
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
                    T("Немає даних для збереження. Спочатку виконайте сканування пристроїв.", "No data to save. Scan devices first."),
                    T("Збереження неможливе", "Save unavailable"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (_databaseService.HasSnapshot(inventoryNumber))
            {
                DialogResult confirmResult = MessageBox.Show(
                    T("Для цього інвентарного номера вже існує збережений стан.\nНовий стан буде записаний як наступний знімок конфігурації.\n\nПродовжити?", "A saved state already exists for this inventory number.\nThe new state will be saved as the next configuration snapshot.\n\nContinue?"),
                    T("Підтвердження збереження", "Save confirmation"),
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirmResult != DialogResult.Yes)
                {
                    SetStatus(T("Збереження стану скасовано користувачем.", "State saving was canceled by the user."));
                    return;
                }
            }

            int snapshotId = _databaseService.SaveSnapshot(
                inventoryNumber,
                _currentDevices,
                T("Стан збережено користувачем", "State saved by user")
            );

            LoadSavedComputers();
            LoadSnapshotsForCurrentInventory();

            MessageBox.Show(
                T($"Поточний стан апаратної конфігурації збережено.\nНомер знімка: {snapshotId}", $"Current hardware configuration state saved.\nSnapshot number: {snapshotId}"),
                T("Стан збережено", "State saved"),
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            SetStatus(T(
                $"Стан ПК {inventoryNumber} збережено в базі даних. Знімок №{snapshotId}.",
                $"PC {inventoryNumber} state saved to the database. Snapshot #{snapshotId}."
            ));
            UpdateStatistics();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                T("Помилка збереження", "Save error"),
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );

            SetStatus(T("Помилка під час збереження стану конфігурації.", "Error while saving configuration state."));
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
                    T("Немає поточного списку пристроїв. Спочатку виконайте сканування.", "There is no current device list. Run a scan first."),
                    T("Порівняння неможливе", "Comparison unavailable"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (!_databaseService.HasSnapshot(inventoryNumber))
            {
                MessageBox.Show(
                    T("Для цього інвентарного номера ще немає збереженого стану.\nСпочатку натисніть \"Зберегти стан\", а потім після нового сканування виконайте порівняння.", "There is no saved state for this inventory number yet.\nClick \"Save state\" first, then run a new scan and compare."),
                    T("Немає попереднього стану", "No previous state"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }

            List<DeviceInfo> previousDevices = _databaseService.GetLatestSnapshotDevices(inventoryNumber);

            _currentChanges = _comparisonService.CompareDevices(previousDevices, _currentDevices, _language);

            ShowChanges(_currentChanges);

            if (_currentChanges.Count > 0)
            {
                _databaseService.SaveChanges(inventoryNumber, _currentChanges);

                MessageBox.Show(
                    T($"Порівняння завершено. Виявлено змін: {_currentChanges.Count}.", $"Comparison completed. Changes found: {_currentChanges.Count}."),
                    T("Зміни виявлено", "Changes found"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                SetStatus(T(
                    $"Порівняння завершено для ПК {inventoryNumber}. Виявлено змін: {_currentChanges.Count}.",
                    $"Comparison completed for PC {inventoryNumber}. Changes found: {_currentChanges.Count}."
                ));
            }
            else
            {
                MessageBox.Show(
                    T("Порівняння завершено. Змін апаратної конфігурації не виявлено.", "Comparison completed. No hardware configuration changes found."),
                    T("Змін немає", "No changes"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                SetStatus(T(
                    $"Порівняння завершено для ПК {inventoryNumber}. Змін не виявлено.",
                    $"Comparison completed for PC {inventoryNumber}. No changes found."
                ));
            }

            LoadDatabaseInfoForCurrentInventory();
            UpdateStatistics();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                T("Помилка порівняння", "Comparison error"),
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );

            SetStatus(T("Помилка під час порівняння конфігурацій.", "Error while comparing configurations."));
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

            SetStatus(T(
                $"Журнал змін оновлено для ПК {inventoryNumber}. Записів: {_currentChanges.Count}.",
                $"Change log refreshed for PC {inventoryNumber}. Records: {_currentChanges.Count}."
            ));
            UpdateStatistics();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                T("Помилка оновлення журналу", "Log refresh error"),
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );

            SetStatus(T("Помилка під час оновлення журналу змін.", "Error while refreshing the change log."));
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
                T("Помилка завантаження історії знімків", "Snapshot history load error"),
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
            T($"Видалити ПК \"{inventoryNumber}\" з бази?\n\nБудуть видалені всі знімки, всі пристрої зі знімків та весь журнал змін для цього ПК.", $"Delete PC \"{inventoryNumber}\" from the database?\n\nAll snapshots, all devices from snapshots, and the whole change log for this PC will be deleted."),
            T("Підтвердження видалення ПК", "PC deletion confirmation"),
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

            SetStatus(T($"ПК {inventoryNumber} видалено з бази даних.", $"PC {inventoryNumber} deleted from the database."));
            UpdateStatistics();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                T("Помилка видалення ПК", "PC deletion error"),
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
            T($"Очистити журнал змін для ПК \"{inventoryNumber}\"?", $"Clear the change log for PC \"{inventoryNumber}\"?"),
            T("Підтвердження очищення журналу", "Log clearing confirmation"),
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

            SetStatus(T($"Журнал змін для ПК {inventoryNumber} очищено.", $"Change log for PC {inventoryNumber} cleared."));
            UpdateStatistics();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                T("Помилка очищення журналу", "Log clearing error"),
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    private void ClearDatabaseButton_Click(object? sender, EventArgs e)
    {
        DialogResult result = MessageBox.Show(
            T("Очистити всю базу даних?\n\nБудуть видалені всі ПК, усі знімки, усі пристрої зі знімків та всі записи журналу змін.", "Clear the entire database?\n\nAll PCs, snapshots, devices from snapshots, and change log records will be deleted."),
            T("Підтвердження очищення бази", "Database clearing confirmation"),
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

            SetStatus(T("Базу даних повністю очищено.", "Database fully cleared."));
            UpdateStatistics();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                T("Помилка очищення бази", "Database clearing error"),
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
                T("Немає даних для експорту. Спочатку виконайте сканування пристроїв.", "No data to export. Scan devices first."),
                T("Експорт неможливий", "Export unavailable"),
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );

            return;
        }

        string fileName = $"devices_{GetSafeInventoryNumber()}_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

        using var saveFileDialog = new SaveFileDialog
        {
            Title = T("Зберегти список пристроїв", "Save device list"),
            Filter = T("CSV файли (*.csv)|*.csv|Усі файли (*.*)|*.*", "CSV files (*.csv)|*.csv|All files (*.*)|*.*"),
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
                T("Список пристроїв успішно експортовано.", "Device list exported successfully."),
                T("Експорт завершено", "Export completed"),
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            SetStatus(T(
                $"Експорт списку пристроїв виконано: {saveFileDialog.FileName}",
                $"Device list export completed: {saveFileDialog.FileName}"
            ));
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                T("Помилка експорту", "Export error"),
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );

            SetStatus(T("Помилка під час експорту CSV.", "Error while exporting CSV."));
        }
    }

    private void ExportChangesButton_Click(object? sender, EventArgs e)
    {
        if (_currentChanges.Count == 0)
        {
            MessageBox.Show(
                T("Немає записів журналу для експорту.", "There are no log records to export."),
                T("Експорт неможливий", "Export unavailable"),
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );

            return;
        }

        string fileName = $"changes_{GetSafeInventoryNumber()}_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

        using var saveFileDialog = new SaveFileDialog
        {
            Title = T("Зберегти журнал змін", "Save change log"),
            Filter = T("CSV файли (*.csv)|*.csv|Усі файли (*.*)|*.*", "CSV files (*.csv)|*.csv|All files (*.*)|*.*"),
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
                T("Журнал змін успішно експортовано.", "Change log exported successfully."),
                T("Експорт завершено", "Export completed"),
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            SetStatus(T(
                $"Експорт журналу змін виконано: {saveFileDialog.FileName}",
                $"Change log export completed: {saveFileDialog.FileName}"
            ));
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                T("Помилка експорту журналу", "Change log export error"),
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );

            SetStatus(T("Помилка під час експорту журналу змін.", "Error while exporting the change log."));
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

        SetStatus(T("Фільтри очищено.", "Filters cleared."));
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

            SetStatus(T(
                $"Відкрито папку даних: {_databaseService.DatabaseDirectory}",
                $"Data folder opened: {_databaseService.DatabaseDirectory}"
            ));
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                T("Помилка відкриття папки", "Folder opening error"),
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
        string selectedCategory = _controls.CategoryFilterComboBox.SelectedItem?.ToString() ?? AppText.AllCategories(_language);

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

        if (selectedCategory != AppText.AllCategories(_language))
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
        string previousValue = _controls.CategoryFilterComboBox.SelectedItem?.ToString() ?? AppText.AllCategories(_language);

        _controls.CategoryFilterComboBox.SelectedIndexChanged -= FilterControls_Changed;

        _controls.CategoryFilterComboBox.Items.Clear();
        _controls.CategoryFilterComboBox.Items.Add(AppText.AllCategories(_language));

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
                AppText.ChangeType(_language, change.ChangeType),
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
            AppText.Statistics(_language, total, categories, okCount, notOkCount, changeCount, snapshotCount, savedComputersCount);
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

    private void ShowInventoryNumberWarning()
    {
        MessageBox.Show(
            T("Введіть інвентарний номер ПК.", "Enter the PC inventory number."),
            T("Потрібен інвентарний номер", "Inventory number required"),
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
        _controls.StatisticsLabel.Text = AppText.DeviceCount(_language, deviceCount);
    }

    private string T(string ukrainian, string english)
    {
        return AppText.Pick(_language, ukrainian, english);
    }
}

using System.Drawing;
using System.Windows.Forms;

namespace HardwareInventoryApp.UI;

public class Form1LayoutControls
{
    public TextBox InventoryNumberTextBox { get; init; } = null!;
    public ComboBox SavedComputersComboBox { get; init; } = null!;

    public Button ScanButton { get; init; } = null!;
    public Button CheckDllButton { get; init; } = null!;
    public Button SaveSnapshotButton { get; init; } = null!;
    public Button CompareButton { get; init; } = null!;
    public Button RefreshLogButton { get; init; } = null!;
    public Button ExportButton { get; init; } = null!;
    public Button ExportChangesButton { get; init; } = null!;
    public Button ClearFiltersButton { get; init; } = null!;
    public Button OpenDataFolderButton { get; init; } = null!;
    public Button DeleteComputerButton { get; init; } = null!;
    public Button ClearLogButton { get; init; } = null!;
    public Button ClearDatabaseButton { get; init; } = null!;
    public Button LanguageButton { get; init; } = null!;
    public Button ThemeButton { get; init; } = null!;
    public Button AboutAuthorButton { get; init; } = null!;

    public ComboBox CategoryFilterComboBox { get; init; } = null!;
    public TextBox SearchTextBox { get; init; } = null!;

    public Label StatusLabel { get; init; } = null!;
    public Label StatisticsLabel { get; init; } = null!;
    public Label DetailedStatisticsLabel { get; init; } = null!;

    public DataGridView DevicesGrid { get; init; } = null!;
    public DataGridView ChangesGrid { get; init; } = null!;
    public DataGridView SnapshotsGrid { get; init; } = null!;
}

public static class Form1LayoutBuilder
{
    public static Form1LayoutControls Build(Form form, AppLanguage language)
    {
        form.Text = AppText.Pick(language, "Монітор апаратної конфігурації", "Hardware Inventory Monitor");
        form.MinimumSize = new Size(1280, 820);
        form.StartPosition = FormStartPosition.CenterScreen;
        form.Font = UiTheme.RegularFont;
        form.BackColor = UiTheme.WindowBackground;

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            Padding = UiTheme.PagePadding,
            BackColor = UiTheme.WindowBackground
        };

        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 96));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 300));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));

        var headerPanel = BuildHeaderPanel(language);
        var controlPanel = BuildControlPanel(language);
        var tabControl = BuildTabControl(language);
        var statusPanel = BuildStatusPanel(language);

        root.Controls.Add(headerPanel.Panel, 0, 0);
        root.Controls.Add(controlPanel.Panel, 0, 1);
        root.Controls.Add(tabControl.TabControl, 0, 2);
        root.Controls.Add(statusPanel.Panel, 0, 3);

        form.Controls.Clear();
        form.Controls.Add(root);

        return new Form1LayoutControls
        {
            InventoryNumberTextBox = controlPanel.InventoryNumberTextBox,
            SavedComputersComboBox = controlPanel.SavedComputersComboBox,

            ScanButton = controlPanel.ScanButton,
            CheckDllButton = controlPanel.CheckDllButton,
            SaveSnapshotButton = controlPanel.SaveSnapshotButton,
            CompareButton = controlPanel.CompareButton,
            RefreshLogButton = controlPanel.RefreshLogButton,
            ExportButton = controlPanel.ExportButton,
            ExportChangesButton = controlPanel.ExportChangesButton,
            ClearFiltersButton = controlPanel.ClearFiltersButton,
            OpenDataFolderButton = controlPanel.OpenDataFolderButton,
            DeleteComputerButton = controlPanel.DeleteComputerButton,
            ClearLogButton = controlPanel.ClearLogButton,
            ClearDatabaseButton = controlPanel.ClearDatabaseButton,
            LanguageButton = headerPanel.LanguageButton,
            ThemeButton = headerPanel.ThemeButton,
            AboutAuthorButton = headerPanel.AboutAuthorButton,

            CategoryFilterComboBox = controlPanel.CategoryFilterComboBox,
            SearchTextBox = controlPanel.SearchTextBox,

            DetailedStatisticsLabel = controlPanel.DetailedStatisticsLabel,
            StatusLabel = statusPanel.StatusLabel,
            StatisticsLabel = statusPanel.StatisticsLabel,

            DevicesGrid = tabControl.DevicesGrid,
            ChangesGrid = tabControl.ChangesGrid,
            SnapshotsGrid = tabControl.SnapshotsGrid
        };
    }

    private static HeaderPanelResult BuildHeaderPanel(AppLanguage language)
    {
        var panel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTheme.HeaderBackground,
            Padding = new Padding(20, 12, 20, 12),
            Margin = new Padding(0, 0, 0, 10)
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = UiTheme.HeaderBackground
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 390));

        var titleArea = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTheme.HeaderBackground
        };

        var titleLabel = new Label
        {
            Text = AppText.Pick(language, "Інвентаризація апаратної конфігурації ПК", "PC Hardware Configuration Inventory"),
            Dock = DockStyle.Top,
            Height = 34,
            Font = UiTheme.TitleFont,
            ForeColor = UiTheme.HeaderText,
            TextAlign = ContentAlignment.MiddleLeft
        };

        var subtitleLabel = new Label
        {
            Text = AppText.Pick(language, "Отримання списку пристроїв, облік за інвентарним номером та контроль змін конфігурації", "Device list scanning, inventory tracking, and configuration change control"),
            Dock = DockStyle.Top,
            Height = 30,
            Font = UiTheme.RegularFont,
            ForeColor = Color.FromArgb(226, 239, 255),
            TextAlign = ContentAlignment.MiddleLeft
        };

        var headerActions = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            BackColor = UiTheme.HeaderBackground,
            Padding = new Padding(0, 9, 0, 0)
        };

        var languageButton = CreateHeaderButton(language == AppLanguage.Ukrainian ? "EN" : "UA", 56);
        var themeButton = CreateHeaderButton(
            UiTheme.CurrentTheme == AppTheme.Dark
                ? AppText.Pick(language, "Світла", "Light")
                : AppText.Pick(language, "Темна", "Dark"),
            92);
        var aboutAuthorButton = CreateHeaderButton(AppText.Pick(language, "Про автора", "About"), 112);

        headerActions.Controls.Add(languageButton);
        headerActions.Controls.Add(themeButton);
        headerActions.Controls.Add(aboutAuthorButton);

        titleArea.Controls.Add(subtitleLabel);
        titleArea.Controls.Add(titleLabel);

        layout.Controls.Add(titleArea, 0, 0);
        layout.Controls.Add(headerActions, 1, 0);
        panel.Controls.Add(layout);

        return new HeaderPanelResult(panel, languageButton, themeButton, aboutAuthorButton);
    }

    private static ControlPanelResult BuildControlPanel(AppLanguage language)
    {
        var outerPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTheme.CardBackground,
            Padding = new Padding(16, 14, 16, 14),
            Margin = new Padding(0, 0, 0, 10)
        };

        var mainLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            BackColor = UiTheme.CardBackground
        };

        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));

        var firstRow = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 5,
            RowCount = 1,
            BackColor = UiTheme.CardBackground
        };

        firstRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190));
        firstRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        firstRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145));
        firstRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 300));
        firstRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145));

        var inventoryLabel = UiTheme.CreateCaptionLabel(AppText.Pick(language, "Інвентарний номер:", "Inventory number:"));

        var inventoryTextBox = new TextBox
        {
            Dock = DockStyle.Fill,
            PlaceholderText = AppText.Pick(language, "Наприклад: PC-001", "Example: PC-001"),
            Margin = new Padding(0, 6, 12, 6)
        };
        UiTheme.ApplyTextBoxStyle(inventoryTextBox);

        var savedComputersLabel = UiTheme.CreateCaptionLabel(AppText.Pick(language, "Збережені ПК:", "Saved PCs:"));

        var savedComputersComboBox = new ComboBox
        {
            Dock = DockStyle.Fill,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Margin = new Padding(0, 6, 12, 6),
            IntegralHeight = false,
            MaxDropDownItems = 10
        };
        UiTheme.ApplyComboBoxStyle(savedComputersComboBox);

        var scanButton = CreatePrimaryButton(AppText.Pick(language, "Сканувати", "Scan"), 135);

        // Службова кнопка перевірки DLL більше не додається на форму.
        // Об'єкт залишено, щоб не змінювати Form1.cs і не ламати прив'язку події.
        var checkDllButton = CreateSecondaryButton(AppText.Pick(language, "Перевірити DLL", "Check DLL"), 150);
        checkDllButton.Visible = false;
        checkDllButton.Enabled = false;

        firstRow.Controls.Add(inventoryLabel, 0, 0);
        firstRow.Controls.Add(inventoryTextBox, 1, 0);
        firstRow.Controls.Add(savedComputersLabel, 2, 0);
        firstRow.Controls.Add(savedComputersComboBox, 3, 0);
        firstRow.Controls.Add(scanButton, 4, 0);

        var secondRow = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 6,
            RowCount = 1,
            BackColor = UiTheme.CardBackground
        };

        secondRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190));
        secondRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        secondRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 105));
        secondRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 270));
        secondRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170));
        secondRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180));

        var searchLabel = UiTheme.CreateCaptionLabel(AppText.Pick(language, "Пошук:", "Search:"));

        var searchTextBox = new TextBox
        {
            Dock = DockStyle.Fill,
            PlaceholderText = AppText.Pick(language, "Введіть частину назви, опису або ідентифікатора пристрою", "Enter part of a device name, description, or identifier"),
            Margin = new Padding(0, 6, 12, 6)
        };
        UiTheme.ApplyTextBoxStyle(searchTextBox);

        var categoryLabel = UiTheme.CreateCaptionLabel(AppText.Pick(language, "Категорія:", "Category:"));

        var categoryComboBox = new ComboBox
        {
            Dock = DockStyle.Fill,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Margin = new Padding(0, 6, 12, 6),
            IntegralHeight = false,
            MaxDropDownItems = 10
        };
        UiTheme.ApplyComboBoxStyle(categoryComboBox);

        categoryComboBox.Items.Add(AppText.AllCategories(language));
        categoryComboBox.SelectedIndex = 0;

        var clearFiltersButton = CreateSecondaryButton(AppText.Pick(language, "Очистити фільтри", "Clear filters"), 160);
        var refreshLogButton = CreateSecondaryButton(AppText.Pick(language, "Оновити журнал", "Refresh log"), 170);

        secondRow.Controls.Add(searchLabel, 0, 0);
        secondRow.Controls.Add(searchTextBox, 1, 0);
        secondRow.Controls.Add(categoryLabel, 2, 0);
        secondRow.Controls.Add(categoryComboBox, 3, 0);
        secondRow.Controls.Add(clearFiltersButton, 4, 0);
        secondRow.Controls.Add(refreshLogButton, 5, 0);

        var actionsRow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            BackColor = UiTheme.CardBackground,
            Padding = new Padding(0, 6, 0, 6)
        };

        var openDataFolderButton = CreateSecondaryButton(AppText.Pick(language, "Відкрити папку даних", "Open data folder"), 190);
        var exportChangesButton = CreateSecondaryButton(AppText.Pick(language, "Експорт журналу", "Export log"), 170);
        var exportButton = CreateSecondaryButton(AppText.Pick(language, "Експорт пристроїв", "Export devices"), 175);
        var compareButton = CreateSecondaryButton(AppText.Pick(language, "Порівняти", "Compare"), 145);
        var saveSnapshotButton = CreateSecondaryButton(AppText.Pick(language, "Зберегти стан", "Save state"), 170);

        saveSnapshotButton.Enabled = false;
        compareButton.Enabled = false;
        exportButton.Enabled = false;
        exportChangesButton.Enabled = false;

        actionsRow.Controls.Add(openDataFolderButton);
        actionsRow.Controls.Add(exportChangesButton);
        actionsRow.Controls.Add(exportButton);
        actionsRow.Controls.Add(compareButton);
        actionsRow.Controls.Add(saveSnapshotButton);

        var managementRow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            BackColor = UiTheme.CardBackground,
            Padding = new Padding(0, 6, 0, 6)
        };

        var clearDatabaseButton = CreateSecondaryButton(AppText.Pick(language, "Очистити всю базу", "Clear database"), 180);
        var clearLogButton = CreateSecondaryButton(AppText.Pick(language, "Очистити журнал ПК", "Clear PC log"), 185);
        var deleteComputerButton = CreateSecondaryButton(AppText.Pick(language, "Видалити ПК з бази", "Delete PC"), 190);

        managementRow.Controls.Add(clearDatabaseButton);
        managementRow.Controls.Add(clearLogButton);
        managementRow.Controls.Add(deleteComputerButton);

        var detailedStatisticsLabel = new Label
        {
            Dock = DockStyle.Fill,
            Font = UiTheme.SmallFont,
            ForeColor = UiTheme.MutedTextColor,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(0, 8, 0, 0),
            Text = AppText.Statistics(language, 0, 0, 0, 0, 0, 0, 0)
        };

        mainLayout.Controls.Add(firstRow, 0, 0);
        mainLayout.Controls.Add(secondRow, 0, 1);
        mainLayout.Controls.Add(actionsRow, 0, 2);
        mainLayout.Controls.Add(managementRow, 0, 3);
        mainLayout.Controls.Add(detailedStatisticsLabel, 0, 4);

        outerPanel.Controls.Add(mainLayout);

        return new ControlPanelResult(
            outerPanel,
            inventoryTextBox,
            savedComputersComboBox,
            scanButton,
            checkDllButton,
            saveSnapshotButton,
            compareButton,
            refreshLogButton,
            exportButton,
            exportChangesButton,
            clearFiltersButton,
            openDataFolderButton,
            deleteComputerButton,
            clearLogButton,
            clearDatabaseButton,
            categoryComboBox,
            searchTextBox,
            detailedStatisticsLabel
        );
    }

    private static Button CreatePrimaryButton(string text, int width = 145)
    {
        var button = new ThemedButton
        {
            Text = text,
            Width = width,
            Height = 34,
            Margin = new Padding(6, 3, 0, 3)
        };

        UiTheme.ApplyPrimaryButtonStyle(button);
        return button;
    }

    private static Button CreateSecondaryButton(string text, int width = 145)
    {
        var button = new ThemedButton
        {
            Text = text,
            Width = width,
            Height = 34,
            Margin = new Padding(6, 3, 0, 3)
        };

        UiTheme.ApplySecondaryButtonStyle(button);
        return button;
    }

    private static Button CreateHeaderButton(string text, int width)
    {
        var button = CreateSecondaryButton(text, width);
        button.Margin = new Padding(6, 0, 0, 0);
        return button;
    }

    private static TabControlResult BuildTabControl(AppLanguage language)
    {
        var container = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTheme.CardBackground,
            Padding = new Padding(10),
            Margin = new Padding(0, 0, 0, 10)
        };

        var tabControl = new TabControl
        {
            Dock = DockStyle.Fill,
            Font = UiTheme.RegularFont,
            DrawMode = UiTheme.CurrentTheme == AppTheme.Dark ? TabDrawMode.OwnerDrawFixed : TabDrawMode.Normal
        };

        if (UiTheme.CurrentTheme == AppTheme.Dark)
        {
            tabControl.DrawItem += DrawDarkTab;
        }

        var devicesTab = new TabPage(AppText.Pick(language, "Поточні пристрої", "Current devices"))
        {
            BackColor = UiTheme.CardBackground,
            Padding = new Padding(8)
        };

        var changesTab = new TabPage(AppText.Pick(language, "Журнал змін", "Change log"))
        {
            BackColor = UiTheme.CardBackground,
            Padding = new Padding(8)
        };

        var snapshotsTab = new TabPage(AppText.Pick(language, "Історія знімків", "Snapshot history"))
        {
            BackColor = UiTheme.CardBackground,
            Padding = new Padding(8)
        };

        var devicesGrid = new DataGridView
        {
            Dock = DockStyle.Fill
        };

        var changesGrid = new DataGridView
        {
            Dock = DockStyle.Fill
        };

        var snapshotsGrid = new DataGridView
        {
            Dock = DockStyle.Fill
        };

        GridConfigurator.ConfigureDeviceGrid(devicesGrid, language);
        GridConfigurator.ConfigureChangeGrid(changesGrid, language);
        GridConfigurator.ConfigureSnapshotGrid(snapshotsGrid, language);

        devicesTab.Controls.Add(devicesGrid);
        changesTab.Controls.Add(changesGrid);
        snapshotsTab.Controls.Add(snapshotsGrid);

        tabControl.TabPages.Add(devicesTab);
        tabControl.TabPages.Add(changesTab);
        tabControl.TabPages.Add(snapshotsTab);

        container.Controls.Add(tabControl);

        return new TabControlResult(container, tabControl, devicesGrid, changesGrid, snapshotsGrid);
    }

    private static StatusPanelResult BuildStatusPanel(AppLanguage language)
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = UiTheme.WindowBackground
        };

        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28));

        var statusLabel = new Label
        {
            Text = AppText.Pick(language, "Готово до роботи", "Ready"),
            Dock = DockStyle.Fill,
            Font = UiTheme.SmallFont,
            ForeColor = UiTheme.MutedTextColor,
            TextAlign = ContentAlignment.MiddleLeft
        };

        var statisticsLabel = new Label
        {
            Text = AppText.DeviceCount(language, 0),
            Dock = DockStyle.Fill,
            Font = UiTheme.HeaderFont,
            ForeColor = UiTheme.TextColor,
            TextAlign = ContentAlignment.MiddleRight
        };

        panel.Controls.Add(statusLabel, 0, 0);
        panel.Controls.Add(statisticsLabel, 1, 0);

        return new StatusPanelResult(panel, statusLabel, statisticsLabel);
    }

    private static void DrawDarkTab(object? sender, DrawItemEventArgs e)
    {
        if (sender is not TabControl tabControl)
        {
            return;
        }

        bool selected = e.Index == tabControl.SelectedIndex;
        Rectangle bounds = tabControl.GetTabRect(e.Index);
        Color backColor = selected ? UiTheme.CardBackground : UiTheme.WindowBackground;

        using var backgroundBrush = new SolidBrush(backColor);
        using var textBrush = new SolidBrush(Color.White);
        using var borderPen = new Pen(UiTheme.BorderColor);

        e.Graphics.FillRectangle(backgroundBrush, bounds);
        e.Graphics.DrawRectangle(borderPen, bounds);

        string text = tabControl.TabPages[e.Index].Text;
        TextRenderer.DrawText(
            e.Graphics,
            text,
            tabControl.Font,
            bounds,
            Color.White,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis
        );
    }

    private sealed record HeaderPanelResult(
        Panel Panel,
        Button LanguageButton,
        Button ThemeButton,
        Button AboutAuthorButton
    );

    private sealed record ControlPanelResult(
        Panel Panel,
        TextBox InventoryNumberTextBox,
        ComboBox SavedComputersComboBox,
        Button ScanButton,
        Button CheckDllButton,
        Button SaveSnapshotButton,
        Button CompareButton,
        Button RefreshLogButton,
        Button ExportButton,
        Button ExportChangesButton,
        Button ClearFiltersButton,
        Button OpenDataFolderButton,
        Button DeleteComputerButton,
        Button ClearLogButton,
        Button ClearDatabaseButton,
        ComboBox CategoryFilterComboBox,
        TextBox SearchTextBox,
        Label DetailedStatisticsLabel
    );

    private sealed record TabControlResult(
        Panel Container,
        TabControl TabControl,
        DataGridView DevicesGrid,
        DataGridView ChangesGrid,
        DataGridView SnapshotsGrid
    );

    private sealed record StatusPanelResult(
        TableLayoutPanel Panel,
        Label StatusLabel,
        Label StatisticsLabel
    );
}

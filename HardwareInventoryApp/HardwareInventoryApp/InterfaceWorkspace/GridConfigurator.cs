using System.Drawing;
using System.Windows.Forms;

namespace HardwareInventoryApp.UI;

public static class GridConfigurator
{
    public static void ConfigureDeviceGrid(DataGridView grid, AppLanguage language)
    {
        ConfigureBaseGrid(grid);

        grid.Columns.Clear();

        grid.Columns.Add("DeviceInstanceId", AppText.Pick(language, "Ідентифікатор", "Identifier"));
        grid.Columns.Add("Name", AppText.Pick(language, "Назва пристрою", "Device name"));
        grid.Columns.Add("ClassName", AppText.Pick(language, "Клас", "Class"));
        grid.Columns.Add("Manufacturer", AppText.Pick(language, "Виробник", "Manufacturer"));
        grid.Columns.Add("Status", AppText.Pick(language, "Статус", "Status"));
        grid.Columns.Add("Description", AppText.Pick(language, "Опис", "Description"));

        grid.Columns["DeviceInstanceId"]!.Width = 260;
        grid.Columns["Name"]!.Width = 300;
        grid.Columns["ClassName"]!.Width = 140;
        grid.Columns["Manufacturer"]!.Width = 220;
        grid.Columns["Status"]!.Width = 120;
        grid.Columns["Description"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        grid.Columns["Description"]!.MinimumWidth = 300;

        EnableWrap(grid);
    }

    public static void ConfigureChangeGrid(DataGridView grid, AppLanguage language)
    {
        ConfigureBaseGrid(grid);

        grid.Columns.Clear();

        grid.Columns.Add("ChangeType", AppText.Pick(language, "Тип зміни", "Change type"));
        grid.Columns.Add("DeviceName", AppText.Pick(language, "Пристрій", "Device"));
        grid.Columns.Add("DeviceInstanceId", AppText.Pick(language, "Ідентифікатор", "Identifier"));
        grid.Columns.Add("OldValue", AppText.Pick(language, "Було", "Before"));
        grid.Columns.Add("NewValue", AppText.Pick(language, "Стало", "After"));
        grid.Columns.Add("ChangeTime", AppText.Pick(language, "Час", "Time"));

        grid.Columns["ChangeType"]!.Width = 140;
        grid.Columns["DeviceName"]!.Width = 280;
        grid.Columns["DeviceInstanceId"]!.Width = 280;
        grid.Columns["OldValue"]!.Width = 280;
        grid.Columns["NewValue"]!.Width = 280;
        grid.Columns["ChangeTime"]!.Width = 180;

        EnableWrap(grid);
    }

    public static void ConfigureSnapshotGrid(DataGridView grid, AppLanguage language)
    {
        ConfigureBaseGrid(grid);

        grid.Columns.Clear();

        grid.Columns.Add("SnapshotId", AppText.Pick(language, "№ знімка", "Snapshot #"));
        grid.Columns.Add("ScanTime", AppText.Pick(language, "Дата та час", "Date and time"));
        grid.Columns.Add("DeviceCount", AppText.Pick(language, "Кількість пристроїв", "Device count"));
        grid.Columns.Add("Comment", AppText.Pick(language, "Коментар", "Comment"));

        grid.Columns["SnapshotId"]!.Width = 130;
        grid.Columns["ScanTime"]!.Width = 210;
        grid.Columns["DeviceCount"]!.Width = 210;
        grid.Columns["Comment"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        grid.Columns["Comment"]!.MinimumWidth = 360;

        grid.ColumnHeadersHeight = 46;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

        foreach (DataGridViewColumn column in grid.Columns)
        {
            column.HeaderCell.Style.WrapMode = DataGridViewTriState.False;
            column.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        }

        grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        grid.RowTemplate.Height = 44;
    }

    private static void ConfigureBaseGrid(DataGridView grid)
    {
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = true;
        grid.ReadOnly = true;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
        grid.RowHeadersVisible = false;
        grid.BackgroundColor = UiTheme.CardBackground;
        grid.BorderStyle = BorderStyle.None;
        grid.Font = UiTheme.RegularFont;
        grid.GridColor = UiTheme.BorderColor;
        grid.EnableHeadersVisualStyles = false;

        grid.ColumnHeadersHeight = 42;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

        grid.RowTemplate.Height = 44;
        grid.ScrollBars = ScrollBars.Both;
        grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

        grid.ColumnHeadersDefaultCellStyle.BackColor = UiTheme.GridHeaderBackground;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = UiTheme.TextColor;
        grid.ColumnHeadersDefaultCellStyle.Font = UiTheme.HeaderFont;
        grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 6, 0);
        grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;

        grid.DefaultCellStyle.BackColor = UiTheme.CardBackground;
        grid.DefaultCellStyle.ForeColor = UiTheme.TextColor;
        grid.DefaultCellStyle.SelectionBackColor = UiTheme.GridSelectionBackground;
        grid.DefaultCellStyle.SelectionForeColor = UiTheme.GridSelectionText;
        grid.DefaultCellStyle.Padding = new Padding(10, 6, 10, 6);
        grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

        grid.AlternatingRowsDefaultCellStyle.BackColor = UiTheme.CurrentTheme == AppTheme.Dark
            ? Color.FromArgb(15, 23, 42)
            : Color.FromArgb(248, 250, 252);
        grid.AlternatingRowsDefaultCellStyle.ForeColor = UiTheme.TextColor;
        grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = UiTheme.GridSelectionBackground;
        grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = UiTheme.GridSelectionText;
        grid.AlternatingRowsDefaultCellStyle.WrapMode = DataGridViewTriState.True;
        grid.AlternatingRowsDefaultCellStyle.Padding = new Padding(10, 6, 10, 6);
    }

    private static void EnableWrap(DataGridView grid)
    {
        foreach (DataGridViewColumn column in grid.Columns)
        {
            column.HeaderCell.Style.WrapMode = DataGridViewTriState.False;
            column.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        }

        grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        grid.RowTemplate.Height = 44;
    }
}

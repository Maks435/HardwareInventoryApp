using System.Drawing;
using System.Windows.Forms;

namespace HardwareInventoryApp.UI;

public static class GridConfigurator
{
    public static void ConfigureDeviceGrid(DataGridView grid)
    {
        ConfigureBaseGrid(grid);

        grid.Columns.Clear();

        grid.Columns.Add("DeviceInstanceId", "Ідентифікатор");
        grid.Columns.Add("Name", "Назва пристрою");
        grid.Columns.Add("ClassName", "Клас");
        grid.Columns.Add("Manufacturer", "Виробник");
        grid.Columns.Add("Status", "Статус");
        grid.Columns.Add("Description", "Опис");

        grid.Columns["DeviceInstanceId"]!.Width = 260;
        grid.Columns["Name"]!.Width = 300;
        grid.Columns["ClassName"]!.Width = 140;
        grid.Columns["Manufacturer"]!.Width = 220;
        grid.Columns["Status"]!.Width = 120;
        grid.Columns["Description"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        grid.Columns["Description"]!.MinimumWidth = 300;

        EnableWrap(grid);
    }

    public static void ConfigureChangeGrid(DataGridView grid)
    {
        ConfigureBaseGrid(grid);

        grid.Columns.Clear();

        grid.Columns.Add("ChangeType", "Тип зміни");
        grid.Columns.Add("DeviceName", "Пристрій");
        grid.Columns.Add("DeviceInstanceId", "Ідентифікатор");
        grid.Columns.Add("OldValue", "Було");
        grid.Columns.Add("NewValue", "Стало");
        grid.Columns.Add("ChangeTime", "Час");

        grid.Columns["ChangeType"]!.Width = 140;
        grid.Columns["DeviceName"]!.Width = 280;
        grid.Columns["DeviceInstanceId"]!.Width = 280;
        grid.Columns["OldValue"]!.Width = 280;
        grid.Columns["NewValue"]!.Width = 280;
        grid.Columns["ChangeTime"]!.Width = 180;

        EnableWrap(grid);
    }

    public static void ConfigureSnapshotGrid(DataGridView grid)
    {
        ConfigureBaseGrid(grid);

        grid.Columns.Clear();

        grid.Columns.Add("SnapshotId", "№ знімка");
        grid.Columns.Add("ScanTime", "Дата та час");
        grid.Columns.Add("DeviceCount", "Кількість пристроїв");
        grid.Columns.Add("Comment", "Коментар");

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
        grid.GridColor = Color.FromArgb(226, 232, 240);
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

        grid.DefaultCellStyle.BackColor = Color.White;
        grid.DefaultCellStyle.ForeColor = UiTheme.TextColor;
        grid.DefaultCellStyle.SelectionBackColor = UiTheme.GridSelectionBackground;
        grid.DefaultCellStyle.SelectionForeColor = UiTheme.GridSelectionText;
        grid.DefaultCellStyle.Padding = new Padding(10, 6, 10, 6);
        grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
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
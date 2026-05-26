using System.Drawing;
using System.Windows.Forms;

namespace HardwareInventoryApp.UI;

public enum AppTheme
{
    Light,
    Dark
}

public static class UiTheme
{
    public static AppTheme CurrentTheme { get; set; } = AppTheme.Light;

    public static readonly Font TitleFont = new("Segoe UI Semibold", 16, FontStyle.Bold);
    public static readonly Font HeaderFont = new("Segoe UI Semibold", 10, FontStyle.Bold);
    public static readonly Font RegularFont = new("Segoe UI", 10, FontStyle.Regular);
    public static readonly Font SmallFont = new("Segoe UI", 9, FontStyle.Regular);

    public static readonly Padding PagePadding = new(18);
    public static readonly Padding CardPadding = new(14);

    public static Color WindowBackground => IsDark ? Color.FromArgb(15, 23, 42) : Color.FromArgb(245, 247, 250);
    public static Color CardBackground => IsDark ? Color.FromArgb(30, 41, 59) : Color.White;
    public static Color HeaderBackground => IsDark ? Color.FromArgb(8, 47, 73) : Color.FromArgb(31, 78, 121);
    public static Color HeaderText => Color.White;

    public static Color PrimaryButton => IsDark ? Color.FromArgb(56, 189, 248) : Color.FromArgb(37, 99, 235);
    public static Color PrimaryButtonHover => IsDark ? Color.FromArgb(14, 165, 233) : Color.FromArgb(29, 78, 216);
    public static Color SecondaryButton => IsDark ? Color.FromArgb(51, 65, 85) : Color.FromArgb(238, 242, 247);
    public static Color SecondaryButtonHover => IsDark ? Color.FromArgb(71, 85, 105) : Color.FromArgb(226, 232, 240);
    public static Color DisabledButton => IsDark ? Color.FromArgb(71, 85, 105) : Color.FromArgb(232, 237, 243);

    public static Color BorderColor => IsDark ? Color.FromArgb(71, 85, 105) : Color.FromArgb(190, 199, 212);
    public static Color TextColor => IsDark ? Color.FromArgb(226, 232, 240) : Color.FromArgb(30, 41, 59);
    public static Color MutedTextColor => IsDark ? Color.FromArgb(148, 163, 184) : Color.FromArgb(100, 116, 139);
    public static Color DisabledTextColor => IsDark ? Color.White : Color.FromArgb(92, 105, 122);

    public static Color GridHeaderBackground => IsDark ? Color.FromArgb(51, 65, 85) : Color.FromArgb(236, 241, 247);
    public static Color GridSelectionBackground => IsDark ? Color.FromArgb(14, 116, 144) : Color.FromArgb(219, 234, 254);
    public static Color GridSelectionText => IsDark ? Color.White : Color.FromArgb(15, 23, 42);

    public static Color AddedColor => Color.FromArgb(220, 252, 231);
    public static Color RemovedColor => Color.FromArgb(254, 226, 226);
    public static Color ChangedColor => Color.FromArgb(254, 249, 195);

    private static bool IsDark => CurrentTheme == AppTheme.Dark;

    public static void ApplyPrimaryButtonStyle(Button button)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.Font = HeaderFont;
        button.Cursor = Cursors.Hand;
        button.Height = 34;
        button.UseVisualStyleBackColor = false;

        ApplyPrimaryButtonState(button);

        button.MouseEnter += (_, _) =>
        {
            if (button.Enabled)
            {
                button.BackColor = PrimaryButtonHover;
            }
        };

        button.MouseLeave += (_, _) =>
        {
            if (button.Enabled)
            {
                button.BackColor = PrimaryButton;
            }
        };

        button.EnabledChanged += (_, _) => ApplyPrimaryButtonState(button);
    }

    public static void ApplySecondaryButtonStyle(Button button)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 1;
        button.FlatAppearance.BorderColor = BorderColor;
        button.Font = RegularFont;
        button.Cursor = Cursors.Hand;
        button.Height = 34;
        button.UseVisualStyleBackColor = false;

        ApplySecondaryButtonState(button);

        button.MouseEnter += (_, _) =>
        {
            if (button.Enabled)
            {
                button.BackColor = SecondaryButtonHover;
            }
        };

        button.MouseLeave += (_, _) =>
        {
            if (button.Enabled)
            {
                button.BackColor = SecondaryButton;
            }
        };

        button.EnabledChanged += (_, _) => ApplySecondaryButtonState(button);
    }

    private static void ApplyPrimaryButtonState(Button button)
    {
        if (button.Enabled)
        {
            button.BackColor = PrimaryButton;
            button.ForeColor = CurrentTheme == AppTheme.Dark ? Color.FromArgb(8, 47, 73) : Color.White;
            button.Cursor = Cursors.Hand;
        }
        else
        {
            button.BackColor = DisabledButton;
            button.ForeColor = DisabledTextColor;
            button.Cursor = Cursors.Default;
        }
    }

    private static void ApplySecondaryButtonState(Button button)
    {
        if (button.Enabled)
        {
            button.BackColor = SecondaryButton;
            button.ForeColor = CurrentTheme == AppTheme.Dark ? Color.White : TextColor;
            button.Cursor = Cursors.Hand;
        }
        else
        {
            button.BackColor = DisabledButton;
            button.ForeColor = DisabledTextColor;
            button.Cursor = Cursors.Default;
        }
    }

    public static void ApplyTextBoxStyle(TextBox textBox)
    {
        textBox.Font = RegularFont;
        textBox.BorderStyle = BorderStyle.FixedSingle;
        textBox.ForeColor = TextColor;
        textBox.BackColor = CardBackground;
        textBox.Height = 30;
    }

    public static void ApplyComboBoxStyle(ComboBox comboBox)
    {
        comboBox.Font = RegularFont;
        comboBox.ForeColor = TextColor;
        comboBox.BackColor = CardBackground;
        comboBox.FlatStyle = FlatStyle.Standard;
        comboBox.Height = 32;
        comboBox.Cursor = Cursors.Hand;
    }

    public static Label CreateCaptionLabel(string text)
    {
        return new Label
        {
            Text = text,
            Dock = DockStyle.Fill,
            AutoSize = false,
            Font = HeaderFont,
            ForeColor = TextColor,
            TextAlign = ContentAlignment.MiddleLeft
        };
    }
}

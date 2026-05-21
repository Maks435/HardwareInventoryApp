using System.Drawing;
using System.Windows.Forms;

namespace HardwareInventoryApp.UI;

public static class UiTheme
{
    public static readonly Font TitleFont = new("Segoe UI Semibold", 16, FontStyle.Bold);
    public static readonly Font HeaderFont = new("Segoe UI Semibold", 10, FontStyle.Bold);
    public static readonly Font RegularFont = new("Segoe UI", 10, FontStyle.Regular);
    public static readonly Font SmallFont = new("Segoe UI", 9, FontStyle.Regular);

    public static readonly Padding PagePadding = new(18);
    public static readonly Padding CardPadding = new(14);

    public static Color WindowBackground => Color.FromArgb(245, 247, 250);
    public static Color CardBackground => Color.White;
    public static Color HeaderBackground => Color.FromArgb(31, 78, 121);
    public static Color HeaderText => Color.White;

    public static Color PrimaryButton => Color.FromArgb(37, 99, 235);
    public static Color PrimaryButtonHover => Color.FromArgb(29, 78, 216);
    public static Color SecondaryButton => Color.FromArgb(238, 242, 247);
    public static Color SecondaryButtonHover => Color.FromArgb(226, 232, 240);
    public static Color DisabledButton => Color.FromArgb(232, 237, 243);

    public static Color BorderColor => Color.FromArgb(190, 199, 212);
    public static Color TextColor => Color.FromArgb(30, 41, 59);
    public static Color MutedTextColor => Color.FromArgb(100, 116, 139);
    public static Color DisabledTextColor => Color.FromArgb(92, 105, 122);

    public static Color GridHeaderBackground => Color.FromArgb(236, 241, 247);
    public static Color GridSelectionBackground => Color.FromArgb(219, 234, 254);
    public static Color GridSelectionText => Color.FromArgb(15, 23, 42);

    public static Color AddedColor => Color.FromArgb(220, 252, 231);
    public static Color RemovedColor => Color.FromArgb(254, 226, 226);
    public static Color ChangedColor => Color.FromArgb(254, 249, 195);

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
            button.ForeColor = Color.White;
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
            button.ForeColor = TextColor;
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
        textBox.BackColor = Color.White;
        textBox.Height = 30;
    }

    public static void ApplyComboBoxStyle(ComboBox comboBox)
    {
        comboBox.Font = RegularFont;
        comboBox.ForeColor = TextColor;
        comboBox.BackColor = Color.White;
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
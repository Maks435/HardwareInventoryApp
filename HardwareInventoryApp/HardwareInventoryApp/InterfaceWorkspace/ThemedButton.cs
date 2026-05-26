using System.Drawing;
using System.Windows.Forms;

namespace HardwareInventoryApp.UI;

public class ThemedButton : Button
{
    protected override void OnPaint(PaintEventArgs pevent)
    {
        if (Enabled || UiTheme.CurrentTheme != AppTheme.Dark)
        {
            base.OnPaint(pevent);
            return;
        }

        var bounds = ClientRectangle;

        using var backgroundBrush = new SolidBrush(UiTheme.DisabledButton);
        using var borderPen = new Pen(UiTheme.BorderColor);
        using var textBrush = new SolidBrush(Color.White);

        pevent.Graphics.FillRectangle(backgroundBrush, bounds);

        var borderBounds = bounds;
        borderBounds.Width -= 1;
        borderBounds.Height -= 1;
        pevent.Graphics.DrawRectangle(borderPen, borderBounds);

        TextRenderer.DrawText(
            pevent.Graphics,
            Text,
            Font,
            bounds,
            Color.White,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis
        );
    }
}

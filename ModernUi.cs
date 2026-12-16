using System.Drawing.Drawing2D;
using System.Reflection;
using System.Runtime.InteropServices;

namespace LocalPrintAgent;

internal static class Palette
{
    public static readonly Color Navy = Color.FromArgb(15, 34, 48);
    public static readonly Color NavyLight = Color.FromArgb(28, 58, 76);
    public static readonly Color Cream = Color.FromArgb(249, 245, 239);
    public static readonly Color Card = Color.White;
    public static readonly Color Border = Color.FromArgb(231, 217, 202);
    public static readonly Color BorderSoft = Color.FromArgb(239, 231, 222);
    public static readonly Color Ink = Color.FromArgb(28, 25, 23);
    public static readonly Color Muted = Color.FromArgb(120, 113, 108);
    public static readonly Color Accent = Color.FromArgb(234, 88, 12);
    public static readonly Color AccentDark = Color.FromArgb(194, 65, 12);
    public static readonly Color AccentSoft = Color.FromArgb(255, 247, 237);
    public static readonly Color Success = Color.FromArgb(21, 128, 61);
}

internal static class RoundRect
{
    public static GraphicsPath Create(RectangleF rect, float radius)
    {
        var path = new GraphicsPath();
        var diameter = Math.Min(Math.Min(rect.Width, rect.Height), radius * 2);
        var arc = new RectangleF(rect.X, rect.Y, diameter, diameter);
        path.AddArc(arc, 180, 90);
        arc.X = rect.Right - diameter;
        path.AddArc(arc, 270, 90);
        arc.Y = rect.Bottom - diameter;
        path.AddArc(arc, 0, 90);
        arc.X = rect.X;
        path.AddArc(arc, 90, 90);
        path.CloseFigure();
        return path;
    }
}

internal sealed class ModernPanel : Panel
{
    public Color FillColor { get; set; } = Palette.Card;
    public Color BorderColor { get; set; } = Palette.BorderSoft;
    public float BorderWidth { get; set; } = 1F;
    public int CornerRadius { get; set; } = 14;
    public Color SurfaceColor { get; set; } = Color.Transparent;

    public ModernPanel()
    {
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint |
                 ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw, true);
        BackColor = Color.Transparent;
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        var color = SurfaceColor;
        if (color == Color.Transparent && Parent is ModernPanel parentPanel)
            color = parentPanel.FillColor;
        else if (color == Color.Transparent && Parent is not null)
            color = Parent.BackColor;
        if (color != Color.Transparent)
        {
            using var brush = new SolidBrush(color);
            e.Graphics.FillRectangle(brush, ClientRectangle);
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var rect = new RectangleF(0.5F, 0.5F, Width - 1F, Height - 1F);
        using var path = RoundRect.Create(rect, CornerRadius);
        using var fill = new SolidBrush(FillColor);
        e.Graphics.FillPath(fill, path);
        if (BorderColor.A > 0)
        {
            using var pen = new Pen(BorderColor, BorderWidth);
            e.Graphics.DrawPath(pen, path);
        }
    }
}

internal sealed class ModernButton : Button
{
    public Color FillColor { get; set; } = Palette.Accent;
    public Color HoverColor { get; set; } = Palette.AccentDark;
    public Color PressedColor { get; set; } = Color.FromArgb(154, 52, 18);
    private Color surfaceColor = Palette.Cream;
    public Color SurfaceColor
    {
        get => surfaceColor;
        set { surfaceColor = value; BackColor = value; Invalidate(); }
    }
    public Color TextColor { get; set; } = Color.White;
    public Color BorderColor { get; set; } = Color.Transparent;
    public Color DisabledFill { get; set; } = Color.FromArgb(220, 210, 198);
    public int CornerRadius { get; set; } = 11;

    private bool hovered;
    private bool pressed;

    public ModernButton()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        BackColor = Palette.Cream;
        ForeColor = TextColor;
        Cursor = Cursors.Hand;
        Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        UseVisualStyleBackColor = false;
    }

    protected override void OnMouseEnter(EventArgs e) { hovered = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hovered = false; pressed = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs mevent) { pressed = true; Invalidate(); base.OnMouseDown(mevent); }
    protected override void OnMouseUp(MouseEventArgs mevent) { pressed = false; Invalidate(); base.OnMouseUp(mevent); }
    protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        using var brush = new SolidBrush(SurfaceColor);
        e.Graphics.FillRectangle(brush, ClientRectangle);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var rect = new RectangleF(0.5F, 0.5F, Width - 1F, Height - 1F);
        using var path = RoundRect.Create(rect, CornerRadius);
        var fill = !Enabled ? DisabledFill : pressed ? PressedColor : hovered ? HoverColor : FillColor;
        using (var brush = new SolidBrush(fill)) e.Graphics.FillPath(brush, path);
        if (BorderColor.A > 0)
        {
            using var pen = new Pen(BorderColor, 1F);
            e.Graphics.DrawPath(pen, path);
        }
        var color = Enabled ? TextColor : Color.FromArgb(138, 128, 116);
        TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, color,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
    }
}

internal sealed class HeaderPanel : Panel
{
    public HeaderPanel()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Palette.Navy;
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        using var brush = new SolidBrush(Palette.Navy);
        e.Graphics.FillRectangle(brush, ClientRectangle);
    }
}

internal static class AppWindow
{
    [DllImport("user32.dll")]
    private static extern bool ReleaseCapture();

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

    public static void Drag(Form form)
    {
        ReleaseCapture();
        SendMessage(form.Handle, 0xA1, (IntPtr)0x2, IntPtr.Zero);
    }
}

internal static class AppIcon
{
    public static Icon Load(int size = 0)
    {
        try
        {
            var stream = Assembly.GetExecutingAssembly()
                .GetManifestResourceStream("LocalPrintAgent.Assets.localprint-agent.ico");
            if (stream is not null)
                return size > 0 ? new Icon(stream, new Size(size, size)) : new Icon(stream);
        }
        catch
        {
            // Usa o ícone do executável como fallback.
        }

        return Icon.ExtractAssociatedIcon(Application.ExecutablePath) ?? SystemIcons.Application;
    }
}

internal sealed class ModernMenuColorTable : ProfessionalColorTable
{
    public override Color ToolStripDropDownBackground => Color.White;
    public override Color MenuBorder => Palette.Border;
    public override Color MenuItemSelected => Palette.AccentSoft;
    public override Color MenuItemSelectedGradientBegin => Palette.AccentSoft;
    public override Color MenuItemSelectedGradientEnd => Palette.AccentSoft;
    public override Color MenuItemBorder => Color.Transparent;
    public override Color ImageMarginGradientBegin => Color.White;
    public override Color ImageMarginGradientMiddle => Color.White;
    public override Color ImageMarginGradientEnd => Color.White;
    public override Color SeparatorDark => Palette.BorderSoft;
    public override Color SeparatorLight => Palette.BorderSoft;
}

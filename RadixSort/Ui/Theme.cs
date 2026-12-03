namespace RadixSort;

// Paleta de la interfaz: la misma de las diapositivas, con la teal un poco más oscura para que
// el texto blanco sobre ella pase el contraste mínimo (5,9:1). Todo el texto cumple 4,5:1 o más.
public static class Theme
{
    public static readonly Color Ink = Color.FromArgb(0x16, 0x21, 0x1E);          // texto principal
    public static readonly Color Panel = Color.FromArgb(0x22, 0x30, 0x2C);        // fondos oscuros
    public static readonly Color OnDark = Color.FromArgb(0xF3, 0xF6, 0xF4);       // texto sobre fondo oscuro
    public static readonly Color OnDarkSoft = Color.FromArgb(0xE8, 0xEF, 0xEB);
    public static readonly Color Surface = Color.FromArgb(0xF3, 0xF6, 0xF4);      // fondo de la ventana
    public static readonly Color Soft = Color.FromArgb(0xE1, 0xE9, 0xE5);         // tarjetas y botones secundarios
    public static readonly Color SoftHover = Color.FromArgb(0xCF, 0xDB, 0xD5);
    public static readonly Color Accent = Color.FromArgb(0x2F, 0x6F, 0x61);       // acción principal
    public static readonly Color AccentHover = Color.FromArgb(0x25, 0x5A, 0x4F);
    public static readonly Color Muted = Color.FromArgb(0x58, 0x6D, 0x65);        // texto secundario
    public static readonly Color Highlight = Color.FromArgb(0xF4, 0xC5, 0x42);    // elemento activo
    public static readonly Color Bar = Color.FromArgb(0x6F, 0x86, 0x7D);          // barras normales
    public static readonly Color ErrorText = Color.FromArgb(0x8A, 0x1C, 0x16);
    public static readonly Color ErrorFill = Color.FromArgb(0xFC, 0xE8, 0xE6);
    public static readonly Color DisabledFill = Color.FromArgb(0xEC, 0xF0, 0xEE);
    public static readonly Color DisabledText = Color.FromArgb(0x6B, 0x7C, 0x75);

    // El gris azulado que usaba la interfaz antes para el texto secundario.
    private static readonly Color OldMuted = Color.FromArgb(107, 114, 128);

    public static IEnumerable<Control> AllControls(Control root)
    {
        foreach (Control child in root.Controls)
        {
            yield return child;
            foreach (Control nested in AllControls(child))
                yield return nested;
        }
    }

    public static void StyleButton(Button button, bool primary)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.UseVisualStyleBackColor = false;
        button.Font = new Font(button.Font, FontStyle.Bold);
        button.Cursor = Cursors.Hand;
        button.MinimumSize = new Size(0, 38);
        button.FlatAppearance.MouseOverBackColor = primary ? AccentHover : SoftHover;
        button.FlatAppearance.MouseDownBackColor = primary ? Ink : Muted;

        RefreshButton(button, primary);
        button.EnabledChanged += (_, _) => RefreshButton(button, primary);
        button.GotFocus += (_, _) => RefreshButton(button, primary);
        button.LostFocus += (_, _) => RefreshButton(button, primary);
    }

    // Con el foco del teclado el borde se engruesa y pasa a negro, para que se vea dónde está el cursor.
    private static void RefreshButton(Button button, bool primary)
    {
        bool focused = button.Focused;
        if (!button.Enabled)
        {
            button.BackColor = DisabledFill;
            button.ForeColor = DisabledText;
            button.FlatAppearance.BorderColor = SoftHover;
            button.FlatAppearance.BorderSize = 2;
            return;
        }

        button.BackColor = primary ? Accent : Soft;
        button.ForeColor = primary ? Color.White : Ink;
        button.FlatAppearance.BorderColor = focused ? Ink : (primary ? Accent : Muted);
        button.FlatAppearance.BorderSize = focused ? 3 : 2;
    }

    public static void StyleTabs(TabControl tabs)
    {
        tabs.DrawMode = TabDrawMode.OwnerDrawFixed;
        tabs.SizeMode = TabSizeMode.Fixed;
        tabs.ItemSize = new Size(150, 36);
        tabs.Font = new Font(tabs.Font.FontFamily, 11F, FontStyle.Bold);
        tabs.DrawItem += DrawTab;
        tabs.GotFocus += (sender, _) => ((Control)sender!).Invalidate();
        tabs.LostFocus += (sender, _) => ((Control)sender!).Invalidate();
    }

    private static void DrawTab(object? sender, DrawItemEventArgs e)
    {
        TabControl tabs = (TabControl)sender!;
        bool selected = e.Index == tabs.SelectedIndex;
        Rectangle bounds = tabs.GetTabRect(e.Index);

        using SolidBrush fill = new(selected ? Panel : Soft);
        e.Graphics.FillRectangle(fill, bounds);
        using Pen separator = new(Surface, 3);
        e.Graphics.DrawLine(separator, bounds.Right - 1, bounds.Top, bounds.Right - 1, bounds.Bottom);

        TextRenderer.DrawText(e.Graphics, tabs.TabPages[e.Index].Text, tabs.Font, bounds,
            selected ? OnDark : Ink,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

        if (selected && tabs.Focused)
            ControlPaint.DrawFocusRectangle(e.Graphics, Rectangle.Inflate(bounds, -5, -5), OnDark, Panel);
    }

    public static void StyleLabel(Label label)
    {
        if (label.ForeColor == OldMuted)
            label.ForeColor = Muted;
        else if (label.ForeColor == SystemColors.ControlText)
            label.ForeColor = Ink;
    }
}

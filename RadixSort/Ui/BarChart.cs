namespace RadixSort;

public class BarChart : Control
{
    private const int TitleHeight = 24;
    private const int EmptyMarkHeight = 3;
    private const float MinActiveWidth = 3f;
    private const float MinMarkWidth = 2f;

    private static readonly Color BarColor = Theme.Bar;
    private static readonly Color ActiveColor = Theme.Highlight;
    private static readonly Color MarkColor = Theme.Ink;
    private static readonly Color BaselineColor = Theme.Muted;

    private int[] heights = [];
    private int maxHeight = 1;
    private int highlightIndex = -1;
    private HashSet<int> marks = [];

    public BarChart()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    public string Title { get; set; } = "";

    public void SetBars(int[] barHeights, int maxBarHeight, int highlightedBar, IEnumerable<int> markedBars)
    {
        heights = barHeights;
        maxHeight = Math.Max(1, maxBarHeight);
        highlightIndex = highlightedBar;
        marks = [.. markedBars];
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics graphics = e.Graphics;
        using Font titleFont = new(Font, FontStyle.Bold);
        TextRenderer.DrawText(graphics, Title, titleFont, Point.Empty, Theme.Ink);

        RectangleF area = new(0, TitleHeight, Width, Height - TitleHeight - 1);
        using SolidBrush baseline = new(BaselineColor);
        graphics.FillRectangle(baseline, 0, area.Bottom, Width, 1);
        if (heights.Length == 0 || area.Height <= 0)
            return;

        using SolidBrush bar = new(BarColor);
        using SolidBrush active = new(ActiveColor);
        using SolidBrush mark = new(MarkColor);

        // Con barras anchas se deja un hueco entre ellas; con muchas barras se pegan para no perder píxeles.
        float slot = area.Width / heights.Length;
        float gap = slot >= 4 ? Math.Max(1f, slot * 0.15f) : 0f;
        float barWidth = Math.Max(1f, slot - gap);

        for (int i = 0; i < heights.Length; i++)
        {
            if (i == highlightIndex)
                continue;

            if (marks.Contains(i))
                DrawBar(graphics, mark, i, area, slot, Math.Max(MinMarkWidth, barWidth));
            else
                DrawBar(graphics, bar, i, area, slot, barWidth);
        }

        // La barra activa se dibuja al final y con un ancho mínimo, para que se vea aunque haya cientos de barras.
        if (highlightIndex >= 0 && highlightIndex < heights.Length)
        {
            // La barra activa lleva borde oscuro: se distingue por la forma y no solo por el color.
            RectangleF activeRect = DrawBar(graphics, active, highlightIndex, area, slot, Math.Max(MinActiveWidth, barWidth));
            if (activeRect != RectangleF.Empty)
            {
                using Pen outline = new(Theme.Ink, 2f);
                graphics.DrawRectangle(outline, activeRect.X, activeRect.Y, activeRect.Width, activeRect.Height);
            }
        }
    }

    private RectangleF DrawBar(Graphics graphics, SolidBrush brush, int index, RectangleF area, float slot, float width)
    {
        float x = area.Left + index * slot + (slot - width) / 2;
        x = Math.Clamp(x, area.Left, area.Right - width);

        if (heights[index] > 0)
        {
            float height = Math.Max(1f, (float)heights[index] / maxHeight * area.Height);
            graphics.FillRectangle(brush, x, area.Bottom - height, width, height);
            return new RectangleF(x, area.Bottom - height, width, height);
        }
        else if (index == highlightIndex || marks.Contains(index))
        {
            graphics.FillRectangle(brush, x, area.Bottom - EmptyMarkHeight, width, EmptyMarkHeight);
            return new RectangleF(x, area.Bottom - EmptyMarkHeight, width, EmptyMarkHeight);
        }
        return RectangleF.Empty;
    }
}

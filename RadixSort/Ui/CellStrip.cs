namespace RadixSort;

public class CellStrip : Control
{
    private const int TitleHeight = 21;
    private const int CaptionHeight = 17;
    private const int CellHeight = 34;
    private const int MinCellWidth = 52;
    private const int CellPadding = 16;
    private const int Gap = 6;
    private const int BottomSpace = 6;

    private static readonly Color MutedText = Theme.Muted;
    private static readonly Color CellFill = Theme.Soft;
    private static readonly Color CellBorder = Theme.Muted;
    private static readonly Color EmptyBorder = Theme.Bar;
    private static readonly Color HighlightFill = Theme.Highlight;
    private static readonly Color HighlightBorder = Theme.Ink;

    private string[] values = [];
    private string[] captions = [];
    private int highlightIndex = -1;

    public CellStrip()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    public void SetCells(string[] cellValues, string[] cellCaptions, int highlightedCell)
    {
        values = cellValues;
        captions = cellCaptions;
        highlightIndex = highlightedCell;
        Height = ComputeHeight();
        Invalidate();
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        int height = ComputeHeight();
        if (Height != height)
            Height = height;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using Font titleFont = new(Font, FontStyle.Bold);
        using Font activeFont = new(Font, FontStyle.Bold);
        TextRenderer.DrawText(e.Graphics, Text, titleFont, Point.Empty, Theme.Ink);

        List<Rectangle> cells = ComputeCells();
        for (int i = 0; i < cells.Count; i++)
        {
            Rectangle cell = cells[i];
            bool highlighted = i == highlightIndex;
            bool empty = values[i].Length == 0;

            Color fillColor = CellFill;
            Color borderColor = CellBorder;
            int borderWidth = 1;
            if (highlighted)
            {
                fillColor = HighlightFill;
                borderColor = HighlightBorder;
                borderWidth = 3;
            }
            else if (empty)
            {
                fillColor = BackColor;
                borderColor = EmptyBorder;
            }

            using SolidBrush fill = new(fillColor);
            using Pen border = new(borderColor, borderWidth);
            e.Graphics.FillRectangle(fill, cell);
            e.Graphics.DrawRectangle(border, cell);

            TextRenderer.DrawText(e.Graphics, values[i], highlighted ? activeFont : Font, cell, Theme.Ink,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

            Rectangle captionArea = new(cell.X, cell.Y - CaptionHeight, cell.Width, CaptionHeight);
            TextRenderer.DrawText(e.Graphics, captions[i], Font, captionArea, MutedText,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.NoPrefix);
        }
    }

    private int ComputeHeight()
    {
        List<Rectangle> cells = ComputeCells();
        return (cells.Count == 0 ? TitleHeight : cells[^1].Bottom) + BottomSpace;
    }

    // Las celdas se acomodan de izquierda a derecha y bajan de fila cuando ya no caben.
    private List<Rectangle> ComputeCells()
    {
        List<Rectangle> cells = [];
        int rowHeight = CaptionHeight + CellHeight + Gap;
        int x = 0;
        int y = TitleHeight + CaptionHeight;

        foreach (string value in values)
        {
            int width = Math.Max(MinCellWidth, TextRenderer.MeasureText(value, Font).Width + CellPadding);
            if (x > 0 && x + width > ClientSize.Width - 1)
            {
                x = 0;
                y += rowHeight;
            }

            cells.Add(new Rectangle(x, y, width, CellHeight));
            x += width + Gap;
        }
        return cells;
    }
}

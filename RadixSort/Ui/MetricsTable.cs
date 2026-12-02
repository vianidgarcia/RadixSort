namespace RadixSort;

public static class GridStyle
{
    private static readonly Color TextColor = Color.FromArgb(17, 24, 39);
    private static readonly Color MutedText = Color.FromArgb(107, 114, 128);
    private static readonly Color LineColor = Color.FromArgb(229, 231, 235);
    private static readonly Padding CellPadding = new(8, 0, 8, 0);

    public static void Apply(DataGridView grid, params string[] headers)
    {
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.GridColor = LineColor;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.ColumnHeadersHeight = 36;
        grid.RowTemplate.Height = 32;

        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = MutedText;
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.Padding = CellPadding;
        grid.DefaultCellStyle.ForeColor = TextColor;
        grid.DefaultCellStyle.SelectionBackColor = Color.White;
        grid.DefaultCellStyle.SelectionForeColor = TextColor;
        grid.DefaultCellStyle.Padding = CellPadding;

        grid.Columns.Clear();
        foreach (string header in headers)
        {
            int index = grid.Columns.Add(header, header);
            grid.Columns[index].SortMode = DataGridViewColumnSortMode.NotSortable;
        }
        grid.Columns[0].FillWeight = 160;
    }

    public static void Fill(DataGridView grid, IEnumerable<string[]> rows)
    {
        grid.Rows.Clear();
        foreach (string[] row in rows)
            grid.Rows.Add(row);
    }
}

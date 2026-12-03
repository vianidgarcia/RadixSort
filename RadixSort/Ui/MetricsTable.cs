namespace RadixSort;

public static class GridStyle
{
    private static readonly Color TextColor = Theme.Ink;
    private static readonly Color LineColor = Theme.Soft;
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
        grid.ColumnHeadersHeight = 40;
        grid.RowTemplate.Height = 34;

        // Cabecera oscura como las tablas de las diapositivas; filas alternas para seguir cada renglón.
        grid.ColumnHeadersDefaultCellStyle.BackColor = Theme.Panel;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Theme.OnDark;
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.Panel;
        grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Theme.OnDark;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        grid.ColumnHeadersDefaultCellStyle.Padding = CellPadding;
        grid.DefaultCellStyle.Font = new Font("Segoe UI", 10.5F);
        grid.DefaultCellStyle.ForeColor = TextColor;
        grid.DefaultCellStyle.SelectionBackColor = Theme.Soft;
        grid.DefaultCellStyle.SelectionForeColor = TextColor;
        grid.AlternatingRowsDefaultCellStyle.BackColor = Theme.Surface;
        grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = Theme.Soft;
        grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = TextColor;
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

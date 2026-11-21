namespace RadixSort;

public static class MetricsPresenter
{
    public static string FormatTime(TimeSpan elapsed) =>
        elapsed.TotalMilliseconds < 1 ? $"{elapsed.TotalMilliseconds:0.0000} ms" : $"{elapsed.TotalMilliseconds:N2} ms";

    public static IReadOnlyList<(string Label, string Value)> Describe(SortMetrics metrics, SortVariant variant, bool sharedLabels)
    {
        string passesLabel;
        if (sharedLabels)
            passesLabel = "Pasadas / profundidad máxima";
        else if (variant == SortVariant.Lsd)
            passesLabel = "Pasadas";
        else
            passesLabel = "Profundidad máxima";
        List<(string Label, string Value)> rows =
        [
            ("Elementos (n)", $"{metrics.ItemCount:N0}"),
            ("Base (k)", $"{metrics.Radix:N0}"),
            ("Dígitos (d)", $"{metrics.DigitCount:N0}"),
            (passesLabel, $"{metrics.Passes:N0}"),
            ("Tramos ordenados", variant == SortVariant.Lsd ? "—" : $"{metrics.RangesSorted:N0}"),
            ("Lecturas de dígito", $"{metrics.DigitReads:N0}"),
            ("Movimientos", variant == SortVariant.MsdInPlace ? $"{metrics.Moves:N0} intercambios" : $"{metrics.Moves:N0}"),
            ("Memoria auxiliar", $"{metrics.AuxiliaryCells:N0} celdas"),
            ("Cota d · (n + k)", $"{metrics.DigitCount} · ({metrics.ItemCount:N0} + {metrics.Radix:N0}) = {metrics.TheoreticalBound:N0}"),
            ("Tiempo (mejor de 3)", FormatTime(metrics.Elapsed))
        ];

        if (metrics.KeepsEqualKeysOrder is bool stable)
            rows.Add(("Conserva el orden de Id repetidos", stable ? "Sí" : "No"));

        return rows;
    }
}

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

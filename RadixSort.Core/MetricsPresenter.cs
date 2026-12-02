﻿namespace RadixSort.Core;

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

    // Una fila por métrica: su nombre y luego el valor de LSD, MSD y MSD in-place.
    public static List<string[]> CompareRows(SortRun run)
    {
        SortVariant[] variants = Enum.GetValues<SortVariant>();
        IReadOnlyList<(string Label, string Value)>[] columns = new IReadOnlyList<(string Label, string Value)>[variants.Length];
        for (int v = 0; v < variants.Length; v++)
            columns[v] = Describe(run.Comparison[variants[v]], variants[v], true);

        List<string[]> rows = [];
        for (int metric = 0; metric < columns[0].Count; metric++)
        {
            string[] row = new string[variants.Length + 1];
            row[0] = columns[0][metric].Label;
            for (int v = 0; v < variants.Length; v++)
                row[v + 1] = columns[v][metric].Value;
            rows.Add(row);
        }
        return rows;
    }
}

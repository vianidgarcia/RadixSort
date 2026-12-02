namespace RadixSort.Core;

public class SortStep
{
    public required string Description { get; init; }
    public required string[] Values { get; init; }
    public string[]? Output { get; init; }
    public int[]? Counts { get; init; }
    public int ActiveIndex { get; init; }
    public int WrittenIndex { get; init; }
}

public readonly record struct BarWrite(bool ToAuxiliary, int Index, int Height);

public class BarFrame
{
    public required BarWrite[] Writes { get; init; }
    public bool ClearsAuxiliary { get; init; }
    public int MainHighlight { get; init; }
    public int AuxiliaryHighlight { get; init; }
    public int[]? Marks { get; init; }
}

public class BarTrace
{
    public required int[] InitialHeights { get; init; }
    public required bool HasAuxiliary { get; init; }
    public required IReadOnlyList<BarFrame> Frames { get; init; }
}

public class SortMetrics
{
    public int ItemCount { get; set; }
    public int Radix { get; set; }
    public int DigitCount { get; set; }
    public int Passes { get; set; }
    public int RangesSorted { get; set; }
    public long DigitReads { get; set; }
    public long Moves { get; set; }
    public long AuxiliaryCells { get; set; }
    public TimeSpan Elapsed { get; set; }
    public bool? KeepsEqualKeysOrder { get; set; }

    public long TheoreticalBound => (long)DigitCount * (ItemCount + Radix);

    public void ReachLevel(int level) => Passes = Math.Max(Passes, level);
}

public class SortRun
{
    public required string TypeName { get; init; }
    public required SortVariant Variant { get; init; }
    public required bool Descending { get; init; }
    public required IReadOnlyList<SortStep> Steps { get; init; }
    public required IReadOnlyList<string> TraceLines { get; init; }
    public BarTrace? Bars { get; init; }
    public required string[] OriginalValues { get; init; }
    public required string[] SortedValues { get; init; }
    public required string[] SortedEntries { get; init; }
    public required IReadOnlyDictionary<SortVariant, SortMetrics> Comparison { get; init; }

    public SortMetrics Metrics => Comparison[Variant];

    public string DirectionName => Descending ? "Descendente" : "Ascendente";
}

// Resultado de medir los tres algoritmos con los mismos datos, sin trazas ni pasos.
public class BenchmarkResult
{
    public required IReadOnlyDictionary<SortVariant, SortMetrics> Variants { get; init; }

    // Mejor tiempo de Array.Sort con los mismos datos; null si el tipo no tiene un orden natural.
    public TimeSpan? ReferenceElapsed { get; init; }
}

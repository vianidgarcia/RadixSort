using System.Diagnostics;

namespace RadixSort;

public interface ISortableType
{
    string Name { get; }

    FileValueKind FileKind { get; }

    string GetSample(SortVariant variant);

    string[] Generate(int count, bool fullRange);

    SortRun? Run(SortVariant variant, string text, bool descending, out string error);

    string[]? Normalize(string text, out string error);
}

public class SortableType<T> : ISortableType where T : IParsable<T>
{
    private const int TimedRuns = 3;

    private readonly IDigitExtractor<T> extractor;
    private readonly NextValue nextValue;
    private readonly string sample;
    private readonly string msdSample;

    public string Name { get; }

    public FileValueKind FileKind { get; }

    public string GetSample(SortVariant variant) => variant == SortVariant.Lsd ? sample : msdSample;

    public SortableType(string name, IDigitExtractor<T> extractor, FileValueKind fileKind, NextValue nextValue, string sample, string? msdSample = null)
    {
        Name = name;
        FileKind = fileKind;
        this.extractor = extractor;
        this.nextValue = nextValue;
        this.sample = sample;
        this.msdSample = msdSample ?? sample;
    }

    public string[] Generate(int count, bool fullRange)
    {
        string[] values = new string[count];
        for (int i = 0; i < count; i++)
            values[i] = nextValue(count, fullRange);
        return values;
    }

    public SortRun? Run(SortVariant variant, string text, bool descending, out string error)
    {
        T[]? items = Parse(text, out error);
        if (items is null)
            return null;

        IDigitExtractor<T> directed = extractor;
        if (descending)
            directed = new DescendingDigitExtractor<T>(extractor);

        Dictionary<SortVariant, SortMetrics> comparison = Enum.GetValues<SortVariant>().ToDictionary(v => v, v => Measure(v, items, directed, descending));

        bool captureSteps = items.Length <= SortCatalog.MaxStepItems;
        bool captureBars = items.Length <= SortCatalog.MaxBarItems;
        StepRecorder<T> recorder = new(captureSteps, captureBars, SortCatalog.MaxTraceLines);

        T[] sortedWithTrace = (T[])items.Clone();
        if (descending)
            recorder.Record($"Orden descendente: cada dígito d se lee como {extractor.Radix - 1} − d, así las urnas se recorren de mayor a menor", sortedWithTrace);
        RadixSorter.Sort(variant, sortedWithTrace, directed, new SortMetrics(), recorder);

        return new SortRun
        {
            TypeName = Name,
            Variant = variant,
            Descending = descending,
            Steps = recorder.Steps,
            TraceLines = recorder.TraceLines,
            Bars = recorder.BuildBarTrace(sortedWithTrace),
            SortedValues = sortedWithTrace.Select(ValueFormatter.ToDisplay).ToArray(),
            SortedEntries = sortedWithTrace.Select(ValueFormatter.ToEntry).ToArray(),
            Comparison = comparison
        };
    }

    public string[]? Normalize(string text, out string error) =>
        Parse(text, out error)?.Select(ValueFormatter.ToEntry).ToArray();

    private T[]? Parse(string text, out string error)
    {
        if (!InputParser.TryParse(text, out T[] items, out error))
            return null;

        if (items.Length > SortCatalog.MaxItems)
        {
            error = $"Se admiten hasta {SortCatalog.MaxItems:N0} valores; hay {items.Length:N0}.";
            return null;
        }
        return items;
    }

    // La primera corrida cuenta las operaciones y calienta el JIT; el tiempo es el mejor de las corridas siguientes.
    // Con trace = null, el operador ?. no evalúa los argumentos de Record: no se arma ningún texto mientras se mide.
    private static SortMetrics Measure(SortVariant variant, T[] items, IDigitExtractor<T> extractor, bool descending)
    {
        SortMetrics metrics = new();
        T[] sorted = (T[])items.Clone();
        RadixSorter.Sort(variant, sorted, extractor, metrics, null);

        metrics.ItemCount = items.Length;
        metrics.Radix = extractor.Radix;
        metrics.DigitCount = extractor.GetDigitCount(items);
        metrics.AuxiliaryCells = RadixSorter.AuxiliaryCells(variant, items.Length, extractor.Radix, metrics.Passes);
        metrics.Elapsed = MeasureBestTime(variant, items, extractor);
        metrics.KeepsEqualKeysOrder = CheckStability(items, sorted, descending);
        return metrics;
    }

    private static TimeSpan MeasureBestTime(SortVariant variant, T[] items, IDigitExtractor<T> extractor)
    {
        TimeSpan best = TimeSpan.MaxValue;
        for (int run = 0; run < TimedRuns; run++)
        {
            T[] copy = (T[])items.Clone();
            Stopwatch stopwatch = Stopwatch.StartNew();
            RadixSorter.Sort(variant, copy, extractor, new SortMetrics(), null);
            stopwatch.Stop();
            if (stopwatch.Elapsed < best)
                best = stopwatch.Elapsed;
        }
        return best;
    }

    // Solo CustomItem tiene claves repetidas distinguibles. OrderBy y OrderByDescending de LINQ son estables,
    // así que dan exactamente el orden que debe producir un ordenamiento estable.
    private static bool? CheckStability(T[] original, T[] sorted, bool descending)
    {
        if (original is not CustomItem[] originalItems || sorted is not CustomItem[] sortedItems)
            return null;

        CustomItem[] expected;
        if (descending)
            expected = originalItems.OrderByDescending(item => item.Id).ToArray();
        else
            expected = originalItems.OrderBy(item => item.Id).ToArray();
        return expected.SequenceEqual(sortedItems);
    }
}

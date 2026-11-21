using System.Diagnostics;

namespace RadixSort;

public interface ISortableType
{
    string Name { get; }

    FileValueKind FileKind { get; }

    string GetSample(SortVariant variant);

    string[] Generate(int count, bool fullRange);

    SortRun? Run(SortVariant variant, string text, out string error);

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

    public SortRun? Run(SortVariant variant, string text, out string error)
    {
        T[]? items = Parse(text, out error);
        if (items is null)
            return null;

        Dictionary<SortVariant, SortMetrics> comparison = Enum.GetValues<SortVariant>().ToDictionary(v => v, v => Measure(v, items));

        T[] traced = (T[])items.Clone();
        StepRecorder<T> recorder = new(items.Length <= SortCatalog.MaxStepItems, items.Length <= SortCatalog.MaxBarItems, SortCatalog.MaxTraceLines);
        RadixSorter.Sort(variant, traced, extractor, new SortMetrics(), recorder);

        return new SortRun
        {
            TypeName = Name,
            Variant = variant,
            Steps = recorder.Steps,
            TraceLines = recorder.TraceLines,
            Bars = recorder.BuildBarTrace(traced),
            SortedValues = traced.Select(ValueFormatter.ToDisplay).ToArray(),
            SortedEntries = traced.Select(ValueFormatter.ToEntry).ToArray(),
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
    private SortMetrics Measure(SortVariant variant, T[] items)
    {
        SortMetrics metrics = new();
        T[] sorted = (T[])items.Clone();
        RadixSorter.Sort(variant, sorted, extractor, metrics, null);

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

        metrics.ItemCount = items.Length;
        metrics.Radix = extractor.Radix;
        metrics.DigitCount = extractor.GetDigitCount(items);
        metrics.AuxiliaryCells = RadixSorter.AuxiliaryCells(variant, items.Length, extractor.Radix, metrics.Passes);
        metrics.Elapsed = best;
        metrics.KeepsEqualKeysOrder = CheckStability(items, sorted);
        return metrics;
    }

    private static bool? CheckStability(T[] original, T[] sorted) =>
        original is CustomItem[] originalItems && sorted is CustomItem[] sortedItems
            ? originalItems.OrderBy(item => item.Id).SequenceEqual(sortedItems)
            : null;
}

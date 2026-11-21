using System.Globalization;

namespace RadixSort;

public class StepRecorder<T>
{
    private const int MaxRadixShown = 10;

    private readonly List<SortStep> steps = [];
    private readonly List<string> traceLines = [];
    private readonly HashSet<int> writtenSlots = [];
    private readonly bool captureSnapshots;
    private readonly int maxTraceLines;
    private readonly BarRecorder<T>? bars;

    public StepRecorder(bool captureSnapshots, bool captureBars, int maxTraceLines)
    {
        this.captureSnapshots = captureSnapshots;
        this.maxTraceLines = maxTraceLines;
        bars = captureBars ? new BarRecorder<T>() : null;
    }

    public IReadOnlyList<SortStep> Steps => steps;

    public IReadOnlyList<string> TraceLines => traceLines;

    public void Record(
        FormattableString description,
        T[] items,
        T[]? output = null,
        int[]? counts = null,
        int activeIndex = -1,
        int writtenIndex = -1)
    {
        bars?.Capture(items, output, activeIndex, writtenIndex);

        if (!captureSnapshots && traceLines.Count >= maxTraceLines)
            return;

        string text = description.ToString(CultureInfo.InvariantCulture);
        AddTraceLine(text);

        if (!captureSnapshots)
            return;

        // Las escrituras en la salida son consecutivas: un paso sin escritura inicia una distribución nueva.
        if (writtenIndex < 0)
            writtenSlots.Clear();
        else
            writtenSlots.Add(writtenIndex);

        steps.Add(new SortStep
        {
            Description = text,
            Values = items.Select(ValueFormatter.ToDisplay).ToArray(),
            Output = output?.Select((value, i) => writtenSlots.Contains(i) ? ValueFormatter.ToDisplay(value) : "").ToArray(),
            Counts = counts is not null && counts.Length <= MaxRadixShown ? (int[])counts.Clone() : null,
            ActiveIndex = activeIndex,
            WrittenIndex = writtenIndex
        });
    }

    public void MarkBuckets(int start, int[] sizes) => bars?.MarkBuckets(start, sizes);

    public BarTrace? BuildBarTrace(T[] sorted) => bars?.Build(sorted);

    private void AddTraceLine(string text)
    {
        if (traceLines.Count >= maxTraceLines)
            return;

        traceLines.Add($"{traceLines.Count + 1,5}  {text}");
        if (traceLines.Count == maxTraceLines)
            traceLines.Add($"… Se alcanzó el límite de {maxTraceLines:N0} líneas; el ordenamiento y las métricas sí se completaron.");
    }
}

// ToEntry es el texto que se puede volver a leer (cuadro de valores y archivos); ToDisplay solo cambia cómo se ve en pantalla.
public static class ValueFormatter
{
    public static string ToEntry<T>(T value) => value switch
    {
        bool b => b ? "true" : "false",
        CustomItem item => item.ToEntry(),
        IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
        _ => value?.ToString() ?? ""
    };

    public static string ToDisplay<T>(T value) => value switch
    {
        char c => $"'{c}'",
        string s => $"\"{s}\"",
        CustomItem item => item.ToString(),
        _ => ToEntry(value)
    };
}

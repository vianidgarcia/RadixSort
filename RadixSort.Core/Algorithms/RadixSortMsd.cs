namespace RadixSort.Core;

public static class RadixSortMsd
{
    public static void Sort<T>(T[] items, IDigitExtractor<T> extractor, SortMetrics metrics, StepRecorder<T>? trace)
    {
        int digitCount = extractor.GetDigitCount(items);
        T[] buffer = new T[items.Length];
        trace?.Record($"El valor mayor tiene {digitCount} dígitos: se empieza por el más significativo", items);

        SortRange(items, buffer, extractor, 0, items.Length, digitCount - 1, digitCount, metrics, trace);
    }

    private static void SortRange<T>(T[] items, T[] buffer, IDigitExtractor<T> extractor, int start, int length, int position, int digitCount, SortMetrics metrics, StepRecorder<T>? trace)
    {
        if (length < 2 || position < 0)
            return;

        int end = start + length;
        int[] counts = new int[extractor.Radix];
        metrics.RangesSorted++;
        metrics.ReachLevel(digitCount - position);
        trace?.Record($"Se ordenan las posiciones {start} a {end - 1} por el dígito {position + 1}", items, buffer, counts);

        for (int i = start; i < end; i++)
        {
            int digit = extractor.GetDigit(items[i], position, digitCount);
            counts[digit]++;
            metrics.DigitReads++;
            trace?.Record($"{items[i]} tiene el dígito {digit}: conteo[{digit}] = {counts[digit]}", items, buffer, counts, i);
        }
        trace?.MarkBuckets(start, counts);

        int[] starts = new int[extractor.Radix];
        for (int d = 1; d < starts.Length; d++)
            starts[d] = starts[d - 1] + counts[d - 1];
        trace?.Record($"Los contadores ahora marcan dónde empieza cada urna", items, buffer, starts);

        for (int i = start; i < end; i++)
        {
            int digit = extractor.GetDigit(items[i], position, digitCount);
            int target = start + starts[digit];
            buffer[target] = items[i];
            starts[digit]++;
            metrics.DigitReads++;
            metrics.Moves++;
            trace?.Record($"{items[i]} (dígito {digit}) pasa a la urna {digit} del buffer", items, buffer, starts, i, target);
        }

        Array.Copy(buffer, start, items, start, length);
        metrics.Moves += length;
        trace?.Record($"El tramo ordenado por este dígito se copia de vuelta", items, counts: counts);

        int offset = 0;
        for (int d = 0; d < counts.Length; d++)
        {
            SortRange(items, buffer, extractor, start + offset, counts[d], position - 1, digitCount, metrics, trace);
            offset += counts[d];
        }
    }
}

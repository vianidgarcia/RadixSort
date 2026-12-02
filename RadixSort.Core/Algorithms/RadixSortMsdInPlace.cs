namespace RadixSort.Core;

public static class RadixSortMsdInPlace
{
    public static void Sort<T>(T[] items, IDigitExtractor<T> extractor, SortMetrics metrics, StepRecorder<T>? trace)
    {
        int digitCount = extractor.GetDigitCount(items);
        trace?.Record($"El valor mayor tiene {digitCount} dígitos: se empieza por el más significativo", items);

        SortRange(items, extractor, 0, items.Length, digitCount - 1, digitCount, metrics, trace);
    }

    private static void SortRange<T>(T[] items, IDigitExtractor<T> extractor, int start, int length, int position, int digitCount, SortMetrics metrics, StepRecorder<T>? trace)
    {
        if (length < 2 || position < 0)
            return;

        int end = start + length;
        int[] counts = new int[extractor.Radix];
        metrics.RangesSorted++;
        metrics.ReachLevel(digitCount - position);
        trace?.Record($"Se ordenan las posiciones {start} a {end - 1} por el dígito {position + 1}", items, counts: counts);

        for (int i = start; i < end; i++)
        {
            int digit = extractor.GetDigit(items[i], position, digitCount);
            counts[digit]++;
            metrics.DigitReads++;
            trace?.Record($"{items[i]} tiene el dígito {digit}: conteo[{digit}] = {counts[digit]}", items, counts: counts, activeIndex: i);
        }
        trace?.MarkBuckets(start, counts);

        int[] starts = new int[extractor.Radix];
        int[] heads = new int[extractor.Radix];
        int offset = start;
        for (int d = 0; d < counts.Length; d++)
        {
            starts[d] = offset;
            heads[d] = offset;
            offset += counts[d];
        }
        trace?.Record($"Los contadores ahora marcan la siguiente posición libre de cada urna", items, counts: heads);

        // heads[d] avanza mientras el elemento ya pertenece a la urna d; si no, se intercambia
        // con el siguiente hueco libre de su urna correcta y se vuelve a revisar la misma posición.
        for (int d = 0; d < counts.Length; d++)
        {
            int bucketEnd = starts[d] + counts[d];
            while (heads[d] < bucketEnd)
            {
                int current = heads[d];
                int digit = extractor.GetDigit(items[current], position, digitCount);
                metrics.DigitReads++;
                if (digit == d)
                {
                    heads[d]++;
                    trace?.Record($"{items[current]} ya está en la urna {d}", items, counts: heads, activeIndex: current);
                }
                else
                {
                    int target = heads[digit];
                    Swap(items, current, target);
                    heads[digit]++;
                    metrics.Moves++;
                    trace?.Record($"Intercambio: {items[target]} pasa a la urna {digit}", items, counts: heads, activeIndex: target);
                }
            }
        }

        for (int d = 0; d < counts.Length; d++)
            SortRange(items, extractor, starts[d], counts[d], position - 1, digitCount, metrics, trace);
    }

    private static void Swap<T>(T[] items, int first, int second)
    {
        T temp = items[first];
        items[first] = items[second];
        items[second] = temp;
    }
}

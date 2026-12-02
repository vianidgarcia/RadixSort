namespace RadixSort.Core;

public static class RadixSortLsd
{
    public static void Sort<T>(T[] items, IDigitExtractor<T> extractor, SortMetrics metrics, StepRecorder<T>? trace)
    {
        int digitCount = extractor.GetDigitCount(items);
        trace?.Record($"El valor mayor tiene {digitCount} dígitos: se harán {digitCount} pasadas", items);

        for (int position = 0; position < digitCount; position++)
            CountingSortByDigit(items, extractor, position, digitCount, metrics, trace);
    }

    private static void CountingSortByDigit<T>(T[] items, IDigitExtractor<T> extractor, int position, int digitCount, SortMetrics metrics, StepRecorder<T>? trace)
    {
        int n = items.Length;
        T[] output = new T[n];
        int[] counts = new int[extractor.Radix];
        metrics.Passes++;
        trace?.Record($"Pasada {position + 1}: salida vacía y contadores en cero", items, output, counts);

        for (int i = 0; i < n; i++)
        {
            int digit = extractor.GetDigit(items[i], position, digitCount);
            counts[digit]++;
            metrics.DigitReads++;
            trace?.Record($"{items[i]} tiene el dígito {digit}: conteo[{digit}] = {counts[digit]}", items, output, counts, i);
        }
        trace?.MarkBuckets(0, counts);

        for (int d = 1; d < counts.Length; d++)
            counts[d] += counts[d - 1];
        trace?.Record($"Conteo acumulado: cada contador marca dónde termina su urna", items, output, counts);

        for (int i = n - 1; i >= 0; i--)
        {
            int digit = extractor.GetDigit(items[i], position, digitCount);
            output[--counts[digit]] = items[i];
            metrics.DigitReads++;
            metrics.Moves++;
            trace?.Record($"{items[i]} (dígito {digit}) va a la posición {counts[digit]}", items, output, counts, i, counts[digit]);
        }

        Array.Copy(output, items, n);
        metrics.Moves += n;
        trace?.Record($"Fin de la pasada {position + 1}: la salida se copia al arreglo", items);
    }
}

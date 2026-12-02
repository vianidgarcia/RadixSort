namespace RadixSort.Core;

public enum SortVariant
{
    Lsd,
    Msd,
    MsdInPlace
}

// Todo lo que depende de la variante está en esta clase.
public static class RadixSorter
{
    public static void Sort<T>(SortVariant variant, T[] items, IDigitExtractor<T> extractor, SortMetrics metrics, StepRecorder<T>? trace)
    {
        switch (variant)
        {
            case SortVariant.Lsd:
                RadixSortLsd.Sort(items, extractor, metrics, trace);
                break;
            case SortVariant.Msd:
                RadixSortMsd.Sort(items, extractor, metrics, trace);
                break;
            case SortVariant.MsdInPlace:
                RadixSortMsdInPlace.Sort(items, extractor, metrics, trace);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(variant));
        }
    }

    public static string Name(SortVariant variant) => variant switch
    {
        SortVariant.Lsd => "LSD",
        SortVariant.Msd => "MSD",
        SortVariant.MsdInPlace => "MSD in-place",
        _ => throw new ArgumentOutOfRangeException(nameof(variant))
    };

    public static long AuxiliaryCells(SortVariant variant, int itemCount, int radix, int passes) => variant switch
    {
        SortVariant.Lsd => itemCount + radix,
        SortVariant.Msd => itemCount + 2L * radix * passes,
        SortVariant.MsdInPlace => 3L * radix * passes,
        _ => throw new ArgumentOutOfRangeException(nameof(variant))
    };
}

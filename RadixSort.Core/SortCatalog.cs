namespace RadixSort.Core;

public static class SortCatalog
{
    public const int MaxItems = 10_000;
    public const int MaxStepItems = 16;
    public const int MaxBarItems = 1_000;
    public const int MaxTraceLines = 5_000;

    // Tope de la medición de rendimiento (RadixSort.Cli benchmark); la interfaz sigue limitada por MaxItems.
    public const int BenchmarkMaxItems = 1_000_000;

    public static IReadOnlyList<ISortableType> Types { get; } =
    [
        new SortableType<byte>("byte", new KeyDigitExtractor<byte>(x => x, 10), FileValueKind.Number,
            DataGenerator.UpTo(byte.MaxValue), "200, 45, 7, 128, 3, 99, 255, 16"),
        new SortableType<sbyte>("sbyte", x => x, FileValueKind.Number,
            DataGenerator.Between(sbyte.MinValue, sbyte.MaxValue), "100, -45, 7, -128, 3, 99, 0, 16"),
        new SortableType<short>("short", x => x, FileValueKind.Number,
            DataGenerator.Between(short.MinValue, short.MaxValue), "3200, -45, 720, -12, 9, 31000"),
        new SortableType<ushort>("ushort", new KeyDigitExtractor<ushort>(x => x, 10), FileValueKind.Number,
            DataGenerator.UpTo(ushort.MaxValue), "65000, 450, 7, 1280, 33, 999"),
        new SortableType<int>("int", x => x, FileValueKind.Number,
            DataGenerator.ReadableSigned(int.MinValue, int.MaxValue + 1L), "3, 45, 120, 76, 9, 1, 1005, 289, 44, 8", "170, 45, 75, 25, 2, 24, 802, 66"),
        new SortableType<uint>("uint", new KeyDigitExtractor<uint>(x => x, 10), FileValueKind.Number,
            DataGenerator.Readable(uint.MaxValue + 1L), "4000000000, 45, 120, 76, 9"),
        new SortableType<long>("long", x => x, FileValueKind.Number,
            DataGenerator.ReadableSigned(long.MinValue, long.MaxValue), "9000000000, -45, 120, -76, 9, 1005"),
        new SortableType<ulong>("ulong", new KeyDigitExtractor<ulong>(x => x, 10), FileValueKind.Number,
            DataGenerator.UnsignedLong, "18000000000000000000, 45, 120, 9"),
        new SortableType<char>("char", new KeyDigitExtractor<char>(x => x, 10), FileValueKind.Text,
            DataGenerator.Letter, "r, a, d, i, x"),
        new SortableType<bool>("bool", new KeyDigitExtractor<bool>(x => x ? 1UL : 0UL, 2), FileValueKind.Boolean,
            DataGenerator.Boolean, "true, false, true, true, false"),
        new SortableType<float>("float", new KeyDigitExtractor<float>(KeyEncoder.Encode, 256), FileValueKind.Number,
            DataGenerator.Single, "3.5, -0.25, 12, -7.75, 0, -0"),
        new SortableType<double>("double", new KeyDigitExtractor<double>(KeyEncoder.Encode, 256), FileValueKind.Number,
            DataGenerator.Double, "3.5, -0.25, 12, -7.75, NaN, -1000"),
        new SortableType<string>("string", new StringDigitExtractor(), FileValueKind.Text,
            DataGenerator.Word, "pera, manzana, ab, abc, a, zeta"),
        new SortableType<CustomItem>("CustomItem", x => x.Id, FileValueKind.Record,
            DataGenerator.Record, "21:Ana, 7:Beto, 13:Carla, 21:Diego, 7:Elena, 13:Fabián")
    ];
}

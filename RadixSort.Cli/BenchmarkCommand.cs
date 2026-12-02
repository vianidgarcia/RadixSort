using System.Globalization;
using System.Text;

namespace RadixSort.Cli;

// Mide LSD, MSD y MSD in-place con datos aleatorios, ya ordenados e invertidos, y los compara con Array.Sort.
// Radix Sort no compara elementos: la columna de comparaciones es 0 por definición.
public static class BenchmarkCommand
{
    public static readonly string[] Options = ["tipo", "tamanos", "semilla", "rango-completo", "csv"];

    private const int DefaultSeed = 777;
    private const int ReadableLimit = 10_000;
    private const string NotAvailable = "—";
    private const string ArraySortName = "Array.Sort";

    private static readonly int[] DefaultSizes = [100, 1_000, 10_000, 100_000];

    private static readonly Dictionary<string, (decimal Min, decimal Max)> Ranges = new()
    {
        ["byte"] = (byte.MinValue, byte.MaxValue),
        ["sbyte"] = (sbyte.MinValue, sbyte.MaxValue),
        ["short"] = (short.MinValue, short.MaxValue),
        ["ushort"] = (ushort.MinValue, ushort.MaxValue),
        ["int"] = (int.MinValue, int.MaxValue),
        ["uint"] = (uint.MinValue, uint.MaxValue),
        ["long"] = (long.MinValue, long.MaxValue),
        ["ulong"] = (ulong.MinValue, ulong.MaxValue)
    };

    private static readonly string[] Scenarios = ["Aleatorio", "Ordenado", "Invertido"];

    private static readonly string[] CsvHeader =
    [
        "tipo", "escenario", "n", "algoritmo", "ms", "ticks", "comparaciones", "movimientos",
        "memoria_auxiliar_celdas", "lecturas_digito", "pasadas"
    ];

    public static int Execute(CommandLine commandLine)
    {
        string typeName = (commandLine.Get("tipo") ?? "int").ToLowerInvariant();
        if (!Ranges.TryGetValue(typeName, out (decimal Min, decimal Max) range))
            return Program.UsageFailure($"La medición solo admite tipos enteros ({string.Join(", ", Ranges.Keys)}); se recibió \"{typeName}\".");

        int seed = DefaultSeed;
        string? seedText = commandLine.Get("semilla");
        if (seedText is not null && !int.TryParse(seedText, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out seed))
            return Program.UsageFailure($"--semilla necesita un entero; se recibió \"{seedText}\".");

        if (!TryReadSizes(commandLine.Get("tamanos"), out int[] sizes, out string sizeError))
            return Program.UsageFailure(sizeError);

        bool fullRange = commandLine.Has("rango-completo");
        (decimal min, decimal max) = fullRange ? range : (Math.Max(range.Min, -ReadableLimit + 1), Math.Min(range.Max, ReadableLimit - 1));

        ISortableType type = SortCatalog.Types.First(t => t.Name == typeName);
        Random random = new(seed);
        List<string[]> csvRows = [];
        List<string[]> tableRows = [];

        foreach (int size in sizes)
        {
            decimal[] baseData = Enumerable.Range(0, size).Select(_ => Next(random, min, max)).ToArray();
            foreach (string scenario in Scenarios)
            {
                decimal[] data = baseData.ToArray();
                if (scenario == "Ordenado")
                    Array.Sort(data);
                else if (scenario == "Invertido")
                    Array.Sort(data, (a, b) => b.CompareTo(a));

                Console.Error.WriteLine($"Midiendo {typeName} · {scenario} · n = {size:N0}…");
                string text = string.Join(", ", data.Select(value => value.ToString(CultureInfo.InvariantCulture)));
                BenchmarkResult? result = type.Benchmark(text, out string error);
                if (result is null)
                {
                    Console.Error.WriteLine(error);
                    return Program.DataError;
                }

                AddRows(typeName, scenario, size, result, tableRows, csvRows);
            }
        }

        TextTable.Print(["Escenario", "n", "Algoritmo", "ms", "ticks", "Comparaciones", "Movimientos", "Memoria aux. (celdas)"], tableRows);
        Console.WriteLine();
        Console.WriteLine("Un tick dura 100 ns. Radix Sort no compara elementos, por eso sus comparaciones son 0. Array.Sort es solo la referencia.");

        string? csvPath = commandLine.Get("csv");
        if (csvPath is not null)
        {
            try
            {
                File.WriteAllText(csvPath, ToCsv(csvRows), new UTF8Encoding(true));
                Console.WriteLine($"Resultados guardados en {csvPath}.");
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                Console.Error.WriteLine(ex.Message);
                return Program.DataError;
            }
        }

        return Program.Ok;
    }

    private static bool TryReadSizes(string? text, out int[] sizes, out string error)
    {
        sizes = DefaultSizes;
        error = "";
        if (text is null)
            return true;

        List<int> parsed = [];
        foreach (string token in text.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
        {
            if (!int.TryParse(token, NumberStyles.None, CultureInfo.InvariantCulture, out int size) || size < 1 || size > SortCatalog.BenchmarkMaxItems)
            {
                error = $"--tamanos necesita enteros de 1 a {SortCatalog.BenchmarkMaxItems:N0} separados por coma; se recibió \"{token}\".";
                return false;
            }
            parsed.Add(size);
        }

        if (parsed.Count == 0)
        {
            error = "--tamanos no tiene ningún valor.";
            return false;
        }

        sizes = parsed.ToArray();
        return true;
    }

    // Un entero al azar entre min y max (inclusivos); el rango puede abarcar todo un ulong.
    private static decimal Next(Random random, decimal min, decimal max)
    {
        ulong span = (ulong)(max - min);
        Span<byte> bytes = stackalloc byte[8];
        random.NextBytes(bytes);
        ulong draw = BitConverter.ToUInt64(bytes);
        ulong offset = span == ulong.MaxValue ? draw : draw % (span + 1);
        return min + offset;
    }

    private static void AddRows(string typeName, string scenario, int size, BenchmarkResult result, List<string[]> table, List<string[]> csv)
    {
        foreach ((SortVariant variant, SortMetrics metrics) in result.Variants)
        {
            string name = RadixSorter.Name(variant);
            table.Add([scenario, size.ToString("N0", CultureInfo.InvariantCulture), name, Ms(metrics.Elapsed), Ticks(metrics.Elapsed),
                "0", metrics.Moves.ToString("N0", CultureInfo.InvariantCulture), metrics.AuxiliaryCells.ToString("N0", CultureInfo.InvariantCulture)]);
            csv.Add([typeName, scenario, size.ToString(CultureInfo.InvariantCulture), name, Ms(metrics.Elapsed), Ticks(metrics.Elapsed),
                "0", metrics.Moves.ToString(CultureInfo.InvariantCulture), metrics.AuxiliaryCells.ToString(CultureInfo.InvariantCulture),
                metrics.DigitReads.ToString(CultureInfo.InvariantCulture), metrics.Passes.ToString(CultureInfo.InvariantCulture)]);
        }

        if (result.ReferenceElapsed is TimeSpan reference)
        {
            table.Add([scenario, size.ToString("N0", CultureInfo.InvariantCulture), ArraySortName, Ms(reference), Ticks(reference), NotAvailable, NotAvailable, NotAvailable]);
            csv.Add([typeName, scenario, size.ToString(CultureInfo.InvariantCulture), ArraySortName, Ms(reference), Ticks(reference), "", "", "", "", ""]);
        }
    }

    private static string Ms(TimeSpan elapsed) => elapsed.TotalMilliseconds.ToString("0.0000", CultureInfo.InvariantCulture);

    private static string Ticks(TimeSpan elapsed) => elapsed.Ticks.ToString(CultureInfo.InvariantCulture);

    private static string ToCsv(List<string[]> rows)
    {
        StringBuilder text = new();
        text.AppendLine(string.Join(",", CsvHeader));
        foreach (string[] row in rows)
            text.AppendLine(string.Join(",", row));
        return text.ToString();
    }
}

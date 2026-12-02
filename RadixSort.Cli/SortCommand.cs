using System.Globalization;

namespace RadixSort.Cli;

public static class SortCommand
{
    public static readonly string[] Options =
        ["tipo", "variante", "orden", "valores", "archivo", "generar", "rango-completo", "pasos", "traza", "guardar"];

    private const int ListLimit = 100;
    private const int ListHead = 20;
    private const int ListTail = 5;

    public static int Execute(CommandLine commandLine)
    {
        string typeName = commandLine.Get("tipo") ?? "int";
        ISortableType? type = SortCatalog.Types.FirstOrDefault(t => string.Equals(t.Name, typeName, StringComparison.OrdinalIgnoreCase));
        if (type is null)
            return Program.UsageFailure($"Tipo desconocido: {typeName}. Usa \"RadixSort.Cli tipos\" para ver los disponibles.");

        if (!TryParseVariant(commandLine.Get("variante") ?? "lsd", out SortVariant variant))
            return Program.UsageFailure($"Variante desconocida: {commandLine.Get("variante")}. Usa lsd, msd o msd-inplace.");

        bool descending;
        switch ((commandLine.Get("orden") ?? "asc").ToLowerInvariant())
        {
            case "asc":
                descending = false;
                break;
            case "desc":
                descending = true;
                break;
            default:
                return Program.UsageFailure($"Orden desconocido: {commandLine.Get("orden")}. Usa asc o desc.");
        }

        string? values = commandLine.Get("valores");
        string? file = commandLine.Get("archivo");
        string? generate = commandLine.Get("generar");
        int sources = new[] { values, file, generate }.Count(source => source is not null);
        if (sources != 1)
            return Program.UsageFailure("Indica exactamente una fuente de datos: --valores, --archivo o --generar.");

        bool fullRange = commandLine.Has("rango-completo");
        if (fullRange && generate is null)
            return Program.UsageFailure("--rango-completo solo se usa con --generar.");

        string text;
        try
        {
            if (values is not null)
            {
                text = values;
            }
            else if (file is not null)
            {
                text = string.Join(", ", new DataFileHandler().Load(file, type.FileKind));
            }
            else
            {
                if (!int.TryParse(generate, NumberStyles.None, CultureInfo.InvariantCulture, out int count) || count < 1)
                    return Program.UsageFailure($"--generar necesita un entero positivo; se recibió \"{generate}\".");
                text = string.Join(", ", type.Generate(count, fullRange));
            }

            SortRun? run = type.Run(variant, text, descending, out string error);
            if (run is null)
            {
                Console.Error.WriteLine(error);
                return Program.DataError;
            }

            Print(run, commandLine.Has("pasos"));

            string? tracePath = commandLine.Get("traza");
            if (tracePath is not null)
            {
                new TraceExporter().Export(tracePath, run, RadixSorter.Name(run.Variant), MetricsPresenter.Describe(run.Metrics, run.Variant, false));
                Console.WriteLine($"Traza exportada a {tracePath}.");
            }

            string? savePath = commandLine.Get("guardar");
            if (savePath is not null)
            {
                new DataFileHandler().Save(savePath, run.SortedEntries, type.FileKind);
                Console.WriteLine($"Resultado guardado en {savePath}.");
            }
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException)
        {
            Console.Error.WriteLine(ex.Message);
            return Program.DataError;
        }

        return Program.Ok;
    }

    private static bool TryParseVariant(string text, out SortVariant variant)
    {
        switch (text.ToLowerInvariant())
        {
            case "lsd":
                variant = SortVariant.Lsd;
                return true;
            case "msd":
                variant = SortVariant.Msd;
                return true;
            case "msd-inplace":
                variant = SortVariant.MsdInPlace;
                return true;
            default:
                variant = default;
                return false;
        }
    }

    private static void Print(SortRun run, bool showSteps)
    {
        Console.WriteLine($"{run.TypeName} · {RadixSorter.Name(run.Variant)} · {run.DirectionName}");
        Console.WriteLine();

        string[] sorted = run.SortedValues;
        Console.WriteLine($"Ordenado ({sorted.Length:N0}):");
        if (sorted.Length > ListLimit)
        {
            Console.WriteLine($"{string.Join(", ", sorted.Take(ListHead))}, …, {string.Join(", ", sorted.TakeLast(ListTail))}");
            Console.WriteLine("(usa --guardar para obtener todos)");
        }
        else
        {
            Console.WriteLine(string.Join(", ", sorted));
        }
        Console.WriteLine();

        TextTable.Print(["Métrica", "Valor"], MetricsPresenter.Describe(run.Metrics, run.Variant, false).Select(row => new[] { row.Label, row.Value }));
        Console.WriteLine();
        TextTable.Print(["Métrica", "LSD", "MSD", "MSD in-place"], MetricsPresenter.CompareRows(run));

        if (showSteps)
        {
            Console.WriteLine();
            foreach (string line in run.TraceLines)
                Console.WriteLine(line);
        }
    }
}

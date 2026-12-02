using System.Globalization;

namespace RadixSort.Cli;

// Pruebas de corrección sin la interfaz: compara cada resultado con Array.Sort y OrderBy, que aquí solo sirven de referencia.
public static class VerifyCommand
{
    public static readonly string[] Options = ["semilla"];

    private const int DefaultSeed = 777;
    private const int MaxFailuresShown = 40;
    private const int ReadableLimit = 10_000;

    private static readonly int[] Sizes = [1, 2, 3, 10, 50, 333, 2000];

    private static readonly HashSet<string> IntegerTypes = ["byte", "sbyte", "short", "ushort", "int", "uint", "long", "ulong"];

    private static int checks;
    private static int failures;
    private static Random random = new(DefaultSeed);

    public static int Execute(CommandLine commandLine)
    {
        int seed = DefaultSeed;
        string? seedText = commandLine.Get("semilla");
        if (seedText is not null && !int.TryParse(seedText, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out seed))
            return Program.UsageFailure($"--semilla necesita un entero; se recibió \"{seedText}\".");

        random = new Random(seed);
        checks = 0;
        failures = 0;

        VerifyRandomData();
        VerifyEveryType();
        VerifyEdgeCases();
        VerifyStability();
        VerifyTrace();
        VerifySlidesExample();
        VerifyErrors();

        Console.WriteLine($"comprobaciones: {checks}, fallas: {failures}");
        return failures == 0 ? Program.Ok : Program.DataError;
    }

    private static void Check(bool ok, string what)
    {
        checks++;
        if (ok)
            return;

        failures++;
        if (failures <= MaxFailuresShown)
            Console.WriteLine($"FALLA: {what}");
    }

    private static ISortableType TypeNamed(string name) => SortCatalog.Types.First(type => type.Name == name);

    // ---------- Datos al azar de los tipos con signo ----------

    private static void VerifyRandomData()
    {
        foreach (string name in new[] { "sbyte", "short", "int", "long" })
        {
            ISortableType type = TypeNamed(name);
            foreach (int count in Sizes)
            {
                foreach (bool fullRange in new[] { false, true })
                {
                    string text = string.Join(", ", Enumerable.Range(0, count).Select(_ => NextSigned(name, fullRange)));
                    VerifyNumeric(type, text, $"{name} n={count} rangoCompleto={fullRange}");
                }

                // El generador del catálogo no tiene semilla: aquí solo se comprueba que lo que produce se ordena bien.
                VerifyNumeric(type, string.Join(", ", type.Generate(count, true)), $"{name} Generate n={count}");
            }
        }

        ISortableType custom = TypeNamed("CustomItem");
        foreach (int count in Sizes)
        {
            foreach (bool fullRange in new[] { false, true })
            {
                int idLimit = fullRange ? ReadableLimit : Math.Clamp(count / 2, 4, 100);
                string text = string.Join(", ", Enumerable.Range(0, count).Select(i => $"{random.Next(-idLimit, idLimit)}:N{i}"));
                VerifyRecords(custom, text, $"CustomItem n={count} rangoCompleto={fullRange}");
            }
        }
    }

    private static string NextSigned(string typeName, bool fullRange)
    {
        long min;
        long max;
        switch (typeName)
        {
            case "sbyte":
                min = sbyte.MinValue;
                max = sbyte.MaxValue;
                break;
            case "short":
                min = short.MinValue;
                max = short.MaxValue;
                break;
            case "int":
                min = fullRange ? int.MinValue : -ReadableLimit + 1;
                max = fullRange ? int.MaxValue : ReadableLimit - 1;
                break;
            default:
                min = fullRange ? long.MinValue : -ReadableLimit + 1;
                max = fullRange ? long.MaxValue : ReadableLimit - 1;
                break;
        }

        long value = max == long.MaxValue ? random.NextInt64(min, max) : random.NextInt64(min, max + 1);
        return value.ToString(CultureInfo.InvariantCulture);
    }

    // Las 3 variantes, ascendente y descendente, contra la referencia numérica.
    private static void VerifyNumeric(ISortableType type, string text, string label)
    {
        string[] tokens = text.Split(',', StringSplitOptions.TrimEntries);
        foreach (SortVariant variant in Enum.GetValues<SortVariant>())
        {
            foreach (bool descending in new[] { false, true })
            {
                string where = $"{label} {RadixSorter.Name(variant)} {(descending ? "desc" : "asc")}";
                SortRun? run = type.Run(variant, text, descending, out string error);
                Check(run is not null, $"{where}: {error}");
                if (run is null)
                    continue;

                decimal[] expected = tokens.Select(token => decimal.Parse(token, CultureInfo.InvariantCulture)).Order().ToArray();
                if (descending)
                    Array.Reverse(expected);
                string[] expectedText = expected.Select(value => value.ToString(CultureInfo.InvariantCulture)).ToArray();
                Check(run.SortedEntries.SequenceEqual(expectedText), $"{where}: el orden no coincide con la referencia");
            }
        }
    }

    // CustomItem: el orden por Id siempre debe ser correcto; LSD y MSD además conservan el orden de los Id repetidos.
    private static void VerifyRecords(ISortableType type, string text, string label)
    {
        string[] tokens = text.Split(',', StringSplitOptions.TrimEntries);
        foreach (SortVariant variant in Enum.GetValues<SortVariant>())
        {
            foreach (bool descending in new[] { false, true })
            {
                string where = $"{label} {RadixSorter.Name(variant)} {(descending ? "desc" : "asc")}";
                SortRun? run = type.Run(variant, text, descending, out string error);
                Check(run is not null, $"{where}: {error}");
                if (run is null)
                    continue;

                IEnumerable<string> ordered = descending ? tokens.OrderByDescending(IdOf) : tokens.OrderBy(IdOf);
                string[] expected = ordered.ToArray();
                Check(run.SortedEntries.Select(IdOf).SequenceEqual(expected.Select(IdOf)), $"{where}: los Id no están en orden");
                Check(run.SortedEntries.Order().SequenceEqual(tokens.Order()), $"{where}: cambió el conjunto de elementos");

                if (variant != SortVariant.MsdInPlace)
                {
                    Check(run.SortedEntries.SequenceEqual(expected), $"{where}: no conserva el orden de los Id repetidos");
                    Check(run.Metrics.KeepsEqualKeysOrder == true, $"{where}: la métrica de estabilidad debería ser Sí");
                }
            }
        }
    }

    private static int IdOf(string entry) => int.Parse(entry[..entry.IndexOf(':')], CultureInfo.InvariantCulture);

    // ---------- Todos los tipos del catálogo con sus ejemplos ----------

    private static void VerifyEveryType()
    {
        foreach (ISortableType type in SortCatalog.Types)
        {
            foreach (SortVariant variant in Enum.GetValues<SortVariant>())
            {
                string text = type.GetSample(variant);
                foreach (bool descending in new[] { false, true })
                {
                    string where = $"ejemplo {type.Name} {RadixSorter.Name(variant)} {(descending ? "desc" : "asc")}";
                    SortRun? run = type.Run(variant, text, descending, out string error);
                    Check(run is not null, $"{where}: {error}");
                    if (run is null)
                        continue;

                    string[] tokens = text.Split(',', StringSplitOptions.TrimEntries);
                    Check(run.SortedEntries.Length == tokens.Length, $"{where}: cambió la cantidad de valores");

                    Comparison<string>? reference = ReferenceFor(type.Name);
                    if (reference is null)
                        continue;

                    string[] expected = tokens.ToArray();
                    Array.Sort(expected, reference);
                    if (descending)
                        Array.Reverse(expected);
                    Check(run.SortedEntries.SequenceEqual(expected.Select(Normalize(type.Name))), $"{where}: el orden no coincide con la referencia");
                }
            }
        }
    }

    // float y double quedan fuera de la comparación: sus ejemplos tienen NaN y -0, y la prueba solo exige que se ordenen sin error.
    private static Comparison<string>? ReferenceFor(string typeName)
    {
        if (IntegerTypes.Contains(typeName))
            return (a, b) => decimal.Parse(a, CultureInfo.InvariantCulture).CompareTo(decimal.Parse(b, CultureInfo.InvariantCulture));
        return typeName switch
        {
            "char" or "string" => string.CompareOrdinal,
            "bool" => (a, b) => (a == "true").CompareTo(b == "true"),
            _ => null
        };
    }

    // Las entradas se escriben como las devuelve el ordenamiento: los enteros sin ceros ni signos sobrantes.
    private static Func<string, string> Normalize(string typeName) =>
        IntegerTypes.Contains(typeName)
            ? token => decimal.Parse(token, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture)
            : token => token;

    // ---------- Casos límite ----------

    private static void VerifyEdgeCases()
    {
        VerifyNumeric(TypeNamed("int"), "-5, -3, -100, -1, -7", "todos negativos int");
        VerifyNumeric(TypeNamed("long"), "-5, -3, -100, -1, -7", "todos negativos long");
        VerifyNumeric(TypeNamed("sbyte"), "-128, -1, -64", "todos negativos sbyte");
        VerifyNumeric(TypeNamed("short"), "-1", "un solo valor negativo");
        VerifyNumeric(TypeNamed("int"), "7", "un solo valor");
        VerifyNumeric(TypeNamed("long"), "-9223372036854775808, 9223372036854775807", "long mínimo y máximo");
        VerifyNumeric(TypeNamed("long"), "9223372036854775807, -9223372036854775808, 0, -1, 1", "long extremos con 0");
        VerifyNumeric(TypeNamed("int"), "-2147483648, 2147483647", "int mínimo y máximo");
        VerifyNumeric(TypeNamed("int"), "2147483647, -2147483648, 0, -1, 1, -2147483648", "int extremos con repetido");
        VerifyNumeric(TypeNamed("sbyte"), "-128, 127, 0", "sbyte extremos");
        VerifyNumeric(TypeNamed("short"), "-32768, 32767, 0", "short extremos");
        VerifyRecords(TypeNamed("CustomItem"), "-3:Ana, 5:Beto, -3:Carla, -7:Diego, 5:Elena, -7:Fabián, -3:Gus, 0:Hugo", "CustomItem repetidos negativos");
    }

    // MSD in-place no es estable; con este ejemplo solo se informa lo que ocurre.
    private static void VerifyStability()
    {
        const string text = "-3:Ana, 5:Beto, -3:Carla, -7:Diego, 5:Elena, -7:Fabián, -3:Gus, 0:Hugo";
        foreach (bool descending in new[] { false, true })
        {
            SortRun? run = TypeNamed("CustomItem").Run(SortVariant.MsdInPlace, text, descending, out string error);
            Check(run is not null, $"estabilidad MSD in-place: {error}");
            if (run is not null)
                Console.WriteLine($"info: CustomItem MSD in-place conserva el orden de Id repetidos ({(descending ? "desc" : "asc")}): {(run.Metrics.KeepsEqualKeysOrder == true ? "Sí" : "No")} (no se exige)");
        }
    }

    // ---------- Traza ----------

    private static void VerifyTrace()
    {
        SortRun? withNegatives = TypeNamed("int").Run(SortVariant.Lsd, "3, -45, 120", false, out _);
        Check(withNegatives is not null && withNegatives.TraceLines.Any(line => line.Contains("Hay negativos: a cada valor se le suma 45 para que el menor quede en 0")),
            "la traza no explica el desplazamiento por los negativos");

        SortRun? withoutNegatives = TypeNamed("int").Run(SortVariant.Lsd, "3, 45, 120", false, out _);
        Check(withoutNegatives is not null && !withoutNegatives.TraceLines.Any(line => line.Contains("Hay negativos")),
            "la traza menciona negativos sin que los haya");

        SortRun? minimum = TypeNamed("long").Run(SortVariant.Lsd, "-9223372036854775808, 1", false, out _);
        Check(minimum is not null && minimum.TraceLines.Any(line => line.Contains("9223372036854775808")),
            "la traza no muestra el desplazamiento de long.MinValue");
    }

    private static void VerifySlidesExample()
    {
        SortRun? run = TypeNamed("int").Run(SortVariant.Lsd, "3, 45, 120, 76, 9, 1, 1005, 289, 44, 8", false, out string error);
        Check(run is not null, $"ejemplo de las diapositivas: {error}");
        if (run is null)
            return;

        Check(run.Metrics.Passes == 4, $"ejemplo de las diapositivas: {run.Metrics.Passes} pasadas en lugar de 4");
        Check(string.Join(", ", run.SortedEntries) == "1, 3, 8, 9, 44, 45, 76, 120, 289, 1005", "ejemplo de las diapositivas: orden incorrecto");
    }

    // ---------- Errores esperados ----------

    private static void VerifyErrors()
    {
        SortRun? run = TypeNamed("uint").Run(SortVariant.Lsd, "3, -5, 2", false, out string error);
        Check(run is null && error == "El valor 2 (\"-5\") es negativo y el tipo UInt32 no admite negativos.", $"mensaje de uint: {error}");

        foreach (string name in new[] { "byte", "ushort", "ulong" })
        {
            run = TypeNamed(name).Run(SortVariant.Lsd, "-1", false, out error);
            Check(run is null && error.Contains("no admite negativos"), $"{name} debería rechazar -1");
        }

        run = TypeNamed("CustomItem").Run(SortVariant.Lsd, "-7:Ana, 3:Beto", false, out error);
        Check(run is not null && run.SortedEntries[0] == "-7:Ana", $"CustomItem debería aceptar -7:Ana: {error}");
    }
}

namespace RadixSort.Cli;

// Lee "comando --clave valor --bandera". Las banderas conocidas no esperan valor.
public class CommandLine
{
    private static readonly HashSet<string> Flags = ["rango-completo", "pasos"];

    private readonly Dictionary<string, string> values = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> flags = new(StringComparer.OrdinalIgnoreCase);

    public string Command { get; }

    // Texto de error de la lectura (clave sin valor, texto suelto); vacío si todo estuvo bien.
    public string Error { get; private set; } = "";

    public CommandLine(string[] args)
    {
        Command = args.Length > 0 ? args[0].ToLowerInvariant() : "ayuda";

        for (int i = 1; i < args.Length; i++)
        {
            string arg = args[i];
            if (!arg.StartsWith("--", StringComparison.Ordinal))
            {
                Error = $"Argumento inesperado: {arg}";
                return;
            }

            string key = arg[2..];
            if (Flags.Contains(key))
            {
                flags.Add(key);
            }
            else if (i + 1 < args.Length && !args[i + 1].StartsWith("--", StringComparison.Ordinal))
            {
                values[key] = args[++i];
            }
            else
            {
                values[key] = "";
                MissingValue ??= key;
            }
        }
    }

    private string? MissingValue { get; set; }

    public string? Get(string key) => values.TryGetValue(key, out string? value) ? value : null;

    public bool Has(string flag) => flags.Contains(flag);

    // Primer problema de uso: error de lectura, opción que el comando no admite o clave sin valor.
    public string? UsageProblem(params string[] allowed)
    {
        if (Error.Length > 0)
            return Error;

        string? unknown = values.Keys.Concat(flags).FirstOrDefault(key => !allowed.Contains(key, StringComparer.OrdinalIgnoreCase));
        if (unknown is not null)
            return $"Opción desconocida: --{unknown}";

        if (MissingValue is not null)
            return $"Falta el valor de --{MissingValue}.";

        return null;
    }
}

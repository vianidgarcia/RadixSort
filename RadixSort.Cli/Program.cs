using System.Text;

namespace RadixSort.Cli;

public static class Program
{
    // Códigos de salida: 0 correcto, 1 error en los datos o al verificar, 2 error de uso.
    public const int Ok = 0;
    public const int DataError = 1;
    public const int UsageError = 2;

    private const string Help = """
        RadixSort.Cli: Radix Sort (LSD, MSD y MSD in-place) desde la consola.

        Uso:
          RadixSort.Cli tipos
          RadixSort.Cli ordenar [--tipo int] [--variante lsd|msd|msd-inplace] [--orden asc|desc]
                                (--valores "3, -5, 2" | --archivo ruta | --generar N [--rango-completo])
                                [--pasos] [--traza salida.log] [--guardar salida.json]
          RadixSort.Cli verificar [--semilla N]
          RadixSort.Cli benchmark [--tipo int] [--tamanos 100,1000,10000,100000] [--rango-completo]
                                  [--semilla N] [--csv resultados.csv]
          RadixSort.Cli ayuda

        Valores por defecto: --tipo int, --variante lsd, --orden asc.
        Códigos de salida: 0 correcto, 1 error en los datos o al verificar, 2 error de uso.
        """;

    public static int Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        CommandLine commandLine = new(args);
        switch (commandLine.Command)
        {
            case "tipos":
                return Run(commandLine, ListTypes);
            case "ordenar":
                return Run(commandLine, SortCommand.Execute, SortCommand.Options);
            case "verificar":
                return Run(commandLine, VerifyCommand.Execute, VerifyCommand.Options);
            case "benchmark":
                return Run(commandLine, BenchmarkCommand.Execute, BenchmarkCommand.Options);
            case "ayuda":
            case "--ayuda":
            case "-h":
                Console.WriteLine(Help);
                return Ok;
            default:
                Console.Error.WriteLine($"Comando desconocido: {commandLine.Command}");
                Console.Error.WriteLine(Help);
                return UsageError;
        }
    }

    // Revisa el uso antes de ejecutar: una opción desconocida no debe dejar correr el comando.
    private static int Run(CommandLine commandLine, Func<CommandLine, int> command, params string[] options)
    {
        string? problem = commandLine.UsageProblem(options);
        return problem is null ? command(commandLine) : UsageFailure(problem);
    }

    public static int UsageFailure(string message)
    {
        Console.Error.WriteLine(message);
        Console.Error.WriteLine("Usa \"RadixSort.Cli ayuda\" para ver las opciones.");
        return UsageError;
    }

    private static int ListTypes(CommandLine commandLine)
    {
        TextTable.Print(["Tipo", "Ejemplo"], SortCatalog.Types.Select(type => new[] { type.Name, type.GetSample(SortVariant.Lsd) }));
        return Ok;
    }
}

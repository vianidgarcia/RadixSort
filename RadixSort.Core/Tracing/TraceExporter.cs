using System.Text;

namespace RadixSort.Core;

public class TraceExporter
{
    private const string Rule = "================================================================================";

    public void Export(string path, SortRun run, string variantName, IEnumerable<(string Label, string Value)> metricRows)
    {
        StringBuilder text = new();
        text.AppendLine(Rule);
        text.AppendLine("  TRAZA DE RADIX SORT");
        text.AppendLine(Rule);
        text.AppendLine($"{"Fecha",-34}{DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        text.AppendLine($"{"Tipo de dato",-34}{run.TypeName}");
        text.AppendLine($"{"Variante",-34}{variantName}");
        text.AppendLine($"{"Dirección",-34}{run.DirectionName}");
        foreach ((string label, string value) in metricRows)
            text.AppendLine($"{label,-34}{value}");
        text.AppendLine(Rule);
        text.AppendLine("  DETALLE PASO A PASO");
        text.AppendLine(Rule);
        foreach (string line in run.TraceLines)
            text.AppendLine(line);

        File.WriteAllText(path, text.ToString(), Encoding.UTF8);
    }
}

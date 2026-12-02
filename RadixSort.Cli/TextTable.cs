namespace RadixSort.Cli;

public static class TextTable
{
    private const string Gap = "  ";

    public static void Print(string[] headers, IEnumerable<string[]> rows)
    {
        List<string[]> body = rows.ToList();
        int[] widths = headers.Select(header => header.Length).ToArray();
        foreach (string[] row in body)
        {
            for (int column = 0; column < widths.Length; column++)
                widths[column] = Math.Max(widths[column], row[column].Length);
        }

        Console.WriteLine(Format(headers, widths));
        Console.WriteLine(string.Join(Gap, widths.Select(width => new string('─', width))));
        foreach (string[] row in body)
            Console.WriteLine(Format(row, widths));
    }

    private static string Format(string[] cells, int[] widths) =>
        string.Join(Gap, cells.Select((cell, column) => cell.PadRight(widths[column]))).TrimEnd();
}

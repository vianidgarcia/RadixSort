using System.Globalization;

namespace RadixSort.Core;

public static class InputParser
{
    public static bool TryParse<T>(string text, out T[] values, out string error) where T : IParsable<T>
    {
        List<string> tokens = SplitTokens(text);

        values = new T[tokens.Count];
        error = "";
        if (tokens.Count == 0)
        {
            error = "No hay valores para ordenar.";
            return false;
        }

        for (int i = 0; i < tokens.Count; i++)
        {
            string token = tokens[i];
            if (token.Length == 0)
            {
                error = $"El valor {i + 1} está vacío.";
                return false;
            }

            if (IsUnsigned<T>() && token.StartsWith('-'))
            {
                error = $"El valor {i + 1} (\"{token}\") es negativo y el tipo {typeof(T).Name} no admite negativos.";
                return false;
            }

            if (!T.TryParse(token, CultureInfo.InvariantCulture, out T? value))
            {
                string hint = typeof(T) == typeof(CustomItem) ? " Usa el formato Id:Nombre." : "";
                error = $"El valor {i + 1} (\"{token}\") no es válido para el tipo {typeof(T).Name}.{hint}";
                return false;
            }

            values[i] = value;
        }

        return true;
    }

    // Los valores se separan por línea o por coma. Una coma al final de la línea no crea un valor vacío.
    private static List<string> SplitTokens(string text)
    {
        List<string> tokens = [];
        string[] lines = text.ReplaceLineEndings("\n").Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        foreach (string line in lines)
        {
            string[] parts = line.TrimEnd(',').Split(',', StringSplitOptions.TrimEntries);
            tokens.AddRange(parts);
        }
        return tokens;
    }

    private static bool IsUnsigned<T>() =>
        typeof(T) == typeof(byte) || typeof(T) == typeof(ushort) || typeof(T) == typeof(uint) || typeof(T) == typeof(ulong);
}

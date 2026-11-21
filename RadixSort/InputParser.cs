using System.Globalization;

namespace RadixSort;

public static class InputParser
{
    public static bool TryParse<T>(string text, out T[] values, out string error) where T : IParsable<T>
    {
        List<string> tokens = text.ReplaceLineEndings("\n")
            .Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .SelectMany(line => line.TrimEnd(',').Split(',', StringSplitOptions.TrimEntries))
            .ToList();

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

            if (IsInteger<T>() && token.StartsWith('-'))
            {
                error = $"El valor {i + 1} (\"{token}\") es negativo; por ahora los enteros solo aceptan valores no negativos.";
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

    // float y double admiten negativos porque KeyEncoder ya los ordena; los enteros esperan la decisión del profesor.
    private static bool IsInteger<T>() =>
        typeof(T) != typeof(float) && typeof(T) != typeof(double)
        && typeof(T) != typeof(char) && typeof(T) != typeof(string) && typeof(T) != typeof(bool);
}

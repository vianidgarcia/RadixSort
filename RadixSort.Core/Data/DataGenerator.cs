using System.Globalization;

namespace RadixSort.Core;

public delegate string NextValue(int count, bool fullRange);

// Cada tipo del catálogo elige aquí cómo se genera uno de sus valores al azar.
public static class DataGenerator
{
    private const int ReadableLimit = 10_000;

    private static readonly string[] Words =
    [
        "arreglo", "pila", "cola", "nodo", "lista", "grafo", "árbol", "hash", "clave", "valor",
        "bit", "byte", "dígito", "urna", "pasada", "base", "residuo", "orden", "índice", "puntero",
        "memoria", "búfer", "recursión", "iteración", "estable", "prefijo", "cadena", "carácter", "entero", "flotante",
        "vector", "matriz", "montículo", "tabla", "registro", "archivo", "bucle", "rama", "hoja", "raíz"
    ];

    private static readonly string[] Names =
    [
        "Ana", "Luis", "Sofía", "Diego", "Valeria", "Mateo", "Camila", "Jorge", "Lucía", "Andrés",
        "Elena", "Raúl", "Paula", "Iván", "Renata", "Hugo", "Mariana", "Óscar", "Emilio", "Regina"
    ];

    public static readonly NextValue Letter = (_, _) => ((char)('a' + Random.Shared.Next(26))).ToString();

    public static readonly NextValue Boolean = (_, _) => Random.Shared.Next(2) == 1 ? "true" : "false";

    public static readonly NextValue Single = (_, _) => Format((float)NextDecimalValue());

    public static readonly NextValue Double = (_, _) => Format(NextDecimalValue());

    public static readonly NextValue Word = (_, _) => Words[Random.Shared.Next(Words.Length)];

    public static readonly NextValue UnsignedLong = (_, fullRange) => fullRange
        ? Format(((ulong)Random.Shared.NextInt64(long.MaxValue) << 1) | (uint)Random.Shared.Next(2))
        : Format(Random.Shared.Next(ReadableLimit));

    // Con pocos elementos el rango de Id se reduce a propósito para que haya repetidos y se note la estabilidad.
    public static readonly NextValue Record = (count, fullRange) =>
    {
        int idLimit = fullRange ? ReadableLimit : Math.Clamp(count / 2, 4, 100);
        return $"{Random.Shared.Next(idLimit)}:{Names[Random.Shared.Next(Names.Length)]}";
    };

    // De 0 a max; el rango ya es legible, así que la casilla de rango completo no cambia nada.
    public static NextValue UpTo(int max) => (_, _) => Format(Random.Shared.Next(max + 1));

    // De 0 a 9 999 para que el ejemplo se lea; con rango completo, de 0 a maxExclusive - 1.
    public static NextValue Readable(long maxExclusive) => (_, fullRange) =>
        Format(fullRange ? Random.Shared.NextInt64(maxExclusive) : Random.Shared.Next(ReadableLimit));

    // De min a max, inclusivo; el rango ya es legible, así que la casilla de rango completo no cambia nada.
    public static NextValue Between(int min, int max) => (_, _) => Format(Random.Shared.Next(min, max + 1));

    // De −9 999 a 9 999 para que el ejemplo se lea; con rango completo, de min a max − 1 (el límite superior es exclusivo).
    public static NextValue ReadableSigned(long min, long max) => (_, fullRange) =>
        Format(fullRange ? Random.Shared.NextInt64(min, max) : Random.Shared.Next(-ReadableLimit + 1, ReadableLimit));

    private static double NextDecimalValue() => Math.Round(Random.Shared.NextDouble() * 2000 - 1000, 2);

    private static string Format<TValue>(TValue value) where TValue : IFormattable =>
        value.ToString(null, CultureInfo.InvariantCulture);
}

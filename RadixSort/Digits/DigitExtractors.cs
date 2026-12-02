namespace RadixSort;

public interface IDigitExtractor<T>
{
    int Radix { get; }
    int GetDigitCount(IReadOnlyList<T> items);
    int GetDigit(T item, int position, int digitCount);
}

// Cada tipo se convierte a una clave ulong que conserva su orden; el dígito es una cifra de esa clave en la base indicada.
public class KeyDigitExtractor<T> : IDigitExtractor<T>
{
    private readonly Func<T, ulong> toKey;
    private readonly ulong radix;
    public int Radix { get; }

    public KeyDigitExtractor(Func<T, ulong> toKey, int radix)
    {
        this.toKey = toKey;
        this.radix = (ulong)radix;
        Radix = radix;
    }

    public int GetDigitCount(IReadOnlyList<T> items)
    {
        if (items.Count == 0)
            return 0;

        ulong max = 0;
        for (int i = 0; i < items.Count; i++)
            max = Math.Max(max, toKey(items[i]));

        int digitCount = 1;
        while (max >= radix)
        {
            max /= radix;
            digitCount++;
        }
        return digitCount;
    }

    public int GetDigit(T item, int position, int digitCount)
    {
        ulong key = toKey(item);
        for (int i = 0; i < position; i++)
            key /= radix;
        return (int)(key % radix);
    }
}

public class StringDigitExtractor : IDigitExtractor<string>
{
    public int Radix => char.MaxValue + 1;

    public int GetDigitCount(IReadOnlyList<string> items)
    {
        int maxLength = 0;
        for (int i = 0; i < items.Count; i++)
            maxLength = Math.Max(maxLength, items[i].Length);
        return maxLength;
    }

    // La posición 0 es el último carácter de la cadena más larga; las cortas se leen como rellenas con '\0'.
    public int GetDigit(string item, int position, int digitCount)
    {
        int index = digitCount - 1 - position;
        return index < item.Length ? item[index] : 0;
    }
}

// Envuelve a otro extractor e invierte cada dígito (base − 1 − dígito): las urnas se recorren al revés
// y el mismo algoritmo ordena de mayor a menor. En string, el relleno '\0' pasa a ser el dígito mayor,
// así que las cadenas más cortas quedan al final.
public class DescendingDigitExtractor<T> : IDigitExtractor<T>
{
    private readonly IDigitExtractor<T> inner;

    public DescendingDigitExtractor(IDigitExtractor<T> inner)
    {
        this.inner = inner;
    }

    public int Radix => inner.Radix;

    public int GetDigitCount(IReadOnlyList<T> items) => inner.GetDigitCount(items);

    public int GetDigit(T item, int position, int digitCount) => Radix - 1 - inner.GetDigit(item, position, digitCount);
}

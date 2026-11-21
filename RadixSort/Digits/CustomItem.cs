using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace RadixSort;

public class CustomItem : IParsable<CustomItem>
{
    private const char Separator = ':';

    public CustomItem(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public int Id { get; }

    public string Name { get; }

    public static CustomItem Parse(string s, IFormatProvider? provider) =>
        TryParse(s, provider, out CustomItem? result) ? result : throw new FormatException($"\"{s}\" no tiene el formato Id:Nombre.");

    public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, [MaybeNullWhen(false)] out CustomItem result)
    {
        result = null;
        int separatorIndex = s?.IndexOf(Separator) ?? -1;
        if (separatorIndex < 1)
            return false;

        string name = s![(separatorIndex + 1)..].Trim();
        if (name.Length == 0 || !int.TryParse(s[..separatorIndex].Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out int id))
            return false;

        result = new CustomItem(id, name);
        return true;
    }

    public string ToEntry() => $"{Id}{Separator}{Name}";

    public override string ToString() => $"[{Id}] {Name}";
}

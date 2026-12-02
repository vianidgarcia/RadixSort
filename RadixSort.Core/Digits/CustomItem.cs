using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace RadixSort.Core;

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

    public static CustomItem Parse(string s, IFormatProvider? provider)
    {
        if (!TryParse(s, provider, out CustomItem? result))
            throw new FormatException($"\"{s}\" no tiene el formato Id:Nombre.");
        return result;
    }

    public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, [MaybeNullWhen(false)] out CustomItem result)
    {
        result = null;
        if (s is null)
            return false;

        int separatorIndex = s.IndexOf(Separator);
        if (separatorIndex < 1)
            return false;

        string idText = s.Substring(0, separatorIndex).Trim();
        string name = s.Substring(separatorIndex + 1).Trim();
        if (name.Length == 0)
            return false;

        if (!int.TryParse(idText, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int id))
            return false;

        result = new CustomItem(id, name);
        return true;
    }

    public string ToEntry() => $"{Id}{Separator}{Name}";

    public override string ToString() => $"[{Id}] {Name}";
}

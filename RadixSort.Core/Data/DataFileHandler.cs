using System.Globalization;
using System.Text.Json;
using System.Text;
using System.Xml.Linq;
using System.Xml;

namespace RadixSort.Core;

public enum FileValueKind
{
    Number,
    Boolean,
    Text,
    Record
}

public class DataFileHandler
{
    private const string RootElement = "Datos";
    private const string ValueElement = "Valor";
    private const string ItemElement = "Item";
    private const string IdName = "Id";
    private const string NameName = "Nombre";

    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    public string[] Load(string path, FileValueKind kind)
    {
        string text = File.ReadAllText(path, Encoding.UTF8);
        string[] entries = Path.GetExtension(path).ToLowerInvariant() switch
        {
            ".json" => ReadJson(text, kind),
            ".xml" => ReadXml(text, kind),
            ".csv" => ReadCsv(text, kind),
            _ => ReadLines(text, kind)
        };

        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Contains(','))
                throw new InvalidDataException($"El elemento {i + 1} (\"{entries[i]}\") contiene una coma y no se puede cargar en el cuadro de valores.");
        }
        return entries;
    }

    public void Save(string path, IReadOnlyList<string> entries, FileValueKind kind)
    {
        string content = Path.GetExtension(path).ToLowerInvariant() switch
        {
            ".json" => WriteJson(entries, kind),
            ".xml" => WriteXml(entries, kind),
            ".csv" => WriteCsv(entries, kind),
            _ => string.Join(Environment.NewLine, entries)
        };
        File.WriteAllText(path, content, Encoding.UTF8);
    }

    private static string[] ReadLines(string text, FileValueKind kind)
    {
        IEnumerable<string> lines = NonEmptyLines(text);
        if (kind != FileValueKind.Record)
            return lines.ToArray();
        return lines.Select(FromCsvRecord).ToArray();
    }

    private static string[] ReadCsv(string text, FileValueKind kind)
    {
        List<string> lines = NonEmptyLines(text).ToList();
        if (kind == FileValueKind.Record)
        {
            if (lines.Count > 0 && lines[0].Equals($"{IdName},{NameName}", StringComparison.OrdinalIgnoreCase))
                lines.RemoveAt(0);
            return lines.Select(FromCsvRecord).ToArray();
        }
        return lines.SelectMany(line => line.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)).ToArray();
    }

    private static string[] ReadJson(string text, FileValueKind kind)
    {
        try
        {
            using JsonDocument document = JsonDocument.Parse(text);
            if (document.RootElement.ValueKind != JsonValueKind.Array)
                throw new InvalidDataException("El JSON debe ser un arreglo, por ejemplo [3, 45, 120].");

            return document.RootElement.EnumerateArray().Select((element, i) => ReadJsonElement(element, i, kind)).ToArray();
        }
        catch (JsonException ex)
        {
            throw new InvalidDataException($"El archivo no es un JSON válido: {ex.Message}", ex);
        }
    }

    private static string ReadJsonElement(JsonElement element, int index, FileValueKind kind)
    {
        if (kind == FileValueKind.Record)
        {
            if (element.ValueKind != JsonValueKind.Object
                || !TryGetProperty(element, IdName, out JsonElement id)
                || !TryGetProperty(element, NameName, out JsonElement name))
                throw new InvalidDataException($"El elemento {index + 1} debe tener la forma {{\"id\": 12, \"nombre\": \"Ana\"}}.");

            return $"{id.GetRawText().Trim('"')}:{name.GetString()}";
        }

        return element.ValueKind switch
        {
            JsonValueKind.String => element.GetString() ?? "",
            JsonValueKind.Number or JsonValueKind.True or JsonValueKind.False => element.GetRawText(),
            _ => throw new InvalidDataException($"El elemento {index + 1} no es un valor simple.")
        };
    }

    private static bool TryGetProperty(JsonElement element, string name, out JsonElement value)
    {
        foreach (JsonProperty property in element.EnumerateObject())
        {
            if (property.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
            {
                value = property.Value;
                return true;
            }
        }
        value = default;
        return false;
    }

    private static string[] ReadXml(string text, FileValueKind kind)
    {
        try
        {
            XElement root = XDocument.Parse(text).Root ?? throw new InvalidDataException("El XML está vacío.");
            return root.Elements().Select((element, i) => ReadXmlElement(element, i, kind)).ToArray();
        }
        catch (XmlException ex)
        {
            throw new InvalidDataException($"El archivo no es un XML válido: {ex.Message}", ex);
        }
    }

    private static string ReadXmlElement(XElement element, int index, FileValueKind kind)
    {
        if (kind != FileValueKind.Record)
            return element.Value.Trim();

        string? id = AttributeOrChild(element, IdName);
        string? name = AttributeOrChild(element, NameName);
        if (id is null || name is null)
            throw new InvalidDataException($"El elemento {index + 1} debe tener la forma <Item Id=\"12\" Nombre=\"Ana\"/>.");
        return $"{id}:{name}";
    }

    private static string? AttributeOrChild(XElement element, string name)
    {
        XAttribute? attribute = element.Attributes().FirstOrDefault(a => a.Name.LocalName.Equals(name, StringComparison.OrdinalIgnoreCase));
        if (attribute is not null)
            return attribute.Value;

        XElement? child = element.Elements().FirstOrDefault(e => e.Name.LocalName.Equals(name, StringComparison.OrdinalIgnoreCase));
        return child?.Value;
    }

    private static string WriteJson(IReadOnlyList<string> entries, FileValueKind kind)
    {
        object[] values = entries.Select(entry => ToJsonValue(entry, kind)).ToArray();
        return JsonSerializer.Serialize(values, JsonOptions);
    }

    private static object ToJsonValue(string entry, FileValueKind kind)
    {
        switch (kind)
        {
            case FileValueKind.Record:
                (string id, string name) = SplitRecord(entry);
                return new Dictionary<string, object> { ["id"] = long.Parse(id, CultureInfo.InvariantCulture), ["nombre"] = name };
            case FileValueKind.Boolean:
                return bool.Parse(entry);
            case FileValueKind.Number:
                return ToJsonNumber(entry);
            default:
                return entry;
        }
    }

    // NaN e infinito no existen en JSON y se guardan como texto. Se prefiere decimal para que 0.1
    // se escriba como 0.1 y no como 0.1000000000000000055; si no cabe en decimal, se usa double.
    private static object ToJsonNumber(string entry)
    {
        if (!double.TryParse(entry, NumberStyles.Float, CultureInfo.InvariantCulture, out double number) || !double.IsFinite(number))
            return entry;

        if (decimal.TryParse(entry, NumberStyles.Float, CultureInfo.InvariantCulture, out decimal exact))
            return exact;
        return number;
    }

    private static string WriteXml(IReadOnlyList<string> entries, FileValueKind kind)
    {
        XElement root = new(RootElement, entries.Select(entry => ToXmlElement(entry, kind)));
        return new XDocument(new XDeclaration("1.0", "utf-8", null), root).ToString();
    }

    private static XElement ToXmlElement(string entry, FileValueKind kind)
    {
        if (kind != FileValueKind.Record)
            return new XElement(ValueElement, entry);

        (string id, string name) = SplitRecord(entry);
        return new XElement(ItemElement, new XAttribute(IdName, id), new XAttribute(NameName, name));
    }

    private static string WriteCsv(IReadOnlyList<string> entries, FileValueKind kind)
    {
        if (kind != FileValueKind.Record)
            return string.Join(Environment.NewLine, entries);
        return string.Join(Environment.NewLine, entries.Select(ToCsvRecord));
    }

    private static string ToCsvRecord(string entry)
    {
        (string id, string name) = SplitRecord(entry);
        return $"{id},{name}";
    }

    private static string FromCsvRecord(string line)
    {
        int comma = line.IndexOf(',');
        return comma < 0 ? line : $"{line[..comma].Trim()}:{line[(comma + 1)..].Trim()}";
    }

    private static (string Id, string Name) SplitRecord(string entry)
    {
        int separator = entry.IndexOf(':');
        return (entry[..separator], entry[(separator + 1)..]);
    }

    private static IEnumerable<string> NonEmptyLines(string text) =>
        text.ReplaceLineEndings("\n").Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
}

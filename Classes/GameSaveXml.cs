using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace Labyr_GameSaveEditor.Classes;

internal sealed class GameSaveXml
{
    private string _declaration;

    private GameSaveXml(XDocument document, string declaration)
    {
        Document = document;
        _declaration = declaration;
    }

    public XDocument Document { get; }

    public static GameSaveXml Parse(string text)
    {
        using var stringReader = new StringReader(text);
        using var reader = XmlReader.Create(stringReader, new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null
        });
        var document = XDocument.Load(reader, LoadOptions.PreserveWhitespace);
        if (document.Root?.Name != "GameSaveData")
        {
            throw new InvalidDataException("The root element must be GameSaveData.");
        }

        var declarationEnd = text.StartsWith("<?xml", StringComparison.Ordinal)
            ? text.IndexOf("?>", StringComparison.Ordinal)
            : -1;
        var declaration = declarationEnd >= 0 ? text[..(declarationEnd + 2)] : "";
        return new GameSaveXml(document, declaration);
    }

    public string GetText() => _declaration + Document.ToString(SaveOptions.DisableFormatting);

    public string AlignDeclarationEncoding(string text, Encoding encoding)
    {
        var declaration = Document.Declaration;
        if (declaration?.Encoding is not null &&
            !string.Equals(declaration.Encoding, encoding.WebName, StringComparison.OrdinalIgnoreCase))
        {
            declaration.Encoding = encoding.WebName;
            var updated = declaration.ToString();
            text = updated + text[_declaration.Length..];
            _declaration = updated;
        }
        return text;
    }

    public static void SetElementValue(XElement element, string value)
    {
        var textNodes = element.Nodes().OfType<XText>().ToArray();
        if (textNodes.Length == 0)
        {
            element.AddFirst(new XText(value));
            return;
        }

        textNodes[0].ReplaceWith(new XText(value));
        foreach (var node in textNodes.Skip(1))
        {
            node.Remove();
        }
    }

    public static void AddListItem(XElement list, XElement item)
    {
        var existingItem = list.Elements().FirstOrDefault();
        if (existingItem?.PreviousNode is XText indentation &&
            string.IsNullOrWhiteSpace(indentation.Value) &&
            list.LastNode is XText closingWhitespace &&
            string.IsNullOrWhiteSpace(closingWhitespace.Value))
        {
            closingWhitespace.AddBeforeSelf(new XText(indentation.Value), item);
        }
        else if (!list.Nodes().Any())
        {
            var depth = list.Ancestors().Count();
            list.Add(new XText(Environment.NewLine + new string(' ', (depth + 1) * 4)),
                item, new XText(Environment.NewLine + new string(' ', depth * 4)));
        }
        else
        {
            list.Add(item);
        }
    }

    public static void RemoveListItem(XElement item)
    {
        if (item.PreviousNode is XText whitespace && string.IsNullOrWhiteSpace(whitespace.Value))
        {
            whitespace.Remove();
        }
        item.Remove();
    }
}

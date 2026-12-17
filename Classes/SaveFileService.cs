using System.Text;

namespace Labyr_GameSaveEditor.Classes;

internal sealed class SaveDocument(string path, string content, Encoding encoding)
{
    public string Path { get; } = path;
    public Encoding Encoding { get; } = encoding;
    public string SavedText { get; set; } = content;
    public string NewLine { get; } = DetectNewLine(content);

    private static string DetectNewLine(string text)
    {
        var index = text.IndexOfAny(['\r', '\n']);
        if (index < 0)
        {
            return Environment.NewLine;
        }

        return text[index] == '\r' && index + 1 < text.Length && text[index + 1] == '\n'
            ? "\r\n" : text[index].ToString();
    }
}

internal static class SaveFileService
{
    public static async Task<SaveDocument> LoadAsync(string path)
    {
        using var reader = new StreamReader(path, new UTF8Encoding(false, true), true);
        var content = await reader.ReadToEndAsync();
        return new SaveDocument(path, content, reader.CurrentEncoding);
    }

    public static async Task SaveAsync(SaveDocument document, string text)
    {
        var normalized = text.Replace("\r\n", "\n").Replace('\r', '\n')
            .Replace("\n", document.NewLine);
        await File.WriteAllTextAsync(document.Path, normalized, document.Encoding);
    }
}

using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Notatnik.Core.Models;

namespace Notatnik.Core.Storage;

/// <summary>
/// Serializuje i parsuje notatki w formacie Markdown używanym w pliku notatki.md.
/// </summary>
public static class MarkdownNoteParser
{
    private const string DateFormat = "yyyy-MM-dd HH:mm:ss";
    private const string CreatedPrefix = "**Utworzono:** ";
    private const string UpdatedPrefix = "**Zmieniono:** ";
    private const string SectionSeparator = "---";

    private static readonly Regex IdCommentRegex = new(
        @"^<!--\s*id:\s*(?<id>[^>]+?)\s*-->$",
        RegexOptions.Compiled);

    /// <summary>
    /// Kodowanie UTF-8 bez znaku BOM do zapisu i odczytu notatki.md.
    /// </summary>
    public static Encoding Utf8NoBom { get; } = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

    /// <summary>
    /// Serializuje listę notatek do formatu Markdown z użyciem końców linii LF.
    /// </summary>
    public static string Serialize(IEnumerable<Note> notes)
    {
        ArgumentNullException.ThrowIfNull(notes);

        StringBuilder builder = new();
        bool first = true;

        foreach (Note note in notes)
        {
            if (!first)
            {
                builder.Append('\n');
            }

            first = false;
            string normalizedTitle = NormalizeTitle(note.Title);
            string normalizedContent = NormalizeLineEndings(note.Content);

            builder.Append("## ").Append(normalizedTitle).Append('\n');
            builder.Append("<!-- id: ").Append(note.Id.ToString("D")).Append(" -->\n");
            builder.Append(CreatedPrefix).Append(note.CreatedAt.ToString(DateFormat, CultureInfo.InvariantCulture)).Append('\n');
            builder.Append(UpdatedPrefix).Append(note.UpdatedAt.ToString(DateFormat, CultureInfo.InvariantCulture)).Append('\n');
            builder.Append('\n');
            builder.Append(normalizedContent).Append('\n');
            builder.Append('\n');
            builder.Append(SectionSeparator).Append('\n');
        }

        return builder.ToString();
    }

    /// <summary>
    /// Parsuje zawartość pliku notatki.md; rzuca FormatException przy uszkodzonej strukturze.
    /// </summary>
    public static IReadOnlyList<Note> Parse(string markdown)
    {
        ArgumentNullException.ThrowIfNull(markdown);

        if (string.IsNullOrWhiteSpace(markdown))
        {
            return [];
        }

        string[] lines = NormalizeLineEndings(markdown).Split('\n');
        List<Note> notes = [];
        int index = SkipBlankLines(lines, 0);

        while (index < lines.Length)
        {
            Note note = ParseSection(lines, ref index);
            notes.Add(note);
            index = SkipBlankLines(lines, index);
        }

        return notes;
    }

    /// <summary>
    /// Normalizuje tytuł do pojedynczego wiersza bez wiodących i końcowych spacji.
    /// </summary>
    public static string NormalizeTitle(string title)
    {
        string normalized = NormalizeLineEndings(title ?? string.Empty).Replace('\n', ' ');
        return normalized.Trim();
    }

    /// <summary>
    /// Zamienia końce linii CRLF/CR na LF.
    /// </summary>
    public static string NormalizeLineEndings(string text)
    {
        return (text ?? string.Empty).Replace("\r\n", "\n").Replace('\r', '\n');
    }

    private static Note ParseSection(string[] lines, ref int index)
    {
        if (!TryReadHeader(lines, index, out string title, out Guid id))
        {
            throw new FormatException(
                $"Nieprawidłowy nagłówek sekcji notatki w wierszu {index + 1}.");
        }

        if (index + 3 >= lines.Length)
        {
            throw new FormatException(
                $"Niekompletne metadane notatki „{title}” w wierszu {index + 1}.");
        }

        DateTime createdAt = ParseMetadataDate(lines[index + 2], CreatedPrefix, "Utworzono", index + 3);
        DateTime updatedAt = ParseMetadataDate(lines[index + 3], UpdatedPrefix, "Zmieniono", index + 4);

        int bodyStart = index + 4;
        if (bodyStart < lines.Length && lines[bodyStart].Length == 0)
        {
            bodyStart++;
        }

        int nextSectionIndex = FindNextSectionStart(lines, bodyStart);
        string content = ExtractBodyContent(lines, bodyStart, nextSectionIndex, title);
        index = nextSectionIndex;

        return new Note(id, title, content, createdAt, updatedAt);
    }

    private static bool TryReadHeader(string[] lines, int index, out string title, out Guid id)
    {
        title = string.Empty;
        id = Guid.Empty;

        if (index + 1 >= lines.Length)
        {
            return false;
        }

        string titleLine = lines[index];
        if (!titleLine.StartsWith("## ", StringComparison.Ordinal))
        {
            return false;
        }

        title = titleLine[3..].Trim();
        if (string.IsNullOrWhiteSpace(title))
        {
            return false;
        }

        Match match = IdCommentRegex.Match(lines[index + 1]);
        if (!match.Success)
        {
            return false;
        }

        return Guid.TryParse(match.Groups["id"].Value, out id);
    }

    private static bool LooksLikeSectionHeaderAttempt(string[] lines, int index)
    {
        return index + 1 < lines.Length
            && lines[index].StartsWith("## ", StringComparison.Ordinal)
            && IdCommentRegex.IsMatch(lines[index + 1]);
    }

    private static DateTime ParseMetadataDate(string line, string prefix, string label, int lineNumber)
    {
        if (!line.StartsWith(prefix, StringComparison.Ordinal))
        {
            throw new FormatException($"Brak pola „{label}” w wierszu {lineNumber}.");
        }

        string value = line[prefix.Length..].Trim();
        if (!DateTime.TryParseExact(
                value,
                DateFormat,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime parsed))
        {
            throw new FormatException(
                $"Nieprawidłowy format daty „{label}” w wierszu {lineNumber}: „{value}”.");
        }

        return parsed;
    }

    private static int FindNextSectionStart(string[] lines, int startIndex)
    {
        for (int i = startIndex; i < lines.Length; i++)
        {
            if (LooksLikeSectionHeaderAttempt(lines, i))
            {
                if (!TryReadHeader(lines, i, out _, out _))
                {
                    throw new FormatException(
                        $"Uszkodzony nagłówek lub identyfikator GUID w wierszu {i + 1}.");
                }

                return i;
            }
        }

        return lines.Length;
    }

    private static string ExtractBodyContent(string[] lines, int startIndex, int endExclusive, string title)
    {
        int lastNonBlank = endExclusive - 1;
        while (lastNonBlank >= startIndex && lines[lastNonBlank].Length == 0)
        {
            lastNonBlank--;
        }

        if (lastNonBlank < startIndex || lines[lastNonBlank] != SectionSeparator)
        {
            throw new FormatException(
                $"Brak zamykającego separatora „---” dla notatki „{title}”.");
        }

        int contentEnd = lastNonBlank - 1;
        if (contentEnd >= startIndex && lines[contentEnd].Length == 0)
        {
            contentEnd--;
        }

        if (contentEnd < startIndex)
        {
            return string.Empty;
        }

        return string.Join('\n', lines[startIndex..(contentEnd + 1)]);
    }

    private static int SkipBlankLines(string[] lines, int startIndex)
    {
        int index = startIndex;
        while (index < lines.Length && string.IsNullOrWhiteSpace(lines[index]))
        {
            index++;
        }

        return index;
    }
}

using Notatnik.Core.Models;
using Notatnik.Core.Storage;

namespace Notatnik.Tests;

internal static class MarkdownNoteParserTests
{
    public static IEnumerable<(string Name, Action Test)> GetTests()
    {
        yield return ("T02/K1/K6: Serializacja i odczyt zachowuje polskie znaki oraz format sekcji", () =>
        {
            Guid id = Guid.Parse("11111111-2222-3333-4444-555555555555");
            DateTime created = new(2026, 12, 17, 9, 10, 11);
            DateTime updated = new(2026, 12, 17, 9, 15, 12);
            Note note = new(id, "Zażółć gęślą jaźń", "Treść z ąęćłńóśźż\nDrugi wiersz", created, updated);

            string markdown = MarkdownNoteParser.Serialize([note]);

            TestRunner.AssertTrue(markdown.Contains("## Zażółć gęślą jaźń\n", StringComparison.Ordinal), "Brak nagłówka z polskimi znakami");
            TestRunner.AssertTrue(markdown.Contains("<!-- id: 11111111-2222-3333-4444-555555555555 -->\n", StringComparison.Ordinal), "Brak komentarza GUID");
            TestRunner.AssertTrue(markdown.Contains("**Utworzono:** 2026-12-17 09:10:11\n", StringComparison.Ordinal), "Brak daty Utworzono");
            TestRunner.AssertTrue(markdown.Contains("**Zmieniono:** 2026-12-17 09:15:12\n", StringComparison.Ordinal), "Brak daty Zmieniono");

            IReadOnlyList<Note> parsed = MarkdownNoteParser.Parse(markdown);
            TestRunner.AssertEqual(1, parsed.Count, "Oczekiwano jednej notatki");
            TestRunner.AssertEqual(id, parsed[0].Id, "GUID po odczycie powinien być identyczny");
            TestRunner.AssertEqual("Zażółć gęślą jaźń", parsed[0].Title, "Tytuł po odczycie powinien być identyczny");
            TestRunner.AssertEqual("Treść z ąęćłńóśźż\nDrugi wiersz", parsed[0].Content, "Treść po odczycie powinna być identyczna");
            TestRunner.AssertEqual(created, parsed[0].CreatedAt, "Data Utworzono powinna być identyczna");
            TestRunner.AssertEqual(updated, parsed[0].UpdatedAt, "Data Zmieniono powinna być identyczna");
        });

        yield return ("T02: Treść zawierająca linie --- oraz ## nie psuje parsowania wielu sekcji", () =>
        {
            Note first = new(
                Guid.NewGuid(),
                "Notatka z formatowaniem",
                "Linia przed\n---\n## Wewnętrzny podtytuł\n---",
                new DateTime(2026, 12, 17, 10, 0, 0),
                new DateTime(2026, 12, 17, 10, 5, 0));
            Note second = new(
                Guid.NewGuid(),
                "Zakupy",
                "mleko",
                new DateTime(2026, 12, 17, 9, 0, 0),
                new DateTime(2026, 12, 17, 9, 0, 0));

            string markdown = MarkdownNoteParser.Serialize([first, second]);
            IReadOnlyList<Note> parsed = MarkdownNoteParser.Parse(markdown);

            TestRunner.AssertEqual(2, parsed.Count, "Powinny zostać wczytane dwie notatki");
            TestRunner.AssertEqual(first.Content, parsed[0].Content, "Treść z liniami --- i ## powinna być zachowana co do znaku");
            TestRunner.AssertEqual("Zakupy", parsed[1].Title, "Druga notatka powinna zostać poprawnie oddzielona");
        });

        yield return ("T02: Pusty lub biały plik zwraca pustą listę bez błędu", () =>
        {
            TestRunner.AssertEqual(0, MarkdownNoteParser.Parse(string.Empty).Count, "Pusty napis powinien dać pustą listę");
            TestRunner.AssertEqual(0, MarkdownNoteParser.Parse("   \r\n\t\n").Count, "Białe znaki powinny dać pustą listę");
        });

        yield return ("T02/K12: Uszkodzona struktura Markdown rzuca FormatException", () =>
        {
            TestRunner.AssertThrows<FormatException>(
                () => MarkdownNoteParser.Parse("Losowy uszkodzony tekst bez nagłówka"),
                "Brak nagłówka powinien zostać wykryty jako błąd");

            string badGuid = """
                ## Tytuł
                <!-- id: to-nie-jest-guid -->
                **Utworzono:** 2026-12-17 10:00:00
                **Zmieniono:** 2026-12-17 10:00:00

                Treść

                ---
                """;
            TestRunner.AssertThrows<FormatException>(
                () => MarkdownNoteParser.Parse(badGuid),
                "Nieprawidłowy GUID powinien zostać wykryty jako błąd");

            string missingSeparator = """
                ## Tytuł
                <!-- id: 11111111-2222-3333-4444-555555555555 -->
                **Utworzono:** 2026-12-17 10:00:00
                **Zmieniono:** 2026-12-17 10:00:00

                Treść bez separatora
                """;
            TestRunner.AssertThrows<FormatException>(
                () => MarkdownNoteParser.Parse(missingSeparator),
                "Brak zamykającego separatora --- powinien zostać wykryty jako błąd");
        });
    }
}

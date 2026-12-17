using Notatnik.Core.Models;
using Notatnik.Tests;

List<(string Name, Action Test)> tests =
[
    ("T01: Model Note przechowuje pola podstawowe", () =>
    {
        Guid id = Guid.NewGuid();
        DateTime created = new(2026, 12, 17, 8, 30, 0);
        DateTime updated = new(2026, 12, 17, 8, 35, 0);
        Note note = new(id, "Zakupy", "mleko", created, updated);

        TestRunner.AssertEqual(id, note.Id, "Identyfikator powinien zostać zachowany");
        TestRunner.AssertEqual("Zakupy", note.Title, "Tytuł powinien zostać zachowany");
        TestRunner.AssertEqual("mleko", note.Content, "Treść powinna zostać zachowana");
        TestRunner.AssertEqual(created, note.CreatedAt, "Data utworzenia powinna zostać zachowana");
        TestRunner.AssertEqual(updated, note.UpdatedAt, "Data zmiany powinna zostać zachowana");
    }),
    .. MarkdownNoteParserTests.GetTests(),
    .. NoteRepositoryTests.GetTests(),
    .. NoteServiceTests.GetTests()
];

return TestRunner.RunAll(tests);

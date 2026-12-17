using Notatnik.Core.Models;
using Notatnik.Core.Storage;

namespace Notatnik.Tests;

internal static class NoteRepositoryTests
{
    public static IEnumerable<(string Name, Action Test)> GetTests()
    {
        yield return ("T03/K11: Brak pliku zwraca pustą listę i nie tworzy pliku aż do zapisu", () =>
        {
            WithTempDir(dir =>
            {
                string path = Path.Combine(dir, "notatki.md");
                NoteRepository repository = new(path);

                IReadOnlyList<Note> loaded = repository.Load();
                TestRunner.AssertEqual(0, loaded.Count, "Oczekiwano pustej listy");
                TestRunner.AssertTrue(!File.Exists(path), "Load nie może tworzyć pliku notatki.md");

                Note note = new(Guid.NewGuid(), "Pierwsza", "Treść", DateTime.Now, DateTime.Now);
                repository.SaveAll([note]);

                TestRunner.AssertTrue(File.Exists(path), "Po pierwszym zapisie plik powinien powstać");
            });
        });

        yield return ("T03/K12: Uszkodzony plik zgłasza NoteStorageException i pozostaje nienaruszony", () =>
        {
            WithTempDir(dir =>
            {
                string path = Path.Combine(dir, "notatki.md");
                const string corrupted = "To nie jest poprawny plik notatek";
                File.WriteAllText(path, corrupted, MarkdownNoteParser.Utf8NoBom);

                NoteRepository repository = new(path);
                TestRunner.AssertThrows<NoteStorageException>(
                    () => repository.Load(),
                    "Uszkodzony plik powinien rzucić NoteStorageException");

                string after = File.ReadAllText(path, MarkdownNoteParser.Utf8NoBom);
                TestRunner.AssertEqual(corrupted, after, "Uszkodzony plik nie może zostać nadpisany");
            });
        });

        yield return ("T03/K13: Plik tylko do odczytu oraz plik zablokowany nie tracą poprzednich danych", () =>
        {
            WithTempDir(dir =>
            {
                string path = Path.Combine(dir, "notatki.md");
                Note initial = new(
                    Guid.NewGuid(),
                    "Zachowana",
                    "Stara treść",
                    new DateTime(2026, 12, 17, 8, 0, 0),
                    new DateTime(2026, 12, 17, 8, 0, 0));

                NoteRepository repository = new(path);
                repository.SaveAll([initial]);
                string originalContent = File.ReadAllText(path, MarkdownNoteParser.Utf8NoBom);

                // Przypadek 1: plik tylko do odczytu
                File.SetAttributes(path, File.GetAttributes(path) | FileAttributes.ReadOnly);
                try
                {
                    Note updated = new(initial.Id, "Nowa", "Nowa treść", initial.CreatedAt, DateTime.Now);
                    TestRunner.AssertThrows<NoteStorageException>(
                        () => repository.SaveAll([updated]),
                        "Zapis do pliku tylko do odczytu musi zostać zablokowany");

                    TestRunner.AssertEqual(
                        originalContent,
                        File.ReadAllText(path, MarkdownNoteParser.Utf8NoBom),
                        "Poprzednia zawartość pliku read-only musi pozostać nienaruszona");
                }
                finally
                {
                    File.SetAttributes(path, File.GetAttributes(path) & ~FileAttributes.ReadOnly);
                }

                // Przypadek 2: plik otwarty przez inny proces / strumień bez współdzielenia zapisu
                using FileStream lockStream = new(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
                Note second = new(Guid.NewGuid(), "Druga", "Treść", DateTime.Now, DateTime.Now);
                TestRunner.AssertThrows<NoteStorageException>(
                    () => repository.SaveAll([initial, second]),
                    "Zapis przy zablokowanym pliku musi rzucić NoteStorageException");

                lockStream.Dispose();
                TestRunner.AssertEqual(
                    originalContent,
                    File.ReadAllText(path, MarkdownNoteParser.Utf8NoBom),
                    "Poprzednia zawartość po blokadzie pliku musi pozostać nienaruszona");
            });
        });
    }

    internal static void WithTempDir(Action<string> action)
    {
        string tempDir = Path.Combine(Path.GetTempPath(), "notatnik-v2-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        try
        {
            action(tempDir);
        }
        finally
        {
            if (Directory.Exists(tempDir))
            {
                foreach (string file in Directory.GetFiles(tempDir, "*", SearchOption.AllDirectories))
                {
                    File.SetAttributes(file, FileAttributes.Normal);
                }

                Directory.Delete(tempDir, recursive: true);
            }
        }
    }
}

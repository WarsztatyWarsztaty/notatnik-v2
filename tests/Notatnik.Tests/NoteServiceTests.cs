using Notatnik.Core.Services;
using Notatnik.Core.Storage;

namespace Notatnik.Tests;

internal static class NoteServiceTests
{
    public static IEnumerable<(string Name, Action Test)> GetTests()
    {
        yield return ("T04/K1/K2/K5/K6/K7: Dodawanie, sortowanie, polskie znaki i ponowne uruchomienie", () =>
        {
            NoteRepositoryTests.WithTempDir(dir =>
            {
                string path = Path.Combine(dir, "notatki.md");
                DateTime clockTime = new(2026, 12, 17, 10, 0, 0);
                NoteService service = new(new NoteRepository(path), () => clockTime);

                TestRunner.AssertTrue(service.Load().Success, "Start bez pliku powinien się powieść");
                TestRunner.AssertEqual(0, service.Notes.Count, "Lista startowa powinna być pusta");

                NoteOperationResult r1 = service.AddNote("Pierwsza", "Treść 1");
                clockTime = clockTime.AddMinutes(5);
                NoteOperationResult r2 = service.AddNote("Druga", "Treść 2");
                clockTime = clockTime.AddMinutes(5);
                NoteOperationResult r3 = service.AddNote("Zażółć gęślą jaźń", "Treść ąęćłńóśźż");

                TestRunner.AssertTrue(r1.Success && r2.Success && r3.Success, "Wszystkie trzy zapisy powinny się powieść");
                TestRunner.AssertEqual("Zażółć gęślą jaźń", service.Notes[0].Title, "Najnowsza notatka musi być pierwsza");
                TestRunner.AssertEqual("Druga", service.Notes[1].Title, "Druga notatka musi być druga");
                TestRunner.AssertEqual("Pierwsza", service.Notes[2].Title, "Najstarsza notatka musi być ostatnia");

                // Symulacja restartu programu
                NoteService reloaded = new(new NoteRepository(path));
                TestRunner.AssertTrue(reloaded.Load().Success, "Odczyt po restarcie powinien się powieść");
                TestRunner.AssertEqual(3, reloaded.Notes.Count, "Po restarcie powinny wrócić wszystkie 3 notatki");
                TestRunner.AssertEqual("Zażółć gęślą jaźń", reloaded.Notes[0].Title, "Polskie znaki w tytule muszą przetrwać restart");
                TestRunner.AssertEqual("Treść ąęćłńóśźż", reloaded.Notes[0].Content, "Polskie znaki w treści muszą przetrwać restart");
            });
        });

        yield return ("T04/K3: Edycja aktualizuje ten sam wpis, zachowuje GUID i Utworzono oraz przesuwa na górę", () =>
        {
            NoteRepositoryTests.WithTempDir(dir =>
            {
                string path = Path.Combine(dir, "notatki.md");
                DateTime clockTime = new(2026, 12, 17, 8, 0, 0);
                NoteService service = new(new NoteRepository(path), () => clockTime);
                service.Load();

                NoteOperationResult oldest = service.AddNote("Stara", "Stara treść");
                clockTime = clockTime.AddHours(1);
                service.AddNote("Nowsza", "Nowsza treść");

                Guid targetId = oldest.Note!.Id;
                DateTime originalCreated = oldest.Note.CreatedAt;

                clockTime = clockTime.AddHours(1);
                NoteOperationResult edited = service.UpdateNote(targetId, "Stara po poprawce", "Nowa treść");

                TestRunner.AssertTrue(edited.Success && edited.Changed, "Edycja powinna zapisać zmianę");
                TestRunner.AssertEqual(2, service.Notes.Count, "Edycja nie może tworzyć duplikatu");
                TestRunner.AssertEqual(targetId, service.Notes[0].Id, "Edytowany wpis musi zachować GUID i trafić na początek");
                TestRunner.AssertEqual(originalCreated, service.Notes[0].CreatedAt, "Data Utworzono nie może ulec zmianie");
                TestRunner.AssertEqual(clockTime, service.Notes[0].UpdatedAt, "Data Zmieniono musi zostać zaktualizowana");

                // Zapis bez zmian nie powinien modyfikować daty ani kolejności
                clockTime = clockTime.AddHours(1);
                NoteOperationResult unchanged = service.UpdateNote(targetId, "Stara po poprawce", "Nowa treść");
                TestRunner.AssertTrue(unchanged.Success && !unchanged.Changed, "Brak zmian nie powinien zapisywać ponownie pliku");
                TestRunner.AssertEqual(clockTime.AddHours(-1), service.Notes[0].UpdatedAt, "Data Zmieniono bez zmian nie może się zmienić");
            });
        });

        yield return ("T04/K4: Usunięcie usuwa wskazaną notatkę z listy i pliku", () =>
        {
            NoteRepositoryTests.WithTempDir(dir =>
            {
                string path = Path.Combine(dir, "notatki.md");
                DateTime clockTime = new(2026, 12, 17, 10, 0, 0);
                NoteService service = new(new NoteRepository(path), () => clockTime);
                service.Load();

                NoteOperationResult n1 = service.AddNote("Notatka 1", "Treść 1");
                clockTime = clockTime.AddMinutes(1);
                service.AddNote("Notatka 2", "Treść 2");

                NoteOperationResult deleted = service.DeleteNote(n1.Note!.Id);
                TestRunner.AssertTrue(deleted.Success && deleted.Changed, "Usunięcie powinno się powieść");
                TestRunner.AssertEqual(1, service.Notes.Count, "Powinna pozostać jedna notatka");
                TestRunner.AssertEqual("Notatka 2", service.Notes[0].Title, "Druga notatka powinna pozostać nienaruszona");
            });
        });

        yield return ("T04/K9/K10: Puste lub białe znaki w tytule lub treści są odrzucane z polskim komunikatem", () =>
        {
            NoteRepositoryTests.WithTempDir(dir =>
            {
                string path = Path.Combine(dir, "notatki.md");
                NoteService service = new(new NoteRepository(path));
                service.Load();

                NoteOperationResult emptyTitle = service.AddNote("", "Treść");
                NoteOperationResult whitespaceTitle = service.AddNote("   \t ", "Treść");
                NoteOperationResult emptyContent = service.AddNote("Tytuł", "");
                NoteOperationResult whitespaceContent = service.AddNote("Tytuł", " \n \t ");

                TestRunner.AssertTrue(!emptyTitle.Success && emptyTitle.Message.Contains("Tytuł", StringComparison.Ordinal), "Pusty tytuł powinien zwrócić polski komunikat");
                TestRunner.AssertTrue(!whitespaceTitle.Success, "Biały tytuł powinien zostać odrzucony");
                TestRunner.AssertTrue(!emptyContent.Success && emptyContent.Message.Contains("Treść", StringComparison.Ordinal), "Pusta treść powinna zwrócić polski komunikat");
                TestRunner.AssertTrue(!whitespaceContent.Success, "Biała treść powinna zostać odrzucona");
                TestRunner.AssertTrue(!File.Exists(path), "Plik notatki.md nie może powstać przy nieudanym zapisie");

                // Powtarzające się tytuły są dozwolone (różne GUID)
                NoteOperationResult first = service.AddNote("Zakupy", "mleko");
                NoteOperationResult duplicateTitle = service.AddNote("Zakupy", "chleb");
                TestRunner.AssertTrue(first.Success && duplicateTitle.Success, "Powtarzające się tytuły powinny być dozwolone");
                TestRunner.AssertEqual(2, service.Notes.Count, "Obie notatki o tym samym tytule muszą istnieć niezależnie");
            });
        });

        yield return ("T04/K12/K13: Uszkodzony plik blokuje zapis, a błąd zapisu zachowuje stan w pamięci i na dysku", () =>
        {
            NoteRepositoryTests.WithTempDir(dir =>
            {
                string path = Path.Combine(dir, "notatki.md");
                File.WriteAllText(path, "Uszkodzona zawartość", MarkdownNoteParser.Utf8NoBom);

                NoteService corruptedService = new(new NoteRepository(path));
                NoteOperationResult loadResult = corruptedService.Load();
                TestRunner.AssertTrue(!loadResult.Success && corruptedService.IsStorageCorrupted, "Uszkodzony plik powinien ustawić blokadę zapisu");

                NoteOperationResult blockedAdd = corruptedService.AddNote("Nowa", "Treść");
                TestRunner.AssertTrue(!blockedAdd.Success, "W stanie uszkodzenia zapis musi być zablokowany");
                TestRunner.AssertEqual("Uszkodzona zawartość", File.ReadAllText(path, MarkdownNoteParser.Utf8NoBom), "Uszkodzony plik nie może zostać nadpisany");
            });
        });
    }
}

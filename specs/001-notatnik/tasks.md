# Zadania — 001 Notatnik

- [x] T01 Utwórz `.gitignore`, `Notatnik.sln`, projekty `Notatnik.Core`, `Notatnik.App` (WPF, bez zewnętrznych bibliotek), `Notatnik.Tests` (konsolowy runner bez zewnętrznych bibliotek) oraz model `Note.cs`.
      Gotowe, gdy: `dotnet build Notatnik.sln` kończy się bez błędów i ostrzeżeń, a `dotnet run --project tests/Notatnik.Tests` kończy się kodem `0`. Commit: `T01: Utwórz szkielet rozwiązania, projekty i model Note`.
- [x] T02 Zaimplementuj `MarkdownNoteParser.cs` (UTF-8, ścisły układ sekcji, zachowanie `---` i `## ` w treści, pusty plik, wykrywanie uszkodzeń) oraz testy `MarkdownNoteParserTests.cs`.
      Gotowe, gdy: wszystkie testy `MarkdownNoteParserTests` przechodzą dla `K1`, `K6`, `K12` (kod wyjścia `0`). Commit: `T02: Zaimplementuj parser Markdown i jego testy`.
- [x] T03 Zaimplementuj `NoteRepository.cs` (brak tworzenia pliku na pustym starcie, atomowy bezpieczny zapis, ochrona pliku uszkodzonego i tylko do odczytu) oraz testy repozytorium.
      Gotowe, gdy: testy `NoteRepository` dla `K5`, `K8`, `K11`, `K12`, `K13` przechodzą bez naruszenia pliku przy błędzie. Commit: `T03: Zaimplementuj repozytorium pliku z bezpiecznym zapisem`.
- [ ] T04 Zaimplementuj `NoteService.cs` (sortowanie po `Zmieniono`/`Utworzono`, CRUD bez duplikatów, walidacja pustych i białych znaków, brak zmian przy edycji, blokada przy uszkodzonym pliku, polskie komunikaty) oraz testy serwisu.
      Gotowe, gdy: pełny zestaw testów `Notatnik.Tests` przechodzi dla `K1`–`K13`. Commit: `T04: Zaimplementuj serwis notatek, walidację i testy`.
- [ ] T05 Zbuduj układ okna głównego `MainWindow.xaml` (lista notatek z tytułem i datą `Zmieniono`, jednowierszowe pole tytułu, wieloliniowe pole treści jako zwykły tekst, przyciski „Nowa notatka”, „Zapisz”, „Usuń”, pasek komunikatów po polsku).
      Gotowe, gdy: `dotnet build Notatnik.sln` przechodzi bez błędów i wszystkie kontrolki oraz etykiety w `MainWindow.xaml` są po polsku (`K9`). Commit: `T05: Zbuduj układ okna głównego w MainWindow.xaml`.
- [ ] T06 Połącz `App.xaml.cs` i `MainWindow.xaml.cs` z `NoteService` (start bez pliku, odświeżanie listy, potwierdzenia usunięcia i niezapisanych zmian, blokada przy uszkodzonym pliku, zachowanie tekstu przy błędzie zapisu).
      Gotowe, gdy: `dotnet build Notatnik.sln` przechodzi bez błędów, aplikacja WPF uruchamia się poprawnie, a wszystkie testy `Notatnik.Tests` przechodzą (`K1`–`K13`). Commit: `T06: Połącz okno WPF z logiką serwisu i obsługą błędów`.
- [ ] T07 Przeprowadź końcową weryfikację wszystkich kryteriów `K1`–`K13` z dowodami w `dziennik.md`, drugi przegląd w świeżym kontekście na różnicy `git diff` oraz zapisz podsumowanie błędów/luk specyfikacji w `dziennik.md`.
      Gotowe, gdy: każde kryterium `K1`–`K13` ma zapisany dowód w `dziennik.md`, przegląd w świeżym kontekście nie wykazuje otwartych luk kryteriów i w `dziennik.md` znajduje się wymagany akapit wniosków. Commit: `T07: Zapisz dowody weryfikacji kryteriów i przegląd końcowy`.

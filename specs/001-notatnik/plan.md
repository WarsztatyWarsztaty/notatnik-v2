# Plan budowy — 001 Notatnik

Wejście: `konstytucja.md`, `specs/001-notatnik/spec.md`.

## Sprawdzenie z konstytucją

1. **Lokalne narzędzie jednej osoby:** spełnia — aplikacja działa lokalnie na jednym komputerze, bez kont, logowania i współdzielenia.
2. **Dane pozostają na komputerze użytkownika:** spełnia — brak sieci, synchronizacji i usług zewnętrznych (`K8`), zapis wyłącznie do lokalnego pliku `notatki.md`.
3. **Notatki pozostają czytelne poza aplikacją:** spełnia — zwykły plik Markdown `notatki.md` w UTF-8 z czytelnymi sekcjami `## Tytuł`, metadanymi i separatorem `---`, bez znaków ucieczki wewnątrz treści (`K1`, `K5`, `K6`).
4. **Tożsamość notatki i historia podstawowych dat:** spełnia — identyfikator `Guid`, niezmienna data `Utworzono` i aktualizowana `Zmieniono`; edycja modyfikuje ten sam wpis bez duplikatów (`K3`).
5. **Dane nie są zmieniane ani usuwane po cichu:** spełnia — potwierdzenie w oknie dialogowym przed usunięciem (`K4`) i przed porzuceniem niezapisanych zmian, blokada zapisu przy uszkodzonym pliku (`K12`), bezpieczny zapis bez nadpisywania przy błędach I/O (`K13`).
6. **Komunikacja po polsku i polskie znaki:** spełnia — polskie etykiety, komunikaty stanu i błędów, pełne kodowanie UTF-8 (`K6`, `K9`).
7. **Mały zakres zależności:** spełnia — aplikacja WPF (`net10.0-windows`, `UseWPF=true`) oraz warstwa logiki i projekt testów korzystają wyłącznie ze standardowej platformy .NET bez żadnych zewnętrznych paczek NuGet.
8. **Zasada końcowa:** spełnia — żadna część specyfikacji nie zaprzecza konstytucji.

## Pliki

- `.gitignore` — ignorowanie `bin/`, `obj/`, plików użytkownika IDE oraz roboczego `notatki.md` w katalogu repozytorium.
- `Notatnik.sln` — rozwiązanie łączące `Notatnik.Core`, `Notatnik.App` i `Notatnik.Tests`.
- `src/Notatnik.Core/Notatnik.Core.csproj` — biblioteka klas .NET 10 (bez zewnętrznych zależności).
- `src/Notatnik.Core/Models/Note.cs` — model notatki (`Id`, `Title`, `Content`, `CreatedAt`, `UpdatedAt`).
- `src/Notatnik.Core/Storage/MarkdownNoteParser.cs` — parser i serializator `notatki.md` w UTF-8 (początek sekcji po parze `## <tytuł>` + `<!-- id: <GUID> -->`, zachowanie `---` i `## ` w treści, obsługa pustego pliku, wykrywanie błędów struktury dla `K12`).
- `src/Notatnik.Core/Storage/NoteRepository.cs` — odczyt i atomowy zapis `notatki.md` (brak tworzenia pliku przy pustym starcie `K11`, ochrona przed nadpisaniem uszkodzonego pliku `K12` oraz pliku zablokowanego/tylko do odczytu `K13`).
- `src/Notatnik.Core/Services/NoteService.cs` — logika operacji (sortowanie po `Zmieniono` i `Utworzono` malejąco `K2`, walidacja pustych i białych znaków `K10`, wykrywanie braku zmian przy edycji, blokada zapisu w stanie uszkodzenia pliku, polskie komunikaty).
- `src/Notatnik.App/Notatnik.App.csproj` — projekt desktopowy WPF (`net10.0-windows`, `UseWPF=true`, bez zewnętrznych paczek).
- `src/Notatnik.App/App.xaml`, `src/Notatnik.App/App.xaml.cs` — punkt startowy aplikacji WPF.
- `src/Notatnik.App/MainWindow.xaml` — układ okna głównego po polsku (lista notatek z tytułem i datą `Zmieniono`, pola tytułu i treści jako zwykłego tekstu, przyciski „Nowa notatka”, „Zapisz”, „Usuń”, pasek komunikatów).
- `src/Notatnik.App/MainWindow.xaml.cs` — obsługa zdarzeń UI, okien potwierdzeń (`K4` i niezapisane zmiany), odświeżania listy (`K7`), blokady przy uszkodzonym pliku (`K12`) oraz zachowania tekstu przy błędzie zapisu (`K13`).
- `tests/Notatnik.Tests/Notatnik.Tests.csproj` — konsolowy projekt testowy .NET 10 bez zewnętrznych bibliotek testowych.
- `tests/Notatnik.Tests/TestRunner.cs` — lekki mechanizm uruchamiania testów i asercji w czystym C#.
- `tests/Notatnik.Tests/MarkdownNoteParserTests.cs` — testy parsera i serializatora (`K1`, `K6`, `K12`, `---` i `## ` w treści).
- `tests/Notatnik.Tests/NoteServiceAndRepositoryTests.cs` — testy integracyjne repozytorium i serwisu (`K1`–`K13`).

## Kolejność

1. Szkielet rozwiązania (`Notatnik.sln`, `.gitignore`, puste projekty `Notatnik.Core`, `Notatnik.App`, `Notatnik.Tests`) oraz model `Note` (fundament `K1`, `K3`, `K8`).
2. `MarkdownNoteParser` i `MarkdownNoteParserTests` (`K1`, `K6`, `K12`).
3. `NoteRepository` z bezpiecznym zapisem i testami repozytorium (`K5`, `K8`, `K11`, `K12`, `K13`).
4. `NoteService` (CRUD, sortowanie, walidacja, polskie komunikaty) i testy serwisu (`K1`–`K4`, `K7`, `K9`, `K10`, `K12`, `K13`).
5. Układ okna `MainWindow.xaml` z polskimi etykietami (`K9`).
6. Podłączenie logiki w `MainWindow.xaml.cs` i `App.xaml.cs`, potwierdzenia, odświeżanie listy i obsługa błędów (`K1`–`K13`).
7. Weryfikacja końcowa wszystkich kryteriów `K1`–`K13` z dowodami w `dziennik.md` oraz drugi przegląd w świeżym kontekście.

## Poza planem

Synchronizacja z internetem, konta użytkowników, udostępnianie notatek, wyszukiwanie/tagowanie/filtrowanie, obserwowanie zewnętrznych zmian pliku w tle, automatyczny import `notes.json`, renderowanie sformatowanego Markdowna oraz zewnętrzne pakiety NuGet.

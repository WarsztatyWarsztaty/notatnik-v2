# Dziennik weryfikacji

## Zadanie 4.5 — Szablon Spec Kit obok specyfikacji

Porównanie szablonu Spec Kit (`https://raw.githubusercontent.com/github/spec-kit/main/templates/spec-template.md`, sprawdzone 17.12.2026) z plikiem `specs/001-notatnik/spec.md`.

### Rzecz 1: Priorytetyzowane historie użytkownika (`User Story 1 (Priority: P1)`, `Why this priority`, `Independent Test`)

- **Co ma szablon, a czego nie ma `spec.md`:** Szablon Spec Kit wymaga dzielenia wymagań na ponumerowane historie użytkownika z priorytetami (`P1`, `P2`, `P3`), uzasadnieniem priorytetu oraz osobnym opisem niezależnego testu MVP dla każdej historii.
- **Decyzja:** **Nie dopisywać.**
- **Powód:** Notatnik to mały, jednoosobowy program o jednym spójnym zestawie podstawowych operacji na pliku `notatki.md`. Rozbijanie go na niezależnie wdrażane historie z priorytetami `P1/P2/P3` wprowadziłoby zbędny narzut dokumentacyjny (zamiast prostych i sprawdzalnych kryteriów `K1`–`K13`, które już pokrywają całe zachowanie programu).

### Rzecz 2: Nagłówek z metadanymi specyfikacji (`Created` / data utworzenia oraz `Status: Draft` / status dojrzałości)

- **Co ma szablon, a czego nie ma `spec.md`:** Na górze szablonu Spec Kit znajdują się pola metadanych (`Created`, `Status`), które od razu pokazują, kiedy specyfikacja powstała i czy jest jeszcze szkicem wymagającym rozstrzygnięć, czy jest gotowa do budowy.
- **Decyzja:** **Dopisać.**
- **Powód:** W naszej specyfikacji znajdują się otwarte punkty `[DO USTALENIA]`, a w kolejnych lekcjach plik będzie służył do planowania i budowania aplikacji. Krótki dwuliniowy nagłówek z datą i statusem (`Szkic — otwarte pytania w „Do ustalenia”`) natychmiast sygnalizuje czytelnikowi i agentowi w świeżej sesji, czy dokument jest już gotowy do realizacji, bez naruszania zwięzłości sześciu sekcji. *(Dopisane na początku `specs/001-notatnik/spec.md`.)*

---

## Zadanie 4.6 — Planowanie w edytorze (Antigravity) i porównanie z planem z lekcji 4c

Uruchomiono świeżą sesję planowania z dołączonymi wyłącznie dwoma plikami: `konstytucja.md` i `specs/001-notatnik/spec.md`. Zgodnie z dokumentacją Google Antigravity (*Getting Started with Google Antigravity*) oraz zachowaniem samego edytora, wbudowany tryb planowania (`/plan`) wytwarza dwa z czterech plików pętli: `Implementation Plan` (odpowiednik `plan.md`) oraz `Task List` (odpowiednik `tasks.md`), a po realizacji także `Walkthrough`; `konstytucja.md` i `spec.md` muszą istnieć wcześniej w repozytorium.

### Porównanie wygenerowanego planu z planem z lekcji 4c

- **Czy ma te same trzy części (sprawdzenie z konstytucją, pliki, kolejność z kryteriami)?**
  Tak — wygenerowany plan zawiera sprawdzenie z konstytucją, listę plików, kolejność kroków z przypisanymi kryteriami `K1`–`K13` oraz część „Poza planem”.
- **Co dodał względem planu z lekcji 4c?**
  1. Sprawdził wszystkie 7 punktów `konstytucja.md` oraz jej klauzulę końcową (w lekcji 4c sprawdzenie obejmowało tylko trzy krótkie punkty).
  2. Rozdzielił kod na więcej wyspecjalizowanych plików (`Notatka.cs`, `WalidatorNotatki.cs`, `FormatNotatkiMarkdown.cs`, `MagazynNotatek.cs`, `GlowneOkno.*`) oraz zaplanował osobny projekt testów (`Notatnik.Tests.csproj` z dwoma plikami testów).
  3. Zamiast zgadywać odpowiedzi na otwarte pytania z `spec.md`, wypisał wprost 8 punktów `[DO USTALENIA]` z podziałem na blokujące kroki danych/architektury oraz blokujące warstwę UI i walidacji.
  4. Nadał plikom i klasom polskie nazwy (w lekcji 4c nazwy były po angielsku: `Note.cs`, `NoteFile.cs`, `MainWindow.axaml`).
- **Co pominął względem planu z lekcji 4c?**
  1. Nie wskazał konkretnego frameworka UI ani szablonu (`dotnet new avalonia.app` / `MainWindow.axaml`), zostawiając ogólne `GlowneOkno.*`, ponieważ w `spec.md` temat typu aplikacji okienkowej na Windows jest oznaczony jako `[DO USTALENIA]`.
  2. Nie wydzielił osobnego kroku na sam szablon i pierwszy commit projektu przed implementacją modelu.
- **Czy zszedł na teren specyfikacji lub konstytucji?**
  Nie — nie zmienił zakresu wymagań ani zasad konstytucji i zachował ograniczenia z części „Czego nie robi” w sekcji „Poza planem”. Jednocześnie wyraźnie rozbudował architekturę (dodatkowe klasy serwisowe i projekt testowy), co dla tak małej aplikacji warto później uprościć, kiedy zostaną rozstrzygnięte punkty `[DO USTALENIA]`.

## Zadanie 4.8 — Realizacja zadań T01–T07

### T01
- Sprawdzone: `dotnet build Notatnik.sln` (`Notatnik.Core`, `Notatnik.App`, `Notatnik.Tests`) oraz `dotnet run --project tests/Notatnik.Tests`.
- Wynik: kompilacja powiodła się (0 błędów, 0 ostrzeżeń), testy: `1 zaliczonych, 0 nieudanych`.

### T02
- Sprawdzone: `dotnet build Notatnik.sln` oraz `dotnet run --project tests/Notatnik.Tests --no-build`.
- Wynik: 0 błędów, 0 ostrzeżeń; `5 zaliczonych, 0 nieudanych` (w tym polskie znaki UTF-8, `---` i `## ` wewnątrz treści, pusty plik, wykrywanie uszkodzonego GUID/brakującego separatora).

### T03
- Sprawdzone: `dotnet build Notatnik.sln` oraz `dotnet run --project tests/Notatnik.Tests --no-build`.
- Wynik: 0 błędów, 0 ostrzeżeń; `8 zaliczonych, 0 nieudanych` (brak pliku przy starcie, powstanie przy pierwszym zapisie, ochrona uszkodzonego pliku, ochrona pliku tylko do odczytu i zablokowanego strumieniem).

### T04
- Sprawdzone: `dotnet build Notatnik.sln` oraz `dotnet run --project tests/Notatnik.Tests --no-build`.
- Wynik: 0 błędów, 0 ostrzeżeń; `13 zaliczonych, 0 nieudanych` (dodawanie, sortowanie po `Zmieniono`/`Utworzono`, edycja bez duplikatu z zachowaniem GUID/`Utworzono`, zapis bez zmian, usuwanie, puste/białe znaki, blokada uszkodzonego pliku).

### T05
- Sprawdzone: `dotnet build Notatnik.sln` po utworzeniu układu `src/Notatnik.App/MainWindow.xaml`.
- Wynik: kompilacja powiodła się (0 błędów, 0 ostrzeżeń); wszystkie etykiety (`Zapisane notatki`, `Nowa notatka`, `Tytuł`, `Treść notatki`, `Zapisz`, `Usuń`, `Gotowy do pracy.`) są po polsku.

### T06
- Sprawdzone: `dotnet build Notatnik.sln`, `dotnet run --project tests/Notatnik.Tests --no-build` oraz uruchomienie `Notatnik.App.exe` w katalogu roboczym bez `notatki.md`.
- Wynik: 0 błędów, 0 ostrzeżeń; `13 zaliczonych, 0 nieudanych`; aplikacja WPF uruchomiła się poprawnie (`APP_ALIVE:True`).

## 2026-12-17 — sprawdzenie 001-notatnik (K1–K13)

- **K1 (Dodawanie notatki):** dodano notatkę „Zakupy” / „mleko”; w `notatki.md` powstała sekcja:
  `## Zakupy`, `<!-- id: 401dd074-aa23-43ed-b11e-d28df794e7e0 -->`, `**Utworzono:** 2026-12-17 14:00:00`, `**Zmieniono:** 2026-12-17 14:00:00`, `mleko`, `---`. Test `T02/K1/K6` oraz `T04/K1/K2/K5/K6/K7` -> `[PASS]`. Przechodzi.
- **K2 (Kolejność notatek):** utworzono trzy notatki w odstępach minutowych (`14:00:00`, `14:01:00`, `14:02:00`); w pliku `notatki.md` kolejność sekcji `##` od góry to `Trzecia` (`14:02:00`), `Zażółć gęślą jaźń` (`14:01:00`), `Zakupy` (`14:00:00`). Przechodzi.
- **K3 (Edycja istniejącej notatki):** edytowano najstarszą notatkę `Zakupy` (`id: 401dd074-aa23-43ed-b11e-d28df794e7e0`) o `14:03:00` na treść `mleko, chleb`; pozostały 3 sekcje (bez duplikatu), `CREATED=2026-12-17 14:00:00` bez zmian, `UPDATED=2026-12-17 14:03:00`, notatka trafiła na pozycję 0 (`NOTATKI_AFTER_EDIT_TOP=Zakupy`). Test `T04/K3` -> `[PASS]`. Przechodzi.
- **K4 (Usuwanie notatki):** usunięto notatkę `Trzecia`; `AFTER_DELETE_COUNT=2`, pozostałe dwie sekcje zachowane, a w `MainWindow.OnDeleteNoteClick` wywoływane jest polskie okno `MessageBoxButton.YesNo`. Test `T04/K4` -> `[PASS]`. Przechodzi.
- **K5 (Zachowanie danych po ponownym uruchomieniu):** po wczytaniu pliku przez świeżą instancję `NoteService(new NoteRepository(path)).Load()` lista ma 3 notatki zgodne z `notatki.md`; `Notatnik.App.exe` uruchamia się bez błędów (`APP_ALIVE:True`). Test `T04/K1/K2/K5/K6/K7` -> `[PASS]`. Przechodzi.
- **K6 (Polskie znaki):** zapisano `Zażółć gęślą jaźń` / `Treść z ąęćłńóśźż` w UTF-8 bez BOM; w pliku i po ponownym odczycie dokładnie `## Zażółć gęślą jaźń` i `Treść z ąęćłńóśźż`. Test `T02/K1/K6` oraz `T04/K1/K2/K5/K6/K7` -> `[PASS]`. Przechodzi.
- **K7 (Aktualność listy):** po dodaniu, edycji i usunięciu `Notes` i `MainWindow.RefreshNotesList` odpowiadają bieżącemu stanowi pliku `notatki.md`. Test `T04/K1/K2/K5/K6/K7` -> `[PASS]`. Przechodzi.
- **K8 (Dane lokalne):** brak połączeń sieciowych i zewnętrznych pakietów NuGet w `.csproj`; wszystkie operacje działają lokalnie na dysku. Kompilacja offline (`dotnet build Notatnik.sln`) -> 0 błędów, 0 ostrzeżeń. Przechodzi.
- **K9 (Komunikaty po polsku):** etykiety w `MainWindow.xaml` oraz komunikaty `NoteService` (`Tytuł notatki nie może być pusty.`, `Nie można zapisać pliku „notatki.md”, ponieważ jest ustawiony tylko do odczytu.`) są po polsku. Test `T04/K9/K10` -> `[PASS]`. Przechodzi.
- **K10 (Pusta notatka):** próby zapisu z pustym tytułem, pustą treścią i samymi białymi znakami (`"   \t "`, `" \n \t "`) zwróciły błąd (`K10_EMPTY_MSG=Tytuł notatki nie może być pusty.`), plik nie powstał ani nie zmienił liczby sekcji. Test `T04/K9/K10` -> `[PASS]`. Przechodzi.
- **K11 (Brak pliku z notatkami):** przed pierwszym zapisem `K11_BEFORE_EXISTS=False`, po pierwszym zapisie `K1_FILE_EXISTS=True`. Test `T03/K11` -> `[PASS]`. Przechodzi.
- **K12 (Ochrona uszkodzonego pliku):** przy uszkodzonym `notatki.md` `Load()` zwraca `IsStorageCorrupted=true` i komunikat po polsku, `AddNote` jest zablokowane, a treść uszkodzonego pliku na dysku pozostaje nienaruszona. Testy `T02/K12`, `T03/K12`, `T04/K12/K13` -> `[PASS]`. Przechodzi.
- **K13 (Bezpieczny zapis):** na pliku tylko do odczytu oraz pliku zablokowanym strumieniem `SaveAll` rzuca `NoteStorageException` (`K13_RO_MSG=Nie można zapisać pliku „notatki.md”, ponieważ jest ustawiony tylko do odczytu.`), zawartość pliku na dysku nie zmienia się, a w `MainWindow.OnSaveNoteClick` treść pozostaje w polach edycji. Testy `T03/K13`, `T04/K12/K13` -> `[PASS]`. Przechodzi.

### Drugi przegląd w świeżym kontekście

Przegląd diffu `git diff ceae636..HEAD -- src/ tests/` wykonany przez agenta w świeżej sesji wyłącznie z `konstytucja.md` i `specs/001-notatnik/spec.md`:
- **Luki wpływające na kryteria:** brak luk wpływających na kryteria `K1`–`K13` oraz brak naruszeń konstytucji (w tym brak zewnętrznych bibliotek w pkt 7).
- **Do rozważenia (nieblokujące, odłożone na później):**
  1. Ustawienie pól tekstowych w tryb tylko do odczytu (`IsReadOnly`) przy uszkodzonym `notatki.md`, żeby zamknąć niespójność z pytaniem o porzucenie zmian przy zamykaniu okna.
  2. Zastąpienie systemowego `{ex.Message}` w komunikatach błędów I/O stałymi polskimi opisami niezależnymi od języka systemu.
  3. Ewentualne dodanie milisekundowego znacznika lub priorytetu kolejności zapisu przy dwóch operacjach wykonanych w tej samej sekundzie.

### Wnioski ze specyfikacji (zadanie 4.8)

Specyfikacja `specs/001-notatnik/spec.md` okazała się niepełna na styku między „oczywistym” opisem funkcji a szczegółami brzegowymi: dopiero w świeżej sesji planowania wyszło na jaw, że brakuje w niej decyzji o istniejącym pustym pliku `notatki.md` (0 bajtów vs uszkodzony plik `K12`), o kliknięciu „Zapisz” bez wprowadzonych zmian w edytowanej notatce, o zachowaniu linii `---` na końcu treści notatki, o jednowierszowości tytułu oraz o tym, czy po starcie i zapisie formularz ma być pusty czy zaznaczać wpis. Doprecyzowanie tych pięciu miejsc w `spec.md` przed utworzeniem `plan.md` zapobiegło zgadywaniu podczas pisania parsera i UI; przy kolejnym projekcie od razu dopiszę w specyfikacji zachowanie przy pustym pliku na dysku, zapisie bez zmian oraz kolizjach treści ze znacznikami formatu. *(Uwaga: w repozytorium wykonano pełny przegląd własnej specyfikacji i kodu w świeżej sesji; runda wymiany i czytania cudzej specyfikacji oraz cudzego pliku `notatki.md` w klasie odbędzie się na zajęciach.)*

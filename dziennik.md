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

# Notatnik v2

Nowa wersja projektu Notatnika. Pracę zaczynamy od dokumentacji i zapisania najważniejszych decyzji, zanim powstanie kod aplikacji.

## Cel projektu

Notatnik służy jednej osobie do zapisywania i porządkowania własnych notatek na jednym komputerze. Dane mają pozostać lokalne i możliwe do odczytania również poza aplikacją.

## Cztery rodzaje zdań o projekcie

### 1. Plik reguł (`AGENTS.md`)

- Metoda nie może być dłuższa niż dwadzieścia linii.
- Nie zmieniaj plików, o które nie było prośby.
- Wszystkie pliki w UTF-8.

### 2. Specyfikacja

- Kiedy tytuł notatki jest pusty, przycisk zapisu jest nieaktywny.
- Notatki sortujemy od najnowszej.
- Program uruchamia się w mniej niż dwie sekundy.

### 3. Konstytucja projektu

- Program nie wymaga połączenia z internetem.
- Program jest dla jednej osoby na jednym komputerze.
- Dane nigdy nie opuszczają komputera użytkownika.
- Komunikaty o błędach są po polsku.

### 4. Zapis decyzji (ADR)

- Wybraliśmy Markdown zamiast JSON, bo plik ma być czytelny w edytorze.
- Zrezygnowaliśmy z wyszukiwania w tej wersji, bo wydłużyłoby tydzień o drugi.

## Wyjaśnienie zdań dwuznacznych

**„Program nie wymaga połączenia z internetem”.**

To zdanie należy do konstytucji, jeśli jest niezmienną zasadą całego projektu i każda funkcja ma działać bez internetu. Jeśli brak internetu dotyczy tylko konkretnej funkcji, należy opisać go w specyfikacji tej funkcji.

**„Wszystkie pliki w UTF-8”.**

To zdanie należy do pliku reguł, jeśli opisuje techniczną konwencję dotyczącą wszystkich plików projektu. Jeśli dotyczy wyłącznie danych zapisywanych przez konkretną funkcję, powinno znaleźć się w jej specyfikacji.

## Zasada zaczerpnięta z GitHub Spec Kit

W konstytucji Spec Kit zapisano, że jej zasady są wiążące, a konflikt ze specyfikacją, planem lub zadaniami należy rozwiązać przez zmianę tych dokumentów, a nie przez osłabianie zasady. W naszym projekcie przyjmujemy tę samą regułę: konstytucja ma pierwszeństwo przed specyfikacjami i planami.

Źródło: https://github.com/github/spec-kit/blob/main/.specify/memory/constitution.md

Data odczytania źródła: 2026-12-03.

**Dlaczego nie stosujemy całego mechanizmu Spec Kit?**

Notatnik jest małym, jednoosobowym projektem. Pełny proces Spec Kit, z rozbudowanym podziałem na specyfikacje, plany, zadania i kontrole zgodności, byłby nieproporcjonalny do skali tego programu. Na tym etapie wystarczą krótkie zasady projektu i zapisy najważniejszych decyzji.

## Kryteria akceptacji — pięć zdań z zadania 4.3

**1. Program obsługuje polskie znaki.**

Kiedy użytkownik zapisze notatkę zawierającą polskie znaki, na przykład „Zażółć gęślą jaźń”, to znaki zostaną poprawnie zapisane w pliku `notatki.md` i wyświetlone w programie.

Sprawdzenie: zapisać notatkę z polskimi znakami, zamknąć program, uruchomić go ponownie i sprawdzić tytuł oraz treść w aplikacji i w pliku `notatki.md`.

*Decyzja:* nie wymaga dodatkowej decyzji poza regułą języka z `konstytucja.md` (pkt 6) oraz formatem tekstowym z decyzji 0001.

**2. Lista notatek jest zawsze aktualna.**

Kiedy użytkownik doda, edytuje lub usunie notatkę w programie, to lista będzie przedstawiała aktualny stan zapisanych danych.

Sprawdzenie: wykonać kolejno dodanie, edycję i usunięcie notatki. Po każdej operacji porównać listę z zawartością pliku `notatki.md`.

*Wymagana decyzja (przeniesiona do „Do ustalenia” w `specs/001-notatnik/spec.md`):* czy „zawsze aktualna” dotyczy wyłącznie operacji wykonanych w aplikacji, czy program ma także wykrywać i odświeżać zmiany wprowadzone ręcznie w pliku `notatki.md` podczas działania programu.

**3. Zapis jest bezpieczny.**

Kiedy zapis notatki nie będzie możliwy, to program poinformuje użytkownika o błędzie po polsku, a wcześniej zapisane dane pozostaną zachowane.

Sprawdzenie: zablokować możliwość zapisu do pliku `notatki.md`, spróbować zapisać nową notatkę i sprawdzić, czy pojawił się komunikat o błędzie oraz czy poprzednia zawartość pliku pozostała niezmieniona.

*Wymagana decyzja (przeniesiona do „Do ustalenia” w `specs/001-notatnik/spec.md`):* co dokładnie obejmuje „bezpieczny zapis” (blokada pliku, tryb tylko do odczytu, uszkodzony plik na dysku) oraz czy niezapisana treść w polach formularza ma zostać zachowana po błędzie zapisu.

**4. Pusta notatka nie jest zapisywana.**

Kiedy użytkownik spróbuje zapisać notatkę z pustym tytułem lub pustą treścią, to program nie zapisze takiej notatki.

Sprawdzenie: spróbować zapisać notatkę bez tytułu, a następnie bez treści, i sprawdzić, czy liczba zapisanych notatek się nie zmieniła.

*Wymagana decyzja (przeniesiona do „Do ustalenia” w `specs/001-notatnik/spec.md`):* czy pusta notatka dotyczy pustego tytułu, pustej treści lub obu naraz, czy same białe znaki traktować jako puste oraz czy przycisk zapisu ma być nieaktywny, czy aktywny z komunikatem błędu.

**5. Program działa po ponownym uruchomieniu.**

Kiedy użytkownik zamknie program i uruchomi go ponownie, to wcześniej zapisane notatki nadal będą dostępne.

Sprawdzenie: zapisać kilka notatek, zamknąć program, uruchomić go ponownie i porównać listę z zawartością pliku `notatki.md`.

*Wymagana decyzja (przeniesiona do „Do ustalenia” w `specs/001-notatnik/spec.md`):* gdzie dokładnie ma leżeć plik `notatki.md` oraz jak program ma zachować się przy starcie, gdy pliku jeszcze nie ma albo gdy jest uszkodzony.

## Rozsortowanie promptu z pokazu (`Fiszki`, lekcja 2a)

Prompt z pokazu w lekcji 2a (*Na żywo: agent buduje aplikację*) rozdzielony na cztery dokumenty:

### Konstytucja (`konstytucja.md` — co jest zawsze prawdą)

- `No external NuGet packages unless you decide one is truly necessary. If you add one, record why in DECISIONS.md.` — stała zasada ograniczania zależności zewnętrznych.
- `All UI text is in Polish, with correct diacritics (ą ć ę ł ń ó ś ź ż), wherever Polish spelling requires them.` — stała zasada języka interfejsu i polskich znaków.
- `In the Polish UI a deck is called "zestaw" (plural "zestawy") — do not use the word "talia".` — stała zasada słownictwa interfejsu.
- `Do not ask questions. When something is unspecified, decide yourself and record the decision in DECISIONS.md in the project directory — one line per decision, each naming the alternative you rejected.` — ogólna reguła pracy w prompcie (zastępująca pytania w specyfikacji).

### Specyfikacja (`spec.md` — co ma powstać i po czym poznać)

- `Build a desktop flashcard application called "Fiszki" for learning vocabulary.` — cel aplikacji.
- `1. The user can create decks (for example "Angielski — unit 3") and delete them.` — funkcja zestawów.
- `2. Inside a deck the user can add, edit and delete cards. A card has a front (question) and a back (answer).` — funkcja fiszek.
- `3. Review mode: the app shows the front of a card and a text box where the user types the answer. Next to it is a "Sprawdź" button, which is disabled until the user has typed something. After "Sprawdź" the app shows the correct back and says whether the typed answer matched... Then the user marks the card "Umiem" or "Nie umiem". Cards marked "Nie umiem" must come back sooner than cards marked "Umiem".` — funkcja nauki i powtórek (z nieokreśloną surowością porównania i odstępem czasu).
- `4. Everything persists between runs of the application. Storage format and location — you decide.` — wymaganie trwałości danych (z otwartą luką).
- `5. The list of decks shows, for each deck, how many cards are due for review today.` — licznik powtórek na dziś.
- `6. On first run the app must not start empty: create three example decks, each pre-filled with a few sample cards... Seed them only when no saved data exists yet.` — dane startowe przy pierwszym uruchomieniu.
- `7. The app has an "Instrukcja" button. It shows, in Polish, a short guide: how to use the app and how the review scheduling logic works...` — wbudowana instrukcja.
- `The task is done when dotnet build finishes with no errors and dotnet run starts the application. Verify this yourself before you finish; you may close the window afterwards.` — kryterium sprawdzenia zakończenia.

### Plan (`plan.md` — jak to zbudować)

- `Stack — fixed, do not change it: C# on .NET 8, WPF, Windows.` — technologia i platforma wykonania.
- `Create the project in the current directory (it is already created and empty). The project name is Fiszki.` — nazwa projektu i miejsce utworzenia.
- `DECISIONS.md in the project directory` oraz `At the end, write README.md in Polish: how to run the application, and what you did not manage to do.` — nazwy plików technicznych/dokumentacyjnych w projekcie.
- *(Brak pozostałych elementów planu: podziału na pliki kodu i klasy, kolejności budowy, formatu zapisu danych ani konkretnego algorytmu powtórek.)*

### Zadania (`tasks.md` — małe kroki z warunkiem „gotowe, gdy”)

- *(Brak — prompt nie dzieli pracy na małe zadania ani pojedyncze commity z osobnymi warunkami ukończenia.)*

### Brakujący plik i jego koszt

Prompt z pokazu nie miał wcale pliku **zadań (`tasks.md`)** (a z **planu (`plan.md`)** zawierał tylko stos `.NET 8 / WPF` i nazwę projektu bez architektury i formatu danych), przez co każdy z trzech agentów budował całą aplikację jednym przebiegiem i sam rozstrzygał format zapisu, algorytm powtórek oraz surowość porównywania odpowiedzi — co w plikach `DECISIONS.md` trzech agentów (opisanych w lekcji 2a; same pliki z pokazu na sali nie znajdują się w tym repozytorium) kosztowało trzy rozbieżne projekty zamiast jednej ustalonej z góry architektury budowanej w małych, weryfikowalnych krokach.

## Przegląd specyfikacji w świeżej sesji (zadanie 4.3)

Przegląd pierwszej wersji `specs/001-notatnik/spec.md` wykonał agent w świeżej sesji, czytając wyłącznie `konstytucja.md` i `specs/001-notatnik/spec.md`.

- **Pliki, które utworzyłby przeglądający do budowy w .NET:** `Notatnik.sln`, `src/Notatnik/Notatnik.csproj`, `Program.cs` / `App.xaml(.cs)`, `Models/Note.cs`, `Storage/MarkdownNoteCodec.cs`, `Storage/FileNoteRepository.cs`, `Services/NoteService.cs`, `UI/MainForm.cs` (lub `MainWindow.xaml(.cs)`) oraz projekt testów `tests/Notatnik.Tests/`.
- **Wycieki wykryte w pierwszej wersji:** brak nazw plików kodu źródłowego, klas czy bibliotek; jako drobne wycieki projektowe wskazano odwołanie do zewnętrznej „decyzji 0001” bez pokazania formatu na miejscu, nazwę starego pliku `notes.json` oraz założenie formularza okienkowego („przycisk zapisu”, „pola edycji na ekranie”) w sekcji `Do ustalenia`.
- **Pytania bez odpowiedzi wykryte w przeglądzie:** brak dokładnego formatu `notatki.md` w samej specyfikacji, brak kryterium sortowania (`Utworzono` vs `Zmieniono`), brak decyzji co do potwierdzania usunięcia i ochrony niezapisanych zmian, brak reguł dla białych znaków/edycji do pustego stanu, brak zasad obsługi `---` i `## ` w treści notatki, brak definicji uszkodzonego pliku oraz brak wskazania typu aplikacji i lokalizacji pliku.
- **Poprawki po przeglądzie:** do `specs/001-notatnik/spec.md` dopisano bezpośrednio format sekcji `notatki.md`, usunięto wyciekujące szczegóły UI z sekcji `Do ustalenia`, doprecyzowano kryteria `K1`–`K13` (w tym zachowanie niezapisanego tekstu w `K13` i polskie etykiety w `K9`) oraz zebrano wszystkie otwarte decyzje jako punkty `[DO USTALENIA]`.

## Narzędzia SDD i poziomy wg Böckeler (zadania 4.4–4.7)

### Zadanie 4.4 — Cztery pliki w dwóch narzędziach oraz trzy poziomy SDD

**Cztery pliki pętli i ich odpowiedniki w dwóch narzędziach (Spec Kit oraz Kiro):**

| Rola w pętli (nasz projekt) | Spec Kit | Kiro |
| --- | --- | --- |
| `konstytucja.md` | `/speckit.constitution` → `constitution.md` | pliki sterujące: `product.md`, `tech.md`, `structure.md` |
| `spec.md` | `/speckit.specify` → `spec.md` | `requirements.md` (zapis EARS) |
| `plan.md` | `/speckit.plan` → `plan.md` | `design.md` |
| `tasks.md` | `/speckit.tasks` → `tasks.md` | `tasks.md` (z przyciskiem `Start task`) |
| kod i sprawdzenie | `/speckit.implement`, `/speckit.analyze` | odhaczanie i uruchamianie zadań w edytorze |

**Trzy poziomy SDD według Birgitty Böckeler:**

1. **Spec-first:** przemyślana specyfikacja powstaje przed kodem i służy do zbudowania bieżącego zadania z pomocą AI.
2. **Spec-anchored:** specyfikacja jest utrzymywana również po zakończeniu zadania jako źródło prawdy przy dalszym rozwoju i utrzymaniu funkcji.
3. **Spec-as-source:** specyfikacja jest głównym plikiem źródłowym projektu — człowiek edytuje wyłącznie ją, a kod generuje się z niej automatycznie bez ręcznych poprawek.

**Poziom naszego projektu:** `notatnik-v2` znajduje się na poziomie **spec-first**, ponieważ tworzymy konstytucję, ADR i `specs/001-notatnik/spec.md` przed rozpoczęciem kodowania w celu zlecenia budowy, bez wdrożonego jeszcze cyklu stałej aktualizacji specyfikacji przy kolejnych zmianach po wydaniu.

### Zadania 4.5 i 4.6 — Zapis w `dziennik.md`

- Porównanie `specs/001-notatnik/spec.md` z szablonem Spec Kit oraz dwie decyzje (zadanie 4.5) znajdują się w [`dziennik.md`](dziennik.md).
- Porównanie planu wygenerowanego w trybie planowania edytora z planem z lekcji 4c (zadanie 4.6) znajduje się w [`dziennik.md`](dziennik.md).

### Zadanie 4.7 — Przejście z `spec-first` na `spec-anchored`

Na podstawie sekcji *Definition* artykułu Birgitty Böckeler (*Understanding Spec-Driven-Development: Kiro, spec-kit, and Tessl*, 15.10.2025):

Aby `notatnik-v2` stał się projektem **spec-anchored**, a nie tylko **spec-first**, każda kolejna zmiana funkcji po zbudowaniu aplikacji musiałaby najpierw aktualizować `specs/001-notatnik/spec.md` i powiązane kryteria akceptacji, tak aby żywa specyfikacja pozostawała aktualnym źródłem utrzymania zamiast jednorazowego dokumentu sprzed pierwszego kodowania.

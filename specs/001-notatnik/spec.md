# 001 — Notatnik: zapis, edycja i przegląd notatek

**Utworzono:** 2026-12-10
**Status:** Szkic (otwarte pytania w sekcji „Do ustalenia”)

## Cel

Celem programu jest umożliwienie jednej osobie zapisywania, przeglądania, edytowania i usuwania własnych notatek na jednym komputerze. Notatki mają być zachowane po zamknięciu programu i możliwe do odczytania również poza nim, w zwykłym edytorze tekstu.

## Dla kogo

Program jest przeznaczony dla jednej osoby, która chce przechowywać swoje notatki lokalnie, bez zakładania konta i korzystania z usług internetowych. Użytkownik może zapisywać notatki w języku polskim, wracać do nich, poprawiać je i usuwać, gdy już ich nie potrzebuje.

## Co robi

1. Umożliwia utworzenie nowej notatki zawierającej tytuł i treść.
2. Wyświetla listę zapisanych notatek.
3. Umożliwia wybranie zapisanej notatki i wyświetlenie jej treści jako zwykłego tekstu.
4. Umożliwia edycję istniejącej notatki (zmianę tytułu lub treści).
5. Umożliwia usunięcie wybranej notatki na wyraźne polecenie użytkownika.
6. Zachowuje dla każdej notatki jej identyfikator (GUID), datę utworzenia i datę ostatniej modyfikacji.
7. Przechowuje wszystkie notatki w jednym pliku `notatki.md` w kodowaniu UTF-8, układając je od najnowszej do najstarszej. Każda notatka ma w pliku postać osobnej sekcji:

```markdown
## Tytuł notatki
<!-- id: identyfikator-GUID -->
**Utworzono:** RRRR-MM-DD GG:MM:SS
**Zmieniono:** RRRR-MM-DD GG:MM:SS

Treść notatki.

---
```

8. Po ponownym uruchomieniu odczytuje wcześniej zapisane notatki z pliku `notatki.md`.
9. Obsługuje polskie znaki w tytułach, treściach notatek oraz we wszystkich etykietach i komunikatach programu.
10. Informuje użytkownika po polsku o błędach i stanie wykonywanych operacji.

## Czego nie robi

- Nie synchronizuje notatek z internetem ani z innymi urządzeniami.
- Nie udostępnia notatek innym użytkownikom.
- Nie wymaga zakładania konta ani logowania.
- Nie wysyła tytułów ani treści notatek do zewnętrznych usług.
- Nie wprowadza wyszukiwania, tagowania ani filtrowania notatek w tej wersji.
- Nie zmienia ani nie usuwa zapisanych danych bez wyraźnego działania użytkownika.
- Nie importuje automatycznie danych ze starego formatu JSON (`notes.json`).

## Kryteria akceptacji

**K1. Dodawanie notatki**

Kiedy użytkownik utworzy notatkę z tytułem „Zakupy” i treścią „mleko”, to nowa notatka zostanie zapisana w pliku `notatki.md` jako sekcja z nagłówkiem `## Zakupy`, komentarzem `<!-- id: ... -->`, polami `**Utworzono:**` i `**Zmieniono:**`, treścią `mleko` oraz separatorem `---`, i pojawi się na liście. Sprawdzenie: utworzyć notatkę, sprawdzić jej obecność na liście i otworzyć `notatki.md` w edytorze tekstu.

**K2. Kolejność notatek**

Kiedy użytkownik zapisze co najmniej trzy notatki w różnym czasie, to lista i zawartość pliku `notatki.md` będą przedstawiały je od najnowszej do najstarszej. Sprawdzenie: utworzyć co najmniej trzy notatki w różnym czasie i porównać kolejność na liście oraz kolejność sekcji `##` w pliku.

**K3. Edycja istniejącej notatki**

Kiedy użytkownik zmieni tytuł lub treść zapisanej notatki i zapisze zmianę, to zmiany zostaną zapisane w tym samym wpisie w `notatki.md`, bez tworzenia duplikatu. Identyfikator GUID i data `Utworzono` pozostaną bez zmian, a data `Zmieniono` zostanie zaktualizowana. Sprawdzenie: edytować notatkę, a następnie porównać w `notatki.md` jej identyfikator, obie daty oraz liczbę sekcji `##` przed zmianą i po niej.

**K4. Usuwanie notatki**

Kiedy użytkownik wyraźnie poleci usunąć wybraną notatkę, to wskazana notatka zostanie usunięta z listy i z pliku `notatki.md`, a pozostałe wpisy zostaną zachowane. Sprawdzenie: usunąć jedną z kilku notatek i sprawdzić listę oraz zawartość pliku.

**K5. Zachowanie danych po ponownym uruchomieniu**

Kiedy użytkownik zamknie program i uruchomi go ponownie, to wcześniej zapisane notatki nadal będą dostępne na liście wraz ze swoją treścią. Sprawdzenie: zapisać kilka notatek, zamknąć program, uruchomić go ponownie i porównać listę z zawartością pliku `notatki.md`.

**K6. Polskie znaki**

Kiedy użytkownik zapisze notatkę zawierającą polskie znaki, na przykład „Zażółć gęślą jaźń”, to znaki zostaną poprawnie zachowane w pliku `notatki.md` i wyświetlone w programie bez zniekształceń. Sprawdzenie: zapisać taką notatkę, zamknąć i ponownie uruchomić program, a następnie sprawdzić tytuł i treść w aplikacji oraz w pliku.

**K7. Aktualność listy**

Kiedy użytkownik doda, edytuje lub usunie notatkę w programie, to lista będzie przedstawiała aktualny stan zapisanych notatek. Sprawdzenie: wykonać kolejno dodanie, edycję i usunięcie oraz po każdej operacji porównać listę z zawartością pliku `notatki.md`.

**K8. Dane lokalne**

Kiedy użytkownik korzysta z podstawowych funkcji programu bez połączenia z internetem, to może nadal dodawać, przeglądać, edytować i usuwać notatki. Sprawdzenie: uruchomić program bez dostępu do internetu i wykonać podstawowe operacje.

**K9. Komunikaty po polsku**

Kiedy podczas korzystania z programu wystąpi błąd, zmiana stanu operacji albo prezentacja etykiet interfejsu, to wszystkie teksty będą zrozumiałe i napisane poprawnie po polsku. Sprawdzenie: przejrzeć widok główny i wywołać dostępny scenariusz błędu, sprawdzając treść komunikatów.

**K10. Pusta notatka**

Kiedy użytkownik spróbuje zapisać notatkę z pustym tytułem lub pustą treścią, to program nie zapisze takiej notatki i nie zmieni pliku `notatki.md`. Sprawdzenie: spróbować zapisać notatkę bez tytułu, a następnie bez treści i sprawdzić, czy liczba zapisanych notatek w pliku się nie zmieniła.

**K11. Brak pliku z notatkami**

Kiedy program zostanie uruchomiony bez istniejącego pliku `notatki.md`, to wyświetli pustą listę i utworzy plik dopiero przy pierwszym zapisie notatki. Sprawdzenie: usunąć plik `notatki.md`, uruchomić program, sprawdzić pustą listę i brak pliku, a następnie zapisać notatkę i sprawdzić, czy plik powstał.

**K12. Ochrona uszkodzonego pliku**

Kiedy program napotka uszkodzony plik `notatki.md`, to poinformuje użytkownika o błędzie po polsku i nie zastąpi zawartości pliku pustą listą. Sprawdzenie: przygotować kopię pliku, umieścić w nim nieprawidłową strukturę, uruchomić program i sprawdzić, czy treść pliku nie została nadpisana.

**K13. Bezpieczny zapis**

Kiedy zapis notatki nie będzie możliwy (np. plik jest tylko do odczytu albo zablokowany przez inny program), to program poinformuje użytkownika o błędzie po polsku, wcześniej zapisane dane w `notatki.md` pozostaną nienaruszone, a niezapisany tekst użytkownika nie zniknie z edycji. Sprawdzenie: zablokować możliwość zapisu do pliku, spróbować zapisać nową notatkę i sprawdzić komunikat, zawartość pliku oraz zachowanie wpisanej treści w programie.

## Do ustalenia

Pytania powstałe podczas przepisywania kryteriów oraz przeglądu w świeżej sesji (przed przygotowaniem planu w kolejnym kroku należy je rozstrzygnąć):

- [DO USTALENIA] **Lokalizacja pliku `notatki.md`:** czy plik ma znajdować się w folderze uruchomienia programu, czy w stałym katalogu użytkownika (np. `Dokumenty` lub dane aplikacji)?
- [DO USTALENIA] **Kryterium sortowania (K2):** czy kolejność „od najnowszej do najstarszej” ma wynikać z daty ostatniej modyfikacji (`Zmieniono`), czy z daty utworzenia (`Utworzono`) — czyli czy edycja starej notatki przesuwa ją na początek listy i pliku?
- [DO USTALENIA] **Pusta notatka i walidacja (K10):** czy próba zapisu pustej notatki ma być blokowana przez nieaktywną akcję zapisu, czy przez komunikat błędu po próbie zapisu; czy same białe znaki traktować jako puste; czy ta sama reguła dotyczy edycji; oraz czy dopuszczamy dwie notatki o tym samym tytule?
- [DO USTALENIA] **Ochrona przed przypadkową utratą danych (K4, konstytucja pkt 5):** czy usunięcie notatki wymaga dodatkowego okna/pytania z potwierdzeniem, oraz czy program ostrzega przed przełączeniem na inną notatkę lub zamknięciem programu przy niezapisanych zmianach?
- [DO USTALENIA] **Zakres aktualności listy (K7):** czy lista ma odświeżać się wyłącznie po operacjach w programie, czy również wykrywać ręczne zmiany pliku `notatki.md` wykonane w zewnętrznym edytorze podczas pracy aplikacji?
- [DO USTALENIA] **Zachowanie przy uszkodzonym pliku (K12):** co dokładnie czyni plik uszkodzonym (błąd jednego wpisu vs całego pliku) i czy po wykryciu błędu program blokuje zapisywanie nowych notatek aż do naprawienia pliku?
- [DO USTALENIA] **Bezpieczne znaki w treści notatki:** jak program ma rozróżniać treść notatki, jeśli użytkownik wpisze w niej linię `---` lub nagłówek `## ` używane jako znaczniki formatu w `notatki.md`?
- [DO USTALENIA] **Wygląd listy i typ aplikacji:** jakie informacje pokazuje element listy (sam tytuł czy także data) oraz czy aplikacja ma być desktopowym programem okienkowym na Windows (jak w poprzedniej wersji)?

Przyjęte założenia na start:

- Notatka musi mieć tytuł i treść; pusty tytuł lub pusta treść nie są zapisywane.
- Jeśli plik `notatki.md` nie istnieje, program rozpoczyna pracę z pustą listą i tworzy plik przy pierwszym zapisie.
- Program nie importuje automatycznie danych z wcześniejszych plików JSON.
- Jeśli plik jest uszkodzony lub zablokowany przez inny program, program informuje użytkownika o błędzie po polsku i nie nadpisuje pliku.

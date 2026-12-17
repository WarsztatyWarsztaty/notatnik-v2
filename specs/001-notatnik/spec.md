# 001 — Notatnik: zapis, edycja i przegląd notatek

**Utworzono:** 2026-12-10
**Status:** Gotowa do planu

## Cel

Celem programu jest umożliwienie jednej osobie zapisywania, przeglądania, edytowania i usuwania własnych notatek na jednym komputerze. Notatki mają być zachowane po zamknięciu programu i możliwe do odczytania również poza nim, w zwykłym edytorze tekstu.

## Dla kogo

Program jest przeznaczony dla jednej osoby, która chce przechowywać swoje notatki lokalnie, bez zakładania konta i korzystania z usług internetowych. Użytkownik może zapisywać notatki w języku polskim, wracać do nich, poprawiać je i usuwać, gdy już ich nie potrzebuje.

## Co robi

1. Działa jako desktopowy program okienkowy na system Windows bez połączenia z internetem.
2. Umożliwia utworzenie nowej notatki zawierającej tytuł i treść (dopuszczalne są powtarzające się tytuły, ponieważ tożsamość określa identyfikator GUID).
3. Wyświetla listę zapisanych notatek (tytuł oraz datę ostatniej modyfikacji) ułożoną od najnowszej do najstarszej.
4. Umożliwia wybranie zapisanej notatki i wyświetlenie jej treści jako zwykłego tekstu.
5. Umożliwia edycję istniejącej notatki (zmianę tytułu lub treści). Przy próbie zmiany wybranej notatki lub zamknięcia programu z niezapisanymi zmianami prosi o potwierdzenie.
6. Umożliwia usunięcie wybranej notatki po potwierdzeniu przez użytkownika w oknie dialogowym.
7. Zachowuje dla każdej notatki jej identyfikator (GUID), datę utworzenia i datę ostatniej modyfikacji.
8. Przechowuje wszystkie notatki w jednym pliku `notatki.md` w folderze roboczym programu (kodowanie UTF-8), układając je według daty ostatniej modyfikacji (`Zmieniono`) malejąco (przy równych datach według `Utworzono` malejąco). Każda notatka ma w pliku postać osobnej sekcji:

```markdown
## Tytuł notatki
<!-- id: identyfikator-GUID -->
**Utworzono:** RRRR-MM-DD GG:MM:SS
**Zmieniono:** RRRR-MM-DD GG:MM:SS

Treść notatki.

---
```

9. Rozpoznaje początek sekcji wyłącznie po parze nagłówka `## <tytuł>` i bezpośrednio następującego wiersza `<!-- id: <GUID> -->`, dzięki czemu linie `---` oraz `## ` w samej treści notatki pozostają częścią treści.
10. Po ponownym uruchomieniu odczytuje wcześniej zapisane notatki z pliku `notatki.md` i odświeża listę po każdej operacji w programie (bez śledzenia zmian zewnętrznych w tle podczas działania).
11. Obsługuje polskie znaki w tytułach, treściach notatek oraz we wszystkich etykietach i komunikatach programu.
12. Informuje użytkownika po polsku o błędach i stanie wykonywanych operacji.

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

Kiedy użytkownik zapisze co najmniej trzy notatki w różnym czasie, to lista i zawartość pliku `notatki.md` będą przedstawiały je od najnowszej do najstarszej według daty `Zmieniono` (a przy równych datach według `Utworzono`). Sprawdzenie: utworzyć co najmniej trzy notatki w różnym czasie i porównać kolejność na liście oraz kolejność sekcji `##` w pliku.

**K3. Edycja istniejącej notatki**

Kiedy użytkownik zmieni tytuł lub treść zapisanej notatki i zapisze zmianę, to zmiany zostaną zapisane w tym samym wpisie w `notatki.md` bez tworzenia duplikatu, identyfikator GUID i data `Utworzono` pozostaną bez zmian, a data `Zmieniono` zostanie zaktualizowana i wpis trafi na początek listy oraz pliku. Sprawdzenie: edytować starszą notatkę, a następnie porównać w `notatki.md` jej identyfikator, obie daty, pozycję w pliku oraz liczbę sekcji `##` przed zmianą i po niej.

**K4. Usuwanie notatki**

Kiedy użytkownik poleci usunąć wybraną notatkę i potwierdzi tę decyzję w oknie dialogowym, to wskazana notatka zostanie usunięta z listy i z pliku `notatki.md`, a pozostałe wpisy zostaną zachowane; przy anulowaniu nic się nie zmienia. Sprawdzenie: usunąć jedną z kilku notatek (a wcześniej wypróbować anulowanie) i sprawdzić listę oraz zawartość pliku.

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

Kiedy użytkownik spróbuje zapisać nową lub edytowaną notatkę z pustym tytułem, pustą treścią albo złożonymi wyłącznie z białych znaków, to program wyświetli polski komunikat błędu, nie zapisze takiej notatki i nie zmieni pliku `notatki.md`. Sprawdzenie: spróbować zapisać notatkę bez tytułu, bez treści oraz z samymi spacjami i sprawdzić komunikat oraz liczbę sekcji w pliku.

**K11. Brak pliku z notatkami**

Kiedy program zostanie uruchomiony bez istniejącego pliku `notatki.md`, to wyświetli pustą listę i utworzy plik dopiero przy pierwszym zapisie notatki. Sprawdzenie: usunąć plik `notatki.md`, uruchomić program, sprawdzić pustą listę i brak pliku, a następnie zapisać notatkę i sprawdzić, czy plik powstał.

**K12. Ochrona uszkodzonego pliku**

Kiedy program napotka niepusty plik `notatki.md` z uszkodzoną strukturą sekcji (brak poprawnego nagłówka `##` z `<!-- id: ... -->` albo brak poprawnych dat `Utworzono`/`Zmieniono`), to poinformuje użytkownika o błędzie po polsku, nie zastąpi zawartości pliku pustą listą i zablokuje zapisywanie zmian do czasu naprawienia pliku. Sprawdzenie: przygotować kopię pliku z nieprawidłową strukturą, uruchomić program, spróbować zapisać notatkę i sprawdzić komunikat oraz nienaruszoną treść pliku.

**K13. Bezpieczny zapis**

Kiedy zapis notatki nie będzie możliwy (np. plik jest tylko do odczytu albo zablokowany przez inny program), to program poinformuje użytkownika o błędzie po polsku, wcześniej zapisane dane w `notatki.md` pozostaną nienaruszone, a niezapisany tekst użytkownika nie zniknie z edycji. Sprawdzenie: zablokować możliwość zapisu do pliku, spróbować zapisać nową notatkę i sprawdzić komunikat, zawartość pliku oraz zachowanie wpisanej treści w programie.

## Do ustalenia

Brak otwartych pytań — wszystkie wcześniejsze punkty zostały rozstrzygnięte i przeniesione do specyfikacji oraz decyzji 0002:

- **Lokalizacja `notatki.md`:** bieżący katalog roboczy programu.
- **Kryterium sortowania (K2):** data ostatniej modyfikacji (`Zmieniono`) malejąco, następnie `Utworzono` malejąco.
- **Pusta notatka (K10):** aktywny przycisk zapisu wyświetla polski komunikat błędu przy pustym lub złożonym z samych białych znaków tytule bądź treści (zarówno przy tworzeniu, jak i edycji); powtarzające się tytuły są dozwolone.
- **Ochrona przed utratą danych (K4, konstytucja pkt 5):** okno potwierdzenia przy usuwaniu oraz przy próbie przełączenia notatki lub zamknięcia programu z niezapisanymi zmianami.
- **Aktualność listy (K7):** odświeżanie po każdej operacji w aplikacji i odczyt przy starcie (bez obserwacji zmian zewnętrznych w tle).
- **Uszkodzony plik (K12):** błąd struktury w niepustym pliku blokuje zapis i edycję do czasu naprawienia pliku bez jego nadpisywania.
- **Znaki `---` i `## ` w treści:** sekcję zaczyna wyłącznie para `## <tytuł>` + `<!-- id: <GUID> -->`, dzięki czemu treść może zawierać `---` i `## `.
- **Wygląd listy i typ aplikacji:** desktopowy program okienkowy na Windows; na liście widoczne są tytuł i data ostatniej modyfikacji.
- **Pusty plik `notatki.md` (0 bajtów lub same białe znaki):** traktowany jako poprawna, pusta lista notatek (bez błędu `K12`).
- **Zapis bez zmian w edytowanej notatce:** pozostawia daty `Utworzono` i `Zmieniono` oraz kolejność wpisów bez zmian i wyświetla polski komunikat („Brak zmian do zapisania.”).
- **Normalizacja tytułu i zachowanie treści:** tytuł jest jednowierszowy (znaki nowej linii zamieniane na spację i białe znaki z brzegów przycinane); w treści zachowywane są wszystkie linie, w tym ewentualne linie `---` (separator sekcji to ostatnie `---` bezpośrednio przed następną parą `## ` + `<!-- id: ... -->` albo końcem pliku).
- **Stan formularza po starcie, zapisie i usunięciu:** po starcie i po usunięciu formularz jest w trybie nowej notatki (puste pola, brak zaznaczenia); po zapisie nowo utworzona lub zmieniona notatka pozostaje zaznaczona na liście.

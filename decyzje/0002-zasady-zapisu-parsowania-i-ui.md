# 0002 — Zasady lokalizacji pliku, parsowania, bezpiecznego zapisu i interfejsu

## Kontekst

Specyfikacja `specs/001-notatnik/spec.md` po przeglądzie w świeżej sesji zawierała osiem otwartych pytań `[DO USTALENIA]`, dotyczących miejsca przechowywania pliku `notatki.md`, kryterium sortowania, ochrony przed utratą danych, zachowania przy uszkodzonym pliku, znaków `---` i `## ` w treści notatki oraz wyboru technologii interfejsu zgodnego z pkt 7 konstytucji.

## Decyzja

1. **Platforma i brak zewnętrznych bibliotek:** aplikacja powstaje jako desktopowy program okienkowy WPF na platformie .NET (`net10.0-windows`, `<UseWPF>true</UseWPF>`) bez żadnych zewnętrznych paczek NuGet. Projekt testowy również korzysta wyłącznie ze standardowych możliwości platformy .NET bez zewnętrznych bibliotek.
2. **Lokalizacja `notatki.md`:** plik jest zapisywany w bieżącym katalogu roboczym programu (z możliwością przekazania ścieżki w warstwie zapisu na potrzeby testów automatycznych).
3. **Kryterium sortowania:** notatki są układane od najnowszej do najstarszej według daty ostatniej modyfikacji (`Zmieniono`), a w razie równych dat według daty utworzenia (`Utworzono`). Edycja notatki aktualizuje `Zmieniono` i przenosi wpis na początek listy oraz pliku.
4. **Granice sekcji w `notatki.md`:** nową sekcję notatki wyznacza wyłącznie nagłówek `## <tytuł>` wraz z bezpośrednio następującym wierszem `<!-- id: <GUID> -->`. Końcowy separator `---` przed kolejną sekcją lub końcem pliku jest pomijany przy odczycie treści, dzięki czemu linie `---` i nagłówki `## ` wpisane wewnątrz treści notatki nie psują parsowania i nie wymagają dodatkowych znaków ucieczki.
5. **Ochrona uszkodzonego pliku i bezpieczny zapis:** jeśli istniejący plik `notatki.md` nie jest pusty i narusza wymaganą strukturę sekcji (brak poprawnego nagłówka z GUID lub dat `Utworzono`/`Zmieniono`), program zgłasza błąd po polsku, nie nadpisuje pliku i blokuje operacje zapisu/edycji/usuwania do czasu naprawienia pliku. Zapis odbywa się przez plik tymczasowy w tym samym folderze z podmianą docelowego pliku, aby błąd zapisu lub blokada nie zniszczyły poprzedniej zawartości; wpisana treść pozostaje w polach edycji.
6. **Walidacja i ochrona przed przypadkową utratą danych:** przycisk zapisu jest aktywny, a próba zapisu pustego lub złożonego z samych białych znaków tytułu albo treści (przy tworzeniu i edycji) zatrzymuje zapis i wyświetla polski komunikat błędu. Powtarzające się tytuły są dozwolone (tożsamość wyznacza GUID). Usunięcie notatki wymaga potwierdzenia w oknie dialogowym, a przełączenie notatki lub zamknięcie programu przy niezapisanych zmianach pyta o potwierdzenie. Lista notatek pokazuje tytuł oraz datę ostatniej zmiany.

## Odrzucone alternatywy

- **Avalonia UI lub zewnętrzne biblioteki testowe / Markdown:** wymagałyby dodania zewnętrznych pakietów NuGet mimo prostych potrzeb aplikacji i dostępności WPF bezpośrednio w SDK .NET na Windows (pkt 7 konstytucji).
- **Sortowanie wyłącznie po `Utworzono`:** po edycji dawnej notatki użytkownik nie widziałby jej na górze listy jako ostatnio zmienianej.
- **Znakowanie ucieczki dla `---` i `## ` w treści:** pogorszyłoby czytelność pliku `notatki.md` w zwykłym edytorze tekstu (pkt 3 konstytucji).
- **Bezpośrednie nadpisywanie `notatki.md` w miejscu:** grozi utratą lub ucięciem pliku przy przerwaniu zapisu.

## Skutki

Aplikacja buduje się i testuje bez zewnętrznych zależności, a `notatki.md` pozostaje czystym plikiem Markdown czytelnym poza programem nawet wtedy, gdy użytkownik używa w treści podtytułów `## ` lub linii `---`. Ceną jest uzależnienie warstwy okienkowej od systemu Windows (WPF) oraz konieczność jednoznacznej walidacji pliku przy każdym starcie.

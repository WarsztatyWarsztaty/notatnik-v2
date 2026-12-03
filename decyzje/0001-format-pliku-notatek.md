# 0001 — Format pliku z notatkami

## Kontekst

W poprzedniej wersji Notatnika (WPF, .NET 8) notatki były przechowywane trwale w jednym pliku `notes.json`. Za zapis i odczyt odpowiadała klasa `JsonNoteRepository`, korzystająca z `System.Text.Json`. Repozytorium odczytywało listę obiektów `Note` i zapisywało ją ponownie do pliku.

Pojedyncza notatka miała pola `Id` (`Guid`), `Title`, `Content`, `CreatedAt` i `UpdatedAt`. Identyfikator pozwalał odnaleźć istniejącą notatkę i zaktualizować ją zamiast tworzyć duplikat. Daty przechowywały moment utworzenia i ostatniej modyfikacji. W pliku pojawiały się również pola pochodne `DisplayTitle` i `FormattedDate`, wyliczane na potrzeby widoku. JSON był formatowany wieloliniowo (`WriteIndented`) i zapisywany w UTF-8.

W nowej wersji chcemy zachować trwały zapis oraz możliwość odczytania i poprawienia danych poza aplikacją, ale wybrać format, który jest wygodny do ręcznego czytania.

## Decyzja

W nowej wersji notatki będą przechowywane w jednym pliku tekstowym `notatki.md` w formacie Markdown. Każda notatka będzie osobną sekcją:

```markdown
## Tytuł notatki
<!-- id: identyfikator-GUID -->
**Utworzono:** RRRR-MM-DD GG:MM:SS
**Zmieniono:** RRRR-MM-DD GG:MM:SS

Treść notatki.

---
```

Identyfikator będzie zachowywał tożsamość notatki podczas edycji. Daty będą przechowywały moment utworzenia i ostatniej modyfikacji. Treść będzie zapisana bezpośrednio pod metadanymi. Sekcje w pliku będą ułożone od najnowszej do najstarszej, dlatego zapis nowej lub zmienionej notatki może wymagać ponownego zapisania całego pliku.

## Odrzucone alternatywy

- **JSON (`notes.json`)** — sprawdził się w poprzedniej wersji i dobrze przechowuje strukturę danych, ale bezpośrednia edycja treści jest mniej wygodna dla osoby, która chce po prostu otworzyć notatki w edytorze tekstu.
- **Osobny plik dla każdej notatki** — ułatwia niezależne przenoszenie wpisów, ale rozprasza dane w wielu plikach i utrudnia przeglądanie całego zbioru.
- **Zwykły tekst bez struktury** — jest prosty, ale trudniej jednoznacznie oddzielić tytuł, metadane i treść, zwłaszcza gdy sama treść zawiera wiele wierszy.

## Skutki

Plik Markdown można otworzyć i poprawić w zwykłym edytorze tekstu, a jego zawartość pozostaje czytelna również bez uruchamiania Notatnika. Zachowujemy identyfikator oraz daty znane z poprzedniego modelu danych.

Decyzja ma też ograniczenia. Aplikacja będzie musiała samodzielnie rozpoznawać strukturę sekcji Markdown, metadane i granice treści. Ręczne usunięcie lub uszkodzenie znacznika może utrudnić poprawne wczytanie notatki. Ułożenie wpisów od najnowszego wymaga ponownego zapisania pliku po zmianie kolejności. Przeniesienie istniejących danych z `notes.json` do `notatki.md` będzie wymagało konwersji.

## Podział pracy na cztery dokumenty — zadanie 4.3

W projekcie Notatnika informacje o budowie aplikacji powinny być rozdzielone na cztery dokumenty. Każdy z nich odpowiada na inne pytanie.

**Konstytucja — co jest zawsze prawdą?**

Plik `konstytucja.md` zawiera niezmienne zasady projektu: lokalność danych, brak zależności od internetu, czytelność notatek poza aplikacją, zachowanie tożsamości notatek, ochronę danych użytkownika, polski język komunikacji i ograniczenie zależności.

**Specyfikacja — co ma powstać?**

Plik `specs/001-notatnik/spec.md` opisuje cel programu, użytkownika, funkcje, ograniczenia i kryteria akceptacji. Określa, po czym można sprawdzić, czy program działa zgodnie z wymaganiami.

**Plan — jak to zbudować?**

Plik `specs/001-notatnik/plan.md` powinien określać pliki potrzebne do realizacji aplikacji, kolejność prac i zgodność proponowanego rozwiązania z konstytucją.

**Zadania — w jakich krokach wykonać plan?**

Plik `specs/001-notatnik/tasks.md` powinien dzielić plan na małe, sprawdzalne zadania. Każde zadanie powinno mieć warunek ukończenia i odpowiadać pojedynczemu etapowi pracy.

W obecnym repozytorium istnieją konstytucja, specyfikacja i decyzja dotycząca formatu danych. Plan i lista zadań pozostają do przygotowania.

**Brakujący materiał z pokazu**

W dostępnych materiałach projektu nie ma oryginalnego promptu z pokazu ani plików `DECISIONS.md` trzech agentów. Nie można więc rzetelnie wskazać, którego dokumentu prompt nie zawierał, ani przypisać mu konkretnego kosztu na podstawie tych decyzji. Nie uzupełniam tej informacji domysłem.
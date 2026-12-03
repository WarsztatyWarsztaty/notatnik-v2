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

Sprawdzenie: zapisać notatkę z polskimi znakami, zamknąć program, uruchomić go ponownie i sprawdzić tytuł oraz treść.

**2. Lista notatek jest zawsze aktualna.**

Kiedy użytkownik doda, edytuje lub usunie notatkę, to lista będzie przedstawiała aktualny stan zapisanych danych.

Sprawdzenie: wykonać kolejno dodanie, edycję i usunięcie notatki. Po każdej operacji porównać listę z zawartością pliku `notatki.md`.

**3. Zapis jest bezpieczny.**

Kiedy zapis notatki nie będzie możliwy, to program poinformuje użytkownika o błędzie, a wcześniej zapisane dane pozostaną zachowane.

Sprawdzenie: zablokować możliwość zapisu do pliku, spróbować zapisać nową notatkę i sprawdzić, czy poprzednia zawartość pliku pozostała niezmieniona.

**4. Pusta notatka nie jest zapisywana.**

Kiedy użytkownik spróbuje zapisać notatkę z pustym tytułem lub pustą treścią, to program nie zapisze takiej notatki.

Sprawdzenie: spróbować zapisać notatkę bez tytułu, a następnie bez treści, i sprawdzić, czy liczba zapisanych notatek się nie zmieniła.

**5. Program działa po ponownym uruchomieniu.**

Kiedy użytkownik zamknie program i uruchomi go ponownie, to wcześniej zapisane notatki nadal będą dostępne.

Sprawdzenie: zapisać kilka notatek, zamknąć program, uruchomić go ponownie i porównać listę z zawartością pliku `notatki.md`.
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
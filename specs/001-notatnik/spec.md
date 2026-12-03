# 001 — Notatnik: zapis, edycja i przegląd notatek

## Cel

Celem programu jest umożliwienie jednej osobie zapisywania, przeglądania, edytowania i usuwania własnych notatek na jednym komputerze. Notatki mają być zachowane po zamknięciu programu i możliwe do odczytania również poza nim, w zwykłym edytorze tekstu.

## Dla kogo

Program jest przeznaczony dla jednej osoby, która chce przechowywać swoje notatki lokalnie, bez zakładania konta i korzystania z usług internetowych. Użytkownik może zapisywać notatki w języku polskim, wracać do nich, poprawiać je i usuwać, gdy już ich nie potrzebuje.

## Co robi

1. Umożliwia utworzenie nowej notatki zawierającej tytuł i treść.
2. Wyświetla listę zapisanych notatek.
3. Umożliwia wybranie zapisanej notatki i wyświetlenie jej treści.
4. Umożliwia edycję istniejącej notatki.
5. Umożliwia usunięcie wybranej notatki na wyraźne polecenie użytkownika.
6. Zachowuje dla każdej notatki jej identyfikator, datę utworzenia i datę ostatniej modyfikacji.
7. Przechowuje wszystkie notatki w jednym pliku `notatki.md`, w formacie opisanym w decyzji 0001.
8. Układa notatki od najnowszej do najstarszej.
9. Po ponownym uruchomieniu odczytuje wcześniej zapisane notatki.
10. Obsługuje polskie znaki w tytułach i treści notatek.
11. Informuje użytkownika po polsku o błędach i stanie wykonywanych operacji.

## Czego nie robi

- Nie synchronizuje notatek z internetem ani z innymi urządzeniami.
- Nie udostępnia notatek innym użytkownikom.
- Nie wymaga zakładania konta ani logowania.
- Nie wysyła tytułów ani treści notatek do zewnętrznych usług.
- Nie wprowadza wyszukiwania ani filtrowania notatek w tej wersji.
- Nie zmienia ani nie usuwa zapisanych danych bez wyraźnego działania użytkownika.
- Nie importuje automatycznie danych ze starego pliku `notes.json`.

## Kryteria akceptacji

**K1. Dodawanie notatki**

Kiedy użytkownik utworzy notatkę z tytułem i treścią, to nowa notatka zostanie zapisana i pojawi się na liście. Sprawdzenie: utworzyć notatkę, sprawdzić jej obecność na liście i w pliku `notatki.md`.

**K2. Kolejność notatek**

Kiedy użytkownik zapisze kilka notatek, to lista i zawartość pliku będą przedstawiały je od najnowszej do najstarszej. Sprawdzenie: utworzyć co najmniej trzy notatki w różnym czasie i porównać kolejność na liście oraz w pliku.

**K3. Edycja istniejącej notatki**

Kiedy użytkownik zmieni tytuł lub treść zapisanej notatki, to zmiany zostaną zapisane w tym samym wpisie, bez tworzenia duplikatu. Identyfikator i data utworzenia pozostaną bez zmian, a data ostatniej modyfikacji zostanie zaktualizowana. Sprawdzenie: edytować notatkę, a następnie porównać jej identyfikator, daty i liczbę wpisów przed zmianą i po niej.

**K4. Usuwanie notatki**

Kiedy użytkownik wyraźnie poleci usunąć wybraną notatkę, to wskazana notatka zostanie usunięta, a pozostałe wpisy zostaną zachowane. Sprawdzenie: usunąć jedną z kilku notatek i sprawdzić zawartość listy oraz pliku.

**K5. Zachowanie danych po ponownym uruchomieniu**

Kiedy użytkownik zamknie program i uruchomi go ponownie, to wcześniej zapisane notatki nadal będą dostępne. Sprawdzenie: zapisać kilka notatek, zamknąć program, uruchomić go ponownie i porównać listę z zawartością pliku.

**K6. Polskie znaki**

Kiedy użytkownik zapisze notatkę zawierającą polskie znaki, na przykład „Zażółć gęślą jaźń”, to znaki zostaną poprawnie zachowane w pliku i wyświetlone w programie. Sprawdzenie: zapisać taką notatkę, zamknąć i ponownie uruchomić program, a następnie sprawdzić tytuł i treść.

**K7. Aktualność listy**

Kiedy użytkownik doda, edytuje lub usunie notatkę, to lista będzie przedstawiała aktualny stan zapisanych notatek. Sprawdzenie: wykonać kolejno dodanie, edycję i usunięcie oraz po każdej operacji porównać listę z zawartością pliku.

**K8. Dane lokalne**

Kiedy użytkownik korzysta z podstawowych funkcji programu bez połączenia z internetem, to może nadal dodawać, przeglądać, edytować i usuwać notatki. Sprawdzenie: uruchomić program bez dostępu do internetu i wykonać podstawowe operacje.

**K9. Komunikaty po polsku**

Kiedy podczas korzystania z programu wystąpi błąd lub program będzie informował o wyniku operacji, to komunikat będzie zrozumiały i napisany po polsku. Sprawdzenie: wywołać dostępny scenariusz błędu i sprawdzić treść komunikatu.

**K10. Pusta notatka**

Kiedy użytkownik spróbuje zapisać notatkę z pustym tytułem lub pustą treścią, to program nie zapisze takiej notatki. Sprawdzenie: spróbować zapisać notatkę bez tytułu, a następnie bez treści i sprawdzić, czy liczba zapisanych notatek się nie zmieniła.

**K11. Brak pliku z notatkami**

Kiedy program zostanie uruchomiony bez istniejącego pliku `notatki.md`, to wyświetli pustą listę i utworzy plik przy pierwszym zapisie notatki. Sprawdzenie: usunąć plik, uruchomić program, sprawdzić pustą listę, a następnie zapisać notatkę i sprawdzić, czy plik powstał.

**K12. Ochrona uszkodzonego pliku**

Kiedy program napotka uszkodzony plik `notatki.md`, to poinformuje użytkownika o błędzie i nie zastąpi jego zawartości pustą listą. Sprawdzenie: przygotować kopię pliku, umieścić w nim nieprawidłową zawartość, uruchomić program i sprawdzić, czy plik nie został nadpisany.

**K13. Bezpieczny zapis**

Kiedy zapis notatki nie będzie możliwy, to program poinformuje użytkownika o błędzie, a wcześniej zapisane dane pozostaną zachowane. Sprawdzenie: zablokować możliwość zapisu do pliku, spróbować zapisać nową notatkę i sprawdzić, czy poprzednia zawartość pliku pozostała niezmieniona.

## Do ustalenia

Na tym etapie nie pozostają otwarte decyzje. Przyjęto następujące zasady:

- Notatka musi mieć tytuł i treść. Pusty tytuł lub pusta treść oznaczają, że notatka nie zostanie zapisana.
- Jeśli plik `notatki.md` nie istnieje, program rozpoczyna pracę z pustą listą i tworzy plik przy pierwszym zapisie.
- Program nie importuje automatycznie danych ze starego pliku `notes.json`.
- Jeśli plik jest uszkodzony lub nie można go zapisać, program informuje użytkownika o błędzie i nie nadpisuje go pustymi danymi.
- Jeśli plik jest otwarty w innym programie i zapis jest niemożliwy, program informuje użytkownika o błędzie.
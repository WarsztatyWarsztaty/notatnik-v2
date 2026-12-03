# Notatnik — konstytucja projektu

1. **Notatnik jest lokalnym narzędziem jednej osoby.** Projekt jest przeznaczony do prywatnego zapisywania notatek na jednym komputerze, a nie do współpracy wielu użytkowników.

2. **Dane pozostają na komputerze użytkownika.** Aplikacja nie wysyła notatek, tytułów ani treści do zewnętrznych usług i nie wymaga połączenia z internetem do korzystania z podstawowych funkcji.

3. **Notatki pozostają czytelne poza aplikacją.** Dane są przechowywane w zwykłym, tekstowym formacie Markdown, który można otworzyć i edytować w standardowym edytorze tekstu.

4. **Każda notatka zachowuje swoją tożsamość i historię podstawowych dat.** Edycja istniejącej notatki aktualizuje ten sam wpis, a nie tworzy jego niezamierzonej kopii. Zachowywane są data utworzenia i data ostatniej zmiany.

5. **Dane użytkownika nie są zmieniane ani usuwane po cichu.** Operacje prowadzące do utraty zapisanej treści muszą wynikać z wyraźnego działania użytkownika.

6. **Aplikacja komunikuje się z użytkownikiem po polsku.** Dotyczy to interfejsu, komunikatów o błędach i informacji o stanie programu; polskie znaki muszą być poprawnie zapisywane i wyświetlane.

7. **Projekt zachowuje mały zakres zależności.** Do realizacji podstawowych funkcji najpierw wykorzystujemy możliwości platformy .NET. Dodanie zewnętrznej biblioteki wymaga uzasadnienia, że jest potrzebna.

Specyfikacje funkcji nie mogą zaprzeczać tym zasadom. Jeżeli pojawi się potrzeba zmiany jednej z nich, zmiana musi zostać opisana jako osobna, uzasadniona decyzja, a nie wprowadzona po cichu w ramach implementacji funkcji.
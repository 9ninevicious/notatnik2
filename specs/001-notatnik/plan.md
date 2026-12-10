# Plan budowy — 001 Notatnik

**Stos technologiczny:** C# / .NET 10 (WPF) + `xUnit` (zgodnie z decyzją `0002`).  
**Plik danych:** `%LocalAppData%\NotatnikV2\notatki.json`.

## Sprawdzenie z konstytucją

1. **Dane nigdy nie opuszczają komputera użytkowniczki** — **spełnione**. Notatki zapisywane są wyłącznie lokalnie w `%LocalAppData%\NotatnikV2\notatki.json`, bez chmury, telemetrii ani połączeń sieciowych.
2. **Program działa w pełni bez połączenia z internetem** — **spełnione**. Wszystkie funkcje (start, podgląd, dodawanie, edycja, usuwanie, bezpieczny zapis) działają w 100% offline i bez zewnętrznych paczek NuGet w aplikacji WPF.
3. **Notatnik służy jednej osobie na jednym komputerze** — **spełnione**. Brak kont, logowania, uprawnień i funkcji pracy grupowej.
4. **Zapisane notatki pozostają czytelne i przenośne w kodowaniu UTF-8** — **spełnione**. `System.Text.Json` używa UTF-8, `WriteIndented = true` oraz `JavaScriptEncoder.UnsafeRelaxedJsonEscaping`, dzięki czemu polskie litery zapisują się wprost bez kodów `\uXXXX`.
5. **Nowe funkcje nie mogą niszczyć dotychczasowych notatek** — **spełnione (wymaga rygoru w warstwie zapisu)**. Zapis odbywa się przez `notatki.json.tmp` z utrzymywaniem kopii `notatki.json.bak` przed podmianą, przy błędach zapisu oryginalny plik pozostaje nienaruszony, a uszkodzony lub 0-bajtowy plik przy starcie jest zabezpieczany jako `notatki.uszkodzony-<znacznik>.json`.
6. **Program uruchamia się szybko i nie każe czekać przy pisaniu** — **spełnione dzięki wyborowi WPF na .NET 10**. Natywne okno desktopowe i wczytanie jednego pliku JSON przy starcie pozwalają utrzymać czas otwarcia okna poniżej 2 sekund (także przy kilkudziesięciu notatkach).
7. **Wszystkie komunikaty i etykiety są po polsku w prostym języku** — **spełnione**. Interfejs, pytania o potwierdzenie, ostrzeżenia walidacyjne i komunikaty błędów I/O są pisane prostym językiem polskim bez żargonu technicznego.

## Pliki

### Konfiguracja solucji i projekty
- `.gitignore` — wykluczenie artefaktów budowania .NET (`bin/`, `obj/`, `.vs/`, pliki tymczasowe).
- `Notatnik.sln` — solucja łącząca aplikację WPF i projekt testowy.
- `Notatnik/Notatnik.csproj` — konfiguracja aplikacji okienkowej WPF na `net10.0-windows` (bez zewnętrznych zależności NuGet).
- `Notatnik.Tests/Notatnik.Tests.csproj` — projekt testów automatycznych `xUnit` z referencją do projektu `Notatnik`.

### Aplikacja (`Notatnik/`)
- `Notatnik/App.xaml` i `Notatnik/App.xaml.cs` — punkt wejścia aplikacji: inicjalizacja ścieżki `%LocalAppData%\NotatnikV2`, uruchomienie głównego okna z warstwą danych.
- `Notatnik/Models/Notatka.cs` — model pojedynczej notatki (`Id`, `Title`, `Content`, `CreatedAt`, `UpdatedAt`).
- `Notatnik/Services/LogikaNotatnika.cs` — reguły domenowe: notatka powitalna („Witamy w Notatniku”), sortowanie malejąco po `UpdatedAt`, walidacja pustych pól, nadawanie tytułu „Bez tytułu”, wykrywanie faktycznych zmian względem zapisanego stanu, tworzenie/aktualizacja wpisu z zachowaniem `Id` i `CreatedAt`, formatowanie daty (`dd.mm.rrrr gg:mm`) i jednolinijkowego podglądu (lub napisu „Brak treści”).
- `Notatnik/Services/MagazynNotatek.cs` — odczyt i zapis `%LocalAppData%\NotatnikV2\notatki.json` w UTF-8 (`UnsafeRelaxedJsonEscaping`, `WriteIndented = true`), tworzenie pliku przy pierwszym starcie, obsługa poprawnej pustej listy `[]`, zapis atomowy przez `notatki.json.tmp` + kopia `notatki.json.bak`, zabezpieczanie 0-bajtowego/uszkodzonego pliku pod nazwą `notatki.uszkodzony-<znacznik>.json`, polskie komunikaty błędów I/O.
- `Notatnik/Services/StanEdytora.cs` — maszyna stanów edytora (tryb nowej notatki vs wybranej notatki, wykrywanie niezapisanych zmian, obsługa przejść: Zapisz / Odrzuć / Anuluj przy zmianie wyboru, nowej notatce i zamykaniu okna, blokada pustych zapisów również w trybie edycji).
- `Notatnik/MainWindow.xaml` i `Notatnik/MainWindow.xaml.cs` — okno podzielone na listę notatek oraz obszar edycji (pole tytułu, wielowierszowe pole treści, przyciski „Nowa notatka”, „Zapisz” ze skrótem `Ctrl+S`, „Usuń”), polskie etykiety, okna potwierdzeń i komunikaty ostrzeżeń/błędów.

### Testy (`Notatnik.Tests/`)
- `Notatnik.Tests/LogikaNotatnikaTests.cs` — testy reguł domenowych, sortowania, walidacji i formatowania.
- `Notatnik.Tests/MagazynNotatekTests.cs` — testy UTF-8, pierwszego startu, pustego zbioru `[]`, uszkodzonego pliku, kopii `.bak` i symulacji błędów zapisu.
- `Notatnik.Tests/StanEdytoraTests.cs` — testy przejść edytora, wykrywania faktycznych zmian i trójprzyciskowego pytania o niezapisane zmiany.
- `Notatnik.Tests/ScenariuszeAkceptacyjneTests.cs` — testy integracyjne scenariuszy `K1`–`K10` (w tym zestaw kilkudziesięciu notatek i blokada zapisu).

### Pliki danych tworzone w czasie działania (`%LocalAppData%\NotatnikV2\`)
- `notatki.json` — główny plik notatek w UTF-8.
- `notatki.json.tmp` — plik tymczasowy używany podczas bezpiecznego zapisu.
- `notatki.json.bak` — kopia zapasowa poprzedniego poprawnego stanu `notatki.json`.
- `notatki.uszkodzony-<znacznik>.json` — kopia zabezpieczająca tworzona przy wykryciu 0-bajtowego, pustego (białe znaki) lub uszkodzonego `notatki.json` na starcie.

## Kolejność

1. **Szkielet solucji i lekkie okno startowe** — utworzenie `.gitignore`, `Notatnik.sln`, projektów WPF i xUnit oraz pustego okna uruchamiającego się poniżej 2 s *(podstawa pod `K1`, `K7`)*.
2. **Model i logika domenowa notatek** — implementacja `Notatka` i `LogikaNotatnika` wraz z testami jednostkowymi *(zamyka reguły stojące za `K3`, `K4`, `K5`, `K8`, `K9`)*.
3. **Warstwa trwałego zapisu i ochrony danych** — implementacja `MagazynNotatek` (UTF-8 bez `\uXXXX`, notatka powitalna przy braku pliku, poprawne `[]`, zapis przez `.tmp` + `.bak`, `notatki.uszkodzony-<znacznik>.json`, niezależność od folderu roboczego) wraz z testami I/O *(zamyka warstwę danych dla `K1`, `K2`, `K6`, `K7`, `K10`)*.
4. **Główne okno, lista i start aplikacji** — układ lista + edytor, wczytywanie danych przy starcie z `%LocalAppData%\NotatnikV2\notatki.json`, pusty edytor na starcie z wyłączonym przyciskiem „Usuń”, wybieranie notatki z listy, polski komunikat przy starcie z uszkodzonym plikiem *(zamyka w UI `K1`, `K7`, część startową `K10`)*.
5. **Tworzenie, edycja i zapisywanie z `Ctrl+S`** — implementacja `StanEdytora` oraz obsługa zapisu w `MainWindow` (ostrzeżenie przy obu pustych polach, wpisywanie „Bez tytułu”, pozostawienie nowej notatki wybranej po zapisie, aktualizacja z zachowaniem `Id`/`CreatedAt`, brak aktualizacji daty przy zapisie bez zmian, natychmiastowe sortowanie listy, obsługa błędu zapisu) *(zamyka `K2`, `K3`, `K4`, `K5`, `K8`, część zapisu `K9` i `K10`)*.
6. **Usuwanie i potwierdzenia niezapisanych zmian** — przycisk „Usuń” z polskim pytaniem potwierdzającym, zachowanie pustej listy bez odtwarzania notatki powitalnej po usunięciu ostatniej notatki, pytanie z 3 opcjami (Zapisz / Odrzuć / Anuluj) przy opuszczeniu zmienionej notatki, rozpoczęciu nowej lub zamknięciu okna *(zamyka `K6`, `K9`)*.
7. **Weryfikacja końcowa wszystkich kryteriów akceptacji** — testy integracyjne, przegląd wszystkich polskich komunikatów, pomiar czasu startu `< 2 s` na czystym środowisku i przy kilkudziesięciu notatkach oraz ręczne sprawdzenie symulacji uszkodzonego pliku i blokady zapisu *(zamyka pełny odbiór `K1`–`K10`)*.

## Poza planem

- Wyszukiwanie i filtrowanie notatek.
- Konta użytkowniczek, logowanie, uprawnienia i praca wieloosobowa.
- Połączenie z internetem, synchronizacja z chmurą, telemetria i wysyłanie danych poza komputer.
- Formatowanie tekstu (pogrubienia, obrazki, załączniki), tagi i foldery.
- Obsługa wielu plików z notatkami lub wybór własnej ścieżki pliku przez użytkowniczkę.
- Śledzenie na żywo zewnętrznych zmian pliku `notatki.json` podczas działania programu.

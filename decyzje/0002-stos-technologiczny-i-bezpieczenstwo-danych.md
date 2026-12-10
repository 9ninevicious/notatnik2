# 0002: Stos technologiczny (WPF na .NET 10) i ochrona danych

## Kontekst

Po domknięciu otwartych pytań w specyfikacji `001-notatnik` potrzebuję wybrać środowisko wykonania spełniające wymagania konstytucji: działanie w oknie na Windows w trybie pełnego offline, start poniżej 2 sekund, czytelną obsługę UTF-8 oraz prosty, bezpieczny zapis pliku `notatki.json` bez utraty danych.

## Decyzja

1. **Aplikacja okienkowa w C# / .NET 10 (WPF)** z projektem testowym `xUnit` (wbudowane szablony `dotnet new wpf` i `dotnet new xunit`).
2. **Stała lokalizacja i schemat danych:** `%LocalAppData%\NotatnikV2\notatki.json`; tablica obiektów JSON z polami z decyzji `0001` (`Id`, `Title`, `Content`, `CreatedAt`, `UpdatedAt` w formacie ISO 8601 z lokalnym przesunięciem strefy czasowej). Poprawny pusty zbiór zapisany jako `[]` oznacza brak notatek bez błędu.
3. **Bezpieczny zapis i ochrona przy starcie:** zapis przez plik tymczasowy `notatki.json.tmp` wraz z utrzymywaniem kopii zapasowej `notatki.json.bak` przed podmianą docelowego pliku; przy pliku 0-bajtowym, uszkodzonym lub o nieprawidłowej strukturze na starcie program zabezpiecza go jako `notatki.uszkodzony-<znacznik>.json`, informuje użytkowniczkę po polsku i startuje z pustą listą.

## Odrzucone

- **Avalonia UI:** odrzucona w `notatnik-v2`, ponieważ jej szablon nie jest wbudowany lokalnie w zainstalowane SDK .NET 10 i wymagałaby pobierania dodatkowych paczek z sieci.
- **Aplikacja konsolowa (`dotnet new console`):** odrzucona na etapie startowym, bo na tym komputerze bez problemu działa natywne okno WPF (wariant konsolowy zostawiam jako ewentualne wyjście awaryjne zgodnie z lekcją 4e).
- **Zapis bezpośrednio do `notatki.json` w folderze roboczym:** odrzucony, bo przerwanie zapisu może zniszczyć cały plik, a uruchomienie z innego katalogu tworzyłoby rozproszone kopie notatek.

## Skutki

- **Co ta decyzja daje:** zero zewnętrznych zależności NuGet dla aplikacji, szybki start natywnego okna na Windows (`< 2 s`), wbudowane `System.Text.Json` z `UnsafeRelaxedJsonEscaping`, obsługę `Ctrl+S` oraz łatwe testowanie logiki domenowej i zapisu przez `xUnit`.
- **Co ta decyzja ogranicza:** interfejs okienkowy działa wyłącznie na Windows (na tym komputerze jest to środowisko docelowe).

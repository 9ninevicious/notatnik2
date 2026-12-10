# Zadania budowy — 001 Notatnik

Każde zadanie odpowiada dokładnie jednemu małemu commitowi.

---

- [x] **T01** Szkielet solucji .NET 10 (WPF + xUnit) i konfiguracja gita: `.gitignore`, `Notatnik.sln`, `Notatnik/Notatnik.csproj` (`net10.0-windows`, WPF), minimalne `App.xaml(.cs)` i `MainWindow.xaml(.cs)` z tytułem okna „Notatnik” oraz `Notatnik.Tests/Notatnik.Tests.csproj`. *(Podstawa pod `K1`, `K7`.)*
      Gotowe, gdy: `dotnet build Notatnik.sln` i `dotnet test Notatnik.sln` kończą się kodem `0`, `Notatnik.exe` otwiera okno w `< 2 s`, a `git status --short` nie pokazuje `bin/` ani `obj/`. Commit `T01: szkielet solucji WPF i projektu testow`.

- [x] **T02** Model `Notatnik/Models/Notatka.cs` i logika `Notatnik/Services/LogikaNotatnika.cs` wraz z `Notatnik.Tests/LogikaNotatnikaTests.cs`: notatka powitalna („Witamy w Notatniku”), sortowanie malejące po `UpdatedAt`, odrzucanie zapisu przy obu pustych/białych polach, tytuł domyślny „Bez tytułu”, porównywanie faktycznych zmian tytułu/treści, aktualizacja z zachowaniem `Id` i `CreatedAt`, format `dd.mm.rrrr gg:mm` oraz jednolinijkowy skrót treści (lub „Brak treści”). *(Reguły dla `K3`, `K4`, `K5`, `K8`, `K9`.)*
      Gotowe, gdy: `dotnet test Notatnik.sln --filter FullyQualifiedName~LogikaNotatnikaTests` przechodzi w 100% (min. 8 przypadków testowych). Commit `T02: model Notatka i reguly domenowe z testami`.

- [x] **T03** Magazyn `Notatnik/Services/MagazynNotatek.cs` wraz z `Notatnik.Tests/MagazynNotatekTests.cs`: stała ścieżka `%LocalAppData%\NotatnikV2\notatki.json` (plus ścieżka wstrzykiwana w testach), pierwszy start z notatką powitalną, poprawne `[]`, zapis UTF-8 bez `\uXXXX` przez `notatki.json.tmp` i kopię `notatki.json.bak`, zabezpieczanie 0-bajtowego/uszkodzonego/nieprawidłowego pliku jako `notatki.uszkodzony-<znacznik>.json`, polskie komunikaty I/O bez niszczenia oryginalnego pliku. *(Warstwa danych dla `K1`, `K2`, `K6`, `K7`, `K10`.)*
      Gotowe, gdy: `dotnet test Notatnik.sln --filter FullyQualifiedName~MagazynNotatekTests` przechodzi w 100% (pierwszy start, UTF-8 „Żółć gęślą jaźń”, `[]`, uszkodzone pliki, symulowany błąd zapisu, niezależność od katalogu roboczego). Commit `T03: magazyn notatki.json w UTF-8 i ochrona danych`.

- [x] **T04** Układ okna `Notatnik/MainWindow.xaml(.cs)` i `Notatnik/App.xaml(.cs)`: lewa lista notatek (tytuł, `dd.mm.rrrr gg:mm`, krótki podgląd lub „Brak treści”) i prawy edytor (pole tytułu, wielowierszowa treść, przyciski „Nowa notatka”, „Zapisz” + `Ctrl+S`, „Usuń”), wczytanie danych przy starcie z `%LocalAppData%\NotatnikV2\notatki.json`, pusty edytor na starcie z wyłączonym „Usuń”, wybór z listy, polski komunikat przy starcie z uszkodzonym plikiem. *(`K1`, `K7`, część startowa `K10`.)*
      Gotowe, gdy: `dotnet build Notatnik.sln` i `dotnet test Notatnik.sln` kończą się kodem `0`, okno z pustego startu lub z uszkodzonego `notatki.json` otwiera się w `< 2 s` niezależnie od katalogu roboczego. Commit `T04: okno glowne, lista i wczytywanie przy starcie`.

- [x] **T05** Maszyna stanów `Notatnik/Services/StanEdytora.cs` z `Notatnik.Tests/StanEdytoraTests.cs` i obsługa zapisu (`Ctrl+S`) w `MainWindow.xaml(.cs)`: ostrzeżenie przy obu pustych polach (nowa i edytowana), wpisywanie „Bez tytułu” do pola tytułu przy samej treści, utrzymanie wyboru nowej notatki po zapisie, aktualizacja z zachowaniem `Id`/`CreatedAt`, brak podbijania `UpdatedAt` przy zapisie bez zmian, natychmiastowe sortowanie listy, obsługa błędu zapisu komunikatem. *(`K2`, `K3`, `K4`, `K5`, `K8`, część `K9` i `K10`.)*
      Gotowe, gdy: `dotnet test Notatnik.sln --filter FullyQualifiedName~StanEdytoraTests` przechodzi w 100% dla wszystkich ścieżek tworzenia, edycji, walidacji i zapisu bez zmian. Commit `T05: tworzenie, edycja i zapis notatek ze skrotem Ctrl+S`.

- [ ] **T06** Usuwanie notatek i potwierdzenia niezapisanych zmian w `StanEdytora.cs`, `MainWindow.xaml.cs` i `StanEdytoraTests.cs`: polskie pytanie przed usunięciem, natychmiastowe usunięcie z listy i `notatki.json`, utrzymanie `[]` bez odtwarzania powitalnej po usunięciu ostatniej notatki, pytanie z 3 opcjami (Zapisz / Odrzuć / Anuluj) przy zmianie notatki, kliknięciu „Nowa notatka” i zamykaniu okna (z blokadą wyjścia, gdy wybrano „Zapisz” przy pustych polach). *(`K6`, `K9`.)*
      Gotowe, gdy: `dotnet test Notatnik.sln --filter FullyQualifiedName~StanEdytoraTests` przechodzi w 100% dla usuwania do zera i wszystkich ścieżek potwierdzania niezapisanych zmian. Commit `T06: usuwanie notatek i potwierdzenia niezapisanych zmian`.

- [ ] **T07** Testy akceptacyjne `Notatnik.Tests/ScenariuszeAkceptacyjneTests.cs` (`K1`–`K10`, w tym zestaw 50 notatek i blokada zapisu), pomiar czasu uruchomienia okna w konfiguracji `Release` (`< 2 s` bez pliku i z 50 notatkami), przegląd komunikatów UI oraz wpisanie dowodów dla wszystkich kryteriów `K1`–`K10` w `dziennik.md`. *(`K1`–`K10`.)*
      Gotowe, gdy: `dotnet test Notatnik.sln -c Release` przechodzi w 100%, zmierzony czas startu `Notatnik.exe` wynosi `< 2 s`, a w `dziennik.md` są konkretne dowody z poleceń i plików dla każdego `K1`–`K10`. Commit `T07: testy akceptacyjne K1-K10 i dowody w dzienniku`.

# Dziennik projektu Notatnik-v2

## Zadanie 4.5 — Szablon specyfikacji Spec Kit obok `spec.md`

Położyłam szablon `templates/spec-template.md` z GitHub Spec Kit obok mojego pliku [specs/001-notatnik/spec.md](specs/001-notatnik/spec.md). Wypisałam dwie rzeczy, które ma szablon, a których brakowało w mojej specyfikacji, i dla każdej podjęłam decyzję:

1. **Podział wymagań na niezależne historyjki użytkownika z priorytetami (`User Stories` z `Priority: P1/P2/P3`, `Why this priority`, `Independent Test`)**
   - **Co ma szablon, a czego nie ma u mnie:** w Spec Kit sekcja `User Scenarios & Testing` dzieli wymagania na osobne, niezależnie testowalne przyrosty MVP o różnym priorytecie (`P1`, `P2`, `P3`), podczas gdy w moim `spec.md` jest jedna płaska lista `Co robi` (punkty 1–11) i zbiór kryteriów `K1–K7`.
   - **Decyzja: nie dopisywać.**
   - **Powód:** buduję prosty, jednoosobowy notatnik mieszczący się w jednym tygodniu pracy, gdzie wszystkie 11 punktów składa się na jedną spójną pierwszą wersję aplikacji; rozbijanie tego na osobne historyjki P1–P3 z uzasadnieniem priorytetów i opisami niezależnego wdrożenia dodałoby zbędną objętość bez realnej korzyści.

2. **Nagłówek z metadanymi stanu dokumentu (`Created` i `Status`, np. `Draft`)**
   - **Co ma szablon, a czego nie ma u mnie:** szablon Spec Kit na samej górze pod tytułem wyraźnie podaje datę utworzenia oraz status dokumentu (`Status: Draft`), dzięki czemu od razu widać, czy specyfikacja jest gotowa do budowy, czy jeszcze wymaga domknięcia.
   - **Decyzja: dopisać** *(dopisałam te dwie linijki w nagłówku [specs/001-notatnik/spec.md](specs/001-notatnik/spec.md))*.
   - **Powód:** w mojej specyfikacji nadal wisi 6 otwartych decyzji w sekcji `Do ustalenia`, więc jednoznaczny `Status: Szkic` na górze pliku od razu ostrzega czytającą osobę lub agenta w świeżej sesji, że specyfikacja nie jest jeszcze zamrożona do pisania kodu — a zajmuje tylko dwie linijki i nie rozbudowuje dokumentu.

---

## Zadanie 4.6 — Planowanie w edytorze (Antigravity) i porównanie z planem z lekcji 4c

Włączyłam planowanie w Antigravity w świeżej sesji (bez dostępu do `README.md`, folderu `decyzje/` ani historii rozmów) i poprosiłam o plan budowy wyłącznie na podstawie dwóch plików z repozytorium: [konstytucja.md](konstytucja.md) oraz [specs/001-notatnik/spec.md](specs/001-notatnik/spec.md).

Zgodnie z dokumentacją Antigravity opisaną w lekcji 4d edytor wytwarza w osobnym panelu dwa artefakty z czterech plików pętli: **`Implementation Plan`** (odpowiednik `plan.md`) oraz **`Task List`** (odpowiednik `tasks.md`). Nie wytwarza natomiast `konstytucja.md` ani `spec.md` — te dwie części musiałam napisać ręcznie.

### Porównanie wygenerowanego planu z planem wydrukowanym w lekcji 4c

1. **Czy ma te same trzy części (sprawdzenie z konstytucją, pliki, kolejność z kryteriami)?**
   - **Sprawdzenie z konstytucją:** w lekcji 4c `## Sprawdzenie z konstytucją` jest pierwszą sekcją i od razu weryfikuje konkretne punkty konstytucji w formule „spełnia / nie spełnia”. Plan z Antigravity zaczął od streszczenia zasad konstytucji jako listy ograniczeń, a właściwą weryfikację zgodności z punktami 1–7 przeniósł dopiero do tabeli na samym końcu (sekcja 6).
   - **Pliki:** plan z lekcji 4c podaje konkretne nazwy plików docelowej technologii (`Notatnik.csproj`, `MainWindow.axaml`, `NoteFile.cs`, `Note.cs`). Plan z Antigravity również wypisał strukturę plików w podziale na 4 warstwy (`src/domain/`, `src/storage/`, `src/app/`, `src/ui/` oraz `tests/`), ale użył ogólnych nazw z gwiazdkami (`note.*`, `main_window.*`), ponieważ w `konstytucja.md` i `spec.md` nie było informacji o wybranym języku ani bibliotece GUI.
   - **Kolejność z kryteriami:** plan z lekcji 4c ma 5 zwięzłych kroków, a przy każdym od razu w nawiasie wskazuje zamykane kryteria (`K1, K2, K3, K6`, `K5`, `K1–K4`). Plan z Antigravity rozpisał 6 etapów (Etap 0–5), ale w samych krokach budowania (Etapy 1–4) nie dopisał przy każdym punkcie numerów kryteriów `K1–K7` w nawiasach — zebrał je dopiero w osobnym Etapie 5 i końcowej matrycy weryfikacji.

2. **Co edytor dodał (czego nie było w planie z lekcji 4c)?**
   - Dodał **sekcję analizy luk i blokad przed startem** (sekcja 2): wyłapał wszystkie 6 otwartych punktów z `Do ustalenia` (wskazując, które elementy planu blokują) oraz wskazał braki nieokreślone w obu plikach (brak wyboru technologii, brak konkretnych nazw kluczy i formatu daty w `notatki.json`, brak detali UX takich jak długość podglądu treści czy brzmienie notatki powitalnej).
   - Dodał **Etap 0** („Zamknięcie decyzji wejściowych”) oraz **podział architektury na 4 warstwy i rozbudowaną strukturę testów** (`domain`, `storage`, `app`, `acceptance`).
   - Dodał **konkretne propozycje mechanizmów technicznych**, które nie były ustalone w wejściowych plikach (np. `UUID`, zapis atomowy przez `.tmp` + `fsync` + `.bak`, `notatki.uszkodzony.<data>.json`, `dirty flag`, format `ISO 8601`).
   - Dodał **końcową matrycę weryfikacji** kryteriów `K1–K7` i punktów `1–7` konstytucji.

3. **Co edytor pominął (co było w planie z lekcji 4c)?**
   - Pominął **osobną sekcję `Poza planem`** odwołującą się wprost do „Czego nie robi” (ograniczenia zakresu wspomniał tylko ogólnie w streszczeniu konstytucji).
   - Pominął **jawne przypięcie kryteriów `K1–K7` w nawiasach przy każdym kroku kolejności prac**.
   - Pominął **powiązanie planu z kolejnymi commitami w Gicie** (np. osobny pierwszy krok na szablon i pierwszy commit projektu).
   - Pominął wskazanie konkretnych nazw plików technologii docelowej (choć uczciwie zgłosił ten brak jako lukę w dokumentach wejściowych).

4. **Czy zszedł na teren specyfikacji lub konstytucji?**
   - **Tak, częściowo zszedł na teren specyfikacji:** w sekcji 1 streścił wymagania z `spec.md` („co” robi notatnik: układ okna, sortowanie, `Ctrl+S`, obsługa pustej notatki), w sekcji 6 powtórzył kryteria `K1–K7`, a w sekcji 2B zaczął proponować elementy widoczne dla użytkowniczki (np. przykładowy tekst ostrzeżenia `"Wpisz tytuł notatki"` czy tytuł domyślny `"Bez tytułu"`). Z drugiej strony dobrze wyczuł, że otwarte pytania z `Do ustalenia` są własnością specyfikacji i wymagają decyzji przed Etapem 1, zamiast cicho przyjmować jedno rozwiązanie za mnie.
   - **Na teren konstytucji nie zszedł jako autorka nowych zasad** — nie dopisał nowych reguł ogólnych projektu, jedynie streścił istniejące punkty `konstytucja.md` w sekcji 1 zamiast od razu wykonać krótkie sprawdzenie zgodności na początku planu.

---

## Zadanie 4.8 — Dziennik budowy `001-notatnik`

- **2026-12-10 — T01 (szkielet solucji):** Utworzyłam `.gitignore`, `Notatnik.sln`, projekt WPF `Notatnik` (`net10.0-windows`) i `Notatnik.Tests` (`xUnit`). `dotnet build Notatnik.sln` zakończył się 0 błędów i 0 ostrzeżeń; `dotnet test Notatnik.sln` przeszedł (`1/1`); okno z tytułem `Notatnik` otworzyło się w `644 ms` (`< 2 s`).
- **2026-12-10 — T02 (model i logika domenowa):** Utworzyłam `Notatka.cs`, `LogikaNotatnika.cs` oraz `LogikaNotatnikaTests.cs` (usunęłam szablonowe `UnitTest1.cs`). `dotnet test Notatnik.sln --filter FullyQualifiedName~LogikaNotatnikaTests` przeszedł `12/12` w `39 ms`.
- **2026-12-10 — T03 (magazyn i ochrona danych):** Przed implementacją uzupełniłam `spec.md` (`5140f70`) o obsługę wpisów bez tytułu z ręcznej edycji pliku oraz definicję nieprawidłowej struktury. Następnie utworzyłam `MagazynNotatek.cs` i `MagazynNotatekTests.cs`; `dotnet test Notatnik.sln --filter FullyQualifiedName~MagazynNotatekTests` przeszedł `12/12` w `108 ms`.
- **2026-12-10 — T04 (okno główne i start):** Zbudowałam układ dwupanelowy w `MainWindow.xaml(.cs)`. `dotnet build Notatnik.sln` (`0` błędów), `dotnet test Notatnik.sln` (`24/24`). Start z `C:\` utworzył `notatki.json` z notatką powitalną w `493 ms`, a start z `c:\notatnik2` po uszkodzeniu pliku utworzył `notatki.uszkodzony-20261210-085102.json` w `440 ms`.
- **2026-12-10 — T05 (zapis, walidacja i `Ctrl+S`):** Utworzyłam `StanEdytora.cs` i `StanEdytoraTests.cs` oraz podpięłam zapis i `Ctrl+S` w `MainWindow.xaml(.cs)`. `dotnet test Notatnik.sln --filter FullyQualifiedName~StanEdytoraTests` przeszedł `5/5` w `65 ms`; kompilacja bez błędów i ostrzeżeń.
- **2026-12-10 — T06 (usuwanie i niezapisane zmiany):** Dodałam potwierdzanie usunięcia, usuwanie do zera oraz trójopcyjne pytanie przy opuszczeniu zmienionej notatki w `StanEdytora.cs` i `MainWindow.xaml(.cs)` wraz z testami w `StanEdytoraTests.cs`. `dotnet test Notatnik.sln --filter FullyQualifiedName~StanEdytoraTests` przeszedł `7/7` w `82 ms`.

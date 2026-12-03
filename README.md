# Notatnik-v2

Zaczęłam ten projekt od spisania stałych zasad w [konstytucja.md](konstytucja.md) oraz pierwszej decyzji projektowej w [decyzje/0001-format-pliku-notatek.md](decyzje/0001-format-pliku-notatek.md), jeszcze zanim powstała choćby jedna linijka kodu.

## Rozsortowanie dwunastu zdań do czterech miejsc

Rozdzieliłam wszystkie dwanaście zdań między cztery dokumenty: **plik reguł**, **specyfikację**, **konstytucję** i **zapis decyzji**. Dwa zdania oznaczyłam jako celowo dwuznaczne i dopisałam przy nich, od czego zależy właściwe miejsce.

### Plik reguł (jak pracujemy nad kodem i plikami w repozytorium)

- **Metoda nie może być dłuższa niż dwadzieścia linii.** — To wskazówka dotycząca stylu pisania kodu, a nie tego, jak program działa dla użytkowniczki.
- **Nie zmieniaj plików, o które nie było prośby.** — To zasada zachowania dla osoby lub modelu wprowadzającego zmiany w repozytorium.
- **Wszystkie pliki w UTF-8.** *(dwuznaczne)* — Przypisałam je tutaj przy założeniu, że chodzi o pliki z kodem i dokumentacją w projekcie, żeby narzędzia nie psuły polskich znaków. **Od czego zależy odpowiedź:** od tego, o jakich plikach mówimy — jeśli dotyczy plików z kodem w repozytorium, pasuje do **pliku reguł**; jeśli dotyczy plików z notatkami zapisywanymi przez program, powinno trafić do **konstytucji** (albo **zapisu decyzji**, jeśli wybieramy standard zapisu danych).

### Specyfikacja (co robi konkretna funkcja i jak zachowuje się ekran)

- **Kiedy tytuł notatki jest pusty, przycisk zapisu jest nieaktywny.** — Opisuje konkretne zachowanie jednego przycisku i jednej funkcji walidacji.
- **Notatki sortujemy od najnowszej.** — Określa dokładny sposób działania listy notatek w interfejsie.
- **Program uruchamia się w mniej niż dwie sekundy.** *(dwuznaczne)* — Umieściłam je tutaj jako konkretny próg wydajności, który da się zmierzyć przy odbiorze wersji. **Od czego zależy odpowiedź:** od tego, jaką rolę pełni ta granica — jeśli to mierzalne wymaganie do przetestowania w tej wersji, trafia do **specyfikacji**; jeśli to stała zasada projektu chroniąca start przed obciążaniem kolejnymi funkcjami, należy do **konstytucji**.

### Konstytucja (co zostaje prawdą niezależnie od dopisanych funkcji)

- **Program nie wymaga połączenia z internetem.** — Stała obietnica działania offline w każdej przyszłej wersji programu.
- **Program jest dla jednej osoby na jednym komputerze.** — Podstawowe założenie o odbiorczyni, które blokuje rozrost programu w stronę kont i pracy zespołowej.
- **Komunikaty o błędach są po polsku.** — Ogólna zasada dla całej aplikacji, obowiązująca niezależnie od tego, jakie nowe ekrany i funkcje powstaną.
- **Dane nigdy nie opuszczają komputera użytkownika.** — Nienaruszalna zasada prywatności i lokalnego działania całego projektu.

### Zapis decyzji (co wybrałam zamiast innych opcji i dlaczego)

- **Wybraliśmy Markdown zamiast JSON, bo plik ma być czytelny w edytorze.** — Pokazuje wprost wybór jednego rozwiązania zamiast innego oraz jego powód.
- **Zrezygnowaliśmy z wyszukiwania w tej wersji, bo wydłużyłoby tydzień o drugi.** — Zapisuje świadomą rezygnację z funkcji w danym czasie i podaje jej przyczynę.

## Zasada z szablonu konstytucji Spec Kit

W szablonie konstytucji projektu Spec Kit znalazłam przykładową zasadę **„II. CLI Interface”**: *każda biblioteka ma udostępniać swoje funkcje przez wiersz poleceń (CLI), przyjmować dane przez standardowe wejście lub argumenty, wypisywać wynik na standardowe wyjście, błędy na wyjście błędów oraz wspierać zarówno format JSON, jak i czytelny dla człowieka*.

Dla prostego notatnika okienkowego dla jednej osoby ta zasada byłaby bez sensu, bo zmuszałaby do budowania obsługi terminala, strumieni tekstowych i JSON-a dla programu, z którego korzysta się wyłącznie w oknie aplikacji na własnym komputerze.

## Źródła

- Szablon konstytucji Spec Kit: [templates/constitution-template.md](https://github.com/github/spec-kit/blob/main/templates/constitution-template.md) (data odczytania: 26.11.2026)

---

## Zadanie 4.3 — Specyfikacja notatnika i jej pierwszy czytelnik

Po napisaniu pierwszej wersji [specs/001-notatnik/spec.md](specs/001-notatnik/spec.md) oddałam konstytucję i specyfikację do przeglądu w świeżej sesji agenta (bez wcześniejszej rozmowy i pozostałych plików). Po uwagach recenzenta usunęłam ze specyfikacji wycieki nazw technicznych pól i szczegółów implementacyjnych, ujednoliciłam opis zachowania po zapisie, usunięciu i starcie oraz doprecyzowałam otwarte pytania w sekcji **Do ustalenia**.

### Pięć zdań przepisanych na kryteria akceptacji

1. **Program obsługuje polskie znaki.**
   - **Kryterium:** Kiedy utworzę nową notatkę z tytułem „Żółć gęślą jaźń” i treścią „Zażółć żółć ąćęłńóśźż”, a następnie ją zapiszę, to ten dokładny tekst z polskimi znakami widać od razu na liście w programie i po otwarciu `notatki.json` w edytorze tekstu, bez zniekształceń ani zastępczych kodów znaków.
   - **Sprawdzenie:** Dodać i zapisać taką notatkę, obejrzeć wpis na liście w programie i otworzyć `notatki.json` w edytorze tekstu w UTF-8.

2. **Lista notatek jest zawsze aktualna.**
   - **Kryterium:** Kiedy mam zapisane trzy notatki i dodam czwartą, a potem zmienię treść najstarszej z nich lub usunę jedną z listy (także skrótem `Ctrl+S` przy zapisie), to po każdej operacji lista od razu się odświeża i ustawia ostatnio zapisaną notatkę na samej górze (malejąco według daty modyfikacji) lub usuwa skasowany wpis.
   - **Sprawdzenie:** Zapisać trzy notatki kolejno, wyedytować najstarszą, a następnie usunąć jedną z notatek i po każdej operacji sprawdzić kolejność oraz zawartość listy bez restartowania programu.

3. **Zapis jest bezpieczny.**
   - **Nie da się przepisać bez podjęcia decyzji:** samo hasło „zapis jest bezpieczny” nie mówi, przed czym i w jaki sposób program ma chronić dane ani co ma zrobić w chwili awarii. Trzeba najpierw zdecydować:
     1. w jaki sposób chronić istniejący plik `notatki.json` przed utratą danych przy przerwaniu zapisu lub zablokowaniu pliku przez inny program (np. czy program ma utrzymywać kopię zapasową sprzed zapisu) oraz jaki prosty polski komunikat ma się wtedy wyświetlić,
     2. co program ma zrobić przy starcie, gdy istniejący plik `notatki.json` jest pusty albo uszkodzony, aby nie nadpisać go bez ostrzeżenia.
   - Przeniosłam obie decyzje do sekcji **Do ustalenia** w [specs/001-notatnik/spec.md](specs/001-notatnik/spec.md).

4. **Pusta notatka nie jest zapisywana.**
   - **Kryterium:** Kiedy rozpocznę nową notatkę i spróbuję zapisać ją z pustymi polami tytułu i treści (lub samymi spacjami), to program pokazuje w oknie prosty polski komunikat ostrzegawczy, nie dodaje pustego wpisu do listy i nie zmienia zawartości pliku `notatki.json`.
   - **Sprawdzenie:** Kliknąć rozpoczęcie nowej notatki, wpisać same spacje lub zostawić puste pola, wywołać zapis i sprawdzić komunikat w programie, listę oraz treść pliku `notatki.json`.
   - **Dodatkowa decyzja do rozstrzygnięcia:** Jeśli za „pustą” miałaby uchodzić także notatka z wpisaną treścią, ale bez tytułu, trzeba jeszcze zdecydować, czy program ma blokować zapis (albo dezaktywować przycisk zapisu), czy automatycznie nadawać tytuł domyślny (np. „Bez tytułu”) — przeniosłam to pytanie do **Do ustalenia** w [specs/001-notatnik/spec.md](specs/001-notatnik/spec.md).

5. **Program działa po ponownym uruchomieniu.**
   - **Kryterium:** Kiedy zapiszę nową notatkę, zmienię inną i zamknę program, a potem uruchomię go ponownie, to okno otwiera się w mniej niż 2 sekundy i lista wczytuje z `notatki.json` dokładnie te same notatki (tytuły, treści, daty) oraz w tej samej kolejności.
   - **Sprawdzenie:** Wykonać zapis i edycję, zamknąć program, uruchomić ponownie mierząc czas otwarcia okna i porównać listę z zawartością `notatki.json`.

### Rozsortowanie promptu z pokazu do czterech plików

Przeanalizowałam prompt z pokazu z lekcji 2a (aplikacja „Fiszki”) i podzieliłam jego zapisy między cztery pliki pętli SDD:

#### 1. Konstytucja (co jest zawsze prawdą o aplikacji i czego nie wolno zmieniać)
- `Build a desktop flashcard application called "Fiszki" for learning vocabulary.` *(ogólne przeznaczenie i tożsamość programu)*
- `C# on .NET 8, WPF, Windows.` *(stały stos technologiczny z zastrzeżeniem „Stack — fixed, do not change it”)*
- `No external NuGet packages unless you decide one is truly necessary.` *(stałe ograniczenie zależności)*
- `8. All UI text is in Polish, with correct diacritics (ą ć ę ł ń ó ś ź ż), wherever Polish spelling requires them.` *(stała zasada językowa całego interfejsu)*
- `Do not ask questions. When something is unspecified, decide yourself and record the decision in DECISIONS.md in the project directory — one line per decision, each naming the alternative you rejected.` *(zasada pracy nad projektem — formalnie na styku konstytucji procesu i pliku reguł)*

#### 2. Specyfikacja — `spec.md` (co robi aplikacja, wymagania i kryteria)
- `1. The user can create decks (for example "Angielski — unit 3") and delete them. In the Polish UI a deck is called "zestaw" (plural "zestawy") — do not use the word "talia".`
- `2. Inside a deck the user can add, edit and delete cards. A card has a front (question) and a back (answer).`
- `3. Review mode: the app shows the front of a card and a text box where the user types the answer. Next to it is a "Sprawdź" button, which is disabled until the user has typed something. After "Sprawdź" the app shows the correct back and says whether the typed answer matched... Then the user marks the card "Umiem" or "Nie umiem". Cards marked "Nie umiem" must come back sooner than cards marked "Umiem".` *(części pozostawione jako „you decide” — surowość porównywania odpowiedzi oraz dokładny odstęp czasu powrotu kart — to odpowiednik sekcji „Do ustalenia”)*
- `4. Everything persists between runs of the application.` *(część „Storage format and location — you decide” była kolejnym niezamkniętym pytaniem „Do ustalenia”)*
- `5. The list of decks shows, for each deck, how many cards are due for review today.`
- `6. On first run the app must not start empty: create three example decks, each pre-filled with a few sample cards, so there is something to try immediately. Seed them only when no saved data exists yet.`
- `7. The app has an "Instrukcja" button. It shows, in Polish, a short guide: how to use the app and how the review scheduling logic works (when a card comes back after "Umiem" and after "Nie umiem").`

#### 3. Plan — `plan.md` (jak to zbudować: struktura plików, kolejność i architektura)
- `Create the project in the current directory (it is already created and empty). The project name is Fiszki.` *(jedyna wskazówka organizacyjna projektu)*
- Brak w prompcie właściwego planu: nie ma listy plików i klas do utworzenia, podziału na warstwy, ustalonej architektury zapisu danych ani kolejności kroków budowy powiązanej z wymaganiami.

#### 4. Zadania — `tasks.md` (małe kroki i ich własne „gotowe, gdy”)
- `The task is done when dotnet build finishes with no errors and dotnet run starts the application. Verify this yourself before you finish; you may close the window afterwards.` *(jedno końcowe kryterium odbioru całości)*
- `At the end, write README.md in Polish: how to run the application, and what you did not manage to do.` *(końcowy krok dokumentacyjny)*
- Brak w prompcie podziału na kolejne małe zadania (po jednym commicie na krok), z własnym warunkiem „gotowe, gdy” dla każdego etapu.

*(Brakujące jedno zdanie o tym, którego pliku prompt nie miał wcale i co to kosztowało, sądząc po plikach `DECISIONS.md` trzech agentów — uzupełnię po przejrzeniu treści tych trzech plików `DECISIONS.md`.)*

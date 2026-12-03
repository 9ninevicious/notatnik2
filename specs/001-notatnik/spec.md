# 001 — Notatnik: tworzenie, przeglądanie, edycja i usuwanie notatek

## Cel

Jedna osoba szybko zapisuje notatki na własnym komputerze, wraca do nich po czasie, poprawia je i usuwa niepotrzebne wpisy bez konieczności ręcznego edytowania pliku z danymi.

## Dla kogo

Dla jednej użytkowniczki pracującej lokalnie i offline na jednym komputerze, która pisze i porządkuje krótkie notatki po polsku.

## Co robi

1. Program wyświetla listę zapisanych notatek posortowaną malejąco według daty ostatniej modyfikacji (najnowsza lub ostatnio zmieniona notatka znajduje się na górze), pokazując przy każdym wpisie tytuł, sformatowaną datę modyfikacji oraz krótki podgląd treści.
2. Program wyświetla obszar edycji z polami na tytuł i treść notatki, przyciskiem rozpoczęcia nowej notatki, przyciskiem zapisu (obsługiwanym też skrótem klawiszowym zapisu) oraz przyciskiem usunięcia wybranej notatki.
3. Wybranie notatki z listy wczytuje jej tytuł i treść do edycji; zapisanie zmian aktualizuje tę samą notatkę oraz jej datę modyfikacji, zachowując datę utworzenia i identyfikator.
4. Rozpoczęcie nowej notatki czyści pola edycji; zapisanie tworzy nowy wpis z unikalnym identyfikatorem oraz bieżącą datą utworzenia i modyfikacji.
5. Wszystkie notatki są przechowywane w pojedynczym pliku `notatki.json` w kodowaniu UTF-8 z wcięciami i czytelnymi polskimi znakami, zgodnie z decyzją [0001](../../decyzje/0001-format-pliku-notatek.md), gdzie każda notatka ma pola `Id`, `Title`, `Content`, `CreatedAt` i `UpdatedAt`.
6. Po każdym zapisie lub usunięciu notatki lista oraz plik `notatki.json` od razu pokazują aktualny stan zbioru.
7. Pusta notatka (gdy zarówno tytuł, jak i treść są puste lub zawierają same białe znaki) nie jest zapisywana do pliku `notatki.json`, a program wyświetla po polsku czytelny komunikat.
8. Gdy przy pierwszym uruchomieniu plik `notatki.json` nie istnieje, program tworzy go automatycznie z jedną powitalną notatką demonstracyjną i wyświetla ją na liście.
9. Wszystkie etykiety, podpowiedzi i komunikaty w programie są napisane po polsku z poprawnymi polskimi znakami.

## Czego nie robi

- Nie wyszukuje i nie filtruje notatek — w tej wersji cała lista jest przeglądana bezpośrednio.
- Nie zakłada kont, logowania ani pracy wielu osób.
- Nie łączy się z internetem, nie synchronizuje notatek z chmurą i nie wysyła żadnych danych poza komputer użytkowniczki.
- Nie obsługuje formatowania tekstu (pogrubień, obrazków, załączników) ani tagów i folderów.
- Nie obsługuje wielu osobnych plików z notatkami ani wyboru własnej ścieżki pliku przez użytkowniczkę.

## Kryteria akceptacji

K1. Kiedy uruchomię program w środowisku bez pliku `notatki.json`, to program uruchamia się w mniej niż 2 sekundy, tworzy plik `notatki.json` z dokładnie jedną notatką powitalną i pokazuje ją na liście.
Sprawdzenie: usunąć plik `notatki.json`, uruchomić program mierząc czas do pojawienia się okna, sprawdzić listę oraz otworzyć utworzony plik `notatki.json`.

K2. Kiedy utworzę nową notatkę z tytułem „Żółć gęślą jaźń” i treścią „Zażółć żółć ąćęłńóśźż”, a następnie ją zapiszę, to ten dokładny tekst z polskimi znakami widać od razu na liście w programie i w pliku `notatki.json` bez kodów typu `\uXXXX` ani zniekształceń.
Sprawdzenie: dodać i zapisać taką notatkę, obejrzeć wpis na liście w programie i otworzyć `notatki.json` w edytorze tekstu w UTF-8.

K3. Kiedy mam już kilka notatek i zapiszę nową notatkę albo zmienię treść starszej notatki, to lista od razu się odświeża i ustawia najnowszą lub właśnie zmienioną notatkę na samej górze (malejąco po `UpdatedAt`).
Sprawdzenie: zapisać trzy notatki kolejno, następnie wyedytować najstarszą z nich i sprawdzić kolejność na liście oraz pola `UpdatedAt` w `notatki.json`.

K4. Kiedy wybiorę istniejącą notatkę, zmienię jej tytuł lub treść i zapiszę zmiany, to jej `Id` oraz `CreatedAt` pozostają bez zmian, a zmieniają się tylko `Title`, `Content` i `UpdatedAt`.
Sprawdzenie: zanotować `Id` i `CreatedAt` notatki z `notatki.json`, zapisać edycję tej notatki w programie i porównać pola w `notatki.json`.

K5. Kiedy spróbuję zapisać notatkę z pustymi polami tytułu i treści (lub z samymi spacjami), to program wyświetla polski komunikat ostrzegawczy, nie dodaje pustego wpisu do listy i nie modyfikuje pliku `notatki.json`.
Sprawdzenie: kliknąć utworzenie nowej notatki, wpisać same spacje lub zostawić puste pola, wywołać zapis i sprawdzić komunikat w programie oraz czas modyfikacji i zawartość `notatki.json`.

K6. Kiedy wybiorę istniejącą notatkę i użyję przycisku usunięcia, to notatka znika od razu z listy oraz z pliku `notatki.json`, a pozostałe notatki zostają nienaruszone.
Sprawdzenie: przy co najmniej dwóch zapisanych notatkach usunąć jedną, sprawdzić listę oraz zawartość `notatki.json`.

K7. Kiedy zapiszę nową notatkę, zmienię inną i zamknę program, a potem uruchomię go ponownie, to lista wczytuje z `notatki.json` dokładnie te same notatki (tytuły, treści, daty) i w tej samej kolejności.
Sprawdzenie: wykonać zapis i edycję, zamknąć program, uruchomić ponownie i porównać listę w oknie z `notatki.json`.

## Do ustalenia

- [DO USTALENIA] Zapis jest bezpieczny: jak program ma chronić istniejący plik `notatki.json` przed uszkodzeniem lub utratą wszystkich notatek w razie przerwania zapisu albo gdy plik jest w chwili zapisu zablokowany przez inny program (np. zapis do pliku tymczasowego z podmianą, kopia zapasowa czy sam komunikat błędu)?
- [DO USTALENIA] Co ma zrobić program przy starcie, gdy plik `notatki.json` istnieje, ale ma uszkodzoną składnię JSON (np. po ręcznej edycji): czy ma wyświetlić polski komunikat i nie nadpisywać uszkodzonego pliku, czy utworzyć jego kopię i zacząć od nowa?
- [DO USTALENIA] Co ma się stać, gdy treść notatki jest wpisana, ale pole tytułu jest puste: czy przycisk zapisu ma być nieaktywny / wyświetlać błąd i blokować zapis, czy program ma automatycznie nadać tytuł domyślny (np. „Bez tytułu”)?
- [DO USTALENIA] W jakim dokładnie stałym miejscu na dysku ma leżeć plik `notatki.json` (np. zawsze w stałym katalogu danych użytkowniczki albo zawsze obok pliku wykonywalnego), żeby wyeliminować niejednoznaczne szukanie pliku z Budowy 2?

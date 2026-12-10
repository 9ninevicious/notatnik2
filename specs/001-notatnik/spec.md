# 001 — Notatnik: tworzenie, przeglądanie, edycja i usuwanie notatek

**Utworzono:** 03.12.2026  
**Status:** Szkic (6 otwartych pytań w sekcji „Do ustalenia” przed planowaniem finalnej budowy)

## Cel

Jedna osoba szybko zapisuje notatki na własnym komputerze, wraca do nich po czasie, poprawia je i usuwa niepotrzebne wpisy bez konieczności ręcznego edytowania pliku z danymi.

## Dla kogo

Dla jednej użytkowniczki pracującej lokalnie i offline na jednym komputerze, która pisze i porządkuje krótkie notatki po polsku.

## Co robi

1. Program wyświetla okno podzielone na listę zapisanych notatek oraz obszar edycji wybranej lub nowej notatki.
2. Lista notatek jest posortowana malejąco według daty ostatniej modyfikacji (najnowsza lub ostatnio zmieniona notatka znajduje się na górze); każdy element listy pokazuje tytuł, datę i godzinę modyfikacji w czytelnej polskiej formie (np. `dd.mm.rrrr gg:mm`) oraz krótki podgląd treści (a gdy treść jest pusta — krótki polski opis braku treści).
3. Obszar edycji zawiera pole na tytuł, wielowierszowe pole na treść, przycisk rozpoczęcia nowej notatki, przycisk zapisu (obsługiwany też skrótem klawiszowym `Ctrl+S`) oraz przycisk usunięcia wybranej notatki.
4. Wybranie notatki z listy wczytuje jej tytuł i treść do edycji; zapisanie zmian aktualizuje tę samą notatkę oraz jej datę modyfikacji, zachowując jej unikalny identyfikator i pierwotną datę utworzenia.
5. Rozpoczęcie nowej notatki odznacza bieżący wybór na liście, czyści pola tytułu i treści oraz wyłącza możliwość usunięcia do czasu wybrania lub zapisania notatki.
6. Po zapisaniu nowej notatki pozostaje ona wybrana na liście i w edytorze, dzięki czemu kolejne zapisy aktualizują tę samą notatkę zamiast tworzyć duplikat.
7. Wszystkie notatki są przechowywane lokalnie w jednym pliku `notatki.json` w kodowaniu UTF-8 z czytelnymi polskimi znakami; każda notatka zapisuje unikalny identyfikator, tytuł, treść, datę utworzenia oraz datę ostatniej modyfikacji.
8. Po każdym zapisie lub usunięciu notatki lista w oknie i plik `notatki.json` od razu pokazują aktualny stan zbioru; usunięcie wszystkich notatek pozostawia pustą listę (bez odtwarzania notatki powitalnej przy kolejnym starcie, dopóki plik `notatki.json` istnieje).
9. Gdy jednocześnie tytuł i treść są puste (lub zawierają same białe znaki), pusta notatka nie jest zapisywana do pliku `notatki.json`, a program pokazuje w oknie prosty polski komunikat.
10. Gdy przy pierwszym uruchomieniu plik `notatki.json` jeszcze nie istnieje, program tworzy go automatycznie z jedną polską notatką powitalną i pokazuje ją na liście.
11. Wszystkie etykiety, podpowiedzi i komunikaty w oknie są napisane po polsku w prostym języku (bez technicznego żargonu), z poprawnymi polskimi znakami.

## Czego nie robi

- Nie wyszukuje i nie filtruje notatek — w tej wersji cała lista jest przeglądana bezpośrednio.
- Nie zakłada kont, logowania ani pracy wielu osób.
- Nie łączy się z internetem, nie synchronizuje notatek z chmurą i nie wysyła żadnych danych poza komputer użytkowniczki.
- Nie obsługuje formatowania tekstu (pogrubień, obrazków, załączników) ani tagów i folderów.
- Nie obsługuje wielu osobnych plików z notatkami ani wyboru własnej ścieżki pliku przez użytkowniczkę.
- Nie śledzi na żywo zewnętrznych zmian pliku podczas działania programu — wczytuje dane przy uruchomieniu.

## Kryteria akceptacji

K1. Kiedy uruchomię program pierwszy raz w środowisku bez pliku `notatki.json`, to okno otwiera się w mniej niż 2 sekundy, tworzy plik `notatki.json` z dokładnie jedną notatką powitalną i pokazuje ją na liście.
Sprawdzenie: usunąć plik `notatki.json`, uruchomić program mierząc czas do pojawienia się okna, sprawdzić listę oraz otworzyć utworzony plik `notatki.json` w edytorze tekstu.

K2. Kiedy utworzę nową notatkę z tytułem „Żółć gęślą jaźń” i treścią „Zażółć żółć ąćęłńóśźż”, a następnie ją zapiszę, to ten dokładny tekst z polskimi znakami widać od razu na liście w programie i po otwarciu `notatki.json` w edytorze tekstu, bez zniekształceń ani zastępczych kodów znaków.
Sprawdzenie: dodać i zapisać taką notatkę, obejrzeć wpis na liście w programie i otworzyć `notatki.json` w edytorze tekstu w UTF-8.

K3. Kiedy mam zapisane trzy notatki i dodam czwartą, a potem zmienię treść najstarszej z nich i zapiszę zmiany (również skrótem `Ctrl+S`), to po każdej operacji lista od razu się odświeża i ustawia ostatnio zapisaną notatkę na samej górze (malejąco według daty modyfikacji).
Sprawdzenie: zapisać trzy notatki kolejno, następnie wyedytować najstarszą i po każdym zapisie sprawdzić kolejność na liście bez restartowania programu.

K4. Kiedy wybiorę istniejącą notatkę, zmienię jej tytuł lub treść i zapiszę zmiany, to na liście widać nowy tytuł, podgląd treści i zaktualizowaną datę modyfikacji, a w pliku `notatki.json` liczba zapisanych notatek się nie zwiększa i pierwotna data utworzenia tej notatki pozostaje bez zmian.
Sprawdzenie: przed edycją policzyć wpisy i zanotować datę utworzenia wybranej notatki w `notatki.json`, zapisać zmianę w programie i porównać liczbę wpisów oraz obie daty.

K5. Kiedy rozpocznę nową notatkę i spróbuję zapisać ją z pustymi polami tytułu i treści (lub samymi spacjami), to program pokazuje w oknie prosty polski komunikat ostrzegawczy, nie dodaje pustego wpisu do listy i nie zmienia zawartości pliku `notatki.json`.
Sprawdzenie: kliknąć rozpoczęcie nowej notatki, wpisać same spacje lub zostawić puste pola, wywołać zapis i sprawdzić komunikat w programie, listę oraz treść pliku `notatki.json`.

K6. Kiedy mam co najmniej dwie notatki, wybiorę jedną z nich i ją usunę, a następnie usunę też ostatnią notatkę i uruchomię program ponownie, to po każdym usunięciu wpis od razu znika z listy i z `notatki.json`, a po restarcie z pustym plikiem lista pozostaje pusta i notatka powitalna nie tworzy się ponownie.
Sprawdzenie: przy dwóch notatkach usunąć jedną i sprawdzić listę oraz `notatki.json`; potem usunąć drugą, zrestartować program i sprawdzić pustą listę.

K7. Kiedy zapiszę nową notatkę, zmienię inną i zamknę program, a potem uruchomię go ponownie (także przy kilkudziesięciu zapisanych notatkach), to okno otwiera się w mniej niż 2 sekundy i lista wczytuje z `notatki.json` dokładnie te same notatki (tytuły, treści, daty) oraz w tej samej kolejności.
Sprawdzenie: wykonać zapis i edycję, zamknąć program, uruchomić ponownie mierząc czas otwarcia okna i porównać listę z zawartością `notatki.json`.

## Do ustalenia

- [DO USTALENIA] **Bezpieczny zapis i ochrona istniejących danych:** zgodnie z konstytucją błąd zapisu nie może prowadzić do utraty dotychczasowych notatek — w jaki sposób program ma chronić istniejący plik `notatki.json` podczas zapisu (np. czy ma utrzymywać kopię zapasową sprzed zapisu) oraz jaki prosty polski komunikat ma pokazać, gdy zapis nie może dojść do skutku (np. gdy plik jest zablokowany przez inny program)?
- [DO USTALENIA] **Nieczytelny lub pusty plik przy starcie:** co ma zrobić program przy uruchomieniu, gdy plik `notatki.json` istnieje, ale jest pusty albo uszkodzony (np. po ręcznej edycji): jak zabezpieczyć uszkodzony plik przed nadpisaniem, czy i jak pozwolić użytkowniczce dalej notować oraz jaki prosty polski komunikat bez technicznego żargonu wyświetlić?
- [DO USTALENIA] **Pusty tytuł przy wpisanej treści:** co ma się stać, gdy treść notatki jest wpisana, ale pole tytułu jest puste — czy zapis ma być zablokowany (lub przycisk zapisu nieaktywny) z polskim ostrzeżeniem o wymaganym tytule, czy program ma automatycznie nadać tytuł domyślny (np. „Bez tytułu”)?
- [DO USTALENIA] **Stała lokalizacja pliku `notatki.json`:** w jednym, stałym miejscu na dysku program ma tworzyć i otwierać plik `notatki.json` (np. stały folder danych użytkowniczki albo folder uruchomienia programu), aby start z innego katalogu nigdy nie tworzył drugiej, osobnej kopii notatek?
- [DO USTALENIA] **Potwierdzanie usunięcia i niezapisane zmiany:** czy usunięcie notatki ma następować od razu po kliknięciu przycisku usunięcia, czy po potwierdzeniu przez użytkowniczkę; oraz co ma się stać z niezapisanymi zmianami w edytorze przy przejściu do innej notatki, rozpoczęciu nowej notatki lub zamknięciu okna?
- [DO USTALENIA] **Zapis bez zmian i stan początkowy edytora:** czy zapisanie wybranej notatki bez wprowadzenia żadnych zmian w tytule i treści ma aktualizować jej datę modyfikacji (i przesuwać ją na górę listy), czy pozostawiać ją bez zmian; oraz czy przy starcie z istniejącymi notatkami najnowsza notatka ma być od razu wczytana do edytora, czy edytor ma czekać pusty na nową notatkę?

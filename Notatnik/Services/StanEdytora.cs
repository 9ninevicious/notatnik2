using Notatnik.Models;

namespace Notatnik.Services;

/// <summary>
/// Wynik operacji zapisu z edytora.
/// </summary>
public sealed record WynikZapisu(
    bool Powodzenie,
    bool ZmienionoDane,
    Notatka? AktywnaNotatka,
    string? Komunikat);

/// <summary>
/// Wynik operacji usunięcia wybranej notatki.
/// </summary>
public sealed record WynikUsuniecia(bool Powodzenie, string? Komunikat);

/// <summary>
/// Decyzja użytkowniczki przy próbie opuszczenia edytora z niezapisanymi zmianami.
/// </summary>
public enum DecyzjaNiezapisanychZmian
{
    Zapisz,
    Odrzuc,
    Anuluj
}

/// <summary>
/// Zarządza bieżącą listą notatek, wyborem w edytorze, usuwaniem oraz bezpiecznym zapisem zmian.
/// </summary>
public sealed class StanEdytora
{
    private readonly MagazynNotatek _magazyn;
    private List<Notatka> _notatki = [];

    public StanEdytora(MagazynNotatek magazyn)
    {
        _magazyn = magazyn;
    }

    public IReadOnlyList<Notatka> Notatki => _notatki;
    public Notatka? WybranaNotatka { get; private set; }
    public bool CzyMoznaUsunac => WybranaNotatka is not null;

    public WynikOdczytu WczytajPrzyStarcie(DateTimeOffset teraz)
    {
        var wynik = _magazyn.WczytajLubUtworz(teraz);
        _notatki = LogikaNotatnika.SortujMalejaco(wynik.Notatki);
        WybranaNotatka = null;
        return wynik;
    }

    public void RozpocznijNowa()
    {
        WybranaNotatka = null;
    }

    public Notatka? Wybierz(Guid id)
    {
        WybranaNotatka = _notatki.FirstOrDefault(n => n.Id == id);
        return WybranaNotatka;
    }

    public bool CzySaNiezapisaneZmiany(string? biezacyTytul, string? biezacaTresc) =>
        LogikaNotatnika.CzySaZmiany(WybranaNotatka, biezacyTytul, biezacaTresc);

    public WynikZapisu Zapisz(string? tytul, string? tresc, DateTimeOffset teraz)
    {
        if (LogikaNotatnika.CzyPustaNotatka(tytul, tresc))
        {
            return new WynikZapisu(
                Powodzenie: false,
                ZmienionoDane: false,
                AktywnaNotatka: WybranaNotatka,
                Komunikat: "Wpisz tytuł lub treść, aby zapisać notatkę.");
        }

        var kopiaIstniejacej = WybranaNotatka is null
            ? null
            : new Notatka
            {
                Id = WybranaNotatka.Id,
                Title = WybranaNotatka.Title,
                Content = WybranaNotatka.Content,
                CreatedAt = WybranaNotatka.CreatedAt,
                UpdatedAt = WybranaNotatka.UpdatedAt
            };

        var (zapisywana, zmieniono) = LogikaNotatnika.ZapiszWpis(kopiaIstniejacej, tytul, tresc, teraz);

        if (!zmieniono)
        {
            return new WynikZapisu(
                Powodzenie: true,
                ZmienionoDane: false,
                AktywnaNotatka: WybranaNotatka,
                Komunikat: null);
        }

        var kandydatLista = _notatki
            .Where(n => n.Id != zapisywana.Id)
            .Append(zapisywana)
            .ToList();
        var posortowana = LogikaNotatnika.SortujMalejaco(kandydatLista);

        var blad = _magazyn.Zapisz(posortowana);
        if (blad is not null)
        {
            return new WynikZapisu(
                Powodzenie: false,
                ZmienionoDane: false,
                AktywnaNotatka: WybranaNotatka,
                Komunikat: blad);
        }

        _notatki = posortowana;
        WybranaNotatka = zapisywana;
        return new WynikZapisu(
            Powodzenie: true,
            ZmienionoDane: true,
            AktywnaNotatka: WybranaNotatka,
            Komunikat: null);
    }

    public WynikUsuniecia UsunWybrana()
    {
        if (WybranaNotatka is null)
        {
            return new WynikUsuniecia(false, "Wybierz notatkę do usunięcia.");
        }

        var kandydat = _notatki
            .Where(n => n.Id != WybranaNotatka.Id)
            .ToList();

        var blad = _magazyn.Zapisz(kandydat);
        if (blad is not null)
        {
            return new WynikUsuniecia(false, blad);
        }

        _notatki = kandydat;
        WybranaNotatka = null;
        return new WynikUsuniecia(true, null);
    }

    /// <summary>
    /// Sprawdza niezapisane zmiany przed opuszczeniem edytora; zwraca true, jeśli można kontynuować przejście.
    /// </summary>
    public bool SprobujOpuscicEdytor(
        string? biezacyTytul,
        string? biezacaTresc,
        Func<DecyzjaNiezapisanychZmian> zapytajUzytkowniczke,
        DateTimeOffset teraz,
        out string? komunikat,
        out bool zapisanoZmiany)
    {
        komunikat = null;
        zapisanoZmiany = false;

        if (!CzySaNiezapisaneZmiany(biezacyTytul, biezacaTresc))
        {
            return true;
        }

        return zapytajUzytkowniczke() switch
        {
            DecyzjaNiezapisanychZmian.Anuluj => false,
            DecyzjaNiezapisanychZmian.Odrzuc => true,
            DecyzjaNiezapisanychZmian.Zapisz => WykonajZapisPrzedOpuszczeniem(
                biezacyTytul,
                biezacaTresc,
                teraz,
                out komunikat,
                out zapisanoZmiany),
            _ => false
        };
    }

    private bool WykonajZapisPrzedOpuszczeniem(
        string? biezacyTytul,
        string? biezacaTresc,
        DateTimeOffset teraz,
        out string? komunikat,
        out bool zapisanoZmiany)
    {
        var wynik = Zapisz(biezacyTytul, biezacaTresc, teraz);
        komunikat = wynik.Komunikat;
        zapisanoZmiany = wynik.Powodzenie && wynik.ZmienionoDane;
        return wynik.Powodzenie;
    }
}

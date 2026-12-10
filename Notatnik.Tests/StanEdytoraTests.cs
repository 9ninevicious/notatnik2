using System.IO;
using Notatnik.Services;

namespace Notatnik.Tests;

public sealed class StanEdytoraTests : IDisposable
{
    private readonly string _katalog;
    private readonly string _sciezka;

    public StanEdytoraTests()
    {
        _katalog = Path.Combine(Path.GetTempPath(), $"StanEdytoraTests_{Guid.NewGuid():N}");
        Directory.CreateDirectory(_katalog);
        _sciezka = Path.Combine(_katalog, "notatki.json");
    }

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(_katalog))
            {
                Directory.Delete(_katalog, recursive: true);
            }
        }
        catch
        {
            // Sprzątanie katalogu tymczasowego w testach.
        }
    }

    [Fact]
    public void Zapisz_NowaNotatkaZostajeWybranaIKolejnyZapisJaAktualizuje()
    {
        var stan = new StanEdytora(new MagazynNotatek(_sciezka));
        var t0 = new DateTimeOffset(2026, 12, 10, 8, 0, 0, TimeSpan.FromHours(1));
        stan.WczytajPrzyStarcie(t0);

        var pierwszy = stan.Zapisz("Zakupy", "mleko", t0.AddMinutes(1));
        Assert.True(pierwszy.Powodzenie);
        Assert.True(pierwszy.ZmienionoDane);
        Assert.NotNull(pierwszy.AktywnaNotatka);
        Assert.True(stan.CzyMoznaUsunac);
        Assert.Equal(2, stan.Notatki.Count);

        var idNowej = pierwszy.AktywnaNotatka!.Id;
        var drugi = stan.Zapisz("Zakupy", "mleko i chleb", t0.AddMinutes(2));
        Assert.True(drugi.Powodzenie);
        Assert.Equal(2, stan.Notatki.Count);
        Assert.Equal(idNowej, drugi.AktywnaNotatka!.Id);
        Assert.Equal(t0.AddMinutes(1), drugi.AktywnaNotatka.CreatedAt);
        Assert.Equal(t0.AddMinutes(2), drugi.AktywnaNotatka.UpdatedAt);
    }

    [Fact]
    public void Zapisz_PusteLubBialePolaOdrzuconeBezZmianyPliku()
    {
        var stan = new StanEdytora(new MagazynNotatek(_sciezka));
        var t0 = DateTimeOffset.Now;
        stan.WczytajPrzyStarcie(t0);
        var przed = File.ReadAllText(_sciezka);

        var wynikNowa = stan.Zapisz("   ", "\t\r\n", t0.AddMinutes(1));
        Assert.False(wynikNowa.Powodzenie);
        Assert.False(string.IsNullOrWhiteSpace(wynikNowa.Komunikat));
        Assert.Equal(przed, File.ReadAllText(_sciezka));

        stan.Wybierz(stan.Notatki[0].Id);
        var wynikEdycja = stan.Zapisz("", "   ", t0.AddMinutes(2));
        Assert.False(wynikEdycja.Powodzenie);
        Assert.False(string.IsNullOrWhiteSpace(wynikEdycja.Komunikat));
        Assert.Equal(przed, File.ReadAllText(_sciezka));
    }

    [Fact]
    public void Zapisz_SamaTrescNadajeTytulBezTytulu()
    {
        var stan = new StanEdytora(new MagazynNotatek(_sciezka));
        var t0 = DateTimeOffset.Now;
        stan.WczytajPrzyStarcie(t0);

        var wynik = stan.Zapisz("   ", "Szybka notatka bez tytułu", t0.AddMinutes(1));

        Assert.True(wynik.Powodzenie);
        Assert.Equal("Bez tytułu", wynik.AktywnaNotatka!.Title);
        Assert.Equal("Bez tytułu", stan.Notatki[0].Title);
    }

    [Fact]
    public void Zapisz_BezZmianNieAktualizujeDatyModyfikacjiAniKolejnosci()
    {
        var stan = new StanEdytora(new MagazynNotatek(_sciezka));
        var t0 = new DateTimeOffset(2026, 12, 10, 8, 0, 0, TimeSpan.FromHours(1));
        stan.WczytajPrzyStarcie(t0);
        var powitalnaId = stan.Notatki[0].Id;

        stan.RozpocznijNowa();
        stan.Zapisz("Nowsza", "treść", t0.AddMinutes(5));
        Assert.Equal("Nowsza", stan.Notatki[0].Title);

        var wybrana = stan.Wybierz(powitalnaId)!;
        var staraData = wybrana.UpdatedAt;

        var wynik = stan.Zapisz(wybrana.Title, wybrana.Content, t0.AddMinutes(10));

        Assert.True(wynik.Powodzenie);
        Assert.False(wynik.ZmienionoDane);
        Assert.Equal(staraData, stan.WybranaNotatka!.UpdatedAt);
        Assert.Equal("Nowsza", stan.Notatki[0].Title);
    }

    [Fact]
    public void Zapisz_BladZapisuPlikuNieZmieniaStanuWPamieci()
    {
        var magazyn = new MagazynNotatek(_sciezka);
        var stan = new StanEdytora(magazyn);
        var t0 = DateTimeOffset.Now;
        stan.WczytajPrzyStarcie(t0);

        using (new FileStream(_sciezka, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
        {
            var wynik = stan.Zapisz("Zablokowana", "treść", t0.AddMinutes(1));
            Assert.False(wynik.Powodzenie);
            Assert.False(string.IsNullOrWhiteSpace(wynik.Komunikat));
            Assert.Single(stan.Notatki);
            Assert.Null(stan.WybranaNotatka);
        }
    }

    [Fact]
    public void UsunWybrana_UsuwaDoZeraIPoRestarcieListaPozostajePusta()
    {
        var stan = new StanEdytora(new MagazynNotatek(_sciezka));
        var t0 = DateTimeOffset.Now;
        stan.WczytajPrzyStarcie(t0);
        stan.Zapisz("Druga", "treść drugiej", t0.AddMinutes(1));
        Assert.Equal(2, stan.Notatki.Count);

        var pierwszaId = stan.Notatki[0].Id;
        stan.Wybierz(pierwszaId);
        var usun1 = stan.UsunWybrana();
        Assert.True(usun1.Powodzenie);
        Assert.Single(stan.Notatki);
        Assert.False(stan.CzyMoznaUsunac);

        stan.Wybierz(stan.Notatki[0].Id);
        var usun2 = stan.UsunWybrana();
        Assert.True(usun2.Powodzenie);
        Assert.Empty(stan.Notatki);

        var poRestarcie = new StanEdytora(new MagazynNotatek(_sciezka));
        poRestarcie.WczytajPrzyStarcie(t0.AddMinutes(5));
        Assert.Empty(poRestarcie.Notatki);
    }

    [Fact]
    public void SprobujOpuscicEdytor_ObslugujeBrakZmianOrazWszystkieTrzyDecyzje()
    {
        var stan = new StanEdytora(new MagazynNotatek(_sciezka));
        var t0 = DateTimeOffset.Now;
        stan.WczytajPrzyStarcie(t0);
        var id = stan.Notatki[0].Id;
        var notatka = stan.Wybierz(id)!;

        // Brak zmian (w tym stan identyczny po cofnięciu edycji) -> przechodzi bez pytania.
        var zapytano = false;
        var bezZmian = stan.SprobujOpuscicEdytor(
            notatka.Title,
            notatka.Content,
            () => { zapytano = true; return DecyzjaNiezapisanychZmian.Anuluj; },
            t0.AddMinutes(1),
            out _,
            out _);
        Assert.True(bezZmian);
        Assert.False(zapytano);

        // Anuluj -> zostaje w edytorze.
        var anuluj = stan.SprobujOpuscicEdytor(
            "Zmieniony tytuł",
            notatka.Content,
            () => DecyzjaNiezapisanychZmian.Anuluj,
            t0.AddMinutes(1),
            out _,
            out _);
        Assert.False(anuluj);

        // Odrzuć -> pozwala wyjść bez zapisu.
        var odrzuc = stan.SprobujOpuscicEdytor(
            "Zmieniony tytuł",
            notatka.Content,
            () => DecyzjaNiezapisanychZmian.Odrzuc,
            t0.AddMinutes(1),
            out _,
            out var zapisanoPoOdrzuceniu);
        Assert.True(odrzuc);
        Assert.False(zapisanoPoOdrzuceniu);
        Assert.Equal("Witamy w Notatniku", stan.Notatki[0].Title);

        // Zapisz przy obu pustych polach -> blokuje wyjście komunikatem.
        var pustyZapis = stan.SprobujOpuscicEdytor(
            "",
            "   ",
            () => DecyzjaNiezapisanychZmian.Zapisz,
            t0.AddMinutes(1),
            out var komunikatPusty,
            out _);
        Assert.False(pustyZapis);
        Assert.False(string.IsNullOrWhiteSpace(komunikatPusty));

        // Zapisz poprawną zmianę -> zapisuje i pozwala przejść.
        var zapis = stan.SprobujOpuscicEdytor(
            "Poprawiony tytuł",
            notatka.Content,
            () => DecyzjaNiezapisanychZmian.Zapisz,
            t0.AddMinutes(2),
            out var komunikatZapis,
            out var zapisano);
        Assert.True(zapis);
        Assert.True(zapisano);
        Assert.Null(komunikatZapis);
        Assert.Equal("Poprawiony tytuł", stan.Notatki[0].Title);
    }
}

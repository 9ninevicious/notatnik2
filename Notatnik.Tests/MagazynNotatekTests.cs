using System.IO;
using System.Text;
using Notatnik.Models;
using Notatnik.Services;

namespace Notatnik.Tests;

public sealed class MagazynNotatekTests : IDisposable
{
    private readonly string _katalogRoboczy;
    private readonly string _sciezkaPliku;

    public MagazynNotatekTests()
    {
        _katalogRoboczy = Path.Combine(Path.GetTempPath(), $"NotatnikTests_{Guid.NewGuid():N}");
        Directory.CreateDirectory(_katalogRoboczy);
        _sciezkaPliku = Path.Combine(_katalogRoboczy, "notatki.json");
    }

    public void Dispose()
    {
        try
        {
            if (File.Exists(_sciezkaPliku))
            {
                File.SetAttributes(_sciezkaPliku, FileAttributes.Normal);
            }
            if (Directory.Exists(_katalogRoboczy))
            {
                Directory.Delete(_katalogRoboczy, recursive: true);
            }
        }
        catch
        {
            // Sprzątanie katalogu tymczasowego w testach.
        }
    }

    [Fact]
    public void WczytajLubUtworz_TworzyPlikZJednaNotatkaPowitalnaGdyNieIstnieje()
    {
        var magazyn = new MagazynNotatek(_sciezkaPliku);
        var teraz = new DateTimeOffset(2026, 12, 10, 9, 0, 0, TimeSpan.FromHours(1));

        var wynik = magazyn.WczytajLubUtworz(teraz);

        Assert.False(wynik.CzyBylBlad);
        Assert.Null(wynik.Komunikat);
        Assert.Single(wynik.Notatki);
        Assert.Equal("Witamy w Notatniku", wynik.Notatki[0].Title);
        Assert.True(File.Exists(_sciezkaPliku));
    }

    [Fact]
    public void Zapisz_ZapisujePolskieZnakiWUtf8BezKodowZastepczych()
    {
        var magazyn = new MagazynNotatek(_sciezkaPliku);
        var teraz = DateTimeOffset.Now;
        var notatka = new Notatka
        {
            Id = Guid.NewGuid(),
            Title = "Żółć gęślą jaźń",
            Content = "Zażółć żółć ąćęłńóśźż",
            CreatedAt = teraz,
            UpdatedAt = teraz
        };

        var blad = magazyn.Zapisz([notatka]);

        Assert.Null(blad);
        var surowyTekst = File.ReadAllText(_sciezkaPliku, Encoding.UTF8);
        Assert.Contains("Żółć gęślą jaźń", surowyTekst);
        Assert.Contains("Zażółć żółć ąćęłńóśźż", surowyTekst);
        Assert.DoesNotContain("\\u", surowyTekst);

        var poOdczycie = magazyn.WczytajLubUtworz(teraz);
        Assert.Single(poOdczycie.Notatki);
        Assert.Equal("Żółć gęślą jaźń", poOdczycie.Notatki[0].Title);
        Assert.Equal("Zażółć żółć ąćęłńóśźż", poOdczycie.Notatki[0].Content);
    }

    [Fact]
    public void WczytajLubUtworz_PustaTablicaJsonZwracaPustaListeBezOdtwarzaniaPowitalnej()
    {
        File.WriteAllText(_sciezkaPliku, "[]", Encoding.UTF8);
        var magazyn = new MagazynNotatek(_sciezkaPliku);

        var wynik = magazyn.WczytajLubUtworz(DateTimeOffset.Now);

        Assert.False(wynik.CzyBylBlad);
        Assert.Null(wynik.Komunikat);
        Assert.Empty(wynik.Notatki);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   \r\n  ")]
    [InlineData("{ to nie jest poprawny json")]
    [InlineData("{\"Title\": \"Obiekt zamiast tablicy\"}")]
    [InlineData("[123]")]
    [InlineData("[{\"obcePole\": 1}]")]
    public void WczytajLubUtworz_ZabezpieczaUszkodzonyLubPustyPlikIZwracaPolskiKomunikat(string blednaTresc)
    {
        File.WriteAllText(_sciezkaPliku, blednaTresc, Encoding.UTF8);
        var magazyn = new MagazynNotatek(_sciezkaPliku);

        var wynik = magazyn.WczytajLubUtworz(DateTimeOffset.Now);

        Assert.True(wynik.CzyBylBlad);
        Assert.False(string.IsNullOrWhiteSpace(wynik.Komunikat));
        Assert.Empty(wynik.Notatki);
        var kopie = Directory.GetFiles(_katalogRoboczy, "notatki.uszkodzony-*.json");
        Assert.Single(kopie);
        Assert.Equal(blednaTresc, File.ReadAllText(kopie[0], Encoding.UTF8));
    }

    [Fact]
    public void WczytajLubUtworz_NadajeBezTytuluWpisowiZRecznejEdycjiBezTytulu()
    {
        File.WriteAllText(
            _sciezkaPliku,
            "[{\"Id\":\"11111111-1111-1111-1111-111111111111\",\"Title\":\"\",\"Content\":\"Ręczny wpis\",\"CreatedAt\":\"2026-12-10T08:00:00+01:00\",\"UpdatedAt\":\"2026-12-10T08:00:00+01:00\"}]",
            Encoding.UTF8);
        var magazyn = new MagazynNotatek(_sciezkaPliku);

        var wynik = magazyn.WczytajLubUtworz(DateTimeOffset.Now);

        Assert.False(wynik.CzyBylBlad);
        Assert.Single(wynik.Notatki);
        Assert.Equal("Bez tytułu", wynik.Notatki[0].Title);
    }

    [Fact]
    public void Zapisz_TworzyKopieBakIOchroniOryginalPrzyBledzieZapisu()
    {
        var magazyn = new MagazynNotatek(_sciezkaPliku);
        var pierwotna = new Notatka
        {
            Id = Guid.NewGuid(),
            Title = "Bezpieczna treść",
            Content = "Nie wolno jej stracić",
            CreatedAt = DateTimeOffset.Now,
            UpdatedAt = DateTimeOffset.Now
        };
        Assert.Null(magazyn.Zapisz([pierwotna]));

        var druga = new Notatka
        {
            Id = Guid.NewGuid(),
            Title = "Druga wersja",
            Content = "Nowa treść",
            CreatedAt = DateTimeOffset.Now,
            UpdatedAt = DateTimeOffset.Now.AddMinutes(1)
        };
        Assert.Null(magazyn.Zapisz([pierwotna, druga]));
        Assert.True(File.Exists($"{_sciezkaPliku}.bak"));

        // Symulacja zablokowania docelowego pliku przez inny proces.
        using (new FileStream(_sciezkaPliku, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
        {
            var blad = magazyn.Zapisz([]);
            Assert.False(string.IsNullOrWhiteSpace(blad));
            Assert.DoesNotContain("Exception", blad);
        }

        var poBledzie = magazyn.WczytajLubUtworz(DateTimeOffset.Now);
        Assert.Equal(2, poBledzie.Notatki.Count);
    }

    [Fact]
    public void DomyslnyKonstruktor_ZwracaStalaSciezkeNiezaleznaOdKataloguRoboczego()
    {
        var pierwotnyKatalog = Environment.CurrentDirectory;
        try
        {
            Environment.CurrentDirectory = Path.GetTempPath();
            var sciezka1 = new MagazynNotatek().SciezkaPliku;

            Environment.CurrentDirectory = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            var sciezka2 = new MagazynNotatek().SciezkaPliku;

            Assert.Equal(sciezka1, sciezka2);
            Assert.EndsWith(Path.Combine("NotatnikV2", "notatki.json"), sciezka1);
        }
        finally
        {
            Environment.CurrentDirectory = pierwotnyKatalog;
        }
    }
}

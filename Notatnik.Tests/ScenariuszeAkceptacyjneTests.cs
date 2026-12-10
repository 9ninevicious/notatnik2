using System.IO;
using System.Text;
using Notatnik.Models;
using Notatnik.Services;

namespace Notatnik.Tests;

public sealed class ScenariuszeAkceptacyjneTests : IDisposable
{
    private readonly string _katalog;
    private readonly string _sciezka;

    public ScenariuszeAkceptacyjneTests()
    {
        _katalog = Path.Combine(Path.GetTempPath(), $"AkceptacjaTests_{Guid.NewGuid():N}");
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
            // Sprzątanie katalogu testowego.
        }
    }

    [Fact]
    public void K1_PierwszyStartTworzyPlikZJednaNotatkaPowitalna()
    {
        var stan = new StanEdytora(new MagazynNotatek(_sciezka));
        var wynik = stan.WczytajPrzyStarcie(DateTimeOffset.Now);

        Assert.False(wynik.CzyBylBlad);
        Assert.Single(stan.Notatki);
        Assert.Equal("Witamy w Notatniku", stan.Notatki[0].Title);
        Assert.True(File.Exists(_sciezka));
    }

    [Fact]
    public void K2_PolskieZnakiZapisaneCzytelnieWUtf8()
    {
        var stan = new StanEdytora(new MagazynNotatek(_sciezka));
        stan.WczytajPrzyStarcie(DateTimeOffset.Now);

        var wynik = stan.Zapisz("Żółć gęślą jaźń", "Zażółć żółć ąćęłńóśźż", DateTimeOffset.Now.AddMinutes(1));

        Assert.True(wynik.Powodzenie);
        var surowyJson = File.ReadAllText(_sciezka, Encoding.UTF8);
        Assert.Contains("Żółć gęślą jaźń", surowyJson);
        Assert.Contains("Zażółć żółć ąćęłńóśźż", surowyJson);
        Assert.DoesNotContain("\\u", surowyJson);
    }

    [Fact]
    public void K3_K4_K5_K8_K9_KolejnoscEdycjaPusteBezTytuluIBezZmian()
    {
        var t0 = new DateTimeOffset(2026, 12, 10, 8, 0, 0, TimeSpan.FromHours(1));
        var stan = new StanEdytora(new MagazynNotatek(_sciezka));
        stan.WczytajPrzyStarcie(t0);

        // K3: dodanie 3 notatek i 4., potem edycja najstarszej (powitalnej)
        stan.RozpocznijNowa();
        Assert.True(stan.Zapisz("Pierwsza", "t1", t0.AddMinutes(1)).Powodzenie);
        stan.RozpocznijNowa();
        Assert.True(stan.Zapisz("Druga", "t2", t0.AddMinutes(2)).Powodzenie);
        stan.RozpocznijNowa();
        Assert.True(stan.Zapisz("Trzecia", "t3", t0.AddMinutes(3)).Powodzenie);
        stan.RozpocznijNowa();
        Assert.True(stan.Zapisz("Czwarta", "t4", t0.AddMinutes(4)).Powodzenie);

        var najstarsza = stan.Notatki[^1];
        var liczbaPrzed = stan.Notatki.Count;
        var dataUtworzeniaPrzed = najstarsza.CreatedAt;

        stan.Wybierz(najstarsza.Id);
        var edycja = stan.Zapisz("Zmieniona najstarsza", "nowa treść", t0.AddMinutes(10));
        Assert.True(edycja.Powodzenie);
        Assert.Equal(liczbaPrzed, stan.Notatki.Count);
        Assert.Equal("Zmieniona najstarsza", stan.Notatki[0].Title);
        Assert.Equal(dataUtworzeniaPrzed, stan.Notatki[0].CreatedAt);

        // K5: próba zapisu pustej notatki (same spacje)
        stan.RozpocznijNowa();
        var zawartoscPrzedPusta = File.ReadAllText(_sciezka, Encoding.UTF8);
        var pusta = stan.Zapisz("   ", "   ", t0.AddMinutes(11));
        Assert.False(pusta.Powodzenie);
        Assert.Equal(zawartoscPrzedPusta, File.ReadAllText(_sciezka, Encoding.UTF8));

        // K8: sama treść -> tytuł „Bez tytułu”
        var samaTresc = stan.Zapisz("", "Sama treść notatki", t0.AddMinutes(12));
        Assert.True(samaTresc.Powodzenie);
        Assert.Equal("Bez tytułu", samaTresc.AktywnaNotatka!.Title);

        // K9: zapis starszej bez zmian nie zmienia jej daty ani kolejności
        var starsza = stan.Notatki[^1];
        var staraData = starsza.UpdatedAt;
        stan.Wybierz(starsza.Id);
        var bezZmian = stan.Zapisz(starsza.Title, starsza.Content, t0.AddMinutes(20));
        Assert.True(bezZmian.Powodzenie);
        Assert.False(bezZmian.ZmienionoDane);
        Assert.Equal(staraData, starsza.UpdatedAt);
        Assert.Equal("Bez tytułu", stan.Notatki[0].Title);
    }

    [Fact]
    public void K6_K7_UsuniecieDoZeraOrazTrwalosc50NotatekPoRestarcie()
    {
        var t0 = new DateTimeOffset(2026, 12, 10, 7, 0, 0, TimeSpan.FromHours(1));
        var magazyn = new MagazynNotatek(_sciezka);
        var lista50 = Enumerable.Range(1, 50)
            .Select(i => new Notatka
            {
                Id = Guid.NewGuid(),
                Title = $"Notatka {i:D2}",
                Content = $"Treść wpisu numer {i}",
                CreatedAt = t0.AddMinutes(i),
                UpdatedAt = t0.AddMinutes(i)
            })
            .ToList();
        Assert.Null(magazyn.Zapisz(lista50));

        // K7: restart w innym katalogu roboczym z 50 notatkami
        var pierwotnyKatalog = Environment.CurrentDirectory;
        try
        {
            Environment.CurrentDirectory = Path.GetTempPath();
            var stan = new StanEdytora(new MagazynNotatek(_sciezka));
            stan.WczytajPrzyStarcie(t0.AddHours(2));
            Assert.Equal(50, stan.Notatki.Count);
            Assert.Equal("Notatka 50", stan.Notatki[0].Title);
            Assert.Equal("Notatka 01", stan.Notatki[^1].Title);

            // K6: usunięcie wszystkich notatek i restart -> pusta lista bez powitalnej
            foreach (var n in stan.Notatki.ToList())
            {
                stan.Wybierz(n.Id);
                Assert.True(stan.UsunWybrana().Powodzenie);
            }
            Assert.Empty(stan.Notatki);

            var poRestarcie = new StanEdytora(new MagazynNotatek(_sciezka));
            poRestarcie.WczytajPrzyStarcie(t0.AddHours(3));
            Assert.Empty(poRestarcie.Notatki);
        }
        finally
        {
            Environment.CurrentDirectory = pierwotnyKatalog;
        }
    }

    [Fact]
    public void K10_UszkodzonyPlikIZablokowanyZapisNieNiszczaDanych()
    {
        File.WriteAllText(_sciezka, "{ uszkodzone dane", Encoding.UTF8);
        var stan = new StanEdytora(new MagazynNotatek(_sciezka));
        var odczyt = stan.WczytajPrzyStarcie(DateTimeOffset.Now);

        Assert.True(odczyt.CzyBylBlad);
        Assert.False(string.IsNullOrWhiteSpace(odczyt.Komunikat));
        Assert.Empty(stan.Notatki);
        Assert.Single(Directory.GetFiles(_katalog, "notatki.uszkodzony-*.json"));

        Assert.True(stan.Zapisz("Ocalona", "treść", DateTimeOffset.Now.AddMinutes(1)).Powodzenie);
        using (new FileStream(_sciezka, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
        {
            var zablokowana = stan.Zapisz("Nie zapisze się", "treść", DateTimeOffset.Now.AddMinutes(2));
            Assert.False(zablokowana.Powodzenie);
            Assert.False(string.IsNullOrWhiteSpace(zablokowana.Komunikat));
        }

        var poBlokadzie = new StanEdytora(new MagazynNotatek(_sciezka));
        poBlokadzie.WczytajPrzyStarcie(DateTimeOffset.Now.AddMinutes(3));
        Assert.Single(poBlokadzie.Notatki);
        Assert.Equal("Ocalona", poBlokadzie.Notatki[0].Title);
    }
}

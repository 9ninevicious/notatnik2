using Notatnik.Models;
using Notatnik.Services;

namespace Notatnik.Tests;

public class LogikaNotatnikaTests
{
    [Fact]
    public void UtworzNotatkePowitalna_ZwracaPoprawnaPolskaNotatke()
    {
        var teraz = new DateTimeOffset(2026, 12, 10, 9, 0, 0, TimeSpan.FromHours(1));

        var notatka = LogikaNotatnika.UtworzNotatkePowitalna(teraz);

        Assert.NotEqual(Guid.Empty, notatka.Id);
        Assert.Equal("Witamy w Notatniku", notatka.Title);
        Assert.False(string.IsNullOrWhiteSpace(notatka.Content));
        Assert.Equal(teraz, notatka.CreatedAt);
        Assert.Equal(teraz, notatka.UpdatedAt);
    }

    [Fact]
    public void SortujMalejaco_UstawiaNajnowszaModyfikacjeNaGorze()
    {
        var t1 = new DateTimeOffset(2026, 12, 10, 8, 0, 0, TimeSpan.FromHours(1));
        var t2 = t1.AddMinutes(5);
        var t3 = t1.AddMinutes(10);

        var posortowane = LogikaNotatnika.SortujMalejaco(
        [
            new Notatka { Id = Guid.NewGuid(), Title = "Najstarsza", UpdatedAt = t1, CreatedAt = t1 },
            new Notatka { Id = Guid.NewGuid(), Title = "Najnowsza", UpdatedAt = t3, CreatedAt = t1 },
            new Notatka { Id = Guid.NewGuid(), Title = "Środkowa", UpdatedAt = t2, CreatedAt = t1 }
        ]);

        Assert.Equal(["Najnowsza", "Środkowa", "Najstarsza"], posortowane.Select(n => n.Title).ToArray());
    }

    [Theory]
    [InlineData(null, null, true)]
    [InlineData("", "", true)]
    [InlineData("   \t ", "\r\n  ", true)]
    [InlineData("Tytuł", "", false)]
    [InlineData("", "Treść", false)]
    public void CzyPustaNotatka_WykrywaPusteIBialePola(string? tytul, string? tresc, bool oczekiwane)
    {
        Assert.Equal(oczekiwane, LogikaNotatnika.CzyPustaNotatka(tytul, tresc));
    }

    [Fact]
    public void UstalTytulDoZapisu_NadajeBezTytuluGdyPusty()
    {
        Assert.Equal("Bez tytułu", LogikaNotatnika.UstalTytulDoZapisu("   "));
        Assert.Equal("Żółć gęślą jaźń", LogikaNotatnika.UstalTytulDoZapisu("  Żółć gęślą jaźń  "));
    }

    [Fact]
    public void CzySaZmiany_ZwracaFalsePoCofnieciuZmianyDoZapisanegoStanu()
    {
        var istniejaca = new Notatka
        {
            Id = Guid.NewGuid(),
            Title = "Zakupy",
            Content = "mleko"
        };

        Assert.False(LogikaNotatnika.CzySaZmiany(istniejaca, "Zakupy", "mleko"));
        Assert.True(LogikaNotatnika.CzySaZmiany(istniejaca, "Zakupy", "mleko i chleb"));
        Assert.False(LogikaNotatnika.CzySaZmiany(null, "  ", "\n"));
        Assert.True(LogikaNotatnika.CzySaZmiany(null, "", "nowa myśl"));
    }

    [Fact]
    public void ZapiszWpis_AktualizujeIstniejacaBezZmianyIdICreatedAt()
    {
        var id = Guid.NewGuid();
        var utworzono = new DateTimeOffset(2026, 12, 10, 8, 0, 0, TimeSpan.FromHours(1));
        var edycjaCzas = utworzono.AddHours(2);
        var notatka = new Notatka
        {
            Id = id,
            Title = "Stary tytuł",
            Content = "Stara treść",
            CreatedAt = utworzono,
            UpdatedAt = utworzono
        };

        var (wynik, zmieniono) = LogikaNotatnika.ZapiszWpis(notatka, "Nowy tytuł", "Nowa treść", edycjaCzas);

        Assert.True(zmieniono);
        Assert.Equal(id, wynik.Id);
        Assert.Equal(utworzono, wynik.CreatedAt);
        Assert.Equal(edycjaCzas, wynik.UpdatedAt);
        Assert.Equal("Nowy tytuł", wynik.Title);
        Assert.Equal("Nowa treść", wynik.Content);
    }

    [Fact]
    public void ZapiszWpis_BezZmianNieAktualizujeDatyModyfikacji()
    {
        var czas = new DateTimeOffset(2026, 12, 10, 8, 15, 0, TimeSpan.FromHours(1));
        var notatka = new Notatka
        {
            Id = Guid.NewGuid(),
            Title = "Bez tytułu",
            Content = "Sama treść",
            CreatedAt = czas,
            UpdatedAt = czas
        };

        var (wynik, zmieniono) = LogikaNotatnika.ZapiszWpis(notatka, "", "Sama treść", czas.AddMinutes(30));

        Assert.False(zmieniono);
        Assert.Equal(czas, wynik.UpdatedAt);
    }

    [Fact]
    public void FormatujDateIPodglad_FormatujaPoPolsku()
    {
        var data = new DateTimeOffset(2026, 12, 10, 8, 5, 0, TimeZoneInfo.Local.GetUtcOffset(new DateTime(2026, 12, 10)));

        Assert.Equal("10.12.2026 08:05", LogikaNotatnika.FormatujDate(data));
        Assert.Equal("Brak treści", LogikaNotatnika.UtworzPodgladTresci("   \n "));
        Assert.Equal("Pierwsza linia Druga linia", LogikaNotatnika.UtworzPodgladTresci("Pierwsza   linia\r\nDruga\tlinia"));
        Assert.Equal("123456789…", LogikaNotatnika.UtworzPodgladTresci("123456789012345", maxDlugosc: 10));
    }
}

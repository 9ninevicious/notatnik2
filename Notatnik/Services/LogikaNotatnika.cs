using System.Globalization;
using Notatnik.Models;

namespace Notatnik.Services;

/// <summary>
/// Zawiera reguły domenowe notatnika: walidację, sortowanie, formatowanie i cykl życia pojedynczej notatki.
/// </summary>
public static class LogikaNotatnika
{
    public const string TytulDomyslny = "Bez tytułu";
    public const string OpisBrakuTresci = "Brak treści";

    /// <summary>
    /// Tworzy polską notatkę powitalną dodawaną przy pierwszym uruchomieniu bez pliku danych.
    /// </summary>
    public static Notatka UtworzNotatkePowitalna(DateTimeOffset teraz) => new()
    {
        Id = Guid.NewGuid(),
        Title = "Witamy w Notatniku",
        Content = "To jest Twoja pierwsza notatka. Możesz ją edytować, zapisać przyciskiem lub skrótem Ctrl+S, utworzyć nową notatkę albo usunąć wybraną.",
        CreatedAt = teraz,
        UpdatedAt = teraz
    };

    /// <summary>
    /// Zwraca notatki posortowane malejąco według daty ostatniej modyfikacji.
    /// </summary>
    public static List<Notatka> SortujMalejaco(IEnumerable<Notatka> notatki) =>
        notatki
            .OrderByDescending(n => n.UpdatedAt)
            .ThenByDescending(n => n.CreatedAt)
            .ToList();

    /// <summary>
    /// Sprawdza, czy zarówno tytuł, jak i treść są puste lub zawierają wyłącznie białe znaki.
    /// </summary>
    public static bool CzyPustaNotatka(string? tytul, string? tresc) =>
        string.IsNullOrWhiteSpace(tytul) && string.IsNullOrWhiteSpace(tresc);

    /// <summary>
    /// Wyznacza tytuł do zapisu, podstawiając tytuł domyślny, gdy pole tytułu jest puste.
    /// </summary>
    public static string UstalTytulDoZapisu(string? tytul) =>
        string.IsNullOrWhiteSpace(tytul) ? TytulDomyslny : tytul.Trim();

    /// <summary>
    /// Sprawdza, czy bieżąca zawartość edytora różni się od wybranej notatki (lub od pustego formularza nowej notatki).
    /// </summary>
    public static bool CzySaZmiany(Notatka? wybrana, string? biezacyTytul, string? biezacaTresc)
    {
        var tytul = biezacyTytul ?? string.Empty;
        var tresc = biezacaTresc ?? string.Empty;

        if (wybrana is null)
        {
            return !CzyPustaNotatka(tytul, tresc);
        }

        return !string.Equals(tytul, wybrana.Title, StringComparison.Ordinal)
            || !string.Equals(tresc, wybrana.Content, StringComparison.Ordinal);
    }

    /// <summary>
    /// Tworzy nową notatkę albo aktualizuje istniejącą bez zmiany jej identyfikatora i pierwotnej daty utworzenia.
    /// Zwraca informację, czy dane uległy zmianie.
    /// </summary>
    public static (Notatka Notatka, bool Zmieniono) ZapiszWpis(
        Notatka? istniejaca,
        string? tytul,
        string? tresc,
        DateTimeOffset teraz)
    {
        var trescDoZapisu = tresc ?? string.Empty;
        var tytulDoZapisu = UstalTytulDoZapisu(tytul);

        if (istniejaca is null)
        {
            return (new Notatka
            {
                Id = Guid.NewGuid(),
                Title = tytulDoZapisu,
                Content = trescDoZapisu,
                CreatedAt = teraz,
                UpdatedAt = teraz
            }, true);
        }

        if (string.Equals(tytulDoZapisu, istniejaca.Title, StringComparison.Ordinal)
            && string.Equals(trescDoZapisu, istniejaca.Content, StringComparison.Ordinal))
        {
            return (istniejaca, false);
        }

        istniejaca.Title = tytulDoZapisu;
        istniejaca.Content = trescDoZapisu;
        istniejaca.UpdatedAt = teraz;
        return (istniejaca, true);
    }

    /// <summary>
    /// Formatuje datę i godzinę w czytelnej polskiej postaci dd.mm.rrrr gg:mm.
    /// </summary>
    public static string FormatujDate(DateTimeOffset data) =>
        data.ToLocalTime().ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture);

    /// <summary>
    /// Buduje krótki jednolinijkowy podgląd treści na listę notatek albo napis informujący o braku treści.
    /// </summary>
    public static string UtworzPodgladTresci(string? tresc, int maxDlugosc = 60)
    {
        if (string.IsNullOrWhiteSpace(tresc))
        {
            return OpisBrakuTresci;
        }

        var wJednejLinii = string.Join(
            ' ',
            tresc.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

        if (wJednejLinii.Length <= maxDlugosc)
        {
            return wJednejLinii;
        }

        return string.Concat(wJednejLinii.AsSpan(0, maxDlugosc - 1), "…");
    }
}

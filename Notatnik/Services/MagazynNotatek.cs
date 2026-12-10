using System.IO;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using Notatnik.Models;

namespace Notatnik.Services;

/// <summary>
/// Wynik wczytania notatek przy uruchomieniu aplikacji.
/// </summary>
public sealed record WynikOdczytu(List<Notatka> Notatki, string? Komunikat, bool CzyBylBlad = false);

/// <summary>
/// Odpowiada za trwały i bezpieczny odczyt oraz zapis notatek w jednym pliku JSON w kodowaniu UTF-8.
/// </summary>
public sealed class MagazynNotatek
{
    private static readonly Encoding Utf8BezBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

    private static readonly JsonSerializerOptions OpcjeJson = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        PropertyNameCaseInsensitive = true
    };

    public string SciezkaPliku { get; }

    public MagazynNotatek(string? sciezkaPliku = null)
    {
        SciezkaPliku = string.IsNullOrWhiteSpace(sciezkaPliku)
            ? DomyslnaSciezkaPliku()
            : Path.GetFullPath(sciezkaPliku);
    }

    /// <summary>
    /// Zwraca stałą ścieżkę pliku notatki.json niezależną od katalogu roboczego uruchomienia programu.
    /// </summary>
    public static string DomyslnaSciezkaPliku()
    {
        var folderDanych = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        return Path.Combine(folderDanych, "NotatnikV2", "notatki.json");
    }

    /// <summary>
    /// Wczytuje istniejące notatki lub tworzy nowy plik z jedną notatką powitalną przy pierwszym starcie.
    /// W razie uszkodzonego lub 0-bajtowego pliku zabezpiecza go pod osobną nazwą i zwraca pustą listę z komunikatem.
    /// </summary>
    public WynikOdczytu WczytajLubUtworz(DateTimeOffset teraz)
    {
        if (!File.Exists(SciezkaPliku))
        {
            var powitalna = LogikaNotatnika.UtworzNotatkePowitalna(teraz);
            var poczatkowaLista = new List<Notatka> { powitalna };
            var blad = Zapisz(poczatkowaLista);
            return new WynikOdczytu(poczatkowaLista, blad, blad is not null);
        }

        string zawartosc;
        try
        {
            zawartosc = File.ReadAllText(SciezkaPliku, Utf8BezBom);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return new WynikOdczytu(
                [],
                "Nie udało się odczytać pliku z notatkami (plik może być używany przez inny program).",
                CzyBylBlad: true);
        }

        if (string.IsNullOrWhiteSpace(zawartosc))
        {
            return ObsluzUszkodzonyPlik();
        }

        try
        {
            using var dokument = JsonDocument.Parse(zawartosc);
            if (dokument.RootElement.ValueKind != JsonValueKind.Array)
            {
                return ObsluzUszkodzonyPlik();
            }

            var wczytane = new List<Notatka>();
            foreach (var element in dokument.RootElement.EnumerateArray())
            {
                if (element.ValueKind != JsonValueKind.Object)
                {
                    return ObsluzUszkodzonyPlik();
                }

                var maZnanePole =
                    element.TryGetProperty("Id", out _) || element.TryGetProperty("id", out _) ||
                    element.TryGetProperty("Title", out _) || element.TryGetProperty("title", out _) ||
                    element.TryGetProperty("Content", out _) || element.TryGetProperty("content", out _);

                if (!maZnanePole)
                {
                    return ObsluzUszkodzonyPlik();
                }

                var wpis = element.Deserialize<Notatka>(OpcjeJson);
                if (wpis is null)
                {
                    return ObsluzUszkodzonyPlik();
                }

                if (wpis.Id == Guid.Empty)
                {
                    wpis.Id = Guid.NewGuid();
                }

                if (wpis.CreatedAt == default)
                {
                    wpis.CreatedAt = wpis.UpdatedAt != default ? wpis.UpdatedAt : teraz;
                }

                if (wpis.UpdatedAt == default)
                {
                    wpis.UpdatedAt = wpis.CreatedAt;
                }

                if (string.IsNullOrWhiteSpace(wpis.Title) && !string.IsNullOrWhiteSpace(wpis.Content))
                {
                    wpis.Title = LogikaNotatnika.TytulDomyslny;
                }

                wpis.Content ??= string.Empty;
                wpis.Title ??= string.Empty;
                wczytane.Add(wpis);
            }

            return new WynikOdczytu(LogikaNotatnika.SortujMalejaco(wczytane), null);
        }
        catch (JsonException)
        {
            return ObsluzUszkodzonyPlik();
        }
    }

    /// <summary>
    /// Zapisuje całą listę notatek bezpiecznie przez plik tymczasowy i kopię zapasową poprzedniego stanu.
    /// Zwraca null przy powodzeniu albo prosty polski komunikat w razie błędu.
    /// </summary>
    public string? Zapisz(IReadOnlyList<Notatka> notatki)
    {
        var katalog = Path.GetDirectoryName(SciezkaPliku);
        if (!string.IsNullOrWhiteSpace(katalog))
        {
            Directory.CreateDirectory(katalog);
        }

        var posortowane = LogikaNotatnika.SortujMalejaco(notatki);
        var json = JsonSerializer.Serialize(posortowane, OpcjeJson);
        var sciezkaTmp = $"{SciezkaPliku}.tmp";
        var sciezkaBak = $"{SciezkaPliku}.bak";

        try
        {
            using (var strumien = new FileStream(sciezkaTmp, FileMode.Create, FileAccess.Write, FileShare.None))
            using (var pisarz = new StreamWriter(strumien, Utf8BezBom))
            {
                pisarz.Write(json);
                pisarz.Flush();
                strumien.Flush(flushToDisk: true);
            }

            if (File.Exists(SciezkaPliku))
            {
                File.Replace(sciezkaTmp, SciezkaPliku, sciezkaBak, ignoreMetadataErrors: true);
            }
            else
            {
                File.Move(sciezkaTmp, SciezkaPliku);
            }

            return null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            UsunPlikTymczasowyBezpiecznie(sciezkaTmp);
            return "Nie udało się zapisać notatek (plik może być używany przez inny program lub zabezpieczony przed zapisem). Dotychczasowe notatki pozostały bezpieczne.";
        }
    }

    private WynikOdczytu ObsluzUszkodzonyPlik()
    {
        var katalog = Path.GetDirectoryName(SciezkaPliku) ?? ".";
        var znacznik = DateTime.Now.ToString("yyyyMMdd-HHmmss");
        var sciezkaKopii = Path.Combine(katalog, $"notatki.uszkodzony-{znacznik}.json");
        var licznik = 2;
        while (File.Exists(sciezkaKopii))
        {
            sciezkaKopii = Path.Combine(katalog, $"notatki.uszkodzony-{znacznik}-{licznik}.json");
            licznik++;
        }

        try
        {
            File.Move(SciezkaPliku, sciezkaKopii);
            var bladInicjalizacji = Zapisz([]);
            if (bladInicjalizacji is not null)
            {
                return new WynikOdczytu([], bladInicjalizacji, CzyBylBlad: true);
            }

            return new WynikOdczytu(
                [],
                $"Poprzedni plik z notatkami był pusty lub uszkodzony, więc został zabezpieczony pod nazwą „{Path.GetFileName(sciezkaKopii)}”. Możesz dalej zapisywać nowe notatki.",
                CzyBylBlad: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return new WynikOdczytu(
                [],
                "Plik z notatkami jest uszkodzony lub zablokowany i nie udało się utworzyć jego kopii zabezpieczającej.",
                CzyBylBlad: true);
        }
    }

    private static void UsunPlikTymczasowyBezpiecznie(string sciezkaTmp)
    {
        try
        {
            if (File.Exists(sciezkaTmp))
            {
                File.Delete(sciezkaTmp);
            }
        }
        catch
        {
            // Ignorujemy błąd sprzątania pliku tymczasowego, aby nie zasłonić pierwotnego komunikatu.
        }
    }
}

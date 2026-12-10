using System.Windows;
using System.Windows.Controls;
using Notatnik.Models;
using Notatnik.Services;

namespace Notatnik;

/// <summary>
/// Widok pojedynczego wiersza na liście notatek.
/// </summary>
public sealed record ElementListyNotatki(Notatka Zrodlo, string Tytul, string DataTekst, string Podglad);

/// <summary>
/// Główne okno notatnika z listą wpisów po lewej i edytorem po prawej stronie.
/// </summary>
public partial class MainWindow : Window
{
    private readonly MagazynNotatek _magazyn;
    private List<Notatka> _notatki = [];
    private Notatka? _wybranaNotatka;

    public MainWindow() : this(new MagazynNotatek())
    {
    }

    public MainWindow(MagazynNotatek magazyn)
    {
        InitializeComponent();
        _magazyn = magazyn;
        WczytajPrzyStarcie();
    }

    private void WczytajPrzyStarcie()
    {
        var wynik = _magazyn.WczytajLubUtworz(DateTimeOffset.Now);
        _notatki = wynik.Notatki;
        OdswiezListe(wybierzId: null);
        PrzejdzDoNowejNotatki();

        if (!string.IsNullOrWhiteSpace(wynik.Komunikat))
        {
            PokazKomunikat(wynik.Komunikat);
        }
    }

    private void OdswiezListe(Guid? wybierzId)
    {
        var elementy = LogikaNotatnika.SortujMalejaco(_notatki)
            .Select(n => new ElementListyNotatki(
                n,
                n.Title,
                LogikaNotatnika.FormatujDate(n.UpdatedAt),
                LogikaNotatnika.UtworzPodgladTresci(n.Content)))
            .ToList();

        ListaNotatek.ItemsSource = elementy;
        PustaListaInfo.Visibility = elementy.Count == 0 ? Visibility.Visible : Visibility.Collapsed;

        if (wybierzId is Guid id)
        {
            var wybranyElement = elementy.FirstOrDefault(e => e.Zrodlo.Id == id);
            ListaNotatek.SelectedItem = wybranyElement;
            _wybranaNotatka = wybranyElement?.Zrodlo;
        }
        else
        {
            ListaNotatek.SelectedItem = null;
            _wybranaNotatka = null;
        }

        PrzyciskUsun.IsEnabled = _wybranaNotatka is not null;
    }

    private void PrzejdzDoNowejNotatki()
    {
        _wybranaNotatka = null;
        ListaNotatek.SelectedItem = null;
        PoleTytulu.Text = string.Empty;
        PoleTresci.Text = string.Empty;
        PrzyciskUsun.IsEnabled = false;
    }

    private void PokazKomunikat(string tekst)
    {
        TekstKomunikatu.Text = tekst;
        PasekKomunikatu.Visibility = Visibility.Visible;
    }

    private void UkryjKomunikat()
    {
        TekstKomunikatu.Text = string.Empty;
        PasekKomunikatu.Visibility = Visibility.Collapsed;
    }

    private void ListaNotatek_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ListaNotatek.SelectedItem is not ElementListyNotatki element)
        {
            return;
        }

        UkryjKomunikat();
        _wybranaNotatka = element.Zrodlo;
        PoleTytulu.Text = element.Zrodlo.Title;
        PoleTresci.Text = element.Zrodlo.Content;
        PrzyciskUsun.IsEnabled = true;
    }

    private void PrzyciskNowa_Click(object sender, RoutedEventArgs e)
    {
        UkryjKomunikat();
        PrzejdzDoNowejNotatki();
        PoleTytulu.Focus();
    }

    private void PrzyciskZapisz_Click(object sender, RoutedEventArgs e)
    {
        // Obsługa zapisu zostanie podpięta w zadaniu T05.
    }

    private void PrzyciskUsun_Click(object sender, RoutedEventArgs e)
    {
        // Obsługa usuwania zostanie podpięta w zadaniu T06.
    }
}

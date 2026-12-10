using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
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
    private readonly StanEdytora _stan;
    private bool _trwaZmianaWyboru;

    public MainWindow() : this(new MagazynNotatek())
    {
    }

    public MainWindow(MagazynNotatek magazyn)
    {
        InitializeComponent();
        _stan = new StanEdytora(magazyn);
        WczytajPrzyStarcie();
    }

    private void WczytajPrzyStarcie()
    {
        var wynik = _stan.WczytajPrzyStarcie(DateTimeOffset.Now);
        OdswiezListe(wybierzId: null);
        PrzejdzDoNowejNotatki();

        if (!string.IsNullOrWhiteSpace(wynik.Komunikat))
        {
            PokazKomunikat(wynik.Komunikat);
        }
    }

    private void OdswiezListe(Guid? wybierzId)
    {
        _trwaZmianaWyboru = true;
        try
        {
            var elementy = _stan.Notatki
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
                ListaNotatek.SelectedItem = elementy.FirstOrDefault(e => e.Zrodlo.Id == id);
            }
            else
            {
                ListaNotatek.SelectedItem = null;
            }

            PrzyciskUsun.IsEnabled = _stan.CzyMoznaUsunac;
        }
        finally
        {
            _trwaZmianaWyboru = false;
        }
    }

    private void PrzejdzDoNowejNotatki()
    {
        _stan.RozpocznijNowa();
        _trwaZmianaWyboru = true;
        try
        {
            ListaNotatek.SelectedItem = null;
        }
        finally
        {
            _trwaZmianaWyboru = false;
        }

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

    private void ZapiszBiezacaNotatke()
    {
        var wynik = _stan.Zapisz(PoleTytulu.Text, PoleTresci.Text, DateTimeOffset.Now);
        if (!wynik.Powodzenie)
        {
            if (!string.IsNullOrWhiteSpace(wynik.Komunikat))
            {
                PokazKomunikat(wynik.Komunikat);
            }
            return;
        }

        UkryjKomunikat();
        if (wynik.AktywnaNotatka is not null)
        {
            PoleTytulu.Text = wynik.AktywnaNotatka.Title;
            PoleTresci.Text = wynik.AktywnaNotatka.Content;
            OdswiezListe(wynik.AktywnaNotatka.Id);
        }
    }

    private void ListaNotatek_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_trwaZmianaWyboru || ListaNotatek.SelectedItem is not ElementListyNotatki element)
        {
            return;
        }

        UkryjKomunikat();
        var wybrana = _stan.Wybierz(element.Zrodlo.Id);
        if (wybrana is null)
        {
            return;
        }

        PoleTytulu.Text = wybrana.Title;
        PoleTresci.Text = wybrana.Content;
        PrzyciskUsun.IsEnabled = _stan.CzyMoznaUsunac;
    }

    private void PrzyciskNowa_Click(object sender, RoutedEventArgs e)
    {
        UkryjKomunikat();
        PrzejdzDoNowejNotatki();
        PoleTytulu.Focus();
    }

    private void PrzyciskZapisz_Click(object sender, RoutedEventArgs e)
    {
        ZapiszBiezacaNotatke();
    }

    private void PrzyciskUsun_Click(object sender, RoutedEventArgs e)
    {
        // Obsługa usuwania zostanie podpięta w zadaniu T06.
    }

    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.S && Keyboard.Modifiers == ModifierKeys.Control)
        {
            e.Handled = true;
            ZapiszBiezacaNotatke();
        }
    }
}

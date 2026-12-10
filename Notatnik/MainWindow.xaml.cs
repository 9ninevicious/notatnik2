using System.ComponentModel;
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

    private void PrzywrocZaznaczenieBezZmianyEdytora()
    {
        _trwaZmianaWyboru = true;
        try
        {
            if (_stan.WybranaNotatka is null)
            {
                ListaNotatek.SelectedItem = null;
            }
            else if (ListaNotatek.ItemsSource is IEnumerable<ElementListyNotatki> elementy)
            {
                ListaNotatek.SelectedItem = elementy.FirstOrDefault(e => e.Zrodlo.Id == _stan.WybranaNotatka.Id);
            }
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

    private DecyzjaNiezapisanychZmian ZapytajONiezapisaneZmiany()
    {
        var wybor = MessageBox.Show(
            this,
            "Masz niezapisane zmiany w bieżącej notatce. Czy zapisać je przed kontynuowaniem?\n\nTak — zapisz zmiany\nNie — odrzuć zmiany\nAnuluj — wróć do edycji",
            "Niezapisane zmiany",
            MessageBoxButton.YesNoCancel,
            MessageBoxImage.Question,
            MessageBoxResult.Yes);

        return wybor switch
        {
            MessageBoxResult.Yes => DecyzjaNiezapisanychZmian.Zapisz,
            MessageBoxResult.No => DecyzjaNiezapisanychZmian.Odrzuc,
            _ => DecyzjaNiezapisanychZmian.Anuluj
        };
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

        if (_stan.WybranaNotatka is not null && element.Zrodlo.Id == _stan.WybranaNotatka.Id)
        {
            return;
        }

        var doceloweId = element.Zrodlo.Id;
        var moznaOpuscic = _stan.SprobujOpuscicEdytor(
            PoleTytulu.Text,
            PoleTresci.Text,
            ZapytajONiezapisaneZmiany,
            DateTimeOffset.Now,
            out var komunikat,
            out var zapisano);

        if (!moznaOpuscic)
        {
            PrzywrocZaznaczenieBezZmianyEdytora();
            if (!string.IsNullOrWhiteSpace(komunikat))
            {
                PokazKomunikat(komunikat);
            }
            return;
        }

        UkryjKomunikat();
        var wybrana = _stan.Wybierz(doceloweId);
        if (wybrana is null)
        {
            return;
        }

        if (zapisano)
        {
            OdswiezListe(wybrana.Id);
        }

        PoleTytulu.Text = wybrana.Title;
        PoleTresci.Text = wybrana.Content;
        PrzyciskUsun.IsEnabled = _stan.CzyMoznaUsunac;
    }

    private void PrzyciskNowa_Click(object sender, RoutedEventArgs e)
    {
        var moznaOpuscic = _stan.SprobujOpuscicEdytor(
            PoleTytulu.Text,
            PoleTresci.Text,
            ZapytajONiezapisaneZmiany,
            DateTimeOffset.Now,
            out var komunikat,
            out var zapisano);

        if (!moznaOpuscic)
        {
            if (!string.IsNullOrWhiteSpace(komunikat))
            {
                PokazKomunikat(komunikat);
            }
            return;
        }

        UkryjKomunikat();
        if (zapisano)
        {
            OdswiezListe(wybierzId: null);
        }

        PrzejdzDoNowejNotatki();
        PoleTytulu.Focus();
    }

    private void PrzyciskZapisz_Click(object sender, RoutedEventArgs e)
    {
        ZapiszBiezacaNotatke();
    }

    private void PrzyciskUsun_Click(object sender, RoutedEventArgs e)
    {
        if (_stan.WybranaNotatka is null)
        {
            return;
        }

        var potwierdzenie = MessageBox.Show(
            this,
            "Czy na pewno chcesz usunąć wybraną notatkę?",
            "Potwierdzenie usunięcia",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning,
            MessageBoxResult.No);

        if (potwierdzenie != MessageBoxResult.Yes)
        {
            return;
        }

        var wynik = _stan.UsunWybrana();
        if (!wynik.Powodzenie)
        {
            if (!string.IsNullOrWhiteSpace(wynik.Komunikat))
            {
                PokazKomunikat(wynik.Komunikat);
            }
            return;
        }

        UkryjKomunikat();
        OdswiezListe(wybierzId: null);
        PrzejdzDoNowejNotatki();
        PoleTytulu.Focus();
    }

    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.S && Keyboard.Modifiers == ModifierKeys.Control)
        {
            e.Handled = true;
            ZapiszBiezacaNotatke();
        }
    }

    private void Window_Closing(object? sender, CancelEventArgs e)
    {
        var moznaZamknac = _stan.SprobujOpuscicEdytor(
            PoleTytulu.Text,
            PoleTresci.Text,
            ZapytajONiezapisaneZmiany,
            DateTimeOffset.Now,
            out var komunikat,
            out _);

        if (!moznaZamknac)
        {
            e.Cancel = true;
            if (!string.IsNullOrWhiteSpace(komunikat))
            {
                PokazKomunikat(komunikat);
            }
        }
    }
}

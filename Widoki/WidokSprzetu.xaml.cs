using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using MojaFirma2026.Dane;
using MojaFirma2026.Modele;

namespace MojaFirma2026.Widoki
{
    // Klasa odpowiada za działanie modułu Sprzęt.
    // Dziedziczy po UserControl, dlatego możemy umieścić
    // ten widok wewnątrz głównego okna aplikacji.
    public partial class WidokSprzetu : UserControl
    {
        // Obiekt warstwy danych odpowiada za komunikację z SQL Server.
        private readonly SprzetBaza sprzetBaza = new SprzetBaza();

        // Pełna lista sprzętu pozostaje niezależna od wybranych filtrów.
        private List<SprzetSzczegoly> listaSprzetu = new List<SprzetSzczegoly>();
        private ListCollectionView? widokSprzetu;

        // Pomijamy zdarzenia podczas inicjalizacji i zmiany listy typów.
        private bool czyWczytywanie = true;
        private readonly CultureInfo kultura = CultureInfo.GetCultureInfo("pl-PL");
        private int liczbaBrakowWartosci = 0;

        // Konstruktor tworzy kontrolki z pliku XAML.
        // Dane pobierzemy dopiero po wejściu do modułu.
        public WidokSprzetu()
        {
            InitializeComponent();
            czyWczytywanie = false;
        }

        // =============================================
        // POBIERANIE SPRZĘTU I OBLICZANIE STATYSTYK
        // =============================================

        // Metoda publiczna, aby można było ją wywołać
        // także z głównego okna aplikacji.
        public void WczytajSprzet()
        {
            try
            {
                // Pobieramy urządzenia wraz z ich statusami.
                listaSprzetu = sprzetBaza.PobierzSprzet();

                // Przygotowujemy zmienne do obliczenia statystyk.
                int liczbaPrzydzielonych = 0;
                int liczbaDostepnych = 0;
                liczbaBrakowWartosci = 0;
                decimal sumaWartosci = 0m;

                // Przechodzimy przez wszystkie pobrane urządzenia.
                foreach (SprzetSzczegoly sprzet in listaSprzetu)
                {
                    // Sumujemy tylko podane wartości.
                    // NULL oznacza nieznaną wartość, a nie zero złotych.
                    if (sprzet.Wartosc.HasValue)
                    {
                        sumaWartosci += sprzet.Wartosc.Value;
                    }
                    else
                    {
                        liczbaBrakowWartosci++;
                    }

                    // Status został już obliczony przez zapytanie SQL.
                    if (sprzet.StatusSprzetu == "Przydzielony")
                    {
                        liczbaPrzydzielonych++;
                    }
                    else if (sprzet.StatusSprzetu == "Dostępny")
                    {
                        liczbaDostepnych++;
                    }
                }

                // Odświeżamy dostępne typy i zachowujemy wybrany typ,
                // o ile nadal występuje w bazie.
                WczytajFiltrTypu();

                // Tworzymy widok kolekcji z aktualnym filtrem.
                widokSprzetu = new ListCollectionView(listaSprzetu);
                widokSprzetu.Culture = kultura;
                widokSprzetu.Filter = CzyPasujeDoFiltrow;
                TabelaSprzetu.ItemsSource = null;
                TabelaSprzetu.ItemsSource = widokSprzetu;

                // Aktualizujemy cztery kafelki statystyk.
                LiczbaSprzetu.Text = listaSprzetu.Count.ToString();
                LiczbaPrzydzielonych.Text = liczbaPrzydzielonych.ToString();
                LiczbaDostepnych.Text = liczbaDostepnych.ToString();

                // Format N2 wyświetla dwa miejsca po przecinku.
                // Polska kultura zapewnia polski format liczb.

                // Jeśli istnieją urządzenia, ale żadna wartość nie jest
                // znana, pokazujemy kreskę zamiast mylącej sumy 0 zł.
                if (listaSprzetu.Count > 0 &&
                    liczbaBrakowWartosci == listaSprzetu.Count)
                {
                    WartoscSprzetu.Text = "—";
                }
                else
                {
                    WartoscSprzetu.Text = sumaWartosci.ToString("N2", kultura) + " zł";
                }

                // Licznik dotyczy wyników filtrowania, kafelki całego sprzętu.
                AktualizujLicznik();

                InformacjaSprzetu.Foreground =
                    new SolidColorBrush(Color.FromRgb(100, 116, 139));
            }
            catch (Exception ex)
            {
                // W razie błędu nie pozostawiamy nieaktualnych danych.
                listaSprzetu = new List<SprzetSzczegoly>();
                widokSprzetu = null;
                liczbaBrakowWartosci = 0;
                TabelaSprzetu.ItemsSource = null;
                LiczbaSprzetu.Text = "—";
                WartoscSprzetu.Text = "—";
                LiczbaPrzydzielonych.Text = "—";
                LiczbaDostepnych.Text = "—";

                // Informujemy użytkownika o problemie z bazą danych.
                InformacjaSprzetu.Text = "Nie udało się pobrać sprzętu.";
                InformacjaSprzetu.Foreground = Brushes.IndianRed;

                MessageBox.Show(
                    "Wystąpił błąd podczas pobierania sprzętu.\n\n" + ex.Message,
                    "Błąd pobierania danych",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }

        // =============================================
        // WYSZUKIWANIE I FILTROWANIE SPRZĘTU
        // =============================================

        // Lista typów powstaje z pełnej listy sprzętu, a nie tylko z wyników filtra.
        private void WczytajFiltrTypu()
        {
            string poprzedniTyp = FiltrTypu.SelectedValue as string ?? "";
            StringComparer porownanie = StringComparer.Create(kultura, true);
            SortedSet<string> typy = new SortedSet<string>(porownanie);
            foreach (SprzetSzczegoly sprzet in listaSprzetu)
            {
                if (!string.IsNullOrWhiteSpace(sprzet.Typ))
                    typy.Add(sprzet.Typ);
            }

            // Pusty klucz oznacza brak filtra. Pozostałe klucze to rzeczywiste typy.
            List<KeyValuePair<string, string>> opcje = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("", "Wszystkie typy")
            };
            int wybranyIndeks = 0;
            foreach (string typ in typy)
            {
                opcje.Add(new KeyValuePair<string, string>(typ, typ));
                if (porownanie.Equals(typ, poprzedniTyp))
                    wybranyIndeks = opcje.Count - 1;
            }

            // Zmiana źródła ComboBox wywołuje zdarzenia; chwilowo je pomijamy.
            czyWczytywanie = true;
            try
            {
                FiltrTypu.ItemsSource = opcje;
                FiltrTypu.SelectedIndex = wybranyIndeks;
            }
            finally
            {
                czyWczytywanie = false;
            }
        }

        // Wszystkie aktywne filtry muszą być spełnione jednocześnie.
        private bool CzyPasujeDoFiltrow(object element)
        {
            if (!(element is SprzetSzczegoly sprzet))
                return false;

            string typ = FiltrTypu.SelectedValue as string ?? "";
            if (typ.Length > 0 && kultura.CompareInfo.Compare(
                sprzet.Typ, typ, CompareOptions.IgnoreCase) != 0)
                return false;

            if (FiltrDostepnosci.SelectedIndex == 1 && sprzet.StatusSprzetu != "Przydzielony")
                return false;
            if (FiltrDostepnosci.SelectedIndex == 2 && sprzet.StatusSprzetu != "Dostępny")
                return false;

            string tekst = PoleSzukaj.Text.Trim();
            if (tekst.Length == 0)
                return true;

            // Liczba może oznaczać ID albo fragment numeru seryjnego.
            // Pozostałe frazy wyszukujemy również w nazwie i typie urządzenia.
            return (int.TryParse(tekst, out int id) && sprzet.IdSprzetu == id)
                || ZawieraTekst(sprzet.Nazwa, tekst)
                || ZawieraTekst(sprzet.Typ, tekst)
                || ZawieraTekst(sprzet.NumerSeryjny, tekst);
        }

        // Wyszukiwanie tekstowe nie rozróżnia wielkości liter.
        private bool ZawieraTekst(string? wartosc, string tekst)
        {
            return kultura.CompareInfo.IndexOf(wartosc ?? "", tekst,
                CompareOptions.IgnoreCase) >= 0;
        }

        // Filtrowanie odbywa się w pamięci, bez dodatkowych zapytań SQL.
        private void ZastosujFiltry()
        {
            if (czyWczytywanie || widokSprzetu == null)
                return;

            // Nie pozostawiamy zaznaczenia urządzenia ukrytego przez filtr.
            TabelaSprzetu.SelectedItem = null;
            widokSprzetu.Refresh();
            AktualizujLicznik();
        }

        private void AktualizujLicznik()
        {
            if (widokSprzetu == null)
                return;

            InformacjaSprzetu.Text =
                $"Wyświetlono: {widokSprzetu.Count} z {listaSprzetu.Count} urządzeń";
            // Zachowujemy informację o nieznanej wartości wyposażenia całej firmy.
            if (liczbaBrakowWartosci > 0)
            {
                InformacjaSprzetu.Text += " | Brak wartości dla urządzeń: "
                    + liczbaBrakowWartosci + " (suma obejmuje tylko znane wartości)";
            }
        }

        private void PoleSzukaj_TextChanged(object sender, TextChangedEventArgs e)
        {
            ZastosujFiltry();
        }

        private void FiltrTypu_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ZastosujFiltry();
        }

        private void FiltrDostepnosci_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ZastosujFiltry();
        }

        // Czyścimy wszystkie pola, a widok odświeżamy jeden raz.
        private void PrzyciskWyczyscFiltry_Click(object sender, RoutedEventArgs e)
        {
            czyWczytywanie = true;
            try
            {
                PoleSzukaj.Clear();
                FiltrTypu.SelectedIndex = 0;
                FiltrDostepnosci.SelectedIndex = 0;
            }
            finally
            {
                czyWczytywanie = false;
            }
            ZastosujFiltry();
        }

        // =============================================
        // DODAWANIE NOWEGO SPRZĘTU
        // =============================================

        // Metoda uruchamiana po kliknięciu przycisku Dodaj.
        private void PrzyciskDodaj_Click(object sender, RoutedEventArgs e)
        {
            // Tworzymy nowy obiekt formularza dodawania sprzętu.
            OknoSprzetu okno = new OknoSprzetu();

            // Pobieramy główne okno, w którym znajduje się nasz widok.
            Window? glowneOkno = Window.GetWindow(this);

            // Ustawiamy właściciela formularza, aby był powiązany
            // z głównym oknem aplikacji.
            if (glowneOkno != null)
            {
                okno.Owner = glowneOkno;
            }

            // Otwieramy formularz jako okno dialogowe.
            // Użytkownik musi zakończyć dodawanie albo je anulować.
            bool? wynik = okno.ShowDialog();

            // Formularz zwraca true tylko po udanym zapisie do bazy.
            if (wynik == true)
            {
                // Ponownie pobieramy dane z SQL Server.
                // Aktualizujemy tabelę i wszystkie cztery kafelki.
                WczytajSprzet();
            }

            // Po anulowaniu nie wykonujemy żadnej dodatkowej operacji.
        }

        // =============================================
        // EDYTOWANIE ISTNIEJĄCEGO SPRZĘTU
        // =============================================

        // Metoda uruchamiana po kliknięciu przycisku Edytuj.
        private void PrzyciskEdytuj_Click(object sender, RoutedEventArgs e)
        {
            // Sprawdzamy, czy użytkownik zaznaczył urządzenie w tabeli.
            // Operator is pozwala jednocześnie sprawdzić typ obiektu
            // i przypisać zaznaczony rekord do zmiennej sprzet.
            if (!(TabelaSprzetu.SelectedItem is SprzetSzczegoly sprzet))
            {
                MessageBox.Show(
                    "Zaznacz urządzenie, które chcesz edytować.",
                    "Edycja sprzętu",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            // Wywołujemy przeciążony konstruktor formularza.
            // SprzetSzczegoly dziedziczy po klasie Sprzet,
            // dlatego możemy przekazać zaznaczony obiekt do konstruktora.
            OknoSprzetu okno = new OknoSprzetu(sprzet);

            // Powiązujemy formularz z głównym oknem aplikacji.
            Window? glowneOkno = Window.GetWindow(this);
            if (glowneOkno != null)
            {
                okno.Owner = glowneOkno;
            }

            // Otwieramy formularz w trybie edycji.
            // Zwróci true tylko po prawidłowym zapisie zmian do SQL Server.
            bool? wynik = okno.ShowDialog();

            if (wynik == true)
            {
                // Ponownie pobieramy dane, aby tabela i cztery kafelki
                // pokazywały aktualny stan wyposażenia przedsiębiorstwa.
                WczytajSprzet();
            }

            // Anulowanie formularza nie zmienia danych w bazie.
        }

        // =============================================
        // USUWANIE SPRZĘTU
        // =============================================

        // Metoda uruchamiana po kliknięciu przycisku Usuń.
        private void PrzyciskUsun_Click(object sender, RoutedEventArgs e)
        {
            // Sprawdzamy, czy użytkownik zaznaczył urządzenie w tabeli.
            if (!(TabelaSprzetu.SelectedItem is SprzetSzczegoly sprzet))
            {
                MessageBox.Show(
                    "Zaznacz urządzenie, które chcesz usunąć.",
                    "Usuwanie sprzętu",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            // Wyświetlamy dane konkretnego urządzenia przed usunięciem.
            // Numer seryjny pozwala odróżnić urządzenia o tej samej nazwie.
            string komunikat =
                "Czy na pewno chcesz usunąć urządzenie?\n\n" +
                "ID: " + sprzet.IdSprzetu + "\n" +
                "Nazwa: " + sprzet.Nazwa + "\n" +
                "Numer seryjny: " + sprzet.NumerSeryjny + "\n" +
                "Status (według tabeli): " + sprzet.StatusSprzetu + "\n\n" +
                "Sprzęt posiadający historię przydziałów nie może zostać usunięty.\n" +
                "Tej operacji nie można cofnąć z poziomu aplikacji.";

            // Domyślna odpowiedź Nie chroni przed przypadkowym usunięciem.
            MessageBoxResult wynik = MessageBox.Show(
                komunikat,
                "Potwierdzenie usunięcia sprzętu",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning,
                MessageBoxResult.No);

            // Tylko odpowiedź Tak pozwala kontynuować operację.
            if (wynik != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                // Warstwa danych sprawdza aktualne i zakończone przydziały.
                // Sam status Dostępny nie wystarcza do usunięcia urządzenia.
                // Klucz obcy w SQL Server stanowi dodatkowe zabezpieczenie.
                sprzetBaza.UsunSprzet(sprzet.IdSprzetu);
            }
            catch (InvalidOperationException ex)
            {
                // Wyświetlamy powód odmowy usunięcia z warstwy danych.
                MessageBox.Show(
                    ex.Message,
                    "Nie można usunąć sprzętu",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }
            catch (Exception ex)
            {
                // Obsługujemy pozostałe błędy, np. brak połączenia z bazą.
                MessageBox.Show(
                    "Wystąpił błąd podczas usuwania sprzętu.\n\n" + ex.Message,
                    "Błąd usuwania danych",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            // Po udanym DELETE odświeżamy tabelę i wszystkie cztery kafelki.
            WczytajSprzet();

            // Potwierdzamy wykonanie operacji w bazie danych.
            MessageBox.Show(
                "Sprzęt został pomyślnie usunięty z bazy danych.",
                "Usuwanie sprzętu",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        // =============================================
        // ODŚWIEŻANIE DANYCH
        // =============================================

        // Metoda uruchamiana po kliknięciu przycisku Odśwież.
        private void PrzyciskOdswiez_Click(object sender, RoutedEventArgs e)
        {
            // Ponownie pobieramy sprzęt i aktualizujemy statystyki.
            WczytajSprzet();
        }
    }
}

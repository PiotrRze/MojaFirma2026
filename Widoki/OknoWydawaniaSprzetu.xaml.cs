using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using MojaFirma2026.Dane;
using MojaFirma2026.Modele;

namespace MojaFirma2026.Widoki
{
    // Okno dialogowe służące do wydawania sprzętu pracownikom.
    // Dziedziczy po klasie Window z biblioteki WPF.
    public partial class OknoWydawaniaSprzetu : Window
    {
        // Korzystamy z istniejących klas dostępu do danych.
        // Nie powielamy zapytań SQL w kodzie formularza.
        private readonly PracownicyBaza pracownicyBaza = new PracownicyBaza();
        private readonly SprzetBaza sprzetBaza = new SprzetBaza();
        private readonly PrzydzialySprzetuBaza przydzialyBaza =
            new PrzydzialySprzetuBaza();

        // Zapamiętujemy błąd ręcznego wpisania daty.
        private bool blednaData;

        // Konstruktor okna wydawania sprzętu.
        public OknoWydawaniaSprzetu()
        {
            // Wczytujemy kontrolki z pliku XAML.
            InitializeComponent();

            // Domyślnie proponujemy aktualną datę wydania.
            // Użytkownik może wybrać wcześniejszą datę.
            PoleDataOd.DisplayDateEnd = DateTime.Today;
            PoleDataOd.SelectedDate = DateTime.Today;

            // Za każdym otwarciem formularza pobieramy aktualne listy.
            WczytajListy();
        }

        // =============================================
        // POBIERANIE PRACOWNIKÓW I DOSTĘPNEGO SPRZĘTU
        // =============================================

        private void WczytajListy()
        {
            // Do czasu poprawnego odczytu blokujemy możliwość wydania.
            PrzyciskZapisz.IsEnabled = false;
            KomunikatFormularza.Text = "";
            InformacjaSprzetu.Text = "";
            ListaPracownikow.ItemsSource = null;
            ListaSprzetu.ItemsSource = null;

            try
            {
                // Pobieramy pracowników i sortujemy według nazwiska,
                // imienia oraz identyfikatora (gdy nazwiska się powtarzają).
                List<PracownikSzczegoly> pracownicy = pracownicyBaza
                    .PobierzPracownikow()
                    .OrderBy(p => p.Nazwisko)
                    .ThenBy(p => p.Imie)
                    .ThenBy(p => p.IdPracownika)
                    .ToList();

                // Pobieramy sprzęt za pomocą istniejącej metody.
                // Status Dostępny oznacza brak aktywnego przydziału.
                List<SprzetSzczegoly> dostepnySprzet = new List<SprzetSzczegoly>();
                foreach (SprzetSzczegoly sprzet in sprzetBaza.PobierzSprzet())
                {
                    if (sprzet.StatusSprzetu == "Dostępny")
                    {
                        dostepnySprzet.Add(sprzet);
                    }
                }

                // Przekazujemy obiekty do kontrolek ComboBox.
                ListaPracownikow.ItemsSource = pracownicy;
                ListaSprzetu.ItemsSource = dostepnySprzet;
                InformacjaSprzetu.Text = "Liczba dostępnych urządzeń: " + dostepnySprzet.Count;

                // Nie wybieramy urządzenia ani pracownika automatycznie.
                // Użytkownik musi świadomie wskazać obie pozycje.
                ListaPracownikow.SelectedIndex = -1;
                ListaSprzetu.SelectedIndex = -1;

                if (pracownicy.Count == 0)
                {
                    KomunikatFormularza.Text = "Brak pracowników w bazie danych.";
                }
                else if (dostepnySprzet.Count == 0)
                {
                    KomunikatFormularza.Text =
                        "Brak dostępnych urządzeń. Dodaj nowe urządzenie w module Sprzęt.";
                }
                else
                {
                    PrzyciskZapisz.IsEnabled = true;
                }
            }
            catch (Exception ex)
            {
                // W razie błędu nie pozwalamy zapisać niekompletnych danych.
                KomunikatFormularza.Text = "Nie udało się pobrać danych.\n" + ex.Message;
            }
        }

        // Ustawiamy fokus na liście pracowników po otwarciu okna.
        private void OknoWydawaniaSprzetu_Loaded(object sender, RoutedEventArgs e)
        {
            ListaPracownikow.Focus();
        }

        // Obsługa niepoprawnej daty w kontrolce DatePicker.
        private void DataOd_Blad(object sender, DatePickerDateValidationErrorEventArgs e)
        {
            // Nie dopuszczamy do przerwania działania aplikacji przez wyjątek.
            e.ThrowException = false;
            blednaData = true;
            KomunikatFormularza.Text = "Podaj prawidłową datę wydania.";
        }

        // =============================================
        // WALIDACJA I ZAPIS PRZYDZIAŁU
        // =============================================

        private void PrzyciskZapisz_Click(object sender, RoutedEventArgs e)
        {
            KomunikatFormularza.Text = "";

            // DatePicker może przywrócić poprzednią wartość po błędzie.
            // W takim przypadku wymagamy ponownego sprawdzenia daty.
            if (blednaData)
            {
                blednaData = false;
                KomunikatFormularza.Text = "Sprawdź widoczną datę wydania i ponownie zatwierdź.";
                PoleDataOd.Focus();
                return;
            }

            // SelectedItem zwraca cały obiekt, a nie tylko jego nazwę.
            // Sprawdzamy jego typ i odczytujemy identyfikator.
            if (!(ListaPracownikow.SelectedItem is PracownikSzczegoly pracownik))
            {
                KomunikatFormularza.Text = "Wybierz pracownika.";
                ListaPracownikow.Focus();
                return;
            }

            if (!(ListaSprzetu.SelectedItem is SprzetSzczegoly sprzet))
            {
                KomunikatFormularza.Text = "Wybierz dostępne urządzenie.";
                ListaSprzetu.Focus();
                return;
            }

            // Sprawdzamy również tekst daty, aby nie zapisać poprzedniej
            // wartości, gdy użytkownik wpisał nową datę ręcznie.
            if (!DateTime.TryParse(PoleDataOd.Text, new CultureInfo("pl-PL"),
                    DateTimeStyles.None, out DateTime dataWydania) ||
                dataWydania.Date > DateTime.Today)
            {
                KomunikatFormularza.Text = "Podaj datę wydania nie późniejszą niż dzisiaj.";
                PoleDataOd.Focus();
                return;
            }

            try
            {
                // Tworzymy nowy obiekt przydziału zgodny z tabelą SQL.
                PrzydzialSprzetu przydzial = new PrzydzialSprzetu();
                przydzial.IdPracownika = pracownik.IdPracownika;
                przydzial.IdSprzetu = sprzet.IdSprzetu;
                przydzial.DataOd = dataWydania.Date;
                przydzial.DataDo = null;

                // Metoda z kroku 88 jeszcze raz sprawdzi dostępność,
                // złożony klucz główny oraz daty w transakcji SQL.
                // Lista w oknie może być nieaktualna, gdy pracuje inny użytkownik.
                przydzialyBaza.WydajSprzet(przydzial);
            }
            catch (Exception ex)
            {
                // Przy błędzie formularz pozostaje otwarty.
                // W bazie nie powinien powstać niezatwierdzony przydział.
                KomunikatFormularza.Text = "Nie udało się wydać sprzętu.\n" + ex.Message;
                return;
            }

            MessageBox.Show(this, "Sprzęt został pomyślnie wydany pracownikowi.",
                "Wydawanie sprzętu", MessageBoxButton.OK, MessageBoxImage.Information);

            // True informuje widok przydziałów o udanym zapisie.
            // Po zamknięciu okna widok będzie mógł odświeżyć tabelę.
            DialogResult = true;
        }

        // Anulowanie nie wykonuje żadnej operacji zapisu.
        private void PrzyciskAnuluj_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}

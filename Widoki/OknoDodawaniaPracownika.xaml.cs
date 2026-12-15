
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using MojaFirma2026.Dane;
using MojaFirma2026.Modele;

namespace MojaFirma2026.Widoki
{
    // Klasa odpowiada za działanie okna
    // służącego do dodawania nowego pracownika.
    // Dziedziczy po klasie Window.
    public partial class OknoDodawaniaPracownika : Window
    {
        // Tworzymy obiekt klasy odpowiedzialnej
        // za operacje na tabeli pracowników.
        private readonly PracownicyBaza pracownicyBaza =
            new PracownicyBaza();

        // Tworzymy obiekt klasy pobierającej
        // działy i stanowiska z bazy danych.
        private readonly SlownikiBaza slownikiBaza =
            new SlownikiBaza();

        // Zmienna informuje, czy podczas wpisywania
        // daty wystąpił błąd.
        private bool blednaData = false;

        // Konstruktor okna dodawania pracownika.
        // Jest wykonywany podczas otwierania formularza.
        public OknoDodawaniaPracownika()
        {
            // Wczytujemy elementy graficzne z pliku XAML.
            InitializeComponent();

            // Domyślnie ustawiamy dzisiejszą datę zatrudnienia.
            // Użytkownik może ją później zmienić.
            PoleDataZatrudnienia.SelectedDate = DateTime.Today;

            // Pobieramy działy i stanowiska z SQL Server.
            WczytajSlowniki();
        }

        // =============================================
        // POBIERANIE DZIAŁÓW I STANOWISK
        // =============================================

        // Metoda pobiera dane potrzebne do uzupełnienia
        // list rozwijanych w naszym formularzu.
        private void WczytajSlowniki()
        {
            try
            {
                // Pobieramy wszystkie działy z bazy.
                List<Dzial> dzialy =
                    slownikiBaza.PobierzDzialy();

                // Pobieramy wszystkie stanowiska z bazy.
                List<Stanowisko> stanowiska =
                    slownikiBaza.PobierzStanowiska();

                // Przypisujemy dane do list rozwijanych.
                ListaDzialow.ItemsSource = dzialy;
                ListaStanowisk.ItemsSource = stanowiska;

                // Na początku nie wybieramy żadnego działu
                // ani stanowiska za użytkownika.
                ListaDzialow.SelectedIndex = -1;
                ListaStanowisk.SelectedIndex = -1;

                // Sprawdzamy, czy pobrane listy nie są puste.
                if (dzialy.Count == 0 || stanowiska.Count == 0)
                {
                    // Bez działów lub stanowisk nie możemy
                    // prawidłowo dodać pracownika.
                    KomunikatFormularza.Text =
                        "Brak działów lub stanowisk w bazie danych.";

                    PrzyciskZapisz.IsEnabled = false;
                }
            }
            catch (Exception ex)
            {
                // Jeżeli wystąpi błąd pobierania danych,
                // blokujemy możliwość zapisania pracownika.
                PrzyciskZapisz.IsEnabled = false;

                // Wyświetlamy informację o błędzie.
                KomunikatFormularza.Text =
                    "Nie udało się pobrać działów lub stanowisk.";

                MessageBox.Show(
                    "Wystąpił błąd podczas pobierania danych.\n\n"
                    + ex.Message,
                    "Błąd bazy danych",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }

        // =============================================
        // OBSŁUGA BŁĘDNEJ DATY
        // =============================================

        // Metoda wykonuje się, gdy użytkownik wpisze
        // nieprawidłową datę w polu DatePicker.
        private void Data_Blad(
            object sender, DatePickerDateValidationErrorEventArgs e)
        {
            // Zapamiętujemy informację o błędzie.
            blednaData = true;

            // Nie dopuszczamy do przerwania działania programu.
            e.ThrowException = false;

            // Informujemy użytkownika o problemie.
            KomunikatFormularza.Text =
                "Wprowadzono nieprawidłową datę. Sprawdź pola dat.";
        }

        // =============================================
        // SPRAWDZANIE POPRAWNOŚCI DANYCH
        // =============================================

        // Metoda sprawdza poprawność danych w formularzu.
        // Zwraca true, jeżeli można zapisać pracownika.
        // Zwraca false, jeżeli dane wymagają poprawienia.
        private bool SprawdzDane()
        {
            // Usuwamy poprzedni komunikat.
            KomunikatFormularza.Text = "";

            // Sprawdzamy, czy wystąpił błąd wpisywania daty.
            if (blednaData)
            {
                blednaData = false;

                KomunikatFormularza.Text =
                    "Sprawdź poprawność dat przed zapisaniem.";

                return false;
            }

            // Sprawdzamy, czy użytkownik wpisał imię.
            if (string.IsNullOrWhiteSpace(PoleImie.Text))
            {
                KomunikatFormularza.Text =
                    "Należy podać imię pracownika.";

                PoleImie.Focus();

                return false;
            }

            // Sprawdzamy, czy użytkownik wpisał nazwisko.
            if (string.IsNullOrWhiteSpace(PoleNazwisko.Text))
            {
                KomunikatFormularza.Text =
                    "Należy podać nazwisko pracownika.";

                PoleNazwisko.Focus();

                return false;
            }

            // Sprawdzamy długość pól tekstowych.
            // W bazie danych mają typ nvarchar(50).
            if (PoleImie.Text.Trim().Length > 50 ||
                PoleNazwisko.Text.Trim().Length > 50 ||
                PoleMiasto.Text.Trim().Length > 50)
            {
                KomunikatFormularza.Text =
                    "Imię, nazwisko i miasto mogą mieć maksymalnie 50 znaków.";

                return false;
            }

            // Sprawdzamy, czy podano datę zatrudnienia.
            if (!PoleDataZatrudnienia.SelectedDate.HasValue)
            {
                KomunikatFormularza.Text =
                    "Należy podać datę zatrudnienia.";

                return false;
            }

            // Data urodzenia jest opcjonalna.
            // Jeżeli została podana, sprawdzamy jej poprawność.
            if (PoleDataUrodzenia.SelectedDate.HasValue)
            {
                // Pobieramy wybraną datę urodzenia.
                DateTime dataUrodzenia =
                    PoleDataUrodzenia.SelectedDate.Value;

                // Data urodzenia nie może być w przyszłości.
                if (dataUrodzenia > DateTime.Today)
                {
                    KomunikatFormularza.Text =
                        "Data urodzenia nie może być w przyszłości.";

                    return false;
                }

                // Data zatrudnienia nie może być wcześniejsza
                // od daty urodzenia pracownika.
                if (PoleDataZatrudnienia.SelectedDate.Value
                    < dataUrodzenia)
                {
                    KomunikatFormularza.Text =
                        "Data zatrudnienia nie może być wcześniejsza od daty urodzenia.";

                    return false;
                }
            }

            // Pensja nie jest obowiązkowa.
            // Sprawdzamy ją tylko wtedy, gdy podano wartość.
            if (!string.IsNullOrWhiteSpace(PolePensja.Text))
            {
                // Ustawiamy polski format liczb.
                CultureInfo kultura = new CultureInfo("pl-PL");

                // Próbujemy zamienić wpisany tekst na liczbę.
                // TryParse zwraca false, jeżeli tekst
                // nie jest prawidłową liczbą.
                bool poprawnaPensja = decimal.TryParse(
                    PolePensja.Text.Trim(),
                    NumberStyles.Number,
                    kultura,
                    out decimal pensja);

                // Jeżeli nie udało się odczytać liczby,
                // wyświetlamy odpowiedni komunikat.
                if (!poprawnaPensja)
                {
                    KomunikatFormularza.Text =
                        "Podaj prawidłową pensję, np. 6500,00.";

                    PolePensja.Focus();

                    return false;
                }

                // Wynagrodzenie nie może być ujemne.
                if (pensja < 0)
                {
                    KomunikatFormularza.Text =
                        "Pensja nie może być ujemna.";

                    return false;
                }

                // Sprawdzamy maksymalną wartość dla decimal(10,2).
                if (pensja > 99999999.99m)
                {
                    KomunikatFormularza.Text =
                        "Podana pensja jest zbyt wysoka.";

                    return false;
                }

                // Pensja może mieć maksymalnie
                // dwa znaczące miejsca po przecinku.
                if (decimal.Round(pensja, 2) != pensja)
                {
                    KomunikatFormularza.Text =
                        "Pensja może mieć maksymalnie dwa miejsca po przecinku.";

                    return false;
                }
            }

            // Sprawdzamy, czy wybrano dział pracownika.
            if (ListaDzialow.SelectedValue == null)
            {
                KomunikatFormularza.Text =
                    "Należy wybrać dział pracownika.";

                return false;
            }

            // Sprawdzamy, czy wybrano stanowisko.
            if (ListaStanowisk.SelectedValue == null)
            {
                KomunikatFormularza.Text =
                    "Należy wybrać stanowisko pracownika.";

                return false;
            }

            // Jeżeli wszystkie dane są prawidłowe,
            // pozwalamy na zapisanie pracownika.
            return true;
        }

        // =============================================
        // ZAPISYWANIE NOWEGO PRACOWNIKA
        // =============================================

        // Metoda wykonywana po kliknięciu przycisku Zapisz.
        private void PrzyciskZapisz_Click(
            object sender, RoutedEventArgs e)
        {
            // Najpierw sprawdzamy poprawność danych.
            if (!SprawdzDane())
            {
                // Jeżeli dane są niepoprawne,
                // kończymy działanie metody bez zapisu.
                return;
            }

            try
            {
                // Tworzymy nowy obiekt klasy Pracownik.
                Pracownik pracownik = new Pracownik();

                // Pobieramy imię i nazwisko z formularza.
                // Trim usuwa zbędne spacje z początku i końca.
                pracownik.Imie = PoleImie.Text.Trim();
                pracownik.Nazwisko = PoleNazwisko.Text.Trim();

                // Pobieramy datę urodzenia.
                // Jeżeli jej nie podano, pozostanie null.
                pracownik.DataUrodzenia =
                    PoleDataUrodzenia.SelectedDate;

                // Pobieramy obowiązkową datę zatrudnienia.
                pracownik.DataZatrudnienia =
                    PoleDataZatrudnienia.SelectedDate.Value;

                // Sprawdzamy, czy podano wynagrodzenie.
                if (string.IsNullOrWhiteSpace(PolePensja.Text))
                {
                    // Jeżeli nie podano pensji,
                    // ustawiamy wartość null.
                    pracownik.Pensja = null;
                }
                else
                {
                    // Zamieniamy tekst na liczbę dziesiętną
                    // zgodnie z polskim formatem liczb.
                    pracownik.Pensja = decimal.Parse(
                        PolePensja.Text.Trim(),
                        new CultureInfo("pl-PL"));
                }

                // Sprawdzamy, czy podano miasto.
                if (string.IsNullOrWhiteSpace(PoleMiasto.Text))
                {
                    pracownik.Miasto = null;
                }
                else
                {
                    pracownik.Miasto = PoleMiasto.Text.Trim();
                }

                // Pobieramy identyfikator wybranego działu.
                // Użytkownik widzi nazwę, ale baza potrzebuje ID.
                pracownik.IdDzialu =
                    Convert.ToInt32(ListaDzialow.SelectedValue);

                // Pobieramy identyfikator stanowiska.
                pracownik.IdStanowiska =
                    Convert.ToInt32(ListaStanowisk.SelectedValue);

                // Wywołujemy metodę zapisującą pracownika
                // w bazie SQL Server za pomocą INSERT.
                pracownicyBaza.DodajPracownika(pracownik);
            }
            catch (Exception ex)
            {
                // Jeżeli wystąpi błąd, informujemy użytkownika.
                // Formularz pozostaje otwarty.
                MessageBox.Show(
                    "Nie udało się zapisać pracownika.\n\n"
                    + ex.Message,
                    "Błąd zapisywania danych",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // Informujemy o prawidłowym zapisaniu pracownika.
            MessageBox.Show(
                this,
                "Pracownik został pomyślnie dodany do bazy danych.",
                "Dodawanie pracownika",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            // Zwracamy informację o udanym zapisie.
            // DialogResult zamknie również okno dialogowe.
            DialogResult = true;
        }

        // =============================================
        // ANULOWANIE DODAWANIA PRACOWNIKA
        // =============================================

        // Metoda wykonywana po kliknięciu przycisku Anuluj.
        private void PrzyciskAnuluj_Click(
            object sender, RoutedEventArgs e)
        {
            // Zwracamy false i zamykamy okno bez zapisu.
            DialogResult = false;
        }
    }
}

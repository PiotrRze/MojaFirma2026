using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using MojaFirma2026.Dane;
using MojaFirma2026.Modele;

namespace MojaFirma2026.Widoki
{
    // Klasa odpowiada za działanie formularza pracownika.
    // Dziedziczy po klasie Window i obsługuje dodawanie oraz edycję.
    public partial class OknoDodawaniaPracownika : Window
    {
        // Obiekt odpowiedzialny za operacje na tabeli pracowników.
        private readonly PracownicyBaza pracownicyBaza =
            new PracownicyBaza();

        // Obiekt pobierający działy i stanowiska z bazy danych.
        private readonly SlownikiBaza slownikiBaza =
            new SlownikiBaza();

        // Zmienna informuje, czy podczas wpisywania daty wystąpił błąd.
        private bool blednaData = false;

        // Jeżeli identyfikator ma wartość, edytujemy istniejącego pracownika.
        // Jeżeli jest null, dodajemy nowego pracownika.
        // Identyfikatora nie można zmienić w formularzu.
        private readonly int? idEdytowanegoPracownika;

        // =============================================
        // KONSTRUKTORY FORMULARZA
        // =============================================

        // Konstruktor bez parametrów służy do dodawania pracownika.
        public OknoDodawaniaPracownika()
        {
            // Wczytujemy elementy graficzne z pliku XAML.
            InitializeComponent();

            // Brak identyfikatora oznacza tryb dodawania.
            idEdytowanegoPracownika = null;

            // Domyślnie ustawiamy dzisiejszą datę zatrudnienia.
            PoleDataZatrudnienia.SelectedDate = DateTime.Today;

            // Pobieramy działy i stanowiska do list rozwijanych.
            WczytajSlowniki();
        }

        // Drugi konstruktor służy do edytowania pracownika.
        // : this() wywołuje pierwszy konstruktor, żeby nie powtarzać kodu.
        // Przyjmujemy klasę Pracownik, więc możemy też przekazać
        // obiekt klasy pochodnej PracownikSzczegoly.
        public OknoDodawaniaPracownika(Pracownik pracownik) : this()
        {
            // Zapamiętujemy ID wybranego pracownika.
            idEdytowanegoPracownika = pracownik.IdPracownika;

            // Zmieniamy tytuł okna oraz wygląd nagłówka.
            Title = "Edycja pracownika";
            NaglowekFormularza.Text = "Edycja pracownika";
            OpisFormularza.Text = "Zmień dane pracownika | ID: "
                + idEdytowanegoPracownika;
            IkonaFormularza.Text = "\uE70F";
            TekstPrzyciskuZapisz.Text = "Zapisz zmiany";

            // Uzupełniamy formularz dotychczasowymi danymi pracownika.
            WczytajDanePracownika(pracownik);
        }

        // Metoda uzupełnia wszystkie pola formularza danymi pracownika.
        // Nie zmieniamy przekazanego obiektu ani danych w bazie.
        private void WczytajDanePracownika(Pracownik pracownik)
        {
            // Uzupełniamy imię, nazwisko i daty.
            PoleImie.Text = pracownik.Imie;
            PoleNazwisko.Text = pracownik.Nazwisko;
            PoleDataUrodzenia.SelectedDate = pracownik.DataUrodzenia;
            PoleDataZatrudnienia.SelectedDate = pracownik.DataZatrudnienia;

            // Jeżeli pensja nie jest podana, pozostawiamy puste pole.
            // W przeciwnym razie wyświetlamy liczbę w polskim formacie.
            if (pracownik.Pensja.HasValue)
            {
                PolePensja.Text = pracownik.Pensja.Value.ToString(
                    "0.00", new CultureInfo("pl-PL"));
            }
            else
            {
                PolePensja.Text = "";
            }

            // Jeżeli miasto ma wartość null, wyświetlamy pusty tekst.
            PoleMiasto.Text = pracownik.Miasto ?? "";

            // Wybieramy dział i stanowisko na podstawie ich identyfikatorów.
            // Listy zostały wcześniej pobrane przez pierwszy konstruktor.
            ListaDzialow.SelectedValue = pracownik.IdDzialu;
            ListaStanowisk.SelectedValue = pracownik.IdStanowiska;
        }

        // =============================================
        // POBIERANIE DZIAŁÓW I STANOWISK
        // =============================================

        // Metoda pobiera dane potrzebne do list rozwijanych formularza.
        private void WczytajSlowniki()
        {
            try
            {
                // Pobieramy wszystkie działy oraz stanowiska z bazy.
                List<Dzial> dzialy = slownikiBaza.PobierzDzialy();
                List<Stanowisko> stanowiska = slownikiBaza.PobierzStanowiska();

                // Przypisujemy dane do list rozwijanych.
                ListaDzialow.ItemsSource = dzialy;
                ListaStanowisk.ItemsSource = stanowiska;

                // W trybie dodawania użytkownik sam wybiera obie wartości.
                ListaDzialow.SelectedIndex = -1;
                ListaStanowisk.SelectedIndex = -1;

                // Bez działów lub stanowisk nie możemy zapisać pracownika.
                if (dzialy.Count == 0 || stanowiska.Count == 0)
                {
                    KomunikatFormularza.Text =
                        "Brak działów lub stanowisk w bazie danych.";
                    PrzyciskZapisz.IsEnabled = false;
                }
            }
            catch (Exception ex)
            {
                // W przypadku błędu blokujemy możliwość zapisu.
                PrzyciskZapisz.IsEnabled = false;
                KomunikatFormularza.Text =
                    "Nie udało się pobrać działów lub stanowisk.";

                // Wyświetlamy opis błędu użytkownikowi.
                MessageBox.Show(
                    "Wystąpił błąd podczas pobierania danych.\n\n" + ex.Message,
                    "Błąd bazy danych", MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }

        // =============================================
        // OBSŁUGA BŁĘDNEJ DATY
        // =============================================

        // Metoda wykonuje się, gdy użytkownik wpisze nieprawidłową datę.
        private void Data_Blad(
            object sender, DatePickerDateValidationErrorEventArgs e)
        {
            // Zapamiętujemy błąd i nie przerywamy działania programu.
            blednaData = true;
            e.ThrowException = false;

            // Informujemy użytkownika o problemie.
            KomunikatFormularza.Text =
                "Wprowadzono nieprawidłową datę. Sprawdź pola dat.";
        }

        // =============================================
        // SPRAWDZANIE POPRAWNOŚCI DANYCH
        // =============================================

        // Metoda sprawdza poprawność danych w obu trybach formularza.
        // Zwraca true, jeżeli można wykonać zapis, albo false w razie błędu.
        private bool SprawdzDane()
        {
            // Usuwamy poprzedni komunikat.
            KomunikatFormularza.Text = "";

            // Blokujemy zapis po błędzie wpisywania daty.
            if (blednaData)
            {
                blednaData = false;
                KomunikatFormularza.Text =
                    "Sprawdź widoczne daty przed ponownym zapisaniem. " +
                    "Pole daty mogło przywrócić poprzednią wartość.";
                return false;
            }

            // Sprawdzamy obowiązkowe pola tekstowe.
            if (string.IsNullOrWhiteSpace(PoleImie.Text))
            {
                KomunikatFormularza.Text = "Należy podać imię pracownika.";
                PoleImie.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(PoleNazwisko.Text))
            {
                KomunikatFormularza.Text = "Należy podać nazwisko pracownika.";
                PoleNazwisko.Focus();
                return false;
            }

            // Pola w bazie mają typ nvarchar(50).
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
                KomunikatFormularza.Text = "Należy podać datę zatrudnienia.";
                return false;
            }

            // Data urodzenia jest opcjonalna.
            if (PoleDataUrodzenia.SelectedDate.HasValue)
            {
                DateTime dataUrodzenia = PoleDataUrodzenia.SelectedDate.Value;

                // Data urodzenia nie może być w przyszłości.
                if (dataUrodzenia > DateTime.Today)
                {
                    KomunikatFormularza.Text =
                        "Data urodzenia nie może być w przyszłości.";
                    return false;
                }

                // Data zatrudnienia nie może być wcześniejsza od urodzenia.
                if (PoleDataZatrudnienia.SelectedDate.Value < dataUrodzenia)
                {
                    KomunikatFormularza.Text =
                        "Data zatrudnienia nie może być wcześniejsza od daty urodzenia.";
                    return false;
                }
            }

            // Pensję sprawdzamy tylko wtedy, gdy podano wartość.
            if (!string.IsNullOrWhiteSpace(PolePensja.Text))
            {
                // Próbujemy zamienić tekst na liczbę w polskim formacie.
                CultureInfo kultura = new CultureInfo("pl-PL");
                bool poprawnaPensja = decimal.TryParse(
                    PolePensja.Text.Trim(), NumberStyles.Number,
                    kultura, out decimal pensja);

                if (!poprawnaPensja)
                {
                    KomunikatFormularza.Text = "Podaj prawidłową pensję, np. 6500,00.";
                    PolePensja.Focus();
                    return false;
                }

                // Wynagrodzenie nie może być ujemne.
                if (pensja < 0)
                {
                    KomunikatFormularza.Text = "Pensja nie może być ujemna.";
                    return false;
                }

                // Sprawdzamy maksymalną wartość dla decimal(10,2).
                if (pensja > 99999999.99m)
                {
                    KomunikatFormularza.Text = "Podana pensja jest zbyt wysoka.";
                    return false;
                }

                // Pensja może mieć maksymalnie dwa znaczące miejsca po przecinku.
                if (decimal.Round(pensja, 2) != pensja)
                {
                    KomunikatFormularza.Text =
                        "Pensja może mieć maksymalnie dwa miejsca po przecinku.";
                    return false;
                }
            }

            // Sprawdzamy, czy wybrano dział oraz stanowisko.
            if (ListaDzialow.SelectedValue == null)
            {
                KomunikatFormularza.Text = "Należy wybrać dział pracownika.";
                return false;
            }

            if (ListaStanowisk.SelectedValue == null)
            {
                KomunikatFormularza.Text = "Należy wybrać stanowisko pracownika.";
                return false;
            }

            // Wszystkie dane są prawidłowe.
            return true;
        }

        // =============================================
        // ZAPISYWANIE DANYCH PRACOWNIKA
        // =============================================

        // Metoda wykonywana po kliknięciu przycisku Zapisz.
        // W zależności od trybu dodaje pracownika lub aktualizuje jego dane.
        private void PrzyciskZapisz_Click(object sender, RoutedEventArgs e)
        {
            // Kończymy metodę bez zapisu, jeżeli dane są niepoprawne.
            if (!SprawdzDane())
            {
                return;
            }

            // Sprawdzamy, czy formularz został otwarty w trybie edycji.
            bool czyEdycja = idEdytowanegoPracownika.HasValue;

            try
            {
                // Tworzymy nowy obiekt, aby nie zmieniać danych
                // wyświetlanych w tabeli przed udanym zapisem.
                Pracownik pracownik = new Pracownik();

                // Pobieramy imię i nazwisko bez zbędnych spacji.
                pracownik.Imie = PoleImie.Text.Trim();
                pracownik.Nazwisko = PoleNazwisko.Text.Trim();

                // Pobieramy daty. Data zatrudnienia została sprawdzona.
                pracownik.DataUrodzenia = PoleDataUrodzenia.SelectedDate;
                pracownik.DataZatrudnienia = PoleDataZatrudnienia.SelectedDate.GetValueOrDefault();

                // Jeżeli nie podano pensji, ustawiamy null.
                if (string.IsNullOrWhiteSpace(PolePensja.Text))
                {
                    pracownik.Pensja = null;
                }
                else
                {
                    // Zamieniamy tekst na liczbę zgodnie z polskim formatem.
                    pracownik.Pensja = decimal.Parse(
                        PolePensja.Text.Trim(), new CultureInfo("pl-PL"));
                }

                // Puste pole miasta zapisujemy jako null.
                if (string.IsNullOrWhiteSpace(PoleMiasto.Text))
                {
                    pracownik.Miasto = null;
                }
                else
                {
                    pracownik.Miasto = PoleMiasto.Text.Trim();
                }

                // Użytkownik widzi nazwy, ale do bazy przekazujemy ID.
                pracownik.IdDzialu = Convert.ToInt32(ListaDzialow.SelectedValue);
                pracownik.IdStanowiska = Convert.ToInt32(ListaStanowisk.SelectedValue);

                // Wybieramy odpowiednią operację na bazie danych.
                if (czyEdycja)
                {
                    // Przy edycji zachowujemy dotychczasowy identyfikator.
                    pracownik.IdPracownika = idEdytowanegoPracownika.GetValueOrDefault();

                    // UPDATE zmienia dane istniejącego pracownika.
                    pracownicyBaza.EdytujPracownika(pracownik);
                }
                else
                {
                    // INSERT dodaje nowy rekord. SQL Server sam nadaje ID.
                    pracownicyBaza.DodajPracownika(pracownik);
                }
            }
            catch (Exception ex)
            {
                // Jeżeli wystąpi błąd, formularz pozostaje otwarty.
                MessageBox.Show(this,
                    "Nie udało się zapisać pracownika.\n\n" + ex.Message,
                    "Błąd zapisywania danych", MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            // Wyświetlamy komunikat odpowiedni dla wykonanej operacji.
            if (czyEdycja)
            {
                MessageBox.Show(this, "Zmiany danych pracownika zostały zapisane.",
                    "Edycja pracownika", MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show(this,
                    "Pracownik został pomyślnie dodany do bazy danych.",
                    "Dodawanie pracownika", MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }

            // Zwracamy informację o udanym zapisie i zamykamy okno dialogowe.
            // Widok pracowników wykorzysta ten wynik do odświeżenia tabeli.
            DialogResult = true;
        }

        // =============================================
        // ANULOWANIE FORMULARZA
        // =============================================

        // Metoda zamyka formularz bez dodawania lub edytowania pracownika.
        private void PrzyciskAnuluj_Click(object sender, RoutedEventArgs e)
        {
            // Zwracamy false. Nie wykonujemy żadnego polecenia SQL.
            DialogResult = false;
        }
    }
}

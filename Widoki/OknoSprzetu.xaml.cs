using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using MojaFirma2026.Dane;
using MojaFirma2026.Modele;

namespace MojaFirma2026.Widoki
{
    // Okno dialogowe służące do dodawania i edytowania sprzętu firmowego.
    // Dziedziczy po klasie Window z biblioteki WPF.
    // Dwa konstruktory pozwalają wybrać odpowiedni tryb pracy.
    public partial class OknoSprzetu : Window
    {
        // Obiekt odpowiedzialny za operacje na tabeli Sprzet.
        private readonly SprzetBaza sprzetBaza = new SprzetBaza();

        // Brak identyfikatora oznacza dodawanie nowego sprzętu.
        // W trybie edycji przechowujemy identyfikator istniejącego rekordu.
        private readonly int? idEdytowanegoSprzetu = null;

        // Zapamiętujemy błąd ręcznego wpisywania daty.
        private bool blednaData = false;

        // Kwoty odczytujemy zgodnie z polskim formatem liczb.
        private readonly CultureInfo kultura = new CultureInfo("pl-PL");

        // Konstruktor okna dodawania sprzętu.
        public OknoSprzetu()
        {
            // Wczytujemy kontrolki z pliku XAML.
            InitializeComponent();

            // Przy każdym otwarciu nowego formularza pobieramy aktualne typy.
            WczytajTypySprzetu();
        }

        // Przeciążony konstruktor służy do edycji wybranego urządzenia.
        // this() wywołuje konstruktor domyślny: ładuje XAML i listę typów.
        public OknoSprzetu(Sprzet sprzet) : this()
        {
            // Zapamiętujemy ID, aby zmienić właściwy rekord w bazie danych.
            idEdytowanegoSprzetu = sprzet.IdSprzetu;

            // Dostosowujemy nagłówek i przycisk do trybu edycji.
            Title = "Edycja sprzętu";
            NaglowekFormularza.Text = "Edycja sprzętu";
            OpisFormularza.Text = "Zmień dane wybranego urządzenia (ID: "
                + sprzet.IdSprzetu + ").";
            IkonaFormularza.Text = "\uE70F";
            TekstPrzyciskuZapisz.Text = "Zapisz zmiany";

            // Wypełniamy formularz aktualnymi danymi urządzenia.
            PoleNazwa.Text = sprzet.Nazwa;
            // Pole pozostaje edytowalne, nawet gdy nie pobrano listy typów.
            PoleTyp.Text = sprzet.Typ;
            PoleNumerSeryjny.Text = sprzet.NumerSeryjny;

            // Data i kwota mogą mieć wartość null.
            // Kwotę wyświetlamy z przecinkiem i bez separatorów tysięcy.
            PoleDataZakupu.SelectedDate = sprzet.DataZakupu;
            PoleWartosc.Text = sprzet.Wartosc.HasValue
                ? sprzet.Wartosc.Value.ToString("F2", kultura)
                : "";
        }

        // Wypełniamy listę rozwijaną typami zapisanymi w bazie.
        private void WczytajTypySprzetu()
        {
            try
            {
                // ComboBox pozostaje edytowalny również po przypisaniu listy.
                PoleTyp.ItemsSource = sprzetBaza.PobierzTypySprzetu();
            }
            catch (Exception ex)
            {
                // Jeśli nie uda się pobrać typów, nadal można wpisać typ ręcznie.
                // Sam zapis do bazy jest kontrolowany w osobnym bloku try-catch.
                KomunikatFormularza.Text =
                    "Nie udało się pobrać listy typów. Możesz wpisać typ ręcznie.\n" + ex.Message;
            }
        }

        // Ujednolicamy zapis istniejących kategorii, np. laptop -> Laptop.
        private string PobierzWybranyTyp()
        {
            string wpisanyTyp = PoleTyp.Text.Trim();

            // Porównujemy tekst bez uwzględniania wielkości liter,
            // zachowując rozróżnienie polskich znaków.
            foreach (string typ in PoleTyp.Items)
            {
                if (kultura.CompareInfo.Compare(typ, wpisanyTyp,
                    CompareOptions.IgnoreCase) == 0)
                {
                    return typ;
                }
            }

            // Gdy kategorii jeszcze nie ma, zapisujemy nową nazwę.
            return wpisanyTyp;
        }

        // Po otwarciu okna ustawiamy kursor w polu nazwy.
        private void OknoSprzetu_Loaded(object sender, RoutedEventArgs e)
        {
            PoleNazwa.Focus();
        }

        // Obsługa nieprawidłowej daty wpisanej ręcznie w DatePicker.
        private void DataZakupu_Blad(object sender,
            DatePickerDateValidationErrorEventArgs e)
        {
            // Nie dopuszczamy do przerwania działania programu przez wyjątek.
            e.ThrowException = false;
            blednaData = true;
            KomunikatFormularza.Text = "Wprowadzono nieprawidłową datę zakupu.";
        }

        // =============================================
        // WALIDACJA DANYCH FORMULARZA
        // =============================================

        // Metoda sprawdza poprawność danych przed zapisem.
        // Zwraca również odczytaną kwotę (null, gdy pole jest puste).
        private bool SprawdzDane(out decimal? wartosc)
        {
            wartosc = null;
            KomunikatFormularza.Text = "";

            // DatePicker może przywrócić poprzednią datę po błędzie.
            // Blokujemy zapis, aby użytkownik sprawdził widoczną wartość.
            if (blednaData)
            {
                blednaData = false;
                KomunikatFormularza.Text =
                    "Sprawdź widoczną datę zakupu przed ponownym zapisaniem.";
                return false;
            }

            // Nazwa, typ i numer seryjny są obowiązkowe.
            // IsNullOrWhiteSpace wykrywa również tekst złożony ze spacji.
            if (string.IsNullOrWhiteSpace(PoleNazwa.Text))
            {
                KomunikatFormularza.Text = "Należy podać nazwę sprzętu.";
                PoleNazwa.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(PoleTyp.Text))
            {
                KomunikatFormularza.Text = "Należy podać typ sprzętu.";
                PoleTyp.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(PoleNumerSeryjny.Text))
            {
                KomunikatFormularza.Text = "Należy podać numer seryjny.";
                PoleNumerSeryjny.Focus();
                return false;
            }

            // Sprawdzamy długości tekstów zgodnie z definicją tabeli.
            if (PoleNazwa.Text.Trim().Length > 100 ||
                PoleTyp.Text.Trim().Length > 50 ||
                PoleNumerSeryjny.Text.Trim().Length > 100)
            {
                KomunikatFormularza.Text =
                    "Maksymalna długość: nazwa 100, typ 50, numer seryjny 100 znaków.";
                return false;
            }

            // Data zakupu jest opcjonalna, ale nie może być przyszła.
            if (PoleDataZakupu.SelectedDate.HasValue &&
                PoleDataZakupu.SelectedDate.Value.Date > DateTime.Today)
            {
                KomunikatFormularza.Text = "Data zakupu nie może być datą przyszłą.";
                PoleDataZakupu.Focus();
                return false;
            }

            // Jeśli nie podano kwoty, pozostawiamy wartość null.
            if (!string.IsNullOrWhiteSpace(PoleWartosc.Text))
            {
                // TryParse pozwala sprawdzić liczbę bez zgłaszania wyjątku.
                // Akceptujemy przecinek dziesiętny i znak liczby,
                // ale nie akceptujemy separatorów tysięcy.
                NumberStyles styl = NumberStyles.AllowLeadingSign |
                    NumberStyles.AllowDecimalPoint;

                if (!decimal.TryParse(PoleWartosc.Text.Trim(), styl,
                    kultura, out decimal kwota))
                {
                    KomunikatFormularza.Text = "Podaj prawidłową wartość, np. 4500,00.";
                    PoleWartosc.Focus();
                    return false;
                }

                // Zakres wartości wynika z typu decimal(10,2) i reguły biznesowej.
                if (kwota < 0m || kwota > 99999999.99m)
                {
                    KomunikatFormularza.Text =
                        "Wartość musi mieścić się w zakresie 0 – 99 999 999,99 zł.";
                    PoleWartosc.Focus();
                    return false;
                }

                // Nie zaokrąglamy wprowadzonych kwot automatycznie.
                if (decimal.Round(kwota, 2) != kwota)
                {
                    KomunikatFormularza.Text = "Wartość może mieć maksymalnie dwa znaczące miejsca po przecinku.";
                    PoleWartosc.Focus();
                    return false;
                }

                wartosc = kwota;
            }

            // Unikalność numeru seryjnego sprawdzi metoda dodawania lub edycji.
            return true;
        }

        // =============================================
        // ZAPISYWANIE NOWEGO LUB EDYTOWANEGO SPRZĘTU
        // =============================================

        // Metoda wykonuje się po kliknięciu przycisku Zapisz.
        private void PrzyciskZapisz_Click(object sender, RoutedEventArgs e)
        {
            // W razie błędu nie wykonujemy żadnej operacji SQL.
            if (!SprawdzDane(out decimal? wartosc))
            {
                return;
            }

            try
            {
                // Tworzymy obiekt modelu z danymi z formularza.
                Sprzet sprzet = new Sprzet();
                sprzet.Nazwa = PoleNazwa.Text.Trim();
                sprzet.Typ = PobierzWybranyTyp();
                sprzet.NumerSeryjny = PoleNumerSeryjny.Text.Trim();

                // Brak daty lub kwoty pozostaje wartością null.
                sprzet.DataZakupu = PoleDataZakupu.SelectedDate;
                sprzet.Wartosc = wartosc;

                // Status wynika z przydziałów, dlatego nie wpisujemy go do tabeli.
                if (idEdytowanegoSprzetu.HasValue)
                {
                    // W trybie edycji przekazujemy ID istniejącego urządzenia.
                    // UPDATE zmienia jego dane bez zmiany identyfikatora.
                    sprzet.IdSprzetu = idEdytowanegoSprzetu.Value;
                    sprzetBaza.EdytujSprzet(sprzet);
                }
                else
                {
                    // W trybie dodawania SQL Server sam nada ID (IDENTITY).
                    sprzetBaza.DodajSprzet(sprzet);
                }
            }
            catch (Exception ex)
            {
                // Pokazujemy komunikat np. o powtarzającym się numerze seryjnym.
                // Formularz pozostaje otwarty i zachowuje wpisane dane.
                KomunikatFormularza.Text = "Nie udało się zapisać sprzętu.\n" + ex.Message;
                return;
            }

            // Komunikat potwierdza operację odpowiednią dla trybu formularza.
            if (idEdytowanegoSprzetu.HasValue)
            {
                MessageBox.Show(this,
                    "Dane sprzętu zostały pomyślnie zaktualizowane.",
                    "Edycja sprzętu", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show(this,
                    "Sprzęt został pomyślnie dodany do bazy danych.",
                    "Dodawanie sprzętu", MessageBoxButton.OK, MessageBoxImage.Information);
            }

            // True informuje widok sprzętu, że należy odświeżyć tabelę.
            DialogResult = true;
        }

        // =============================================
        // ANULOWANIE OPERACJI
        // =============================================

        // Zamykamy okno bez zapisu do bazy.
        private void PrzyciskAnuluj_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}

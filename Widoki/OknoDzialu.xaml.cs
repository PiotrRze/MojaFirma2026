using System;
using System.Windows;
using MojaFirma2026.Dane;
using MojaFirma2026.Modele;

namespace MojaFirma2026.Widoki
{
    // Okno dialogowe służące do dodawania i edytowania działów.
    // Oba tryby korzystają z tych samych kontrolek i walidacji.
    // Klasa dziedziczy po klasie Window z biblioteki WPF.
    public partial class OknoDzialu : Window
    {
        // Obiekt odpowiedzialny za operacje na tabeli Dzialy.
        private readonly DzialyBaza dzialyBaza = new DzialyBaza();

        // Identyfikator edytowanego działu.
        // null oznacza dodawanie nowego działu.
        // Wartość liczbowa oznacza edycję istniejącego rekordu.
        private readonly int? idEdytowanegoDzialu = null;

        // Konstruktor okna dodawania nowego działu.
        public OknoDzialu()
        {
            // Wczytujemy elementy graficzne z pliku XAML.
            InitializeComponent();
        }

        // Drugi konstruktor służy do edytowania istniejącego działu.
        // this() wywołuje pierwszy konstruktor, dzięki czemu
        // nie musimy ponownie pisać InitializeComponent().
        public OknoDzialu(Dzial dzial) : this()
        {
            // Zapamiętujemy ID rekordu, którego dane zmieniamy.
            idEdytowanegoDzialu = dzial.IdDzialu;

            // Zmieniamy tytuł, nagłówek i opis okna.
            Title = "Edycja działu";
            NaglowekFormularza.Text = "Edycja działu";
            OpisFormularza.Text = "Zmień nazwę działu | ID: " + dzial.IdDzialu;

            // Zmieniamy ikonę nagłówka na ikonę edycji.
            IkonaFormularza.Text = "\uE70F";

            // Uzupełniamy pole dotychczasową nazwą działu.
            PoleNazwaDzialu.Text = dzial.NazwaDzialu;

            // Zmieniamy napis na przycisku zapisu.
            TekstPrzyciskuZapisz.Text = "Zapisz zmiany";
        }

        // Po otwarciu okna ustawiamy kursor w polu nazwy.
        private void OknoDzialu_Loaded(object sender, RoutedEventArgs e)
        {
            PoleNazwaDzialu.Focus();

            // W trybie edycji zaznaczamy dotychczasową nazwę,
            // żeby użytkownik mógł ją łatwo zastąpić.
            if (idEdytowanegoDzialu.HasValue)
            {
                PoleNazwaDzialu.SelectAll();
            }
        }

        // =============================================
        // WALIDACJA DANYCH FORMULARZA
        // =============================================

        // Metoda sprawdza poprawność nazwy działu.
        // Zwraca true tylko wtedy, gdy dane są poprawne.
        private bool SprawdzDane()
        {
            // Usuwamy poprzedni komunikat o błędzie.
            KomunikatFormularza.Text = "";

            // Puste pole lub same spacje nie są prawidłową nazwą.
            if (string.IsNullOrWhiteSpace(PoleNazwaDzialu.Text))
            {
                KomunikatFormularza.Text = "Należy podać nazwę działu.";
                PoleNazwaDzialu.Focus();
                return false;
            }

            // W bazie nazwa ma typ nvarchar(50).
            // Sprawdzamy długość również w kodzie C#.
            if (PoleNazwaDzialu.Text.Trim().Length > 50)
            {
                KomunikatFormularza.Text =
                    "Nazwa działu może mieć maksymalnie 50 znaków.";
                PoleNazwaDzialu.Focus();
                return false;
            }

            // Sprawdzenie powtarzających się nazw odbywa się
            // w metodach DodajDzial() i EdytujDzial() klasy DzialyBaza.
            return true;
        }

        // =============================================
        // ZAPISYWANIE NOWEGO LUB EDYTOWANEGO DZIAŁU
        // =============================================

        // Metoda wykonuje się po kliknięciu przycisku Zapisz.
        private void PrzyciskZapisz_Click(object sender, RoutedEventArgs e)
        {
            // Nie zapisujemy niepoprawnych danych.
            if (!SprawdzDane())
            {
                return;
            }

            try
            {
                // Tworzymy nowy obiekt klasy Dzial.
                Dzial dzial = new Dzial();

                // Przypisujemy nazwę bez zbędnych spacji.
                dzial.NazwaDzialu = PoleNazwaDzialu.Text.Trim();

                // Sprawdzamy, w którym trybie otwarto formularz.
                if (idEdytowanegoDzialu.HasValue)
                {
                    // W trybie edycji zachowujemy dotychczasowe ID.
                    // Nie modyfikujemy obiektu wybranego w tabeli.
                    dzial.IdDzialu = idEdytowanegoDzialu.Value;

                    // Aktualizujemy istniejący rekord za pomocą UPDATE.
                    dzialyBaza.EdytujDzial(dzial);
                }
                else
                {
                    // Dodajemy nowy rekord za pomocą INSERT.
                    // Identyfikator zostanie nadany przez SQL Server.
                    dzialyBaza.DodajDzial(dzial);
                }
            }
            catch (Exception ex)
            {
                // Pokazujemy powód nieudanego zapisu, np. duplikat nazwy.
                // Okno pozostaje otwarte, aby można było poprawić dane.
                KomunikatFormularza.Text = "Nie udało się zapisać działu.\n" + ex.Message;
                PoleNazwaDzialu.Focus();
                return;
            }

            // Dobieramy komunikat do rodzaju wykonanej operacji.
            string komunikat;
            if (idEdytowanegoDzialu.HasValue)
            {
                komunikat = "Zmiany danych działu zostały zapisane.";
            }
            else
            {
                komunikat = "Dział został pomyślnie dodany do bazy danych.";
            }

            // Informujemy użytkownika o udanej operacji.
            MessageBox.Show(this,
                komunikat,
                Title,
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            // Wynik true informuje widok działów o udanym zapisie.
            // WPF zamyka okno otwarte wcześniej przez ShowDialog().
            DialogResult = true;
        }

        // =============================================
        // ANULOWANIE OPERACJI
        // =============================================

        // Zamykamy okno bez wykonywania polecenia INSERT lub UPDATE.
        private void PrzyciskAnuluj_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}

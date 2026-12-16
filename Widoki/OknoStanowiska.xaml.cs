using System;
using System.Windows;
using MojaFirma2026.Dane;
using MojaFirma2026.Modele;

namespace MojaFirma2026.Widoki
{
    // Okno dialogowe służące do dodawania i edytowania stanowisk.
    // Oba tryby korzystają z tych samych kontrolek i walidacji.
    // Klasa dziedziczy po klasie Window z biblioteki WPF.
    public partial class OknoStanowiska : Window
    {
        // Obiekt odpowiedzialny za operacje na tabeli Stanowiska.
        private readonly StanowiskaBaza stanowiskaBaza = new StanowiskaBaza();

        // Identyfikator edytowanego stanowiska.
        // null oznacza dodawanie nowego stanowiska.
        // Wartość liczbowa oznacza edycję istniejącego rekordu.
        private readonly int? idEdytowanegoStanowiska = null;

        // Konstruktor okna dodawania nowego stanowiska.
        public OknoStanowiska()
        {
            // Wczytujemy elementy graficzne z pliku XAML.
            InitializeComponent();
        }

        // Drugi konstruktor służy do edytowania istniejącego stanowiska.
        // this() wywołuje pierwszy konstruktor, dzięki czemu
        // nie musimy ponownie pisać InitializeComponent().
        public OknoStanowiska(Stanowisko stanowisko) : this()
        {
            // Zapamiętujemy ID rekordu, którego dane zmieniamy.
            idEdytowanegoStanowiska = stanowisko.IdStanowiska;

            // Zmieniamy tytuł, nagłówek i opis okna.
            Title = "Edycja stanowiska";
            NaglowekFormularza.Text = "Edycja stanowiska";
            OpisFormularza.Text = "Zmień nazwę stanowiska | ID: " + stanowisko.IdStanowiska;

            // Zmieniamy ikonę nagłówka na ikonę edycji.
            IkonaFormularza.Text = "\uE70F";

            // Uzupełniamy pole dotychczasową nazwą stanowiska.
            PoleNazwaStanowiska.Text = stanowisko.NazwaStanowiska;

            // Zmieniamy napis na przycisku zapisu.
            TekstPrzyciskuZapisz.Text = "Zapisz zmiany";
        }

        // Po otwarciu okna ustawiamy kursor w polu nazwy.
        private void OknoStanowiska_Loaded(object sender, RoutedEventArgs e)
        {
            PoleNazwaStanowiska.Focus();

            // W trybie edycji zaznaczamy dotychczasową nazwę,
            // żeby użytkownik mógł ją łatwo zastąpić.
            if (idEdytowanegoStanowiska.HasValue)
            {
                PoleNazwaStanowiska.SelectAll();
            }
        }

        // =============================================
        // WALIDACJA DANYCH FORMULARZA
        // =============================================

        // Metoda sprawdza poprawność nazwy stanowiska.
        // Zwraca true tylko wtedy, gdy dane są poprawne.
        private bool SprawdzDane()
        {
            // Usuwamy poprzedni komunikat o błędzie.
            KomunikatFormularza.Text = "";

            // Puste pole lub same spacje nie są prawidłową nazwą.
            if (string.IsNullOrWhiteSpace(PoleNazwaStanowiska.Text))
            {
                KomunikatFormularza.Text = "Należy podać nazwę stanowiska.";
                PoleNazwaStanowiska.Focus();
                return false;
            }

            // W bazie nazwa ma typ nvarchar(50).
            // Sprawdzamy długość również w kodzie C#.
            if (PoleNazwaStanowiska.Text.Trim().Length > 50)
            {
                KomunikatFormularza.Text =
                    "Nazwa stanowiska może mieć maksymalnie 50 znaków.";
                PoleNazwaStanowiska.Focus();
                return false;
            }

            // Sprawdzenie powtarzających się nazw odbywa się
            // w metodach DodajStanowisko() i EdytujStanowisko() klasy StanowiskaBaza.
            return true;
        }

        // =============================================
        // ZAPISYWANIE NOWEGO LUB EDYTOWANEGO STANOWISKA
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
                // Tworzymy nowy obiekt klasy Stanowisko.
                Stanowisko stanowisko = new Stanowisko();

                // Przypisujemy nazwę bez zbędnych spacji.
                stanowisko.NazwaStanowiska = PoleNazwaStanowiska.Text.Trim();

                // Sprawdzamy, w którym trybie otwarto formularz.
                if (idEdytowanegoStanowiska.HasValue)
                {
                    // Zachowujemy dotychczasowe ID stanowiska.
                    // Nie modyfikujemy obiektu wybranego w tabeli.
                    stanowisko.IdStanowiska = idEdytowanegoStanowiska.Value;

                    // Aktualizujemy istniejący rekord za pomocą UPDATE.
                    stanowiskaBaza.EdytujStanowisko(stanowisko);
                }
                else
                {
                    // Dodajemy nowy rekord za pomocą INSERT.
                    // Identyfikator zostanie nadany przez SQL Server.
                    stanowiskaBaza.DodajStanowisko(stanowisko);
                }
            }
            catch (Exception ex)
            {
                // Pokazujemy powód nieudanego zapisu, np. duplikat nazwy.
                // Okno pozostaje otwarte, aby można było poprawić dane.
                KomunikatFormularza.Text = "Nie udało się zapisać stanowiska.\n" + ex.Message;
                PoleNazwaStanowiska.Focus();
                return;
            }

            // Dobieramy komunikat do rodzaju wykonanej operacji.
            string komunikat;
            if (idEdytowanegoStanowiska.HasValue)
            {
                komunikat = "Zmiany danych stanowiska zostały zapisane.";
            }
            else
            {
                komunikat = "Stanowisko zostało pomyślnie dodane do bazy danych.";
            }

            // Informujemy użytkownika o udanej operacji.
            MessageBox.Show(this,
                komunikat,
                Title,
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            // Wynik true informuje widok stanowisk o udanym zapisie.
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

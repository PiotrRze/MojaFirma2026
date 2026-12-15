
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using MojaFirma2026.Dane;

namespace MojaFirma2026
{
    // Klasa odpowiada za działanie głównego okna programu.
    // Dziedziczy po klasie Window, która odpowiada za okna w WPF.
    public partial class MainWindow : Window
    {
        // Tworzymy obiekt klasy odpowiedzialnej za połączenie z bazą.
        // Będziemy z niego korzystać podczas pracy z bazą SQL Server.
        private readonly PolaczenieBazy polaczenieBazy =
            new PolaczenieBazy();

        // Konstruktor głównego okna aplikacji.
        // Jest wykonywany podczas uruchamiania programu.
        public MainWindow()
        {
            // Wczytujemy wszystkie elementy graficzne z pliku XAML.
            InitializeComponent();

            // Sprawdzamy połączenie programu z bazą danych.
            SprawdzStanPolaczenia();
        }

        // Metoda sprawdza połączenie z bazą danych
        // i wyświetla odpowiednią informację w dolnym pasku.
        private void SprawdzStanPolaczenia()
        {
            // Wywołujemy metodę z klasy PolaczenieBazy.
            // Wynik zapisujemy w zmiennej typu bool.
            bool czyPolaczono = polaczenieBazy.SprawdzPolaczenie();

            // Sprawdzamy, czy udało się połączyć z bazą.
            if (czyPolaczono == true)
            {
                // Wyświetlamy informację o poprawnym połączeniu.
                StatusPolaczenia.Text =
                    "Baza danych: MojaFirma2026 | Połączono";

                // Ustawiamy jasnozielony kolor tekstu.
                StatusPolaczenia.Foreground = new SolidColorBrush(
                    Color.FromRgb(134, 239, 172));
            }
            else
            {
                // Wyświetlamy informację o braku połączenia.
                StatusPolaczenia.Text =
                    "Baza danych: MojaFirma2026 | Brak połączenia";

                // Ustawiamy jasnoczerwony kolor tekstu.
                StatusPolaczenia.Foreground = new SolidColorBrush(
                    Color.FromRgb(252, 165, 165));
            }
        }

        // Metoda wykonywana po kliknięciu przycisku w menu.
        // Wszystkie przyciski menu korzystają z tej samej metody.
        private void PrzyciskMenu_Click(object sender, RoutedEventArgs e)
        {
            // Pobieramy przycisk, który został kliknięty.
            // Sender oznacza obiekt, który wywołał zdarzenie.
            Button przycisk = (Button)sender;

            // Pobieramy tekst znajdujący się na przycisku.
            // Na podstawie tekstu rozpoznajemy wybrany moduł.
            string nazwaModulu = przycisk.Content.ToString() ?? "";

            // Usuwamy podświetlenie wszystkich przycisków.
            WyczyscPodswietlenieMenu();

            // Podświetlamy aktualnie wybrany przycisk.
            przycisk.Background = new SolidColorBrush(
                Color.FromRgb(15, 118, 110));

            // Sprawdzamy, czy użytkownik wybrał pulpit główny.
            if (nazwaModulu == "Pulpit główny")
            {
                // Pokazujemy pulpit główny.
                PokazPulpit();
            }
            else
            {
                // Pokazujemy odpowiedni moduł programu.
                PokazModul(nazwaModulu, przycisk);
            }
        }

        // Metoda usuwa podświetlenie wszystkich przycisków menu.
        private void WyczyscPodswietlenieMenu()
        {
            // Przechodzimy przez wszystkie elementy menu bocznego.
            foreach (var element in MenuBoczne.Children)
            {
                // Sprawdzamy, czy dany element jest przyciskiem.
                if (element is Button przyciskMenu)
                {
                    // Ustawiamy przezroczyste tło przycisku.
                    przyciskMenu.Background = Brushes.Transparent;
                }
            }
        }

        // Metoda odpowiada za wyświetlenie pulpitu głównego.
        private void PokazPulpit()
        {
            // Pokazujemy pulpit razem z kafelkami i statystykami.
            PulpitGlowny.Visibility = Visibility.Visible;

            // Ukrywamy obszar pozostałych modułów.
            ObszarModulu.Visibility = Visibility.Collapsed;
        }

        // Metoda odpowiada za wyświetlenie wybranego modułu.
        // Przyjmuje nazwę modułu oraz kliknięty przycisk.
        private void PokazModul(string nazwaModulu, Button przycisk)
        {
            // Ukrywamy pulpit główny.
            PulpitGlowny.Visibility = Visibility.Collapsed;

            // Pokazujemy obszar wybranego modułu.
            ObszarModulu.Visibility = Visibility.Visible;

            // Ustawiamy nagłówek zgodnie z nazwą przycisku.
            NaglowekModulu.Text = nazwaModulu;

            // Pobieramy ikonę z właściwości Tag przycisku.
            IkonaModulu.Text = przycisk.Tag?.ToString() ?? "";

            // Pobieramy opis wybranego modułu.
            OpisModulu.Text = PobierzOpisModulu(nazwaModulu);
        }

        // Metoda zwraca krótki opis wybranego modułu programu.
        private string PobierzOpisModulu(string nazwaModulu)
        {
            // Sprawdzamy nazwę modułu za pomocą instrukcji switch.
            switch (nazwaModulu)
            {
                case "Pracownicy":
                    return "Ewidencja pracowników przedsiębiorstwa";

                case "Działy":
                    return "Zarządzanie działami przedsiębiorstwa";

                case "Stanowiska":
                    return "Ewidencja stanowisk pracy";

                case "Sprzęt":
                    return "Ewidencja sprzętu i wyposażenia firmowego";

                case "Przydziały sprzętu":
                    return "Przydzielanie i zwracanie sprzętu przez pracowników";

                case "Raporty":
                    return "Raporty i zestawienia danych przedsiębiorstwa";

                case "Ustawienia":
                    return "Konfiguracja i ustawienia programu";

                default:
                    // Jeżeli nie rozpoznano modułu,
                    // zwracamy pusty tekst.
                    return "";
            }
        }
    }
}

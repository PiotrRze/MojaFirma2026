
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace MojaFirma2026
{
    // Klasa odpowiada za działanie głównego okna programu.
    // Dziedziczy po klasie Window, która odpowiada za okna w WPF.
    public partial class MainWindow : Window
    {
        // Konstruktor głównego okna aplikacji.
        // Jest wykonywany podczas tworzenia okna programu.
        public MainWindow()
        {
            // Wczytujemy wszystkie elementy graficzne z pliku XAML.
            InitializeComponent();
        }

        // Metoda wykonywana po kliknięciu dowolnego przycisku w menu.
        // Wszystkie przyciski menu korzystają z tej samej metody.
        private void PrzyciskMenu_Click(object sender, RoutedEventArgs e)
        {
            // Pobieramy przycisk, który został kliknięty.
            // Sender oznacza obiekt, który wywołał zdarzenie.
            Button przycisk = (Button)sender;

            // Pobieramy tekst znajdujący się na przycisku.
            // Na podstawie tego tekstu rozpoznajemy wybrany moduł.
            string nazwaModulu = przycisk.Content.ToString() ?? "";

            // Usuwamy podświetlenie wszystkich przycisków menu.
            // Wykorzystujemy do tego osobną metodę.
            WyczyscPodswietlenieMenu();

            // Podświetlamy przycisk, który został kliknięty.
            // Podajemy kolor zielony w postaci RGB.
            przycisk.Background = new SolidColorBrush(
                Color.FromRgb(15, 118, 110));

            // Sprawdzamy, czy użytkownik wybrał pulpit główny.
            if (nazwaModulu == "Pulpit główny")
            {
                // Wywołujemy metodę pokazującą pulpit główny.
                PokazPulpit();
            }
            else
            {
                // Jeżeli wybrano inną pozycję,
                // pokazujemy odpowiedni moduł programu.
                PokazModul(nazwaModulu, przycisk);
            }
        }

        // Metoda usuwa podświetlenie wszystkich przycisków menu.
        private void WyczyscPodswietlenieMenu()
        {
            // Za pomocą pętli foreach przechodzimy
            // przez wszystkie elementy znajdujące się w menu bocznym.
            foreach (var element in MenuBoczne.Children)
            {
                // Sprawdzamy, czy dany element jest przyciskiem.
                // W menu znajdują się również teksty i linie oddzielające.
                if (element is Button przyciskMenu)
                {
                    // Ustawiamy przezroczyste tło przycisku.
                    // Dzięki temu usuwamy jego podświetlenie.
                    przyciskMenu.Background = Brushes.Transparent;
                }
            }
        }

        // Metoda odpowiada za wyświetlenie pulpitu głównego.
        private void PokazPulpit()
        {
            // Pokazujemy pulpit główny razem z kafelkami i statystykami.
            PulpitGlowny.Visibility = Visibility.Visible;

            // Ukrywamy obszar pozostałych modułów.
            ObszarModulu.Visibility = Visibility.Collapsed;
        }

        // Metoda odpowiada za wyświetlenie wybranego modułu programu.
        // Przyjmuje nazwę modułu oraz kliknięty przycisk.
        private void PokazModul(string nazwaModulu, Button przycisk)
        {
            // Ukrywamy pulpit główny.
            PulpitGlowny.Visibility = Visibility.Collapsed;

            // Pokazujemy obszar wybranego modułu.
            ObszarModulu.Visibility = Visibility.Visible;

            // Ustawiamy nagłówek zgodnie z nazwą klikniętego przycisku.
            NaglowekModulu.Text = nazwaModulu;

            // Pobieramy ikonę z właściwości Tag przycisku.
            // Dzięki temu moduł ma taką samą ikonę jak pozycja w menu.
            IkonaModulu.Text = przycisk.Tag?.ToString() ?? "";

            // Pobieramy opis wybranego modułu.
            OpisModulu.Text = PobierzOpisModulu(nazwaModulu);
        }

        // Metoda zwraca krótki opis wybranego modułu programu.
        // Opis wyświetlamy pod głównym nagłówkiem.
        private string PobierzOpisModulu(string nazwaModulu)
        {
            // Za pomocą instrukcji switch sprawdzamy nazwę modułu.
            // Każda pozycja menu posiada osobny opis.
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
                    // Jeżeli nie rozpoznano nazwy modułu,
                    // zwracamy pusty tekst.
                    return "";
            }
        }
    }
}

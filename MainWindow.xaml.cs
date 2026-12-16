using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using MojaFirma2026.Dane;
using MojaFirma2026.Modele;

namespace MojaFirma2026
{
    // Klasa odpowiada za działanie głównego okna programu.
    // Dziedziczy po klasie Window, która odpowiada za okna w WPF.
    public partial class MainWindow : Window
    {
        // Tworzymy obiekt klasy odpowiedzialnej za połączenie z bazą.
        private readonly PolaczenieBazy polaczenieBazy =
            new PolaczenieBazy();

        // Tworzymy obiekt klasy odpowiedzialnej za pobieranie statystyk.
        private readonly StatystykiBazy statystykiBazy =
            new StatystykiBazy();

        // Zapamiętujemy nazwę bazy dla bieżącej sesji. Zapis ustawień
        // nie zmienia aktywnego połączenia przed restartem programu.
        private readonly string nazwaBazySesji = PobierzNazweBazySesji();

        private static string PobierzNazweBazySesji()
        {
            try
            {
                return PolaczenieBazy.WczytajUstawienia().BazaDanych;
            }
            catch (Exception)
            {
                // Nieprawidłowy plik ustawień nie blokuje otwarcia okna.
                return "nieustalona";
            }
        }

        // Konstruktor głównego okna aplikacji.
        // Jest wykonywany podczas uruchamiania programu.
        public MainWindow()
        {
            // Wczytujemy wszystkie elementy graficzne z pliku XAML.
            InitializeComponent();

            // Sprawdzamy połączenie z bazą danych.
            // Jeżeli połączenie działa, pobieramy statystyki.
            if (SprawdzStanPolaczenia())
            {
                WczytajStatystyki();
            }
            else
            {
                // Jeżeli nie ma połączenia, nie wyświetlamy danych.
                WyczyscStatystyki();
            }
        }

        // =============================================
        // SPRAWDZANIE POŁĄCZENIA Z BAZĄ DANYCH
        // =============================================

        // Metoda sprawdza połączenie z bazą danych
        // i wyświetla odpowiednią informację w dolnym pasku.
        private bool SprawdzStanPolaczenia()
        {
            // Wywołujemy metodę z klasy PolaczenieBazy.
            bool czyPolaczono = polaczenieBazy.SprawdzPolaczenie();

            // Sprawdzamy, czy udało się połączyć z bazą.
            if (czyPolaczono == true)
            {
                // Wyświetlamy informację o poprawnym połączeniu.
                StatusPolaczenia.Text =
                    "Baza danych: " + nazwaBazySesji + " | Połączono";

                // Ustawiamy jasnozielony kolor tekstu.
                StatusPolaczenia.Foreground = new SolidColorBrush(
                    Color.FromRgb(134, 239, 172));
            }
            else
            {
                // Wyświetlamy informację o braku połączenia.
                StatusPolaczenia.Text =
                    "Baza danych: " + nazwaBazySesji + " | Brak połączenia";

                // Ustawiamy jasnoczerwony kolor tekstu.
                StatusPolaczenia.Foreground = new SolidColorBrush(
                    Color.FromRgb(252, 165, 165));
            }

            // Zwracamy wynik sprawdzenia połączenia.
            return czyPolaczono;
        }

        // =============================================
        // POBIERANIE STATYSTYK Z BAZY DANYCH
        // =============================================

        // Metoda pobiera statystyki z bazy danych
        // i wyświetla je na pulpicie głównym.
        private void WczytajStatystyki()
        {
            try
            {
                // Pobieramy liczbę wszystkich pracowników.
                int pracownicy =
                    statystykiBazy.PobierzLiczbePracownikow();

                // Pobieramy liczbę wszystkich działów.
                int dzialy =
                    statystykiBazy.PobierzLiczbeDzialow();

                // Pobieramy liczbę wszystkich stanowisk.
                int stanowiska =
                    statystykiBazy.PobierzLiczbeStanowisk();

                // Pobieramy liczbę urządzeń i sprzętu firmowego.
                int sprzet =
                    statystykiBazy.PobierzLiczbeSprzetu();

                // Pobieramy listę działów wraz z liczbą pracowników.
                // Lista będzie wykorzystana do utworzenia wykresu.
                List<StatystykaDzialu> listaDzialow =
                    statystykiBazy.PobierzPracownikowWedlugDzialow();

                // Pobieramy pięciu ostatnio dodanych pracowników.
                // Dane wykorzystamy do wyświetlenia tabeli na pulpicie.
                List<OstatniPracownik> ostatniPracownicy =
                    statystykiBazy.PobierzOstatnichPracownikow();

                // Wyświetlamy pobrane wartości na kafelkach.
                // ToString zamienia liczbę na tekst.
                LiczbaPracownikow.Text = pracownicy.ToString();
                LiczbaDzialow.Text = dzialy.ToString();
                LiczbaStanowisk.Text = stanowiska.ToString();
                LiczbaSprzetu.Text = sprzet.ToString();

                // Wywołujemy metodę tworzącą wykres.
                UtworzWykresDzialow(listaDzialow);

                // Wywołujemy metodę wyświetlającą
                // ostatnio dodanych pracowników.
                WyswietlOstatnichPracownikow(ostatniPracownicy);
            }
            catch (Exception ex)
            {
                // Jeżeli wystąpi błąd, usuwamy statystyki,
                // wykres oraz dane z tabeli.
                WyczyscStatystyki();

                // Wyświetlamy informację o błędzie w dolnym pasku.
                StatusPolaczenia.Text =
                    "Baza danych: MojaFirma2026 | Błąd pobierania danych";

                StatusPolaczenia.Foreground = new SolidColorBrush(
                    Color.FromRgb(252, 165, 165));

                // Wyświetlamy komunikat z informacją o błędzie.
                MessageBox.Show(
                    "Nie udało się pobrać statystyk z bazy danych.\n\n"
                    + ex.Message,
                    "Błąd pobierania danych",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }

        // =============================================
        // CZYSZCZENIE DANYCH NA PULPICIE
        // =============================================

        // Metoda usuwa wcześniej pobrane statystyki.
        // Korzystamy z niej w przypadku błędu lub braku połączenia.
        private void WyczyscStatystyki()
        {
            // Zamiast nieaktualnych liczb wyświetlamy kreski.
            LiczbaPracownikow.Text = "—";
            LiczbaDzialow.Text = "—";
            LiczbaStanowisk.Text = "—";
            LiczbaSprzetu.Text = "—";

            // Usuwamy wszystkie słupki z wykresu.
            WykresDzialow.Children.Clear();

            // Usuwamy informację o łącznej liczbie pracowników.
            LacznaLiczbaNaWykresie.Text = "";

            // Wyświetlamy informację o braku danych.
            InformacjaWykresu.Text = "Brak dostępnych danych";
            InformacjaWykresu.Visibility = Visibility.Visible;

            // Usuwamy wcześniej pobrane dane z tabeli pracowników.
            TabelaOstatnichPracownikow.ItemsSource = null;

            // Ukrywamy pustą tabelę.
            TabelaOstatnichPracownikow.Visibility =
                Visibility.Collapsed;

            // Usuwamy informację o liczbie pobranych rekordów.
            LiczbaOstatnichPracownikow.Text = "";

            // Wyświetlamy informację o braku danych.
            InformacjaOstatnichPracownikow.Text =
                "Brak dostępnych danych";

            InformacjaOstatnichPracownikow.Visibility =
                Visibility.Visible;
        }

        // =============================================
        // WYŚWIETLANIE OSTATNIO DODANYCH PRACOWNIKÓW
        // =============================================

        // Metoda wyświetla listę ostatnio dodanych pracowników.
        // Przyjmuje listę obiektów klasy OstatniPracownik.
        private void WyswietlOstatnichPracownikow(
            List<OstatniPracownik> listaPracownikow)
        {
            // Usuwamy wcześniej wyświetlane dane.
            TabelaOstatnichPracownikow.ItemsSource = null;

            // Sprawdzamy, czy lista zawiera jakichkolwiek pracowników.
            if (listaPracownikow.Count == 0)
            {
                // Jeżeli lista jest pusta, ukrywamy tabelę.
                TabelaOstatnichPracownikow.Visibility =
                    Visibility.Collapsed;

                // Wyświetlamy informację o braku pracowników.
                InformacjaOstatnichPracownikow.Text =
                    "Brak pracowników w bazie danych";

                InformacjaOstatnichPracownikow.Visibility =
                    Visibility.Visible;

                // Wyświetlamy informację o liczbie rekordów.
                LiczbaOstatnichPracownikow.Text =
                    "Liczba rekordów: 0";

                // Kończymy działanie metody.
                return;
            }

            // Jeżeli mamy dane, ukrywamy informację o ich braku.
            InformacjaOstatnichPracownikow.Visibility =
                Visibility.Collapsed;

            // Przypisujemy pobraną listę do tabeli.
            // ItemsSource określa źródło danych tabeli.
            // WPF automatycznie wyświetli obiekty w kolejnych wierszach.
            TabelaOstatnichPracownikow.ItemsSource =
                listaPracownikow;

            // Pokazujemy tabelę z pobranymi pracownikami.
            TabelaOstatnichPracownikow.Visibility =
                Visibility.Visible;

            // Wyświetlamy liczbę pobranych rekordów.
            // Count zwraca liczbę elementów znajdujących się na liście.
            LiczbaOstatnichPracownikow.Text =
                "Liczba rekordów: " + listaPracownikow.Count;
        }

        // =============================================
        // TWORZENIE WYKRESU PRACOWNIKÓW WEDŁUG DZIAŁÓW
        // =============================================

        // Metoda tworzy wykres na podstawie listy działów.
        // Każdy dział jest przedstawiony za pomocą jednego słupka.
        private void UtworzWykresDzialow(
            List<StatystykaDzialu> listaDzialow)
        {
            // Usuwamy poprzednie słupki, żeby się nie powtarzały
            // podczas ponownego odświeżania pulpitu.
            WykresDzialow.Children.Clear();

            // Usuwamy poprzednią informację o sumie pracowników.
            LacznaLiczbaNaWykresie.Text = "";

            // Sprawdzamy, czy lista zawiera jakiekolwiek działy.
            if (listaDzialow.Count == 0)
            {
                // Jeżeli lista jest pusta, pokazujemy informację.
                InformacjaWykresu.Text = "Brak działów w bazie danych";
                InformacjaWykresu.Visibility = Visibility.Visible;

                // Kończymy działanie metody.
                return;
            }

            // Ukrywamy informację o oczekiwaniu na dane.
            InformacjaWykresu.Visibility = Visibility.Collapsed;

            // Zmienna przechowuje największą liczbę pracowników
            // występującą w jednym dziale.
            int najwiekszaLiczba = 0;

            // Zmienna przechowuje sumę pracowników ze wszystkich działów.
            int sumaPracownikow = 0;

            // Przechodzimy przez wszystkie działy.
            foreach (StatystykaDzialu dzial in listaDzialow)
            {
                // Sprawdzamy, czy dany dział ma więcej pracowników
                // niż dotychczas znaleziony największy dział.
                if (dzial.LiczbaPracownikow > najwiekszaLiczba)
                {
                    najwiekszaLiczba = dzial.LiczbaPracownikow;
                }

                // Dodajemy liczbę pracowników do sumy.
                sumaPracownikow += dzial.LiczbaPracownikow;
            }

            // Ustalamy maksymalną wysokość słupka wykresu.
            double maksymalnaWysokosc = 115;

            // Ponownie przechodzimy przez wszystkie działy.
            // Tym razem tworzymy elementy graficzne wykresu.
            foreach (StatystykaDzialu dzial in listaDzialow)
            {
                // Na początku ustawiamy wysokość słupka na zero.
                double wysokoscSlupka = 0;

                // Sprawdzamy, czy największa liczba jest większa od zera.
                // Dzięki temu unikamy dzielenia przez zero.
                if (najwiekszaLiczba > 0)
                {
                    // Obliczamy wysokość słupka proporcjonalnie
                    // do liczby pracowników w danym dziale.
                    wysokoscSlupka =
                        (double)dzial.LiczbaPracownikow
                        / najwiekszaLiczba
                        * maksymalnaWysokosc;
                }

                // Tworzymy panel dla jednego działu.
                // Będzie zawierał słupek, liczbę i nazwę działu.
                StackPanel panelDzialu = new StackPanel();

                // Ustawiamy szerokość panelu i odstępy.
                panelDzialu.Width = 82;
                panelDzialu.Margin = new Thickness(2, 0, 2, 0);

                // Tworzymy obszar przeznaczony na słupek.
                // Wszystkie słupki będą miały wspólną dolną krawędź.
                Grid obszarSlupka = new Grid();
                obszarSlupka.Height = 140;

                // Tworzymy panel zawierający liczbę i słupek.
                StackPanel panelSlupka = new StackPanel();

                // Ustawiamy elementy przy dolnej krawędzi.
                panelSlupka.VerticalAlignment =
                    VerticalAlignment.Bottom;

                // Tworzymy tekst z liczbą pracowników.
                TextBlock liczba = new TextBlock();

                // Przypisujemy liczbę pobraną z bazy.
                liczba.Text = dzial.LiczbaPracownikow.ToString();

                // Ustawiamy wygląd liczby.
                liczba.FontSize = 14;
                liczba.FontWeight = FontWeights.Bold;
                liczba.Foreground = new SolidColorBrush(
                    Color.FromRgb(31, 41, 55));

                // Ustawiamy liczbę na środku panelu.
                liczba.HorizontalAlignment =
                    HorizontalAlignment.Center;

                // Ustawiamy odstęp pomiędzy liczbą a słupkiem.
                liczba.Margin = new Thickness(0, 0, 0, 5);

                // Tworzymy zielony słupek wykresu.
                Border slupek = new Border();

                // Ustawiamy szerokość i obliczoną wysokość słupka.
                slupek.Width = 48;
                slupek.Height = wysokoscSlupka;

                // Ustawiamy kolor słupka.
                slupek.Background = new SolidColorBrush(
                    Color.FromRgb(22, 143, 128));

                // Zaokrąglamy górne rogi słupka.
                slupek.CornerRadius =
                    new CornerRadius(5, 5, 0, 0);

                // Ustawiamy słupek na środku panelu.
                slupek.HorizontalAlignment =
                    HorizontalAlignment.Center;

                // Dodajemy podpowiedź widoczną po najechaniu myszką.
                slupek.ToolTip = dzial.NazwaDzialu +
                    ": " + dzial.LiczbaPracownikow + " pracowników";

                // Dodajemy liczbę i słupek do panelu.
                panelSlupka.Children.Add(liczba);
                panelSlupka.Children.Add(slupek);

                // Dodajemy panel do obszaru słupka.
                obszarSlupka.Children.Add(panelSlupka);

                // Tworzymy delikatną linię pod słupkiem.
                Border linia = new Border();
                linia.Height = 1;

                // Ustawiamy kolor linii.
                linia.Background = new SolidColorBrush(
                    Color.FromRgb(213, 232, 229));

                // Tworzymy tekst z nazwą działu.
                TextBlock nazwa = new TextBlock();

                // Przypisujemy nazwę działu pobraną z bazy.
                nazwa.Text = dzial.NazwaDzialu;

                // Ustawiamy wygląd nazwy działu.
                nazwa.FontSize = 11;
                nazwa.Foreground = new SolidColorBrush(
                    Color.FromRgb(100, 116, 139));

                // Wyśrodkowujemy tekst pod słupkiem.
                nazwa.TextAlignment = TextAlignment.Center;

                // Pozwalamy na zawijanie dłuższych nazw działów.
                nazwa.TextWrapping = TextWrapping.Wrap;

                // Ustawiamy odstęp od linii.
                nazwa.Margin = new Thickness(0, 6, 0, 0);

                // Dodajemy wszystkie elementy do panelu działu.
                panelDzialu.Children.Add(obszarSlupka);
                panelDzialu.Children.Add(linia);
                panelDzialu.Children.Add(nazwa);

                // Dodajemy gotowy panel działu do wykresu.
                WykresDzialow.Children.Add(panelDzialu);
            }

            // Po utworzeniu wszystkich słupków wyświetlamy sumę.
            LacznaLiczbaNaWykresie.Text =
                "Łącznie: " + sumaPracownikow + " pracowników";
        }

        // =============================================
        // OBSŁUGA MENU BOCZNEGO
        // =============================================

        // Metoda wykonywana po kliknięciu przycisku w menu.
        // Wszystkie przyciski korzystają z tej samej metody.
        private void PrzyciskMenu_Click(
            object sender, RoutedEventArgs e)
        {
            // Pobieramy przycisk, który został kliknięty.
            Button przycisk = (Button)sender;

            // Pobieramy tekst znajdujący się na przycisku.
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
            // Pokazujemy pulpit razem z kafelkami,
            // wykresem i tabelą ostatnich pracowników.
            PulpitGlowny.Visibility = Visibility.Visible;

            // Ukrywamy obszar pozostałych modułów.
            ObszarModulu.Visibility = Visibility.Collapsed;

            // Ukrywamy moduł ewidencji pracowników.
            ModulPracownikow.Visibility = Visibility.Collapsed;

            // Ukrywamy również moduł ewidencji działów.
            ModulDzialow.Visibility = Visibility.Collapsed;

            // Ukrywamy również moduł ewidencji stanowisk.
            ModulStanowisk.Visibility = Visibility.Collapsed;

            // Ukrywamy również moduł ewidencji sprzętu.
            ModulSprzetu.Visibility = Visibility.Collapsed;

            // Ukrywamy również moduł przydziałów sprzętu.
            ModulPrzydzialowSprzetu.Visibility = Visibility.Collapsed;

            // Ukrywamy moduł raportów podczas zmiany widoku.
            ModulRaportow.Visibility = Visibility.Collapsed;

            // Ukrywamy ustawienia podczas przełączania modułów.
            ModulUstawien.Visibility = Visibility.Collapsed;

            // Ponownie sprawdzamy połączenie z bazą danych.
            if (SprawdzStanPolaczenia())
            {
                // Odświeżamy wszystkie dane po powrocie do pulpitu.
                // Dzięki temu wyświetlamy aktualne dane z bazy.
                WczytajStatystyki();
            }
            else
            {
                // Jeżeli utracono połączenie, usuwamy stare dane.
                WyczyscStatystyki();
            }
        }

        // Metoda odpowiada za wyświetlenie wybranego modułu.
        // Przyjmuje nazwę modułu oraz kliknięty przycisk.
        private void PokazModul(string nazwaModulu, Button przycisk)
        {
            // Ukrywamy pulpit główny.
            PulpitGlowny.Visibility = Visibility.Collapsed;

            // Ukrywamy pozostałe moduły przed pokazaniem nowego.
            ObszarModulu.Visibility = Visibility.Collapsed;
            ModulPracownikow.Visibility = Visibility.Collapsed;
            ModulDzialow.Visibility = Visibility.Collapsed;
            ModulStanowisk.Visibility = Visibility.Collapsed;

            // Ukrywamy również moduł ewidencji sprzętu.
            ModulSprzetu.Visibility = Visibility.Collapsed;

            // Ukrywamy również moduł przydziałów sprzętu.
            ModulPrzydzialowSprzetu.Visibility = Visibility.Collapsed;

            // Ukrywamy moduł raportów podczas zmiany widoku.
            ModulRaportow.Visibility = Visibility.Collapsed;

            // Ukrywamy ustawienia podczas przełączania modułów.
            ModulUstawien.Visibility = Visibility.Collapsed;

            // Sprawdzamy, czy użytkownik wybrał moduł pracowników.
            if (nazwaModulu == "Pracownicy")
            {
                // Pokazujemy widok ewidencji pracowników.
                ModulPracownikow.Visibility = Visibility.Visible;

                // Pobieramy aktualnych pracowników z SQL Server.
                // Dane zostaną wyświetlone w tabeli.
                ModulPracownikow.WczytajPracownikow();
            }
            // Sprawdzamy, czy użytkownik wybrał moduł działów.
            else if (nazwaModulu == "Działy")
            {
                // Pokazujemy widok ewidencji działów.
                ModulDzialow.Visibility = Visibility.Visible;

                // Pobieramy aktualne działy i liczbę ich pracowników.
                ModulDzialow.WczytajDzialy();
            }
            // Sprawdzamy, czy użytkownik wybrał moduł stanowisk.
            else if (nazwaModulu == "Stanowiska")
            {
                // Pokazujemy widok ewidencji stanowisk.
                ModulStanowisk.Visibility = Visibility.Visible;

                // Pobieramy aktualne stanowiska i liczbę ich pracowników.
                ModulStanowisk.WczytajStanowiska();
            }
            // Sprawdzamy, czy użytkownik wybrał moduł sprzętu.
            else if (nazwaModulu == "Sprzęt")
            {
                // Pokazujemy widok ewidencji sprzętu.
                ModulSprzetu.Visibility = Visibility.Visible;

                // Pobieramy aktualny sprzęt, statusy i statystyki.
                ModulSprzetu.WczytajSprzet();
            }
            // Sprawdzamy, czy użytkownik wybrał moduł przydziałów sprzętu.
            else if (nazwaModulu == "Przydziały sprzętu")
            {
                // Pokazujemy widok ewidencji przydziałów.
                ModulPrzydzialowSprzetu.Visibility = Visibility.Visible;

                // Pobieramy aktualne przydziały i statystyki.
                ModulPrzydzialowSprzetu.WczytajPrzydzialy();
            }
            // Sprawdzamy, czy użytkownik wybrał moduł raportów.
            else if (nazwaModulu == "Raporty")
            {
                // Pokazujemy widok raportów i zestawień.
                ModulRaportow.Visibility = Visibility.Visible;

                // Generujemy aktualny raport wybrany na liście.
                ModulRaportow.WczytajRaporty();
            }
            // Ustawienia otwieramy niezależnie od stanu połączenia SQL.
            else if (nazwaModulu == "Ustawienia")
            {
                ModulUstawien.Visibility = Visibility.Visible;
                ModulUstawien.WczytajUstawienia();
            }
            else
            {
                // Pokazujemy obszar pozostałych modułów.
                // Na razie pozostałe moduły są w przygotowaniu.
                ObszarModulu.Visibility = Visibility.Visible;

                // Ustawiamy nagłówek zgodnie z nazwą przycisku.
                NaglowekModulu.Text = nazwaModulu;

                // Pobieramy ikonę z właściwości Tag przycisku.
                IkonaModulu.Text = przycisk.Tag?.ToString() ?? "";

                // Pobieramy opis wybranego modułu.
                OpisModulu.Text = PobierzOpisModulu(nazwaModulu);
            }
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

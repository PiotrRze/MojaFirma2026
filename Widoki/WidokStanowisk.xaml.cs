using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using MojaFirma2026.Dane;
using MojaFirma2026.Modele;

namespace MojaFirma2026.Widoki
{
    // Klasa odpowiada za działanie modułu stanowisk.
    // Dziedziczy po UserControl, dzięki czemu możemy
    // umieścić widok wewnątrz głównego okna programu.
    public partial class WidokStanowisk : UserControl
    {
        // Obiekt warstwy danych odpowiada za operacje na stanowiskach z SQL Server.
        private readonly StanowiskaBaza stanowiskaBaza = new StanowiskaBaza();

        // Konstruktor tworzy elementy graficzne z pliku XAML.
        // Dane pobierzemy dopiero po wejściu do modułu.
        public WidokStanowisk()
        {
            InitializeComponent();
        }

        // =============================================
        // POBIERANIE STANOWISK Z BAZY DANYCH
        // =============================================

        // Metoda publiczna, aby można było ją wywołać
        // również z głównego okna aplikacji.
        public void WczytajStanowiska()
        {
            try
            {
                // Pobieramy stanowiska wraz z liczbą przypisanych pracowników.
                List<StanowiskoSzczegoly> listaStanowisk =
                    stanowiskaBaza.PobierzStanowiska();

                // Sumujemy liczbę pracowników na wszystkich stanowiskach.
                int sumaPracownikow = 0;

                // Pętla foreach przechodzi przez każde stanowisko na liście.
                foreach (StanowiskoSzczegoly stanowisko in listaStanowisk)
                {
                    sumaPracownikow += stanowisko.LiczbaPracownikow;
                }

                // Usuwamy poprzednie dane i przypisujemy aktualną listę.
                // WPF tworzy wiersze na podstawie właściwości obiektów.
                TabelaStanowisk.ItemsSource = null;
                TabelaStanowisk.ItemsSource = listaStanowisk;

                // Aktualizujemy oba kafelki statystyk.
                LiczbaStanowisk.Text = listaStanowisk.Count.ToString();
                LacznaLiczbaPracownikow.Text = sumaPracownikow.ToString();

                // Wyświetlamy informację o liczbie pobranych stanowisk.
                InformacjaStanowisk.Text = "Liczba stanowisk: " + listaStanowisk.Count;
                InformacjaStanowisk.Foreground =
                    new SolidColorBrush(Color.FromRgb(100, 116, 139));
            }
            catch (Exception ex)
            {
                // W razie błędu nie pokazujemy nieaktualnych danych.
                TabelaStanowisk.ItemsSource = null;
                LiczbaStanowisk.Text = "—";
                LacznaLiczbaPracownikow.Text = "—";

                // Informujemy użytkownika o problemie z pobieraniem danych.
                InformacjaStanowisk.Text = "Nie udało się pobrać stanowisk.";
                InformacjaStanowisk.Foreground = Brushes.IndianRed;

                MessageBox.Show(
                    "Wystąpił błąd podczas pobierania stanowisk.\n\n" + ex.Message,
                    "Błąd pobierania danych",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }

        // =============================================
        // DODAWANIE NOWEGO STANOWISKA
        // =============================================

        // Metoda uruchamiana po kliknięciu przycisku Dodaj.
        private void PrzyciskDodaj_Click(object sender, RoutedEventArgs e)
        {
            // Tworzymy nowy obiekt okna dodawania stanowiska.
            OknoStanowiska okno = new OknoStanowiska();

            // Pobieramy okno główne, w którym znajduje się nasz widok.
            Window? glowneOkno = Window.GetWindow(this);

            // Ustawiamy właściciela, aby formularz otworzył się na środku
            // głównego okna aplikacji i był z nim powiązany.
            if (glowneOkno != null)
            {
                okno.Owner = glowneOkno;
            }

            // ShowDialog otwiera okno dialogowe i blokuje obsługę
            // głównego okna do czasu zakończenia dodawania stanowiska.
            bool? wynik = okno.ShowDialog();

            // Formularz zwraca true tylko po udanym zapisie w bazie.
            if (wynik == true)
            {
                // Ponownie pobieramy dane z SQL Server.
                // Aktualizujemy tabelę oraz oba kafelki ze statystykami.
                WczytajStanowiska();
            }

            // Po anulowaniu nie wykonujemy żadnej dodatkowej operacji.
        }

        // =============================================
        // EDYTOWANIE ISTNIEJĄCEGO STANOWISKA
        // =============================================

        // Metoda uruchamiana po kliknięciu przycisku Edytuj.
        private void PrzyciskEdytuj_Click(object sender, RoutedEventArgs e)
        {
            // Sprawdzamy, czy użytkownik zaznaczył stanowisko w tabeli.
            // SelectedItem zwraca obiekt odpowiadający zaznaczonemu wierszowi.
            if (!(TabelaStanowisk.SelectedItem is StanowiskoSzczegoly stanowisko))
            {
                // Bez zaznaczenia nie wiemy, który rekord edytować.
                MessageBox.Show(
                    "Zaznacz stanowisko, które chcesz edytować.",
                    "Edycja stanowiska",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                // Kończymy metodę bez otwierania formularza.
                return;
            }

            // Wywołujemy przeciążony konstruktor formularza w trybie edycji.
            // StanowiskoSzczegoly dziedziczy po klasie Stanowisko,
            // dlatego możemy przekazać zaznaczony obiekt do konstruktora.
            OknoStanowiska okno = new OknoStanowiska(stanowisko);

            // Ustawiamy właściciela okna dialogowego.
            Window? glowneOkno = Window.GetWindow(this);
            if (glowneOkno != null)
            {
                okno.Owner = glowneOkno;
            }

            // Otwieramy formularz z dotychczasową nazwą stanowiska.
            bool? wynik = okno.ShowDialog();

            // Po udanej aktualizacji ponownie pobieramy dane z SQL Server.
            if (wynik == true)
            {
                WczytajStanowiska();
            }

            // Anulowanie edycji nie zmienia danych ani tabeli.
        }

        // =============================================
        // USUWANIE STANOWISKA
        // =============================================

        // Metoda uruchamiana po kliknięciu przycisku Usuń.
        private void PrzyciskUsun_Click(object sender, RoutedEventArgs e)
        {
            // Sprawdzamy, czy użytkownik zaznaczył stanowisko w tabeli.
            if (!(TabelaStanowisk.SelectedItem is StanowiskoSzczegoly stanowisko))
            {
                MessageBox.Show(
                    "Zaznacz stanowisko, które chcesz usunąć.",
                    "Usuwanie stanowiska",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                // Bez zaznaczenia kończymy metodę bez usuwania danych.
                return;
            }

            // Przygotowujemy komunikat zawierający dane konkretnego stanowiska.
            // Liczba pracowników pochodzi z ostatniego odczytu tabeli.
            string komunikat =
                "Czy na pewno chcesz usunąć stanowisko?\n\n" +
                "ID: " + stanowisko.IdStanowiska + "\n" +
                "Nazwa stanowiska: " + stanowisko.NazwaStanowiska + "\n" +
                "Liczba pracowników (według tabeli): " +
                stanowisko.LiczbaPracownikow + "\n\n" +
                "Stanowisko posiadające pracowników nie może zostać usunięte.\n" +
                "Tej operacji nie można cofnąć z poziomu aplikacji.";

            // Pytamy użytkownika o potwierdzenie usunięcia.
            // Domyślna odpowiedź Nie chroni przed przypadkowym zatwierdzeniem.
            MessageBoxResult wynik = MessageBox.Show(
                komunikat,
                "Potwierdzenie usunięcia stanowiska",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning,
                MessageBoxResult.No);

            // Wykonujemy operację wyłącznie po świadomym potwierdzeniu.
            if (wynik != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                // Warstwa danych sprawdza aktualne powiązania w SQL Server.
                // Nie opieramy decyzji wyłącznie na liczbie w tabeli widoku.
                // Klucz obcy dodatkowo chroni przed naruszeniem integralności.
                stanowiskaBaza.UsunStanowisko(stanowisko.IdStanowiska);
            }
            catch (InvalidOperationException ex)
            {
                // Stanowisko może posiadać pracowników lub już nie istnieć.
                // Wyświetlamy komunikat przekazany przez warstwę danych.
                MessageBox.Show(
                    ex.Message,
                    "Nie można usunąć stanowiska",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }
            catch (Exception ex)
            {
                // Obsługujemy pozostałe błędy, np. brak połączenia z bazą.
                MessageBox.Show(
                    "Wystąpił błąd podczas usuwania stanowiska.\n\n" + ex.Message,
                    "Błąd usuwania danych",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // Po udanym DELETE odświeżamy tabelę i oba liczniki.
            WczytajStanowiska();

            // Informujemy użytkownika o zakończeniu operacji usuwania.
            MessageBox.Show(
                "Stanowisko zostało pomyślnie usunięte z bazy danych.",
                "Usuwanie stanowiska",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        // =============================================
        // ODŚWIEŻANIE DANYCH
        // =============================================

        // Metoda uruchamiana po kliknięciu przycisku Odśwież.
        private void PrzyciskOdswiez_Click(object sender, RoutedEventArgs e)
        {
            // Ponownie pobieramy dane z SQL Server i aktualizujemy widok.
            WczytajStanowiska();
        }
    }
}

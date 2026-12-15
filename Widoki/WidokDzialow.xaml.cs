using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using MojaFirma2026.Dane;
using MojaFirma2026.Modele;

namespace MojaFirma2026.Widoki
{
    // Klasa odpowiada za działanie modułu działów.
    // Dziedziczy po UserControl, dzięki czemu możemy
    // umieścić widok wewnątrz głównego okna programu.
    public partial class WidokDzialow : UserControl
    {
        // Obiekt warstwy danych odpowiada za operacje na działach w SQL Server.
        private readonly DzialyBaza dzialyBaza = new DzialyBaza();

        // Konstruktor tworzy elementy graficzne z pliku XAML.
        // Dane pobierzemy dopiero po wejściu do modułu.
        public WidokDzialow()
        {
            InitializeComponent();
        }

        // =============================================
        // POBIERANIE DZIAŁÓW Z BAZY DANYCH
        // =============================================

        // Metoda publiczna, aby można było ją wywołać
        // również z głównego okna aplikacji.
        public void WczytajDzialy()
        {
            try
            {
                // Pobieramy działy wraz z liczbą ich pracowników.
                List<DzialSzczegoly> listaDzialow =
                    dzialyBaza.PobierzDzialy();

                // Sumujemy liczbę pracowników we wszystkich działach.
                int sumaPracownikow = 0;

                // Pętla foreach przechodzi przez każdy dział na liście.
                foreach (DzialSzczegoly dzial in listaDzialow)
                {
                    sumaPracownikow += dzial.LiczbaPracownikow;
                }

                // Usuwamy poprzednie dane i przypisujemy aktualną listę.
                // WPF tworzy wiersze na podstawie właściwości obiektów.
                TabelaDzialow.ItemsSource = null;
                TabelaDzialow.ItemsSource = listaDzialow;

                // Aktualizujemy oba kafelki statystyk.
                LiczbaDzialow.Text = listaDzialow.Count.ToString();
                LacznaLiczbaPracownikow.Text = sumaPracownikow.ToString();

                // Wyświetlamy informację o liczbie pobranych działów.
                InformacjaDzialow.Text = "Liczba działów: " + listaDzialow.Count;
                InformacjaDzialow.Foreground =
                    new SolidColorBrush(Color.FromRgb(100, 116, 139));
            }
            catch (Exception ex)
            {
                // W razie błędu nie pokazujemy nieaktualnych danych.
                TabelaDzialow.ItemsSource = null;
                LiczbaDzialow.Text = "—";
                LacznaLiczbaPracownikow.Text = "—";

                // Informujemy użytkownika o problemie z pobieraniem danych.
                InformacjaDzialow.Text = "Nie udało się pobrać działów.";
                InformacjaDzialow.Foreground = Brushes.IndianRed;

                MessageBox.Show(
                    "Wystąpił błąd podczas pobierania działów.\n\n" + ex.Message,
                    "Błąd pobierania danych",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }

        // =============================================
        // DODAWANIE NOWEGO DZIAŁU
        // =============================================

        // Metoda uruchamiana po kliknięciu przycisku Dodaj.
        private void PrzyciskDodaj_Click(object sender, RoutedEventArgs e)
        {
            // Tworzymy nowy obiekt okna dodawania działu.
            OknoDzialu okno = new OknoDzialu();

            // Pobieramy okno główne, w którym znajduje się nasz widok.
            Window? glowneOkno = Window.GetWindow(this);

            // Ustawiamy właściciela, aby formularz otworzył się na środku
            // głównego okna aplikacji i był z nim powiązany.
            if (glowneOkno != null)
            {
                okno.Owner = glowneOkno;
            }

            // ShowDialog otwiera okno dialogowe i blokuje obsługę
            // głównego okna do czasu zakończenia dodawania działu.
            bool? wynik = okno.ShowDialog();

            // Formularz zwraca true tylko po udanym zapisie w bazie.
            if (wynik == true)
            {
                // Ponownie pobieramy dane z SQL Server.
                // Aktualizujemy tabelę oraz oba kafelki ze statystykami.
                WczytajDzialy();
            }

            // Po anulowaniu nie wykonujemy żadnej dodatkowej operacji.
        }

        // =============================================
        // EDYTOWANIE ISTNIEJĄCEGO DZIAŁU
        // =============================================

        // Metoda uruchamiana po kliknięciu przycisku Edytuj.
        private void PrzyciskEdytuj_Click(object sender, RoutedEventArgs e)
        {
            // Sprawdzamy, czy użytkownik zaznaczył dział w tabeli.
            // SelectedItem zwraca obiekt zaznaczonego wiersza.
            if (!(TabelaDzialow.SelectedItem is DzialSzczegoly dzial))
            {
                // Bez zaznaczenia nie wiemy, który rekord edytować.
                MessageBox.Show(
                    "Zaznacz dział, który chcesz edytować.",
                    "Edycja działu",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                // Kończymy metodę bez otwierania formularza.
                return;
            }

            // Wywołujemy drugi konstruktor formularza.
            // Przekazujemy zaznaczony dział wraz z jego identyfikatorem.
            // DzialSzczegoly dziedziczy po klasie Dzial, dlatego
            // możemy przekazać ten obiekt do konstruktora OknoDzialu(Dzial).
            OknoDzialu okno = new OknoDzialu(dzial);

            // Ustawiamy właściciela okna dialogowego.
            Window? glowneOkno = Window.GetWindow(this);
            if (glowneOkno != null)
            {
                okno.Owner = glowneOkno;
            }

            // Otwieramy formularz uzupełniony dotychczasową nazwą działu.
            bool? wynik = okno.ShowDialog();

            // Po udanym UPDATE ponownie pobieramy dane z SQL Server.
            if (wynik == true)
            {
                WczytajDzialy();
            }

            // Anulowanie edycji nie powoduje zmian w bazie ani w tabeli.
        }

        // =============================================
        // USUWANIE DZIAŁU
        // =============================================

        // Metoda uruchamiana po kliknięciu przycisku Usuń.
        private void PrzyciskUsun_Click(object sender, RoutedEventArgs e)
        {
            // Sprawdzamy, czy użytkownik zaznaczył dział w tabeli.
            if (!(TabelaDzialow.SelectedItem is DzialSzczegoly dzial))
            {
                MessageBox.Show(
                    "Zaznacz dział, który chcesz usunąć.",
                    "Usuwanie działu",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                // Bez zaznaczenia kończymy metodę bez usuwania danych.
                return;
            }

            // Przygotowujemy komunikat zawierający dane konkretnego działu.
            // Liczba pracowników pochodzi z ostatniego odczytu tabeli.
            string komunikat =
                "Czy na pewno chcesz usunąć dział?\n\n" +
                "ID: " + dzial.IdDzialu + "\n" +
                "Nazwa działu: " + dzial.NazwaDzialu + "\n" +
                "Liczba pracowników (według tabeli): " +
                dzial.LiczbaPracownikow + "\n\n" +
                "Dział posiadający pracowników nie może zostać usunięty.\n" +
                "Tej operacji nie można cofnąć z poziomu aplikacji.";

            // Pytamy użytkownika o potwierdzenie usunięcia.
            // Domyślna odpowiedź Nie chroni przed przypadkowym zatwierdzeniem.
            MessageBoxResult wynik = MessageBox.Show(
                komunikat,
                "Potwierdzenie usunięcia działu",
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
                dzialyBaza.UsunDzial(dzial.IdDzialu);
            }
            catch (InvalidOperationException ex)
            {
                // Dział może posiadać pracowników lub już nie istnieć.
                // Wyświetlamy komunikat przekazany przez warstwę danych.
                MessageBox.Show(
                    ex.Message,
                    "Nie można usunąć działu",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }
            catch (Exception ex)
            {
                // Obsługujemy pozostałe błędy, np. brak połączenia z bazą.
                MessageBox.Show(
                    "Wystąpił błąd podczas usuwania działu.\n\n" + ex.Message,
                    "Błąd usuwania danych",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // Po udanym DELETE odświeżamy tabelę i oba liczniki.
            WczytajDzialy();

            // Informujemy użytkownika o zakończeniu operacji usuwania.
            MessageBox.Show(
                "Dział został pomyślnie usunięty z bazy danych.",
                "Usuwanie działu",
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
            WczytajDzialy();
        }
    }
}

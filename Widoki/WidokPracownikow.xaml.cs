using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using MojaFirma2026.Dane;
using MojaFirma2026.Modele;

namespace MojaFirma2026.Widoki
{
    // Klasa odpowiada za działanie modułu pracowników.
    // Dziedziczy po klasie UserControl.
    // Dzięki temu możemy wyświetlić ten moduł
    // wewnątrz głównego okna programu.
    public partial class WidokPracownikow : UserControl
    {
        // Tworzymy obiekt klasy odpowiedzialnej
        // za wykonywanie operacji na tabeli Pracownicy.
        private readonly PracownicyBaza pracownicyBaza =
            new PracownicyBaza();

        // Konstruktor widoku pracowników.
        // Jest wykonywany podczas tworzenia widoku.
        public WidokPracownikow()
        {
            // Wczytujemy elementy graficzne z pliku XAML.
            InitializeComponent();
        }

        // =============================================
        // POBIERANIE PRACOWNIKÓW Z BAZY DANYCH
        // =============================================

        // Metoda pobiera wszystkich pracowników z bazy
        // i wyświetla ich w tabeli programu.
        // Metoda jest publiczna, ponieważ wywołujemy
        // ją również z głównego okna.
        public void WczytajPracownikow()
        {
            try
            {
                // Pobieramy listę pracowników z SQL Server.
                List<PracownikSzczegoly> listaPracownikow =
                    pracownicyBaza.PobierzPracownikow();

                // Usuwamy wcześniej wyświetlane dane.
                TabelaPracownikow.ItemsSource = null;

                // Przypisujemy pobraną listę do tabeli.
                // WPF automatycznie tworzy kolejne wiersze.
                TabelaPracownikow.ItemsSource =
                    listaPracownikow;

                // Wyświetlamy liczbę pobranych pracowników.
                InformacjaPracownikow.Text =
                    "Liczba pracowników: " +
                    listaPracownikow.Count;

                // Ustawiamy standardowy kolor informacji.
                InformacjaPracownikow.Foreground =
                    new SolidColorBrush(
                        Color.FromRgb(100, 116, 139));
            }
            catch (Exception ex)
            {
                // Jeżeli wystąpi błąd, usuwamy stare dane.
                // Dzięki temu nie pokazujemy użytkownikowi
                // nieaktualnych informacji.
                TabelaPracownikow.ItemsSource = null;

                // Wyświetlamy informację o błędzie.
                InformacjaPracownikow.Text =
                    "Nie udało się pobrać pracowników.";

                // Ustawiamy czerwony kolor informacji.
                InformacjaPracownikow.Foreground =
                    Brushes.IndianRed;

                // Wyświetlamy komunikat zawierający opis błędu.
                MessageBox.Show(
                    "Wystąpił błąd podczas pobierania pracowników.\n\n"
                    + ex.Message,
                    "Błąd pobierania danych",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }

        // =============================================
        // DODAWANIE NOWEGO PRACOWNIKA
        // =============================================

        // Metoda wykonywana po kliknięciu przycisku Dodaj.
        // Otwiera formularz dodawania nowego pracownika.
        private void PrzyciskDodaj_Click(
            object sender, RoutedEventArgs e)
        {
            // Tworzymy nowy obiekt okna dodawania pracownika.
            OknoDodawaniaPracownika okno =
                new OknoDodawaniaPracownika();

            // Pobieramy główne okno, w którym znajduje się widok.
            // Dzięki temu formularz otworzy się na jego środku.
            Window? glowneOkno = Window.GetWindow(this);

            // Sprawdzamy, czy udało się znaleźć główne okno.
            if (glowneOkno != null)
            {
                // Ustawiamy główne okno jako właściciela formularza.
                okno.Owner = glowneOkno;
            }

            // Otwieramy formularz jako okno dialogowe.
            // ShowDialog blokuje główne okno do czasu
            // zapisania danych lub zamknięcia formularza.
            bool? wynik = okno.ShowDialog();

            // Sprawdzamy, czy pracownik został zapisany.
            // Formularz zwraca true po poprawnym zapisie.
            if (wynik == true)
            {
                // Ponownie pobieramy pracowników z SQL Server.
                // Nowy pracownik pojawi się w naszej tabeli.
                WczytajPracownikow();
            }

            // Jeżeli użytkownik anulował dodawanie,
            // nie wykonujemy żadnych dodatkowych operacji.
        }

        // =============================================
        // EDYTOWANIE PRACOWNIKA
        // =============================================

        // Metoda wykonywana po kliknięciu przycisku Edytuj.
        // Otwiera formularz z danymi zaznaczonego pracownika.
        private void PrzyciskEdytuj_Click(
            object sender, RoutedEventArgs e)
        {
            // SelectedItem przechowuje obiekt zaznaczony w tabeli.
            // Sprawdzamy, czy jest to obiekt klasy PracownikSzczegoly.
            if (TabelaPracownikow.SelectedItem is PracownikSzczegoly pracownik)
            {
                // Korzystamy z drugiego konstruktora formularza.
                // Przekazujemy wybranego pracownika, żeby uzupełnić jego dane.
                // PracownikSzczegoly dziedziczy po klasie Pracownik,
                // dlatego możemy przekazać ten obiekt do konstruktora.
                OknoDodawaniaPracownika okno =
                    new OknoDodawaniaPracownika(pracownik);

                // Ustawiamy właściciela okna dialogowego.
                Window? glowneOkno = Window.GetWindow(this);
                if (glowneOkno != null)
                {
                    okno.Owner = glowneOkno;
                }

                // Otwieramy formularz i czekamy na jego zamknięcie.
                bool? wynik = okno.ShowDialog();

                // Jeżeli zmiany zapisano, pobieramy aktualne dane z bazy.
                // Liczba pracowników nie powinna się zmienić po edycji.
                if (wynik == true)
                {
                    WczytajPracownikow();
                }

                // Anulowanie nie powoduje zapisu ani odświeżania tabeli.
            }
            else
            {
                // Bez zaznaczonego pracownika nie wiemy, który rekord zmienić.
                // Informujemy użytkownika i nie otwieramy formularza.
                MessageBox.Show(
                    "Najpierw zaznacz pracownika w tabeli.",
                    "Edycja pracownika",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        // =============================================
        // USUWANIE PRACOWNIKA
        // =============================================

        // Metoda wykonywana po kliknięciu czerwonego przycisku Usuń.
        private void PrzyciskUsun_Click(
            object sender, RoutedEventArgs e)
        {
            // Sprawdzamy, czy użytkownik zaznaczył pracownika w tabeli.
            if (!(TabelaPracownikow.SelectedItem is PracownikSzczegoly pracownik))
            {
                MessageBox.Show(
                    "Najpierw zaznacz pracownika w tabeli.",
                    "Usuwanie pracownika",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                // Bez wybranego pracownika nie wykonujemy usuwania.
                return;
            }

            // Przygotowujemy komunikat z danymi konkretnego pracownika.
            // Dzięki temu użytkownik może upewnić się, kogo usuwa.
            string komunikat =
                "Czy na pewno chcesz usunąć pracownika?\n\n" +
                $"ID: {pracownik.IdPracownika}\n" +
                $"Imię i nazwisko: {pracownik.Imie} {pracownik.Nazwisko}\n" +
                $"Dział: {pracownik.NazwaDzialu}\n" +
                $"Stanowisko: {pracownik.NazwaStanowiska}\n\n" +
                "Tej operacji nie można cofnąć z poziomu aplikacji.";

            // Wyświetlamy okno potwierdzenia z przyciskami Tak i Nie.
            // Domyślnie zaznaczamy Nie, aby uniknąć przypadkowego usunięcia.
            MessageBoxResult wynik = MessageBox.Show(
                komunikat,
                "Potwierdzenie usunięcia pracownika",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning,
                MessageBoxResult.No);

            // Tylko wyraźne potwierdzenie pozwala usunąć rekord.
            if (wynik != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                // Przekazujemy identyfikator pracownika do warstwy danych.
                // Metoda sprawdzi przydziały sprzętu i wykona DELETE,
                // jeżeli usunięcie jest dozwolone.
                pracownicyBaza.UsunPracownika(pracownik.IdPracownika);
            }
            catch (Exception ex)
            {
                // Wyświetlamy m.in. komunikat o powiązaniach ze sprzętem.
                // W przypadku błędu nie informujemy o udanym usunięciu.
                MessageBox.Show(
                    "Nie udało się usunąć pracownika.\n\n" + ex.Message,
                    "Usuwanie pracownika",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // Po poprawnym DELETE pobieramy aktualne dane z SQL Server.
            // Usunięty pracownik zniknie z tabeli, a licznik się zmniejszy.
            WczytajPracownikow();

            // Informujemy użytkownika o zakończeniu operacji.
            MessageBox.Show(
                "Pracownik został pomyślnie usunięty z bazy danych.",
                "Usuwanie pracownika",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        // =============================================
        // ODŚWIEŻANIE TABELI PRACOWNIKÓW
        // =============================================

        // Metoda wykonywana po kliknięciu przycisku Odśwież.
        private void PrzyciskOdswiez_Click(
            object sender, RoutedEventArgs e)
        {
            // Ponownie pobieramy aktualne dane z bazy.
            WczytajPracownikow();
        }
    }
}

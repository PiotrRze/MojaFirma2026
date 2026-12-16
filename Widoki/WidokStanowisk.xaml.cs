using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Data;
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

        // Pełna lista pobrana z SQL Server pozostaje niezależna od filtrów.
        private List<StanowiskoSzczegoly> listaStanowisk = new List<StanowiskoSzczegoly>();

        // Widok kolekcji umożliwia filtrowanie i sortowanie tabeli.
        private ListCollectionView? widokStanowisk;

        // Podczas tworzenia i czyszczenia kontrolek pomijamy ich zdarzenia.
        private bool czyWczytywanie = true;

        // Stosujemy polskie reguły porównywania tekstu.
        private readonly CultureInfo kultura = CultureInfo.GetCultureInfo("pl-PL");

        // Konstruktor tworzy elementy graficzne z pliku XAML.
        // Dane pobierzemy dopiero po wejściu do modułu.
        public WidokStanowisk()
        {
            InitializeComponent();
            czyWczytywanie = false;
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
                listaStanowisk = stanowiskaBaza.PobierzStanowiska();

                // Sumujemy liczbę pracowników na wszystkich stanowiskach.
                int sumaPracownikow = 0;

                // Pętla foreach przechodzi przez każde stanowisko na liście.
                foreach (StanowiskoSzczegoly stanowisko in listaStanowisk)
                {
                    sumaPracownikow += stanowisko.LiczbaPracownikow;
                }

                // Tworzymy nowy widok pełnej listy i nakładamy aktualny filtr.
                // Wartości pól wyszukiwania pozostają bez zmian po odświeżeniu.
                widokStanowisk = new ListCollectionView(listaStanowisk);
                widokStanowisk.Culture = kultura;
                widokStanowisk.Filter = CzyPasujeDoFiltrow;
                TabelaStanowisk.ItemsSource = null;
                TabelaStanowisk.ItemsSource = widokStanowisk;

                // Aktualizujemy oba kafelki statystyk.
                LiczbaStanowisk.Text = listaStanowisk.Count.ToString();
                LacznaLiczbaPracownikow.Text = sumaPracownikow.ToString();

                // Kafelki dotyczą całej firmy, a licznik pod tabelą wyników filtrowania.
                InformacjaStanowisk.Foreground =
                    new SolidColorBrush(Color.FromRgb(100, 116, 139));
                AktualizujLicznik();
            }
            catch (Exception ex)
            {
                // W razie błędu nie pokazujemy nieaktualnych danych.
                listaStanowisk = new List<StanowiskoSzczegoly>();
                widokStanowisk = null;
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
        // WYSZUKIWANIE I FILTROWANIE STANOWISK
        // =============================================

        // Każde stanowisko musi spełnić warunek obsady oraz wyszukiwania.
        private bool CzyPasujeDoFiltrow(object element)
        {
            if (!(element is StanowiskoSzczegoly stanowisko))
                return false;

            // Pozycja 1 oznacza stanowiska z pracownikami, pozycja 2 puste stanowiska.
            if (FiltrObsady.SelectedIndex == 1 && stanowisko.LiczbaPracownikow == 0)
                return false;
            if (FiltrObsady.SelectedIndex == 2 && stanowisko.LiczbaPracownikow != 0)
                return false;

            string tekst = PoleSzukaj.Text.Trim();
            if (tekst.Length == 0)
                return true;

            // Liczba oznacza dokładny identyfikator stanowiska.
            if (int.TryParse(tekst, out int id))
                return stanowisko.IdStanowiska == id;

            // Wyszukujemy fragment nazwy niezależnie od wielkości liter.
            return kultura.CompareInfo.IndexOf(stanowisko.NazwaStanowiska, tekst,
                CompareOptions.IgnoreCase) >= 0;
        }

        // Odświeżamy jedynie widok kolekcji, bez ponownego zapytania SQL.
        private void ZastosujFiltry()
        {
            if (czyWczytywanie || widokStanowisk == null)
                return;

            // Usuwamy zaznaczenie, aby nie edytować ukrytego stanowiska.
            TabelaStanowisk.SelectedItem = null;
            widokStanowisk.Refresh();
            AktualizujLicznik();
        }

        // Informujemy, ile stanowisk pasuje do filtrów i ile jest wszystkich.
        private void AktualizujLicznik()
        {
            if (widokStanowisk == null)
                return;

            InformacjaStanowisk.Text =
                $"Wyświetlono: {widokStanowisk.Count} z {listaStanowisk.Count} stanowisk";
        }

        // Zdarzenia aktualizują tabelę podczas wpisywania i wyboru obsady.
        private void PoleSzukaj_TextChanged(object sender, TextChangedEventArgs e)
        {
            ZastosujFiltry();
        }

        private void FiltrObsady_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ZastosujFiltry();
        }

        // Czyścimy oba filtry, a widok odświeżamy tylko jeden raz.
        private void PrzyciskWyczyscFiltry_Click(object sender, RoutedEventArgs e)
        {
            czyWczytywanie = true;
            try
            {
                PoleSzukaj.Clear();
                FiltrObsady.SelectedIndex = 0;
            }
            finally
            {
                czyWczytywanie = false;
            }
            ZastosujFiltry();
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

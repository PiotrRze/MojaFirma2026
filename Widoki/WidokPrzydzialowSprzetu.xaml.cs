using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using MojaFirma2026.Dane;
using MojaFirma2026.Modele;

namespace MojaFirma2026.Widoki
{
    // Kontrolka użytkownika odpowiadająca za moduł przydziałów sprzętu.
    // Dziedziczenie po UserControl pozwala osadzić ją w głównym oknie.
    public partial class WidokPrzydzialowSprzetu : UserControl
    {
        // Obiekt klasy warstwy danych odpowiada za komunikację z SQL Server.
        private readonly PrzydzialySprzetuBaza przydzialyBaza =
            new PrzydzialySprzetuBaza();

        // Konstruktor tworzy kontrolki z pliku XAML.
        // Dane pobierzemy dopiero po wejściu do modułu.
        public WidokPrzydzialowSprzetu()
        {
            InitializeComponent();
        }

        // =============================================
        // POBIERANIE PRZYDZIAŁÓW I OBLICZANIE STATYSTYK
        // =============================================

        // Metoda publiczna, aby można było ją wywołać z głównego okna.
        public void WczytajPrzydzialy()
        {
            try
            {
                // Pobieramy dane przydziałów wraz z danymi pracowników i sprzętu.
                List<PrzydzialSprzetuSzczegoly> listaPrzydzialow =
                    przydzialyBaza.PobierzPrzydzialy();

                // Liczniki przydziałów aktywnych i zakończonych.
                int liczbaAktywnych = 0;
                int liczbaZakonczonych = 0;

                // Przechodzimy po wszystkich odczytanych rekordach.
                foreach (PrzydzialSprzetuSzczegoly przydzial in listaPrzydzialow)
                {
                    // Brak daty zwrotu oznacza przydział aktywny.
                    if (przydzial.DataDo == null)
                    {
                        liczbaAktywnych++;
                    }
                    else
                    {
                        liczbaZakonczonych++;
                    }
                }

                // Dostępny sprzęt liczymy osobnym zapytaniem SQL.
                // Liczba urządzeń nie jest tym samym co liczba przydziałów.
                int liczbaDostepnych = przydzialyBaza.PobierzLiczbeDostepnegoSprzetu();

                // Odświeżamy tabelę i cztery kafelki po udanym odczycie.
                TabelaPrzydzialow.ItemsSource = null;
                TabelaPrzydzialow.ItemsSource = listaPrzydzialow;
                LiczbaPrzydzialow.Text = listaPrzydzialow.Count.ToString();
                LiczbaAktywnych.Text = liczbaAktywnych.ToString();
                LiczbaZakonczonych.Text = liczbaZakonczonych.ToString();
                LiczbaDostepnych.Text = liczbaDostepnych.ToString();

                // Wyświetlamy informację o liczbie odczytanych rekordów.
                InformacjaPrzydzialow.Text = "Liczba przydziałów: " + listaPrzydzialow.Count;
                InformacjaPrzydzialow.Foreground =
                    new SolidColorBrush(Color.FromRgb(100, 116, 139));
            }
            catch (Exception ex)
            {
                // Po błędzie usuwamy nieaktualne dane z tabeli i liczników.
                TabelaPrzydzialow.ItemsSource = null;
                LiczbaPrzydzialow.Text = "—";
                LiczbaAktywnych.Text = "—";
                LiczbaZakonczonych.Text = "—";
                LiczbaDostepnych.Text = "—";

                // Informujemy użytkownika o problemie z bazą danych.
                InformacjaPrzydzialow.Text = "Nie udało się pobrać przydziałów sprzętu.";
                InformacjaPrzydzialow.Foreground = Brushes.IndianRed;

                MessageBox.Show(
                    "Wystąpił błąd podczas pobierania przydziałów sprzętu.\n\n" + ex.Message,
                    "Błąd pobierania danych",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }

        // =============================================
        // WYDAWANIE SPRZĘTU
        // =============================================

        // Otwieramy formularz wydawania sprzętu po kliknięciu przycisku.
        private void PrzyciskWydaj_Click(object sender, RoutedEventArgs e)
        {
            // Formularz sam pobiera aktualne listy pracowników i sprzętu.
            OknoWydawaniaSprzetu okno = new OknoWydawaniaSprzetu();

            // Ustawiamy właściciela, aby okno dialogowe było związane
            // z głównym oknem programu.
            Window? glowneOkno = Window.GetWindow(this);
            if (glowneOkno != null)
            {
                okno.Owner = glowneOkno;
            }

            // ShowDialog blokuje główne okno do zamknięcia formularza.
            // True oznacza, że przydział został zapisany w bazie danych.
            bool? wynik = okno.ShowDialog();
            if (wynik == true)
            {
                // Po udanym zapisie aktualizujemy tabelę i wszystkie liczniki.
                WczytajPrzydzialy();
            }
        }

        // =============================================
        // ZWRACANIE SPRZĘTU
        // =============================================

        // Otwieramy formularz zwrotu dla zaznaczonego przydziału.
        private void PrzyciskZwroc_Click(object sender, RoutedEventArgs e)
        {
            // Sprawdzamy, czy użytkownik zaznaczył rekord w tabeli.
            if (!(TabelaPrzydzialow.SelectedItem is PrzydzialSprzetuSzczegoly przydzial))
            {
                MessageBox.Show(
                    "Zaznacz przydział, który chcesz zakończyć.",
                    "Zwrot sprzętu", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // Jeżeli data zwrotu już istnieje, przydział jest zakończony.
            // Nie pozwalamy otworzyć formularza ponownego zwrotu.
            if (przydzial.DataDo.HasValue)
            {
                MessageBox.Show(
                    "Ten przydział jest już zakończony. Sprzęt został wcześniej zwrócony.",
                    "Zwrot sprzętu", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Przekazujemy cały zaznaczony obiekt do formularza.
            // Formularz odczyta dane pracownika, urządzenia oraz datę wydania.
            OknoZwrotuSprzetu okno = new OknoZwrotuSprzetu(przydzial);

            // Ustawiamy właściciela okna dialogowego.
            Window? glowneOkno = Window.GetWindow(this);
            if (glowneOkno != null)
            {
                okno.Owner = glowneOkno;
            }

            // Po udanym zapisie daty zwrotu pobieramy aktualne dane z bazy.
            // Anulowanie formularza nie powoduje żadnych zmian.
            bool? wynik = okno.ShowDialog();
            if (wynik == true)
            {
                WczytajPrzydzialy();
            }
        }

        // =============================================
        // EDYTOWANIE DAT PRZYDZIAŁU
        // =============================================

        // Otwieramy formularz edycji zaznaczonego przydziału.
        private void PrzyciskEdytuj_Click(object sender, RoutedEventArgs e)
        {
            // Edycja wymaga zaznaczenia jednego rekordu w tabeli.
            if (!(TabelaPrzydzialow.SelectedItem is PrzydzialSprzetuSzczegoly przydzial))
            {
                MessageBox.Show(
                    "Zaznacz przydział, którego daty chcesz poprawić.",
                    "Edycja przydziału", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // Przekazujemy cały obiekt do formularza. Można poprawić daty
            // zarówno aktywnego, jak i zakończonego przydziału.
            // Nie zmieniamy pracownika, urządzenia ani statusu przydziału.
            OknoEdycjiPrzydzialu okno = new OknoEdycjiPrzydzialu(przydzial);

            // Powiązanie okna dialogowego z głównym oknem programu.
            Window? glowneOkno = Window.GetWindow(this);
            if (glowneOkno != null)
            {
                okno.Owner = glowneOkno;
            }

            // True oznacza, że formularz zapisał zmiany w bazie danych.
            // Anulowanie nie powoduje odświeżenia ani zmiany rekordu.
            bool? wynik = okno.ShowDialog();
            if (wynik == true)
            {
                WczytajPrzydzialy();
            }
        }

        // =============================================
        // USUWANIE ZAKOŃCZONEGO PRZYDZIAŁU
        // =============================================

        // Usuwamy wyłącznie błędny, zakończony wpis z historii przydziałów.
        private void PrzyciskUsun_Click(object sender, RoutedEventArgs e)
        {
            // Oba identyfikatory zaznaczonego rekordu są potrzebne do usunięcia.
            if (!(TabelaPrzydzialow.SelectedItem is PrzydzialSprzetuSzczegoly przydzial))
            {
                MessageBox.Show(
                    "Zaznacz przydział, który chcesz usunąć.",
                    "Usuwanie przydziału", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // Aktywnego przydziału nie usuwamy. Najpierw należy zwrócić sprzęt.
            // Warstwa danych sprawdzi ten warunek ponownie podczas operacji DELETE.
            if (!przydzial.DataDo.HasValue)
            {
                MessageBox.Show(
                    "Nie można usunąć aktywnego przydziału. Najpierw należy zwrócić sprzęt.",
                    "Usuwanie przydziału", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Pokazujemy szczegóły wpisu, aby uniknąć usunięcia niewłaściwego rekordu.
            string komunikat = "Czy na pewno chcesz trwale usunąć zakończony przydział?\n\n" +
                $"Pracownik: {przydzial.PelnaNazwaPracownika} (ID: {przydzial.IdPracownika})\n" +
                $"Urządzenie: {przydzial.NazwaSprzetu} (ID: {przydzial.IdSprzetu})\n" +
                $"Numer seryjny: {przydzial.NumerSeryjny}\n" +
                $"Data wydania: {przydzial.DataOd:dd.MM.yyyy}\n" +
                $"Data zwrotu: {przydzial.DataDo.Value:dd.MM.yyyy}\n\n" +
                "Wpis zostanie usunięty z historii. Pracownik i urządzenie pozostaną w bazie.\n" +
                "Tej operacji nie można cofnąć z poziomu aplikacji.";

            // Domyślna odpowiedź Nie chroni przed przypadkowym usunięciem.
            MessageBoxResult odpowiedz = MessageBox.Show(
                komunikat, "Potwierdzenie usunięcia przydziału",
                MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No);

            if (odpowiedz != MessageBoxResult.Yes)
            {
                // Anulowanie nie powoduje żadnych zmian w bazie danych.
                return;
            }

            try
            {
                // Usuwamy rekord tabeli pośredniej za pomocą złożonego klucza.
                przydzialyBaza.UsunPrzydzial(przydzial.IdPracownika, przydzial.IdSprzetu);

                // Po udanej operacji aktualizujemy tabelę i wszystkie cztery kafelki.
                WczytajPrzydzialy();
                MessageBox.Show(
                    "Przydział został pomyślnie usunięty.",
                    "Usuwanie przydziału", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                // Wyświetlamy komunikat z warstwy danych, jeśli usunięcie się nie udało.
                MessageBox.Show(
                    "Nie udało się usunąć przydziału.\n\n" + ex.Message,
                    "Błąd usuwania przydziału", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // =============================================
        // ODŚWIEŻANIE DANYCH
        // =============================================

        // Metoda wywoływana po kliknięciu przycisku Odśwież.
        private void PrzyciskOdswiez_Click(object sender, RoutedEventArgs e)
        {
            // Ponownie pobieramy rekordy i aktualizujemy statystyki.
            WczytajPrzydzialy();
        }
    }
}

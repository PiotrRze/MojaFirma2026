using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using MojaFirma2026.Dane;

namespace MojaFirma2026.Widoki
{
    // Widok odpowiada za konfigurację połączenia, nie wykonuje zapytań SQL.
    public partial class WidokUstawien : UserControl
    {
        // Flagi chronią przed równoczesnym testem i zapisem ustawień.
        private bool trwaOperacja;
        private bool zapisanoWTejSesji;

        public WidokUstawien()
        {
            InitializeComponent();
        }

        // Wywołujemy tę metodę podczas otwierania modułu z menu głównego.
        public void WczytajUstawienia()
        {
            // Nie nadpisujemy pól, jeżeli trwa test lub zapis w tle.
            if (trwaOperacja)
                return;

            PoleSciezka.Text = PolaczenieBazy.SciezkaUstawien;
            try
            {
                // Odczytujemy zapisaną konfigurację albo wartości domyślne.
                UstawieniaPolaczenia ustawienia = PolaczenieBazy.WczytajUstawienia();
                PoleSerwer.Text = ustawienia.Serwer;
                PoleBazaDanych.Text = ustawienia.BazaDanych;

                PokazKomunikat(zapisanoWTejSesji
                    ? "Ustawienia zapisano. Uruchom program ponownie, aby z nich skorzystać."
                    : "Wpisz parametry połączenia i sprawdź ich poprawność.",
                    zapisanoWTejSesji ? Brushes.DarkGreen : Brushes.SlateGray);
            }
            catch (Exception ex)
            {
                // Uszkodzona konfiguracja nie może uniemożliwiać jej poprawienia.
                // Nie zapisujemy automatycznie wartości domyślnych.
                UstawieniaPolaczenia domyslne = new UstawieniaPolaczenia();
                PoleSerwer.Text = domyslne.Serwer;
                PoleBazaDanych.Text = domyslne.BazaDanych;
                PokazKomunikat("Nie udało się odczytać ustawień. Wprowadź poprawne parametry.\n"
                    + ex.Message, Brushes.Firebrick);
            }
        }

        // Tworzymy nowy obiekt na podstawie wpisanych parametrów.
        // Ostateczną walidację połączenia wykonuje klasa PolaczenieBazy.
        private UstawieniaPolaczenia PobierzUstawieniaZFormularza()
        {
            return new UstawieniaPolaczenia
            {
                Serwer = PoleSerwer.Text.Trim(),
                BazaDanych = PoleBazaDanych.Text.Trim()
            };
        }

        // Ustawiamy treść i kolor komunikatu w jednym miejscu.
        private void PokazKomunikat(string tresc, Brush kolor)
        {
            KomunikatUstawien.Text = tresc;
            KomunikatUstawien.Foreground = kolor;
        }

        // Blokujemy pola oraz przyciski na czas operacji z bazą.
        private void UstawStanOperacji(bool trwa)
        {
            trwaOperacja = trwa;
            PanelParametrow.IsEnabled = !trwa;
        }

        // Test nowych parametrów nie zmienia konfiguracji używanej przez program.
        private async void PrzyciskTestuj_Click(object sender, RoutedEventArgs e)
        {
            if (trwaOperacja)
                return;

            // Odczytujemy wartości kontrolek na wątku interfejsu WPF.
            UstawieniaPolaczenia ustawienia = PobierzUstawieniaZFormularza();
            UstawStanOperacji(true);
            PokazKomunikat("Trwa test połączenia...", Brushes.SlateGray);
            try
            {
                // Task.Run nie blokuje interfejsu podczas oczekiwania na SQL Server.
                await Task.Run(() => PolaczenieBazy.TestujPolaczenie(ustawienia));
                PokazKomunikat("Połączenie i test wymaganych tabel oraz kolumn zakończone pomyślnie. "
                    + "Test nie zmienia ustawień. Aby zastosować parametry, zapisz je i uruchom program ponownie.",
                    Brushes.DarkGreen);
            }
            catch (Exception ex)
            {
                // Wyświetlamy rzeczywisty błąd, nie zmieniając konfiguracji.
                PokazKomunikat("Nie udało się połączyć z wymaganą bazą.\n" + ex.Message,
                    Brushes.Firebrick);
            }
            finally
            {
                UstawStanOperacji(false);
            }
        }

        // Zapis wykonuje ponownie test połączenia, a dopiero później zapisuje JSON.
        private async void PrzyciskZapisz_Click(object sender, RoutedEventArgs e)
        {
            if (trwaOperacja)
                return;

            UstawieniaPolaczenia ustawienia = PobierzUstawieniaZFormularza();
            UstawStanOperacji(true);
            PokazKomunikat("Trwa sprawdzanie i zapis ustawień...", Brushes.SlateGray);
            try
            {
                await Task.Run(() => PolaczenieBazy.ZapiszUstawienia(ustawienia));
                zapisanoWTejSesji = true;
                PoleSerwer.Text = ustawienia.Serwer;
                PoleBazaDanych.Text = ustawienia.BazaDanych;
                PokazKomunikat("Ustawienia zapisano pomyślnie. Zamknij i ponownie uruchom program, "
                    + "aby rozpocząć pracę z nową konfiguracją.", Brushes.DarkGreen);
            }
            catch (Exception ex)
            {
                PokazKomunikat("Nie udało się zapisać ustawień.\n" + ex.Message,
                    Brushes.Firebrick);
            }
            finally
            {
                UstawStanOperacji(false);
            }
        }
    }
}

using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using MojaFirma2026.Dane;
using MojaFirma2026.Modele;

namespace MojaFirma2026.Widoki
{
    // Okno dialogowe służące do zakończenia aktywnego przydziału sprzętu.
    public partial class OknoZwrotuSprzetu : Window
    {
        // Korzystamy z klasy dostępu do danych przygotowanej w kroku 91.
        private readonly PrzydzialySprzetuBaza przydzialyBaza =
            new PrzydzialySprzetuBaza();

        // Zapamiętujemy oba identyfikatory tworzące klucz główny przydziału
        // oraz datę wydania potrzebną do walidacji formularza.
        private readonly int idPracownika;
        private readonly int idSprzetu;
        private readonly DateTime dataWydania;
        private bool blednaData;

        // Konstruktor otrzymuje przydział zaznaczony w tabeli.
        public OknoZwrotuSprzetu(PrzydzialSprzetuSzczegoly przydzial)
        {
            if (przydzial == null)
            {
                throw new ArgumentNullException(nameof(przydzial));
            }

            InitializeComponent();

            // Odczytujemy dane wybranego przydziału.
            idPracownika = przydzial.IdPracownika;
            idSprzetu = przydzial.IdSprzetu;
            dataWydania = przydzial.DataOd.Date;

            // Wyświetlamy dane informacyjnie, bez możliwości ich edycji.
            DanePracownika.Text = przydzial.PelnaNazwaPracownika +
                " (ID: " + idPracownika + ")";
            DaneSprzetu.Text = przydzial.NazwaSprzetu +
                " (ID: " + idSprzetu + ")";
            DaneNumerSeryjny.Text = przydzial.NumerSeryjny;
            DaneDataOd.Text = dataWydania.ToString("dd.MM.yyyy");

            // Dodatkowe zabezpieczenie: nie kończymy zakończonych przydziałów.
            if (przydzial.DataDo.HasValue || dataWydania > DateTime.Today ||
                idPracownika <= 0 || idSprzetu <= 0)
            {
                PoleDataDo.IsEnabled = false;
                PrzyciskZapisz.IsEnabled = false;
                KomunikatFormularza.Text =
                    "Nie można zwrócić sprzętu z tego przydziału. Odśwież dane.";
                return;
            }

            // Ograniczamy zakres dat w kalendarzu. Domyślnie zwracamy sprzęt dzisiaj.
            PoleDataDo.DisplayDateStart = dataWydania;
            PoleDataDo.DisplayDateEnd = DateTime.Today;
            PoleDataDo.SelectedDate = DateTime.Today;
        }

        // Po otwarciu okna ustawiamy fokus na polu daty.
        private void OknoZwrotuSprzetu_Loaded(object sender, RoutedEventArgs e)
        {
            if (PoleDataDo.IsEnabled)
            {
                PoleDataDo.Focus();
            }
        }

        // Obsługujemy błędną datę wpisaną ręcznie w kontrolce DatePicker.
        private void DataDo_Blad(object sender, DatePickerDateValidationErrorEventArgs e)
        {
            e.ThrowException = false;
            blednaData = true;
            KomunikatFormularza.Text = "Podaj prawidłową datę zwrotu.";
        }

        // Walidacja formularza i zapis daty zwrotu w bazie danych.
        private void PrzyciskZapisz_Click(object sender, RoutedEventArgs e)
        {
            KomunikatFormularza.Text = "";

            // DatePicker może przywrócić poprzednią datę po błędzie wpisywania.
            // W takim przypadku wymagamy ponownego sprawdzenia i zatwierdzenia.
            if (blednaData)
            {
                blednaData = false;
                KomunikatFormularza.Text =
                    "Sprawdź widoczną datę zwrotu i ponownie zatwierdź.";
                PoleDataDo.Focus();
                return;
            }

            // Sprawdzamy tekst pola, a nie tylko wcześniej wybraną datę.
            if (!DateTime.TryParse(PoleDataDo.Text, new CultureInfo("pl-PL"),
                    DateTimeStyles.None, out DateTime dataZwrotu) ||
                dataZwrotu.Date < dataWydania || dataZwrotu.Date > DateTime.Today)
            {
                KomunikatFormularza.Text =
                    "Data zwrotu musi mieścić się między datą wydania a dzisiejszą datą.";
                PoleDataDo.Focus();
                return;
            }

            try
            {
                // Metoda wykonuje UPDATE tylko dla aktywnego przydziału.
                // Nie usuwamy rekordu ani nie zmieniamy jego identyfikatorów.
                // Warunki w SQL chronią także przed zapisem nieaktualnych danych.
                przydzialyBaza.ZwrocSprzet(idPracownika, idSprzetu, dataZwrotu.Date);
            }
            catch (Exception ex)
            {
                // Błąd pozostawia okno otwarte i pozwala poprawić dane.
                KomunikatFormularza.Text = "Nie udało się zwrócić sprzętu.\n" + ex.Message;
                return;
            }

            MessageBox.Show(this, "Sprzęt został pomyślnie zwrócony.",
                "Zwrot sprzętu", MessageBoxButton.OK, MessageBoxImage.Information);

            // Widok przydziałów otrzyma informację o udanym zapisie.
            DialogResult = true;
        }

        // Zamykamy okno bez zapisywania zmian.
        private void PrzyciskAnuluj_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}

using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using MojaFirma2026.Dane;
using MojaFirma2026.Modele;

namespace MojaFirma2026.Widoki
{
    // Okno dialogowe służące do poprawiania dat przydziału sprzętu.
    public partial class OknoEdycjiPrzydzialu : Window
    {
        // Korzystamy z metody EdytujPrzydzial przygotowanej w kroku 94.
        private readonly PrzydzialySprzetuBaza przydzialyBaza =
            new PrzydzialySprzetuBaza();

        // Oba identyfikatory tworzą klucz główny. Nie zmieniamy ich podczas edycji.
        private readonly int idPracownika;
        private readonly int idSprzetu;

        // Zapamiętujemy, czy przydział był zakończony przy otwieraniu okna.
        private readonly bool zakonczony;
        private bool blednaData;

        // Konstruktor otrzymuje przydział zaznaczony w tabeli.
        public OknoEdycjiPrzydzialu(PrzydzialSprzetuSzczegoly przydzial)
        {
            if (przydzial == null)
            {
                throw new ArgumentNullException(nameof(przydzial));
            }

            InitializeComponent();

            idPracownika = przydzial.IdPracownika;
            idSprzetu = przydzial.IdSprzetu;
            zakonczony = przydzial.DataDo.HasValue;

            // Dane informacyjne są tylko do odczytu.
            DanePracownika.Text = przydzial.PelnaNazwaPracownika +
                " (ID: " + idPracownika + ")";
            DaneSprzetu.Text = przydzial.NazwaSprzetu +
                " (ID: " + idSprzetu + ")";
            DaneNumerSeryjny.Text = przydzial.NumerSeryjny;
            DaneStatusu.Text = zakonczony ? "Zakończony" : "Aktywny";

            // Wczytujemy dotychczasowe daty przydziału.
            // Nie dopuszczamy wybierania przyszłych dat z kalendarza.
            PoleDataOd.SelectedDate = przydzial.DataOd.Date;
            PoleDataOd.DisplayDateEnd = DateTime.Today;
            PoleDataDo.SelectedDate = przydzial.DataDo?.Date;
            PoleDataDo.DisplayDateEnd = DateTime.Today;

            // Aktywnego przydziału nie kończymy w formularzu edycji.
            PoleDataDo.IsEnabled = zakonczony;
            InformacjaEdycji.Text = zakonczony
                ? "Możesz poprawić obie daty. Przydział pozostanie zakończony."
                : "Możesz poprawić datę wydania. Aby zakończyć przydział, użyj przycisku „Zwróć sprzęt”.";

            if (idPracownika <= 0 || idSprzetu <= 0)
            {
                PoleDataOd.IsEnabled = false;
                PoleDataDo.IsEnabled = false;
                PrzyciskZapisz.IsEnabled = false;
                KomunikatFormularza.Text = "Nieprawidłowy przydział. Odśwież dane.";
            }
        }

        // Po otwarciu okna ustawiamy fokus na pierwszym polu edycji.
        private void OknoEdycjiPrzydzialu_Loaded(object sender, RoutedEventArgs e)
        {
            if (PoleDataOd.IsEnabled)
            {
                PoleDataOd.Focus();
            }
        }

        // Obsługa niepoprawnej daty wpisanej ręcznie w kontrolce DatePicker.
        private void Data_Blad(object sender, DatePickerDateValidationErrorEventArgs e)
        {
            e.ThrowException = false;
            blednaData = true;
            KomunikatFormularza.Text = "Podaj prawidłową datę.";
        }

        // Walidujemy dane formularza i zapisujemy poprawione daty w bazie.
        private void PrzyciskZapisz_Click(object sender, RoutedEventArgs e)
        {
            KomunikatFormularza.Text = "";

            // DatePicker może przywrócić poprzednią wartość po błędzie wpisywania.
            // Nie zapisujemy jej bez ponownego sprawdzenia przez użytkownika.
            if (blednaData)
            {
                blednaData = false;
                KomunikatFormularza.Text = "Sprawdź widoczne daty i ponownie zatwierdź.";
                return;
            }

            CultureInfo kultura = new CultureInfo("pl-PL");

            // Data wydania jest obowiązkowa dla każdego przydziału.
            if (!DateTime.TryParse(PoleDataOd.Text, kultura,
                    DateTimeStyles.None, out DateTime dataOd) ||
                dataOd.Date == default(DateTime) || dataOd.Date > DateTime.Today)
            {
                KomunikatFormularza.Text = "Podaj prawidłową datę wydania, nie późniejszą niż dzisiaj.";
                PoleDataOd.Focus();
                return;
            }

            // Dla aktywnego przydziału zachowujemy NULL w kolumnie DataDo.
            DateTime? dataDo = null;

            if (zakonczony)
            {
                // Zakończony przydział musi nadal posiadać prawidłową datę zwrotu.
                if (!DateTime.TryParse(PoleDataDo.Text, kultura,
                        DateTimeStyles.None, out DateTime dataZwrotu) ||
                    dataZwrotu.Date < dataOd.Date || dataZwrotu.Date > DateTime.Today)
                {
                    KomunikatFormularza.Text = "Data zwrotu musi mieścić się między datą wydania a dzisiejszą datą.";
                    PoleDataDo.Focus();
                    return;
                }

                dataDo = dataZwrotu.Date;
            }

            try
            {
                // Tworzymy obiekt z tym samym kluczem głównym i poprawionymi datami.
                // Nie modyfikujemy bezpośrednio obiektu zaznaczonego w tabeli.
                PrzydzialSprzetu przydzial = new PrzydzialSprzetu();
                przydzial.IdPracownika = idPracownika;
                przydzial.IdSprzetu = idSprzetu;
                przydzial.DataOd = dataOd.Date;
                przydzial.DataDo = dataDo;

                // Klasa dostępu do danych sprawdza status oraz kolizje okresów
                // i wykonuje UPDATE w transakcji SQL.
                przydzialyBaza.EdytujPrzydzial(przydzial);
            }
            catch (Exception ex)
            {
                // Błąd pozostawia okno otwarte, aby można było poprawić dane.
                KomunikatFormularza.Text = "Nie udało się zapisać zmian.\n" + ex.Message;
                return;
            }

            MessageBox.Show(this, "Daty przydziału zostały pomyślnie zapisane.",
                "Edycja przydziału", MessageBoxButton.OK, MessageBoxImage.Information);

            // Informujemy widok przydziałów, że powinien odświeżyć tabelę.
            DialogResult = true;
        }

        // Zamykamy okno bez zapisywania zmian.
        private void PrzyciskAnuluj_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}

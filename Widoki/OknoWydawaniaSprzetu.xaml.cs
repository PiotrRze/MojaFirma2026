using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using MojaFirma2026.Dane;
using MojaFirma2026.Modele;

namespace MojaFirma2026.Widoki
{
    // Okno dialogowe służące do wydawania sprzętu pracownikom.
    // Dziedziczy po klasie Window z biblioteki WPF.
    public partial class OknoWydawaniaSprzetu : Window
    {
        // Korzystamy z istniejących klas dostępu do danych.
        // Nie powielamy zapytań SQL w kodzie formularza.
        private readonly PracownicyBaza pracownicyBaza = new PracownicyBaza();
        private readonly SprzetBaza sprzetBaza = new SprzetBaza();
        private readonly PrzydzialySprzetuBaza przydzialyBaza =
            new PrzydzialySprzetuBaza();

        // Pełna lista pracowników pobrana raz przy otwarciu okna.
        // Filtrowanie zmienia tylko listę widoczną w formularzu.
        private List<PracownikSzczegoly> wszyscyPracownicy = new List<PracownikSzczegoly>();
        private bool listyWczytane;

        // Zapamiętujemy błąd ręcznego wpisania daty.
        private bool blednaData;

        // Konstruktor okna wydawania sprzętu.
        public OknoWydawaniaSprzetu()
        {
            // Wczytujemy kontrolki z pliku XAML.
            InitializeComponent();

            // Dodatkowe pole wyszukiwania nie może wypchnąć przycisków poza ekran.
            MaxHeight = SystemParameters.WorkArea.Height;

            // Domyślnie proponujemy aktualną datę wydania.
            // Użytkownik może wybrać wcześniejszą datę.
            PoleDataOd.DisplayDateEnd = DateTime.Today;
            PoleDataOd.SelectedDate = DateTime.Today;

            // Za każdym otwarciem formularza pobieramy aktualne listy.
            WczytajListy();
        }

        // =============================================
        // POBIERANIE PRACOWNIKÓW I DOSTĘPNEGO SPRZĘTU
        // =============================================

        private void WczytajListy()
        {
            // Do czasu poprawnego odczytu blokujemy możliwość wydania.
            listyWczytane = false;
            wszyscyPracownicy.Clear();
            PrzyciskZapisz.IsEnabled = false;
            KomunikatFormularza.Text = "";
            InformacjaSprzetu.Text = "";
            ListaPracownikow.ItemsSource = null;
            ListaSprzetu.ItemsSource = null;

            try
            {
                // Pobieramy pracowników i sortujemy według nazwiska,
                // imienia oraz identyfikatora (gdy nazwiska się powtarzają).
                StringComparer polskiAlfabet = StringComparer.Create(
                    CultureInfo.GetCultureInfo("pl-PL"), true);
                wszyscyPracownicy = pracownicyBaza
                    .PobierzPracownikow()
                    .OrderBy(p => p.Nazwisko, polskiAlfabet)
                    .ThenBy(p => p.Imie, polskiAlfabet)
                    .ThenBy(p => p.IdPracownika)
                    .ToList();

                // Pobieramy sprzęt za pomocą istniejącej metody.
                // Status Dostępny oznacza brak aktywnego przydziału.
                List<SprzetSzczegoly> dostepnySprzet = new List<SprzetSzczegoly>();
                foreach (SprzetSzczegoly sprzet in sprzetBaza.PobierzSprzet())
                {
                    if (sprzet.StatusSprzetu == "Dostępny")
                    {
                        dostepnySprzet.Add(sprzet);
                    }
                }

                // Przekazujemy obiekty do kontrolek ComboBox.
                listyWczytane = true;
                FiltrujPracownikow();
                ListaSprzetu.ItemsSource = dostepnySprzet;
                InformacjaSprzetu.Text = "Liczba dostępnych urządzeń: " + dostepnySprzet.Count;

                // Nie wybieramy urządzenia ani pracownika automatycznie.
                // Użytkownik musi świadomie wskazać obie pozycje.
                ListaPracownikow.SelectedIndex = -1;
                ListaSprzetu.SelectedIndex = -1;

                if (wszyscyPracownicy.Count == 0)
                {
                    KomunikatFormularza.Text = "Brak pracowników w bazie danych.";
                }
                else if (dostepnySprzet.Count == 0)
                {
                    KomunikatFormularza.Text =
                        "Brak dostępnych urządzeń. Dodaj nowe urządzenie w module Sprzęt.";
                }
                else
                {
                    PrzyciskZapisz.IsEnabled = true;
                }
            }
            catch (Exception ex)
            {
                // W razie błędu nie pozwalamy zapisać niekompletnych danych.
                listyWczytane = false;
                PrzyciskZapisz.IsEnabled = false;
                KomunikatFormularza.Text = "Nie udało się pobrać danych.\n" + ex.Message;
            }
        }

        // =============================================
        // WYSZUKIWANIE PRACOWNIKÓW
        // =============================================

        // Zdarzenie wykonuje się po każdej zmianie tekstu.
        private void PoleSzukajPracownika_TextChanged(object sender, TextChangedEventArgs e)
        {
            // WPF może wywołać zdarzenie podczas tworzenia kontrolek.
            // Czekamy więc na poprawne pobranie danych.
            if (!listyWczytane)
            {
                return;
            }

            FiltrujPracownikow();
        }

        private void FiltrujPracownikow()
        {
            string szukanaFraza = PoleSzukajPracownika.Text.Trim();
            CompareInfo porownanie = CultureInfo.GetCultureInfo("pl-PL").CompareInfo;
            PracownikSzczegoly? wybrany = ListaPracownikow.SelectedItem as PracownikSzczegoly;
            List<PracownikSzczegoly> wyniki = new List<PracownikSzczegoly>();

            // Zachowujemy kolejność alfabetyczną pełnej listy.
            foreach (PracownikSzczegoly pracownik in wszyscyPracownicy)
            {
                string imieNazwisko = pracownik.Imie + " " + pracownik.Nazwisko;
                string nazwiskoImie = pracownik.Nazwisko + " " + pracownik.Imie;

                // ID porównujemy dokładnie, a nazwę wyszukujemy fragmentami.
                // Nie rozróżniamy wielkich i małych liter.
                if (szukanaFraza.Length == 0 ||
                    pracownik.IdPracownika.ToString() == szukanaFraza ||
                    porownanie.IndexOf(imieNazwisko, szukanaFraza, CompareOptions.IgnoreCase) >= 0 ||
                    porownanie.IndexOf(nazwiskoImie, szukanaFraza, CompareOptions.IgnoreCase) >= 0)
                {
                    wyniki.Add(pracownik);
                }
            }

            ListaPracownikow.ItemsSource = wyniki;

            // Zachowujemy świadomie wybraną osobę tylko wtedy, gdy nadal pasuje.
            // Nie wybieramy automatycznie pierwszego wyniku.
            ListaPracownikow.SelectedItem = wybrany != null && wyniki.Contains(wybrany)
                ? wybrany : null;
            InformacjaPracownikow.Text = "Wyświetlono: " + wyniki.Count +
                " z " + wszyscyPracownicy.Count + " pracowników.";
        }

        // Po otwarciu okna można od razu rozpocząć wpisywanie nazwiska.
        private void OknoWydawaniaSprzetu_Loaded(object sender, RoutedEventArgs e)
        {
            PoleSzukajPracownika.Focus();
        }

        // Obsługa niepoprawnej daty w kontrolce DatePicker.
        private void DataOd_Blad(object sender, DatePickerDateValidationErrorEventArgs e)
        {
            // Nie dopuszczamy do przerwania działania aplikacji przez wyjątek.
            e.ThrowException = false;
            blednaData = true;
            KomunikatFormularza.Text = "Podaj prawidłową datę wydania.";
        }

        // =============================================
        // WALIDACJA I ZAPIS PRZYDZIAŁU
        // =============================================

        private void PrzyciskZapisz_Click(object sender, RoutedEventArgs e)
        {
            KomunikatFormularza.Text = "";

            // DatePicker może przywrócić poprzednią wartość po błędzie.
            // W takim przypadku wymagamy ponownego sprawdzenia daty.
            if (blednaData)
            {
                blednaData = false;
                KomunikatFormularza.Text = "Sprawdź widoczną datę wydania i ponownie zatwierdź.";
                PoleDataOd.Focus();
                return;
            }

            // SelectedItem zwraca cały obiekt, a nie tylko jego nazwę.
            // Sprawdzamy jego typ i odczytujemy identyfikator.
            if (!(ListaPracownikow.SelectedItem is PracownikSzczegoly pracownik))
            {
                KomunikatFormularza.Text = "Wybierz pracownika.";
                ListaPracownikow.Focus();
                return;
            }

            if (!(ListaSprzetu.SelectedItem is SprzetSzczegoly sprzet))
            {
                KomunikatFormularza.Text = "Wybierz dostępne urządzenie.";
                ListaSprzetu.Focus();
                return;
            }

            // Sprawdzamy również tekst daty, aby nie zapisać poprzedniej
            // wartości, gdy użytkownik wpisał nową datę ręcznie.
            if (!DateTime.TryParse(PoleDataOd.Text, new CultureInfo("pl-PL"),
                    DateTimeStyles.None, out DateTime dataWydania) ||
                dataWydania.Date > DateTime.Today)
            {
                KomunikatFormularza.Text = "Podaj datę wydania nie późniejszą niż dzisiaj.";
                PoleDataOd.Focus();
                return;
            }

            try
            {
                // Tworzymy nowy obiekt przydziału zgodny z tabelą SQL.
                PrzydzialSprzetu przydzial = new PrzydzialSprzetu();
                przydzial.IdPracownika = pracownik.IdPracownika;
                przydzial.IdSprzetu = sprzet.IdSprzetu;
                przydzial.DataOd = dataWydania.Date;
                przydzial.DataDo = null;

                // Metoda z kroku 88 jeszcze raz sprawdzi dostępność,
                // złożony klucz główny oraz daty w transakcji SQL.
                // Lista w oknie może być nieaktualna, gdy pracuje inny użytkownik.
                przydzialyBaza.WydajSprzet(przydzial);
            }
            catch (Exception ex)
            {
                // Przy błędzie formularz pozostaje otwarty.
                // W bazie nie powinien powstać niezatwierdzony przydział.
                KomunikatFormularza.Text = "Nie udało się wydać sprzętu.\n" + ex.Message;
                return;
            }

            MessageBox.Show(this, "Sprzęt został pomyślnie wydany pracownikowi.",
                "Wydawanie sprzętu", MessageBoxButton.OK, MessageBoxImage.Information);

            // True informuje widok przydziałów o udanym zapisie.
            // Po zamknięciu okna widok będzie mógł odświeżyć tabelę.
            DialogResult = true;
        }

        // Anulowanie nie wykonuje żadnej operacji zapisu.
        private void PrzyciskAnuluj_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}

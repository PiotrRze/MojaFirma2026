using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Data;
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

        // Pełna lista pozostaje w pamięci, niezależnie od filtrów.
        private List<PracownikSzczegoly> listaPracownikow = new();

        // Widok kolekcji pozwala filtrować i sortować bez zmiany danych w SQL.
        private ListCollectionView? widokPracownikow;

        // Podczas wczytywania list nie reagujemy na zdarzenia ComboBox i TextBox.
        private bool czyWczytywanie = true;

        // Porównania tekstu wykonujemy zgodnie z polskimi regułami językowymi.
        private readonly CultureInfo kultura = CultureInfo.GetCultureInfo("pl-PL");

        // Konstruktor widoku pracowników.
        // Jest wykonywany podczas tworzenia widoku.
        public WidokPracownikow()
        {
            // Wczytujemy elementy graficzne z pliku XAML.
            InitializeComponent();
            czyWczytywanie = false;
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
            // Zapamiętujemy wybrane filtry, aby odświeżanie ich nie usuwało.
            string? dzial = FiltrDzialu.SelectedIndex > 0
                ? FiltrDzialu.SelectedItem as string : null;
            string? stanowisko = FiltrStanowiska.SelectedIndex > 0
                ? FiltrStanowiska.SelectedItem as string : null;

            czyWczytywanie = true;
            try
            {
                // Pobieramy aktualne rekordy z SQL Server.
                listaPracownikow = pracownicyBaza.PobierzPracownikow();

                // Tworzymy listy filtrów na podstawie pobranych rekordów.
                // Distinct usuwa powtórzenia, OrderBy porządkuje nazwy.
                var dzialy = listaPracownikow.Select(p => p.NazwaDzialu)
                    .Distinct().OrderBy(n => n, StringComparer.Create(kultura, true)).ToList();
                var stanowiska = listaPracownikow.Select(p => p.NazwaStanowiska)
                    .Distinct().OrderBy(n => n, StringComparer.Create(kultura, true)).ToList();

                UzupelnijFiltr(FiltrDzialu, dzialy, "Wszystkie działy", dzial);
                UzupelnijFiltr(FiltrStanowiska, stanowiska, "Wszystkie stanowiska", stanowisko);

                // Tworzymy widok danych. Filtr nie usuwa żadnego rekordu z listy.
                widokPracownikow = new ListCollectionView(listaPracownikow);
                widokPracownikow.Culture = kultura;
                widokPracownikow.Filter = CzyPasujeDoFiltrow;
                TabelaPracownikow.ItemsSource = null;
                TabelaPracownikow.ItemsSource = widokPracownikow;

                InformacjaPracownikow.Foreground =
                    new SolidColorBrush(Color.FromRgb(100, 116, 139));
                AktualizujLicznik();
            }
            catch (Exception ex)
            {
                // Przy błędzie nie pozostawiamy nieaktualnych danych w tabeli.
                listaPracownikow = new List<PracownikSzczegoly>();
                widokPracownikow = null;
                TabelaPracownikow.ItemsSource = null;
                FiltrDzialu.ItemsSource = null;
                FiltrStanowiska.ItemsSource = null;
                InformacjaPracownikow.Text = "Nie udało się pobrać pracowników.";
                InformacjaPracownikow.Foreground = Brushes.IndianRed;

                MessageBox.Show(
                    "Wystąpił błąd podczas pobierania pracowników.\n\n" + ex.Message,
                    "Błąd pobierania danych", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            finally
            {
                // Także po błędzie odblokowujemy obsługę zdarzeń.
                czyWczytywanie = false;
            }
        }

        // =============================================
        // WYSZUKIWANIE I FILTROWANIE PRACOWNIKÓW
        // =============================================

        // Uzupełniamy rozwijaną listę i przywracamy poprzedni wybór,
        // jeżeli nadal występuje w aktualnych danych.
        private void UzupelnijFiltr(ComboBox filtr, List<string> nazwy,
            string pozycjaWszystkie, string? poprzedniWybor)
        {
            nazwy.Insert(0, pozycjaWszystkie);
            filtr.ItemsSource = nazwy;
            int indeks = poprzedniWybor == null ? -1 : nazwy.IndexOf(poprzedniWybor, 1);
            filtr.SelectedIndex = indeks >= 1 ? indeks : 0;
        }

        // Zwracamy true, jeżeli pracownik spełnia wszystkie wybrane warunki.
        // Metoda jest wywoływana dla każdego obiektu przez widok kolekcji.
        private bool CzyPasujeDoFiltrow(object element)
        {
            if (!(element is PracownikSzczegoly pracownik))
                return false;

            // Dział i stanowisko są niezależnymi filtrami połączonymi przez AND.
            if (FiltrDzialu.SelectedIndex > 0 &&
                pracownik.NazwaDzialu != (FiltrDzialu.SelectedItem as string))
                return false;

            if (FiltrStanowiska.SelectedIndex > 0 &&
                pracownik.NazwaStanowiska != (FiltrStanowiska.SelectedItem as string))
                return false;

            string tekst = PoleSzukaj.Text.Trim();
            if (tekst.Length == 0)
                return true;

            // Jeżeli wpisano liczbę, wyszukujemy dokładny identyfikator.
            if (int.TryParse(tekst, out int id))
                return pracownik.IdPracownika == id;

            // W pozostałych przypadkach szukamy fragmentu tekstu.
            // Uwzględniamy także pełne imię i nazwisko w obu kolejnościach.
            return ZawieraTekst(pracownik.Imie, tekst) ||
                   ZawieraTekst(pracownik.Nazwisko, tekst) ||
                   ZawieraTekst(pracownik.Imie + " " + pracownik.Nazwisko, tekst) ||
                   ZawieraTekst(pracownik.Nazwisko + " " + pracownik.Imie, tekst) ||
                   ZawieraTekst(pracownik.Miasto, tekst);
        }

        // Porównujemy tekst bez rozróżniania wielkich i małych liter.
        // Wartość null (np. brak miasta) nie pasuje do niepustej frazy.
        private bool ZawieraTekst(string? wartosc, string tekst)
        {
            return wartosc != null && kultura.CompareInfo.IndexOf(
                wartosc, tekst, CompareOptions.IgnoreCase) >= 0;
        }

        // Odświeżenie widoku kolekcji nie wymaga kolejnego zapytania SQL.
        private void ZastosujFiltry()
        {
            if (czyWczytywanie || widokPracownikow == null)
                return;

            // Usuwamy zaznaczenie, aby nie edytować ukrytego pracownika.
            TabelaPracownikow.SelectedItem = null;
            widokPracownikow.Refresh();
            AktualizujLicznik();
        }

        // Pokazujemy liczbę pasujących oraz wszystkich pobranych pracowników.
        private void AktualizujLicznik()
        {
            if (widokPracownikow == null)
                return;

            InformacjaPracownikow.Text = $"Wyświetlono: {widokPracownikow.Count} z {listaPracownikow.Count} pracowników";
        }

        // Zdarzenie jest wywoływane przy każdej zmianie tekstu.
        private void PoleSzukaj_TextChanged(object sender, TextChangedEventArgs e)
        {
            ZastosujFiltry();
        }

        // Wybór działu lub stanowiska od razu aktualizuje tabelę.
        private void Filtr_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ZastosujFiltry();
        }

        // Czyścimy wszystkie pola jednocześnie, a potem odświeżamy widok raz.
        private void PrzyciskWyczyscFiltry_Click(object sender, RoutedEventArgs e)
        {
            czyWczytywanie = true;
            try
            {
                PoleSzukaj.Clear();
                FiltrDzialu.SelectedIndex = FiltrDzialu.Items.Count > 0 ? 0 : -1;
                FiltrStanowiska.SelectedIndex = FiltrStanowiska.Items.Count > 0 ? 0 : -1;
            }
            finally
            {
                czyWczytywanie = false;
            }
            ZastosujFiltry();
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

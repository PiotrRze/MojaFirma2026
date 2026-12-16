using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.IO;
using System.Text;
using Microsoft.Win32;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using MojaFirma2026.Dane;

namespace MojaFirma2026.Widoki
{
    // Widok odpowiada za wybór raportu i prezentację wyników.
    // Wszystkie zapytania SQL pozostają w klasie RaportyBaza.
    public partial class WidokRaportow : UserControl
    {
        private readonly RaportyBaza raportyBaza = new RaportyBaza();
        private readonly CultureInfo kultura = CultureInfo.GetCultureInfo("pl-PL");

        // Zachowujemy wynik w pamięci. Przyda się później do eksportu i drukowania.
        private DataTable? aktualnyRaport;
        private bool czyInicjalizacja = true;

        // Słownik zamienia techniczne nazwy kolumn SQL na czytelne nagłówki.
        private readonly Dictionary<string, string> naglowki = new Dictionary<string, string>
        {
            { "IdDzialu", "ID działu" },
            { "NazwaDzialu", "Dział" },
            { "IdStanowiska", "ID stanowiska" },
            { "NazwaStanowiska", "Stanowisko" },
            { "LiczbaPracownikow", "Liczba pracowników" },
            { "UdzialProcentowy", "Udział (%)" },
            { "LiczbaZnanychPensji", "Liczba znanych pensji" },
            { "SumaWynagrodzen", "Suma wynagrodzeń (zł)" },
            { "SrednieWynagrodzenie", "Średnie wynagrodzenie (zł)" },
            { "MinimalneWynagrodzenie", "Min. wynagrodzenie (zł)" },
            { "MaksymalneWynagrodzenie", "Maks. wynagrodzenie (zł)" },
            { "Typ", "Typ urządzenia" },
            { "LiczbaUrzadzen", "Liczba urządzeń" },
            { "LiczbaZnanychWartosci", "Liczba znanych wartości" },
            { "LacznaWartosc", "Łączna wartość (zł)" },
            { "SredniaWartosc", "Średnia wartość (zł)" },
            { "MinimalnaWartosc", "Min. wartość (zł)" },
            { "MaksymalnaWartosc", "Maks. wartość (zł)" },
            { "IdPracownika", "ID pracownika" },
            { "Imie", "Imię" },
            { "Nazwisko", "Nazwisko" },
            { "IdSprzetu", "ID sprzętu" },
            { "NazwaSprzetu", "Urządzenie" },
            { "NumerSeryjny", "Numer seryjny" },
            { "Wartosc", "Wartość (zł)" },
            { "DataOd", "Data wydania" },
            { "DataDo", "Data zwrotu" },
            { "StatusPrzydzialu", "Status" },
            { "LiczbaDniUzytkowania", "Dni użytkowania" },
            { "Pensja", "Pensja (zł)" },
            { "SredniaFirmy", "Średnia firmy (zł)" },
            { "RoznicaOdSredniej", "Różnica od średniej (zł)" }
        };

        // Konstruktor nie otwiera połączenia z bazą. Raport powstaje dopiero
        // po wejściu do modułu lub kliknięciu przycisku Generuj raport.
        public WidokRaportow()
        {
            InitializeComponent();
            ListaRaportow.SelectedIndex = 0;
            LiczbaRaportow.Text = ListaRaportow.Items.Count.ToString(kultura);
            czyInicjalizacja = false;
        }

        // Metoda publiczna będzie wywoływana z głównego okna aplikacji.
        public void WczytajRaporty()
        {
            GenerujRaport();
        }

        // Po zmianie rodzaju raportu usuwamy poprzednie wyniki, aby nie
        // pomylić ich z nowym zestawieniem. Parametr dotyczy tylko raportu 10.
        private void ListaRaportow_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (czyInicjalizacja) return;

            PanelMinimum.Visibility = ListaRaportow.SelectedIndex == 9
                ? Visibility.Visible : Visibility.Collapsed;
            WyczyscWynik();
            InformacjaRaportu.Text = "Kliknij Generuj raport, aby pobrać wyniki.";
        }

        // Zmieniony parametr oznacza, że poprzednie wyniki są nieaktualne.
        private void PoleMinimum_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (czyInicjalizacja || ListaRaportow.SelectedIndex != 9) return;
            WyczyscWynik();
            InformacjaRaportu.Text = "Zmieniono parametr. Wygeneruj raport ponownie.";
        }

        private void PrzyciskGeneruj_Click(object sender, RoutedEventArgs e)
        {
            GenerujRaport();
        }

        // Jedna metoda obsługuje dziesięć różnych raportów.
        private void GenerujRaport()
        {
            WyczyscWynik();
            int indeks = ListaRaportow.SelectedIndex;
            int minimum = 0;

            // Walidujemy parametr przed otwarciem połączenia z SQL Server.
            if (indeks < 0)
            {
                PokazBlad("Wybierz rodzaj raportu.");
                return;
            }
            if (indeks == 9 && (!int.TryParse(PoleMinimum.Text.Trim(), out minimum) || minimum < 0))
            {
                PokazBlad("Podaj nieujemną, całkowitą liczbę pracowników.");
                return;
            }

            try
            {
                // Każda metoda warstwy danych zwraca obiekt DataTable.
                DataTable tabela;
                switch (indeks)
                {
                    case 0: tabela = raportyBaza.PobierzZatrudnienieWedlugDzialow(); break;
                    case 1: tabela = raportyBaza.PobierzZatrudnienieWedlugStanowisk(); break;
                    case 2: tabela = raportyBaza.PobierzWynagrodzeniaWedlugDzialow(); break;
                    case 3: tabela = raportyBaza.PobierzWynagrodzeniaWedlugStanowisk(); break;
                    case 4: tabela = raportyBaza.PobierzWartoscSprzetuWedlugTypow(); break;
                    case 5: tabela = raportyBaza.PobierzAktualnePrzydzialy(); break;
                    case 6: tabela = raportyBaza.PobierzHistoriePrzydzialow(); break;
                    case 7: tabela = raportyBaza.PobierzPracownikowBezSprzetu(); break;
                    case 8: tabela = raportyBaza.PobierzWynagrodzeniaPowyzejSredniej(); break;
                    case 9: tabela = raportyBaza.PobierzDzialyWedlugLiczbyPracownikow(minimum); break;
                    default: throw new InvalidOperationException("Nieznany rodzaj raportu.");
                }

                // DataView pozwala wyświetlać i sortować kolumny różnych typów.
                aktualnyRaport = tabela;
                aktualnyRaport.Locale = kultura;
                TabelaRaportu.ItemsSource = aktualnyRaport.DefaultView;

                ComboBoxItem? wybrany = ListaRaportow.SelectedItem as ComboBoxItem;
                TytulRaportu.Text = wybrany?.Content?.ToString() ?? "Wyniki raportu";
                UtworzWykres(tabela, indeks);
                LiczbaWynikow.Text = tabela.Rows.Count.ToString(kultura);
                PrzyciskEksportujCsv.IsEnabled = tabela.Rows.Count > 0;
                DataWygenerowania.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm", kultura);
                InformacjaRaportu.Foreground = new SolidColorBrush(Color.FromRgb(100, 116, 139));
                InformacjaRaportu.Text = tabela.Rows.Count == 0
                    ? "Brak rekordów spełniających warunki raportu."
                    : "Liczba pozycji raportu: " + tabela.Rows.Count;
            }
            catch (Exception ex)
            {
                // W razie błędu nie zostawiamy nieaktualnych wyników na ekranie.
                WyczyscWynik();
                PokazBlad("Nie udało się wygenerować raportu: " + ex.Message);
            }
        }

        // Zmieniamy nagłówki oraz sposób wyświetlania danych, ale zachowujemy
        // oryginalne typy i nazwy kolumn w DataTable (ważne przy sortowaniu).
        private void TabelaRaportu_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            if (naglowki.TryGetValue(e.PropertyName, out string? naglowek))
                e.Column.Header = naglowek;

            if (e.Column is DataGridTextColumn kolumna)
            {
                Binding binding = new Binding(e.PropertyName)
                {
                    Mode = BindingMode.OneWay,
                    ConverterCulture = kultura,
                    TargetNullValue = "—",
                    FallbackValue = "—"
                };
                if (e.PropertyType == typeof(DateTime)) binding.StringFormat = "dd.MM.yyyy";
                else if (e.PropertyType == typeof(decimal) || e.PropertyType == typeof(double))
                    binding.StringFormat = "N2";

                kolumna.Binding = binding;
                kolumna.SortMemberPath = e.PropertyName;
                kolumna.MinWidth = 75;
                kolumna.Width = DataGridLength.Auto;
            }
        }

        // Usuwamy tylko wynik z pamięci i ekranu, nigdy dane z SQL Server.
        private void WyczyscWynik()
        {
            TabelaRaportu.ItemsSource = null;
            SlupkiWykresu.Children.Clear();
            TytulWykresu.Text = "Wykres raportu";
            KartaWykresu.Visibility = Visibility.Collapsed;
            aktualnyRaport = null;
            PrzyciskEksportujCsv.IsEnabled = false;
            TytulRaportu.Text = "Wyniki raportu";
            LiczbaWynikow.Text = "—";
            DataWygenerowania.Text = "—";
            InformacjaRaportu.Foreground = new SolidColorBrush(Color.FromRgb(100, 116, 139));
        }

        // Wybieramy znaczenie słupków zależnie od rodzaju raportu.
        // Nie wykonujemy dodatkowych zapytań SQL: używamy otrzymanej tabeli.
        private void UtworzWykres(DataTable tabela, int indeks)
        {
            SlupkiWykresu.Children.Clear();
            KartaWykresu.Visibility = Visibility.Visible;
            string kolumnaNazwy;
            string? kolumnaWartosci = null;
            bool kwoty = false;

            switch (indeks)
            {
                case 0:
                case 9:
                    kolumnaNazwy = "NazwaDzialu";
                    kolumnaWartosci = "LiczbaPracownikow";
                    TytulWykresu.Text = "Liczba pracowników według działów";
                    break;
                case 1:
                    kolumnaNazwy = "NazwaStanowiska";
                    kolumnaWartosci = "LiczbaPracownikow";
                    TytulWykresu.Text = "Liczba pracowników według stanowisk";
                    break;
                case 2:
                    kolumnaNazwy = "NazwaDzialu";
                    kolumnaWartosci = "SrednieWynagrodzenie";
                    kwoty = true;
                    TytulWykresu.Text = "Średnie wynagrodzenie według działów";
                    break;
                case 3:
                    kolumnaNazwy = "NazwaStanowiska";
                    kolumnaWartosci = "SrednieWynagrodzenie";
                    kwoty = true;
                    TytulWykresu.Text = "Średnie wynagrodzenie według stanowisk";
                    break;
                case 4:
                    kolumnaNazwy = "Typ";
                    kolumnaWartosci = "LacznaWartosc";
                    kwoty = true;
                    TytulWykresu.Text = "Łączna wartość wyposażenia według typów";
                    break;
                case 5:
                    kolumnaNazwy = "NazwaDzialu";
                    TytulWykresu.Text = "Liczba aktywnych przydziałów według działów";
                    break;
                case 6:
                    kolumnaNazwy = "StatusPrzydzialu";
                    TytulWykresu.Text = "Liczba przydziałów według statusu";
                    break;
                case 7:
                    kolumnaNazwy = "NazwaDzialu";
                    TytulWykresu.Text = "Pracownicy bez sprzętu według działów";
                    break;
                case 8:
                    kolumnaNazwy = "NazwaDzialu";
                    TytulWykresu.Text = "Pracownicy powyżej średniej pensji według działów";
                    break;
                default:
                    return;
            }

            // Dla raportów szczegółowych zliczamy wiersze w każdej kategorii.
            // Dla raportów zbiorczych odczytujemy gotową wartość obliczoną w SQL.
            Dictionary<string, decimal> wartosci = new Dictionary<string, decimal>();
            int pominiete = 0;
            foreach (DataRow wiersz in tabela.Rows)
            {
                string nazwa = Convert.ToString(wiersz[kolumnaNazwy], kultura) ?? "";
                if (string.IsNullOrWhiteSpace(nazwa)) nazwa = "Brak nazwy";

                decimal wartosc = 1;
                if (kolumnaWartosci != null)
                {
                    // NULL oznacza brak danych, a nie wartość zero.
                    if (wiersz.IsNull(kolumnaWartosci))
                    {
                        pominiete++;
                        continue;
                    }
                    wartosc = Convert.ToDecimal(wiersz[kolumnaWartosci], kultura);
                }

                if (wartosci.ContainsKey(nazwa)) wartosci[nazwa] += wartosc;
                else wartosci.Add(nazwa, wartosc);
            }

            if (wartosci.Count == 0)
            {
                DodajInformacjeWykresu("Brak danych do przedstawienia na wykresie.");
                return;
            }

            // Największa wartość wyznacza długość pełnego słupka.
            // Przy samych zerach używamy skali 1, aby uniknąć dzielenia przez zero.
            decimal maksimum = Math.Max(1m, wartosci.Values.Max());
            foreach (var pozycja in wartosci.OrderByDescending(p => p.Value)
                         .ThenBy(p => p.Key, StringComparer.Create(kultura, true)))
            {
                // Każdy wiersz składa się z nazwy, słupka i rzeczywistej wartości.
                Grid wierszWykresu = new Grid { Margin = new Thickness(0, 0, 5, 6) };
                wierszWykresu.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(2, GridUnitType.Star) });
                wierszWykresu.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(3, GridUnitType.Star) });
                wierszWykresu.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(115) });

                TextBlock etykieta = new TextBlock
                {
                    Text = pozycja.Key,
                    TextTrimming = TextTrimming.CharacterEllipsis,
                    VerticalAlignment = VerticalAlignment.Center,
                    FontSize = 12,
                    ToolTip = pozycja.Key,
                    Margin = new Thickness(0, 0, 8, 0)
                };
                Grid.SetColumn(etykieta, 0);
                wierszWykresu.Children.Add(etykieta);

                string opis = pozycja.Value.ToString(kwoty ? "N2" : "N0", kultura)
                    + (kwoty ? " zł" : "");
                ProgressBar slupek = new ProgressBar
                {
                    Minimum = 0,
                    Maximum = (double)maksimum,
                    Value = (double)Math.Max(0m, pozycja.Value),
                    Height = 14,
                    VerticalAlignment = VerticalAlignment.Center,
                    Foreground = new SolidColorBrush(Color.FromRgb(15, 118, 110)),
                    Background = new SolidColorBrush(Color.FromRgb(229, 239, 237)),
                    BorderThickness = new Thickness(0),
                    Focusable = false,
                    ToolTip = pozycja.Key + ": " + opis
                };
                Grid.SetColumn(slupek, 1);
                wierszWykresu.Children.Add(slupek);

                TextBlock liczba = new TextBlock
                {
                    Text = opis,
                    FontSize = 12,
                    FontWeight = FontWeights.SemiBold,
                    TextAlignment = TextAlignment.Right,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(6, 0, 0, 0)
                };
                Grid.SetColumn(liczba, 2);
                wierszWykresu.Children.Add(liczba);
                SlupkiWykresu.Children.Add(wierszWykresu);
            }

            if (pominiete > 0)
                DodajInformacjeWykresu("Pominięto pozycje bez wartości: " + pominiete + ".");
        }

        // Komunikat dla pustego raportu lub brakujących wartości.
        private void DodajInformacjeWykresu(string tekst)
        {
            SlupkiWykresu.Children.Add(new TextBlock
            {
                Text = tekst,
                TextWrapping = TextWrapping.Wrap,
                FontSize = 12,
                Foreground = new SolidColorBrush(Color.FromRgb(100, 116, 139))
            });
        }

        // Eksportujemy aktualnie wygenerowany raport, bez dodatkowego zapytania SQL.
        private void PrzyciskEksportujCsv_Click(object sender, RoutedEventArgs e)
        {
            if (aktualnyRaport == null || aktualnyRaport.Rows.Count == 0)
            {
                MessageBox.Show("Najpierw wygeneruj raport zawierający wyniki.",
                    "Eksport CSV", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                // Przygotowujemy nazwę pliku na podstawie tytułu raportu i daty.
                string nazwa = TytulRaportu.Text;
                foreach (char znak in Path.GetInvalidFileNameChars())
                    nazwa = nazwa.Replace(znak, '_');

                SaveFileDialog oknoZapisu = new SaveFileDialog
                {
                    Title = "Zapisz raport do pliku CSV",
                    Filter = "Pliki CSV (*.csv)|*.csv",
                    DefaultExt = ".csv",
                    AddExtension = true,
                    OverwritePrompt = true,
                    FileName = nazwa + "_" + DateTime.Now.ToString("yyyy-MM-dd_HHmm", kultura) + ".csv"
                };

                // Anulowanie okna nie powoduje zapisania żadnego pliku.
                Window? wlasciciel = Window.GetWindow(this);
                bool? wynik = wlasciciel == null
                    ? oknoZapisu.ShowDialog() : oknoZapisu.ShowDialog(wlasciciel);
                if (wynik != true) return;

                // UTF-8 z BOM pomaga Excelowi rozpoznać polskie znaki.
                using (StreamWriter zapis = new StreamWriter(
                    oknoZapisu.FileName, false, new UTF8Encoding(true)))
                {
                    // Nagłówki pobieramy ze słownika używanego także przez DataGrid.
                    List<string> pola = new List<string>();
                    foreach (DataColumn kolumna in aktualnyRaport.Columns)
                    {
                        string naglowek = naglowki.TryGetValue(kolumna.ColumnName, out string? opis)
                            ? opis : kolumna.ColumnName;
                        pola.Add(ZabezpieczPoleCsv(naglowek));
                    }
                    zapis.WriteLine(string.Join(";", pola));

                    // Pobieramy wszystkie wiersze z widoku tabeli, również te poza ekranem.
                    // Zachowujemy aktualną kolejność sortowania użytkownika.
                    foreach (DataRowView wiersz in TabelaRaportu.Items.OfType<DataRowView>())
                    {
                        pola.Clear();
                        foreach (DataColumn kolumna in aktualnyRaport.Columns)
                        {
                            string tekst = FormatujPoleCsv(wiersz[kolumna.ColumnName]);
                            pola.Add(ZabezpieczPoleCsv(tekst));
                        }
                        zapis.WriteLine(string.Join(";", pola));
                    }
                }

                MessageBox.Show("Raport został zapisany do pliku CSV.\n\n" + oknoZapisu.FileName,
                    "Eksport CSV", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                // Błąd zapisu nie usuwa raportu z ekranu ani danych z bazy.
                MessageBox.Show("Nie udało się zapisać raportu:\n" + ex.Message,
                    "Eksport CSV", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Zamieniamy różne typy danych na tekst zgodny z polskimi ustawieniami.
        private string FormatujPoleCsv(object wartosc)
        {
            if (wartosc == null || wartosc == DBNull.Value) return "";
            if (wartosc is DateTime data) return data.ToString("dd.MM.yyyy", kultura);
            // F2 nie dodaje separatorów tysięcy, dzięki czemu Excel odczyta liczby.
            if (wartosc is decimal kwota) return kwota.ToString("F2", kultura);
            if (wartosc is double liczba) return liczba.ToString("F2", kultura);
            if (wartosc is string tekst)
            {
                // Tekst zaczynający się jak formuła traktujemy jako zwykłą treść.
                // Nie dotyczy to liczb ujemnych, które zachowują swój typ liczbowy.
                string poczatek = tekst.TrimStart();
                if ((poczatek.Length > 0 && "=+-@".Contains(poczatek[0])) ||
                    tekst.StartsWith("\t") || tekst.StartsWith("\r") || tekst.StartsWith("\n"))
                    return "'" + tekst;
                return tekst;
            }
            return Convert.ToString(wartosc, kultura) ?? "";
        }

        // Cudzysłowy chronią średniki, znaki nowej linii oraz cudzysłowy w danych.
        // Każdy wewnętrzny cudzysłów zapisujemy podwójnie zgodnie z formatem CSV.
        private static string ZabezpieczPoleCsv(string tekst)
        {
            return "\"" + tekst.Replace("\"", "\"\"") + "\"";
        }

        private void PokazBlad(string komunikat)
        {
            InformacjaRaportu.Foreground = Brushes.IndianRed;
            InformacjaRaportu.Text = komunikat;
        }
    }
}

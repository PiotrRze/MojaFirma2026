using System;
using System.IO;
using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace MojaFirma2026.Dane
{
    // Wspólna klasa połączenia używana przez wszystkie moduły programu.
    public class PolaczenieBazy
    {
        // Zapisujemy ustawienia w katalogu użytkownika Windows.
        // Nie wymagamy uprawnień administratora ani zapisu do katalogu programu.
        public static string SciezkaUstawien => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "MojaFirma2026", "ustawienia.json");

        // Lazy wczytuje konfigurację dopiero podczas pierwszej próby połączenia.
        // Wszystkie instancje tej klasy korzystają z jednego ustawienia w danej sesji.
        // Po zmianie konfiguracji wymagamy ponownego uruchomienia programu,
        // żeby stare dane wyświetlane w oknach nie mieszały się z nową bazą.
        private static readonly Lazy<string> aktywnePolaczenie =
            new Lazy<string>(() => ZbudujConnectionString(WczytajUstawienia()));

        // =============================================
        // ODCZYT KONFIGURACJI
        // =============================================
        public static UstawieniaPolaczenia WczytajUstawienia()
        {
            string json;
            try
            {
                json = File.ReadAllText(SciezkaUstawien);
            }
            catch (FileNotFoundException)
            {
                // Pierwsze uruchomienie: plik jeszcze nie istnieje.
                return new UstawieniaPolaczenia();
            }
            catch (DirectoryNotFoundException)
            {
                return new UstawieniaPolaczenia();
            }

            // Zamieniamy tekst JSON na obiekt C#.
            // Uszkodzonej konfiguracji nie zastępujemy po cichu inną bazą.
            UstawieniaPolaczenia ustawienia =
                JsonSerializer.Deserialize<UstawieniaPolaczenia>(json)
                ?? throw new InvalidOperationException("Plik ustawień nie zawiera konfiguracji.");

            return SprawdzUstawienia(ustawienia);
        }

        // Sprawdzamy dane i zwracamy nowy obiekt bez zbędnych spacji.
        private static UstawieniaPolaczenia SprawdzUstawienia(
            UstawieniaPolaczenia ustawienia)
        {
            if (ustawienia == null)
                throw new ArgumentNullException(nameof(ustawienia));

            if (string.IsNullOrWhiteSpace(ustawienia.Serwer))
                throw new ArgumentException("Podaj nazwę serwera SQL.");

            if (string.IsNullOrWhiteSpace(ustawienia.BazaDanych))
                throw new ArgumentException("Podaj nazwę bazy danych.");

            return new UstawieniaPolaczenia
            {
                Serwer = ustawienia.Serwer.Trim(),
                BazaDanych = ustawienia.BazaDanych.Trim()
            };
        }

        // =============================================
        // TWORZENIE POŁĄCZENIA
        // =============================================
        private static string ZbudujConnectionString(UstawieniaPolaczenia ustawienia)
        {
            ustawienia = SprawdzUstawienia(ustawienia);

            // Builder poprawnie koduje wartości poszczególnych parametrów.
            // IntegratedSecurity oznacza logowanie za pomocą konta Windows.
            // TrustServerCertificate zachowujemy jak w dotychczasowym projekcie
            // do lokalnych testów. W środowisku produkcyjnym należy użyć
            // zaufanego certyfikatu serwera i weryfikować jego tożsamość.
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder
            {
                DataSource = ustawienia.Serwer,
                InitialCatalog = ustawienia.BazaDanych,
                IntegratedSecurity = true,
                TrustServerCertificate = true,
                ConnectTimeout = 5
            };

            return builder.ConnectionString;
        }

        // Zachowujemy istniejącą sygnaturę metody.
        // Zwraca nowe, jeszcze nieotwarte połączenie.
        public SqlConnection UtworzPolaczenie()
        {
            return new SqlConnection(aktywnePolaczenie.Value);
        }

        // Zachowujemy metodę używaną przez główne okno programu.
        public bool SprawdzPolaczenie()
        {
            try
            {
                using (SqlConnection polaczenie = UtworzPolaczenie())
                {
                    polaczenie.Open();
                    SprawdzStruktureBazy(polaczenie);
                    return true;
                }
            }
            catch (Exception)
            {
                // Brak połączenia nie powinien zamknąć programu.
                // Szczegóły błędu można uzyskać przez TestujPolaczenie.
                return false;
            }
        }

        // =============================================
        // TEST NOWYCH USTAWIEŃ
        // =============================================
        public static void TestujPolaczenie(UstawieniaPolaczenia ustawienia)
        {
            // Testujemy wpisane parametry, nie zmieniając aktywnego połączenia.
            using (SqlConnection polaczenie =
                new SqlConnection(ZbudujConnectionString(ustawienia)))
            {
                polaczenie.Open();
                SprawdzStruktureBazy(polaczenie);
            }
            // W razie błędu wyjątek przekazujemy do modułu Ustawienia.
        }

        // Sprawdzamy dostępność tabel oraz kolumn używanych w aplikacji.
        // TOP (0) nie pobiera rekordów ani nie zmienia danych w bazie.
        // To podstawowy test zgodności, a nie pełny audyt kluczy i typów SQL.
        private static void SprawdzStruktureBazy(SqlConnection polaczenie)
        {
            string zapytanie = @"
                SELECT TOP (0) IdDzialu, NazwaDzialu FROM dbo.Dzialy;
                SELECT TOP (0) IdStanowiska, NazwaStanowiska FROM dbo.Stanowiska;
                SELECT TOP (0) IdPracownika, Imie, Nazwisko, DataUrodzenia,
                    DataZatrudnienia, Pensja, Miasto, IdDzialu, IdStanowiska
                    FROM dbo.Pracownicy;
                SELECT TOP (0) IdSprzetu, Nazwa, Typ, NumerSeryjny,
                    DataZakupu, Wartosc FROM dbo.Sprzet;
                SELECT TOP (0) IdPracownika, IdSprzetu, DataOd, DataDo
                    FROM dbo.PrzydzialSprzetu;";

            using (SqlCommand polecenie = new SqlCommand(zapytanie, polaczenie))
            {
                polecenie.CommandTimeout = 5;
                polecenie.ExecuteNonQuery();
            }
        }

        // =============================================
        // ZAPIS KONFIGURACJI
        // =============================================
        public static void ZapiszUstawienia(UstawieniaPolaczenia ustawienia)
        {
            ustawienia = SprawdzUstawienia(ustawienia);

            // Nie zapisujemy konfiguracji, jeśli połączenie lub test tabel zawiedzie.
            TestujPolaczenie(ustawienia);

            string katalog = Path.GetDirectoryName(SciezkaUstawien)
                ?? throw new InvalidOperationException("Brak katalogu ustawień.");
            Directory.CreateDirectory(katalog);

            // Serializujemy obiekt do czytelnego pliku JSON.
            string json = JsonSerializer.Serialize(ustawienia,
                new JsonSerializerOptions { WriteIndented = true });

            // Najpierw zapisujemy plik tymczasowy. Dotychczasowy plik pozostaje
            // bez zmian, jeśli zapis się nie powiedzie.
            string tymczasowy = Path.Combine(katalog, Guid.NewGuid() + ".tmp");
            try
            {
                File.WriteAllText(tymczasowy, json);
                File.Move(tymczasowy, SciezkaUstawien, true);
            }
            finally
            {
                if (File.Exists(tymczasowy))
                    File.Delete(tymczasowy);
            }

            // Nowa konfiguracja zostanie użyta przy ponownym uruchomieniu aplikacji.
        }
    }
}

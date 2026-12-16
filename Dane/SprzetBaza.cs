using System;
using System.Data;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using MojaFirma2026.Modele;

namespace MojaFirma2026.Dane
{
    // Klasa odpowiada za operacje na tabeli Sprzet
    // w bazie danych SQL Server.
    public class SprzetBaza
    {
        // Korzystamy z istniejącej klasy połączenia z bazą.
        private readonly PolaczenieBazy polaczenieBazy =
            new PolaczenieBazy();

        // =============================================
        // POBIERANIE SPRZĘTU Z BAZY DANYCH
        // =============================================

        // Metoda pobiera wszystkie urządzenia wraz z ich statusem.
        public List<SprzetSzczegoly> PobierzSprzet()
        {
            // Tworzymy pustą listę obiektów sprzętu.
            List<SprzetSzczegoly> lista =
                new List<SprzetSzczegoly>();

            // Zapytanie pobiera podstawowe dane urządzeń.
            // CASE WHEN i EXISTS sprawdzają, czy urządzenie
            // posiada niezakończony przydział (DataDo IS NULL).
            // Status jest obliczany, a nie zapisywany w tabeli Sprzet.
            string zapytanie = @"
                SELECT
                    Sprzet.IdSprzetu,
                    Sprzet.Nazwa,
                    Sprzet.Typ,
                    Sprzet.NumerSeryjny,
                    Sprzet.DataZakupu,
                    Sprzet.Wartosc,
                    CASE
                        WHEN EXISTS
                        (
                            SELECT 1
                            FROM dbo.PrzydzialSprzetu
                            WHERE PrzydzialSprzetu.IdSprzetu = Sprzet.IdSprzetu
                                AND PrzydzialSprzetu.DataDo IS NULL
                        )
                        THEN 'Przydzielony'
                        ELSE 'Dostepny'
                    END AS StatusSprzetu
                FROM dbo.Sprzet
                ORDER BY Sprzet.IdSprzetu;";

            // Tworzymy połączenie z bazą danych.
            // Blok using zapewnia zwolnienie zasobów po zakończeniu pracy.
            using (SqlConnection polaczenie =
                polaczenieBazy.UtworzPolaczenie())
            {
                // Otwieramy połączenie z SQL Server.
                polaczenie.Open();

                // Przygotowujemy polecenie SQL.
                using (SqlCommand polecenie =
                    new SqlCommand(zapytanie, polaczenie))
                {
                    // Wykonujemy SELECT i odczytujemy wyniki.
                    using (SqlDataReader czytnik =
                        polecenie.ExecuteReader())
                    {
                        // Każdy odczytany rekord zamieniamy na obiekt C#.
                        while (czytnik.Read())
                        {
                            SprzetSzczegoly sprzet = new SprzetSzczegoly();

                            // Numeracja kolumn w czytniku zaczyna się od zera.
                            sprzet.IdSprzetu = czytnik.GetInt32(0);
                            sprzet.Nazwa = czytnik.GetString(1);
                            sprzet.Typ = czytnik.GetString(2);
                            sprzet.NumerSeryjny = czytnik.GetString(3);

                            // Data zakupu nie jest obowiązkowa.
                            // IsDBNull sprawdza, czy kolumna zawiera SQL NULL.
                            if (czytnik.IsDBNull(4))
                            {
                                sprzet.DataZakupu = null;
                            }
                            else
                            {
                                sprzet.DataZakupu = czytnik.GetDateTime(4);
                            }

                            // Wartość urządzenia również może być nieznana.
                            // Nie zastępujemy braku wartości liczbą zero.
                            if (czytnik.IsDBNull(5))
                            {
                                sprzet.Wartosc = null;
                            }
                            else
                            {
                                sprzet.Wartosc = czytnik.GetDecimal(5);
                            }

                            // Odczytujemy status obliczony przez zapytanie SQL.
                            // W aplikacji wyświetlamy poprawną polską pisownię.
                            string status = czytnik.GetString(6);
                            if (status == "Dostepny")
                            {
                                sprzet.StatusSprzetu = "Dostępny";
                            }
                            else
                            {
                                sprzet.StatusSprzetu = status;
                            }

                            // Dodajemy gotowy obiekt do listy.
                            lista.Add(sprzet);
                        }
                    }
                }
            }

            // Zwracamy listę do modułu graficznego.
            return lista;
        }

        // =============================================
        // POBIERANIE ISTNIEJĄCYCH TYPÓW SPRZĘTU
        // =============================================

        // Metoda zwraca nazwy typów do listy rozwijanej formularza.
        public List<string> PobierzTypySprzetu()
        {
            List<string> typy = new List<string>();

            // DISTINCT usuwa powtórzenia, a ORDER BY sortuje alfabetycznie.
            string zapytanie = @"
                SELECT DISTINCT Typ
                FROM dbo.Sprzet
                ORDER BY Typ;";

            using (SqlConnection polaczenie =
                polaczenieBazy.UtworzPolaczenie())
            {
                polaczenie.Open();

                using (SqlCommand polecenie =
                    new SqlCommand(zapytanie, polaczenie))
                {
                    using (SqlDataReader czytnik = polecenie.ExecuteReader())
                    {
                        while (czytnik.Read())
                        {
                            // Kolumna Typ nie dopuszcza SQL NULL.
                            string typ = czytnik.GetString(0).Trim();

                            // Pomijamy ewentualne puste nazwy z wcześniejszych danych.
                            if (!string.IsNullOrWhiteSpace(typ))
                            {
                                typy.Add(typ);
                            }
                        }
                    }
                }
            }

            return typy;
        }

        // =============================================
        // DODAWANIE NOWEGO SPRZĘTU
        // =============================================

        // Metoda zapisuje nowe urządzenie w bazie danych.
        // Przyjmuje obiekt klasy Sprzet z danymi z formularza.
        public void DodajSprzet(Sprzet sprzet)
        {
            // Sprawdzamy obowiązkowe pola tekstowe.
            if (string.IsNullOrWhiteSpace(sprzet.Nazwa))
            {
                throw new ArgumentException("Należy podać nazwę sprzętu.");
            }

            if (string.IsNullOrWhiteSpace(sprzet.Typ))
            {
                throw new ArgumentException("Należy podać typ sprzętu.");
            }

            if (string.IsNullOrWhiteSpace(sprzet.NumerSeryjny))
            {
                throw new ArgumentException("Należy podać numer seryjny.");
            }

            // Usuwamy zbędne spacje z początku i końca tekstu.
            string nazwa = sprzet.Nazwa.Trim();
            string typ = sprzet.Typ.Trim();
            string numerSeryjny = sprzet.NumerSeryjny.Trim();

            // Długości pól wynikają ze struktury tabeli Sprzet.
            if (nazwa.Length > 100)
            {
                throw new ArgumentException(
                    "Nazwa sprzętu może mieć maksymalnie 100 znaków.");
            }

            if (typ.Length > 50)
            {
                throw new ArgumentException(
                    "Typ sprzętu może mieć maksymalnie 50 znaków.");
            }

            if (numerSeryjny.Length > 100)
            {
                throw new ArgumentException(
                    "Numer seryjny może mieć maksymalnie 100 znaków.");
            }

            // Data zakupu jest opcjonalna. Jeśli została podana,
            // nie może być późniejsza niż dzisiejsza data.
            if (sprzet.DataZakupu.HasValue &&
                sprzet.DataZakupu.Value.Date > DateTime.Today)
            {
                throw new ArgumentException(
                    "Data zakupu nie może być datą przyszłą.");
            }

            // Wartość jest opcjonalna. Typ decimal(10,2) pozwala
            // zapisać maksymalnie osiem cyfr przed przecinkiem
            // i dwie cyfry po przecinku.
            if (sprzet.Wartosc.HasValue)
            {
                decimal wartosc = sprzet.Wartosc.Value;

                if (wartosc < 0m || wartosc > 99999999.99m)
                {
                    throw new ArgumentException(
                        "Wartość sprzętu musi mieścić się w zakresie od 0 do 99 999 999,99 zł.");
                }

                // Nie zaokrąglamy wartości po cichu podczas zapisu.
                if (decimal.Round(wartosc, 2) != wartosc)
                {
                    throw new ArgumentException(
                        "Wartość sprzętu może mieć maksymalnie dwa miejsca po przecinku.");
                }
            }

            // Nie podajemy identyfikatora, ponieważ SQL Server
            // nadaje go automatycznie (IDENTITY).
            // Nazwy sprzętu mogą się powtarzać, ale nie numery seryjne.
            // NOT EXISTS sprawdza numer seryjny przed dodaniem rekordu.
            // UPDLOCK i HOLDLOCK ograniczają ryzyko jednoczesnego
            // dodania tego samego numeru przez dwie operacje.
            string zapytanie = @"
                INSERT INTO dbo.Sprzet
                (
                    Nazwa, Typ, NumerSeryjny, DataZakupu, Wartosc
                )
                SELECT
                    @Nazwa, @Typ, @NumerSeryjny, @DataZakupu, @Wartosc
                WHERE NOT EXISTS
                (
                    SELECT 1
                    FROM dbo.Sprzet WITH (UPDLOCK, HOLDLOCK)
                    WHERE NumerSeryjny = @NumerSeryjny
                );";

            // Tworzymy i otwieramy połączenie z bazą.
            using (SqlConnection polaczenie =
                polaczenieBazy.UtworzPolaczenie())
            {
                polaczenie.Open();

                using (SqlCommand polecenie =
                    new SqlCommand(zapytanie, polaczenie))
                {
                    // Parametry przekazują dane oddzielnie od SQL,
                    // co chroni zapytanie przed SQL Injection.
                    polecenie.Parameters.Add(
                        "@Nazwa", SqlDbType.NVarChar, 100).Value = nazwa;

                    polecenie.Parameters.Add(
                        "@Typ", SqlDbType.NVarChar, 50).Value = typ;

                    polecenie.Parameters.Add(
                        "@NumerSeryjny", SqlDbType.NVarChar, 100)
                        .Value = numerSeryjny;

                    // Jeśli nie podano daty, przekazujemy SQL NULL.
                    polecenie.Parameters.Add(
                        "@DataZakupu", SqlDbType.Date).Value =
                        (object?)sprzet.DataZakupu ?? DBNull.Value;

                    // Ustawiamy dokładność parametru zgodną z bazą.
                    SqlParameter parametrWartosci = polecenie.Parameters.Add(
                        "@Wartosc", SqlDbType.Decimal);
                    parametrWartosci.Precision = 10;
                    parametrWartosci.Scale = 2;

                    // Brak wartości nie oznacza zera.
                    parametrWartosci.Value =
                        (object?)sprzet.Wartosc ?? DBNull.Value;

                    // ExecuteNonQuery zwraca liczbę zmienionych rekordów.
                    int liczbaDodanychRekordow = polecenie.ExecuteNonQuery();

                    // Brak dodanego rekordu oznacza, że numer już istnieje.
                    if (liczbaDodanychRekordow == 0)
                    {
                        throw new InvalidOperationException(
                            "Sprzęt o podanym numerze seryjnym już istnieje.");
                    }
                }
            }

            // Nowe urządzenie nie ma jeszcze przydziału.
            // Jego status zostanie obliczony przez PobierzSprzet().
        }

        // =============================================
        // EDYTOWANIE ISTNIEJĄCEGO SPRZĘTU
        // =============================================

        // Metoda aktualizuje dane istniejącego urządzenia.
        // IdSprzetu wskazuje rekord, który ma zostać zmieniony.
        // Nie zmieniamy identyfikatora ani historii przydziałów.
        public void EdytujSprzet(Sprzet sprzet)
        {
            // Sprawdzamy, czy przekazano prawidłowy identyfikator.
            if (sprzet.IdSprzetu <= 0)
            {
                throw new ArgumentException(
                    "Nieprawidłowy identyfikator sprzętu.");
            }

            // Sprawdzamy obowiązkowe pola tekstowe.
            if (string.IsNullOrWhiteSpace(sprzet.Nazwa))
            {
                throw new ArgumentException("Należy podać nazwę sprzętu.");
            }

            if (string.IsNullOrWhiteSpace(sprzet.Typ))
            {
                throw new ArgumentException("Należy podać typ sprzętu.");
            }

            if (string.IsNullOrWhiteSpace(sprzet.NumerSeryjny))
            {
                throw new ArgumentException("Należy podać numer seryjny.");
            }

            // Usuwamy zbędne spacje z początku i końca tekstu.
            string nazwa = sprzet.Nazwa.Trim();
            string typ = sprzet.Typ.Trim();
            string numerSeryjny = sprzet.NumerSeryjny.Trim();

            // Długości pól wynikają ze struktury tabeli Sprzet.
            if (nazwa.Length > 100)
            {
                throw new ArgumentException(
                    "Nazwa sprzętu może mieć maksymalnie 100 znaków.");
            }

            if (typ.Length > 50)
            {
                throw new ArgumentException(
                    "Typ sprzętu może mieć maksymalnie 50 znaków.");
            }

            if (numerSeryjny.Length > 100)
            {
                throw new ArgumentException(
                    "Numer seryjny może mieć maksymalnie 100 znaków.");
            }

            // Data zakupu jest opcjonalna. Jeśli została podana,
            // nie może być późniejsza niż dzisiejsza data.
            if (sprzet.DataZakupu.HasValue &&
                sprzet.DataZakupu.Value.Date > DateTime.Today)
            {
                throw new ArgumentException(
                    "Data zakupu nie może być datą przyszłą.");
            }

            // Wartość jest opcjonalna. Typ decimal(10,2) pozwala
            // zapisać maksymalnie osiem cyfr przed przecinkiem
            // i dwie cyfry po przecinku.
            if (sprzet.Wartosc.HasValue)
            {
                decimal wartosc = sprzet.Wartosc.Value;

                if (wartosc < 0m || wartosc > 99999999.99m)
                {
                    throw new ArgumentException(
                        "Wartość sprzętu musi mieścić się w zakresie od 0 do 99 999 999,99 zł.");
                }

                // Nie zaokrąglamy wartości po cichu podczas zapisu.
                if (decimal.Round(wartosc, 2) != wartosc)
                {
                    throw new ArgumentException(
                        "Wartość sprzętu może mieć maksymalnie dwa miejsca po przecinku.");
                }
            }

            // UPDATE zmienia tylko dane wskazanego urządzenia.
            // NOT EXISTS wyklucza powtórzenie numeru seryjnego
            // w innym rekordzie, ale pozwala zachować obecny numer.
            // Blokady ograniczają ryzyko równoczesnych zmian.
            string zapytanie = @"
                UPDATE dbo.Sprzet
                SET Nazwa = @Nazwa,
                    Typ = @Typ,
                    NumerSeryjny = @NumerSeryjny,
                    DataZakupu = @DataZakupu,
                    Wartosc = @Wartosc
                WHERE IdSprzetu = @IdSprzetu
                    AND NOT EXISTS
                    (
                        SELECT 1
                        FROM dbo.Sprzet WITH (UPDLOCK, HOLDLOCK)
                        WHERE NumerSeryjny = @NumerSeryjny
                            AND IdSprzetu <> @IdSprzetu
                    );";

            // Tworzymy i otwieramy połączenie z bazą.
            using (SqlConnection polaczenie =
                polaczenieBazy.UtworzPolaczenie())
            {
                polaczenie.Open();

                using (SqlCommand polecenie =
                    new SqlCommand(zapytanie, polaczenie))
                {
                    // Przekazujemy identyfikator edytowanego urządzenia.
                    polecenie.Parameters.Add(
                        "@IdSprzetu", SqlDbType.Int).Value = sprzet.IdSprzetu;

                    // Parametry przekazują dane oddzielnie od SQL,
                    // co chroni zapytanie przed SQL Injection.
                    polecenie.Parameters.Add(
                        "@Nazwa", SqlDbType.NVarChar, 100).Value = nazwa;

                    polecenie.Parameters.Add(
                        "@Typ", SqlDbType.NVarChar, 50).Value = typ;

                    polecenie.Parameters.Add(
                        "@NumerSeryjny", SqlDbType.NVarChar, 100)
                        .Value = numerSeryjny;

                    // Jeśli nie podano daty, przekazujemy SQL NULL.
                    polecenie.Parameters.Add(
                        "@DataZakupu", SqlDbType.Date).Value =
                        (object?)sprzet.DataZakupu ?? DBNull.Value;

                    // Ustawiamy dokładność parametru zgodną z bazą.
                    SqlParameter parametrWartosci = polecenie.Parameters.Add(
                        "@Wartosc", SqlDbType.Decimal);
                    parametrWartosci.Precision = 10;
                    parametrWartosci.Scale = 2;

                    // Brak wartości nie oznacza zera.
                    parametrWartosci.Value =
                        (object?)sprzet.Wartosc ?? DBNull.Value;

                    // Wykonujemy UPDATE i sprawdzamy liczbę zmienionych rekordów.
                    int liczbaZmienionychRekordow = polecenie.ExecuteNonQuery();

                    // Zero oznacza, że rekord już nie istnieje
                    // albo numer seryjny należy do innego urządzenia.
                    if (liczbaZmienionychRekordow == 0)
                    {
                        throw new InvalidOperationException(
                            "Nie udało się edytować sprzętu. Urządzenie nie istnieje " +
                            "lub podany numer seryjny należy do innego urządzenia.");
                    }
                }
            }

            // Status urządzenia nadal wynika z tabeli PrzydzialSprzetu.
            // Metoda nie wprowadza żadnych zmian w tej tabeli.
        }

        // =============================================
        // USUWANIE SPRZĘTU Z BAZY DANYCH
        // =============================================

        // Metoda usuwa urządzenie o podanym identyfikatorze.
        // Nie usuwamy sprzętu, który posiada jakiekolwiek
        // przydziały, również te zakończone.
        // Dzięki temu zachowujemy historię użytkowania sprzętu.
        public void UsunSprzet(int idSprzetu)
        {
            // Identyfikator musi wskazywać istniejący rekord.
            if (idSprzetu <= 0)
            {
                throw new ArgumentException(
                    "Nieprawidłowy identyfikator sprzętu.");
            }

            // Sprawdzamy liczbę wszystkich przydziałów urządzenia.
            // Celowo nie stosujemy warunku DataDo IS NULL,
            // ponieważ zakończone przydziały także chronimy.
            string zapytanieSprawdzajace = @"
                SELECT COUNT(*)
                FROM dbo.PrzydzialSprzetu
                WHERE IdSprzetu = @IdSprzetu;";

            // WHERE ogranicza usuwanie do jednego urządzenia.
            string zapytanieUsuwajace = @"
                DELETE FROM dbo.Sprzet
                WHERE IdSprzetu = @IdSprzetu;";

            // Tworzymy połączenie z bazą danych SQL Server.
            using (SqlConnection polaczenie =
                polaczenieBazy.UtworzPolaczenie())
            {
                polaczenie.Open();

                // Najpierw sprawdzamy aktualne powiązania w bazie.
                // Nie opieramy decyzji wyłącznie na statusie w tabeli WPF.
                using (SqlCommand polecenieSprawdzajace =
                    new SqlCommand(zapytanieSprawdzajace, polaczenie))
                {
                    // Identyfikator przekazujemy jako parametr SQL.
                    polecenieSprawdzajace.Parameters.Add(
                        "@IdSprzetu", SqlDbType.Int).Value = idSprzetu;

                    // ExecuteScalar zwraca jedną wartość: liczbę przydziałów.
                    int liczbaPrzydzialow = Convert.ToInt32(
                        polecenieSprawdzajace.ExecuteScalar());

                    // Jeżeli istnieje choć jeden przydział, przerywamy
                    // operację przed wykonaniem polecenia DELETE.
                    if (liczbaPrzydzialow > 0)
                    {
                        throw new InvalidOperationException(
                            "Nie można usunąć sprzętu, ponieważ posiada " +
                            "historię przydziałów (" + liczbaPrzydzialow + ").");
                    }
                }

                // Jeżeli urządzenie nie ma przydziałów,
                // próbujemy usunąć jego rekord z tabeli Sprzet.
                using (SqlCommand polecenieUsuwajace =
                    new SqlCommand(zapytanieUsuwajace, polaczenie))
                {
                    // Przekazujemy identyfikator wybranego urządzenia.
                    polecenieUsuwajace.Parameters.Add(
                        "@IdSprzetu", SqlDbType.Int).Value = idSprzetu;

                    int liczbaUsunietychRekordow;

                    try
                    {
                        // ExecuteNonQuery zwraca liczbę usuniętych rekordów.
                        liczbaUsunietychRekordow =
                            polecenieUsuwajace.ExecuteNonQuery();
                    }
                    catch (SqlException ex) when (ex.Number == 547)
                    {
                        // Klucz obcy (NO ACTION) chroni dane również wtedy,
                        // gdy inny użytkownik doda przydział pomiędzy
                        // sprawdzeniem powiązań a wykonaniem DELETE.
                        throw new InvalidOperationException(
                            "Nie można usunąć sprzętu, ponieważ operacja " +
                            "narusza ograniczenia bazy danych.", ex);
                    }

                    // Zero oznacza, że urządzenie już nie istnieje.
                    if (liczbaUsunietychRekordow == 0)
                    {
                        throw new InvalidOperationException(
                            "Nie znaleziono sprzętu do usunięcia.");
                    }
                }
            }

            // Using automatycznie zamyka połączenie i zwalnia zasoby.
        }
    }
}

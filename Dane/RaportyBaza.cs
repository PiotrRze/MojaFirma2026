using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace MojaFirma2026.Dane
{
    // Klasa odpowiada za pobieranie danych do modułu raportów.
    // Raporty tylko odczytują dane i nie zmieniają zawartości bazy.
    // DataTable przechowuje kolumny i rekordy różnych zestawień.
    public class RaportyBaza
    {
        // Korzystamy z istniejącej klasy połączenia z SQL Server.
        private readonly PolaczenieBazy polaczenieBazy =
            new PolaczenieBazy();

        // =============================================
        // RAPORT 1: ZATRUDNIENIE WEDŁUG DZIAŁÓW
        // =============================================
        // LEFT JOIN uwzględnia puste działy. NULLIF chroni przed dzieleniem przez zero.
        public DataTable PobierzZatrudnienieWedlugDzialow()
        {
            string zapytanie = @"
                SELECT
                    Dzialy.IdDzialu,
                    Dzialy.NazwaDzialu,
                    COUNT(Pracownicy.IdPracownika) AS LiczbaPracownikow,
                    CAST(
                        COUNT(Pracownicy.IdPracownika) * 100.0 /
                        NULLIF((SELECT COUNT(*) FROM dbo.Pracownicy), 0)
                        AS DECIMAL(5,2)
                    ) AS UdzialProcentowy
                FROM dbo.Dzialy
                LEFT JOIN dbo.Pracownicy
                    ON Dzialy.IdDzialu = Pracownicy.IdDzialu
                GROUP BY Dzialy.IdDzialu, Dzialy.NazwaDzialu
                ORDER BY Dzialy.IdDzialu;";

            return WykonajRaport(zapytanie);
        }

        // =============================================
        // RAPORT 2: ZATRUDNIENIE WEDŁUG STANOWISK
        // =============================================
        // Sortujemy od stanowiska z największą liczbą pracowników.
        public DataTable PobierzZatrudnienieWedlugStanowisk()
        {
            string zapytanie = @"
                SELECT
                    Stanowiska.IdStanowiska,
                    Stanowiska.NazwaStanowiska,
                    COUNT(Pracownicy.IdPracownika) AS LiczbaPracownikow,
                    CAST(
                        COUNT(Pracownicy.IdPracownika) * 100.0 /
                        NULLIF((SELECT COUNT(*) FROM dbo.Pracownicy), 0)
                        AS DECIMAL(5,2)
                    ) AS UdzialProcentowy
                FROM dbo.Stanowiska
                LEFT JOIN dbo.Pracownicy
                    ON Stanowiska.IdStanowiska = Pracownicy.IdStanowiska
                GROUP BY Stanowiska.IdStanowiska, Stanowiska.NazwaStanowiska
                ORDER BY LiczbaPracownikow DESC, Stanowiska.IdStanowiska;";

            return WykonajRaport(zapytanie);
        }

        // =============================================
        // RAPORT 3: WYNAGRODZENIA WEDŁUG DZIAŁÓW
        // =============================================
        // COUNT(Pensja) liczy tylko uzupełnione pensje. SUM, AVG, MIN i MAX pomijają NULL.
        public DataTable PobierzWynagrodzeniaWedlugDzialow()
        {
            string zapytanie = @"
                SELECT
                    Dzialy.IdDzialu,
                    Dzialy.NazwaDzialu,
                    COUNT(Pracownicy.IdPracownika) AS LiczbaPracownikow,
                    COUNT(Pracownicy.Pensja) AS LiczbaZnanychPensji,
                    CAST(SUM(Pracownicy.Pensja) AS DECIMAL(18,2))
                        AS SumaWynagrodzen,
                    CAST(AVG(Pracownicy.Pensja) AS DECIMAL(18,2))
                        AS SrednieWynagrodzenie,
                    MIN(Pracownicy.Pensja) AS MinimalneWynagrodzenie,
                    MAX(Pracownicy.Pensja) AS MaksymalneWynagrodzenie
                FROM dbo.Dzialy
                LEFT JOIN dbo.Pracownicy
                    ON Dzialy.IdDzialu = Pracownicy.IdDzialu
                GROUP BY Dzialy.IdDzialu, Dzialy.NazwaDzialu
                ORDER BY SumaWynagrodzen DESC;";

            return WykonajRaport(zapytanie);
        }

        // =============================================
        // RAPORT 4: WYNAGRODZENIA WEDŁUG STANOWISK
        // =============================================
        // COUNT(Pensja) liczy tylko uzupełnione pensje. SUM, AVG, MIN i MAX pomijają NULL.
        public DataTable PobierzWynagrodzeniaWedlugStanowisk()
        {
            string zapytanie = @"
                SELECT
                    Stanowiska.IdStanowiska,
                    Stanowiska.NazwaStanowiska,
                    COUNT(Pracownicy.IdPracownika) AS LiczbaPracownikow,
                    COUNT(Pracownicy.Pensja) AS LiczbaZnanychPensji,
                    CAST(SUM(Pracownicy.Pensja) AS DECIMAL(18,2))
                        AS SumaWynagrodzen,
                    CAST(AVG(Pracownicy.Pensja) AS DECIMAL(18,2))
                        AS SrednieWynagrodzenie,
                    MIN(Pracownicy.Pensja) AS MinimalneWynagrodzenie,
                    MAX(Pracownicy.Pensja) AS MaksymalneWynagrodzenie
                FROM dbo.Stanowiska
                LEFT JOIN dbo.Pracownicy
                    ON Stanowiska.IdStanowiska = Pracownicy.IdStanowiska
                GROUP BY Stanowiska.IdStanowiska, Stanowiska.NazwaStanowiska
                ORDER BY SrednieWynagrodzenie DESC;";

            return WykonajRaport(zapytanie);
        }

        // =============================================
        // RAPORT 5: WARTOŚĆ WYPOSAŻENIA WEDŁUG TYPÓW
        // =============================================
        // Grupujemy urządzenia według typu, bez konieczności łączenia tabel.
        public DataTable PobierzWartoscSprzetuWedlugTypow()
        {
            string zapytanie = @"
                SELECT
                    Typ,
                    COUNT(*) AS LiczbaUrzadzen,
                    COUNT(Wartosc) AS LiczbaZnanychWartosci,
                    CAST(SUM(Wartosc) AS DECIMAL(18,2)) AS LacznaWartosc,
                    CAST(AVG(Wartosc) AS DECIMAL(18,2)) AS SredniaWartosc,
                    MIN(Wartosc) AS MinimalnaWartosc,
                    MAX(Wartosc) AS MaksymalnaWartosc
                FROM dbo.Sprzet
                GROUP BY Typ
                ORDER BY LacznaWartosc DESC;";

            return WykonajRaport(zapytanie);
        }

        // =============================================
        // RAPORT 6: AKTUALNE PRZYDZIAŁY SPRZĘTU
        // =============================================
        // Łączymy cztery tabele. Pusta data zwrotu oznacza aktywny przydział.
        public DataTable PobierzAktualnePrzydzialy()
        {
            string zapytanie = @"
                SELECT
                    Pracownicy.IdPracownika,
                    Pracownicy.Imie,
                    Pracownicy.Nazwisko,
                    Dzialy.NazwaDzialu,
                    Sprzet.IdSprzetu,
                    Sprzet.Nazwa AS NazwaSprzetu,
                    Sprzet.Typ,
                    Sprzet.NumerSeryjny,
                    Sprzet.Wartosc,
                    PrzydzialSprzetu.DataOd,
                    DATEDIFF(DAY, PrzydzialSprzetu.DataOd,
                        CAST(GETDATE() AS DATE)) AS LiczbaDniUzytkowania
                FROM dbo.PrzydzialSprzetu
                INNER JOIN dbo.Pracownicy
                    ON PrzydzialSprzetu.IdPracownika = Pracownicy.IdPracownika
                INNER JOIN dbo.Dzialy
                    ON Pracownicy.IdDzialu = Dzialy.IdDzialu
                INNER JOIN dbo.Sprzet
                    ON PrzydzialSprzetu.IdSprzetu = Sprzet.IdSprzetu
                WHERE PrzydzialSprzetu.DataDo IS NULL
                ORDER BY LiczbaDniUzytkowania DESC;";

            return WykonajRaport(zapytanie);
        }

        // =============================================
        // RAPORT 7: HISTORIA PRZYDZIAŁÓW SPRZĘTU
        // =============================================
        // ISNULL zastępuje brak daty zwrotu dzisiejszą datą tylko na potrzeby obliczeń.
        public DataTable PobierzHistoriePrzydzialow()
        {
            string zapytanie = @"
                SELECT
                    Pracownicy.IdPracownika,
                    Pracownicy.Imie,
                    Pracownicy.Nazwisko,
                    Dzialy.NazwaDzialu,
                    Sprzet.IdSprzetu,
                    Sprzet.Nazwa AS NazwaSprzetu,
                    Sprzet.Typ,
                    Sprzet.NumerSeryjny,
                    PrzydzialSprzetu.DataOd,
                    PrzydzialSprzetu.DataDo,
                    CASE
                        WHEN PrzydzialSprzetu.DataDo IS NULL THEN N'Aktywny'
                        ELSE N'Zakończony'
                    END AS StatusPrzydzialu,
                    DATEDIFF(DAY, PrzydzialSprzetu.DataOd,
                        ISNULL(PrzydzialSprzetu.DataDo, CAST(GETDATE() AS DATE)))
                        AS LiczbaDniUzytkowania
                FROM dbo.PrzydzialSprzetu
                INNER JOIN dbo.Pracownicy
                    ON PrzydzialSprzetu.IdPracownika = Pracownicy.IdPracownika
                INNER JOIN dbo.Dzialy
                    ON Pracownicy.IdDzialu = Dzialy.IdDzialu
                INNER JOIN dbo.Sprzet
                    ON PrzydzialSprzetu.IdSprzetu = Sprzet.IdSprzetu
                ORDER BY PrzydzialSprzetu.DataOd DESC,
                    PrzydzialSprzetu.IdSprzetu;";

            return WykonajRaport(zapytanie);
        }

        // =============================================
        // RAPORT 8: PRACOWNICY BEZ PRZYDZIELONEGO SPRZĘTU
        // =============================================
        // NOT EXISTS wybiera pracowników, którzy nie mają żadnego aktywnego przydziału.
        public DataTable PobierzPracownikowBezSprzetu()
        {
            string zapytanie = @"
                SELECT
                    Pracownicy.IdPracownika,
                    Pracownicy.Imie,
                    Pracownicy.Nazwisko,
                    Dzialy.NazwaDzialu,
                    Stanowiska.NazwaStanowiska
                FROM dbo.Pracownicy
                INNER JOIN dbo.Dzialy
                    ON Pracownicy.IdDzialu = Dzialy.IdDzialu
                INNER JOIN dbo.Stanowiska
                    ON Pracownicy.IdStanowiska = Stanowiska.IdStanowiska
                WHERE NOT EXISTS
                (
                    SELECT 1
                    FROM dbo.PrzydzialSprzetu
                    WHERE PrzydzialSprzetu.IdPracownika = Pracownicy.IdPracownika
                        AND PrzydzialSprzetu.DataDo IS NULL
                )
                ORDER BY Pracownicy.Nazwisko, Pracownicy.Imie;";

            return WykonajRaport(zapytanie);
        }

        // =============================================
        // RAPORT 9: WYNAGRODZENIA POWYŻEJ ŚREDNIEJ
        // =============================================
        // Podzapytanie oblicza średnią pensję firmy, z pominięciem wartości NULL.
        public DataTable PobierzWynagrodzeniaPowyzejSredniej()
        {
            string zapytanie = @"
                SELECT
                    Pracownicy.IdPracownika,
                    Pracownicy.Imie,
                    Pracownicy.Nazwisko,
                    Dzialy.NazwaDzialu,
                    Stanowiska.NazwaStanowiska,
                    Pracownicy.Pensja,
                    CAST((SELECT AVG(Pensja) FROM dbo.Pracownicy)
                        AS DECIMAL(18,2)) AS SredniaFirmy,
                    CAST(Pracownicy.Pensja -
                        (SELECT AVG(Pensja) FROM dbo.Pracownicy)
                        AS DECIMAL(18,2)) AS RoznicaOdSredniej
                FROM dbo.Pracownicy
                INNER JOIN dbo.Dzialy
                    ON Pracownicy.IdDzialu = Dzialy.IdDzialu
                INNER JOIN dbo.Stanowiska
                    ON Pracownicy.IdStanowiska = Stanowiska.IdStanowiska
                WHERE Pracownicy.Pensja >
                    (SELECT AVG(Pensja) FROM dbo.Pracownicy)
                ORDER BY Pracownicy.Pensja DESC;";

            return WykonajRaport(zapytanie);
        }

        // =============================================
        // RAPORT 10: DZIAŁY O OKREŚLONEJ LICZBIE PRACOWNIKÓW
        // =============================================
        // HAVING filtruje grupy po agregacji. Minimalna liczba jest parametrem SQL.
        public DataTable PobierzDzialyWedlugLiczbyPracownikow(int minimalnaLiczbaPracownikow)
        {
            // Nie dopuszczamy ujemnej liczby pracowników.
            if (minimalnaLiczbaPracownikow < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(minimalnaLiczbaPracownikow),
                    "Minimalna liczba pracowników nie może być ujemna.");
            }

            string zapytanie = @"
                SELECT
                    Dzialy.IdDzialu,
                    Dzialy.NazwaDzialu,
                    COUNT(Pracownicy.IdPracownika) AS LiczbaPracownikow
                FROM dbo.Dzialy
                LEFT JOIN dbo.Pracownicy
                    ON Dzialy.IdDzialu = Pracownicy.IdDzialu
                GROUP BY Dzialy.IdDzialu, Dzialy.NazwaDzialu
                HAVING COUNT(Pracownicy.IdPracownika) >= @MinimalnaLiczbaPracownikow
                ORDER BY LiczbaPracownikow DESC;";

            // Wartość z formularza przekazujemy jako parametr typu INT.
            // Nie wklejamy tekstu użytkownika do treści zapytania SQL.
            SqlParameter parametr = new SqlParameter(
                "@MinimalnaLiczbaPracownikow", SqlDbType.Int);
            parametr.Value = minimalnaLiczbaPracownikow;

            return WykonajRaport(zapytanie, parametr);
        }

        // =============================================
        // WSPÓLNA METODA WYKONYWANIA RAPORTÓW
        // =============================================

        // Metoda prywatna wykonuje zapytanie i zwraca tabelę danych.
        // Dzięki params można przekazać zero lub więcej parametrów SQL.
        // Stosujemy jeden mechanizm odczytu zamiast powtarzać kod 10 razy.
        private DataTable WykonajRaport(string zapytanie,
            params SqlParameter[] parametry)
        {
            // Tworzymy pustą tabelę w pamięci programu.
            DataTable tabela = new DataTable();

            // Bloki using zwalniają połączenie, polecenie i czytnik.
            using (SqlConnection polaczenie =
                polaczenieBazy.UtworzPolaczenie())
            {
                polaczenie.Open();

                using (SqlCommand polecenie =
                    new SqlCommand(zapytanie, polaczenie))
                {
                    // Dodajemy parametry, jeżeli raport ich wymaga.
                    foreach (SqlParameter parametr in parametry)
                    {
                        polecenie.Parameters.Add(parametr);
                    }

                    // Pobieramy wynik zapytania SELECT.
                    using (SqlDataReader czytnik = polecenie.ExecuteReader())
                    {
                        // Load odczytuje nazwy i typy kolumn oraz rekordy.
                        // SQL NULL pozostaje w tabeli jako DBNull.Value.
                        tabela.Load(czytnik);
                    }
                }
            }

            // Dane są już w pamięci, więc można zamknąć połączenie.
            // Widok WPF będzie mógł wyświetlić tabela.DefaultView.
            return tabela;
        }
    }
}

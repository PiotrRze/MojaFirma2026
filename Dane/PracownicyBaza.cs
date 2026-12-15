
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using MojaFirma2026.Modele;

namespace MojaFirma2026.Dane
{
    // Klasa odpowiada za wykonywanie operacji
    // na tabeli Pracownicy w bazie danych SQL Server.
    public class PracownicyBaza
    {
        // Tworzymy obiekt klasy odpowiedzialnej
        // za połączenie z bazą danych.
        private readonly PolaczenieBazy polaczenieBazy =
            new PolaczenieBazy();

        // =============================================
        // POBIERANIE PRACOWNIKÓW Z BAZY DANYCH
        // =============================================

        // Metoda pobiera wszystkich pracowników z bazy.
        // Zwraca listę pracowników wraz z nazwami
        // ich działów i stanowisk.
        public List<PracownikSzczegoly> PobierzPracownikow()
        {
            // Tworzymy pustą listę pracowników.
            List<PracownikSzczegoly> lista =
                new List<PracownikSzczegoly>();

            // Przygotowujemy zapytanie SQL.
            // JOIN pozwala połączyć trzy tabele.
            // Dzięki temu pobieramy również nazwy
            // działów i stanowisk pracowników.
            string zapytanie = @"
                SELECT
                    Pracownicy.IdPracownika,
                    Pracownicy.Imie,
                    Pracownicy.Nazwisko,
                    Pracownicy.DataUrodzenia,
                    Pracownicy.DataZatrudnienia,
                    Pracownicy.Pensja,
                    Pracownicy.Miasto,
                    Pracownicy.IdDzialu,
                    Dzialy.NazwaDzialu,
                    Pracownicy.IdStanowiska,
                    Stanowiska.NazwaStanowiska
                FROM dbo.Pracownicy
                JOIN dbo.Dzialy
                    ON Pracownicy.IdDzialu = Dzialy.IdDzialu
                JOIN dbo.Stanowiska
                    ON Pracownicy.IdStanowiska =
                       Stanowiska.IdStanowiska
                ORDER BY Pracownicy.IdPracownika;";

            // Tworzymy połączenie z bazą danych.
            using (SqlConnection polaczenie =
                polaczenieBazy.UtworzPolaczenie())
            {
                // Otwieramy połączenie z SQL Server.
                polaczenie.Open();

                // Tworzymy polecenie SQL.
                using (SqlCommand polecenie =
                    new SqlCommand(zapytanie, polaczenie))
                {
                    // Wykonujemy zapytanie SQL
                    // i przygotowujemy czytnik wyników.
                    using (SqlDataReader czytnik =
                        polecenie.ExecuteReader())
                    {
                        // Odczytujemy kolejne rekordy pracowników.
                        while (czytnik.Read())
                        {
                            // Tworzymy nowy obiekt pracownika.
                            PracownikSzczegoly pracownik =
                                new PracownikSzczegoly();

                            // Pobieramy podstawowe dane pracownika.
                            pracownik.IdPracownika =
                                czytnik.GetInt32(0);

                            pracownik.Imie =
                                czytnik.GetString(1);

                            pracownik.Nazwisko =
                                czytnik.GetString(2);

                            // Sprawdzamy, czy data urodzenia
                            // nie jest pusta w bazie danych.
                            if (czytnik.IsDBNull(3))
                            {
                                pracownik.DataUrodzenia = null;
                            }
                            else
                            {
                                pracownik.DataUrodzenia =
                                    czytnik.GetDateTime(3);
                            }

                            // Pobieramy datę zatrudnienia.
                            pracownik.DataZatrudnienia =
                                czytnik.GetDateTime(4);

                            // Sprawdzamy, czy pracownik
                            // ma podane wynagrodzenie.
                            if (czytnik.IsDBNull(5))
                            {
                                pracownik.Pensja = null;
                            }
                            else
                            {
                                pracownik.Pensja =
                                    czytnik.GetDecimal(5);
                            }

                            // Sprawdzamy, czy podano miasto.
                            if (czytnik.IsDBNull(6))
                            {
                                pracownik.Miasto = null;
                            }
                            else
                            {
                                pracownik.Miasto =
                                    czytnik.GetString(6);
                            }

                            // Pobieramy identyfikator i nazwę działu.
                            pracownik.IdDzialu =
                                czytnik.GetInt32(7);

                            pracownik.NazwaDzialu =
                                czytnik.GetString(8);

                            // Pobieramy identyfikator
                            // i nazwę stanowiska.
                            pracownik.IdStanowiska =
                                czytnik.GetInt32(9);

                            pracownik.NazwaStanowiska =
                                czytnik.GetString(10);

                            // Dodajemy pracownika do listy.
                            lista.Add(pracownik);
                        }
                    }
                }
            }

            // Zwracamy listę wszystkich pobranych pracowników.
            return lista;
        }

        // =============================================
        // DODAWANIE NOWEGO PRACOWNIKA
        // =============================================

        // Metoda dodaje nowego pracownika do bazy danych.
        // Przyjmuje obiekt klasy Pracownik, który zawiera
        // dane wprowadzone przez użytkownika w formularzu.
        public void DodajPracownika(Pracownik pracownik)
        {
            // Przygotowujemy zapytanie INSERT.
            // Nie podajemy IdPracownika, ponieważ SQL Server
            // automatycznie nadaje identyfikator.
            string zapytanie = @"
                INSERT INTO dbo.Pracownicy
                (
                    Imie,
                    Nazwisko,
                    DataUrodzenia,
                    DataZatrudnienia,
                    Pensja,
                    Miasto,
                    IdDzialu,
                    IdStanowiska
                )
                VALUES
                (
                    @Imie,
                    @Nazwisko,
                    @DataUrodzenia,
                    @DataZatrudnienia,
                    @Pensja,
                    @Miasto,
                    @IdDzialu,
                    @IdStanowiska
                );";

            // Tworzymy połączenie z bazą danych.
            using (SqlConnection polaczenie =
                polaczenieBazy.UtworzPolaczenie())
            {
                // Otwieramy połączenie z SQL Server.
                polaczenie.Open();

                // Tworzymy polecenie SQL.
                using (SqlCommand polecenie =
                    new SqlCommand(zapytanie, polaczenie))
                {
                    // Dodajemy parametry zapytania SQL.
                    // Dzięki parametrom nie musimy wpisywać
                    // danych użytkownika bezpośrednio do zapytania.
                    // Chroni nas to również przed SQL Injection.

                    // Przekazujemy imię pracownika.
                    // Maksymalna długość wynosi 50 znaków
                    // dla zwykłego tekstu używanego w formularzu.
                    polecenie.Parameters.Add(
                        "@Imie", SqlDbType.NVarChar, 50)
                        .Value = pracownik.Imie;

                    // Przekazujemy nazwisko pracownika.
                    polecenie.Parameters.Add(
                        "@Nazwisko", SqlDbType.NVarChar, 50)
                        .Value = pracownik.Nazwisko;

                    // Data urodzenia nie jest obowiązkowa.
                    // Jeżeli jej nie podano, zapisujemy NULL.
                    polecenie.Parameters.Add(
                        "@DataUrodzenia", SqlDbType.Date)
                        .Value =
                        (object?)pracownik.DataUrodzenia
                        ?? DBNull.Value;

                    // Przekazujemy obowiązkową datę zatrudnienia.
                    polecenie.Parameters.Add(
                        "@DataZatrudnienia", SqlDbType.Date)
                        .Value = pracownik.DataZatrudnienia;

                    // Tworzymy parametr wynagrodzenia.
                    // W bazie pensja posiada typ decimal(10,2).
                    SqlParameter parametrPensji =
                        polecenie.Parameters.Add(
                            "@Pensja", SqlDbType.Decimal);

                    // Ustawiamy maksymalnie 10 cyfr.
                    parametrPensji.Precision = 10;

                    // Ustawiamy dwa miejsca po przecinku.
                    parametrPensji.Scale = 2;

                    // Jeżeli nie podano pensji, zapisujemy NULL.
                    parametrPensji.Value =
                        (object?)pracownik.Pensja
                        ?? DBNull.Value;

                    // Miasto również nie jest obowiązkowe.
                    // Jeżeli nie zostało podane,
                    // zapisujemy w bazie wartość NULL.
                    polecenie.Parameters.Add(
                        "@Miasto", SqlDbType.NVarChar, 50)
                        .Value =
                        string.IsNullOrWhiteSpace(pracownik.Miasto)
                        ? DBNull.Value
                        : (object)pracownik.Miasto;

                    // Przekazujemy identyfikator wybranego działu.
                    polecenie.Parameters.Add(
                        "@IdDzialu", SqlDbType.Int)
                        .Value = pracownik.IdDzialu;

                    // Przekazujemy identyfikator stanowiska.
                    polecenie.Parameters.Add(
                        "@IdStanowiska", SqlDbType.Int)
                        .Value = pracownik.IdStanowiska;

                    // Wykonujemy polecenie INSERT.
                    // ExecuteNonQuery stosujemy do zapytań,
                    // które nie zwracają tabeli wyników.
                    polecenie.ExecuteNonQuery();
                }
            }

            // Po zakończeniu działania metody połączenie
            // zostaje automatycznie zamknięte dzięki using.
        }

        // =============================================
        // EDYCJA DANYCH PRACOWNIKA
        // =============================================

        // Metoda aktualizuje dane istniejącego pracownika.
        // Przyjmuje obiekt klasy Pracownik zawierający nowe dane.
        // Identyfikator wskazuje pracownika, którego chcemy edytować.
        public void EdytujPracownika(Pracownik pracownik)
        {
            // Przygotowujemy zapytanie SQL UPDATE.
            // Zmieniamy wszystkie dane poza identyfikatorem.
            // WHERE ogranicza aktualizację do jednego pracownika.
            string zapytanie = @"
                UPDATE dbo.Pracownicy
                SET
                    Imie = @Imie,
                    Nazwisko = @Nazwisko,
                    DataUrodzenia = @DataUrodzenia,
                    DataZatrudnienia = @DataZatrudnienia,
                    Pensja = @Pensja,
                    Miasto = @Miasto,
                    IdDzialu = @IdDzialu,
                    IdStanowiska = @IdStanowiska
                WHERE IdPracownika = @IdPracownika;";

            // Tworzymy połączenie z bazą danych.
            using (SqlConnection polaczenie =
                polaczenieBazy.UtworzPolaczenie())
            {
                // Otwieramy połączenie z SQL Server.
                polaczenie.Open();

                // Tworzymy polecenie SQL.
                using (SqlCommand polecenie =
                    new SqlCommand(zapytanie, polaczenie))
                {
                    // Dodajemy parametry zapytania SQL.
                    // Nie wstawiamy danych bezpośrednio do zapytania.

                    // Przekazujemy ID pracownika, którego edytujemy.
                    polecenie.Parameters.Add(
                        "@IdPracownika", SqlDbType.Int)
                        .Value = pracownik.IdPracownika;

                    // Przekazujemy nowe imię pracownika.
                    polecenie.Parameters.Add(
                        "@Imie", SqlDbType.NVarChar, 50)
                        .Value = pracownik.Imie;

                    // Przekazujemy nowe nazwisko pracownika.
                    polecenie.Parameters.Add(
                        "@Nazwisko", SqlDbType.NVarChar, 50)
                        .Value = pracownik.Nazwisko;

                    // Data urodzenia nie jest obowiązkowa.
                    // Jeżeli jej nie podano, zapisujemy NULL.
                    polecenie.Parameters.Add(
                        "@DataUrodzenia", SqlDbType.Date)
                        .Value =
                        (object?)pracownik.DataUrodzenia
                        ?? DBNull.Value;

                    // Przekazujemy obowiązkową datę zatrudnienia.
                    polecenie.Parameters.Add(
                        "@DataZatrudnienia", SqlDbType.Date)
                        .Value = pracownik.DataZatrudnienia;

                    // Tworzymy parametr wynagrodzenia.
                    // W bazie pensja posiada typ decimal(10,2).
                    SqlParameter parametrPensji =
                        polecenie.Parameters.Add(
                            "@Pensja", SqlDbType.Decimal);

                    // Ustawiamy łączną liczbę cyfr i miejsc po przecinku.
                    parametrPensji.Precision = 10;
                    parametrPensji.Scale = 2;

                    // Jeżeli nie podano pensji, zapisujemy NULL.
                    parametrPensji.Value =
                        (object?)pracownik.Pensja
                        ?? DBNull.Value;

                    // Przekazujemy miasto zamieszkania pracownika.
                    // Jeżeli pole jest puste, zapisujemy NULL.
                    polecenie.Parameters.Add(
                        "@Miasto", SqlDbType.NVarChar, 50)
                        .Value =
                        string.IsNullOrWhiteSpace(pracownik.Miasto)
                        ? DBNull.Value
                        : (object)pracownik.Miasto;

                    // Przekazujemy identyfikator wybranego działu.
                    polecenie.Parameters.Add(
                        "@IdDzialu", SqlDbType.Int)
                        .Value = pracownik.IdDzialu;

                    // Przekazujemy identyfikator stanowiska.
                    polecenie.Parameters.Add(
                        "@IdStanowiska", SqlDbType.Int)
                        .Value = pracownik.IdStanowiska;

                    // Wykonujemy UPDATE i pobieramy liczbę
                    // rekordów objętych aktualizacją.
                    int liczbaZmienionychRekordow =
                        polecenie.ExecuteNonQuery();

                    // Jeżeli nie znaleziono pracownika o podanym ID,
                    // zgłaszamy błąd zamiast informować o udanym zapisie.
                    if (liczbaZmienionychRekordow == 0)
                    {
                        throw new InvalidOperationException(
                            "Nie znaleziono pracownika do edycji.");
                    }
                }
            }

            // Using automatycznie zamyka połączenie
            // i zwalnia wykorzystane zasoby.
        }

        // =============================================
        // USUWANIE PRACOWNIKA Z BAZY DANYCH
        // =============================================

        // Metoda usuwa pracownika na podstawie jego identyfikatora.
        // Nie usuwa historii przydziałów sprzętu.
        public void UsunPracownika(int idPracownika)
        {
            // Sprawdzamy, czy istnieje choć jeden przydział sprzętu.
            // Uwzględniamy także zakończone przydziały (DataDo).
            string zapytanieSprawdzajace = @"
                SELECT COUNT(*)
                FROM dbo.PrzydzialSprzetu
                WHERE IdPracownika = @IdPracownika;";

            // Przygotowujemy polecenie DELETE.
            // WHERE ogranicza usuwanie do jednego pracownika.
            string zapytanieUsuwajace = @"
                DELETE FROM dbo.Pracownicy
                WHERE IdPracownika = @IdPracownika;";

            // Tworzymy i otwieramy połączenie z SQL Server.
            using (SqlConnection polaczenie =
                polaczenieBazy.UtworzPolaczenie())
            {
                polaczenie.Open();

                // Najpierw sprawdzamy powiązania pracownika.
                using (SqlCommand polecenieSprawdzajace =
                    new SqlCommand(zapytanieSprawdzajace, polaczenie))
                {
                    // Przekazujemy ID jako parametr zapytania SQL.
                    polecenieSprawdzajace.Parameters.Add(
                        "@IdPracownika", SqlDbType.Int)
                        .Value = idPracownika;

                    // ExecuteScalar zwraca jedną wartość: liczbę przydziałów.
                    int liczbaPrzydzialow = Convert.ToInt32(
                        polecenieSprawdzajace.ExecuteScalar());

                    // Jeżeli istnieją przydziały, przerywamy operację.
                    // Nie wykonujemy wtedy polecenia DELETE.
                    if (liczbaPrzydzialow > 0)
                    {
                        throw new InvalidOperationException(
                            "Nie można usunąć pracownika, ponieważ posiada " +
                            "powiązane rekordy przydziału sprzętu.");
                    }
                }

                // Jeżeli nie ma przydziałów, próbujemy usunąć pracownika.
                using (SqlCommand polecenieUsuwajace =
                    new SqlCommand(zapytanieUsuwajace, polaczenie))
                {
                    // Wskazujemy konkretnego pracownika do usunięcia.
                    polecenieUsuwajace.Parameters.Add(
                        "@IdPracownika", SqlDbType.Int)
                        .Value = idPracownika;

                    int liczbaUsunietychRekordow;

                    try
                    {
                        // ExecuteNonQuery wykonuje DELETE i zwraca
                        // liczbę rekordów objętych operacją.
                        liczbaUsunietychRekordow =
                            polecenieUsuwajace.ExecuteNonQuery();
                    }
                    catch (SqlException ex) when (ex.Number == 547)
                    {
                        // SQL Server może odrzucić DELETE ze względu
                        // na ograniczenie integralności (np. klucz obcy).
                        // To dodatkowa ochrona, gdy powiązanie powstanie
                        // po wykonaniu zapytania sprawdzającego.
                        throw new InvalidOperationException(
                            "Nie można usunąć pracownika, ponieważ " +
                            "operacja narusza ograniczenia bazy danych.", ex);
                    }

                    // Jeżeli rekord nie istnieje, zgłaszamy błąd.
                    // Nie informujemy użytkownika o udanym usunięciu.
                    if (liczbaUsunietychRekordow == 0)
                    {
                        throw new InvalidOperationException(
                            "Nie znaleziono pracownika do usunięcia.");
                    }
                }
            }

            // Using automatycznie zwalnia zasoby i zamyka połączenie.
        }

    }
}

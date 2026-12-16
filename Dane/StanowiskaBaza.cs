using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using MojaFirma2026.Modele;

namespace MojaFirma2026.Dane
{
    // Klasa odpowiada za wykonywanie operacji
    // na tabeli Stanowiska w bazie danych SQL Server.
    public class StanowiskaBaza
    {
        // Tworzymy obiekt klasy odpowiedzialnej
        // za połączenie z bazą danych.
        private readonly PolaczenieBazy polaczenieBazy =
            new PolaczenieBazy();

        // =============================================
        // POBIERANIE STANOWISK Z BAZY DANYCH
        // =============================================

        // Metoda pobiera wszystkie stanowiska pracy
        // wraz z liczbą przypisanych do nich pracowników.
        public List<StanowiskoSzczegoly> PobierzStanowiska()
        {
            // Tworzymy pustą listę stanowisk.
            List<StanowiskoSzczegoly> lista =
                new List<StanowiskoSzczegoly>();

            // Przygotowujemy zapytanie SQL.
            // LEFT JOIN pozwala pobrać również stanowiska,
            // do których nie przypisano pracowników.
            // COUNT oblicza liczbę pracowników.
            // GROUP BY grupuje wyniki według stanowisk.
            string zapytanie = @"
                SELECT
                    Stanowiska.IdStanowiska,
                    Stanowiska.NazwaStanowiska,
                    COUNT(Pracownicy.IdPracownika)
                        AS LiczbaPracownikow
                FROM dbo.Stanowiska
                LEFT JOIN dbo.Pracownicy
                    ON Stanowiska.IdStanowiska =
                       Pracownicy.IdStanowiska
                GROUP BY
                    Stanowiska.IdStanowiska,
                    Stanowiska.NazwaStanowiska
                ORDER BY Stanowiska.IdStanowiska;";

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
                    // Wykonujemy zapytanie SELECT
                    // i przygotowujemy czytnik wyników.
                    using (SqlDataReader czytnik =
                        polecenie.ExecuteReader())
                    {
                        // Odczytujemy kolejne rekordy.
                        while (czytnik.Read())
                        {
                            // Tworzymy nowy obiekt stanowiska.
                            StanowiskoSzczegoly stanowisko =
                                new StanowiskoSzczegoly();

                            // Pobieramy identyfikator stanowiska.
                            stanowisko.IdStanowiska =
                                czytnik.GetInt32(0);

                            // Pobieramy nazwę stanowiska.
                            stanowisko.NazwaStanowiska =
                                czytnik.GetString(1);

                            // Pobieramy obliczoną przez SQL
                            // liczbę pracowników stanowiska.
                            stanowisko.LiczbaPracownikow =
                                czytnik.GetInt32(2);

                            // Dodajemy stanowisko do listy.
                            lista.Add(stanowisko);
                        }
                    }
                }
            }

            // Zwracamy listę wszystkich stanowisk
            // wraz z liczbą ich pracowników.
            return lista;
        }

        // =============================================
        // DODAWANIE NOWEGO STANOWISKA
        // =============================================

        // Metoda dodaje nowe stanowisko do bazy danych.
        // Przyjmuje obiekt klasy Stanowisko zawierający
        // nazwę wprowadzoną przez użytkownika.
        public void DodajStanowisko(Stanowisko stanowisko)
        {
            // Sprawdzamy, czy podano nazwę stanowiska.
            if (string.IsNullOrWhiteSpace(stanowisko.NazwaStanowiska))
            {
                throw new ArgumentException(
                    "Należy podać nazwę stanowiska.");
            }

            // Usuwamy zbędne spacje z początku
            // oraz końca nazwy stanowiska.
            string nazwaStanowiska = stanowisko.NazwaStanowiska.Trim();

            // Sprawdzamy maksymalną długość nazwy.
            // W bazie danych ma ona typ nvarchar(50).
            if (nazwaStanowiska.Length > 50)
            {
                throw new ArgumentException(
                    "Nazwa stanowiska może mieć maksymalnie 50 znaków.");
            }

            // Tworzymy połączenie z bazą danych.
            using (SqlConnection polaczenie =
                polaczenieBazy.UtworzPolaczenie())
            {
                // Otwieramy połączenie z SQL Server.
                polaczenie.Open();

                // Przygotowujemy zapytanie dodające stanowisko.
                // NOT EXISTS sprawdza, czy stanowisko o takiej
                // nazwie nie znajduje się już w bazie.
                // Blokady ograniczają ryzyko jednoczesnego
                // dodania dwóch stanowisk o tej samej nazwie.
                string zapytanie = @"
                    INSERT INTO dbo.Stanowiska (NazwaStanowiska)
                    SELECT @NazwaStanowiska
                    WHERE NOT EXISTS
                    (
                        SELECT 1
                        FROM dbo.Stanowiska
                            WITH (UPDLOCK, HOLDLOCK)
                        WHERE NazwaStanowiska = @NazwaStanowiska
                    );";

                // Tworzymy polecenie SQL.
                using (SqlCommand polecenie =
                    new SqlCommand(zapytanie, polaczenie))
                {
                    // Przekazujemy nazwę stanowiska jako parametr.
                    // Parametry chronią przed SQL Injection.
                    polecenie.Parameters.Add(
                        "@NazwaStanowiska", SqlDbType.NVarChar, 50)
                        .Value = nazwaStanowiska;

                    // Wykonujemy polecenie INSERT.
                    // Pobieramy liczbę dodanych rekordów.
                    int liczbaDodanychRekordow =
                        polecenie.ExecuteNonQuery();

                    // Jeżeli nie dodano żadnego rekordu,
                    // stanowisko o tej nazwie już istnieje.
                    if (liczbaDodanychRekordow == 0)
                    {
                        throw new InvalidOperationException(
                            "Stanowisko o podanej nazwie już istnieje.");
                    }
                }
            }

            // Po zakończeniu działania metody połączenie
            // zostaje automatycznie zamknięte dzięki using.
        }

        // =============================================
        // EDYTOWANIE ISTNIEJĄCEGO STANOWISKA
        // =============================================

        // Metoda zmienia nazwę istniejącego stanowiska.
        // IdStanowiska wskazuje rekord, który chcemy zaktualizować.
        // Nie zmieniamy klucza głównego ani przypisań pracowników.
        public void EdytujStanowisko(Stanowisko stanowisko)
        {
            // Sprawdzamy, czy podano nazwę stanowiska.
            if (string.IsNullOrWhiteSpace(stanowisko.NazwaStanowiska))
            {
                throw new ArgumentException(
                    "Należy podać nazwę stanowiska.");
            }

            // Usuwamy zbędne spacje z początku i końca nazwy.
            string nazwaStanowiska = stanowisko.NazwaStanowiska.Trim();

            // Sprawdzamy długość zgodnie z typem nvarchar(50).
            if (nazwaStanowiska.Length > 50)
            {
                throw new ArgumentException(
                    "Nazwa stanowiska może mieć maksymalnie 50 znaków.");
            }

            // Przygotowujemy zapytanie UPDATE.
            // WHERE ogranicza aktualizację do jednego stanowiska.
            // NOT EXISTS sprawdza, czy inne stanowisko nie ma tej nazwy.
            // Warunek <> pomija aktualnie edytowane stanowisko,
            // aby można było zapisać również jego dotychczasową nazwę.
            // UPDLOCK i HOLDLOCK ograniczają ryzyko równoczesnych zmian.
            string zapytanie = @"
                UPDATE dbo.Stanowiska
                SET NazwaStanowiska = @NazwaStanowiska
                WHERE IdStanowiska = @IdStanowiska
                    AND NOT EXISTS
                    (
                        SELECT 1
                        FROM dbo.Stanowiska WITH (UPDLOCK, HOLDLOCK)
                        WHERE NazwaStanowiska = @NazwaStanowiska
                            AND IdStanowiska <> @IdStanowiska
                    );";

            // Tworzymy i otwieramy połączenie z bazą danych.
            using (SqlConnection polaczenie =
                polaczenieBazy.UtworzPolaczenie())
            {
                polaczenie.Open();

                // Tworzymy polecenie SQL.
                using (SqlCommand polecenie =
                    new SqlCommand(zapytanie, polaczenie))
                {
                    // Przekazujemy nową nazwę jako parametr.
                    polecenie.Parameters.Add(
                        "@NazwaStanowiska", SqlDbType.NVarChar, 50)
                        .Value = nazwaStanowiska;

                    // Przekazujemy identyfikator edytowanego stanowiska.
                    polecenie.Parameters.Add(
                        "@IdStanowiska", SqlDbType.Int)
                        .Value = stanowisko.IdStanowiska;

                    // Wykonujemy UPDATE i odczytujemy liczbę
                    // rekordów objętych aktualizacją.
                    int liczbaZmienionychRekordow =
                        polecenie.ExecuteNonQuery();

                    // Brak aktualizacji oznacza, że stanowisko nie istnieje
                    // lub inne stanowisko ma już podaną nazwę.
                    if (liczbaZmienionychRekordow == 0)
                    {
                        throw new InvalidOperationException(
                            "Nie zapisano zmian. Stanowisko nie istnieje " +
                            "lub inne stanowisko ma już podaną nazwę.");
                    }
                }
            }

            // Using automatycznie zwalnia wykorzystane zasoby.
        }

        // =============================================
        // USUWANIE STANOWISKA Z BAZY DANYCH
        // =============================================

        // Metoda usuwa stanowisko o podanym identyfikatorze.
        // Stanowiska przypisanego do pracowników nie wolno usunąć.
        public void UsunStanowisko(int idStanowiska)
        {
            // Sprawdzamy aktualną liczbę pracowników stanowiska.
            // Dane w tabeli programu mogą być już nieaktualne.
            string zapytanieSprawdzajace = @"
                SELECT COUNT(*)
                FROM dbo.Pracownicy
                WHERE IdStanowiska = @IdStanowiska;";

            // WHERE ogranicza usuwanie do konkretnego stanowiska.
            // Klucz obcy w bazie dodatkowo chroni przypisania.
            string zapytanieUsuwajace = @"
                DELETE FROM dbo.Stanowiska
                WHERE IdStanowiska = @IdStanowiska;";

            // Tworzymy i otwieramy połączenie z SQL Server.
            using (SqlConnection polaczenie =
                polaczenieBazy.UtworzPolaczenie())
            {
                polaczenie.Open();

                // Najpierw sprawdzamy powiązania z pracownikami.
                using (SqlCommand polecenieSprawdzajace =
                    new SqlCommand(zapytanieSprawdzajace, polaczenie))
                {
                    // Identyfikator przekazujemy jako parametr SQL.
                    polecenieSprawdzajace.Parameters.Add(
                        "@IdStanowiska", SqlDbType.Int)
                        .Value = idStanowiska;

                    // ExecuteScalar zwraca jedną wartość: liczbę pracowników.
                    int liczbaPracownikow = Convert.ToInt32(
                        polecenieSprawdzajace.ExecuteScalar());

                    // Jeżeli stanowisko ma pracowników, zgłaszamy błąd
                    // i kończymy metodę bez wykonywania DELETE.
                    if (liczbaPracownikow > 0)
                    {
                        throw new InvalidOperationException(
                            "Nie można usunąć stanowiska, ponieważ ma " +
                            "przypisanych pracowników (" +
                            liczbaPracownikow + ").");
                    }
                }

                // Jeżeli stanowisko nie ma pracowników,
                // próbujemy usunąć jego rekord z bazy danych.
                using (SqlCommand polecenieUsuwajace =
                    new SqlCommand(zapytanieUsuwajace, polaczenie))
                {
                    // Przekazujemy ID konkretnego stanowiska.
                    polecenieUsuwajace.Parameters.Add(
                        "@IdStanowiska", SqlDbType.Int)
                        .Value = idStanowiska;

                    int liczbaUsunietychRekordow;

                    try
                    {
                        // ExecuteNonQuery zwraca liczbę usuniętych rekordów.
                        liczbaUsunietychRekordow =
                            polecenieUsuwajace.ExecuteNonQuery();
                    }
                    catch (SqlException ex) when (ex.Number == 547)
                    {
                        // Klucz obcy bez usuwania kaskadowego chroni dane
                        // także wtedy, gdy po SELECT COUNT(*) inny użytkownik
                        // przypisze pracownika do tego stanowiska.
                        throw new InvalidOperationException(
                            "Nie można usunąć stanowiska, ponieważ " +
                            "operacja narusza ograniczenia bazy danych.", ex);
                    }

                    // Jeżeli nie usunięto rekordu, stanowisko już nie istnieje.
                    if (liczbaUsunietychRekordow == 0)
                    {
                        throw new InvalidOperationException(
                            "Nie znaleziono stanowiska do usunięcia.");
                    }
                }
            }

            // Using automatycznie zamyka połączenie i zwalnia zasoby.
        }
    }
}

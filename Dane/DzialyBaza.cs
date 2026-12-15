using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using MojaFirma2026.Modele;

namespace MojaFirma2026.Dane
{
    // Klasa odpowiada za wykonywanie operacji
    // na tabeli Dzialy w bazie danych SQL Server.
    public class DzialyBaza
    {
        // Tworzymy obiekt klasy odpowiedzialnej
        // za połączenie z bazą danych.
        private readonly PolaczenieBazy polaczenieBazy =
            new PolaczenieBazy();

        // =============================================
        // POBIERANIE DZIAŁÓW Z BAZY DANYCH
        // =============================================

        // Metoda pobiera wszystkie działy przedsiębiorstwa
        // wraz z liczbą przypisanych do nich pracowników.
        public List<DzialSzczegoly> PobierzDzialy()
        {
            // Tworzymy pustą listę działów.
            List<DzialSzczegoly> lista =
                new List<DzialSzczegoly>();

            // Przygotowujemy zapytanie SQL.
            // LEFT JOIN pozwala pobrać również działy,
            // do których nie przypisano pracowników.
            // COUNT oblicza liczbę pracowników.
            // GROUP BY grupuje wyniki według działów.
            string zapytanie = @"
                SELECT
                    Dzialy.IdDzialu,
                    Dzialy.NazwaDzialu,
                    COUNT(Pracownicy.IdPracownika)
                        AS LiczbaPracownikow
                FROM dbo.Dzialy
                LEFT JOIN dbo.Pracownicy
                    ON Dzialy.IdDzialu =
                       Pracownicy.IdDzialu
                GROUP BY
                    Dzialy.IdDzialu,
                    Dzialy.NazwaDzialu
                ORDER BY Dzialy.IdDzialu;";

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
                            // Tworzymy nowy obiekt działu.
                            DzialSzczegoly dzial =
                                new DzialSzczegoly();

                            // Pobieramy identyfikator działu.
                            dzial.IdDzialu =
                                czytnik.GetInt32(0);

                            // Pobieramy nazwę działu.
                            dzial.NazwaDzialu =
                                czytnik.GetString(1);

                            // Pobieramy obliczoną przez SQL
                            // liczbę pracowników działu.
                            dzial.LiczbaPracownikow =
                                czytnik.GetInt32(2);

                            // Dodajemy dział do listy.
                            lista.Add(dzial);
                        }
                    }
                }
            }

            // Zwracamy listę wszystkich działów
            // wraz z liczbą ich pracowników.
            return lista;
        }

        // =============================================
        // DODAWANIE NOWEGO DZIAŁU
        // =============================================

        // Metoda dodaje nowy dział do bazy danych.
        // Przyjmuje obiekt klasy Dzial zawierający
        // nazwę wprowadzoną przez użytkownika.
        public void DodajDzial(Dzial dzial)
        {
            // Sprawdzamy, czy podano nazwę działu.
            if (string.IsNullOrWhiteSpace(dzial.NazwaDzialu))
            {
                throw new ArgumentException(
                    "Należy podać nazwę działu.");
            }

            // Usuwamy zbędne spacje z początku
            // oraz końca nazwy działu.
            string nazwaDzialu = dzial.NazwaDzialu.Trim();

            // Sprawdzamy maksymalną długość nazwy.
            // W bazie danych ma ona typ nvarchar(50).
            if (nazwaDzialu.Length > 50)
            {
                throw new ArgumentException(
                    "Nazwa działu może mieć maksymalnie 50 znaków.");
            }

            // Tworzymy połączenie z bazą danych.
            using (SqlConnection polaczenie =
                polaczenieBazy.UtworzPolaczenie())
            {
                // Otwieramy połączenie z SQL Server.
                polaczenie.Open();

                // Przygotowujemy zapytanie dodające dział.
                // NOT EXISTS sprawdza, czy dział o takiej
                // nazwie nie znajduje się już w bazie.
                // Blokady ograniczają ryzyko jednoczesnego
                // dodania dwóch działów o tej samej nazwie.
                string zapytanie = @"
                    INSERT INTO dbo.Dzialy (NazwaDzialu)
                    SELECT @NazwaDzialu
                    WHERE NOT EXISTS
                    (
                        SELECT 1
                        FROM dbo.Dzialy
                            WITH (UPDLOCK, HOLDLOCK)
                        WHERE NazwaDzialu = @NazwaDzialu
                    );";

                // Tworzymy polecenie SQL.
                using (SqlCommand polecenie =
                    new SqlCommand(zapytanie, polaczenie))
                {
                    // Przekazujemy nazwę działu jako parametr.
                    // Parametry chronią przed SQL Injection.
                    polecenie.Parameters.Add(
                        "@NazwaDzialu", SqlDbType.NVarChar, 50)
                        .Value = nazwaDzialu;

                    // Wykonujemy polecenie INSERT.
                    // Pobieramy liczbę dodanych rekordów.
                    int liczbaDodanychRekordow =
                        polecenie.ExecuteNonQuery();

                    // Jeżeli nie dodano żadnego rekordu,
                    // dział o tej nazwie już istnieje.
                    if (liczbaDodanychRekordow == 0)
                    {
                        throw new InvalidOperationException(
                            "Dział o podanej nazwie już istnieje.");
                    }
                }
            }

            // Po zakończeniu działania metody połączenie
            // zostaje automatycznie zamknięte dzięki using.
        }

        // =============================================
        // EDYTOWANIE ISTNIEJĄCEGO DZIAŁU
        // =============================================

        // Metoda zmienia nazwę istniejącego działu.
        // IdDzialu wskazuje rekord, który chcemy zaktualizować.
        // Nie zmieniamy klucza głównego ani przypisań pracowników.
        public void EdytujDzial(Dzial dzial)
        {
            // Sprawdzamy, czy podano nazwę działu.
            if (string.IsNullOrWhiteSpace(dzial.NazwaDzialu))
            {
                throw new ArgumentException(
                    "Należy podać nazwę działu.");
            }

            // Usuwamy zbędne spacje z początku i końca nazwy.
            string nazwaDzialu = dzial.NazwaDzialu.Trim();

            // Sprawdzamy długość zgodnie z typem nvarchar(50).
            if (nazwaDzialu.Length > 50)
            {
                throw new ArgumentException(
                    "Nazwa działu może mieć maksymalnie 50 znaków.");
            }

            // Przygotowujemy zapytanie UPDATE.
            // WHERE ogranicza aktualizację do jednego działu.
            // NOT EXISTS sprawdza, czy inny dział nie ma tej nazwy.
            // Warunek <> pomija aktualnie edytowany dział,
            // aby można było również zapisać jego dotychczasową nazwę.
            // UPDLOCK i HOLDLOCK ograniczają ryzyko równoczesnych zmian.
            string zapytanie = @"
                UPDATE dbo.Dzialy
                SET NazwaDzialu = @NazwaDzialu
                WHERE IdDzialu = @IdDzialu
                    AND NOT EXISTS
                    (
                        SELECT 1
                        FROM dbo.Dzialy WITH (UPDLOCK, HOLDLOCK)
                        WHERE NazwaDzialu = @NazwaDzialu
                            AND IdDzialu <> @IdDzialu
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
                        "@NazwaDzialu", SqlDbType.NVarChar, 50)
                        .Value = nazwaDzialu;

                    // Przekazujemy identyfikator edytowanego działu.
                    polecenie.Parameters.Add(
                        "@IdDzialu", SqlDbType.Int)
                        .Value = dzial.IdDzialu;

                    // Wykonujemy UPDATE i odczytujemy liczbę
                    // rekordów objętych aktualizacją.
                    int liczbaZmienionychRekordow =
                        polecenie.ExecuteNonQuery();

                    // Brak aktualizacji oznacza, że dział nie istnieje
                    // lub inny dział ma już podaną nazwę.
                    if (liczbaZmienionychRekordow == 0)
                    {
                        throw new InvalidOperationException(
                            "Nie zapisano zmian. Dział nie istnieje " +
                            "lub inny dział ma już podaną nazwę.");
                    }
                }
            }

            // Using automatycznie zwalnia wykorzystane zasoby.
        }

        // =============================================
        // USUWANIE DZIAŁU Z BAZY DANYCH
        // =============================================

        // Metoda usuwa dział na podstawie jego identyfikatora.
        // Dział posiadający pracowników nie może zostać usunięty.
        public void UsunDzial(int idDzialu)
        {
            // Sprawdzamy aktualną liczbę pracowników działu.
            // Nie korzystamy z liczby wyświetlanej w tabeli,
            // ponieważ w międzyczasie dane mogły się zmienić.
            string zapytanieSprawdzajace = @"
                SELECT COUNT(*)
                FROM dbo.Pracownicy
                WHERE IdDzialu = @IdDzialu;";

            // WHERE ogranicza usuwanie do jednego działu.
            string zapytanieUsuwajace = @"
                DELETE FROM dbo.Dzialy
                WHERE IdDzialu = @IdDzialu;";

            // Tworzymy połączenie z bazą danych.
            using (SqlConnection polaczenie =
                polaczenieBazy.UtworzPolaczenie())
            {
                // Otwieramy połączenie z SQL Server.
                polaczenie.Open();

                // Najpierw sprawdzamy powiązania działu.
                using (SqlCommand polecenieSprawdzajace =
                    new SqlCommand(zapytanieSprawdzajace, polaczenie))
                {
                    // Przekazujemy identyfikator działu jako parametr.
                    polecenieSprawdzajace.Parameters.Add(
                        "@IdDzialu", SqlDbType.Int)
                        .Value = idDzialu;

                    // ExecuteScalar zwraca jedną wartość,
                    // czyli liczbę pracowników przypisanych do działu.
                    int liczbaPracownikow = Convert.ToInt32(
                        polecenieSprawdzajace.ExecuteScalar());

                    // Jeżeli dział ma pracowników, kończymy metodę
                    // zgłoszeniem błędu bez wykonywania DELETE.
                    if (liczbaPracownikow > 0)
                    {
                        throw new InvalidOperationException(
                            "Nie można usunąć działu, ponieważ ma " +
                            "przypisanych pracowników (" +
                            liczbaPracownikow + ").");
                    }
                }

                // Jeżeli dział nie ma pracowników,
                // próbujemy usunąć jego rekord z bazy danych.
                using (SqlCommand polecenieUsuwajace =
                    new SqlCommand(zapytanieUsuwajace, polaczenie))
                {
                    // Przekazujemy ID konkretnego działu.
                    polecenieUsuwajace.Parameters.Add(
                        "@IdDzialu", SqlDbType.Int)
                        .Value = idDzialu;

                    int liczbaUsunietychRekordow;

                    try
                    {
                        // Wykonujemy DELETE i pobieramy liczbę
                        // rekordów objętych operacją.
                        liczbaUsunietychRekordow =
                            polecenieUsuwajace.ExecuteNonQuery();
                    }
                    catch (SqlException ex) when (ex.Number == 547)
                    {
                        // Klucz obcy w bazie stanowi dodatkowe
                        // zabezpieczenie, np. gdy pracownika przypisano
                        // do działu po wykonaniu SELECT COUNT(*).
                        throw new InvalidOperationException(
                            "Nie można usunąć działu, ponieważ " +
                            "operacja narusza ograniczenia bazy danych.", ex);
                    }

                    // Brak usuniętego rekordu oznacza, że dział
                    // o podanym identyfikatorze już nie istnieje.
                    if (liczbaUsunietychRekordow == 0)
                    {
                        throw new InvalidOperationException(
                            "Nie znaleziono działu do usunięcia.");
                    }
                }
            }

            // Using automatycznie zamyka połączenie z bazą
            // oraz zwalnia wszystkie wykorzystane zasoby.
        }
    }
}

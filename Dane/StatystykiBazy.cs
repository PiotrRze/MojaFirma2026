
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using MojaFirma2026.Modele;

namespace MojaFirma2026.Dane
{
    // Klasa odpowiada za pobieranie statystyk z bazy danych.
    // Pobrane dane wykorzystujemy na pulpicie głównym programu.
    public class StatystykiBazy
    {
        // Tworzymy obiekt klasy odpowiedzialnej za połączenie z bazą.
        private readonly PolaczenieBazy polaczenieBazy =
            new PolaczenieBazy();

        // =============================================
        // POBIERANIE LICZB DO KAFELKÓW
        // =============================================

        // Metoda pobiera liczbę wszystkich pracowników.
        public int PobierzLiczbePracownikow()
        {
            // Zliczamy wszystkie rekordy w tabeli Pracownicy.
            return PobierzLiczbe("SELECT COUNT(*) FROM dbo.Pracownicy");
        }

        // Metoda pobiera liczbę wszystkich działów firmy.
        public int PobierzLiczbeDzialow()
        {
            // Zliczamy rekordy w tabeli Dzialy.
            return PobierzLiczbe("SELECT COUNT(*) FROM dbo.Dzialy");
        }

        // Metoda pobiera liczbę wszystkich stanowisk pracy.
        public int PobierzLiczbeStanowisk()
        {
            // Zliczamy rekordy w tabeli Stanowiska.
            return PobierzLiczbe("SELECT COUNT(*) FROM dbo.Stanowiska");
        }

        // Metoda pobiera liczbę urządzeń i sprzętu firmowego.
        public int PobierzLiczbeSprzetu()
        {
            // Zliczamy rekordy w tabeli Sprzet.
            return PobierzLiczbe("SELECT COUNT(*) FROM dbo.Sprzet");
        }

        // Wspólna metoda wykonująca zapytanie SQL.
        // Dzięki niej nie musimy powtarzać kodu w każdej metodzie.
        // Przyjmuje zapytanie SQL i zwraca otrzymaną liczbę.
        private int PobierzLiczbe(string zapytanie)
        {
            // Tworzymy nowe połączenie z bazą danych.
            using (SqlConnection polaczenie =
                polaczenieBazy.UtworzPolaczenie())
            {
                // Otwieramy połączenie z SQL Server.
                polaczenie.Open();

                // Tworzymy polecenie SQL, które chcemy wykonać.
                using (SqlCommand polecenie =
                    new SqlCommand(zapytanie, polaczenie))
                {
                    // ExecuteScalar pobiera jedną wartość
                    // z wyniku zapytania SQL.
                    object? wynik = polecenie.ExecuteScalar();

                    // Zamieniamy wynik na liczbę całkowitą.
                    int liczba = Convert.ToInt32(wynik);

                    // Zwracamy otrzymaną liczbę.
                    return liczba;
                }

                // Using automatycznie zamyka połączenie
                // i zwalnia wykorzystane zasoby.
            }
        }

        // =============================================
        // POBIERANIE DANYCH DO WYKRESU
        // =============================================

        // Metoda pobiera liczbę pracowników w każdym dziale.
        // Wynik zapisujemy w liście obiektów StatystykaDzialu.
        // Dane wykorzystamy do wyświetlenia wykresu.
        public List<StatystykaDzialu> PobierzPracownikowWedlugDzialow()
        {
            // Tworzymy pustą listę, do której będziemy dodawać
            // kolejne działy wraz z liczbą pracowników.
            List<StatystykaDzialu> lista =
                new List<StatystykaDzialu>();

            // Przygotowujemy zapytanie SQL.
            // LEFT JOIN pozwala wyświetlić również działy,
            // do których nie przypisano żadnego pracownika.
            // GROUP BY grupuje pracowników według działów.
            // COUNT zlicza pracowników w każdym dziale.
            string zapytanie = @"
                SELECT Dzialy.NazwaDzialu,
                       COUNT(Pracownicy.IdPracownika)
                           AS LiczbaPracownikow
                FROM dbo.Dzialy
                LEFT JOIN dbo.Pracownicy
                ON Dzialy.IdDzialu = Pracownicy.IdDzialu
                GROUP BY Dzialy.IdDzialu, Dzialy.NazwaDzialu
                ORDER BY Dzialy.IdDzialu;";

            // Tworzymy połączenie z bazą danych.
            using (SqlConnection polaczenie =
                polaczenieBazy.UtworzPolaczenie())
            {
                // Otwieramy połączenie.
                polaczenie.Open();

                // Tworzymy polecenie SQL.
                using (SqlCommand polecenie =
                    new SqlCommand(zapytanie, polaczenie))
                {
                    // ExecuteReader pozwala odczytać wiele
                    // wierszy zwróconych przez zapytanie SQL.
                    using (SqlDataReader czytnik =
                        polecenie.ExecuteReader())
                    {
                        // Pętla odczytuje kolejne wiersze
                        // aż do zakończenia wyników zapytania.
                        while (czytnik.Read())
                        {
                            // Pobieramy nazwę działu
                            // z pierwszej kolumny wyniku.
                            string nazwaDzialu =
                                czytnik.GetString(0);

                            // Pobieramy liczbę pracowników
                            // z drugiej kolumny wyniku.
                            int liczbaPracownikow =
                                czytnik.GetInt32(1);

                            // Tworzymy nowy obiekt klasy
                            // StatystykaDzialu.
                            StatystykaDzialu statystyka =
                                new StatystykaDzialu(
                                    nazwaDzialu,
                                    liczbaPracownikow);

                            // Dodajemy utworzony obiekt do listy.
                            lista.Add(statystyka);
                        }
                    }
                }
            }

            // Zwracamy listę zawierającą wszystkie działy
            // wraz z liczbą zatrudnionych pracowników.
            return lista;
        }

        // =============================================
        // POBIERANIE OSTATNIO DODANYCH PRACOWNIKÓW
        // =============================================

        // Metoda pobiera pięciu pracowników
        // posiadających najwyższe identyfikatory.
        // Przyjmujemy, że są to ostatnio dodani pracownicy.
        public List<OstatniPracownik> PobierzOstatnichPracownikow()
        {
            // Tworzymy pustą listę pracowników.
            // Do tej listy będziemy dodawać dane pobrane z SQL.
            List<OstatniPracownik> lista =
                new List<OstatniPracownik>();

            // Przygotowujemy zapytanie SQL.
            // TOP 5 ogranicza wynik do pięciu rekordów.
            // JOIN łączy pracowników z tabelą działów.
            // DESC sortuje identyfikatory od największego.
            string zapytanie = @"
                SELECT TOP 5
                    Pracownicy.IdPracownika,
                    Pracownicy.Imie,
                    Pracownicy.Nazwisko,
                    Dzialy.NazwaDzialu
                FROM dbo.Pracownicy
                JOIN dbo.Dzialy
                    ON Pracownicy.IdDzialu = Dzialy.IdDzialu
                ORDER BY Pracownicy.IdPracownika DESC;";

            // Tworzymy nowe połączenie z bazą danych.
            using (SqlConnection polaczenie =
                polaczenieBazy.UtworzPolaczenie())
            {
                // Otwieramy połączenie z SQL Server.
                polaczenie.Open();

                // Tworzymy polecenie SQL.
                using (SqlCommand polecenie =
                    new SqlCommand(zapytanie, polaczenie))
                {
                    // Wykonujemy zapytanie i odczytujemy wyniki.
                    using (SqlDataReader czytnik =
                        polecenie.ExecuteReader())
                    {
                        // Odczytujemy kolejnych pracowników.
                        // Pętla kończy się, gdy nie ma już wyników.
                        while (czytnik.Read())
                        {
                            // Pobieramy identyfikator pracownika
                            // z pierwszej kolumny.
                            int idPracownika =
                                czytnik.GetInt32(0);

                            // Pobieramy imię z drugiej kolumny.
                            string imie =
                                czytnik.GetString(1);

                            // Pobieramy nazwisko z trzeciej kolumny.
                            string nazwisko =
                                czytnik.GetString(2);

                            // Pobieramy nazwę działu
                            // z czwartej kolumny.
                            string nazwaDzialu =
                                czytnik.GetString(3);

                            // Tworzymy nowy obiekt pracownika.
                            // Przekazujemy pobrane dane do konstruktora.
                            OstatniPracownik pracownik =
                                new OstatniPracownik(
                                    idPracownika,
                                    imie,
                                    nazwisko,
                                    nazwaDzialu);

                            // Dodajemy pracownika do listy.
                            lista.Add(pracownik);
                        }
                    }
                }
            }

            // Zwracamy listę pobranych pracowników.
            // Wykorzystamy ją do wyświetlenia tabeli na pulpicie.
            return lista;
        }
    }
}

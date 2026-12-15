
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using MojaFirma2026.Modele;

namespace MojaFirma2026.Dane
{
    // Klasa odpowiada za pobieranie danych słownikowych z bazy.
    // Są to między innymi działy oraz stanowiska pracy.
    // Pobrane dane wykorzystamy w listach rozwijanych formularzy.
    public class SlownikiBaza
    {
        // Tworzymy obiekt klasy odpowiedzialnej
        // za połączenie z bazą danych SQL Server.
        private readonly PolaczenieBazy polaczenieBazy =
            new PolaczenieBazy();

        // =============================================
        // POBIERANIE DZIAŁÓW
        // =============================================

        // Metoda pobiera wszystkie działy przedsiębiorstwa.
        // Zwraca listę obiektów klasy Dzial.
        public List<Dzial> PobierzDzialy()
        {
            // Tworzymy pustą listę działów.
            List<Dzial> lista = new List<Dzial>();

            // Przygotowujemy zapytanie SQL.
            // Pobieramy identyfikator oraz nazwę działu.
            // ORDER BY sortuje działy alfabetycznie.
            string zapytanie = @"
                SELECT IdDzialu, NazwaDzialu
                FROM dbo.Dzialy
                ORDER BY NazwaDzialu;";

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
                    // Wykonujemy zapytanie i odczytujemy wyniki.
                    using (SqlDataReader czytnik =
                        polecenie.ExecuteReader())
                    {
                        // Odczytujemy kolejne działy z bazy.
                        while (czytnik.Read())
                        {
                            // Tworzymy nowy obiekt klasy Dzial.
                            Dzial dzial = new Dzial();

                            // Pobieramy identyfikator działu.
                            dzial.IdDzialu =
                                czytnik.GetInt32(0);

                            // Pobieramy nazwę działu.
                            dzial.NazwaDzialu =
                                czytnik.GetString(1);

                            // Dodajemy dział do listy.
                            lista.Add(dzial);
                        }
                    }
                }
            }

            // Zwracamy listę wszystkich działów.
            return lista;
        }

        // =============================================
        // POBIERANIE STANOWISK
        // =============================================

        // Metoda pobiera wszystkie stanowiska pracy.
        // Zwraca listę obiektów klasy Stanowisko.
        public List<Stanowisko> PobierzStanowiska()
        {
            // Tworzymy pustą listę stanowisk.
            List<Stanowisko> lista =
                new List<Stanowisko>();

            // Przygotowujemy zapytanie SQL.
            // Pobieramy identyfikator i nazwę stanowiska.
            // Stanowiska sortujemy alfabetycznie.
            string zapytanie = @"
                SELECT IdStanowiska, NazwaStanowiska
                FROM dbo.Stanowiska
                ORDER BY NazwaStanowiska;";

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
                    // Wykonujemy zapytanie SQL.
                    using (SqlDataReader czytnik =
                        polecenie.ExecuteReader())
                    {
                        // Odczytujemy kolejne stanowiska.
                        while (czytnik.Read())
                        {
                            // Tworzymy nowy obiekt
                            // klasy Stanowisko.
                            Stanowisko stanowisko =
                                new Stanowisko();

                            // Pobieramy identyfikator stanowiska.
                            stanowisko.IdStanowiska =
                                czytnik.GetInt32(0);

                            // Pobieramy nazwę stanowiska.
                            stanowisko.NazwaStanowiska =
                                czytnik.GetString(1);

                            // Dodajemy stanowisko do listy.
                            lista.Add(stanowisko);
                        }
                    }
                }
            }

            // Zwracamy listę wszystkich stanowisk.
            return lista;
        }
    }
}

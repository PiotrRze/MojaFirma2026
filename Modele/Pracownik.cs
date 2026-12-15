
using System;

namespace MojaFirma2026.Modele
{
    // Klasa przechowuje informacje o pracowniku firmy.
    // Odpowiada tabeli Pracownicy w naszej bazie danych.
    public class Pracownik
    {
        // Identyfikator pracownika.
        // Jest to klucz główny nadawany przez bazę danych.
        public int IdPracownika { get; set; }

        // Imię pracownika.
        public string Imie { get; set; } = "";

        // Nazwisko pracownika.
        public string Nazwisko { get; set; } = "";

        // Data urodzenia pracownika.
        // Znak zapytania oznacza, że data może być pusta.
        public DateTime? DataUrodzenia { get; set; }

        // Data rozpoczęcia pracy w firmie.
        public DateTime DataZatrudnienia { get; set; }

        // Wynagrodzenie pracownika.
        // Typ decimal stosujemy do przechowywania kwot pieniężnych.
        // Wynagrodzenie może być puste.
        public decimal? Pensja { get; set; }

        // Miasto zamieszkania pracownika.
        // Nie musimy podawać tej informacji.
        public string? Miasto { get; set; }

        // Identyfikator działu, w którym pracuje pracownik.
        // Jest to klucz obcy do tabeli Dzialy.
        public int IdDzialu { get; set; }

        // Identyfikator stanowiska pracownika.
        // Jest to klucz obcy do tabeli Stanowiska.
        public int IdStanowiska { get; set; }

        // Konstruktor domyślny pozwala utworzyć pusty obiekt.
        public Pracownik()
        {
        }

        // Konstruktor z parametrami.
        // Pozwala utworzyć pracownika i od razu uzupełnić jego dane.
        public Pracownik(int idPracownika, string imie,
            string nazwisko, DateTime? dataUrodzenia,
            DateTime dataZatrudnienia, decimal? pensja,
            string? miasto, int idDzialu, int idStanowiska)
        {
            // Przypisujemy podstawowe dane pracownika.
            IdPracownika = idPracownika;
            Imie = imie;
            Nazwisko = nazwisko;

            // Przypisujemy daty.
            DataUrodzenia = dataUrodzenia;
            DataZatrudnienia = dataZatrudnienia;

            // Przypisujemy wynagrodzenie i miasto.
            Pensja = pensja;
            Miasto = miasto;

            // Przypisujemy pracownika do działu i stanowiska.
            IdDzialu = idDzialu;
            IdStanowiska = idStanowiska;
        }

        // Metoda łączy imię i nazwisko pracownika.
        // Pomiędzy imieniem i nazwiskiem dodajemy spację.
        public string PobierzPelnaNazwe()
        {
            return Imie + " " + Nazwisko;
        }
    }
}

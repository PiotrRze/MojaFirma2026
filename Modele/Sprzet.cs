
using System;

namespace MojaFirma2026.Modele
{
    // Klasa przechowuje informacje o sprzęcie firmowym.
    // Odpowiada tabeli Sprzet w naszej bazie danych.
    public class Sprzet
    {
        // Identyfikator sprzętu.
        // Jest to klucz główny nadawany przez bazę danych.
        public int IdSprzetu { get; set; }

        // Nazwa sprzętu, np. Laptop Dell.
        public string Nazwa { get; set; } = "";

        // Rodzaj sprzętu, np. laptop, monitor lub drukarka.
        public string Typ { get; set; } = "";

        // Numer seryjny danego urządzenia.
        public string NumerSeryjny { get; set; } = "";

        // Data zakupu sprzętu.
        // Znak zapytania oznacza, że data może być pusta.
        public DateTime? DataZakupu { get; set; }

        // Wartość zakupionego sprzętu.
        // Używamy typu decimal, ponieważ przechowujemy kwotę.
        // Wartość może być również pusta.
        public decimal? Wartosc { get; set; }

        // Konstruktor domyślny pozwala utworzyć pusty obiekt.
        public Sprzet()
        {
        }

        // Konstruktor z parametrami.
        // Pozwala utworzyć obiekt i od razu uzupełnić jego dane.
        public Sprzet(int idSprzetu, string nazwa,
            string typ, string numerSeryjny,
            DateTime? dataZakupu, decimal? wartosc)
        {
            // Przypisujemy identyfikator sprzętu.
            IdSprzetu = idSprzetu;

            // Przypisujemy podstawowe informacje o urządzeniu.
            Nazwa = nazwa;
            Typ = typ;
            NumerSeryjny = numerSeryjny;

            // Przypisujemy datę zakupu i wartość sprzętu.
            DataZakupu = dataZakupu;
            Wartosc = wartosc;
        }
    }
}


namespace MojaFirma2026.Modele
{
    // Klasa przechowuje informacje o stanowisku pracy.
    // Odpowiada tabeli Stanowiska w bazie danych.
    public class Stanowisko
    {
        // Identyfikator stanowiska.
        // Jest to klucz główny w bazie danych.
        public int IdStanowiska { get; set; }

        // Nazwa stanowiska, np. Informatyk lub Geolog.
        public string NazwaStanowiska { get; set; } = "";

        // Konstruktor domyślny pozwala utworzyć pusty obiekt.
        public Stanowisko()
        {
        }

        // Konstruktor z parametrami.
        // Pozwala od razu przypisać ID i nazwę stanowiska.
        public Stanowisko(int idStanowiska, string nazwaStanowiska)
        {
            // Przypisujemy identyfikator stanowiska.
            IdStanowiska = idStanowiska;

            // Przypisujemy nazwę stanowiska.
            NazwaStanowiska = nazwaStanowiska;
        }
    }
}

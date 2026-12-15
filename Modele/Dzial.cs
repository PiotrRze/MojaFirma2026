
namespace MojaFirma2026.Modele
{
    // Klasa reprezentuje dział przedsiębiorstwa.
    // Odpowiada tabeli Dzialy w naszej bazie danych.
    public class Dzial
    {
        // Identyfikator działu.
        // Jest to klucz główny w tabeli Dzialy.
        public int IdDzialu { get; set; }

        // Nazwa działu, np. Informatyka lub Księgowość.
        public string NazwaDzialu { get; set; } = "";

        // Konstruktor domyślny pozwala utworzyć pusty obiekt.
        public Dzial()
        {
        }

        // Konstruktor pozwala utworzyć obiekt
        // i od razu przypisać mu identyfikator oraz nazwę.
        public Dzial(int idDzialu, string nazwaDzialu)
        {
            IdDzialu = idDzialu;
            NazwaDzialu = nazwaDzialu;
        }
    }
}


namespace MojaFirma2026.Modele
{
    // Klasa przechowuje podstawowe dane pracownika.
    // Wykorzystujemy ją do wyświetlania ostatnio
    // dodanych pracowników na pulpicie głównym.
    public class OstatniPracownik
    {
        // Identyfikator pracownika w bazie danych.
        public int IdPracownika { get; set; }

        // Imię pracownika.
        public string Imie { get; set; } = "";

        // Nazwisko pracownika.
        public string Nazwisko { get; set; } = "";

        // Nazwa działu, w którym pracuje pracownik.
        // Pobieramy ją z tabeli Dzialy za pomocą JOIN.
        public string NazwaDzialu { get; set; } = "";

        // Konstruktor domyślny pozwala utworzyć pusty obiekt.
        public OstatniPracownik()
        {
        }

        // Konstruktor z parametrami pozwala utworzyć
        // obiekt i od razu uzupełnić wszystkie jego dane.
        public OstatniPracownik(int idPracownika,
            string imie, string nazwisko, string nazwaDzialu)
        {
            // Przypisujemy identyfikator pracownika.
            IdPracownika = idPracownika;

            // Przypisujemy imię i nazwisko.
            Imie = imie;
            Nazwisko = nazwisko;

            // Przypisujemy nazwę działu.
            NazwaDzialu = nazwaDzialu;
        }
    }
}

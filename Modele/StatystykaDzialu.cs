
namespace MojaFirma2026.Modele
{
    // Klasa przechowuje statystyki dotyczące działu firmy.
    // Będziemy z niej korzystać podczas tworzenia wykresu
    // pokazującego liczbę pracowników w poszczególnych działach.
    public class StatystykaDzialu
    {
        // Nazwa działu pobrana z tabeli Dzialy.
        public string NazwaDzialu { get; set; } = "";

        // Liczba pracowników zatrudnionych w danym dziale.
        // Wartość otrzymujemy za pomocą polecenia COUNT w SQL.
        public int LiczbaPracownikow { get; set; }

        // Konstruktor domyślny pozwala utworzyć pusty obiekt.
        public StatystykaDzialu()
        {
        }

        // Konstruktor z parametrami pozwala utworzyć obiekt
        // i od razu przypisać nazwę działu oraz liczbę pracowników.
        public StatystykaDzialu(string nazwaDzialu,
            int liczbaPracownikow)
        {
            // Przypisujemy nazwę działu.
            NazwaDzialu = nazwaDzialu;

            // Przypisujemy liczbę pracowników.
            LiczbaPracownikow = liczbaPracownikow;
        }
    }
}


namespace MojaFirma2026.Modele
{
    // Klasa rozszerza podstawową klasę Dzial.
    // Wykorzystujemy tutaj dziedziczenie.
    // Oprócz identyfikatora oraz nazwy działu
    // przechowujemy również liczbę jego pracowników.
    public class DzialSzczegoly : Dzial
    {
        // Właściwość przechowuje liczbę pracowników
        // przypisanych do danego działu.
        // Wartość zostanie obliczona przez zapytanie SQL.
        public int LiczbaPracownikow { get; set; }

        // Konstruktor domyślny klasy.
        // Za pomocą base() wywołujemy konstruktor
        // klasy bazowej Dzial.
        public DzialSzczegoly() : base()
        {
            // Początkowo ustawiamy liczbę pracowników na zero.
            LiczbaPracownikow = 0;
        }
    }
}

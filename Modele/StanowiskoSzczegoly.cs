
namespace MojaFirma2026.Modele
{
    // Klasa rozszerza podstawową klasę Stanowisko.
    // Wykorzystujemy tutaj dziedziczenie.
    // Oprócz identyfikatora oraz nazwy stanowiska
    // przechowujemy również liczbę pracowników.
    public class StanowiskoSzczegoly : Stanowisko
    {
        // Właściwość przechowuje liczbę pracowników
        // przypisanych do danego stanowiska.
        // Wartość zostanie obliczona przez zapytanie SQL.
        public int LiczbaPracownikow { get; set; }

        // Konstruktor domyślny klasy.
        // Za pomocą base() wywołujemy konstruktor
        // klasy bazowej Stanowisko.
        public StanowiskoSzczegoly() : base()
        {
            // Początkowo ustawiamy liczbę pracowników na zero.
            LiczbaPracownikow = 0;
        }
    }
}


namespace MojaFirma2026.Modele
{
    // Klasa rozszerza podstawową klasę Sprzet.
    // Wykorzystujemy tutaj dziedziczenie.
    // Oprócz podstawowych danych urządzenia
    // przechowujemy również jego aktualny status.
    public class SprzetSzczegoly : Sprzet
    {
        // Właściwość przechowuje informację,
        // czy sprzęt jest dostępny, czy przydzielony.
        // Status zostanie pobrany z zapytania SQL.
        public string StatusSprzetu { get; set; }

        // Konstruktor domyślny klasy.
        // Wywołujemy konstruktor klasy bazowej Sprzet.
        public SprzetSzczegoly() : base()
        {
            // Początkowo ustawiamy pusty status.
            // Właściwa wartość zostanie pobrana z bazy.
            StatusSprzetu = "";
        }
    }
}

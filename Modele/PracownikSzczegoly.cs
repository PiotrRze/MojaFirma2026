
namespace MojaFirma2026.Modele
{
    // Klasa przechowuje szczegółowe dane pracownika.
    // Dziedziczy po klasie Pracownik, dzięki czemu
    // nie musimy ponownie tworzyć tych samych właściwości.
    public class PracownikSzczegoly : Pracownik
    {
        // Nazwa działu, w którym pracuje pracownik.
        // Pobieramy ją z tabeli Dzialy za pomocą JOIN.
        public string NazwaDzialu { get; set; } = "";

        // Nazwa stanowiska zajmowanego przez pracownika.
        // Pobieramy ją z tabeli Stanowiska za pomocą JOIN.
        public string NazwaStanowiska { get; set; } = "";

        // Konstruktor domyślny pozwala utworzyć pusty obiekt.
        // Wywołuje również konstruktor klasy Pracownik.
        public PracownikSzczegoly() : base()
        {
        }
    }
}

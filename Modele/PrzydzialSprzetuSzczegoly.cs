
namespace MojaFirma2026.Modele
{
    // Klasa rozszerza podstawową klasę PrzydzialSprzetu.
    // Wykorzystujemy tutaj dziedziczenie.
    // Przechowujemy dodatkowe informacje pobierane
    // z tabel Pracownicy oraz Sprzet.
    public class PrzydzialSprzetuSzczegoly : PrzydzialSprzetu
    {
        // Imię pracownika, któremu przydzielono sprzęt.
        public string Imie { get; set; }

        // Nazwisko pracownika.
        public string Nazwisko { get; set; }

        // Nazwa przydzielonego urządzenia.
        public string NazwaSprzetu { get; set; }

        // Typ urządzenia, np. Laptop lub Telefon.
        public string Typ { get; set; }

        // Numer seryjny przydzielonego urządzenia.
        public string NumerSeryjny { get; set; }

        // Status przydziału: Aktywny lub Zakończony.
        // Wartość zostanie pobrana z zapytania SQL.
        public string StatusPrzydzialu { get; set; }

        // Właściwość tylko do odczytu.
        // Łączy imię i nazwisko pracownika,
        // aby wyświetlić je w jednej kolumnie tabeli.
        public string PelnaNazwaPracownika
        {
            get
            {
                return Imie + " " + Nazwisko;
            }
        }

        // Konstruktor domyślny klasy.
        // Wywołujemy konstruktor klasy bazowej.
        public PrzydzialSprzetuSzczegoly() : base()
        {
            // Ustawiamy początkowe wartości właściwości.
            Imie = "";
            Nazwisko = "";
            NazwaSprzetu = "";
            Typ = "";
            NumerSeryjny = "";
            StatusPrzydzialu = "";
        }
    }
}

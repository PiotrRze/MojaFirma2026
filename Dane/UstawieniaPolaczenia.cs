namespace MojaFirma2026.Dane
{
    // Model przechowuje tylko parametry połączenia, a nie dane firmowe.
    // Korzystamy z uwierzytelniania Windows, więc nie zapisujemy haseł.
    public class UstawieniaPolaczenia
    {
        // Domyślna instancja SQL Server na bieżącym komputerze.
        public string Serwer { get; set; } = "localhost";

        // Nazwa bazy używanej w projekcie.
        public string BazaDanych { get; set; } = "MojaFirma2026";
    }
}

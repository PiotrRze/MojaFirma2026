
using System;
using Microsoft.Data.SqlClient;

namespace MojaFirma2026.Dane
{
    // Klasa odpowiada za połączenie programu z bazą danych SQL Server.
    // Będziemy z niej korzystać podczas pobierania,
    // dodawania, edytowania i usuwania danych.
    public class PolaczenieBazy
    {
        // Prywatne pole przechowujące ustawienia połączenia z bazą.
        // Readonly oznacza, że nie zmieniamy jego wartości
        // po zakończeniu tworzenia obiektu.
        private readonly string connectionString =
            "Server=Hp-Elite;" +
            "Database=MojaFirma2026;" +
            "Integrated Security=True;" +
            "TrustServerCertificate=True;" +
            "Connect Timeout=5;";

        // Metoda tworzy nowy obiekt połączenia z bazą danych.
        // Samo utworzenie obiektu nie otwiera jeszcze połączenia.
        public SqlConnection UtworzPolaczenie()
        {
            return new SqlConnection(connectionString);
        }

        // Metoda sprawdza, czy możemy połączyć się z bazą danych.
        // Zwraca true, jeżeli połączenie działa,
        // lub false, jeżeli wystąpił błąd.
        public bool SprawdzPolaczenie()
        {
            try
            {
                // Tworzymy połączenie z bazą danych.
                // Using automatycznie zwalnia zasoby
                // i zamyka połączenie po zakończeniu pracy.
                using (SqlConnection polaczenie = UtworzPolaczenie())
                {
                    // Otwieramy połączenie z SQL Server.
                    polaczenie.Open();

                    // Jeżeli udało się otworzyć połączenie,
                    // metoda zwraca wartość true.
                    return true;
                }
            }
            catch (Exception)
            {
                // Jeżeli wystąpił błąd połączenia,
                // metoda zwraca wartość false.
                return false;
            }
        }
    }
}

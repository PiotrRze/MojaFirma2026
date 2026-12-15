
using System;

namespace MojaFirma2026.Modele
{
    // Klasa przechowuje informacje o przydzieleniu
    // sprzętu firmowego pracownikowi.
    // Odpowiada tabeli PrzydzialSprzetu w bazie danych.
    public class PrzydzialSprzetu
    {
        // Identyfikator pracownika, który otrzymał sprzęt.
        // Jest to klucz obcy do tabeli Pracownicy.
        public int IdPracownika { get; set; }

        // Identyfikator przydzielonego sprzętu.
        // Jest to klucz obcy do tabeli Sprzet.
        // Razem z IdPracownika tworzy klucz główny.
        public int IdSprzetu { get; set; }

        // Data przekazania sprzętu pracownikowi.
        public DateTime DataOd { get; set; }

        // Data zwrotu sprzętu przez pracownika.
        // Jeżeli sprzęt nie został jeszcze zwrócony,
        // wartość tego pola pozostaje pusta (null).
        public DateTime? DataDo { get; set; }

        // Konstruktor domyślny pozwala utworzyć pusty obiekt.
        public PrzydzialSprzetu()
        {
        }

        // Konstruktor z parametrami pozwala utworzyć
        // przydział sprzętu i od razu uzupełnić jego dane.
        public PrzydzialSprzetu(int idPracownika,
            int idSprzetu, DateTime dataOd, DateTime? dataDo)
        {
            // Przypisujemy pracownika i sprzęt.
            IdPracownika = idPracownika;
            IdSprzetu = idSprzetu;

            // Przypisujemy datę przekazania i zwrotu sprzętu.
            DataOd = dataOd;
            DataDo = dataDo;
        }

        // Metoda sprawdza, czy sprzęt nie został
        // jeszcze zwrócony przez pracownika.
        public bool CzyAktywny()
        {
            // Jeżeli nie ma daty zwrotu, zwracamy true.
            if (DataDo == null)
            {
                return true;
            }
            else
            {
                // Jeżeli jest data zwrotu, zwracamy false.
                return false;
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using MojaFirma2026.Modele;

namespace MojaFirma2026.Dane
{
    // Klasa odpowiada za komunikację z bazą danych
    // w zakresie ewidencji przydziałów sprzętu.
    public class PrzydzialySprzetuBaza
    {
        // Korzystamy z istniejącej klasy połączenia z SQL Server.
        private readonly PolaczenieBazy polaczenieBazy =
            new PolaczenieBazy();

        // =============================================
        // POBIERANIE WSZYSTKICH PRZYDZIAŁÓW SPRZĘTU
        // =============================================

        // Metoda zwraca przydziały aktywne i zakończone.
        // Dzięki połączeniu tabel otrzymujemy również dane
        // pracownika oraz informacje o urządzeniu.
        public List<PrzydzialSprzetuSzczegoly> PobierzPrzydzialy()
        {
            // Tworzymy pustą listę obiektów.
            List<PrzydzialSprzetuSzczegoly> lista =
                new List<PrzydzialSprzetuSzczegoly>();

            // INNER JOIN łączy przydziały z pracownikami i sprzętem.
            // CASE ustala status na podstawie daty zakończenia.
            // Prefiks N pozwala zachować polskie znaki w SQL Server.
            string zapytanie = @"
                SELECT
                    PrzydzialSprzetu.IdPracownika,
                    Pracownicy.Imie,
                    Pracownicy.Nazwisko,
                    PrzydzialSprzetu.IdSprzetu,
                    Sprzet.Nazwa AS NazwaSprzetu,
                    Sprzet.Typ,
                    Sprzet.NumerSeryjny,
                    PrzydzialSprzetu.DataOd,
                    PrzydzialSprzetu.DataDo,
                    CASE
                        WHEN PrzydzialSprzetu.DataDo IS NULL
                        THEN N'Aktywny'
                        ELSE N'Zakończony'
                    END AS StatusPrzydzialu
                FROM dbo.PrzydzialSprzetu
                INNER JOIN dbo.Pracownicy
                    ON PrzydzialSprzetu.IdPracownika =
                       Pracownicy.IdPracownika
                INNER JOIN dbo.Sprzet
                    ON PrzydzialSprzetu.IdSprzetu =
                       Sprzet.IdSprzetu
                ORDER BY PrzydzialSprzetu.DataOd DESC,
                         PrzydzialSprzetu.IdPracownika,
                         PrzydzialSprzetu.IdSprzetu;";

            // Bloki using automatycznie zwalniają zasoby,
            // również wtedy, gdy podczas odczytu wystąpi błąd.
            using (SqlConnection polaczenie =
                polaczenieBazy.UtworzPolaczenie())
            {
                // Otwieramy połączenie z bazą.
                polaczenie.Open();

                using (SqlCommand polecenie =
                    new SqlCommand(zapytanie, polaczenie))
                {
                    // ExecuteReader zwraca czytnik rekordów.
                    using (SqlDataReader czytnik =
                        polecenie.ExecuteReader())
                    {
                        // Read przechodzi do następnego rekordu.
                        while (czytnik.Read())
                        {
                            // Tworzymy obiekt klasy pochodnej.
                            PrzydzialSprzetuSzczegoly przydzial =
                                new PrzydzialSprzetuSzczegoly();

                            // Indeksy kolumn zaczynają się od zera.
                            przydzial.IdPracownika = czytnik.GetInt32(0);
                            przydzial.Imie = czytnik.GetString(1);
                            przydzial.Nazwisko = czytnik.GetString(2);
                            przydzial.IdSprzetu = czytnik.GetInt32(3);
                            przydzial.NazwaSprzetu = czytnik.GetString(4);
                            przydzial.Typ = czytnik.GetString(5);
                            przydzial.NumerSeryjny = czytnik.GetString(6);
                            przydzial.DataOd = czytnik.GetDateTime(7);

                            // DataDo może zawierać NULL.
                            // Brak daty oznacza aktywny przydział.
                            if (czytnik.IsDBNull(8))
                            {
                                przydzial.DataDo = null;
                            }
                            else
                            {
                                przydzial.DataDo = czytnik.GetDateTime(8);
                            }

                            // Odczytujemy status obliczony przez SQL.
                            przydzial.StatusPrzydzialu = czytnik.GetString(9);

                            // Dodajemy odczytany obiekt do listy.
                            lista.Add(przydzial);
                        }
                    }
                }
            }

            // Zwracamy listę do warstwy interfejsu graficznego.
            return lista;
        }

        // =============================================
        // LICZBA DOSTĘPNYCH URZĄDZEŃ
        // =============================================

        // Metoda liczy urządzenia bez aktywnego przydziału.
        // Zakończone przydziały nie blokują dostępności sprzętu.
        public int PobierzLiczbeDostepnegoSprzetu()
        {
            // NOT EXISTS sprawdza, czy nie ma powiązanego
            // rekordu przydziału z pustą datą zakończenia.
            // Liczymy urządzenia, a nie rekordy przydziałów.
            string zapytanie = @"
                SELECT COUNT(*)
                FROM dbo.Sprzet
                WHERE NOT EXISTS
                (
                    SELECT 1
                    FROM dbo.PrzydzialSprzetu
                    WHERE PrzydzialSprzetu.IdSprzetu = Sprzet.IdSprzetu
                        AND PrzydzialSprzetu.DataDo IS NULL
                );";

            using (SqlConnection polaczenie =
                polaczenieBazy.UtworzPolaczenie())
            {
                polaczenie.Open();

                using (SqlCommand polecenie =
                    new SqlCommand(zapytanie, polaczenie))
                {
                    // ExecuteScalar zwraca pojedynczą wartość.
                    // COUNT(*) w SQL Server zwraca liczbę typu int.
                    return (int)polecenie.ExecuteScalar()!;
                }
            }
        }

        // =============================================
        // WYDAWANIE SPRZĘTU PRACOWNIKOWI
        // =============================================

        // Metoda tworzy nowy aktywny przydział sprzętu.
        // Identyfikatory pracownika i sprzętu tworzą złożony klucz główny.
        public void WydajSprzet(PrzydzialSprzetu przydzial)
        {
            // Sprawdzamy dane przed połączeniem z bazą.
            if (przydzial == null)
            {
                throw new ArgumentNullException(nameof(przydzial));
            }

            if (przydzial.IdPracownika <= 0)
            {
                throw new ArgumentException("Wybierz pracownika.");
            }

            if (przydzial.IdSprzetu <= 0)
            {
                throw new ArgumentException("Wybierz urządzenie.");
            }

            if (przydzial.DataOd == default(DateTime) ||
                przydzial.DataOd.Date > DateTime.Today)
            {
                throw new ArgumentException(
                    "Podaj prawidłową datę wydania, nie późniejszą niż dzisiaj.");
            }

            // Nowy przydział musi być aktywny, czyli bez daty zwrotu.
            if (przydzial.DataDo != null)
            {
                throw new ArgumentException(
                    "Nowy przydział nie może mieć daty zwrotu.");
            }

            // Sprawdzenie dostępności i INSERT wykonujemy w jednej transakcji.
            // UPDLOCK i HOLDLOCK blokują rekord urządzenia do końca transakcji.
            // Dzięki temu dwie operacje wydania z naszej aplikacji nie mogą
            // jednocześnie uznać tego samego urządzenia za dostępne.
            string zapytanie = @"
                IF NOT EXISTS
                (
                    SELECT 1
                    FROM dbo.Sprzet WITH (UPDLOCK, HOLDLOCK)
                    WHERE IdSprzetu = @IdSprzetu
                )
                BEGIN
                    THROW 50001, N'Wybrane urządzenie już nie istnieje.', 1;
                END;

                IF NOT EXISTS
                (
                    SELECT 1
                    FROM dbo.Pracownicy
                    WHERE IdPracownika = @IdPracownika
                )
                BEGIN
                    THROW 50002, N'Wybrany pracownik już nie istnieje.', 1;
                END;

                IF EXISTS
                (
                    SELECT 1
                    FROM dbo.PrzydzialSprzetu
                    WHERE IdSprzetu = @IdSprzetu
                        AND DataDo IS NULL
                )
                BEGIN
                    THROW 50003, N'Urządzenie jest już przydzielone.', 1;
                END;

                IF EXISTS
                (
                    SELECT 1
                    FROM dbo.PrzydzialSprzetu
                    WHERE IdPracownika = @IdPracownika
                        AND IdSprzetu = @IdSprzetu
                )
                BEGIN
                    THROW 50004, N'Ten pracownik miał już to urządzenie. Obecny klucz główny nie pozwala dodać kolejnego przydziału tej samej pary.', 1;
                END;

                IF EXISTS
                (
                    SELECT 1
                    FROM dbo.PrzydzialSprzetu
                    WHERE IdSprzetu = @IdSprzetu
                        AND DataDo > @DataOd
                )
                BEGIN
                    THROW 50005, N'Data wydania nie może być wcześniejsza niż data poprzedniego zwrotu urządzenia.', 1;
                END;

                INSERT INTO dbo.PrzydzialSprzetu
                    (IdPracownika, IdSprzetu, DataOd, DataDo)
                VALUES
                    (@IdPracownika, @IdSprzetu, @DataOd, NULL);";

            using (SqlConnection polaczenie =
                polaczenieBazy.UtworzPolaczenie())
            {
                polaczenie.Open();

                // Serializable chroni również odczytane zakresy rekordów
                // przed zmianą przez inne transakcje podczas wydawania.
                using (SqlTransaction transakcja =
                    polaczenie.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        using (SqlCommand polecenie =
                            new SqlCommand(zapytanie, polaczenie, transakcja))
                        {
                            // Parametry przekazujemy zgodnie z typami SQL.
                            polecenie.Parameters.Add(
                                "@IdPracownika", SqlDbType.Int)
                                .Value = przydzial.IdPracownika;

                            polecenie.Parameters.Add(
                                "@IdSprzetu", SqlDbType.Int)
                                .Value = przydzial.IdSprzetu;

                            polecenie.Parameters.Add(
                                "@DataOd", SqlDbType.Date)
                                .Value = przydzial.DataOd.Date;

                            // Wykonujemy wszystkie sprawdzenia i zapis.
                            polecenie.ExecuteNonQuery();
                        }

                        // Dopiero Commit zatwierdza wykonane zmiany.
                        transakcja.Commit();
                    }
                    catch (SqlException ex) when (ex.Number >= 50001 &&
                                                  ex.Number <= 50005)
                    {
                        // THROW w SQL przekazuje komunikat do formularza.
                        // Niezatwierdzona transakcja zostanie wycofana przez using.
                        throw new InvalidOperationException(ex.Message, ex);
                    }
                    catch (SqlException ex) when (ex.Number == 2627 ||
                                                  ex.Number == 2601)
                    {
                        // Dodatkowa obsługa naruszenia klucza lub unikalności.
                        throw new InvalidOperationException(
                            "Taki przydział już istnieje w bazie danych.", ex);
                    }
                    catch (SqlException ex) when (ex.Number == 547)
                    {
                        // Klucze obce chronią spójność danych także wtedy,
                        // gdy pracownik lub sprzęt został usunięty.
                        throw new InvalidOperationException(
                            "Nie można wydać sprzętu. Sprawdź dane pracownika i urządzenia.", ex);
                    }
                }
            }
        }

        // =============================================
        // ZWRACANIE SPRZĘTU PRZEZ PRACOWNIKA
        // =============================================

        // Metoda kończy aktywny przydział przez zapisanie daty zwrotu.
        // Nie usuwamy rekordu, dzięki czemu zachowujemy historię sprzętu.
        // Oba identyfikatory razem wskazują konkretny przydział.
        public void ZwrocSprzet(int idPracownika, int idSprzetu,
            DateTime dataZwrotu)
        {
            // Sprawdzamy identyfikatory i datę przed połączeniem z bazą.
            if (idPracownika <= 0 || idSprzetu <= 0)
            {
                throw new ArgumentException("Wybierz prawidłowy przydział sprzętu.");
            }

            if (dataZwrotu == default(DateTime) ||
                dataZwrotu.Date > DateTime.Today)
            {
                throw new ArgumentException(
                    "Podaj prawidłową datę zwrotu, nie późniejszą niż dzisiaj.");
            }

            // UPDATE wykonuje sprawdzenie warunków oraz zmianę w jednej operacji.
            // DataDo IS NULL chroni zakończony przydział przed ponownym zwrotem.
            // DataOd <= @DataDo chroni przed zwrotem wcześniejszym niż wydanie.
            // Nie zmieniamy klucza głównego ani daty wydania.
            string zapytanie = @"
                UPDATE dbo.PrzydzialSprzetu
                SET DataDo = @DataDo
                WHERE IdPracownika = @IdPracownika
                    AND IdSprzetu = @IdSprzetu
                    AND DataDo IS NULL
                    AND DataOd <= @DataDo;";

            using (SqlConnection polaczenie =
                polaczenieBazy.UtworzPolaczenie())
            {
                // Otwieramy połączenie z SQL Server.
                polaczenie.Open();

                using (SqlCommand polecenie =
                    new SqlCommand(zapytanie, polaczenie))
                {
                    // Parametry określają konkretny przydział oraz datę zwrotu.
                    polecenie.Parameters.Add("@IdPracownika", SqlDbType.Int)
                        .Value = idPracownika;
                    polecenie.Parameters.Add("@IdSprzetu", SqlDbType.Int)
                        .Value = idSprzetu;
                    polecenie.Parameters.Add("@DataDo", SqlDbType.Date)
                        .Value = dataZwrotu.Date;

                    // ExecuteNonQuery zwraca liczbę zmienionych rekordów.
                    int liczbaZmienionych = polecenie.ExecuteNonQuery();

                    // Brak zmienionego rekordu oznacza, że nie spełniono
                    // przynajmniej jednego z warunków zapytania UPDATE.
                    if (liczbaZmienionych == 0)
                    {
                        throw new InvalidOperationException(
                            "Nie można zwrócić sprzętu. Przydział nie istnieje, " +
                            "jest już zakończony lub data zwrotu jest wcześniejsza " +
                            "od daty wydania. Odśwież dane i sprawdź datę zwrotu.");
                    }
                }
            }
        }

        // =============================================
        // EDYTOWANIE DAT PRZYDZIAŁU SPRZĘTU
        // =============================================

        // Metoda poprawia daty istniejącego przydziału.
        // Nie zmieniamy identyfikatorów ani statusu przydziału.
        // Aktywny przydział kończymy wyłącznie metodą ZwrocSprzet.
        public void EdytujPrzydzial(PrzydzialSprzetu przydzial)
        {
            // Sprawdzamy dane przed otwarciem połączenia.
            if (przydzial == null)
            {
                throw new ArgumentNullException(nameof(przydzial));
            }

            if (przydzial.IdPracownika <= 0 || przydzial.IdSprzetu <= 0)
            {
                throw new ArgumentException("Wybierz prawidłowy przydział.");
            }

            DateTime dataOd = przydzial.DataOd.Date;
            DateTime? dataDo = przydzial.DataDo?.Date;

            if (dataOd == default(DateTime) || dataOd > DateTime.Today)
            {
                throw new ArgumentException(
                    "Podaj prawidłową datę wydania, nie późniejszą niż dzisiaj.");
            }

            // Dla zakończonego przydziału sprawdzamy obie daty.
            // Wydanie i zwrot w tym samym dniu są dozwolone.
            if (dataDo.HasValue &&
                (dataDo.Value < dataOd || dataDo.Value > DateTime.Today))
            {
                throw new ArgumentException(
                    "Data zwrotu nie może być wcześniejsza niż data wydania " +
                    "ani późniejsza niż dzisiaj.");
            }

            // Wszystkie sprawdzenia i UPDATE wykonujemy w jednej transakcji.
            // Blokujemy urządzenie w ten sam sposób jak przy jego wydawaniu.
            // Z porównania okresów wyłączamy edytowany rekord.
            // Równość daty zwrotu i kolejnego wydania jest dopuszczalna.
            string zapytanie = @"
                IF NOT EXISTS
                (
                    SELECT 1
                    FROM dbo.Sprzet WITH (UPDLOCK, HOLDLOCK)
                    WHERE IdSprzetu = @IdSprzetu
                )
                BEGIN
                    THROW 50006, N'Urządzenie już nie istnieje.', 1;
                END;

                IF NOT EXISTS
                (
                    SELECT 1
                    FROM dbo.PrzydzialSprzetu WITH (UPDLOCK, HOLDLOCK)
                    WHERE IdPracownika = @IdPracownika
                        AND IdSprzetu = @IdSprzetu
                        AND ((DataDo IS NULL AND @DataDo IS NULL)
                             OR (DataDo IS NOT NULL AND @DataDo IS NOT NULL))
                )
                BEGIN
                    THROW 50007, N'Przydział nie istnieje lub zmienił się jego status. Odśwież dane.', 1;
                END;

                IF EXISTS
                (
                    SELECT 1
                    FROM dbo.PrzydzialSprzetu
                    WHERE IdSprzetu = @IdSprzetu
                        AND IdPracownika <> @IdPracownika
                        AND (@DataDo IS NULL OR DataOd < @DataDo)
                        AND (DataDo IS NULL OR DataDo > @DataOd)
                )
                BEGIN
                    THROW 50008, N'Podany okres koliduje z innym przydziałem tego urządzenia.', 1;
                END;

                UPDATE dbo.PrzydzialSprzetu
                SET DataOd = @DataOd,
                    DataDo = @DataDo
                WHERE IdPracownika = @IdPracownika
                    AND IdSprzetu = @IdSprzetu;";

            using (SqlConnection polaczenie =
                polaczenieBazy.UtworzPolaczenie())
            {
                polaczenie.Open();

                // Serializable zabezpiecza sprawdzane rekordy i zakresy.
                using (SqlTransaction transakcja =
                    polaczenie.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        using (SqlCommand polecenie =
                            new SqlCommand(zapytanie, polaczenie, transakcja))
                        {
                            // Parametry identyfikują rekord i nowe daty.
                            polecenie.Parameters.Add("@IdPracownika", SqlDbType.Int)
                                .Value = przydzial.IdPracownika;
                            polecenie.Parameters.Add("@IdSprzetu", SqlDbType.Int)
                                .Value = przydzial.IdSprzetu;
                            polecenie.Parameters.Add("@DataOd", SqlDbType.Date)
                                .Value = dataOd;

                            // C# null zamieniamy na wartość NULL w SQL Server.
                            polecenie.Parameters.Add("@DataDo", SqlDbType.Date)
                                .Value = dataDo.HasValue
                                    ? (object)dataDo.Value : DBNull.Value;

                            polecenie.ExecuteNonQuery();
                        }

                        // Zatwierdzamy zmiany dopiero po wszystkich sprawdzeniach.
                        transakcja.Commit();
                    }
                    catch (SqlException ex) when (ex.Number >= 50006 &&
                                                  ex.Number <= 50008)
                    {
                        // Przekazujemy czytelny komunikat do formularza.
                        // using wycofa niezatwierdzoną transakcję.
                        throw new InvalidOperationException(ex.Message, ex);
                    }
                    catch (SqlException ex) when (ex.Number == 547)
                    {
                        throw new InvalidOperationException(
                            "Nie można zapisać dat. Naruszono ograniczenie bazy danych.", ex);
                    }
                }
            }
        }

        // =============================================
        // USUWANIE ZAKOŃCZONEGO PRZYDZIAŁU SPRZĘTU
        // =============================================

        // Metoda służy do usuwania błędnych wpisów w historii.
        // Aktywny przydział należy najpierw zakończyć metodą ZwrocSprzet.
        public void UsunPrzydzial(int idPracownika, int idSprzetu)
        {
            // Oba identyfikatory tworzą złożony klucz główny.
            if (idPracownika <= 0 || idSprzetu <= 0)
            {
                throw new ArgumentException("Wybierz prawidłowy przydział.");
            }

            // Warunek DataDo IS NOT NULL zabezpiecza aktywne przydziały.
            // Sprawdzenie statusu i usunięcie następują w jednym poleceniu SQL.
            // Usuwamy tylko rekord tabeli pośredniej, a nie pracownika ani sprzęt.
            string zapytanie = @"
                DELETE FROM dbo.PrzydzialSprzetu
                WHERE IdPracownika = @IdPracownika
                    AND IdSprzetu = @IdSprzetu
                    AND DataDo IS NOT NULL;";

            using (SqlConnection polaczenie =
                polaczenieBazy.UtworzPolaczenie())
            {
                polaczenie.Open();

                using (SqlCommand polecenie =
                    new SqlCommand(zapytanie, polaczenie))
                {
                    // Przekazujemy identyfikatory jako parametry SQL.
                    polecenie.Parameters.Add("@IdPracownika", SqlDbType.Int)
                        .Value = idPracownika;
                    polecenie.Parameters.Add("@IdSprzetu", SqlDbType.Int)
                        .Value = idSprzetu;

                    // ExecuteNonQuery zwraca liczbę usuniętych rekordów.
                    int liczbaUsunietych = polecenie.ExecuteNonQuery();

                    // Jeśli nic nie usunięto, wpis jest aktywny lub nie istnieje.
                    if (liczbaUsunietych == 0)
                    {
                        throw new InvalidOperationException(
                            "Nie można usunąć przydziału. Przydział jest aktywny " +
                            "lub już nie istnieje. Odśwież dane i sprawdź jego status.");
                    }
                }
            }
        }
    }
}

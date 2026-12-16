# MojaFirma2026

**Autor:** Piotr Sikora, nr albumu 73193  
**Kierunek:** Informatyka, WSIiZ w Rzeszowie  
**Przedmiot:** Programowanie obiektowe  
**Wersja:** 1.00 FINAL  
**Rok:** 2026

## Opis projektu

MojaFirma2026 to program okienkowy do ewidencji pracowników i sprzętu w przykładowej firmie. Napisałem go w języku C# z wykorzystaniem WPF. Program korzysta z bazy danych, którą wcześniej przygotowałem w ramach przedmiotu Bazy danych.

Celem projektu było wykorzystanie w praktyce wiedzy z programowania obiektowego oraz połączenie aplikacji z bazą danych. Program pozwala dodawać, odczytywać, edytować i usuwać dane (CRUD). Zmiany są zapisywane w bazie i pozostają w niej po zamknięciu programu.

## Funkcje programu

- **Pulpit główny** – podsumowanie liczby pracowników, działów, stanowisk i sprzętu, wykres zatrudnienia oraz ostatnio dodani pracownicy.
- **Pracownicy** – przeglądanie, dodawanie, edycja i usuwanie pracowników.
- **Działy** – zarządzanie działami firmy.
- **Stanowiska** – zarządzanie stanowiskami pracowników.
- **Sprzęt** – ewidencja wyposażenia firmy i sprawdzanie jego dostępności.
- **Przydziały sprzętu** – wydawanie i zwracanie sprzętu, edycja oraz przeglądanie przydziałów.
- **Raporty** – przygotowywanie zestawień, wyświetlanie wykresów dla wybranych raportów i eksport wyników do CSV.
- **Ustawienia** – zmiana nazwy serwera i bazy danych oraz testowanie połączenia.

Program pozwala również wyszukiwać, filtrować i sortować dane w modułach ewidencyjnych. Sprawdza poprawność wprowadzanych danych i wyświetla komunikaty w przypadku błędów.

### Dostępne raporty

1. Zatrudnienie według działów.
2. Zatrudnienie według stanowisk.
3. Wynagrodzenia według działów.
4. Wynagrodzenia według stanowisk.
5. Wartość wyposażenia według typów.
6. Aktualne przydziały sprzętu.
7. Historia przydziałów sprzętu.
8. Pracownicy bez przydzielonego sprzętu.
9. Wynagrodzenia powyżej średniej.
10. Działy o określonej liczbie pracowników.

## Wykorzystane technologie

- C# i .NET 10 – kod programu.
- WPF i XAML – wygląd i obsługa okien.
- Microsoft SQL Server i T-SQL – przechowywanie danych i wykonywanie zapytań.
- Microsoft.Data.SqlClient 8.0.0 – połączenie z bazą danych.
- Microsoft.Bcl.Cryptography 11.0.1 – dodatkowy pakiet NuGet zapisany w projekcie.
- JSON – zapis ustawień połączenia.
- Visual Studio, SQL Server Management Studio (SSMS), Git i GitHub – narzędzia wykorzystane podczas pracy nad projektem.

## Budowa programu

Kod podzieliłem na trzy główne foldery:

- `Modele` – klasy opisujące dane, np. `Pracownik`, `Dzial` i `Sprzet`.
- `Dane` – klasy odpowiedzialne za połączenie z bazą oraz wykonywanie zapytań SQL.
- `Widoki` – poszczególne okna i moduły programu.

Plik `MainWindow.xaml` zawiera wygląd głównego okna, a `MainWindow.xaml.cs` odpowiada za jego działanie.

W programie wykorzystałem klasy, obiekty, właściwości, konstruktory, hermetyzację i dziedziczenie. Przykładem dziedziczenia jest klasa `PracownikSzczegoly`, która dziedziczy po klasie `Pracownik` i dodaje nazwę działu oraz stanowiska.

## Baza danych

Program korzysta z bazy `MojaFirma2026` w Microsoft SQL Server. Baza zawiera pięć tabel i 145 przykładowych rekordów. Jej szczegółowy opis znajduje się w osobnej dokumentacji z przedmiotu Bazy danych.

## Uruchomienie programu

### Przygotowanie bazy danych

1. Uruchomić SSMS i połączyć się z serwerem SQL.
2. Sprawdzić, czy baza `MojaFirma2026` jeszcze nie istnieje i czy konto ma uprawnienia do jej utworzenia.
3. Otworzyć plik `MojaFirma2026.sql` i wykonać cały skrypt (F5).
4. Sprawdzić komunikaty wykonania i odświeżyć listę baz danych.

Można również odtworzyć bazę z pliku `MojaFirma2026.bak`. Kopię wykonano na SQL Server 2025, dlatego na SQL Server 2022 należy użyć skryptu SQL zamiast pliku BAK. Nie należy nadpisywać istniejącej bazy.

### Uruchomienie gotowej aplikacji

1. Rozpakować cały folder z gotową aplikacją.
2. Uruchomić plik `MojaFirma2026.exe`.
3. W module **Ustawienia** podać nazwę serwera (np. `localhost` lub `.\SQLEXPRESS`) i nazwę bazy `MojaFirma2026`.
4. Kliknąć **Testuj połączenie**, a następnie **Zapisz ustawienia**.
5. Zamknąć i ponownie uruchomić program.

Gotowa wersja jest przeznaczona dla Windows x64 i została opublikowana w trybie Self-contained. Nie trzeba instalować osobno .NET ani Visual Studio. Potrzebny jest jednak dostęp do działającego SQL Server i odpowiednie uprawnienia konta Windows do bazy. Należy zachować cały folder aplikacji, a nie tylko plik EXE.

### Uruchomienie z kodu źródłowego

Otworzyć plik `MojaFirma2026.slnx` w Visual Studio z obsługą .NET 10 i WPF. Przywrócić pakiety NuGet, a następnie uruchomić projekt klawiszem F5. Baza danych musi być wcześniej przygotowana.

## Testy i ograniczenia

Podczas pracy nad projektem sprawdziłem dodawanie, edycję i usuwanie danych, przydzielanie sprzętu, raporty i przykładowy eksport do CSV. Sprawdziłem również uruchomienie gotowej aplikacji, zmianę ustawień połączenia i zachowanie programu po zatrzymaniu usługi SQL Server.

Baza została odtworzona ze skryptu SQL, a liczba rekordów była zgodna z bazą wyjściową (na  moment połączenia z bazą). Plik BAK sprawdzono poleceniem `RESTORE VERIFYONLY`.

Program wymaga połączenia z bazą danych. 

## Pliki projektu

- [Repozytorium GitHub – MojaFirma2026](https://github.com/PiotrRze/MojaFirma2026) – kod źródłowy.
- `MojaFirma2026-master.zip` – archiwum ZIP zawierające kompletny kod źródłowy projektu Visual Studio.
- `MojaFirma2026.sql` – skrypt tworzący bazę wraz z danymi.
- `MojaFirma2026.bak` – kopia zapasowa bazy danych.
- Folder `Aplikacja MojaFirma2026` – gotowy program wraz z potrzebnymi bibliotekami.
- Dokumentacja w formacie PDF – opis projektu, budowy programu, jego funkcji oraz przeprowadzonych testów.
- Pliki źródłowe LaTeX – kod dokumentacji wraz z wykorzystanymi rysunkami i zrzutami ekranów.

Pliki bazy danych, gotowa aplikacja oraz dokumentacja są przekazywane osobno, poza repozytorium kodu źródłowego.
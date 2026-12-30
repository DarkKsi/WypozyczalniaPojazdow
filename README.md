# Wypożyczalnia pojazdów

Aplikacja okienkowa (C#, Windows Forms, .NET 10) do obsługi małej wypożyczalni pojazdów. Projekt z przedmiotu Programowanie obiektowe.

## Funkcje

- dodawanie, przeglądanie, edycja, usuwanie i wyszukiwanie pojazdów, klientów i wypożyczeń,
- trzy typy pojazdów z różnym sposobem liczenia ceny,
- kontrola dostępności pojazdu w wybranym terminie,
- zwrot pojazdu z dopłatą za spóźnienie,
- trwały zapis danych w plikach JSON.

## Uruchomienie

Wymagany jest system Windows i .NET 10 SDK.

    dotnet run --project WypozyczalniaPojazdow

W Visual Studio: otwórz plik `WypozyczalniaPojazdow.slnx` i naciśnij F5.

Dane są zapisywane w katalogu `dane` obok pliku wykonywalnego.
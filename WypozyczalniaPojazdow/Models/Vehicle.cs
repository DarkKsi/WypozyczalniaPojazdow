using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace WypozyczalniaPojazdow.Models;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "Typ")]
[JsonDerivedType(typeof(Car), "Samochod")]
[JsonDerivedType(typeof(Van), "Dostawczy")]
[JsonDerivedType(typeof(Motorcycle), "Motocykl")]
public abstract class Vehicle : IEntity
{
    public int Id { get; set; }
    public string Brand { get; set; } = "";
    public string Model { get; set; } = "";
    public string RegistrationNumber { get; set; } = "";
    public int Year { get; set; }
    public decimal DailyRate { get; set; }

    public abstract string TypeName { get; }
    public abstract string Details { get; }
    public string DisplayName => $"{Brand} {Model} ({RegistrationNumber})";

    public abstract decimal CalculatePrice(int days);

    public virtual void Validate()
    {
        if (string.IsNullOrWhiteSpace(Brand) || string.IsNullOrWhiteSpace(Model))
            throw new RentalException("Podaj markę i model pojazdu.");
        if (!Regex.IsMatch(RegistrationNumber, "^[A-Z0-9 ]{4,10}$"))
            throw new RentalException("Numer rejestracyjny musi mieć od 4 do 10 znaków (litery, cyfry, spacje).");
        if (Year < 1950 || Year > DateTime.Today.Year + 1)
            throw new RentalException("Podaj poprawny rok produkcji.");
        if (DailyRate <= 0)
            throw new RentalException("Cena za dobę musi być większa od zera.");
    }
}

using System.Net.Mail;
using System.Text.RegularExpressions;

namespace WypozyczalniaPojazdow.Models;

public class Customer : IEntity
{
    public int Id { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string LicenseNumber { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";

    public string DisplayName => $"{LastName} {FirstName} ({LicenseNumber})";

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(FirstName) || string.IsNullOrWhiteSpace(LastName))
            throw new RentalException("Podaj imię i nazwisko klienta.");
        if (string.IsNullOrWhiteSpace(LicenseNumber))
            throw new RentalException("Podaj numer prawa jazdy.");
        if (!Regex.IsMatch(Phone, @"^\+?[0-9 ]{9,16}$"))
            throw new RentalException("Numer telefonu może zawierać tylko cyfry, spacje i znak + na początku (min. 9 znaków).");
        if (!MailAddress.TryCreate(Email, out _))
            throw new RentalException("Podaj poprawny adres e-mail.");
    }
}

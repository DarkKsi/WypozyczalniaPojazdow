using System.ComponentModel;
using WypozyczalniaPojazdow.Models;
using WypozyczalniaPojazdow.Services;

namespace WypozyczalniaPojazdow.Forms;

[DesignerCategory("Code")]
public class CustomerDialog : EditDialog
{
    private readonly RentalService service;
    private readonly int customerId;
    private readonly TextBox firstNameBox = new();
    private readonly TextBox lastNameBox = new();
    private readonly TextBox licenseBox = new() { CharacterCasing = CharacterCasing.Upper };
    private readonly TextBox phoneBox = new();
    private readonly TextBox emailBox = new();

    public CustomerDialog(RentalService service, Customer? customer)
        : base(customer == null ? "Nowy klient" : "Edycja klienta")
    {
        this.service = service;
        customerId = customer?.Id ?? 0;

        AddField("Imię", firstNameBox);
        AddField("Nazwisko", lastNameBox);
        AddField("Nr prawa jazdy", licenseBox);
        AddField("Telefon", phoneBox);
        AddField("E-mail", emailBox);
        AddButtons();

        if (customer != null)
        {
            firstNameBox.Text = customer.FirstName;
            lastNameBox.Text = customer.LastName;
            licenseBox.Text = customer.LicenseNumber;
            phoneBox.Text = customer.Phone;
            emailBox.Text = customer.Email;
        }
    }

    protected override void Save()
    {
        service.SaveCustomer(new Customer
        {
            Id = customerId,
            FirstName = firstNameBox.Text.Trim(),
            LastName = lastNameBox.Text.Trim(),
            LicenseNumber = licenseBox.Text.Trim(),
            Phone = phoneBox.Text.Trim(),
            Email = emailBox.Text.Trim()
        });
    }
}

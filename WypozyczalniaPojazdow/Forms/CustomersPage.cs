using System.ComponentModel;
using WypozyczalniaPojazdow.Models;
using WypozyczalniaPojazdow.Services;

namespace WypozyczalniaPojazdow.Forms;

[DesignerCategory("Code")]
public class CustomersPage : ListPage<Customer>
{
    public CustomersPage(RentalService service) : base(service,
        new("Nazwisko", customer => customer.LastName),
        new("Imię", customer => customer.FirstName),
        new("Nr prawa jazdy", customer => customer.LicenseNumber),
        new("Telefon", customer => customer.Phone),
        new("E-mail", customer => customer.Email))
    {
    }

    protected override IEnumerable<Customer> GetItems() => Service.Customers;

    protected override EditDialog CreateDialog(Customer? item) => new CustomerDialog(Service, item);

    protected override void DeleteItem(Customer item) => Service.DeleteCustomer(item.Id);

    protected override string Describe(Customer item) => item.DisplayName;
}

using System.ComponentModel;
using WypozyczalniaPojazdow.Models;
using WypozyczalniaPojazdow.Services;

namespace WypozyczalniaPojazdow.Forms;

[DesignerCategory("Code")]
public class RentalsPage : ListPage<Rental>
{
    public RentalsPage(RentalService service) : base(service,
        new("Pojazd", rental => service.GetVehicleName(rental.VehicleId)),
        new("Klient", rental => service.GetCustomerName(rental.CustomerId)),
        new("Od", rental => rental.StartDate.ToString("dd.MM.yyyy")),
        new("Do", rental => rental.EndDate.ToString("dd.MM.yyyy")),
        new("Zwrócono", rental => rental.ReturnDate?.ToString("dd.MM.yyyy") ?? "-"),
        new("Cena", rental => rental.Price.ToString("C")),
        new("Status", rental => rental.GetStatus(service.Today).ToString()))
    {
        AddButton("Zwrot pojazdu", ReturnSelected);
    }

    protected override IEnumerable<Rental> GetItems() => Service.Rentals;

    protected override EditDialog CreateDialog(Rental? item) => new RentalDialog(Service, item);

    protected override void DeleteItem(Rental item) => Service.DeleteRental(item.Id);

    protected override string Describe(Rental item) =>
        $"{Service.GetVehicleName(item.VehicleId)}, {Service.GetCustomerName(item.CustomerId)}";

    protected override void EditSelected()
    {
        if (Selected is { IsReturned: true })
            Execute(() => throw new RentalException("Nie można edytować zakończonego wypożyczenia."));
        else
            base.EditSelected();
    }

    protected override void StyleRow(DataGridViewRow row, Rental item)
    {
        RentalStatus status = item.GetStatus(Service.Today);
        if (status == RentalStatus.Spóźnione)
            row.DefaultCellStyle.BackColor = Color.MistyRose;
        else if (status == RentalStatus.Zakończone)
            row.DefaultCellStyle.ForeColor = Color.Gray;
    }

    private void ReturnSelected()
    {
        if (!TryGetSelected(out Rental rental))
            return;

        bool canReturn = !rental.IsReturned && rental.StartDate <= Service.Today;
        if (!canReturn || Confirm($"Zwrot pojazdu: {Describe(rental)}\n" +
                                  $"Do zapłaty: {Service.CalculateReturnPrice(rental):C}\n\nPotwierdzić zwrot?"))
            Execute(() => Service.ReturnVehicle(rental));
    }
}

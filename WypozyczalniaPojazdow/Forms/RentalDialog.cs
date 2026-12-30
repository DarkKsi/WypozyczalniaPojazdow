using System.ComponentModel;
using WypozyczalniaPojazdow.Models;
using WypozyczalniaPojazdow.Services;

namespace WypozyczalniaPojazdow.Forms;

[DesignerCategory("Code")]
public class RentalDialog : EditDialog
{
    private readonly RentalService service;
    private readonly int rentalId;
    private readonly ComboBox vehicleBox = new() { DropDownStyle = ComboBoxStyle.DropDownList, DisplayMember = "DisplayName" };
    private readonly ComboBox customerBox = new() { DropDownStyle = ComboBoxStyle.DropDownList, DisplayMember = "DisplayName" };
    private readonly DateTimePicker startPicker = new() { Format = DateTimePickerFormat.Custom, CustomFormat = "dd.MM.yyyy" };
    private readonly DateTimePicker endPicker = new() { Format = DateTimePickerFormat.Custom, CustomFormat = "dd.MM.yyyy" };
    private readonly Label priceLabel = new();

    public RentalDialog(RentalService service, Rental? rental)
        : base(rental == null ? "Nowe wypożyczenie" : "Edycja wypożyczenia")
    {
        this.service = service;
        rentalId = rental?.Id ?? 0;

        vehicleBox.Items.AddRange([.. service.Vehicles]);
        customerBox.Items.AddRange([.. service.Customers]);
        AddField("Pojazd", vehicleBox);
        AddField("Klient", customerBox);
        AddField("Od", startPicker);
        AddField("Do (włącznie)", endPicker);
        AddField("Cena", priceLabel);
        AddButtons();

        vehicleBox.SelectedItem = service.Vehicles.FirstOrDefault(vehicle => vehicle.Id == rental?.VehicleId);
        customerBox.SelectedItem = service.Customers.FirstOrDefault(customer => customer.Id == rental?.CustomerId);
        startPicker.Value = rental?.StartDate ?? service.Today;
        endPicker.Value = rental?.EndDate ?? service.Today;

        vehicleBox.SelectedIndexChanged += (_, _) => UpdatePrice();
        startPicker.ValueChanged += (_, _) => UpdatePrice();
        endPicker.ValueChanged += (_, _) => UpdatePrice();
        UpdatePrice();
    }

    private int VehicleId => (vehicleBox.SelectedItem as Vehicle)?.Id ?? 0;

    protected override void Save()
    {
        service.SaveRental(new Rental
        {
            Id = rentalId,
            VehicleId = VehicleId,
            CustomerId = (customerBox.SelectedItem as Customer)?.Id ?? 0,
            StartDate = startPicker.Value.Date,
            EndDate = endPicker.Value.Date
        });
    }

    private void UpdatePrice()
    {
        decimal? price = service.PreviewPrice(VehicleId, startPicker.Value.Date, endPicker.Value.Date);
        priceLabel.Text = price?.ToString("C") ?? "-";
    }
}

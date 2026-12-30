using System.ComponentModel;
using WypozyczalniaPojazdow.Models;
using WypozyczalniaPojazdow.Services;

namespace WypozyczalniaPojazdow.Forms;

[DesignerCategory("Code")]
public class VehiclesPage : ListPage<Vehicle>
{
    public VehiclesPage(RentalService service) : base(service,
        new("Typ", vehicle => vehicle.TypeName),
        new("Marka", vehicle => vehicle.Brand),
        new("Model", vehicle => vehicle.Model),
        new("Nr rejestracyjny", vehicle => vehicle.RegistrationNumber),
        new("Rok", vehicle => vehicle.Year.ToString()),
        new("Szczegóły", vehicle => vehicle.Details),
        new("Cena za dobę", vehicle => vehicle.DailyRate.ToString("C")),
        new("Status", vehicle => service.IsAvailable(vehicle) ? "Dostępny" : "Wypożyczony"))
    {
    }

    protected override IEnumerable<Vehicle> GetItems() => Service.Vehicles;

    protected override EditDialog CreateDialog(Vehicle? item) => new VehicleDialog(Service, item);

    protected override void DeleteItem(Vehicle item) => Service.DeleteVehicle(item.Id);

    protected override string Describe(Vehicle item) => item.DisplayName;
}

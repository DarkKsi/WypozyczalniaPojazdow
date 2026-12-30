using System.ComponentModel;
using WypozyczalniaPojazdow.Models;
using WypozyczalniaPojazdow.Services;

namespace WypozyczalniaPojazdow.Forms;

[DesignerCategory("Code")]
public class VehicleDialog : EditDialog
{
    private static readonly string[] ParameterNames = ["Liczba miejsc", "Ładowność (kg)", "Pojemność silnika (cm³)"];

    private readonly RentalService service;
    private readonly int vehicleId;
    private readonly ComboBox typeBox = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox brandBox = new();
    private readonly TextBox modelBox = new();
    private readonly TextBox registrationBox = new() { CharacterCasing = CharacterCasing.Upper };
    private readonly NumericUpDown yearBox = new() { Minimum = 1950, Maximum = DateTime.Today.Year + 1 };
    private readonly NumericUpDown rateBox = new() { Maximum = 100000, DecimalPlaces = 2 };
    private readonly NumericUpDown parameterBox = new() { Maximum = 100000 };

    public VehicleDialog(RentalService service, Vehicle? vehicle)
        : base(vehicle == null ? "Nowy pojazd" : "Edycja pojazdu")
    {
        this.service = service;
        vehicleId = vehicle?.Id ?? 0;

        typeBox.Items.AddRange([new Car().TypeName, new Van().TypeName, new Motorcycle().TypeName]);
        AddField("Typ", typeBox);
        AddField("Marka", brandBox);
        AddField("Model", modelBox);
        AddField("Nr rejestracyjny", registrationBox);
        AddField("Rok produkcji", yearBox);
        AddField("Cena za dobę (zł)", rateBox);
        Label parameterLabel = AddField(ParameterNames[0], parameterBox);
        AddButtons();

        typeBox.SelectedIndexChanged += (_, _) => parameterLabel.Text = ParameterNames[typeBox.SelectedIndex];
        typeBox.SelectedIndex = 0;
        yearBox.Value = DateTime.Today.Year;

        if (vehicle != null)
            ShowVehicle(vehicle);
    }

    protected override void Save()
    {
        int parameter = (int)parameterBox.Value;
        Vehicle vehicle = typeBox.SelectedIndex switch
        {
            0 => new Car { Seats = parameter },
            1 => new Van { LoadCapacityKg = parameter },
            _ => new Motorcycle { EngineCapacityCc = parameter }
        };

        vehicle.Id = vehicleId;
        vehicle.Brand = brandBox.Text.Trim();
        vehicle.Model = modelBox.Text.Trim();
        vehicle.RegistrationNumber = registrationBox.Text.Trim();
        vehicle.Year = (int)yearBox.Value;
        vehicle.DailyRate = rateBox.Value;
        service.SaveVehicle(vehicle);
    }

    private void ShowVehicle(Vehicle vehicle)
    {
        (typeBox.SelectedIndex, parameterBox.Value) = vehicle switch
        {
            Car car => (0, car.Seats),
            Van van => (1, van.LoadCapacityKg),
            Motorcycle motorcycle => (2, motorcycle.EngineCapacityCc),
            _ => throw new RentalException("Nieznany typ pojazdu.")
        };
        typeBox.Enabled = false;
        brandBox.Text = vehicle.Brand;
        modelBox.Text = vehicle.Model;
        registrationBox.Text = vehicle.RegistrationNumber;
        yearBox.Value = vehicle.Year;
        rateBox.Value = vehicle.DailyRate;
    }
}

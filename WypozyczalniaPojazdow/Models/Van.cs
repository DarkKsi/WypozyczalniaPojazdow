namespace WypozyczalniaPojazdow.Models;

public class Van : Vehicle
{
    private const decimal ServiceFee = 50m;

    public int LoadCapacityKg { get; set; }

    public override string TypeName => "Samochód dostawczy";
    public override string Details => $"Ładowność: {LoadCapacityKg} kg";

    public override decimal CalculatePrice(int days) => DailyRate * days + ServiceFee;

    public override void Validate()
    {
        base.Validate();
        if (LoadCapacityKg <= 0)
            throw new RentalException("Podaj ładowność pojazdu.");
    }
}

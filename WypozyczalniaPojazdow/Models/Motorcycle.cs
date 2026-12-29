namespace WypozyczalniaPojazdow.Models;

public class Motorcycle : Vehicle
{
    private const decimal HelmetFeePerDay = 15m;

    public int EngineCapacityCc { get; set; }

    public override string TypeName => "Motocykl";
    public override string Details => $"Pojemność: {EngineCapacityCc} cm³";

    public override decimal CalculatePrice(int days) => (DailyRate + HelmetFeePerDay) * days;

    public override void Validate()
    {
        base.Validate();
        if (EngineCapacityCc <= 0)
            throw new RentalException("Podaj pojemność silnika.");
    }
}

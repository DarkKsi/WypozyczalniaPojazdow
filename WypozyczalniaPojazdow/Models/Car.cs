namespace WypozyczalniaPojazdow.Models;

public class Car : Vehicle
{
    private const int DiscountFromDays = 7;
    private const decimal Discount = 0.10m;

    public int Seats { get; set; }

    public override string TypeName => "Samochód osobowy";
    public override string Details => $"Miejsca: {Seats}";

    public override decimal CalculatePrice(int days)
    {
        decimal price = DailyRate * days;
        return days >= DiscountFromDays ? price * (1 - Discount) : price;
    }

    public override void Validate()
    {
        base.Validate();
        if (Seats < 1 || Seats > 9)
            throw new RentalException("Samochód osobowy musi mieć od 1 do 9 miejsc.");
    }
}

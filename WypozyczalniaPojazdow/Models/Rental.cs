namespace WypozyczalniaPojazdow.Models;

public class Rental : IEntity
{
    public int Id { get; set; }
    public int VehicleId { get; set; }
    public int CustomerId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public decimal Price { get; set; }

    public int Days => (EndDate - StartDate).Days + 1;
    public bool IsReturned => ReturnDate != null;

    public void Validate()
    {
        if (EndDate < StartDate)
            throw new RentalException("Data zakończenia nie może być wcześniejsza niż data rozpoczęcia.");
    }

    public bool Overlaps(Rental other) => StartDate <= other.EndDate && other.StartDate <= EndDate;

    public RentalStatus GetStatus(DateTime today)
    {
        if (IsReturned)
            return RentalStatus.Zakończone;
        if (StartDate > today)
            return RentalStatus.Zarezerwowane;
        return EndDate < today ? RentalStatus.Spóźnione : RentalStatus.Aktywne;
    }
}

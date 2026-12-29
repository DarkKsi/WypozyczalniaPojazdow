namespace WypozyczalniaPojazdow.Models;

public class RentalException : Exception
{
    public RentalException(string message) : base(message)
    {
    }

    public RentalException(string message, Exception innerException) : base(message, innerException)
    {
    }
}

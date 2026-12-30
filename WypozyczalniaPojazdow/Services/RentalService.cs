using WypozyczalniaPojazdow.Data;
using WypozyczalniaPojazdow.Models;

namespace WypozyczalniaPojazdow.Services;

public class RentalService
{
    private const decimal LateFeeMultiplier = 1.5m;

    private readonly IRepository<Vehicle> vehicles;
    private readonly IRepository<Customer> customers;
    private readonly IRepository<Rental> rentals;
    private readonly Func<DateTime> getToday;

    public RentalService(IRepository<Vehicle> vehicles, IRepository<Customer> customers,
        IRepository<Rental> rentals, Func<DateTime>? getToday = null)
    {
        this.vehicles = vehicles;
        this.customers = customers;
        this.rentals = rentals;
        this.getToday = getToday ?? (() => DateTime.Today);
    }

    public DateTime Today => getToday();
    public IReadOnlyList<Vehicle> Vehicles => vehicles.GetAll();
    public IReadOnlyList<Customer> Customers => customers.GetAll();
    public IReadOnlyList<Rental> Rentals => rentals.GetAll();

    public void SaveVehicle(Vehicle vehicle)
    {
        vehicle.Validate();
        if (Vehicles.Any(other => other.Id != vehicle.Id && other.RegistrationNumber == vehicle.RegistrationNumber))
            throw new RentalException("Pojazd o takim numerze rejestracyjnym już istnieje.");
        Save(vehicles, vehicle);
    }

    public void DeleteVehicle(int id)
    {
        if (Rentals.Any(rental => rental.VehicleId == id))
            throw new RentalException("Nie można usunąć pojazdu, który ma wypożyczenia. Najpierw usuń jego wypożyczenia.");
        vehicles.Delete(id);
    }

    public void SaveCustomer(Customer customer)
    {
        customer.Validate();
        if (Customers.Any(other => other.Id != customer.Id && other.LicenseNumber == customer.LicenseNumber))
            throw new RentalException("Klient z takim numerem prawa jazdy już istnieje.");
        Save(customers, customer);
    }

    public void DeleteCustomer(int id)
    {
        if (Rentals.Any(rental => rental.CustomerId == id))
            throw new RentalException("Nie można usunąć klienta, który ma wypożyczenia. Najpierw usuń jego wypożyczenia.");
        customers.Delete(id);
    }

    public void SaveRental(Rental rental)
    {
        Vehicle vehicle = vehicles.GetById(rental.VehicleId) ?? throw new RentalException("Wybierz pojazd.");
        if (customers.GetById(rental.CustomerId) == null)
            throw new RentalException("Wybierz klienta.");
        rental.Validate();

        Rental? previous = rentals.GetById(rental.Id);
        if (previous is { IsReturned: true })
            throw new RentalException("Nie można edytować zakończonego wypożyczenia.");
        if (rental.StartDate < Today && rental.StartDate != previous?.StartDate)
            throw new RentalException("Data rozpoczęcia nie może być z przeszłości.");

        CheckAvailability(rental);
        rental.Price = vehicle.CalculatePrice(rental.Days);
        Save(rentals, rental);
    }

    public void DeleteRental(int id) => rentals.Delete(id);

    public decimal CalculateReturnPrice(Rental rental)
    {
        Vehicle vehicle = vehicles.GetById(rental.VehicleId) ?? throw new RentalException("Nie znaleziono pojazdu.");
        int lateDays = Math.Max(0, (Today - rental.EndDate).Days);
        return rental.Price + lateDays * vehicle.DailyRate * LateFeeMultiplier;
    }

    public void ReturnVehicle(Rental rental)
    {
        if (rental.IsReturned)
            throw new RentalException("Ten pojazd został już zwrócony.");
        if (rental.StartDate > Today)
            throw new RentalException("To wypożyczenie jeszcze się nie rozpoczęło. Rezerwację można usunąć.");

        rentals.Update(new Rental
        {
            Id = rental.Id,
            VehicleId = rental.VehicleId,
            CustomerId = rental.CustomerId,
            StartDate = rental.StartDate,
            EndDate = rental.EndDate,
            ReturnDate = Today,
            Price = CalculateReturnPrice(rental)
        });
    }

    public decimal? PreviewPrice(int vehicleId, DateTime start, DateTime end) =>
        end < start ? null : vehicles.GetById(vehicleId)?.CalculatePrice((end - start).Days + 1);

    public bool IsAvailable(Vehicle vehicle) =>
        !Rentals.Any(rental => rental.VehicleId == vehicle.Id && !rental.IsReturned && rental.StartDate <= Today);

    public string GetVehicleName(int id) => vehicles.GetById(id)?.DisplayName ?? "(brak)";

    public string GetCustomerName(int id) => customers.GetById(id)?.DisplayName ?? "(brak)";

    private void CheckAvailability(Rental rental)
    {
        foreach (Rental other in Rentals)
        {
            if (other.Id == rental.Id || other.VehicleId != rental.VehicleId || other.IsReturned)
                continue;
            if (other.GetStatus(Today) == RentalStatus.Spóźnione)
                throw new RentalException("Ten pojazd nie został jeszcze zwrócony przez poprzedniego klienta.");
            if (rental.Overlaps(other))
                throw new RentalException(
                    $"Pojazd jest zajęty w terminie {other.StartDate:dd.MM.yyyy} - {other.EndDate:dd.MM.yyyy}.");
        }
    }

    private static void Save<T>(IRepository<T> repository, T item) where T : class, IEntity
    {
        if (item.Id == 0)
            repository.Add(item);
        else
            repository.Update(item);
    }
}

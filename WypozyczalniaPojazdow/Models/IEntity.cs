namespace WypozyczalniaPojazdow.Models;

public interface IEntity
{
    int Id { get; set; }

    void Validate();
}

using System.Text.Encodings.Web;
using System.Text.Json;
using WypozyczalniaPojazdow.Models;

namespace WypozyczalniaPojazdow.Data;

public class JsonRepository<T> : IRepository<T> where T : class, IEntity
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        IgnoreReadOnlyProperties = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private readonly string path;
    private List<T> items;

    public JsonRepository(string path)
    {
        this.path = path;
        items = Load();
    }

    public IReadOnlyList<T> GetAll() => items;

    public T? GetById(int id) => items.Find(item => item.Id == id);

    public void Add(T item)
    {
        item.Id = items.Count == 0 ? 1 : items.Max(existing => existing.Id) + 1;
        Save([.. items, item]);
    }

    public void Update(T item)
    {
        if (GetById(item.Id) == null)
            throw new RentalException("Edytowany wpis już nie istnieje.");
        Save(items.Select(existing => existing.Id == item.Id ? item : existing).ToList());
    }

    public void Delete(int id) => Save(items.Where(item => item.Id != id).ToList());

    private List<T> Load()
    {
        if (!File.Exists(path))
            return [];

        try
        {
            return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(path), Options) ?? [];
        }
        catch (Exception ex) when (ex is JsonException or NotSupportedException or IOException or UnauthorizedAccessException)
        {
            throw new RentalException($"Nie można odczytać pliku {path}.\n{ex.Message}", ex);
        }
    }

    // Najpierw zapis do pliku tymczasowego, aby błąd w trakcie zapisu nie zniszczył danych
    private void Save(List<T> newItems)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            string temporaryPath = path + ".tmp";
            File.WriteAllText(temporaryPath, JsonSerializer.Serialize(newItems, Options));
            File.Move(temporaryPath, path, overwrite: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new RentalException($"Nie można zapisać pliku {path}.\n{ex.Message}", ex);
        }

        items = newItems;
    }
}

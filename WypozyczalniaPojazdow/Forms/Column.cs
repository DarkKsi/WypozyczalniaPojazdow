namespace WypozyczalniaPojazdow.Forms;

public record Column<T>(string Header, Func<T, string> GetValue);

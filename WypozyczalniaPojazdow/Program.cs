using System.Globalization;
using WypozyczalniaPojazdow.Data;
using WypozyczalniaPojazdow.Forms;
using WypozyczalniaPojazdow.Models;
using WypozyczalniaPojazdow.Services;

namespace WypozyczalniaPojazdow;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        CultureInfo.CurrentCulture = new CultureInfo("pl-PL");
        ApplicationConfiguration.Initialize();

        try
        {
            string folder = Path.Combine(AppContext.BaseDirectory, "dane");
            var service = new RentalService(
                new JsonRepository<Vehicle>(Path.Combine(folder, "pojazdy.json")),
                new JsonRepository<Customer>(Path.Combine(folder, "klienci.json")),
                new JsonRepository<Rental>(Path.Combine(folder, "wypozyczenia.json")));

            Application.Run(new MainForm(service));
        }
        catch (RentalException ex)
        {
            MessageBox.Show(ex.Message, "Błąd danych", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

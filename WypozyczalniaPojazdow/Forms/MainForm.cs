using System.ComponentModel;
using WypozyczalniaPojazdow.Models;
using WypozyczalniaPojazdow.Services;

namespace WypozyczalniaPojazdow.Forms;

[DesignerCategory("Code")]
public class MainForm : Form
{
    private readonly RentalService service;
    private readonly TabControl tabs = new() { Dock = DockStyle.Fill };
    private readonly ToolStripStatusLabel summaryLabel = new();

    public MainForm(RentalService service)
    {
        this.service = service;
        Text = "Wypożyczalnia pojazdów";
        ClientSize = new Size(1080, 560);
        MinimumSize = new Size(800, 400);
        StartPosition = FormStartPosition.CenterScreen;

        var statusStrip = new StatusStrip();
        statusStrip.Items.Add(summaryLabel);
        Controls.Add(tabs);
        Controls.Add(statusStrip);

        AddPage("Pojazdy", new VehiclesPage(service));
        AddPage("Klienci", new CustomersPage(service));
        AddPage("Wypożyczenia", new RentalsPage(service));
        RefreshPages();
    }

    private event Action? PagesRefresh;

    private void AddPage<T>(string title, ListPage<T> page) where T : class, IEntity
    {
        var tab = new TabPage(title);
        tab.Controls.Add(page);
        tabs.TabPages.Add(tab);
        PagesRefresh += page.RefreshList;
        page.DataChanged += (_, _) => RefreshPages();
    }

    private void RefreshPages()
    {
        PagesRefresh?.Invoke();

        int active = service.Rentals.Count(rental => !rental.IsReturned && rental.StartDate <= service.Today);
        int late = service.Rentals.Count(rental => rental.GetStatus(service.Today) == RentalStatus.Spóźnione);
        decimal income = service.Rentals.Where(rental => rental.IsReturned).Sum(rental => rental.Price);
        summaryLabel.Text = $"Pojazdy: {service.Vehicles.Count}   Klienci: {service.Customers.Count}   " +
                            $"Wypożyczone: {active} (spóźnione: {late})   Przychód: {income:C}";
    }
}

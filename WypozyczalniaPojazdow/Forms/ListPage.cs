using System.ComponentModel;
using WypozyczalniaPojazdow.Models;
using WypozyczalniaPojazdow.Services;

namespace WypozyczalniaPojazdow.Forms;

[DesignerCategory("Code")]
public abstract class ListPage<T> : UserControl where T : class, IEntity
{
    private readonly Column<T>[] columns;
    private readonly DataGridView grid = new();
    private readonly TextBox searchBox = new();
    private readonly FlowLayoutPanel toolbar = new();

    protected ListPage(RentalService service, params Column<T>[] columns)
    {
        Service = service;
        this.columns = columns;
        BuildLayout();
    }

    public event EventHandler? DataChanged;

    protected RentalService Service { get; }
    protected T? Selected => grid.CurrentRow?.Tag as T;

    protected abstract IEnumerable<T> GetItems();
    protected abstract EditDialog CreateDialog(T? item);
    protected abstract void DeleteItem(T item);
    protected abstract string Describe(T item);

    protected virtual void StyleRow(DataGridViewRow row, T item)
    {
    }

    public void RefreshList()
    {
        int? selectedId = Selected?.Id;
        string filter = searchBox.Text.Trim();

        grid.Rows.Clear();
        foreach (T item in GetItems())
        {
            string[] values = columns.Select(column => column.GetValue(item)).ToArray();
            if (!values.Any(value => value.Contains(filter, StringComparison.CurrentCultureIgnoreCase)))
                continue;

            DataGridViewRow row = grid.Rows[grid.Rows.Add(values)];
            row.Tag = item;
            StyleRow(row, item);
            if (item.Id == selectedId)
                grid.CurrentCell = row.Cells[0];
        }
    }

    protected void AddButton(string text, Action action)
    {
        var button = new Button { Text = text, AutoSize = true, Padding = new Padding(8, 3, 8, 3) };
        button.Click += (_, _) => action();
        toolbar.Controls.Add(button);
    }

    protected void Execute(Action action)
    {
        try
        {
            action();
        }
        catch (RentalException ex)
        {
            MessageBox.Show(ex.Message, "Uwaga", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        DataChanged?.Invoke(this, EventArgs.Empty);
    }

    protected bool TryGetSelected(out T item)
    {
        item = Selected!;
        if (item != null)
            return true;
        MessageBox.Show("Najpierw wybierz wpis z listy.", "Uwaga", MessageBoxButtons.OK, MessageBoxIcon.Information);
        return false;
    }

    protected static bool Confirm(string question) =>
        MessageBox.Show(question, "Potwierdzenie", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    protected virtual void EditSelected()
    {
        if (TryGetSelected(out T item))
            OpenDialog(item);
    }

    private void DeleteSelected()
    {
        if (TryGetSelected(out T item) && Confirm($"Czy na pewno usunąć wpis?\n{Describe(item)}"))
            Execute(() => DeleteItem(item));
    }

    private void OpenDialog(T? item)
    {
        using EditDialog dialog = CreateDialog(item);
        if (dialog.ShowDialog(this) == DialogResult.OK)
            DataChanged?.Invoke(this, EventArgs.Empty);
    }

    private void BuildLayout()
    {
        Dock = DockStyle.Fill;

        toolbar.Dock = DockStyle.Top;
        toolbar.AutoSize = true;
        toolbar.Padding = new Padding(4);
        AddButton("Dodaj", () => OpenDialog(null));
        AddButton("Edytuj", () => EditSelected());
        AddButton("Usuń", DeleteSelected);

        searchBox.Width = 220;
        searchBox.Margin = new Padding(20, 7, 3, 3);
        searchBox.PlaceholderText = "Szukaj...";
        searchBox.TextChanged += (_, _) => RefreshList();
        toolbar.Controls.Add(searchBox);

        grid.Dock = DockStyle.Fill;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.MultiSelect = false;
        grid.RowHeadersVisible = false;
        grid.BackgroundColor = SystemColors.Window;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        grid.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex >= 0)
                EditSelected();
        };
        foreach (Column<T> column in columns)
        {
            int index = grid.Columns.Add(column.Header, column.Header);
            grid.Columns[index].SortMode = DataGridViewColumnSortMode.NotSortable;
        }
        grid.Columns[^1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        grid.Columns[^1].MinimumWidth = 120;

        Controls.Add(grid);
        Controls.Add(toolbar);
    }
}

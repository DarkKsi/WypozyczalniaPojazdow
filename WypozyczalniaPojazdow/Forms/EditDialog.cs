using System.ComponentModel;
using WypozyczalniaPojazdow.Models;

namespace WypozyczalniaPojazdow.Forms;

[DesignerCategory("Code")]
public abstract class EditDialog : Form
{
    private readonly TableLayoutPanel fields = new();

    protected EditDialog(string title)
    {
        Text = title;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        Padding = new Padding(12);

        fields.AutoSize = true;
        fields.ColumnCount = 2;
        fields.Dock = DockStyle.Fill;
        Controls.Add(fields);
    }

    protected abstract void Save();

    protected Label AddField(string text, Control control)
    {
        var label = new Label { Text = text, AutoSize = true, Anchor = AnchorStyles.Left };
        control.Width = 280;
        control.Margin = new Padding(6);
        fields.Controls.Add(label);
        fields.Controls.Add(control);
        return label;
    }

    protected void AddButtons()
    {
        var saveButton = new Button { Text = "Zapisz", AutoSize = true, Padding = new Padding(8, 3, 8, 3) };
        var cancelButton = new Button
        {
            Text = "Anuluj", AutoSize = true, Padding = new Padding(8, 3, 8, 3), DialogResult = DialogResult.Cancel
        };
        saveButton.Click += SaveButton_Click;

        var panel = new FlowLayoutPanel { AutoSize = true, Anchor = AnchorStyles.Right };
        panel.Controls.Add(saveButton);
        panel.Controls.Add(cancelButton);
        fields.Controls.Add(panel);
        fields.SetColumnSpan(panel, 2);

        AcceptButton = saveButton;
        CancelButton = cancelButton;
    }

    private void SaveButton_Click(object? sender, EventArgs e)
    {
        try
        {
            Save();
            DialogResult = DialogResult.OK;
        }
        catch (RentalException ex)
        {
            MessageBox.Show(ex.Message, "Błędne dane", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}

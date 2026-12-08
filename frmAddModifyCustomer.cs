namespace CustomerMaintenance;

public class frmAddModifyCustomer : Form
{
    private readonly TextBox txtName = new() { MaxLength = 100 };
    private readonly TextBox txtAddress = new() { MaxLength = 120 };
    private readonly TextBox txtCity = new() { MaxLength = 80 };
    private readonly TextBox txtState = new() { MaxLength = 2, CharacterCasing = CharacterCasing.Upper };
    private readonly TextBox txtZipCode = new() { MaxLength = 10 };
    public Customer Customer { get; }

    public frmAddModifyCustomer(Customer customer, bool adding)
    {
        Customer = customer;
        Text = adding ? "Add Customer" : "Modify Customer";
        ClientSize = new Size(430, 270);
        AutoScaleMode = AutoScaleMode.Dpi;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        AddField("Name:", txtName, 18);
        AddField("Address:", txtAddress, 56);
        AddField("City:", txtCity, 94);
        AddField("State:", txtState, 132);
        AddField("Zip Code:", txtZipCode, 170);
        txtName.Text = customer.Name;
        txtAddress.Text = customer.Address;
        txtCity.Text = customer.City;
        txtState.Text = customer.State;
        txtZipCode.Text = customer.ZipCode;
        var btnSave = new Button { Text = "&Save", Location = new Point(224, 220), Size = new Size(85, 30) };
        var btnCancel = new Button { Text = "Cancel", Location = new Point(320, 220), Size = new Size(85, 30), DialogResult = DialogResult.Cancel };
        btnSave.Click += SaveCustomer;
        Controls.AddRange(new Control[] { btnSave, btnCancel });
        AcceptButton = btnSave;
        CancelButton = btnCancel;
    }

    private void AddField(string label, TextBox box, int top)
    {
        Controls.Add(new Label { Text = label, Location = new Point(20, top + 4), AutoSize = true });
        box.Location = new Point(114, top);
        box.Width = 290;
        Controls.Add(box);
    }

    private void SaveCustomer(object? sender, EventArgs e)
    {
        foreach (var field in new[] { (txtName, "Name"), (txtAddress, "Address"), (txtCity, "City"), (txtState, "State"), (txtZipCode, "Zip Code") })
        {
            if (!Validator.IsPresent(field.Item1.Text))
            {
                ShowError(field.Item1, field.Item2 + " is required.");
                return;
            }
        }
        if (!Validator.IsState(txtState.Text.Trim()))
        {
            ShowError(txtState, "Enter a valid two-letter state abbreviation.");
            return;
        }
        if (!Validator.IsZipCode(txtZipCode.Text.Trim()))
        {
            ShowError(txtZipCode, "Enter a five-digit ZIP code or ZIP+4.");
            return;
        }
        Customer.Name = txtName.Text.Trim();
        Customer.Address = txtAddress.Text.Trim();
        Customer.City = txtCity.Text.Trim();
        Customer.State = txtState.Text.Trim().ToUpperInvariant();
        Customer.ZipCode = txtZipCode.Text.Trim();
        DialogResult = DialogResult.OK;
        Close();
    }

    private void ShowError(TextBox box, string message)
    {
        MessageBox.Show(this, message, "Entry Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        box.Focus();
        box.SelectAll();
    }
}

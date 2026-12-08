namespace CustomerMaintenance;

public partial class frmCustomerMaintenance : Form
{
    private const int ModifyIndex = 6;
    private const int DeleteIndex = 7;
    private Customer? selectedCustomer;

    public frmCustomerMaintenance()
    {
        InitializeComponent();
        Load += frmCustomerMaintenance_Load;
        dgvCustomers.CellClick += dgvCustomers_CellClick;
        btnAdd.Click += (_, _) => RunOperation(AddCustomer);
        btnExit.Click += (_, _) => Close();
    }

    private void frmCustomerMaintenance_Load(object? sender, EventArgs e)
    {
        RunOperation(() =>
        {
            LoadCustomers();
            AddButtonColumns();
        });
    }

    private void LoadCustomers()
    {
        dgvCustomers.DataSource = MMABooksDataAccess.GetCustomers();
    }

    private void AddButtonColumns()
    {
        dgvCustomers.Columns.Insert(ModifyIndex, new DataGridViewButtonColumn
        {
            Name = "Modify", HeaderText = "", Text = "Modify",
            UseColumnTextForButtonValue = true, Width = 80
        });
        dgvCustomers.Columns.Insert(DeleteIndex, new DataGridViewButtonColumn
        {
            Name = "Delete", HeaderText = "", Text = "Delete",
            UseColumnTextForButtonValue = true, Width = 80
        });
    }

    private void dgvCustomers_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || (e.ColumnIndex != ModifyIndex && e.ColumnIndex != DeleteIndex))
            return;

        RunOperation(() =>
        {
            int customerId = Convert.ToInt32(dgvCustomers.Rows[e.RowIndex]
                .Cells["CustomerId"].Value);
            selectedCustomer = MMABooksDataAccess.FindCustomer(customerId);
            if (selectedCustomer == null)
            {
                MessageBox.Show("The customer no longer exists.");
                LoadCustomers();
                return;
            }
            if (e.ColumnIndex == ModifyIndex) ModifyCustomer();
            else DeleteCustomer();
        });
    }

    private void AddCustomer()
    {
        using var form = new frmAddModifyCustomer(new Customer(), true);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            MMABooksDataAccess.AddCustomer(form.Customer);
            LoadCustomers();
        }
    }

    private void ModifyCustomer()
    {
        if (selectedCustomer == null) return;
        using var form = new frmAddModifyCustomer(selectedCustomer, false);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            MMABooksDataAccess.UpdateCustomer(form.Customer);
            LoadCustomers();
        }
    }

    private void DeleteCustomer()
    {
        if (selectedCustomer == null) return;
        if (MessageBox.Show(this, $"Delete {selectedCustomer.Name}?", "Confirm Delete",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
            == DialogResult.Yes)
        {
            MMABooksDataAccess.DeleteCustomer(selectedCustomer);
            selectedCustomer = null;
            LoadCustomers();
        }
    }

    private void RunOperation(Action operation)
    {
        try { operation(); }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Database Error", MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}

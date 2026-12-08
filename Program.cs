namespace CustomerMaintenance;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        try
        {
            using var context = new MMABooksContext();
            context.Database.EnsureCreated();
            Application.Run(new frmCustomerMaintenance());
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Customer Maintenance - Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

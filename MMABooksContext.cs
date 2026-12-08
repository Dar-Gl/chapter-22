using Microsoft.EntityFrameworkCore;

namespace CustomerMaintenance;

public class MMABooksContext : DbContext
{
    public DbSet<Customer> Customers => Set<Customer>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        string folder = Path.Combine(Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData), "CustomerMaintenance");
        Directory.CreateDirectory(folder);
        optionsBuilder.UseSqlite($"Data Source={Path.Combine(folder, "MMABooks.db")}");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>().HasData(
            new Customer { CustomerId=1, Name="Adams, John", Address="123 Main St", City="Augusta", State="GA", ZipCode="30901" },
            new Customer { CustomerId=2, Name="Brown, David", Address="456 Oak St", City="Atlanta", State="GA", ZipCode="30301" },
            new Customer { CustomerId=3, Name="Clark, Emma", Address="78 Lake Rd", City="Macon", State="GA", ZipCode="31201" },
            new Customer { CustomerId=4, Name="Davis, Michael", Address="19 Park Ave", City="Columbia", State="SC", ZipCode="29201" },
            new Customer { CustomerId=5, Name="Evans, Olivia", Address="52 Hill St", City="Athens", State="GA", ZipCode="30601" },
            new Customer { CustomerId=6, Name="Garcia, Daniel", Address="240 River Rd", City="Savannah", State="GA", ZipCode="31401" },
            new Customer { CustomerId=7, Name="Harris, Ava", Address="88 Cedar Ln", City="Aiken", State="SC", ZipCode="29801" },
            new Customer { CustomerId=8, Name="Johnson, Mary", Address="789 Pine St", City="Savannah", State="GA", ZipCode="31401" },
            new Customer { CustomerId=9, Name="Lee, Noah", Address="12 Maple Dr", City="Augusta", State="GA", ZipCode="30904" },
            new Customer { CustomerId=10, Name="Miller, Sophia", Address="330 Broad St", City="Augusta", State="GA", ZipCode="30901" },
            new Customer { CustomerId=11, Name="Smith, James", Address="321 Park Rd", City="Augusta", State="GA", ZipCode="30906" },
            new Customer { CustomerId=12, Name="Wilson, Sarah", Address="654 Lake Dr", City="Macon", State="GA", ZipCode="31201" });
    }
}

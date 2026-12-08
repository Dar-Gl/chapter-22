using Microsoft.EntityFrameworkCore;

namespace CustomerMaintenance;

public record CustomerDTO(int CustomerId, string Name, string Address,
    string City, string State, string ZipCode);

public static class MMABooksDataAccess
{
    public static List<CustomerDTO> GetCustomers()
    {
        using var context = new MMABooksContext();
        return context.Customers.AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CustomerDTO(c.CustomerId, c.Name, c.Address,
                c.City, c.State, c.ZipCode)).ToList();
    }

    public static Customer? FindCustomer(int customerId)
    {
        using var context = new MMABooksContext();
        return context.Customers.Find(customerId);
    }

    public static void AddCustomer(Customer customer)
    {
        using var context = new MMABooksContext();
        context.Customers.Add(customer);
        context.SaveChanges();
    }

    public static void UpdateCustomer(Customer customer)
    {
        using var context = new MMABooksContext();
        context.Customers.Update(customer);
        context.SaveChanges();
    }

    public static void DeleteCustomer(Customer customer)
    {
        using var context = new MMABooksContext();
        context.Customers.Remove(customer);
        context.SaveChanges();
    }
}

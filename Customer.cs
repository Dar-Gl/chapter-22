using System.ComponentModel.DataAnnotations;

namespace CustomerMaintenance;

public class Customer
{
    public int CustomerId { get; set; }
    [Required, MaxLength(100)] public string Name { get; set; } = "";
    [Required, MaxLength(120)] public string Address { get; set; } = "";
    [Required, MaxLength(80)] public string City { get; set; } = "";
    [Required, MaxLength(2)] public string State { get; set; } = "";
    [Required, MaxLength(10)] public string ZipCode { get; set; } = "";
}

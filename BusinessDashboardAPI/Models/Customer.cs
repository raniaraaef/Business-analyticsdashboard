namespace BusinessDashboardAPI.Models;

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateTime JoinDate { get; set; }
    public decimal TotalSpent { get; set; }
    public int OrderCount { get; set; }
    public string Status { get; set; } = string.Empty;
}

public class CustomersResponse
{
    public List<Customer> Customers { get; set; } = new();
    public int TotalCount { get; set; }
    public int NewCustomersThisMonth { get; set; }
}

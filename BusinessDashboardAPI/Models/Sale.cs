namespace BusinessDashboardAPI.Models;

public class Sale
{
    public int Id { get; set; }
    public string OrderId { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
}

public class SalesResponse
{
    public List<Sale> Sales { get; set; } = new();
    public int TotalCount { get; set; }
    public decimal TotalRevenue { get; set; }
}

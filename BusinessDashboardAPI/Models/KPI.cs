namespace BusinessDashboardAPI.Models;

public class KPI
{
    public decimal TotalRevenue { get; set; }
    public decimal RevenueChange { get; set; }
    public int TotalOrders { get; set; }
    public decimal OrdersChange { get; set; }
    public int NewCustomers { get; set; }
    public decimal CustomersChange { get; set; }
    public decimal ConversionRate { get; set; }
    public decimal ConversionChange { get; set; }
    public DateTime CalculatedAt { get; set; }
}

public class RevenueData
{
    public List<string> Labels { get; set; } = new();
    public List<decimal> Values { get; set; } = new();
}

public class CategoryData
{
    public string Category { get; set; } = string.Empty;
    public decimal Percentage { get; set; }
    public decimal Amount { get; set; }
}

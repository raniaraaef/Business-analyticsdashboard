namespace BusinessDashboardAPI.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public int SalesCount { get; set; }
    public decimal Revenue { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
}

public class ProductsResponse
{
    public List<Product> Products { get; set; } = new();
    public int TotalCount { get; set; }
    public int LowStockCount { get; set; }
}

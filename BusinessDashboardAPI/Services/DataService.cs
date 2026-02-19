using BusinessDashboardAPI.Models;

namespace BusinessDashboardAPI.Services;

public class DataService
{
    private static List<Sale> _sales = new();
    private static List<Customer> _customers = new();
    private static List<Product> _products = new();

    public DataService()
    {
        if (_sales.Count == 0)
        {
            InitializeData();
        }
    }

    private void InitializeData()
    {
        // Initialize Sales with Egyptian data
        var random = new Random(42); // Fixed seed for consistent data
        var customers = new[] { "Rania Raaef", "Ahmed Hassan", "Fatma Ali", "Mahmoud Ibrahim", "Nour Khaled", "Sara Ahmed", "Omar Mahmoud", "Yasmin Said", "Karim Abdullah", "Mona Hussein" };
        var products = new[] { "Wireless Headphones", "Smart Watch", "Laptop", "Jacket", "Sports Shoes", "Coffee Machine", "Tablet", "Camera", "Backpack", "Sunglasses" };
        var categories = new[] { "Electronics", "Clothing", "Food", "Books", "Sports" };
        var statuses = new[] { "completed", "pending", "processing" };

        for (int i = 1; i <= 100; i++)
        {
            _sales.Add(new Sale
            {
                Id = i,
                OrderId = $"#ORD-2024-{i:D3}",
                CustomerName = customers[random.Next(customers.Length)],
                ProductName = products[random.Next(products.Length)],
                Amount = random.Next(500, 15000), // Egyptian Pounds
                Date = DateTime.Now.AddDays(-random.Next(0, 90)),
                Status = statuses[random.Next(statuses.Length)],
                Category = categories[random.Next(categories.Length)]
            });
        }

        // Initialize Customers with specific data
        _customers.Add(new Customer
        {
            Id = 1,
            Name = "Rania Raaef",
            Email = "raniaraaef00@gmail.com",
            Phone = "+20-10-1234-5678",
            JoinDate = DateTime.Now.AddDays(-180),
            TotalSpent = 45000,
            OrderCount = 12,
            Status = "Active"
        });

        var otherCustomers = new[] {
            new { Name = "Ahmed Hassan", Email = "ahmed.hassan@gmail.com", Phone = "+20-11-2345-6789" },
            new { Name = "Fatma Ali", Email = "fatma.ali@gmail.com", Phone = "+20-12-3456-7890" },
            new { Name = "Mahmoud Ibrahim", Email = "mahmoud.ibrahim@gmail.com", Phone = "+20-10-4567-8901" },
            new { Name = "Nour Khaled", Email = "nour.khaled@gmail.com", Phone = "+20-11-5678-9012" },
            new { Name = "Sara Ahmed", Email = "sara.ahmed@gmail.com", Phone = "+20-12-6789-0123" },
            new { Name = "Omar Mahmoud", Email = "omar.mahmoud@gmail.com", Phone = "+20-10-7890-1234" },
            new { Name = "Yasmin Said", Email = "yasmin.said@gmail.com", Phone = "+20-11-8901-2345" },
            new { Name = "Karim Abdullah", Email = "karim.abdullah@gmail.com", Phone = "+20-12-9012-3456" },
            new { Name = "Mona Hussein", Email = "mona.hussein@gmail.com", Phone = "+20-10-0123-4567" }
        };

        for (int i = 0; i < otherCustomers.Length; i++)
        {
            _customers.Add(new Customer
            {
                Id = i + 2,
                Name = otherCustomers[i].Name,
                Email = otherCustomers[i].Email,
                Phone = otherCustomers[i].Phone,
                JoinDate = DateTime.Now.AddDays(-random.Next(30, 365)),
                TotalSpent = random.Next(2000, 50000),
                OrderCount = random.Next(1, 50),
                Status = random.Next(2) == 0 ? "Active" : "Inactive"
            });
        }

        // Add more random customers
        for (int i = 11; i <= 50; i++)
        {
            _customers.Add(new Customer
            {
                Id = i,
                Name = customers[random.Next(customers.Length)],
                Email = $"customer{i}@gmail.com",
                Phone = $"+20-10-{random.Next(1000, 9999)}-{random.Next(1000, 9999)}",
                JoinDate = DateTime.Now.AddDays(-random.Next(0, 365)),
                TotalSpent = random.Next(2000, 50000),
                OrderCount = random.Next(1, 50),
                Status = random.Next(2) == 0 ? "Active" : "Inactive"
            });
        }

        // Initialize Products with Egyptian data
        var productData = new[] {
            new { Name = "Bluetooth Headphones", Category = "Electronics", Price = 1500, Stock = 45, Sales = 234, Revenue = 351000, Image = "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=400&h=300&fit=crop" },
            new { Name = "Smart Watch Pro", Category = "Electronics", Price = 3500, Stock = 32, Sales = 189, Revenue = 661500, Image = "https://images.unsplash.com/photo-1523275335684-37898b6baf30?w=400&h=300&fit=crop" },
            new { Name = "HP Laptop", Category = "Electronics", Price = 8500, Stock = 18, Sales = 156, Revenue = 1326000, Image = "https://images.unsplash.com/photo-1496181133206-80ce9b88a853?w=400&h=300&fit=crop" },
            new { Name = "Winter Jacket", Category = "Clothing", Price = 1200, Stock = 67, Sales = 298, Revenue = 357600, Image = "https://images.unsplash.com/photo-1551028719-00167b16eac5?w=400&h=300&fit=crop" },
            new { Name = "Nike Shoes", Category = "Sports", Price = 2200, Stock = 54, Sales = 412, Revenue = 906400, Image = "https://images.unsplash.com/photo-1542291026-7eec264c27ff?w=400&h=300&fit=crop" },
            new { Name = "Nespresso Machine", Category = "Electronics", Price = 4500, Stock = 23, Sales = 167, Revenue = 751500, Image = "https://images.unsplash.com/photo-1517668808822-9ebb02f2a0e6?w=400&h=300&fit=crop" },
            new { Name = "Samsung Tablet", Category = "Electronics", Price = 5500, Stock = 29, Sales = 203, Revenue = 1116500, Image = "https://images.unsplash.com/photo-1561154464-82e9adf32764?w=400&h=300&fit=crop" },
            new { Name = "Canon Camera", Category = "Electronics", Price = 9500, Stock = 12, Sales = 89, Revenue = 845500, Image = "https://images.unsplash.com/photo-1516035069371-29a1b244cc32?w=400&h=300&fit=crop" },
            new { Name = "Leather Bag", Category = "Clothing", Price = 1800, Stock = 41, Sales = 276, Revenue = 496800, Image = "https://images.unsplash.com/photo-1548036328-c9fa89d128fa?w=400&h=300&fit=crop" },
            new { Name = "Ray-Ban Sunglasses", Category = "Clothing", Price = 1500, Stock = 58, Sales = 345, Revenue = 517500, Image = "https://images.unsplash.com/photo-1572635196237-14b3f281503f?w=400&h=300&fit=crop" }
        };
        
        for (int i = 0; i < productData.Length; i++)
        {
            _products.Add(new Product
            {
                Id = i + 1,
                Name = productData[i].Name,
                Category = productData[i].Category,
                Price = productData[i].Price,
                Stock = productData[i].Stock,
                SalesCount = productData[i].Sales,
                Revenue = productData[i].Revenue,
                ImageUrl = productData[i].Image
            });
        }
    }

    public SalesResponse GetSales(string? period = null, int page = 1, int pageSize = 10)
    {
        var query = _sales.AsQueryable();

        if (!string.IsNullOrEmpty(period))
        {
            var startDate = period switch
            {
                "today" => DateTime.Today,
                "week" => DateTime.Today.AddDays(-7),
                "month" => DateTime.Today.AddMonths(-1),
                "year" => DateTime.Today.AddYears(-1),
                _ => DateTime.MinValue
            };

            if (startDate != DateTime.MinValue)
            {
                query = query.Where(s => s.Date >= startDate);
            }
        }

        var sales = query.OrderByDescending(s => s.Date)
                        .Skip((page - 1) * pageSize)
                        .Take(pageSize)
                        .ToList();

        return new SalesResponse
        {
            Sales = sales,
            TotalCount = query.Count(),
            TotalRevenue = query.Sum(s => s.Amount)
        };
    }

    public CustomersResponse GetCustomers(int page = 1, int pageSize = 10)
    {
        var customers = _customers
            .OrderByDescending(c => c.TotalSpent)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var newCustomersThisMonth = _customers
            .Count(c => c.JoinDate >= DateTime.Today.AddMonths(-1));

        return new CustomersResponse
        {
            Customers = customers,
            TotalCount = _customers.Count,
            NewCustomersThisMonth = newCustomersThisMonth
        };
    }

    public ProductsResponse GetProducts(int page = 1, int pageSize = 10)
    {
        var products = _products
            .OrderByDescending(p => p.Revenue)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var lowStockCount = _products.Count(p => p.Stock < 20);

        return new ProductsResponse
        {
            Products = products,
            TotalCount = _products.Count,
            LowStockCount = lowStockCount
        };
    }

    public KPI GetKPIs(string period = "month")
    {
        var startDate = period switch
        {
            "today" => DateTime.Today,
            "week" => DateTime.Today.AddDays(-7),
            "month" => DateTime.Today.AddMonths(-1),
            "year" => DateTime.Today.AddYears(-1),
            _ => DateTime.Today.AddMonths(-1)
        };

        var currentSales = _sales.Where(s => s.Date >= startDate).ToList();
        var previousSales = _sales.Where(s => s.Date >= startDate.AddMonths(-1) && s.Date < startDate).ToList();

        var totalRevenue = currentSales.Sum(s => s.Amount);
        var previousRevenue = previousSales.Sum(s => s.Amount);
        var revenueChange = previousRevenue > 0 ? ((totalRevenue - previousRevenue) / previousRevenue) * 100 : 0;

        var totalOrders = currentSales.Count;
        var previousOrders = previousSales.Count;
        var ordersChange = previousOrders > 0 ? ((decimal)(totalOrders - previousOrders) / previousOrders) * 100 : 0;

        var newCustomers = _customers.Count(c => c.JoinDate >= startDate);
        var previousCustomers = _customers.Count(c => c.JoinDate >= startDate.AddMonths(-1) && c.JoinDate < startDate);
        var customersChange = previousCustomers > 0 ? ((decimal)(newCustomers - previousCustomers) / previousCustomers) * 100 : 0;

        var conversionRate = 3.8m;
        var conversionChange = -2.1m;

        return new KPI
        {
            TotalRevenue = totalRevenue,
            RevenueChange = Math.Round(revenueChange, 1),
            TotalOrders = totalOrders,
            OrdersChange = Math.Round(ordersChange, 1),
            NewCustomers = newCustomers,
            CustomersChange = Math.Round(customersChange, 1),
            ConversionRate = conversionRate,
            ConversionChange = conversionChange,
            CalculatedAt = DateTime.Now
        };
    }

    public RevenueData GetRevenueData(string period = "month")
    {
        var data = new RevenueData();

        switch (period)
        {
            case "today":
                data.Labels = new List<string> { "12am", "4am", "8am", "12pm", "4pm", "8pm" };
                data.Values = new List<decimal> { 2000, 1500, 3500, 5000, 6500, 4000 };
                break;
            case "week":
                data.Labels = new List<string> { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };
                data.Values = new List<decimal> { 8500, 9200, 8800, 9500, 10200, 11000, 9800 };
                break;
            case "month":
                data.Labels = new List<string> { "Week 1", "Week 2", "Week 3", "Week 4" };
                data.Values = new List<decimal> { 45000, 52000, 48000, 65000 };
                break;
            case "year":
                data.Labels = new List<string> { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };
                data.Values = new List<decimal> { 120000, 135000, 145000, 158000, 162000, 175000, 188000, 195000, 202000, 215000, 225000, 240000 };
                break;
        }

        return data;
    }

    public List<CategoryData> GetCategoryData()
    {
        var categoryGroups = _sales
            .GroupBy(s => s.Category)
            .Select(g => new CategoryData
            {
                Category = g.Key,
                Amount = g.Sum(s => s.Amount),
                Percentage = 0
            })
            .ToList();

        var total = categoryGroups.Sum(c => c.Amount);
        foreach (var cat in categoryGroups)
        {
            cat.Percentage = total > 0 ? Math.Round((cat.Amount / total) * 100, 1) : 0;
        }

        return categoryGroups.OrderByDescending(c => c.Amount).ToList();
    }
}

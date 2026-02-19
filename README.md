# 📊 Business Analytics Dashboard

A modern, full-stack business analytics dashboard built with ASP.NET Core and vanilla JavaScript. Track your business metrics, manage customers, monitor inventory, and analyze sales data in real-time.

![Dashboard Preview](screenshot.png)

## ✨ Features

### 📈 Real-Time Analytics
- **KPI Tracking**: Monitor revenue, orders, customers, and conversion rates
- **Interactive Charts**: Visualize data with Chart.js (line charts, doughnut charts)
- **Sales Analytics**: Track sales by category and time period
- **Revenue Trends**: Monthly revenue visualization

### 👥 Customer Management
- Complete customer database with contact information
- Track customer spending and order history
- Filter and search capabilities
- Active/Inactive status tracking

### 📦 Product Inventory
- Product catalog with images
- Stock level monitoring
- Sales performance tracking
- Low stock alerts
- Category-based organization

### 🎨 Modern UI/UX
- Dark theme design
- Responsive layout (mobile, tablet, desktop)
- Smooth animations and transitions
- Interactive data tables
- Real-time data updates

## 🛠️ Tech Stack

### Frontend
- **HTML5** - Semantic markup
- **CSS3** - Modern styling with Flexbox & Grid
- **JavaScript (ES6)** - Vanilla JS for interactivity
- **Chart.js** - Data visualization library
- **Font Awesome** - Icon library

### Backend
- **ASP.NET Core 9.0** - Web API framework
- **C#** - Backend programming language
- **RESTful API** - Clean API architecture
- **CORS** - Cross-origin resource sharing enabled
- **In-Memory Data** - Fast data access (can be replaced with database)

## 🚀 Getting Started

### Prerequisites
- [.NET 9.0 SDK](https://dotnet.microsoft.com/download)
- Modern web browser (Chrome, Firefox, Edge)
- Python 3.x (for local HTTP server) or any HTTP server

### Installation

1. **Clone the repository**
```bash
git clone https://github.com/YOUR_USERNAME/business-dashboard.git
cd business-dashboard
```

2. **Start the API**
```bash
cd BusinessDashboardAPI
dotnet restore
dotnet run
```
The API will start on `http://localhost:5000`

3. **Start the Frontend**

Open a new terminal in the project root:

```bash
# Using Python
python -m http.server 3000

# Or using Node.js
npx http-server -p 3000
```

4. **Open in Browser**
```
http://localhost:3000/my-dashboard.html
```

## 📡 API Endpoints

### KPIs
```http
GET /api/kpi?period={today|week|month|year}
```

### Sales
```http
GET /api/sales?period={period}&page={page}&pageSize={size}
GET /api/sales/revenue?period={period}
GET /api/sales/categories
```

### Customers
```http
GET /api/customers?page={page}&pageSize={size}
```

### Products
```http
GET /api/products?page={page}&pageSize={size}
```

## 📊 Sample Data

The dashboard comes with pre-populated sample data:
- 100 sales transactions
- 50 customers
- 10 products
- Real-time KPI calculations

## 🎯 Key Learnings

This project helped me learn:
- Building RESTful APIs with ASP.NET Core
- Creating responsive web applications
- Data visualization with Chart.js
- State management in vanilla JavaScript
- CORS configuration and API security
- Modern CSS techniques (Grid, Flexbox, animations)

## 📸 Screenshots

### Dashboard Overview
![Dashboard](screenshots/dashboard.png)

### Sales Analytics
![Sales](screenshots/sales.png)

### Customer Management
![Customers](screenshots/customers.png)

### Product Catalog
![Products](screenshots/products.png)

## 🔮 Future Enhancements

- [ ] User authentication and authorization
- [ ] Database integration (SQL Server/PostgreSQL)
- [ ] Export data to Excel/PDF
- [ ] Advanced filtering and search
- [ ] Real-time notifications
- [ ] Multi-language support
- [ ] Mobile app version
- [ ] Dark/Light theme toggle

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## 📝 License

This project is open source and available under the [MIT License](LICENSE).

## 👤 Author

**Rania Raaef**
- Email: raniaraaef00@gmail.com
- LinkedIn: [Your LinkedIn Profile]
- GitHub: [@YOUR_USERNAME](https://github.com/YOUR_USERNAME)

## 🙏 Acknowledgments

- Chart.js for amazing data visualization
- Unsplash for product images
- Font Awesome for icons
- Microsoft for ASP.NET Core

---

⭐ If you found this project helpful, please give it a star!

Made with ❤️ by Rania Raaef

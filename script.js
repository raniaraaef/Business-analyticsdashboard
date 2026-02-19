// Business Dashboard - Main Application Script
// API Configuration
const API_BASE_URL = 'http://localhost:5000/api';

// Global State
let currentPage = 'dashboard';
let dashboardData = {
    kpi: null,
    sales: null,
    customers: null,
    products: null
};

// Initialize Dashboard
document.addEventListener('DOMContentLoaded', () => {
    initializeApp();
});

async function initializeApp() {
    setupEventListeners();
    await loadAllData();
    navigateToPage('dashboard');
}

// Event Listeners Setup
function setupEventListeners() {
    // Navigation
    document.querySelectorAll('.nav-item[data-page]').forEach(item => {
        item.addEventListener('click', (e) => {
            e.preventDefault();
            const page = e.currentTarget.getAttribute('data-page');
            navigateToPage(page);
        });
    });

    // Menu Toggle
    const menuToggle = document.getElementById('menuToggle');
    const sidebar = document.getElementById('sidebar');
    if (menuToggle) {
        menuToggle.addEventListener('click', () => {
            sidebar.classList.toggle('collapsed');
        });
    }

    // Theme Toggle
    const themeToggle = document.getElementById('themeToggle');
    if (themeToggle) {
        themeToggle.addEventListener('click', toggleTheme);
    }

    // Profile Dropdown
    const profileTrigger = document.getElementById('profileTrigger');
    const profileMenu = document.getElementById('profileMenu');
    if (profileTrigger && profileMenu) {
        profileTrigger.addEventListener('click', () => {
            profileMenu.classList.toggle('show');
        });
    }

    // Settings Theme Toggle
    document.addEventListener('click', (e) => {
        if (e.target.id === 'settingsThemeToggle') {
            toggleTheme();
        }
    });
}

// Data Loading Functions
async function loadAllData() {
    showLoading(true);
    
    try {
        const [kpi, sales, customers, products] = await Promise.all([
            fetchAPI('/kpi?period=month'),
            fetchAPI('/sales?period=month&page=1&pageSize=50'),
            fetchAPI('/customers?page=1&pageSize=50'),
            fetchAPI('/products?page=1&pageSize=50')
        ]);

        dashboardData = { kpi, sales, customers, products };
        console.log('✅ Data loaded successfully:', dashboardData);
    } catch (error) {
        console.error('❌ Error loading data:', error);
        showError('فشل تحميل البيانات. تأكد من تشغيل الـ API على http://localhost:5000');
    } finally {
        showLoading(false);
    }
}

async function fetchAPI(endpoint) {
    const response = await fetch(`${API_BASE_URL}${endpoint}`);
    if (!response.ok) {
        throw new Error(`HTTP error! status: ${response.status}`);
    }
    return await response.json();
}

// Navigation
function navigateToPage(page) {
    currentPage = page;
    
    // Update active nav item
    document.querySelectorAll('.nav-item').forEach(item => {
        item.classList.remove('active');
    });
    document.querySelector(`.nav-item[data-page="${page}"]`)?.classList.add('active');
    
    // Render page content
    renderPage(page);
}

function renderPage(page) {
    const mainContent = document.getElementById('mainContent');
    
    if (!PageTemplates || !PageTemplates[page]) {
        mainContent.innerHTML = '<div class="error">الصفحة غير موجودة</div>';
        return;
    }
    
    mainContent.innerHTML = PageTemplates[page]();
    
    // Initialize page-specific functionality
    switch(page) {
        case 'dashboard':
            initDashboardPage();
            break;
        case 'sales':
            initSalesPage();
            break;
        case 'customers':
            initCustomersPage();
            break;
        case 'products':
            initProductsPage();
            break;
        case 'settings':
            initSettingsPage();
            break;
    }
}

// Dashboard Page
function initDashboardPage() {
    if (!dashboardData.kpi) return;
    
    const kpi = dashboardData.kpi;
    
    // Update KPI values
    updateElement('totalRevenue', `${kpi.totalRevenue.toLocaleString()} ج.م`);
    updateElement('totalOrders', kpi.totalOrders);
    updateElement('newCustomers', kpi.newCustomers);
    updateElement('conversionRate', `${kpi.conversionRate}%`);
    
    // Update trends
    updateTrend('revenueTrend', kpi.revenueChange);
    updateTrend('ordersTrend', kpi.ordersChange);
    updateTrend('customersTrend', kpi.customersChange);
    updateTrend('conversionTrend', kpi.conversionChange);
    
    // Initialize charts
    initRevenueChart();
    initCategoryChart();
    initTrafficChart();
}

function updateElement(id, value) {
    const element = document.getElementById(id);
    if (element) element.textContent = value;
}

function updateTrend(id, change) {
    const element = document.getElementById(id);
    if (!element) return;
    
    const isPositive = change >= 0;
    element.className = `kpi-trend ${isPositive ? 'positive' : 'negative'}`;
    element.innerHTML = `
        <i class="fas fa-arrow-${isPositive ? 'up' : 'down'}"></i> ${Math.abs(change)}%
    `;
}

// Sales Page
function initSalesPage() {
    if (!dashboardData.sales) return;
    
    const { sales, totalRevenue, totalCount } = dashboardData.sales;
    
    updateElement('salesRevenue', `${totalRevenue.toLocaleString()} ج.م`);
    updateElement('salesCount', totalCount);
    
    const completed = sales.filter(s => s.status === 'completed').length;
    const pending = sales.filter(s => s.status === 'pending').length;
    
    updateElement('completedSales', completed);
    updateElement('pendingSales', pending);
    
    renderSalesTable(sales);
}

function renderSalesTable(sales) {
    const tbody = document.getElementById('salesTableBody');
    if (!tbody) return;
    
    tbody.innerHTML = sales.map(sale => `
        <tr>
            <td><strong>${sale.orderId}</strong></td>
            <td>${sale.customerName}</td>
            <td>${sale.productName}</td>
            <td>${sale.category}</td>
            <td><strong>${sale.amount.toLocaleString()} ج.م</strong></td>
            <td>${formatDate(sale.orderDate)}</td>
            <td><span class="status-badge ${sale.status}">${translateStatus(sale.status)}</span></td>
        </tr>
    `).join('');
}

// Customers Page
function initCustomersPage() {
    if (!dashboardData.customers) return;
    
    const { customers, totalCount, newCustomersThisMonth } = dashboardData.customers;
    
    updateElement('totalCustomersCount', totalCount);
    updateElement('activeCustomers', customers.filter(c => c.status === 'Active').length);
    updateElement('newCustomersMonth', newCustomersThisMonth);
    
    const avgValue = customers.reduce((sum, c) => sum + c.totalSpent, 0) / customers.length;
    updateElement('avgCustomerValue', `${Math.round(avgValue).toLocaleString()} ج.م`);
    
    renderCustomersTable(customers);
}

function renderCustomersTable(customers) {
    const tbody = document.getElementById('customersTableBody');
    if (!tbody) return;
    
    tbody.innerHTML = customers.map(customer => `
        <tr>
            <td>${customer.id}</td>
            <td><strong>${customer.name}</strong></td>
            <td>${customer.email}</td>
            <td>${customer.phone}</td>
            <td>${formatDate(customer.joinDate)}</td>
            <td><strong>${customer.totalSpent.toLocaleString()} ج.م</strong></td>
            <td>${customer.orderCount}</td>
            <td><span class="status-badge ${customer.status.toLowerCase()}">${customer.status}</span></td>
        </tr>
    `).join('');
}

// Products Page
function initProductsPage() {
    if (!dashboardData.products) return;
    
    const { products, totalCount, lowStockCount } = dashboardData.products;
    
    updateElement('totalProductsCount', totalCount);
    updateElement('lowStockProducts', lowStockCount);
    
    const totalRevenue = products.reduce((sum, p) => sum + p.revenue, 0);
    updateElement('totalProductRevenue', `${totalRevenue.toLocaleString()} ج.م`);
    
    const topSelling = products.filter(p => p.salesCount > 50).length;
    updateElement('topSellingCount', topSelling);
    
    renderProductsGrid(products);
}

function renderProductsGrid(products) {
    const grid = document.getElementById('productsGrid');
    if (!grid) return;
    
    grid.innerHTML = products.map(product => `
        <div class="product-card">
            <img src="${product.imageUrl}" alt="${product.name}" class="product-image">
            <div class="product-info">
                <h3 class="product-name">${product.name}</h3>
                <p class="product-category">${product.category}</p>
                <div class="product-price">${product.price.toLocaleString()} ج.م</div>
                <div class="product-stock ${product.stock < 20 ? 'low' : ''}">
                    المخزون: ${product.stock}
                </div>
                <div class="product-stats">
                    <span>المبيعات: ${product.salesCount}</span>
                    <span>الإيرادات: ${product.revenue.toLocaleString()} ج.م</span>
                </div>
            </div>
        </div>
    `).join('');
}

// Settings Page
function initSettingsPage() {
    const themeToggle = document.getElementById('settingsThemeToggle');
    if (themeToggle) {
        themeToggle.checked = document.body.classList.contains('dark-mode');
    }
}

// Charts
async function initRevenueChart() {
    try {
        const data = await fetchAPI('/sales/revenue?period=month');
        const ctx = document.getElementById('revenueChart');
        if (!ctx) return;
        
        new Chart(ctx, {
            type: 'line',
            data: {
                labels: data.labels,
                datasets: [{
                    label: 'الإيرادات',
                    data: data.values,
                    borderColor: '#6366f1',
                    backgroundColor: 'rgba(99, 102, 241, 0.1)',
                    borderWidth: 3,
                    fill: true,
                    tension: 0.4
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: { display: false }
                },
                scales: {
                    y: {
                        beginAtZero: true,
                        ticks: {
                            callback: (value) => `${(value / 1000).toFixed(0)}k ج.م`
                        }
                    }
                }
            }
        });
    } catch (error) {
        console.error('Error loading revenue chart:', error);
    }
}

async function initCategoryChart() {
    try {
        const data = await fetchAPI('/sales/categories');
        const ctx = document.getElementById('categoryChart');
        if (!ctx) return;
        
        new Chart(ctx, {
            type: 'doughnut',
            data: {
                labels: data.categories,
                datasets: [{
                    data: data.values,
                    backgroundColor: [
                        '#6366f1', '#8b5cf6', '#ec4899', '#f59e0b', '#10b981'
                    ]
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false
            }
        });
    } catch (error) {
        console.error('Error loading category chart:', error);
    }
}

function initTrafficChart() {
    const ctx = document.getElementById('trafficChart');
    if (!ctx) return;
    
    new Chart(ctx, {
        type: 'pie',
        data: {
            labels: ['بحث مباشر', 'وسائل التواصل', 'إعلانات', 'أخرى'],
            datasets: [{
                data: [45, 25, 20, 10],
                backgroundColor: ['#6366f1', '#8b5cf6', '#ec4899', '#f59e0b']
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false
        }
    });
}

// Utility Functions
function formatDate(dateString) {
    const date = new Date(dateString);
    return date.toLocaleDateString('ar-EG', { 
        year: 'numeric', 
        month: 'short', 
        day: 'numeric' 
    });
}

function translateStatus(status) {
    const translations = {
        'completed': 'مكتمل',
        'pending': 'قيد الانتظار',
        'processing': 'قيد المعالجة',
        'Active': 'نشط',
        'Inactive': 'غير نشط'
    };
    return translations[status] || status;
}

function toggleTheme() {
    document.body.classList.toggle('dark-mode');
    const isDark = document.body.classList.contains('dark-mode');
    localStorage.setItem('theme', isDark ? 'dark' : 'light');
    
    const icon = document.querySelector('#themeToggle i');
    if (icon) {
        icon.className = isDark ? 'fas fa-sun' : 'fas fa-moon';
    }
}

function showLoading(show) {
    const overlay = document.getElementById('loadingOverlay');
    if (overlay) {
        overlay.style.display = show ? 'flex' : 'none';
    }
}

function showError(message) {
    const mainContent = document.getElementById('mainContent');
    if (mainContent) {
        mainContent.innerHTML = `
            <div class="error-container">
                <i class="fas fa-exclamation-triangle"></i>
                <h2>حدث خطأ</h2>
                <p>${message}</p>
                <button class="btn-primary" onclick="location.reload()">
                    <i class="fas fa-redo"></i> إعادة المحاولة
                </button>
            </div>
        `;
    }
}

// Dashboard Object for Global Access
window.dashboard = {
    navigateToPage,
    loadAllData,
    downloadReport: (type) => {
        console.log(`Downloading ${type} report...`);
        alert(`تحميل تقرير ${type}...`);
    },
    saveSettings: () => {
        console.log('Saving settings...');
        alert('تم حفظ الإعدادات بنجاح!');
    }
};

console.log('✅ Dashboard script loaded successfully');

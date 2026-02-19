# 🚀 How to Run the Project

## Quick Start

### Step 1: Start the API
```bash
cd BusinessDashboardAPI
dotnet run
```
API will run on: `http://localhost:5000`

### Step 2: Start the Frontend
Open a new terminal in the project root:

```bash
# Using Python
python -m http.server 3000

# OR using Node.js
npx http-server -p 3000
```

### Step 3: Open in Browser
```
http://localhost:3000
```

That's it! 🎉

---

## Troubleshooting

**API not starting?**
```bash
cd BusinessDashboardAPI
dotnet restore
dotnet build
dotnet run
```

**Port already in use?**
Change the port number:
```bash
python -m http.server 8080
```
Then open: `http://localhost:8080`

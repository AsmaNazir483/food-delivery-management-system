# FoodExpress — WinForms Project
## Setup Instructions

### 1. Database Setup
1. Open **phpMyAdmin** or **MySQL Workbench**
2. Run `database_schema.sql` — it will create the database and all tables with sample data

### 2. Update Connection String
Open `DL/DBHelper.cs` and update your MySQL credentials:
```csharp
"server=localhost;port=3306;database=fooddelivery;uid=root;password=YOUR_PASSWORD;"
```

### 3. Open in Visual Studio
1. Open `midproject_winform.csproj` in Visual Studio 2019/2022
2. Right-click project → **Manage NuGet Packages** → Install `MySql.Data`
3. Press **F5** to run

---

## Customer Panel Features

| Feature            | Description                                                        |
|--------------------|--------------------------------------------------------------------|
| Register           | Full details: Name, Email, Phone, Address, Password                |
| Login              | Email + Password authentication                                    |
| Dashboard          | Welcome screen with stats and recent orders                        |
| View Restaurants   | Browse all partner restaurants                                     |
| View Menu          | See menu items per restaurant with prices                          |
| Place Order        | Select restaurant, add items to cart, auto-assign free driver      |
| My Orders          | View all orders with driver name, phone, and status                |
| My Bill            | Total spent, paid, pending amounts with order breakdown            |
| Track Delivery     | Visual progress bar — Placed → Confirmed → Preparing → Delivered   |
| Complaint          | Submit complaint and view history                                  |

## Admin Panel
- Login: **username:** admin / **password:** admin123
- View/update orders, restaurants, drivers, menu items, customers

## Color Theme
- Background: Dark (#0F0F14)
- Accent: Orange (#FF8C00)
- Success: Green | Warning: Yellow | Danger: Red
- Font: Segoe UI throughout

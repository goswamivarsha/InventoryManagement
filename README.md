# Inventory Management System

## Project Overview
The Inventory Management System is a web-based application developed using ASP.NET Core MVC. It helps an administrator manage products, purchases, sales, inventory stock, and business reports from a centralized dashboard.

## Features

- **Dashboard:** View important inventory information.
- **Product Management:** Add, update, view, and manage products.
- **Purchase Management:** Record and manage product purchases.
- **Sales Management:** Record sales and manage stock automatically.
- **Stock Management:** Track available product quantities.
- **Reports:** View inventory and business reports.
- **Admin Authentication:** Secure administrator login.

## Technologies Used

- ASP.NET Core MVC
- C#
- Entity Framework Core
- Microsoft SQL Server LocalDB
- HTML5
- CSS3
- JavaScript
- Bootstrap
- ASP.NET Core Identity
- Visual Studio

## Project Structure

```text
InventoryManagement/
├── Controllers/
├── Models/
├── Views/
├── Data/
├── wwwroot/
├── Migrations/
├── appsettings.json
└── Program.cs
```

## Database

The project uses Microsoft SQL Server LocalDB.

Database Name: `InventoryManagementDB`

## How to Run the Project

1. Clone this repository:

```bash
git clone https://github.com/goswamivarsha/InventoryManagement.git
```

2. Open the solution in Visual Studio.

3. Check the database connection string in your local configuration.

4. Restore NuGet packages.

5. Build the project.

6. Run the application using Visual Studio or:

```bash
dotnet run
```

## Project Purpose

This project was developed to simplify inventory operations by managing products, purchases, sales, stock quantities, and reports in one application.

## Developer

**Varsha Goswami**

## License

This project is available for educational and learning purposes.

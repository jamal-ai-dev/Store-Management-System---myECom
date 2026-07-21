# 🏪 Store Management System - myECom

<p align="center">

Desktop-based Point of Sale (POS) & Store Management System built using C# Windows Forms and Microsoft SQL Server.

</p>

---

# 📌 Project Overview

**Store Management System - myECom** is a desktop-based Point of Sale (POS) and Store Management System developed using **C# Windows Forms (.NET Framework)** and **Microsoft SQL Server**.

The application is designed to simplify retail business operations by integrating inventory management, sales processing, invoice generation, authentication, reporting, and business analytics into a single desktop solution.

One of the key features of the system is the **Live Forecast Graph**, which provides a graphical visualization of sales trends and historical data to help users analyze business performance and make informed decisions.

The project follows Object-Oriented Programming (OOP) principles and demonstrates practical implementation of desktop application development, SQL Server integration, data visualization, and report generation using RDLC.

---

# ✨ Features

## Authentication

- User Login
- User Registration
- Role Based Authentication
- Secure User Validation

---

## 📊 Dashboard

- Interactive Dashboard
- Business Statistics
- Sales Overview
- Inventory Summary
- Graphical Business Insights
- Quick Navigation

---

## Inventory Management

- Add Products
- Update Products
- Delete Products
- Search Products
- Product Stock Management

---

## Sales Management

- Create New Sale
- Generate Invoice
- Calculate Total Amount
- Sales History
- Customer Transactions

---

## Invoice System

- Invoice Generation
- Printable Invoice
- RDLC Reports

---

## Reporting

- Sales Reports
- Invoice Reports
- Report Viewer
- RDLC Integration

---

## Forecast Module

- Forecast Analysis
- Data Visualization

---

## Database

- Microsoft SQL Server
- SQL Script Included
- CRUD Operations
- Relational Database

---

# 🛠 Technologies Used

| Technology | Description |
|------------|-------------|
| Language | C# |
| Framework | .NET Framework |
| IDE | Visual Studio |
| UI | Windows Forms (WinForms) |
| Database | Microsoft SQL Server |
| Reporting | RDLC Report Viewer |
| Architecture | Object-Oriented Programming (OOP) |

---

# 📁 Project Structure

```
myECom
│
├── Dashboard
├── Login
├── Signup
├── Sales
├── Inventory
├── Invoice
├── Reports
├── Forecast
├── Sales History
├── SQL Database Script
└── Program.cs
```

---

# 🚀 Getting Started

## 1. Clone Repository

```bash
git clone https://github.com/jamal-ai-dev/store-management-system-myecom.git
```

or download the ZIP file.

---

## 2. Open Project

Open the solution file

```
myECom.sln
```

using **Visual Studio**.

---

## 3. Create Database

Open SQL Server Management Studio (SSMS).

Create a new database.

Run the provided SQL script:

```
myComDBSQL.sql
```

This will create all required tables and sample database objects.

---

# ⚠ Important Database Configuration

The project currently uses the following SQL Server connection:

```csharp
Data Source=JAMALNASIR\SQLEXPRESS01;
Initial Catalog=myECom;
Integrated Security=True;
```

If you are using a different SQL Server instance, **you must change the server name** in the connection string.

For example:

Current:

```csharp
Data Source=JAMALNASIR\SQLEXPRESS01;
```

Change it to your SQL Server instance:

```csharp
Data Source=YOUR-PC-NAME\SQLEXPRESS;
```

or

```csharp
Data Source=DESKTOP-XXXX\SQLEXPRESS;
```

or

```csharp
Data Source=localhost;
```

depending on your SQL Server installation.

You can find the connection string inside files where `SqlConnection` is initialized.

---

# ▶ How to Run

1. Open the solution.
2. Restore NuGet Packages.
3. Build the project.
4. Make sure SQL Server is running.
5. Update the SQL Server connection string.
6. Run the application.

---

=

## 📸 Screenshots

### Login
![Login](screenshots/login.jpg)

### Dashboard
![Dashboard](screenshots/dashboard.jpg)

### Inventory
![Inventory](screenshots/inventory.jpg)

### Sales
![Sales](screenshots/saleshistory.jpg)

### Sales Forecast
![SalesForecast](screenshots/salesforecast.jpg)

---

# 💡 Future Improvements

- Barcode Scanner
- Customer Management
- Supplier Management
- Purchase Module
- Email Invoice
- PDF Export
- Cloud Database
- Multi-Store Support
- Backup & Restore
- Dark Theme

---

# 📚 Learning Objectives

This project demonstrates:

- Object-Oriented Programming (OOP)
- Windows Forms Development
- SQL Server Integration
- CRUD Operations
- Authentication System
- Reporting using RDLC
- Dashboard Development
- Inventory Management
- POS Workflow
- Desktop Application Development

---

# 🤝 Contributing

Contributions, suggestions, and improvements are always welcome.

Feel free to fork this repository and submit a pull request.

---

# 📄 License

This project is intended for educational and learning purposes.

Feel free to use and modify it for personal or academic projects.

---

# 👨‍💻 Author

**Muhammad Jamal Nasir**

GitHub:
https://github.com/jamal-ai-dev

If you found this project helpful, don't forget to ⭐ the repository.

Happy Coding! 🚀
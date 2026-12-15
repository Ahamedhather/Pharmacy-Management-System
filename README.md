# 💊 Pharmacy Management System (C# & MySQL)

## 📌 About the Project

The **Pharmacy Management System** is a desktop-based application developed using C# Windows Forms and MySQL. This system helps pharmacies manage their daily activities efficiently, including user management, medicine management, prescriptions, sales and billing, inventory control, and reports.

The system provides a user-friendly interface to manage pharmacy operations, maintain medicine stock, generate sales invoices, and monitor medicine expiry dates.

## 🚀 Features

### 🔐 1. Login Management
- Secure user login.
- Three types of user access.
- Role-based dashboard navigation.

### 👥 2. User Management
- Add new users.
- Update user details.
- Delete user accounts.
- View user records using DataGridView.
- Search users.

### 💊 3. Medicine Management
- Add new medicines.
- Update medicine information.
- Delete medicine records.
- Search medicines.
- Manage medicine categories:
  - Tablet
  - Syrup
  - Capsule
  - Injection
  - Ointment

### 📝 4. Prescription Management
- Add patient prescriptions.
- Record doctor and medicine details.
- Manage dosage and quantity.
- Update and delete prescriptions.
- Search prescription records.
- Print prescriptions.

### 🧾 5. Sales & Billing
- Select medicines from the database.
- Automatically load medicine prices.
- Automatically calculate item totals.
- Calculate the invoice grand total.
- Generate sales invoices.
- Automatically update medicine stock after sales.

### 📦 6. Inventory Control
- View available medicine stock.
- Monitor low-stock medicines.
- Identify expired medicines.
- Receive near-expiry alerts.
- Update medicine stock quantities.

### 📊 7. Reports & Analytics
- Generate daily sales reports.
- Generate monthly sales reports.
- View top-selling medicines.
- Generate low-stock reports.
- Display sales analytics using charts.
- Print reports using PrintDocument.

## 🛠️ Technologies Used

| Technology | Purpose |
|---|---|
| C# | Application Development |
| Windows Forms | Desktop User Interface |
| MySQL | Database Management |
| XAMPP | Local MySQL Server |
| Visual Studio 2022 | Development Environment |
| .NET Framework | Application Framework |

## 🗄️ Database

**Database Name:** `pharmacydb`

Main database tables:

- users
- medicines
- prescriptions
- sales
- sale_items

## ⚙️ Installation & Setup

### Prerequisites

1. Install Visual Studio 2022.
2. Install XAMPP.
3. Install MySQL Connector for .NET.
4. Start Apache and MySQL from XAMPP.

### Database Configuration

1. Open XAMPP Control Panel.
2. Start MySQL.
3. Open phpMyAdmin.
4. Create a database named `pharmacydb`.
5. Import the `pharmacydb.sql` file from the project.
6. Open the project in Visual Studio.
7. Configure your MySQL connection string.

Example connection string:

```csharp
string connectionString =
"Server=localhost;Database=pharmacydb;Uid=root;Pwd=;";
```

8. Build and run the project.

## ▶️ How to Run

1. Download or clone this repository.
2. Extract the project files.
3. Import the database into MySQL.
4. Open `Pharmacy Management System.sln` in Visual Studio.
5. Configure the database connection.
6. Build the solution.
7. Run the application.

## 🎥 Project Demo

Watch the project demonstration on YouTube:

[▶️ Pharmacy Management System – Project Demo](https://youtu.be/X8TvpHB-8zk?si=nwyaKm_TwOSpySTo)

## 📂 GitHub Repository

[Pharmacy Management System – Source Code](https://github.com/Ahamedhather/Pharmacy-Management-System)

## 👨‍💻 Developer

**Ahamed Hather**

GitHub: [@Ahamedhather](https://github.com/Ahamedhather)

## 📄 License

This project is developed for educational purposes.

---

⭐ If you find this project useful, please consider giving the repository a star!

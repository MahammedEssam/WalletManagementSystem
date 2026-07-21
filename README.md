# Wallet Management System (Backend API)

A robust, enterprise-grade RESTful API built with **.NET Core** and **SQL Server**, designed using **3-Tier Architecture** to manage digital wallets and execute secure financial transactions.

---

## 🌟 Key Features

* **Wallet Management:** Create and retrieve wallet details.
* **Money Transfer:** Perform instant funds transfers between wallets using database-level transactions.
* **Transaction History (Audit Trail):** Complete history tracking for all financial transfers associated with each wallet.
* **ACID Compliance:** Guarantees data integrity using SQL Server Transactions (`BEGIN TRANSACTION`, `COMMIT`, `ROLLBACK`).

---

## 🏗️ Architecture & Technical Highlights

* **3-Tier Architecture:** Clear separation between **Presentation Layer (Web API)**, **Business Logic Layer (BLL)**, and **Data Access Layer (DAL)**.
* **Loose Coupling:** Extensive use of **Interfaces** and **Dependency Injection (DI)** using .NET IoC container.
* **Database Access:** High-performance database interaction using raw **ADO.NET** coupled with **Stored Procedures**.
* **DTO Pattern:** Clean Data Transfer Objects used to shield domain entities.

---

## 🛠️ Tech Stack

* **Framework:** .NET 8 / ASP.NET Core Web API
* **Database:** SQL Server
* **Data Access:** ADO.NET (Stored Procedures)
* **API Documentation:** Swagger / OpenAPI

---

## 🚀 How to Run

1. **Clone the repository:**
   ```bash
   git clone [https://github.com/YOUR_USERNAME/WalletSystem.git](https://github.com/YOUR_USERNAME/WalletSystem.git)

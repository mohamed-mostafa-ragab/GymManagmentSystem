# 🏋️ Gym Management System

A web-based **Gym Management System** built using **ASP.NET MVC** and structured with a **3-Tier Architecture** to simulate real-world gym operations.

The system allows administrators to manage gym members, trainers, sessions, and memberships while applying clean architecture principles and maintainable code practices.

---

# 📌 Project Overview

Managing gym operations manually can be inefficient and error-prone.
This system provides a structured solution for handling gym management tasks such as member registration, trainer management, session scheduling, and membership tracking.

The project focuses not only on functionality but also on implementing **software engineering best practices and scalable architecture**.

---

# 🚀 Features

### 👤 Member Management

* Add new members
* View members list
* Update member information
* Delete members

### 🏋️ Trainer Management

* Add trainers
* Manage trainer details
* Assign trainers to sessions

### 📅 Session Management

* Create training sessions
* Manage session schedules
* Assign trainers to sessions

### 💳 Membership Management

* Register memberships
* Cancel memberships
* Track active memberships

### 📖 Booking System

* Members can book gym sessions
* Prevent booking conflicts

---

# 🏗 Architecture

This project follows **3-Tier Architecture** to separate responsibilities and improve maintainability.

### 1️⃣ Presentation Layer (PL)

Handles user interaction and UI rendering.

Responsibilities:

* Controllers
* Views
* ViewModels
* User input handling

### 2️⃣ Business Logic Layer (BLL)

Contains application logic and business rules.

Responsibilities:

* Services
* Validation rules
* Business operations

### 3️⃣ Data Access Layer (DAL)

Responsible for database communication.

Responsibilities:

* Entities
* Repositories
* Database context

### Architecture Flow

Presentation Layer (MVC)
⬇
Business Logic Layer (Services)
⬇
Data Access Layer (Repositories)
⬇
Database

---

# 🧠 Design Patterns & Concepts Used

* Dependency Injection
* Repository Pattern
* Unit Of Work Pattern
* AutoMapper
* Separation of Concerns
* SOLID Principles
* 3-Tier Architecture

---

# 🧰 Technologies Used

* ASP.NET MVC
* C#
* .NET
* SQL Server
* Entity Framework
* AutoMapper
* Dependency Injection

---

# 📂 Project Structure

GymManagementSystem
│
├── GymManagementPL (Presentation Layer)
│   ├── Controllers
│   ├── Views
│   └── ViewModels
│
├── GymManagementBLL
│   ├── Services
│   ├── Interfaces
│   └── ViewModels
│
├── GymManagementDAL
│   ├── Entities
│   ├── Repositories
│   └── Data
│
└── Database

---

# ⚙️ Business Rules

The system implements several important business rules:

* A membership can only be created if the member exists in the system.
* A membership must be linked to an existing membership plan.
* A member cannot have more than one active membership.
* Sessions can only be booked if the membership is active.
* Trainers must exist before assigning them to sessions.

---

# 🚀 How to Run the Project

### 1️⃣ Clone the repository

git clone https://github.com/mohamed-mostafa-ragab/GymManagmentSystem.git

### 2️⃣ Open the solution

Open the project using **Visual Studio**.

### 3️⃣ Configure the database

Update the **connection string** in:

appsettings.json

### 4️⃣ Apply database migrations (if required)

Update the database using Entity Framework.

### 5️⃣ Run the project

Press **F5** or run the project from Visual Studio.

---

# 📚 Learning Outcomes

Through this project, I practiced:

* Building applications using **ASP.NET MVC**
* Implementing **3-Tier Architecture**
* Applying **Repository and Unit Of Work patterns**
* Structuring a scalable backend
* Writing clean and maintainable code
* Managing business rules in the service layer

---

# 👨‍💻 Author

**Mohamed Mostafa Ragab**

GitHub:
https://github.com/mohamed-mostafa-ragab

---

# ⭐ Support

If you find this project helpful, feel free to **star the repository**.

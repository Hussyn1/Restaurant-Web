# WebApplication2 Project Guide

This guide explains how to run, analyze, and understand the `WebApplication2` project.

## 🚀 How to Run the Project

### Prerequisites
- **.NET SDK**: Ensure you have [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) installed.
- **MongoDB**: The project is configured to use a remote MongoDB Atlas cluster. Ensure you have internet access.

### Execution Steps
1. **Open Terminal**: Navigate to the project root: `f:\WebApplication2\WebApplication2`
2. **Restore Dependencies**: 
   ```powershell
   dotnet restore
   ```
3. **Build the Project**:
   ```powershell
   dotnet build
   ```
4. **Run the Application**:
   ```powershell
   dotnet run
   ```
5. **Access the App**: Once running, look for the local URL (usually `https://localhost:7021` or `http://localhost:5245`) in the terminal output and open it in your browser.

---

## 🏗️ Project Analysis

### Architecture: ASP.NET Core MVC
The project follows the Model-View-Controller (MVC) pattern:
- **Models**: Defines data structures for `MenuItem`, `Reservation`, `User`, and `Order`.
- **Views**: Razor templates (`.cshtml`) for the UI, located in the `Views` folder.
- **Controllers**: Logic for handling web requests (e.g., `HomeController`, `MenuController`).

### 🛠️ Key Components
- **Startup (`Program.cs`)**: Registers services like `MongoDbService`, configures Cookies authentication, and sets up middleware for sessions and routing.
- **Services (`MongoDbService.cs`)**: Handles all interactions with the MongoDB database. It manages collections for `Reservations`, `MenuItem`, and `Users`.
- **Configuration (`appsettings.json`)**: Contains the MongoDB connection string and database names.

### 🗄️ Database Strategy
- **Primary DB**: MongoDB (Active). Used for Reservations and Menu management.
- **Secondary DB**: SQL Server (Inactive). There are remnants of Entity Framework (`AppDbContext.cs`), but it is currently commented out in `Program.cs`.

---

## 📂 Folder Overview
- `/Controllers`: Request handling logic.
- `/Models`: Data representations.
- `/Views`: UI templates.
- `/wwwroot`: Static assets (CSS, JS, Images).
- `/Services`: External integrations (MongoDB).

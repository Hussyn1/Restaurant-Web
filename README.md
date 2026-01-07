# CraveBite - Restaurant Management System

CraveBite is a premium restaurant management web application built with ASP.NET Core and MongoDB. It features a stunning, dynamic user interface for customers and a powerful backend dashboard for administrators to manage menu items, orders, and reservations.

## ✨ Features

- **Dynamic Frontend**: A beautiful, responsive design with animations (AOS), carousels (Owl Carousel), and lightbox (Venobox).
- **Secure Authentication**: Custom authentication system with roles (User/Admin).
- **Admin Dashboard**:
  - Live statistics for orders, menu items, and reservations.
  - Complete Menu Management (Create, Read, Update, Delete).
  - Order Tracking and status updates.
  - Reservation Management.
- **Customer Experience**:
  - Browsable menu with categories.
  - Integrated Cart system.
  - Table booking/reservation system.

## 🛠️ Tech Stack

- **Framework**: ASP.NET Core 8.0 (MVC)
- **Database**: MongoDB (Atlas)
- **Frontend**: HTML5, CSS3 (Vanilla), JavaScript, jQuery, Bootstrap
- **Icons**: IcoFont, Boxicons
- **Fonts**: Google Fonts (Playfair Display, Open Sans, Poppins)

## 🚀 Getting Started

### Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [MongoDB Atlas](https://www.mongodb.com/cloud/atlas) account (or local MongoDB)

### Installation

1. **Clone the repository**:
   ```bash
   git clone <your-repo-url>
   cd WebApplication2
   ```

2. **Configure Database**:
   Open `appsettings.json` and update your MongoDB Connection String and Database name:
   ```json
   "MongoDB": {
     "ConnectionString": "your_mongodb_connection_string",
     "DatabaseName": "CraveBiteDB"
   }
   ```

3. **Run the application**:
   ```bash
   dotnet run
   ```
   The application will be available at `http://localhost:5012` (or the port specified in your console).

## 📂 Project Structure

- `Controllers/`: Application logic and routing.
- `Models/`: Data structures and BSON mapping for MongoDB.
- `Services/`: Database interaction layer (`MongoDbService`).
- `Views/`: Razor pages for the UI.
- `wwwroot/`: Static assets (CSS, JS, Images, Vendors).

---

## 🔝 How to Push to GitHub

If you haven't initialized Git in your project yet, follow these steps:

1. **Initialize Git**:
   ```bash
   git init
   ```

2. **Create a .gitignore**:
   Ensure you aren't pushing build folders. Create a file named `.gitignore` in the root:
   ```text
   bin/
   obj/
   .vs/
   *.user
   ```

3. **Add and Commit**:
   ```bash
   git add .
   git commit -m "Initial commit - Complete CraveBite Restaurant System"
   ```

4. **Add Remote and Push**:
   Go to GitHub, create a new repository, and then run:
   ```bash
   git remote add origin <your-github-repo-url>
   git branch -M main
   git push -u origin main
   ```

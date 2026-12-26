# 📚 BookBridge — Book Marketplace & Sharing Platform

> **ASP.NET Core MVC (.NET 10) University OOP Lab Project** for buying, selling, borrowing, donating, and exchanging books with real-time chat, a notification center, and database triggers.

---

## 👥 Group Members

| #   | Name                   | Registration Number |
| --- | ---------------------- | ------------------- |
| 1   | `<Abdulrehman Zafar>`  | `<2026(S)-DS-36>`   |
| 2   | `<Masab Rao>`          | `<2026(S)-DS-42>`   |
| 3   | `<Abdul Hannan Nawab>` | `<2026(S)-DS-05>`   |
| 4   | `<Abdur Rehman>`       | `<2026(S)-DS-14>`   |

---

## 🌟 Overview

BookBridge is a web application built with ASP.NET Core MVC, Entity Framework Core, SQL Server, ASP.NET Core Identity, and SignalR. It demonstrates core Object-Oriented Programming concepts alongside a relational database with SQL Server triggers.

---

## 🧠 OOP Concepts Implemented

| Concept                | Where It Is Implemented                                                                                                                                                                                                                                |
| ---------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| **Abstraction**        | Abstract base class `BookListing` (`Models/Domain/BookListings.cs`, marked `[NotMapped]`) with `Validate()`, `GetPriceLabel()`, `GetActionText()`, and `GetBadgeText()`.                                                                               |
| **Inheritance**        | `SaleListing`, `BorrowListing`, `DonationListing`, and `ExchangeListing` inherit from `BookListing`.                                                                                                                                                   |
| **Polymorphism**       | Each subclass overrides `Validate()`, `GetPriceLabel()`, `GetActionText()`, and `GetBadgeText()`. `BookListingFactory` selects the right subclass from `TransactionType`, used when creating/editing books and rendering `Views/Books/Details.cshtml`. |
| **Encapsulation**      | Private backing fields with validated properties on `Book` (`_price`, `_depositAmount` cannot be negative) and `Review` (`_rating` must be 1–5).                                                                                                       |
| **Constructors**       | Meaningful parameterized constructors alongside EF Core parameterless constructors in `Book`, `Review`, and all `BookListing` classes.                                                                                                                 |
| **Composition**        | `Book` owns its `BookImages` collection (`Cascade` delete); deleting a book removes its image records and files.                                                                                                                                       |
| **Exception Handling** | Custom `BookNotFoundException` (`Models/Exceptions/BookNotFoundException.cs`) thrown in `BookService.GetBookDetailsAsync` and caught in `BooksController.Details` to return HTTP `404 Not Found`.                                                      |

---

## 🚀 Tech Stack

| Layer         | Technology                                       |
| ------------- | ------------------------------------------------ |
| **Backend**   | ASP.NET Core MVC (.NET 10), C#                   |
| **ORM**       | Entity Framework Core 10                         |
| **Database**  | SQL Server (`localhost`)                         |
| **Auth**      | ASP.NET Core Identity + Roles (`Admin`, `User`)  |
| **Real-Time** | SignalR (built into ASP.NET Core .NET 10 — Chat) |
| **Images**    | SixLabors.ImageSharp 3.1.7                       |
| **Frontend**  | Bootstrap 5, GSAP 3, Bootstrap Icons             |
| **Design**    | Glassmorphism, CSS custom properties             |

---

## ✨ Features

### 🔐 Authentication & Access Control

- Register / Login / Logout / Email OTP Verification (registration flow)
- **Direct Forgot Password** (no email required): takes email, new password, and confirm password and resets using Identity's `GeneratePasswordResetTokenAsync` and `ResetPasswordAsync`. Accounts in the `Admin` role cannot be reset through this page.
- Role-based authorization with two roles only: **`Admin`** and **`User`**
- Remember Me + Account lockout (5 failed attempts → 5 min lock)

### 📚 Book Management

- List books with up to **5 photos**
- Listing types: **Sell**, **Borrow**, **Donate**, and **Exchange**
  - **Sell** requires a price above `0`
  - **Borrow** requires a duration above `0` days
  - **Donate** and **Exchange** need no price (if a price is submitted, it is cleared to `null` and saved normally)
- **Buy, Donate, and Exchange** are initiated through **Start Chat**
- Book conditions, categories, language, city filters, featured flag, and view counter

### ⏱️ Borrowing System

- Borrow requests with owner approve/reject and borrower return flow
- Countdown timer showing remaining borrow time
- Overdue check helper (`BorrowService.CheckOverdueBorrowsAsync`)
- Automatic book status updates via SQL Server trigger (`TR_BorrowRequests_UpdateBookStatus`)

### 💬 Real-Time Chat

- SignalR-powered messaging (`/chatHub`)
- Image sharing in chat
- Conversation history linked to books

### 🔔 Notification System

- Notification center with unread count badge

### ⭐ Reviews & Ratings

- 1–5 star ratings and comments
- Automatic recalculation of `AverageRating` and `TotalRatings` via SQL Server trigger (`TR_Reviews_RecalculateUserRating`)

### 🛡️ Admin Panel

- User management (ban/unban, promote to Admin)
- Book management (feature/remove — Remove Book cleans up images, borrow requests, transactions, reviews, conversations, and reports)
- Support tickets with admin replies
- Reports listing
- Category management
- Dashboard KPIs

### 🎫 Support System

- Submit and track support tickets with admin replies

---

## 🗂️ Project Structure

```text
BookBridge/
├── Controllers/
│   ├── HomeController.cs
│   ├── AccountController.cs
│   ├── BooksController.cs
│   └── Controllers.cs          ← Dashboard, Chat, Admin
├── Data/
│   └── ApplicationDbContext.cs ← EF Core DbContext, category seeds, HasTrigger() config
├── Hubs/
│   └── ChatHub.cs              ← SignalR ChatHub & NotificationHub
├── Migrations/                 ← EF Core migrations (schema, seeds, and SQL triggers)
├── Models/
│   ├── Domain/
│   │   └── BookListings.cs     ← BookListing hierarchy & BookListingFactory
│   ├── Entities/               ← EF Core entities (Book, ApplicationUser, Transactions, etc.)
│   ├── Exceptions/
│   │   └── BookNotFoundException.cs
│   └── ViewModels/
│       └── ViewModels.cs
├── Services/
│   ├── Interfaces/
│   ├── BookService.cs
│   ├── EmailService.cs
│   ├── OtpService.cs
│   └── Services.cs             ← Other services
├── Views/                      ← Razor views
├── wwwroot/                    ← CSS, JS, images, uploads
├── BookBridge_Database.sql     ← Full SQL Server script generated from EF migrations + sample data
├── appsettings.json
└── Program.cs                  ← DI, middleware, auto-migration & role/admin seeding
```

---

## ⚙️ Setup & Run Instructions

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- SQL Server running at `localhost` (matching `appsettings.json`)

### 1. Database Configuration

`appsettings.json` is configured for SQL Server at `localhost`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=BookBridgeDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  }
}
```

_(If your SQL Server uses SQL authentication instead of Windows Integrated Security, update the connection string with your `User Id` and `Password`.)_

### 2. Optional: Load Schema & Sample Data via SQL Script

To create `BookBridgeDb` with all tables, both triggers, `__EFMigrationsHistory`, and sample logins/books/borrow requests/reviews, run `BookBridge_Database.sql` in **SQL Server Management Studio (SSMS)** or `sqlcmd`.

### 3. Restore Packages & Run

```bash
cd BookBridge
dotnet restore
dotnet run
```

> The app automatically applies pending EF Core migrations (`context.Database.MigrateAsync()`) and seeds the `Admin`/`User` roles and default admin account on startup. You do **not** need to run `dotnet ef migrations add InitialCreate`.

Open the URL printed in the terminal (by default Kestrel listens on **`http://localhost:5000`**).

---

## 🔑 Sample Account Credentials

These accounts are created by `BookBridge_Database.sql` with real ASP.NET Core Identity `PasswordHasher` hashes (and `admin@bookbridge.com` is also seeded on startup if missing):

| Role      | Email                  | Password       |
| --------- | ---------------------- | -------------- |
| **Admin** | `admin@bookbridge.com` | `Admin@123456` |
| **User**  | `ahmed@example.com`    | `User@123456`  |
| **User**  | `sara@example.com`     | `User@123456`  |
| **User**  | `usman@example.com`    | `User@123456`  |

---

## 🗄️ Database Schema & Triggers

Tables created by EF Core migrations (excluding Identity internals `AspNetRoles`, `AspNetUsers`, `AspNetUserRoles`, `AspNetUserClaims`, `AspNetUserLogins`, `AspNetUserTokens`, `AspNetRoleClaims`, and `__EFMigrationsHistory`):

- `Books` — Core book listings
- `BookImages` — Multiple images per book (composition with cascade delete)
- `Categories` — 10 seeded book categories
- `BorrowRequests` — Borrow request lifecycle
- `Transactions` — Transaction records
- `Reviews` — 1–5 star user reviews
- `Conversations` — Chat threads
- `Messages` — Individual chat messages
- `Notifications` — User notifications
- `SupportTickets` — Help desk tickets
- `Reports` — Content/user reports

### Database Triggers

Both triggers are created automatically by EF Core migration `20261226100515_DropNewsletterExchangeAndAddTriggers` and included in `BookBridge_Database.sql`. Both handle **multiple rows** in a single statement, and `ApplicationDbContext` configures `.HasTrigger()` for `BorrowRequests` and `Reviews`.

1. **`TR_BorrowRequests_UpdateBookStatus`** (`AFTER UPDATE` on `BorrowRequests`)
   - When `Status` changes to **`Approved (1)`**, sets the related book's `Status` to **`Borrowed (1)`**.
   - When `Status` changes to **`Completed (4)`**, sets the related book's `Status` to **`Available (0)`**.
2. **`TR_Reviews_RecalculateUserRating`** (`AFTER INSERT, UPDATE, DELETE` on `Reviews`)
   - Recalculates `AverageRating` and `TotalRatings` on `AspNetUsers` for all affected reviewed users (resets both to `0` if a user has no remaining reviews).

---

## 📦 NuGet Packages (`BookBridge.csproj`)

```xml
Microsoft.AspNetCore.Identity.EntityFrameworkCore  10.0.0
Microsoft.EntityFrameworkCore.SqlServer              10.0.0
Microsoft.EntityFrameworkCore.Tools                  10.0.0
Stripe.net                                           47.3.0
SixLabors.ImageSharp                                  3.1.7
MailKit                                              4.11.0
Serilog.AspNetCore                                    9.0.0
```

_(SignalR is included in the ASP.NET Core shared framework for .NET 10.)_

---

## 🔒 Security Features

- Anti-forgery token validation on MVC forms (`AutoValidateAntiforgeryTokenAttribute`)
- Server-side input validation and Identity password hashing
- Identity lockout (5 failed attempts → 5 min lock)
- Ownership checks on book edit/delete
- Role-based authorization on Admin routes (`[Authorize(Roles = "Admin")]`)
- Admin password reset blocked on the public Forgot Password page
- Parameterized queries via EF Core

---

## 📄 License

Created for educational purposes as a University OOP Lab Project.
#   B o o k B r i d g e  
 #   B o o k B r i d g e  
 
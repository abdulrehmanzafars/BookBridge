# 📚 BookBridge

BookBridge is a website where people can sell, lend, donate or exchange books, and chat with each other to arrange it. We built it as our university OOP lab project using ASP.NET Core MVC (.NET 10) and SQL Server.

## Our team

| Name | Registration No. |
| --- | --- |
| Abdulrehman Zafar | 2026(S)-DS-36 |
| Masab Rao | 2026(S)-DS-42 |
| Abdul Hannan Nawab | 2026(S)-DS-05 |
| Abdur Rehman | 2026(S)-DS- 14 |
2nd semester Project
## What you can do

- **List a book** with up to 5 photos, to sell, lend, donate or exchange.
- **Borrow a book.** The owner approves or rejects the request, and a countdown shows the time left.
- **Chat in real time** with an owner and share pictures.
- **Get notifications** and leave 1 to 5 star reviews.
- **Ask for help** through support tickets.
- **Sign up securely** with a code sent to your email. The same method resets a forgotten password.

Admins can manage users, books, categories, reports and support tickets from their own dashboard.

## Built with

C#, ASP.NET Core MVC, Entity Framework Core, SQL Server, ASP.NET Core Identity, SignalR, Bootstrap 5 and GSAP.

## How we used OOP

- **Abstraction:** `BookListing` is an abstract base class describing what every listing must do.
- **Inheritance:** sale, borrow, donation and exchange listings all build on it.
- **Polymorphism:** each type has its own rules, price label and button text. `BookListingFactory` picks the right one.
- **Encapsulation:** `Book` and `Review` check their values, so a price can't be negative and a rating stays between 1 and 5.
- **Composition:** a book owns its images, so they are removed with it.
- **Exception handling:** a missing book raises `BookNotFoundException` and shows a 404 page.

## Database triggers

- `TR_BorrowRequests_UpdateBookStatus` marks a book as borrowed or available as its request changes.
- `TR_Reviews_RecalculateUserRating` keeps each user's average rating up to date.

## Running it

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) and SQL Server on `localhost`.

1. Clone the repository and open its folder.
2. Check the connection string in `appsettings.json`. It uses Windows authentication by default.
3. Add your email (SMTP) details so verification codes can be sent. Keep them out of GitHub:
   ```bash
   dotnet user-secrets init
   dotnet user-secrets set "Email:Username" "you@gmail.com"
   dotnet user-secrets set "Email:Password" "your-app-password"
   ```
   User secrets are read when the app runs in the Development environment.
4. Optional: for sample books and users, run `BookBridge_Database.sql` in SQL Server Management Studio.
5. Start the app:
   ```bash
   dotnet run --environment Development
   ```
6. Open the address shown in the terminal.

The app applies database migrations and creates the admin account when it starts.

## Test accounts

For local testing only. The user accounts come from the sample SQL script.

| Role | Email | Password |
| --- | --- | --- |
| Admin | `admin@bookbridge.com` | `Admin@123456` |
| User | `ahmed@example.com` | `User@123456` |
| User | `sara@example.com` | `User@123456` |
| User | `usman@example.com` | `User@123456` |
| User | `abdur@example.com` | `User@123456` |


---
####

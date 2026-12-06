# BookSwap

SoftUni course project – **ASP.NET Advanced, December 2026**

BookSwap is a web platform for buying and selling used books. Users list the books they want to sell, browse and filter offers, reserve a book with one click, save favorites, rate sellers and report suspicious listings. Administrators moderate the platform from a separate admin area.

> The project started in the ASP.NET Fundamentals course (simple CRUD for books) and was extended in ASP.NET Advanced with authentication and roles, reservations, favorites, reviews, reports, an admin area, search and pagination, demo data seeding and unit tests.

---

## Table of contents

1. [Why this idea?](#why-this-idea)
2. [Features](#features)
3. [Demo accounts](#demo-accounts)
4. [Technologies](#technologies)
5. [Architecture](#architecture)
6. [Database](#database)
7. [Services](#services)
8. [Business rules](#business-rules)
9. [Validation and security](#validation-and-security)
10. [Error handling](#error-handling)
11. [Data seeding](#data-seeding)
12. [Unit tests and coverage](#unit-tests-and-coverage)
13. [How to run](#how-to-run)
14. [Project structure](#project-structure)

---

## Why this idea?

Today, most used books in Bulgaria are sold through Facebook groups. While popular, they are not built for this purpose: posts quickly get buried in the feed, there is no way to filter by category or location, and buyers constantly have to comment *"Is this still available?"* because sellers rarely update their posts.

BookSwap solves these problems:

- every offer contains the key information upfront (price, condition, city, category);
- offers can be searched, filtered, sorted and paged;
- each book has a clear status – **Available**, **Reserved** or **Sold** – that changes automatically when someone reserves it, so nobody has to ask whether it is still available;
- the platform collects only the minimum personal data needed for the exchange.

---

## Features

### Guests
- Browse all books with **search** (title or author), **filters** (category, city, condition, price range, only available) and **sorting** (newest, price, title)
- **Pagination** (6 books per page) that keeps the selected filters
- Book details page with seller name and availability
- Seller profile with the seller's books, average rating and reviews
- Categories page with the number of books in each category
- Register and log in

### Registered users (role **User**)
- **Sell a book** – create, edit and delete own listings
- **My Books** – overview of own listings with their status
- **Favorites** – add or remove a book with an AJAX heart button (no page reload) and see them on **My Favorites**
- **Reservations** – reserve an available book with an optional message to the seller
- **My Reservations** – two tabs:
  - *Books I reserved* – status of each request, cancel a pending one, see the seller's email after acceptance
  - *Requests for my books* – accept or reject requests, see the buyer's email and message
- **Reviews** – rate a seller (1–5 stars) after buying from them; delete own review
- **Report a listing** – flag a fake or inappropriate offer

### Administrators (role **Administrator**, area `/Admin`)
- **Dashboard** with statistics: books, available books, users, pending reservations, open reports
- **Reports** – review reported listings, dismiss a report or delete the listing
- **Users** – list all users with their number of books and role; promote to / remove from Administrator
- **Categories** – create, rename and delete categories (only empty categories can be deleted)
- Edit or delete any listing and delete any review

---

## Demo accounts

The database is seeded automatically on the first start.

| Role | Email | Password |
|---|---|---|
| Administrator | `admin@bookswap.bg` | `Admin123` |
| User | `ivan@bookswap.bg` | `User123` |
| User | `elena@bookswap.bg` | `User123` |
| User | `georgi@bookswap.bg` | `User123` |

Good scenarios to try:
- Log in as **elena** → *My Reservations* → she bought *The Hobbit* from Ivan and can see his contact.
- Open **Ivan's** seller profile → Elena's 5-star review.
- Log in as **elena** → *Requests for my books* → Georgi's pending request for *Sapiens* (accept or reject it).
- Log in as **admin** → *Admin* → dashboard, users, categories and reports.

---

## Technologies

- **ASP.NET Core MVC** (.NET 8) with **Razor** views, layouts, **sections** and **partial views**
- **Entity Framework Core 8** with **Microsoft SQL Server** (LocalDB)
- **ASP.NET Core Identity** with roles (User, Administrator)
- **MVC Areas** (Admin area)
- **Bootstrap 5** – responsive design for desktop, tablet and mobile
- **JavaScript (Fetch API)** – AJAX favorites
- **NUnit** + **EF Core InMemory** – unit tests
- **coverlet** + **ReportGenerator** – code coverage

---

## Architecture

The application follows a layered architecture. Controllers are thin: they validate input, call a service and choose a view. All business logic lives in services, which are injected through the built-in **Dependency Injection** container and accessed through interfaces.

```
Browser
   │
   ▼
Controllers / Areas/Admin/Controllers   ← HTTP, authorization, model validation
   │   (ViewModels)
   ▼
Services (interfaces + implementations) ← business logic and rules
   │
   ▼
ApplicationDbContext (EF Core)          ← data access
   │
   ▼
SQL Server
```

| Layer | Folder | Responsibility |
|---|---|---|
| Entities | `Models`, `Data/ApplicationUser.cs` | Database entities and enums |
| Data access | `Data/ApplicationDbContext.cs`, `Migrations` | EF Core context, relations, delete behavior |
| Business logic | `Services` | One service per feature, each behind an interface |
| Presentation | `Controllers`, `Views`, `ViewModels` | MVC controllers, Razor views and view models |
| Administration | `Areas/Admin` | Separate area for administrators |
| Infrastructure | `Infrastructure` | Seeders, custom `UserManager`, paging, extensions |

### Design decisions

- **Separate view models for input and output** – e.g. `CategoryViewModel` (list, with book count) and `CategoryFormViewModel` (form, only the name). Forms never bind directly to entities, which prevents over-posting / parameter tampering.
- **Services throw meaningful exceptions** – `ArgumentException` (not found), `InvalidOperationException` (business rule broken), `UnauthorizedAccessException` (not the owner). Controllers translate them into `404 Not Found`, an error message, or `403 Forbidden`.
- **`AdminBaseController`** – an abstract base class with `[Area("Admin")]` and `[Authorize(Roles = "Administrator")]`. All admin controllers inherit from it, so the security rules are defined in one place.
- **`ApplicationUserManager`** – extends Identity's `UserManager` and overrides `CreateAsync` so every newly registered user automatically receives the **User** role.
- **`PagedResult<T>`** – a generic, reusable class for paginated results.
- **Book status instead of deleting sold books** – a book moves *Available → Reserved → Sold* (or back to *Available*), so the history of reservations and reviews stays consistent.
- **User privacy** – public pages show a display name (first and last name or the part of the email before "@"). Emails are shown only to the two sides of an accepted reservation and to administrators.

### OOP principles

- **Encapsulation** – each service hides its data access and rules behind a small public interface.
- **Abstraction** – controllers depend on interfaces (`IBookService`, `IReservationService`, …), not on implementations.
- **Inheritance** – `AdminBaseController`, `ApplicationUser : IdentityUser`, `ApplicationUserManager : UserManager<ApplicationUser>`.
- **Polymorphism** – `ApplicationUserManager.CreateAsync` overrides the base behavior.

---

## Database

| Entity | Description |
|---|---|
| **ApplicationUser** | Identity user with optional first and last name |
| **Book** | Title, author, price, condition, description, image URL, date added, status, category, city, seller |
| **Category** | Book category (one category → many books) |
| **City** | City where the book can be picked up (one city → many books) |
| **Reservation** | Buyer's request for a book with an optional message and status (Pending, Accepted, Rejected, Cancelled) |
| **Favorite** | Many-to-many link between users and books (composite key `UserId + BookId`) |
| **Review** | Rating (1–5) and comment from a buyer for a seller |
| **Report** | Report of a listing with a reason and a resolved flag |

Enums: `BookCondition`, `BookStatus` (Available, Reserved, Sold), `ReservationStatus`.

**Delete behavior** – deleting a book also deletes its reservations, favorites and reports (cascade). Foreign keys to users and to categories/cities use *Restrict*, so a category with books cannot be deleted accidentally.

---

## Services

| Service | Responsibility |
|---|---|
| `BookService` | CRUD for books, search with filters, sorting and paging, latest books, books by seller |
| `CategoryService` | Categories with book counts, create / rename / delete with unique names |
| `FavoriteService` | Toggle a favorite, list favorites, favorite IDs for the current user |
| `ReservationService` | Reserve, accept, reject and cancel reservations and update the book status |
| `ReviewService` | Create and delete reviews, check who can review, average rating |
| `ReportService` | Create reports, list open / all reports, resolve a report |
| `StatisticsService` | Numbers for the admin dashboard |
| `UserService` | List users with roles and book counts, change the Administrator role |

---

## Business rules

**Reservations**
- Only available books can be reserved; a user cannot reserve their own book.
- Reserving a book sets its status to **Reserved**, so nobody else can reserve it.
- The seller can **accept** (book becomes **Sold**) or **reject** (book becomes **Available** again).
- The buyer can **cancel** a pending reservation (book becomes **Available** again).
- Only pending reservations can be processed.

**Reviews**
- A user can review a seller only after the seller has **accepted** their reservation.
- One review per buyer and seller; nobody can review themselves.
- The author or an administrator can delete a review.

**Reports**
- A user cannot report their own listing or report the same listing twice while the first report is open.
- Administrators dismiss a report or delete the listing.

**Categories**
- Category names are unique; categories that contain books cannot be deleted.

**Users**
- An administrator cannot change their own role.

---

## Validation and security

- **Client-side validation** – jQuery Validation (unobtrusive) on the book, report and category forms, and HTML5 attributes (`required`, `maxlength`, `min`) on the smaller forms.
- **Server-side validation** – Data Annotations on view models (`[Required]`, `[StringLength]`, `[Range]`, `[Url]`) and `ModelState` checks in every POST action.
- **Database constraints** – required columns, maximum lengths, decimal precision, foreign keys and a composite key for favorites.
- **Business validation** – services check the rules above and return a friendly error message.
- **XSS** – Razor encodes all output automatically; no raw HTML is rendered from user input.
- **CSRF** – a global `AutoValidateAntiforgeryTokenAttribute` filter; the AJAX favorite request sends the antiforgery token in a header.
- **SQL injection** – all queries go through EF Core LINQ (parameterized), including the search.
- **Parameter tampering / authorization** – every edit, delete, accept, reject and cancel action checks that the current user is the owner (or an administrator) and returns `403 Forbidden` otherwise. Forms bind to view models that contain only editable fields.
- **Authentication and roles** – ASP.NET Core Identity; `[Authorize]` for user pages and `[Authorize(Roles = "Administrator")]` for the admin area.

---

## Error handling

- Custom **404 Not Found** page (`Views/Shared/NotFound.cshtml`) for missing pages and missing records.
- Custom **500 Server Error** page (`Views/Shared/Error.cshtml`) for unexpected errors in production.
- Configured with `UseStatusCodePagesWithReExecute` and `UseExceptionHandler`.
- Success and error messages after actions are shown with `TempData` through a shared partial view.

---

## Data seeding

On application start two seeders run:

- **`RoleSeeder`** – creates the *User* and *Administrator* roles and the administrator account, and gives the *User* role to every existing user.
- **`DemoDataSeeder`** – runs only once and adds:
  - 8 categories and 8 Bulgarian cities (without duplicating existing ones),
  - 3 demo users,
  - 12 books spread between them,
  - an accepted reservation with a 5-star review, a pending reservation and favorites.

---

## Unit tests and coverage

The `BookSwap.Tests` project contains **81 NUnit tests** for the service layer. Every test uses its own **EF Core InMemory** database, so the tests are isolated and do not touch SQL Server.

| Service | Line coverage |
|---|---|
| BookService | 97.2% |
| CategoryService | 100% |
| FavoriteService | 100% |
| ReportService | 100% |
| ReservationService | 100% |
| ReviewService | 100% |
| StatisticsService | 100% |
| UserService | 0% (depends on Identity's `UserManager`) |
| **Total (services)** | **90.8%** |

Branch coverage: **88%**, method coverage: **94%**.

### Run the tests

In Visual Studio: **Test → Test Explorer → Run All**.

Or from the solution folder:

```
dotnet test BookSwap.Tests
```

### Generate the coverage report

```
dotnet test BookSwap.Tests --collect:"XPlat Code Coverage"
dotnet tool install -g dotnet-reportgenerator-globaltool
reportgenerator -reports:"BookSwap.Tests\TestResults\*\coverage.cobertura.xml" -targetdir:"coveragereport" -reporttypes:"Html;TextSummary" -classfilters:"+BookSwap.Services.*"
```

Open `coveragereport/index.html` to see the detailed report.

---

## How to run

**Requirements:** Visual Studio 2022 (or Rider), .NET 8 SDK, SQL Server LocalDB (installed with Visual Studio).

1. Clone the repository:
   ```
   git clone https://github.com/Stefanova08/BookSwap.git
   ```
2. Open `BookSwap.sln` in Visual Studio 2022.
3. Open **Tools → NuGet Package Manager → Package Manager Console** and run:
   ```
   Update-Database
   ```
4. Start the project with **F5**. Roles, the administrator and the demo data are created automatically on the first start.
5. Log in with one of the [demo accounts](#demo-accounts).

### Configuration

No environment variables or secrets are needed. The connection string is in `appsettings.json` and uses the default LocalDB:

```
Server=(localdb)\MSSQLLocalDB;Database=BookSwapDb;Trusted_Connection=True;MultipleActiveResultSets=true
```

---

## Project structure

```
BookSwap
├── Areas
│   └── Admin
│       ├── Controllers      AdminBaseController, Home, Reports, Users, Categories
│       └── Views
├── Controllers              Home, Books, Categories, Favorites, Reservations, Reports, Sellers
├── Data                     ApplicationDbContext, ApplicationUser
├── Infrastructure           RoleSeeder, DemoDataSeeder, ApplicationUserManager,
│                            PagedResult<T>, UserExtensions
├── Migrations
├── Models                   Book, Category, City, Reservation, Favorite, Review, Report, enums
├── Services                 Interfaces and implementations of all services
├── ViewModels               Form, list, query and dashboard view models
├── Views                    Razor views, shared layout and partial views
├── wwwroot                  CSS, JavaScript (favorites.js), Bootstrap
└── BookSwap.Tests           NUnit tests and the in-memory database helper
```

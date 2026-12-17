Markdown
# DevPortfolio

Personal portfolio web application built with ASP.NET Core MVC (.NET 10), Entity Framework Core, MySQL, and Razor views. Projects and contact messages are stored in MySQL so I can add or update projects through the app instead of editing HTML by hand.

## Tech Stack

- .NET 10 (ASP.NET Core MVC)
- Entity Framework Core + MySQL
- Razor Views (`Views/`), CSS, and JavaScript (`wwwroot/`)

## Project Structure

- `Controllers/` — `HomeController`, `ProjectsController`, `ContactController`, and `AccountController`
- `Models/` — `Project`, `ContactMessage`, view models, and configuration classes
- `Services/` — Service interfaces and implementations for projects and contact messages
- `Data/` — `AppDbContext` and database seeding logic
- `Views/` — Razor pages and shared layout (`Views/Shared/_Layout.cshtml`)
- `wwwroot/` — Static stylesheets and scripts

## Running Locally (macOS)

1. Install the .NET 10 SDK, `dotnet-ef`, and MySQL, and make sure MySQL is running:
   ```bash
   brew services start mysql
Set your local database connection string and admin credentials using .NET user secrets (or appsettings.Development.json, which is ignored by Git):

Bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Port=3306;Database=dev_portfolio;User=root;Password=YOUR_LOCAL_PASSWORD;"
dotnet user-secrets set "Admin:Username" "admin1"
dotnet user-secrets set "Admin:Password" "YOUR_ADMIN_PASSWORD"
Restore packages and apply migrations to create the database and tables:

Bash
dotnet restore
dotnet ef database update
Build and run the project:

Bash
dotnet build
dotnet run
Managing Projects
Sign in at /Account/Login using your configured admin credentials.

Open /Projects/Manage to add, edit, or delete portfolio projects.

Notes Before Deploying
Keep real passwords and secrets out of appsettings.json and Git.

Update profile details (Name, Role, Headline, Email, GitHubUrl, LinkedInUrl) in appsettings.json or configuration before sharing publicly.

Use a strong admin password and HTTPS when hosting online.


After saving `README.md`, double-check any route names or `Admin:Username` value against your actual code so everything matches your project.
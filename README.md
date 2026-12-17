# DevPortfolio

A developer portfolio built with ASP.NET Core MVC (.NET 10), Entity Framework Core, MySQL and Razor views.
Projects are stored in the database, so adding one is a form, not an HTML edit.

## What's inside

| Folder | What it holds |
| --- | --- |
| `Models/` | `Project`, `ContactMessage`, view models, settings classes |
| `Data/` | `AppDbContext` (EF Core) and `DbSeeder` (three sample projects) |
| `Services/` | `IProjectService` / `ProjectService`, `IContactService` / `ContactService` |
| `Controllers/` | `Home`, `Projects`, `Contact`, `Account` (login) |
| `Views/` | Razor pages. Shared layout in `Views/Shared/_Layout.cshtml` |
| `wwwroot/` | `css/site.css` and `js/site.js` |

Request flow: **browser -> Controller -> Service -> DbContext -> MySQL**, then the controller hands the result to a Razor view.

## 1. Prerequisites (macOS)

```bash
brew install --cask dotnet-sdk      # make sure `dotnet --version` prints 10.x
brew install mysql
brew services start mysql
dotnet tool install --global dotnet-ef
```

If `dotnet ef` is not found afterwards, add `~/.dotnet/tools` to your PATH.

Set a password for the MySQL root user if you have not already:

```bash
mysql -u root
ALTER USER 'root'@'localhost' IDENTIFIED BY 'a-password-you-choose';
EXIT;
```

(A dedicated user is better than root for anything beyond local tinkering.)

## 2. Configure

Open `appsettings.json` and edit:

- `Profile`: your name, role, headline, email, GitHub and LinkedIn. These appear in the sidebar and on the home page.
- `ConnectionStrings:DefaultConnection`: replace `YOUR_PASSWORD`.

Keep real secrets out of Git by using user-secrets instead (the project already has a `UserSecretsId`):

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Port=3306;Database=dev_portfolio;User=root;Password=a-password-you-choose;"
dotnet user-secrets set "Admin:Password" "a-long-admin-password"
```

## 3. Create the database

From the project folder:

```bash
dotnet restore
dotnet ef migrations add InitialCreate
dotnet ef database update
```

`database update` creates the `dev_portfolio` database and the `Projects` and `ContactMessages` tables.
Commit the generated `Migrations/` folder.

## 4. Run

```bash
dotnet run
```

Open http://localhost:5080. On first start the app inserts three sample projects if the table is empty.

In VS Code, install the **C# Dev Kit** extension, open the folder, and press F5 (or run `dotnet watch` for live reload).

## Adding and managing projects

1. Go to **Admin sign in** (bottom of the sidebar) or `/Account/Login`.
2. Sign in with `Admin:Username` / `Admin:Password`. Login is refused while the password is still `CHANGE_ME`.
3. Use **Manage projects** to add, edit or delete. Routes: `/Projects/Manage`, `/Projects/Create`, `/Projects/Edit/{id}`, `/Projects/Delete/{id}`.
4. Delete the three sample projects once you have your own.

How the form fields show up on the project page:

- **Description**: the "What it does" section. Blank line = new paragraph.
- **Tech stack**: comma-separated, shown as the "How it's built" list.
- **Key takeaways**: one per line.
- **Display order**: lower numbers first on the home page.
- **Category**: becomes a filter on the home page automatically.

## Protecting the admin area

Every admin action has `[Authorize]`, and `Program.cs` configures cookie authentication.
The login in `AccountController` compares the form against `Admin:Username` and `Admin:Password` from configuration.
This is a deliberately simple single-admin setup. To go further later, swap it for ASP.NET Core Identity.
Before deploying: use a long password, serve over HTTPS, and consider rate-limiting `/Account/Login`.

## Changing the text

- Home headline and contact links: `appsettings.json` -> `Profile`
- About page (background, skills): `Views/Home/About.cshtml` (replace the `[bracketed]` parts)
- Colours and fonts: variables at the top of `wwwroot/css/site.css`

## Troubleshooting

- **`Public Key Retrieval is not allowed`**: add `AllowPublicKeyRetrieval=True;` to the connection string (local use only).
- **`Access denied for user`**: check the user and password in the connection string.
- **Home page error / empty**: run `dotnet ef database update`; the app logs a warning if the tables are missing.
- **Package version errors**: this project uses Oracle's `MySql.EntityFrameworkCore` 10.x provider (`UseMySQL(...)`). If you prefer Pomelo, swap the package and use `UseMySql(connectionString, ServerVersion.AutoDetect(connectionString))`, matching the EF Core version Pomelo supports.

## Interview talking points

- **MVC + service layer**: controllers handle HTTP, services hold data logic, views only display.
- **Dependency injection**: `AddScoped<IProjectService, ProjectService>()` in `Program.cs`; controllers take the interface in their constructor.
- **async/await**: every database call (`ToListAsync`, `SaveChangesAsync`) is awaited so threads are not blocked.
- **LINQ**: ordering in `GetAllAsync`, `GroupBy` + `Count` for the category chips, `Any` to validate the category.
- **Security basics**: `[Authorize]`, anti-forgery tokens on every POST, `[Bind]` / copying fields in `UpdateAsync` to avoid over-posting, local-only `returnUrl`.
- **Progressive enhancement**: the category filter works as plain links; JavaScript only makes it instant.

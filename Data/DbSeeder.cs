using DevPortfolio.Models;
using Microsoft.EntityFrameworkCore;

namespace DevPortfolio.Data;

// Adds three sample projects when the Projects table is empty.
// Replace them from the admin area (/Projects/Manage) with your own work.
public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (await db.Projects.AnyAsync())
        {
            return;
        }

        db.Projects.AddRange(
            new Project
            {
                Title = "Library Loan Manager",
                Summary = "A web app for a small library to track books, members and loans.",
                Description =
                    "Librarians can add books, register members, check a book out and mark it returned. " +
                    "Overdue loans are highlighted so they are easy to find.\n\n" +
                    "Controllers stay thin and call a LoanService, which holds the rules (a member cannot " +
                    "borrow a book that is already out). Data is stored in MySQL through Entity Framework Core.",
                TechStack = "C#, ASP.NET Core MVC, EF Core, MySQL, Razor",
                Category = "Web",
                GitHubUrl = "https://github.com/your-username/library-loan-manager",
                HighlightNotes =
                    "Moved business rules out of controllers into a service, which made them easy to test.\n" +
                    "Used Include() to load loans with their books in one query instead of many.\n" +
                    "Learned to design one-to-many relationships and write migrations for them.",
                DisplayOrder = 1,
                CreatedDate = new DateTime(2025, 11, 4)
            },
            new Project
            {
                Title = "Expense Splitter API",
                Summary = "A REST API that works out who owes whom after a group trip.",
                Description =
                    "Clients post a list of expenses and the API returns the smallest set of payments " +
                    "that settles everyone up.\n\n" +
                    "Built as an ASP.NET Core Web API with DTOs for requests and responses, so the database " +
                    "entities are never exposed directly. The settle-up logic lives in its own class with unit tests.",
                TechStack = "C#, ASP.NET Core Web API, xUnit, LINQ",
                Category = "API",
                GitHubUrl = "https://github.com/your-username/expense-splitter-api",
                HighlightNotes =
                    "Wrote the settle-up algorithm with LINQ grouping and tested it with xUnit.\n" +
                    "Validated input with data annotations and returned clear 400 responses.",
                DisplayOrder = 2,
                CreatedDate = new DateTime(2025, 8, 18)
            },
            new Project
            {
                Title = "Log Digest",
                Summary = "A command-line tool that summarises large log files.",
                Description =
                    "Point it at a log file and it prints the most common errors, the busiest hours " +
                    "and the slowest requests.\n\n" +
                    "Reads the file line by line with async streams so large files do not fill memory.",
                TechStack = "C#, .NET console app, LINQ, async/await",
                Category = "Tools",
                GitHubUrl = "https://github.com/your-username/log-digest",
                HighlightNotes =
                    "Practised async file reading with StreamReader and ReadLineAsync.\n" +
                    "Used GroupBy and OrderByDescending to build the summary report.",
                DisplayOrder = 3,
                CreatedDate = new DateTime(2025, 5, 2)
            });

        await db.SaveChangesAsync();
    }
}

using DevPortfolio.Models;
using DevPortfolio.Services;
using Microsoft.AspNetCore.Mvc;

namespace DevPortfolio.Controllers;

public class HomeController : Controller
{
    private readonly IProjectService _projects;

    public HomeController(IProjectService projects)
    {
        _projects = projects;
    }

    // /  or  /?category=Web
    public async Task<IActionResult> Index(string? category)
    {
        var categories = await _projects.GetCategoryCountsAsync();

        var viewModel = new PortfolioViewModel
        {
            Projects = await _projects.GetAllAsync(),
            Categories = categories,
            // Ignore unknown categories so a bad URL just shows everything.
            SelectedCategory = categories.Any(c => c.Name == category) ? category : null
        };

        return View(viewModel);
    }

    public IActionResult About() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View();
}
